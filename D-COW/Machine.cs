/**********************************************

      类 名 称:Machine
      命名空间:D_COW
      创建时间:2021/4/29 10:04:58
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using CameraFactory;
using CameraWorkOperator;
using D_AOISystem.Common;
using D_AOISystem.ProcessThread;
using DataStructure;
using DataStructureBase;
using EquipSecsNet;
using HalconDotNet;
using InspectDataSummary;
using InspectionSystem;
using IntranetReader.FileType;
using MainFlow;
using OutReportManager;
using RecipeLibrary;
using SecsEquip;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;

namespace D_AOISystem
{
    public enum InspectMode
    {
        原始Map = 1,
        正检,
        背检,
        量测,
        平边检测,
        载台预扫
    }

    public class Machine
    {
        MainForm mainForm;
        //载台流程扫描完成标志位
        public bool isScanFinish { get { return Globe.isScanFinish; } }
        //机械手流程寻边完成标志位
        public bool isAlignFinish { get { return Globe.isAlignFinish; } }
        //机械手流程OCR完成标志位
        public bool isOCRFinish { get { return Globe.isOcrFinish; } }
        //机械手流程扫码枪完成标志位
        public bool isScanCodeFinish { get { return Globe.isScanerCodeFinish; } }
        /// <summary>
        /// 流程复位是否完成标志
        /// </summary>
        public bool isAutoProcessFinish { get { return Globe.isAutoProcessFinish; } }
        /// <summary>
        /// 流程是否触发暂停标志
        /// </summary>
        public bool IsAutoProcessPause { get { return Globe.IsAutoProcessPause; } }

        //扫描的料片数目是否正确
        public bool IaScanNumCorrect { get { return Globe.isAlignFinish; } }

        public Command cmd;//机械手通讯指令
        public Station station;
        public HW hw { get { return HW.Instance; } }

        public Action<HObject> dispImage;
        public Action<HObject> dispImageSub;
        public Action<HObject> dispImageMeasure;
        public Action<HObject> dispImageOCRUp;
        public Action<HObject> dispImageOCRDown;

        public int testNum = 1;
        public int delayTime = 1;

        //各种服务
        ImageProcessThread imageProcess = new ImageProcessThread();
        MotionRunThread motionRun;
        ImageMarkThread imageMark;
        ImageAquThread imageAqu;
        ResultCombian resultCombian;


        public Machine(MainForm mainForm)
        {
            this.mainForm = mainForm;

            //合档绑定
            WaferStatue.CombainFileFun += combianImage.CombainFile;
            WaferStatue.UpdataWaferData += combianImage.UpdataWaferData;

            //更新map图绑定
            combianImage.UpdateWaferMapAction += mainForm.UpdateWaferMap;
            //combianImage.UpdateWaferProdeCombineMapAction += mainForm.UpdateProdeCombineWaferMap;
            combianImage.A_AddInspectedWafer += mainForm.AddInspectedWafer;
            //通知离线检测出现异常
            WaferManage.A_OutlineInspectError += mainForm.TrigPauseForRecord;
        }

        //合档相关
        CombianImage combianImage = new CombianImage();

        bool isStartRun = false;
        bool IsInit = false;
        /// <summary>
        /// 加载本机配置
        /// </summary>
        public void LoadConfig()
        {
            HW.Load();
        }

        public void SaveConfig()
        {
            HW.Save();
        }
        public void StartUp()
        {
            Log.Info("开始启动");
            string mes = "";
            //主辅机启动不同的服务
            if (HW.Instance.systemParam.stationType == StationType.master)
            {
                if (HW.Instance.systemParam.ExitSecsGem)
                {
                    Log.Info("初始化SecsGem通讯");
                    // 设置recipe的路径    
                    JngSecs.m_pSecs.SetRecipeDirectory(HW.Instance.RecipeParam.RecipeParamPath);
                    JngSecs.pCfg.RecipePath = HW.Instance.RecipeParam.RecipeParamPath;
                    // 注册回调函数
                    JngSecs.m_pSecs.m_pOnCommState = OnCommStateEventHandler;
                    JngSecs.m_pSecs.m_pOnControlState = OnControlStateEventHandler;
                    JngSecs.m_pSecs.m_pVarValueCallback = OnVariableValueHandler;
                    JngSecs.m_pSecs.m_pOnRemoteCommand = OnRemoteCommandEventHandler;
                    JngSecs.m_pSecs.m_pConstantValueCallback = OnConstantValueHandler;
                    JngSecs.m_pSecs.m_pConstantChangeCallback = OnConstantChangeHandle;
                    JngSecs.m_pSecs.m_pOnTerminal = OnTerminalEventHandler;
                    JngSecs.m_pSecs.m_pPPChangeNotifyProc = OnPPChangeNotifyEvent;

                    if (JngSecs.pCfg.EnableCommunication == 1)
                    {
                        JngSecs.m_pSecs.CommEnable();
                        JngSecs.m_pSecs.SetControlMode((CONTROL_MODE)JngSecs.pCfg.ControlModel);
                    }
                }


                if (!HW.Instance.LightControlerManager.Init(ref mes))
                {
                    Log.Error(mes);
                }

                if (HW.Instance.systemParam.MainCameraIndex != -1)
                {
                    HW.Instance.MainCameraWorkOperators = new CameraWorkOperator.CameraWorkOperator(HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex], HW.Instance.lightConfig);
                }
                if (HW.Instance.machineStateHelper != null)
                {
                    HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.闲置, null, "程序启动");
                    HW.Instance.machineStateHelper.ProcessWorkStatus(MachineRunState.ProcessStatus.程序开启);
                }
                WaferManage.Load();

                if (HW.Instance.systemParam.HaveTransportPlat)
                {
                    station = new Station(HW.Instance.systemParam.CasstesNum, HW.Instance.systemParam.WaferNum, HW.Instance.stationParam);
                    try
                    {
                        if (HW.Instance.TcpServerRobot.clients.Count > 0)
                        {
                            cmd = new Command(HW.Instance.TcpServerRobot.itcpServer, HW.Instance.TcpServerRobot.clients.Find(s => s.ClientName.Equals("机械手")).ClientIP, HW.Instance.stationParam);

                            cmd.TrigStop += mainForm.TrigStop;
                            cmd.TrigPause += mainForm.TrigPause;
                            cmd.Trigstrart += mainForm.TrigStart;
                            cmd.F_isAlignHaveWafer += GetWaferPlatState;
                            cmd.F_isPlatHaveWafer += IsPlatHaveWafer;
                            cmd.F_isPlatInPosition += IsPlatAllowToTakePut;
                            cmd.F_AlignWork += AlignWork;
                            cmd.F_CassetWaferExit += station.IsCassetLayNoExitWafer;
                            cmd.A_OCRWork += OffLineOCR;
                            cmd.A_InspectWork += OffLineTest;
                            cmd.F_InspectFinish += GetInspectScanStatue;
                            cmd.F_OCRFinish += GetOCRStatue;
                            cmd.F_CassetIOExit += station.CheckCassetOn;
                            cmd.F_GetRecipeDataRobot += GetRecipeDataRobot;
                            cmd.F_ScanerWork += ScanerWork;
                        }
                    }
                    catch (Exception ex)
                    {
                        cmd = null;
                    }
                    finally
                    {
                        if (cmd == null)
                            cmd = new Command(HW.Instance.TcpServerRobot.itcpServer, "", HW.Instance.stationParam);
                    }
                    station.F_GetRecipeSize += GetRecipeWaferSize;
                    station.F_GetMesState += GetMesState;
                    station.A_SetDataFromMes += SetDataFromMes;
                    station.F_IOState += HW.Instance.mCard.GetIOState;
                    station.Set_IOState += HW.Instance.mCard.SetIOState;
                    station.A_InspectedCasset += CallCassetInspectFinish;
                    station.A_StartCasset += CassetStartCasset;
                    cmd.A_GetWafer += GetWafer;
                    station.cmd = cmd;
                    station.F_GetAllTcpState += GetAllConnectState;
                    isStartRun = true;


                    HW.Instance.TcpServerRobot.itcpServer.SendMegAction += AddComInfo;
                    HW.Instance.TcpServerRobot.itcpServer.OnRecevice += tcpServerRobot_OnRecevice;
                    HW.Instance.TcpServerRobot.Listen();

                    if (HW.Instance.scannerManager != null)
                    {
                        if (!HW.Instance.scannerManager.ScanerOpen(out mes))
                        {
                            MessageBox.Show(mes);
                        }
                    }
                }
                if (HW.Instance.systemParam.haveAligner)
                {
                    HW.Instance.AlignerManager.SetInstance(cmd);
                    if (HW.Instance.AlignerManager.GetAligners().Count > 0)
                    {
                        HW.Instance.Aligner = HW.Instance.AlignerManager.GetAligner(0);
                        HW.Instance.Aligner.Init();
                    }
                    else
                    {
                        Log.Error("未配置足够巡边器对象，无法进行分配");
                    }
                }
                if (HW.Instance.systemParam.haveOCRStation)
                {
                    if (HW.Instance.systemParam.OCRLightControlIndex != -1)
                    {
                        if (HW.Instance.LightControlerManager.GetLightControl().Count > HW.Instance.systemParam.OCRLightControlIndex)
                        {
                            if (!(HW.Instance.systemParam.UpOCRCameraIndex != -1 && HW.Instance.CameraM.CameraList.Count() > HW.Instance.systemParam.UpOCRCameraIndex))
                            {
                                Log.Error("已配置相机数目不足,无法配置镭刻码上相机");
                            }
                            //else if (!(HW.Instance.systemParam.DownOCRCameraIndex != -1 && HW.Instance.CameraM.CameraList.Count() > HW.Instance.systemParam.DownOCRCameraIndex))
                            //{
                            //    Log.Error("已配置相机数目不足,无法配置镭刻码下相机");
                            //}
                            else
                            {
                                HW.Instance.ocrManage.SetOCRDeviceObj(HW.Instance.LightControlerManager.GetLightControl(HW.Instance.systemParam.OCRLightControlIndex),
                                    HW.Instance.CameraM.CameraList[HW.Instance.systemParam.UpOCRCameraIndex]/*,
                                    HW.Instance.CameraM.CameraList[HW.Instance.systemParam.DownOCRCameraIndex]*/);
                            }
                        }
                        else
                        {
                            Log.Error("OCR工位已配置光控索引超出光源控制器数量！");
                        }
                    }
                    else
                    {
                        Log.Error("OCR工位光源控制器未配置索引！");
                    }
                }
                if (HW.Instance.systemParam.haveRrescanPlat)
                {
                    HW.Instance.PrescanHelper.SetDevice(PrescanPlat.DecviceType.光控集合, HW.Instance.LightControlerManager.GetLightControl());
                    HW.Instance.PrescanHelper.SetDevice(PrescanPlat.DecviceType.控制卡, HW.Instance.mCard);
                    HW.Instance.PrescanHelper.SetDevice(PrescanPlat.DecviceType.扫码枪, HW.Instance.scannerManager);
                    HW.Instance.PrescanHelper.SetDevice(PrescanPlat.DecviceType.主检相机, HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex]);
                    if (HW.Instance.systemParam.FindWaferCameraIndex != -1 && HW.Instance.CameraM.CameraList.Count > HW.Instance.systemParam.FindWaferCameraIndex)
                    {
                        HW.Instance.PrescanHelper.SetDevice(PrescanPlat.DecviceType.预扫相机, HW.Instance.CameraM.CameraList[HW.Instance.systemParam.FindWaferCameraIndex]);
                    }
                    if (HW.Instance.systemParam.FingAngleCameraIndex != -1 && HW.Instance.CameraM.CameraList.Count > HW.Instance.systemParam.FingAngleCameraIndex)
                    {
                        HW.Instance.PrescanHelper.SetDevice(PrescanPlat.DecviceType.转正相机, HW.Instance.CameraM.CameraList[HW.Instance.systemParam.FingAngleCameraIndex]);
                    }
                }

                if (HW.Instance.systemParam.haveSubStation)
                {
                    if (HW.Instance.systemParam.SubCameraIndex != -1 && HW.Instance.CameraM.CameraList.Count > HW.Instance.systemParam.SubCameraIndex)
                    {
                        CameraWorkOperator.CameraWorkOperator subCameraOperator = new CameraWorkOperator.CameraWorkOperator(HW.Instance.CameraM.CameraList[HW.Instance.systemParam.SubCameraIndex], HW.Instance.LightControlerManager.GetLightControl(0));
                        SubInspectStation.Models.DevicesCol devicesCol = new SubInspectStation.Models.DevicesCol(HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex],
                                                                                                                 HW.Instance.CameraM.CameraList[HW.Instance.systemParam.SubCameraIndex],
                                                                                                                 HW.Instance.mCard,
                                                                                                                 HW.Instance.LightControlerManager.GetLightControl(0),
                                                                                                                 HW.Instance.MainCameraWorkOperators,
                                                                                                                 subCameraOperator);
                        SubInspectStation.SubStationHelper.Instance.Init(devicesCol);
                    }
                    else
                    {
                        MessageBox.Show("未设置复检相机索引，或相机列表数目不足！");
                    }

                }
                AutoFocusSystem.AutoFocusParam param;

                AutoFocusSystem.AutoFocusParam.Load(AppDomain.CurrentDomain.BaseDirectory + "\\Param\\AutoFocusValueCheck\\", out param, out string mes12);

                HW.Instance.FoucsPointAutoCheckHelper.SetDeviceObj(HW.Instance.mCard, 2, HW.Instance.lightConfig, HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex], HW.Instance.MainCameraWorkOperators, param);

                CameraRelate();//相机回调图片关联
                HW.Instance.TcpServer.Listen();
                resultCombian = new ResultCombian(true);
                imageAqu = new ImageAquThread();
                imageMark = new ImageMarkThread();
                motionRun = new MotionRunThread(mainForm);




                mainForm.formCollector = new FormCollector(HW.Instance, HW.Instance.RecipeParam, RecipeData.Instance, this);
                motionRun.Init();

                try
                {
                    if (HW.Instance.readerManager.readFiles is IntranetReader.IUseTcpConnect)
                    {
                        IntranetReader.IUseTcpConnect useTcp = HW.Instance.readerManager.readFiles as IntranetReader.IUseTcpConnect;
                        useTcp.StartTcpListen();
                        Log.Info("开始监听厂内Mes,等待连接");
                    }

                }
                catch (Exception ex)
                {
                    Log.Error("监听厂内Mes异常");
                    Log.Exception(ex);
                }

                HW.Instance.TcpServerOutLineResult.itcpServer.SendMegAction += AddOutlineComInfo;
                HW.Instance.TcpServerOutLineResult.itcpServer.OnRecevice += tcpServerOutline_OnRecevice;
                HW.Instance.TcpServerOutLineResult.Listen();


            }
            else
            {
                mainForm.formCollector = new FormCollector(HW.Instance, HW.Instance.RecipeParam, RecipeData.Instance, this);

                resultCombian = new ResultCombian(false);
                imageProcess.InitImageParam();//加载算法
                Thread.Sleep(3000);
                HW.Instance.TcpClient.StartConnect();
            }


            HW.Instance.RecipeParam.EChangeRecipeAction += LoadRecipe;//绑定配方载入方法
            HW.Instance.RecipeParam.EAddRecipeAction += AddRecipe;//绑定配方添加方法
            HW.Instance.RecipeParam.EDeleteRecipeAction += DeleteRecipe;//绑定配方删除方法

            if (HW.Instance.systemParam.stationType == StationType.master)
            {
                //初始化控制卡
                HW.Instance.mCard.InitCard();
                //打开光控
            }
        }

        public bool MacInit(ref string initMes, PublicFuctionMeth.FormProcessShow form = null)
        {
            bool res = true;
            form?.UpdateProgress(2, "初始化轴..");
            HW.Instance.mCard.GoHomeAll();
            HW.Instance.mCard._Card.WaitAllAxisHomeFinish(150000);
            form?.UpdateProgress(3, "初始化相机..");
            if (!HW.Instance.CameraM.OpenCameras(ref initMes))//打开所有相机
            {
                res = false;
            }

            HW.Instance.mCard._Card.WaitAllAxisStop(150000);
            HW.Instance.mCard._Card.MoveAxisToAbsolute(2, (double)RecipeData.Instance.recipeBasic.FocusPos, 10);
            form?.UpdateProgress(4, "载台初始化完成，移动至上料位..");
            string mes;
            if (!HW.Instance.mCard.MoveToTakePutPosition(50, 50, 5, out mes))
            {
                Log.Error(mes);
            }

            if (HW.Instance.systemParam.haveAligner && HW.Instance.AlignerManager != null)
            {
                form?.UpdateProgress(4, "寻边器初始化中···");

                string mes1 = "";
                if (!HW.Instance.Aligner.GoHome(ref mes1))
                {
                    initMes += mes + "\r\n";
                }
                if (!HW.Instance.Aligner.SetParam(RecipeData.Instance.Aligner, out mes1))
                {
                    initMes += mes + "\r\n";
                }


            }

            if (HW.Instance.systemParam.stationType == StationType.master)
            {
                if (HW.Instance.FoucsPointAutoCheckHelper.focusPointAutoCheckParam.EnableAutoFocusValueCheck && HW.Instance.mCard.config.AxisParams.Count > 2)
                {
                    form?.UpdateProgress(4, "根据自动焦距检测初始化数据中···");
                    if (HW.Instance.FoucsPointAutoCheckHelper.focusPointAutoCheckParam.CurFocusValueOffset != 0)
                    {
                        switch (HW.Instance.FoucsPointAutoCheckHelper.focusPointAutoCheckParam.OffsetType)
                        {
                            case FocusPointAutoCheck.FocusPointAutoCheckParam.校准方式.回原偏移:
                                {
                                    Log.Info("进行自动对焦检测功能初始补偿!!补偿坐标:" + HW.Instance.FoucsPointAutoCheckHelper.focusPointAutoCheckParam.CurFocusValueOffset);
                                    if (!HW.Instance.FoucsPointAutoCheckHelper.AxisGoHomeShift(out mes))
                                    {
                                        Log.Error(mes);
                                    }
                                }
                                break;
                            default:
                                break;
                        }
                    }

                }


                SetCameraConfig(RecipeData.Instance);


            }
            //等待轴移动到上料位
            HW.Instance.mCard._Card.WaitAllAxisStop(30000);
            HW.Instance.mCard.UpdatePos();
            form?.UpdateProgress(5, "载台初始化完成！！");
            IsInit = true;
            return res;

        }
        public AutoRotateCorrect GetAutoRotateObj()
        {
            return motionRun.autoRotate;
        }

        public void SetCameraConfig(RecipeData recipeData)
        {
            string mes = "";
            foreach (var item in recipeData.recipeBasic.cameraAppendParamSets)
            {
                if (item.CameraIndex != -1)
                {
                    if (item.CameraIndex < HW.Instance.CameraM.CameraList.Count)
                    {
                        if (HW.Instance.CameraM.CameraList[item.CameraIndex] is IAppendConfigSet)
                        {
                            if (item.Enable)
                            {
                                if (item.AppendGainValue != 0)
                                {
                                    if (!((IAppendConfigSet)HW.Instance.CameraM.CameraList[item.CameraIndex]).AppendConfigSet(AppendParam.增益, item.AppendGainValue, out mes))
                                    {
                                        Log.Error(mes);
                                    }
                                }
                                if (item.AppendExposureValue != 0)
                                {
                                    if (!((IAppendConfigSet)HW.Instance.CameraM.CameraList[item.CameraIndex]).AppendConfigSet(AppendParam.曝光, item.AppendExposureValue, out mes))
                                    {
                                        Log.Error(mes);
                                    }
                                }
                            }
                            else
                            {
                                if (!((IAppendConfigSet)HW.Instance.CameraM.CameraList[item.CameraIndex]).InitConfigSet(out mes))
                                {
                                    Log.Error(mes);
                                }
                            }

                        }
                        else
                        {
                            Log.Error(HW.Instance.CameraM.CameraList[item.CameraIndex].config.CameraType + "未实现相机参数补偿功能");
                        }
                    }
                    else
                    {
                        Log.Debug("配置的相机数目不足，无法设置相机补偿功能");
                    }
                }
                else
                {
                    Log.Debug(RecipeData.Instance.RecipeName + "相机补偿参数中，未指定相机索引！");
                }
            }
        }

        #region Secs回调

        /// <summary>
        /// 特定流程通知,
        /// </summary>
        /// <param name="ID"></param>
        public bool ProcessNotice(uint ID)
        {
            if (HW.Instance.systemParam.ExitSecsGem)
            {
                RcResult rcResult = JngSecs.m_pSecs.EventPos(ID);
                if (rcResult.rc == 0)
                {
                    return true;
                }
                else
                {
                    ProcessPause(rcResult.toString(), null);
                    return false;
                }
            }
            else
            {
                return true;
            }
        }


        [Description("通讯状态改变")]
        void OnCommStateEventHandler(object sender, CommStateEventArgs e)
        {
            mainForm.ChangeCommunicationState(e.nState.ToString());
            if (station != null)
            {
                station.EAPState = e.nState.ToString();
            }

        }

        [Description("控制状态改变")]
        void OnControlStateEventHandler(object sender, ControlStateEventArgs e)
        {
            mainForm.ChangeControlState(e.nState.ToString());
        }
        [Description("委托方式获取变量")]
        public string OnVariableValueHandler(object sender, VariableValueEventArgs e)
        {
            string pValue = "";

            // 返回VID的值
            switch (e.VID)
            {
                case 10001: pValue = "1"; break;
                case 10002: pValue = "13"; break;
                case 10003: pValue = "test"; break;
                case 10004:      // L数据类型(1层结构)
                    {

                        List<string> listData = new List<string>();
                        string nBarCode = CListOperate.listJoin("A", "123Code");     // 添加个子属性 
                        string pData2 = CListOperate.listJoin("A", "iik");     // 添加个子属性 
                        string pData3 = CListOperate.listJoin("HEX", "32EF29AX");     // 添加个子属性,HEX带的数据要偶数 

                        listData.Add("L");          // list数据
                        listData.Add(nBarCode);     // 跟随的子数据
                        listData.Add(pData2);     // 跟随的子数据
                        listData.Add(pData3);     // 跟随的子数据

                        pValue = CListOperate.listJoin(listData);
                    }
                    break;
                case 10005:      // L数据类型(2层结构)
                    {
                        //  L
                        //      L
                        //          A LOTIDA
                        //          A PROCESSIDA
                        //          A PRODUTA
                        //      L
                        //          A LOTIDB
                        //          A PROCESSIDB
                        //          A PRODUTB
                        //
                        List<string> listDataTopLevel = new List<string>();
                        List<string> listData1 = new List<string>();
                        List<string> listData2 = new List<string>();
                        string pLotID = CListOperate.listJoin("A", "lotA");     // 添加个子属性 
                        string pProcessID = CListOperate.listJoin("A", "proceeIDA");     // 添加个子属性 
                        string pProdutID = CListOperate.listJoin("A", "ProdutA");     // 添加个子属性 

                        // 1子层的内容 
                        listData1.Add("L");          // list数据
                        listData1.Add(pLotID);     // 跟随的子数据
                        listData1.Add(pProcessID);       // 跟随的子数据
                        listData1.Add(pProdutID);       // 跟随的子数据

                        pLotID = CListOperate.listJoin("A", "lotB");     // 添加个子属性 
                        pProcessID = CListOperate.listJoin("A", "proceeIDB");     // 添加个子属性 
                        pProdutID = CListOperate.listJoin("A", "ProdutB");     // 添加个子属性 

                        // 2子层的内容 
                        listData1.Add("L");          // list数据
                        listData1.Add(pLotID);     // 跟随的子数据
                        listData1.Add(pProcessID);       // 跟随的子数据
                        listData1.Add(pProdutID);       // 跟随的子数据

                        // 顶层的内容
                        listDataTopLevel.Add("L");
                        //    listDataTopLevel.Add(CListOperate.listJoin(listData1));
                        //     listDataTopLevel.Add(CListOperate.listJoin(listData2));

                        pValue = CListOperate.listJoin(listDataTopLevel);
                    }
                    break;


            }

            return pValue;
        }
        string currtensize = "";
        string SIZE = "";//尺寸
        // 远程控制
        REMOTE_REPLY OnRemoteCommandEventHandler(object sender, RemoteCommandHandlerEventArgs e)
        {

            switch (e.pCMD)
            {
                case "START":
                    {
                        if (e.mapParament.Count != 6)
                        {
                            // 个数不等于4                              
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;    // 参数不满足要求
                        }
                        string PORT = "";
                        string LOTID = "";
                        string RecipeName = "";
                        string LayerNo = "";
                        string OPID = "";
                        string WaferID = "";
                        List<string> WaferIDlist;
                        List<string> LayerNolist;
                        if (e.mapParament.ContainsKey("RecipeName"))
                        {
                            RecipeName = e.mapParament["RecipeName"];
                        }
                        else
                        {
                            Log.Error("START指令异常！参数：" + "RecopeName");
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        if (e.mapParament.ContainsKey("PORT"))
                        {
                            PORT = e.mapParament["PORT"];
                        }
                        else
                        {
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        if (e.mapParament.ContainsKey("LayerNo"))
                        {
                            LayerNo = e.mapParament["LayerNo"];
                            LayerNolist = LayerNo.Split(',').ToList();
                        }
                        else
                        {
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        if (e.mapParament.ContainsKey("LOTID"))
                        {
                            LOTID = e.mapParament["LOTID"];
                        }
                        else
                        {
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        if (e.mapParament.ContainsKey("OPID"))
                        {
                            OPID = e.mapParament["OPID"];
                        }
                        else
                        {
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        if (e.mapParament.ContainsKey("WaferID"))
                        {
                            WaferID = e.mapParament["WaferID"];
                            WaferIDlist = WaferID.Split(',').ToList();
                        }
                        else
                        {
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        if (station.MappingCassetAdd(LOTID, PORT, RecipeName, true, ref SIZE))
                        {
                            Log.Info("START指令添加完成,料框" + PORT + "号料框||" + SIZE + "寸");
                        }
                        else
                        {
                            Log.Error("START指令添加失败,料框" + PORT + "号料框||" + SIZE + "寸，请检查料框状态！");
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        if (station.StartSetWarferinfo(RecipeName, LOTID, new List<string>() { LOTID }, RecipeName, Convert.ToInt32(SIZE), Convert.ToInt32(PORT), OPID, LayerNolist, WaferIDlist))
                        {
                            Log.Info("START指令设置参数完成！");
                        }
                        if (station.StartCarrierToInspect(LOTID, Convert.ToInt32(PORT), HW.Instance.systemParam.ResultFileColDir + "\\", RecipeName))
                        {
                            SetAddCassetToOutLine(new List<string>() { (LOTID) }, Convert.ToInt32(PORT), RecipeName);
                            Log.Info("START指令加入完成,料框" + PORT + "号料框||批号" + LOTID);
                        }
                        else
                        {
                            Log.Info("START指令无法完成，" + PORT + "号料框||批号" + LOTID);
                            return REMOTE_REPLY.eCOMMAND_OTHER;
                        }
                        break;
                    }
                case "PP-SELECT":
                    {

                        string PORTID = "";
                        string PORT = "";
                        string LOTID = "";
                        string PPID = "";
                        string STATION = "";
                        if (e.mapParament.Count < 6)
                        {
                            // 个数不等于4                              
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;    // 参数不满足要求
                        }
                        if (e.mapParament.ContainsKey("PORTID"))
                        {
                            PORTID = e.mapParament["PORTID"];
                        }
                        else
                        {
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        if (e.mapParament.ContainsKey("PORT"))
                        {
                            PORT = e.mapParament["PORT"];
                        }
                        else
                        {
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        if (e.mapParament.ContainsKey("LOTID"))
                        {
                            LOTID = e.mapParament["LOTID"];
                        }
                        else
                        {
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        if (e.mapParament.ContainsKey("PPID"))
                        {
                            PPID = e.mapParament["PPID"];
                        }
                        else
                        {
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        if (e.mapParament.ContainsKey("STATION"))
                        {
                            STATION = e.mapParament["STATION"];
                        }
                        else
                        {
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        List<ReciveWaferMes> reciveWaferMes = new List<ReciveWaferMes>();

                        for (int i = 1; i < 26; i++)
                        {
                            if (e.mapParament.ContainsKey(i.ToString()))
                            {
                                reciveWaferMes.Add(new ReciveWaferMes(i, e.mapParament[i.ToString()]));
                            }

                        }

                        //if (station.UploadCassetDate(LOTID, Convert.ToInt32(PORT), PPID, PORTID, STATION, reciveWaferMes))
                        //{
                        //    Log.Info("PP-SELECT指令完成,料框" + PORT + "号料框||批号" + LOTID);
                        //}
                        //else
                        //{
                        //    Log.Error("PP-SELECT指令完成失败,料框" + PORT + "号料框||批号" + LOTID);
                        //    return REMOTE_REPLY.eCOMMAND_OTHER;
                        //}
                        break;
                    }
                case "LOAD":
                    {
                        try
                        {
                            string LotID = "";//批次
                            string PORT = "";//料盒号
                            //string CassetID = "";//料盒ID
                            string RecipeName = "";//配方

                            if (e.mapParament.Count != 3)
                            {
                                // 个数不等于4                              
                                return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;    // 参数不满足要求
                            }
                            if (e.mapParament.ContainsKey("LotID"))
                            {
                                LotID = e.mapParament["LotID"];
                            }
                            else
                            {
                                return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                            }
                            if (e.mapParament.ContainsKey("PORT"))
                            {
                                PORT = e.mapParament["PORT"];
                            }
                            else
                            {
                                return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                            }
                            //if (e.mapParament.ContainsKey("CassetID"))
                            //{
                            //    CassetID = e.mapParament["CassetID"];
                            //}
                            //else
                            //{
                            //    return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                            //}
                            if (e.mapParament.ContainsKey("RecipeName"))
                            {
                                RecipeName = e.mapParament["RecipeName"];
                            }
                            else
                            {
                                return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                            }
                            if (station.MappingCassetAdd(LotID, PORT, RecipeName, true, ref SIZE))
                            {
                                Log.Info("LOAD指令添加完成,料框" + PORT + "号料框||" + SIZE + "寸");
                            }
                            else
                            {
                                Log.Error("LOAD指令添加失败,料框" + PORT + "号料框||" + SIZE + "寸，请检查料框状态！");
                                return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                            }
                            bool OtherLOAD = station.RunOtherStepLOAD(true, Convert.ToInt32(PORT), RecipeName, Convert.ToInt32(SIZE)).Result;
                            if (OtherLOAD)
                            {
                                Log.Info("LOAD指令完成,料框" + PORT + "号料框||" + SIZE + "寸");
                            }
                            else
                            {
                                Log.Error("LOAD指令无法完成,料框" + PORT + "号料框||" + SIZE + "寸");
                                return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                            }
                            // cmd.Trigstrart(true);//需要测试！
                        }
                        catch (System.Exception ex)
                        {
                            Log.Error("LOAD指令异常！" + ex.Message);
                            return REMOTE_REPLY.eCOMMAND_PARAMETER_IS_INVALID;
                        }
                        break;
                    }
                case "其他命令处理":
                    Log.Error("命令不存在");
                    break;
                // 命令不存在
                default:
                    return REMOTE_REPLY.eCOMMAND_NOT_EXIST;
            }
            return REMOTE_REPLY.eCOMMAND_PERFORMED;
        }

        [Description("委托方式获取常量")]
        public string OnConstantValueHandler(object sender, ConstantValueEventArgs e)
        {
            string pValue = "";

            // 返回VID的值
            switch (e.nECID)
            {
                case 22003: pValue = "12"; break;
            }

            return pValue;
        }

        [Description("常量值发生改变：常量ID和数值")]
        public void OnConstantChangeHandle(object sender, ConstantChangeEventArgs e)
        {

        }
        [Description("终端消息")]
        TERMINAL_REPLY OnTerminalEventHandler(object sender, TerminalEventArgs e)
        {
            // 把显示处理给到界面线程
            return TERMINAL_REPLY.eDISPLAY_IN_WINDOW;
        }
        [Description("PP发生改变")]
        void OnPPChangeNotifyEvent(object sender, PPChangeNotifyEventArgs e)
        {
            switch (e.nChangeEvent)
            {
                case PP_CHANGE_TYPE.ePPLoad: break;
                case PP_CHANGE_TYPE.ePPDownload: break;
                case PP_CHANGE_TYPE.ePPDelete: break;
            }
        }
        #endregion


        #region 配方操作

        public bool LoadRecipe(string filePath, string recipeName, bool isSend = false)
        {
            try
            {
                if (!isScanFinish)
                {
                    MessageBox.Show("载台正在运动中,不允许切换配方" + recipeName);
                    Log.Info("载台正在运动中,不允许切换配方" + recipeName);
                    return false;
                }
                if (WaferManage.Instance.JudgeWorking())
                {
                    MessageBox.Show("离线检测正在工作中,不允许切换配方" + recipeName);
                    Log.Info("离线检测正在工作中,不允许切换配方" + recipeName);
                    return false;
                }
                Log.Info("开始加载参数文件:" + filePath);

                if (HW.Instance.systemParam.stationType != StationType.master)
                {
                    RecipeData.Load(filePath, recipeName, false);
                }
                else
                {
                    RecipeData.Load(filePath, recipeName, true);
                }

                Log.Info("加载检测文件:" + recipeName);
                imageProcess.InitImageParam();//加载算法

                if (HW.Instance.systemParam.stationType == StationType.master)
                {
                    //if (HW.Instance.systemParam.haveAligner)
                    //{
                    //     HW.Instance.AlignerManager.UpdateRecipeParam(RecipeData.Instance.Aligner);
                    //}
                    //if (HW.Instance.systemParam.haveOCRStation)
                    //{
                    //    HW.Instance.ocrManage.UpdateRecipeParam(RecipeData.Instance.OcrManagerParam);
                    //}
                    if (motionRun != null)
                    {
                        motionRun.UpdateAutoRotate(recipeName);
                    }

                    HW.Instance.SetCameraConfig(RecipeData.Instance, true);

                    if (mainForm.formCollector != null)
                    {
                        //用于多道光检测时，切换显示图片用
                        foreach (var item in HW.Instance.lightConfig.lightGroupParams)
                        {
                            item.lightConfigs.ListChanged += mainForm.formCollector.formImageDisp.FontLightTimesChange;
                        }

                        mainForm.formCollector.formImageDisp.FontLightTimesChange(null, null);
                    }

                    if (isSend)
                    {
                        if (HW.Instance.TcpServer.itcpServer != null)
                        {
                            if (DialogResult.Yes == MessageBox.Show("辅机参数是否进行切换？", "tips", MessageBoxButtons.YesNo))
                            {
                                var clients = HW.Instance.TcpServer.itcpServer.ClientSocketList;
                                string mes = "";
                                foreach (var item in clients)
                                {
                                    //发送数据给子机
                                    HW.Instance.TcpServer.itcpServer.SendData(item, "LoadRecipe&" + recipeName, Encoding.Default);
                                    mes += ("已发送参数更新指令至_" + item.WorkSocket.RemoteEndPoint + "\r\n");
                                    Thread.Sleep(100);
                                }
                                Log.Info(mes);
                            }
                        }
                    }


                }
                else
                {
                    if (HW.Instance.TcpClient.Client != null)
                    {
                        HW.Instance.TcpClient.SendData("Mes:" + HW.Instance.TcpClient.Client.WorkSocket.RemoteEndPoint + "已加载参数" + recipeName, Encoding.Default);
                    }
                }
                Log.Info("已加载配方" + recipeName);
                GC.Collect();
                return true;
            }
            catch (Exception ex)
            {
                if (HW.Instance.systemParam.stationType == StationType.master)
                {
                    Log.Exception(ex);
                }
                else if (HW.Instance.systemParam.stationType == StationType.slave)
                {
                    if (HW.Instance.TcpClient.Client != null)
                    {
                        HW.Instance.TcpClient.SendData("ErrorMes:" + HW.Instance.TcpClient.Client.WorkSocket.RemoteEndPoint + "加载参数异常" + ex.ToString(), Encoding.Default);
                    }
                }
                return false;
            }
        }

        /// <summary>
        /// 配方添加
        /// </summary>
        public void AddRecipe(string recipeName)
        {
            if (HW.Instance.systemParam.stationType == StationType.master)
            {
                if (DialogResult.Yes == MessageBox.Show("辅机是否进行添加？", "tips", MessageBoxButtons.YesNo))
                {
                    var clients = HW.Instance.TcpServer.itcpServer.ClientSocketList;

                    foreach (var item in clients)
                    {
                        //发送数据给子机
                        HW.Instance.TcpServer.itcpServer.SendData(item, "AddRecipe&" + recipeName, Encoding.Default);
                        Log.Info("已发送添加配方指令至_" + item.WorkSocket.LocalEndPoint);
                        Thread.Sleep(100);
                    }

                }
            }
            else if (HW.Instance.systemParam.stationType == StationType.slave)
            {
                if (HW.Instance.TcpClient.Client != null)
                {
                    HW.Instance.TcpClient.SendData("Mes:" + HW.Instance.TcpClient.Client.WorkSocket.LocalEndPoint + "已添加配方:" + recipeName, Encoding.Default);
                }
            }
        }

        /// <summary>
        /// 配方删除
        /// </summary>
        public void DeleteRecipe(bool isTestRecipe, string recipeName)
        {

            if (HW.Instance.systemParam.stationType == StationType.master)
            {
                if (DialogResult.Yes == MessageBox.Show("辅机是否进行删除？", "tips", MessageBoxButtons.YesNo))
                {
                    var clients = HW.Instance.TcpServer.itcpServer.ClientSocketList;
                    foreach (var item in clients)
                    {
                        //发送数据给子机
                        HW.Instance.TcpServer.itcpServer.SendData(item, "DeleteRecipe&" + recipeName, Encoding.Default);
                        Log.Info("已发送删除配方指令至_" + item.WorkSocket.LocalEndPoint);
                        Thread.Sleep(100);
                    }
                }
            }
            else if (HW.Instance.systemParam.stationType == StationType.slave)
            {
                if (HW.Instance.TcpClient.Client != null)
                {
                    HW.Instance.TcpClient.SendData("Mes:" + HW.Instance.TcpClient.Client.WorkSocket.LocalEndPoint + "已删除配方:" + recipeName, Encoding.Default);
                }
            }

        }
        /// <summary>
        /// 检测光源数量跟检测使用的是否对应
        /// </summary>
        public void CheckInspectImgIndex()
        {
            string[] platType = Enum.GetNames(typeof(InspectPlatType));
            string mes;
            foreach (string item in platType)
            {
                VisionInspectPlat inspectPlat = new VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, HW.Instance.RecipeParam.CurrentProject, (InspectPlatType)Enum.Parse(typeof(InspectPlatType), item));
                if (!inspectPlat.IsInitFinish(out mes))
                {
                    MessageBox.Show("初始化失败:" + mes);
                    break;
                }
                //foreach (var inspectItem in inspectPlat.InspectItems)
                //{
                //    if (inspectItem.inspectItemParam.ImageIndex > RecipeData.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检))
                //    {
                //        inspectItem.inspectItemParam.ImageIndex = 0;
                //        MessageBox.Show(item + "_" + inspectItem.InspectItemName + "_检测图像索引为:" + (inspectItem.inspectItemParam.ImageIndex + 1) + "超出光源数量，已置为默认第一道光");
                //        inspectItem.SaveParam();
                //    }
                //}
            }
        }


        public void UpdateCryDistance(int width, int height, int rowD, int colD)
        {
            RecipeData.Instance.waferParam.ChipWidth = width;
            RecipeData.Instance.waferParam.ChipHeiht = height;
            RecipeData.Instance.waferParam.ChipRowDis = rowD;
            RecipeData.Instance.waferParam.ChipColDis = colD;
        }
        #endregion

        #region 设置自动流程量测,抽检相关
        public void DeleteInspectFile(string cassetID, string station)
        {
            string mes;
            //删除该批号集合数据
            if (!PublicFuctionMeth.DirectorOperator.DeleteDirector(HW.Instance.systemParam.ResultFileColDir + "\\" + cassetID + "$" + station + "\\", out mes))
            {
                Log.Error("集合文件存在占用无法删除:" + mes);
            }
            if (HW.Instance.systemParam.deleteOrmove)//sunDH
            {
                //移动旧批次结果数据
                if (!Directory.Exists(HW.Instance.systemParam.ResultPath + "\\" + cassetID + "$" + station + "\\"))
                {
                    Log.Info("未找到已检批次数据" + HW.Instance.systemParam.ResultPath + "\\" + cassetID + "$" + station + "\\");
                }
                else
                {
                    now = DateTime.Now;
                    Directory.Move(HW.Instance.systemParam.ResultPath + "\\" + cassetID + "$" + station + "\\",
                       HW.Instance.systemParam.ResultPath + "\\" + cassetID + "$" + station + now.ToString("yyyyMMddHHmmss") + "\\");

                    Log.Info("已检批次数据移动至" + HW.Instance.systemParam.ResultPath + "\\" + cassetID + "$" + station + now.ToString("yyyyMMddHHmmss") + "\\");
                }
            }
            else
            {
                Task.Run(new Action(() =>
                {
                    //删除该批号结果数据
                    Log.Error("开始删除已检批号数据" + HW.Instance.systemParam.ResultPath + "\\" + cassetID + "$" + station + "\\");
                    if (!PublicFuctionMeth.DirectorOperator.DeleteDirector(HW.Instance.systemParam.ResultPath + "\\" + cassetID + "$" + station + "\\", out mes))
                    {
                        Log.Error("集合文件存在占用无法删除:" + mes);
                    }
                    else
                    {
                        Log.Info("删除已检批号数据完成" + HW.Instance.systemParam.ResultPath + "\\" + cassetID + "$" + station + "\\");
                    }
                }));
            }
        }
        public void SetRecipeAlign(string RecipeName, List<string> value)
        {
            try
            {
                RecipeData.Instance.recipeBasic.AlignLoca = value;
                RecipeData.Save(HW.Instance.RecipeParam.CurrentProject);
            }
            catch (Exception ex)
            {
                Log.Error("设置量测位置异常");
                Log.Exception(ex);
            }
        }
        public void SetRecipeInspect(string RecipeName, List<string> value)
        {
            try
            {
                if (RecipeData.Instance.recipeBasic.RecipeModelName == string.Empty)
                {
                    MessageBox.Show(RecipeData.Instance.RecipeName + "未设置参数模板，无法保存");
                    return;
                }
                PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
                string mes = "";
                if (!PublicFuctionMeth.UpLoadDataFileParam.Load(RecipeParamModel.ParamFileDir + "\\" + RecipeData.Instance.recipeBasic.RecipeModelName, out upLoadDataFileParam, out mes))
                {
                    MessageBox.Show(RecipeData.Instance.RecipeName + "保存抽检位置时加载参数对象失败，无法保存" + mes);
                    return;
                }
                upLoadDataFileParam.InspectLoca = value;
                upLoadDataFileParam.SaveParam(upLoadDataFileParam, RecipeParamModel.ParamFileDir + "\\" + RecipeData.Instance.recipeBasic.RecipeModelName);
                MessageBox.Show("设置完成");
            }
            catch (Exception ex)
            {
                Log.Error("设置抽检料层位置异常");
                Log.Exception(ex);
            }
        }
        #endregion

        #region 手持扫码枪 调档
        //临时锁
        Object m_LockPortParams = new object();
        /// <summary>
        /// 上机信息
        /// </summary>
        List<IntranetReader.FileType.CPortParam> m_PortParams = new List<IntranetReader.FileType.CPortParam>();
        /// <summary>
        /// 复位时清空记录料片信息
        /// </summary>
        public void ClearPortParams()
        {
            lock (m_LockPortParams)
            {
                m_PortParams.Clear();
            }
        }


        bool deleteOrmove = true;
        DateTime now = DateTime.Now;
        /// <summary>
        /// 扫码枪数据返回
        /// </summary>
        /// <param name="mes"></param>
        public bool GetScanMes(string scanID, string opID, bool isTest, int cassetIndex, bool isInverse)
        {
            string headText;
            List<string> data = new List<string>();
            List<string> recipes = new List<string>();
            string mes;
            bool isOK = false;
            if (opID != null)
            {
                hw.basicParam.OperatorName = opID;
            }
            if (HW.Instance.readerManager.readFiles is IntranetReader.IUseTcpConnect)
            {
                #region tcp文件读取   
                IntranetReader.FileType.CPortParam cPortParam = new IntranetReader.FileType.CPortParam();


                if (HW.Instance.readerManager.ReadFileDataByScanID(scanID, HW.Instance.basicParam.MachineName, opID, cassetIndex, HW.Instance.systemParam.WaferNum, isInverse, out data, out headText, out recipes, out mes, out cPortParam))
                {
                    if (m_PortParams.Find(s => s.Products.Find(a => a.Name.Equals(scanID)) != null) != null)
                    {
                        if (DialogResult.Yes == MessageBox.Show("改批次料已扫描进机台,是否替换？？", "Tips", MessageBoxButtons.YesNo))
                        {
                            m_PortParams.Remove(m_PortParams.Find((s => s.Products.Find(a => a.Name.Equals(scanID)) != null)));
                        }
                    }
                    Log.Info("添加新批次数据:" + cPortParam.PortId + "|" + cPortParam.Products[0].Name);
                    m_PortParams.Add(cPortParam);
                }
                else
                {
                    if (mes != "")
                    {
                        Log.Error(mes);
                    }

                    return false;
                }
                #endregion

            }
            else
            {
                #region 本地文件读取
                if (!HW.Instance.readerManager.ReadFileDataByScanID(scanID, HW.Instance.basicParam.MachineName, HW.Instance.systemParam.WaferNum, isInverse, out data, out headText, out recipes, out mes))
                {
                    Log.Info(mes);
                    return false;
                }
                #endregion
            }
            Log.Info("添加数据进行更新");
            Thread.Sleep(2000);
            string recipe = recipes.Find(s => s != string.Empty);

            RecipeData recipeTemp = RecipeData.LoadItemRecipeData(HW.Instance.RecipeParam.RecipeParamPath + "\\", recipe);
            if (recipeTemp.recipeBasic.RecipeModelName == string.Empty)
            {
                Log.Error(recipeTemp.RecipeName + "未设置配方参数模板");
                return false;
            }
            PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
            if (!PublicFuctionMeth.UpLoadDataFileParam.Load(RecipeParamModel.ParamFileDir + "\\" + RecipeData.Instance.recipeBasic.RecipeModelName, out upLoadDataFileParam, out mes))
            {
                Log.Error(recipeTemp.RecipeName + "设置抽检位置时加载参数对象失败,请检查相关配置文件" + mes);
                return false;
            }
            #region 抽检设置，默认都会往料片上加入进去
            try
            {
                if (upLoadDataFileParam.UseInspectControl)
                {
                    headText += ",抽检料片";
                    int lastIndex = upLoadDataFileParam.InspectLoca.LastIndexOf("1");
                    int count = upLoadDataFileParam.InspectLoca.Where(s => s.Equals("1")).Count();
                    if (data.Count > lastIndex)
                    {
                        for (int i = 0; i < data.Count; i++)
                        {
                            data[i] += ",";
                            data[i] += upLoadDataFileParam.InspectLoca[i];
                        }
                    }
                    else
                    {
                        //已经补位上去的值
                        int addNum = 0;
                        for (int i = upLoadDataFileParam.InspectLoca.Count - 1; i > 0; i--)
                        {
                            if (upLoadDataFileParam.InspectLoca[i] == "1")
                            {
                                if (i > data.Count)
                                {
                                    int lastDataIndex = data.Count - addNum - 1;
                                    data[lastDataIndex] += ",";
                                    data[lastDataIndex] += upLoadDataFileParam.InspectLoca[i];
                                }
                                else
                                {
                                    data[i] += ",";
                                    data[i] += upLoadDataFileParam.InspectLoca[i];
                                }
                            }
                            else
                            {
                                if (data.Count > i)
                                {
                                    data[i] += ",";
                                    data[i] += upLoadDataFileParam.InspectLoca[i];
                                }
                            }
                        }
                    }


                }
                else
                {
                    headText += ",抽检料片";
                    for (int i = 0; i < data.Count; i++)
                    {
                        if (data[i] != string.Empty)
                        {
                            data[i] += ",1";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("设置抽检位置异常");
                Log.Exception(ex);
            }

            #endregion

            IntranetReader.ReadFileParam readFileParam = HW.Instance.readerManager.readFiles.GetFileParam();

            if (isTest)
            {
                if (station.UpLoadReadFileDataWhenTest(scanID, recipeTemp.recipeBasic.WaferSize, data, headText, recipes, cassetIndex, readFileParam))
                {
                    isOK = true;
                }
                else
                {
                    isOK = false;
                }
            }
            else
            {
                try
                {
                    if (station.UpLoadReadFileData(scanID, recipeTemp.recipeBasic.WaferSize, data, headText, recipes, readFileParam, out cassetIndex))
                    {
                        isOK = true;
                    }
                    else
                    {
                        isOK = false;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("设置料框信息异常");
                    Log.Exception(ex);
                }

            }

            if (isOK)
            {
                if (recipeTemp != null && station.UpLoadAlignLocaData(scanID, recipeTemp.recipeBasic.AlignLoca))
                {
                    string stationName = "";
                    if (station.GetCassetStation(cassetIndex, out stationName))
                    {
                        //删除该批号集合数据
                        if (!PublicFuctionMeth.DirectorOperator.DeleteDirector(HW.Instance.systemParam.ResultFileColDir + "\\" + scanID + "$" + stationName + "\\", out mes))
                        {
                            Log.Error("集合文件存在占用无法删除:" + mes);
                        }
                        if (HW.Instance.systemParam.deleteOrmove)//sunDH
                        {
                            //移动旧批次结果数据
                            if (!Directory.Exists(HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\"))
                            {
                                Log.Info("未找到已检批次数据" + HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\");
                            }
                            else
                            {
                                now = DateTime.Now;
                                Directory.Move(HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\",
                                   HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + now.ToString("yyyyMMddHHmmss") + "\\");

                                Log.Info("已检批次数据移动至" + HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + now.ToString("yyyyMMddHHmmss") + "\\");
                            }
                        }
                        else
                        {
                            Task.Run(new Action(() =>
                            {
                                //删除该批号结果数据
                                Log.Error("开始删除已检批号数据" + HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\");
                                if (!PublicFuctionMeth.DirectorOperator.DeleteDirector(HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\", out mes))
                                {
                                    Log.Error("集合文件存在占用无法删除:" + mes);
                                }
                                else
                                {
                                    Log.Info("删除已检批号数据完成" + HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\");
                                }
                            }));
                        }
                        station.WriteShowCassetDatas(HW.Instance.systemParam.ResultFileColDir + "\\");

                        //启用写入文件进站
                        if (upLoadDataFileParam.WriteFileToEnterStation)
                        {
                            if (!Directory.Exists(upLoadDataFileParam.WriteFileToEnterStationPath))
                            {
                                Directory.CreateDirectory(upLoadDataFileParam.WriteFileToEnterStationPath);
                            }
                            using (StreamWriter sw = new StreamWriter(upLoadDataFileParam.WriteFileToEnterStationPath + "\\" + scanID + upLoadDataFileParam.EnterFileSuffix, false, Encoding.Default))
                            {
                                string writeData = "";
                                for (int i = 0; i < upLoadDataFileParam.EnterFilefileDataTypes.Count; i++)
                                {
                                    switch (upLoadDataFileParam.EnterFilefileDataTypes[i])
                                    {
                                        case PublicFuctionMeth.FileDataType.批号:
                                            writeData += scanID;
                                            break;
                                        case PublicFuctionMeth.FileDataType.站点:
                                            writeData += stationName;
                                            break;
                                        case PublicFuctionMeth.FileDataType.品名:
                                            writeData += recipe;
                                            break;
                                        case PublicFuctionMeth.FileDataType.机台ID:
                                            writeData += HW.Instance.basicParam.MachineName;
                                            break;
                                        case PublicFuctionMeth.FileDataType.操作员ID:
                                            writeData += opID;
                                            break;
                                        default:
                                            break;
                                    }
                                    if (i != upLoadDataFileParam.EnterFilefileDataTypes.Count - 1)
                                    {
                                        writeData += ",";
                                    }
                                }
                                sw.WriteLine(writeData);
                                sw.Close();
                            }
                        }
                        return true;
                    }
                    else
                    {
                        Log.Error("获取料框站点信息失败:" + cassetIndex);
                        return false;
                    }
                }
                else
                {
                    Log.Error("加载量测点位异常" + recipeTemp.RecipeName);
                    return false;
                }

            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 扫码枪数据返回   用于多批次数据调档
        /// </summary>
        /// <param name="mes"></param>
        public bool GetScansMes(List<string> scanID, string opID, bool isTest, int cassetIndex, bool isInverse)
        {
            string headText;
            List<IntranetReader.CassetReadData> cassetReadDatas = new List<IntranetReader.CassetReadData>();
            List<string> recipes = new List<string>();
            string mes;
            bool isOK = false;
            if (opID != null)
            {
                hw.basicParam.OperatorName = opID;
            }
            if (HW.Instance.readerManager.readFiles is IntranetReader.IUseTcpConnect)
            {
                IntranetReader.FileType.CPortParam cPortParam = new IntranetReader.FileType.CPortParam();
                if (HW.Instance.readerManager.ReadFileDataByScanID(scanID, HW.Instance.basicParam.MachineName, opID, cassetIndex, HW.Instance.systemParam.WaferNum, isInverse, out cassetReadDatas, out recipes, out cPortParam, out mes))
                {
                    #region new
                    bool isHave = false;

                    lock (m_LockPortParams)
                    {
                        foreach (string item in scanID)
                        {
                            if (m_PortParams.Find(s => s.Products.Find(a => a.Name.Equals(item)) != null) != null)
                            {
                                isHave = true;
                                break;
                            }
                        }
                    }
                    if (isHave)
                    {
                        if (DialogResult.Yes == MessageBox.Show("该批次料已扫描进机台,是否替换？？", "Tips", MessageBoxButtons.YesNo))
                        {
                            lock (m_LockPortParams)
                            {
                                foreach (string item in scanID)
                                {
                                    m_PortParams.Remove(m_PortParams.Find((s => s.Products.Find(a => a.Name.Equals(item)) != null)));
                                }
                            }
                        }
                    }
                    lock (m_LockPortParams)
                    {
                        Log.Info("多批次调档:添加新批次数据:" + cPortParam.PortId + "|");
                        m_PortParams.Add(cPortParam);
                        if (m_PortParams.Count > 200)
                        {
                            IntranetReader.FileType.CPortParam removePort = m_PortParams[0];
                            m_PortParams.RemoveAt(0);
                            Log.Error("自动清除缓存过多料盒上机信息,料盒号:" + removePort.PortId + "名称:" + removePort.LotID + "配方:" + removePort.RecipeName);
                        }
                    }
                    #endregion
                }
                else
                {
                    MessageBox.Show("调档失败" + mes, "Tips", MessageBoxButtons.OK);
                    Log.Error("多批次调档失败:" + mes);
                    return false;
                }

            }
            else
            {
                if (!HW.Instance.readerManager.ReadFileDataByScanID(scanID, HW.Instance.systemParam.WaferNum, isInverse, out cassetReadDatas, out recipes, out mes))
                {
                    MessageBox.Show(mes);
                    return false;
                }
            }
            string recipe = recipes.Find(s => s != string.Empty);
            IntranetReader.ReadFileParam readFileParam = HW.Instance.readerManager.readFiles.GetFileParam();
            RecipeData recipeTemp = XMLSerializer<RecipeData>.Load(HW.Instance.RecipeParam.RecipeParamPath + "\\" + recipe + "\\Solutions\\config.xml");
            if (recipeTemp == null)
            {
                Log.Error("获取抽检配方失败，请检查路径：" + HW.Instance.RecipeParam.RecipeParamPath + "\\" + recipe + "\\Solutions\\config.xml  路径名称或者配方文件名称是否有误");
                return false;
            }
            PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
            if (!PublicFuctionMeth.UpLoadDataFileParam.Load(RecipeParamModel.ParamFileDir + "\\" + RecipeData.Instance.recipeBasic.RecipeModelName, out upLoadDataFileParam, out mes))
            {
                Log.Error(recipeTemp.RecipeName + "设置抽检位置时加载参数对象失败,请检查相关配置文件" + mes);
                return false;
            }
            List<string> data = new List<string>();
            foreach (var item in cassetReadDatas)
            {
                data.AddRange(item.data);
            }

            #region 抽检设置，默认都会往料片上加入进去
            try
            {
                if (upLoadDataFileParam.UseInspectControl)
                {
                    foreach (var item in cassetReadDatas)
                    {
                        item.HeadText += ",抽检料片";
                    }

                    int lastIndex = upLoadDataFileParam.InspectLoca.LastIndexOf("1");
                    int count = upLoadDataFileParam.InspectLoca.Where(s => s.Equals("1")).Count();
                    if (data.Count > lastIndex)
                    {
                        for (int i = 0; i < data.Count; i++)
                        {
                            data[i] += ",";
                            data[i] += upLoadDataFileParam.InspectLoca[i];
                        }
                    }
                    else
                    {

                        for (int i = 0; i < upLoadDataFileParam.InspectLoca.Count; i++)
                        {
                            if (data.Count > i)
                            {
                                data[i] += ",";
                                data[i] += upLoadDataFileParam.InspectLoca[i];
                            }
                            else
                            {
                                if (upLoadDataFileParam.InspectLoca[i] == "1")
                                {
                                    for (int dataIndex = data.Count - 1; 0 <= dataIndex; dataIndex--)
                                    {
                                        List<string> dataSplit = data[dataIndex].Split(',').ToList();
                                        if (dataSplit.Count > 0 && dataSplit.Last() == "0")
                                        {
                                            dataSplit[dataSplit.Count - 1] = "1";
                                            string dataSelect = String.Join(",", dataSplit.ToArray());
                                            data[dataIndex] = dataSelect;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }


                }
                else
                {
                    for (int i = 0; i < data.Count; i++)
                    {
                        if (data[i] != string.Empty)
                        {
                            data[i] += ",1";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("设置料盒抽检料片位置异常:" + ex.Message);
                Log.Exception(ex);
            }
            int index = 0;
            foreach (var item in cassetReadDatas)
            {
                for (int i = 0; i < item.data.Count; i++)
                {
                    item.data[i] = data[i];
                    index++;
                }
                data.RemoveRange(0, index);
                index = 0;
            }

            #endregion


            if (isTest)
            {
                if (station.UpLoadReadFileDataWhenTest(cassetReadDatas, recipeTemp.recipeBasic.WaferSize, recipes, cassetIndex, readFileParam))
                {
                    isOK = true;
                }
                else
                {
                    isOK = false;
                }
            }
            else
            {
                if (station.UpLoadReadFileData(cassetReadDatas, recipeTemp.recipeBasic.WaferSize, recipes, readFileParam, out cassetIndex))
                {
                    isOK = true;
                }
                else
                {
                    isOK = false;
                }
            }
            if (isOK)
            {
                string stationName = "";
                if (recipeTemp != null && station.UpLoadAlignLocaData(null, recipeTemp.recipeBasic.AlignLoca))
                {
                    if (station.GetCassetStation(cassetIndex, out stationName))
                    {
                        foreach (IntranetReader.CassetReadData item in cassetReadDatas)
                        {
                            //删除该批号集合数据
                            if (!PublicFuctionMeth.DirectorOperator.DeleteDirector(HW.Instance.systemParam.ResultFileColDir + "\\" + item.CassetID + "$" + stationName + "\\", out mes))
                            {
                                Log.Error("集合文件存在占用无法删除:" + mes);
                            }
                            if (deleteOrmove)
                            {
                                //移动旧批次结果数据
                                if (!Directory.Exists(HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\"))
                                {
                                    Log.Info("未找到已检批次数据" + HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\");
                                }
                                else
                                {
                                    Directory.Move(HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\",
                                       HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + now.ToString("yyyyMMddHHmmss") + "\\");

                                    Log.Info("已检批次数据移动至" + HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + now.ToString("yyyyMMddHHmmss") + "\\");
                                }
                            }
                            else
                            {
                                Task.Run(new Action(() =>
                                {
                                    //删除该批号结果数据
                                    Log.Error("开始删除已检批号数据" + HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\");
                                    if (!PublicFuctionMeth.DirectorOperator.DeleteDirector(HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\", out mes))
                                    {
                                        Log.Error("集合文件存在占用无法删除:" + mes);
                                    }
                                    else
                                    {
                                        Log.Info("删除已检批号数据完成" + HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\");
                                    }
                                }));
                            }
                            station.WriteShowCassetDatas(HW.Instance.systemParam.ResultFileColDir + "\\");
                            //        Log.Error("集合文件删除失败:" + mes);
                            //    }
                            //    Task.Run(new Action(() =>
                            //    {
                            //       // 删除该批号集合数据
                            //        if (PublicFuctionMeth.DirectorOperator.DeleteDirector(HW.Instance.systemParam.ResultPath + "\\" + item.CassetID + "$" + stationName + "\\", out mes))
                            //        {
                            //            Log.Info("删除已检批号数据完成" + HW.Instance.systemParam.ResultPath + "\\" + item.CassetID + "$" + stationName + "\\");
                            //        }
                            //        else
                            //        {
                            //            Log.Error("已检批号数据删除失败:" + HW.Instance.systemParam.ResultPath + "\\" + item.CassetID + "$" + stationName + "\\");
                            //        }
                            //    }));
                            //}
                            //station.WriteShowCassetDatas(HW.Instance.systemParam.ResultFileColDir + "\\");
                            return true;
                        }
                        return true;
                    }
                    else
                    {
                        Log.Error("获取料框工位信息失败:" + cassetIndex);
                        return false;
                    }
                }
                else
                {
                    Log.Error("加载量测点位异常" + recipeTemp.RecipeName);
                    return false;
                }
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// 扫码枪数据返回
        /// </summary>
        /// <param name="mes"></param>
        public bool GetSingleScanMes(string scanID, string opID, bool isTest, int cassetIndex, WaferInfo curWafer, out string mes)
        {
            string headText;
            List<string> data = new List<string>();
            List<string> recipes = new List<string>();
            mes = "";

            bool isOK = false;
            if (opID != null)
            {
                hw.basicParam.OperatorName = opID;
            }
            if (HW.Instance.stationParam.AllowChangeRecipe)
            {
                if (HW.Instance.readerManager.readFiles is IntranetReader.IUseTcpConnect)
                {
                    #region tcp文件读取   
                    IntranetReader.FileType.CPortParam cPortParam = new IntranetReader.FileType.CPortParam();


                    if (HW.Instance.readerManager.ReadFileDataByScanID(scanID, HW.Instance.basicParam.MachineName, opID, cassetIndex, HW.Instance.systemParam.WaferNum, false, out data, out headText, out recipes, out mes, out cPortParam))
                    {
                        if (m_PortParams.Find(s => s.Products.Find(a => a.Name.Equals(scanID)) != null) != null)
                        {
                            if (DialogResult.Yes == MessageBox.Show("改批次料已扫描进机台,是否替换？？", "Tips", MessageBoxButtons.YesNo))
                            {
                                m_PortParams.Remove(m_PortParams.Find((s => s.Products.Find(a => a.Name.Equals(scanID)) != null)));
                            }
                        }

                        Log.Info("添加新批次数据:" + cPortParam.PortId + "|" + cPortParam.Products[0].Name);
                        m_PortParams.Add(cPortParam);
                    }
                    else
                    {
                        if (mes != "")
                        {
                            // MessageBox.Show(mes);
                        }

                        return false;
                    }
                    #endregion

                }
                else
                {
                    #region 本地文件读取
                    if (!HW.Instance.readerManager.ReadFileDataByScanID(scanID, HW.Instance.basicParam.MachineName, HW.Instance.systemParam.WaferNum, false, out data, out headText, out recipes, out mes))
                    {

                        string data1 = "";
                        foreach (var item in data)
                        {
                            data1 += item;
                            data1 += "\r\n";

                        }
                        Log.Error(mes);
                        Log.Error(data1);
                        return false;
                    }


                    #endregion
                }

                Log.Info("添加数据进行更新");
                Thread.Sleep(500);

                string recipe = recipes.Find(s => s != string.Empty);
                curWafer.Recipe = recipe;
                IntranetReader.ReadFileParam readFileParam = HW.Instance.readerManager.readFiles.GetFileParam();
                if (!station.UpLoadLayNoWaferFileData(curWafer, data.First(), recipe, readFileParam, out mes))
                {
                    Log.Error(mes);
                    return false;
                }

            }
            else
            {
                Log.Info("配方不进行更新");
            }


            RecipeData recipeTemp = RecipeData.LoadItemRecipeData(HW.Instance.RecipeParam.RecipeParamPath + "\\", curWafer.Recipe);
            if (recipeTemp.recipeBasic.RecipeModelName == string.Empty)
            {
                Log.Error(recipeTemp.RecipeName + "未设置参数模板");
                return false;
            }
            PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
            if (!PublicFuctionMeth.UpLoadDataFileParam.Load(RecipeParamModel.ParamFileDir + "\\" + RecipeData.Instance.recipeBasic.RecipeModelName, out upLoadDataFileParam, out mes))
            {
                Log.Error(recipeTemp.RecipeName + "设置抽检位置时加载参数对象失败,请检查相关配置文件" + mes);
                return false;
            }

            if (recipeTemp != null)
            {
                string stationName = "";
                if (station.GetCassetStation(cassetIndex, out stationName))
                {
                    //删除该批号集合数据
                    if (Directory.Exists(HW.Instance.systemParam.ResultFileColDir + "\\" + scanID + "$" + stationName + "\\"))
                    {
                        try
                        {
                            Directory.Delete(HW.Instance.systemParam.ResultFileColDir + "\\" + scanID + "$" + stationName + "\\", true);
                        }
                        catch (Exception ex)
                        {
                            Log.Error("集合文件存在占用无法删除" + HW.Instance.systemParam.ResultFileColDir + "\\" + scanID + "$" + stationName + "\\");
                            Log.Exception(ex);
                        }

                    }
                    Task.Run(new Action(() =>
                    {
                        //删除该批号结果数据
                        if (Directory.Exists(HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\"))
                        {
                            {
                                Log.Error("开始删除已检批号数据" + HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\");
                                try
                                {
                                    Directory.Delete(HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\", true);
                                    Thread.Sleep(100);
                                    Log.Error("删除已检批号数据完成" + HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\");
                                }
                                catch (Exception ex)
                                {
                                    Log.Error("文件存在占用无法删除" + HW.Instance.systemParam.ResultPath + "\\" + scanID + "$" + stationName + "\\");
                                    Log.Exception(ex);
                                }
                            }
                        }
                    }));

                    //启用写入文件进站
                    if (upLoadDataFileParam.WriteFileToEnterStation)
                    {
                        if (!Directory.Exists(upLoadDataFileParam.WriteFileToEnterStationPath))
                        {
                            Directory.CreateDirectory(upLoadDataFileParam.WriteFileToEnterStationPath);
                        }
                        using (StreamWriter sw = new StreamWriter(upLoadDataFileParam.WriteFileToEnterStationPath + "\\" + scanID + upLoadDataFileParam.EnterFileSuffix, false, Encoding.Default))
                        {
                            string writeData = "";
                            for (int i = 0; i < upLoadDataFileParam.EnterFilefileDataTypes.Count; i++)
                            {
                                switch (upLoadDataFileParam.EnterFilefileDataTypes[i])
                                {
                                    case PublicFuctionMeth.FileDataType.批号:
                                        writeData += scanID;
                                        break;
                                    case PublicFuctionMeth.FileDataType.站点:
                                        writeData += stationName;
                                        break;
                                    case PublicFuctionMeth.FileDataType.品名:
                                        writeData += curWafer.Recipe;
                                        break;
                                    case PublicFuctionMeth.FileDataType.机台ID:
                                        writeData += HW.Instance.basicParam.MachineName;
                                        break;
                                    case PublicFuctionMeth.FileDataType.操作员ID:
                                        writeData += opID;
                                        break;
                                    default:
                                        break;
                                }
                                if (i != upLoadDataFileParam.EnterFilefileDataTypes.Count - 1)
                                {
                                    writeData += ",";
                                }
                            }
                            sw.WriteLine(writeData);
                            sw.Close();
                        }
                    }
                    return true;
                }
                else
                {
                    Log.Error("获取料框站点信息失败:" + cassetIndex);
                    return false;
                }
            }
            else
            {
                Log.Error("加载配方参数失败" + recipeTemp.RecipeName);
                return false;
            }
        }


        /// <summary>
        /// 设置是否离线在线调档
        /// </summary>
        /// <param name="isMes"></param>
        public void SetDataFromMes(bool isMes)
        {
            HW.Instance.readerManager.readFiles.GetFileParam().IsToReadByMes = isMes;
        }

        /// <summary>
        /// 根据配方获取Wafer尺寸
        /// </summary>
        /// <param name="recipe"></param>
        /// <returns></returns>
        public double GetRecipeWaferSize(string recipe)
        {
            double waferSize = 4;
            try
            {
                RecipeData tmp = PublicFuctionMeth.XmlSerializer<RecipeData>.Load(HW.Instance.RecipeParam.RecipeParamPath + "\\" + recipe + "\\Solutions\\config.xml");
                if (tmp != null)
                {
                    waferSize = tmp.waferParam.WaferSize;
                }
                else
                {
                    waferSize = 2;
                }
                // mGetWaferSizeRecipe = recipe;

            }
            catch (Exception ex)
            {
                Log.Error("获取晶片尺寸异常");
                Log.Exception(ex);
            }
            return waferSize;
        }
        public bool GetRecipeOCRMode(string recipeName)
        {
            bool isRunningOCR = true;
            try
            {
                bool isRecipeOCRRunning = true;
                RecipeData tmp = PublicFuctionMeth.XmlSerializer<RecipeData>.Load(HW.Instance.RecipeParam.RecipeParamPath + "\\" + recipeName + "\\Solutions\\config.xml");
                if (tmp != null)
                {
                    isRecipeOCRRunning = tmp.recipeBasic.isOCRMode;
                }
                if (HW.Instance.stationParam.OCRMode == true && isRecipeOCRRunning == true)
                {
                    isRunningOCR = true;
                }
                else
                {
                    isRunningOCR = false;
                }
            }
            catch (Exception ex)
            {

            }
            return isRunningOCR;
        }
        /// <summary>
        /// 获取MES连接状态
        /// </summary>
        /// <returns></returns>
        public bool GetMesState()
        {
            bool bret = false;
            try
            {
                if (HW.Instance.readerManager.readFiles is IntranetReader.IUseTcpConnect)
                {
                    IntranetReader.IUseTcpConnect useTcp = HW.Instance.readerManager.readFiles as IntranetReader.IUseTcpConnect;
                    CTCPSocket.CTCPSever cTCP = useTcp.GetMesTcpObj();
                    if (cTCP.GetClients().Count > 0)
                    {
                        bret = true;
                    }
                }
                else
                {
                    return HW.Instance.readerManager.readFiles.GetFileParam().IsToReadByMes;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return bret;
        }

        public void CallCassetInspectFinish(CassetteInfo cassetteInfo)
        {
            //JngSecs.m_pSecs.VariableSet(10020, cassetteInfo.CassetID.ToString());
            //JngSecs.m_pSecs.VariableSet(10022, cassetteInfo.Wafers[0].Recipe);
            //JngSecs.m_pSecs.VariableSet(10023, cassetteInfo.CasseteeNo.ToString());
            JngSecs.m_pSecs.EventPos(13004);//发送料盒完成
            Log.Info("料框流程完成" + cassetteInfo.CassetID);
        }
        public void CassetStartCasset(CassetteInfo cassetteInfo)
        {
            //    JngSecs.m_pSecs.VariableSet(10008, cassetteInfo.CassetID.ToString());
            //    JngSecs.m_pSecs.VariableSet(10010, cassetteInfo.Wafers[0].Recipe);
            //    JngSecs.m_pSecs.VariableSet(10012, cassetteInfo.CasseteeNo.ToString());
            JngSecs.m_pSecs.EventPos(13002);//发送料盒开始
            Log.Info("料框开始工作" + cassetteInfo.CassetID);
        }
        public void GetWafer(WaferInfo wafer, int stationNo, int slot)
        {
            // JngSecs.m_pSecs.VariableSet(10008, wafer.WaferID.ToString());//料ID
            //JngSecs.m_pSecs.VariableSet(10018, stationNo.ToString());//料框
            //JngSecs.m_pSecs.VariableSet(10019, slot.ToString());//料层
            //JngSecs.m_pSecs.EventPos(13028);//发送当前取料
            Log.Info("料框开始取料" + stationNo.ToString());
        }



        #endregion

        #region 寻边器相关
        //public void CloseSerial()
        //{
        //    if(hw.m_AlignerSerial != null)
        //    {
        //        if(hw.m_AlignerSerial.GetSerialPortSatae() == true)
        //        {
        //            hw.m_AlignerSerial.CloseSerial ();
        //        }
        //    }
        //}
        #endregion

        #region 离线文件操作相关
        /// <summary>
        /// 写入机器上返回信息
        /// </summary>
        /// <param name="info"></param>
        public void AddOutlineComInfo(string info)
        {
            Log.Info("OutlineSend:" + info);
        }
        /// <summary>
        /// 离线程序返回指令
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tcpServerOutline_OnRecevice(object sender, NetWorkHelper.ICommond.TcpServerReceviceaEventArgs e)
        {
            Stopwatch watch = new Stopwatch();
            string msg = Encoding.Default.GetString(e.Data);
            Log.Info("OutlineRev:" + msg);
            if (msg.Contains("WaferUpLoad"))
            {
                if (HW.Instance.readerManager.readFiles.GetFileParam().IsToReadByMes == true)
                {
                    if (HW.Instance.readerManager.readFiles is IntranetReader.IUseTcpConnect)
                    {
                        string[] data = msg.Split(',');
                        if (data.Length >= 8)
                        {
                            string CassetNo = data[1];
                            string CassetID = data[2];
                            string LayerNO = data[3];
                            string OCRWaferID = data[4];
                            string MatchWaferID = data[5];
                            string ResultData = data[6];
                            string Statue = data[7];
                            int waferNum = 0;
                            int uploadNum = 0;
                            bool bsend = false;
                            foreach (IntranetReader.FileType.CPortParam item in m_PortParams)
                            {
                                foreach (IntranetReader.FileType.CProductID product in item.Products)
                                {
                                    string FindWaferId = MatchWaferID;
                                    IntranetReader.FileType.CWaferID curwafer = product.waferids.Find(s => s.waferid == FindWaferId);
                                    if (curwafer != null)
                                    {
                                        curwafer.yeilds = ResultData;
                                        curwafer.IsUpState = true;
                                        string mes = "";
                                        string[] param = new string[] { "1" };

                                        while (!(HW.Instance.readerManager.SetProcesssCmd(IntranetReader.MesTcpOperaCommand.单片结束, ref mes, HW.Instance.basicParam.MachineName, product.Name,
                                            item.OPId, item.PortId, curwafer.waferid, item.Products, curwafer.RecipeName, param)) && watch.ElapsedMilliseconds < 16000)
                                        {

                                            Log.Info("发送单片结束事件失败一次");
                                        }

                                        //HW.Instance.readerManager.SetProcesssCmd(IntranetReader.MesTcpOperaCommand.单片结束, ref mes, HW.Instance.basicParam.MachineName, product.Name,
                                        //    item.OPId, item.PortId, curwafer.waferid, item.Products, curwafer.RecipeName, param);
                                        Log.Info("发送单片结束事件:" + curwafer.waferid);
                                        //发送料片结束信息
                                        for (int i = 0; i < item.Products.Count; i++)
                                        {
                                            waferNum += item.Products[i].waferids.Count;
                                            for (int j = 0; j < item.Products[i].waferids.Count; j++)
                                            {
                                                if (item.Products[i].waferids[j].IsUpState == true)
                                                {
                                                    uploadNum++;
                                                }
                                            }
                                        }
                                        bsend = true;
                                    }
                                }
                                //判断是否已经上传完毕
                                if (waferNum == uploadNum && waferNum != 0)
                                {
                                    item.IsStart = true;
                                    string mes = "";
                                    string[] param = new string[] { "1" };

                                    while (!(HW.Instance.readerManager.SetProcesssCmd(IntranetReader.MesTcpOperaCommand.结束运行, ref mes, HW.Instance.basicParam.MachineName, "",
                               item.OPId, item.PortId, "", item.Products, item.RecipeName, param)) && watch.ElapsedMilliseconds < 16000)
                                    {

                                        Log.Info("发送下机事件失败一次");
                                    }
                                    //发送料盒信号
                                    //     HW.Instance.readerManager.SetProcesssCmd(IntranetReader.MesTcpOperaCommand.结束运行, ref mes, HW.Instance.basicParam.MachineName, "",
                                    //item.OPId, item.PortId, "", item.Products, item.RecipeName, param);
                                    Log.Info("发送下机事件:");
                                    m_PortParams.Remove(item);
                                    break;
                                }
                                if (bsend == true)
                                {
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            else if (msg.Contains("LotFinish"))
            {
                try
                {
                    string[] data = msg.Split(',');
                    if (data.Length >= 8)
                    {
                        string CassetNo = data[1];
                        string CassetID = data[2];
                        string LayerNO = data[3];
                        string OCRWaferID = data[4];
                        string MatchWaferID = data[5];
                        string ResultData = data[6];
                        string Statue = data[7];

                        IntranetReader.FileType.CPortParam portItem = m_PortParams.Find(s => s.PortId.Equals(CassetNo));
                        if (portItem != null)
                        {
                            portItem.IsStart = true;
                            string mes = "";
                            string[] param = new string[] { "1" };
                            //发送料盒信号
                            HW.Instance.readerManager.SetProcesssCmd(IntranetReader.MesTcpOperaCommand.结束运行, ref mes, HW.Instance.basicParam.MachineName, "",
                       portItem.OPId, portItem.PortId, "", portItem.Products, portItem.RecipeName, param);
                            Log.Info("发送下机事件:" + CassetNo + "|" + CassetID);
                            m_PortParams.Remove(portItem);
                        }
                        else
                        {
                            Log.Error("找不到相同端口的料盒" + CassetNo + "|" + m_PortParams.Count);
                            foreach (var item in m_PortParams)
                            {
                                Log.Error(item.PortId);
                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    Log.Error("批次数据完成，下机时出现异常");
                    Log.Exception(ex);
                }
            }
            else if (msg.Contains("ErrorCall"))
            {
                mainForm.BeginInvoke(new Action(() =>
                {
                    mainForm.ShowCallMes(msg, "离线数据窗体");
                }));
            }
            else if (msg.Contains("WaferData"))
            {
                string[] data = msg.Split(',');
                if (data.Length >= 6)
                {
                    string CassetNo = data[1];
                    string CassetID = data[2];
                    string LayerNO = data[3];
                    string JudgeMes = data[4];
                    string InspectResult = data[5];
                    string OCRID = data[6];
                    string mes = "";
                    if (hw.systemParam.HaveTransportPlat)
                    {
                        WaferInfo waferInfo;
                        if (station.FindWaferInfo(Convert.ToInt32(CassetNo), Convert.ToInt32(LayerNO), out waferInfo, out mes))
                        {
                            waferInfo.JudgeMes = JudgeMes;
                            waferInfo.Result = "";
                            waferInfo.Result = InspectResult;
                        }
                        if (waferInfo != null)
                        {
                            if (waferInfo.Result == "OK")
                            {
                                HW.Instance.machineStateHelper.AddAOICount(MachineRunState.AOIInspectedType.AOIOK);
                                mainForm.formCollector.formAllSummaryOfResult.UpdateWaferData(OCRID, "OK");
                            }
                            else
                            {
                                HW.Instance.machineStateHelper.AddAOICount(MachineRunState.AOIInspectedType.AOING);
                                mainForm.formCollector.formAllSummaryOfResult.UpdateWaferData(OCRID, "NG");
                            }
                        }
                    }
                }
            }
            else
            {
                mainForm.BeginInvoke(new Action(() =>
                {
                    mainForm.ShowMes(msg, "离线数据窗体");
                }));
            }
        }


        #endregion

        #region 机器手及通讯相关
        /// <summary>
        /// 写入机器上返回信息
        /// </summary>
        /// <param name="info"></param>
        public void AddComInfo(string info)
        {
            if (HW.Instance.debugParam.isShowTcpRobotSendMsg)
            {
                Log.Info("RobotSend:" + info);
            }

        }
        /// <summary>
        /// 机械手通讯返回指令
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tcpServerRobot_OnRecevice(object sender, NetWorkHelper.ICommond.TcpServerReceviceaEventArgs e)
        {
            string msg = Encoding.Default.GetString(e.Data);
            if (HW.Instance.debugParam.isShowTcpRobotRecMsg)
            {
                Log.Info("RobotRev:" + msg);
            }
            AnalyzMeg(msg);
        }
        /// <summary>
        /// 分析接收到的机械手信息
        /// </summary>
        /// <param name="msg"></param>
        public void AnalyzMeg(string msg)
        {

            if (msg == null || msg == "")
            {
                return;
            }
            cmd.sw.Stop();
            string revCmd = msg.Split(' ')[0];

            if (revCmd == "$" + RobotGlobal.Instance.sendCmd)
            {
                RobotGlobal.Instance.revCmd = revCmd;

                if (msg.Split(' ').Count() > 1)
                {
                    //结果解析
                    string Rst = msg.Split(' ')[1];

                    string[] rstArray = Rst.Split(',');

                    RobotGlobal.Instance.RstList.Clear();

                    foreach (var item in rstArray)
                    {
                        RobotGlobal.Instance.RstList.Add(item);
                    }
                    if (revCmd == "$MCD")//扫描结果
                    {
                        //调试设置所有料盒为true
                        //station.UpdateCassScanResult("111111111111111111111");
                        if (!RobotGlobal.Instance.isOutlineSend)
                        {
                            List<string> cassetName;
                            int cassetNo;
                            string workStation = "";
                            if (station.UpdateCassScanResult(Rst, out cassetName, out cassetNo, out workStation))
                            {
                                if (!HW.Instance.stationParam.SingleManager)
                                {
                                    SetAddCassetToOutLine(cassetName, cassetNo, workStation);
                                }

                            }
                        }
                    }
                    if (revCmd == "$RTIP")//机械手当前配方
                    {
                        m_CurRobotRecipe = Rst;

                    }
                }
                RobotGlobal.Instance.isOk = true;
            }
            else
            {
                bool setOK = false;
                if (revCmd.Contains("ERR"))
                {

                    RobotGlobal.Instance.isOk = false;
                    int No;
                    if (int.TryParse(msg.Split(' ')[1], out No))
                    {
                        string mes;
                        cmd.ErrorCodeAnalyze(No.ToString(), out mes);
                        if (RobotGlobal.Instance.Wafer != null)
                        {
                            RobotGlobal.Instance.Wafer.ErrorMes.Add(mes);
                        }
                        switch (station.Param.mPutWaferErrorFuction)
                        {
                            case StationParam.PutWaferErrorFuction.流程正常运行:
                                {
                                    RobotErrorCode code = (RobotErrorCode)Enum.Parse(typeof(RobotErrorCode), No.ToString());
                                    if (revCmd == "&ERR")
                                    {
                                        setOK = true;
                                    }
                                    else
                                    {

                                        ProcessError(mes, RobotGlobal.Instance.Wafer);
                                    }

                                }
                                break;
                            case StationParam.PutWaferErrorFuction.流程停止:
                                {
                                    ProcessError(mes, RobotGlobal.Instance.Wafer);
                                }
                                break;
                            case StationParam.PutWaferErrorFuction.流程暂停:
                                {
                                    RobotErrorCode code = (RobotErrorCode)Enum.Parse(typeof(RobotErrorCode), No.ToString());
                                    if (revCmd == "&ERR")
                                    {
                                        ProcessPause(mes, RobotGlobal.Instance.Wafer, true);

                                    }
                                    else
                                    {
                                        ProcessError(mes, RobotGlobal.Instance.Wafer);
                                    }
                                }
                                break;
                            default:
                                break;
                        }
                    }
                }
                if (setOK)
                {
                    RobotGlobal.Instance.isOk = true;
                }
                else
                {
                    RobotGlobal.Instance.isOk = false;
                }

            }
            RobotGlobal.Instance.Wafer = null;
            RobotGlobal.Instance.isFinist = true;
        }
        #endregion

        #region 相机相关

        #region MyRegion
        //#region 相机连续取图


        ///// <summary>
        ///// 相机连续取图状态
        ///// </summary>
        //bool CameraContinueShot = false;

        //public bool CameraContinueShotControl(bool isContinue)
        //{
        //    bool isShot = false;
        //    try
        //    {
        //        if (hw.systemParam.MainCameraIndex != -1)
        //        {
        //            if (IsFontCameraContinueShotFont())
        //            {
        //                isShot = true;
        //            }
        //        }
        //        if (hw.systemParam.SubCameraIndex != -1)
        //        {
        //            if (IsSubCameraContinueShotFont())
        //            {
        //                isShot = true;
        //            }
        //        }
        //        if (!isContinue)
        //        {
        //            if (hw.systemParam.MainCameraIndex != -1)
        //            {
        //                HW.Instance.CameraM.CameraList[hw.systemParam.MainCameraIndex].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //                EndFontContinueShot();
        //            }
        //            if (hw.systemParam.SubCameraIndex != -1)
        //            {
        //                HW.Instance.CameraM.CameraList[hw.systemParam.SubCameraIndex].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //                EndSubContinueShot();
        //            }
        //            Log.Info("已关闭相机连续采集.");
        //            CameraContinueShot = false;
        //            return false;
        //        }
        //        if (isContinue && isShot)
        //        {
        //            if (hw.systemParam.MainCameraIndex != -1)
        //            {
        //                HW.Instance.CameraM.CameraList[hw.systemParam.MainCameraIndex].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //                EndFontContinueShot();
        //            }
        //            if (hw.systemParam.SubCameraIndex != -1)
        //            {
        //                HW.Instance.CameraM.CameraList[hw.systemParam.SubCameraIndex].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //                EndSubContinueShot();
        //            }
        //            Log.Info("已关闭相机连续采集.");
        //            CameraContinueShot = false;
        //            return false;
        //        }
        //        else
        //        {

        //            if (hw.systemParam.MainCameraIndex != -1)
        //            {
        //                if (IsFontCameraContinueShotFont())
        //                {
        //                    HW.Instance.CameraM.CameraList[hw.systemParam.MainCameraIndex].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //                    EndFontContinueShot();
        //                }
        //                else
        //                {
        //                    HW.Instance.lightConfig.SoftTrigger(OPTC.LightGroupType.正检, 1);
        //                    StartFontContinueShot();
        //                }
        //            }
        //            if (hw.systemParam.SubCameraIndex != -1)
        //            {
        //                if (IsSubCameraContinueShotFont())
        //                {
        //                    HW.Instance.CameraM.CameraList[hw.systemParam.SubCameraIndex].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //                    EndSubContinueShot();
        //                }
        //                else
        //                {
        //                    HW.Instance.lightConfig.SoftTrigger(OPTC.LightGroupType.正检, 1);
        //                    StartSubContinueShot();
        //                }
        //            }
        //            Log.Info("已开启相机连续采集.");
        //            CameraContinueShot = true;
        //            return true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Info("开启/关闭相机连续采集异常." + ex.Message);
        //        CameraContinueShot = false;
        //        return false;
        //    }

        //}
        //public bool IsFontCameraContinueShot()
        //{
        //    return CameraContinueShot;
        //}

        //#endregion

        //#region 主检相机连续取图
        ///// <summary>
        ///// 主相机连续取图线程
        ///// </summary>
        //Task task_FontCameraGetImg;
        ///// <summary>
        ///// 主相机连续取图取消Token
        ///// </summary>
        //CancellationTokenSource canceltokenSourceFontCamera = new CancellationTokenSource();

        ///// <summary>
        ///// 正检相机连续取图状态
        ///// </summary>
        //bool CameraContinueShotFont = false;
        //public void StartFontContinueShot()
        //{
        //    if (CameraContinueShotFont)
        //    {
        //        Log.Info("正检相机连续采集中");
        //        return;
        //    }
        //    try
        //    {
        //        if (task_FontCameraGetImg != null)
        //        {
        //            task_FontCameraGetImg.Dispose();
        //        }

        //        HW.Instance.SetCameraConfig(RecipeData.Instance);

        //        canceltokenSourceFontCamera.Dispose();
        //        canceltokenSourceFontCamera = new CancellationTokenSource();
        //        task_FontCameraGetImg = new Task(new Action(() => FontCameraContinueShotFont(canceltokenSourceFontCamera.Token)), canceltokenSourceFontCamera.Token);
        //        task_FontCameraGetImg.Start();
        //        CameraContinueShotFont = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        CameraContinueShotFont = false;
        //        Log.Info("开启正检相机连续采集中异常");
        //        Log.Exception(ex);
        //    }


        //}
        //public void EndFontContinueShot()
        //{
        //    try
        //    {
        //        if (canceltokenSourceFontCamera != null)
        //        {
        //            canceltokenSourceFontCamera.Cancel();
        //        }
        //        Thread.Sleep(100);
        //        HW.Instance.lightConfig.SetWorkMode(2);
        //        HW.Instance.CameraM.CameraList[0].SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
        //        Thread.Sleep(150);
        //        CameraContinueShotFont = false;
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Info("关闭正检相机连续采集中异常");
        //        Log.Exception(ex);

        //    }


        //}
        //public void FontCameraContinueShotFont(CancellationToken ct)
        //{
        //    while (true)
        //    {
        //        //task取消
        //        if (ct.IsCancellationRequested)
        //        {
        //            return;
        //        }
        //        ImageStruct imageStruct = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].TakePhoto();
        //        HObject img;
        //        string errMsg = string.Empty;

        //        ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(0, imageStruct, out img, out errMsg);
        //        if (errMsg != string.Empty)
        //        {
        //            Log.Error(errMsg);
        //        }
        //        if (dispImage != null)
        //        {
        //            dispImage(img);
        //        }

        //        img.Dispose();

        //        //if (HW.Instance.CameraM.CameraList.Count>1)
        //        //{
        //        //    ImageStruct imageStruct1 = HW.Instance.CameraM.CameraList[1].TakePhoto();
        //        //    HObject img1;
        //        //    errMsg = string.Empty;

        //        //    ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(1, imageStruct1, out img1, out errMsg);
        //        //    if (errMsg != string.Empty)
        //        //    {
        //        //        Log.Error(errMsg);
        //        //    }
        //        //    if (dispImageSub != null)
        //        //    {
        //        //        dispImageSub(img1);
        //        //    }
        //        //    img1.Dispose();
        //        //}



        //    }
        //}
        //public bool IsFontCameraContinueShotFont()
        //{
        //    return CameraContinueShotFont;
        //}
        //#endregion
        #endregion


        #region 复检/背景相机连续取图
        /// <summary>
        /// 主相机连续取图线程
        /// </summary>
        Task task_SubCameraGetImg;
        /// <summary>
        /// 主相机连续取图取消Token
        /// </summary>
        CancellationTokenSource canceltokenSourceSubCamera = new CancellationTokenSource();
        bool CameraContinueShotFontSub = false;
        public void StartSubContinueShot()
        {
            if (CameraContinueShotFontSub)
            {
                Log.Info("复检相机连续采集中");
                return;
            }
            CameraContinueShotFontSub = true;
            if (task_SubCameraGetImg != null)
            {
                task_SubCameraGetImg.Dispose();
            }

            canceltokenSourceSubCamera.Dispose();
            canceltokenSourceSubCamera = new CancellationTokenSource();
            task_SubCameraGetImg = new Task(new Action(() => SubCameraContinueShotFont(canceltokenSourceSubCamera.Token)), canceltokenSourceSubCamera.Token);
            task_SubCameraGetImg.Start();
        }
        public void EndSubContinueShot()
        {
            CameraContinueShotFontSub = false;
            if (canceltokenSourceSubCamera != null)
            {
                canceltokenSourceSubCamera.Cancel();
            }
            Thread.Sleep(100);
        }
        public void SubCameraContinueShotFont(CancellationToken ct)
        {
            while (true)
            {
                //task取消
                if (ct.IsCancellationRequested)
                {
                    return;
                }
                ImageStruct imageStruct = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.SubCameraIndex].TakePhoto();
                HObject img;
                string errMsg = string.Empty;

                ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(1, imageStruct, out img, out errMsg);
                if (errMsg != string.Empty)
                {
                    Log.Error(errMsg);
                }
                if (dispImageSub != null)
                {
                    dispImageSub(img);
                }
                img.Dispose();
                Thread.Sleep(50);
            }
        }
        public bool IsSubCameraContinueShotFont()
        {
            return CameraContinueShotFontSub;
        }
        #endregion

        #region 复检/背景相机连续取图
        /// <summary>
        /// 主相机连续取图线程
        /// </summary>
        Task task_MeasureCameraGetImg;
        /// <summary>
        /// 主相机连续取图取消Token
        /// </summary>
        CancellationTokenSource canceltokenSourceMeasureCamera = new CancellationTokenSource();
        bool CameraContinueShotMeasure = false;
        public void StartMeasureContinueShot()
        {
            if (CameraContinueShotMeasure)
            {
                Log.Info("复检相机连续采集中");
                return;
            }
            CameraContinueShotMeasure = true;
            if (task_MeasureCameraGetImg != null)
            {
                task_MeasureCameraGetImg.Dispose();
            }

            canceltokenSourceMeasureCamera.Dispose();
            canceltokenSourceMeasureCamera = new CancellationTokenSource();
            task_MeasureCameraGetImg = new Task(new Action(() => MeasureCameraContinueShotFont(canceltokenSourceMeasureCamera.Token)), canceltokenSourceMeasureCamera.Token);
            task_MeasureCameraGetImg.Start();
        }
        public void EndMeasureContinueShot()
        {
            CameraContinueShotMeasure = false;
            if (canceltokenSourceMeasureCamera != null)
            {
                canceltokenSourceMeasureCamera.Cancel();
            }
            Thread.Sleep(100);
        }
        public void MeasureCameraContinueShotFont(CancellationToken ct)
        {
            while (true)
            {
                //task取消
                if (ct.IsCancellationRequested)
                {
                    return;
                }
                ImageStruct imageStruct = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MeasureCameraIndex].TakePhoto();
                if (imageStruct.DataLength == 0)
                {
                    Log.Error("量测相机获取图像失败");
                    continue;
                }
                HObject img;
                string errMsg = string.Empty;

                ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(HW.Instance.systemParam.MeasureCameraIndex, imageStruct, out img, out errMsg);
                if (errMsg != string.Empty)
                {
                    Log.Error(errMsg);
                }
                if (dispImageMeasure != null)
                {
                    dispImageMeasure(img);
                }
                img.Dispose();
                Thread.Sleep(50);
            }
        }
        public bool IsMeasureCameraContinueShotFont()
        {
            return CameraContinueShotMeasure;
        }
        #endregion


        public void CloseCamera()
        {
            try
            {
                for (int i = 0; i < hw.CameraM.CameraList.Count; i++)
                {
                    hw.CameraM.CameraList[i].CloseCamera();
                }
            }
            catch (Exception ex)
            {
                Log.Error("MC异常::关闭相机异常");
            }
        }
        public void CameraRelate()
        {
            //主检相机关联
            if (hw.CameraM.CameraList.Count > 0)
            {
                hw.CameraM.CameraList[0].ImageReceive = null;
                hw.CameraM.CameraList[0].ImageReceive += ImageReceive;
            }
            //主检相机关联
            if (hw.CameraM.CameraList.Count > 1)
            {
                hw.CameraM.CameraList[1].ImageReceive = null;
                hw.CameraM.CameraList[1].ImageReceive += ImageReceiveSub;
            }
        }
        int imageIndexShow = 0;//因为主检相机帧率过高，实时显示会导致丢帧以及内存保护问题
        void ImageReceive(ImageStruct image, bool isContinue)
        {
            if (isContinue)//连续采图
            {
                imageIndexShow++;

                if (imageIndexShow < 10)
                {
                    return;
                }

                imageIndexShow = 0;

                HObject himage = new HObject();

                if (himage.IsInitialized())
                {
                    himage.Dispose();
                }
                HOperatorSet.GenEmptyObj(out himage);
                string errMsg = string.Empty;
                himage.Dispose();
                bool bret = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(0, image, out himage, out errMsg);
                if (!bret)
                {
                    himage.Dispose();
                    Log.Error(errMsg);
                    image.bytes = null;
                    return;
                }

                if (dispImage != null)
                {
                    dispImage(himage);//界面显示，就委托出去
                }
                himage.Dispose();

                image.bytes = null;
            }
            else//硬触发采图，应该保存在队列中
            {
                //ImageStruct imgData = new ImageStruct();
                //if (image.bytes != null && image.DataLength > 0)
                //{
                //    imgData.Width = image.Width;
                //    imgData.Height = image.Height;
                //    imgData.pixelformat = image.pixelformat;
                //    imgData.DataLength = image.DataLength;
                //    imgData.bytes = image.bytes;
                //}
                //else
                //{
                //    Log.Error("图像采集数据为空:" + image.DataLength);
                //}
                image.CameraIndex = 0;
                DataCenter.OriginImageQueue.Enqueue(image);//加入转换队列
                                                           //  Log.Info("图像加入时间：");


            }
        }

        int imageIndexShowSub = 0;//因为相机帧率过高，实时显示会导致丢帧以及内存保护问题
        void ImageReceiveSub(ImageStruct image, bool isContinue)
        {
            if (isContinue)//连续采图
            {
                imageIndexShowSub++;

                if (imageIndexShowSub < 10)
                {
                    return;
                }
                imageIndexShowSub = 0;

                HObject himage = new HObject();

                if (himage.IsInitialized())
                {
                    himage.Dispose();
                }
                HOperatorSet.GenEmptyObj(out himage);
                string errMsg = string.Empty;
                himage.Dispose();
                bool bret = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(1, image, out himage, out errMsg);
                if (!bret)
                {
                    himage.Dispose();
                    Log.Error(errMsg);
                    image.bytes = null;
                    return;
                }

                if (dispImageSub != null)
                {
                    dispImageSub(himage);//界面显示，就委托出去
                }
                himage.Dispose();

                image.bytes = null;
            }
            else//硬触发采图，应该保存在队列中 量测相机不走硬触发
            {
                ImageStruct imgData = new ImageStruct();
                if (image.bytes != null && image.DataLength > 0)
                {
                    imgData.Width = image.Width;
                    imgData.Height = image.Height;
                    imgData.pixelformat = image.pixelformat;
                    imgData.DataLength = image.DataLength;
                    imgData.bytes = image.bytes;
                }
                else
                {
                    Log.Error("图像采集数据为空:" + image.DataLength);
                }
                imgData.CameraIndex = 1;
                DataCenter.OriginImageBackQueue.Enqueue(imgData);//加入转换队列
            }
        }


        #endregion

        #region 流程相关
        #region 流程标志
        /// <summary>
        /// 获取扫描流程完成标志状态
        /// </summary>
        /// <param name="mes"></param>
        public bool GetInspectScanStatue()
        {
            return isScanFinish;
        }
        /// <summary>
        /// 获取OCR流程完成标志状态
        /// </summary>
        /// <param name="mes"></param>
        public bool GetOCRStatue()
        {
            return isOCRFinish;
        }
        #endregion
        /// <summary>
        /// 流程异常触发暂停
        /// </summary>
        /// <param name="mes"></param>
        public void ProcessError(string mes, MainFlow.WaferInfo waferID)
        {
            mainForm.TrigStop(mes, waferID);
        }
        /// <summary>
        /// 流程触发暂停
        /// </summary>
        /// <param name="mes"></param>
        public void ProcessPause(string mes, WaferInfo waferID, bool isError = false)
        {
            mainForm.TrigPause(mes, waferID, isError);
        }


        /// <summary>
        /// 是否待料
        /// </summary>
        public void ChangeWaitMode(bool changeWaitMode)
        {
            if (changeWaitMode)
            {
                HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.待料, null, "");
                mainForm.ShowMes("机台已待料,请尽快添加料盒", "自动流程");
            }
            else
            {
                HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.自动运行, null, "");
            }
        }
        /// <summary>
        /// 是否允许自动流程开始运行
        /// </summary>
        /// <returns></returns>
        public bool IsAllowRobotRun()
        {
            Task<bool> isok = IsReadyToRunRobot();
            while (!isok.IsCompleted)
            {
                Thread.Sleep(1000);
            }
            if (!isok.IsFaulted)
            {
                bool a = isok.Result;
                return a;
            }
            else
            {
                //停止流程
                ProcessError("流程无法启动", null);
                return false;
            }

        }

        /// <summary>
        /// 获取寻边器当前是否存在料片，如果存在，则返回false，否则返回true
        /// </summary>
        /// <returns></returns>
        public bool GetAlignerWafer(MainFlow.WaferInfo curWafer)
        {
            try
            {
                bool bret = HW.Instance.Aligner.GetWaferState();
                return bret;
            }
            catch (Exception ex)
            {
                Log.Error("MC:Aligner::获取寻边器料片状态异常");
                Log.Exception(ex);
                MessageBox.Show("Aligner::获取寻边器料片状态异常");
                return false;
            }


        }
        public int GetWaferPlatState()
        {
            if (HW.Instance.stationParam.FindLineMode)
            {
                if (HW.Instance.Aligner.GetWaferState())
                {
                    return (int)PlatFormState.有片;
                }
                else
                {
                    return (int)PlatFormState.无片;
                }
            }

            if (HW.Instance.stationParam.ScanCodeInPlat)
            {
                bool have = false;
                if (HW.Instance.mCard.WaferPlatState(out have))
                {
                    if (have)
                    {
                        return (int)PlatFormState.有片;
                    }
                    else
                    {
                        return (int)PlatFormState.无片;
                    }
                }
                else
                {
                    return (int)PlatFormState.判断异常;
                }
            }
            return (int)PlatFormState.无片;
        }


        /// <summary>
        /// 判断自动流程各个部分的状况
        /// </summary>
        /// <returns></returns>
        private async Task<bool> IsReadyToRunRobot()
        {
            try
            {

                if (!IsPlatEmptyWafer())//判断载台上是否有料
                {
                    Log.Error("流程运行准备:载台上有料");
                    return false;
                }

                if (!IsPlatAllowToTakePut())//判断载台是否在上料位置
                {
                    Log.Error("流程运行准备:载台未到位");
                    return false;
                }

                if (GetWaferPlatState() != (int)PlatFormState.无片)//判断寻边器是否有料
                {
                    Log.Error("流程运行准备:寻边器上有料");
                    return false;
                }

                bool NoWafer = await IsRobotNoWafer();
                if (!NoWafer)
                {
                    Log.Error("流程运行准备:手臂判断有料或通讯异常");
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("流程运行准备判定出现异常" + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// 判断手臂上是否空料，空料true，有料false
        /// </summary>
        /// <returns></returns>
        public async Task<bool> IsRobotNoWafer()
        {
            List<string> strs;
            strs = await cmd.SendCmdAsynch("#NIDI 10", true);//上手臂有无料输入口为10,澳洋为9
            if (cmd.IsFinish() && cmd.IsOK())
            {
                //有料放回料框
                if (strs[0] == "1")//有料
                {
                    return false;
                }
            }
            else
            {
                MessageBox.Show("判断手臂有无料时异常,请检查机器手是否已经报警,清除报警后重试");
                return false;
            }
            strs = await cmd.SendCmdAsynch("#NIDI 9", true);//下手臂有无料输入口为9，澳洋为8
            if (cmd.IsFinish() && cmd.IsOK())
            {
                //有料放回料框
                if (strs[0] == "1")//有料
                {
                    return false;
                }
            }
            else
            {
                MessageBox.Show("判断手臂有无料时异常,请检查机器手是否已经报警,清除报警后重试");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 整机运行流程初始化
        /// </summary>
        public async Task<bool> InitProcess()
        {

            List<string> strs;
            ////停止机器手
            //List<string> strs = await cmd.SendCmdAsynch("#ASS", true);
            strs = await cmd.SendCmdAsynch(string.Format("#CLR"));//清除报警
            while (!isScanFinish)
            {
                MessageBox.Show("载台还在运动中,不能复位");
                return false;
            }

            if (!IsPlatAllowToTakePut())
            {
                MessageBox.Show("流程复位:载台有料或未到位,复位失败", "提示");
                return false;
            }



            List<WaferInfo> waferInfos;
            if (station.GetProcessWafers(out waferInfos))
            {
                foreach (WaferInfo item in waferInfos)
                {

                    #region 取料
                    if (item.RobotType == 2)
                    {
                        strs = await cmd.SendCmdAsynch("#NIDI 10", true);//上手臂有无料输入口为10,澳洋为9
                    }
                    else
                    {
                        strs = await cmd.SendCmdAsynch("#NIDI 9", true);//下手臂有无料输入口为9，澳洋为8
                    }
                    if (cmd.IsFinish() && cmd.IsOK())
                    {
                        if (strs[0] != "1")//手臂没料
                        {
                            //料片不在手臂上
                            if (HW.Instance.stationParam.FindLineMode)
                            {
                                //判断寻边器有无料  无寻边器
                                if (GetAlignerWafer(item) && item.statue < WaferStatueEnum.ReadyProcess)
                                {
                                    strs = await cmd.SendCmdAsynch(string.Format("#GET {0},{1},{2}", 8, 1, item.RobotType), true);//取寻边器上的料
                                    goto PutWafer;
                                }
                            }

                            if (HW.Instance.stationParam.ScanMode)
                            {
                                if (HW.Instance.stationParam.ScanCodeInPlat)
                                {
                                    if ((int)PlatFormState.有片 == GetWaferPlatState() && item.statue < WaferStatueEnum.ReadyProcess)// && item.GetErrorStation() == WaferErrorStation.ScanCodeStation)
                                    {
                                        strs = await cmd.SendCmdAsynch(string.Format("#GET {0},{1},{2}", 8, 1, item.RobotType), true);//取预准平台上的料
                                        goto PutWafer;
                                    }
                                }
                            }

                            //判断载台是否有料
                            string mes = "";
                            bool haveWafer;
                            if (HW.Instance.mCard.SetCylinder(true, 1000, -1, ref mes, out haveWafer))
                            {
                                if (haveWafer)
                                {
                                    if (HW.Instance.mCard.SetCylinder(false, 1000, -1, ref mes, out haveWafer))
                                    {
                                        strs = await cmd.SendCmdAsynch(string.Format("#GET {0},{1},{2}", 9, 1, item.RobotType), true);//取载台上料
                                        goto PutWafer;
                                    }
                                }
                                else
                                {
                                    HW.Instance.mCard.SetCylinder(false, 1000, -1, ref mes, out haveWafer);
                                    MessageBox.Show("流程复位:未见料片" + item.StationNo + "料盒" + item.LayerNo + "层" + item.WaferID + "料片，请检测料片是否已经掉落，手动放回料框", "提示");
                                    Log.Info("流程复位:未见料片" + item.StationNo + "料盒" + item.LayerNo + "层" + item.WaferID + "料片");
                                }
                            }
                            else
                            {
                                Log.Error("流程复位:打开气缸异常-" + mes);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("流程复位:判断手臂上有无料异常,请从示教器检测机器手是否报警，清除报警后重试", "提示");
                        Log.Info("流程复位:判断手臂上有无料异常,请从示教器检测机器手是否报警");
                        return false;
                    }
                #endregion

                #region 放料
                PutWafer:
                    //再次判断夹爪上有无料
                    if (item.RobotType == 2)
                    {
                        strs = await cmd.SendCmdAsynch("#NIDI 10", true);//上手臂有无料输入口为10,澳洋为9
                    }
                    else
                    {
                        strs = await cmd.SendCmdAsynch("#NIDI 9", true);//下手臂有无料输入口为9，澳洋为8
                    }
                    //有料放回料框
                    if (strs[0] == "1")
                    {
                        List<string> rst;

                        rst = await cmd.SendCmdAsynch(string.Format("#MAP {0}", item.StationNo));
                        if (cmd.IsFinish() && cmd.IsOK())
                        {
                            rst = await cmd.SendCmdAsynch(string.Format("#MCD {0}", item.StationNo), true, true);
                            if (cmd.IsFinish() && cmd.IsOK())
                            {
                                if (rst != null)
                                {
                                    char[] chRst = rst[0].ToCharArray();
                                    if (chRst[item.LayerNo - 1] != '0')
                                    {
                                        MessageBox.Show(item.StationNo + "盒" + item.LayerNo + "层扫描为有料,不能放片");
                                        return false;
                                    }
                                    strs = await cmd.SendCmdAsynch(string.Format("#PUT {0},{1},{2}", item.StationNo, item.LayerNo, item.RobotType), true);//放料回料框
                                }
                                else
                                {
                                    MessageBox.Show("获取扫描结果为空");
                                    return false;
                                }
                            }
                            else
                            {
                                MessageBox.Show("获取扫描结果异常");
                                return false;
                            }
                        }
                        else
                        {
                            MessageBox.Show("扫描异常");
                            return false;
                        }
                    }
                    else
                    {
                        MessageBox.Show("手臂" + item.RobotType + "无料片");
                    }
                    #endregion

                }

                foreach (WaferInfo item in waferInfos)
                {
                    if (item.statue < WaferStatueEnum.Transfering)
                    {
                        item.statue = WaferStatueEnum.OK;
                    }
                    else if (item.statue > WaferStatueEnum.FinishProcess)
                    {
                        item.statue = WaferStatueEnum.UnProcess;
                    }
                }

                if (DialogResult.Yes == MessageBox.Show("是否清空流程窗体数据？？", "tips", MessageBoxButtons.YesNo))
                {
                    station.InitProcess();
                }

            }
            else
            {
                MessageBox.Show("寻找料片位置异常,请检查料片是否掉落");
            }

            if (HW.Instance.systemParam.ExitSecsGem)
            {
                JngSecs.Setwarning(20001, false);//true发生异常，false恢复正常
                JngSecs.Setwarning(20002, false);
                JngSecs.Setwarning(20003, false);
                JngSecs.Setwarning(20004, false);
                JngSecs.Setwarning(20005, false);
            }


            return true;

        }
        public async void ClearRobotError()
        {
            List<string> strs;
            strs = await cmd.SendCmdAsynch(string.Format("#CLR"));//清除报警
        }

        public bool IsRobotCommondFinish()
        {
            return cmd.IsFinish();

        }
        /// <summary>
        /// 判断扫描的料片数目跟文件数目是否对应.return 1,判断OK，2将该料盒剔除，3
        /// </summary>
        /// <returns></returns>
        public bool IsScanWaferNumCorrect(out bool removeCasset)
        {
            removeCasset = false;
            if (!HW.Instance.stationParam.SingleManager)
            {
                station.CorrectWaferLayNoData();
            }

            if (HW.Instance.stationParam.JudgeScanNum)
            {
                string mes;
                if (!station.JudgeScanNumCorrect(out mes))
                {
                    ProcessPause(mes, null, true);
                    if (DialogResult.Yes == MessageBox.Show("是否将该料盒从流程中剔除？？", "自动流程", MessageBoxButtons.YesNo))
                    {
                        station.RemoveInspectCasset();
                        removeCasset = true;
                        Thread.Sleep(500);
                        JngSecs.Setwarning(20001, false);//true发生异常，false恢复正常
                        return true;
                    }
                    else
                    {
                        removeCasset = false;
                        Thread.Sleep(500);
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return true;
            }

        }

        public void SetAddCassetToOutLine(List<string> cassetName, int cassetNo, string workStation)
        {
            Task.Run(new Action(() =>
            {
                List<TcpNetClientMessage> clients = HW.Instance.TcpServerOutLineResult.clients;
                foreach (TcpNetClientMessage item in clients)
                {
                    var Connectclients = HW.Instance.TcpServerOutLineResult.itcpServer.ClientSocketList;
                    var clientFind = Connectclients.Find(s => s.Ip == item.ClientIP);

                    if (clientFind != null)
                    {
                        string cassetIDs = "";

                        for (int i = 0; i < cassetName.Count; i++)
                        {
                            cassetIDs += cassetName[i];
                            if (i != cassetName.Count - 1)
                            {
                                cassetIDs += "@";
                            }
                        }
                        HW.Instance.TcpServerOutLineResult.itcpServer.SendData(clientFind, "NewCasset&" + cassetNo.ToString() + "#" + cassetIDs + "#" + workStation + "$", Encoding.Default);
                        Thread.Sleep(2000);
                    }
                    else
                    {
                        mainForm.TrigStop("异常报警:未发现离线统计数据程序，请查看程序是否运行,流程复位重新启动", null);
                    }
                }
            }));
        }


        public void calcuDegreeRate(out double DegreeRate)
        {
            DegreeRate = 0;
            if (!motionRun.calcuDegreeRate(out DegreeRate))
            {
                DegreeRate = -404;
            }


        }
        /// <summary>
        /// 判断载台位置是否允许放料
        /// </summary>
        /// <returns></returns>
        public bool IsPlatAllowToTakePut(bool moveTo = false)
        {
            string mes;
            bool bret = HW.Instance.mCard.CheckTakePutPos(out mes);
            if (bret != true)
            {
                if (moveTo)
                {
                    MovePlatToTake();
                    bret = HW.Instance.mCard.CheckTakePutPos(out mes);
                    if (bret != true)
                    {
                        HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.待料, null, "");
                        mainForm.TrigPause("载台不到位:" + mes, null);
                        return false;
                    }
                }
                else
                {
                    HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.待料, null, "");
                    mainForm.TrigPause("载台不到位:" + mes, null);

                    return false;
                }

            }
            HW.Instance.mCard.SetCylinder(false, 3000);
            if (!isScanFinish)
            {
                mainForm.TrigPause("载台处于运动状态中", null);
                return false;
            }

            return bret;
        }


        public void MovePlatToTake()
        {
            string mes;

            if (!HW.Instance.mCard.MoveToTakePutPosition(80, 80, 5, out mes))
            {
                Log.Error(mes);
            }
            HW.Instance.mCard.UpdatePos();
        }

        public void MovePlatToShot()
        {
            HW.Instance.mCard.MoveToCentrePosition(80, 80, 5, RecipeData.Instance.recipeBasic.RotateTypeValue);
            HW.Instance.mCard.UpdatePos();
            HW.Instance.mCard.WaitMutlAxisStop(new int[] { 0, 1, 3 }, 15000);
        }

        /// <summary>
        /// 判断载台是否没料，没料true，有料false
        /// </summary>
        /// <returns></returns>
        public bool IsPlatEmptyWafer()
        {
            string mes = "";
            bool haveWafer;
            if (HW.Instance.mCard.SetCylinder(true, HW.Instance.stationParam.PlatJudgeTime, -1, ref mes, out haveWafer))
            {
                if (haveWafer)
                {
                    HW.Instance.mCard.SetCylinder(false, HW.Instance.stationParam.PlatJudgeTime, -1, ref mes, out haveWafer);
                    Log.Info("载台真空判断有料");
                    return false;

                }
                else
                {
                    HW.Instance.mCard.SetCylinder(false, HW.Instance.stationParam.PlatJudgeTime, -1, ref mes, out haveWafer);
                    return true;
                }

            }
            else
            {
                Log.Error("载台真空判断出现异常" + mes);
                HW.Instance.mCard.SetCylinder(false, HW.Instance.stationParam.PlatJudgeTime, -1, ref mes, out haveWafer);
                return false;
            }
        }
        /// <summary>
        /// 判断载台是否有料，没料false，有料true
        /// </summary>
        /// <returns></returns>
        public bool IsPlatHaveWafer()
        {
            string mes = "";
            bool haveWafer;

            if (HW.Instance.mCard.SetCylinder(true, HW.Instance.stationParam.PlatJudgeTime, -1, ref mes, out haveWafer))
            {
                if (haveWafer)
                {
                    HW.Instance.mCard.SetCylinder(false, HW.Instance.stationParam.PlatJudgeTime, -1, ref mes, out haveWafer);
                    return true;

                }
                else
                {
                    HW.Instance.mCard.SetCylinder(false, HW.Instance.stationParam.PlatJudgeTime, -1, ref mes, out haveWafer);
                    Log.Info("载台真空判断无料");
                    return false;
                }

            }
            else
            {
                Log.Error("载台真空判断出现异常" + mes);
                HW.Instance.mCard.SetCylinder(false, HW.Instance.stationParam.PlatJudgeTime, -1, ref mes, out haveWafer);
                return false;
            }

        }


        /// <summary>
        /// 无配方寻边，按当前配方进行寻边
        /// </summary>
        /// <returns></returns>
        public bool AlignWork()
        {
            string mes = "";
            RecipeData recipeTemp = RecipeData.LoadItemRecipeData(HW.Instance.RecipeParam.RecipeParamPath + "\\", RecipeData.Instance.RecipeName);
            if (!HW.Instance.AlignerManager.SetParam(recipeTemp.Aligner, out mes))
            {
                Log.Error(mes);
                return false;
            }
            //执行寻边
            if (!HW.Instance.Aligner.Run(null, recipeTemp.Aligner))
            {
                Log.Error(mes);
                return false;
            }
            else
            {
                return true;
            }
        }

        public bool AlignPrepareWork(WaferInfo curWafer)
        {
            string mes = "";
            RecipeData recipeTemp = RecipeData.LoadItemRecipeData(HW.Instance.RecipeParam.RecipeParamPath + "\\", curWafer.Recipe);
            //执行寻边
            if (recipeTemp == null)
            {
                mainForm.TrigPause("执行寻边失败:无法加载寻边器配方参数:" + curWafer.Recipe, curWafer);
                return false;
            }
            if (curWafer.ReturnProcessAlignWorking)
            {
                recipeTemp.Aligner.m_ROffset = curWafer.AlignAngle;
            }

            if (!HW.Instance.AlignerManager.SetParam(recipeTemp.Aligner, out mes))
            {
                Log.Error(mes);
                mainForm.TrigPause(mes, curWafer);
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// 无配方寻边，按当前配方进行寻边
        /// </summary>
        /// <returns></returns>
        public bool ScanerWork(WaferInfo curWafer, bool isOffline)
        {
            try
            {
                bool ret = false;
                if (HW.Instance.stationParam.ScanCodeInPlat)
                {
                    string scanMes = "";
                    string mes = "";
                    curWafer.IsScanCodeError = false;
                    if (HW.Instance.PrescanHelper.ScanCodeWorking(out scanMes, out mes))
                    {
                        Log.Info("扫码信息::" + scanMes);
                        curWafer.WaferID = scanMes;

                        if (!GetSingleScanMes(curWafer.WaferID, "hans", false, curWafer.StationNo, curWafer, out mes))
                        {
                            curWafer.IsScanCodeError = true;
                            curWafer.Result = "NG";
                            curWafer.JudgeMes = "获取品名失败:" + mes;
                            return false;
                        }
                        else
                        {
                            PrescanPlat.PrescanParam prescanParam = PrescanPlat.PrescanParam.LoadParam(HW.Instance.RecipeParam.RecipeParamPath + "\\" + curWafer.Recipe + "\\Solutions\\");
                            if (prescanParam.globalAngleWafer != null && prescanParam.globalAngleWafer.param.EnableFindAngle)
                            {
                                Log.Info("开始进行预准台晶圆转正：" + curWafer.WaferID);
                                string path = HW.Instance.systemParam.ResultPath + "\\" + curWafer.CasseterID + "$" + curWafer.WorkStation + "\\" + curWafer.WaferID + "\\";
                                if (HW.Instance.PrescanHelper.RotateWafer(prescanParam.globalAngleWafer, prescanParam.globalAngleWafer.param.lightConfig, curWafer.WaferID, out mes, path))
                                {
                                    Log.Info("预准台晶圆转正完成：" + curWafer.WaferID);
                                }
                                else
                                {
                                    if (HW.Instance.PrescanHelper.globalPrescanHelperParam.AddMainPlatRotate)
                                    {
                                        Log.Debug("预准台转正失败，到主载台补充定位：" + curWafer.WaferID);
                                        curWafer.IsFindWaferAngleSuccessful = false;
                                    }
                                    else
                                    {
                                        curWafer.IsScanCodeError = true;
                                        curWafer.Result = "NG";
                                        curWafer.JudgeMes = "晶元转正失败" + mes;
                                        prescanParam?.Dispose();
                                        return false;
                                    }
                                }


                            }
                            else
                            {
                                Log.Debug("未获取到晶元转正相关参数或者配方未开启晶圆预转正：" + curWafer.Recipe);
                                prescanParam?.Dispose();
                                return false;
                            }
                            prescanParam?.Dispose();
                        }
                    }
                    else
                    {
                        curWafer.IsScanCodeError = true;
                        curWafer.Result = "NG";
                        curWafer.JudgeMes = "扫码枪扫码异常:" + mes;
                        return false;
                    }
                }
                else
                {
                    try
                    {
                        string scanMes = "";
                        string mes = "";
                        if (HW.Instance.scannerManager.ScanerWorking(out scanMes, out mes))
                        {
                            Log.Info("扫码信息::" + scanMes);
                            curWafer.WaferID = scanMes;

                            if (!GetSingleScanMes(curWafer.WaferID, "hans", false, curWafer.StationNo, curWafer, out mes))
                            {
                                curWafer.IsScanCodeError = true;
                                curWafer.Result = "NG";
                                curWafer.JudgeMes = "获取品名失败:" + mes;
                                return false;
                            }

                        }
                        else
                        {
                            curWafer.IsScanCodeError = true;
                            curWafer.Result = "NG";
                            curWafer.JudgeMes = "扫码枪扫码异常";
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("扫码枪工作异常" + ex.Message);
                    }
                }
                return true;


            }
            catch (Exception ex)
            {
                Log.Error("扫码枪工作异常" + ex.Message);
                return false;
            }
        }

        public void AutoRunPause()
        {

            Globe.IsAutoProcessPause = true;

            Task.Run(new Action(() =>
            {
                do
                {
                    Thread.Sleep(3000);
                    Log.Info("自动流程暂停中，请减少界面操作!!!!!");

                } while (Globe.IsAutoProcessPause);
                Log.Info("自动流程暂停完成");
            }));

        }
        public bool AutoRunPauseFlag()
        {
            return IsAutoProcessPause;
        }
        public void AutoRunPauseFinish()
        {
            Globe.IsAutoProcessPause = false;
        }
        #region 自动流程方法
        //启用检测
        public void OffLineTest(bool isOffline, MainFlow.WaferInfo curWafer, int inspectMode = 2)
        {
            if (HW.Instance.machineHelper)
            {
                inspectMode = (int)HW.Instance.stationParam.mInspectMode;//sunDH
            }

            Globe.isScanFinish = false;
            Stopwatch watch = new Stopwatch();
            Task.Run(() =>
            {
                Thread.CurrentThread.Priority = ThreadPriority.Highest;
                if (HW.Instance.MainCameraWorkOperators.IsFontCameraContinueShotFont())
                {
                    Log.Error("正面相机连续取图中,正在关闭");
                    HW.Instance.MainCameraWorkOperators.CameraContinueShotControl(false);
                }
                for (int i = 0; i < testNum; i++)
                {
                    if (HW.Instance.readerManager.readFiles.GetFileParam().IsToReadByMes == true)
                    {
                        if (HW.Instance.readerManager.readFiles is IntranetReader.IUseTcpConnect)
                        {
                            if (curWafer != null)
                            {
                                bool bSend = false;
                                foreach (IntranetReader.FileType.CPortParam item in m_PortParams)
                                {
                                    if (bSend == true) break;
                                    foreach (IntranetReader.FileType.CProductID product in item.Products)
                                    {
                                        IntranetReader.FileType.CWaferID wafer = product.waferids.Find(s => s.Laserid == curWafer.FileLaserID);
                                        if (wafer != null)
                                        {
                                            string mes = "";
                                            string[] param = new string[] { "1" };
                                            if (item.IsStart == false)
                                            {
                                                item.IsStart = true;
                                                while (!(HW.Instance.readerManager.SetProcesssCmd(IntranetReader.MesTcpOperaCommand.开始运行, ref mes, HW.Instance.basicParam.MachineName, product.Name,
                                           item.OPId, item.PortId, wafer.waferid, item.Products, wafer.RecipeName, param)) && watch.ElapsedMilliseconds < 16000)
                                                {
                                                    Log.Info("发送上机事件失败一次" + product.Name);
                                                }
                                                //发送料盒开始信号


                                                Log.Info("发送上机事件" + product.Name);
                                            }

                                            HW.Instance.readerManager.SetProcesssCmd(IntranetReader.MesTcpOperaCommand.单片开始, ref mes, HW.Instance.basicParam.MachineName, product.Name,
                                                item.OPId, item.PortId, wafer.waferid, item.Products, wafer.RecipeName, param);
                                            Log.Info("发送单片开始事件" + wafer.waferid);
                                            //发送料片开始信息
                                            bSend = true;
                                        }
                                    }
                                }
                            }
                        }

                    }

                    motionRun.InspectFlow(isOffline, curWafer, inspectMode);


                    //脚本上会进行判断，
                    //bool bret = motionRun.CheckTaskPos();
                    //if (bret != true)
                    //{
                    //    ProcessPause("检测完成::载台不到上料位位", curWafer.WaferID,)
                    //    mainForm.TrigPause("检测完成::载台不到上料位位", curWafer.WaferID);
                    //}
                    Thread.Sleep(delayTime);
                }
                Globe.isScanFinish = true;
            });
        }
        //启用寻边
        public void OffLineAlign(bool isOffline, MainFlow.WaferInfo curWafer, int inspectMode = 1)
        {
            Globe.isAlignFinish = false;
            Task.Run(() =>
            {
                RecipeData recipeTemp = RecipeData.LoadItemRecipeData(HW.Instance.RecipeParam.RecipeParamPath + "\\", curWafer.Recipe);
                //执行寻边
                if (recipeTemp == null)
                {
                    mainForm.TrigPause("执行寻边失败:无法加载寻边器配方参数:" + curWafer.Recipe, curWafer);
                }
                else
                {
                    if (!HW.Instance.Aligner.Run(curWafer.Recipe, recipeTemp.Aligner))
                    {
                        mainForm.TrigPause("执行寻边失败", curWafer);
                    }
                }
                Thread.Sleep(20);
                Globe.isAlignFinish = true;
            });
        }
        public void OffLineOCR(bool IsOffline, MainFlow.WaferInfo curWafer)
        {
            Globe.isOcrFinish = false;
            string OCRID = "";
            Task.Run(() =>
            {
                try
                {
                    RecipeData recipeTemp = RecipeData.LoadItemRecipeData(HW.Instance.RecipeParam.RecipeParamPath + "\\", curWafer.Recipe);
                    if (recipeTemp != null)
                    {
                        HObject Image = null;
                        bool nret = HW.Instance.ocrManage.Run(out OCRID, out Image, curWafer, recipeTemp.OcrManagerParam, recipeTemp.lightConfig_2.lightGroupParams);
                        if (nret)
                        {
                            //数据存图
                            string savePath = HW.Instance.systemParam.ResultPath + "\\" + curWafer.CasseterID + "$" + curWafer.WorkStation + "\\" + curWafer.WaferID;
                            if (!Directory.Exists(savePath))
                            {
                                Directory.CreateDirectory(savePath);
                            }
                            savePath += "\\" + "OCRImage.jpg";
                            if (recipeTemp.OcrManagerParam.isEnable == false)
                            {
                                try
                                {

                                    if (Image != null)
                                    {
                                        HOperatorSet.WriteImage(Image, "jpg", 0, savePath);
                                    }
                                    else
                                    {
                                        HObject hoImg, hoImgRst;
                                        HOperatorSet.GenImageConst(out hoImg, "byte", 512, 512);
                                        HOperatorSet.GenImageProto(hoImg, out hoImgRst, 255);
                                        if (hoImgRst != null)
                                        {
                                            HOperatorSet.WriteImage(hoImgRst, "jpg", 0, savePath);
                                            hoImgRst.Dispose();
                                        }
                                        if (hoImg != null)
                                            hoImg.Dispose();
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Log.Error("OCR:数据存图异常" + ex.ToString());
                                }
                            }
                            else
                            {
                                try
                                {
                                    if (Image != null)
                                    {
                                        HObject rotateImage = null;
                                        if (recipeTemp.OcrManagerParam.IsEnableOCRUp == true)
                                        {
                                            if (recipeTemp.OcrManagerParam.UpOCRMethParam.ImageRotateAngle != 0)
                                            {
                                                HOperatorSet.RotateImage(Image, out rotateImage, recipeTemp.OcrManagerParam.UpOCRMethParam.ImageRotateAngle, "bilinear");
                                            }
                                            else
                                            {
                                                rotateImage = Image.Clone();
                                            }
                                        }
                                        else if (recipeTemp.OcrManagerParam.IsEnableOCRDown == true)
                                        {
                                            if (recipeTemp.OcrManagerParam.DownOCRMethParam.ImageRotateAngle != 0)
                                            {
                                                HOperatorSet.RotateImage(Image, out rotateImage, recipeTemp.OcrManagerParam.DownOCRMethParam.ImageRotateAngle, "bilinear");
                                            }
                                            else
                                            {
                                                rotateImage = Image.Clone();
                                            }
                                        }
                                        else
                                        {
                                            rotateImage = Image.Clone();
                                        }
                                        HOperatorSet.WriteImage(rotateImage, "jpg", 0, savePath);
                                        if (rotateImage != null)
                                            rotateImage.Dispose();
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Log.Error("OCR:数据存图异常" + ex.ToString());
                                }
                            }

                            //判断本地存图存图
                            if (recipeTemp.OcrManagerParam.IsSaveImageUp == true || recipeTemp.OcrManagerParam.IsSaveImageDown == true)
                            {
                                string strReadID = "";//判断是否找到ID，？？
                                string strTmpFileName = "OK";
                                string Date = DateTime.Now.ToString("yyMMdd");
                                if (strReadID == null || strReadID == "")
                                {
                                    strTmpFileName = "NG";
                                }
                                else
                                {
                                    strTmpFileName = "OK";
                                }
                                int UpOrDown = recipeTemp.OcrManagerParam.IsSaveImageUp == true ? 0 : 1;
                                string strSavePath = "";
                                if (UpOrDown == 0)
                                {
                                    strSavePath = recipeTemp.OcrManagerParam.StrSaveImageFileUp + "\\" + strTmpFileName + "\\" + Date;
                                }
                                else
                                {
                                    strSavePath = recipeTemp.OcrManagerParam.StrSaveImageFileDown + "\\" + strTmpFileName + "\\" + Date;
                                }
                                if (Image != null)
                                    if (Image.IsInitialized() == true)
                                    {
                                        string strSaveFilePath = "";
                                        string dataTime = DateTime.Now.ToString("MM-dd-hh-mm-ss");
                                        string LayerNo = "-1";
                                        string Recipe = "NULL";
                                        string StationNo = "-1";
                                        if (curWafer != null)
                                        {
                                            LayerNo = curWafer.LayerNo.ToString();//层号
                                            Recipe = curWafer.Recipe;//配方名
                                            StationNo = curWafer.StationNo.ToString();//站号
                                        }
                                        string strID = "";
                                        if (curWafer.WaferID.Length > recipeTemp.OcrManagerParam.ShorterCodeLength)
                                        {
                                            strID = curWafer.WaferID;
                                        }
                                        else
                                        {
                                            strID = curWafer.WaferID + "NULL";
                                        }
                                        if (UpOrDown == 0)
                                        {
                                            strSavePath = strSavePath + "\\" + Recipe + "\\" + StationNo;
                                            if (!Directory.Exists(strSavePath))
                                            {
                                                Directory.CreateDirectory(strSavePath);
                                            }
                                            if (curWafer.WaferID != "")
                                            {
                                                strSaveFilePath = strSavePath + "\\" + Recipe + "_" + StationNo + "_" + LayerNo + "_" + strID + "_" + dataTime + ".bmp";
                                            }
                                            else
                                            {
                                                strSaveFilePath = strSavePath + "\\" + Recipe + "_" + StationNo + "_" + LayerNo + "_" + dataTime + ".bmp";
                                            }
                                        }
                                        else
                                        {
                                            strSavePath = strSavePath + "\\" + Recipe + "\\" + StationNo;
                                            if (!Directory.Exists(strSavePath))
                                            {
                                                Directory.CreateDirectory(strSavePath);
                                            }
                                            if (curWafer.WaferID != "")
                                            {
                                                strSaveFilePath = strSavePath + "\\" + Recipe + "_" + StationNo + "_" + LayerNo + "_" + strID + "_" + dataTime + ".bmp";
                                            }
                                            else
                                            {
                                                strSaveFilePath = strSavePath + "\\" + Recipe + "_" + StationNo + "_" + LayerNo + "_" + ".bmp";
                                            }
                                        }
                                        HOperatorSet.WriteImage(Image, "bmp", 0, strSaveFilePath);
                                    }
                            }
                        }
                        if (Image != null)
                            if (Image.IsInitialized() == true)
                                Image.Dispose();
                    }
                    else
                    {
                        Log.Error("OCR::运行异常");
                    }
                    Thread.Sleep(20);
                }
                catch (Exception ex)
                {
                    Log.Error("OCR::运行异常");
                    Log.Exception(ex);
                }
                if (OCRID == curWafer.WaferID || OCRID.Contains("SameID"))
                {
                    Globe.isOcrFinish = true;
                }
                else
                {
                    //JngSecs.Setwarning(20002, true);//true发生异常，false恢复正常
                    cmd.TrigPause("OCR匹配失败", curWafer, true, 20002);
                    Thread.Sleep(1000);
                }
                curWafer.WaferID = curWafer.CasseterID + "-" + curWafer.WaferID;//对比结束，满足客户文件路径要求
                Globe.isOcrFinish = true;
            });
        }
        //public void OffLineAllowAlign(MainFlow.WaferInfo curWafer)
        //{
        //    Globe.isAllowAlign = false;
        //    Task.Run(() =>
        //    {
        //        //bool bret = GetAlignerWafer();
        //        int nRet = AutoRunningReciepChangeTool.Instance.AlignerGetWaferState(curWafer);
        //        bool bret = nRet == 0 ? true : false;

        //        Globe.isAllowAlign = true;
        //    });
        //}
        /// <summary>
        /// 扫码
        /// </summary>
        /// <param name="curWafer"></param>
        public void OffLineScanerWork(WaferInfo curWafer)
        {
            Globe.isScanerCodeFinish = false;
            Task.Run(() =>
            {
                if (HW.Instance.stationParam.ScanCodeInPlat)
                {
                    string scanMes = "";
                    string mes = "";
                    curWafer.IsScanCodeError = false;
                    if (HW.Instance.PrescanHelper.ScanCodeWorking(out scanMes, out mes))
                    {
                        Log.Info("扫码信息::" + scanMes);
                        curWafer.WaferID = scanMes;

                        if (!GetSingleScanMes(curWafer.WaferID, "hans", false, curWafer.StationNo, curWafer, out mes))
                        {
                            curWafer.IsScanCodeError = true;
                            curWafer.Result = "NG";
                            curWafer.JudgeMes = "获取品名失败:" + mes;
                        }
                        else
                        {
                            PrescanPlat.PrescanParam prescanParam = PrescanPlat.PrescanParam.LoadParam(HW.Instance.RecipeParam.RecipeParamPath + "\\" + curWafer.Recipe + "\\Solutions\\");
                            if (prescanParam.globalAngleWafer != null && prescanParam.globalAngleWafer.param.EnableFindAngle)
                            {
                                Log.Info("开始进行预准台晶圆转正：" + curWafer.WaferID);
                                string path = HW.Instance.systemParam.ResultPath + "\\" + curWafer.CasseterID + "$" + curWafer.WorkStation + "\\" + curWafer.WaferID + "\\";
                                if (HW.Instance.PrescanHelper.RotateWafer(prescanParam.globalAngleWafer, prescanParam.globalAngleWafer.param.lightConfig, curWafer.WaferID, out mes, path))
                                {
                                    Log.Info("预准台晶圆转正完成：" + curWafer.WaferID);
                                }
                                else
                                {
                                    if (HW.Instance.PrescanHelper.globalPrescanHelperParam.AddMainPlatRotate)
                                    {
                                        Log.Debug("预准台转正失败，到主载台补充定位：" + curWafer.WaferID);
                                        curWafer.IsFindWaferAngleSuccessful = false;
                                    }
                                    else
                                    {
                                        curWafer.IsScanCodeError = true;
                                        curWafer.Result = "NG";
                                        curWafer.JudgeMes = "晶元转正失败" + mes;
                                    }
                                }


                            }
                            else
                            {
                                Log.Debug("未获取到晶元转正相关参数或者配方未开启晶圆预转正：" + curWafer.Recipe);
                            }
                            prescanParam?.Dispose();
                        }
                    }
                    else
                    {
                        curWafer.IsScanCodeError = true;
                        curWafer.Result = "NG";
                        curWafer.JudgeMes = "扫码枪扫码异常";
                    }
                }
                else
                {
                    try
                    {
                        string scanMes = "";
                        string mes = "";
                        if (HW.Instance.scannerManager.ScanerWorking(out scanMes, out mes))
                        {
                            Log.Info("扫码信息::" + scanMes);
                            curWafer.WaferID = scanMes;

                            if (!GetSingleScanMes(curWafer.WaferID, "hans", false, curWafer.StationNo, curWafer, out mes))
                            {
                                curWafer.IsScanCodeError = true;
                                curWafer.Result = "NG";
                                curWafer.JudgeMes = "获取品名失败:" + mes;
                            }
                        }
                        else
                        {
                            curWafer.IsScanCodeError = true;
                            curWafer.Result = "NG";
                            curWafer.JudgeMes = "扫码枪扫码异常";
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("扫码枪工作异常" + ex.Message);
                    }
                }

                Globe.isScanerCodeFinish = true;
            });
        }

        #endregion

        #endregion

        #region 机械手配方功能
        string m_CurRobotRecipe = "";
        //获取机械手配方指令
        public bool GetRobotRecipeCommand()
        {
            try
            {
                //获取机械手配方指令
                if (HW.Instance.stationParam.IsChangeRobotRecipe)
                {
                    cmd.RTIP();
                    Log.Info("Robot::获取当前配方指令");
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        public bool GetRobotRecipe(ref string robotRecipe)
        {
            try
            {
                robotRecipe = m_CurRobotRecipe;    //获取机械手配方 
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// 判断机械手是否需要切换配方
        /// </summary>
        /// <param name="recipe"></param>
        /// <param name="isChangeRecipe"></param>
        /// <param name="RoboteRecipe"></param>
        /// <returns></returns>
        public bool isChangeRobotRecipe(CassetteInfo cassetteInfo, ref bool isChangeRecipe, ref string RobotRecipe)
        {
            bool bret = false;
            if (!HW.Instance.stationParam.IsChangeRobotRecipe)
            {
                isChangeRecipe = false;
                Log.Info("Robot::禁止切换机械手配方");
                return true;
            }
            try
            {
                string robotRecipe = "";
                if (cassetteInfo != null)
                {
                    WaferInfo waferInfo = cassetteInfo.Wafers.FirstOrDefault(s => (s.Recipe != "" && s.Recipe != string.Empty && s.IsInspect == true));
                    if (waferInfo != null)
                    {
                        string recipeName = waferInfo.Recipe;
                        if (recipeName != "")
                        {
                            try
                            {
                                //获取当前配方的机械手配方名
                                RecipeData recipeData = XMLSerializer<RecipeData>.Load(HW.Instance.RecipeParam.RecipeParamPath + "\\" + recipeName + "\\Solutions\\config.xml");
                                if (recipeData == null)
                                {
                                    Log.Error("机械手配方不存在::配方为NULL");
                                    isChangeRecipe = false;
                                    return false;
                                }
                                robotRecipe = recipeData.recipeBasic.RobotRecipeName;
                                if (robotRecipe == "")
                                {
                                    Log.Error("机械手配方不存在");
                                    isChangeRecipe = false;
                                    return false;
                                }
                                if (robotRecipe != m_CurRobotRecipe)
                                {
                                    isChangeRecipe = true;
                                    RobotRecipe = robotRecipe;
                                }
                                else
                                {
                                    isChangeRecipe = false;
                                }
                                bret = true;
                            }
                            catch (Exception ex)
                            {
                                Log.Error("MC::获取机械手配方异常");
                                Log.Exception(ex);
                                //MessageBox.Show("Error::切换机械手配方异常");
                                bret = false;
                            }
                        }
                    }
                }
                else
                {
                    isChangeRecipe = false;
                    bret = false;
                }
                Log.Info("Robot::判断是否切换机械手配方::是否切换状态为" + isChangeRecipe.ToString() + "当前使用机械手配方为::" + robotRecipe + "获取配方状态为::" + bret.ToString());
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
                mainForm.TrigPause("切换机械手配方异常", null);
                return false;
            }
            return bret;
        }

        public string[] GetRecipeDataRobot(string recipeName)
        {
            string[] RobotRecipe = new string[2] { "", "-1" };
            try
            {
                //获取当前配方的机械手配方名
                RecipeData recipeData = XMLSerializer<RecipeData>.Load(HW.Instance.RecipeParam.RecipeParamPath + "\\" + recipeName + "\\Solutions" + "\\config.xml");
                if (recipeData == null)
                {
                    Log.Error("机械手配方不存在::配方为NULL");

                    return RobotRecipe;
                }
                RobotRecipe[0] = recipeData.recipeBasic.RobotRecipeName;
                if (RobotRecipe[0] == "")
                {
                    Log.Error("机械手配方不存在");
                    return RobotRecipe;
                }
                RobotRecipe[1] = recipeData.recipeBasic.WaferSize.ToString();
                if (RobotRecipe[1] == "")
                {
                    Log.Error("料片尺寸未设置");
                    return RobotRecipe;
                }
            }
            catch (Exception ex)
            {
                return RobotRecipe;
            }
            return RobotRecipe;
        }
        #endregion

        #region 稼动率信息记录
        public void StartWafer(MainFlow.WaferInfo wafer)
        {
            wafer.SetStartWorkTime();
        }

        public void EndWafer(MainFlow.WaferInfo wafer)
        {
            wafer.SetEndWorkTime();
            MachineRunState.WaferRecord waferRecord = new MachineRunState.WaferRecord(wafer.WaferID, wafer.CasseterID, wafer.Recipe, wafer.StartWorkTime, wafer.EndWorkTime);
            hw.machineStateHelper.AddWaferRecord(waferRecord);
            Log.Debug("记录Wafer信息:" + wafer.WaferID);
        }

        #endregion

        public void WaferDetailShow(TwoDIndex dIndex)
        {
            if (CombianImage.WaferChipinfoArrayFont.Count < 10)
            {
                return;
            }
            //获取晶粒信息
            ChipInfo chip = CombianImage.WaferChipinfoArrayFont.Find(s => s.m_waferrow == dIndex.row && s.m_wafercol == dIndex.col);
            if (chip == null)
            {
                Log.Debug("未找到晶粒:" + dIndex.row + "|" + dIndex.col);
                return;
            }

            List<HObject> imgs = new List<HObject>();
            List<string> imgPaths = new List<string>();

            if (chip != null && File.Exists(chip.ImagePath))
            {
                string imgdir = chip.ImagePath.Substring(0, chip.ImagePath.LastIndexOf("\\"));
                for (int i = 0; i < HW.Instance.lightConfig.GetLightCount(OPTC.LightGroupType.正检); i++)
                {
                    string imgPath = imgdir + "\\" + chip.m_RowIndex.ToString() + "_" + chip.m_ColIndex.ToString() + "_" + 0 + "_" + i.ToString() + "." + HW.Instance.systemParam.SaveImageFormat;
                    imgPaths.Add(imgPath);
                    HObject img = new HObject();
                    if (HW.Instance.systemParam.SaveImageFormat != ImageFormat.raw)
                    {
                        img.Dispose();
                        HOperatorSet.ReadImage(out img, imgPath);
                    }
                    else
                    {
                        byte[] bytes = null;
                        int nLength = 0;
                        string errMsg = string.Empty;
                        bool isImageByteOK = ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref bytes, ref nLength, imgPath, out errMsg);
                        if (!isImageByteOK)
                        {
                            Log.Error("读取图像失败::" + errMsg);
                            return;
                        }
                        int width = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgWidth;
                        int height = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(0).ImgHeight;
                        img.Dispose();
                        isImageByteOK = ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(0, bytes, width, height, out img, out errMsg);
                        if (!isImageByteOK)
                        {
                            Log.Error("图像转码异常::" + errMsg);
                            return;
                        }

                    }
                    imgs.Add(img);
                }
            }
            else
            {
                Log.Error("图像文件不存在::" + chip.ImagePath);
                return;
            }
            double row = chip.m_row_Image;
            double col = chip.m_col_Image;

            int rowdis = RecipeData.Instance.waferParam.ChipRowDis;
            int coldis = RecipeData.Instance.waferParam.ChipColDis;

            HObject reg;
            HOperatorSet.GenRectangle1(out reg, row - rowdis / 2, col - coldis / 2, row + rowdis / 2, col + coldis / 2);

            mainForm.formCollector.formImageDisp.ShowImageAndRegion(imgs, reg);

            if (mainForm.formCollector.formImageDisp.CanScanImage())
            {
                InspectionSystem.VisionInspectPlat inspectPlat = new InspectionSystem.VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, HW.Instance.RecipeParam.CurrentProject, InspectionSystem.InspectPlatType.正检);
                string mes;
                if (!inspectPlat.IsInitFinish(out mes))
                {
                    MessageBox.Show("初始化失败:" + mes.ToString());
                    return;
                }

                InspectionSystem.PlayBackTest pl = new InspectionSystem.PlayBackTest(inspectPlat, imgPaths, UpdateCryDistance, chip.m_row_Image, chip.m_col_Image);
                pl.ShowDialog();

            }

            foreach (HObject item in imgs)
            {
                item.Dispose();
            }
        }

        public void UpdateInspectMethType(List<string> methType, List<string> methBin)
        {
            //不实现
            //RecipeData.Instance.BList_InspectMethType.RaiseListChangedEvents = false;
            //RecipeData.Instance.BList_InspectMethType.Clear();
            //for(int i = 0; i< methType.Count; i ++)
            //{
            //    if(i+1 == methType.Count)
            //    {
            //        RecipeData.Instance.BList_InspectMethType.RaiseListChangedEvents = true;
            //        RecipeData.Instance.BList_InspectMethType.Add(methType[i]);

            //    }
            //    else
            //    {
            //        RecipeData.Instance.BList_InspectMethType.Add(methType[i]);
            //    }
            //}

            //RecipeData.Instance.BList_InspectMethBin.RaiseListChangedEvents = false;
            //RecipeData.Instance.BList_InspectMethBin.Clear();
            //for (int i = 0; i < methType.Count; i++)
            //{
            //    if (i + 1 == methType.Count)
            //    {
            //        RecipeData.Instance.BList_InspectMethBin.RaiseListChangedEvents = true;
            //        RecipeData.Instance.BList_InspectMethBin.Add(methBin[i]);

            //    }
            //    else
            //    {
            //        RecipeData.Instance.BList_InspectMethBin.Add(methBin[i]);
            //    }
            //}

        }

        /// <summary>
        /// 刷新报表分析项
        /// </summary>
        /// <returns></returns>
        public InspectTypeData UpdateReportInspectMethType()
        {
            VisionInspectPlat inspectPlat = new VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, HW.Instance.RecipeParam.CurrentProject, InspectPlatType.正检);
            string mes;
            InspectTypeData inspectTypeData = new InspectTypeData();
            if (!inspectPlat.IsInitFinish(out mes))
            {
                MessageBox.Show("检测台初始化失败:" + HW.Instance.RecipeParam.CurrentProject + "\r\n" + mes);
                return null;
            }
            //用来统计检测算法的种类有多少
            inspectTypeData.BList_InspectMethTypes.AddRange(inspectPlat.GetInspectMethList());
            inspectTypeData.BList_InspectMethBin.AddRange(inspectPlat.GetInspectMethBinList());

            return inspectTypeData;

        }

        public void UpdateMeasureInspectMethType(List<string> methType)
        {
            RecipeData.Instance.BList_MeasureInspectMethType.RaiseListChangedEvents = false;
            RecipeData.Instance.BList_MeasureInspectMethType.Clear();
            for (int i = 0; i < methType.Count; i++)
            {
                if (i + 1 == methType.Count)
                {
                    RecipeData.Instance.BList_MeasureInspectMethType.RaiseListChangedEvents = true;
                    RecipeData.Instance.BList_MeasureInspectMethType.Add(methType[i]);
                }
                else
                {
                    RecipeData.Instance.BList_MeasureInspectMethType.Add(methType[i]);
                }
            }
        }
        #region 获取各个TCP，串口的连接状态
        bool isTcpFirstAlarm = true;

        public List<List<bool>> GetAllConnectState()
        {
            bool NoAlarm = true;
            List<List<bool>> tcpStates = new List<List<bool>>();
            if (isStartRun != true) return tcpStates;
            //List<TcpNetClientMessage>  PCclients = HW.Instance.TcpServer.clients.FindAll(s => s.OpenFlag == true && s.IsMaster == false && s.ConntectStatus == true);
            List<TcpNetClientMessage> PCclients = HW.Instance.TcpServer.clients.FindAll(s => s.OpenFlag == true && s.IsMaster == false);
            if (PCclients.Count > 0)
            {
                List<bool> states = new List<bool>();
                for (int i = 0; i < PCclients.Count; i++)
                {
                    bool connect = PCclients[i].ConntectStatus;
                    NoAlarm &= connect;
                    states.Add(connect);
                }
                tcpStates.Add(states);
            }
            else
            {
                tcpStates.Add(null);
            }

            List<TcpNetClientMessage> OutLine = HW.Instance.TcpServerOutLineResult.clients;
            if (OutLine.Count > 0)
            {
                List<bool> states = new List<bool>();
                for (int i = 0; i < OutLine.Count; i++)
                {
                    bool connect = OutLine[i].ConntectStatus;
                    NoAlarm &= connect;
                    states.Add(connect);
                }
                tcpStates.Add(states);
            }
            else
            {
                tcpStates.Add(null);
            }

            List<TcpNetClientMessage> Robot = HW.Instance.TcpServerRobot.clients;
            if (Robot.Count > 0)
            {
                List<bool> states = new List<bool>();
                for (int i = 0; i < Robot.Count; i++)
                {
                    bool connect = Robot[i].ConntectStatus;
                    NoAlarm &= connect;
                    states.Add(connect);
                }
                tcpStates.Add(states);
            }
            else
            {
                tcpStates.Add(null);
            }

            if (HW.Instance.systemParam.IsTcpOutLineAlarm)
            {
                if (NoAlarm != true)
                {
                    if (IsInit == true && isTcpFirstAlarm == true)
                    {
                        Log.Error("存在TCP离线掉线，请检查");

                        mainForm.TrigPause("存在TCP离线掉线，请检查", null);
                        isTcpFirstAlarm = false;
                    }
                }
                else
                {
                    isTcpFirstAlarm = true;//连上的才不会再进行报警
                }
            }
            return tcpStates;
        }
        #endregion
    }
}
