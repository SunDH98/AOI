using DataStructure;
using InspectDataSummary;
using LogNetD;
using NetWorkHelper.TCP;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using WaferDisp;

namespace OutLineResultManager
{

    public enum WaferResultStatue
    {
        未匹配ID,
        离线合档中,

        文件夹缺失,
        文件缺失,
        ID匹配失败,
        料片无法获取,

        ID已被占用,
        过渡ID不存在,

        离线合档成功,
        离线合档失败,

        正在上传中,

        //下方代表一切准备完成，可以进行上传
        ID匹配,
        等待上传,
        上传失败,
        可上传,
        已上传
    }
    public enum OutlineCombineType
    {
        直接合档,
        指定偏移合档
    }
    public enum CassetInspectStatue
    {
        完成 = 1,
        数目未完成,
        检测数量完成状态不符,
        异常,
        完成数目已超过,
        量测数目未完成,
        检测良率NG,
        检测结果存在NG,
    }


    public class OutLineResultHelper
    {
        #region 事件
        public Action<string> A_NewCasset;
        public Action<string, bool> A_WaferFinish;
        #endregion
        #region LOG

        #endregion
        #region TCP
        ///// <summary>
        ///// TCP客户端
        ///// </summary>
        //public ITcpClient TcpClient;
        #endregion
        #region 触发属性
        public bool IsInitFinish { get; set; }
        #endregion

        public string ParamFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\OutLineResultHelperParam.xml";
        public string ParamFileDir = AppDomain.CurrentDomain.BaseDirectory;
        public string ParamFileName = "OutLineResultHelperParam.xml";
        public string RecipeName = "";
        public OutLineResultHelperParam ResultHelperParam = new OutLineResultHelperParam();

        public OutLineResultHelper()
        {
            Init();

            task_CryNgImgLoad = new Task(new Action(() => UploadWaferData(cancellationToken.Token)), cancellationToken.Token,TaskCreationOptions.LongRunning);
            task_CryNgImgLoad.Start();
        }

        public OutLineResultHelper(string paramFileDir, string recipeName)
        {
            ParamFilePath = paramFileDir + "\\" + ParamFileName;
            ParamFileDir = paramFileDir;

            this.RecipeName = recipeName;
            ReadParam();
        }

        void Init()
        {
            if (ReadParam())
            {
                IsInitFinish = true;
                //开始监听
                ResultHelperParam.TcpClient.OnRecevice += TcpClient_OnRecevice; ;
                ResultHelperParam.TcpClient.StartConnect();

                ResultHelperParam.CombinesTcpClient.OnRecevice += CombinesTcpClient_OnRecevice;
                ResultHelperParam.CombinesTcpClient.StartConnect();
            }
            else
            {
                IsInitFinish = false;
            }


        }

        private void CombinesTcpClient_OnRecevice(object sender, NetWorkHelper.ICommond.TcpClientReceviceEventArgs e)
        {
            Log.Error("Socket:接受方法未实现");
        }

