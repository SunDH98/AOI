using OutReportManager.ProbeForm;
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

namespace OutReportManager
{
    public partial class FormNoCombineProbeFile : UserControl
    {
        public FormNoCombineProbeFile(ProbeFile.NoCombineProbeFile probeReport, OutResultFileHelperParam outReportHelperParam)
        {
            InitializeComponent();
            this.outReportHelperParam = outReportHelperParam;
            this.probeReport = probeReport;
            ppgt_param.SelectedObject = probeReport.ProbeFileParam;
            Init();
        }
        OutResultFileHelperParam outReportHelperParam;
        ProbeFile.NoCombineProbeFile probeReport;
        /// <summary>
        /// 选中的网格前标题行
        /// </summary>
        private DataGridViewRow fontViewRow;

        /// <summary>
        /// 当前选中的报表单项
        /// </summary>
        private ProbeFontItemModel curProbeFontItemData;

        /// <summary>
        /// 选中的网格前标题行
        /// </summary>
        private DataGridViewRow ViewRow;

        /// <summary>
        /// 当前选中的报表单项
        /// </summary>
        private ProbeItemModel curProbeItemData;
        /// <summary>
        /// 初始化
        /// </summary>
        private void Init()
        {

            string[] strs = Enum.GetNames(typeof(PublicReportData));
            foreach (var item in strs)
            {
                lbx_publicFontDataFromItem.Items.Add(item);
            }

            foreach (var item in probeReport.fontDataItemCols)
            {
                dtgv_fontMes.Rows.Add(item.HeadText, item.DataComponent);
            }

            strs = Enum.GetNames(typeof(PublicProbeData));
            foreach (var item in strs)
            {
                lbx_publicDataFormItem.Items.Add(item);
            }

            foreach (var item in probeReport.DataItemCols)
            {
                dtgv_mes.Rows.Add(item.HeadText, item.DataComponent);
            }
        
            ckb_isOutProbeFile.Checked = probeReport.ProbeFileParam.IsOutFile;
    

        }


        private void btn_addNewFontItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dtgv_fontMes.Rows.Count; i++)
            {
                if (dtgv_fontMes.Rows[i].Cells["col_fontHeadText"].Value.ToString() == txt_newFontItemName.Text.Trim() && dtgv_fontMes.Rows[i].Cells["col_fontHeadText"].Value.ToString() != string.Empty)
                {
                    MessageBox.Show("已存在相同的报表项");
                    return;
                }
            }
            ProbeFontItemModel fontItemData = new ProbeFontItemModel();
            fontItemData.HeadText = txt_newFontItemName.Text;

            probeReport.fontDataItemCols.Add(fontItemData);

