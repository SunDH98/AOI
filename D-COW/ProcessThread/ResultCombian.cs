/**********************************************

      类 名 称:ResultAssembly
      命名空间:D_COW.ProcessThread
      创建时间:2021/4/29 13:06:37
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using DataStructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HalconDotNet;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Management;
using System.Runtime.InteropServices;
using InspectDataSummary;

namespace D_AOISystem.ProcessThread
{
    /// <summary>
    /// 通讯相关，信息处理
    /// </summary>
    public class ResultCombian
    {
        Thread imageReadThread;
        PerformanceCounter ramCounter;

        double AllMemory;

        List<CameraFactory.ImageStruct> ImgData = new List<CameraFactory.ImageStruct>();

        Task[] ReadImageTask;
        object lockObj = new object();
        public ResultCombian(bool isMaster)
        {
            if (isMaster)
            {
                HW.Instance.TcpServer.itcpServer.OnRecevice += ItcpServer_OnRecevice;
            }
            else
            {
                HW.Instance.TcpClient.OnRecevice += TcpClient_OnRecevice;

                ////辅机开启队列
                //imageReadThread = new Thread(SlaveImageRead);
                //imageReadThread.IsBackground = true;
                //imageReadThread.Name = "辅机图像读取队列";
                //imageReadThread.Start();


                ReadImageTask = new Task[HW.Instance.systemParam.ImageThreadNum];
                for (int i = 0; i < HW.Instance.systemParam.ImageThreadNum; i++)
                {
                    ReadImageTask[i] = new Task(new Action(() => SlaveImageRead(i)), TaskCreationOptions.PreferFairness | TaskCreationOptions.LongRunning | TaskCreationOptions.AttachedToParent);
                    ReadImageTask[i].Start();
                    Thread.Sleep(100);
                }




                ImgData.Clear();
                for (int i = 0; i < 200; i++)
                {
                    ImgData.Add(new CameraFactory.ImageStruct());
                }
                ////动态监控内存
                //ramCounter = new PerformanceCounter("Memory", "Available MBytes");
                //AllMemory = GetTotalPhysicalMemory();
            }
        }



        //***************************************************主机相关********************************************************************


        //主机服务器接收到消息
        private void ItcpServer_OnRecevice(object sender, NetWorkHelper.ICommond.TcpServerReceviceaEventArgs e)
        {
            //格式为I:\AOIImage\3_4.csv
            string data = Encoding.Default.GetString(e.Data);
            if (data.Contains("Mes"))
            {
                Log.Info(data);
            }
            else if (data.Contains("ErrorMes"))
            {
                Log.Error(data);
            }
            else
            {
                string[] path = data.Split('$');

                for (int i = 0; i < path.Count(); i++)
                {
                    if (path[i] == "") return;
                    ProcessRst(path[i], e.IClient.Ip.ToString());
                }
            }
        }


        public void ProcessRst(string filePath,string ip)
        {
            if (HW.Instance.debugParam.isShowTcpRecMsg) Log.Info("Rev:" + filePath);

            int pos = filePath.LastIndexOf("|*|");

            string waferID = filePath.Substring(pos + 3);
            if (waferID!="!")
            {
                WaferStatue wafer;
                if (WaferManage.Instance.wafer_Inspecting.WaferID != waferID)
                {
                    wafer = WaferManage.Instance.FindReadyWafer(waferID);
                    if (wafer == null)
                    {
                        return;
                    }
                }
                else
                {
                    wafer = WaferManage.Instance.wafer_Inspecting;
                }

                Task.Run((() =>
                {
                    try
                    {
                        WaferClientColData waferClientColData = wafer.debugParam.slaveColDatas.Find(s => s.ClientIP == ip);
                        if (waferClientColData != null)
                        {
                            lock (waferClientColData.LockObj)
                            {
                                waferClientColData.AddReciveInfo(filePath);
                            }

                        }
                        else
                        {
                            lock (wafer.lockUnknowMes)
                            {
                                wafer.debugParam.UnKnowRecData.Add(filePath + "|" + ip);
                            }
                        }
                        if (filePath.Contains("NoData"))
                        {
                            lock (wafer.lockFinishNum)
                            {
                                wafer.FinishNum++;
                            }
                            return;
                        }


                        lock (wafer.lockFinishNum)
                        {
                            wafer.FinishNum++;
                        }

                    }
                    catch (Exception ex)
                    {
                        Log.Error("接收辅机结果异常" + filePath + ip);
                        Log.Exception(ex);
                    }


                }));

            }
         
        }

        //***************************************************辅机相关********************************************************************


        //辅机采图要加队列了，用于削峰
        public static ConcurrentQueue<string> imageInfos = new ConcurrentQueue<string>();

     

        int sleepTime = 50;

  

        public void SlaveImageRead(int i)
        {
            while (true)
            {
                try
                {
                    if (DataCenter.ImageDataListQueue.Count > 20)
                    {
                        Thread.Sleep(1000);
                    }
                    else
                    {
                        Thread.Sleep(sleepTime);
                    }

                    string imageInfo;

                    if (imageInfos.TryDequeue(out imageInfo))
                    {
                        PrcessImagePath(imageInfo);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("辅机读图线程异常");
                    Log.Exception(ex);
                }


            }
        }
        //辅机接收到消息
        private void TcpClient_OnRecevice(object sender, NetWorkHelper.ICommond.TcpClientReceviceEventArgs e)
        {
            string data = Encoding.Default.GetString(e.Data);
            try
            {

                if (data.Contains("UpdateParams"))
                {
                    string recipeName = data.Substring(data.IndexOf('&') + 1);
                    Log.Info("已接受信息配方更新信息:" + recipeName);
                    var T = Task.Factory.StartNew<bool>(new Func<bool>(() =>
                    {
                        if (MoveRecipeFile(recipeName))
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }));
                    while (!T.Result)
                    {
                        Thread.Sleep(500);
                        break;
                    }
                    Task.Factory.StartNew(new Action(() =>
                    {
                        HW.Instance.RecipeParam.LoadRecipe(recipeName);
                        HW.Save();
                    }));
                }
                else if (data.Contains("LoadRecipe"))
                {
                    Task.Factory.StartNew(new Action(() =>
                    {
                        string recipeName = data.Substring(data.IndexOf('&') + 1);
                        HW.Instance.RecipeParam.LoadRecipe(recipeName, false);
                        HW.Save();
                    }));
                }
                else if (data.Contains("AddRecipe"))
                {
                    Task.Factory.StartNew(new Action(() =>
                    {
                        string recipeName = data.Substring(data.IndexOf('&') + 1);
                        HW.Instance.RecipeParam.NewRecipe(recipeName);
                        HW.Save();
                    }));

                }
                else if (data.Contains("DeleteRecipe"))
                {
                    Task.Factory.StartNew(new Action(() =>
                    {
                        string recipeName = data.Substring(data.IndexOf('&') + 1);
                        HW.Instance.RecipeParam.DelRecipe(recipeName);
                        HW.Save();
                    }));
                }
                else
                {
                    string filePath = Encoding.Default.GetString(e.Data);
                    string[] path = filePath.Split('$');

                    for (int i = 0; i < path.Count(); i++)
                    {
                        if (path[i] == "") return;
                        //PrcessImagePath(path[i]);
                        imageInfos.Enqueue(path[i]);//加入队列
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("异常捕获:" + data);
                Log.Exception(ex);
            }
        }

        /// <summary>
        /// 根据收到的信息进行处理
        /// </summary>
        /// <param name="filePath"></param>
        public void PrcessImagePath(string filePath)
        {
            string strDebugPath = "";
            try
            {
                if (HW.Instance.debugParam.isShowTcpRecMsg) Log.Info("Rev:" + filePath);
                //通讯格式为 1_5_0_1_waferID  或者  1_5_1_1_waferID
                //新格式格式为   (1_5_0_3_SASDF4616ASD_"test2")(row_col_cameraID_lightTimes_waferID_RecipeName)

                //Task.Run(() =>
                //{
                //解析地址，并读图，然后加入未处理队列
                DateTime dt_start = DateTime.Now;
                string[] st = new string[] { "|#|" };//分隔符
                string[] chars = filePath.Split(st,StringSplitOptions.RemoveEmptyEntries);
                if (chars.Length==8)
                {
                    Log.Error("辅机接收检测信息长度有误失败::" + filePath);
                    //int charIndex = 0;
                    //int row = int.Parse(chars[charIndex++]);
                    //int col = int.Parse(chars[charIndex++]);
                    //int cameraID = int.Parse(chars[charIndex++]);
                    //int lightTimes = int.Parse(chars[charIndex++]);
                    //string waferID = chars[charIndex++];
                    //string RecipeName = chars[charIndex++];
                    //string cassetID = chars[charIndex++];
                    //string station= chars[charIndex++];
                    ////去读图
                    //string dirPath = HW.Instance.systemParam.ImageSavePath + "\\" + waferID;//文件夹

                    //List<ImageDataConvert> ImageDataConvertList = new List<ImageDataConvert>(); //每个位置的一组图

                    //if (cameraID == 0)
                    //{
                    //    dirPath = dirPath + "\\Front";
                    //}
                    //if (!Directory.Exists(dirPath))
                    //{
                    //    Log.Error("文件夹路径不存在请检查路径:" + dirPath);
                    //    return;
                    //}
                    //for (int i = 0; i < lightTimes; i++)
                    //{
                    //    string filename = row.ToString() + "_" + col.ToString() + "_" + cameraID.ToString() + "_" + i.ToString();
                    //    string imagePath = dirPath + "\\" + filename + "." + HW.Instance.systemParam.SaveImageFormat/* ".hobj"*/;
                    //    strDebugPath = imagePath;

                    //    CameraFactory.ImageStruct ImageData = ImgData.Find(s => s.Using == false);
                    //    if (ImageData == null)
                    //    {
                    //        ImageData = new CameraFactory.ImageStruct();
                    //        ImgData.Add(ImageData);
                    //        Log.Error("缓存图像数目不够使用:" + ImgData.Count);
                    //    }

                    //    for (int j = 0; j < 20; j++)
                    //    {
                    //        if (File.Exists(imagePath))
                    //        {
                    //            if (HW.Instance.systemParam.SaveImageFormat != ImageFormat.raw)
                    //            {
                    //                HObject image;
                    //                HOperatorSet.ReadImage(out image, imagePath);
                    //                ImageDataConvert imageData = new ImageDataConvert(row, col, image, cameraID, i, 99, imagePath, cassetID, waferID, RecipeName, station);
                    //                ImageDataConvertList.Add(imageData);
                    //            }
                    //            else
                    //            {
                    //                int nLength = 0;
                    //                string errMsg = string.Empty;
                    //                try
                    //                {
                    //                    if (ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref ImageData.bytes, ref nLength, imagePath, out errMsg))
                    //                    {


                    //                        ImageData.DataLength = nLength;
                    //                        ImageData.Height = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeight;
                    //                        ImageData.Width = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidth;
                    //                        ImageData.Using = true;

                    //                        ImageDataConvert imageData = new ImageDataConvert(row, col, ImageData, cameraID, i, 99, imagePath, cassetID, waferID, RecipeName, station);
                    //                        ImageDataConvertList.Add(imageData);
                    //                    }
                    //                    else 
                    //                    {
                    //                        continue;
                    //                    }

                    //                }
                    //                catch (Exception ex)
                    //                {
                    //                    Log.Error("辅机读图失败::" + ex.Message + "::请检测转码参数设置是否正确,图像数据是否为空_" + imagePath);
                    //                }
                    //            }

                    //            break;
                    //        }
                    //        else
                    //        {
                    //            Log.Error("文件路径不存在请检查路径:" + imagePath);
                    //        }
                    //        Thread.Sleep(10);
                    //    }

                    //}

                    //while (DataCenter.ImageDataListQueue.Count>10)
                    //{
                    //    Thread.Sleep(1000);
                    //    continue;
                    //}
                    //if (cameraID == 0)
                    //{
                    //    DataCenter.ImageDataListQueue.Enqueue(ImageDataConvertList);
                    //}


                    //if (HW.Instance.debugParam.isShowReadImageTime)
                    //{
                    //    Log.Info("读图时间:" + sw_readImage.ElapsedMilliseconds + "读图路径:" + strDebugPath + "|未读数目:" + imageInfos.Count + "|待检数目:" + DataCenter.ImageDataListQueue.Count);
                    //}
                    //sw_readImage.Stop();
                }
                else if (chars.Length == 10)
                {
                    int charIndex = 0;
                    int row = int.Parse(chars[charIndex++]);
                    int col = int.Parse(chars[charIndex++]);
                    double positionrow = double.Parse(chars[charIndex++]);
                    double positioncol = double.Parse(chars[charIndex++]);
                    int cameraID = int.Parse(chars[charIndex++]);
                    int lightTimes = int.Parse(chars[charIndex++]);
                    string waferID = chars[charIndex++];
                    string RecipeName = chars[charIndex++];
                    string cassetID = chars[charIndex++];
                    string station = chars[charIndex++];
                    //去读图
                    string dirPath = HW.Instance.systemParam.ImageSavePath + "\\" + waferID;//文件夹

                    List<ImageDataConvert> ImageDataConvertList = new List<ImageDataConvert>(); //每个位置的一组图

                    if (cameraID == 0)
                    {
                        dirPath = dirPath + "\\Front";
                    }
                    if (!Directory.Exists(dirPath))
                    {
                        Log.Error("文件夹路径不存在请检查路径:" + dirPath);
                        return;
                    }
                    bool isFindImage = false;
                    FileInfo file = null;
                    for (int i = 0; i < lightTimes; i++)
                    {
                        string filename = row.ToString() + "_" + col.ToString() + "_" + cameraID.ToString() + "_" + i.ToString() + "." + HW.Instance.systemParam.SaveImageFormat;
                        string imagePath = dirPath + "\\" + filename;
                        strDebugPath = imagePath;
                        file = new FileInfo(imagePath);
                        CameraFactory.ImageStruct ImageData = null;
                        lock (lockObj)
                        {
                            ImageData = ImgData.Find(s => s.Using == false);
                            if (ImageData == null)
                            {
                                ImageData = new CameraFactory.ImageStruct();
                                ImgData.Add(ImageData);
                                Log.Error("缓存图像数目不够使用:" + ImgData.Count);
                            }
                            ImageData.Using = true;
                        }
                        isFindImage = false;
                        for (int j = 0; j < 20; j++)
                        {
                            if (file.Exists || i == 19)
                            {
                                isFindImage = true;
                                if (HW.Instance.systemParam.SaveImageFormat != ImageFormat.raw)
                                {
                                    try
                                    {
                                        HObject image;
                                        HOperatorSet.ReadImage(out image, imagePath);
                                        ImageDataConvert imageData = new ImageDataConvert(row, col, positionrow, positioncol, image, cameraID, i, 99, imagePath, cassetID, waferID, RecipeName, station);
                                        ImageDataConvertList.Add(imageData);
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error("辅机读图失败::" + ex.Message + "::请检测转码参数设置是否正确,图像数据是否为空_" + imagePath);
                                    }
                                 
                                }
                                else
                                {
                                    int nLength = 0;
                                    string errMsg = string.Empty;
                                    try
                                    {
                                        if (ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref ImageData.bytes, ref nLength, imagePath, out errMsg))
                                        {

                                            ImageData.DataLength = nLength;
                                            ImageData.Height = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeight;
                                            ImageData.Width = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidth;
                                            ImageData.Using = true;

                                            ImageDataConvert imageData = new ImageDataConvert(row, col, positionrow, positioncol, ImageData, cameraID, i, 99, imagePath, cassetID, waferID, RecipeName, station,-1);
                                            ImageDataConvertList.Add(imageData);
                                        }
                                        else
                                        {
                                            continue;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error("辅机读图失败::" + ex.Message + "::请检测转码参数设置是否正确,图像数据是否为空_" + imagePath);
                                    }
                                }
                                break;
                            }
                            else
                            {
                                file.Refresh();
                                Log.Error("文件路径不存在请检查路径:" + imagePath);
                            }
                            Thread.Sleep(100);
                        }
                        if (!isFindImage)
                        {
                            try
                            {
                                if (Directory.EnumerateFiles(dirPath, filename).Any())
                                {
                                    if (HW.Instance.systemParam.SaveImageFormat != ImageFormat.raw)
                                    {
                                        try
                                        {
                                            HObject image;
                                            HOperatorSet.ReadImage(out image, imagePath);
                                            ImageDataConvert imageData = new ImageDataConvert(row, col, positionrow, positioncol, image, cameraID, i, 99, imagePath, cassetID, waferID, RecipeName, station);
                                            ImageDataConvertList.Add(imageData);
                                        }
                                        catch (Exception ex)
                                        {
                                            Log.Error("辅机读图失败::" + ex.Message + "::请检测转码参数设置是否正确,图像数据是否为空_" + imagePath);
                                        }

                                    }
                                    else
                                    {

                                        int nLength = 0;
                                        string errMsg = string.Empty;
                                        try
                                        {
                                            //跳过判断文件存在
                                            if (ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref ImageData.bytes, ref nLength, imagePath, out errMsg,true))
                                            {

                                                ImageData.DataLength = nLength;
                                                ImageData.Height = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeight;
                                                ImageData.Width = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidth;
                                                ImageData.Using = true;

                                                ImageDataConvert imageData = new ImageDataConvert(row, col, positionrow, positioncol, ImageData, cameraID, i, 99, imagePath, cassetID, waferID, RecipeName, station,-1);
                                                ImageDataConvertList.Add(imageData);
                                            }
                                            else
                                            {
                                                continue;
                                            }


                                        }
                                        catch (Exception ex)
                                        {
                                            Log.Error("辅机读图失败::" + ex.Message + "::请检测转码参数设置是否正确,图像数据是否为空_" + imagePath);
                                        }
                                    }
                                } 
                            }
                            catch (Exception)
                            {
                                Log.Error("多次判断后文件不存在!!" + imagePath);
                            }
                        }
                    }

                    while (DataCenter.ImageDataListQueue.Count > 10)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }
                    if (cameraID == 0)
                    {
                        DataCenter.ImageDataListQueue.Enqueue(ImageDataConvertList);
                    }


                    if (HW.Instance.debugParam.isShowReadImageTime)
                    {
                        DateTime dt_end = DateTime.Now;
                        Log.Info("读图时间:" + (dt_end - dt_start).TotalMilliseconds + "读图路径:" + strDebugPath + "|未读数目:" + imageInfos.Count + "|待检数目:" + DataCenter.ImageDataListQueue.Count);
                    }
                }
                else
                {
                    Log.Error("辅机读图失败::长度不符合" + chars.Length + "|" + filePath);
                }
            
            }
            catch(Exception ex)
            {
                Log.Error("辅机读图失败::" + ex.ToString());
            }           
            //});
        }
  
        /// <summary>
        /// 获得已使用的物理内存的大小，单位 (MByte)，如果获取失败，返回 -1.
        /// </summary>
        /// <returns></returns>
        public double GetTotalPhysicalMemory()
        {
            double capacity = 0;
            try
            {
                foreach (ManagementObject mo1 in new ManagementClass("Win32_PhysicalMemory").GetInstances())
                    capacity += long.Parse(mo1.Properties["Capacity"].Value.ToString());
            }
            catch (Exception ex)
            {
                capacity = -1;
                Console.WriteLine(ex.Message);
            }

            capacity = capacity / 1024.0 / 1024;

            return capacity;
        }
    
        
        /// <summary>
        /// 配方文件移动
        /// </summary>
        /// <param name="recipeName"></param>
        /// <returns></returns>
        private bool MoveRecipeFile(string recipeName)
        {
            try
            {
                return false; //不使用
                //指定配方文件的中继路径在哪
                string path = HW.Instance.systemParam.ResultPath;

                //判断配方文件夹是否存在
                if (Directory.Exists(path))
                {
                    DirectoryInfo directoryInfo = new DirectoryInfo(path);
                    DirectoryInfo[] directoryInfos = directoryInfo.GetDirectories();
                    foreach (DirectoryInfo item in directoryInfos)
                    {
                        if (item.Name.Split('&').First().Equals("Product"))
                        {
                            //检测档内的所有文件路径信息
                            List<string> list_ProductFiles = new List<string>();
                            //检测档内文件夹路径信息
                            List<string> list_ProductDirPath = new List<string>();

                            PublicFuctionMeth.DirectorOperator.GetFile(item.FullName, ref list_ProductFiles, ref list_ProductDirPath, item.FullName);

                            string transPath = HW.Instance.RecipeParam.RecipeParamPath;
                            string mes = "";
                            PublicFuctionMeth.DirectorOperator.CopyFileToSub(list_ProductFiles, list_ProductDirPath, transPath, recipeName, item.FullName, out mes);
                        }
                        else if (item.Name.Split('&').First().Equals("Solution"))
                        {
                            //方案档内的所有文件信息
                            List<string> list_SolutionFiles = new List<string>();
                            //方案档内的文件夹路径信息
                            List<string> list_SolutionDirPath = new List<string>();

                            PublicFuctionMeth.DirectorOperator.GetFile(item.FullName, ref list_SolutionFiles, ref list_SolutionDirPath, item.FullName);
                            string transPath = HW.Instance.RecipeParam.RecipeParamPath;
                            string mes = "";
                            PublicFuctionMeth.DirectorOperator.CopyFileToSub(list_SolutionFiles, list_SolutionDirPath, transPath, recipeName, item.FullName, out mes);
                        }

                    }
                    Log.Info("已将配方文件从" + path + "移至目标配方位置:" + recipeName);
                    return true;
                }
                else
                {
                    Log.Info("未找到配方路径" + path);
                    return false;
                }
            }
            catch(Exception ex)
            {
                Log.Error("移动文件异常" + ex.ToString());
                return false;
            }

        }
    }
}