        private void TcpClient_OnRecevice(object sender, NetWorkHelper.ICommond.TcpClientReceviceEventArgs e)
        {
            string data = Encoding.Default.GetString(e.Data);
            try
            {
                Log.Info("Rev:" + data);
                //检测格式为Function_1_5_0_1
             
                string[] mes = data.Split('$');
                for (int i = 0; i < mes.Count(); i++)
                {
                    if (mes[i] == "")
                    {
                        return;
                    }
                    else if (mes[i].Contains("NewCasset&"))
                    {
                        if (A_NewCasset != null)
                        {
                            A_NewCasset(mes[i].Split('&').Last());
                        }
                    }
                    else if (mes[i].Contains("WaferFinish&"))
                    {
                        if (A_WaferFinish != null)
                        {
                            A_WaferFinish(mes[i].Split('&').Last(), true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("Socket:接受信息异常" + ex.ToString());
            }
        }




        #region 上传料片文件相关
        /// <summary>
        /// 要上传的料片
        /// </summary>
        ConcurrentQueue<CassetData.WaferData> waitUploadWafer = new ConcurrentQueue<CassetData.WaferData>();
        /// <summary>
        /// 要上传的整批Casset
        /// </summary>
        ConcurrentQueue<CassetData> waitUploadCasset = new ConcurrentQueue<CassetData>();
        Task task_CryNgImgLoad;
        CancellationTokenSource cancellationToken = new CancellationTokenSource();

        public void AddUploadWafer(CassetData.WaferData wafer)
        {
            if (!waitUploadWafer.Contains(wafer))
            {
                wafer.Statue = WaferResultStatue.等待上传;
                waitUploadWafer.Enqueue(wafer);
                Log.Info(wafer.FinalWaferID + "已加入上传线程");
            }
            else
            {
                Log.Info(wafer.FinalWaferID+"已在上传队列中");
            }
        }
        public void AddUploadCasset(CassetData casset)
        {
            if (waitUploadCasset.Contains(casset))
            {
                waitUploadCasset.Enqueue(casset);
            }
        }
        public bool UploadFileWithZIP(string dataOriPath, string filePath, string uploadPath)
        {
            try
            {
                Log.Info("开始上传文件:" + filePath);



                Log.Info("文件准备中:" + filePath);
                try
                {
                    string name = Path.GetFileName(filePath);
                    // 创建或覆盖ZIP文件并添加源文件
                    using (ZipArchive zip = ZipFile.Open(dataOriPath + "\\Back.zip", ZipArchiveMode.Create))
                    {
                        zip.CreateEntryFromFile(filePath, name);
                    }

                    Log.Info("文件准备完成准备完成:" + filePath);
                }
                catch (Exception ex)
                {
                    Log.Error("准备文件异常" + filePath + ex.Message);
                    if (File.Exists(dataOriPath + "\\Back.zip"))
                    {
                        File.Delete(dataOriPath + "\\Back.zip");
                    }

                    return false;
                }


                int count = 1;
                Log.Info("文件开始上传:" + count + "|||" + filePath);

                count++;
                if (count < 3)
                {
                    try
                    {
                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }

                        File.Copy(dataOriPath + "\\Back.zip", uploadPath + "\\Back.zip");
                        ZipFile.ExtractToDirectory(uploadPath + "\\Back.zip", uploadPath);

                        if (File.Exists(uploadPath + "\\Back.zip"))
                        {
                            File.Delete(uploadPath + "\\Back.zip");
                        }
                        if (File.Exists(dataOriPath + "\\Back.zip"))
                        {
                            File.Delete(dataOriPath + "\\Back.zip");
                        }
                    }
                    catch (Exception ex)
                    {
                        if (File.Exists(uploadPath + "\\Back.zip"))
                        {
                            File.Delete(uploadPath + "\\Back.zip");
                        }
                        if (File.Exists(dataOriPath + "\\Back.zip"))
                        {
                            File.Delete(dataOriPath + "\\Back.zip");
                        }

                        Log.Error("文件上传失败:" + filePath);
                        Log.Error(ex.Message);
                    }
                    Log.Info("文件结束上传:" + filePath);
                }
                else
                {
                    Log.Error("文件多次上传失败" + filePath);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                Log.Error("压缩文件上传异常" + ex.Message);
                Log.Exception(ex);
                return false;
            }

        }
        public void UploadWaferData(CancellationToken token)
        {
            Log.Info("开启料片文件上传线程");
            
            CassetData.WaferData UpWaferData;
            CassetData UpCassetData;
            try
            {
                while (!token.IsCancellationRequested)
                {
                    if (waitUploadWafer.TryDequeue(out UpWaferData))
                    {
                        try
                        {
                            UpWaferData.Statue = WaferResultStatue.正在上传中;
                            Log.Info("开始上传料片文件:" + UpWaferData.CassetID + "$" + UpWaferData.WaferStation + "||ID:" + UpWaferData.FinalWaferID);

                            if (UploadSingleFile(UpWaferData, false))
                            {
                                UpWaferData.Statue = WaferResultStatue.已上传;
                                Log.Info("料片上传成功" + UpWaferData.FinalWaferID);

                              
                                string UpLoadMes = "WaferUpLoad" + "," + UpWaferData.CassetNO + "," + UpWaferData.CassetID + ","
                                + UpWaferData.LayerNO + "," + UpWaferData.OCRWaferID + "," + UpWaferData.FinalWaferID + "," +
                                UpWaferData.ResultData + "," + UpWaferData.Statue;
                                ResultHelperParam.TcpClient.SendData(UpLoadMes, Encoding.Default);
                                Thread.Sleep(500);
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error("上传数据文件线程异常:" + UpWaferData.FinalWaferID + "__" + ex.Message);
                            Log.Exception(ex);
                        }
                    }

                    if (waitUploadCasset.TryDequeue(out UpCassetData))
                    {
                        #region 整批料盒文件上传
                        waitUploadCasset.TryDequeue(out UpCassetData);
                        try
                        {
                            try
                            {
                                CassetData.WaferData waferData = UpCassetData.waferDatas.FirstOrDefault();
                                PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
                                if (waferData != null)
                                {
                                    if (UploadAllFile(UpCassetData, false))
                                    {
                                        if (UpCassetData.SubCassetDatas.Count > 0)
                                        {
                                            foreach (var item in UpCassetData.SubCassetDatas)
                                            {
                                                if (!UploadAllFile(item))
                                                {
                                                    Log.Info("多批次子批上传失败:" + item.CassetName);
                                                    continue;
                                                }
                                            }
                                        }


                                        string mes = "";
                                        if (PublicFuctionMeth.UpLoadDataFileParam.Load(UpCassetData.waferDatas.First().RecipeParamModelFilePath, out upLoadDataFileParam, out mes))
                                        {
                                            #region 启用出站写入文件
                                            if (upLoadDataFileParam.WriteFileToOutStation)
                                            {
                                                Thread.Sleep(upLoadDataFileParam.OutFileDelay * 1000);
                                                try
                                                {
                                                    if (waferData != null)
                                                    {
                                                        if (!Directory.Exists(upLoadDataFileParam.WriteFileToOutStationPath))
                                                        {
                                                            Directory.CreateDirectory(upLoadDataFileParam.WriteFileToOutStationPath);
                                                        }
                                                        string fileName = waferData.CassetID + ".txt";
                                                        using (StreamWriter sw = new StreamWriter(upLoadDataFileParam.WriteFileToOutStationPath + "\\" + fileName, false, Encoding.Default))
                                                        {
                                                            string writeData = "";
                                                            for (int i = 0; i < upLoadDataFileParam.OutFilefileDataTypes.Count; i++)
                                                            {
                                                                switch (upLoadDataFileParam.OutFilefileDataTypes[i])
                                                                {
                                                                    case PublicFuctionMeth.FileDataType.批号:
                                                                        writeData += waferData.CassetID;
                                                                        break;
                                                                    case PublicFuctionMeth.FileDataType.站点:
                                                                        writeData += waferData.WaferStation;
                                                                        break;
                                                                    case PublicFuctionMeth.FileDataType.品名:
                                                                        writeData += waferData.RecipeName;
                                                                        break;
                                                                    case PublicFuctionMeth.FileDataType.机台ID:
                                                                        writeData += waferData.MachineID;
                                                                        break;
                                                                    case PublicFuctionMeth.FileDataType.操作员ID:
                                                                        writeData += waferData.OPID;
                                                                        break;
                                                                    default:
                                                                        break;
                                                                }
                                                                if (i != upLoadDataFileParam.OutFilefileDataTypes.Count - 1)
                                                                {
                                                                    writeData += ",";
                                                                }
                                                            }
                                                            sw.WriteLine(writeData);
                                                            sw.Close();
                                                        }
                                                        Log.Info("上传成功文件写入完成:" + fileName);
                                                    }
                                                }
                                                catch (Exception ex)
                                                {
                                                    Log.Info("上传出站文件异常" + UpCassetData.CassetName);
                                                    Log.Exception(ex);
                                                }

                                            }
                                            #endregion
                                        }
                                        else
                                        {
                                            Log.Error("加载上传参数对象失败,整批上传停止." + waferData.RecipeParamModelFilePath + mes);
                                            continue;
                                        }
                                        Log.Info("上传成功" + UpCassetData.CassetName);

                                        if (ResultHelperParam.LotErrorNoEnter)
                                        {
                                            bool isNG = false;
                                            foreach (CassetData.WaferData item in UpCassetData.waferDatas)
                                            {
                                                if (item.InspectResult == "NG")
                                                {
                                                    isNG = true;
                                                    Log.Info(item.FinalWaferID + "检测结果NG,不进行下机操作");
                                                    break;
                                                }
                                            }
                                            if (isNG == false)
                                            {
                                                string UpLoadMes = "LotFinish" + "," + waferData.CassetNO + "," + waferData.CassetID + "," + waferData.LayerNO + "," + waferData.OCRWaferID + "," + waferData.FinalWaferID + "," + waferData.ResultData + "," + waferData.Statue;
                                                ResultHelperParam.TcpClient.SendData(UpLoadMes, Encoding.Default);
                                            }
                                        }
                                        else
                                        {
                                            string UpLoadMes = "";
                                            foreach (CassetData.WaferData waferItem in UpCassetData.waferDatas)
                                            {
                                                if (waferItem.Statue == WaferResultStatue.已上传)
                                                {
                                                    Log.Info("上传成功" + waferItem.LaserWaferID);
                                                    UpLoadMes = "WaferUpLoad" + "," + waferItem.CassetNO + "," + waferItem.CassetID + ","
                                                    + waferItem.LayerNO + "," + waferItem.OCRWaferID + "," + waferItem.FinalWaferID + "," +
                                                            waferItem.ResultData + "," + waferItem.Statue;
                                                    ResultHelperParam.TcpClient.SendData(UpLoadMes, Encoding.Default);
                                                }
                                            }
                                            UpLoadMes = "LotFinish" + "," + waferData.CassetNO + "," + waferData.CassetID + "," + waferData.LayerNO + "," + waferData.OCRWaferID + "," + waferData.FinalWaferID + "," + waferData.ResultData + "," + waferData.Statue;
                                            ResultHelperParam.TcpClient.SendData(UpLoadMes, Encoding.Default);
                                        }
                                        if (upLoadDataFileParam.UseCombinesControl)//开启多档合通知
                                        {
                                            string stationMes = "";
                                            for (int i = 0; i < upLoadDataFileParam.combineStationMes.Count; i++)
                                            {
                                                stationMes += upLoadDataFileParam.combineStationMes[i].StationName;
                                                if (i != upLoadDataFileParam.combineStationMes.Count - 1)
                                                {
                                                    stationMes += "$";
                                                }
                                            }
                                            foreach (var item in UpCassetData.waferDatas)
                                            {
                                                Thread.Sleep(upLoadDataFileParam.StartDelay * 1000);
                                                string SendMes = waferData.FinalWaferID + "#" + stationMes;
                                                if (ResultHelperParam.CombinesTcpClient != null)
                                                {
                                                    ResultHelperParam.CombinesTcpClient.SendData(SendMes, Encoding.Default);
                                                }

                                            }

                                        }

                                        continue;
                                    }
                                    else
                                    {
                                        Log.Info("上传失败" + UpCassetData.CassetName);
                                        continue;
                                    }
                                }

                            }
                            catch (Exception ex)
                            {
                                Log.Info("上传批次文件异常" + UpCassetData.CassetName);
                                Log.Exception(ex);
                                continue;
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error("上传料盒数据文件线程异常:" + UpCassetData.CassetName + "$" + UpCassetData.Station + "__" + ex.Message);
                            Log.Exception(ex);
                        }

                        #endregion
                    }

                    Thread.Sleep(1000);
                }
                Log.Error("关闭料片文件上传线程");
            }
            catch (Exception ex)
            {
                Log.Error("料片文件上传线程异常关闭:"+ex.Message);
                Log.Exception(ex);
            }
      
          
        }

        public bool UploadSingleFile(CassetData.WaferData waferData, bool isShowBoxTips = false)
        {
            try
            {
                PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
                string mes = "";
                List<PublicFuctionMeth.UpLoadDataFileParam.NeedFile> needFiles = new List<PublicFuctionMeth.UpLoadDataFileParam.NeedFile>();
                if (!PublicFuctionMeth.UpLoadDataFileParam.Load(waferData.RecipeParamModelFilePath, out upLoadDataFileParam, out mes))
                {
                    Log.Error("加载上传参数文件异常,请检查对应模板得设置" + waferData.RecipeParamModelFilePath + mes);
                    return false;
                }
       
                RecipeLibrary.RecipeData recipeTemp = RecipeLibrary.RecipeData.LoadItemRecipeData(ResultHelperParam.RecipeParamFilePath + "\\", waferData.RecipeName);
                if (recipeTemp!=null)
                {
                    if (recipeTemp.uploadPathCol.UploadDataFileFollowRecipe)
                    {
                        needFiles = recipeTemp.uploadPathCol.NeedFiles;
                    }
                    else
                    {
                        needFiles = upLoadDataFileParam.NeedFiles;
                    }
                    #region 上传流程
                    string fileDir = ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\";
                    if (IsFileComplete(fileDir, waferData,needFiles))
                    {
                        DirectoryInfo directoryInfo = new DirectoryInfo(fileDir);
                        FileInfo[] fileInfos = directoryInfo.GetFiles();
                        List<PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.UnUploadFile> UnUploadFiles = new List<PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.UnUploadFile>();
                        bool IsOK = true;
                        JudgeReportState(waferData, fileDir, ref UnUploadFiles, out IsOK);
                        bool bStillShow = true;
                        bool bUploadState = true;
                        bool ret = false;
                        foreach (PublicFuctionMeth.UpLoadDataFileParam.NeedFile item in needFiles)
                        {
                            if (item.NeedUpload)
                            {
                                FileInfo fileInfo = fileInfos.Cast<FileInfo>().FirstOrDefault(s => s.Name.Contains(item.FileFlag));
                                #region 增加报表卡控项-20220725-JKL
                                //增加报表卡控项                      
                                if (IsOK == false && ResultHelperParam.IsJudgeUnUpload == true)
                                {
                                    PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.UnUploadFile unUploadFile = UnUploadFiles.Find(s => s.fileFlag.Contains(item.FileFlag));
                                    if (unUploadFile != null)
                                    {
                                        if (isShowBoxTips == true)
                                        {
                                            if (bStillShow == true)
                                            {
                                                System.Windows.Forms.DialogResult dialogResult = System.Windows.Forms.MessageBox.Show("报表卡控值超限,是否上传指定文件", "报表数据提示", System.Windows.Forms.MessageBoxButtons.YesNo);
                                                if (dialogResult == System.Windows.Forms.DialogResult.Yes)
                                                {
                                                    Log.Info("报表数据卡控异常:" + item.FileType.ToString() + "正常上抛");
                                                    bUploadState = true;
                                                    bStillShow = false;
                                                }
                                                else
                                                {
                                                    Log.Info("报表数据卡控异常:" + item.FileType.ToString() + "不上抛");
                                                    bUploadState = false;
                                                    bStillShow = false;
                                                    continue;//这个文件不上抛
                                                }

                                            }
                                            else
                                            {
                                                if (bUploadState == true)
                                                {
                                                    Log.Info("报表数据卡控异常:" + item.FileType.ToString() + "正常上抛");
                                                }
                                                else
                                                {
                                                    Log.Info("报表数据卡控异常:" + item.FileType.ToString() + "不上抛");
                                                    continue;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            Log.Info("报表数据卡控异常:" + item.FileType.ToString() + "不上抛");
                                            continue;//这个文件不上抛
                                        }
                                    }
                                }
                                #endregion  
                                if (fileInfo != null)
                                {
                                    switch (item.FileType)
                                    {
                                        case PublicFuctionMeth.FileType.Report:
                                            UploadReport(fileInfo, item, waferData);
                                            break;
                                        case PublicFuctionMeth.FileType.Probe:
                                            ret = ret & UploadProbe(fileInfo, item, waferData);
                                            break;
                                        case PublicFuctionMeth.FileType.AOIMapImg:
                                            UploadMapImg(fileInfo, item, waferData);
                                            break;
                                        case PublicFuctionMeth.FileType.CombineMapImg:
                                            UploadMapImg(fileInfo, item, waferData);
                                            break;
                                        case PublicFuctionMeth.FileType.OCRImg:
                                            break;
                                        case PublicFuctionMeth.FileType.Measure:
                                            UploadMeasureReport(fileInfo, item, waferData);
                                            break;
                                        case PublicFuctionMeth.FileType.MeasureReoprt:
                                            UploadMeasureReport(fileInfo, item, waferData);
                                            break;
                                        default:
                                            break;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        Log.Error("上传参数文件不齐全,上传失败" + waferData.FinalWaferID);
                        return false;
                    }
                    Log.Info(waferData.FinalWaferID+"-文件类数据上传完成");
                    string uploadPath = "";
                    bool IsUplaodNGimg = false;
                    if (recipeTemp.uploadPathCol.UploadNGImageFollowRecipe)
                    {
                        uploadPath = recipeTemp.uploadPathCol.UploadNGCryImgPath + "\\" + waferData.FinalWaferID + "\\";
                        IsUplaodNGimg = recipeTemp.uploadPathCol.isUploadImage;
                    }
                    else
                    {
                        uploadPath = upLoadDataFileParam.UploadNGCryImgPath + "\\" + waferData.FinalWaferID + "\\";
                        IsUplaodNGimg = upLoadDataFileParam.IsUploadNGCryImg;

                    }
                    if (IsUplaodNGimg)
                    {
                        string dataPath = ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID;
                        string oriNgPath = ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\CryNGImg";
                        if (Directory.Exists(oriNgPath))
                        {
                            try
                            {
                                Log.Info("开始上传NG晶粒小图:" + waferData.FinalWaferID);
                                DirectoryInfo directoryInfo = new DirectoryInfo(oriNgPath);
                                if (!Directory.Exists(uploadPath))
                                {
                                    Directory.CreateDirectory(uploadPath);
                                }

                                switch (upLoadDataFileParam.mUploadNGCryType)
                                {
                                    case PublicFuctionMeth.UpLoadDataFileParam.UploadNGCryType.常规上传:
                                        {
                                            UploadNGImage(waferData, oriNgPath, uploadPath);
                                        }
                                        break;
                                    case PublicFuctionMeth.UpLoadDataFileParam.UploadNGCryType.压缩上传:
                                        {
                                            UploadNGImageWithZIP(waferData, oriNgPath, dataPath, uploadPath);
                                        }
                                        break;
                                    case PublicFuctionMeth.UpLoadDataFileParam.UploadNGCryType.并行上传:
                                        {
                                            UploadNGImageInParallel(waferData, oriNgPath, uploadPath);
                                        }
                                        break;
                                    default:
                                        break;
                                }

                            }
                            catch (Exception ex)
                            {
                                Log.Error("上传NG晶粒小图异常");
                                Log.Exception(ex);
                            }
                        }
                    }
                    return true;
                    #endregion
                }
                else
                {
                    Log.Error("加载配方对象失败:" + waferData.RecipeName);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Error("上传单个文件异常" + waferData.CassetID + "_" + waferData.FinalWaferID);
                Log.Exception(ex);
                return false;

            }
        }

        public void UploadNGImageWithZIP(CassetData.WaferData waferData ,string oriNgPath,string dataPath,string uploadPath)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(oriNgPath);
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }
            Log.Info("NG晶粒小图准备中:" + waferData.FinalWaferID);
            bool isDeleteError = false;
            try
            {
                if (File.Exists(dataPath + "\\BackCryNGImg.zip"))
                {
                    File.Delete(dataPath + "\\BackCryNGImg.zip");
                }
                ZipFile.CreateFromDirectory(oriNgPath, dataPath + "\\BackCryNGImg.zip", CompressionLevel.Optimal, false);
                Log.Info("NG晶粒小图准备完成:" + waferData.FinalWaferID);
            }
            catch (Exception ex)
            {
                Log.Error("准备NG小图异常" + ex.Message);
                if (File.Exists(dataPath + "\\BackCryNGImg.zip"))
                {
                    File.Delete(dataPath + "\\BackCryNGImg.zip");
                }
                isDeleteError = true;
            }
            if (isDeleteError)
            {
                Log.Debug("压缩NG小图失败,进行常规上传!!");
                UploadNGImage(waferData, oriNgPath, uploadPath);
            }
            else
            {
                int count = 1;
                Log.Info("NG晶粒小图开始上传:" + count + "|||" + waferData.FinalWaferID);
                count++;
                if (count < 3)
                {
                    try
                    {
                        if (Directory.Exists(uploadPath))
                        {
                            Directory.Delete(uploadPath, true);
                        }
                        Directory.CreateDirectory(uploadPath);

                        File.Copy(dataPath + "\\BackCryNGImg.zip", uploadPath + "\\BackCryNGImg.zip");
                        Log.Info("NG晶粒小图文件已上传至:" + uploadPath);
                        ZipFile.ExtractToDirectory(uploadPath + "\\BackCryNGImg.zip", uploadPath);
                        Log.Info("NG晶粒小图文件已上传完成,开始删除缓存文件");
                        if (File.Exists(uploadPath + "\\BackCryNGImg.zip"))
                        {
                            File.Delete(uploadPath + "\\BackCryNGImg.zip");
                        }
                        if (File.Exists(dataPath + "\\BackCryNGImg.zip"))
                        {
                            File.Delete(dataPath + "\\BackCryNGImg.zip");
                        }
                    }
                    catch (Exception ex)
                    {
                        if (Directory.Exists(uploadPath))
                        {
                            Directory.Delete(uploadPath, true);
                        }
                        Log.Error("NG晶粒小图上传失败:" + waferData.FinalWaferID);
                        Log.Error(ex.Message);
                    }
                    Log.Info("NG晶粒小图结束上传:" + waferData.FinalWaferID);
                }
                else
                {
                    Log.Error("多次上传NG小图失败" + waferData.FinalWaferID);
                }
            }
        }

        public void UploadNGImage(CassetData.WaferData waferData, string oriNgPath, string uploadPath)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(oriNgPath);
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }
            Log.Info("开始上传NG晶粒小图:" + waferData.FinalWaferID);

            string fileName = "";
            int num = 0;
            FileInfo[] files = directoryInfo.GetFiles();

            foreach (FileInfo item in files)
            {
                fileName = item.Name;
                item.CopyTo(uploadPath + "\\" + fileName, true);
                num++;
            }
            Log.Info("上传NG晶粒小图结束:" + waferData.FinalWaferID + "_数目:" + num);
        }
        public void UploadNGImageInParallel(CassetData.WaferData waferData,string sourcePath, string uploadPath)
        {
            Log.Info("开始上传NG晶粒小图:" + waferData.FinalWaferID);
            PublicFuctionMeth.FileOperatorHelper.CopyFilesInParallel(sourcePath, uploadPath, out string mes);
            Log.Info("上传NG晶粒小图结束:" + waferData.FinalWaferID);
        }

        public bool UploadNGSingleFile(CassetData.WaferData waferData)
        {
            try
            {
                PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
                string mes = "";
                if (PublicFuctionMeth.UpLoadDataFileParam.Load(waferData.RecipeParamModelFilePath, out upLoadDataFileParam, out mes))
                {
                    string fileDir = ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\";
                    if (IsFileComplete(fileDir, waferData, upLoadDataFileParam.NeedFiles))
                    {
                        DirectoryInfo directoryInfo = new DirectoryInfo(fileDir);
                        FileInfo[] fileInfos = directoryInfo.GetFiles();

                        foreach (PublicFuctionMeth.UpLoadDataFileParam.NeedFile item in upLoadDataFileParam.NGNeedFiles)
                        {
                            if (item.NeedUpload)
                            {
                                FileInfo fileInfo = fileInfos.Cast<FileInfo>().FirstOrDefault(s => s.Name.Contains(item.FileFlag));
                                if (fileInfo != null)
                                {
                                    switch (item.FileType)
                                    {
                                        case PublicFuctionMeth.FileType.Report:
                                            UploadReport(fileInfo, item, waferData);
                                            break;
                                        case PublicFuctionMeth.FileType.Probe:
                                            UploadProbe(fileInfo, item, waferData);
                                            break;
                                        case PublicFuctionMeth.FileType.AOIMapImg:
                                            UploadMapImg(fileInfo, item, waferData);
                                            break;
                                        case PublicFuctionMeth.FileType.CombineMapImg:
                                            UploadMapImg(fileInfo, item, waferData);
                                            break;
                                        case PublicFuctionMeth.FileType.OCRImg:
                                            break;
                                        case PublicFuctionMeth.FileType.Measure:
                                            UploadMeasureReport(fileInfo, item, waferData);
                                            break;
                                        case PublicFuctionMeth.FileType.MeasureReoprt:
                                            UploadMeasureReport(fileInfo, item, waferData);
                                            break;
                                        default:
                                            break;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        return false;
                    }
                    return true;
                }
                else
                {
                    Log.Error("加载上传参数文件异常,上传失败" + waferData.RecipeParamModelFilePath + mes);
                    return false;
                }

            }
            catch (Exception ex)
            {
                Log.Error("上传单个文件异常" + waferData.CassetID + "_" + waferData.FinalWaferID);
                Log.Exception(ex);
                return false;

            }
        }

        public bool UploadAllFile(CassetData cassetData, bool isShowBoxTips = false)
        {
            try
            {
                string station = cassetData.waferDatas.First().WaferStation;
                string OriPath = ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "$" + station + "\\";
                DirectoryInfo directoryInfo = new DirectoryInfo(OriPath);

                #region 整体上传把已有的Same文件进行删除
                FileInfo[] fileInfos = directoryInfo.GetFiles();
                foreach (var item in fileInfos)
                {
                    if (item.Name.Contains("#SameFile"))
                    {
                        item.Delete();
                        Log.Info("删除整批数据文件:" + item.Name);
                    }
                }
                #endregion

                if (directoryInfo.GetDirectories().Length == cassetData.waferDatas.Count)
                {
                    foreach (CassetData.WaferData item in cassetData.waferDatas)
                    {
                        string waferPath = OriPath + "\\" + item.FinalWaferID;
                        string mes = "";
                        if (PublicFuctionMeth.UpLoadDataFileParam.Load(item.RecipeParamModelFilePath, out PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam, out mes))
                        {
                            if (!IsFileComplete(waferPath, item, upLoadDataFileParam.NeedFiles))
                            {
                                item.Statue = WaferResultStatue.上传失败;
                                Log.Error(waferPath + "文件缺失");
                                return false;
                            }
                            else
                            {
                                if (!UploadSingleFile(item, isShowBoxTips))
                                {
                                    Log.Error("上传文件失败" + item.FinalWaferID);
                                    return false;
                                }
                                item.Statue = WaferResultStatue.已上传;
                            }
                        }
                        else
                        {
                            Log.Error(mes);
                        }
                    }

                    if (!UploadFileInSame(cassetData))
                    {
                        return false;
                    }
                    return true;
                }
                else
                {
                    Log.Error(cassetData.CassetName + "文件夹数目不正确:" + directoryInfo.GetDirectories().Length + "!=理论数目" + cassetData.waferDatas.Count);
                    return false;
                }


            }
            catch (Exception ex)
            {
                Log.Error("上传所有Wafer异常" + cassetData.CassetName);
                Log.Exception(ex);
                return false;
            }
        }

        public bool UploadFileInSame(CassetData cassetData)
        {
            try
            {
                bool isRecipeSame = true;
                string recipe = cassetData.waferDatas[0].RecipeName;
                string station = cassetData.waferDatas[0].WaferStation;
                foreach (CassetData.WaferData item in cassetData.waferDatas)
                {
                    if (recipe != item.RecipeName)
                    {
                        isRecipeSame = false;
                        break;
                    }
                }
                if (isRecipeSame)
                {
                    PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
                    string mes = "";
                    if (!PublicFuctionMeth.UpLoadDataFileParam.Load(cassetData.waferDatas[0].RecipeParamModelFilePath, out upLoadDataFileParam, out mes))
                    {
                        Log.Error("上传统一文件报表时加载参数对象失败" + cassetData.waferDatas[0].RecipeParamModelFilePath + mes);
                        return false;
                    }
                    foreach (PublicFuctionMeth.UpLoadDataFileParam.NeedFile item in upLoadDataFileParam.NeedFiles)
                    {
                        Encoding encoding = Encoding.Default;
                        switch (item.UploadFileEncodingTypes)
                        {
                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF7:
                                encoding = Encoding.UTF7;
                                break;
                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.BigEndianUnicode:
                                encoding = Encoding.BigEndianUnicode;
                                break;
                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Unicode:
                                encoding = Encoding.Unicode;
                                break;
                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Default:
                                encoding = Encoding.Default;
                                break;
                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.ASCII:
                                encoding = Encoding.ASCII;
                                break;
                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8:
                                encoding = Encoding.UTF8;
                                break;
                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8_BOM:
                                encoding = new UTF8Encoding(true);
                                break;
                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF32:
                                encoding = Encoding.UTF32;
                                break;
                            default:
                                break;
                        }

                        if (item.SaveOnSameFile)
                        {
                            DirectoryInfo dirsInfo = new DirectoryInfo(ResultHelperParam.ResultFileColDir + "\\" + cassetData.CassetName + "$" + station + "\\");
                            FileInfo[] files = dirsInfo.GetFiles();
                            FileInfo fileInfo = files.FirstOrDefault(s => s.Name.Contains("#SameFile" + item.FileFlag + "#"));
                            if (fileInfo != null)
                            {
                                string name = fileInfo.Name.Replace("#SameFile" + item.FileFlag + "#", "");
                                if (item.AppendTofile)
                                {
                                    #region 添加进文件中
                                    string HeadTextdata = "";
                                    List<string> Valuedata = new List<string>();
                                    //读取出文件
                                    using (StreamReader sr = new StreamReader(fileInfo.FullName, encoding))
                                    {
                                        HeadTextdata = sr.ReadLine();//读标题
                                        while (!sr.EndOfStream)
                                        {
                                            string data = sr.ReadLine();
                                            if (data != string.Empty)
                                            {
                                                Valuedata.Add(data);
                                            }
                                        }
                                        sr.Close();
                                    }
                                    foreach (var uploadPath in item.UploadPaths)
                                    {
                                        string path;
                                        if (uploadPath.AddDayTime)
                                        {
                                            path = uploadPath.UploadPath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                        }
                                        else
                                        {
                                            path = uploadPath.UploadPath;
                                        }
                                        if (!Directory.Exists(path))
                                        {
                                            Directory.CreateDirectory(path);
                                        }
                                        if (File.Exists(path + "\\" + name))
                                        {

                                            path = path + DateTime.Now.ToString("yyyymmddhhss") + name;
                                            using (File.Create(path + "\\" + name)) { }
                                            File.Copy(fileInfo.FullName, path + "\\" + name, true);


                                            using (StreamWriter sw = new StreamWriter(path + "\\" + name, true, encoding))
                                            {
                                                foreach (string data in Valuedata)
                                                {
                                                    sw.WriteLine(data);
                                                }
                                                sw.Flush();
                                                sw.Close();
                                            }
                                        }
                                        else
                                        {
                                            //

                                            //  File.Create(path);



                                            using (StreamWriter sw = new StreamWriter(path, true, encoding))
                                            {
                                                sw.WriteLine(HeadTextdata);
                                                foreach (string data in Valuedata)
                                                {
                                                    sw.WriteLine(data);
                                                }
                                                sw.Flush();
                                                sw.Close();
                                            }
                                        }
                                    }

                                    #endregion
                                }
                                else
                                {
                                    #region 直接创建文件
                                    foreach (var uploadPath in item.UploadPaths)
                                    {
                                        string path;
                                        if (uploadPath.AddDayTime)
                                        {
                                            path = uploadPath.UploadPath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                        }
                                        else
                                        {
                                            path = uploadPath.UploadPath;
                                        }
                                        if (!Directory.Exists(path))
                                        {
                                            Directory.CreateDirectory(path);
                                        }

                                        using (File.Create(path + "\\" + name)) { }
                                        File.Copy(fileInfo.FullName, path + "\\" + name, true);
                                    }
                                    #endregion
                                }
                            }
                        }
                    }
                    return true;
                }
                else
                {
                    Log.Error("上传报表至同一文件需要保持配方一致,检测到配方不一致不进行统一文件上传");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Error("数据至同一文件上传时异常");
                Log.Exception(ex);
                return false;
            }
        }
        #region 卡控报表
        public bool JudgeReportState(CassetData.WaferData waferData, string WaferPath, ref List<PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.UnUploadFile> UnUpdateFiles, out bool IsOK)
        {
            IsOK = true;
            if (UnUpdateFiles == null)
            {
                UnUpdateFiles = new List<PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.UnUploadFile>();
            }
            try
            {
                PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
                string mes = "";
                if (!PublicFuctionMeth.UpLoadDataFileParam.Load(waferData.RecipeParamModelFilePath, out upLoadDataFileParam, out mes))
                {
                    Log.Error("卡控报表时加载对象失败" + waferData.RecipeParamModelFilePath + mes);
                    return false;
                }

                DirectoryInfo directoryInfo = new DirectoryInfo(WaferPath);//料片路径
                if (directoryInfo.Exists)
                {
                    FileInfo[] fileInfos = directoryInfo.GetFiles();
                    if (upLoadDataFileParam.IsJudgeReportToUpload)
                    {
                        foreach (PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam item in upLoadDataFileParam.JudgeReportFileParams)
                        {
                            FileInfo fileInfo = fileInfos.Cast<FileInfo>().FirstOrDefault(s => s.Name.Contains(item.JudgeFileFlag));
                            //List<PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.UnUploadFile> UnUpdateFiles
                            bool bState = true;
                            switch (item.JudgeFileType)
                            {
                                case PublicFuctionMeth.FileType.Report:
                                    JudgeReportData(fileInfo, item, ref UnUpdateFiles, out bState);
                                    IsOK &= bState;
                                    break;
                                case PublicFuctionMeth.FileType.Probe:
                                    JudgeReportData(fileInfo, item, ref UnUpdateFiles, out bState);
                                    IsOK &= bState;
                                    break;
                                case PublicFuctionMeth.FileType.AOIMapImg:
                                    break;
                                case PublicFuctionMeth.FileType.OCRImg:
                                    break;
                                case PublicFuctionMeth.FileType.Measure:
                                    JudgeReportData(fileInfo, item, ref UnUpdateFiles, out bState);
                                    IsOK &= bState;
                                    break;
                                case PublicFuctionMeth.FileType.MeasureReoprt:
                                    JudgeReportData(fileInfo, item, ref UnUpdateFiles, out bState);
                                    IsOK &= bState;
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public bool JudgeReportData(FileInfo fileInfo, PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam judgeParam, ref List<PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.UnUploadFile> UnUpdateFiles, out bool isOK, string splitChar = ",")
        {
            isOK = true;
            if (fileInfo == null)
                return true;
            if (UnUpdateFiles == null)
                UnUpdateFiles = new List<PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.UnUploadFile>();
            try
            {
                string HeadTextdata = "";
                List<string> Valuedata = new List<string>();
                //读取出文件
                using (StreamReader sr = new StreamReader(fileInfo.FullName, Encoding.Default))
                {
                    HeadTextdata = sr.ReadLine();//读标题
                    while (!sr.EndOfStream)
                    {
                        Valuedata.Add(sr.ReadLine());
                    }
                    sr.Close();
                }
                List<string> AllReportData = new List<string>();
                if (HeadTextdata != null && HeadTextdata != "")
                {
                    AllReportData.Add(HeadTextdata);
                }
                if (Valuedata != null && Valuedata.Count > 0)
                {
                    AllReportData.AddRange(Valuedata);
                }
                bool JudgeState = true;
                if (judgeParam != null)
                {
                    foreach (PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.JudgeReportData item in judgeParam.JudgeDatas)
                    {
                        int Row = item.Row;
                        int Col = item.Col;

                        if (AllReportData.Count > Row)
                        {

                            if (item.IsAllCol == true)
                            {
                                for (int i = Row; i < AllReportData.Count; i++)
                                {
                                    string[] data = AllReportData[i].Split(splitChar.ToArray());//解析数据
                                    if (data.Length > Col)
                                    {
                                        bool bState = true;//
                                        GetReportDataState(data[Col], item, out bState);
                                        JudgeState &= bState;
                                    }
                                }
                            }
                            else
                            {
                                string[] data = AllReportData[Row].Split(splitChar.ToArray());//解析数据
                                if (data.Length > Col)
                                {
                                    bool bState = true;
                                    GetReportDataState(data[Col], item, out bState);
                                    JudgeState &= bState;
                                }
                            }
                        }
                    }
                    //存在NG状态
                    isOK = JudgeState;
                    if (JudgeState == false)
                    {
                        if (judgeParam.UnUploadFiles.Count > 0)
                        {
                            UnUpdateFiles.AddRange(judgeParam.UnUploadFiles);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public bool GetReportDataState(string data, PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.JudgeReportData judgeReportdata, out bool bState)
        {
            bState = true;
            try
            {
                double dData = 0;
                string isReplaceData = "0";
                bool bret = false;
                switch (judgeReportdata.judgeType)
                {
                    case PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.JudgeType.大于:
                        isReplaceData = System.Text.RegularExpressions.Regex.Replace(data, @"[^0-9.]+", "");
                        bret = double.TryParse(isReplaceData, out dData);
                        if (bret == true)
                        {
                            if (dData > (double)judgeReportdata.JudgeRange)
                            {
                                bState &= false;
                            }
                        }
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.JudgeType.大于等于:
                        isReplaceData = System.Text.RegularExpressions.Regex.Replace(data, @"[^0-9.]+", "");
                        bret = double.TryParse(isReplaceData, out dData);
                        if (bret == true)
                        {
                            if (dData >= (double)judgeReportdata.JudgeRange)
                            {
                                bState &= false;
                            }
                        }
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.JudgeType.小于:
                        isReplaceData = System.Text.RegularExpressions.Regex.Replace(data, @"[^0-9.]+", "");
                        bret = double.TryParse(isReplaceData, out dData);
                        if (bret == true)
                        {
                            if (dData < (double)judgeReportdata.JudgeRange)
                            {
                                bState &= false;
                            }
                        }
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.JudgeType.小于等于:
                        isReplaceData = System.Text.RegularExpressions.Regex.Replace(data, @"[^0-9.]+", "");
                        bret = double.TryParse(isReplaceData, out dData);
                        if (bret == true)
                        {
                            if (dData <= (double)judgeReportdata.JudgeRange)
                            {
                                bState &= false;
                            }
                        }
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.JudgeType.等于:
                        isReplaceData = System.Text.RegularExpressions.Regex.Replace(data, @"[^0-9.]+", "");
                        bret = double.TryParse(isReplaceData, out dData);
                        if (bret == true)
                        {
                            if (dData == (double)judgeReportdata.JudgeRange)
                            {
                                bState &= false;
                            }
                        }
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.JudgeType.字符型包含:
                        bret = data.Contains(judgeReportdata.JudgeChar);
                        if (bret == true)
                        {
                            bState &= false;
                        }
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.JudgeReportFileParam.JudgeType.字符型等于:
                        bret = data.Equals(judgeReportdata.JudgeChar);
                        if (bret == true)
                        {
                            bState &= false;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        #endregion

        #region 上传文件
        private void UploadReport(FileInfo fileInfo, PublicFuctionMeth.UpLoadDataFileParam.NeedFile needFile, CassetData.WaferData waferData)
        {
            #region 报表
            try
            {
                string name = fileInfo.Name.Replace(needFile.FileFlag, "");
                Encoding encoding = Encoding.Default;
                switch (needFile.UploadFileEncodingTypes)
                {
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF7:
                        encoding = Encoding.UTF7;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.BigEndianUnicode:
                        encoding = Encoding.BigEndianUnicode;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Unicode:
                        encoding = Encoding.Unicode;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Default:
                        encoding = Encoding.Default;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.ASCII:
                        encoding = Encoding.ASCII;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8:
                        encoding = Encoding.UTF8;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8_BOM:
                        encoding = new UTF8Encoding(true);
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF32:
                        encoding = Encoding.UTF32;
                        break;
                    default:
                        break;
                }


                if (needFile.SaveOnSameFile)//若要保存一批片子跑完再上,则先保存到一个过渡的文件中
                {
                    string HeadTextdata = "";
                    List<string> Valuedata = new List<string>();
                    using (StreamReader sr = new StreamReader(fileInfo.FullName, Encoding.Default))
                    {
                        HeadTextdata = sr.ReadLine();//读标题
                        while (!sr.EndOfStream)
                        {
                            Valuedata.Add(sr.ReadLine());//数据
                        }

                        sr.Close();
                    }
                    string colfileName = "#SameFile" + needFile.FileFlag + "#" + name;
                    if (File.Exists(ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + colfileName))
                    {
                        // File.Delete(helper.cryDefectReviewHelperParam.ResultColPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + colfileName);
                        // using (File .Create (helper.cryDefectReviewHelperParam.ResultColPath + "\\" + globalWaferInspectMesCol.CassetID + "$" + globalWaferInspectMesCol.Station + "\\" + colfileName)) { }
                        using (StreamWriter sw = new StreamWriter(ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + colfileName, true, encoding))
                        {
                            foreach (string data in Valuedata)
                            {
                                sw.WriteLine(data);
                            }
                            sw.Flush();
                            sw.Close();
                        }
                    }
                    else
                    {

                        using (StreamWriter sw = new StreamWriter(ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + colfileName, true, encoding))
                        {
                            sw.WriteLine(HeadTextdata);
                            foreach (string data in Valuedata)
                            {
                                sw.WriteLine(data);
                            }
                            sw.Flush();
                            sw.Close();
                        }
                    }

                }
                else
                {
                    string HeadTextdata = "";
                    List<string> Valuedata = new List<string>();
                    //读取出文件
                    using (StreamReader sr = new StreamReader(fileInfo.FullName, Encoding.Default))
                    {
                        HeadTextdata = sr.ReadLine();//读标题
                        while (!sr.EndOfStream)
                        {
                            Valuedata.Add(sr.ReadLine());
                        }
                        sr.Close();
                    }
                    if (needFile.AppendTofile)
                    {
                        #region 添加进文件中
                        foreach (var uploadPath in needFile.UploadPaths)
                        {
                            string path;
                            if (uploadPath.AddDayTime)
                            {
                                if (uploadPath.appTypes.Count > 0)
                                {
                                    path = uploadPath.UploadPath + "\\";
                                    foreach (var item in uploadPath.appTypes)
                                    {
                                        switch (item)
                                        {
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.片号:
                                                path += waferData.FinalWaferID + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.站点:
                                                path += waferData.WaferStation + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.品名:
                                                path += waferData.RecipeName + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.批号:
                                                path += waferData.CassetID + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月日:
                                                path += DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月:
                                                path += DateTime.Now.ToString("yyyy-MM") + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.机台号:
                                                path += waferData.MachineID + "\\";
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                                else
                                {
                                    path = uploadPath.UploadPath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                }

                            }
                            else
                            {
                                path = uploadPath.UploadPath;
                            }


                            if (File.Exists(path + "\\" + name))
                            {
                                using (StreamWriter sw = new StreamWriter(path + "\\" + name, true, encoding))
                                {
                                    foreach (string data in Valuedata)
                                    {
                                        sw.WriteLine(data);
                                    }
                                    sw.Flush();
                                    sw.Close();
                                }
                            }
                            else
                            {
                                if (!Directory.Exists(path))
                                {
                                    Directory.CreateDirectory(path);
                                }
                                using (StreamWriter sw = new StreamWriter(path + "\\" + name, true, encoding))
                                {
                                    sw.WriteLine(HeadTextdata);
                                    foreach (string data in Valuedata)
                                    {
                                        sw.WriteLine(data);
                                    }
                                    sw.Flush();
                                    sw.Close();
                                }
                            }
                        }

                        #endregion
                    }
                    else
                    {
                        foreach (var uploadPath in needFile.UploadPaths)
                        {
                            string path;
                            if (uploadPath.AddDayTime)
                            {
                                if (uploadPath.appTypes.Count > 0)
                                {
                                    path = uploadPath.UploadPath + "\\";
                                    foreach (var item in uploadPath.appTypes)
                                    {
                                        switch (item)
                                        {
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.片号:
                                                path += waferData.FinalWaferID + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.站点:
                                                path += waferData.WaferStation + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.品名:
                                                path += waferData.RecipeName + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.批号:
                                                path += waferData.CassetID + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月日:
                                                path += DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月:
                                                path += DateTime.Now.ToString("yyyy-MM") + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.机台号:
                                                path += waferData.MachineID + "\\";
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                                else
                                {
                                    path = uploadPath.UploadPath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                }
                            }
                            else
                            {
                                path = uploadPath.UploadPath;
                            }
                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }
                            //using (File.Create(uploadPath.UploadPath + "\\" + name)) { }
                            //File.Copy(fileInfo.FullName, uploadPath.UploadPath + "\\" + name, true);
                            try
                            {
                                using (StreamWriter sw = new StreamWriter(path + "\\" + name, false, encoding))
                                {
                                    sw.WriteLine(HeadTextdata);
                                    foreach (string data in Valuedata)
                                    {
                                        sw.WriteLine(data);
                                    }
                                    sw.Flush();
                                    sw.Close();
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.Error("上传报表失败:" + needFile.FileFlag + "||Path:" + path + ex.Message);
                            }
                        
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("上传报表文件异常" + fileInfo.FullName);
                Log.Exception(ex);
            }


            #endregion
        }
        private bool UploadProbe(FileInfo fileInfo, PublicFuctionMeth.UpLoadDataFileParam.NeedFile needFile, CassetData.WaferData waferData)
        {
            try
            {
                bool ret = true;
                #region 点测文件
                string name = fileInfo.Name.Replace(needFile.FileFlag, "");


                if (File.Exists(fileInfo.FullName))
                {
                    Encoding encoding = Encoding.Default;
                    switch (needFile.UploadFileEncodingTypes)
                    {
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF7:
                            encoding = Encoding.UTF7;
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.BigEndianUnicode:
                            encoding = Encoding.BigEndianUnicode;
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Unicode:
                            encoding = Encoding.Unicode;
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Default:
                            encoding = Encoding.Default;
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.ASCII:
                            encoding = Encoding.ASCII;
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8:
                            encoding = Encoding.UTF8;
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8_BOM:
                            encoding = new UTF8Encoding(true);
                            break;
                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF32:
                            encoding = Encoding.UTF32;
                            break;
                        default:
                            break;
                    }

                    List<string> Valuedata = new List<string>();
                    //读取出文件
                    using (StreamReader sr = new StreamReader(fileInfo.FullName, Encoding.Default))
                    {
                        while (!sr.EndOfStream)
                        {
                            Valuedata.Add(sr.ReadLine());
                        }
                        sr.Close();
                    }


                    foreach (var uploadPath in needFile.UploadPaths)
                    {
                        string path = "";
                        try
                        {

                            if (uploadPath.AddDayTime)
                            {
                                if (uploadPath.appTypes.Count > 0)
                                {
                                    path = uploadPath.UploadPath + "\\";
                                    foreach (var item in uploadPath.appTypes)
                                    {
                                        switch (item)
                                        {
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.片号:
                                                path += waferData.FinalWaferID + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.站点:
                                                path += waferData.WaferStation + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.品名:
                                                path += waferData.RecipeName + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.批号:
                                                path += waferData.CassetID + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月日:
                                                path += DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月:
                                                path += DateTime.Now.ToString("yyyy-MM") + "\\";
                                                break;
                                            case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.机台号:
                                                path += waferData.MachineID + "\\";
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                }
                                else
                                {
                                    path = uploadPath.UploadPath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                }

                            }
                            else
                            {
                                path = uploadPath.UploadPath;
                            }

                            if (!Directory.Exists(path))
                            {
                                Directory.CreateDirectory(path);
                            }

                            using (StreamWriter sw = new StreamWriter(fileInfo.Directory + "\\" + name, false, encoding))
                            {
                                foreach (string data in Valuedata)
                                {
                                    sw.WriteLine(data);
                                }
                                sw.Flush();
                                sw.Close();
                            }
                            if (needFile.UploadFileAferZIP)
                            {
                                if (!UploadFileWithZIP(fileInfo.Directory.ToString(), fileInfo.Directory + "\\" + name, path))
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                
                                FileInfo file = new FileInfo(fileInfo.Directory + "\\" + name);
                                file.CopyTo(path + "\\" + name, true);
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error("上传坐标档失败!!Path:" + path + ex.Message);
                            return false;
                        }
                    }
                }
                return true;
                #endregion
            }
            catch (Exception ex)
            {
                Log.Error("上传点测文件异常" + fileInfo.FullName);
                Log.Exception(ex);
                return false;
            }

        }
        private void UploadMeasureReport(FileInfo fileInfo, PublicFuctionMeth.UpLoadDataFileParam.NeedFile needFile, CassetData.WaferData waferData)
        {
            #region 量测文件
            try
            {
                string name = fileInfo.Name.Replace(needFile.FileFlag, "");
                Encoding encoding = Encoding.Default;
                switch (needFile.UploadFileEncodingTypes)
                {
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF7:
                        encoding = Encoding.UTF7;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.BigEndianUnicode:
                        encoding = Encoding.BigEndianUnicode;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Unicode:
                        encoding = Encoding.Unicode;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.Default:
                        encoding = Encoding.Default;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.ASCII:
                        encoding = Encoding.ASCII;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8:
                        encoding = Encoding.UTF8;
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF8_BOM:
                        encoding = new UTF8Encoding(true);
                        break;
                    case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.UploadFileEncodingType.UTF32:
                        encoding = Encoding.UTF32;
                        break;
                    default:
                        break;
                }
                string HeadTextdata = "";
                List<string> Valuedata = new List<string>();
                using (StreamReader sr = new StreamReader(fileInfo.FullName, Encoding.Default))
                {
                    HeadTextdata = sr.ReadLine();//读标题
                    while (!sr.EndOfStream)
                    {
                        string data = sr.ReadLine();
                        if (data != string.Empty)
                        {
                            Valuedata.Add(data);//数据
                        }
                    }

                    sr.Close();
                }
                if (needFile.SaveOnSameFile)
                {
                    string colfileName = "#SameFile" + needFile.FileFlag + "#" + name;
                    if (File.Exists(ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + colfileName))
                    {
                        using (StreamWriter sw = new StreamWriter(ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + colfileName, true, encoding))
                        {
                            foreach (string item in Valuedata)
                            {
                                sw.WriteLine(item);
                            }
                            sw.Flush();
                            sw.Close();
                        }
                    }
                    else
                    {
                        using (StreamWriter sw = new StreamWriter(ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + colfileName, true, encoding))
                        {
                            sw.WriteLine(HeadTextdata);
                            foreach (string item in Valuedata)
                            {
                                sw.WriteLine(item);
                            }
                            sw.Flush();
                            sw.Close();
                        }
                    }

                }
                else
                {
                    foreach (var uploadPath in needFile.UploadPaths)
                    {
                        string path;
                        if (uploadPath.AddDayTime)
                        {
                            path = uploadPath.UploadPath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                        }
                        else
                        {
                            path = uploadPath.UploadPath;
                        }
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }
                        try
                        {
                            if (File.Exists(path + "\\" + name))
                            {
                                using (StreamWriter sw = new StreamWriter(path + "\\" + name, true, encoding))
                                {
                                    foreach (string data in Valuedata)
                                    {
                                        sw.WriteLine(data);
                                    }
                                    sw.Flush();
                                    sw.Close();
                                }
                            }
                            else
                            {
                                if (!Directory.Exists(path))
                                {
                                    Directory.CreateDirectory(path);
                                }
                                using (StreamWriter sw = new StreamWriter(path + "\\" + name, true, encoding))
                                {
                                    sw.WriteLine(HeadTextdata);
                                    foreach (string data in Valuedata)
                                    {
                                        sw.WriteLine(data);
                                    }
                                    sw.Flush();
                                    sw.Close();
                                }
                            }
                        }
                        catch (Exception)
                        {
                            FileStream str = File.Create(path + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + "副本" + name);
                            str.Close();
                            using (StreamWriter sw = new StreamWriter(path + "\\" + DateTime.Now.ToString("yyyyMMddHHmmss") + "副本" + name, true, encoding))
                            {
                                sw.WriteLine(HeadTextdata);
                                foreach (string data in Valuedata)
                                {
                                    sw.WriteLine(data);
                                }
                                sw.Flush();
                                sw.Close();
                            }
                            Log.Info("已创建副本");

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("上传量测报表文件异常" + fileInfo.FullName);
                Log.Exception(ex);
            }

            #endregion
        }
        private void UploadMapImg(FileInfo fileInfo, PublicFuctionMeth.UpLoadDataFileParam.NeedFile needFile, CassetData.WaferData waferData)
        {
            try
            {
                #region MapImg
                string name = fileInfo.Name.Replace(needFile.FileFlag, "");
                if (File.Exists(fileInfo.FullName))
                {
                    foreach (var uploadPath in needFile.UploadPaths)
                    {
                        string path;
                        if (uploadPath.AddDayTime)
                        {
                            if (uploadPath.appTypes.Count > 0)
                            {
                                path = uploadPath.UploadPath + "\\";
                                foreach (var item in uploadPath.appTypes)
                                {
                                    switch (item)
                                    {
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.片号:
                                            path += waferData.FinalWaferID + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.站点:
                                            path += waferData.WaferStation + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.品名:
                                            path += waferData.RecipeName + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.批号:
                                            path += waferData.CassetID + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月日:
                                            path += DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.年月:
                                            path += DateTime.Now.ToString("yyyy-MM") + "\\";
                                            break;
                                        case PublicFuctionMeth.UpLoadDataFileParam.NeedFile.FileUploadMes.AppendType.机台号:
                                            path += waferData.MachineID + "\\";
                                            break;
                                        default:
                                            break;
                                    }
                                }
                            }
                            else
                            {
                                path = uploadPath.UploadPath + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + "\\";
                            }
                        }
                        else
                        {
                            path = uploadPath.UploadPath;
                        }
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }
                        FileInfo file = new FileInfo(fileInfo.FullName);
                        file.CopyTo(path + "\\" + name, true);

                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                Log.Error("上传Map文件异常" + fileInfo.FullName);
                Log.Exception(ex);
            }

        }
        #endregion
        /// <summary>
        /// 传入对应waferID的文件夹路径，判断路径下的文件是否正确
        /// </summary>
        /// <param name="FileDir"></param>
        /// <param name="waferData"></param>
        /// <returns></returns>
        public bool IsFileComplete(string FileDir, CassetData.WaferData waferData, List<PublicFuctionMeth.UpLoadDataFileParam.NeedFile> NeedFiles)
        {
            bool isComplete = true;
            int fileFindNum = 0;

            if (Directory.Exists(FileDir))
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(FileDir);
                do
                {
                    isComplete = true;
                    fileFindNum++;
                    FileInfo[] fileInfos = directoryInfo.GetFiles();
                    //判断是否包含对应文件
                    foreach (PublicFuctionMeth.UpLoadDataFileParam.NeedFile item in NeedFiles)
                    {
                        if (item.NeedUpload)
                        {
                            if (item.CanExitSkip)
                            {
                                if (waferData.IsAlign)
                                {
                                    if (fileInfos.Cast<FileInfo>().FirstOrDefault(s => s.Name.Contains(item.FileFlag)) == null)
                                    {
                                        Log.Error("第" + fileFindNum + "次文件不完整,缺失量测文件" + item.FileFlag + "||" + waferData.LayerNO + "层料");
                                        isComplete = false;
                                    }
                                }
                            }
                            else
                            {
                                if (fileInfos.Cast<FileInfo>().FirstOrDefault(s => s.Name.Contains(item.FileFlag)) == null)
                                {
                                    Log.Error("第" + fileFindNum + "次文件不完整,缺失" + item.FileFlag + "||" + waferData.LayerNO + "层料");
                                    isComplete = false;
                                }
                            }

                        }
                    }
                    Thread.Sleep(100);
                } while (!isComplete && fileFindNum < 5);
                if (isComplete)
                {
                    return true;
                }
                else
                {
                    Log.Error("文件夹中缺失需上传文件:" + directoryInfo.FullName);
                    waferData.Statue = WaferResultStatue.文件缺失;
                    return false;
                }
            }
            else
            {
                waferData.Statue = WaferResultStatue.文件夹缺失;
                Log.Error("文件夹不存在" + FileDir);
                return false;
            }
        }

        /// <summary>
        /// 判断所有料片是否完成     返回1:料片已经完成 返回2:还未完成，返回3:检测数量已完成，状态不符,返回4:异常 返回5:完成的数目已超出
        /// </summary>
        /// <returns></returns>
        public int IsFinishAll(CassetData cassetData, bool isFormCommand = false)
        {
            try
            {
                int inspectTextNum = 0;
                if (ResultHelperParam.IsJudgeInspectNum)
                {
                    int inspectTextIndex = 0;

                    string[] headTexts = cassetData.HeadText.Split(',');
                    for (int i = 0; i < headTexts.Length; i++)
                    {
                        if (headTexts[i] == ResultHelperParam.InspectFlag)
                        {
                            inspectTextIndex = i;
                        }
                    }
                    foreach (string item in cassetData.Data)
                    {
                        string[] data = item.Split(',');
                        if (data.Length > inspectTextIndex)
                        {
                            if (item.Split(',')[inspectTextIndex] == "1")
                            {
                                inspectTextNum++;
                            }
                        }

                    }
                }
                else
                {
                    //找到所有信息不为空的数据数目
                    inspectTextNum = cassetData.Data.FindAll(s => s != string.Empty).Count;
                }

                int inspectCountNow = cassetData.GetInspectedCount();

                if (inspectCountNow < inspectTextNum)
                {
                    Log.Error("已完成:" + inspectCountNow + "_需完成抽检数:" + inspectTextNum);
                    if (isFormCommand)
                    {
                        if (System.Windows.Forms.DialogResult.Yes == System.Windows.Forms.MessageBox.Show("完成数目不一致，是否继续上抛？？", "已完成:" + cassetData.waferDatas.Count + "_需完成抽检数:" + inspectTextNum, System.Windows.Forms.MessageBoxButtons.YesNo))
                        {
                            goto UploadData;
                        }
                    }
                    return (int)CassetInspectStatue.数目未完成;
                }
                else if (inspectCountNow > inspectTextNum)
                {
                    Log.Error("已完成:" + inspectCountNow + "大于_需完成抽检数:" + inspectTextNum);
                    if (isFormCommand)
                    {
                        if (System.Windows.Forms.DialogResult.Yes == System.Windows.Forms.MessageBox.Show("完成数目不一致，是否继续上抛？？", "已完成:" + cassetData.waferDatas.Count + "大于_需完成抽检数:" + inspectTextNum, System.Windows.Forms.MessageBoxButtons.YesNo))
                        {
                            goto UploadData;
                        }
                    }
                    return (int)CassetInspectStatue.完成数目已超过;
                }

            UploadData:
                string mes = "";
                if (!cassetData.JudgeWaferFinishStatue(out mes))
                {
                    Log.Error(mes);
                    return (int)CassetInspectStatue.检测数量完成状态不符;
                }
                if (ResultHelperParam.LotErrorNoUpload)
                {
                    bool isResultNG = false;
                    foreach (CassetData.WaferData item in cassetData.waferDatas)
                    {
                        if (item.InspectResult != "OK")
                        {
                            isResultNG = true;
                            break;

                        }
                    }
                    if (isResultNG)
                    {
                        if (isFormCommand)
                        {
                            if (System.Windows.Forms.MessageBox.Show("批次:" + cassetData.CassetName + "存在NG料片，是否继续上传", "上传提示", System.Windows.Forms.MessageBoxButtons.YesNo) != System.Windows.Forms.DialogResult.Yes)
                            {
                                Log.Error("批次:" + cassetData.CassetName + "存在NG料片良率NG,无法上传");
                                return (int)CassetInspectStatue.检测良率NG;
                            }
                        }
                        else
                        {
                            Log.Error("批次:" + cassetData.CassetName + "存在NG料片良率NG,无法上传");
                            return (int)CassetInspectStatue.检测良率NG;
                        }
                    }


                    if (!cassetData.IsInspectResultOK(out mes))
                    {
                        Log.Error(mes);
                        return (int)CassetInspectStatue.检测结果存在NG;
                    }
                }

                if (ResultHelperParam.IsJudgeAlignNum)//判断量测数
                {
                    int alignTextIndex = -1;
                    int alignNum = 0;
                    string[] headTexts = cassetData.HeadText.Split(',');
                    for (int i = 0; i < headTexts.Length; i++)
                    {
                        if (headTexts[i] == ResultHelperParam.AlignFlag)
                        {
                            alignTextIndex = i;
                        }
                    }
                    if (alignTextIndex != -1)
                    {
                        foreach (string item in cassetData.Data)
                        {
                            if (item.Split(',')[alignTextIndex] == "1")
                            {
                                alignNum++;
                            }
                        }
                        IEnumerable<CassetData.WaferData> waferDatas = cassetData.waferDatas.Where(s => s.IsAlign == true);
                        if (cassetData.GetAlignCount() != alignNum)
                        {
                            return (int)CassetInspectStatue.量测数目未完成;
                        }
                    }
                }
                return (int)CassetInspectStatue.完成;

            }
            catch (Exception ex)
            {
                Log.Error("判断所有料片是否完成异常");
                Log.Exception(ex);
                return (int)CassetInspectStatue.异常;
            }
        }

        public bool StartUploadFile(CassetData.WaferData waferData)
        {
            CassetData cassetDatas = ResultHelperParam.cassetDatas.Find(s => s.CassetName.Equals(waferData.CassetID));
            if (cassetDatas != null)
            {
                try
                {
                    if (ResultHelperParam.IsUpload)
                    {
                        if (ResultHelperParam.IsUploadWhenAll)
                        {
                            #region 整批上传
                            int judge = IsFinishAll(cassetDatas);
                            if (judge == 1)
                            {
                                waitUploadCasset.Enqueue(cassetDatas);
                            }
                            else if (judge == 3)
                            {
                                if (ResultHelperParam.LotFinish)
                                {
                                    ResultHelperParam.TcpClient.SendData("ErrorCall:检测数目已完成，存在匹配不上ID料,请前往检查", Encoding.Default);
                                }
                                Log.Error("检测数目已完成,ID未匹配,无法上传");

                            }
                            else if (judge == 4)
                            {
                                Log.Error("判断完成数目出现异常");
                            }
                            else if (judge == 5)
                            {
                                Log.Error("完成数目已超出,无法上传");
                            }
                            else if (judge == 6)
                            {
                                if (ResultHelperParam.LotFinish)
                                {
                                    ResultHelperParam.TcpClient.SendData("ErrorCall:量测数目未完成,请前往检查", Encoding.Default);
                                }
                                Log.Error("完成量测数目不一致,无法上传");
                            }
                            else if (judge == 7)
                            {
                                if (ResultHelperParam.LotFinish)
                                {
                                    ResultHelperParam.TcpClient.SendData("ErrorCall:批次存在良率NG" + cassetDatas.CassetName, Encoding.Default);
                                }
                                Log.Debug("批次存在良率NG" + cassetDatas.CassetName);
                            }
                            #endregion
                        }
                        else
                        {
                            #region 单片上传
                            if (cassetDatas.waferDatas != null)
                            {
                                if (waferData != null)
                                {
                                    if (ResultHelperParam.WaferNGNoUpload)
                                    {
                                        if (waferData.InspectResult == "NG")
                                        {
                                            Log.Debug("料片:" + waferData.OCRWaferID + "良率NG无法上传");
                                            if (UploadNGSingleFile(waferData))
                                            {
                                                Log.Debug("料片:" + waferData.OCRWaferID + "结果NG文件预上抛完成");
                                            }
                                            return false;
                                        }
                                    }
                                
                                    AddUploadWafer(waferData);
                                }
                            }

                            #endregion
                        }
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    Log.Error("上次文件异常" + cassetDatas.CassetName + "_" + waferData.OCRWaferID);
                    Log.Exception(ex);
                    return false;
                }
            }
            else
            {
                Log.Error("寻找不到批次数据:" + cassetDatas.CassetName);
                return false;
            }

        }
        #endregion




        /// <summary>
        /// 读取集合文件数据
        /// </summary>
        /// <param name="cassetName"></param>
        /// <param name="data"></param>
        /// <param name="headText"></param>
        /// <param name="mes"></param>
        /// <returns></returns>
        public bool ReadResultCol(string cassetName, string cassetNo, string statin, out List<string> data, out string headText)
        {
            data = new List<string>();
            headText = "";

            if (!File.Exists(ResultHelperParam.ResultFileColDir + "\\" + cassetName + "$" + statin + "\\" + ResultHelperParam.ResultFileColName))
            {
                Log.Error("读取文件不存在" + ResultHelperParam.ResultFileColDir + "\\" + cassetName + "$" + statin + "\\" + ResultHelperParam.ResultFileColName);
                return false;
            }
            using (StreamReader sr = new StreamReader(ResultHelperParam.ResultFileColDir + "\\" + cassetName + "$" + statin + "\\" + ResultHelperParam.ResultFileColName, Encoding.Default))
            {
                try
                {
                    string text;
                    int rowIndex = 0;
                    while (!sr.EndOfStream)
                    {
                        text = sr.ReadLine();
                        string[] strArray = text.Split(ResultHelperParam.Decollator);
                        //到了读取点测档的晶粒数据的地方
                        if ((rowIndex >= ResultHelperParam.FirstDataIndex) && (text != ""))
                        {
                            data.Add(text);
                        }
                        else if (rowIndex == ResultHelperParam.HeadTextIndex)
                        {
                            headText = text;
                        }

                        rowIndex++;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("读取文件异常");
                    Log.Exception(ex);
                    return false;
                }
            }
            return true;

        }

      

        #region 参数操作
        bool ReadParam()
        {
            if (File.Exists(ParamFilePath))
            {
                ResultHelperParam = XMLSerializer<OutLineResultHelperParam>.Load(ParamFilePath);
            }
            else
            {
                ResultHelperParam = new OutLineResultHelperParam();
            }
            ResultHelperParam.SetMapSetting();
            return true;
        }
        public bool SaveParam()
        {
            ResultHelperParam.ReviewHelper.SaveParam();
            return XMLSerializer<OutLineResultHelperParam>.Save(ResultHelperParam, ParamFilePath);
        }

        public bool ReadCassetDataParam(ref CassetData cassetData, string filePath)
        {
            try
            {
                cassetData = XMLSerializer<CassetData>.Load(filePath);
            }
            catch (Exception)
            {
                Log.Error("读取文件格式异常");
            }


            if (cassetData == null)
            {
                cassetData = new CassetData();
                return false;
            }
            return true;
        }
        public bool SaveCassetDataParam(CassetData cassetData, string filePath)
        {
            if (cassetData != null && filePath != string.Empty)
            {
                return XMLSerializer<CassetData>.Save(cassetData, filePath);
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region 离线合档相关操作
        public bool OutLineCombineFine(CassetData.WaferData waferData, string cassetID, string waferID, string station, OutlineCombineType CombineType = OutlineCombineType.直接合档, List<ChipInfo> fontChip = null, bool SaveDebugChipFiles = false)
        {
            WaferGrid waferGrid_map = new WaferGrid();
            //waferGrid_map.BackColor = ResultHelperParam.MapBackColor;
            waferGrid_map.ForeColor= ResultHelperParam.MapBackColor;
            OutReportManager.OutResultFileHelper outResultFileHelper;
            InspectDataSummary.WaferStatue waferStatue;
            try
            {
                double InspectAllNum = 0;
                double InspectOKNum = 0;
                double InspectNGNum = 0;
                double InspectFAllNum = 0;
                double InspectFOKNum = 0;
                double InspectFNGNum = 0;
                double InspectBAllNum = 0;
                double InspectBOKNum = 0;
                double InspectBNGNum = 0;
                double MapErosionNum = 0;
                double MapErosionedOKNum = 0;

                string ResultColPath = ResultHelperParam.ResultFileColDir;
                string OriDataPath = ResultHelperParam.OriFilePath;

                int readTime = 0;
                string mes = "";
                //读出料片数据
                do
                {
                    System.Threading.Thread.Sleep(500);
                    waferStatue = XMLSerializer<InspectDataSummary.WaferStatue>.Load(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                    readTime++;
                } while (waferStatue == null && readTime < 3);
                if (waferStatue == null)
                {
                    Log.Error("获取料片检测数据失败");
                    return false;
                }
                waferStatue.WaferID = waferID;
                waferStatue.ICChipID = waferData.ICChipID;

                DataStructure.CChipExpand cChipExpand = CChipExpand.Load(ResultHelperParam.RecipeParamFilePath + "\\" + waferStatue.RecipeName + "\\Solutions");
                if (cChipExpand == null)
                {
                    Log.Error("加载晶粒外扩参数失败,请检查路径与参数:" + ResultHelperParam.RecipeParamFilePath + "\\" + waferStatue.RecipeName + "\\Solutions");
                    Log.Error("需前往配置外扩参数,已暂停参与NG外扩");

                }
                if (!waferStatue.UnAllowInspect)//sunDH//
                {
                    switch (CombineType)
                    {
                        case OutlineCombineType.直接合档:
                            waferStatue.m_stfinshChipInfo.chipInfosCombineDatas.Clear();
                            Log.Info("直接合档");
                            break;
                        case OutlineCombineType.指定偏移合档:
                            Log.Info("指定偏移合档");
                            break;
                        default:
                            break;
                    }
                    Log.Info("开始进行合档,使用配方参数模板" + waferStatue.RecipeParamModelFilePath);
                    outResultFileHelper = new OutReportManager.OutResultFileHelper(waferStatue.RecipeParamModelFilePath);

                    RecipeLibrary.RecipeData recipeData = RecipeLibrary.RecipeData.LoadItemRecipeData(ResultHelperParam.RecipeParamFilePath + "\\", waferStatue.RecipeName);
                    if (recipeData == null)
                    {
                        Log.Error("获取配方参数失败,请检查路径与参数:" + waferStatue.RecipeName);
                        return false;

                    }
                    if(recipeData.recipeBasic.UseScoureFile)
                    {
                        foreach (var item in outResultFileHelper.outReportHelperParam.probeFiles)
                        {
                            if (item is OutReportManager.ProbeFile.ISourceFileCombine)
                            {
                                OutReportManager.ProbeFile.ISourceFileCombine sourceFile = item as OutReportManager.ProbeFile.ISourceFileCombine;

                                if (!sourceFile.IsDataFileExit(OriDataPath, waferID, waferStatue.DeviceNameid, waferStatue.RecipeName, cassetID, station, recipeData.recipeBasic.ScoureFileName,  out mes))
                                {
                                    //设置料片状态
                                    waferData.Statue = WaferResultStatue.离线合档失败;
                                    waferData.JudgeMes = mes;
                                    waferData.InspectResult = "NG";
                                    Log.Error("找不到来源档，停止合档输出数据");
                                    string UpLoadMes = "WaferData" + "," + waferData.CassetNO + "," + waferData.CassetID + "," + waferData.LayerNO + "," + "找不到来源档" + mes + "," + "NG" + "," + waferID;
                                    if (ResultHelperParam.TcpClient.Client != null)
                                    {

                                        ResultHelperParam.TcpClient.SendData(UpLoadMes, Encoding.Default);
                                    }
                                    else
                                    {
                                        Log.Error("未连接至主程序,无法更新合档信息");
                                    }
                                    return false;
                                }
                            }
                        }
                    }
                    else
                    {
                        foreach (var item in outResultFileHelper.outReportHelperParam.probeFiles)
                        {
                            if (item is OutReportManager.ProbeFile.ISourceFileCombine)
                            {
                                OutReportManager.ProbeFile.ISourceFileCombine sourceFile = item as OutReportManager.ProbeFile.ISourceFileCombine;

                                if (!sourceFile.IsDataFileExit(OriDataPath, waferID, waferStatue.DeviceNameid, waferStatue.RecipeName, cassetID, station, out mes))
                                {
                                    //设置料片状态
                                    waferData.Statue = WaferResultStatue.离线合档失败;
                                    waferData.JudgeMes = mes;
                                    waferData.InspectResult = "NG";
                                    Log.Error("找不到来源档，停止合档输出数据");
                                    string UpLoadMes = "WaferData" + "," + waferData.CassetNO + "," + waferData.CassetID + "," + waferData.LayerNO + "," + "找不到来源档" + mes + "," + "NG" + "," + waferID;
                                    if (ResultHelperParam.TcpClient.Client != null)
                                    {

                                        ResultHelperParam.TcpClient.SendData(UpLoadMes, Encoding.Default);
                                    }
                                    else
                                    {
                                        Log.Error("未连接至主程序,无法更新合档信息");
                                    }
                                    return false;
                                }
                            }
                        }
                    }
                    

                    waferData.Statue = WaferResultStatue.离线合档中;
                    Log.Info("开始进行合档,输出数据" + waferID);


                    PublicFuctionMeth.GenMapNameAdd genMapNameAdd = null;
                    if (!PublicFuctionMeth.GenMapNameAdd.Load(waferStatue.RecipeParamModelFilePath, out genMapNameAdd, out mes))
                    {
                        Log.Error("获取Map生成参数失败,请检查路径与参数:" + waferStatue.RecipeParamModelFilePath + mes);
                        return false;
                    }
                    PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
                    if (!PublicFuctionMeth.UpLoadDataFileParam.Load(waferStatue.RecipeParamModelFilePath, out upLoadDataFileParam, out mes))
                    {
                        Log.Error("获取关联参数失败,请检查路径与参数:" + waferStatue.RecipeParamModelFilePath + mes);
                        return false;
                    }

                   

                    waferData.RecipeParamModelFilePath = waferStatue.RecipeParamModelFilePath;
                    #region 生成名称
                    string mapName = "";
                    try
                    {
                        if (genMapNameAdd.appendTypes.Count == 0)
                        {
                            mapName += waferStatue.WaferID;//waferStatue.WaferID;
                        }
                        else
                        {
                            for (int i = 0; i < genMapNameAdd.appendTypes.Count; i++)
                            {
                                switch (genMapNameAdd.appendTypes[i])
                                {
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.片号:
                                        mapName += waferStatue.WaferID;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.镭刻码:
                                        mapName += waferStatue.LaserWaferID;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.站点:
                                        mapName += waferStatue.WaferStation;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.工序:
                                        mapName += waferStatue.WaferProcess;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.品名:
                                        mapName += waferStatue.RecipeName;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.批号:
                                        mapName += waferStatue.CassetID;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.月日时分秒:
                                        mapName += waferStatue.InspectEndTime.ToString("MMddHHmmss");
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.年月日时分秒:
                                        mapName += waferStatue.InspectEndTime.ToString("yyyyMMddHHmmss");
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.机台号:
                                        mapName += waferStatue.MachineID;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.LotNumber:
                                        mapName += "LotNumber";
                                        break;
                                    default:
                                        break;
                                }
                                if (i != genMapNameAdd.appendTypes.Count - 1)
                                {
                                    mapName += genMapNameAdd.AppendSymbol;
                                }
                            }
                        }

                        mapName += genMapNameAdd.Subffix;

                    }
                    catch (Exception ex)
                    {
                        mapName = "GenMapNameError";
                    }
                    #endregion
                    #region 检测结果相关统计,并NG外扩
                    if (fontChip == null)
                    {
                        PublicFuctionMeth.PublicFuctionMeths.ReadChipInfoList(OriDataPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOIFontChipInfo.csv", out waferStatue.m_stfinshChipInfo.list_FontChipInfo);
                    }
                    else
                    {
                        foreach (ChipInfo item in fontChip)
                        {
                            waferStatue.m_stfinshChipInfo.list_FontChipInfo.Add(item.Clone());
                        }
                    }
                    if (waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count < 3)
                    {
                        Log.Error("读取的检测Map晶粒数目过少，没有生成正常Map图,无法进行合档，请排查物理坐标，扫码结果是否正确！");
                        return false;
                    }


                    if (cChipExpand != null && cChipExpand.expandParam.IsUse)
                    {
                        Log.Info("启用NG晶粒外扩,开始进行晶粒外扩");
                        string errormes = "";
                        if (!cChipExpand.ChipNGExpandFromImage(waferStatue.m_stfinshChipInfo.list_FontChipInfo, ref errormes))
                        {
                            Log.Error("晶粒外扩失败,合档已退出" + mes);
                            return false;
                        }
                        waferStatue.m_stfinshChipInfo.list_FontChipExpandInfo = waferStatue.m_stfinshChipInfo.list_FontChipInfo;
                        Log.Info("晶粒外扩完成");
                    }


                    if (waferStatue.m_stfinshChipInfo.list_FontChipInfo != null && waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
                    {
                        PublicFuctionMeth.WaferMapOp.AnalyzeWaferNum(waferStatue.m_stfinshChipInfo.list_FontChipInfo, out InspectAllNum, out InspectNGNum, out InspectOKNum);
                    }

                    #region 正检数目统计

                    #endregion
                    #endregion
                    if (SaveDebugChipFiles)
                    {
                        if (waferStatue.m_stfinshChipInfo.list_FontChipInfo != null && waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
                        {
                            foreach (ChipInfo item in waferStatue.m_stfinshChipInfo.list_FontChipInfo)
                            {
                                ChipInfo fontChip1 = item.Clone();
                                fontChip1.m_Bin = item.FontBin;
                                fontChip1.NGRegionColor = item.FontNGRegionColor;
                                fontChip1.WaferErrorLoca = item.FontWaferErrorLoca;


                                waferStatue.m_stfinshChipInfo.list_OriFontChipInfo.Add(fontChip1);

                                ChipInfo backChip = item.Clone();
                                backChip.m_Bin = item.BackBin;
                                backChip.NGRegionColor = item.BackNGRegionColor;
                                backChip.WaferErrorLoca = item.BackWaferErrorLoca;
                                waferStatue.m_stfinshChipInfo.list_OriBackChipInfo.Add(backChip);
                            }
                        }
                        #region 纯正面检测结果相关统计

                        if (waferStatue.m_stfinshChipInfo.list_OriFontChipInfo != null && waferStatue.m_stfinshChipInfo.list_OriFontChipInfo.Count > 0)
                        {
                            PublicFuctionMeth.WaferMapOp.AnalyzeWaferNum(waferStatue.m_stfinshChipInfo.list_OriFontChipInfo, out InspectFAllNum, out InspectFNGNum, out InspectFOKNum);
                        }
                        #endregion
                        #region 纯背面检测结果相关统计

                        if (waferStatue.m_stfinshChipInfo.list_OriBackChipInfo != null && waferStatue.m_stfinshChipInfo.list_OriBackChipInfo.Count > 0)
                        {
                            PublicFuctionMeth.WaferMapOp.AnalyzeWaferNum(waferStatue.m_stfinshChipInfo.list_OriBackChipInfo, out InspectBAllNum, out InspectBNGNum, out InspectBOKNum);
                        }
                        #endregion
                    }


                    #region AOI合档

                    if (waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 10)
                    {
                        foreach (ChipInfo item in waferStatue.m_stfinshChipInfo.list_FontChipInfo)
                        {
                            waferStatue.m_stfinshChipInfo.list_InspectedChipInfo.Add(item.Clone());
                        }
                    }


                    if (waferStatue.Active_EroMapResult)
                    {
                        if (recipeData.mActiveFuctionParam.ErrorSize > 0)
                        {
                            List<ChipInfo> eroedChips;
                            PublicFuctionMeth.ChipInfoModify.EroMap(waferStatue.m_stfinshChipInfo.list_InspectedChipInfo, recipeData.mActiveFuctionParam.ErrorSize, recipeData.mActiveFuctionParam.ErosionColor, recipeData.mActiveFuctionParam.ErosionBin, recipeData.mActiveFuctionParam.EroMapCryType, recipeData.mActiveFuctionParam.ConnectSize, out MapErosionNum, out eroedChips);
                            foreach (ChipInfo item in eroedChips)
                            {
                                if (item.m_Bin == 1)
                                {
                                    MapErosionedOKNum++;
                                }
                            }
                        }
                    }


                    #endregion
                    #region 公共数据生成
                    waferStatue.resultDispInfo = new OutReportManager.ResultDispInfo();
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.产品ID.ToString(), waferStatue.WaferID));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.产品批号_料盒ID.ToString(), waferStatue.CassetID));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.操作员名称.ToString(), waferStatue.OperatorID));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.机台编号.ToString(), waferStatue.MachineID));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.配方名称.ToString(), waferStatue.RecipeName));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.层号.ToString(), waferStatue.LayerNo));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测总数.ToString(), InspectAllNum));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测OK数.ToString(), InspectOKNum));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测NG数.ToString(), InspectNGNum));
                    if (InspectAllNum > 0)
                    {
                        waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测良率.ToString(), ((InspectOKNum / InspectAllNum) * 100).ToString("f4")));
                    }
                    else
                    {
                        waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测良率.ToString(), -1));
                    }

                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.正面检测总数.ToString(), InspectFAllNum));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.正面检测OK数.ToString(), InspectFOKNum));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.正面检测NG数.ToString(), InspectFNGNum));
                    if (InspectFAllNum > 0)
                    {
                        waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.正检良率.ToString(), ((InspectFOKNum / InspectFAllNum) * 100).ToString("f4")));
                    }
                    else
                    {
                        waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.正检良率.ToString(), -1));
                    }


                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.背面检测总数.ToString(), InspectBAllNum));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.背面检测OK数.ToString(), InspectBOKNum));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.背面检测NG数.ToString(), InspectBNGNum));
                    if (InspectBAllNum > 0)
                    {
                        waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.背检良率.ToString(), ((InspectBOKNum / InspectBAllNum) * 100).ToString("f4")));

                    }
                    else
                    {
                        waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.背检良率.ToString(), -1));
                    }

                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_年月日时分秒.ToString(), waferStatue.InspectStartTime.ToString("yyyy/MM/dd HH:mm:ss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_日月年时分秒.ToString(), waferStatue.InspectStartTime.ToString("dd/MM/yyyy HH:mm:ss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间年月日时分秒.ToString(), waferStatue.InspectStartTime.ToString("yyyyMMddHHmmss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_年月日时分.ToString(), waferStatue.InspectStartTime.ToString("yyyy/MM/dd HH:mm")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_年月日.ToString(), waferStatue.InspectStartTime.ToString("yyyy_MM_dd")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_年月日_格式1.ToString(), waferStatue.InspectStartTime.ToString("yyyy/MM/dd")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_年月日_横杠.ToString(), waferStatue.InspectStartTime.ToString("yyyy-MM-dd")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_年月.ToString(), waferStatue.InspectStartTime.ToString("yyyy年MM月")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测开始时间_时分秒.ToString(), waferStatue.InspectStartTime.ToString("HH:mm:ss")));

                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_年月日时分秒.ToString(), waferStatue.InspectEndTime.ToString("yyyy/MM/dd HH:mm:ss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_日月年时分秒.ToString(), waferStatue.InspectEndTime.ToString("dd/MM/yyyy HH:mm:ss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间年月日时分秒.ToString(), waferStatue.InspectEndTime.ToString("yyyyMMddHHmmss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_年月日时分.ToString(), waferStatue.InspectEndTime.ToString("yyyy/MM/dd HH:mm")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_年月日_格式1.ToString(), waferStatue.InspectEndTime.ToString("yyyy/MM/dd")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_年月日_横杠.ToString(), waferStatue.InspectEndTime.ToString("yyyy-MM-dd")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_年月日.ToString(), waferStatue.InspectEndTime.ToString("yyyy_MM_dd")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_年月.ToString(), waferStatue.InspectEndTime.ToString("yyyy年MM月")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.检测结束时间_时分秒.ToString(), waferStatue.InspectEndTime.ToString("HH:mm:ss")));

                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.运行时间.ToString(), waferStatue.InspectTime));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.运行时间_分秒毫秒.ToString(), (Convert.ToDouble(waferStatue.InspectTime) / 1000)));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.运行时间_标准式.ToString(), waferStatue.InspectTime_标准式));

                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.载台开始时间_年月日时分秒.ToString(), waferStatue.RunStartTime.ToString("yyyy/MM/dd HH:mm:ss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.载台结束时间_年月日时分秒.ToString(), waferStatue.RunEndTime.ToString("yyyy/MM/dd HH:mm:ss")));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.载台运转时间.ToString(), waferStatue.PlatMoveTime));
                    int hour = DateTime.Now.Hour;
                    if (hour >= 8 && hour < 20)
                    {
                        waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.班次符8_20_20_8.ToString(), "A"));
                    }
                    else
                    {
                        waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.班次符8_20_20_8.ToString(), "B"));
                    }

                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.晶圆衬底角度差.ToString(), waferStatue.WaferPhiDiff));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.镭刻ID.ToString(), waferStatue.LaserWaferID));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.判断结果.ToString(), ""));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.判断日志.ToString(), ""));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.芯片刻号.ToString(), waferStatue.ICChipID));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.站点.ToString(), waferStatue.WaferStation));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.工序.ToString(), waferStatue.WaferProcess));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.产品型号.ToString(), waferStatue.ProductType));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.理论颗粒数.ToString(), waferStatue.BaseCryNum));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.结果内缩晶粒数.ToString(), MapErosionNum));
                    waferStatue.resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.PublicReportData.结果内缩后剩余OK数.ToString(),MapErosionedOKNum));
                    #endregion
                    #region 统计输出报表
                    try
                    {
                        string resultFileColDir = ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID;

                        string workMes;
                        int SpotCheckMode = 0;
                        PublicFuctionMeth.ChipInfoModify.ReadOriChipInfoList(ResultHelperParam.RecipeParamFilePath, waferStatue.RecipeName, out waferStatue.m_stfinshChipInfo.list_OriChipInfo, out workMes);
                        if (upLoadDataFileParam.IsUseSpotCheck == true)
                        {
                            SpotCheckMode = 1;
                            //要不要在此处修改原始档，直接使用抽检点位得原始档数据作为统计原始档？？？？
                            List<PublicFuctionMeth.StPoint> spotChecks = new List<PublicFuctionMeth.StPoint>();
                            PublicFuctionMeth.CSpotCheckOp.CalSpotCheckRowCol(upLoadDataFileParam.SpotCheckLoca, out spotChecks);

                            List<DataStructure.ChipInfo> spotCheckOriChips = new List<DataStructure.ChipInfo>();
                            foreach (PublicFuctionMeth.StPoint item in spotChecks)
                            {
                                List<DataStructure.ChipInfo> chipInfos = waferStatue.m_stfinshChipInfo.list_OriChipInfo.FindAll(s => (s.m_RowIndex == item.Row && s.m_ColIndex == item.Col));
                                spotCheckOriChips.AddRange(chipInfos);
                            }
                            waferStatue.m_stfinshChipInfo.list_OriChipInfo = spotCheckOriChips;//使用原始档案抽检点作为原始档案
                        }
                        if (waferStatue.ReportYeildControlFollowRecipe)
                        {
                            Log.Info("报表良率卡控跟随配方，数据准备中");
                            bool isEmpty = true;
                            foreach (OutReportManager.Report.Report item in outResultFileHelper.outReportHelperParam.reports)
                            {
                                if (item.reportParam.isYeildControl)
                                {
                                    if (waferStatue.reportYeildControlMes.FirstOrDefault(s => s.ReportName.Equals(item.ReportNameComponent)) == null)
                                    {
                                        Log.Error("报表良率卡控跟随配方时" + item.ReportNameComponent + "不存在");
                                        isEmpty = false;
                                        break;
                                    }
                                }
                            }

                            if (!isEmpty)
                            {
                                Log.Error("报表良率卡控跟随配方时出现卡控报表不统一，请查看配方模板的报表项卡控，并同步到配方！！！");
                            }
                            else
                            {
                                foreach (OutReportManager.Report.Report item in outResultFileHelper.outReportHelperParam.reports)
                                {
                                    if (item.reportParam.isYeildControl)
                                    {
                                        OutReportManager.ReportYeildControlMes reportYeild = waferStatue.reportYeildControlMes.FirstOrDefault(s => s.ReportName.Equals(item.ReportNameComponent));
                                        if (reportYeild != null)
                                        {
                                            item.reportParam.yieldControl = reportYeild.YeildControls;
                                        }
                                    }
                                }
                            }
                        }
                        Log.Info("开始进行合档,数据统计");
                        if (!outResultFileHelper.OutNeedFile(waferStatue.resultDispInfo, waferStatue.m_stfinshChipInfo, OriDataPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferID,
                                                                out waferStatue.OutResultFileDatas,recipeData.RecipeCombineFileParam,out mes, resultFileColDir))
                        {
                            waferData.Statue = WaferResultStatue.离线合档失败;
                            waferData.JudgeMes = mes;
                            waferData.InspectResult = "NG";
                            Log.Error("合档输出文件失败");

                            string errorMes = "WaferData" + "," + waferData.CassetNO + "," + waferData.CassetID + "," + waferData.LayerNO + "," + waferData.JudgeMes + "," + waferData.InspectResult + "," + waferData.OCRWaferID;
                            if (ResultHelperParam.TcpClient.Client != null)
                            {
                                ResultHelperParam.TcpClient.SendData(errorMes, Encoding.Default);
                            }
                            else
                            {
                                Log.Error("未连接至主程序,无法更新合档信息");
                            }
                            return false;
                        }
                   
                        Log.Info("数据统计完成");

                        #region 生成量测报表
                        if (waferData.IsAlign == true)
                        {
                            OutMeasureResultFile(waferData, cassetID, waferID, station, waferStatue, waferStatue.Measureresultdata);
                        }
                        #endregion

                        #region 显示完成料片
                        //计算良率
                        string ResultData = ((InspectOKNum / InspectAllNum) * 100).ToString("f2");
                        foreach (OutReportManager.publicReportNeedData item in waferStatue.resultDispInfo.publicReportNeedDatas)
                        {
                            if (item.Name == OutReportManager.PublicReportData.合档后良率.ToString())
                            {
                                ResultData = item.Value.ToString();
                            }
                        }
                        waferData.ResultData = ResultData;
                        waferData.JudgeMes = waferStatue.resultDispInfo.JudgeMes;
                        //6，结果判断
                        if (waferStatue.resultDispInfo.YeildState)
                        {
                            waferData.InspectResult = "OK";
                        }
                        else
                        {
                            waferData.InspectResult = "NG";
                        }
                        #endregion


                        OutReportManager.CombineCheckParamCol combineCheckParamCol;
                        if (!OutReportManager.CombineCheckParamCol.Load(ResultHelperParam.RecipeParamFilePath + "\\" + waferStatue.RecipeName + "\\Solutions\\", out combineCheckParamCol, out mes))
                        {
                            Log.Error("加载合档自检参数失败，未进行合档自检流程，请注意前往设置合档自检参数！！！！" + mes);
                        }

                        for (int i = 0; i < waferStatue.m_stfinshChipInfo.chipInfosCombineDatas.Count; i++)
                        {
                            if (combineCheckParamCol.combineCheckParams.Count > i)
                            {
                                if (combineCheckParamCol.combineCheckParams[i].Enable)
                                {
                                    Log.Info("合档自检判断开始:" + combineCheckParamCol.combineCheckParams[i].Name + "||" + waferStatue.m_stfinshChipInfo.chipInfosCombineDatas[i].Name);
                                    if (!waferStatue.m_stfinshChipInfo.chipInfosCombineDatas[i].CombineCheck(out mes, combineCheckParamCol.combineCheckParams[i]))
                                    {
                                        waferData.InspectResult = "NG";
                                        waferData.JudgeMes = "合档自检判断失败!" + mes;
                                        Log.Error("合档自检判断失败!" + mes);

                                    }
                                    else
                                    {
                                        Log.Info(mes);
                                    }
                                    Log.Info("合档自检判断完成:" + combineCheckParamCol.combineCheckParams[i].Name + "||" + waferStatue.m_stfinshChipInfo.chipInfosCombineDatas[i].Name);
                                }
                            }
                            else
                            {
                                Log.Error(waferStatue.m_stfinshChipInfo.chipInfosCombineDatas[i].Name + "未配置对应合档自检参数，未进行合档自检判断！！！！！");
                            }
                        }

                        Log.Info("合档自检成功");


                        string UpLoadMes = "WaferData" + "," + waferData.CassetNO + "," + waferData.CassetID + "," + waferData.LayerNO + "," + waferData.JudgeMes + "," + waferData.InspectResult + "," + waferData.OCRWaferID;
                        if (ResultHelperParam.TcpClient.Client != null)
                        {
                            ResultHelperParam.TcpClient.SendData(UpLoadMes, Encoding.Default);
                        }
                        else
                        {
                            Log.Error("未连接至主程序,无法更新合档信息");
                        }


                    }
                    catch (Exception ex)
                    {
                        Log.Error("生成报表输出对象异常");
                        Log.Exception(ex);
                    }
                    Log.Info("输出数据完成,开始生成Map" + waferID);

                    #endregion


                    #region NG图筛选
                    if (upLoadDataFileParam.FilterImgWhenCombine)
                    {
                        Log.Info("开始进行NG图像筛选" + waferID);
                        if (Directory.Exists(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\CryNGImg"))
                        {
                            int moveTime = 0;

                            DirectoryInfo directoryInfo1 = new DirectoryInfo(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\CryNGImg");
                            FileInfo[] files = null;
                            try
                            {
                                if (directoryInfo1.Exists)
                                {

                                    int fileNum = 0;

                                    while (moveTime < 5)
                                    {
                                        files = directoryInfo1.GetFiles("*.*", SearchOption.AllDirectories);
                                        //防止文件夹中还有NG小图正在写入无法移动文件夹
                                        if (files.Length == fileNum)
                                        {
                                            break;
                                        }
                                        else
                                        {
                                            fileNum = files.Length;
                                            if (moveTime!=0)
                                            {
                                                Log.Debug(waferID + "小图还在增加中" + fileNum + "||等待写入完成");
                                            }
                                            moveTime++;
                                            Thread.Sleep(2000);
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {

                            }


                            List<ChipInfo> combineChips = waferStatue.m_stfinshChipInfo.list_CombineStateChipInfo.Where(s => s.WaferErrorLoca != string.Empty).ToList();
                            List<FileInfo> needFiles = new List<FileInfo>();
                            FileInfo file;
                            foreach (ChipInfo item in combineChips)
                            {
                                try
                                {
                                    file = files.FirstOrDefault(s => s.Name.Split('_')[0] == item.m_RowIndex.ToString() &&
                                                     s.Name.Split('_')[1] == item.m_ColIndex.ToString() &&
                                                     s.Name.Split('_')[2] == item.m_row_Image.ToString() &&
                                                     s.Name.Split('_')[3] == item.m_col_Image.ToString());

                                    if (file != null)
                                    {
                                        needFiles.Add(file);
                                    }
                                    else
                                    {
                                        Log.Debug("合档NG晶粒晶粒未找到对应小图:R" + item.m_waferrow + "||C:" + item.m_wafercol + "||RIndex:" + item.m_RowIndex + "||CIndex:" + item.m_ColIndex + "||ImageRow:" + item.m_row_Image + "||ImageCol:" + item.m_col_Image);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Log.Error("晶粒寻找NG图像时异常:" + ex.Message);
                                }
                          
                            }
                            IEnumerable<FileInfo> delfiles = files.ToList().Except(needFiles);
                            foreach (FileInfo item in delfiles)
                            {
                                item.Delete();
                            }
                            Log.Info("NG晶粒小图分析完成");
                        }

                    }
                    #endregion
                    #region 正检圆饼图生成

                    string[] datas = waferStatue.resultDispInfo.JudgeMes.Split('-');
                    mes = "";
                    foreach (string item in datas)
                    {
                        mes += item + "\r\n";
                    }
                    if (genMapNameAdd.ShowCombineResult)
                    {
                        foreach (var item in waferStatue.OutResultFileDatas.probeOutDatas)
                        {
                            mes += item.ResultMesShow + "\r\n";
                        }
                    }
                    //3，生成圆饼图
                    if (waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
                    {
                        waferGrid_map.SetMapConfig(ResultHelperParam.mMapFormatSettingAOI);
                        waferGrid_map.UpdateMap(waferStatue.m_stfinshChipInfo.list_FontChipInfo.Cast<DataStructureBase.ChipInfoBase>().ToList());
                        waferGrid_map.ShowInfo(mes, genMapNameAdd.ShowCombineResultSize);
                        System.Drawing.Bitmap bitmap = null;
                        try
                        {
                            bitmap = waferGrid_map.ExportMapImage();

                            if (bitmap != null)
                            {

                                string savePath = OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIMapImg\\" + waferID + ".bmp";
                                string savePathForOutline = ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIMapImgFlag" + mapName;

                                if (!Directory.Exists(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIMapImg\\"))
                                {
                                    Directory.CreateDirectory(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIMapImg\\");
                                }
                                bitmap.Save(savePath, System.Drawing.Imaging.ImageFormat.Png);
                                if (!Directory.Exists(ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID))
                                {
                                    Directory.CreateDirectory(ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\");
                                }
                                bitmap.Save(savePathForOutline, System.Drawing.Imaging.ImageFormat.Png);
                                bitmap.Dispose();

                            }
                            else
                            {
                                Log.Error("正检Map图导出为空");
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error("生成正检Map图异常");
                            Log.Exception(ex);
                            bitmap?.Dispose();
                        }
                    }
                    #endregion
                    #region 更新晶粒数组Map
                    //显示MAP
                    #region 原始档Map
                    if (waferStatue.m_stfinshChipInfo.list_OriChipInfo != null)
                    {
                        if (waferStatue.m_stfinshChipInfo.list_OriChipInfo.Count > 0)
                        {
                            waferGrid_map.SetMapConfig(ResultHelperParam.mMapFormatSettingOri);
                            waferGrid_map.UpdateMap(waferStatue.m_stfinshChipInfo.list_OriChipInfo.Cast<DataStructureBase.ChipInfoBase>().ToList());
                            waferGrid_map.ShowInfo(mes, genMapNameAdd.ShowCombineResultSize);
                            Bitmap bitmap = null;
                            try
                            {
                                bitmap = waferGrid_map.ExportMapImage();//点测圆饼图显示
                                if (bitmap != null)
                                {
                                    string savePath = OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\" + PublicFuctionMeth.FileType.OriMapImg.ToString() + "\\" + waferID + ".bmp";
                                    string savePathForOutline = ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriMapImgFlag" + mapName;

                                    if (!Directory.Exists(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\" + PublicFuctionMeth.FileType.OriMapImg.ToString() + "\\"))
                                    {
                                        Directory.CreateDirectory(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\" + PublicFuctionMeth.FileType.OriMapImg.ToString() + "\\");
                                    }
                                    bitmap.Save(savePath, System.Drawing.Imaging.ImageFormat.Png);
                                    if (!Directory.Exists(ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID))
                                    {
                                        Directory.CreateDirectory(ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID);
                                    }
                                    bitmap.Save(savePathForOutline, System.Drawing.Imaging.ImageFormat.Png);
                                    bitmap.Dispose();

                                }
                                else
                                {
                                    Log.Error("导出原始Map图对象为空");
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.Error("生成原始Map图异常");
                                Log.Exception(ex);
                                bitmap?.Dispose();
                            }

                        }
                    }
                    #endregion
                    #region 合档状态Map
                    if (waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo != null)
                    {
                        if (waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo.Count > 0)
                        {
                            waferGrid_map.SetMapConfig(ResultHelperParam.mMapFormatSettingCombine);
                            waferGrid_map.UpdateMap(waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo.Cast<DataStructureBase.ChipInfoBase>().ToList());
                            waferGrid_map.ShowInfo(mes, genMapNameAdd.ShowCombineResultSize);
                            Bitmap bitmap = null;
                            try
                            {
                                bitmap = waferGrid_map.ExportMapImage();//合档状态MAP图
                                if (bitmap != null)
                                {
                                    string savePath = OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\" + PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\" + waferID + ".bmp";
                                    string savePathForOutline = ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\CombineImgFlag" + mapName;

                                    if (!Directory.Exists(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\" + PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\"))
                                    {
                                        Directory.CreateDirectory(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\" + PublicFuctionMeth.FileType.CombineMapImg.ToString() + "\\");
                                    }
                                    bitmap.Save(savePath, System.Drawing.Imaging.ImageFormat.Png);
                                    if (!Directory.Exists(ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID))
                                    {
                                        Directory.CreateDirectory(ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID);
                                    }
                                    bitmap.Save(savePathForOutline, System.Drawing.Imaging.ImageFormat.Png);
                                    bitmap.Dispose();

                                }
                                else
                                {
                                    Log.Error("导出合档Map图对象为空");
                                }

                            }
                            catch (Exception ex)
                            {
                                Log.Error("生成合档状态Map图异常");
                                Log.Exception(ex);
                                bitmap?.Dispose();
                            }


                        }
                    }
                    #endregion
                    #region 合档完成Map
                    if (waferStatue.m_stfinshChipInfo.list_CombineOKChipInfo != null)
                    {
                        if (waferStatue.m_stfinshChipInfo.list_CombineOKChipInfo.Count > 0)
                        {
                            waferGrid_map.SetMapConfig(ResultHelperParam.mMapFormatSettingCombineOK);
                            waferGrid_map.UpdateMap(waferStatue.m_stfinshChipInfo.list_CombineOKChipInfo.Cast<DataStructureBase.ChipInfoBase>().ToList());
                            waferGrid_map.ShowInfo(mes, genMapNameAdd.ShowCombineResultSize);
                            Bitmap bitmap = null;
                            try
                            {

                                bitmap = waferGrid_map.ExportMapImage();//点测圆饼图显示
                                if (bitmap != null)
                                {
                                    string savePath = OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\" + waferID + ".bmp";
                                    string savePathForOutline = ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\CombineOKMapImgFlag" + mapName;

                                    if (!Directory.Exists(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\"))
                                    {
                                        Directory.CreateDirectory(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\" + PublicFuctionMeth.FileType.CombineOKMapImg.ToString() + "\\");
                                    }
                                    bitmap.Save(savePath, System.Drawing.Imaging.ImageFormat.Png);
                                    if (!Directory.Exists(ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID))
                                    {
                                        Directory.CreateDirectory(ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID);
                                    }
                                    bitmap.Save(savePathForOutline, System.Drawing.Imaging.ImageFormat.Png);
                                    bitmap.Dispose();

                                }
                                else
                                {
                                    Log.Error("合档OKMap图对象为空");
                                }

                            }
                            catch (Exception ex)
                            {
                                Log.Error("生成合档OKMap图异常");
                                Log.Exception(ex);
                                bitmap?.Dispose();
                            }

                        }
                    }

                    #endregion
                    #region 离散Map数据
                    if (waferStatue.m_stfinshChipInfo.list_CombineOKFilerChipInfp != null)
                    {
                        if (waferStatue.m_stfinshChipInfo.list_CombineOKFilerChipInfp.Count > 0)
                        {
                            waferGrid_map.SetMapConfig(ResultHelperParam.mMapFormatSettingCombineOK);
                            waferGrid_map.UpdateMap(waferStatue.m_stfinshChipInfo.list_CombineOKFilerChipInfp.Cast<DataStructureBase.ChipInfoBase>().ToList());
                            waferGrid_map.ShowInfo(mes, genMapNameAdd.ShowCombineResultSize);
                            Bitmap bitmap = null;
                            try
                            {
                                bitmap = waferGrid_map.ExportMapImage();
                                if (bitmap!=null)
                                {
                                    string savePath = OriDataPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferID + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg.ToString() + "\\" + waferID + ".bmp";
                                    string savePathForOutline = ResultColPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferID + "\\FilterCombineMapImgFlag" + mapName;

                                    if (!Directory.Exists(OriDataPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferID + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg.ToString()))
                                    {
                                        Directory.CreateDirectory(OriDataPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferID + "\\" + PublicFuctionMeth.FileType.FilterCombineMapImg.ToString());
                                    }
                                    bitmap.Save(savePath, System.Drawing.Imaging.ImageFormat.Png);
                                    if (!Directory.Exists(ResultColPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferID))
                                    {
                                        Directory.CreateDirectory(ResultColPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferID);
                                    }

                                    bitmap.Save(savePathForOutline, System.Drawing.Imaging.ImageFormat.Png);
                                    bitmap.Dispose();
                                }
                                else
                                {
                                    Log.Error("离散Map图对象为空");
                                }


                            }
                            catch (Exception ex)
                            {
                                Log.Error("生成离散Map图异常");
                                Log.Exception(ex);
                                if (bitmap != null)
                                    bitmap.Dispose();
                            }
                        }
                    }
                    #endregion
                    #endregion
                    string filePath = OriDataPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\WaferData.xml";
                    XMLSerializer<WaferStatue>.Save(waferStatue, filePath);
                    if (SaveDebugChipFiles)
                    {
                        #region 保存晶粒数组
                        Task.Run(() =>
                        {
                            if (cChipExpand != null && cChipExpand.expandParam.IsUse)
                            {
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_FontChipInfo, OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIFontNGExpandChipInfo.csv");
                            }
                            //写入原始点测文件
                            if (waferStatue.m_stfinshChipInfo.list_OriChipInfo != null)
                            {
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_OriChipInfo, OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriChipInfo.csv");
                            }
                            if (waferStatue.m_stfinshChipInfo.list_OriFontChipInfo != null)
                            {
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_OriFontChipInfo, OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriFontChipInfo.csv");
                            }
                            if (waferStatue.m_stfinshChipInfo.list_OriBackChipInfo != null)
                            {
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_OriBackChipInfo, OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriBackChipInfo.csv");
                            }

                            //写入合档状态文件
                            if (waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo != null)
                            {
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo, OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOICombineChipInfo.csv");
                            }
                            //写入合档状态文件
                            if (waferStatue.m_stfinshChipInfo.list_CombineStateChipInfo != null)
                            {
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_CombineStateChipInfo, OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOICombineStateChipInfo.csv");
                            }
                            //写入合档OK文件
                            if (waferStatue.m_stfinshChipInfo.list_CombineOKChipInfo != null)
                            {
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_CombineOKChipInfo, OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOICombineOKChipInfo.csv");
                            }
                            //写入离散合档AOI文件，这里应该使用二维数组转成List
                            if (waferStatue.m_stfinshChipInfo.list_CombineOKFilerChipInfp != null)
                            {
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_CombineOKFilerChipInfp, OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOICombineFilterChipInfo.csv");
                            }
                            if (waferStatue.m_stfinshChipInfo.list_FontChipExpandInfo != null && waferStatue.m_stfinshChipInfo.list_FontChipExpandInfo.Count > 0)
                            {
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_FontChipExpandInfo, OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIExpandChipInfo.csv");
                            }
                            string path = OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\SubChipCombineData";
                            if (Directory.Exists(path))
                            {
                                Directory.Delete(path, true);
                            }
                            foreach (OutReportManager.ChipInfosCombineData item in waferStatue.m_stfinshChipInfo.chipInfosCombineDatas)
                            {
                                Directory.CreateDirectory(path + "\\" + item.Name);
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(item.list_MainChipInfo, path + "\\" + item.Name + "\\MainChipInfo.csv");
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(item.list_SubChipInfo, path + "\\" + item.Name + "\\SubChipInfo.csv");
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(item.list_ChipCombineStatue, path + "\\" + item.Name + "\\StateChipInfo.csv");
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(item.list_ChipCombineOK, path + "\\" + item.Name + "\\CombineOKChipInfo.csv");
                            }
                            waferStatue.ClearChipInfoData();
                            waferStatue = null;
                        });
                        #endregion
                    }
                    else
                    {
                        Task.Run(() =>
                        {
                            //写入合档状态文件
                            if (waferStatue.m_stfinshChipInfo.list_CombineStateChipInfo != null)
                            {
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_CombineStateChipInfo, OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOICombineStateChipInfo.csv");
                            }
                            //写入合档状态文件
                            if (waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo != null)
                            {
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo, OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOICombineChipInfo.csv");
                            }
                            if (waferStatue.m_stfinshChipInfo.list_FontChipExpandInfo != null && waferStatue.m_stfinshChipInfo.list_FontChipExpandInfo.Count > 0)
                            {
                                PublicFuctionMeth.PublicFuctionMeths.WriteChipInfoList(waferStatue.m_stfinshChipInfo.list_FontChipExpandInfo, OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIExpandChipInfo.csv");
                            }
                            waferStatue.ClearChipInfoData();
                            waferStatue = null;
                        });
                    }

                }
                else
                {
                    Log.Info("无检测流程！！");
                    string UpLoadMes = "WaferData" + "," + waferData.CassetNO + "," + waferData.CassetID + "," + waferData.LayerNO + "," + "量测完成" + "," + waferData.InspectResult + "," + waferData.OCRWaferID;
                    if (ResultHelperParam.TcpClient.Client != null)
                    {
                        ResultHelperParam.TcpClient.SendData(UpLoadMes, Encoding.Default);
                    }
                    else
                    {
                        Log.Error("未连接至主程序,无法更新合档信息");
                    }
                }

           
              
                return true;

            }
            catch (Exception ex)
            {

                waferData.Statue = WaferResultStatue.离线合档失败;
                Log.Error("离线合档异常");
                Log.Exception(ex);

                string UpLoadMes = "WaferData" + "," + waferData.CassetNO + "," + waferData.CassetID + "," + waferData.LayerNO + "," + "离线合档异常" + "," + "NG" + "," + waferID;
                if (ResultHelperParam.TcpClient.Client != null)
                {
                    ResultHelperParam.TcpClient.SendData(UpLoadMes, Encoding.Default);
                }
                else
                {
                    Log.Error("未连接至主程序,无法更新合档信息");
                }
                
                outResultFileHelper = null;
                waferStatue = null;
                return false;
            }
            finally
            {
                waferGrid_map.Dispose();
                outResultFileHelper = null;
                waferGrid_map = null;
                Log.Info("合档流程结束" + waferID);
            }

        }
        public bool PauseWaferShow(CassetData.WaferData waferData, string cassetID, string waferID, string station)
        {
            WaferGrid waferGrid_map = new WaferGrid();

            InspectDataSummary.WaferStatue waferStatue;
            try
            {
                double InspectAllNum = 0;
                double InspectOKNum = 0;
                double InspectNGNum = 0;
                double InspectFAllNum = 0;
                double InspectFOKNum = 0;
                double InspectFNGNum = 0;
                double InspectBAllNum = 0;
                double InspectBOKNum = 0;
                double InspectBNGNum = 0;

                string ResultColPath = ResultHelperParam.ResultFileColDir;
                string OriDataPath = ResultHelperParam.OriFilePath;

                int readTime = 0;
                string mes = "";
                //读出料片数据
                do
                {
                    System.Threading.Thread.Sleep(500);
                    waferStatue = XMLSerializer<InspectDataSummary.WaferStatue>.Load(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                    readTime++;
                } while (waferStatue == null && readTime < 3);
                if (waferStatue == null)
                {
                    Log.Error("获取料片检测数据失败");
                    return false;
                }
                waferStatue.WaferID = waferID;
                waferStatue.ICChipID = waferData.ICChipID;


                if (!waferStatue.UnAllowInspect)//sunDH//
                {
                    waferData.Statue = WaferResultStatue.离线合档中;
                    Log.Info("开始进行合档,输出数据" + waferID);


                    PublicFuctionMeth.GenMapNameAdd genMapNameAdd = null;
                    if (!PublicFuctionMeth.GenMapNameAdd.Load(waferStatue.RecipeParamModelFilePath, out genMapNameAdd, out mes))
                    {
                        Log.Error("获取Map生成参数失败,请检查路径与参数:" + waferStatue.RecipeParamModelFilePath + mes);
                        return false;
                    }

                    waferData.RecipeParamModelFilePath = waferStatue.RecipeParamModelFilePath;
                    #region 生成名称
                    string mapName = "";
                    try
                    {
                        if (genMapNameAdd.appendTypes.Count == 0)
                        {
                            mapName += waferStatue.WaferID;//waferStatue.WaferID;
                        }
                        else
                        {
                            for (int i = 0; i < genMapNameAdd.appendTypes.Count; i++)
                            {
                                switch (genMapNameAdd.appendTypes[i])
                                {
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.片号:
                                        mapName += waferStatue.WaferID;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.镭刻码:
                                        mapName += waferStatue.LaserWaferID;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.站点:
                                        mapName += waferStatue.WaferStation;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.工序:
                                        mapName += waferStatue.WaferProcess;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.品名:
                                        mapName += waferStatue.RecipeName;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.批号:
                                        mapName += waferStatue.CassetID;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.月日时分秒:
                                        mapName += waferStatue.InspectEndTime.ToString("MMddHHmmss");
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.年月日时分秒:
                                        mapName += waferStatue.InspectEndTime.ToString("yyyyMMddHHmmss");
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.机台号:
                                        mapName += waferStatue.MachineID;
                                        break;
                                    case PublicFuctionMeth.GenMapNameAdd.AppendType.LotNumber:
                                        mapName += "LotNumber";
                                        break;
                                    default:
                                        break;
                                }
                                if (i != genMapNameAdd.appendTypes.Count - 1)
                                {
                                    mapName += genMapNameAdd.AppendSymbol;
                                }
                            }
                        }

                        mapName += genMapNameAdd.Subffix;

                    }
                    catch (Exception ex)
                    {
                        mapName = "GenMapNameError";
                    }
                    #endregion
                    #region 检测结果相关统计

                    PublicFuctionMeth.PublicFuctionMeths.ReadChipInfoList(OriDataPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOIFontChipInfo.csv", out waferStatue.m_stfinshChipInfo.list_FontChipInfo);

                    if (waferStatue.m_stfinshChipInfo.list_FontChipInfo != null && waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
                    {
                        PublicFuctionMeth.WaferMapOp.AnalyzeWaferNum(waferStatue.m_stfinshChipInfo.list_FontChipInfo, out InspectAllNum, out InspectNGNum, out InspectOKNum);
                    }
                    #endregion
                    #region 纯正面检测结果相关统计
                    PublicFuctionMeth.PublicFuctionMeths.ReadChipInfoList(OriDataPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\OriFontChipInfo.csv", out waferStatue.m_stfinshChipInfo.list_OriFontChipInfo);
                    if (waferStatue.m_stfinshChipInfo.list_OriFontChipInfo != null && waferStatue.m_stfinshChipInfo.list_OriFontChipInfo.Count > 0)
                    {
                        PublicFuctionMeth.WaferMapOp.AnalyzeWaferNum(waferStatue.m_stfinshChipInfo.list_OriFontChipInfo, out InspectFAllNum, out InspectFNGNum, out InspectFOKNum);
                    }
                    #endregion
                    #region 纯背面检测结果相关统计
                    PublicFuctionMeth.PublicFuctionMeths.ReadChipInfoList(OriDataPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\OriBackChipInfo.csv", out waferStatue.m_stfinshChipInfo.list_OriBackChipInfo);
                    if (waferStatue.m_stfinshChipInfo.list_OriBackChipInfo != null && waferStatue.m_stfinshChipInfo.list_OriBackChipInfo.Count > 0)
                    {
                        PublicFuctionMeth.WaferMapOp.AnalyzeWaferNum(waferStatue.m_stfinshChipInfo.list_OriBackChipInfo, out InspectBAllNum, out InspectBNGNum, out InspectBOKNum);
                    }
                    #endregion
                    #region 正检圆饼图生成

                    //3，生成圆饼图
                    if (waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count > 0)
                    {
                        waferGrid_map.SetMapConfig(ResultHelperParam.mMapFormatSettingAOI);
                        waferGrid_map.UpdateMap(waferStatue.m_stfinshChipInfo.list_FontChipInfo.Cast<DataStructureBase.ChipInfoBase>().ToList());
                        System.Drawing.Bitmap bitmap = waferGrid_map.ExportMapImage();
                        if (bitmap != null)
                        {
                            string savePath = OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIMapImg\\" + waferID + ".bmp";
                            string savePathForOutline = ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIMapImgFlag" + mapName;
                            try
                            {
                                if (!Directory.Exists(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIMapImg\\"))
                                {
                                    Directory.CreateDirectory(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\AOIMapImg\\");
                                }
                                bitmap.Save(savePath, System.Drawing.Imaging.ImageFormat.Png);
                                if (!Directory.Exists(ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID))
                                {
                                    Directory.CreateDirectory(ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\");
                                }
                                bitmap.Save(savePathForOutline, System.Drawing.Imaging.ImageFormat.Png);
                                bitmap.Dispose();
                            }
                            catch (Exception ex)
                            {
                                Log.Error("生成正检Map图异常");
                                Log.Exception(ex);
                                bitmap.Dispose();
                            }
                        }
                        else
                        {
                            Log.Error("Bitmap图片对象为空,晶粒数目" + waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count);
                        }
                    }
                    #endregion
                }
                else
                {
                    Log.Info("无检测流程！！");
                }

                waferGrid_map.Dispose();
                waferGrid_map = null;
                return true;

            }
            catch (Exception ex)
            {

                waferData.Statue = WaferResultStatue.离线合档失败;
                Log.Error("离线合档异常");
                Log.Exception(ex);

                string UpLoadMes = "WaferData" + "," + waferData.CassetNO + "," + waferData.CassetID + "," + waferData.LayerNO + "," + "离线合档异常" + "," + "NG" + "," + waferID;
                if (ResultHelperParam.TcpClient.Client != null)
                {
                    ResultHelperParam.TcpClient.SendData(UpLoadMes, Encoding.Default);
                }
                else
                {
                    Log.Error("未连接至主程序,无法更新合档信息");
                }
                waferGrid_map.Dispose();
                waferGrid_map = null;
                waferStatue = null;
                return false;
            }

        }
        public int OutMeasureResultFile(CassetData.WaferData waferData, string cassetID, string waferID, string station, WaferStatue waferStatue, DataStructure.CMeasureResult resultdata)
        {
            try
            {
                string ResultColPath = ResultHelperParam.ResultFileColDir;
                string OriDataPath = ResultHelperParam.OriFilePath;
                OutReportManager.OutResultFileHelper outResultFileHelper = new OutReportManager.OutResultFileHelper(waferData.RecipeParamModelFilePath);
                int OKNum = 0;
                int NGNum = 0;
                int AllNum = 0;
                foreach (var item in resultdata.list_MethorItemValue)
                {
                    if (item.ResultState.Contains("OK") || item.ResultState.Contains("ok") || item.ResultState.Contains(DataStructure.ResultStates.OK.ToString()))
                    {
                        OKNum++;
                    }
                    else
                    {
                        NGNum++;
                    }
                }
                AllNum = resultdata.list_MethorItemValue.Count;
                int OKPecent = 0;
                int NGPecent = 0;
                if (AllNum > 0)
                {
                    OKPecent = OKNum / AllNum;
                    NGPecent = NGNum / AllNum;
                }
                OutReportManager.ResultDispInfo resultDispInfo = new OutReportManager.ResultDispInfo();
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.产品ID.ToString(), waferStatue.WaferID));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.产品批号_料盒ID.ToString(), waferStatue.CassetID));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.芯片刻号.ToString(), waferStatue.ICChipID));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.工序.ToString(), waferStatue.WaferProcess));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.站点.ToString(), waferStatue.WaferStation));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.操作员名称.ToString(), waferStatue.OperatorID));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.机台编号.ToString(), waferStatue.MachineID));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测NG数.ToString(), NGNum));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测OK数.ToString(), OKNum));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月.ToString(), resultdata.InspectStartTime.ToString("yyyy年MM月")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日.ToString(), resultdata.InspectStartTime.ToString("yyyy/MM/dd")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日时分.ToString(), resultdata.InspectStartTime.ToString("yyyy/MM/dd HH:mm")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日时分秒.ToString(), resultdata.InspectStartTime.ToString("yyyy/MM/dd HH:mm:ss")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_时分秒.ToString(), resultdata.InspectStartTime.ToString("HH:mm:ss")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测总数.ToString(), AllNum));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月.ToString(), resultdata.InspectEndTime.ToString("yyyy年MM月")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日.ToString(), resultdata.InspectEndTime.ToString("yyyy/MM/dd")));

                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日时分.ToString(), resultdata.InspectEndTime.ToString("yyyy/MM/dd HH:mm")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日时分秒.ToString(), resultdata.InspectEndTime.ToString("yyyy/MM/dd HH:mm:ss")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_时分秒.ToString(), resultdata.InspectEndTime.ToString("HH:mm:ss")));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测良率.ToString(), OKPecent));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.运行时间.ToString(), resultdata.InspectTime));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.运行时间_分秒毫秒.ToString(), resultdata.InspectedTime.TotalSeconds));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.配方名称.ToString(), waferStatue.RecipeName));
                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.All量测数据.ToString(), ""));
                OutReportManager.OutResultFileDatas OutResultFileDatas = new OutReportManager.OutResultFileDatas();
                //string resultFileColDir = HW.Instance.basicParam.ResultFileColDir + "\\" + resultdata.CassertteNo + "\\" + resultdata.WaferID;
                string resultFileColDir = ResultColPath + "\\" + cassetID + "$" + station + "\\" + waferID;
                string resultbaseDir = OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID;
                outResultFileHelper.OutNeedMeasureFile(ref resultDispInfo, resultdata.list_MethorItemValue, resultdata.cryResult,
                                                                 resultbaseDir, out OutResultFileDatas, resultFileColDir);
            }
            catch (Exception ex)
            {
                //waferData.Statue = WaferResultStatue.离线合档失败;
                Log.Error("量测报表生成异常");
                Log.Exception(ex);
                return -1;
            }
            return 0;
        }
        public bool DeleteCombineFile(CassetData.WaferData waferData)
        {
            try
            {
                if (waferData.FinalWaferID != string.Empty)
                {
                    if (Directory.Exists(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\Report"))
                    {
                        Directory.Delete(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\Report", true);
                    }
                    if (Directory.Exists(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\Probe"))
                    {
                        Directory.Delete(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\Probe", true);
                    }

                    if (File.Exists(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID+ "\\ReviewChipInfo.csv"))
                    {
                        File.Delete(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\ReviewChipInfo.csv");
                    }
                    if (File.Exists(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\AOIReviewChipInfo.csv"))
                    {
                        File.Delete(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID + "\\AOIReviewChipInfo.csv");
                    }
                }
                else if (waferData.OCRWaferID != string.Empty)
                {
                    if (Directory.Exists(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\Report"))
                    {
                        Directory.Delete(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\Report", true);
                    }
                    if (Directory.Exists(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\Probe"))
                    {
                        Directory.Delete(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\Probe", true);
                    }
                    if (File.Exists(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\ReviewChipInfo.csv"))
                    {
                        File.Delete(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\ReviewChipInfo.csv");
                    }
                    if (File.Exists(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\AOIReviewChipInfo.csv"))
                    {
                        File.Delete(ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID + "\\AOIReviewChipInfo.csv");
                    }
                }


                if (Directory.Exists(ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID))
                {
                    Directory.Delete(ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.OCRWaferID, true);
                }
                if (Directory.Exists(ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID))
                {
                    Directory.Delete(ResultHelperParam.ResultFileColDir + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + waferData.FinalWaferID, true);
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("删除已有数据时异常,请排除是否打开相关文件或文件夹!!!!");
                Log.Exception(ex);
                return false;
            }

        }
        public WaferStatue GetWaferResult(CassetData.WaferData waferData, string cassetID, string waferID, string station)
        {
            WaferStatue waferStatue;
            int readTime = 0;

            string ResultColPath = ResultHelperParam.ResultFileColDir;
            string OriDataPath = ResultHelperParam.OriFilePath;

            //读出料片数据
            do
            {
                Thread.Sleep(1000);
                waferStatue = DataStructure.XMLSerializer<WaferStatue>.Load(OriDataPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                readTime++;
            } while (waferStatue == null && readTime < 3);
            if (waferStatue == null)
            {
                Log.Error("获取料片检测数据失败");
                return null;
            }
            waferStatue.WaferID = waferID;
            waferStatue.ICChipID = waferData.ICChipID;
            return waferStatue;
        }
        /// <summary>
        /// 移动原始数据文件夹至新ID
        /// </summary>
        /// <param name="waferData"></param>
        /// <param name="oriName"></param>
        /// <param name="newName"></param>
        /// <returns></returns>
        public bool MoveOriDataDir(CassetData.WaferData waferData, string oriName, string newName)
        {
            try
            {
                string oriDataDir = ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + oriName + "\\";
                string newDataDir = ResultHelperParam.OriFilePath + "\\" + waferData.CassetID + "$" + waferData.WaferStation + "\\" + newName + "\\";
                if (oriName != newName)
                {
                    #region 将文件复制一份至原来路径
                    //判断T:\\data里有没有相同WaferID的料片
                    if (Directory.Exists(oriDataDir))
                    {
                        DirectoryInfo directoryInfo1 = new DirectoryInfo(oriDataDir);

                        if (Directory.Exists(newDataDir))
                        {
                            bool DelFinish = false;
                            Task.Run(new Action(() =>
                            {
                                try
                                {
                                    Log.Error("文件夹:" + newDataDir + "_已存在准备删除");
                                    Directory.Delete(newDataDir, true);
                                    DelFinish = true;

                                }
                                catch (Exception ex)
                                {
                                    Log.Error("删除已有文件夹:" + newDataDir + "异常");
                                    Log.Exception(ex);
                                    DelFinish = true;
                                }

                            }));
                            while (!DelFinish)
                            {
                                Log.Info("文件夹:" + newDataDir + "_删除中");
                                Thread.Sleep(1000);
                            }
                        }
                        int moveTime = 0;
                        MoveOriDir:
                        try
                        {
                            if (directoryInfo1.Exists)
                            {
                                moveTime++;
                                int fileNum = 0;
                                FileInfo[] files;
                                while (true)
                                {
                                    files = directoryInfo1.GetFiles("*.*", SearchOption.AllDirectories);
                                    //防止文件夹中还有NG小图正在写入无法移动文件夹
                                    if (files.Length == fileNum)
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        fileNum = files.Length;
                                        Thread.Sleep(5000);
                                    }
                                }
                                directoryInfo1.Create();
                                directoryInfo1.MoveTo(newDataDir);
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error("修改匹配ID时移动原始数据文件夹异常" + moveTime + "次");
                            Log.Exception(ex);
                            if (moveTime > 3)
                            {
                                Log.Error("修改匹配ID时移动原始数据文件夹异常次数过多" + moveTime + "次");
                                Log.Error("请检查是否打开了对应文件夹:" + directoryInfo1.FullName);
                                return false;
                            }
                            goto MoveOriDir;
                        }

                    }
                    #endregion
                }
                return true;

            }
            catch (Exception ex)
            {
                Log.Error("离线合档移动数据异常");
                Log.Exception(ex);
                return false;
            }

        }
      

        #endregion

        public void Dispose()
        {
            cancellationToken.Cancel();
            if (task_CryNgImgLoad.IsCompleted)
            {
                task_CryNgImgLoad.Dispose();
            }
        }
    }
    public class OutLineResultHelperParam
    {
        public enum ManagerType
        {
            单片管理,
            整批管理,
        }

        /// <summary>
        /// tcp
        /// </summary>
        public ITcpClient TcpClient = new ITcpClient();

        /// <summary>
        /// 多档合一tcp
        /// </summary>
        public ITcpClient CombinesTcpClient = new ITcpClient();



        [CategoryAttribute("功能参数"), DisplayName("异常良率通知")]
        public bool NGCalling { get; set; } = true;


        /// <summary>
        /// 批次异常不下机
        /// </summary>
        [CategoryAttribute("功能参数"), DisplayName("批次异常不上传")]
        public bool LotErrorNoUpload { get; set; } = true;
        [CategoryAttribute("功能参数"), DisplayName("整批完成通知")]
        public bool LotFinish { get; set; } = true;
        [CategoryAttribute("功能参数"), DisplayName("料框窗体存储最大数目")]
        public int SaveCassetFormNum { get; set; } = 50;
        [CategoryAttribute("功能参数"), DisplayName("料框窗体存储最大数目")]
        public int SaveCassetFormNumMax { get; set; } = 100;
        [CategoryAttribute("功能参数"), DisplayName("是否全匹配")]
        public bool IsMatchAllOCRID { get; set; } = false;
        #region 集合文件相关
        [CategoryAttribute("集合文件"), DisplayName("结果文件集合路径")]
        public string ResultFileColDir { get; set; } = "E:\\WaferResult";
        [CategoryAttribute("集合文件"), DisplayName("结果文件集合名称")]
        public string ResultFileColName { get; set; } = "ResultColFile.csv";

        [CategoryAttribute("集合文件"), DisplayName("文件后缀")]
        public string FileSuffix { get; set; } = ".xml";
        [CategoryAttribute("集合文件"), DisplayName("分割符")]
        public char Decollator { get; set; } = ',';
        [CategoryAttribute("集合文件"), DisplayName("数据起始行")]
        public int FirstDataIndex { get; set; } = 1;
        [CategoryAttribute("集合文件"), DisplayName("标题行")]
        public int HeadTextIndex { get; set; } = 0;
        #endregion

        [CategoryAttribute("上传配置"), DisplayName("整批上传")]
        public bool IsUploadWhenAll { get; set; } = false;
        [CategoryAttribute("上传配置"), DisplayName("判断抽测数")]
        public bool IsJudgeInspectNum { get; set; } = false;
        [CategoryAttribute("上传配置"), DisplayName("判断量测数")]
        public bool IsJudgeAlignNum { get; set; } = false;

        public bool IsUpload = false;

        /// <summary>
        /// 批次异常不下机
        /// </summary>
        [CategoryAttribute("上传配置"), DisplayName("批次异常不下机")]
        public bool LotErrorNoEnter { get; set; } = true;
        /// <summary>
        /// 批次异常不下机
        /// </summary>
        [CategoryAttribute("上传配置"), DisplayName("料片NG不上传")]
        public bool WaferNGNoUpload { get; set; } = true;


        [CategoryAttribute("卡控报表"), DisplayName("是否卡控报表")]
        public bool IsJudgeUnUpload { get; set; } = true;

        #region 信息校准
        /// <summary>
        /// 片号列ID
        /// </summary>
        [CategoryAttribute("信息校准"), DisplayName("片号列标识")]
        public string WaferIDFlag { get; set; } = "片号";
        [CategoryAttribute("信息校准"), DisplayName("抽测列标识")]
        public string InspectFlag { get; set; } = "TEST";
        [CategoryAttribute("信息校准"), DisplayName("量测列标识")]
        public string AlignFlag { get; set; } = "ALIGN";
        /// <summary>
        /// 是否存在过渡片号
        /// </summary>
        [CategoryAttribute("信息校准"), DisplayName("存在过渡片号ID")]
        public bool IsExitTranWafer { get; set; } = true;
        /// <summary>
        /// 镭刻列ID
        /// </summary>
        [CategoryAttribute("信息校准"), DisplayName("过渡片号ID列标识")]
        public string LaserIDFlag { get; set; } = "镭刻号";

        [CategoryAttribute("信息校准"), DisplayName("存在芯片刻号")]
        public bool IsExitICID { get; set; } = false;
        [CategoryAttribute("信息校准"), DisplayName("芯片刻号列标识")]
        public string ICChipIDFlag { get; set; } = "芯片刻号";

        /// <summary>
        /// 是否存在过渡片号
        /// </summary>
        [CategoryAttribute("信息校准"), DisplayName("存在文件层数")]
        public bool IsExitLayNo { get; set; } = false;
        /// <summary>
        /// 镭刻列ID
        /// </summary>
        [CategoryAttribute("信息校准"), DisplayName("层数列标识")]
        public string LayNoFlag { get; set; } = "LayNo";
        #endregion

        private PublicFuctionMeth.FileType showImgType = PublicFuctionMeth.FileType.AOIMapImg;
        [CategoryAttribute("展示Map设置"), DisplayName("展示Map")]
        public PublicFuctionMeth.FileType ShowImgType
        {
            get
            {
                return showImgType;
            }
            set
            {
                if ((int)value < (int)PublicFuctionMeth.FileType.AOIMapImg)
                {
                    showImgType = PublicFuctionMeth.FileType.AOIMapImg;
                }
                else
                {
                    showImgType = value;
                }
            }
        }


        public int mMapBackColr = 0;
        [CategoryAttribute("展示Map设置"), DisplayName("Map背景色")]
        [XmlIgnore]
        public Color MapBackColor
        {
            get
            {
                return Color.FromArgb(mMapBackColr);
            }
            set
            {
                mMapBackColr = value.ToArgb();
                SetMapSetting();
            }
        }


        public int mMapSize = 20;
        [CategoryAttribute("展示Map设置"), DisplayName("Map图片大小")]
        [XmlIgnore]
        public int MapSize
        {
            get
            {
                return mMapSize;
            }
            set
            {
                mMapSize = value;
                SetMapSetting();
            }
        }


        [CategoryAttribute("系统参数"), DisplayName("1.片号ID匹对"), Description("开启后根据获取到的调档文件进行匹配ID")]
        public bool MatchWaferID { get; set; } = true;

        [CategoryAttribute("系统参数"), DisplayName("2.检测数据原路径")]
        public string OriFilePath { get; set; } = "D:\\Data";
        [CategoryAttribute("系统参数"), DisplayName("3.检测配方路径")]
        public string RecipeParamFilePath { get; set; } = "D:\\RecipeParam\\";

        [CategoryAttribute("系统参数"), DisplayName("4.默认料盒名称")]
        public string DefaultCassetID { get; set; } = "DefaultCasset";
        [CategoryAttribute("系统参数"), DisplayName("5.管理方式")]
        public ManagerType ManagerTypes { get; set; } = ManagerType.整批管理;

        [CategoryAttribute("系统参数"), DisplayName("6.窗体料片存储数目")]
        public int FormWaferSaveNum { get; set; } = 30;
        [CategoryAttribute("系统参数"), DisplayName("7.窗体料片按层数进行排序")]
        public bool SortByLayNo { get; set; } = true;
        [CategoryAttribute("系统参数"), DisplayName("9.ID不匹配时暂停合档输出")]
        public bool PauseOutWhenIDMatchless { get; set; } = true;

        [CategoryAttribute("系统参数"), DisplayName("10.像素大小")]
        public double cameraPixel { get; set; } = 0;

        //public CryDefectReview.CryDefectReviewHelperParam ReviewParam { get; set; } = new CryDefectReview.CryDefectReviewHelperParam();


        public CryDefectReview.CryDefectReviewHelper ReviewHelper { get; set; } = new CryDefectReview.CryDefectReviewHelper();


        /// <summary>
        /// 料框数据
        /// </summary>
        public List<CassetData> cassetDatas = new List<CassetData>();
        #region Map图设置数据
        /// <summary>
        /// 主map图设置数据
        /// </summary>
        public MapFormatSetting mMapFormatSettingAOI = new MapFormatSetting();
        /// <summary>
        /// 辅map图设置数据
        /// </summary>
        public MapFormatSetting mMapFormatSettingBack = new MapFormatSetting();
        /// <summary>
        /// 原始档案map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingOri = new MapFormatSetting();
        /// <summary>
        /// 合档map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingCombine = new MapFormatSetting();
        /// <summary>
        /// 合档状态Map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingCombineState = new MapFormatSetting();
        /// <summary>
        /// 合档完成map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingCombineOK = new MapFormatSetting();


        public List<PublicFuctionMeth.MapSettingColItem> mapSettingColItems = new List<PublicFuctionMeth.MapSettingColItem>();
        public List<MapFormatSetting> CombineCheckParamMapSetting = new List<MapFormatSetting>();
        public PublicFuctionMeth.MapSettingColItem GetMapSetColItem(int i)
        {

            while (mapSettingColItems.Count < i)
            {
                mapSettingColItems.Add(new PublicFuctionMeth.MapSettingColItem());
            }

            return mapSettingColItems[i];
        }
        public void SetMapSetting()
        {
            mMapFormatSettingAOI.BackColor = MapBackColor;
            mMapFormatSettingAOI.BmpDieSize = MapSize;

            mMapFormatSettingBack.BackColor = MapBackColor;
            mMapFormatSettingBack.BmpDieSize = MapSize;

            mMapFormatSettingOri.BackColor = MapBackColor;
            mMapFormatSettingOri.BmpDieSize =MapSize;

            mMapFormatSettingCombine.BackColor = MapBackColor;
            mMapFormatSettingCombine.BmpDieSize = MapSize;

            mMapFormatSettingCombineState.BackColor = MapBackColor;
            mMapFormatSettingCombineState.BmpDieSize = MapSize;

            foreach (PublicFuctionMeth.MapSettingColItem item in mapSettingColItems)
            {

                
                item.mMapFormatSettingMain.BackColor = MapBackColor;
                item.mMapFormatSettingMain.BmpDieSize = MapSize;

                item.mMapFormatSettingResult.BackColor = MapBackColor;
                item.mMapFormatSettingResult.BmpDieSize = MapSize;

                item.mMapFormatSettingState.BackColor = MapBackColor;
                item.mMapFormatSettingState.BmpDieSize = MapSize;

                item.mMapFormatSettingSub.BackColor = MapBackColor;
                item.mMapFormatSettingSub.BmpDieSize = MapSize;

            
            }

        }
        #endregion
    }
 
    public class CassetData
    {
        public CassetData() { }
        public CassetData(string cassetName, string cassetNo, string station, List<string> Data, string HeadText)
        {
            this.CassetName = cassetName;
            this.Data = Data;
            this.HeadText = HeadText;
            this.CassetNo = cassetNo;
            this.Station = station;
        }
        public string CassetName;
        public string CassetNo;
        public string HeadText;
        public string Station;
        public string recipeName;
        public List<string> Data = new List<string>();

        [XmlIgnore]
        public List<CassetData> SubCassetDatas = new List<CassetData>();

        public BindingList<WaferData> waferDatas = new BindingList<WaferData>();

        public BindingList<WaferData> waferNGDatas = new BindingList<WaferData>();


        /// <summary>
        /// 获取检测完的数据信息
        /// </summary>
        /// <param name="isJudge">是否判断抽检</param>
        /// <param name="judgeIndex">抽检设置索引</param>
        /// <returns></returns>
        public int GetInspectedCount()
        {
            int inspectCountNow = waferDatas.Count;
            if (SubCassetDatas.Count > 0)//存在另外一批的数据
            {
                foreach (var item in SubCassetDatas)
                {
                    inspectCountNow += item.waferDatas.Count;
                }
            }
            return inspectCountNow;
        }
        /// <summary>
        /// 获取检测完成的数目
        /// </summary>
        /// <param name="mes"></param>
        /// <returns></returns>
        public bool JudgeWaferFinishStatue(out string mes)
        {
            mes = "";
            foreach (CassetData.WaferData item in waferDatas)
            {
                if ((int)item.Statue < (int)WaferResultStatue.ID匹配)
                {
                    mes += CassetName + ":" + item.OCRWaferID + "状态不符,无法上传";
                    return false;
                }
            }
            if (SubCassetDatas.Count > 0)
            {
                foreach (var item in SubCassetDatas)
                {
                    foreach (CassetData.WaferData waferItem in item.waferDatas)
                    {
                        if ((int)waferItem.Statue < (int)WaferResultStatue.ID匹配)
                        {
                            mes += item.CassetName + ":" + waferItem.OCRWaferID + "状态不符,无法上传";
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// 获取检测完成的数目
        /// </summary>
        /// <param name="mes"></param>
        /// <returns></returns>
        public bool IsInspectResultOK(out string mes)
        {
            bool isNG = false;
            mes = "";
            foreach (CassetData.WaferData item in waferDatas)
            {
                if (item.InspectResult == "NG")
                {
                    isNG = true;
                    mes += item.FinalWaferID + "检测结果NG,不进行下机操作";
                    break;
                }
            }
            if (isNG)
            {
                return false;
            }
            if (SubCassetDatas.Count > 0)
            {
                foreach (CassetData item in SubCassetDatas)
                {
                    foreach (var waferItem in item.waferDatas)
                    {
                        if (waferItem.InspectResult == "NG")
                        {
                            isNG = true;
                            mes += waferItem.FinalWaferID + "检测结果NG,不进行下机操作";
                            break;
                        }
                    }
                }
            }
            if (isNG)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取量测完的数目
        /// </summary>
        /// <returns></returns>
        public int GetAlignCount()
        {
            int alignNum = 0;
            IEnumerable<CassetData.WaferData> waferData = waferDatas.Where(s => s.IsAlign == true);
            alignNum = waferData.Count();

            if (SubCassetDatas.Count > 0)//存在另外一批的数据
            {
                foreach (var item in SubCassetDatas)
                {
                    waferData = item.waferDatas.Where(s => s.IsAlign == true);
                    alignNum += waferData.Count();
                }
            }
            return alignNum;
        }
        public class WaferData : INotifyPropertyChanged
        {
            [DisplayName("量测"), ReadOnly(true)]
            public bool IsAlign { get; set; } = false;

            [DisplayName("合档状态"), ReadOnly(true)]
            public bool CombineStatue { get; set; } = false;

            WaferResultStatue statue = WaferResultStatue.未匹配ID;
            [DisplayName("状态"), ReadOnly(true)]
            public WaferResultStatue Statue
            {
                get { return statue; }
                set { statue = value; NotifyPropertyChanged("Statue"); }
            }
            [DisplayName("检测结果"), ReadOnly(true)]
            public string InspectResult { get; set; } = "";

            [DisplayName("OCR片号ID"), ReadOnly(true)]
            public string OCRWaferID { get; set; } = "";

            string finalWaferID = "";
            [DisplayName("最终片号ID"), ReadOnly(true)]
            public string FinalWaferID
            {
                get
                {
                    return finalWaferID;
                }
                set
                {
                    finalWaferID = value;
                    NotifyPropertyChanged("FinalWaferID");
                }
            }
            string judgeMes = "";
            [DisplayName("判断信息"), ReadOnly(true)]
            public string JudgeMes
            {
                get
                {
                    return judgeMes;
                }
                set
                {
                    judgeMes = value;
                    NotifyPropertyChanged("JudgeMes");
                }
            }


            string laserWaferID = "";
            [DisplayName("匹配镭刻ID"), ReadOnly(true)]
            public string LaserWaferID
            {
                get
                {
                    return laserWaferID;
                }
                set
                {
                    laserWaferID = value;
                    NotifyPropertyChanged("LaserWaferID");
                }
            }
            [DisplayName("良率"), ReadOnly(true)]
            public string ResultData { get; set; } = "";
            [DisplayName("料盒名称"), ReadOnly(true)]
            public string CassetID { get; set; } = "";

            [DisplayName("料盒序号"), ReadOnly(true)]
            public string CassetNO { get; set; } = "";
            [DisplayName("料层"), ReadOnly(true)]
            public int LayerNO { get; set; } = 1;
            string recipeName = "";
            [DisplayName("配方名称"), ReadOnly(true)]
            public string RecipeName
            {
                get
                {
                    return recipeName;
                }
                set
                {
                    recipeName = value;
                }
            }



            /// <summary>
            /// 机台名称
            /// </summary>
            public string MachineID = "DZ";
            /// <summary>
            /// 操作员ID
            /// </summary>
            public string OPID = "HANS";
            /// <summary>
            /// 站点
            /// </summary>
            public string WaferStation = "AOI";
            /// <summary>
            /// 芯片刻号,跟随片号移动
            /// </summary>
            public string ICChipID = "Null";

            /// <summary>
            /// 配方参数模板路径
            /// </summary>
            public string RecipeParamModelFilePath = "";

            public event PropertyChangedEventHandler PropertyChanged;
            /// <summary>
            /// 该方法由每个属性Set访问器调用。
            /// </summary>
            /// <param name="propertyName"></param>
            private void NotifyPropertyChanged(string propertyName = "")
            {
                try
                {
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
                }
                catch (Exception ex)
                {
                    //Log.Error("UI属性:" + propertyName + "刷新失败");
                    //Log.Exception(ex);
                }

            }
            public override string ToString()
            {
                return FinalWaferID;
            }
        }
    }
}
