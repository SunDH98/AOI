using OutReportManager.Report;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OutReportManager
{
    public partial class FormReport : UserControl
    {
        public enum ManagerDataType
        {
            方法名,
            Bin值,
        }

        public FormReport(Report.Report report,OutResultFileHelperParam outReportHelperParam)
        {
            InitializeComponent();
            this.report = report;
            this.outReportHelperParam = outReportHelperParam;
            Init();
        }
        private Report.Report report;

        OutResultFileHelperParam outReportHelperParam;

        /// <summary>
        /// 当前选中的报表单项
        /// </summary>
        private ReportItemModel curReportItemData;
        
        /// <summary>
        /// 选中的网格行
        /// </summary>
        private DataGridViewRow viewRow;
        /// <summary>
        /// 选中的网格行
        /// </summary>
        private DataGridViewRow binViewRow;

        ManagerDataType managerDataType = ManagerDataType.方法名;
        
        /// <summary>
        /// 初始化
        /// </summary>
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
            type = Enum.GetNames(typeof(ReportWriteType));
            foreach (var item in type)
            {
                cbx_reportType.Items.Add(item);
            }

            InitInspectClassView();

            ckb_isOutReport.Checked = report.reportParam.isOutReport;
            cbx_reportDataCalType.SelectedItem = report.reportParam.reportDataCalType.ToString();
            cbx_reportType.SelectedItem = report.reportParam.reportWriteType.ToString();
            ckb_saveOnSameReport.Checked = report.reportParam.isSaveOnSameReport;
            cbx_outScanReport.Checked = report.reportParam.OutScanReport;


            col_rationAllNum.DataSource = new ReportItemModel.RationAllNumType[] { ReportItemModel.RationAllNumType.来源总数, ReportItemModel.RationAllNumType.检测总数, ReportItemModel.RationAllNumType.合档后总数 }; 
            col_rationAllNum.DataPropertyName = "mRationAllNumType";

            col_binOutRationNum.DataSource = new ReportItemModel.RationAllNumType[] { ReportItemModel.RationAllNumType.来源总数, ReportItemModel.RationAllNumType.检测总数, ReportItemModel.RationAllNumType.合档后总数 };
            col_binOutRationNum.DataPropertyName = "mRationAllNumType";

            col_rationAllNum.ValueType = typeof(ReportItemModel.RationAllNumType);
            col_binOutRationNum.ValueType = typeof(ReportItemModel.RationAllNumType);
            //col_rationAllNum.DisplayMember = "mRationAllNumType";
            //col_rationAllNum.ValueMember = "mRationAllNumType";

            dtgv_resultClass.DataSource = report.reportDataCols;
            dtgv_binResultClass.DataSource = report.reportDataCols;



        }
        private void InitInspectClassView()
        {
            #region 方法类型
            TreeView tv_dieType = new TreeView();
            tv_dieType.Dock = DockStyle.Fill;
            TabPage tbp_InspectItem = new TabPage();

            TreeNode tn_dieType = new TreeNode();
            TreeNode tn_die = new TreeNode();
            TreeNode tn_region = new TreeNode();
            TreeNode tn_meth = new TreeNode();
            foreach (var item in outReportHelperParam.BList_InspectMethTypes)
            {
                try
                {
                    string name = string.Empty;
                    string[] inspectClass = item.Split('&');
                    for (int i = 0; i < inspectClass.Length; i++)
                    {
                        switch (i)
                        {
                            case 0://Item
                                if (tbc_inspectClass.TabPages.Count > 0)
                                {
                                    for (int c = 0; c < tbc_inspectClass.TabPages.Count; c++)
                                    {
                                        if (tbc_inspectClass.TabPages[c].Text == inspectClass[i])
                                        {
                                            tbp_InspectItem = tbc_inspectClass.TabPages[c];
                                            tv_dieType = (TreeView)tbp_InspectItem.Controls[0];
                                            break;
                                        }
                                        if (c == tbc_inspectClass.TabPages.Count - 1)
                                        {
                                            tbp_InspectItem = new TabPage();
                                            tbp_InspectItem.Text = inspectClass[i];
                                            tv_dieType = new TreeView();
                                            tv_dieType.Dock = DockStyle.Fill;
                                            tv_dieType.ExpandAll();
                                            tv_dieType.NodeMouseDoubleClick += Tv_NodeMouseDoubleClick;
                                            tbp_InspectItem.Controls.Add(tv_dieType);
                                            tbc_inspectClass.TabPages.Add(tbp_InspectItem);
                                        }
                                    }

                                }
                                else
                                {
                                    tbp_InspectItem = new TabPage();
                                    tbp_InspectItem.Text = inspectClass[i];
                                    tv_dieType = new TreeView();
                                    tv_dieType.Dock = DockStyle.Fill;
                                    tv_dieType.NodeMouseDoubleClick += Tv_NodeMouseDoubleClick;
                                    tbp_InspectItem.Controls.Add(tv_dieType);
                                    tbc_inspectClass.TabPages.Add(tbp_InspectItem);
                                }
                                continue;
                            case 1://DieType
                                {
                                    TreeNode[] nodes = tv_dieType.Nodes.Find(inspectClass[i], false);
                                    //tv_dieType.Nodes.

                                   
                                    if (nodes.Count()>0)
                                    {
                                        tn_dieType = nodes.FirstOrDefault(s => s.Text.Equals(inspectClass[i]));
                                    }
                                    else
                                    {
                                        tn_dieType = new TreeNode(inspectClass[i]);
                                        tn_dieType.Name = inspectClass[i];
                                        tv_dieType.Nodes.Add(tn_dieType);
                                    }
                                    continue;
                                }
                            case 2://Die
                                {
                                    TreeNode[] nodes = tn_dieType.Nodes.Find(inspectClass[i], false);
                                    if (nodes.Count()>0)
                                    {
                                        tn_die = nodes.First();
                                    }
                                    else
                                    {
                                        tn_die = new TreeNode(inspectClass[i]);
                                        tn_die.Name= inspectClass[i];
                                        tn_dieType.Nodes.Add(tn_die);
                                    }
                                    continue;
                                }
                            case 3://Region
                                {
                                    TreeNode[] nodes = tn_die.Nodes.Find(inspectClass[i], false);
                                    if (nodes.Count() > 0)
                                    {
                                        tn_region = nodes.First();
                                    }
                                    else
                                    {
                                        tn_region = new TreeNode(inspectClass[i]);
                                        tn_region.Name = inspectClass[i];
                                        tn_die.Nodes.Add(tn_region);
                                    }
                                    continue;
                                }
                            case 4://Meth
                                {
                                    tn_region.Nodes.Add(inspectClass[i]);
                                    continue;
                                }
                            default:
                                break;
                        }
                  
                    }
                }
                catch (Exception ex)
                {
                    
                }

            }
            #endregion
            #region Bin分类
            if (outReportHelperParam.BList_InspectMethBin.Count >= 0)
            {
                outReportHelperParam.List_InspectMethSingleBin.Clear();
                trev_binType.Nodes.Clear();
                for (int i = 0; i < outReportHelperParam.BList_InspectMethBin.Count; i++)
                {
                    TreeNode[] trees = trev_binType.Nodes.Find(outReportHelperParam.BList_InspectMethBin[i], false);
                    
                    if (trees.Length==1)
                    {
                        //if (outReportHelperParam.BList_InspectMethTypes.Count > i)
                        //{
                        //    trees[0].Nodes.Add(outReportHelperParam.BList_InspectMethTypes[i]);
                        //}

                       
                    }
                    else
                    {
                        TreeNode tn = new TreeNode(outReportHelperParam.BList_InspectMethBin[i]);
                        outReportHelperParam.List_InspectMethSingleBin.Add(outReportHelperParam.BList_InspectMethBin[i]);
                        tn.Name = outReportHelperParam.BList_InspectMethBin[i];
                        //if (outReportHelperParam.BList_InspectMethTypes.Count > i)
                        //{
                        //    tn.Nodes.Add(outReportHelperParam.BList_InspectMethTypes[i]);
                        //}
                        trev_binType.Nodes.Add(tn);
                    }

                }
                trev_binType.ExpandAll();
            }

            #endregion
        }

        private void Tv_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (managerDataType == ManagerDataType.方法名)
            {
                TreeNode clickNode = e.Node;
                string mainMethKey ="";

                GetParentNode(clickNode, ref mainMethKey);
                mainMethKey = mainMethKey.Substring(0, mainMethKey.Length - 1);
                if (!cbx_addSame.Checked && tbc_inspectClass.SelectedIndex != -1)
                {
                    mainMethKey = mainMethKey.Insert(0, tbc_inspectClass.SelectedTab.Text + "&");
                }
                List<string> meths = outReportHelperParam.BList_InspectMethTypes.FindAll(s => s.Contains(mainMethKey));
                string mes = txt_dataItemComponent.Text;
                foreach (var item in meths)
                {
                    mes += item + "+";
                }
                txt_dataItemComponent.Text = mes;

            }
        }

        public void GetParentNode(TreeNode node,ref string mainMethKey)
        {
            if (node.Parent != null)
            {
                TreeNode pNode = node.Parent;
                GetParentNode(pNode,ref mainMethKey);
                mainMethKey += node.Text + "&";
            }
            else
            {
                mainMethKey += node.Text + "&";
            }
        }



        private void UpdateGridView()
        {
           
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
                report.reportDataCols.Add(reportItemData);
            }
            else
            {
                report.reportDataCols.Insert(Convert.ToInt16(nud_insertRowIndex.Value)-1, reportItemData);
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
            report.reportDataCols.RemoveAt(index);

        }
        private void dtgv_resultClass_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            viewRow = dtgv_resultClass.CurrentRow;
            curReportItemData = report.reportDataCols[viewRow.Index];
            lbl_selectItem.Text = curReportItemData.HeadText;

            if (curReportItemData.DataComponent!=string.Empty)
            {
                txt_dataItemComponent.Text = curReportItemData.DataComponent + "+";
            }
            else
            {
                txt_dataItemComponent.Text = curReportItemData.DataComponent;
            }
            txt_spiltSymbol.Text = curReportItemData.SpiltSymbol;
            nud_floatCount.Value = curReportItemData.floatCount;
            txt_unit.Text = curReportItemData.unit;
        }
     
        private void lbx_publicDataFromItem_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string str = txt_dataItemComponent.Text;
            str += lbx_publicDataFromItem.SelectedItem.ToString();
            txt_dataItemComponent.Text = str;
        }
      

        private void txt_unit_TextChanged(object sender, EventArgs e)
        {
            if (curReportItemData!=null)
            {
                curReportItemData.unit = txt_unit.Text;
            }
        }

        private void nud_floatCount_ValueChanged(object sender, EventArgs e)
        {
            if (curReportItemData != null)
            {
                curReportItemData.floatCount = Convert.ToInt32(nud_floatCount.Value);
            }
        }

        private void btn_saveManager_Click(object sender, EventArgs e)
        {
            if (curReportItemData != null)
            {
                if (managerDataType==ManagerDataType.方法名)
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
                        curReportItemData.SpiltSymbol = txt_spiltSymbol.Text;
                        curReportItemData.unit = txt_unit.Text;
                        UpdateGridView();
                    }
                    else
                    {
                        curReportItemData.SpiltSymbol = txt_spiltSymbol.Text;
                        curReportItemData.DataComponent = "0";
                        curReportItemData.floatCount = Convert.ToInt16(nud_floatCount.Value);
                        curReportItemData.unit = txt_unit.Text;
                        UpdateGridView();
                    }

                }
                else if (managerDataType == ManagerDataType.Bin值)
                {
                    if (txt_dataItemComponent.Text != string.Empty)
                    {
                        if (txt_dataItemComponent.Text.Last().Equals('+'))
                        {
                            curReportItemData.DataComponentWithBin = txt_dataItemComponent.Text.Substring(0, txt_dataItemComponent.Text.Length - 1);

                        }
                        else
                        {
                            curReportItemData.DataComponentWithBin = txt_dataItemComponent.Text;
                        }
                        curReportItemData.floatCount = Convert.ToInt16(nud_floatCount.Value);
                        curReportItemData.unit = txt_unit.Text;
                        curReportItemData.SpiltSymbol = txt_spiltSymbol.Text;
                        UpdateGridView();
                    }
                    else
                    {
                        curReportItemData.DataComponentWithBin = "0";
                        curReportItemData.floatCount = Convert.ToInt16(nud_floatCount.Value);
                        curReportItemData.unit = txt_unit.Text;
                        curReportItemData.SpiltSymbol = txt_spiltSymbol.Text;
                        UpdateGridView();
                    }

                }

            }
        }

        private void ckb_saveOnSaveReport_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_saveOnSameReport.Checked)
            {
                report.reportParam.isSaveOnSameReport = true;
            }
            else
            {
                report.reportParam.isSaveOnSameReport = false;
            }
        }

        private void ckb_isOutReport_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_isOutReport.Checked)
            {
                report.reportParam.isOutReport = true;
            }
            else
            {
                report.reportParam.isOutReport = false;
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
                        foreach (ReportItemModel item in report.reportDataCols)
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
                    report.reportDataCols.Clear();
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
                                report.reportDataCols.Add(reportItemData);
                            }
                        }

                    }

                    //清空良率卡控相关信息
                    //report.reportParam.yieldControl.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载模板失败!!" + ex.ToString());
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

        private void 上移ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (viewRow!=null)
            {
                //不是第一个
                if (viewRow.Index != 0 && viewRow.Index != -1)
                {
                    ReportItemModel reportItemModel = report.reportDataCols[viewRow.Index];

                    report.reportDataCols.Remove(reportItemModel);
                    report.reportDataCols.Insert(viewRow.Index - 1, reportItemModel);
                }
            }
        }

        private void 下移ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (viewRow != null)
            {
                //不是第一个
                int num = report.reportDataCols.Count;
                if (viewRow.Index != num - 1 && viewRow.Index != -1)
                {
                    ReportItemModel reportItemModel = report.reportDataCols[viewRow.Index];

                    report.reportDataCols.Remove(reportItemModel);
                    report.reportDataCols.Insert(viewRow.Index + 1, reportItemModel);
                }
            }
        }

        private void cbx_reportDataCalType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_reportDataCalType.SelectedIndex!=-1)
            {
                report.reportParam.reportDataCalType = (ReportDataCalType)Enum.Parse(typeof(ReportDataCalType), cbx_reportDataCalType.SelectedItem.ToString()); 
            }
           
        }



        private void btnCheckinspectItems_Click(object sender, EventArgs e)
        {
            List<string> strListInspect = new List<string>();
            List<string> strListReport = new List<string>();
           
            for (int i = 0; i < report.reportDataCols.Count; i++)
            {
                curReportItemData = report.reportDataCols[i];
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

            txt_dataItemComponent.Text = DataText;
        }

        private void dtgv_binResultClass_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Rectangle rectangle = new Rectangle(e.RowBounds.Location.X,
         e.RowBounds.Location.Y,
         dtgv_binResultClass.RowHeadersWidth - 4,
         e.RowBounds.Height);

            TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(),
                dtgv_binResultClass.RowHeadersDefaultCellStyle.Font,
                rectangle,
                dtgv_binResultClass.RowHeadersDefaultCellStyle.ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
        }

        private void dtgv_binResultClass_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            binViewRow = dtgv_binResultClass.CurrentRow;
            curReportItemData = report.reportDataCols[binViewRow.Index];
            lbl_selectItem.Text = curReportItemData.HeadText;

            if (curReportItemData.DataComponentWithBin != string.Empty)
            {
                txt_dataItemComponent.Text = curReportItemData.DataComponentWithBin + "+";
            }
            else
            {
                txt_dataItemComponent.Text = curReportItemData.DataComponentWithBin;
            }
            txt_spiltSymbol.Text = curReportItemData.SpiltSymbol;
            nud_floatCount.Value = curReportItemData.floatCount;
            txt_unit.Text = curReportItemData.unit;
        }

        private void tbc_reportColDatas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tbc_reportColDatas.SelectedIndex != -1)
            {
                tbc_methColType.SelectedIndex = tbc_reportColDatas.SelectedIndex;
                if (tbc_reportColDatas.SelectedIndex==0)
                {
                    managerDataType = ManagerDataType.方法名;
                }
                else if (tbc_reportColDatas.SelectedIndex==1)
                {
                    managerDataType = ManagerDataType.Bin值;
                }

            }
        }

        private void trev_binType_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Level == 0)
            {
                if (managerDataType == ManagerDataType.Bin值)
                {
                    string mes = txt_dataItemComponent.Text;
                    mes += "B" + e.Node.Text + "+";
                    txt_dataItemComponent.Text = mes;
                }
            }
            else
            {
                TreeNode parent = e.Node.Parent;
                if (managerDataType == ManagerDataType.Bin值)
                {
                    string mes = txt_dataItemComponent.Text;
                    mes += "B" + parent.Text + "+";
                    txt_dataItemComponent.Text = mes;
                }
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
                    report.reportDataCols.Clear();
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
                                        report.reportDataCols.Add(reportItemData);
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

        private void cbx_outScanReport_CheckedChanged(object sender, EventArgs e)
        {
            if (cbx_outScanReport.Checked)
            {
                report.reportParam.OutScanReport = true;
            }
            else
            {
                report.reportParam.OutScanReport = false;
            }
        }

        private void cbx_reportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_reportDataCalType.SelectedIndex != -1)
            {
                report.reportParam.reportWriteType = (ReportWriteType)Enum.Parse(typeof(ReportWriteType), cbx_reportType.SelectedItem.ToString());
            }
        }

        private void btn_binTypeAdd_Click(object sender, EventArgs e)
        {
            string newBin = txt_binType.Text;
            string s1 = outReportHelperParam.BList_InspectMethBin.FirstOrDefault(s => s == newBin);
            if (s1 != null)
            {
                MessageBox.Show("已存在相同Bin类型");
            }
            else
            {
                outReportHelperParam.BList_InspectMethBin.Add(newBin);
            }
            InitInspectClassView();
        }
    }
}
