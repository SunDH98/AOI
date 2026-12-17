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
   
    public partial class FormOutReportManager : Form
    {
        public FormOutReportManager(OutResultFileHelperParam outReportHelperParam)
        {
            InitializeComponent();

            this.outReportHelperParam = outReportHelperParam;
            string[] type = Enum.GetNames(typeof(OutResultFileHelperParam.ReportDataColType));
            foreach (string item in type)
            {
                cbx_reportCalType.Items.Add(item);
            }
            Init(outReportHelperParam);
        }
        public FormOutReportManager(OutResultFileHelperParam outReportHelperParam, Func<InspectTypeData> UpdateReportTypeData)
        {
            InitializeComponent();
       
            this.outReportHelperParam = outReportHelperParam;
            F_UpdateReportTypeData += UpdateReportTypeData;
            string[] type = Enum.GetNames(typeof(OutResultFileHelperParam.ReportDataColType));
            foreach (string item in type)
            {
                cbx_reportCalType.Items.Add(item);
            }
            Init(outReportHelperParam);
        }

        public FormOutReportManager(Func<InspectTypeData> UpdateReportTypeData)
        {
            InitializeComponent();
            F_UpdateReportTypeData += UpdateReportTypeData;

            string[] type = Enum.GetNames(typeof(OutResultFileHelperParam.ReportDataColType));
            foreach (string item in type)
            {
                cbx_reportCalType.Items.Add(item);
            }
         
        }


        private void BList_InspectMethTypes_ListChanged(object sender, ListChangedEventArgs e)
        {
            try
            {
                if (e.ListChangedType == ListChangedType.ItemAdded)
                {
                    if (this.InvokeRequired)
                    {
                        this.BeginInvoke(new Action(() =>
                        {
                            Init(outReportHelperParam);
                        }));
                    }
                    else
                    {
                        Init(outReportHelperParam);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("报表窗体更新方法类型异常" + ex.ToString());

            }
        }
        //当前报表
        Report.Report curReport;
        TabPage tbp_curReport;

        //当前点测
        ProbeFile.ProbeFile curProbeReport;
        TabPage tbp_curProbeReport;

        //当前量测
        Measure.MeasureReportFile curMeasureReport;
        TabPage tbp_curMeasureReport;

        OutResultFileHelperParam outReportHelperParam;


        Func<InspectTypeData> F_UpdateReportTypeData;
        /// <summary>
        /// 初始化窗体
        /// </summary>
        /// <param name="outReportHelperParam"></param>
        public void UpdateForm(OutResultFileHelperParam outReportHelperParam)
        {
            this.outReportHelperParam = outReportHelperParam;
     
            Init(outReportHelperParam);
        }


        private void Init(OutResultFileHelperParam outReportHelperParam)
        {

            cbx_reportCalType.SelectedItem = outReportHelperParam.eReportDataColType.ToString();
        
            AddReportNameItem ();

            int locaX = 20;
            int locaY = 30;
            int index = 0;
            for (int i = 0; i < tbc_report.TabPages.Count; i++)
            {
                tbc_report.TabPages[i].Dispose();
            }
       
            tbc_report.TabPages.Clear();
            for (int i = 0; i < tbc_reportYeildControl.TabPages.Count; i++)
            {
                tbc_reportYeildControl.TabPages[i].Dispose();
            }
          
            tbc_reportYeildControl.TabPages.Clear();
            for (int i = 0; i < tabControl_Statistic.TabPages.Count; i++)
            {
                if (tabControl_Statistic.TabPages[i] != null)
                    tabControl_Statistic.TabPages[i].Dispose();
            }
            tabControl_Statistic.TabPages.Clear();

            gbx_yeildReport.Controls.Clear();
            for (int i = 0; i < tbc_ProbeReport.TabPages.Count; i++)
            {
                tbc_ProbeReport.TabPages[i].Dispose();
            }
            tbc_ProbeReport.TabPages.Clear();

            foreach (var item in outReportHelperParam.reports)
            {
                if (item is Report.UnionReport)
                {
                    Report.UnionReport union = item as Report.UnionReport;
                    TabPage tbp_report = new TabPage();
                    tbp_report.Text = item.ReportNameComponent;
                    FormUnionReport formReport = new FormUnionReport(union, outReportHelperParam);

                    tbp_report.Controls.Add(formReport);
                    formReport.Dock = DockStyle.Fill;
                    tbc_report.TabPages.Add(tbp_report);
                }
                else if (item is Report.ProbeDataReport)
                {
                    Report.ProbeDataReport union = item as Report.ProbeDataReport;
                    TabPage tbp_report = new TabPage();
                    tbp_report.Text = item.ReportNameComponent;
                    FormProbeReport formReport = new FormProbeReport(union, outReportHelperParam);

                    tbp_report.Controls.Add(formReport);
                    formReport.Dock = DockStyle.Fill;
                    tbc_report.TabPages.Add(tbp_report);
                }
                else if (item is Report.ScanReport)
                {
                    Report.ScanReport scanReport = item as Report.ScanReport;
                    TabPage tbp_report = new TabPage();
                    tbp_report.Text = item.ReportNameComponent;
                    FormScanReport formReport = new FormScanReport(scanReport, outReportHelperParam);

                    tbp_report.Controls.Add(formReport);
                    formReport.Dock = DockStyle.Fill;
                    tbc_report.TabPages.Add(tbp_report);

                    if (item.reportParam.isYeildControl)
                    {
                        TabPage tbp_reportYeild = new TabPage(item.ReportNameComponent);
                        FormYeildControl formYeildControl = new FormYeildControl(item.reportParam.yieldControl, item.reportDataCols,scanReport.FontItemModel);
                        formYeildControl.Dock = DockStyle.Fill;
                        tbp_reportYeild.Controls.Add(formYeildControl);
                        formYeildControl.Show();
                        tbc_reportYeildControl.TabPages.Add(tbp_reportYeild);
                    }
                    TabPage tbp_reportStattistic = new TabPage(item.ReportNameComponent);
                    FormStatisticControl formStatisticControl = new FormStatisticControl(item.reportParam.statisticControl, item.reportDataCols);
                    formStatisticControl.Dock = DockStyle.Fill;
                    tbp_reportStattistic.Controls.Add(formStatisticControl);
                    formStatisticControl.Show();
                    tabControl_Statistic.TabPages.Add(tbp_reportStattistic);

                    CheckBox radioButton = new CheckBox();
                    radioButton.Size = new Size(gbx_yeildReport.Width, 30);
                    radioButton.Text = item.ReportNameComponent;
                    radioButton.Location = new Point(locaX, locaY + locaY * index);
                    radioButton.Checked = item.reportParam.isYeildControl;
                    radioButton.CheckedChanged += valueChange;

                    gbx_yeildReport.Controls.Add(radioButton);
                }
                else
                {
                    TabPage tbp_report = new TabPage();
                    tbp_report.Text = item.ReportNameComponent;
                    FormReport formReport = new FormReport(item, outReportHelperParam);

                    tbp_report.Controls.Add(formReport);
                    formReport.Dock = DockStyle.Fill;
                    tbc_report.TabPages.Add(tbp_report);

                    if (item.reportParam.isYeildControl)
                    {
                        TabPage tbp_reportYeild = new TabPage(item.ReportNameComponent);
                        FormYeildControl formYeildControl = new FormYeildControl(item.reportParam.yieldControl, item.reportDataCols);
                        formYeildControl.Dock = DockStyle.Fill;
                        tbp_reportYeild.Controls.Add(formYeildControl);
                        formYeildControl.Show();
                        tbc_reportYeildControl.TabPages.Add(tbp_reportYeild);
                    }
                    TabPage tbp_reportStattistic = new TabPage(item.ReportNameComponent);
                    FormStatisticControl formStatisticControl = new FormStatisticControl(item.reportParam.statisticControl, item.reportDataCols);
                    formStatisticControl.Dock = DockStyle.Fill;
                    tbp_reportStattistic.Controls.Add(formStatisticControl);
                    formStatisticControl.Show();
                    tabControl_Statistic.TabPages.Add(tbp_reportStattistic);

                    CheckBox radioButton = new CheckBox();
                    radioButton.Size = new Size(gbx_yeildReport.Width, 30);
                    radioButton.Text = item.ReportNameComponent;
                    radioButton.Location = new Point(locaX, locaY + locaY * index);
                    radioButton.Checked = item.reportParam.isYeildControl;
                    radioButton.CheckedChanged += valueChange;

                    gbx_yeildReport.Controls.Add(radioButton);
                    index++;
                }
            }

            foreach (var item in outReportHelperParam.probeFiles)
            {
                TabPage tbp_report = new TabPage();
                tbp_report.Text = item.ProbeReportNameComponent;
                if (item is ProbeFile.NoCombineProbeFile)
                {
                    ProbeFile.NoCombineProbeFile noCombineProbeFile = item as ProbeFile.NoCombineProbeFile;
                    FormNoCombineProbeFile formNoCombineProbeFile = new FormNoCombineProbeFile(noCombineProbeFile, outReportHelperParam);
                    tbp_report.Controls.Add(formNoCombineProbeFile);
                    formNoCombineProbeFile.Dock = DockStyle.Fill;
                    tbc_ProbeReport.TabPages.Add(tbp_report);
                }
                else if (item is ProbeFile.ComBineProbeFile)
                {
                    ProbeFile.ComBineProbeFile comBineProbeFile = item as ProbeFile.ComBineProbeFile;
                    FormComBineProbeFile formComBineProbeFile = new FormComBineProbeFile(comBineProbeFile, outReportHelperParam);
                    tbp_report.Controls.Add(formComBineProbeFile);
                    formComBineProbeFile.Dock = DockStyle.Fill;
                    tbc_ProbeReport.TabPages.Add(tbp_report);
                }
                else if(item is ProbeFile.CombineSelfFile)
                {                 
                    ProbeFile.CombineSelfFile comBineSelfFile = item as ProbeFile.CombineSelfFile;
                    FormComBineSelfFile formComBineSelfFile = new FormComBineSelfFile (comBineSelfFile, outReportHelperParam);
                    tbp_report.Controls.Add (formComBineSelfFile);

                    formComBineSelfFile.Dock = DockStyle.Fill;
                    tbc_ProbeReport.TabPages.Add (tbp_report);
                    
                }
               
            }
            tbc_MeasureReport.TabPages.Clear ();
            foreach (var item in outReportHelperParam.measureFiles)
            {
                TabPage tbp_report = new TabPage ();
                tbp_report.Text = item.MeasureReportNameComponent;
                Measure.FormMeasureReport formMeasureFile = new Measure.FormMeasureReport (item, outReportHelperParam);
                tbp_report.Controls.Add (formMeasureFile);
                formMeasureFile.Dock = DockStyle.Fill;
                tbc_MeasureReport.TabPages.Add (tbp_report);
            }

        }

        private void valueChange(object sender, EventArgs e)
        {
            CheckBox radioButton = (CheckBox)sender;
            foreach (var item in outReportHelperParam.reports)
            {
                if (item.ReportNameComponent == radioButton.Text)
                {
                    item.reportParam.isYeildControl = radioButton.Checked;
                }
            }

        }

        private void btn_newReport_Click(object sender, EventArgs e)
        {
            if (txt_ReportName.Text == "")
            {
                MessageBox.Show("请输入名称");
                return;
            }
            foreach (var item in outReportHelperParam.reports)
            {
                if (item.ReportNameComponent == txt_ReportName.Text.Trim())
                {
                    MessageBox.Show("已有同名报表");
                    return;
                }
            }
            TabPage tbp_report = new TabPage();
            if (rbtn_union.Checked)
            {
                Report.UnionReport report = new Report.UnionReport(txt_ReportName.Text);
                tbp_report.Text = txt_ReportName.Text.Trim();
                FormUnionReport formReport = new FormUnionReport(report, outReportHelperParam);
                formReport.Dock = DockStyle.Fill;
                tbp_report.Controls.Add(formReport);
                outReportHelperParam.reports.Add(report);
                tbc_report.TabPages.Add(tbp_report);
            }
            else if (rbtn_probedata.Checked)
            {
                Report.ProbeDataReport report = new Report.ProbeDataReport(txt_ReportName.Text);
                tbp_report.Text = txt_ReportName.Text.Trim();
                FormProbeReport formReport = new FormProbeReport(report, outReportHelperParam);
                formReport.Dock = DockStyle.Fill;
                tbp_report.Controls.Add(formReport);
                outReportHelperParam.reports.Add(report);
                tbc_report.TabPages.Add(tbp_report);
            }
            else if (rbtn_scan.Checked)
            {
                Report.ScanReport report = new Report.ScanReport(txt_ReportName.Text);
                tbp_report.Text = txt_ReportName.Text.Trim();
                FormScanReport formReport = new FormScanReport(report, outReportHelperParam);
                formReport.Dock = DockStyle.Fill;
                tbp_report.Controls.Add(formReport);
                outReportHelperParam.reports.Add(report);
                tbc_report.TabPages.Add(tbp_report);
            }
            else if(rbtn_normal.Checked)
            {
                Report.Report report = new Report.Report(txt_ReportName.Text);
                tbp_report.Text = txt_ReportName.Text.Trim();
                FormReport formReport = new FormReport(report, outReportHelperParam);
                formReport.Dock = DockStyle.Fill;
                tbp_report.Controls.Add(formReport);
                int index = outReportHelperParam.reports.FindIndex(s => s is Report.UnionReport);
                if (index>0)
                {
                    outReportHelperParam.reports.Insert(index,report);
                    tbc_report.TabPages.Insert(index,tbp_report);
                }
                else
                {
                    outReportHelperParam.reports.Add(report);
                    tbc_report.TabPages.Add(tbp_report);
                }
              
            }
          
         
          
        }

        private void btn_delReport_Click(object sender, EventArgs e)
        {
            TabPage tbp_report = tbc_report.SelectedTab;
            if (tbp_report==null)
            {
                MessageBox.Show("未选择选项页");
                return;
            }
            string reportName = tbp_report.Text;
            Report.Report report = outReportHelperParam.reports.Find(s => { return s.ReportNameComponent.Equals(reportName); });
            if (report != null)
            {
                outReportHelperParam.reports.Remove(report);
                tbc_report.TabPages.Remove(tbp_report);
            }
        }

        private void AddReportNameItem()
        {
            lbx_reportNameItem.Items.Clear();
            lbx_probeReportNameItem.Items.Clear();
            string[] nameItem = Enum.GetNames(typeof(PublicReportData));
            foreach (string item in nameItem)
            {
                lbx_reportNameItem.Items.Add(item);
                lbx_probeReportNameItem.Items.Add(item);
            }
            //量测添加
            string[] measureNameItem = Enum.GetNames (typeof (Measure.PublicMeasureReportData));
            lbx_MeasureReportNameItem.Items.Clear ();
            foreach (string item in measureNameItem)
            {
                lbx_MeasureReportNameItem.Items.Add (item);
            }
        }
        private void btn_saveReportName_Click(object sender, EventArgs e)
        {
            if (curReport!=null&& tbp_curReport!=null)
            {
                curReport.ReportNameComponent = txt_ReportName.Text;
                tbp_curReport.Text = txt_ReportName.Text;
            }
            else
            {
                MessageBox.Show("先选择报表");
            }
        }
        private void tbc_report_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            tbp_curReport = tbc_report.SelectedTab;
            txt_ReportName.Text = tbp_curReport.Text;
            foreach (var item in outReportHelperParam.reports)
            {
                if (item.ReportNameComponent == tbp_curReport.Text)
                {
                    curReport = item;
                }
            }
        }
        private void lbx_reportNameItem_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string mes = txt_ReportName.Text;
            mes += lbx_reportNameItem.SelectedItem.ToString();
            txt_ReportName.Text = mes;
        }
        private void btn_newProbeReport_Click(object sender, EventArgs e)
        {
            if (txt_probeReportName.Text == "")
            {
                MessageBox.Show("请输入名称");
                return;
            }
            foreach (var item in outReportHelperParam.probeFiles)
            {

                //sunDH
                if (item.ProbeReportNameComponent == txt_probeReportName.Text)
                {
                    MessageBox.Show("已有同名点测文件");
                    return;
                }
            }
            if(comboBox_CombineSelect.Text == "点测合档")
            {
                ProbeFile.ComBineProbeFile comBineProbeFile = new ProbeFile.ComBineProbeFile(txt_probeReportName.Text);
                TabPage tbp_report = new TabPage();
                tbp_report.Text = txt_probeReportName.Text;
                FormComBineProbeFile formComBineProbeFile = new FormComBineProbeFile(comBineProbeFile, outReportHelperParam);
                formComBineProbeFile.Dock = DockStyle.Fill;
                tbp_report.Controls.Add(formComBineProbeFile);
                tbc_ProbeReport.TabPages.Add(tbp_report);
                outReportHelperParam.probeFiles.Add(comBineProbeFile);
            }
            else if(comboBox_CombineSelect.Text == "参考合档")//自身合档
            {
                ProbeFile.CombineSelfFile comBineSelfFile = new ProbeFile.CombineSelfFile (txt_probeReportName.Text);
                TabPage tbp_report = new TabPage ();
                tbp_report.Text = txt_probeReportName.Text;
                FormComBineSelfFile formComBineSelfFile = new FormComBineSelfFile (comBineSelfFile, outReportHelperParam);
                formComBineSelfFile.Dock = DockStyle.Fill;
                tbp_report.Controls.Add (formComBineSelfFile);
                tbc_ProbeReport.TabPages.Add (tbp_report);
                outReportHelperParam.probeFiles.Add (comBineSelfFile);
            }
            else //不合档
            {
                ProbeFile.NoCombineProbeFile noCombineProbeFile = new ProbeFile.NoCombineProbeFile (txt_probeReportName.Text);
                TabPage tbp_report = new TabPage ();
                tbp_report.Text = txt_probeReportName.Text;
                FormNoCombineProbeFile formNoCombineProbeFile = new FormNoCombineProbeFile (noCombineProbeFile, outReportHelperParam);
                formNoCombineProbeFile.Dock = DockStyle.Fill;
                tbp_report.Controls.Add (formNoCombineProbeFile);
                tbc_ProbeReport.TabPages.Add (tbp_report);
                outReportHelperParam.probeFiles.Add (noCombineProbeFile);
            }
        }
        private void btn_delProbeReport_Click(object sender, EventArgs e)
        {
            TabPage tbp_report = tbc_ProbeReport.SelectedTab;
            if (tbp_report == null)
            {
                MessageBox.Show("未选择选项页");
                return;
            }
            string reportName = tbp_report.Text;
            ProbeFile.ProbeFile report = outReportHelperParam.probeFiles.Find(s => { return s.ProbeReportNameComponent.Equals(reportName); });
            if (report != null)
            {
                outReportHelperParam.probeFiles.Remove(report);
                tbc_ProbeReport.TabPages.Remove(tbp_report);
            }
        }
        private void btn_saveProbeReportName_Click(object sender, EventArgs e)
        {
            if (curProbeReport != null && tbp_curProbeReport != null)
            {
                curProbeReport.ProbeReportNameComponent = txt_probeReportName.Text;
                tbp_curProbeReport.Text = txt_probeReportName.Text;
            }
            else
            {
                MessageBox.Show("先选择报表");
            }
        }
        private void tbc_ProbeReport_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            tbp_curProbeReport = tbc_ProbeReport.SelectedTab;
            txt_probeReportName.Text = tbp_curProbeReport.Text;
            foreach (var item in outReportHelperParam.probeFiles)
            {
                if (item.ProbeReportNameComponent == tbp_curProbeReport.Text)
                {
                    curProbeReport = item;
                }
            }
        }
        private void lbx_probeReportNameItem_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string mes = txt_probeReportName.Text;
            mes += lbx_probeReportNameItem.SelectedItem.ToString();
            txt_probeReportName.Text = mes;
        }
     
        private void btn_update_Click(object sender, EventArgs e)
        {
            int locaX = 20;
            int locaY = 30;
            int index = 0;
            tbc_reportYeildControl.TabPages.Clear();
            gbx_yeildReport.Controls.Clear();

            foreach (var item in outReportHelperParam.reports)
            {
                if (item.reportParam.isYeildControl)
                {
                    if (item is Report.ScanReport)
                    {
                    
                    }
                    else
                    {
                        TabPage tbp_reportYeild = new TabPage(item.ReportNameComponent);
                        FormYeildControl formYeildControl = new FormYeildControl(item.reportParam.yieldControl, item.reportDataCols);
                        formYeildControl.Dock = DockStyle.Fill;
                        tbp_reportYeild.Controls.Add(formYeildControl);
                        formYeildControl.Show();
                        tbc_reportYeildControl.TabPages.Add(tbp_reportYeild);
                    }
                }

                CheckBox radioButton = new CheckBox();
                radioButton.Size = new Size(gbx_yeildReport.Width, 30);
                radioButton.Text = item.ReportNameComponent;
                radioButton.Location = new Point(locaX, 10+ locaY * index);
                radioButton.Checked = item.reportParam.isYeildControl;
                radioButton.CheckedChanged += valueChange;

                gbx_yeildReport.Controls.Add(radioButton);
                index++;
            }

            if (F_UpdateReportTypeData!=null)
            {
                InspectTypeData date = F_UpdateReportTypeData();
                if (date!=null)
                {
                    IEnumerable<string> strs = date.BList_InspectMethBin.Except(outReportHelperParam.BList_InspectMethBin);
                    foreach (string item in strs)
                    {
                        outReportHelperParam.BList_InspectMethBin.Add(item);
                    }
                    strs = date.BList_InspectMethTypes.Except(outReportHelperParam.BList_InspectMethTypes);
                    foreach (string item in strs)
                    {
                        outReportHelperParam.BList_InspectMethTypes.Add(item);
                    }

                    strs = date.BList_InspectMethTypeWithBin.Except(outReportHelperParam.BList_InspectBinWithMethTypes);
                    foreach (string item in strs)
                    {
                        outReportHelperParam.BList_InspectBinWithMethTypes.Add(item);
                    }



                    foreach (var item in outReportHelperParam.probeFiles)
                    {
                        if (item is ProbeFile.ComBineProbeFile)
                        {
                            ProbeFile.ComBineProbeFile file = item as ProbeFile.ComBineProbeFile;

                            foreach (var da in date.BList_InspectMethTypes)
                            {
                                ProbeFile.DefectNameOut nameout = file.probeReadParam.DefectNameOuts.Find(s => s.DefectName == da);
                                if (nameout == null)
                                {
                                    file.probeReadParam.DefectNameOuts.Add(new ProbeFile.DefectNameOut(da));
                                }
                            }
                        }
                    }

                    if (this.InvokeRequired)
                    {
                        this.BeginInvoke(new Action(() =>
                        {
                            Init(outReportHelperParam);
                        }));
                    }
                    else
                    {
                        Init(outReportHelperParam);
                    }
                }
                else
                {
                    MessageBox.Show("未获取到算法列表");
                }
            }


        }

        private void btn_newMeasureReport_Click(object sender, EventArgs e)
        {
            if (txt_MeasureReportName.Text == "")
            {
                MessageBox.Show ("请输入名称");
                return;
            }
            foreach (var item in outReportHelperParam.measureFiles)
            {
                if (item.MeasureReportNameComponent == txt_MeasureReportName.Text)
                {
                    MessageBox.Show ("已有同名量测文件");
                    return;
                }
            }

                Measure.MeasureReportFile comBineProbeFile = new Measure.MeasureReportFile (txt_MeasureReportName.Text);
                TabPage tbp_report = new TabPage ();
                tbp_report.Text = txt_MeasureReportName.Text;
                Measure.FormMeasureReport formComBineProbeFile = new Measure.FormMeasureReport (comBineProbeFile, outReportHelperParam);
                formComBineProbeFile.Dock = DockStyle.Fill;
                tbp_report.Controls.Add (formComBineProbeFile);
                tbc_MeasureReport.TabPages.Add (tbp_report);
                outReportHelperParam.measureFiles.Add (comBineProbeFile);
            
        }


        private void btn_delMeasureReport_Click(object sender, EventArgs e)
        {
            TabPage tbp_report = tbc_MeasureReport.SelectedTab;
            if (tbp_report == null)
            {
                MessageBox.Show ("未选择选项页");
                return;
            }
            string reportName = tbp_report.Text;
            Measure.MeasureReportFile report = outReportHelperParam.measureFiles.Find (s => { return s.MeasureReportNameComponent.Equals (reportName); });
            if (report != null)
            {
                outReportHelperParam.measureFiles.Remove (report);
                tbc_MeasureReport.TabPages.Remove (tbp_report);
            }
        }

        private void btn_saveMeasureReportName_Click(object sender, EventArgs e)
        {
            if (curMeasureReport != null && tbp_curMeasureReport != null)
            {
                curMeasureReport.MeasureReportNameComponent = txt_MeasureReportName.Text;
                tbp_curMeasureReport.Text = txt_MeasureReportName.Text;
            }
            else
            {
                MessageBox.Show ("先选择报表");
            }
        }

        private void lbx_MeasureReportNameItem_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            string mes = txt_MeasureReportName.Text;
            mes += lbx_MeasureReportNameItem.SelectedItem.ToString ();
            txt_MeasureReportName.Text = mes;
        }

        private void tabControl_Measure_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            tbp_curMeasureReport = tbc_MeasureReport.SelectedTab;
            txt_MeasureReportName.Text = tbp_curMeasureReport.Text;
            foreach (var item in outReportHelperParam.measureFiles)
            {
                if (item.MeasureReportNameComponent == tbp_curMeasureReport.Text)
                {
                    curMeasureReport = item;
                }
            }
        }

        private void Btn_saveSameReportData_Click(object sender, EventArgs e)
        {
            if (curReport!=null)
            {
                if (DialogResult.Yes==MessageBox.Show("是否根据报表:"+curReport.ReportNameComponent+"统一报表内容？？","提示",MessageBoxButtons.YesNo))
                {
                    foreach (var item in outReportHelperParam.reports)
                    {
                        if (item.ReportNameComponent != curReport.ReportNameComponent)
                        {
                            if (item is Report.Report)
                            {
                                item.reportDataCols.Clear();
                                foreach (var dataItem in curReport.reportDataCols)
                                {
                                    item.reportDataCols.Add(dataItem);
                                }
                            }
                        }
                    }
                    Init(outReportHelperParam);
                }
            }
            else
            {
                MessageBox.Show("请选择报表");
            }
           
        }

        private void cbx_reportCalType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbx_reportCalType.SelectedIndex != -1)
            {
                outReportHelperParam.eReportDataColType = (OutResultFileHelperParam.ReportDataColType)Enum.Parse(typeof(OutResultFileHelperParam.ReportDataColType), cbx_reportCalType.SelectedItem.ToString());
            }
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            int locaX = 20;
            int locaY = 30;
            int index = 0;
            tbc_reportYeildControl.TabPages.Clear();
            gbx_yeildReport.Controls.Clear();

            foreach (var item in outReportHelperParam.reports)
            {
                if (item.reportParam.isYeildControl)
                {
                    if (item is Report.ScanReport)
                    {

                    }
                    else
                    {
                        TabPage tbp_reportYeild = new TabPage(item.ReportNameComponent);
                        FormYeildControl formYeildControl = new FormYeildControl(item.reportParam.yieldControl, item.reportDataCols);
                        formYeildControl.Dock = DockStyle.Fill;
                        tbp_reportYeild.Controls.Add(formYeildControl);
                        formYeildControl.Show();
                        tbc_reportYeildControl.TabPages.Add(tbp_reportYeild);
                    }
                }

                CheckBox radioButton = new CheckBox();
                radioButton.Size = new Size(gbx_yeildReport.Width, 30);
                radioButton.Text = item.ReportNameComponent;
                radioButton.Location = new Point(locaX, 10 + locaY * index);
                radioButton.Checked = item.reportParam.isYeildControl;
                radioButton.CheckedChanged += valueChange;

                gbx_yeildReport.Controls.Add(radioButton);
                index++;
            }

            outReportHelperParam.BList_InspectMethBin.Clear();
            outReportHelperParam.BList_InspectMethTypes.Clear();

            foreach (var item in outReportHelperParam.probeFiles)
            {
                if (item is ProbeFile.ComBineProbeFile)
                {
                    ProbeFile.ComBineProbeFile file = item as ProbeFile.ComBineProbeFile;

                    file.probeReadParam.DefectNameOuts.Clear();
                }
            }

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() =>
                {
                    Init(outReportHelperParam);
                }));
            }
            else
            {
                Init(outReportHelperParam);
            }

        }
    }
}
