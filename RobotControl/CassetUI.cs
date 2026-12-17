using CSScriptLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainFlow
{
    public partial class CassetUI : UserControl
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
        public CassetUI(CassetteInfo cassetteInfo,Action<int,int,int,int> meth_takeWafer,Action<int ,int,int,int> meth_putWafer,Action<int> meth_UISelect)
        {
            InitializeComponent();
            //SetStyle(ControlStyles.AllPaintingInWmPaint, true); //禁止擦除背景
            //SetStyle(ControlStyles.DoubleBuffer, true);         //双缓冲

            this.SetStyle(ControlStyles.OptimizedDoubleBuffer //双缓冲
                | ControlStyles.ResizeRedraw
               | ControlStyles.AllPaintingInWmPaint, //不擦除背景，减少闪烁
                true);
            this.UpdateStyles();

            //利用反射设置DataGridView的双缓冲
            Type dgvType = this.dtgv_wafers.GetType();
            PropertyInfo pi = dgvType.GetProperty("DoubleBuffered",
               BindingFlags.Instance | BindingFlags.NonPublic);
            pi.SetValue(this.dtgv_wafers, true, null);

            this.cassetteInfo = cassetteInfo;
            A_takeWafer += meth_takeWafer;
            A_putWafer += meth_putWafer;
            A_cassetUISelect += meth_UISelect;
            this.CassetName = cassetteInfo.CassetName;
            cassetteInfo.A_GetReady += CassetReady;
            cassetteInfo.A_Reset += CassetReset;
        }

        /// <summary>
        /// 该窗体名称,及料框名
        /// </summary>
        public string CassetName { get; set; }
        /// <summary>
        /// 该料框现在是不是检测料框
        /// </summary>
        public bool IsInspecting { get; set; }
        /// <summary>
        /// 检测完成的料框
        /// </summary>
        public bool IsInspectFinish { get; set; }

        /// <summary>
        /// 检测完成的料框结果
        /// </summary>
        public bool IsInspectResultOK { get; set; }
        /// <summary>
        /// 准备检测的料框
        /// </summary>
        public bool IsReadyInspect { get; set; }
        /// <summary>
        /// 料框对象
        /// </summary>
        CassetteInfo cassetteInfo;
        DataGridViewRow curRow;
       
        Action<int,int,int,int> A_takeWafer;
        Action<int,int,int,int> A_putWafer;
        /// <summary>
        /// 通知料框已经被选中进行展示
        /// </summary>
        Action<int> A_cassetUISelect;
        /// <summary>
      
        void Init()
        {
            btn_cassetName.Text = cassetteInfo.CassetName;
            btn_cassetName.TabIndex = cassetteInfo.CasseteeNo;
     

            dtgv_wafers.AutoGenerateColumns = false;
            dtgv_wafers.EnableHeadersVisualStyles = false;
            dtgv_wafers.ContextMenuStrip = ctms_waferOpera;

         
            dtgv_wafers.DataSource = cassetteInfo.Wafers;
            cassetteInfo.Wafers.ListChanged += Wafers_ListChanged;



            // 创建绑定并添加 Format 事件
            var binding = new Binding("BackColor", cassetteInfo, nameof(cassetteInfo.CassetOn), true);
            binding.Format += (sender, e) =>
            {
                if (e.Value is bool boolValue)
                {
                    bool result = (bool)e.Value;
                    if (result)
                    {
                        e.Value = Color.Green;
                    }
                    else
                    {
                        e.Value = Color.IndianRed;
                    }
                }
            };

            var binding1 = new Binding("Text", cassetteInfo, nameof(cassetteInfo.CassetIOstate), true)
            {
                DataSourceUpdateMode = DataSourceUpdateMode.OnPropertyChanged
            };

            binding1.Format += (sender, e) =>
            {
                try
                {
                    if (e.Value != null)
                    {
                        e.Value += ".";
                    }
                    if (lbl_cassetState.InvokeRequired)
                    {
                        lbl_cassetState.BeginInvoke((MethodInvoker)delegate {
                            lbl_cassetState.Text = e.Value.ToString();
                        });
                    }
                    else
                    {
                        lbl_cassetState.Text = e.Value.ToString();
                    }
                }
                catch (Exception)
                {

                }
              
            };

        
            lbl_cassetState.DataBindings.Add(binding);                                                                                                                                  
            lbl_cassetState.DataBindings.Add(binding1);                                                                                                                                                                 


        }
        public void IsInspectCasset(bool yes)
        {
            this.BeginInvoke(new Action(() =>
            {
                if (yes)
                {
                    IsInspecting = true;
                    btn_cassetName.BackColor = Color.Blue;
                    IsReadyInspect = false;
                    IsInspectFinish = false;
                }
            }));
        }
        public void SetFuctionEnable(bool use)
        {
            dtgv_wafers.Enabled = use;
        }
        /// <summary>
        /// 料盒添加配方成功切准备状态
        /// </summary>
        /// <param name="waferSize"></param>
        /// <param name="recipe"></param>
        public void CassetReady(int waferSize,string recipe,string opid)
        {
            this.BeginInvoke(new Action(() =>
            {
                lbl_waferSize.Text = waferSize.ToString() + "寸";
                lbl_recipeName.Text = recipe;
                lbl_opID.Text = opid;
                btn_cassetName.BackColor = Color.Orange;
                IsInspectFinish = false;
                IsReadyInspect = true;
                IsInspecting = false;
            }));
           
        }
        /// <summary>
        /// 清空所有料盒的状态
        /// </summary>
        public void CassetReset()
        {
            this.BeginInvoke(new Action(() =>
            {
                lbl_recipeName.Text = "NONE";
                lbl_waferSize.Text = "NONE";
                lbl_opID.Text = "NONE";
                btn_cassetName.BackColor = Color.SkyBlue;
                IsInspectFinish = false;
                IsReadyInspect = false;
                IsInspecting = false;
            }));

        }
        /// <summary>
        /// 料框选中
        /// </summary>
        /// <param name="i"></param>
        public void FormSelect(int i)
        {
            if (cassetteInfo.CasseteeNo != i)
            {
                //这个料框不是展示料框
                if (IsInspectFinish) 
                {
                    if (IsInspectResultOK)
                    {
                        btn_cassetName.BackColor = Color.Green;
                    }
                    else
                    {
                        btn_cassetName.BackColor = Color.Red;
                    }

                }
                else if (IsReadyInspect)
                {
                    btn_cassetName.BackColor = Color.Orange;
                }
                else if (IsInspecting)
                {
                    btn_cassetName.BackColor = Color.Blue;
                }
                else 
                {
                    btn_cassetName.BackColor = Color.LightBlue;
                }

            }
            else//代表当前展示这个料框
            {
                if (!IsInspecting)
                {
                    btn_cassetName.BackColor = Color.YellowGreen;
                }
            }
        }
        Station _Station;
        private void Wafers_ListChanged(object sender, ListChangedEventArgs e)
        {
            if (e.PropertyDescriptor.Name == "Result")
            {
                if (cassetteInfo.Wafers[e.NewIndex].Result != string.Empty)
                {
                    if (cassetteInfo.Wafers[e.NewIndex].Result == "OK")
                    {
                        dtgv_wafers.Rows[e.NewIndex].DefaultCellStyle.BackColor = Color.Green;
                    }
                    else if (cassetteInfo.Wafers[e.NewIndex].Result == "NG")
                    {
                        dtgv_wafers.Rows[e.NewIndex].DefaultCellStyle.BackColor = Color.Red;
                    }
                    IEnumerable<WaferInfo> wafers = cassetteInfo.Wafers.Where(s => s.statue == WaferStatueEnum.OK);
                    IEnumerable<WaferInfo> InspectWafers = cassetteInfo.Wafers.Where(s => s.IsInspect == true && s.Result != "");
                    int waferCount = wafers.Count();
                    int inspectWaferCount = InspectWafers.Count();
                    if (waferCount == inspectWaferCount && waferCount != 0)
                    {
                        if (InspectWafers.FirstOrDefault(s => s.Result == "NG") != null)
                        {
                            btn_cassetName.BackColor = Color.Red;
                            IsInspectResultOK = false;
                        }
                        else
                        {
                            btn_cassetName.BackColor = Color.Green;
                            IsInspectResultOK = true;
                        }
                        IsInspectFinish = true;
                        IsInspecting = false;
                        IsReadyInspect = false;
                        if (_Station.A_InspectedCasset != null)
                        {
                            _Station.A_InspectedCasset(this.cassetteInfo);
                        }
                    }
                }

            }
            else if (e.PropertyDescriptor.Name == "statue")
            {
                string value = dtgv_wafers.Rows[e.NewIndex].Cells["col_statue"].Value.ToString();
                if (Enum.IsDefined(typeof(WaferStatueEnum), value))
                {
                    WaferStatueEnum waferStatueEnum = (WaferStatueEnum)Enum.Parse(typeof(WaferStatueEnum), value);
                    switch (waferStatueEnum)
                    {
                        case WaferStatueEnum.NULL:
                            dtgv_wafers.Rows[e.NewIndex].DefaultCellStyle.BackColor = Color.White;
                            break;
                        case WaferStatueEnum.UnProcess:
                            dtgv_wafers.Rows[e.NewIndex].DefaultCellStyle.BackColor = Color.DeepSkyBlue;
                            break;
                        case WaferStatueEnum.ScanNG:
                            dtgv_wafers.Rows[e.NewIndex].DefaultCellStyle.BackColor = Color.Gray;//没扫打料显示空的
                            break;
                        case WaferStatueEnum.运动异常:
                            dtgv_wafers.Rows[e.NewIndex].DefaultCellStyle.BackColor = Color.OrangeRed;
                            break;
                        case WaferStatueEnum.OK:
                            if (cassetteInfo.Wafers[e.NewIndex].Result != string.Empty)
                            {
                                if (cassetteInfo.Wafers[e.NewIndex].Result == "OK")
                                {
                                    dtgv_wafers.Rows[e.NewIndex].DefaultCellStyle.BackColor = Color.Green;
                                }
                                else if (cassetteInfo.Wafers[e.NewIndex].Result == "NG")
                                {
                                    dtgv_wafers.Rows[e.NewIndex].DefaultCellStyle.BackColor = Color.Red;
                                }
                                //当所有料片都放回时判断一次检测是否都完成
                                IEnumerable<WaferInfo> wafers = cassetteInfo.Wafers.Where(s => s.statue == WaferStatueEnum.OK);
                                IEnumerable<WaferInfo> InspectWafers = cassetteInfo.Wafers.Where(s => s.IsInspect == true && s.Result != "");
                                if (wafers.Count() == InspectWafers.Count())
                                {
                                    if (InspectWafers.FirstOrDefault(s => s.Result == "NG") != null)
                                    {
                                        btn_cassetName.BackColor = Color.Red;
                                        IsInspectResultOK = false;
                                    }
                                    else
                                    {
                                        btn_cassetName.BackColor = Color.Green;
                                        IsInspectResultOK = true;
                                    }
                                    IsInspectFinish = true;
                                    IsInspecting = false;
                                    IsReadyInspect = false;
                                    if (_Station.A_InspectedCasset != null)
                                    {
                                        _Station.A_InspectedCasset(this.cassetteInfo);
                                    }
                                }
                            }
                            break;
                        default:
                            break;
                    }
                    if ((int)waferStatueEnum > (int)WaferStatueEnum.OK)//代表在流程中
                    {
                        dtgv_wafers.Rows[e.NewIndex].DefaultCellStyle.BackColor = Color.Yellow;
                    }
                }
                else
                {

                }
            }
          

        }

        private void dtgv_wafers_Resize(object sender, EventArgs e)
        {
          
        }

        private void CassetUI_Load(object sender, EventArgs e)
        {
            Init();
            this.dtgv_wafers.Resize += new System.EventHandler(this.dtgv_wafers_Resize);

            dtgv_wafers.Columns[0].Width = 30;
            dtgv_wafers.Columns[3].Width = 30;
            dtgv_wafers.Columns[1].Width = 100;
            dtgv_wafers.Columns[2].Width = dtgv_wafers.Width - dtgv_wafers.Columns[0].Width - dtgv_wafers.Columns[1].Width - dtgv_wafers.Columns[3].Width;
            int RowsNum = dtgv_wafers.Rows.Count;
            int dtgvHeight = dtgv_wafers.Height - dtgv_wafers.ColumnHeadersHeight;
            int rowHeight = dtgvHeight / RowsNum;
            for (int i = 0; i < dtgv_wafers.Rows.Count; i++)
            {
                dtgv_wafers.Rows[i].Height = rowHeight;
                dtgv_wafers.Rows[i].Selected = false;
            }
        
         
            dtgv_wafers.CurrentCell = null;
            dtgv_wafers.ClearSelection();
        }

        /// <summary>
        /// 清楚窗体的选择
        /// </summary>
        /// <param name="i"></param>
        public void clearSeleection(int i)
        {
            dtgv_wafers.ClearSelection();
            curRow = null;
       
            FormSelect(i);
        }
        public void SetSeleection(int i)
        {
            dtgv_wafers.ClearSelection();
            curRow = null;
            if (btn_cassetName.TabIndex==i)
            {
                CassetUI_Enter(null, null);
            }
        }
        private void dtgv_wafers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtgv_wafers.ClearSelection();
        }

        private void dtgv_wafers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dtgv_wafers.CurrentRow != null)
            {
                curRow = dtgv_wafers.CurrentRow;
                
            }
        }
        private void 取片ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (curRow != null)
            {
                if (A_takeWafer!=null)
                {
                    int cassetNO = cassetteInfo.Wafers[curRow.Index].StationNo;
                    int waferLayNo = cassetteInfo.Wafers[curRow.Index].LayerNo;
                    if (cassetteInfo.Wafers[curRow.Index].WaferSize == 0)
                    {
                        MessageBox.Show("未获取料片尺寸,无法动作", "tips");
                        return;
                    }
                    int waferSize = cassetteInfo.Wafers[curRow.Index].WaferSize;
                    A_takeWafer(cassetNO, waferLayNo, (int)ManualRobotMode.取片, waferSize);
                }   
            }
        }

        private void 放片ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (curRow != null)
            {
                if (A_putWafer != null)
                {
                    int cassetNO = cassetteInfo.Wafers[curRow.Index].StationNo;
                    int waferLayNo = cassetteInfo.Wafers[curRow.Index].LayerNo;
                    if (cassetteInfo.Wafers[curRow.Index].WaferSize==0)
                    {
                        MessageBox.Show("未获取料片尺寸,无法动作", "tips");
                        return;
                    }
                    int waferSize = cassetteInfo.Wafers[curRow.Index].WaferSize;
                    A_putWafer(cassetNO, waferLayNo, (int)ManualRobotMode.放片, waferSize);
                }
            }
        }

        private void 寻边OCRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (curRow != null)
            {
                if (A_takeWafer != null)
                {
                    int cassetNO = cassetteInfo.Wafers[curRow.Index].StationNo;
                    int waferLayNo = cassetteInfo.Wafers[curRow.Index].LayerNo;
                    if (cassetteInfo.Wafers[curRow.Index].WaferSize == 0)
                    {
                        MessageBox.Show("未获取料片尺寸,无法动作", "tips");
                        return;
                    }
                    int waferSize = cassetteInfo.Wafers[curRow.Index].WaferSize;
                    A_takeWafer(cassetNO, waferLayNo, (int)ManualRobotMode.取片_寻边_OCR, waferSize);
                }
            }
        }

        private void 寻边载台ToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (curRow != null)
            {
                if (A_takeWafer != null)
                {
                    int cassetNO = cassetteInfo.Wafers[curRow.Index].StationNo;
                    int waferLayNo = cassetteInfo.Wafers[curRow.Index].LayerNo;
                    if (cassetteInfo.Wafers[curRow.Index].WaferSize == 0)
                    {
                        MessageBox.Show("未获取料片尺寸,无法动作", "tips");
                        return;
                    }
                    int waferSize= cassetteInfo.Wafers[curRow.Index].WaferSize;
                    A_takeWafer(cassetNO, waferLayNo, (int)ManualRobotMode.取片_寻边_载台, waferSize);
                }
            }
        }

        private void CassetUI_Enter(object sender, EventArgs e)
        {
            if (!IsInspecting)
            {
                btn_cassetName.BackColor = Color.YellowGreen;
                if (A_cassetUISelect != null)
                {
                    A_cassetUISelect(btn_cassetName.TabIndex);
                }
            }
         
        }
        private void CassetUI_Resize(object sender, EventArgs e)
        {
            try
            {
                dtgv_wafers.Columns[0].Width = 30;
                dtgv_wafers.Columns[3].Width = 30;
                dtgv_wafers.Columns[1].Width = 100;
                dtgv_wafers.Columns[2].Width = dtgv_wafers.Width - dtgv_wafers.Columns[0].Width - dtgv_wafers.Columns[1].Width - dtgv_wafers.Columns[3].Width;
                int RowsNum = dtgv_wafers.Rows.Count;
                int dtgvHeight = dtgv_wafers.Height;
                int rowHeight = dtgvHeight / RowsNum;
                for (int i = 0; i < dtgv_wafers.Rows.Count; i++)
                {
                    dtgv_wafers.Rows[i].Height = rowHeight;
                    dtgv_wafers.Rows[i].Selected = false;
                }

                btn_cassetName.Refresh();
                lbl_opID.Refresh();
                lbl_recipeName.Refresh();
                lbl_waferSize.Refresh();
            }
            catch (Exception )
            {

            }
        
        }

        private void dtgv_wafers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
