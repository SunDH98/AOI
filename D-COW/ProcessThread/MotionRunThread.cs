/**********************************************

      类 名 称:MotionRunThread
      命名空间:D_COW.ProcessThread
      创建时间:2021/5/4 15:05:48
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using DataStructure;
using HalconDotNet;
using InspectDataSummary;
using IntranetReader.FileType;
using OutReportManager;
using OutReportManager.ProbeFile;
using RecipeLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;

namespace D_AOISystem.ProcessThread
{

    public class MotionRunThread
    {
        public MainForm mainForm;

        public static ChipInfo[,] WaferChipinfoArray = new ChipInfo[10, 10];

        // public static ChipInfo[,] WaferChipinfoArrayBack = new ChipInfo[10, 10];

        public CombianImage combianImageNew = new CombianImage();


        public AutoRotateCorrect autoRotate;

        Stopwatch stopw = new Stopwatch();


        static RecipeData GlobalRecipeTemp;


        public static RunDeviceParam GlobalRunDeviceParam = new RunDeviceParam();




        public MotionRunThread(MainForm mainForm)
        {
            this.mainForm = mainForm;
            string RootPath = HW.Instance.RecipeParam.RecipeParamPath;
            string curProjectPath = HW.Instance.RecipeParam.CurrentProject;
        }
        public void UpdateAutoRotate(string recipeName)
        {
            autoRotate.UpdateInspectPlat(recipeName);
        }
        public void Init()
        {
            autoRotate = new AutoRotateCorrect(HW.Instance.RecipeParam.CurrentProject, mainForm.formCollector.formImageDisp.DispImage, mainForm.formCollector.formImageDisp.DispRegion);

        }

        /// <summary>
        /// 获取ID，一般是通过扫码方式获取
        /// </summary>
        /// <returns></returns>
        public string GetWaferInfo(int mode, MainFlow.WaferInfo curWafer, out WaferStatue shotWafer)
        {
            //获取关于此片的一系列信息
            int CassertteNo = 0;
            int LayerNo = 0;
            int inspectMode = 1;
            string RecipeNameTemp = HW.Instance.RecipeParam.CurrentProject;
            string id = "";
            string cassetid = "";
            string Recipe = "";
            string workStatin = "AOI";
            string process = "null";
            string icChipID = "null";
            string productType = "null";
            string deviceNameID = "";   //料号
            bool activeErosion = false;
            bool isAlign = false;//是否为量测片
            string opid = "";
            if (curWafer != null)
            {
                CassertteNo = curWafer.StationNo;//第几个料框
                LayerNo = curWafer.LayerNo;//层号
                Recipe = curWafer.Recipe;//配方
                id = curWafer.WaferID;
                cassetid = curWafer.CasseterID;//料盒号-料框批号名
                isAlign = curWafer.IsAlign;//是否进行量测
                workStatin = curWafer.WorkStation;
                process = curWafer.WorkStation.Split('-').First();
                icChipID = curWafer.ICChipID;
                productType = curWafer.ProductType;
                deviceNameID = curWafer.DeviceNameID;
                activeErosion = curWafer.ActiveErosionMap;
                opid = curWafer.OPID;
            }
            else
            {
                Recipe = RecipeNameTemp;
            }
            if (mode != 1 && mode != 4 && mode != 3 /*DataCenterOCRUp.mlist_WaferID.Count > 0 */)//检测模式
            {
                //正常运行状态
            }
            else if (mode == 1)//生成原始档案模式
            {
                id = DateTime.Now.ToString("MMddHHmmss");//使用时间作为原始档案ID
                //如果存在同样的ID则把文件删除
                string dirpath = HW.Instance.systemParam.ImageSavePath + "\\" + id;
                if (Directory.Exists(dirpath))
                    FileOperate.DeleteFolder(dirpath);
                string dataPath = HW.Instance.systemParam.ResultPath + "\\" + id;
                if (Directory.Exists(dataPath))
                    FileOperate.DeleteFolder(dataPath);
            }
            else if (mode == 3 || mode == 4)
            {
                isAlign = true;//当前片为测试量测片
            }
            else
            {
                //没有识别到的ID
            }

            //经过一系列扫码操作
            if (id == "")
            {
                id = DateTime.Now.ToString("MMddHHmmss");
            }

            shotWafer = new WaferStatue(id) { RecipeName = Recipe, RunStartTime = DateTime.Now };
            if (curWafer != null)//如果是waferInfo== null,
            {
                shotWafer.CassertteNo = CassertteNo;//第几个料盒
                shotWafer.LayerNo = LayerNo;
                shotWafer.CassetID = cassetid;       //料盒批号        
                shotWafer.RecipeName = Recipe;
                shotWafer.IsAlign = isAlign;
                shotWafer.DeviceNameid = deviceNameID;
                shotWafer.Active_EroMapResult = activeErosion;
                shotWafer.AddWaferInfo(curWafer);
            }
            else
            {
                shotWafer.RecipeName = Recipe;
                shotWafer.IsAlign = isAlign;
            }
            if (mode == 1)//生成原始档案模式
            {
                shotWafer.OriMapWaferId = id;
            }
            else
            {
                shotWafer.OriMapWaferId = "-1";
            }
            if (shotWafer.IsAlign == true)
            {
                WaferStatue.m_metux.Reset();//当前片需要进行合档阻塞
            }

            if (GlobalRecipeTemp == null || GlobalRecipeTemp.RecipeName != Recipe)
            {
                GlobalRecipeTemp = RecipeData.LoadItemRecipeData(HW.Instance.RecipeParam.RecipeParamPath + "\\", Recipe);
                if (GlobalRecipeTemp == null)
                {
                    shotWafer = null;
                    if (curWafer != null)
                    {
                        curWafer.JudgeMes = "无法加载配方对象-检查配方文件是否存在-" + Recipe;
                        curWafer.Result = "NG";
                    }
                    Log.Error("无法加载配方对象-检查配方文件是否存在-" + Recipe);
                    return "";
                }

                GlobalRecipeTemp.RecipeName = Recipe;


                HW.Instance.SetCameraConfig(GlobalRecipeTemp);
                //修改光控参数
                OPTC.LightGroupParam lightGroupParam = GlobalRecipeTemp.lightConfig.lightGroupParams.Find(s => s.LightGroupType == OPTC.LightGroupType.正检);
                if (lightGroupParam != null)
                {
                    HW.Instance.lightConfig.SetParamToControl(lightGroupParam.lightConfigs);
                }
                else
                {
                    Log.Error("配方" + Recipe + "光控设置为空,无法写入控制器");
                }
                UpdateAutoRotate(GlobalRecipeTemp.RecipeName);
            }
            shotWafer.ChipHeight = GlobalRecipeTemp.waferParam.ChipHeiht;
            shotWafer.ChipWidth = GlobalRecipeTemp.waferParam.ChipWidth;
            if (opid!=string.Empty)
            {
                shotWafer.OperatorID = opid;
            }
            else
            {
                shotWafer.OperatorID = HW.Instance.basicParam.OperatorName;
            }
            shotWafer.MachineID = HW.Instance.basicParam.MachineName;
            shotWafer.WaferStation = workStatin;
            shotWafer.WaferProcess = process;
            shotWafer.ICChipID = icChipID;
            shotWafer.ProductType = productType;

            #region 大晶体相关
            shotWafer.LargeCrystal = GlobalRecipeTemp.waferParam.LargeCrystal;
            #endregion
            if (GlobalRecipeTemp.lightConfig.GetLightCount(OPTC.LightGroupType.正检) != 0)
            {
                shotWafer.LightCount = GlobalRecipeTemp.lightConfig.GetLightCount(OPTC.LightGroupType.正检);
                shotWafer.LightType = GlobalRecipeTemp.lightConfig.GetLightType(OPTC.LightGroupType.正检);
            }
            else
            {
                Log.Error("配方" + Recipe + "光控数目为空");
            }

            if (GlobalRecipeTemp.recipeBasic.EnableReview)
            {
                WaferStatue.m_metux_review.Reset();
            }


          


            if (shotWafer.CassetID == "DefaultCasset")//默认测试时
            {
                if (!HW.Instance.stationParam.SingleManager)
                {
                    shotWafer.CassertteNo = 0;
                }
            }
            return id;
        }
        public static void MotionUpdateRecipe(string RecipeName)
        {
            GlobalRecipeTemp = null;

            string RootPath = HW.Instance.RecipeParam.RecipeParamPath;
            string curProjectPath = HW.Instance.RecipeParam.CurrentProject;
          

        }
        public static void MotionUpdateAutoRecip(string RecipeName)
        {
            GlobalRecipeTemp = null;

            string RootPath = HW.Instance.RecipeParam.RecipeParamPath;
            string curProjectPath = HW.Instance.RecipeParam.CurrentProject;
        
        }
        public static void MotionSaveRecip(string RecipeName)
        {
          
        }


        /// <summary>
        /// 检测流程控制
        /// </summary>
        /// <param name="isOffLine"></param>
        /// <param name="inspectMode"></param>
        public void InspectFlow(bool isOffLine, MainFlow.WaferInfo curWafer, int inspectMode = 1)
        {

            double phiDiff = 0;
            string mes = "";
            bool haveWafer = false;

            if (HW.Instance.FoucsPointAutoCheckHelper.CanStartCheckFocusValue())
            {
                Log.Debug("进行焦点检测");
                if (HW.Instance.FoucsPointAutoCheckHelper.StartFocusValeCheck(HW.Instance.mCard.config.AxisParams[2], out double diffvalue, out mes))
                {
                    Log.Debug("对焦点检测::焦点进行补偿:" + diffvalue);
                }
                HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].SetProperty(CameraFactory.CameraProperty.TriggerMode, 1, CameraFactory.CameraTriggerMode.ExternalTrigger);
                Log.Debug("焦点检测结束");
            }
            else
            {
                Log.Error(mes);
            }

            HW.Instance.lightConfig.SetWorkMode(2);//设置光控触发模式为外触发
            if (!HW.Instance.lightConfig.ResSeq())
            {
                Log.Error("重置光控失败");
            }

            bool isDelingImg = false;
            if (curWafer != null)
            {
                try
                {
                    if (Directory.Exists(HW.Instance.systemParam.ImageSavePath + "\\" + curWafer.WaferID + "\\"))
                    {
                        Log.Debug("存在相同ID图像文件,删除:" + curWafer.WaferID);

                        isDelingImg = true;
                        Task.Run(new Action(() =>
                        {
                            try
                            {
                                Log.Info("开始删除图像文件:" + HW.Instance.systemParam.ImageSavePath + "\\" + curWafer.WaferID + "\\");
                                Directory.Delete(HW.Instance.systemParam.ImageSavePath + "\\" + curWafer.WaferID + "\\", true);
                                isDelingImg = false;
                            }
                            catch (Exception ex)
                            {
                                Log.Error("删除已有图像文件异常:" + HW.Instance.systemParam.ImageSavePath + "\\" + curWafer.WaferID + "\\");
                                Log.Exception(ex);
                                isDelingImg = false;
                            }

                        }));
                    }
                    if (Directory.Exists(HW.Instance.systemParam.ResultPath + "\\" + curWafer.CasseterID + "$" + curWafer.WorkStation + "\\" + curWafer.WaferID + "\\"))
                    {
                        Log.Debug("存在相同ID的检测数据,开始删除:" + HW.Instance.systemParam.ResultPath + "\\" + curWafer.CasseterID + "$" + curWafer.WorkStation + "\\" + curWafer.WaferID + "\\");
                        Directory.Delete(HW.Instance.systemParam.ResultPath + "\\" + curWafer.CasseterID + "$" + curWafer.WorkStation + "\\" + curWafer.WaferID + "\\", true);

                    }
                    if (Directory.Exists(HW.Instance.systemParam.ResultFileColDir + "\\" + curWafer.CasseterID + "$" + curWafer.WorkStation + "\\" + curWafer.WaferID + "\\"))
                    {
                        Log.Debug("存在相同ID的离线管理检测数据,开始删除:" + HW.Instance.systemParam.ResultFileColDir + "\\" + curWafer.CasseterID + "$" + curWafer.WorkStation + "\\" + curWafer.WaferID + "\\");
                        Directory.Delete(HW.Instance.systemParam.ResultFileColDir + "\\" + curWafer.CasseterID + "$" + curWafer.WorkStation + "\\" + curWafer.WaferID + "\\", true);

                    }
                }
                catch (Exception ex)
                {
                    Log.Error("删除已有文件数据时异常");
                    Log.Exception(ex);
                }

            }

            stopw.Restart();
            while (DataCenter.SnapPositionQueue.Count > 0 || DataCenter.OriginImageQueue.Count > 0 || DataCenter.OriginImageBackQueue.Count > 0)
            {
                if (stopw.ElapsedMilliseconds > 10000)
                {
                    Log.Info("图像存储超时开始清空");
                    ImageDataConvert imgc;
                    while (DataCenter.SnapPositionQueue.TryDequeue(out imgc))
                    {
                        if (imgc != null)
                            imgc.Dispose();
                    }
                    CameraFactory.ImageStruct imagedata = new CameraFactory.ImageStruct();
                    while (DataCenter.OriginImageQueue.TryDequeue(out imagedata))
                    {
                        imagedata.Using = false;
                    }
                    while (DataCenter.OriginImageBackQueue.TryDequeue(out imagedata))
                    {
                        imagedata.Using = false;
                    }
                }
                else
                {
                    Log.Info("剩余正面图像数量:" + DataCenter.OriginImageQueue.Count + "剩余背面图像数量:" + DataCenter.OriginImageBackQueue.Count + "剩余点位数量:" + DataCenter.SnapPositionQueue.Count);
                    Thread.Sleep(500);
                }
            }

            ImageMarkThread.ClearTempData();
            int readyCount = WaferManage.Instance.GetReadyWaferList().Count;
            if (readyCount > 3)
            {
                GlobalRunDeviceParam.SetAxitVelAdd(-100);
                GlobalRunDeviceParam.SetDelayTime(100);
            }
            else
            {
                GlobalRunDeviceParam.SetAxitVelAdd(0);
                GlobalRunDeviceParam.SetDelayTime(0);
            }



            WaferStatue shotWafer;
            stopw.Restart();
            Log.Info("检测流程准备开始");
            string curWaferID = GetWaferInfo(inspectMode, curWafer, out shotWafer);
            if (shotWafer == null)
            {
                if (curWafer != null)
                {
                    curWafer.Result = "NG";
                    curWafer.JudgeMes = "获取程序配方运行失败";
                }
                return;
            }
            List<PublicFuctionMeth.ScanShotPoint> shotPoint;
            //测试时添加,1时为原图Map


            if (!isOffLine)
            {
                //开真空,不判断是否有料
                HW.Instance.mCard.SetCylinder(true, 0, shotWafer.WaferSize, ref mes, out haveWafer);

                //移动到焦距
                HW.Instance.mCard._Card.MoveAxisToAbsolute(2, GlobalRecipeTemp.recipeBasic.FocusPos, HW.Instance.mCard.CenterPointAixs2MoveVel);
                //真空延迟时间

                Thread.Sleep(HW.Instance.systemParam.InspectDelayTime * 1000);

                if (inspectMode == (int)InspectMode.平边检测)
                {
                    if (GlobalRecipeTemp.recipeBasic.AngleCheck)
                    {
                        autoRotate.AutoCheck(shotWafer, GlobalRecipeTemp, out phiDiff);
                    }
                    goto PlatMoveEnd;
                }
                else if (inspectMode == (int)InspectMode.载台预扫)
                {
                    if (GlobalRecipeTemp.recipeBasic.EnableWaferPrescan)
                    {
                        PrescanPlat.PrescanParam param = PrescanPlat.PrescanParam.LoadParam(GlobalRecipeTemp.curRecipeDir);
                        if (param == null)
                        {
                            Log.Error("加载晶圆预扫参数失败," + GlobalRecipeTemp.curRecipeDir);

                        }   //计算配方拍摄点位
                        CalShotPoint(shotWafer, out shotPoint);
                        PrescanPlat.PrescanRecipeData ReciepeData = new PrescanPlat.PrescanRecipeData();
                        ReciepeData.MainRowStepMM = shotWafer.RowScanStep;
                        ReciepeData.MainColStepMM = shotWafer.ColScanStep;
                        shotWafer.WaferPrescan = true;

                        string path = HW.Instance.systemParam.ResultPath + "\\" + shotWafer.CassetID + "$" + shotWafer.WaferStation + "\\" + shotWafer.WaferID + "\\";
                        if (!HW.Instance.PrescanHelper.StartFindWaferWork(param.globalFindWafer, param.globalFindWafer.param.lightConfig, ReciepeData, path, shotPoint, out mes, out shotWafer.scanShotMes))
                        {
                            Log.Error(mes);
                        }


                    }
                    goto PlatMoveEnd;
                }
                else
                {
                    if (GlobalRecipeTemp.recipeBasic.AngleCheck)
                    {
                        autoRotate.AutoCheck(shotWafer, GlobalRecipeTemp, out phiDiff);
                    }

                }

                #region 清晰度等待
                if (HW.Instance.basicParam.WaitImageDefinition)
                {
                    HW.Instance.mCard.MoveToCentrePosition(HW.Instance.mCard.CenterPointAixs0MoveVel, HW.Instance.mCard.CenterPointAixs1MoveVel, HW.Instance.mCard.CenterPointAixs3MoveVel);

                    HW.Instance.mCard._Card.WaitAllAxisStop(10000);

                    if (!autoRotate.AutoWaitImage(shotWafer, GlobalRecipeTemp))
                    {
                        //设置料片状态
                        shotWafer.Status = enWaferState.转正失败.ToString();
                        if (HW.Instance.stationParam.RotateErrorNoAlarm)
                        {
                            if (curWafer != null)
                            {
                                curWafer.Result = "NG";
                                curWafer.JudgeMes = "清晰度检测失败";
                            }
                        }
                        else
                        {
                            mainForm.TrigStop("自动流程:清晰度检测失败", curWafer);
                            if (curWafer != null)
                                curWafer.statue = MainFlow.WaferStatueEnum.ReadyProcess;
                        }
                        mainForm.AddInspectedWafer(shotWafer);

                        //去取放料为

                        if (!HW.Instance.mCard.MoveToTakePutPosition(50, 50, 3, out mes))
                        {
                            Log.Error(mes);
                        }

                        HW.Instance.mCard.WaitStop(10000);
                        HW.Instance.mCard.SetCylinder(false, 3000);

                        return;
                    }
                }
                #endregion

                bool isReadyProcess = true;
                SubInspectStation.Station.Station station = null;
                if (inspectMode == 3 || inspectMode == 4)
                {
                    if (GlobalRecipeTemp.recipeBasic.SubStationIndex == -1)
                    {
                        Log.Error("未设置复检台功能索引！无法进行复检功能");
                        isReadyProcess = false;
                    }
                    else
                    {
                        if (!SubInspectStation.SubStationHelper.Instance.GetStation(GlobalRecipeTemp.recipeBasic.SubStationIndex, out station))
                        {
                            isReadyProcess = false;
                        } 
                    }
                }
                if (isReadyProcess && station is SubInspectStation.Station.DirectMeasureStation)
                {
                    #region 直接量测流程
                    while (isDelingImg)
                    {
                        Thread.Sleep(500);
                        Log.Info("等待已有图像文件删除完成:" + curWafer.WaferID);
                    }
                    Log.Info("进入检测流程-阵列运动开始" + shotWafer.WaferID);
                    if (HW.Instance.mCard.JudgeCyliner(1000, shotWafer.WaferSize, ref mes, out haveWafer))
                    {
                        if (!haveWafer)
                        {
                            if (curWafer != null)
                            {
                                curWafer.Result = "NG";
                                curWafer.JudgeMes = "载台真空异常,无法检测，请判断载台上是否有料片！！";
                                curWafer.statue = MainFlow.WaferStatueEnum.ReadyProcess;
                                Log.Error("载台真空异常,无法检测，请判断载台上是否有料片！！");
                            }

                            mainForm.TrigStop("自动流程异常:载台真空异常", curWafer);

                        }
                        else
                        {
                            WaferManage.Instance.SetShotWafer(shotWafer);
                            shotWafer.SnapPosAll = 999;
                            shotWafer.UnAllowInspect = true;
                            mainForm.Invoke(new Action(() =>
                            {
                                if (WaferManage.Instance.GetReadyWaferCount() > 0)
                                {
                                    WaferStatue waferTmp = WaferManage.Instance.FindReadyWafer(shotWafer.WaferID);
                                    if (waferTmp == null)
                                    {
                                        if (shotWafer.IsAlign == true)
                                        {
                                            if (WaferManage.Instance.GetReadyWaferCount() > 0)
                                            {
                                                WaferManage.Instance.AddReadyWafer(1, shotWafer);
                                            }
                                            else
                                            {
                                                WaferManage.Instance.AddReadyWafer(shotWafer);
                                            }
                                        }
                                        else
                                        {
                                            WaferManage.Instance.AddReadyWafer(shotWafer);
                                        }
                                    }
                                    else
                                    {
                                        Log.Error("Error::已经存在相同ID料片");
                                    }
                                }
                                else
                                {
                                    WaferManage.Instance.AddReadyWafer(shotWafer);
                                }

                                mainForm.LastRowLook();
                            }));
                            Thread.Sleep(500);

                            lock (shotWafer.lockFinishNum)
                            {
                                shotWafer.FinishNum = 999;
                            }

                            if (station != null)
                            {
                                SubInspectStation.Param.WorkerParam workerParam = station.LoadWorkParam(HW.Instance.RecipeParam.RecipeParamPath, RecipeData.Instance.RecipeName);
                                SubInspectStation.Models.RunProcessData runProcessData = new SubInspectStation.Models.RunProcessData();
                                runProcessData.WaferID = shotWafer.WaferID;
                                runProcessData.DataBaseDir = HW.Instance.systemParam.ResultPath + "\\" + shotWafer.CassetID + "$" + shotWafer.WaferStation + "\\" + shotWafer.WaferID;
                                if (station.Run(shotWafer, workerParam, runProcessData, out SubInspectStation.Result.WorkedResult workedResult, out mes))
                                {
                                    workedResult.ConvertMeasureResultData(out CMeasureResult cMeasureResult);
                                    int OKNum = 0;
                                    int NGNum = 0;
                                    double AllNum = 0;
                                    foreach (var item in cMeasureResult.list_MethorItemValue)
                                    {
                                        if (item.ResultState.Contains("OK") || item.ResultState.Contains("ok") || item.ResultState.Contains(ResultStates.OK.ToString()))
                                        {
                                            OKNum++;
                                        }
                                        else
                                        {
                                            NGNum++;
                                        }
                                    }
                                    AllNum = cMeasureResult.list_MethorItemValue.Count;
                                    double OKPecent = 0;
                                    double NGPecent = 0;
                                    if (AllNum > 0)
                                    {
                                        OKPecent = OKNum / AllNum;
                                        NGPecent = NGNum / AllNum;
                                    }
                                    OutReportManager.ResultDispInfo resultDispInfo = new OutReportManager.ResultDispInfo();
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.产品ID.ToString(), shotWafer.WaferID));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.产品批号_料盒ID.ToString(), cMeasureResult.CassetID));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.工序.ToString(), cMeasureResult.WaferProcess));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.站点.ToString(), cMeasureResult.WaferStation));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.操作员名称.ToString(), HW.Instance.basicParam.OperatorName));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.机台编号.ToString(), HW.Instance.basicParam.MachineName));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测NG数.ToString(), NGNum));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测OK数.ToString(), OKNum));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月.ToString(), cMeasureResult.InspectStartTime.ToString("yyyy年MM月")));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日.ToString(), cMeasureResult.InspectStartTime.ToString("yyyy/MM/dd")));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日_横杠.ToString(), cMeasureResult.InspectStartTime.ToString("yyyy-MM-dd")));

                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日时分.ToString(), cMeasureResult.InspectStartTime.ToString("yyyy/MM/dd HH:mm")));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日时分秒.ToString(), cMeasureResult.InspectStartTime.ToString("yyyy/MM/dd HH:mm:ss")));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_时分秒.ToString(), cMeasureResult.InspectStartTime.ToString("HH:mm:ss")));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测总数.ToString(), AllNum));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月.ToString(), cMeasureResult.InspectEndTime.ToString("yyyy年MM月")));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日.ToString(), cMeasureResult.InspectEndTime.ToString("yyyy/MM/dd")));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日_横杠.ToString(), cMeasureResult.InspectEndTime.ToString("yyyy-MM-dd")));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日时分.ToString(), cMeasureResult.InspectEndTime.ToString("yyyy/MM/dd HH:mm")));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日时分秒.ToString(), cMeasureResult.InspectEndTime.ToString("yyyy/MM/dd HH:mm:ss")));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_时分秒.ToString(), cMeasureResult.InspectEndTime.ToString("HH:mm:ss")));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测良率.ToString(), OKPecent));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.运行时间.ToString(), cMeasureResult.InspectTime));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.运行时间_分秒毫秒.ToString(), cMeasureResult.InspectedTime.TotalSeconds));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.配方名称.ToString(), cMeasureResult.RecipeName));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.All量测数据.ToString(), ""));
                                    resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.All量测标准差数据.ToString(), ""));
                                    int hour = DateTime.Now.Hour;
                                    int min = DateTime.Now.Minute;
                                    if (hour >= 8 && hour < 20)
                                    {
                                        if (min >= 0 && hour <= 30)
                                        {
                                            resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.班次符8_30.ToString(), "A"));
                                        }
                                        else
                                        {
                                            resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.班次符8_30.ToString(), "B"));
                                        }
                                    }
                                    else
                                    {
                                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.班次符8_30.ToString(), "B"));
                                    }

                                    OutReportManager.OutResultFileDatas OutResultFileDatas = new OutReportManager.OutResultFileDatas();

                                    string resultFileColDir = HW.Instance.systemParam.ResultFileColDir + "\\" + shotWafer.CassetID + "$" + shotWafer.WaferStation + "\\" + shotWafer.WaferID;
                                    string resultbaseDir = HW.Instance.systemParam.ResultPath + "\\" + shotWafer.CassetID + "$" + shotWafer.WaferStation + "\\" + shotWafer.WaferID;
                                    if (!workedResult.GenResultImage(resultbaseDir + "\\MeasureResultImage", out mes))
                                    {
                                        Log.Error(station.Name + "输出结果图失败" + mes);
                                    }
                                    OutReportManager.OutResultFileHelper outResultFileHelper = new OutReportManager.OutResultFileHelper(shotWafer.RecipeParamModelFilePath);
                                    outResultFileHelper.OutNeedMeasureFile(ref resultDispInfo, cMeasureResult.list_MethorItemValue, cMeasureResult.cryResult,
                                                                                     resultbaseDir,
                                                                                     out OutResultFileDatas, resultFileColDir);
                                }
                                else
                                {
                                    Log.Error(station.Name + "运行失败失败!" + mes);
                                }
                            }
                            WaferStatue.m_metux.Set();//设置量测片为有信号状态,
                        }
                    }
                    else
                    {
                        if (curWafer != null)
                        {
                            curWafer.Result = "NG";
                            curWafer.JudgeMes = "载台未判断到料片存在异常！！";
                            curWafer.statue = MainFlow.WaferStatueEnum.ReadyProcess;
                            Log.Error("载台未判断到料片存在异常！！");
                        }

                        mainForm.TrigStop("载台未判断到料片存在异常！!", curWafer);
                    }
                    #endregion
                }
                else if(isReadyProcess)
                {
                    #region 转正

                    if (HW.Instance.systemParam.EnablePlatRotate)//总开关
                    {

                        if (GlobalRecipeTemp.recipeBasic.IsUseRotateWafer == true && GlobalRecipeTemp.recipeBasic.RotateTypeValue == 0)
                        {
                            bool bret = HW.Instance.mCard._Card.MoveAxisToAbsolute(3, HW.Instance.mCard.CenterPointAixs3, HW.Instance.mCard.CenterPointAixs3MoveVel);
                        }
                        else if (GlobalRecipeTemp.recipeBasic.IsUseRotateWafer == true && GlobalRecipeTemp.recipeBasic.RotateTypeValue != 0)
                        {
                            bool bret = HW.Instance.mCard._Card.MoveAxisToAbsolute(3, GlobalRecipeTemp.recipeBasic.RotateTypeValue, HW.Instance.mCard.CenterPointAixs3MoveVel);
                            Log.Info("转正固定角度:" + GlobalRecipeTemp.recipeBasic.RotateTypeValue);
                        }

                        if ((GlobalRecipeTemp.recipeBasic.IsUseRotateWafer == true && GlobalRecipeTemp.recipeBasic.RotateTypeValue == 0) || (curWafer != null && !curWafer.IsFindWaferAngleSuccessful))
                        {
                            string mesRotate;
                            if (!autoRotate.AutoCorrect(0, GlobalRecipeTemp, HW.Instance.mCard.CenterPointAixs0, HW.Instance.mCard.CenterPointAixs1, out mesRotate, 2))
                            {
                                Log.Error(mesRotate);
                                //设置料片状态
                                shotWafer.Status = enWaferState.转正失败.ToString();
                                if (HW.Instance.stationParam.RotateErrorNoAlarm)
                                {
                                    if (curWafer != null)
                                    {
                                        curWafer.Result = "NG";
                                        curWafer.JudgeMes = "载台转正失败";
                                    }
                                }
                                else
                                {
                                    mainForm.TrigStop("自动流程:料片转正失败,流程停止,请复位流程", curWafer);
                                    if (curWafer != null)
                                        curWafer.statue = MainFlow.WaferStatueEnum.ReadyProcess;
                                }
                                mainForm.AddInspectedWafer(shotWafer);

                                //去取放料为

                                if (!HW.Instance.mCard.MoveToTakePutPosition(50, 50, 3, out mes))
                                {
                                    Log.Error(mes);
                                }

                                HW.Instance.mCard.WaitStop(10000);
                                HW.Instance.mCard.SetCylinder(false, 3000);

                                return;
                            }
                            else
                            {
                                autoRotate.m_isOK = true;
                            }
                        }
                        else if (GlobalRecipeTemp.recipeBasic.IsUseRotateWafer == true && GlobalRecipeTemp.recipeBasic.RotateTypeValue != 0)
                        {
                            //bool bret = HW.Instance.mCard._Card.MoveAxisToAbsolute(3, GlobalRecipeTemp.recipeBasic.RotateTypeValue, HW.Instance.mCard.CenterPointAixs3MoveVel);
                            //Log.Info("转正固定角度:" + GlobalRecipeTemp.recipeBasic.RotateTypeValue);
                        }
                        else
                        {
                            autoRotate.m_isOK = true;//不进行转正,设置转正状态为OK
                        }
                    }
                    else
                    {
                        Log.Info("总开关设置不存在载台转正功能！！");
                    }
                    #endregion

                    //计算配方拍摄点位
                    CalShotPoint(shotWafer, out shotPoint);

                    shotWafer.WaferPhiDiff = phiDiff;

                    if (GlobalRecipeTemp.recipeBasic.EnableWaferPrescan)
                    {

                        PrescanPlat.PrescanParam param = PrescanPlat.PrescanParam.LoadParam(GlobalRecipeTemp.curRecipeDir);
                        if (param == null)
                        {
                            Log.Error("加载晶圆预扫参数失败," + GlobalRecipeTemp.curRecipeDir);

                        }
                        PrescanPlat.PrescanRecipeData ReciepeData = new PrescanPlat.PrescanRecipeData();
                        ReciepeData.MainRowStepMM = shotWafer.RowScanStep;
                        ReciepeData.MainColStepMM = shotWafer.ColScanStep;
                        if (GlobalRecipeTemp.recipeBasic.IsUseRotateWafer == true && GlobalRecipeTemp.recipeBasic.RotateTypeValue != 0)
                        {
                            ReciepeData.MainInspectRotateAxis = GlobalRecipeTemp.recipeBasic.RotateTypeValue;
                        }
                        else
                        {
                            ReciepeData.MainInspectRotateAxis = HW.Instance.mCard.CenterPointAixs3;
                        }
                        shotWafer.WaferPrescan = true;
                        string path = HW.Instance.systemParam.ResultPath + "\\" + shotWafer.CassetID + "$" + shotWafer.WaferStation + "\\" + shotWafer.WaferID + "\\";
                        if (!HW.Instance.PrescanHelper.StartFindWaferWork(param.globalFindWafer, param.globalFindWafer.param.lightConfig, ReciepeData, path, shotPoint, out mes, out shotWafer.scanShotMes))
                        {
                            if (HW.Instance.stationParam.RotateErrorNoAlarm)
                            {
                                if (curWafer != null)
                                {
                                    curWafer.Result = "NG";
                                    curWafer.JudgeMes = mes;
                                }
                            }
                            else
                            {
                                mainForm.TrigStop("自动流程:预扫流程运行失败,流程停止,请复位流程", curWafer);
                                if (curWafer != null)
                                    curWafer.statue = MainFlow.WaferStatueEnum.ReadyProcess;
                            }
                            Log.Error(mes);
                            mainForm.AddInspectedWafer(shotWafer);

                            if (!HW.Instance.mCard.MoveToTakePutPosition(50, 50, 3, out mes))
                            {
                                Log.Error(mes);
                            }

                            HW.Instance.mCard.WaitStop(10000);
                            HW.Instance.mCard.SetCylinder(false, 3000);
                            return;
                        }
                        else
                        {
                            HW.Instance.lightConfig.SetWorkMode(2);//设置光控触发模式为外触发
                            if (!HW.Instance.lightConfig.ResSeq())
                            {
                                Log.Error("重置光控失败");
                            }
                        }

                        param.Dispose();

                    }

                    HW.Instance.lightConfig.SetWorkMode(2);//设置光控触发模式为外触发
                    if (!HW.Instance.lightConfig.ResSeq())
                    {
                        Log.Error("重置光控失败");
                    }

                    while (isDelingImg)
                    {
                        Thread.Sleep(500);
                        Log.Info("等待已有图像文件删除完成:" + curWafer.WaferID);
                    }
                    Log.Info("进入检测流程-阵列运动开始" + shotWafer.WaferID);

                    if (HW.Instance.mCard.JudgeCyliner(1000, shotWafer.WaferSize, ref mes, out haveWafer))
                    {
                        if (!haveWafer)
                        {
                            if (curWafer != null)
                            {
                                curWafer.Result = "NG";
                                curWafer.JudgeMes = "载台真空异常,无法检测，请判断载台上是否有料片！！";
                                curWafer.statue = MainFlow.WaferStatueEnum.ReadyProcess;
                                Log.Error("载台真空异常,无法检测，请判断载台上是否有料片！！");
                            }

                            mainForm.TrigStop("自动流程异常:载台真空异常", curWafer);

                        }
                        else
                        {
                            shotWafer.shotPoint = shotPoint;
                            if (inspectMode == 1)
                            {
                                //阵列运动采图,用于生成原始Map
                                RegularWaferRunningFlow(isOffLine, GlobalRecipeTemp, shotWafer, shotPoint, inspectMode);

                            }
                            else if (inspectMode == 2)
                            {
                                //正检
                                RegularWaferRunningFlow(isOffLine, GlobalRecipeTemp, shotWafer, shotPoint, inspectMode);
                                if (curWafer != null && curWafer.IsAlign == true)
                                {
                                    SubStationWorkFlow(station, shotWafer.WaferID);
                                }
                            }
                            else if (inspectMode == 3)
                            {
                                WaferManage.Instance.SetShotWafer(shotWafer);
                                shotWafer.SnapPosAll = 999;
                                shotWafer.UnAllowInspect = true;
                                mainForm.Invoke(new Action(() =>
                                {
                                    if (WaferManage.Instance.GetReadyWaferCount() > 0)
                                    {
                                        WaferStatue waferTmp = WaferManage.Instance.FindReadyWafer(shotWafer.WaferID);
                                        if (waferTmp == null)
                                        {
                                            if (shotWafer.IsAlign == true)
                                            {
                                                if (WaferManage.Instance.GetReadyWaferCount() > 0)
                                                {
                                                    WaferManage.Instance.AddReadyWafer(1, shotWafer);
                                                }
                                                else
                                                {
                                                    WaferManage.Instance.AddReadyWafer(shotWafer);
                                                }
                                            }
                                            else
                                            {
                                                WaferManage.Instance.AddReadyWafer(shotWafer);
                                            }
                                        }
                                        else
                                        {
                                            Log.Error("Error::已经存在相同ID料片");
                                        }
                                    }
                                    else
                                    {
                                        WaferManage.Instance.AddReadyWafer(shotWafer);
                                    }

                                    mainForm.LastRowLook();
                                }));
                                Thread.Sleep(500);

                                lock (shotWafer.lockFinishNum)
                                {
                                    shotWafer.FinishNum = 999;
                                }
                                SubStationWorkFlow(station, shotWafer.WaferID);
                            }
                            else if (inspectMode == 4)
                            {
                                //阵列运动采图,然后进行量测
                                RegularWaferRunningFlow(isOffLine, GlobalRecipeTemp, shotWafer, shotPoint, inspectMode);
                                //MoveMeasurePos(curWafer, true, curWaferID);
                                SubStationWorkFlow(station, shotWafer.WaferID);
                            }


                        }
                    }
                    else
                    {
                        if (curWafer != null)
                        {
                            curWafer.Result = "NG";
                            curWafer.JudgeMes = "载台未判断到料片存在异常！！";
                            curWafer.statue = MainFlow.WaferStatueEnum.ReadyProcess;
                            Log.Error("载台未判断到料片存在异常！！");
                        }

                        mainForm.TrigStop("载台未判断到料片存在异常！!", curWafer);
                    }
                }

            PlatMoveEnd:
                stopw.Stop();
                shotWafer.RunEndTime = DateTime.Now;
                shotWafer.PlatMoveTime = (shotWafer.RunEndTime - shotWafer.RunStartTime).TotalMilliseconds.ToString();
                Log.Info("总用时为：" + stopw.ElapsedMilliseconds);

                if (GlobalRecipeTemp.recipeBasic.EnableReview)
                {
                    if (WaferStatue.m_metux_review.WaitOne())//等待合档完成
                    {
                        Log.Info("回拍完成");
                    }
                    else
                    {
                        Log.Info("回拍未完成,超时退出,进行数据上抛操作");
                    }
                }

                if (!isOffLine)
                {
                    //异步走Z轴
                    Task.Run(() =>
                    {
                        HW.Instance.mCard._Card.MoveAxisToAbsolute(2, GlobalRecipeTemp.recipeBasic.FocusPos, 5);
                    });
                 
                    if (inspectMode == 1)//原始map流程不放真空,防止走量测位置出现偏差
                    {

                    }
                    else
                    {
                        if (!HW.Instance.mCard.MoveToTakePutPosition(HW.Instance.mCard.PutGetPositionAxis0MoveVel, HW.Instance.mCard.PutGetPositionAxis1MoveVel, HW.Instance.mCard.PutGetPositionAxis3MoveVel, out mes))
                        {
                            Log.Error(mes);

                        }
                        HW.Instance.mCard.WaitMutlAxisStop(new int[] { 0, 1, 3 }, 10000);//等待XY旋转轴移动到上料位

                        //开真空,不判断是否有料
                        HW.Instance.mCard.SetCylinder(false, 0, shotWafer.WaferSize, ref mes, out haveWafer);
                    }
                }
                return;

            }

        }

        public void SubStationWorkFlow(SubInspectStation.Station.Station station, string waferID)
        {
            Stopwatch stopwatch = new Stopwatch();
            int OverTime = 60000;
            stopwatch.Restart();
            WaferStatue wafer;

            //wafer = WaferManage.Instance.WaferList.FirstOrDefault(s=>s.WaferID == waferID);
            wafer = WaferManage.Instance.FindReadyWafer(waferID);
            if (autoRotate.m_isOK == false)
            {
                //转正失败,不进行量测
                Log.Error("转正失败,不进行复检");
                return;
            }
            //设置成长亮模式,提前把光控切换成常亮模式，并触发一次，因为OPT光控切换模式时，第一次触发响应时间会变长
            HW.Instance.lightConfig.SetWorkMode(1);
            HW.Instance.lightConfig.SoftTrigger(OPTC.LightGroupType.量测, 1);
            Thread.Sleep(400);
            HW.Instance.lightConfig.TurnOffAll();

            while (true)
            {
                //等待合档完成
                if (true == wafer.IsGenMapFinish)
                {
                    WaferStatue Wafer = XMLSerializer<WaferStatue>.Clone(wafer);
                    if (!wafer.UnAllowInspect)
                    {
                        if (wafer.m_stfinshChipInfo.list_FontChipInfo.Count < 1)
                        {
                            Log.Error("Error::检测晶粒数量为空,异常退出");
                            break;
                        }
                        foreach (ChipInfo item in wafer.m_stfinshChipInfo.list_FontChipInfo)
                        {
                            Wafer.m_stfinshChipInfo.list_FontChipInfo.Add(item.Clone());
                        }
                    }


                    SubInspectStation.Param.WorkerParam workerParam = station.LoadWorkParam(HW.Instance.RecipeParam.RecipeParamPath, RecipeData.Instance.RecipeName);
                    SubInspectStation.Models.RunProcessData runProcessData = new SubInspectStation.Models.RunProcessData();
                    runProcessData.WaferID = wafer.WaferID;
                    runProcessData.DataBaseDir = HW.Instance.systemParam.ResultPath + "\\" + wafer.CassetID + "$" + wafer.WaferStation + "\\" + wafer.WaferID;
                    if (station.Run(wafer, workerParam, runProcessData, out SubInspectStation.Result.WorkedResult workedResult, out string mes))
                    {
                        workedResult.ConvertMeasureResultData(out CMeasureResult cMeasureResult);
                        int OKNum = 0;
                        int NGNum = 0;
                        double AllNum = 0;
                        foreach (var item in cMeasureResult.list_MethorItemValue)
                        {
                            if (item.ResultState.Contains("OK") || item.ResultState.Contains("ok") || item.ResultState.Contains(ResultStates.OK.ToString()))
                            {
                                OKNum++;
                            }
                            else
                            {
                                NGNum++;
                            }
                        }
                        AllNum = cMeasureResult.list_MethorItemValue.Count;
                        double OKPecent = 0;
                        double NGPecent = 0;
                        if (AllNum > 0)
                        {
                            OKPecent = OKNum / AllNum;
                            NGPecent = NGNum / AllNum;
                        }
                        OutReportManager.ResultDispInfo resultDispInfo = new OutReportManager.ResultDispInfo();
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.产品ID.ToString(), waferID));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.产品批号_料盒ID.ToString(), cMeasureResult.CassetID));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.工序.ToString(), cMeasureResult.WaferProcess));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.站点.ToString(), cMeasureResult.WaferStation));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.操作员名称.ToString(), HW.Instance.basicParam.OperatorName));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.机台编号.ToString(), HW.Instance.basicParam.MachineName));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测NG数.ToString(), NGNum));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测OK数.ToString(), OKNum));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月.ToString(), cMeasureResult.InspectStartTime.ToString("yyyy年MM月")));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日.ToString(), cMeasureResult.InspectStartTime.ToString("yyyy/MM/dd")));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日_横杠.ToString(), cMeasureResult.InspectStartTime.ToString("yyyy-MM-dd")));

                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日时分.ToString(), cMeasureResult.InspectStartTime.ToString("yyyy/MM/dd HH:mm")));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_年月日时分秒.ToString(), cMeasureResult.InspectStartTime.ToString("yyyy/MM/dd HH:mm:ss")));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测开始时间_时分秒.ToString(), cMeasureResult.InspectStartTime.ToString("HH:mm:ss")));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测总数.ToString(), AllNum));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月.ToString(), cMeasureResult.InspectEndTime.ToString("yyyy年MM月")));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日.ToString(), cMeasureResult.InspectEndTime.ToString("yyyy/MM/dd")));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日_横杠.ToString(), cMeasureResult.InspectEndTime.ToString("yyyy-MM-dd")));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日时分.ToString(), cMeasureResult.InspectEndTime.ToString("yyyy/MM/dd HH:mm")));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_年月日时分秒.ToString(), cMeasureResult.InspectEndTime.ToString("yyyy/MM/dd HH:mm:ss")));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测结束时间_时分秒.ToString(), cMeasureResult.InspectEndTime.ToString("HH:mm:ss")));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.检测良率.ToString(), OKPecent));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.运行时间.ToString(), cMeasureResult.InspectTime));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.运行时间_分秒毫秒.ToString(), cMeasureResult.InspectedTime.TotalSeconds));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.配方名称.ToString(), cMeasureResult.RecipeName));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.All量测数据.ToString(), ""));
                        resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.All量测标准差数据.ToString(), ""));
                        int hour = DateTime.Now.Hour;
                        int min = DateTime.Now.Minute;
                        if (hour >= 8 && hour < 20)
                        {
                            if (min >= 0 && hour <= 30)
                            {
                                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.班次符8_30.ToString(), "A"));
                            }
                            else
                            {
                                resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.班次符8_30.ToString(), "B"));
                            }
                        }
                        else
                        {
                            resultDispInfo.publicReportNeedDatas.Add(new OutReportManager.publicReportNeedData(OutReportManager.Measure.PublicMeasureReportData.班次符8_30.ToString(), "B"));
                        }

                        OutReportManager.OutResultFileDatas OutResultFileDatas = new OutReportManager.OutResultFileDatas();

                        string resultFileColDir = HW.Instance.systemParam.ResultFileColDir + "\\" + wafer.CassetID + "$" + wafer.WaferStation + "\\" + wafer.WaferID;
                        string resultbaseDir = HW.Instance.systemParam.ResultPath + "\\" + wafer.CassetID + "$" + wafer.WaferStation + "\\" + wafer.WaferID;
                        if (!workedResult.GenResultImage(resultbaseDir + "\\MeasureResultImage", out mes))
                        {
                            Log.Error(station.Name + "输出结果图失败" + mes);
                        }
                        OutReportManager.OutResultFileHelper outResultFileHelper = new OutReportManager.OutResultFileHelper(wafer.RecipeParamModelFilePath);
                        outResultFileHelper.OutNeedMeasureFile(ref resultDispInfo, cMeasureResult.list_MethorItemValue, cMeasureResult.cryResult,
                                                                         resultbaseDir,
                                                                         out OutResultFileDatas, resultFileColDir);
                    }
                    else
                    {
                        Log.Error(station.Name + "运行失败!" + mes);
                    }
                    break;

                }
                else if (stopwatch.ElapsedMilliseconds > OverTime)
                {
                    //超时跳出循环
                    Log.Error("Error::量测已等待6min！");
                    break;
                }
                Thread.Sleep(500);
            }
            WaferStatue.m_metux.Set();//设置量测片为有信号状态,

            return;
        }



        public void CalShotPoint(WaferStatue wafer, out List<PublicFuctionMeth.ScanShotPoint> shotPoint)
        {
            shotPoint = new List<PublicFuctionMeth.ScanShotPoint>();



            double ImageHeihtMM = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].config.ImageHeightMM;
            double ImageWidthMM = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].config.ImageWidthMM;
            double PixelRate = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].config.PixelRate;
            double centerPointRow = HW.Instance.mCard.CenterPointAixs0;
            double centerPointColumn = HW.Instance.mCard.CenterPointAixs1;
            int RowAxisOrientation = (int)HW.Instance.mCard.RowAxisImageDirection;
            int ColAxisOrientation = (int)HW.Instance.mCard.ColumnAxisImageDirection;
          
            GlobalRecipeTemp.waferParam.CalPlatScanData(HW.Instance.mCard.ScanRowFirst, PixelRate, ImageWidthMM, ImageHeihtMM, RowAxisOrientation, ColAxisOrientation, centerPointRow, centerPointColumn, out shotPoint);
        
            wafer.RowScanStep = GlobalRecipeTemp.waferParam.RowScanStep;
            wafer.ColScanStep = GlobalRecipeTemp.waferParam.ColScanStep;
            wafer.ColumnScanStartPoint = GlobalRecipeTemp.waferParam.ColumnScanStartPoint;
            wafer.RowScanStartPoint = GlobalRecipeTemp.waferParam.RowScanStartPoint;

            if (GlobalRecipeTemp.waferParam.LargeCrystal)//大晶体先屏蔽
            {
                double RowScanStep;
                double ColScanStep;
                double RowScanStartPoint;
                double ColumnScanStartPoint;
                if (!autoRotate.AutoMotinPlanning(HW.Instance.systemParam.MainCameraIndex, GlobalRecipeTemp, centerPointRow, centerPointColumn, RowAxisOrientation, ColAxisOrientation, out RowScanStep, out ColScanStep, out RowScanStartPoint, out ColumnScanStartPoint))
                {
                    Log.Error("运动规划计算失败，按照常规路径进行检测");
                    return;
                }
                shotPoint.Clear();
                RowScanStartPoint += AutoRotateCorrect.AxisMoveRow;
                ColumnScanStartPoint += AutoRotateCorrect.AxisMoveCol;
                autoRotate.setAxisMoveOri();

                wafer.RowScanStep = RowScanStep;
                wafer.ColScanStep = ColScanStep;
                wafer.ColumnScanStartPoint = ColumnScanStartPoint;
                wafer.RowScanStartPoint = RowScanStartPoint;
                //晶圆半径
                double WaferChipRadius = 25.4 * GlobalRecipeTemp.waferParam.WaferSize * GlobalRecipeTemp.waferParam.EnlargeRate / 2;

                //确定总共扫描的行列数
                int RowScanCount = (int)Math.Ceiling(WaferChipRadius * 2 / RowScanStep);
                int ColScanCount = (int)Math.Ceiling(WaferChipRadius * 2 / ColScanStep);

                int count = 0;
                if (HW.Instance.mCard.ScanRowFirst)
                {
                    for (int r = 0; r < ColScanCount; r++)
                    {
                        int scanNum = r % 2; //如果是0就是顺行，如果是1就是逆行
                        if (scanNum == 0)
                        {
                            for (int c = 0; c < RowScanCount; c++)
                            {

                                double row = RowScanStartPoint + c * RowScanStep * RowAxisOrientation;
                                double col = ColumnScanStartPoint + r * ColScanStep * ColAxisOrientation;

                                double imageRow = RowScanStartPoint + c * RowScanStep;
                                double imageCol = ColumnScanStartPoint + r * ColScanStep;
                                if (PointInCircle(row, col, centerPointRow, centerPointColumn, WaferChipRadius))
                                {
                                    shotPoint.Add(new PublicFuctionMeth.ScanShotPoint(count, c, r, row, col, imageRow, imageCol, RowAxisOrientation, ColAxisOrientation));
                                }
                                count++;
                            }
                        }
                        else
                        {
                            for (int c = RowScanCount - 1; c > -1; c--)
                            {
                                double row = RowScanStartPoint + c * RowScanStep * RowAxisOrientation;
                                double col = ColumnScanStartPoint + r * ColScanStep * ColAxisOrientation;

                                double imageRow = RowScanStartPoint + c * RowScanStep;
                                double imageCol = ColumnScanStartPoint + r * ColScanStep;
                                if (PointInCircle(row, col, centerPointRow, centerPointColumn, WaferChipRadius))
                                {
                                    shotPoint.Add(new PublicFuctionMeth.ScanShotPoint(count, c, r, row, col, imageRow, imageCol, RowAxisOrientation, ColAxisOrientation));
                                }
                                count++;
                            }
                        }
                    }
                }
                else
                {
                    for (int r = 0; r < RowScanCount; r++)
                    {
                        int scanNum = r % 2; //如果是0就是顺行，如果是1就是逆行
                        if (scanNum == 0)
                        {
                            for (int c = 0; c < ColScanCount; c++)
                            {

                                double row = RowScanStartPoint + r * RowScanStep * RowAxisOrientation;
                                double col = ColumnScanStartPoint + c * ColScanStep * ColAxisOrientation;

                                double imageRow = RowScanStartPoint + r * RowScanStep;
                                double imageCol = ColumnScanStartPoint + c * ColScanStep;
                                if (PointInCircle(row, col, centerPointRow, centerPointColumn, WaferChipRadius))
                                {
                                    shotPoint.Add(new PublicFuctionMeth.ScanShotPoint(count, r, c, row, col, imageRow, imageCol, RowAxisOrientation, ColAxisOrientation));
                                }
                                count++;
                            }
                        }
                        else
                        {
                            for (int c = ColScanCount - 1; c > -1; c--)
                            {

                                double row = RowScanStartPoint + r * RowScanStep * RowAxisOrientation;
                                double col = ColumnScanStartPoint + c * ColScanStep * ColAxisOrientation;

                                double imageRow = RowScanStartPoint + r * RowScanStep;
                                double imageCol = ColumnScanStartPoint + c * ColScanStep;
                                if (PointInCircle(row, col, centerPointRow, centerPointColumn, WaferChipRadius))
                                {
                                    shotPoint.Add(new PublicFuctionMeth.ScanShotPoint(count, r, c, row, col, imageRow, imageCol, RowAxisOrientation, ColAxisOrientation));
                                }
                                count++;
                            }
                        }
                    }
                }
            }


        }


        /// <summary>
        /// 阵列运动
        /// </summary>
        /// <param name="RowCount"></param>
        /// <param name="CoulmnCount"></param>
        /// <param name="RowCenterPoint"></param>
        /// <param name="ColumnCenterPoint"></param>
        /// <param name="RowStep"></param>
        /// <param name="ColumnStep"></param>
        public void RegularWaferRunningFlow(bool isOffLine, RecipeData recipeItem, WaferStatue wafer, List<PublicFuctionMeth.ScanShotPoint> shotPoint, int inspectMode = 1)
        {
            //计算抽检的所有行列
            List<PublicFuctionMeth.StPoint> liPoint = new List<PublicFuctionMeth.StPoint>();
            if (GlobalRecipeTemp.recipeBasic.RecipeModelName == string.Empty)
            {
                Log.Error(GlobalRecipeTemp.RecipeName + "未设置参数模板,无法进行跑料");
                return;
            }
            PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
            string mes = "";
            if (!PublicFuctionMeth.UpLoadDataFileParam.Load(RecipeParamModel.ParamFileDir + "\\" + RecipeData.Instance.recipeBasic.RecipeModelName, out upLoadDataFileParam, out mes))
            {
                Log.Error(GlobalRecipeTemp.RecipeName + "加载参数模板对象失败,无法进行跑料" + mes);
                return;
            }
            PublicFuctionMeth.CSpotCheckOp.CalSpotCheckRowCol(upLoadDataFileParam.SpotCheckLoca, out liPoint);


            //计算总的点位数
            int SnapPosALL = 0;
            foreach (PublicFuctionMeth.ScanShotPoint item in shotPoint)
            {
                if (item.Use)
                {
                    if (upLoadDataFileParam.IsUseSpotCheck == true && inspectMode != 1)
                    {
                        PublicFuctionMeth.StPoint stPoint = new PublicFuctionMeth.StPoint();
                        stPoint.Row = item.Row;
                        stPoint.Col = item.Col;
                        bool bret = liPoint.Contains(stPoint);
                        if (bret == false)
                        {
                            continue;
                        }
                        else
                        {
                            item.SpotCheckPoint = true;
                            SnapPosALL++;
                        }
                    }
                    else
                    {
                        SnapPosALL++;
                    }
                }

            }


            wafer.SnapPosAll += SnapPosALL;
            wafer.SnapPosFont = SnapPosALL;
            wafer.SnapFontPosAllNum = SnapPosALL;

            //设置该片为进行取图的wafer
            WaferManage.Instance.SetShotWafer(wafer);

            mainForm.Invoke(new Action(() =>
            {
                if (WaferManage.Instance.GetReadyWaferCount() > 0)
                {
                    WaferStatue waferTmp = WaferManage.Instance.FindReadyWafer(wafer.WaferID);
                    if (waferTmp == null)
                    {
                        if (wafer.IsAlign == true)
                        {
                            if (WaferManage.Instance.GetReadyWaferCount() > 0)
                            {
                                WaferManage.Instance.AddReadyWafer(1, wafer);
                            }
                            else
                            {
                                WaferManage.Instance.AddReadyWafer(wafer);
                            }
                        }
                        else
                        {
                            WaferManage.Instance.AddReadyWafer(wafer);
                        }
                    }
                    else
                    {
                        Log.Error("Error::离线检测流程中已经存在相同ID料片" + wafer.WaferID + "--准备移除添加新项");
                        WaferManage.Instance.RemoveReadyWafer(wafer.WaferID);
                        WaferManage.Instance.AddReadyWafer(wafer);
                    }
                }
                else
                {
                    WaferManage.Instance.AddReadyWafer(wafer);
                }

                mainForm.LastRowLook();
            }));

            isFistMove = true;//这是阵列第一次移动

            #region 先扫描行 ,相机更换后

            foreach (PublicFuctionMeth.ScanShotPoint item in shotPoint)
            {
                if (upLoadDataFileParam.IsUseSpotCheck == true && inspectMode != 1)
                {
                    if (!item.SpotCheckPoint)
                    {
                        continue;

                    }
                }
                else if (item.Use)
                {
                    MoveRowColL(HW.Instance.mCard.ImageRowAxis, HW.Instance.mCard.ImageColumnAxis, item.Row, item.Col, item.FinalAxisRow, item.FinalAxisColumn, item.FinalImageAxisRow, item.FinalImageAxisColumn, HW.Instance.systemParam.MainCameraIndex, inspectMode, wafer);
                }

            }
            #endregion
        }


        public bool calcuDegreeRate(out double DegreeRate)
        {
            DegreeRate = 0;

            string mes = "";
            bool haveWafer;
            HW.Instance.mCard.SetCylinder(true, 3000, -1, ref mes, out haveWafer);
            //移动到焦距
            //HW.Instance.mCard._Card.MoveAxisToAbsolute(2, GlobalRecipeTemp.recipeBasic.FocusPos, 5);
            HW.Instance.mCard.MoveToCentrePosition(HW.Instance.mCard.CenterPointAixs0MoveVel, HW.Instance.mCard.CenterPointAixs1MoveVel, HW.Instance.mCard.CenterPointAixs3MoveVel);

            HW.Instance.mCard._Card.WaitAllAxisStop(10000);

            if (!autoRotate.calcuDegreeRate(out DegreeRate))
            {
                return false;
            }
            return true;
        }


        bool isFistMove = true;
        int lastRow;
        int lastCol;

        public void MoveRowColL(int rowAxisIndex, int colAxisIndex, int row, int col, double positionrow, double positioncol, double m_AxisRowlocal, double m_AxisCollocal, int CameraID, int inspMode, WaferStatue wafer)
        {
            int lightTimes = wafer.LightCount;
            double maxDelayTime = HW.Instance.mCard.MoveReachDelayTimeMax;
            double minDelayTime = HW.Instance.mCard.MoveReachDelayTimeMin;
            double moveVel = 0;
            if (isFistMove)
            {
                //运动到拍照点
                HW.Instance.mCard._Card.MoveAxisToAbsolute(rowAxisIndex, positionrow, HW.Instance.mCard.ScanMoveVel);
                HW.Instance.mCard._Card.MoveAxisToAbsolute(colAxisIndex, positioncol, HW.Instance.mCard.ScanMoveVel);
                HW.Instance.mCard.WaitMutlAxisStop(new int[] { rowAxisIndex, colAxisIndex }, 40000);
                lastRow = row;
                lastCol = col;
                isFistMove = false;
                DTools.CommonMethod.DelayMs(HW.Instance.mCard.FirstAxisMoveDelay);
            }
            else
            {
                moveVel = HW.Instance.mCard.ScanMoveVel + GlobalRunDeviceParam.RunAxisVelOffSet;
                if (moveVel < 100)
                {
                    moveVel = 100;
                }
                if (lastRow != row && lastCol != col)
                {
                  
                    HW.Instance.mCard._Card.MoveAxisToAbsolute(rowAxisIndex, positionrow, moveVel);
                    HW.Instance.mCard._Card.MoveAxisToAbsolute(colAxisIndex, positioncol, moveVel);
                    HW.Instance.mCard.WaitMutlAxisStop(new int[] { rowAxisIndex, colAxisIndex }, 40000);
                    lastRow = row;
                    lastCol = col;
                    if (HW.Instance.mCard.AxisMoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet > maxDelayTime)
                    {
                        DTools.CommonMethod.DelayMs(maxDelayTime);
                    }
                    else if (HW.Instance.mCard.AxisMoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet < minDelayTime)
                    {
                        DTools.CommonMethod.DelayMs(minDelayTime);
                    }
                    else
                    {
                        DTools.CommonMethod.DelayMs(HW.Instance.mCard.AxisMoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet);
                    }

                }
                else if (lastRow != row)
                {
                    HW.Instance.mCard._Card.MoveAxisToAbsolute(rowAxisIndex, positionrow, moveVel);
                    HW.Instance.mCard.WaitMutlAxisStop(new int[] { rowAxisIndex }, 40000);
                    lastRow = row;
                    if (rowAxisIndex == 0)
                    {

                        if (HW.Instance.mCard.AxisMoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet > maxDelayTime)
                        {
                            DTools.CommonMethod.DelayMs(maxDelayTime);
                        }
                        else if (HW.Instance.mCard.AxisMoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet < minDelayTime)
                        {
                            DTools.CommonMethod.DelayMs(minDelayTime);
                        }
                        else
                        {
                            DTools.CommonMethod.DelayMs(HW.Instance.mCard.AxisMoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet);
                        }

                    }
                    else
                    {

                        if (HW.Instance.mCard.Axis1MoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet > maxDelayTime)
                        {
                            DTools.CommonMethod.DelayMs(maxDelayTime);
                        }
                        else if (HW.Instance.mCard.Axis1MoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet < minDelayTime)
                        {
                            DTools.CommonMethod.DelayMs(minDelayTime);
                        }
                        else
                        {
                            DTools.CommonMethod.DelayMs(HW.Instance.mCard.Axis1MoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet);
                        }
                    }

                }
                else if (lastCol != col)
                {
                    HW.Instance.mCard._Card.MoveAxisToAbsolute(colAxisIndex, positioncol, moveVel);
                    HW.Instance.mCard.WaitMutlAxisStop(new int[] { colAxisIndex }, 40000);
                    lastCol = col;
                    if (colAxisIndex == 0)
                    {
                        if (HW.Instance.mCard.AxisMoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet > maxDelayTime)
                        {
                            DTools.CommonMethod.DelayMs(maxDelayTime);
                        }
                        else if (HW.Instance.mCard.AxisMoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet < minDelayTime)
                        {
                            DTools.CommonMethod.DelayMs(minDelayTime);
                        }
                        else
                        {
                            DTools.CommonMethod.DelayMs(HW.Instance.mCard.AxisMoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet);
                        }
                    }
                    else
                    {

                        if (HW.Instance.mCard.Axis1MoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet > maxDelayTime)
                        {
                            DTools.CommonMethod.DelayMs(maxDelayTime);
                        }
                        else if (HW.Instance.mCard.Axis1MoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet < minDelayTime)
                        {
                            DTools.CommonMethod.DelayMs(minDelayTime);
                        }
                        else
                        {
                            DTools.CommonMethod.DelayMs(HW.Instance.mCard.Axis1MoveReachDelay + GlobalRunDeviceParam.AxisDealyTimeOffSet);
                        }
                    }
                }
            }
            string cassetID = wafer.CassetID;
            string waferID = wafer.WaferID;
            string RecipeName = wafer.RecipeName;
            string station = wafer.WaferStation;
            for (int m = 0; m < lightTimes; m++)
            {
                //加入位置队列和图像队列
                DataCenter.SnapPositionQueue.Enqueue(new ImageDataConvert(row, col, m_AxisRowlocal, m_AxisCollocal, CameraID, m, 0, "", cassetID, waferID, RecipeName, station));
            }

            //触发拍照
            HW.Instance.mCard.TriggerCamera(0, lightTimes);

        }
 

        /// <summary>
        /// 拍照位置是不是在圆里，避免多拍照
        /// </summary>
        /// <param name="RowSnapPoint">0轴 </param>
        /// <param name="ColSnapPoint"></param>
        /// <param name="RowCenterPoint">0轴</param>
        /// <param name="ColCenterPoint"></param>
        /// <param name="?"></param>
        /// <param name="WaferSize"></param>
        /// <returns></returns>
        public bool PointInCircle(double RowSnapPoint, double ColSnapPoint, double RowCenterPoint, double ColCenterPoint, double CircleRadius)
        {
            double Distance = Math.Sqrt((RowSnapPoint - RowCenterPoint) * (RowSnapPoint - RowCenterPoint) +
                                        (ColSnapPoint - ColCenterPoint) * (ColSnapPoint - ColCenterPoint));

            if (Distance > CircleRadius + 7.68) //代表在圆的外面多加一点长度
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }


    public class RunDeviceParam
    {

        public double RunAxisVelOffSet = 0;

        public double AxisDealyTimeOffSet = 0;

        public void SetAxitVelAdd(double Vel)
        {
            if (Vel == 0)
            {
                RunAxisVelOffSet = 0;
                Log.Debug("扫描速度重置");
            }
            else
            {
                RunAxisVelOffSet += Vel;

                Log.Debug("扫描速度调整:" + RunAxisVelOffSet);
            }

        }

        public void SetDelayTime(double axisDelayTime)
        {
            if (axisDelayTime == 0)
            {
                AxisDealyTimeOffSet = 0;
                Log.Debug("到位间隔重置");
            }
            else
            {
                AxisDealyTimeOffSet += axisDelayTime;
                Log.Debug("扫描速度调整:" + AxisDealyTimeOffSet);
            }
        }

    }
}
