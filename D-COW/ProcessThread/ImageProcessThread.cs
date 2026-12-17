/**********************************************

      类 名 称:ImageProcessThread
      命名空间:D_COW.ProcessThread
      创建时间:2021/4/29 11:29:02
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using DataStructure;
using System.Windows.Forms;
using System.Threading;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using InspectDataSummary;
using RecipeLibrary;

namespace D_AOISystem.ProcessThread
{
    public class ImageProcessThread
    {


        public List<InspectionSystem.VisionInspectPlat> inspectPlats = new List<InspectionSystem.VisionInspectPlat>();
        //public List<InspectionSystem.InspectResult> inspectResults = new List<InspectionSystem.InspectResult>();
        public List<RecipeData> recipedatas = new List<RecipeData>();

        public List<Stopwatch> InspStopWatches = new List<Stopwatch>();
        public List<Stopwatch> InspMeasureStopWatches = new List<Stopwatch>();


        public Thread[] TaskList = null;

        public Task[] InspectTask = null;
        public Task[] SaveImageTask = null;

        public Task ImageWaitTask = null;

        public ImageProcessThread()
        {
            //InitImageParam();
            InitTask();
        }


        //******************************************算法处理相关*********************************************


        /// <summary>
        /// 初始化各个线程的处理参数，提前开辟10个，最多只能开10个线程做图像处理
        /// </summary>
        /// <param name="CPUID"></param>
        public void InitImageParam()
        {
            HOperatorSet.SetSystem("parallelize_operators", "false");
            // 初始化各个线程的处理参数，提前开辟15个，最多只能开10个线程做图像处理
            int ImageParamCount = HW.Instance.systemParam.InspThreadNum;

            foreach (InspectionSystem.VisionInspectPlat item in inspectPlats)
            {
                item.DisposeData();
            }
            inspectPlats.Clear();

            InspStopWatches.Clear();
            InspMeasureStopWatches.Clear();
            recipedatas.Clear();

            for (int i = 0; i < ImageParamCount; i++)
            {
                InspectionSystem.VisionInspectPlat inspectPlat = new InspectionSystem.VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, HW.Instance.RecipeParam.CurrentProject, InspectionSystem.InspectPlatType.正检);
                InspectionSystem.InspectResult inspectResult = new InspectionSystem.InspectResult();
                RecipeData recipedata = XMLSerializer<RecipeData>.Load(HW.Instance.RecipeParam.RecipeParamPath + "\\" + HW.Instance.RecipeParam.CurrentProject + "\\Solutions\\config.xml");
                string mes;
                if (!inspectPlat.IsInitFinish(out mes))
                {
                    MessageBox.Show("初始化失败:" + mes);
                    break;
                }

                recipedatas.Add(recipedata);
                inspectPlats.Add(inspectPlat);
            }

            for (int i = 0; i < ImageParamCount; i++)
            {
                Stopwatch stopwatch = new Stopwatch();
                InspStopWatches.Add(stopwatch);
            }
            Log.Info("切换配方:" + HW.Instance.RecipeParam.CurrentProject);
        }



        public void InitTaskList()
        {
            TaskList = new Thread[HW.Instance.systemParam.InspThreadNum];
            for (int i = 0; i < HW.Instance.systemParam.InspThreadNum; i++)
            {
                //TaskList[i] = new Task(new Action(() => ImageProcess(i + 2)), TaskCreationOptions.PreferFairness | TaskCreationOptions.LongRunning | TaskCreationOptions.AttachedToParent);
                TaskList[i] = new Thread(new ParameterizedThreadStart(ImageProcessNo));
                TaskList[i].IsBackground = true;
                TaskList[i].Name = "图像处理线程" + i.ToString();
                TaskList[i].Start(i);
                Thread.Sleep(200);
            }
        }
        public void InitTask()
        {
            InspectTask = new Task[HW.Instance.systemParam.InspThreadNum];
            for (int i = 0; i < HW.Instance.systemParam.InspThreadNum; i++)
            {
                InspectTask[i] = new Task(new Action(() => ImageProcessNo(i)), TaskCreationOptions.PreferFairness | TaskCreationOptions.LongRunning | TaskCreationOptions.AttachedToParent);
                InspectTask[i].Start();
                Thread.Sleep(100);
            }
            if (HW.Instance.systemParam.stationType == StationType.master)
            {
                SaveImageTask = new Task[HW.Instance.systemParam.ImageThreadNum];
                for (int i = 0; i < HW.Instance.systemParam.ImageThreadNum; i++)
                {
                    SaveImageTask[i] = new Task(new Action(() => ImageSaveProcessNo(i)), TaskCreationOptions.PreferFairness | TaskCreationOptions.LongRunning | TaskCreationOptions.AttachedToParent);
                    SaveImageTask[i].Start();
                    Thread.Sleep(100);
                }
                ImageWaitTask = new Task(new Action(() => ImageDealWait()));
                ImageWaitTask.Start();
            }


        }
        public void ImageSaveProcessNo(object No)
        {
            List<ImageDataConvert> ImageList;
            while (true)
            {
                Thread.Sleep(20);

                if (DataCenter.ImageDataListForSaveImageQueue.TryDequeue(out ImageList))
                {
                    ImageSaveProcee(ImageList, (int)No);
                }
            }
        }

        public void ImageProcessNo(object No)
        {

            List<ImageDataConvert> ImageList;
            while (true)
            {
                Thread.Sleep(20);

                if (DataCenter.ImageDataListQueue.TryDequeue(out ImageList))
                {
                    ImageProcee(ImageList, (int)No);
                }
            }
        }



        int waitCount = 0;
        double num = 1.0;
        double resultCount = 0;
        bool isOverNum = false;
        public void ImageDealWait()
        {
            List<ImageDataConvert> ImageList;
            while (true)
            {
                Thread.Sleep(100);

                waitCount = DataCenter.ImageDataListForWait.Count;
                if (waitCount > 10)
                {
                    resultCount = waitCount / num;
                    if (resultCount < 1)
                    {
                        num = 1.0;
                        MotionRunThread.GlobalRunDeviceParam.SetAxitVelAdd(-100);
                        MotionRunThread.GlobalRunDeviceParam.SetDelayTime(50);
                    }
                    else
                    {
                        num += 1.0;
                    }
                    isOverNum = true;
                }
                else
                {
                    if (isOverNum)
                    {
                        MotionRunThread.GlobalRunDeviceParam.SetAxitVelAdd(0);
                        MotionRunThread.GlobalRunDeviceParam.SetDelayTime(0);
                        isOverNum = false;
                    }


                }

                if (DataCenter.ImageDataListForWait.TryDequeue(out ImageList))
                {
                    ImageDataConvert imageData = ImageList[0];
                    WaferStatue wafer;
                    if (WaferManage.Instance.wafer_Inspecting.WaferID != imageData.WaferID)
                    {
                        wafer = WaferManage.Instance.FindReadyWafer(imageData.WaferID);
                        if (wafer == null)
                        {
                            Log.Error("主机没有对应WaferID:" + imageData.WaferID);
                            return;
                        }
                    }
                    else
                    {
                        wafer = WaferManage.Instance.wafer_Inspecting;
                    }
                    if (wafer.IsUseMasterWork)
                    {
                        WaferClientColData waferClientColData = wafer.debugParam.GetImageClientLoca(imageData.ImageSendMes);
                        if (waferClientColData != null)
                        {
                            if (waferClientColData.IsMaster)
                            {
                                DataCenter.ImageDataListQueue.Enqueue(ImageList);
                            }
                            else
                            {
                                foreach (ImageDataConvert item in ImageList)
                                {
                                    item.Dispose();
                                }
                                ImageList.Clear();
                            }
                        }
                        else
                        {
                            DataCenter.ImageDataListForWait.Enqueue(ImageList);
                        }
                    }
                    else
                    {
                        foreach (ImageDataConvert item in ImageList)
                        {
                            item.Dispose();
                        }
                        ImageList.Clear();
                    }

                }
            }
        }

        /// <summary>
        /// 调用算法处理
        /// </summary>
        /// <param name="ho_ImageList"></param>
        /// <param name="row"></param>
        /// <param name="column"></param>
        /// <param name="inspectPlat"></param>
        /// <param name="inspectResult"></param>
        public bool RunInspection(List<ImageDataConvert> ho_ImageList, int cpuID, int row, int column, string NGimgPath, InspectionSystem.VisionInspectPlat inspectPlat, out InspectionSystem.InspectResult inspectResult)
        {
            try
            {
                List<HObject> imgs = new List<HObject>();
                for (int i = 0; i < ho_ImageList.Count; i++)
                {
                    if (HW.Instance.systemParam.SaveImageFormat != ImageFormat.raw)
                    {
                        imgs.Add(ho_ImageList[i].ho_Image);
                    }
                    else
                    {
                        try
                        {
                            HObject img;
                            string errMsg = string.Empty;
                            bool isConvertOk = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(ho_ImageList[i].m_ImageData.CameraIndex, ho_ImageList[i].m_ImageData, out img, out errMsg, cpuID);

                            if (!isConvertOk)
                            {
                                Log.Error("转码失败:" + row + "_" + column + "::" + errMsg);
                                inspectResult = new InspectionSystem.InspectResult();
                                return false;
                            }
                            imgs.Add(img);
                        }
                        catch (Exception ex)
                        {
                            Log.Error("图像转码失败!,转码图像数据长度为:" + ho_ImageList[i].m_ImageData.bytes.Length + "||" + ex.Message);
                        }

                    }
                }
                string convertImgTime = "转码:" + InspStopWatches[cpuID].ElapsedMilliseconds.ToString();
                if (ho_ImageList.Count != inspectPlat.GetInspectItemCount())
                {
                    Log.Error("Error::读取得单点位数量与算法检测数量不一致!!图像点位数量:" + ho_ImageList.Count + "||转码后数量:" + imgs.Count + "||检测需求图像数量:" + inspectPlat.GetInspectItemCount() + "||配方名:" + inspectPlat.InspectPlatName);
                    inspectResult = null;
                    return false;
                }


                inspectResult = inspectPlat.StartAutoInspect(imgs, row, column, NGimgPath);
                inspectResult.StageTime.Insert(0, convertImgTime);
                inspectResult.GrabRow = row;
                inspectResult.GrabColumn = column;

                foreach (HObject item in imgs)
                {
                    if (item != null)
                        item.Dispose();
                }
                imgs.Clear();
                imgs = null;
                return true;
            }
            catch (Exception ex)
            {
                inspectResult = new InspectionSystem.InspectResult();
                Log.Error("Error::检测流程异常::" + "图像数目:" + ho_ImageList.Count + "||异常信息：" + ex.Message);
                return false;
            }
        }


        int count = 0;


        /// <summary>
        /// 图片处理流程
        /// </summary>
        /// <param name="ImageList"></param>
        public void ImageProcee(List<ImageDataConvert> ImageList, int CPUID)
        {
            try
            {
                bool isMaster = HW.Instance.systemParam.stationType == StationType.master ? true : false;

                List<ImageDataConvert> _ImageDataConvert = ImageList;

                InspStopWatches[CPUID].Restart();
                int imageid = 0;


                #region 检测流程
                if (_ImageDataConvert.Count > 0)
                {
                    string waferID = _ImageDataConvert[0].WaferID;
                    string cassetID = _ImageDataConvert[0].CassetID;
                    string station = _ImageDataConvert[0].WorkStation;
                    int rowIndex = _ImageDataConvert[imageid].Row;
                    int colIndex = _ImageDataConvert[imageid].Column;

                    if (recipedatas[CPUID].RecipeName != _ImageDataConvert[0].RecipeName)
                    {
                        recipedatas[CPUID] = XMLSerializer<RecipeData>.Load(HW.Instance.RecipeParam.RecipeParamPath + "\\" + _ImageDataConvert[0].RecipeName + "\\Solutions\\config.xml");
                        if (recipedatas[CPUID] != null)
                        {
                            recipedatas[CPUID].RecipeName = _ImageDataConvert[0].RecipeName;
                            Log.Info("方案不同,进行切换:" + _ImageDataConvert[0].RecipeName);
                        }
                        else
                        {
                            Log.Info("方案不同,进行切换失败,请检查对应配方路径是否存在:" + _ImageDataConvert[0].RecipeName);
                        }

                    }

                    //如果档案名不一致，则重新加载算法
                    string RecipeName = _ImageDataConvert[0].RecipeName;

                    if (inspectPlats[CPUID].InspectPlatName != RecipeName)
                    {
                        int cameraID = _ImageDataConvert[0].CameraID;
                        Log.Info("检测配方不同,进行切换:" + RecipeName);
                        inspectPlats[CPUID].DisposeData();
                        if (cameraID == 0)
                        {
                            inspectPlats[CPUID] = new InspectionSystem.VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, RecipeName, InspectionSystem.InspectPlatType.正检);
                        }
                    }

                    InspStopWatches[CPUID].Restart();
                    //2，算法处理
                    //************************************* 单张检测 *******************************************************

                    string NGimgPath = HW.Instance.systemParam.ResultPath + "\\" + cassetID + "$" + station + "\\" + waferID;
                    InspectionSystem.InspectResult inspectResult;

                    try
                    {
                        if (RunInspection(_ImageDataConvert, CPUID, rowIndex, colIndex, NGimgPath, inspectPlats[CPUID], out inspectResult))
                        {
                            string timeMes = "正检-";
                            timeMes += "总耗时:" + InspStopWatches[CPUID].ElapsedMilliseconds.ToString() + "-";
                            if (HW.Instance.debugParam.isShowSingalCheck)
                            {
                                foreach (string item in inspectResult.StageTime)
                                {
                                    timeMes += (item + "-");
                                }
                            }

                            InspStopWatches[CPUID].Restart();

                            //3，把检测结果转换成List<Chip>
                            List<ChipInfo> ChipInfoListArray = new List<ChipInfo>();

                            string resultMes = rowIndex + "|*|" + colIndex + "|*|" + waferID + "$";
                            if (inspectResult.CryInspectMes.Count > 0)
                            {
                                count++;
                                if (count > 6) count = 0;

                                double centerPointRow = 0;
                                double centerPointColumn = 0;

                                int RowAxisOrientation = 0;
                                int ColAxisOrientation = 0;

                                RowAxisOrientation = (int)HW.Instance.mCard.RowAxisImageDirection;
                                ColAxisOrientation = (int)HW.Instance.mCard.ColumnAxisImageDirection;

                                centerPointRow = HW.Instance.mCard.CenterPointAixs0;
                                centerPointColumn = HW.Instance.mCard.CenterPointAixs1;


                                double ImgHeightZoomFactor = 1;
                                double ImgWidthZoomFactor = 1;

                                if (ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgZoom)
                                {
                                    ImgHeightZoomFactor = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeightZoomFactor;
                                    ImgWidthZoomFactor = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidthZoomFactor;
                                }
                                double ImgHeight = 0;
                                double ImgWidth = 0;
                                double ImgHeightMM = 0;
                                double ImgWidthMM = 0;
                                double PixelRate = 0;
                                if (HW.Instance.CameraM.CameraList.Count > 0)
                                {
                                    ImgHeight = HW.Instance.CameraM.CameraList[0].config.ImageHeight;
                                    ImgHeightMM = HW.Instance.CameraM.CameraList[0].config.ImageHeightMM;
                                    ImgWidth = HW.Instance.CameraM.CameraList[0].config.ImageWidth;
                                    ImgWidthMM = HW.Instance.CameraM.CameraList[0].config.ImageWidthMM;
                                    PixelRate = HW.Instance.CameraM.CameraList[0].config.PixelRate;
                                }
                                else
                                {
                                    Log.Error("未找到相机对象,无法获取对应信息,计算晶粒物理坐标失败");
                                }
                                if (HW.Instance.debugParam.isShowSingalCheck)
                                {

                                    foreach (string item in inspectResult.StageTime)
                                    {
                                        timeMes += (item + "-");
                                    }
                                    Log.Info(timeMes);
                                }

                                //遍历所有
                                for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
                                {
                                    try
                                    {
                                        #region
                                        ChipInfo chipinfo = new ChipInfo(0, 0);

                                        //应该有三张图的地址
                                        chipinfo.ImagePath = _ImageDataConvert[imageid].ImagePath;
                                        chipinfo.m_RowIndex = _ImageDataConvert[imageid].Row;
                                        chipinfo.m_ColIndex = _ImageDataConvert[imageid].Column;

                                        chipinfo.m_row_Image = (int)inspectResult.CryInspectMes[i].MatchRow;
                                        chipinfo.m_col_Image = (int)inspectResult.CryInspectMes[i].MatchColumn;
                                        chipinfo.AngleValue = inspectResult.CryInspectMes[i].MatchPhi; //加上角度

                                        chipinfo.m_Bin = inspectResult.CryInspectMes[i].Bin == 0 ? 1 : inspectResult.CryInspectMes[i].Bin;//后三位是bin值，前面的是缺陷类型
                                        if (chipinfo.m_Bin != 1)
                                        {
                                            if (HW.Instance.basicParam.UnifyNGColor)
                                            {
                                                chipinfo.NGRegionColor = HW.Instance.basicParam.NGColor.ToArgb();
                                            }
                                            else
                                            {
                                                chipinfo.NGRegionColor = inspectResult.CryInspectMes[i].NGRegionColor;
                                            }
                                        }
                                        else
                                        {
                                            chipinfo.NGRegionColor = inspectResult.CryInspectMes[i].NGRegionColor;
                                        }
                                        chipinfo.WaferErrorLoca = inspectResult.CryInspectMes[i].CryNGLoca;
                                        chipinfo.WaferErrorReason = inspectResult.CryInspectMes[i].CryNGReason;
                                        #region Bin设定
                                        chipinfo.FontBin = inspectResult.CryInspectMes[i].FontBin == 0 ? 1 : inspectResult.CryInspectMes[i].FontBin;//后三位是bin值，前面的是缺陷类型
                                        chipinfo.FontWaferErrorLoca = inspectResult.CryInspectMes[i].FontCryNGLoca;
                                        if (chipinfo.FontBin != 1)
                                        {
                                            if (HW.Instance.basicParam.UnifyNGColor)
                                            {
                                                chipinfo.FontNGRegionColor = HW.Instance.basicParam.NGColor.ToArgb();
                                            }
                                            else
                                            {
                                                chipinfo.FontNGRegionColor = inspectResult.CryInspectMes[i].FontNGRegionColor;
                                            }
                                        }
                                        else
                                        {
                                            chipinfo.FontNGRegionColor = inspectResult.CryInspectMes[i].FontNGRegionColor;
                                        }


                                        chipinfo.BackBin = inspectResult.CryInspectMes[i].BackBin == 0 ? 1 : inspectResult.CryInspectMes[i].BackBin;//后三位是bin值，前面的是缺陷类型
                                        chipinfo.BackWaferErrorLoca = inspectResult.CryInspectMes[i].BackCryNGLoca;
                                        if (chipinfo.BackBin != 1)
                                        {
                                            if (HW.Instance.basicParam.UnifyNGColor)
                                            {
                                                chipinfo.BackNGRegionColor = HW.Instance.basicParam.NGColor.ToArgb();
                                            }
                                            else
                                            {
                                                chipinfo.BackNGRegionColor = inspectResult.CryInspectMes[i].BackNGRegionColor;
                                            }
                                        }
                                        else
                                        {
                                            chipinfo.BackNGRegionColor = inspectResult.CryInspectMes[i].BackNGRegionColor;
                                        }

                                        foreach (InspectionSystem.MethPriorityManager.Priority item in inspectResult.CryInspectMes[i].SortCryNGMes)
                                        {
                                            chipinfo.WaferErrorLocaItem.Add(item.MainMeth);
                                            chipinfo.WaferErrorLocaBin.Add(item.Bin);
                                        }
                                        #endregion
                                        double r1 = inspectResult.CryInspectMes[i].MatchRow / ImgHeightZoomFactor;
                                        double c1 = inspectResult.CryInspectMes[i].MatchColumn / ImgWidthZoomFactor;

                                        //图像中心的偏移量
                                        double rowOffset = (r1 - ImgHeight / 2) * PixelRate;
                                        double colOffset = (c1 - ImgWidth / 2) * PixelRate;

                                        //机械位置
                                        chipinfo.m_AxisRowlocal = _ImageDataConvert[imageid].positionrow + rowOffset;//172-189
                                        chipinfo.m_AxisCollocal = _ImageDataConvert[imageid].positioncol + colOffset;


                                        //运动扫描的步距
                                        double RowScanStep = ImgHeightMM - recipedatas[CPUID].waferParam.ChipRowDis * recipedatas[CPUID].waferParam.ChipOverLap * PixelRate;
                                        double ColScanStep = ImgWidthMM - recipedatas[CPUID].waferParam.ChipColDis * recipedatas[CPUID].waferParam.ChipOverLap * PixelRate;

                                        double startRow = _ImageDataConvert[imageid].positionrow - (chipinfo.m_RowIndex * RowScanStep);
                                        double startCol = _ImageDataConvert[imageid].positioncol - (chipinfo.m_ColIndex * ColScanStep);

                                        double row = startRow + (chipinfo.m_RowIndex * RowScanStep * RowAxisOrientation * -1);
                                        double col = startCol + (chipinfo.m_ColIndex * ColScanStep * ColAxisOrientation * -1);

                                        chipinfo.m_AxisRowWorld = row - (rowOffset * (int)RowAxisOrientation);
                                        chipinfo.m_AxisColWorld = col - (colOffset * (int)ColAxisOrientation);

                                        foreach (var dietype in inspectResult.CryInspectMes[i].cryDieTypeResults)
                                        {
                                            DieTypeChipInfoCol dieTypeChip = new DieTypeChipInfoCol(dietype.Name, dietype.Color, dietype.RowCount, dietype.ColumnCount);
                                            foreach (var die in dietype.cryDieResults)
                                            {
                                                ChipInfo dieChip = new ChipInfo();
                                                dieChip.m_waferrow = die.MapRow;
                                                dieChip.m_wafercol = die.MapColumn;
                                                dieChip.m_Bin = die.Bin;
                                                if (die.Bin != 1)
                                                {
                                                    dieChip.NGRegionColor = dietype.Color;
                                                }
                                                else
                                                {
                                                    dieChip.NGRegionColor = die.NGColor;
                                                }
                                                dieChip.WaferErrorLoca = die.CryNGLoca;
                                                foreach (InspectionSystem.MethPriorityManager.Priority item in die.SortCryNGMes)
                                                {
                                                    dieChip.WaferErrorLocaItem.Add(item.MainMeth);
                                                    dieChip.WaferErrorLocaBin.Add(item.Bin);
                                                }
                                                dieTypeChip.Dies.Add(dieChip);
                                            }
                                            chipinfo.dieTypeChipCols.Add(dieTypeChip);
                                        }


                                        ChipInfoListArray.Add(chipinfo);

                                        #region 保存瑕疵数据
                                        try
                                        {
                                            string fileName;
                                            if (inspectResult.CryInspectMes[i].CryDefectRecord != null && !inspectResult.CryInspectMes[i].Result)
                                            {
                                                inspectResult.CryInspectMes[i].CryDefectRecord.ShotRow = chipinfo.m_RowIndex;
                                                inspectResult.CryInspectMes[i].CryDefectRecord.ShotColumn = chipinfo.m_ColIndex;
                                                inspectResult.CryInspectMes[i].CryDefectRecord.RecipeName = RecipeName;
                                                foreach (ImageDataConvert item in ImageList)
                                                {
                                                    inspectResult.CryInspectMes[i].CryDefectRecord.cameraIndexs.Add(item.m_ImageData.CameraIndex);
                                                }
                                                string saveDefectPath = HW.Instance.systemParam.ResultPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\DefectData\\"; //离线流程版本，结果存在固定位置

                                                if (!Directory.Exists(saveDefectPath))
                                                {
                                                    Directory.CreateDirectory(saveDefectPath);
                                                }
                                                double AxisRowWorld = 0;
                                                double AxisColWorld = 0;
                                                double rowOffsetWorld = 0;
                                                double ColOffsetWorld = 0;
                                               
                                                foreach (InspectionSystem.CryDefectData item in inspectResult.CryInspectMes[i].CryDefectRecord.DefectDatas)
                                                {

                                                    rowOffsetWorld = (item.CenterRow - ImgHeight / 2) * PixelRate ;
                                                    ColOffsetWorld = (item.CenterColumn - ImgWidth / 2) * PixelRate;
                                                    AxisRowWorld = row - (rowOffsetWorld * (int)RowAxisOrientation);
                                                    AxisColWorld = col - (ColOffsetWorld * (int)ColAxisOrientation);

                                                    item.SetAxisData(AxisRowWorld, AxisColWorld);
                                                }

                                                string localPath = "C:\\WaferDefectRecord\\" + waferID + "\\";
                                                if (!Directory.Exists(localPath))
                                                {
                                                    Directory.CreateDirectory(localPath);
                                                }
                                                fileName = chipinfo.m_RowIndex + "_" + chipinfo.m_ColIndex + "_" + chipinfo.m_row_Image + "_" + chipinfo.m_col_Image + ".xml";
                                                inspectResult.CryInspectMes[i].CryDefectRecord.FileName = fileName;
                                                XMLSerializer<InspectionSystem.CryRecordData>.Save(inspectResult.CryInspectMes[i].CryDefectRecord, localPath + fileName);
                                                if (File.Exists(localPath + fileName))
                                                {
                                                    File.Copy(localPath + fileName, saveDefectPath + "\\" + fileName, true);
                                                    File.Delete(localPath + fileName);
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {

                                            Log.Error("记录瑕疵数据异常");
                                            Log.Exception(ex);

                                        }

                                        #endregion

                                        #endregion

                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error("写入晶粒检测数据异常！！" + i);
                                        Log.Exception(ex);
                                    }
                                }
                                timeMes += "写入数据耗时:" + InspStopWatches[CPUID].ElapsedMilliseconds.ToString() + "-";
                                //4，写到本地文件，如果是主机，直接加入未排序队列,如果是辅机，则写入到相应地址，并tcp发送文件地址信息
                                string saveDirPath = HW.Instance.systemParam.ResultPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\Front\\"; //离线流程版本，结果存在固定位置

                                if (!Directory.Exists(saveDirPath))
                                {
                                    Directory.CreateDirectory(saveDirPath);
                                }

                                string resultPath = saveDirPath + rowIndex + "_" + colIndex + ".csv";
                                //格式为3_4_waferID.csv

                                ResultCsv.WriteCSV(ChipInfoListArray, resultPath, rowIndex + "_" + colIndex + ".csv");
                            }
                            else  //辅机即使没有数据，也要发送消息
                            {
                                resultMes = "NoData|*|" + waferID + "$";

                            }
                            if (isMaster)
                            {
                                //获取此id的wafer状态
                                WaferStatue wafer;
                                if (WaferManage.Instance.wafer_Inspecting.WaferID != waferID)
                                {
                                    wafer = WaferManage.Instance.FindReadyWafer(waferID);
                                }
                                else
                                {
                                    wafer = WaferManage.Instance.wafer_Inspecting;
                                }
                                WaferClientColData waferClientColData = wafer.debugParam.slaveColDatas.Find(s => s.IsMaster);
                                if (waferClientColData != null)
                                {
                                    lock (waferClientColData.LockObj)
                                    {
                                        waferClientColData.AddReciveInfo(resultMes);
                                    }

                                }
                                else
                                {
                                    lock (wafer.lockUnknowMes)
                                    {
                                        wafer.debugParam.UnKnowRecData.Add(resultMes + "|没有主机收集对象");
                                    }
                                }

                                lock (wafer.lockFinishNum)
                                {
                                    wafer.FinishNum++;
                                }
                            }
                            else
                            {
                                //若是辅机发送数据过去
                                HW.Instance.TcpClient.SendData(resultMes, Encoding.Default);

                                if (HW.Instance.debugParam.isShowTcpSendMsg)
                                {
                                    Log.Info("Send:" + resultMes);
                                }
                            }

                            if (HW.Instance.debugParam.isShowSingalCheck)
                            {
                                Log.Info(timeMes);
                            }
                            foreach (ChipInfo item in ChipInfoListArray)
                            {
                                item.DisposeData();
                            }
                            ChipInfoListArray.Clear();
                            ChipInfoListArray = null;
                            if (HW.Instance.debugParam.isShowWriteInspectReusltTime)
                            {
                                Log.Info("写入检测结果耗时:" + InspStopWatches[CPUID].ElapsedMilliseconds.ToString());
                            }
                            if (!inspectResult.IsSaveNGCryImage)
                            {
                                inspectResult.DisposeData();
                            }
                            else
                            {
                                Task.Run(new Action(() =>
                                {
                                    int count = 0;
                                    do
                                    {
                                        Thread.Sleep(1000);
                                        count++;
                                    } while (inspectResult.IsSaveNGCryImage && count < 60);
                                    if (count == 60)
                                    {
                                        inspectResult.DisposeData();
                                        Log.Error("保存NG小图超时——R：" + inspectResult.GrabRow + "||C:" + inspectResult.GrabColumn);
                                    }
                                    else
                                    {
                                        inspectResult.DisposeData();
                                    }
                                }));
                            }
                        }
                        else
                        {
                            if (!isMaster) //辅机即使没有数据，也要发送消息
                            {
                                //发送数据过去
                                HW.Instance.TcpClient.SendData("ErrorMes|*|图像队列数目为空" + "$", Encoding.Default);

                                if (HW.Instance.debugParam.isShowTcpSendMsg)
                                {
                                    Log.Info("Send:" + "ErrorMes|*|图像队列数目为空");
                                }
                            }
                        }
                    }
                    catch (Exception)
                    {

                        throw;
                    }



                }
                else
                {
                    Log.Error("图像队列数目为空!!");
                    if (!isMaster) //辅机即使没有数据，也要发送消息
                    {
                        //发送数据过去
                        HW.Instance.TcpClient.SendData("ErrorMes|*|子机处理检测时存在异常" + "$", Encoding.Default);

                        if (HW.Instance.debugParam.isShowTcpSendMsg)
                        {
                            Log.Info("Send:" + "ErrorMes|*|子机处理检测时存在异常");
                        }
                    }
                }
                #endregion


                //5,释放hobject图片内存
                if (_ImageDataConvert != null)
                {
                    foreach (ImageDataConvert ho in _ImageDataConvert)
                    {

                        ho.Dispose();
                    }
                    _ImageDataConvert.Clear();
                    _ImageDataConvert = null;
                }


                InspStopWatches[CPUID].Stop();
            }
            catch (Exception ex)
            {

                foreach (ImageDataConvert ho in ImageList)
                {
                    ho.Dispose();
                }
                Log.Error("检测线程异常:" + ex.ToString());
            }
        }


        /// <summary>
        /// 图片处理流程
        /// </summary>
        /// <param name="ImageList"></param>
        public void ImageSaveProcee(List<ImageDataConvert> ImageList, int CPUID)
        {
            try
            {
                bool ret = true;

                if (ImageList.Count > 0)
                {
                    #region 主机存图
                    string dirPath = Path.GetDirectoryName(ImageList[0].ImagePath);
                    int lightCountp = ImageList[0].LightIndex;
                    if (lightCountp != ImageList.Count)
                    {
                        Log.Info("存图过程发现图像List数目不等于当前配方的图像数:" + ImageList.Count);
                        return;
                    }
                    try
                    {
                        if (!Directory.Exists(dirPath))
                        {
                            Directory.CreateDirectory(dirPath);
                        }
                    }
                    catch (Exception e)
                    {

                        Log.Error("存图异常:" + dirPath);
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
                                        ret = false;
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
                                        ret = false;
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
                                            ret = false;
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
                    if (!ret)
                    {
                        foreach (ImageDataConvert ho in ImageList)
                        {
                            ho.Dispose();
                        }
                        return;
                    }
                    #endregion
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

                    StringBuilder filename = new StringBuilder();
                    filename.Append(imageData.Row.ToString());
                    filename.Append("|#|");
                    filename.Append(imageData.Column.ToString());
                    filename.Append("|#|");
                    filename.Append(imageData.positionrow.ToString());
                    filename.Append("|#|");
                    filename.Append(imageData.positioncol.ToString());
                    filename.Append("|#|");
                    filename.Append(imageData.CameraID.ToString());
                    filename.Append("|#|");
                    filename.Append(lightTimes.ToString());
                    filename.Append("|#|");
                    filename.Append(imageData.WaferID);
                    filename.Append("|#|");
                    filename.Append(RecipeName);
                    filename.Append("|#|");
                    filename.Append(imageData.CassetID);
                    filename.Append("|#|");
                    filename.Append(imageData.WorkStation);
                    string mes = filename.ToString();

                    imageData.SetImageMes(mes);
                    lock (wafer.lockObj)
                    {
                        //添加图片信息列表
                        wafer.ImageFileInfoList.Add(mes);
                        wafer.debugParam.ImageFileInfoListCopy.Add(mes);
                    }
                    Interlocked.Add(ref wafer.debugParam.SendImgNum, 1);

                    DataCenter.ImageDataListForWait.Enqueue(ImageList);

                    return; //分离式计算，屏蔽下方
                }
                else
                {
                    Log.Info("存图过程发现图像List数目小于0");
                    return;
                }
            }
            catch (Exception ex)
            {

                foreach (ImageDataConvert ho in ImageList)
                {
                    ho.Dispose();
                }
                Log.Error("存图线程异常:" + ex.ToString());
            }

        }



    }
}