            dtgv_fontMes.Rows.Add(fontItemData.HeadText, "");
        }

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
            probeReport.fontDataItemCols.RemoveAt(index);
        }

        private void dtgv_fontMes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            fontViewRow = dtgv_fontMes.CurrentRow;
            curProbeFontItemData = probeReport.fontDataItemCols[fontViewRow.Index];
            lbl_selectFontItem.Text = curProbeFontItemData.HeadText;
            txt_fontDataItemComponent.Text = curProbeFontItemData.DataComponent;
            txt_unit.Text = curProbeFontItemData.SplitSymbol;
        }

        private void lbx_publicFontDataFromItem_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string str = txt_fontDataItemComponent.Text;
            str += lbx_publicFontDataFromItem.SelectedItem.ToString();
            txt_fontDataItemComponent.Text = str;
        }

        private void btn_saveFontManager_Click(object sender, EventArgs e)
        {
            if (curProbeFontItemData != null)
            {
                if (txt_unit.Text.ToString()==string.Empty)
                {
                    curProbeFontItemData.SplitSymbol = " ";
                }
                else
                {
                    curProbeFontItemData.SplitSymbol = txt_unit.Text.ToString();
                }
                curProbeFontItemData.DataComponent = txt_fontDataItemComponent.Text;
                UpdateFontGridView();
            }
        }


        private void UpdateFontGridView()
        {
            if (fontViewRow != null)
            {
                fontViewRow.Cells["col_fontHeadText"].Value = lbl_selectFontItem.Text;
                fontViewRow.Cells["col_fontData"].Value = txt_fontDataItemComponent.Text;
            }
        }
        private void UpdateGridView()
        {
            if (ViewRow != null)
            {
                ViewRow.Cells["col_headText"].Value = lbl_selectItem.Text;
                ViewRow.Cells["col_data"].Value = txt_dataItemComponent.Text;
            }
        }

        private void btn_saveManager_Click(object sender, EventArgs e)
        {
            if (curProbeItemData != null)
            {
                curProbeItemData.DataComponent = txt_dataItemComponent.Text;
                UpdateGridView();
            }
        }

        private void btn_addNewItem_Click(object sender, EventArgs e)
        {
            //for (int i = 0; i < dtgv_mes.Rows.Count; i++)
            //{
            //    if (dtgv_mes.Rows[i].Cells["col_headText"].Value.ToString() == txt_newItemName.Text.Trim())
            //    {
            //        MessageBox.Show("已存在相同的报表项");
            //        return;
            //    }
            //}
            ProbeItemModel fontItemData = new ProbeItemModel();
            fontItemData.HeadText = txt_newItemName.Text;

            probeReport.DataItemCols.Add(fontItemData);

            dtgv_mes.Rows.Add(fontItemData.HeadText, "");
        }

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
            probeReport.DataItemCols.RemoveAt(index);
        }

        private void dtgv_mes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ViewRow = dtgv_mes.CurrentRow;
            curProbeItemData = probeReport.DataItemCols[ViewRow.Index];
            lbl_selectItem.Text = curProbeItemData.HeadText;
            txt_dataItemComponent.Text = curProbeItemData.DataComponent;
        }

        private void lbx_publicDataFormItem_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string str = txt_dataItemComponent.Text;
            str += lbx_publicDataFormItem.SelectedItem.ToString();
            txt_dataItemComponent.Text = str;
        }

        private void btn_loadProbeHeadModel_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "请选择点测标题档案";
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
                probeReport.fontDataItemCols.Clear();
                ProbeFontItemModel reportItemData;
                using (StreamReader reader = new StreamReader(ReportModelFilePath, Encoding.Default))
                {
                    while (!reader.EndOfStream)
                    {
                        HeadText = reader.ReadLine();
                        if (HeadText != string.Empty)
                        {
                            HeadTexts = HeadText.Split(',');
                            length = HeadTexts.Length;
                            reportItemData = new ProbeFontItemModel();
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
                            probeReport.fontDataItemCols.Add(reportItemData);
                        }
                    }

                }

                dtgv_fontMes.Rows.Clear();
                foreach (var item in probeReport.fontDataItemCols)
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
                    foreach (ProbeFontItemModel item in probeReport.fontDataItemCols)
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
                probeReport.DataItemCols.Clear();
                ProbeItemModel reportItemData;
                using (StreamReader reader = new StreamReader(ReportModelFilePath, Encoding.Default))
                {
                    while (!reader.EndOfStream)
                    {
                        HeadText = reader.ReadLine();
                        if (HeadText != string.Empty)
                        {
                            HeadTexts = HeadText.Split(',');
                            length = HeadTexts.Length;
                            reportItemData = new ProbeItemModel();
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
                            probeReport.DataItemCols.Add(reportItemData);
                        }
                    }

                }

                dtgv_mes.Rows.Clear();
                foreach (var item in probeReport.DataItemCols)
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
                    foreach (ProbeItemModel item in probeReport.DataItemCols)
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
            probeReport.ProbeFileParam.IsOutFile = ckb_isOutProbeFile.Checked;
        }

        private void btn_aoiDefect_Click(object sender, EventArgs e)
        {
            Form_AOIDefectBinManager form_AOIDefectBinManager = new Form_AOIDefectBinManager(probeReport.ProbeFileParam.AOISpecialDefectBinSets, outReportHelperParam.BList_InspectBinWithMethTypes, null);
            form_AOIDefectBinManager.ShowDialog();
        }

        private void ppgt_param_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer2_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }
    }
}
