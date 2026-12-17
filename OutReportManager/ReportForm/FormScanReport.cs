using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OutReportManager.Report;
using System.IO;

namespace OutReportManager
{
    public partial class FormScanReport : UserControl
    {
        public enum ManagerDataType
        {
            方法名,
            Bin值,
        }
        public FormScanReport(ScanReport scanReport, OutResultFileHelperParam outReportHelperParam)
        {
            InitializeComponent();
            ScanReport = scanReport;
            this.outReportHelperParam = outReportHelperParam;
            Init();
        }

        OutResultFileHelperParam outReportHelperParam;
        ScanReport ScanReport;
        ManagerDataType managerDataType = ManagerDataType.方法名;


        /// <summary>
        /// 当前选中的报表单项
        /// </summary>
        private ScanReportFontItemModel curFontItemData;

        /// <summary>
        /// 当前选中的报表单项
        /// </summary>
        private ScanReportDataHeadTextModel curDataHeadTextModel;

        /// <summary>
        /// 选中的网格前标题行
        /// </summary>
        private DataGridViewRow dataHeadViewRow;
        /// <summary>
        /// 选中的网格前标题行
        /// </summary>
        private DataGridViewRow fontViewRow;



        /// <summary>
        /// 当前选中的报表单项
        /// </summary>
        private ReportItemModel curReportItemData;

        /// <summary>
        /// 选中的网格行
        /// </summary>
        private DataGridViewRow dataViewRow;
        /// <summary>
        /// 选中的网格行
        /// </summary>
        private DataGridViewRow dataBinViewRow;

