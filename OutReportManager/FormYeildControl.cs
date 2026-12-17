using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OutReportManager
{
    public delegate void DelUpdateYeildConntrols(List<YeildControl> yeildControls);
    public partial class FormYeildControl : Form
    {
        public FormYeildControl(BindingList<YeildControl> yeildControls,BindingList<ReportItemModel> reportItemDatas)
        {
            InitializeComponent();
            this.TopLevel = false;
            this.yeildControls = yeildControls;
            this.reportItemDatas = reportItemDatas;
            DataGridViewComboBoxColumn dataGridViewComboBoxColumn = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn.Width = 150;
            dataGridViewComboBoxColumn.HeaderText = "判断项";
            foreach (ReportItemModel item in reportItemDatas)
            {
                dataGridViewComboBoxColumn.Items.Add(item.HeadText);
            }
            dataGridViewComboBoxColumn.DataPropertyName = "JudgeType";

            DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn.Width = 120;
            dataGridViewTextBoxColumn.HeaderText = "NG最大项优先级";
            dataGridViewTextBoxColumn.DataPropertyName = "SortPriority";

            dtgv_OKRate.Columns.Add(dataGridViewComboBoxColumn);
            dtgv_OKRate.Columns.Add(dataGridViewTextBoxColumn);
            dtgv_OKRate.DataSource = this.yeildControls;
        

        }
        BindingList<YeildControl> yeildControls;
        BindingList<ReportItemModel> reportItemDatas;
      
        private void FormYeildControl_Load(object sender, EventArgs e)
        {
            
        }
        public FormYeildControl(BindingList<YeildControl> yeildControls, BindingList<ReportItemModel> reportItemDatas, BindingList<Report.ScanReportFontItemModel> reportFontItemDatas)
        {
            InitializeComponent();
            this.TopLevel = false;
            this.yeildControls = yeildControls;
            this.reportItemDatas = reportItemDatas;
            DataGridViewComboBoxColumn dataGridViewComboBoxColumn = new DataGridViewComboBoxColumn();
            dataGridViewComboBoxColumn.Width = 150;
            dataGridViewComboBoxColumn.HeaderText = "判断项";
            foreach (ReportItemModel item in reportItemDatas)
            {
                dataGridViewComboBoxColumn.Items.Add(item.HeadText);
            }
            foreach (Report.ScanReportFontItemModel item in reportFontItemDatas)
            {
                dataGridViewComboBoxColumn.Items.Add(item.HeadText);
            }
            dataGridViewComboBoxColumn.DataPropertyName = "JudgeType";

            DataGridViewTextBoxColumn dataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn.Width = 120;
            dataGridViewTextBoxColumn.HeaderText = "NG最大项优先级";
            dataGridViewTextBoxColumn.DataPropertyName = "SortPriority";

            dtgv_OKRate.Columns.Add(dataGridViewComboBoxColumn);
            dtgv_OKRate.Columns.Add(dataGridViewTextBoxColumn);
            dtgv_OKRate.DataSource = this.yeildControls;


        }

        private void btn_addYeildControl_Click(object sender, EventArgs e)
        {
            yeildControls.Add(new YeildControl());
        }

        private void btn_delYeildControl_Click(object sender, EventArgs e)
        {
            if (dtgv_OKRate.SelectedRows.Count > 0)
            {
                int rowIndex = dtgv_OKRate.SelectedRows[0].Index;

                yeildControls.RemoveAt(rowIndex);
            }
        }
     
    }
}
