using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;

namespace OutReportManager
{
    public partial class FormProbeReport : UserControl
    {
        public FormProbeReport(Report.ProbeDataReport report, OutResultFileHelperParam outReportHelperParam)
        {
            InitializeComponent();
            this.ProbeDataReport = report;
            this.outReportHelperParam = outReportHelperParam;
            Init();
        }
        Report.ProbeDataReport ProbeDataReport;

        OutResultFileHelperParam outReportHelperParam;
        /// <summary>
        /// 选中的网格行
        /// </summary>
        private DataGridViewRow viewRow;
        /// <summary>
        /// 当前选中的报表单项
        /// </summary>
        private ReportItemModel curReportItemData;
        /// <summary>
        /// 初始化
        /// </summary>
        private void Init()
        {
          
            ckb_isOutReport.Checked = ProbeDataReport.reportParam.isOutReport;

            ckb_saveOnSameReport.Checked = ProbeDataReport.reportParam.isSaveOnSameReport;

     

            dtgv_resultClass.DataSource = ProbeDataReport.reportDataCols;
        }

        private void UpdateGridView()
        {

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
            ProbeDataReport.reportDataCols.RemoveAt(index);
        }

        private void dtgv_resultClass_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            viewRow = dtgv_resultClass.CurrentRow;
            curReportItemData = ProbeDataReport.reportDataCols[viewRow.Index];
            lbl_selectItem.Text = curReportItemData.HeadText;

            if (curReportItemData.DataComponent != string.Empty)
            {
                txt_dataItemComponent.Text = curReportItemData.DataComponent + "+";
            }
            else
            {
                txt_dataItemComponent.Text = curReportItemData.DataComponent;
            }

            nud_floatCount.Value = curReportItemData.floatCount;
            txt_unit.Text = curReportItemData.unit;
        }

  

