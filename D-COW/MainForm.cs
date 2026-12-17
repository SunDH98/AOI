using CameraFactory;
using DScriptPlus;
using EquipSecsNet;
using Flow_Control_UC;
using HalconDotNet;
using InspectDataSummary;
using InspectionSystem;
using MotionCard;
using OcrNS;
using OPTC;
using OrderNS;
using OutReportManager;
using PublicFuctionMeth;
using RecipeLibrary;
using RecipeManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;

namespace D_AOISystem
{
    public enum ProgramStatus
    {
        未初始化,
        机台暂停,
        机台启动,
        机台停止,
        手动模式,
        初始化异常,
        初始化完成
    }
    public enum FormMapShowType
    {
        最终结果,
        正面,
        背面
    }
    public partial class MainForm : Form
    {
        public static bool isStarting = true;
        Machine MC;//本机台对象


        public ProgramStatus CurProgramStatus { get; set; } = ProgramStatus.未初始化;
        public LoginManage.PriorityEnum CurUserLevel { get; set; } = LoginManage.PriorityEnum.Engineering;

        /// <summary>
        /// 主窗体中所有的窗体
        /// </summary>
        public FormCollector formCollector;

        Auto auto1;

        System.Windows.Forms.Timer t1 = new System.Windows.Forms.Timer();


