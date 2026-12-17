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
    public partial class FormUnionReport : UserControl
    {
        public FormUnionReport(Report.UnionReport report, OutResultFileHelperParam outReportHelperParam)
        {
            InitializeComponent();
            this.UnionReport = report;
            this.outReportHelperParam = outReportHelperParam;
            Init();
        }
        Report.UnionReport UnionReport;

        OutResultFileHelperParam outReportHelperParam;
        /// <summary>
        /// 选中的网格行
        /// </summary>
        private DataGridViewRow viewRow;
        /// <summary>
        /// 初始化
        /// </summary>
        private void Init()
        {
            GetReportData();
            ckb_isOutReport.Checked = UnionReport.reportParam.isOutReport;

            ckb_saveOnSameReport.Checked = UnionReport.reportParam.isSaveOnSameReport;


            dtgv_resultClass.DataSource = UnionReport.unionReportItemModels;
        }

        private void GetReportData()
        {
            for (int i = 0; i < tbc_reports.TabPages.Count; i++)
            {
                TabPage tbp = tbc_reports.TabPages[i];
                tbp.Dispose();
            }
            tbc_reports.TabPages.Clear();
            foreach (var item in outReportHelperParam.reports)
            {
                if (!(item is Report.UnionReport))
                {
                    TabPage tbp_report = new TabPage(item.ReportNameComponent);
                    ListBox lbx = new ListBox();
                    lbx.Dock = DockStyle.Fill;
                    BindingSource bs = new BindingSource();
                    bs.DataSource = item.reportDataCols;
                    lbx.DoubleClick += Lbx_DoubleClick;
                    lbx.DataSource = bs;
                    lbx.DisplayMember = "HeadText";
                    tbp_report.Controls.Add(lbx);
                    tbc_reports.TabPages.Add(tbp_report);
                }
            }
        }

        private void Lbx_DoubleClick(object sender, EventArgs e)
        {
            if (sender is ListBox)
            {
                ListBox lbx = (ListBox)sender;
                TabPage tbp_report = (TabPage)lbx.Parent;

                Report.Report report = outReportHelperParam.reports.Find(s => s.ReportNameComponent.Equals(tbp_report.Text));
                if (report!=null)
                {
                    ReportItemModel reportItemModel = report.reportDataCols.FirstOrDefault(s => s.HeadText.Equals(((ReportItemModel)lbx.SelectedItem).HeadText));
                    if (reportItemModel!=null)
                    {
                        if (UnionReport.unionReportItemModels.FirstOrDefault(s => s.HeadText.Equals(reportItemModel.HeadText) && s.ReportForm.Equals(report.ReportNameComponent)) == null)
                        {
                            Report.UnionReportItemModel Model = new Report.UnionReportItemModel();
                            Model.ReportForm = tbp_report.Text;
                            Model.HeadText = reportItemModel.HeadText;
                            Model.IsOut = reportItemModel.IsOut;
                            if (rbtn_insertLastRow.Checked)
                            {
                                UnionReport.unionReportItemModels.Add(Model);
                            }
                            else
                            {
                                UnionReport.unionReportItemModels.Insert(Convert.ToInt16(nud_insertRowIndex.Value) - 1, Model);
                            }
                        }
                        else
                        {
                            MessageBox.Show("已存在相同项");
                        }
                    }
                }

            }
        }

        private void btn_delItem_Click(object sender, EventArgs e)
        {
            if (viewRow == null)
            {
                MessageBox.Show("未选中检测项");
                return;
            }
            int index = viewRow.Index;
            if (index == -1)
            {
                MessageBox.Show("未选中检测项");
                return;

            }
            UnionReport.unionReportItemModels.RemoveAt(index);
        }

        private void dtgv_resultClass_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            viewRow = dtgv_resultClass.CurrentRow;
        }

      

        private void btn_updateReport_Click(object sender, EventArgs e)
        {
            GetReportData();
        }

        private void ckb_saveOnSameReport_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_saveOnSameReport.Checked)
            {
                UnionReport.reportParam.isSaveOnSameReport = true;
            }
            else
            {
                UnionReport.reportParam.isSaveOnSameReport = false;
            }
        }

        private void ckb_isOutReport_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_isOutReport.Checked)
            {
                UnionReport.reportParam.isOutReport = true;
            }
            else
            {
                UnionReport.reportParam.isOutReport = false;
            }
        }

        private void dtgv_resultClass_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Rectangle rectangle = new Rectangle(e.RowBounds.Location.X,
            e.RowBounds.Location.Y,
            dtgv_resultClass.RowHeadersWidth - 4,
            e.RowBounds.Height);

            TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(),
                dtgv_resultClass.RowHeadersDefaultCellStyle.Font,
                rectangle,
                dtgv_resultClass.RowHeadersDefaultCellStyle.ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }
    }
}