        private void Init()
        {
            dtgv_binResultClass.AutoGenerateColumns = false;
            dtgv_resultClass.AutoGenerateColumns = false;

            string[] strs = Enum.GetNames(typeof(PublicReportData));
            foreach (var item in strs)
            {
                lbx_publicDataFromItem.Items.Add(item);
            }

            string[] type = Enum.GetNames(typeof(ReportDataCalType));
            foreach (var item in type)
            {
                cbx_reportDataCalType.Items.Add(item);
            }

            strs = Enum.GetNames(typeof(PublicReportData));
            foreach (var item in strs)
            {
                lbx_publicFontDataFromItem.Items.Add(item);
            }
            strs = Enum.GetNames(typeof(ScanDefectData));
            foreach (var item in strs)
            {
                lbx_publicDataFormItem.Items.Add(item);
            }

            InitInspectClassView();
       
            cbx_reportDataCalType.SelectedItem = ScanReport.reportParam.reportDataCalType.ToString();
           
            dtgv_fontMes.DataSource = ScanReport.FontItemModel;
            dtgv_mes.DataSource = ScanReport.DataHeadTextModel;
            dtgv_resultClass.DataSource = ScanReport.reportDataCols;
            dtgv_binResultClass.DataSource = ScanReport.reportDataCols;

        }
        private void InitInspectClassView()
        {
            #region 方法类型
            foreach (var item in outReportHelperParam.BList_InspectMethTypes)
            {
                try
                {
                    TabPage tbp_platType = new TabPage();
                    TabPage tbp_inspectItem = new TabPage();

                    string name = string.Empty;
                    string[] inspectClass = item.Split('&');
                    for (int i = 0; i < inspectClass.Length; i++)
                    {
                        switch (i)
                        {
                            case 0://类型
                                if (tbc_inspectClass.TabPages.Count > 0)
                                {
                                    for (int c = 0; c < tbc_inspectClass.TabPages.Count; c++)
                                    {
                                        if (tbc_inspectClass.TabPages[c].Text == inspectClass[i])
                                        {
                                            tbp_platType = tbc_inspectClass.TabPages[c];
                                            break;
                                        }
                                        if (c == tbc_inspectClass.TabPages.Count - 1)
                                        {
                                            tbp_platType = new TabPage();
                                            TabControl tabControl = new TabControl();
                                            tabControl.Dock = DockStyle.Fill;
                                            tbp_platType.Controls.Add(tabControl);
                                            tbp_platType.Text = inspectClass[i];
                                            tbc_inspectClass.TabPages.Add(tbp_platType);
                                        }
                                    }

                                }
                                else
                                {
                                    tbp_platType = new TabPage();
                                    tbp_platType.Text = inspectClass[i];
                                    TabControl tabControl = new TabControl();
                                    tabControl.Dock = DockStyle.Fill;
                                    tbp_platType.Controls.Add(tabControl);
                                    tbc_inspectClass.TabPages.Add(tbp_platType);
                                }
                                continue;
                            case 1://item
                                TabControl tbc_inspectItem = (TabControl)tbp_platType.Controls[0];
                                if (tbc_inspectItem.TabPages.Count > 0)
                                {
                                    for (int c = 0; c < tbc_inspectItem.TabPages.Count; c++)
                                    {
                                        if (tbc_inspectItem.TabPages[c].Text == inspectClass[i])
                                        {
                                            tbp_inspectItem = tbc_inspectItem.TabPages[c];
                                            break;
                                        }
                                        if (c == tbc_inspectItem.TabPages.Count - 1)
                                        {
                                            tbp_inspectItem = new TabPage();
                                            tbp_inspectItem.Text = inspectClass[i];
                                            ListView list_class = new ListView();
                                            list_class.Dock = DockStyle.Fill;
                                            list_class.DoubleClick += list_Class_DoubleClick;
                                            tbp_inspectItem.Controls.Add(list_class);
                                            tbc_inspectItem.TabPages.Add(tbp_inspectItem);
                                        }
                                    }

                                }
                                else
                                {
                                    tbp_inspectItem = new TabPage();
                                    tbp_inspectItem.Text = inspectClass[i];
                                    ListView list_class = new ListView();
                                    list_class.Dock = DockStyle.Fill;
                                    list_class.DoubleClick += list_Class_DoubleClick;
                                    tbp_inspectItem.Controls.Add(list_class);
                                    tbc_inspectItem.TabPages.Add(tbp_inspectItem);
                                }
                                continue;
                            default:
                                break;
                        }
                        for (int b = i; b < inspectClass.Length; b++)
                        {
                            name += inspectClass[b];
                            if (b != inspectClass.Length - 1)
                            {
                                name += '&';
                            }
                        }
                        break;
                    }

                    ListView list_inspectClass = (ListView)tbp_inspectItem.Controls[0];
                    list_inspectClass.View = View.List;

                    ListViewItem lsvi_class = new ListViewItem();
                    lsvi_class.Text = name;
                    lsvi_class.Tag = item;

                    list_inspectClass.Items.Add(lsvi_class);

                }
                catch (Exception)
                {
                    throw;
                }

            }
            #endregion
            #region Bin分类
            if (outReportHelperParam.BList_InspectMethBin.Count == outReportHelperParam.BList_InspectMethTypes.Count)
            {
                outReportHelperParam.List_InspectMethSingleBin.Clear();
                trev_binType.Nodes.Clear();
                for (int i = 0; i < outReportHelperParam.BList_InspectMethBin.Count; i++)
                {
                    TreeNode[] trees = trev_binType.Nodes.Find(outReportHelperParam.BList_InspectMethBin[i], false);

                    if (trees.Length == 1)
                    {
                        trees[0].Nodes.Add(outReportHelperParam.BList_InspectMethTypes[i]);
                    }
                    else
                    {
                        TreeNode tn = new TreeNode(outReportHelperParam.BList_InspectMethBin[i]);
                        outReportHelperParam.List_InspectMethSingleBin.Add(outReportHelperParam.BList_InspectMethBin[i]);
                        tn.Name = outReportHelperParam.BList_InspectMethBin[i];
                        tn.Nodes.Add(outReportHelperParam.BList_InspectMethTypes[i]);
                        trev_binType.Nodes.Add(tn);
                    }

                }
                trev_binType.ExpandAll();
            }

            #endregion
        }
        private void list_Class_DoubleClick(object sender, EventArgs e)
        {
            ListView listView = (ListView)sender;
            if (managerDataType == ManagerDataType.方法名)
            {
                string mes = txt_DataItemComponent.Text;
                mes += listView.SelectedItems[0].Tag.ToString() + "+";
                txt_DataItemComponent.Text = mes;
            }
        }

        private void dtgv_fontMes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            fontViewRow = dtgv_fontMes.CurrentRow;
            curFontItemData = ScanReport.FontItemModel[fontViewRow.Index];
            lbl_selectFontItem.Text = curFontItemData.HeadText;
            txt_fontDataItemComponent.Text = curFontItemData.DataComponent;
            txt_unit.Text = curFontItemData.SplitSymbol;
        }

