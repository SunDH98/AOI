using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OutReportManager.Measure
{
    public partial class FormMeasureReport : UserControl
    {
        public FormMeasureReport(MeasureReportFile Report, OutResultFileHelperParam outReportHelperParam)
        {
            InitializeComponent();
            this.outReportHelperParam = outReportHelperParam;
            this.Report = Report;

            Init();
        }
        OutResultFileHelperParam outReportHelperParam;
        //量测报表数据
        MeasureReportFile Report;
        /// <summary>
        /// 选中的网格前标题行
        /// </summary>
        private DataGridViewRow fontViewRow;

        /// <summary>
        /// 当前选中的报表单项
        /// </summary>
        private MeasureFontItemModel curProbeFontItemData;

        /// <summary>
        /// 选中的网格前标题行
        /// </summary>
        private DataGridViewRow ViewRow;

        /// <summary>
        /// 当前选中的报表单项
        /// </summary>
        private MeasureItemModel curProbeItemData;
        /// <summary>
        /// 初始化
        /// </summary>
        private void Init()
        {
            //生成公共数据配置
            string[] strs = Enum.GetNames(typeof(PublicMeasureReportData));
            lbx_publicFontDataFromItem.Items.Clear ();
            foreach (var item in strs)
            {
                lbx_publicFontDataFromItem.Items.Add(item);
            }
            dtgv_fontMes.Rows.Clear ();
            foreach (var item in Report.fontDataItemCols)
            {
                dtgv_fontMes.Rows.Add(item.HeadText, item.DataComponent);
            }

            strs = Enum.GetNames (typeof (PublicMeasureData));
            lbx_publicDataFormItem.Items.Clear ();
            foreach (var item in strs)
            {
                //添加点测各项数据项
                lbx_publicDataFormItem.Items.Add (item);
            }
            dtgv_mes.Rows.Clear ();
            foreach (var item in Report.DataItemCols)
            {
                dtgv_mes.Rows.Add(item.HeadText, item.DataComponent);
            }
            txt_LocalOKPath.Text = Report.measureFileParam.FileLocaOKPath;
            txt_uploadPath.Text = Report.measureFileParam.FileUploadPath;
            txt_localNGPath.Text = Report.measureFileParam.FileLocaNGPath;
            ckb_isOutProbeFile.Checked = Report.measureFileParam.IsOutFile;
            checkBox_isSameFile.Checked = Report.measureFileParam.IsTheSameFile;
        }

        //添加报表头
        private void btn_addNewFontItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dtgv_fontMes.Rows.Count; i++)
            {
                if (dtgv_fontMes.Rows[i].Cells["col_fontHeadText"].Value.ToString() == txt_newFontItemName.Text.Trim())
                {
                    MessageBox.Show("已存在相同的报表项");
                    return;
                }
            }
            MeasureFontItemModel fontItemData = new MeasureFontItemModel ();
            fontItemData.HeadText = txt_newFontItemName.Text;

            Report.fontDataItemCols.Add(fontItemData);

            dtgv_fontMes.Rows.Add(fontItemData.HeadText, "");
        }
        //删除报表头
        private void btn_delSelectFontItem_Click(object sender, EventArgs e)
        {
            if (fontViewRow == null)
            {
                MessageBox.Show("未选中检测项");
                return;
            }
            int index = fontViewRow.Index;
            if (index == -1)
            {
                MessageBox.Show("未选中检测项");
                return;

            }
            dtgv_fontMes.Rows.RemoveAt(index);
            Report.fontDataItemCols.RemoveAt(index);
        }

        //单击选中报表头响应
        private void dtgv_fontMes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            fontViewRow = dtgv_fontMes.CurrentRow;
            curProbeFontItemData = Report.fontDataItemCols[fontViewRow.Index];
            lbl_selectFontItem.Text = curProbeFontItemData.HeadText;
            txt_fontDataItemComponent.Text = curProbeFontItemData.DataComponent;
        }
        //双击添加报表数据
        private void lbx_publicFontDataFromItem_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string str = txt_fontDataItemComponent.Text;
            str += lbx_publicFontDataFromItem.SelectedItem.ToString();
            txt_fontDataItemComponent.Text = str;
        }
        //记录报表组项数据
        private void btn_saveFontManager_Click(object sender, EventArgs e)
        {
            if (curProbeFontItemData != null)
            {
                curProbeFontItemData.DataComponent = txt_fontDataItemComponent.Text;
                UpdateFontGridView();
            }
        }

        //更新前置项设置
        private void UpdateFontGridView()
        {
            if (fontViewRow != null)
            {
                fontViewRow.Cells["col_fontHeadText"].Value = lbl_selectFontItem.Text;
                fontViewRow.Cells["col_fontData"].Value = txt_fontDataItemComponent.Text;
            }
        }
        //更新数据项
        private void UpdateGridView()
        {
            if (ViewRow != null)
            {
                ViewRow.Cells["col_headText"].Value = lbl_selectItem.Text;
                ViewRow.Cells["col_data"].Value = txt_dataItemComponent.Text;
            }
        }
        //记录数据项
        private void btn_saveManager_Click(object sender, EventArgs e)
        {
            if (curProbeItemData != null)
            {
                curProbeItemData.DataComponent = txt_dataItemComponent.Text;
                UpdateGridView();
            }
        }
        //添加数据项每项
        private void btn_addNewItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dtgv_mes.Rows.Count; i++)
            {
                if (dtgv_mes.Rows[i].Cells["col_headText"].Value.ToString() == txt_newItemName.Text.Trim())
                {
                    MessageBox.Show("已存在相同的报表项");
                    return;
                }
            }
            MeasureItemModel DataItemData = new MeasureItemModel ();
            DataItemData.HeadText = txt_newItemName.Text;

            Report.DataItemCols.Add(DataItemData);

            dtgv_mes.Rows.Add(DataItemData.HeadText, "");
        }
        //删除选中项数据项
        private void btn_delSelectItem_Click(object sender, EventArgs e)
        {
            if (ViewRow == null)
            {
                MessageBox.Show("未选中项");
                return;
            }
            int index = ViewRow.Index;
            if (index == -1)
            {
                MessageBox.Show("未选中项");
                return;

            }
            dtgv_mes.Rows.RemoveAt(index);
            Report.DataItemCols.RemoveAt(index);
        }
        //选中数据项
        private void dtgv_mes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ViewRow = dtgv_mes.CurrentRow;
            curProbeItemData = Report.DataItemCols[ViewRow.Index];
            lbl_selectItem.Text = curProbeItemData.HeadText;
            txt_dataItemComponent.Text = curProbeItemData.DataComponent;
        }
        //双击选中数据
        private void lbx_publicDataFormItem_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string str = txt_dataItemComponent.Text;
            str += lbx_publicDataFormItem.SelectedItem.ToString();
            txt_dataItemComponent.Text = str;
        }
        //加载模板
        private void btn_loadProbeHeadModel_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "请选择量测标题档案";
            string ReportModelFilePath = "";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                ReportModelFilePath = openFileDialog.FileName;
            }
            if (File.Exists(ReportModelFilePath))
            {
                string HeadText;
                string[] HeadTexts;
                int length;
                Report.fontDataItemCols.Clear();
                MeasureFontItemModel reportItemData;
                using (StreamReader reader = new StreamReader(ReportModelFilePath, Encoding.Default))
                {
                    while (!reader.EndOfStream)
                    {
                        HeadText = reader.ReadLine();
                        if (HeadText != string.Empty)
                        {
                            HeadTexts = HeadText.Split(',');
                            length = HeadTexts.Length;
                            reportItemData = new MeasureFontItemModel ();
                            switch (length)
                            {
                                case 1:
                                    reportItemData.HeadText = HeadTexts[0];
                                    reportItemData.DataComponent = string.Empty;
                                    break;

                                default:
                                    reportItemData.HeadText = HeadTexts[0];
                                    reportItemData.DataComponent = HeadTexts[1];
                                    break;
                            }
                            Report.fontDataItemCols.Add(reportItemData);
                        }
                    }

                }

                dtgv_fontMes.Rows.Clear();
                foreach (var item in Report.fontDataItemCols)
                {
                    dtgv_fontMes.Rows.Add(item.HeadText, item.DataComponent);
                }
            }
        }

        private void btn_outProbeHeadModel_Click(object sender, EventArgs e)
        {
            string outPath;
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel文件(*.csv)|*.csv";
            if (saveFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                outPath = saveFileDialog.FileName;

                using (File.Create(outPath)) { }
                using (StreamWriter fileWriter = new StreamWriter(outPath, false, Encoding.Default))
                {
                    //数据写入
                    foreach (MeasureFontItemModel item in Report.fontDataItemCols)
                    {
                        fileWriter.WriteLine(item.HeadText + "," + item.DataComponent);
                    }

                    fileWriter.Flush();
                    fileWriter.Close();
                }
            }
        }

        private void btn_loadProbeDataModel_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "请选择点测内容档案";
            string ReportModelFilePath = "";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                ReportModelFilePath = openFileDialog.FileName;
            }
            if (File.Exists(ReportModelFilePath))
            {
                string HeadText;
                string[] HeadTexts;
                int length;
                Report.DataItemCols.Clear();
                MeasureItemModel reportItemData;
                using (StreamReader reader = new StreamReader(ReportModelFilePath, Encoding.Default))
                {
                    while (!reader.EndOfStream)
                    {
                        HeadText = reader.ReadLine();
                        if (HeadText != string.Empty)
                        {
                            HeadTexts = HeadText.Split(',');
                            length = HeadTexts.Length;
                            reportItemData = new MeasureItemModel ();
                            switch (length)
                            {
                                case 1:
                                    reportItemData.HeadText = HeadTexts[0];
                                    reportItemData.DataComponent = string.Empty;
                                    break;

                                default:
                                    reportItemData.HeadText = HeadTexts[0];
                                    reportItemData.DataComponent = HeadTexts[1];
                                    break;
                            }
                            Report.DataItemCols.Add(reportItemData);
                        }
                    }

                }

                dtgv_mes.Rows.Clear();
                foreach (var item in Report.DataItemCols)
                {
                    dtgv_mes.Rows.Add(item.HeadText, item.DataComponent);
                }
            }
        }

        private void btn_outProbeDataModel_Click(object sender, EventArgs e)
        {
            string outPath;
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel文件(*.csv)|*.csv";
            if (saveFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                outPath = saveFileDialog.FileName;

                using (File.Create(outPath)) { }
                using (StreamWriter fileWriter = new StreamWriter(outPath, false, Encoding.Default))
                {
                    //数据写入
                    foreach (MeasureItemModel item in Report.DataItemCols)
                    {
                        fileWriter.WriteLine(item.HeadText + "," + item.DataComponent);
                    }

                    fileWriter.Flush();
                    fileWriter.Close();
                }
            }
        }

        private void ckb_isOutProbeFile_CheckedChanged(object sender, EventArgs e)
        {
            Report.measureFileParam.IsOutFile = ckb_isOutProbeFile.Checked;
        }
        private void checkBox_SameFile_CheckedChanged(object sender, EventArgs e)
            {
            Report.measureFileParam.IsTheSameFile = checkBox_isSameFile.Checked;
            }
        private void txt_LocalOKPath_MouseLeave(object sender, EventArgs e)
        {
            Report.measureFileParam.FileLocaOKPath = txt_LocalOKPath.Text;
        }

        private void txt_localNGPath_MouseLeave(object sender, EventArgs e)
        {
            Report.measureFileParam.FileLocaNGPath = txt_localNGPath.Text;
        }

        private void txt_uploadPath_MouseLeave(object sender, EventArgs e)
        {
            Report.measureFileParam.FileUploadPath = txt_uploadPath.Text;
        }

       
        }
}
