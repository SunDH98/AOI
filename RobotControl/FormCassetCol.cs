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
    public partial class FormCassetCol : UserControl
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
        public FormCassetCol(List<CassetteInfo> cassetteInfos, Command command, Station station, BindingList<string> recipes, Func<int, int, bool> GetCassetExit, Action<string, string> deleteInspectFile)
        {
            InitializeComponent();
            SetStyle(ControlStyles.AllPaintingInWmPaint, true); //禁止擦除背景
            SetStyle(ControlStyles.DoubleBuffer, true);         //双缓冲
            this.cassetteInfos = cassetteInfos;
            this.command = command;
            this.station = station;
            cbx_recipes.DataSource = recipes;
            lbx_useRecipe.DataSource = recipes;
            Recipes = recipes;
            cbx_waferSize.SelectedIndex = 0;
            A_GetCasseExit += GetCassetExit;
            A_DeleteInspectedFile += deleteInspectFile;
            cbx_stationType.DataSource = station.Param.StandardStations;
            station.InspectCassettes.ListChanged += InspectCassettes_ListChanged;

        }

        private void InspectCassettes_ListChanged(object sender, ListChangedEventArgs e)
        {
            switch (e.ListChangedType)
            {
                case ListChangedType.Reset:
                    {
                        if (station.InspectCassettes.Count == 0)
                        {
                            if (cbx_useAutoRunTest.Checked)
                            {
                                Task.Run(new Action(() =>
                                {
                                    StartAutoRunAddCasset();
                                }));

                            }
                        }
                    }
                    break;
                case ListChangedType.ItemAdded:
                    break;
                case ListChangedType.ItemDeleted:
                    {
                        if (station.InspectCassettes.Count == 0)
                        {
                            if (cbx_useAutoRunTest.Checked)
                            {
                                Task.Run(new Action(() =>
                                {
                                    StartAutoRunAddCasset();
                                }));

                            }
                        }
                    }
                    break;
                case ListChangedType.ItemMoved:
                    break;
                case ListChangedType.ItemChanged:
                    break;
                case ListChangedType.PropertyDescriptorAdded:
                    break;
                case ListChangedType.PropertyDescriptorDeleted:
                    break;
                case ListChangedType.PropertyDescriptorChanged:
                    break;
                default:
                    break;
            }
        }

        List<CassetteInfo> cassetteInfos;

        /// <summary>
        /// 通过感应器判断料盒是否放好
        /// </summary>
        Func<int, int, bool> A_GetCasseExit;
        /// <summary>
        /// 删除已检过数据
        /// </summary>
        Action<string, string> A_DeleteInspectedFile;
        /// <summary>
        /// 通知外部窗体料盒选择变化
        /// </summary>
        public Action<string> A_callCassetSelectChange;
        /// <summary>
        /// 统合窗体通知清空窗体选择
        /// </summary>
        Action<int> A_clearSelect;
        /// <summary>
        /// 设置展示窗体,用于加载配方后切换下一个
        /// </summary>
        Action<int> A_SetSelect;
        /// <summary>
        /// 机器手控制对象
        /// </summary>
        Command command;
        /// <summary>
        /// 工站对象
        /// </summary>
        Station station;
        BindingList<string> Recipes;
        List<CheckBox> casssetSelectBoxs = new List<CheckBox>();
        void Init()
        {
            int cassetNum = cassetteInfos.Count;
            int width = tblp_cassets.Width;
            this.tblp_cassets.ColumnCount = cassetNum;
            float percent = 100 / cassetNum;
            this.tblp_cassets.ColumnStyles.Clear();
            for (int i = 0; i < cassetNum; i++)
            {
                this.tblp_cassets.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, percent));
            }

            for (int i = 0; i < cassetteInfos.Count; i++)
            {
                CassetUI cassetUI = new CassetUI(cassetteInfos[i], command.TakeWaferProcess, command.PutWaferProcess, CallSelectCassetChange);
                A_clearSelect += cassetUI.clearSeleection;
                A_SetSelect += cassetUI.SetSeleection;
                cassetUI.Dock = DockStyle.Fill;
                cassetUI.Show();
                this.tblp_cassets.Controls.Add(cassetUI, i, 0);

                CheckBox checkBox = new CheckBox();
                checkBox.Text = cassetteInfos[i].CassetName;
                checkBox.Location = new Point(10, 30 + i * 40);
                casssetSelectBoxs.Add(checkBox);
                gbx_cassets.Controls.Add(checkBox);
            }

            splitContainer1.SplitterDistance = splitContainer1.Height - (splitContainer1.Height / 3);
        }

        private void StartAutoRunAddCasset()
        {
            if (station.InspectCassettes.Count == 0)
            {
                Thread.Sleep(Convert.ToInt32(nud_delayTime.Value) * 1000);
                IEnumerable<CheckBox> checkBoxes = casssetSelectBoxs.Where(s => s.Checked == true);
                string mes = "";
                if (checkBoxes.Count() > 0)
                {
                    foreach (var item in checkBoxes)
                    {
                        bool isReady = true;
                        if (station.InspectCassette != null && station.InspectCassette.CassetName == item.Text)
                        {
                            MessageBox.Show(item.Text + "已进行工作中,不允许重新设置信息");
                            continue;
                        }

                        CassetteInfo cassetteInfo = station.GetCasset(item.Text);
                        if (cassetteInfo != null)
                        {
                            cassetteInfo.SetCassetInfo(txt_recipe.Text.Trim(), txt_cassetID.Text.Trim(), new List<string>() { txt_cassetID.Text.Trim() }, cbx_stationType.Text, Convert.ToInt16(cbx_waferSize.SelectedItem.ToString()), cbx_CryEro.Checked);


                            if (!station.Param.AllowChangeRecipe)
                            {
                                if (cassetteInfo.IsScan)
                                {
                                    MessageBox.Show("改料盒已进入检测或完成检测,请清空数据后在添加");
                                    return;
                                }
                            }
                            else
                            {
                                cassetteInfo.InitWafers();
                                cassetteInfo.CassetSize = 4;
                                foreach (WaferInfo wafer in cassetteInfo.Wafers)
                                {
                                    wafer.IsInspect = true;
                                    if (wafer.Recipe == "")
                                    {
                                        wafer.Recipe = "WaitRecipe";
                                    }
                                    if (wafer.WaferSize == 0)
                                    {
                                        wafer.WaferSize = 4;
                                    }
                                }
                            }

                            //判断感应开关
                            if (A_GetCasseExit != null)
                            {
                                if (A_GetCasseExit(cassetteInfo.CasseteeNo, cassetteInfo.CassetSize))
                                {
                                    //添加检测料盒
                                    if (station.InspectCassettes.Count == 0 || station.InspectCassettes.ToList().Find(s => s.CassetName == cassetteInfo.CassetName) == null)
                                    {
                                        station.AddInspectCasset(cassetteInfo);
                                    }
                                    else
                                    {
                                        MessageBox.Show("以添加相同料框");
                                    }
                                }
                                else
                                {
                                    if (DialogResult.Yes == MessageBox.Show("感应器未识别到料框,是否继续添加进检测流程里面", "Warnning", MessageBoxButtons.YesNo))
                                    {
                                        //添加检测料盒
                                        if (station.InspectCassettes.Count == 0 || station.InspectCassettes.ToList().Find(s => s.CassetName == station.ShowCassette.CassetName) == null)
                                        {
                                            station.AddInspectCasset(station.ShowCassette);
                                        }
                                        else
                                        {
                                            MessageBox.Show("以添加相同料框");
                                        }
                                    }
                                }

                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("未选中需加入料框！！");
                }

            }
        }

        /// <summary>
        /// 通知显示展示的料框已经改变
        /// </summary>
        /// <param name="i"></param>
        public void CallSelectCassetChange(int i)
        {
            if (station != null)
            {
                if (station.InspectCassette != null && station.InspectCassette.CasseteeNo == i)
                {
                    return;
                }
                station.ShowCassette = cassetteInfos.Find(s => s.CasseteeNo.Equals(i));
            }
            if (A_clearSelect != null)
            {
                A_clearSelect(i);
            }
            if (A_callCassetSelectChange != null)
            {
                A_callCassetSelectChange(station.ShowCassette.CassetName);
            }
        }
        /// <summary>
        /// 通知显示展示的料框已经改变
        /// </summary>
        /// <param name="i"></param>
        public void SetShowCasset(int i)
        {
            if (station != null)
            {
                station.ShowCassette = cassetteInfos.Find(s => s.CasseteeNo.Equals(i));
            }
            if (A_SetSelect != null)
            {
                A_SetSelect(i);
            }
            if (A_callCassetSelectChange != null)
            {
                A_callCassetSelectChange(station.ShowCassette.CassetName);
            }
        }
        public void SetFuctionEnable(int mode, bool use)
        {
            for (int i = 0; i < tblp_cassets.Controls.Count; i++)
            {
                if (tblp_cassets.Controls[i] is CassetUI)
                {
                    CassetUI cassetUI = (CassetUI)tblp_cassets.Controls[i];
                    cassetUI.SetFuctionEnable(use);
                }
            }


            if (mode == 1)//机台暂停
            {
                gbx_baseOpera.Enabled = true;
                gbx_outLineOpera.Enabled = false;
            }
            else if (mode == 2)//机台启动
            {
                gbx_baseOpera.Enabled = false;
                gbx_outLineOpera.Enabled = false;
            }
            else if (mode == 3)//机台停止
            {
                gbx_baseOpera.Enabled = true;
                gbx_outLineOpera.Enabled = false;
            }
            else if (mode == 4)//机台停止
            {
                gbx_baseOpera.Enabled = true;
                gbx_outLineOpera.Enabled = true;
            }
            else
            {
                gbx_fuction.Enabled = use;
            }
        }

        /// <summary>
        /// 通知检测料框已经改变
        /// </summary>
        /// <param name="cassetName"></param>
        public void CallInspectCassetChange(string cassetName)
        {
            for (int i = 0; i < tblp_cassets.Controls.Count; i++)
            {
                if (tblp_cassets.Controls[i] is CassetUI)
                {
                    CassetUI cassetUI = (CassetUI)tblp_cassets.Controls[i];
                    if (cassetUI.CassetName == cassetName)
                    {
                        cassetUI.IsInspectCasset(true);
                    }
                    else if (cassetName == "")
                    {
                        cassetUI.IsInspectCasset(false);
                    }
                    else
                    {
                        cassetUI.IsInspectCasset(false);
                    }
                }
            }
        }


        //private void tblp_cassets_Resize(object sender, EventArgs e)
        //{
        //    //int cassetNum = cassetteInfos.Count;
        //    //int width = tblp_cassets.Width;
        //    //this.tblp_cassets.ColumnCount = cassetNum;

        //    //for (int i = 0; i < cassetNum; i++)
        //    //{
        //    //    this.tblp_cassets.ColumnStyles[i].Width = width / cassetNum;
        //    //}

        //}

        private void FormCassetCol_Load(object sender, EventArgs e)
        {
            Init();
            //this.tblp_cassets.Resize += new System.EventHandler(this.tblp_cassets_Resize);
        }

        private void btn_clearSelect_Click(object sender, EventArgs e)
        {
            if (A_clearSelect != null)
            {
                A_clearSelect(0);
            }
        }

        private void btn_putWafer_Click(object sender, EventArgs e)
        {
            if (station.Param.IsChangeRobotRecipe)
            {
                if (!ChangeRobotRecipe())
                {
                    return;
                }
            }
            command.PutWaferProcess(Convert.ToInt16(nud_cassetNo.Value), Convert.ToInt16(nud_layNo.Value), (int)ManualRobotMode.放片, Convert.ToInt16(cbx_waferSize.SelectedItem.ToString()));
        }

        private void btn_take_Align_plat_Click(object sender, EventArgs e)
        {
            if (station.Param.IsChangeRobotRecipe)
            {
                if (!ChangeRobotRecipe())
                {
                    return;
                }
            }
            command.TakeWaferProcess(Convert.ToInt16(nud_cassetNo.Value), Convert.ToInt16(nud_layNo.Value), (int)ManualRobotMode.取片_寻边_载台, Convert.ToInt16(cbx_waferSize.SelectedItem.ToString()));
        }

        private void btn_take_Align_OCR_Click(object sender, EventArgs e)
        {
            if (station.Param.IsChangeRobotRecipe)
            {
                if (!ChangeRobotRecipe())
                {
                    return;
                }
            }
            command.TakeWaferProcess(Convert.ToInt16(nud_cassetNo.Value), Convert.ToInt16(nud_layNo.Value), (int)ManualRobotMode.取片_寻边_OCR, Convert.ToInt16(cbx_waferSize.SelectedItem.ToString()));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (cbx_InspectProType.SelectedIndex != -1)
            {
                if (station.Param.IsChangeRobotRecipe)
                {
                    if (!ChangeRobotRecipe())
                    {
                        return;
                    }
                }
                CassetteInfo cassetteInfo = cassetteInfos.Find(s => s.CasseteeNo.Equals(Convert.ToInt16(nud_cassetNo.Value)));
                if (cassetteInfo != null)
                {
                    WaferInfo waferInfo = cassetteInfo.Wafers.FirstOrDefault(s => s.LayerNo.Equals(Convert.ToInt16(nud_layNo.Value)));
                    if (waferInfo != null)
                    {
                        if (cbx_waferSize.SelectedIndex == -1 || cbx_recipes.SelectedIndex == -1)
                        {
                            MessageBox.Show("未设置配方或尺寸，无法检测");
                            return;
                        }
                        waferInfo.Recipe = cbx_recipes.SelectedItem.ToString();
                        waferInfo.WaferSize = Convert.ToInt16(cbx_waferSize.SelectedItem.ToString());
                        Task<bool> task = command.InspectReadyProcess(Convert.ToInt16(nud_cassetNo.Value), Convert.ToInt16(nud_layNo.Value), (int)ManualRobotMode.取片_寻边_OCR_载台, waferInfo);
                        while (!task.IsCompleted)
                        {
                            Thread.Sleep(100);
                        }
                        if (!task.IsFaulted)
                        {
                            if (task.Result)
                            {
                                command.InspectProcess(false, waferInfo, cbx_InspectProType.SelectedIndex + 1);
                                gbx_fuction.Enabled = false;
                                if (command.F_InspectFinish != null)
                                {
                                    Task.Run(new Action(() =>
                                    {
                                        while (!command.F_InspectFinish())
                                        {
                                            Thread.Sleep(1000);
                                        }
                                        int mode = 0;
                                        int waferSize = 4;
                                        this.BeginInvoke(new Action(() =>
                                        {
                                            gbx_fuction.Enabled = true;
                                            mode = cbx_InspectProType.SelectedIndex;
                                            waferSize = Convert.ToInt16(cbx_waferSize.SelectedItem.ToString());
                                        }));
                                        Thread.Sleep(1000);
                                        if (mode + 1 == 1)//原始Map模式不把片取走
                                        {

                                        }
                                        else
                                        {
                                            command.PutWaferProcess(Convert.ToInt16(nud_cassetNo.Value), Convert.ToInt16(nud_layNo.Value), (int)ManualRobotMode.放片, waferSize);
                                        }
                                    }));
                                }

                            }

                        }
                    }
                    else
                    {
                        MessageBox.Show("找不到对应料层的料片");
                    }
                }
            }
            else
            {
                MessageBox.Show("未选择检测模式");
            }

        }

        private void btn_findLine_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new Action(() =>
            {
                command.FindLineProcess();
            }));
        }

        private async void btn_clearRobotError_Click(object sender, EventArgs e)
        {
            List<string> strs = await command.SendCmdAsynch(string.Format("#CLR"));
        }

        private void CheckBox_RobotRecipe_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_RobotRecipe.Checked == true)
            {
                groupBox_RobotRecipe.Enabled = true;
            }
        }

        private void Btn_ChangeRobotRecipe_Click(object sender, EventArgs e)
        {
            Task<bool> taskState = command.ChangeRobotRecipes(textBox_CurRoboteRecipe.Text);
            if (taskState.Result == true)
            {
                MessageBox.Show("切换机械手配方成功");
            }
        }

        private void Btn_GetCurRobotRecipes_Click(object sender, EventArgs e)
        {
            string CurRobotRecipes = "-1";
            textBox_CurRoboteRecipe.Text = "";
            command.GetCurRobotRecipes(ref CurRobotRecipes);
            //超时设置
            int num = 0;
            while (num < 6)
            {
                if (CurRobotRecipes != "-1")
                {
                    //nud_RobotRecipes.Value = int.Parse(CurRobotRecipes);
                    textBox_CurRoboteRecipe.Text = CurRobotRecipes;
                    break;
                }
                num++;
                Thread.Sleep(500);
            }
            if (num >= 6)
            {
                MessageBox.Show("获取机械手当前配方超时");
            }
        }

        private void Button_GetRobotRecipeList_Click(object sender, EventArgs e)
        {
            MessageBox.Show("待实现");
        }

        private void Button_TestMapping_Click(object sender, EventArgs e)
        {
            textBox_MappingTest.Text = "";
            string strMappingRst = string.Empty;
            command.MappingProcess(Convert.ToInt16(nud_cassetNo.Value), ref strMappingRst);
            if (strMappingRst != string.Empty)
            {
                string rst = "";
                char[] chRst = strMappingRst.ToArray();
                foreach (char item in chRst)
                {
                    rst += item + ",";
                }
                textBox_MappingTest.Text = rst;
            }
            //CassetteInfo cassetteInfo = cassetteInfos.Find(s => s.CasseteeNo.Equals(Convert.ToInt16(nud_cassetNo.Value)));



        }


        public bool ChangeRobotRecipe()
        {
            string CurRobotRecipes = "-1";
            textBox_CurRoboteRecipe.Text = "";
            command.GetCurRobotRecipes(ref CurRobotRecipes);
            if (CurRobotRecipes == "-1")
            {
                Log.Error("获取机器手配方失败");
                return false;
            }

            if (cassetteInfos[Convert.ToInt16(nud_cassetNo.Value) - 1].Wafers[Convert.ToInt16(nud_layNo.Value) - 1].Recipe != "")
            {
                string[] RobotRecipe;
                if (command.F_GetRecipeDataRobot != null)
                {
                    RobotRecipe = command.F_GetRecipeDataRobot(cassetteInfos[Convert.ToInt16(nud_cassetNo.Value) - 1].Wafers[Convert.ToInt16(nud_layNo.Value) - 1].Recipe);
                    if (RobotRecipe[0] != CurRobotRecipes)
                    {
                        if (DialogResult.Yes != MessageBox.Show("当前手臂配方:" + CurRobotRecipes + "与档案配方:" + RobotRecipe + "不一致,是否进行切换??", "tips", MessageBoxButtons.YesNo))
                        {
                            Task<bool> taskState = command.ChangeRobotRecipes(RobotRecipe[0]);
                            if (taskState.Result == true)
                            {
                                Log.Info("切换机械手配方成功");
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                        else
                        {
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
                    return false;
                }
            }
            else
            {

                string IOstate = cassetteInfos[Convert.ToInt16(nud_cassetNo.Value) - 1].CassetIOstate;


                int waferSize = 0;
                bool flag = true;
                switch (cbx_waferSize.Text)
                {
                    case "4":
                        if (IOstate != "4寸料盒")
                            flag = false;
                        waferSize = 1;
                        break;
                    case "6":
                        waferSize = 2;
                        if (IOstate != "6寸料盒")
                            flag = false;
                        break;
                    default:
                        break;
                }
                if (!flag)
                {
                    MessageBox.Show("当前料盒尺寸设置与感应器状态不一致 料盒设置尺寸:" + cbx_waferSize.Text + ",感应器状态：" + IOstate, "tips", MessageBoxButtons.OK);
                    return false;
                }
                string RobotRecipe = "";
                switch (CurRobotRecipes)
                {
                    case "1":
                        RobotRecipe = "4 寸";
                        break;
                    case "2":
                        RobotRecipe = "6 寸";
                        break;

                }
                if (CurRobotRecipes != waferSize.ToString() || DialogResult.Yes != MessageBox.Show("当前手臂配方是:" + RobotRecipe + ",是否正确？？", "tips", MessageBoxButtons.YesNo))
                {
                    MessageBox.Show("当前手臂配方:" + RobotRecipe + ",与选择配方不一致", "tips", MessageBoxButtons.OK);


                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        private void cbx_highSetting_CheckedChanged(object sender, EventArgs e)
        {
            if (cbx_highSetting.Checked)
            {
                gbx_highParam.Visible = true;
            }
            else
            {
                gbx_highParam.Visible = false;
            }
        }

        private void txt_searchRecipe_TextChanged(object sender, EventArgs e)
        {
            string searchFlag = txt_searchRecipe.Text;
            if (searchFlag != string.Empty)
            {
                List<string> findRecipes = Recipes.Where(s => s.ToLower().Contains(searchFlag.ToLower())).ToList();
                lbx_recipeSearch.Items.Clear();
                foreach (string recipe in findRecipes)
                {
                    lbx_recipeSearch.Items.Add(recipe);
                }
            }
            else
            {
                lbx_recipeSearch.Items.Clear();
            }
        }

        private void lbx_recipeSearch_Click(object sender, EventArgs e)
        {
            if (lbx_recipeSearch.SelectedIndex != -1)
            {
                int INDEX = lbx_useRecipe.Items.Cast<string>().ToList().IndexOf(lbx_recipeSearch.Items[lbx_recipeSearch.SelectedIndex].ToString());
                if (INDEX != -1)
                {
                    lbx_useRecipe.SelectedIndex = INDEX;
                }
            }
        }

        private void lbx_useRecipe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbx_useRecipe.SelectedIndex != -1)
            {
                txt_recipe.Text = lbx_useRecipe.SelectedItem.ToString();
            }
        }

        private void btn_setRecipeAndAdd_Click(object sender, EventArgs e)
        {
            IEnumerable<CheckBox> checkBoxes = casssetSelectBoxs.Where(s => s.Checked == true);
            string mes = "";
            if (checkBoxes.Count() > 0)
            {
                foreach (var item in checkBoxes)
                {
                    bool isReady = true;
                    if (station.InspectCassette != null && station.InspectCassette.CassetName == item.Text)
                    {
                        MessageBox.Show(item.Text + "已进行工作中,不允许重新设置信息");
                        continue;
                    }

                    CassetteInfo cassetteInfo = station.GetCasset(item.Text);
                    station.ShowCassette = cassetteInfos.Find(s => s.CasseteeNo.Equals(cassetteInfo.CasseteeNo));
                    if (cassetteInfo != null)
                    {
                        string cassetID = "";
                        if (cbx_cassetIDFollowTime.Checked)
                        {
                            cassetID = DateTime.Now.ToString("yyyy-MM-dd");
                        }
                        else
                        {
                            cassetID = txt_cassetID.Text;
                        }


                        cassetteInfo.SetCassetInfo(txt_recipe.Text.Trim(), cassetID, new List<string>() { cassetID }, cbx_stationType.Text, Convert.ToInt16(cbx_waferSize.SelectedItem.ToString()), cbx_CryEro.Checked);

                        if (station.Param.SingleManager)
                        {
                            if (!station.Param.AllowChangeRecipe)
                            {
                                if (cassetteInfo.IsScan)
                                {
                                    MessageBox.Show("改料盒已进入检测或完成检测,请清空数据后在添加");
                                    return;
                                }
                            }
                            else
                            {
                                foreach (WaferInfo wafer in cassetteInfo.Wafers)
                                {
                                    wafer.IsInspect = true;
                                    if (wafer.Recipe == "")
                                    {
                                        wafer.Recipe = "WaitRecipe";
                                    }
                                    if (wafer.WaferSize == 0)
                                    {
                                        wafer.WaferSize = 4;
                                    }
                                }
                            }

                        }
                        else
                        {
                            if (A_DeleteInspectedFile != null)
                            {
                                A_DeleteInspectedFile(station.ShowCassette.CassetID, station.ShowCassette.WorkStation);
                            }

                            foreach (WaferInfo wafer in cassetteInfo.Wafers)
                            {
                                if (wafer.Recipe == "")
                                {
                                    mes += wafer.LayerNo + "层无配方\r\n";
                                    isReady = false;
                                }
                                if (wafer.WaferSize == 0)
                                {
                                    mes += wafer.LayerNo + "层尺寸未设置\r\n";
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
                            //判断感应开关
                            if (A_GetCasseExit != null)
                            {
                                if (A_GetCasseExit(cassetteInfo.CasseteeNo, cassetteInfo.CassetSize))
                                {
                                    //添加检测料盒
                                    if (station.InspectCassettes.Count == 0 || station.InspectCassettes.ToList().Find(s => s.CassetName == cassetteInfo.CassetName) == null)
                                    {
                                        station.AddInspectCasset(cassetteInfo);

                                        station.ShowCassette.A_GetReady(Convert.ToInt16(cbx_waferSize.SelectedItem.ToString()), txt_recipe.Text.Trim(), cassetID); //手动也显示信息
                                    }
                                    else
                                    {
                                        MessageBox.Show("以添加相同料框");
                                    }
                                }
                                else
                                {
                                    if (DialogResult.Yes == MessageBox.Show("感应器未识别到料框,是否继续添加进检测流程里面", "Warnning", MessageBoxButtons.YesNo))
                                    {
                                        //添加检测料盒
                                        if (station.InspectCassettes.Count == 0 || station.InspectCassettes.ToList().Find(s => s.CassetName == station.ShowCassette.CassetName) == null)
                                        {
                                            station.AddInspectCasset(station.ShowCassette);
                                        }
                                        else
                                        {
                                            MessageBox.Show("以添加相同料框");
                                        }
                                    }
                                }
                            }

                        }


                    }
                }


            }
            else
            {
                MessageBox.Show("未选中需加入料框！！");
            }

            foreach (CheckBox item in checkBoxes)
            {
                item.Checked = false;
            }
        }

        private void btn_addStation_Click(object sender, EventArgs e)
        {
            if (cbx_stationType.Text != string.Empty)
            {
                string newOne = cbx_stationType.Text;

                if (station.Param.StandardStations.FirstOrDefault(s => s == newOne) == null)
                {
                    station.Param.StandardStations.Add(newOne);
                }
            }
        }

        private void btn_delete_two_Click(object sender, EventArgs e)
        {
            if (cbx_stationType.Text != string.Empty)
            {
                string newOne = cbx_stationType.Text;
                station.Param.StandardStations.Remove(newOne);
            }
        }

        private void cbx_moreFuction_CheckedChanged(object sender, EventArgs e)
        {
            if (cbx_moreFuction.Checked)
            {
                gbx_moreFuction.Visible = true;
            }
            else
            {
                gbx_moreFuction.Visible = false;
            }
        }

        private void btncassetLock_Click(object sender, EventArgs e)
        {
            CassetteInfo cassetteInfo = cassetteInfos.Find(s => s.CasseteeNo.Equals(Convert.ToInt16(nud_cassetNo.Value)));
            //cassetteInfo.mCassetStateMes.CassetLock
            station.Set_IOState(cassetteInfo.mCassetStateMes.CassetLock, true);
        }

        private void btncassetUnLock_Click(object sender, EventArgs e)
        {
            CassetteInfo cassetteInfo = cassetteInfos.Find(s => s.CasseteeNo.Equals(Convert.ToInt16(nud_cassetNo.Value)));
            //cassetteInfo.mCassetStateMes.CassetLock
            station.Set_IOState(cassetteInfo.mCassetStateMes.CassetLock, false);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Task<bool> taskState = command.ChangeRobotRecipes(textBox_CurRoboteRecipe.Text, 2);
            if (taskState.Result == true)
            {
                MessageBox.Show("切换机械手配方成功");
            }
        }
    }
}
