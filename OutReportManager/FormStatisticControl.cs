using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OutReportManager
{
    public partial class FormStatisticControl : UserControl
    {
        public FormStatisticControl(BindingList<StatisticControl> statisticControl, BindingList<ReportItemModel> reportItemDatas)
        {
            InitializeComponent();
            this.StaticsicControls = statisticControl;
            this.reportItemDatas = reportItemDatas;
            Init();
        }
        ~FormStatisticControl() { }
        BindingList<StatisticControl> StaticsicControls;
        BindingList<ReportItemModel> reportItemDatas;
        void Init()
        {
            try
            {
                DataGridViewComboBoxColumn dataGridViewComboBoxColumn = new DataGridViewComboBoxColumn();
                dataGridViewComboBoxColumn.Width = 150;
                dataGridViewComboBoxColumn.HeaderText = "判断项";
                foreach (ReportItemModel item in reportItemDatas)
                {
                    dataGridViewComboBoxColumn.Items.Add(item.HeadText);
                }
                dataGridViewComboBoxColumn.DataPropertyName = "JudgeType";
                dataGridView_StatisticData.Columns.Add(dataGridViewComboBoxColumn);
                dataGridView_StatisticData.DataSource = StaticsicControls;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString(), "报表统计初始化异常");
            }
        }
        private void FormStatisticControl_Load(object sender, EventArgs e)
        {

        }

        private void FormStatisticControl_Paint(object sender, PaintEventArgs e)
        {

        }
        protected override void  OnHandleDestroyed(EventArgs e)
        {
            base.OnHandleDestroyed(e);
            //此处添加需要释放的资源
        }

        private void Button_Add_Click(object sender, EventArgs e)
        {
            StaticsicControls.Add(new StatisticControl());
        }

        private void Button_Del_Click(object sender, EventArgs e)
        {
            if (dataGridView_StatisticData.SelectedRows.Count > 0)
            {
                int rowIndex = dataGridView_StatisticData.SelectedRows[0].Index;

                StaticsicControls.RemoveAt(rowIndex);
            }
        }
    }
}
