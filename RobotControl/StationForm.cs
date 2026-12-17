/**********************************************

      类 名 称:StationForm
      命名空间:MainFlow
      创建时间:2021/9/17 15:13:30
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using EquipSecsNet;
using LogNetD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainFlow
{
    public partial class StationForm : UserControl
    {
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;

                cp.ExStyle |= 0x02000000;

                return cp;
            }

        }
        public StationForm()
        {
            InitializeComponent();

        }

        public Station station;
        public Command command;
        private SynchronizationContext _uiContext;
        public PublicFuctionMeth.ThreadSafeBindingList<CassetteInfo> InspectCassettes;

        BindingList<string> Recipes;

        /// <summary>
        /// 启用自动化跑料测试
        /// </summary>
        public bool UseAutoRunTest { get; set; }
        /// <summary>
        /// 通过感应器判断料盒是否放好
        /// </summary>
        Func<int, int, bool> A_GetCasseExit;

        /// <summary>
        /// 获取扫码枪之后应该获取的信息
        /// </summary>
        Func<string, string, bool, int, bool, bool> A_GetCassetData;
        /// <summary>
        /// 获取扫码枪之后应该获取的信息
        /// </summary>
        Func<List<string>, string, bool, int, bool, bool> A_GetCassetsData;

        /// <summary>
        /// 设置量测点位。
        /// </summary>
        Action<string, List<string>> A_SetAlignLoca;
        /// <summary>
        /// 设置抽检点位。
        /// </summary>
        Action<string, List<string>> A_SetInspectLoca;

        Action<string, string> A_DeleteInspectedFile;

        /// <summary>
        /// 料框统合窗体
        /// </summary>
        FormCassetCol formCassetCol;

        #region 获取MesTcp连接状态
        Task task_MesState;
        Task task_EAPState;
        /// <summary>
        /// 主相机连续取图取消Token
        /// </summary>
        CancellationTokenSource canceltokenSourceMesState = new CancellationTokenSource();
        CancellationTokenSource canceltokenSourceEAPState = new CancellationTokenSource();
        public void StartMesState()
        {
            //if (task_MesState != null)
            //{
            //    task_MesState.Dispose();
            //}

            //canceltokenSourceMesState.Dispose();
            //canceltokenSourceMesState = new CancellationTokenSource();
            //task_MesState = new Task(new Action(() => MesState(canceltokenSourceMesState.Token)), canceltokenSourceMesState.Token);
            //task_MesState.Start();

            //if (task_MesState != null)
            //{
            //    task_MesState.Dispose();
            //}

            canceltokenSourceEAPState.Dispose();
            canceltokenSourceEAPState = new CancellationTokenSource();
            task_EAPState = new Task(new Action(() => EAPState(canceltokenSourceEAPState.Token)), canceltokenSourceEAPState.Token);
            task_EAPState.Start();


            //if (task_EAPState != null)
            //{
            //    task_EAPState.Dispose();
            //}
        }
        //public void EndMesState()
        //{
        //    if (canceltokenSourceMesState != null)
        //    {
        //        canceltokenSourceMesState.Cancel();
        //    }
        //    Thread.Sleep(2000);
        //}
        public void EndEAPState()
        {
            if (canceltokenSourceEAPState != null)
            {
                canceltokenSourceEAPState.Cancel();
            }
            Thread.Sleep(2000);
        }

        bool bConnectFirst = false;

        protected override void OnHandleDestroyed(EventArgs e)
        {
           // EndMesState();
            EndEAPState();
            base.OnHandleDestroyed(e);
        }
        public void MesState(CancellationToken ct)
        {
            while (true)

            {
                try
                {
                    //task取消
                    if (ct.IsCancellationRequested)
                    {
                        return;
                    }
                    bool isConnect = false;
                    List<List<bool>> tcpStates = new List<List<bool>>();
                    if (station != null)
                    {
                        if (station.F_GetMesState != null)
                        {
                            isConnect = station.F_GetMesState();
                        }
                        if (station.F_GetAllTcpState != null)
                        {
                            tcpStates = station.F_GetAllTcpState();
                            UpdateTcpShowState(tcpStates);
                        }
                    }
                    this.Invoke(new Action(() =>
                    {

                        string nn = JngSecs.m_pSecs.m_pOnCommState.ToString();
                        if (isConnect == true)
                        {
                            label_MesState.Invoke(new Action(() =>
                          {
                              label_MesState.BackColor = Color.Green;

                          }));
                        }
                        else
                        {
                            label_MesState.Invoke(new Action(() =>
                            {
                                label_MesState.BackColor = Color.Red;

                            }));
                        }
                        if (bConnectFirst == false)
                        {
                            checkBox_Mes.Checked = isConnect;
                        }

                    }));
                    Thread.Sleep(10000);
                }
                catch (Exception ex)
                {
                    Log.Error("读取厂内Mes连接状态异常");
                    Log.Exception(ex);
                }

            }
        }

        public void EAPState(CancellationToken ct)
        {
            while (true)
            {
                try
                {

                    //task取消
                    if (ct.IsCancellationRequested)
                    {
                        return;
                    }
                    this.Invoke(new Action(() =>
                    {
                        if (station.EAPState == "eCOMM_COMMUNICATING")
                        {
                            label_MesState.Invoke(new Action(() =>
                            {
                                label_MesState.BackColor = Color.Green;
                            }));
                        }
                        else
                        {
                            label_MesState.Invoke(new Action(() =>
                            {
                                label_MesState.BackColor = Color.Red;

                            }));
                        }
                    }));
                    Thread.Sleep(10000);
                }
                catch (Exception ex)
                {
                    Log.Error("读取厂内EAP连接状态异常");
                    Log.Exception(ex);
                }

            }
        }

        #endregion

        public void AttachDate(Station station, Command command, Action<string, List<string>> SetAlignLoca, Action<string, List<string>> SetInspectLoca, Func<int, int, bool> GetCassetExit, Func<string, string, bool, int, bool, bool> GetCassetData, Func<List<string>, string, bool, int, bool, bool> GetCassetsData, Action<string, string> deleteInspectFile, BindingList<string> recipes = null)
        {
            this.station = station;
            A_GetCasseExit += GetCassetExit;
            A_GetCassetData += GetCassetData;
            A_GetCassetsData += GetCassetsData;
            A_DeleteInspectedFile += deleteInspectFile;
            //station.A_InspectCassetteRemove += InspectCassRemove;
            _uiContext = SynchronizationContext.Current;
            InspectCassettes = new PublicFuctionMeth.ThreadSafeBindingList<CassetteInfo>(_uiContext);
            station.InspectCassettes = InspectCassettes;
            TabPage pageAll = new TabPage("料盒总览");
            formCassetCol = new FormCassetCol(station.caseetees, command, station, recipes, GetCassetExit, deleteInspectFile);


            formCassetCol.A_callCassetSelectChange += SelectCassetChange;
            station.A_InspectCassetChange += formCassetCol.CallInspectCassetChange;
            station.A_InspectCassetteRemove += InspectCassRemove;
            station.A_AddCassetToProcess += AddCassetToWorkProcess;

            A_SetAlignLoca += SetAlignLoca;
            A_SetInspectLoca += SetInspectLoca;
            pageAll.Controls.Add(formCassetCol);
            formCassetCol.Dock = DockStyle.Fill;
            formCassetCol.Show();
            tabControl_station.TabPages.Add(pageAll);

            Recipes = recipes;
            for (int i = 0; i < station.caseetees.Count; i++)
            {
                CassetteInfo cassette = station.caseetees[i];
                TabPage page = new TabPage(cassette.CassetName);
                tabControl_station.TabPages.Add(page);

                CassetteControl control = new CassetteControl(station, recipes, station.Param);
                control.DateGridBind(cassette);//绑定
                control.A_CallAlignSet += GetAlignSet;
                control.A_CallInspectSet += GetInspectSet;
                control.Dock = DockStyle.Fill;
                page.Controls.Add(control);
            }
            dtgv_inspectCasset.AutoGenerateColumns = false;

            dtgv_inspectCasset.DataSource = InspectCassettes;
            cbx_recipeLoca.Checked = station.Param.AllowChangeRecipe;
        }



        public void GetAlignSet(string recipeName, List<string> setValue)
        {
            if (A_SetAlignLoca != null)
            {
                A_SetAlignLoca(recipeName, setValue);
            }
        }
        public void GetInspectSet(string recipeName, List<string> setValue)
        {
            if (A_SetInspectLoca != null)
            {
                A_SetInspectLoca(recipeName, setValue);
            }
        }
        /// <summary>
        /// 通知界面选择的窗体已经变化
        /// </summary>
        /// <param name="name"></param>
        public void SelectCassetChange(string name)
        {
            this.BeginInvoke(new Action(() =>
            {
                lbl_showCasset.Text = name;
            }));
        }
        /// <summary>
        /// 检测流程检测检测料框移除
        /// </summary>
        /// <param name="page"></param>
        public void InspectCassRemove(int page)
        {
            this.BeginInvoke(new Action(() =>
            {
                if (page == -99)
                {
                    InspectCassettes.Clear();
                }
                else
                {
                    CassetteInfo cassetteInfo = InspectCassettes[page];
                    InspectCassettes.RemoveAt(page);
                    if (InspectCassettes.Count == 0)
                    {
                        if (UseAutoRunTest)
                        {
                            Task.Run(new Action(() =>
                            {
                                StartAutoRunAddCasset();
                            }));

                        }
                    }
                }
            }));
        }

        public void SetCassetColFormEnable(int mode, bool isEnable)
        {
            formCassetCol.SetFuctionEnable(mode, isEnable);
        }
        #region 控件事件

        private void button1_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                StringBuilder mes = new StringBuilder();
                bool isReady = true;
                mes.Append((tabControl_station.SelectedIndex + 1) + "号料框--\r\n");

                if (station.ShowCassette != null)
                {
                    try
                    {
                        if (!station.ShowCassette.CassetOn)
                        {
                            if (DialogResult.Yes != MessageBox.Show("感应器未识别到料框,是否继续添加进检测流程里面", "Warnning", MessageBoxButtons.YesNo))
                            {
                                return;
                            }
                        }
                        if (station.ShowCassette.mStateIO == null)
                        {
                            MessageBox.Show("未获取到料框IO配置信息,请前往料盒相关IO信息");
                            return;
                        }
                        //station.Set_IOState(station.ShowCassette.mCassetStateMes.CassetLock,true);
                        if (station.Param.SingleManager)
                        {
                            if (!station.Param.AllowChangeRecipe)
                            {
                                if (station.ShowCassette.IsScan)
                                {
                                    MessageBox.Show("改料盒已进入检测或完成检测,请清空数据后在添加");
                                    return;
                                }
                            }
                            else
                            {
                                if (!station.ShowCassette.HaveSetCassetWaferMes)
                                {
                                    station.ShowCassette.InitWafers();
                                    station.ShowCassette.CassetSize = station.ShowCassette.mStateIO.WaferSize;
                                    foreach (WaferInfo item in station.ShowCassette.Wafers)
                                    {
                                        item.WaferSize = station.ShowCassette.mStateIO.WaferSize;
                                    }
                                }
                            }
                            station.ShowCassette.OperatorID = txt_opID.Text.Trim();


                            if (station.ShowCassette.A_GetReady != null)
                            {
                                station.ShowCassette.A_GetReady(station.ShowCassette.CassetSize, "", station.ShowCassette.OperatorID);
                            }
                        }
                        else
                        {
                            if (A_DeleteInspectedFile != null)
                            {
                                A_DeleteInspectedFile(station.ShowCassette.CassetID, station.ShowCassette.WorkStation);
                            }

                            foreach (WaferInfo item in station.ShowCassette.Wafers)
                            {
                                if (item.Recipe == "")
                                {
                                    mes.Append(item.LayerNo + "层无配方\r\n");
                                    isReady = false;
                                }
                                if (item.WaferSize == 0)
                                {
                                    mes.Append(item.LayerNo + "层尺寸未设置\r\n");
                                    isReady = false;
                                }
                            }
                        }

                        if (!isReady)
                        {
                            MessageBox.Show("添加失败\r\n" + mes.ToString());
                            return;
                        }
                        else
                        {
                            //添加检测料盒
                            if (station.InspectCassettes.Count == 0 || station.InspectCassettes.ToList().Find(s => s.CassetID == station.ShowCassette.CassetID) == null)
                            {
                                station.InspectCassettes.Add(station.ShowCassette);
                                station.Set_IOState(station.ShowCassette.mCassetStateMes.CassetLock, true);
                                if (station.ShowCassette.CasseteeNo < station.caseetees.Count)
                                {
                                    formCassetCol.CallSelectCassetChange(station.ShowCassette.CasseteeNo + 1);
                                }
                                else
                                {
                                    formCassetCol.CallSelectCassetChange(1);
                                }

                            }
                            else
                            {
                                MessageBox.Show("以添加相同料框");
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("添加料框异常,请查看料盒是否放置或再重新设置!!" + ex.Message);
                    }
                }
                else
                {
                    MessageBox.Show("未选择料框");
                }
            }));

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dtgv_inspectCasset.CurrentRow != null)
            {
                CassetteInfo cassetteInfo = station.InspectCassettes[dtgv_inspectCasset.CurrentRow.Index];

                if (station.InspectCassette != null)
                {
                    if (cassetteInfo.CassetName == station.InspectCassette.CassetName)
                    {
                        MessageBox.Show("料框正在检测中，无法剔除!" + cassetteInfo.CassetName);
                        return;
                    }
                    else
                    {
                        if (DialogResult.Yes == MessageBox.Show("是否删除待检料框:" + cassetteInfo.CassetName, "tips", MessageBoxButtons.YesNo))
                        {
                            cassetteInfo.InitWafers();
                        }
                    }
                }
                else
                {
                    if (DialogResult.Yes == MessageBox.Show("是否删除待检料框:" + cassetteInfo.CassetName, "tips", MessageBoxButtons.YesNo))
                    {
                        cassetteInfo.InitWafers();
                    }

                }
                station.InspectCassettes.RemoveAt(dtgv_inspectCasset.CurrentRow.Index);
                station.Set_IOState(cassetteInfo.mCassetStateMes.CassetLock, false);

            }
        }

        public bool AddCassetToWorkProcess(CassetteInfo cassetteInfo, bool changeSelect = false)
        {
            try
            {
                bool isReady = true;
                StringBuilder mes = new StringBuilder();
                mes.Append((cassetteInfo.CasseteeNo) + "号料框--\r\n");

                if (!cassetteInfo.CassetOn)
                {
                    Log.Error("感应器未识别到料框" + cassetteInfo.CasseteeNo + "_" + cassetteInfo.WorkStation);
                    return false;
                }

                if (cassetteInfo.mStateIO == null)
                {
                    Log.Error("料框" + cassetteInfo.CasseteeNo + "未获取到料框IO配置信息,请前往料盒相关IO信息");
                    return false;
                }
                if (station.Param.SingleManager)
                {
                    if (!station.Param.AllowChangeRecipe)
                    {
                        if (cassetteInfo.IsScan)
                        {
                            Log.Error("该料盒已进入检测或完成检测,请清空数据后在添加");
                            return false;
                        }
                    }
                    else
                    {
                        if (!cassetteInfo.HaveSetCassetWaferMes)
                        {
                            cassetteInfo.InitWafers();
                            cassetteInfo.CassetSize = cassetteInfo.mStateIO.WaferSize;
                            foreach (WaferInfo item in cassetteInfo.Wafers)
                            {
                                item.WaferSize = cassetteInfo.mStateIO.WaferSize;
                            }
                        }
                    }
                    if (cassetteInfo.OperatorID == "")
                    {
                        cassetteInfo.OperatorID = txt_opID.Text.Trim();
                    }
                    if (cassetteInfo.A_GetReady != null)
                    {
                        cassetteInfo.A_GetReady(cassetteInfo.CassetSize, "", cassetteInfo.OperatorID);
                    }
                }
                else
                {
                    if (A_DeleteInspectedFile != null)
                    {
                        A_DeleteInspectedFile(cassetteInfo.CassetID, cassetteInfo.WorkStation);
                    }

                    foreach (WaferInfo item in cassetteInfo.Wafers)
                    {
                        if (item.Recipe == "")
                        {
                            mes.Append(item.LayerNo + "层无配方\r\n");
                            isReady = false;
                        }
                        if (item.WaferSize == 0)
                        {
                            mes.Append(item.LayerNo + "层尺寸未设置\r\n");
                            isReady = false;
                        }
                    }
                }

                if (!isReady)
                {
                    Log.Error("料框" + cassetteInfo.CasseteeNo + "添加失败\r\n" + mes.ToString());
                    return false;
                }
                else
                {
                    //添加检测料盒
                    if (station.InspectCassettes.Count == 0 || station.InspectCassettes.ToList().Find(s => s.CassetID == cassetteInfo.CassetID) == null)
                    {
                        //station.InspectCassettes.Add(station.ShowCassette);
                        station.InspectCassettes.Add(cassetteInfo);
                        if (cassetteInfo.CasseteeNo < station.caseetees.Count)
                        {
                            formCassetCol.CallSelectCassetChange(cassetteInfo.CasseteeNo + 1);
                        }
                        else
                        {
                            formCassetCol.CallSelectCassetChange(1);
                        }
                        Log.Info("以添加料框" + cassetteInfo.CasseteeNo + "||" + cassetteInfo.CassetID + "||" + cassetteInfo.CassetSize);
                        return true;
                    }
                    else
                    {
                        Log.Error("以添加相同料框" + cassetteInfo.CasseteeNo);
                        return false;
                    }

                }
            }
            catch (Exception ex)
            {
                Log.Error("添加料框" + cassetteInfo.CasseteeNo + "||" + cassetteInfo.CassetID + "||" + cassetteInfo.CassetSize + "||出现异常" + ex.Message);
                return false;
            }
        }

        private void tabControl_station_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (station != null && tabControl_station.SelectedIndex != -1 && tabControl_station.SelectedIndex < station.caseetees.Count + 1)
            {
                if (tabControl_station.SelectedIndex > 0)
                {
                    formCassetCol.CallSelectCassetChange(tabControl_station.SelectedIndex);
                }

            }
        }

        bool isLoadingData = false;
        private void btn_loadCassetFile_Click(object sender, EventArgs e)
        {
            if (station.Param.SingleManager)
            {
                this.BeginInvoke(new Action(() =>
                {
                    button1_Click(null, null);
                    txt_cassetID.Text = string.Empty;
                    lbx_cassetIDs.Items.Clear();
                    Log.Info("获取批号文件成功");
                }));
            }
            else
            {
                if (A_GetCassetData != null)
                {
                    if (txt_opID.Text.Trim() == string.Empty)
                    {
                        MessageBox.Show("未输入操作员ID,无法添加");
                        return;
                    }

                    int CassetNo = 0;
                    string cassetID = "DefaultCasset";
                    if (station.ShowCassette != null)
                    {
                        CassetNo = station.ShowCassette.CasseteeNo;
                    }
                    if (!ckb_muiltAdd.Checked)
                    {
                        cassetID = txt_cassetID.Text;
                    }
                    else
                    {
                        List<string> cassetIDs = lbx_cassetIDs.Items.Cast<string>().ToList();
                        foreach (string item in cassetIDs)
                        {
                            List<string> findIds = cassetIDs.FindAll(s => s == item);
                            if (findIds.Count > 1)
                            {
                                MessageBox.Show("存在相同批次");
                                return;
                            }
                        }
                        if (lbx_cassetIDs.Items.Count > 0)
                        {
                            cassetID = lbx_cassetIDs.Items[0].ToString();
                        }
                    }
                    //判断料盒是否在待检料框内
                    CassetteInfo cassetteInfo = station.InspectCassettes.FirstOrDefault(s => s.CasseteeNo == CassetNo || s.CassetID == cassetID || s.LotIDs.Find(m => m == cassetID) != null);
                    if (cassetteInfo != null)
                    {
                        Log.Debug("当前料盒已在待检测料框内,不允许添加:" + cassetID);
                        MessageBox.Show("当前料盒已在待检测料框内,不允许添加:" + cassetID);
                        return;
                    }

                    if (isLoadingData)
                    {
                        if (DialogResult.No == MessageBox.Show("当前料盒正在获取批号信息,是否继续获取", "提示", MessageBoxButtons.YesNo))
                        {
                            Log.Debug("当前料盒正在获取批号信息,手动确认退出,料盒:" + CassetNo);
                            return;
                        }
                        Log.Debug("正常获取上批次数据中,手动确认继续获取批号,料盒:" + CassetNo);
                    }

                    Task<bool> task_getMes;
                    try
                    {
                        if (!ckb_muiltAdd.Checked)
                        {
                            if (txt_cassetID.Text.Trim() == string.Empty)
                            {
                                MessageBox.Show("扫码信息为空");
                                isLoadingData = false;
                                return;
                            }
                            int index = station.ShowCassette.CasseteeNo;

                            isLoadingData = true;
                            task_getMes = Task<bool>.Run(new Func<bool>(() =>
                            {
                                try
                                {
                                    if (A_GetCassetData(txt_cassetID.Text.Trim(), txt_opID.Text.Trim(), false, index, cbx_inverse.Checked))
                                    {
                                        return true;
                                    }
                                    else
                                    {
                                        return false;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Log.Error("获取批号" + txt_cassetID.Text.ToString() + "出现异常失败");
                                    return false;
                                }
                            }));
                        }
                        else
                        {
                            if (lbx_cassetIDs.Items.Count == 0)
                            {
                                MessageBox.Show("扫码信息为空");
                                isLoadingData = false;
                                return;
                            }
                            int index = station.ShowCassette.CasseteeNo;
                            task_getMes = Task<bool>.Run(new Func<bool>(() =>
                            {
                                try
                                {
                                    List<string> cassetsData = new List<string>();
                                    for (int i = 0; i < lbx_cassetIDs.Items.Count; i++)
                                    {
                                        cassetsData.Add(lbx_cassetIDs.Items[i].ToString());
                                    }
                                    if (A_GetCassetsData(cassetsData, txt_opID.Text.Trim(), false, index, cbx_inverse.Checked))
                                    {
                                        return true;
                                    }
                                    else
                                    {
                                        return false;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Log.Error("获取批号" + txt_cassetID.Text.ToString() + "出现异常失败");
                                    return false;
                                }
                            }));
                        }


                        Task.Run(new Action(() =>
                        {

                            Thread.Sleep(100);
                            while (!task_getMes.IsCompleted)
                            {
                                Log.Debug("获取批号" + txt_cassetID.Text.ToString() + "文件中。。。。");
                                Thread.Sleep(5000);
                            }
                            if (!task_getMes.IsFaulted)
                            {
                                if (task_getMes.Result)
                                {
                                    this.BeginInvoke(new Action(() =>
                                    {
                                        button1_Click(null, null);
                                        txt_cassetID.Text = string.Empty;
                                        lbx_cassetIDs.Items.Clear();
                                        Log.Info("获取批号文件成功");
                                        isLoadingData = false;
                                    }));

                                }
                                else
                                {
                                    Log.Info("获取" + txt_cassetID.Text.ToString() + "批号文件失败");
                                    isLoadingData = false;
                                }

                            }
                            else
                            {
                                Log.Info("获取批号文件过程异常。。。。");
                                isLoadingData = false;
                            }
                        }));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("扫码后调取数据异常" + ex.ToString());
                    }
                }
            }
        }


        private void StationForm_Paint(object sender, PaintEventArgs e)
        {
            txt_cassetID.Select();
            txt_cassetID.Focus();
        }

        private void StationForm_Load(object sender, EventArgs e)
        {
            tabControl_station.SelectedIndex = -1;
            tabControl_station.SelectedIndex = 0;

            StartMesState();
        }


        private void lbl_showCasset_TextChanged(object sender, EventArgs e)
        {
            txt_cassetID.Select();
            txt_cassetID.Focus();
        }
        #endregion

        private void txt_cassetID_TextChanged(object sender, EventArgs e)
        {
            //if (A_GetCassetData != null)
            //{
            //    if (txt_cassetID.Text.Trim() != string.Empty)
            //    {
            //        if (A_GetCassetData(txt_cassetID.Text.Trim()))
            //        {
            //            button1_Click(null, null);
            //        }
            //    }
            //    txt_cassetID.Text = string.Empty;
            //}
        }
        bool isGetKey = false;
        private void txt_cassetID_KeyDown(object sender, KeyEventArgs e)
        {
            if (isGetKey)
            {
                return;
            }
            isGetKey = true;
            if (e.KeyCode == Keys.Enter)
            {
                #region
                //if (A_GetCassetData != null)
                //{
                //    if (txt_cassetID.Text.Trim() == string.Empty)
                //    {
                //        MessageBox.Show("扫码信息为空");
                //    }
                //    Task<bool> task_getMes = Task<bool>.Run(new Func<bool>(() =>
                //    {
                //        if (A_GetCassetData(txt_cassetID.Text.Trim()))
                //        {
                //             return true;
                //        }
                //        else
                //        {
                //            return false;
                //        }

                //     }));

                //    Task.Run(new Action(() =>
                //    {
                //        Thread.Sleep(100);
                //        while (!task_getMes.IsCompleted)
                //        {
                //            Log.Info("获取批号文件中。。。。");
                //            Thread.Sleep(5000);
                //        }
                //        if (!task_getMes.IsFaulted)
                //        {
                //            if (task_getMes.Result)
                //            {
                //                this.BeginInvoke(new Action(() =>
                //                {
                //                    button1_Click(null, null);
                //                    txt_cassetID.Text = string.Empty;
                //                    Log.Info("获取批号文件成功");
                //                }));

                //            }
                //            else 
                //            {
                //                Log.Info("获取批号文件失败");
                //            }

                //        }
                //        else
                //        {
                //            Log.Info("获取批号文件过程异常。。。。");
                //        }
                //    }));

                //}
                #endregion
                if (ckb_muiltAdd.Checked)
                {
                    lbx_cassetIDs.Items.Add(txt_cassetID.Text.Trim());
                    txt_cassetID.Text = string.Empty;
                }
                else
                {
                    btn_loadCassetFile_Click(null, null);
                }

            }
            isGetKey = false;
        }

        private void StartAutoRunAddCasset()
        {
            if (station.InspectCassettes.Count == 0)
            {
                Thread.Sleep(Convert.ToInt32(nud_delayTime.Value) * 1000);
                if (textBox2.Text.Trim() == string.Empty)
                {
                    MessageBox.Show("料框需添加");
                    return;
                }
                string casset = textBox2.Text;
                string[] cassetIndex = casset.Split(',');
                List<string> listCassetIndex = new List<string>();
                foreach (var item in cassetIndex)
                {
                    listCassetIndex.Add(item);
                }
                if (!station.Param.SingleManager)
                {
                    if (A_GetCassetData != null)
                    {
                        if (txt_batchFile.Text.Trim() == string.Empty)
                        {
                            MessageBox.Show("测试批号文件名不能为空");
                            return;
                        }

                        foreach (string item in listCassetIndex)
                        {
                            Task<bool> task_getMes = Task<bool>.Run(new Func<bool>(() =>
                            {
                                if (A_GetCassetData(txt_batchFile.Text.Trim() + item, txt_opID.Text.Trim(), true, Convert.ToInt32(item), cbx_inverse.Checked))
                                {
                                    return true;
                                }
                                else
                                {
                                    return false;
                                }

                            }));

                            Task.Run(new Action(() =>
                            {
                                Thread.Sleep(100);
                                while (!task_getMes.IsCompleted)
                                {
                                    Log.Info("获取批号文件中。。。。");
                                    Thread.Sleep(5000);
                                }
                                if (!task_getMes.IsFaulted)
                                {
                                    if (task_getMes.Result)
                                    {
                                        this.BeginInvoke(new Action(() =>
                                        {
                                            button1_Click(null, null);
                                            txt_cassetID.Text = string.Empty;
                                            Log.Info("获取批号文件成功");
                                        }));

                                    }
                                    else
                                    {
                                        Log.Info("获取批号文件失败");
                                    }

                                }
                                else
                                {
                                    Log.Info("获取批号文件过程异常。。。。");
                                }
                            }));
                        }
                    }
                }
                else
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        foreach (string item in listCassetIndex)
                        {
                            int index = Convert.ToInt32(item);
                            station.ShowCassette = station.caseetees.Find(s => s.CasseteeNo == index);
                            button1_Click(null, null);
                            txt_cassetID.Text = string.Empty;
                            Log.Info("获取批号文件成功");
                            Thread.Sleep(1000);
                        }

                    }));
                }
            }
        }

        private void cbx_useAutoRunTest_CheckedChanged(object sender, EventArgs e)
        {
            if (cbx_useAutoRunTest.Checked)
            {
                UseAutoRunTest = true;
            }
            else
            {
                UseAutoRunTest = false;
            }

        }


        private void UpdateTcpShowState(List<List<bool>> states)
        {
            try
            {
                this.Invoke(new Action(() =>
                {
                    for (int i = 0; i < states.Count; i++)
                    {
                        if (states[i] != null)
                        {
                            switch (i)
                            {
                                case 0:
                                    for (int j = 0; j < states[i].Count; j++)
                                    {
                                        switch (j)
                                        {
                                            case 0:
                                                label_1.BackColor = states[i][j] == true ? Color.Green : Color.Red;
                                                break;
                                            case 1:
                                                label_2.BackColor = states[i][j] == true ? Color.Green : Color.Red;
                                                break;
                                            case 2:
                                                label_3.BackColor = states[i][j] == true ? Color.Green : Color.Red;
                                                break;
                                            case 3:
                                                label_4.BackColor = states[i][j] == true ? Color.Green : Color.Red;
                                                break;
                                            case 4:
                                                label_5.BackColor = states[i][j] == true ? Color.Green : Color.Red;
                                                break;
                                            case 5:
                                                label_6.BackColor = states[i][j] == true ? Color.Green : Color.Red;
                                                break;
                                            case 6:
                                                label_7.BackColor = states[i][j] == true ? Color.Green : Color.Red;
                                                break;
                                            case 7:
                                                label_8.BackColor = states[i][j] == true ? Color.Green : Color.Red;
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                    break;
                                case 1:
                                    for (int j = 0; j < states[i].Count; j++)
                                    {
                                        switch (j)
                                        {
                                            case 0:
                                                label_OutLine.BackColor = states[i][j] == true ? Color.Green : Color.Red;
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                    break;
                                case 2:
                                    for (int j = 0; j < states[i].Count; j++)
                                    {
                                        switch (j)
                                        {
                                            case 0:
                                                label_Robot.BackColor = states[i][j] == true ? Color.Green : Color.Red;
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }));
            }
            catch (Exception ex)
            {

            }
        }
        private void txt_opID_TextChanged(object sender, EventArgs e)
        {

        }

        private void ckb_muiltAdd_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_muiltAdd.Checked)
            {
                lbx_cassetIDs.Visible = true;
                btn_add.Visible = true;
                btn_remove.Visible = true;
            }
            else
            {
                lbx_cassetIDs.Visible = false;
                btn_add.Visible = false;
                btn_remove.Visible = false;
            }
        }


        private void btn_remove_Click(object sender, EventArgs e)
        {
            int index = lbx_cassetIDs.SelectedIndex;
            if (index != -1)
            {
                lbx_cassetIDs.Items.RemoveAt(index);
            }
            else
            {
                Log.Info("未选择移除项");
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (txt_cassetID.Text.Trim() == string.Empty)
            {
                MessageBox.Show("扫码信息为空");
                return;
            }
            else
            {
                lbx_cassetIDs.Items.Add(txt_cassetID.Text.Trim());
            }
        }

        private void CheckBox_Mes_CheckedChanged(object sender, EventArgs e)
        {
            bool isCheck = checkBox_Mes.Checked;
            if (station.A_SetDataFromMes != null)
            {
                station.A_SetDataFromMes(isCheck);
            }
        }

        private void cbx_recipeLoca_CheckedChanged(object sender, EventArgs e)
        {
            station.Param.AllowChangeRecipe = cbx_recipeLoca.Checked;
        }
    }
}
