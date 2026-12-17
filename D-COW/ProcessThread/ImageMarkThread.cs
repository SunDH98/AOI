/**********************************************

      类 名 称:ImageMarkThread
      命名空间:D_COW.ProcessThread
      创建时间:2021/4/29 10:47:21
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HalconDotNet;
using InspectDataSummary;

namespace D_AOISystem.ProcessThread
{
    public class ImageMarkThread
    {
        Thread imageMark;

        bool isRuning = true;

        //串行操作，不再开辟线程处理
        public static List<ImageDataConvert> ImageDataConvertList = new List<ImageDataConvert>();         //每个位置的一组图


        public ImageMarkThread()
        {
            imageMark = new Thread(ImageMark);
            imageMark.IsBackground = true;
            imageMark.Name = "图像打标签线程";
            imageMark.Start();
        }


        public static void ClearTempData()
        {
            foreach (ImageDataConvert item in ImageDataConvertList)
            {
                item.Dispose();
            }
            ImageDataConvertList.Clear();
        }


        public void ImageMark()
        {
            ImageDataConvert _ImageDataConvert;
            int ImageIndex = 0;
            StringBuilder filename = new StringBuilder();
            StringBuilder ImagePath=new StringBuilder();
            while (isRuning)
            {
                Thread.Sleep(10);
                try
                {
                    if (DataCenter.SnapPositionQueue.Count > 0)
                    {
                        filename.Clear();
                        DataCenter.SnapPositionQueue.TryDequeue(out _ImageDataConvert);//位置信息出队
                        // 图像格式格式5_6_0_1
                        filename.Append(_ImageDataConvert.Row.ToString());
                        filename.Append("_");
                        filename.Append(_ImageDataConvert.Column.ToString()); 
                        filename.Append("_"); 
                        filename.Append(_ImageDataConvert.CameraID.ToString());
                        filename.Append("_");
                        filename.Append(_ImageDataConvert.ImageID.ToString());

                        string waferID = _ImageDataConvert.WaferID;
                        string cassetID = _ImageDataConvert.CassetID;

                        //获取此id的wafer状态
                        if (WaferManage.Instance.wafer_shoting.WaferID != waferID)
                        {
                            WaferManage.Instance.wafer_shoting = WaferManage.Instance.FindReadyWafer(waferID);
                        }
                        //待补充，获取pc号和图片地址
                        ImageIndex = WaferManage.Instance.wafer_shoting.LightType[ImageDataConvertList.Count];

                        int count = 0;
                        bool getImage = false;
                        do
                        {
                            if (ImageIndex == 1 && DataCenter.OriginImageQueue.Count > 0)
                            {
                                DataCenter.OriginImageQueue.TryDequeue(out _ImageDataConvert.m_ImageData);
                                getImage = true;
                            }
                            else if (ImageIndex == 2 && DataCenter.OriginImageBackQueue.Count > 0)
                            {
                                DataCenter.OriginImageBackQueue.TryDequeue(out _ImageDataConvert.m_ImageData);
                                getImage = true;
                            }
                            else
                            {
                                count++;
                                Thread.Sleep(100);
                            }
                        } while (count < 200 && !getImage);
                        if (!getImage)
                        {
                            Log.Error("自动获取图像超时");
                            continue;
                        }
                        int pcIndex = -1;
                   
                        int lightCount = WaferManage.Instance.wafer_shoting.LightCount;

                        string saveDirPath = HW.Instance.systemParam.ImageSavePath; //离线流程版本，图片存在固定位置

                        if (!Directory.Exists(saveDirPath))
                        {
                            Directory.CreateDirectory(saveDirPath);
                        }
                        ImagePath.Clear();
                        ImagePath.Append(saveDirPath);       
                        ImagePath.Append("\\");
                        ImagePath.Append(waferID);
                        ImagePath.Append("\\Front\\");
                        ImagePath.Append(filename);
                        ImagePath.Append(".");
                        ImagePath.Append(HW.Instance.systemParam.SaveImageFormat);/* ".hobj"*/
                        //单点位添加数据
                        ImageDataConvertList.Add(new ImageDataConvert(_ImageDataConvert.Row, _ImageDataConvert.Column, _ImageDataConvert.positionrow, _ImageDataConvert.positioncol, _ImageDataConvert.m_ImageData,
                                                     _ImageDataConvert.CameraID, _ImageDataConvert.ImageID, pcIndex, ImagePath.ToString(), cassetID, waferID, _ImageDataConvert.RecipeName, _ImageDataConvert.WorkStation, lightCount));


                        //单点位数据如果大于单点位拍照个数，则加入队列
                        if (ImageDataConvertList.Count >= lightCount)
                        {
                            DataCenter.ImageDataListForSaveImageQueue.Enqueue(ImageDataConvertList);

                            Interlocked.Add(ref WaferManage.Instance.wafer_shoting.snapPosNumSup, 1);

                            WaferManage.Instance.wafer_shoting.SnapPosNum = WaferManage.Instance.wafer_shoting.snapPosNumSup;

                            ImageDataConvertList = new List<ImageDataConvert>();
                        }
                    }
                }
                catch (Exception ex)
                {
                    int i = 0;
                    Log.Error("标记图片异常");
                    Log.Exception(ex);
                }
            }
        }

        public bool SaveImage(List<ImageDataConvert> ImageList)
        {
            if (HW.Instance.systemParam.stationType == StationType.master)
            {
                try
                {
                    if (ImageList.Count > 0)
                    {
                        string dirPath = Path.GetDirectoryName(ImageList[0].ImagePath);
                        if (!Directory.Exists(dirPath))
                        {
                            Directory.CreateDirectory(dirPath);
                        }
                        
                        foreach (ImageDataConvert item in ImageList)
                        {
                            bool isWriteOk = false;
                            string errMsg = string.Empty;
                            switch (HW.Instance.systemParam.SaveImageFormat)
                            {
                                case ImageFormat.bmp:
                                    {
                                        HObject img;
                                        isWriteOk = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(item.m_ImageData.CameraIndex, item.m_ImageData, out img, out errMsg);
                                        if (!isWriteOk)
                                        {
                                            Log.Error("存图时转码失败:" + errMsg);
                                            foreach (ImageDataConvert ho in ImageList)
                                            {
                                                ho.Dispose();
                                            }
                                            img.Dispose();
                                            return false;
                                        }
                                        HOperatorSet.WriteImage(img, "bmp", 0, item.ImagePath);
                                        img.Dispose();
                                    }
                                    break;
                                case ImageFormat.hobj:
                                    {
                                        HObject img;
                                        isWriteOk = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(item.m_ImageData.CameraIndex, item.m_ImageData, out img, out errMsg);
                                        if (!isWriteOk)
                                        {
                                            Log.Error("存图时转码失败:" + errMsg);
                                            foreach (ImageDataConvert ho in ImageList)
                                            {
                                                ho.Dispose();
                                            }
                                            img.Dispose();
                                            return false;
                                        }
                                        HOperatorSet.WriteImage(img, "hobj", 0, item.ImagePath);
                                        img.Dispose();
                                    }
                                    break;
                                case ImageFormat.raw:
                                    {
                                        try
                                        {
                                            isWriteOk = ImageConvertCenter.ImageConvertHelper.Instance.WriteBytes(item.m_ImageData.bytes, item.m_ImageData.DataLength, item.ImagePath, out errMsg);
                                            if (!isWriteOk)
                                            {
                                                if (ImageList != null)
                                                {
                                                    foreach (ImageDataConvert ho in ImageList)
                                                    {
                                                        ho.Dispose();
                                                    }
                                                }
                                                Log.Error("存图异常:: " + item.m_ImageData.bytes.Length + "_" + errMsg);
                                                return false;
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Log.Error("存图异常:: " + item.Row + "|" + item.Column + "|" + item.ImageID + item.m_ImageData.bytes.Length + "_" + errMsg);
                                            Log.Exception(ex);
                                        }
                                    }
                                    break;
                                default:
                                    break;
                            }
                        }

                        ImageDataConvert imageData = ImageList[0];
                        WaferStatue wafer;
                        if (WaferManage.Instance.wafer_shoting.WaferID != imageData.WaferID)
                        {
                            wafer = WaferManage.Instance.FindReadyWafer(imageData.WaferID);
                        }
                        else
                        {
                            wafer = WaferManage.Instance.wafer_shoting;
                        }

                        Interlocked.Add(ref wafer.ImgWriteNumSup, 1);
                        wafer.ImgWriteNum = wafer.ImgWriteNumSup;
                    
                        int lightTimes = ImageList.Count();

                        //获取此id的wafer状态
                        string RecipeName = wafer.RecipeName;

                        string filename = imageData.Row.ToString() + "|#|" + imageData.Column.ToString() + "|#|" + imageData.positionrow.ToString() + "|#|" + imageData.positioncol.ToString() + "|#|" + imageData.CameraID.ToString() + "|#|" + lightTimes.ToString() + "|#|" + imageData.WaferID + "|#|" + RecipeName + "|#|" + imageData.CassetID + "|#|" + imageData.WorkStation;

                        imageData.SetImageMes(filename);
                        lock (wafer.lockObj)
                        {
                            //添加图片信息列表
                            wafer.ImageFileInfoList.Add(filename);
                            wafer.debugParam.ImageFileInfoListCopy.Add(filename);
                        }
                        Interlocked.Add(ref wafer.debugParam.SendImgNum, 1);

                        return true; //分离式计算，屏蔽下方
                    }
                    else
                    {
                        Log.Info("存图过程发现图像List数目小于0");
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    Log.Info("存图异常" + ex.ToString());
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public int GetPcNum()
        {
            return HW.Instance.TcpServer.clients.Sum(s => (s.OpenFlag == true && s.ConntectStatus == true) ? 1 : 0);
        }

        public List<TcpNetClientMessage> GetPc()
        {
            return HW.Instance.TcpServer.clients.FindAll(s => s.OpenFlag == true);
        }

    }

}