        private void ckb_saveOnSameReport_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_saveOnSameReport.Checked)
            {
                ProbeDataReport.reportParam.isSaveOnSameReport = true;
            }
            else
            {
                ProbeDataReport.reportParam.isSaveOnSameReport = false;
            }
        }

        private void ckb_isOutReport_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_isOutReport.Checked)
            {
                ProbeDataReport.reportParam.isOutReport = true;
            }
            else
            {
                ProbeDataReport.reportParam.isOutReport = false;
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

        private void btn_addNewItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dtgv_resultClass.Rows.Count; i++)
            {
                if (dtgv_resultClass.Rows[i].Cells["col_reportItemName"].Value.ToString() == txt_newReportItemName.Text)
                {
                    MessageBox.Show("已存在相同的报表项");
                    return;
                }
            }
            ReportItemModel reportItemData = new ReportItemModel();
            reportItemData.HeadText = txt_newReportItemName.Text;
            if (rbtn_insertLastRow.Checked)
            {
                ProbeDataReport.reportDataCols.Add(reportItemData);
            }
            else
            {
                ProbeDataReport.reportDataCols.Insert(Convert.ToInt16(nud_insertRowIndex.Value) - 1, reportItemData);
            }

        }

        private void btn_getReportHeadText_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "请选择报表文件";
            string ReportModelFilePath = "";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                ReportModelFilePath = openFileDialog.FileName;
            }

            try
            {
                if (File.Exists(ReportModelFilePath))
                {
                    string HeadText;
                    string[] HeadTexts;
                    int length;
                    ProbeDataReport.reportDataCols.Clear();
                    ReportItemModel reportItemData;
                    using (StreamReader reader = new StreamReader(ReportModelFilePath, Encoding.Default))
                    {
                        int index = 0;
                        while (!reader.EndOfStream)
                        {
                            HeadText = reader.ReadLine();
                            if (index == nud_headTextIndex.Value)
                            {
                                if (HeadText != string.Empty)
                                {
                                    HeadTexts = HeadText.Split(txt_headTextSpiltSymbol.Text.ToCharArray());
                                    foreach (string item in HeadTexts)
                                    {
                                        reportItemData = new ReportItemModel();
                                        reportItemData.HeadText = item;
                                        ProbeDataReport.reportDataCols.Add(reportItemData);
                                    }
                                }
                                break;
                            }
                            index++;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载模板失败!!" + ex.ToString());
            }
        }

        private void btn_loadReportModel_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "请选择点测档案";
            string ReportModelFilePath = "";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                ReportModelFilePath = openFileDialog.FileName;
            }
            try
            {
                if (File.Exists(ReportModelFilePath))
                {
                    string HeadText;
                    string[] HeadTexts;
                    int length;
                    ProbeDataReport.reportDataCols.Clear();
                    ReportItemModel reportItemData;
                    using (StreamReader reader = new StreamReader(ReportModelFilePath, Encoding.Default))
                    {
                        while (!reader.EndOfStream)
                        {
                            HeadText = reader.ReadLine();
                            if (HeadText != string.Empty)
                            {
                                HeadTexts = HeadText.Split(',');
                                length = HeadTexts.Length;
                                reportItemData = new ReportItemModel();
                                switch (length)
                                {
                                    case 1:
                                        reportItemData.HeadText = HeadTexts[0];
                                        reportItemData.DataComponent = string.Empty;
                                        reportItemData.floatCount = 0;
                                        reportItemData.unit = "";
                                        break;
                                    case 2:
                                        reportItemData.HeadText = HeadTexts[0];
                                        reportItemData.DataComponent = HeadTexts[1];
                                        reportItemData.floatCount = 0;
                                        reportItemData.unit = "";
                                        break;
                                    case 3:
                                        reportItemData.HeadText = HeadTexts[0];
                                        reportItemData.DataComponent = HeadTexts[1];
                                        if (Regex.IsMatch(HeadTexts[2], @"^[+-]?\d*[.]?\d*$"))
                                        {
                                            reportItemData.floatCount = Convert.ToInt16(HeadTexts[2]);
                                        }
                                        else
                                        {
                                            reportItemData.floatCount = 0;
                                        }
                                        reportItemData.unit = "";
                                        break;
                                    case 4:
                                        reportItemData.HeadText = HeadTexts[0];
                                        reportItemData.DataComponent = HeadTexts[1];
                                        if (Regex.IsMatch(HeadTexts[2], @"^[+-]?\d*[.]?\d*$"))
                                        {
                                            reportItemData.floatCount = Convert.ToInt16(HeadTexts[2]);
                                        }
                                        else
                                        {
                                            reportItemData.floatCount = 0;
                                        }
                                        reportItemData.unit = HeadTexts[3];
                                        break;
                                    case 5:
                                        reportItemData.HeadText = HeadTexts[0];
                                        reportItemData.DataComponent = HeadTexts[1];
                                        if (Regex.IsMatch(HeadTexts[2], @"^[+-]?\d*[.]?\d*$"))
                                        {
                                            reportItemData.floatCount = Convert.ToInt16(HeadTexts[2]);
                                        }
                                        else
                                        {
                                            reportItemData.floatCount = 0;
                                        }
                                        reportItemData.unit = HeadTexts[3];

                                        reportItemData.IsOut = bool.Parse(HeadTexts[4]);
                                        break;
                                    default:
                                        reportItemData.HeadText = HeadTexts[0];
                                        reportItemData.DataComponent = HeadTexts[1];
                                        if (Regex.IsMatch(HeadTexts[2], @"^[+-]?\d*[.]?\d*$"))
                                        {
                                            reportItemData.floatCount = Convert.ToInt16(HeadTexts[2]);
                                        }
                                        else
                                        {
                                            reportItemData.floatCount = 0;
                                        }
                                        reportItemData.unit = HeadTexts[3];

                                        reportItemData.IsOut = bool.Parse(HeadTexts[4]);
                                        reportItemData.DataComponentWithBin = HeadTexts[5];
                                        break;
                                }
                                ProbeDataReport.reportDataCols.Add(reportItemData);
                            }
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载模板失败!!" + ex.ToString());
            }
        }

        private void btn_outReportModel_Click(object sender, EventArgs e)
        {
            string outPath;
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel文件(*.csv)|*.csv";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    outPath = saveFileDialog.FileName;

                    using (File.Create(outPath)) { }
                    using (StreamWriter fileWriter = new StreamWriter(outPath, false, Encoding.Default))
                    {
                        //数据写入
                        foreach (ReportItemModel item in ProbeDataReport.reportDataCols)
                        {
                            fileWriter.WriteLine(item.HeadText + "," + item.DataComponent + "," + item.floatCount.ToString() + "," + item.unit + "," + item.IsOut.ToString() + "," + item.DataComponentWithBin);
                        }

                        fileWriter.Flush();
                        fileWriter.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("输出模板失败!!" + ex.ToString());
                }

            }
        }

        private void btn_saveManager_Click(object sender, EventArgs e)
        {
            if (curReportItemData != null)
            {
                
                    if (txt_dataItemComponent.Text != string.Empty)
                    {
                        if (txt_dataItemComponent.Text.Last().Equals('+'))
                        {
                            curReportItemData.DataComponent = txt_dataItemComponent.Text.Substring(0, txt_dataItemComponent.Text.Length - 1);

                        }
                        else
                        {
                            curReportItemData.DataComponent = txt_dataItemComponent.Text;
                        }
                        curReportItemData.floatCount = Convert.ToInt16(nud_floatCount.Value);
                        curReportItemData.unit = txt_unit.Text;
                        UpdateGridView();
                    }
                    else
                    {
                        curReportItemData.DataComponent = "0";
                        curReportItemData.floatCount = Convert.ToInt16(nud_floatCount.Value);
                        curReportItemData.unit = txt_unit.Text;
                        UpdateGridView();
                    }

           
            }
        }
    }
}
