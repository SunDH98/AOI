using CSScriptLibrary;
using EquipSecsNet;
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
    public partial class CassetteControl : UserControl
    {
        public CassetteControl(Station station, BindingList<string> recipes, StationParam stationParam)
        {
            InitializeComponent();
            _Station = station;
            cbx_recipes.DataSource = recipes;
            this.Column4.DataSource = Enum.GetValues(typeof(WaferStatueEnum));
            this.Column4.ValueType = typeof(WaferStatueEnum);
            _StationParam = stationParam;
            cbx_stationType.DataSource = _StationParam.StandardStations;
            cbx_returnAlingerProcess.Checked = stationParam.ReturnAligner;
            nud_alingerAngle.Value = (decimal)stationParam.ReturnAlignerAngle;
            //三安集成默认开启
            cbx_CassetteSetWaferID.Checked = true;
        }
        StationParam _StationParam;
        public CassetteInfo cassetteInfo;

        public BindingList<WaferInfo> Wafers;
        /// <summary>
        /// 通知进行修改量测位置
        /// </summary>
        public Action<string, List<string>> A_CallAlignSet;
        /// <summary>
        /// 通知进行修改量测位置
        /// </summary>
        public Action<string, List<string>> A_CallInspectSet;

        Station _Station;

        public CassetteInfo GetCassette()
        {
            return cassetteInfo;
        }

        public void DateGridBind(BindingList<WaferInfo> Wafers)
        {
            this.Wafers = Wafers;
            dataGridView1.DataSource = Wafers;

            Wafers.ListChanged += Wafers_ListChanged;

            dataGridView1.Refresh();

        }
        public void DateGridBind(CassetteInfo cassetteInfo)
        {
            this.cassetteInfo = cassetteInfo;
            this.Wafers = cassetteInfo.Wafers;
            dataGridView1.DataSource = Wafers;

            cassetteInfo.ReadData.ListChanged += ReadData_ListChanged;
            //lbx_data.DataSource = cassetteInfo.ReadData;
            Wafers.ListChanged += Wafers_ListChanged;

            dataGridView1.Refresh();

            lbl_casseName.Text = cassetteInfo.CassetName;
        }

        private void ReadData_ListChanged(object sender, ListChangedEventArgs e)
        {
            if (e.ListChangedType == ListChangedType.Reset)
            {
                this.Invoke(new Action(() =>
                {
                    lbx_data.Items.Clear();
                }));
            }
            else if (e.ListChangedType == ListChangedType.ItemAdded)
            {
                this.Invoke(new Action(() =>
                {
                    BindingList<string> list = (BindingList<string>)sender;
                    lbx_data.Items.Add(list[e.NewIndex]);

                }));
            }

        }

        /// <summary>
        /// 列表数据变化
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Wafers_ListChanged(object sender, ListChangedEventArgs e)
        {
            if (e.PropertyDescriptor.DisplayName == "状态")
            {

                int index = e.NewIndex;

                if (Wafers[index].statue == WaferStatueEnum.ScanNG)
                {
                    dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.LightCoral;
                }
                else if (Wafers[index].statue == WaferStatueEnum.OK)
                {
                    //当料片完成放回料框之后再判断状态良率改颜色
                    if (Wafers[index].Result == "OK")
                    {
                        dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                    else if (Wafers[index].Result == "NG")
                    {
                        dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.Red;
                    }
                }
                else if (Wafers[index].statue == WaferStatueEnum.NULL)
                {
                    dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.LightGray;
                }
                else if (Wafers[index].statue == WaferStatueEnum.Processing)
                {
                    dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.LightYellow;
                }
                else if (Wafers[index].statue == WaferStatueEnum.Transfering)
                {
                    dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.LightBlue;
                }
                else
                {
                    dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.White;
                }
            }
            else if (e.PropertyDescriptor.DisplayName == "结果")
            {
                int index = e.NewIndex;
                if (Wafers[index].statue == WaferStatueEnum.OK)
                {
                    //当料片完成放回料框之后再判断状态良率改颜色
                    if (Wafers[index].Result == "OK")
                    {
                        dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                    else if (Wafers[index].Result == "NG")
                    {
                        dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.Red;
                    }

                }
            }
        }

        private void button_CheckAll_Click(object sender, EventArgs e)
        {
            foreach (var item in Wafers)
            {
                item.IsInspect = true;
            }

            dataGridView1.Refresh();
        }

        private void button_UnCheckAll_Click(object sender, EventArgs e)
        {
            foreach (var item in Wafers)
            {
                item.IsInspect = false;
            }

            dataGridView1.Refresh();
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (Wafers == null) return;

            if (e.ColumnIndex == 4)
            {
                int index = e.RowIndex;

                if (Wafers[index].statue == WaferStatueEnum.ScanNG)
                {
                    dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.LightCoral;
                }
                else if (Wafers[index].statue == WaferStatueEnum.OK)
                {
                    dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.LightGreen;
                }
                else if (Wafers[index].statue == WaferStatueEnum.NULL)
                {
                    dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.LightGray;
                }
                else if (Wafers[index].statue == WaferStatueEnum.Processing)
                {
                    dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.LightYellow;
                }
                else if (Wafers[index].statue == WaferStatueEnum.Transfering)
                {
                    dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.LightBlue;
                }
                else
                {
                    dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.White;
                }
            }
        }

        private void btn_setRecipe_Click(object sender, EventArgs e)
        {
            if (cbx_recipes.SelectedItem.ToString() != string.Empty && cbx_waferSize.SelectedItem.ToString() !=
                string.Empty && txt_cassetID.Text != string.Empty)
            {
                if (_Station.InspectCassette != null && _Station.InspectCassette.CassetName == this.cassetteInfo.CassetName)
                {
                    MessageBox.Show("料框已进行工作中,不允许重新设置信息");
                    return;
                }
                string cassetID = "";
                if (cbx_cassetIDFollowTime.Checked)
                {
                    cassetID = DateTime.Now.ToString("yyyy-MM-dd");
                }
                else
                {
                    cassetID = txt_cassetID.Text;
                }
                if (cbx_stationType.Text == string.Empty)
                {
                    MessageBox.Show("站点信息未空,请设置站点名称");
                    return;
                }
                if (cassetteInfo.CassetIOstate == "未检测到料盒")
                {
                    MessageBox.Show("上料工位未检测到料盒");
                }
                if (!((Convert.ToInt16(cbx_waferSize.SelectedItem.ToString()) == 4 && cassetteInfo.CassetIOstate == "4寸料盒") ||
                    (Convert.ToInt16(cbx_waferSize.SelectedItem.ToString()) == 6 && cassetteInfo.CassetIOstate == "6寸料盒")))
                {
                    MessageBox.Show("料盒设置尺寸和感应器感应尺寸不一致");
                    return;
                }
                cassetteInfo.SetCassetInfo(cbx_recipes.SelectedItem.ToString(), cassetID, new List<string>() { cassetID },
                    cbx_stationType.Text, Convert.ToInt16(cbx_waferSize.SelectedItem.ToString()), cbx_CryEro.Checked,
                    cbx_returnAlingerProcess.Checked, Convert.ToDouble(nud_alingerAngle.Value), cbx_CassetteSetWaferID.Checked);


                Log.Info("设置料盒信息成功！");
                dataGridView1.Refresh();
            }
            else
            {
                MessageBox.Show("先设置对应参数");
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            cassetteInfo.InitWafers();
            cassetteInfo.IsScan = false;
        }

        private void btn_setAlignPost_Click(object sender, EventArgs e)
        {
            List<string> setLoca = new List<string>();
            foreach (WaferInfo item in Wafers)
            {
                if (item.IsAlign)
                {
                    setLoca.Add("1");
                }
                else
                {
                    setLoca.Add("0");
                }
            }
            Log.Info("设置量测抽检成功！");
            setLoca.Reverse();
            if (A_CallAlignSet != null)
            {
                A_CallAlignSet("", setLoca);//默认设置为当前主程序的配方
            }
        }

        private void Btn_setInspectPos_Click(object sender, EventArgs e)
        {
            List<string> setLoca = new List<string>();
            foreach (WaferInfo item in Wafers)
            {
                if (item.IsInspect)
                {
                    setLoca.Add("1");
                }
                else
                {
                    setLoca.Add("0");
                }
            }

            setLoca.Reverse();
            if (A_CallInspectSet != null)
            {
                A_CallInspectSet("", setLoca);//默认设置为当前主程序的配方
            }
        }


        private void btn_addStation_Click(object sender, EventArgs e)
        {
            if (cbx_stationType.Text != string.Empty)
            {
                string newOne = cbx_stationType.Text;

                if (_StationParam.StandardStations.FirstOrDefault(s => s == newOne) == null)
                {
                    _StationParam.StandardStations.Add(newOne);
                }
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (cbx_stationType.Text != string.Empty)
            {
                string newOne = cbx_stationType.Text;
                _StationParam.StandardStations.Remove(newOne);
            }
        }

        private void cbx_recipes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_recipes.SelectedIndex != -1)
            {
                if (cbx_followRecipe.Checked)
                {
                    cbx_stationType.Text = cbx_recipes.Text;
                }
            }
        }

        private void btn_delete_two_Click(object sender, EventArgs e)
        {
            if (cbx_stationType.Text != string.Empty)
            {
                string newOne = cbx_stationType.Text;
                _StationParam.StandardStations.Remove(newOne);
            }
        }

        private void btnMapping_Click(object sender, EventArgs e)
        {
            string strMappingRst = _Station.TestMapping(cassetteInfo.CasseteeNo);




            if (cassetteInfo != null && strMappingRst != null)
            {
                char[] values = strMappingRst.ToArray(); ;
                for (int i = 0; i < values.Length; i++)
                {
                    if (values[i] == '1')
                    {
                        cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = true;
                        cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.UnProcess;
                    }
                    else if (values[i] == 'C')
                    {
                        cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                        cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                    }
                    else if (values[i] == 'D')
                    {
                        cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                        cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                    }
                    else
                    {
                        cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).IsCheck = false;
                        cassetteInfo.Wafers.ToList().Find(s => s.LayerNo == i + 1).statue = WaferStatueEnum.ScanNG;
                    }
                }
            }
        }

        private void but_upEvent_Click(object sender, EventArgs e)
        {
            JngSecs.SetValue(10004, txt_eapcasssetID.Text);
            JngSecs.SetValue(10005, this.cassetteInfo.CassetName.Substring(0, 1));
            JngSecs.m_pSecs.EventPos(13001);
        }
    }

    public class UIBindingList<T> : BindingList<T>
    {
        public SynchronizationContext synchronizationContext { get; set; }

        private void Excute(Action action, object state = null)
        {
            if (synchronizationContext == null)
            {
                action();
            }
            else
            {
                synchronizationContext.Post(d => action(), state);
            }
        }
        public new void Add(T item)
        {
            Excute(() => { base.Add(item); });
        }
        public new void Remove(T item)
        {
            Excute(() => { base.Remove(item); });
        }
        public new void RemoveAt(int item)
        {
            Excute(() => { base.RemoveAt(item); });
        }
    }
}