        public MainForm()
        {
            InitializeComponent();
            MC = new Machine(this);
            Form temp = new Form();
            temp.ShowInTaskbar = false;
            temp.Opacity = 0;
            temp.Show();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.Size = Screen.PrimaryScreen.WorkingArea.Size;
            this.Top = 0;
            this.Left = 0;
            try
            {
                //日志对象绑定窗口
                logForm1.AttachForm(Log.log);
                MC.LoadConfig();
                MC.LoadRecipe(HW.Instance.RecipeParam.RecipeParamPath, HW.Instance.RecipeParam.CurrentProject);
                MC.StartUp();
                //formCollector = new FormCollector(HW.Instance, HW.Instance.RecipeParam, RecipeData.Instance, MC);
                //窗体收集类更新加载
                if (HW.Instance.systemParam.stationType == StationType.master)
                {
                    //用于多道光检测时，切换显示图片用
                    foreach (var item in HW.Instance.lightConfig.lightGroupParams)
                    {
                        item.lightConfigs.ListChanged += formCollector.formImageDisp.FontLightTimesChange;
                    }
                    formCollector.formImageDisp.FontLightTimesChange(null, null);
                    formCollector.waferGrid_Main.SelectedChipChanged += MC.WaferDetailShow;

                    if (HW.Instance.systemParam.HaveTransportPlat)
                    {
                        //添加wafer状态窗体
                        dscriptPlus1.ReadInfo("");
                        auto1 = new Auto(flowControl1, dscriptPlus1);
                        auto1.ObjectBind += ScriptObjectBind;
                        //自动运行
                        auto1.Start();
                        //编译
                        dscriptPlus1.Compile();
                        robotControl1.AttachObject(MC.cmd);

                        flowControl1.ButtonClickAction += RobotButtonClik;
                    }


                    HW.Instance.machineStateHelper.A_SingleLightChange += HW.Instance.mCard.NoticeSingleLight;
                    HW.Instance.machineStateHelper.A_LightBeeChange += HW.Instance.mCard.NoticeLightBeeWork;
                    HW.Instance.mCard.UpdatePosAction += UpdateCardPos;

                    //HW.Instance.mCard.CreateDoorStateListen();//待优化料盒监控
                    //Thread.Sleep(3000);
                    //HW.Instance.mCard.A_IOChangeListen += A_IOChangeCall;

                    //绑定显示图片函数，用于连续取图时显示图片
                    MC.dispImage += formCollector.formImageDisp.DispImage;
                    MC.dispImageSub += formCollector.formImageDisp.DispSubImage;

                    //对象传递
                    waferStatueForm1.waferList1 = WaferManage.Instance.GetReadyWaferList();
                    tabControl_MainTab.SelectedTab = tabControl_MainTab.TabPages.Cast<TabPage>().First(s => s.Name == "tabPage_WaferStatue");

                    Task.Run(async () =>
                    {
                        await Task.Delay(5000);
                        isStarting = false;
                        WaferManage.Instance.StartProcess();//开始处理之前片
                    });
                    waferStatueForm1.InitForm();
                }
                UILoad();


                loginM1.UserChangeAction += UserLevelChange;
                loginM1.CurrentUser = new LoginManage.UserInfo() { PriorityLevel = LoginManage.PriorityEnum.Operator };
                loginM1.Init();

                t1.Interval = 2000;
                t1.Tick += T1_Tick;
                t1.Start();

                comboBox1.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            if (HW.Instance.systemParam.stationType == StationType.master)
            {
                if (DialogResult.Yes == MessageBox.Show("是否进行初始化？？？", "提示", MessageBoxButtons.YesNo))
                {
                    toolStripButton_Init_Click(null, null);
                }
            }


        }


        #region 触发事件
        public void A_IOChangeCall(IOState state)
        {
            try
            {
                Log.Info("IO状态改变:" + state.Type + "__" + state.IOstate);
                string mes;
                // return;//sunDH调试使用
                switch (state.Type)
                {
                    case IOStateType.一号料框:
                        {
                            JngSecs.m_pSecs.VariableSet(13011, state.IOstate.ToString());
                            if (state.IOstate == 0)
                            {
                                MC.station.ResetCasset(1, out mes);
                                // JngSecs.m_pSecs.EventPos(13021);
                            }
                            else
                            {
                                //JngSecs.m_pSecs.EventPos(13011);
                            }
                        }
                        break;
                    case IOStateType.二号料框:
                        {
                            //  JngSecs.m_pSecs.VariableSet(13012, state.IOstate.ToString());

                            if (state.IOstate == 0)
                            {
                                MC.station.ResetCasset(2, out mes);
                                //JngSecs.m_pSecs.EventPos(13022);
                            }
                            else
                            {
                                //JngSecs.m_pSecs.EventPos(13012);
                            }

                        }
                        break;
                    #region 
                    //case IOStateType.三号料框:
                    //    {
                    //        JngSecs.m_pSecs.VariableSet(13013, state.IOstate.ToString());
                    //        if (state.IOstate == 0)
                    //        {
                    //            MC.station.ResetCasset(3, out mes);
                    //            JngSecs.m_pSecs.EventPos(13023);
                    //        }
                    //        else
                    //        {
                    //            JngSecs.m_pSecs.EventPos(13013);
                    //        }

                    //    }
                    //    break;
                    //case IOStateType.四号料框:
                    //    {
                    //        JngSecs.m_pSecs.VariableSet(13014, state.IOstate.ToString());

                    //        if (state.IOstate == 0)
                    //        {
                    //            MC.station.ResetCasset(4, out mes);
                    //            JngSecs.m_pSecs.EventPos(13024);
                    //        }
                    //        else
                    //        {
                    //            JngSecs.m_pSecs.EventPos(13014);
                    //        }

                    //    }
                    //    break;
                    //case IOStateType.五号料框:
                    //    {
                    //        JngSecs.m_pSecs.VariableSet(13015, state.IOstate.ToString());

                    //        if (state.IOstate == 0)
                    //        {
                    //            MC.station.ResetCasset(5, out mes);
                    //            JngSecs.m_pSecs.EventPos(13025);
                    //        }
                    //        else
                    //        {
                    //            JngSecs.m_pSecs.EventPos(13015);
                    //        }

                    //    }
                    //    break;
                    //case IOStateType.六号料框:
                    //    {
                    //        JngSecs.m_pSecs.VariableSet(13016, state.IOstate.ToString());
                    //        if (state.IOstate == 0)
                    //        {
                    //            MC.station.ResetCasset(6, out mes);
                    //            JngSecs.m_pSecs.EventPos(13026);
                    //        }
                    //        else
                    //        {
                    //            JngSecs.m_pSecs.EventPos(13016);
                    //        }

                    //    }
                    //    break;
                    //case IOStateType.七号料框:
                    //    {
                    //        JngSecs.m_pSecs.VariableSet(13017, state.IOstate.ToString());
                    //        if (state.IOstate == 0)
                    //        {
                    //            MC.station.ResetCasset(7, out mes);
                    //            JngSecs.m_pSecs.EventPos(13027);
                    //        }
                    //        else
                    //        {
                    //            JngSecs.m_pSecs.EventPos(13017);
                    //        }

                    //    }
                    //    break;
                    #endregion
                    default:
                        break;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public void ChangeCommunicationState(string state)
        {
            this.BeginInvoke(new Action(() =>
            {
                tsslbl_communicationState.Text = state;
            }));
        }
        public void ChangeControlState(string state)
        {
            this.BeginInvoke(new Action(() =>
            {
                tsslbl_controlState.Text = state;
            }));

        }
        /// <summary>
        /// 窗体用户权限变化时隐藏对应功能
        /// </summary>
        /// <param name="name"></param>
        /// <param name="priorityEnum"></param>
        public void UserLevelChange(string name, LoginManage.PriorityEnum priorityEnum)
        {
            if (CurUserLevel == priorityEnum)
            {
                return;
            }
            Log.Info("权限切换:" + name + "_" + priorityEnum.ToString());
            if (priorityEnum == LoginManage.PriorityEnum.Operator)
            {
                tabPage_Mapping.Parent = null;
                tabPage_FontMap.Parent = null;
                tabPage_BackMap.Parent = null;

                if (HW.Instance.systemParam.HaveTransportPlat)
                {
                    tabPage_AutoRun.Parent = null;

                }

                tabPage_MoveControl.Parent = null;
                tabPage_LIghtControl.Parent = null;
                tabPage_easyOpera.Parent = null;
                tabPage_Recipe.Parent = null;



            }
            else if (priorityEnum == LoginManage.PriorityEnum.Engineering || priorityEnum == LoginManage.PriorityEnum.Manager)
            {
                tabPage_Mapping.Parent = tabControl_MainTab;
                //tabPage_FontMap.Parent = tabControl_MainTab;
                //tabPage_BackMap.Parent = tabControl_MainTab;

                if (HW.Instance.systemParam.HaveTransportPlat)
                {
                    tabPage_AutoRun.Parent = tabControl_MainTab;



                }


                tabPage_MoveControl.Parent = tabControl_SubTab;
                tabPage_Recipe.Parent = tabControl_SubTab;
                tabPage_LIghtControl.Parent = tabControl_SubTab;
                tabPage_easyOpera.Parent = tabControl_SubTab;
            }
            CurUserLevel = priorityEnum;
            UpdateUIState(CurProgramStatus);
        }
        public void TrigStop(string mes, MainFlow.WaferInfo waferID, int ceid = -1)
        {
            flowControl1.ButtonTrig(FlowControl.ButtonName.停止);
            if (HW.Instance.machineStateHelper.GetEquipmentStatus() != MachineRunState.EquipmentStatus.手动模式)
            {
                if (HW.Instance.systemParam.ExitSecsGem)
                {
                    if (ceid != -1)
                    {
                        JngSecs.m_pSecs.AlarmSet(ceid, true);
                    }
                }
                HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.异常报警, waferID, mes);

                this.BeginInvoke(new Action(() =>
                {
                    UpdateUIState(ProgramStatus.机台停止, true);
                    if (mes != string.Empty)
                    {
                        DialogResult dialogResult = MessageBox.Show(mes, "暂停", MessageBoxButtons.OK);
                        if (dialogResult == DialogResult.OK)
                        {
                            HW.Instance.mCard.SetBuzzer(false);
                        }
                    }
                }));

                Log.Error("自动流程异常停止:" + mes);
            }
            else
            {
                Log.Error("手动模式异常不响应:" + mes);
            }
        }
        public void TrigPause(string mes, MainFlow.WaferInfo waferID, bool isError = true, int ceid = -1)
        {
            flowControl1.ButtonTrig(FlowControl.ButtonName.暂停);
            if (HW.Instance.machineStateHelper.GetEquipmentStatus() != MachineRunState.EquipmentStatus.手动模式)
            {
                if (isError)
                {
                    if (HW.Instance.systemParam.ExitSecsGem)
                    {
                        if (ceid != -1)
                        {
                            JngSecs.m_pSecs.AlarmSet(ceid, true);
                        }
                    }
                    HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.异常报警, waferID, mes);
                    Log.Error("自动流程异常暂停:" + mes);
                }
                else
                {
                    HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.闲置, waferID, "");
                    Log.Info("自动流程暂停:" + mes);
                }
                this.BeginInvoke(new Action(() =>
                {
                    UpdateUIState(ProgramStatus.机台暂停, true);
                    if (mes != string.Empty)
                    {
                        if (isError)
                        {
                            DialogResult dialogResult = MessageBox.Show(mes, "暂停", MessageBoxButtons.OK);
                            if (dialogResult == DialogResult.OK)
                            {
                                if (HW.Instance.systemParam.ExitSecsGem)
                                {
                                    if (ceid != -1)
                                    {
                                        JngSecs.m_pSecs.AlarmSet(ceid, false);
                                    }
                                }
                            }
                        }
                        HW.Instance.mCard.SetBuzzer(false);
                    }
                }));
            }
            else
            {
                Log.Error("手动模式异常不响应:" + mes);
            }
        }
        public bool TrigStart(bool ISstart)
        {
            if (HW.Instance.machineStateHelper.GetEquipmentStatus() != MachineRunState.EquipmentStatus.自动运行)
            {
                if (!MC.IsRobotCommondFinish())
                {
                    MessageBox.Show("机器手上一条指令还未完成,无法启动");
                    return false;
                }
                MC.ClearRobotError();
                if (!flowControl1.isInit)
                {
                    //    int count = 0;
                    //    flowControl1.ButtonTrig(FlowControl.ButtonName.初始化);
                    //while (!MC.cmd.IsOK())
                    // {
                    Log.Info("机器手未回原！");
                    MessageBox.Show("机器手未初始化！");
                    //   Thread.Sleep(5000);
                    //  }
                    return false;
                }
                else
                {
                    flowControl1.ButtonTrig(FlowControl.ButtonName.手自动);
                    flowControl1.ButtonTrig(FlowControl.ButtonName.运行);
                }
                UpdateUIState(ProgramStatus.机台启动);
                HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.自动运行, null, "");
            }
            return true;
        }
        public void TrigPauseForRecord(string mes, MainFlow.WaferInfo waferID, bool isError = true)
        {
            if (HW.Instance.systemParam.HaveTransportPlat)
            {
                flowControl1.ButtonTrig(FlowControl.ButtonName.暂停);
                if (HW.Instance.machineStateHelper.GetEquipmentStatus() != MachineRunState.EquipmentStatus.手动模式)
                {
                    if (isError)
                    {
                        HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.异常报警, waferID, mes);
                        Log.Error("自动流程异常暂停:" + mes);
                    }
                    else
                    {
                        HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.闲置, waferID, "");
                        Log.Info("自动流程暂停:" + mes);
                    }
                    MachineRunState.WaferRecord waferRecord = HW.Instance.machineStateHelper.GetEquipmentData().WaferRecords.FirstOrDefault(s => s.WaferID.Equals(waferID.WaferID));
                    if (waferRecord != null)
                    {
                        waferRecord.SetErrorMes(mes);
                    }
                    this.BeginInvoke(new Action(() =>
                    {
                        UpdateUIState(ProgramStatus.机台暂停, true);
                        if (mes != string.Empty)
                        {
                            DialogResult dialogResult = MessageBox.Show(mes, "暂停", MessageBoxButtons.OK);
                            if (dialogResult == DialogResult.OK)
                            {
                                HW.Instance.mCard.SetBuzzer(false);
                            }
                        }
                    }));
                }
                else
                {
                    Log.Error("手动模式异常不响应:" + mes);
                }
            }

        }
        public void ShowCallMes(string mes, string headText)
        {
            this.BeginInvoke(new Action(() =>
            {
                if (mes != string.Empty)
                {
                    HW.Instance.mCard.OperateSingleLight((int)MotionCard.SingleLight.YellowLight, true, true);
                    Log.Info(headText + ":" + mes);
                    if (DialogResult.OK == MessageBox.Show(mes, headText, MessageBoxButtons.OK))
                    {
                        HW.Instance.mCard.OperateSingleLight((int)MotionCard.SingleLight.YellowLight, false, false);
                    }
                }
            }));
        }
        public void ShowMes(string mes, string headText)
        {
            Task.Run(new Action(() =>
            {
                this.BeginInvoke(new Action(() =>
                {
                    if (mes != string.Empty)
                    {
                        DialogResult dialogResult = MessageBox.Show(mes, headText, MessageBoxButtons.OK);
                        if (dialogResult == DialogResult.OK)
                        {
                            HW.Instance.mCard.SetBuzzer(false);//关闭蜂鸣器
                        }
                        Log.Info(headText + ":" + mes);
                    }
                }));
            }
            ));

        }
        public void ShowWaitMes(string mes, string headText)
        {
            this.BeginInvoke(new Action(() =>
            {
                if (mes != string.Empty)
                {

                    Log.Info(headText + ":" + mes);
                    if (DialogResult.OK == MessageBox.Show(mes, headText, MessageBoxButtons.OK))
                    {
                        HW.Instance.mCard.NoticeSingleLight((int)MotionCard.SingleLight.YellowLight, false);
                        HW.Instance.mCard.SetBuzzer(false);
                    }
                }
            }));
        }
        public Bitmap UpdateWaferMap(List<DataStructure.ChipInfo> map, FormMapShowType showType)
        {
            switch (showType)
            {
                case FormMapShowType.最终结果:
                    formCollector.waferGrid_Main.UpdateMap(map.Cast<DataStructureBase.ChipInfoBase>().ToList());
                    return formCollector.waferGrid_Main.ExportMapImage();
                case FormMapShowType.正面:
                    formCollector.waferGrid_Font.UpdateMap(map.Cast<DataStructureBase.ChipInfoBase>().ToList());
                    return formCollector.waferGrid_Font.ExportMapImage();
                case FormMapShowType.背面:
                    formCollector.waferGrid_Back.UpdateMap(map.Cast<DataStructureBase.ChipInfoBase>().ToList());
                    return formCollector.waferGrid_Back.ExportMapImage();
                default:
                    return null;
            }

        }
        public void LastRowLook()
        {
            waferStatueForm1.LastRowLook();
        }

        public void RobotButtonClik(FlowControl.ButtonName buttonName)
        {
            switch (buttonName)
            {
                case FlowControl.ButtonName.初始化:
                    break;
                case FlowControl.ButtonName.手自动:
                    break;
                case FlowControl.ButtonName.运行:
                    break;
                case FlowControl.ButtonName.停止:
                    UpdateUIState(ProgramStatus.机台停止);
                    break;
                case FlowControl.ButtonName.暂停:
                    UpdateUIState(ProgramStatus.机台暂停);
                    break;
                case FlowControl.ButtonName.单步:
                    break;
                case FlowControl.ButtonName.报警暂停:
                    break;
                case FlowControl.ButtonName.报警停止:
                    break;
                case FlowControl.ButtonName.报警清除:
                    break;
                default:
                    break;
            }
        }

        #endregion


        #region 方法





        /// <summary>
        /// 脚本内部对象映射
        /// </summary>
        /// <param name="js"></param>
        public void ScriptObjectBind(DscriptPlus js)
        {
            //调试对象传入
            auto1.script.cmd = MC.cmd;
            auto1.script.mc = MC;
            auto1.script.stat = formCollector.stationForm.station;
            auto1.script.outShow = dscriptPlus1.outShow;



            js.AddObject("cmd", MC.cmd);
            js.Engine.cmd = MC.cmd;

            js.AddObject("mc", MC);
            js.Engine.mc = MC;

            if (formCollector.stationForm.station != null)
            {
                js.AddObject("stat", formCollector.stationForm.station);
                js.Engine.stat = formCollector.stationForm.station;
            }
        }


        public void UILoad()
        {
            if (HW.Instance.systemParam.haveSubStation)
            {
                btn_subStation.Visible = true;
            }
            else
            {
                btn_subStation.Visible = true;
            }



            tabControl_MainTab.SelectTab("tabPage_Mapping");
            tabControl_MainTab.SelectTab("tabPage_inspectedWafer");

            tabControl_MainTab.SelectTab("tabPage_ImageDisp");
            tabControl_MainTab.SelectTab("tabPage_WaferStatue");



            tabControl_SubTab.SelectTab("tabPage_LIghtControl");
            tabControl_SubTab.SelectTab("tabPage_Recipe");
            tabControl_SubTab.SelectTab("tabPage_Result");
            tabControl_SubTab.SelectTab("tabPage_MoveControl");
            tabControl_SubTab.SelectTab("tabPage_easyOpera");

            if (HW.Instance.systemParam.HaveTransportPlat)
            {
                tabControl_MainTab.SelectTab("tabPage_AutoRun");
                tabControl_MainTab.SelectTab("tabPage_Flow");

            }
            else
            {
                tabPage_AutoRun.Parent = null;
                tabPage_Flow.Parent = null;

            }



            if (HW.Instance.systemParam.haveSubStation)
            {
                btn_subStation.Enabled = true;
            }
            if (HW.Instance.systemParam.ExitFocusCheckPlat)
            {
                btn_focusCheck.Enabled = true;
            }
            if (HW.Instance.systemParam.haveOCRStation)
            {
                btn_OCRStation.Enabled = true;
            }
        }

        /// <summary>
        /// 切换机台状态
        /// </summary>
        /// <param name="programStatus"></param>
        public void UpdateUIState(ProgramStatus programStatus, bool isError = false)
        {
            this.BeginInvoke(new Action(() =>
            {
                if (HW.Instance.systemParam.stationType == StationType.slave)
                {
                    return;
                }
                if (isError && CurProgramStatus == ProgramStatus.手动模式)
                {
                    return;
                }
                if (programStatus == ProgramStatus.手动模式)
                {
                    tsbtn_Init.Enabled = true;
                    tsbtn_start.Enabled = false;
                    tsbtn_pause.Enabled = false;
                    tsbtn_stop.Enabled = false;
                    tsbtn_proReset.Enabled = false;
                    tsbtn_AutoOrManl.Enabled = true;
                    tsbtn_AutoOrManl.Text = "切自动";
                    tsbtn_config.Enabled = true;
                    tsbtn_solutions.Enabled = true;
                    tsbtn_account.Enabled = true;
                    tsbtn_Inspection.Enabled = true;
                    if (HW.Instance.systemParam.HaveTransportPlat)
                    {
                        flowControl1.Enabled = false;
                        robotControl1.Enabled = true;
                        dscriptPlus1.Enabled = true;
                        formCollector.stationForm.Enabled = true;
                        formCollector.stationForm.SetCassetColFormEnable((int)ProgramStatus.手动模式, true);
                    }

                    //formCollector.formOcrManage.Enabled = true;
                    //formCollector.formMeasureManage.Enabled = true;
                    return;
                }
                switch (programStatus)
                {
                    case ProgramStatus.机台暂停:
                        tsbtn_Init.Enabled = false;
                        tsbtn_start.Enabled = true;
                        tsbtn_pause.Enabled = false;
                        tsbtn_stop.Enabled = true;
                        tsbtn_proReset.Enabled = false;
                        tsbtn_AutoOrManl.Enabled = false;
                        tsbtn_config.Enabled = true;
                        tsbtn_solutions.Enabled = true;
                        tsbtn_account.Enabled = true;
                        tsbtn_Inspection.Enabled = true;
                        if (HW.Instance.systemParam.HaveTransportPlat)
                        {
                            flowControl1.Enabled = false;
                            robotControl1.Enabled = true;
                            dscriptPlus1.Enabled = true;
                            formCollector.stationForm.Enabled = true;
                            formCollector.stationForm.SetCassetColFormEnable((int)ProgramStatus.机台暂停, true);
                        }

                        //formCollector.formOcrManage.Enabled = false;
                        //formCollector.formMeasureManage.Enabled = false;
                        break;
                    case ProgramStatus.机台启动:
                        tsbtn_Init.Enabled = false;
                        tsbtn_start.Enabled = false;
                        tsbtn_pause.Enabled = true;
                        tsbtn_stop.Enabled = true;
                        tsbtn_proReset.Enabled = false;
                        tsbtn_AutoOrManl.Enabled = false;
                        tsbtn_config.Enabled = false;
                        tsbtn_solutions.Enabled = false;
                        tsbtn_account.Enabled = false;
                        tsbtn_Inspection.Enabled = false;
                        if (HW.Instance.systemParam.HaveTransportPlat)
                        {
                            flowControl1.Enabled = true;
                            robotControl1.Enabled = false;
                            dscriptPlus1.Enabled = false;
                            formCollector.stationForm.Enabled = true;
                            formCollector.stationForm.SetCassetColFormEnable((int)ProgramStatus.机台启动, false);

                        }

                        ResetUiStatus();
                        //formCollector.formOcrManage.Enabled = false;
                        //formCollector.formMeasureManage.Enabled = false;
                        break;
                    case ProgramStatus.机台停止:
                        tsbtn_Init.Enabled = false;
                        tsbtn_start.Enabled = true;
                        tsbtn_pause.Enabled = false;
                        tsbtn_stop.Enabled = false;
                        tsbtn_proReset.Enabled = true;
                        tsbtn_AutoOrManl.Enabled = true;
                        tsbtn_config.Enabled = true;
                        tsbtn_solutions.Enabled = true;
                        tsbtn_account.Enabled = true;
                        tsbtn_Inspection.Enabled = true;
                        if (HW.Instance.systemParam.HaveTransportPlat)
                        {
                            flowControl1.Enabled = true;
                            robotControl1.Enabled = false;
                            dscriptPlus1.Enabled = false;
                            formCollector.stationForm.Enabled = true;
                            formCollector.stationForm.SetCassetColFormEnable((int)ProgramStatus.机台停止, true);
                        }

                        //formCollector.formOcrManage.Enabled = true;
                        //formCollector.formMeasureManage.Enabled = true;
                        break;
                    case ProgramStatus.未初始化:
                        tsbtn_Init.Enabled = true;
                        tsbtn_start.Enabled = false;
                        tsbtn_pause.Enabled = false;
                        tsbtn_stop.Enabled = false;
                        tsbtn_proReset.Enabled = false;
                        tsbtn_AutoOrManl.Enabled = true;
                        tsbtn_config.Enabled = true;
                        tsbtn_solutions.Enabled = true;
                        tsbtn_account.Enabled = true;
                        tsbtn_Inspection.Enabled = true;
                        if (HW.Instance.systemParam.HaveTransportPlat)
                        {
                            flowControl1.Enabled = false;
                            robotControl1.Enabled = false;
                            dscriptPlus1.Enabled = false;
                            formCollector.stationForm.Enabled = false;
                            formCollector.stationForm.SetCassetColFormEnable((int)ProgramStatus.机台停止, true);
                        }

                        //formCollector.formOcrManage.Enabled = false;
                        //formCollector.formMeasureManage.Enabled = false;
                        break;
                    default:
                        break;
                }

                CurProgramStatus = programStatus;
            }));

        }
        public void AddInspectedWafer(WaferStatue wafer)
        {
            this.Invoke(new Action(() =>
            {
                if (WaferManage.Instance.GetReadyWaferCount() > 0)
                {
                    if (WaferManage.Instance.FindReadyWafer(wafer.WaferID) != null)
                    {
                        WaferManage.Instance.RemoveReadyWafer(wafer.WaferID);

                    }
                }
                if (HW.Instance.systemParam.HaveTransportPlat)
                {
                    MainFlow.WaferInfo waferInfo;
                    string mes;
                    if (!MC.station.FindWaferInfo(wafer.CassertteNo, wafer.LayerNo, out waferInfo, out mes))
                    {
                        ShowMes(mes, "更新料框数据失败");
                    }
                    else
                    {
                        if (waferInfo.Result == string.Empty)
                        {
                            waferInfo.Result = wafer.resultDispInfo.YeildState == true ? "OK" : "NG";
                            waferInfo.JudgeMes = wafer.resultDispInfo.JudgeMes;
                        }
                    }
                }
                formCollector.formAllSummaryOfResult.AddWafer(wafer);
            }));
        }
        #endregion 
        private void T1_Tick(object sender, EventArgs e)
        {
            //toolStripStatusLabel_Performance.Text = pf.GetPerformance();
            //定期删除文件
            try
            {
                DateTime runDT = DateTime.Now;
                if (runDT.Hour == HW.Instance.FileDeleteManager.DeleteTimeHour && runDT.Minute == HW.Instance.FileDeleteManager.DeleteTimeMinute && runDT.Second < 5)
                {
                    Task.Run(new Action(() =>
                    {
                        HW.Instance.FileDeleteManager.StartDeleteFile();
                    }));
                }

                if (HW.Instance.machineStateHelper != null)
                {
                    if (HW.Instance.machineStateHelper.JudgeTime(runDT.TimeOfDay))
                    {
                        Task.Run(new Action(() =>
                        {
                            if (HW.Instance.systemParam.stationType == StationType.master)
                            {
                                HW.Instance.machineStateHelper.OutMachineReoprt(runDT.TimeOfDay);
                            }
                        }));
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
            }
        }

        #region 控件

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (HW.Instance.systemParam.stationType == StationType.master)
            {
                string mes = "";
                WaferManage.Save();

                MC.station?.DisposeData();

                MC.CloseCamera();

                //MC.CloseSerial();

                if (HW.Instance.scannerManager != null)
                {
                    if (!HW.Instance.scannerManager.ScanerClose(out mes))
                    {
                        MessageBox.Show(mes);
                    }
                }
                try
                {
                    IntranetReader.IUseTcpConnect useTcp = HW.Instance.readerManager.readFiles as IntranetReader.IUseTcpConnect;
                    try
                    {
                        if (useTcp != null)
                        {
                            useTcp.StopTcp();
                        }
                    }
                    catch
                    {

                    }

                    Log.Info("结束监听厂内Mes,服务器关闭");
                }
                catch (Exception ex)
                {
                    Log.Error("关闭服务器异常");
                    Log.Exception(ex);
                }
                if (HW.Instance.TcpServer != null)
                {
                    HW.Instance.TcpServer.StopListen();
                }
                if (HW.Instance.TcpServerOutLineResult != null)
                {
                    HW.Instance.TcpServerOutLineResult.StopListen();
                }

                HW.Instance.mCard.SetBuzzer(false);
                bool haveWafer;
                HW.Instance.mCard.SetCylinder(false, 3000, -1, ref mes, out haveWafer);
                HW.Instance.mCard.SevonOnOffAll(false);

                // HW.Instance.mCard.CloseDoorStateListen();
                if (HW.Instance.systemParam.ExitSecsGem)
                {
                    JngSecs.Release();
                }
            }
            else
            {
                MC.SaveConfig();
            }
            if (HW.Instance.machineStateHelper != null)
            {
                HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.闲置, null, "");
                HW.Instance.machineStateHelper.ProcessWorkStatus(MachineRunState.ProcessStatus.程序关闭);
            }
        }



        public void UpdateCardPos(List<string> PosEs)
        {
            toolStripStatusLabel_UpdatePos.Text = string.Format("行轴:{0},列轴:{1},高度轴:{2},转轴:{3}", PosEs[0], PosEs[1], PosEs[2], PosEs[3]);
        }



        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            new SettingForm(MC.hw, "硬件参数", loginM1.CurrentUser.PriorityLevel).ShowDialog();
        }


        private void toolStripButton_Inspection_Click(object sender, EventArgs e)
        {
            new FormInspectPlats(HW.Instance.RecipeParam.CurrentProject, HW.Instance.RecipeParam.RecipeParamPath, MC.UpdateInspectMethType, MC.UpdateCryDistance).ShowDialog();
        }
        public static string process;
        private void button12_Click(object sender, EventArgs e)
        {

            ResetUiStatus();
            int inspectMode = comboBox1.SelectedIndex + 1;
            DataCenter.ClearData();
            MainFlow.WaferInfo wafer = new MainFlow.WaferInfo();
            wafer.CasseterID = txt_cassetID.Text.Trim();
            if (txt_waferID.Text.Trim() != string.Empty)
            {

                wafer.WaferID = txt_waferID.Text.Trim();
                wafer.ActiveErosionMap = cbx_CryEro.Checked;

                //sunDH
                //string[] strArry = ProjectManger.RecipeID.Split('-');
                //if (strArry.Count() == 1)
                //{
                //    MessageBox.Show("配方名输入异常");
                //    return;
                //}
                //process = FormComBineProbeFile.ProbeReportName + "\\" + strArry[2];
                //if (!Directory.Exists(process))//sunDH
                //{
                //    Directory.CreateDirectory(process);
                //}
                //if (!Directory.Exists((process + "\\" + ProjectManger.RecipeID)))
                //{
                //    Directory.CreateDirectory(process + "\\" + ProjectManger.RecipeID);
                //}
                //process = process + "\\" + ProjectManger.RecipeID;

                //string[] waferID = wafer.WaferID.Split('-');
                //if (waferID[0] == "")
                //{
                //    MessageBox.Show("ID输入异常");
                //    return;
                //}
                //process += "\\" + waferID[0];
                //if (!Directory.Exists(process))
                //{
                //    Directory.CreateDirectory(process);
                //    OutResultFileHelper.OutUpdatePath = process;
                //}



                wafer.Recipe = HW.Instance.RecipeParam.CurrentProject;
                MC.OffLineTest(false, wafer, inspectMode);
            }
            else
            {

                MC.OffLineTest(false, null, inspectMode);
            }
        }


        /// <summary>
        /// 是否在初始化中,防止重复
        /// </summary>
        bool isInitting = false;
        private void toolStripButton_Init_Click(object sender, EventArgs e)
        {


            using (PublicFuctionMeth.FormProcessShow form = new PublicFuctionMeth.FormProcessShow(5,
                (pf) =>
                {
                    Task.Run(async () =>
                    {
                        try
                        {
                            string initMes = "";
                            bool initPlatStatue = true;
                            bool initRobotStatue = true;

                            if (HW.Instance.systemParam.HaveTransportPlat)
                            {
                                List<string> str = await MC.cmd.SendCmdAsynch(string.Format("#CLR"));//清除报警,并判断机器手是否连接着

                                if (MC.cmd.IsOK())
                                {

                                    Thread.Sleep(300);
                                    flowControl1.ButtonTrig(FlowControl.ButtonName.初始化);
                                }
                                else
                                {
                                    initRobotStatue = false;
                                    initMes += "机器手通讯异常\r\n";
                                }
                            }
                            pf.UpdateProgress(1, "初始化载台中···");

                            if (initRobotStatue)
                            {
                                if (!MC.MacInit(ref initMes, pf))
                                {
                                    initPlatStatue = false;
                                }
                            }
                            else
                            {
                                if (DialogResult.Yes == MessageBox.Show("机器手通讯未连接或机器手异常,是否继续初始化载台？？", "初始化流程", MessageBoxButtons.YesNo))
                                {
                                    if (!MC.MacInit(ref initMes, pf))
                                    {
                                        initPlatStatue = false;
                                    }
                                }
                            }
                            if (HW.Instance.systemParam.HaveTransportPlat)
                            {
                                if (initRobotStatue)
                                {

                                    Stopwatch sw = new Stopwatch();
                                    sw.Restart();
                                    do
                                    {
                                        Thread.Sleep(1000);

                                    } while (!flowControl1.isInit && sw.ElapsedMilliseconds < HW.Instance.systemParam.RobotInitWaitTime * 1000);
                                    sw.Stop();
                                }
                            }
                            if (initRobotStatue && initPlatStatue)
                            {
                                if (flowControl1.isInit)
                                {
                                    HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.闲置, null, "");
                                    UpdateUIState(ProgramStatus.机台停止);

                                }
                                else if (flowControl1.isStop)
                                {
                                    HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.异常报警, null, "机台初始化失败");
                                    UpdateUIState(ProgramStatus.机台停止);
                                }
                                else if (flowControl1.isPause)
                                {
                                    HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.闲置, null, "");
                                    UpdateUIState(ProgramStatus.机台停止);

                                }
                            }
                            else
                            {
                                HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.闲置, null, "");
                                UpdateUIState(ProgramStatus.手动模式);
                                MessageBox.Show(initMes, "初始化流程");
                            }
                            //离线检测开始发图
                            waferStatueForm1.TrigStart(true);
                        }
                        catch (Exception ex)
                        {
                            Log.Error("初始化机场异常" + ex.Message);
                        }

                        pf.DialogResult = DialogResult.OK;
                    });
                }
                ))
            {
                try
                {

                    DialogResult result = form.ShowDialog();
                    form.Dispose();

                }
                catch (Exception ex)
                {
                    Log.Error(ex.Message);
                    Log.Exception(ex);
                }

            }
        }

        private void toolStripButton_Lic_Click(object sender, EventArgs e)
        {
            RegisterAOI.Validate.ShowInformation();
        }


        private void tabControl_MainTab_SelectedIndexChanged(object sender, EventArgs e)
        {
            TabPage tabPage = tabControl_MainTab.SelectedTab;
            if (tabPage.Controls.Count == 0)
            {
                if (tabPage.Name == "tabPage_inspectedWafer")
                {
                    tabPage.Controls.Add(formCollector.formAllSummaryOfResult);
                }
                else if (tabPage.Name == "tabPage_Mapping")
                {
                    tabPage.Controls.Add(formCollector.waferGrid_Main);
                }
                else if (tabPage.Name == "tabPage_FontMap")
                {
                    tabPage.Controls.Add(formCollector.waferGrid_Font);
                }
                else if (tabPage.Name == "tabPage_BackMap")
                {
                    tabPage.Controls.Add(formCollector.waferGrid_Back);
                }
                else if (tabPage.Name == "tabPage_Flow")
                {
                    tabPage.Controls.Add(formCollector.stationForm);
                }
                else if (tabPage.Name == "tabPage_ImageDisp")
                {
                    tabPage.Controls.Add(formCollector.formImageDisp);
                }

            }
        }

        private void tabControl_SubTab_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Invoke(new Action(() =>
            {
                TabPage tabPage = tabControl_SubTab.SelectedTab;
                if (tabPage.Controls.Count == 0)
                {
                    if (tabPage.Name == "tabPage_LIghtControl")
                    {
                        tabPage.Controls.Add(formCollector.FormLightControlerManager);
                    }

                    else if (tabPage.Name == "tabPage_Recipe")
                    {
                        tabPage.Controls.Add(formCollector.formProjectManger);
                    }
                    else if (tabPage.Name == "tabPage_MoveControl")
                    {
                        tabPage.Controls.Add(formCollector.PlatMove);
                    }

                }
            }));
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            FormCurRecipeParam formCurRecipeParam = new FormCurRecipeParam(formCollector.formProjectManger, formCollector.FormLightControlerManager, formCollector.formOutReportManager, HW.Instance.CameraM.CameraList[0].config.PixelRate, HW.Instance.MapSetCol, MC.UpdateReportInspectMethType);
            formCollector.A_UpdateRecipeParam += formCurRecipeParam.UpdateRecipeParam;
            formCurRecipeParam.ShowDialog();
            formCollector.A_UpdateRecipeParam -= formCurRecipeParam.UpdateRecipeParam;
        }



        private void toolStripButton_Account_Click(object sender, EventArgs e)
        {
            loginM1.ShowLoginForm();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            FocusPointAutoCheck.formfocusValueCheck formfocusValueCheck = new FocusPointAutoCheck.formfocusValueCheck(HW.Instance.FoucsPointAutoCheckHelper, HW.Instance.MainCameraWorkOperators);
            formfocusValueCheck.Show();

        }



        private void button17_Click(object sender, EventArgs e)
        {
            new FormCheck().ShowDialog();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            //FormNightPointFocus objForm = new FormNightPointFocus(MC);
            //objForm.Show();
            FormNightPointFocus objForm = new FormNightPointFocus(HW.Instance.MainCameraWorkOperators);
            objForm.Show();
        }


        private void nud_testNum_ValueChanged(object sender, EventArgs e)
        {
            MC.testNum = Convert.ToInt16(nud_testNum.Value);
        }

        private void nud_delayTime_ValueChanged(object sender, EventArgs e)
        {
            MC.delayTime = Convert.ToInt16(nud_delayTime.Value) * 1000;
        }
        private void button_GenOriMap_Click(object sender, EventArgs e)
        {
            ResetUiStatus();
            DataCenter.ClearData();
            //生成原始Map
            MC.OffLineTest(false, null, 1);
        }

        private void button_singalMeasure_Click(object sender, EventArgs e)
        {
            ResetUiStatus();
            //单次量测
            MC.OffLineTest(false, null, 3);
        }

        private void button_singalDetect_Click(object sender, EventArgs e)
        {
            ResetUiStatus();
            DataCenter.ClearData();
            //单次检测
            MC.OffLineTest(false, null, 2);
        }


        private void button20_Click_1(object sender, EventArgs e)
        {
            flowControl1.ButtonTrig(FlowControl.ButtonName.报警清除);
        }


        private async void toolStripButton2_Click(object sender, EventArgs e)
        {
            Globe.isAutoProcessFinish = false;
            bool s = await MC.InitProcess();
            if (s)
            {
                HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.闲置, null, "");
                MessageBox.Show("流程复位完成");
            }
        }


        private void tsbtn_start_Click(object sender, EventArgs e)
        {
            if (!MC.IsRobotCommondFinish())
            {
                MessageBox.Show("机器手上一条指令还未完成,无法启动");
                return;
            }
            MC.ClearRobotError();
            if (!flowControl1.isInit)
            {
                int count = 0;
                flowControl1.ButtonTrig(FlowControl.ButtonName.初始化);
                while (!MC.cmd.IsOK() && count < 5)
                {
                    Log.Info("等待机器手回原中");
                    Thread.Sleep(5000);
                    count++;
                }
                return;
            }
            else
            {
                flowControl1.ButtonTrig(FlowControl.ButtonName.手自动);
                flowControl1.ButtonTrig(FlowControl.ButtonName.运行);
            }
            Log.Info("开始运行");
            UpdateUIState(ProgramStatus.机台启动);

            HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.自动运行, null, "");

        }
        private void tsbtn_stop_Click(object sender, EventArgs e)
        {
            Log.Info("流程暂停");
            if (HW.Instance.stationParam.TakeWaferWhenPause)
            {
                if (MC.isScanFinish)
                {
                    flowControl1.ButtonTrig(FlowControl.ButtonName.暂停);
                    UpdateUIState(ProgramStatus.机台暂停);
                    HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.闲置, null, "");
                }
                else
                {
                    MC.AutoRunPause();
                }
            }
            else
            {
                flowControl1.ButtonTrig(FlowControl.ButtonName.暂停);
                UpdateUIState(ProgramStatus.机台暂停);
                HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.闲置, null, "");
            }

        }
        private void tsbtn_AutoOrManl_Click(object sender, EventArgs e)
        {
            if (tsbtn_AutoOrManl.Text == "切手动")
            {
                HW.Instance.machineHelper = false;
                UpdateUIState(ProgramStatus.手动模式);
                tsbtn_AutoOrManl.Text = "切自动";
                HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.手动模式, null, "");
            }
            else if (tsbtn_AutoOrManl.Text == "切自动")
            {
                HW.Instance.machineHelper = true;
                UpdateUIState(CurProgramStatus);
                tsbtn_AutoOrManl.Text = "切手动";
                HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.闲置, null, "");
            }
        }


        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            HW.Instance.mCard.SetBuzzer(false);
        }
        private void tsbtn_stop_Click_1(object sender, EventArgs e)
        {
            flowControl1.ButtonTrig(FlowControl.ButtonName.停止);
            UpdateUIState(ProgramStatus.机台停止);
            HW.Instance.machineStateHelper.ChangeRunStatus(MachineRunState.EquipmentStatus.闲置, null, "");
            Thread.Sleep(3000);
        }

        /// <summary>
        /// 运行前 重置一些界面的状态
        /// </summary>
        private void ResetUiStatus()
        {
            //运行前如果连续采图开着就关闭调
            formCollector.formImageDisp.StopContinueShot();
            Thread.Sleep(1000);
        }

        private void tsbtn_exitSystem_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("是否退出LED晶圆检测系统???", "提示", MessageBoxButtons.YesNo))
            {
                this.Close();
            }
        }

        private void Button22_Click(object sender, EventArgs e)
        {
            double DegreeRate = 0;
            MC.calcuDegreeRate(out DegreeRate);
            this.txt_DegreeRate.Text = DegreeRate.ToString();
        }

        private void ToolStripButton_MapEditor_Click(object sender, EventArgs e)
        {
            WaferEditor.CPlatParam platParam = new WaferEditor.CPlatParam();
            if (RecipeData.Instance.recipeBasic.RecipeModelName == string.Empty)
            {
                MessageBox.Show(RecipeData.Instance.RecipeName + "未设置参数模板");
                return;
            }

            PublicFuctionMeth.UpLoadDataFileParam upLoadDataFileParam = null;
            string mes = "";
            if (!PublicFuctionMeth.UpLoadDataFileParam.Load(RecipeParamModel.ParamFileDir + "\\" + RecipeData.Instance.recipeBasic.RecipeModelName, out upLoadDataFileParam, out mes))
            {
                MessageBox.Show(RecipeData.Instance.RecipeName + "加载参数对象失败,请检查相关配置文件" + mes);
                return;
            }

            platParam.spotCheckParam = upLoadDataFileParam.SpotCheckLoca;

            //platParam.sysRecipeParam.CenterPointAixs0 = HW.Instance.mCard.CenterPointAixs0;
            //platParam.sysRecipeParam.CenterPointAixs1 = HW.Instance.mCard.CenterPointAixs1;
            if (HW.Instance.mCard.ImageRowAxis == 0 && HW.Instance.mCard.ImageColumnAxis == 1)
            {
                platParam.sysRecipeParam.CenterPointAixs0 = HW.Instance.mCard.CenterPointAixs0;
                platParam.sysRecipeParam.CenterPointAixs1 = HW.Instance.mCard.CenterPointAixs1;
            }
            else
            {
                platParam.sysRecipeParam.CenterPointAixs0 = HW.Instance.mCard.CenterPointAixs1;
                platParam.sysRecipeParam.CenterPointAixs1 = HW.Instance.mCard.CenterPointAixs0;
            }
            platParam.sysRecipeParam.Aixs0Orientation = -(int)HW.Instance.mCard.RowAxisImageDirection;
            platParam.sysRecipeParam.Aixs1Orientation = -(int)HW.Instance.mCard.ColumnAxisImageDirection;
            platParam.sysRecipeParam.ChipRowDis = RecipeData.Instance.waferParam.ChipRowDis;
            platParam.sysRecipeParam.ChipColDis = RecipeData.Instance.waferParam.ChipColDis;
            platParam.sysRecipeParam.ChipOverLap = RecipeData.Instance.waferParam.ChipOverLap;
            platParam.sysRecipeParam.EnlargeRate = RecipeData.Instance.waferParam.EnlargeRate;
            platParam.sysRecipeParam.WaferSize = RecipeData.Instance.waferParam.WaferSize;
            if (HW.Instance.CameraM.CameraList.Count <= 0)
            {
                MessageBox.Show("相机未进行配置");
                return;
            }
            platParam.sysRecipeParam.ImageHeight = HW.Instance.CameraM.CameraList[0].config.ImageHeight;
            platParam.sysRecipeParam.ImageWidth = HW.Instance.CameraM.CameraList[0].config.ImageWidth;
            platParam.sysRecipeParam.ImageHeightMM = HW.Instance.CameraM.CameraList[0].config.ImageHeightMM;
            platParam.sysRecipeParam.ImageWidthMM = HW.Instance.CameraM.CameraList[0].config.ImageWidthMM;
            platParam.sysRecipeParam.PixelRate = HW.Instance.CameraM.CameraList[0].config.PixelRate;

            platParam.mapOriSet = HW.Instance.mMapFormatSettingOri;
            platParam.mapSpotEditSet = HW.Instance.mMapFormatSettionSpotCheck;
            string productPath = HW.Instance.RecipeParam.RecipeParamPath;
            string recipeName = HW.Instance.RecipeParam.CurrentProject;
            WaferEditor.CMapEditPlat editPlat = new WaferEditor.CMapEditPlat(productPath, recipeName, platParam);
            WaferEditor.FormWaferEditPlat formPlat = new WaferEditor.FormWaferEditPlat(editPlat);
            formPlat.ShowDialog();

            if (editPlat.mMapSpotCheck.GetSpotGroup() != null)
            {
                //把配置的抽检信息给到配方
                upLoadDataFileParam.SpotCheckLoca = editPlat.mMapSpotCheck.GetSpotGroup();
            }
            upLoadDataFileParam.SaveParam(upLoadDataFileParam, RecipeParamModel.ParamFileDir + "\\" + RecipeData.Instance.recipeBasic.RecipeModelName);

            formPlat.Dispose();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            //new SettingForm(ImageConvertCenter.ImageConvertHelper.Instance
            //    , "转码参数", loginM1.CurrentUser.PriorityLevel).ShowDialog();
            ImageConvertCenter.ImageConvertHelper.Instance.SetParam();
        }

        private void Btn_waferAlignTest_Click(object sender, EventArgs e)
        {
            ResetUiStatus();
            DataCenter.ClearData();
            //平边测试
            MC.OffLineTest(false, null, (int)InspectMode.平边检测);
        }

        private void button2_Click(object sender, EventArgs e)
        {

            RecipeCreateHelper.RecipeHelperForm Form = new RecipeCreateHelper.RecipeHelperForm(formCollector.formImageDisp,
                                                                                               formCollector.formProjectManger,
                                                                                               formCollector.FormLightControlerManager.GetLightControlForm(RecipeData.Instance.lightConfig.Name),
                                                                                               HW.Instance.mCard,
                                                                                               HW.Instance.RecipeParam,
                                                                                               formCollector.formImageDisp.GetImageList,
                                                                                               RecipeCreateHelper.WorkMode.在线模式);
            Form.Show();
        }


        private void toolStrip_MainStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void btn_OpeningWaferAlignTestForm_Click(object sender, EventArgs e)
        {
            FormWaferAlignCheck formWaferAlignCheck = new FormWaferAlignCheck(MC.GetAutoRotateObj(), RecipeData.Instance.RotateParam);
            formWaferAlignCheck.Show();
        }
        #endregion


        [System.Windows.Forms.Design.ToolStripItemDesignerAvailability(System.Windows.Forms.Design.ToolStripItemDesignerAvailability.StatusStrip)]
        public class BindableToolStripStatusLabel : ToolStripStatusLabel, IBindableComponent
        {
            private BindingContext _context = null;
            public BindingContext BindingContext
            {
                get
                {
                    if (null == _context)
                    {
                        _context = new BindingContext();
                    }

                    return _context;
                }
                set { _context = value; }
            }

            private ControlBindingsCollection _bindings;

            public ControlBindingsCollection DataBindings
            {
                get
                {
                    if (null == _bindings)
                    {
                        _bindings = new ControlBindingsCollection(this);
                    }
                    return _bindings;
                }
                set { _bindings = value; }
            }
        }

        private void btn_drawHelper_Click(object sender, EventArgs e)
        {
            ViewWindow.ImageEditorForm mImageEditorForm = new ViewWindow.ImageEditorForm();
            mImageEditorForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btn_lightMonitor_Click(object sender, EventArgs e)
        {
            if (HW.Instance.MainCameraWorkOperators.IsFontCameraContinueShot())
            {
                MessageBox.Show("正在连续取图中，请停止后再进行操作");
                return;
            }

            LightWeakDetection.CImageGrayMonitor cImageGrayMonitor = new LightWeakDetection.CImageGrayMonitor(HW.Instance.CameraM.CameraList, HW.Instance.mCard, HW.Instance.lightConfig, HW.Instance.basicParam.MachineName);

            cImageGrayMonitor.LoadParam(AppDomain.CurrentDomain.BaseDirectory + "\\Param");

            LightWeakDetection.FormImageGrayMonitor dlg = new LightWeakDetection.FormImageGrayMonitor(cImageGrayMonitor, HW.Instance.MainCameraWorkOperators);
            dlg.ShowDialog();
            cImageGrayMonitor.SaveParam(AppDomain.CurrentDomain.BaseDirectory + "\\Param");
        }

        private void btn_preScan_Click(object sender, EventArgs e)
        {
            PrescanPlat.PrescanParam param = PrescanPlat.PrescanParam.LoadParam(RecipeData.Instance.curRecipeDir);
            HW.Instance.PrescanHelper.UpdateRecipeConfig(param);
            List<PublicFuctionMeth.ScanShotPoint> shotPoint;
            double centerPointRow = HW.Instance.mCard.CenterPointAixs0;
            double centerPointColumn = HW.Instance.mCard.CenterPointAixs1;
            int RowAxisOrientation = (int)HW.Instance.mCard.RowAxisImageDirection;
            int ColAxisOrientation = (int)HW.Instance.mCard.ColumnAxisImageDirection;

            double ImageHeihtMM = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].config.ImageHeightMM;
            double ImageWidthMM = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].config.ImageWidthMM;
            double PixelRate = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.MainCameraIndex].config.PixelRate;
            RecipeData.Instance.waferParam.CalPlatScanData(HW.Instance.mCard.ScanRowFirst, PixelRate, ImageWidthMM, ImageHeihtMM, RowAxisOrientation, ColAxisOrientation, centerPointRow, centerPointColumn, out shotPoint);
            double FindWaferCameraPixelRate = -1;
            if (HW.Instance.systemParam.FindWaferCameraIndex != -1)
            {
                FindWaferCameraPixelRate = HW.Instance.CameraM.CameraList[HW.Instance.systemParam.FindWaferCameraIndex].config.PixelRate;
            }

            HW.Instance.PrescanHelper.GetPublicDeviceParam(HW.Instance.mCard.ImageRowAxis, HW.Instance.mCard.ImageColumnAxis, centerPointRow, centerPointColumn, FindWaferCameraPixelRate);
            PrescanPlat.PrescanRecipeData prescanRecipeData = new PrescanPlat.PrescanRecipeData();
            prescanRecipeData.MainRowStepMM = RecipeData.Instance.waferParam.RowScanStep;
            prescanRecipeData.MainColStepMM = RecipeData.Instance.waferParam.ColScanStep;

            prescanRecipeData.MainWidthMM = ImageWidthMM;
            prescanRecipeData.MainHeightMM = ImageWidthMM;
            prescanRecipeData.ShotPoints = shotPoint;

            HW.Instance.PrescanHelper.SetPrescanRecipeData(prescanRecipeData);

            PrescanPlat.FormPrescanPlat plat = new PrescanPlat.FormPrescanPlat(HW.Instance.PrescanHelper);
            plat.ShowDialog();
        }

        private void cbx_more_CheckedChanged(object sender, EventArgs e)
        {
            if (cbx_more.Checked)
            {
                gbx_moreFuction.Visible = true;
            }
            else
            {
                gbx_moreFuction.Visible = false;
            }
        }

        private void btn_recipeTran_Click(object sender, EventArgs e)
        {
            string recipe = string.Empty;
            foreach (string item in HW.Instance.RecipeParam.RecipeList)
            {
                VisionInspectPlat visionInspectPlat = new VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, item, InspectPlatType.正检);
                if (!visionInspectPlat.IsInitFinish(out string mes))
                {
                    recipe += item + "\r\n";
                    continue;
                }
                visionInspectPlat.SaveParam();
                visionInspectPlat.DisposeData();
            }
            foreach (string item in HW.Instance.RecipeParam.TestRecipeList)
            {
                VisionInspectPlat visionInspectPlat = new VisionInspectPlat(HW.Instance.RecipeParam.RecipeParamPath, item, InspectPlatType.正检);
                if (!visionInspectPlat.IsInitFinish(out string mes))
                {
                    recipe += item + "\r\n";
                    continue;
                }
                visionInspectPlat.SaveParam();
                visionInspectPlat.DisposeData();
            }
            if (recipe != string.Empty)
            {
                MessageBox.Show("未更新得配方:\r\n" + recipe);
            }
        }

        private void subStation_Click(object sender, EventArgs e)
        {
            if (SubInspectStation.SubStationHelper.Instance.IsInit)
            {
                SubInspectStation.SubStationHelper.Instance.SetWorkParam(HW.Instance.RecipeParam.RecipeParamPath, RecipeData.Instance.RecipeName);
                SubInspectStation.MainForm mainForm = new SubInspectStation.MainForm(SubInspectStation.SubStationHelper.Instance);
                mainForm.ShowDialog();

            }
            else
            {
                MessageBox.Show("复检台未配置好，无法启用");
            }

        }

        private void btn_aligner_Click(object sender, EventArgs e)
        {
            Aligner.Form_AlignerManager form_AlignerManager = new Aligner.Form_AlignerManager(HW.Instance.AlignerManager);

            HW.Instance.Aligner?.SetRecipeParam(RecipeData.Instance.Aligner);
            form_AlignerManager.ShowDialog();
        }

        private void btn_lensAdapterManager_Click(object sender, EventArgs e)
        {
            LenAdapterSystem.MainForm mainForm = new LenAdapterSystem.MainForm(LenAdapterSystem.LenAdapterManager.Instance);
            mainForm.Show();
        }

        private void btn_OCRStation_Click(object sender, EventArgs e)
        {
            FormOCRManage formOcrManage = new OcrNS.FormOCRManage(HW.Instance.ocrManage);
            formOcrManage.Dock = DockStyle.Fill;
            formOcrManage.Show();
            formOcrManage.UpdateForm(RecipeData.Instance.OcrManagerParam, RecipeData.Instance.lightConfig_2.lightGroupParams);
        }

        private void btn_secsGem_Click(object sender, EventArgs e)
        {
            EquipSecsNet.MianView mianView = new EquipSecsNet.MianView();
            mianView.Show();
        }
    }
}
