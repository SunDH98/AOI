using DataStructure;
using OutReportManager;
using OutReportManager.ProbeFile;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;

namespace RecipeLibrary
{
    public partial class FormExpandChipEdit : Form
    {
        public FormExpandChipEdit(CChipExpand chipExpand, BindingList<ChipExpandParam> chipExpands, WaferDisp.MapFormatSetting MapFormat,double pixelRate, Func<InspectTypeData> inspectData)
        {
            InitializeComponent();
            chipExpandParams = chipExpands;
            m_chipExpand = chipExpand;
            mMapFormatSetting = MapFormat;
        
            this.pixelRate = pixelRate;
            UpdateInspectDataType += inspectData;
        }
        double pixelRate;
        CChipExpand m_chipExpand = new CChipExpand();
        BindingList<ChipExpandParam> chipExpandParams;
        ChipExpandParam curItemData;
        DataGridViewRow viewRow;
        WaferDisp.MapFormatSetting mMapFormatSetting = new WaferDisp.MapFormatSetting();
        Func<InspectTypeData> UpdateInspectDataType;
        public void UpdateForm(CChipExpand chipExpand, BindingList<ChipExpandParam> chipExpands)
        {
            try
            {
                chipExpandParams = chipExpands;
                m_chipExpand = chipExpand;
                init();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private bool init()
        {
            try
            {
                dataGridView_Expand.DataSource = chipExpandParams;
                checkBox_IsUse.Checked = m_chipExpand.expandParam.IsUse;
            }
            catch(Exception ex)
            {

            }
            return true;
        }

        private void DataGridView_Expand_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                viewRow = dataGridView_Expand.CurrentRow;
                int index = viewRow.Index;
                curItemData = chipExpandParams[index];
                label_ExpandNumRowShow.Text = curItemData.ExpandNumRow.ToString();
                label_ExpandNumColShow.Text = curItemData.ExpandNumCol.ToString();
                label_NGNum.Text = curItemData.NGNum.ToString();
                label_ExpandBin.Text = curItemData.ExpandBin.ToString();
                //textBox_ExpandNum.Text = curItemData.ExpandNum.ToString();
                //textBox_NGNum.Text = curItemData.NGNum.ToString();
                label_SelectItem.Text = curItemData.NGLog;

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Button_Set_Click(object sender, EventArgs e)
        {
            try
            {
                if(curItemData != null)
                {
                    int NumRow = 0, NGNum = 1, NumCol = 1;
                    int.TryParse(textBox_ExpandNumRow.Text, out NumRow);
                    int.TryParse(textBox_ExpandNumCol.Text, out NumCol);
                    int.TryParse(textBox_NGNum.Text, out NGNum);
                    curItemData.ExpandNumRow = NumRow;
                    curItemData.ExpandNumCol = NumCol;
                    curItemData.NGNum = (uint)NGNum;
                    dataGridView_Expand.Refresh();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void FormExpandChipEdit_Load(object sender, EventArgs e)
        {
            init();
        }

        private void Button_Test_Click(object sender, EventArgs e)
        {
            FormExpandChipTest formExpandChip = new FormExpandChipTest(m_chipExpand, chipExpandParams.ToList(), mMapFormatSetting, pixelRate);
            formExpandChip.ShowDialog();
            formExpandChip.Dispose();
        }

        private void checkBox_IsUse_CheckedChanged(object sender, EventArgs e)
        {
            m_chipExpand.expandParam.IsUse = checkBox_IsUse.Checked;
        }

        private void button_SetExpandBin_Click(object sender, EventArgs e)
        {
            if (curItemData != null)
            {
                int Bin = 0;
                int.TryParse(textBox_ExpandBin.Text, out Bin);
                curItemData.ExpandBin = Bin;
                dataGridView_Expand.Refresh();
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (UpdateInspectDataType != null)
            {
                InspectTypeData date = UpdateInspectDataType();
                string item;
                for (int i = 0; i < date.BList_InspectMethTypes.Count; i++)
                {
                    item = date.BList_InspectMethTypes[i] + "|*|" + date.BList_InspectMethBin[i];
                    cbx_defectType.Items.Add(item);
                }
            }


        }

        private void btn_addItem_Click(object sender, EventArgs e)
        {
            if (cbx_defectType.SelectedIndex!=-1)
            {
                string item = cbx_defectType.SelectedItem.ToString();

                string[] st = new string[] { "|*|" };//分隔符
                string name = item.Split(st, StringSplitOptions.RemoveEmptyEntries).First();
                string bin = item.Split(st, StringSplitOptions.RemoveEmptyEntries).Last();
                chipExpandParams.Add(new ChipExpandParam(name, bin));
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView_Expand.SelectedRows.Count > 0)
            {
                int rowIndex = dataGridView_Expand.SelectedRows[0].Index;

                chipExpandParams.RemoveAt(rowIndex);
            }
        }
    }
}