        private void btn_saveFontManager_Click(object sender, EventArgs e)
        {
            if (curFontItemData != null)
            {
                if (txt_unit.Text.ToString() == string.Empty)
                {
                    curFontItemData.SplitSymbol = " ";
                }
                else
                {
                    curFontItemData.SplitSymbol = txt_unit.Text.ToString();
                }
                curFontItemData.DataComponent = txt_fontDataItemComponent.Text;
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
            if (dataHeadViewRow != null)
            {
                dataHeadViewRow.Cells["col_headText"].Value = lbl_selectHeadTextItem.Text;
                dataHeadViewRow.Cells["col_data"].Value = txt_headTextDataItemComponent.Text;
            }
        }

        private void UpdateDataGridView()
        {
         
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
            ScanReportFontItemModel fontItemData = new ScanReportFontItemModel();
            fontItemData.HeadText = txt_newFontItemName.Text;

            ScanReport.FontItemModel.Add(fontItemData);

            //dtgv_fontMes.Rows.Add(fontItemData.HeadText, "");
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
            ScanReport.FontItemModel.RemoveAt(index);
        }

        private void lbx_publicFontDataFromItem_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string str = txt_fontDataItemComponent.Text;
            str += lbx_publicFontDataFromItem.SelectedItem.ToString();
            txt_fontDataItemComponent.Text = str;
        }

        private void btn_saveManager_Click(object sender, EventArgs e)
        {
            if (curDataHeadTextModel != null)
            {
                curDataHeadTextModel.DataComponent = txt_headTextDataItemComponent.Text;
                UpdateGridView();
            }
        }

        private void btn_addNewItem_Click(object sender, EventArgs e)
        {
            ScanReportDataHeadTextModel fontItemData = new ScanReportDataHeadTextModel();
            fontItemData.HeadText = txt_newHeadTextItemName.Text;

            ScanReport.DataHeadTextModel.Add(fontItemData);

            //dtgv_mes.Rows.Add(fontItemData.HeadText, "");
        }

        private void btn_delSelectItem_Click(object sender, EventArgs e)
        {
            if (dataHeadViewRow == null)
            {
                MessageBox.Show("未选中项");
                return;
            }
            int index = dataHeadViewRow.Index;
            if (index == -1)
            {
                MessageBox.Show("未选中项");
                return;

            }
            //dtgv_mes.Rows.RemoveAt(index);
            ScanReport.DataHeadTextModel.RemoveAt(index);
        }

        private void button2_Click(object sender, EventArgs e)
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
                ScanReport.reportDataCols.Add(reportItemData);
            }
            else
            {
                ScanReport.reportDataCols.Insert(Convert.ToInt16(nud_insertRowIndex.Value) - 1, reportItemData);
            }
        }

        private void dtgv_resultClass_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataViewRow = dtgv_resultClass.CurrentRow;
            curReportItemData = ScanReport.reportDataCols[dataViewRow.Index];
            lbl_selectItem.Text = curReportItemData.HeadText;

            if (curReportItemData.DataComponent != string.Empty)
            {
                txt_DataItemComponent.Text = curReportItemData.DataComponent + "+";
            }
            else
            {
                txt_DataItemComponent.Text = curReportItemData.DataComponent;
            }

            nud_floatCount.Value = curReportItemData.floatCount;
            txt_unit.Text = curReportItemData.unit;
        }

        private void dtgv_binResultClass_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataBinViewRow = dtgv_binResultClass.CurrentRow;
            curReportItemData = ScanReport.reportDataCols[dataBinViewRow.Index];
            lbl_selectItem.Text = curReportItemData.HeadText;

            if (curReportItemData.DataComponentWithBin != string.Empty)
            {
                txt_DataItemComponent.Text = curReportItemData.DataComponentWithBin + "+";
            }
            else
            {
                txt_DataItemComponent.Text = curReportItemData.DataComponentWithBin;
            }

            nud_floatCount.Value = curReportItemData.floatCount;
            txt_unit.Text = curReportItemData.unit;
        }

        private void tbc_reportColDatas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tbc_reportColDatas.SelectedIndex != -1)
            {
                tbc_methColType.SelectedIndex = tbc_reportColDatas.SelectedIndex;
                if (tbc_reportColDatas.SelectedIndex == 0)
                {
                    managerDataType = ManagerDataType.方法名;
                }
                else if (tbc_reportColDatas.SelectedIndex == 1)
                {
                    managerDataType = ManagerDataType.Bin值;
                }

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (curReportItemData != null)
            {
                if (managerDataType == ManagerDataType.方法名)
                {
                    if (txt_DataItemComponent.Text != string.Empty)
                    {
                        if (txt_DataItemComponent.Text.Last().Equals('+'))
                        {
                            curReportItemData.DataComponent = txt_DataItemComponent.Text.Substring(0, txt_DataItemComponent.Text.Length - 1);

                        }
                        else
                        {
                            curReportItemData.DataComponent = txt_DataItemComponent.Text;
                        }
                        curReportItemData.floatCount = Convert.ToInt16(nud_floatCount.Value);
                        curReportItemData.unit = txt_unit.Text;
                        UpdateDataGridView();
                    }
                    else
                    {
                        curReportItemData.DataComponent = "0";
                        curReportItemData.floatCount = Convert.ToInt16(nud_floatCount.Value);
                        curReportItemData.unit = txt_unit.Text;
                        UpdateDataGridView();
                    }

                }
                else if (managerDataType == ManagerDataType.Bin值)
                {
                    if (txt_DataItemComponent.Text != string.Empty)
                    {
                        if (txt_DataItemComponent.Text.Last().Equals('+'))
                        {
                            curReportItemData.DataComponentWithBin = txt_DataItemComponent.Text.Substring(0, txt_DataItemComponent.Text.Length - 1);

                        }
                        else
                        {
                            curReportItemData.DataComponentWithBin = txt_DataItemComponent.Text;
                        }
                        curReportItemData.floatCount = Convert.ToInt16(nud_floatCount.Value);
                        curReportItemData.unit = txt_unit.Text;
                        UpdateDataGridView();
                    }
                    else
                    {
                        curReportItemData.DataComponentWithBin = "0";
                        curReportItemData.floatCount = Convert.ToInt16(nud_floatCount.Value);
                        curReportItemData.unit = txt_unit.Text;
                        UpdateDataGridView();
                    }
                }
            }
        }

        private void btnCheckinspectItems_Click(object sender, EventArgs e)
        {
            List<string> strListInspect = new List<string>();
            List<string> strListReport = new List<string>();

            for (int i = 0; i < ScanReport.reportDataCols.Count; i++)
            {
                curReportItemData = ScanReport.reportDataCols[i];
                if (curReportItemData.DataComponent != string.Empty)
                {
                    string item = curReportItemData.DataComponent;
                    string[] inspectClass = item.Split('+', '-', '(', ')', '*', '/');
                    for (int j = 0; j < inspectClass.Length; j++)
                    {
                        if (inspectClass[j] != "0" && inspectClass[j] != "")
                            strListReport.Add(inspectClass[j]);
                    }

                }
                else
                {
                    //txt_dataItemComponent.Text = curReportItemData.DataComponent;
                }
            }
            foreach (var item in outReportHelperParam.BList_InspectMethTypes)
            {
                if (strListReport.Contains(item))
                {
                    //strListReport.Remove(item);
                }
                else
                {
                    strListInspect.Add(item);//报表不包含的检测项
                }
            }
            string DataText = "";
            for (int i = 0; i < strListInspect.Count; i++)
            {
                if (DataText != "")
                    DataText = DataText + "  +  " + strListInspect[i];
                else
                    DataText = DataText + strListInspect[i];
            }

            DataText = DataText + "*********************";

            for (int i = 0; i < strListReport.Count(); i++)
            {
                int num = strListReport.Count(t => t == strListReport[i]);
                if (num > 1)
                    DataText = DataText + "+" + num + "*" + strListReport[i];
            }

            txt_headTextDataItemComponent.Text = DataText;
        }

        private void btn_delItem_Click(object sender, EventArgs e)
        {
            if (dataViewRow == null)
            {
                MessageBox.Show("未选中检测项");
                return;
            }
            int index = dataViewRow.Index;
            if (index == -1)
            {
                MessageBox.Show("未选中检测项");
                return;

            }
            ScanReport.reportDataCols.RemoveAt(index);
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
                    ScanReport.reportDataCols.Clear();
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
                                        ScanReport.reportDataCols.Add(reportItemData);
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

        private void cbx_reportDataCalType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_reportDataCalType.SelectedIndex != -1)
            {
                ScanReport.reportParam.reportDataCalType = (ReportDataCalType)Enum.Parse(typeof(ReportDataCalType), cbx_reportDataCalType.SelectedItem.ToString());
            }

        }

        private void dtgv_mes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataHeadViewRow = dtgv_mes.CurrentRow;
            curDataHeadTextModel = ScanReport.DataHeadTextModel[dataHeadViewRow.Index];
            lbl_selectHeadTextItem.Text = curDataHeadTextModel.HeadText;
            txt_headTextDataItemComponent.Text = curDataHeadTextModel.DataComponent;
        }

        private void lbx_publicDataFormItem_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string str = txt_headTextDataItemComponent.Text;
            str += lbx_publicDataFormItem.SelectedItem.ToString();
            txt_headTextDataItemComponent.Text = str;
        }
       
    }
}
