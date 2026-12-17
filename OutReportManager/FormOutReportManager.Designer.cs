
namespace OutReportManager
{
    partial class FormOutReportManager
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tbc_report = new System.Windows.Forms.TabControl();
            this.btn_newReport = new System.Windows.Forms.Button();
            this.btn_delReport = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_reset = new System.Windows.Forms.Button();
            this.cbx_reportCalType = new System.Windows.Forms.ComboBox();
            this.btn_saveSameReportData = new System.Windows.Forms.Button();
            this.btn_update = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbtn_scan = new System.Windows.Forms.RadioButton();
            this.rbtn_union = new System.Windows.Forms.RadioButton();
            this.rbtn_probedata = new System.Windows.Forms.RadioButton();
            this.rbtn_normal = new System.Windows.Forms.RadioButton();
            this.txt_ReportName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbx_reportNameItem = new System.Windows.Forms.ListBox();
            this.btn_saveReportName = new System.Windows.Forms.Button();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBox_CombineSelect = new System.Windows.Forms.ComboBox();
            this.txt_probeReportName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbx_probeReportNameItem = new System.Windows.Forms.ListBox();
            this.btn_saveProbeReportName = new System.Windows.Forms.Button();
            this.btn_delProbeReport = new System.Windows.Forms.Button();
            this.btn_newProbeReport = new System.Windows.Forms.Button();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.txt_MeasureReportName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lbx_MeasureReportNameItem = new System.Windows.Forms.ListBox();
            this.btn_saveMeasureReportName = new System.Windows.Forms.Button();
            this.btn_delMeasureReport = new System.Windows.Forms.Button();
            this.btn_newMeasureReport = new System.Windows.Forms.Button();
            this.gbx_yeildReport = new System.Windows.Forms.GroupBox();
            this.gbx_selectReport = new System.Windows.Forms.GroupBox();
            this.tabControl3 = new System.Windows.Forms.TabControl();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tbc_reportYeildControl = new System.Windows.Forms.TabControl();
            this.tabPage8 = new System.Windows.Forms.TabPage();
            this.groupBox_Statistic = new System.Windows.Forms.GroupBox();
            this.tabControl_Statistic = new System.Windows.Forms.TabControl();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tbc_ProbeReport = new System.Windows.Forms.TabControl();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.tbc_MeasureReport = new System.Windows.Forms.TabControl();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.gbx_selectReport.SuspendLayout();
            this.tabControl3.SuspendLayout();
            this.tabPage7.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tabPage8.SuspendLayout();
            this.groupBox_Statistic.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbc_report
            // 
            this.tbc_report.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_report.Font = new System.Drawing.Font("宋体", 8F);
            this.tbc_report.Location = new System.Drawing.Point(3, 3);
            this.tbc_report.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbc_report.Name = "tbc_report";
            this.tbc_report.SelectedIndex = 0;
            this.tbc_report.Size = new System.Drawing.Size(1042, 986);
            this.tbc_report.TabIndex = 0;
            this.tbc_report.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.tbc_report_MouseDoubleClick);
            // 
            // btn_newReport
            // 
            this.btn_newReport.Font = new System.Drawing.Font("宋体", 10F);
            this.btn_newReport.Location = new System.Drawing.Point(6, 146);
            this.btn_newReport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_newReport.Name = "btn_newReport";
            this.btn_newReport.Size = new System.Drawing.Size(85, 34);
            this.btn_newReport.TabIndex = 2;
            this.btn_newReport.Text = "添加";
            this.btn_newReport.UseVisualStyleBackColor = true;
            this.btn_newReport.Click += new System.EventHandler(this.btn_newReport_Click);
            // 
            // btn_delReport
            // 
            this.btn_delReport.Font = new System.Drawing.Font("宋体", 10F);
            this.btn_delReport.Location = new System.Drawing.Point(97, 146);
            this.btn_delReport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_delReport.Name = "btn_delReport";
            this.btn_delReport.Size = new System.Drawing.Size(79, 34);
            this.btn_delReport.TabIndex = 4;
            this.btn_delReport.Text = "删除";
            this.btn_delReport.UseVisualStyleBackColor = true;
            this.btn_delReport.Click += new System.EventHandler(this.btn_delReport_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 71.89265F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28.10735F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.tabControl1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1478, 1028);
            this.tableLayoutPanel1.TabIndex = 6;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_reset);
            this.panel1.Controls.Add(this.cbx_reportCalType);
            this.panel1.Controls.Add(this.btn_saveSameReportData);
            this.panel1.Controls.Add(this.btn_update);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.gbx_yeildReport);
            this.panel1.Controls.Add(this.gbx_selectReport);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Font = new System.Drawing.Font("宋体", 7F);
            this.panel1.Location = new System.Drawing.Point(1065, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(410, 1022);
            this.panel1.TabIndex = 1;
            // 
            // btn_reset
            // 
            this.btn_reset.Location = new System.Drawing.Point(305, 257);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(75, 23);
            this.btn_reset.TabIndex = 19;
            this.btn_reset.Text = "重置统计方法";
            this.btn_reset.UseVisualStyleBackColor = true;
            this.btn_reset.Click += new System.EventHandler(this.btn_reset_Click);
            // 
            // cbx_reportCalType
            // 
            this.cbx_reportCalType.Font = new System.Drawing.Font("宋体", 9F);
            this.cbx_reportCalType.FormattingEnabled = true;
            this.cbx_reportCalType.Location = new System.Drawing.Point(6, 259);
            this.cbx_reportCalType.Name = "cbx_reportCalType";
            this.cbx_reportCalType.Size = new System.Drawing.Size(98, 26);
            this.cbx_reportCalType.TabIndex = 18;
            this.cbx_reportCalType.SelectedIndexChanged += new System.EventHandler(this.cbx_reportCalType_SelectedIndexChanged);
            // 
            // btn_saveSameReportData
            // 
            this.btn_saveSameReportData.Location = new System.Drawing.Point(110, 257);
            this.btn_saveSameReportData.Name = "btn_saveSameReportData";
            this.btn_saveSameReportData.Size = new System.Drawing.Size(110, 23);
            this.btn_saveSameReportData.TabIndex = 17;
            this.btn_saveSameReportData.Text = "一致化当前报表";
            this.btn_saveSameReportData.UseVisualStyleBackColor = true;
            this.btn_saveSameReportData.Click += new System.EventHandler(this.Btn_saveSameReportData_Click);
            // 
            // btn_update
            // 
            this.btn_update.Location = new System.Drawing.Point(226, 257);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(75, 23);
            this.btn_update.TabIndex = 15;
            this.btn_update.Text = "更新统计方法";
            this.btn_update.UseVisualStyleBackColor = true;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tabControl2);
            this.groupBox1.Location = new System.Drawing.Point(6, -1);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(378, 257);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "文件添加";
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage3);
            this.tabControl2.Controls.Add(this.tabPage4);
            this.tabControl2.Controls.Add(this.tabPage5);
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.Location = new System.Drawing.Point(3, 19);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(372, 235);
            this.tabControl2.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.panel2);
            this.tabPage3.Controls.Add(this.txt_ReportName);
            this.tabPage3.Controls.Add(this.label1);
            this.tabPage3.Controls.Add(this.lbx_reportNameItem);
            this.tabPage3.Controls.Add(this.btn_saveReportName);
            this.tabPage3.Controls.Add(this.btn_delReport);
            this.tabPage3.Controls.Add(this.btn_newReport);
            this.tabPage3.Location = new System.Drawing.Point(4, 24);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(364, 207);
            this.tabPage3.TabIndex = 0;
            this.tabPage3.Text = "报表添加";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rbtn_scan);
            this.panel2.Controls.Add(this.rbtn_union);
            this.panel2.Controls.Add(this.rbtn_probedata);
            this.panel2.Controls.Add(this.rbtn_normal);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(3, 178);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(358, 26);
            this.panel2.TabIndex = 13;
            // 
            // rbtn_scan
            // 
            this.rbtn_scan.AutoSize = true;
            this.rbtn_scan.Location = new System.Drawing.Point(68, 6);
            this.rbtn_scan.Name = "rbtn_scan";
            this.rbtn_scan.Size = new System.Drawing.Size(88, 20);
            this.rbtn_scan.TabIndex = 3;
            this.rbtn_scan.Text = "详细报表";
            this.rbtn_scan.UseVisualStyleBackColor = true;
            // 
            // rbtn_union
            // 
            this.rbtn_union.AutoSize = true;
            this.rbtn_union.Location = new System.Drawing.Point(226, 6);
            this.rbtn_union.Name = "rbtn_union";
            this.rbtn_union.Size = new System.Drawing.Size(88, 20);
            this.rbtn_union.TabIndex = 2;
            this.rbtn_union.Text = "联合报表";
            this.rbtn_union.UseVisualStyleBackColor = true;
            // 
            // rbtn_probedata
            // 
            this.rbtn_probedata.AutoSize = true;
            this.rbtn_probedata.Location = new System.Drawing.Point(137, 6);
            this.rbtn_probedata.Name = "rbtn_probedata";
            this.rbtn_probedata.Size = new System.Drawing.Size(116, 20);
            this.rbtn_probedata.TabIndex = 1;
            this.rbtn_probedata.Text = "来源数据报表";
            this.rbtn_probedata.UseVisualStyleBackColor = true;
            // 
            // rbtn_normal
            // 
            this.rbtn_normal.AutoSize = true;
            this.rbtn_normal.Checked = true;
            this.rbtn_normal.Location = new System.Drawing.Point(5, 6);
            this.rbtn_normal.Name = "rbtn_normal";
            this.rbtn_normal.Size = new System.Drawing.Size(88, 20);
            this.rbtn_normal.TabIndex = 0;
            this.rbtn_normal.TabStop = true;
            this.rbtn_normal.Text = "常规报表";
            this.rbtn_normal.UseVisualStyleBackColor = true;
            // 
            // txt_ReportName
            // 
            this.txt_ReportName.Font = new System.Drawing.Font("宋体", 9F);
            this.txt_ReportName.Location = new System.Drawing.Point(3, 28);
            this.txt_ReportName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_ReportName.Multiline = true;
            this.txt_ReportName.Name = "txt_ReportName";
            this.txt_ReportName.Size = new System.Drawing.Size(361, 31);
            this.txt_ReportName.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12F);
            this.label1.Location = new System.Drawing.Point(0, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 24);
            this.label1.TabIndex = 10;
            this.label1.Text = "输出报表名编辑";
            // 
            // lbx_reportNameItem
            // 
            this.lbx_reportNameItem.Font = new System.Drawing.Font("宋体", 8F);
            this.lbx_reportNameItem.FormattingEnabled = true;
            this.lbx_reportNameItem.ItemHeight = 16;
            this.lbx_reportNameItem.Location = new System.Drawing.Point(3, 60);
            this.lbx_reportNameItem.Name = "lbx_reportNameItem";
            this.lbx_reportNameItem.Size = new System.Drawing.Size(358, 68);
            this.lbx_reportNameItem.TabIndex = 6;
            this.lbx_reportNameItem.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbx_reportNameItem_MouseDoubleClick);
            // 
            // btn_saveReportName
            // 
            this.btn_saveReportName.Font = new System.Drawing.Font("宋体", 10F);
            this.btn_saveReportName.Location = new System.Drawing.Point(182, 146);
            this.btn_saveReportName.Name = "btn_saveReportName";
            this.btn_saveReportName.Size = new System.Drawing.Size(95, 34);
            this.btn_saveReportName.TabIndex = 11;
            this.btn_saveReportName.Text = "保存名称";
            this.btn_saveReportName.UseVisualStyleBackColor = true;
            this.btn_saveReportName.Click += new System.EventHandler(this.btn_saveReportName_Click);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.label3);
            this.tabPage4.Controls.Add(this.comboBox_CombineSelect);
            this.tabPage4.Controls.Add(this.txt_probeReportName);
            this.tabPage4.Controls.Add(this.label2);
            this.tabPage4.Controls.Add(this.lbx_probeReportNameItem);
            this.tabPage4.Controls.Add(this.btn_saveProbeReportName);
            this.tabPage4.Controls.Add(this.btn_delProbeReport);
            this.tabPage4.Controls.Add(this.btn_newProbeReport);
            this.tabPage4.Location = new System.Drawing.Point(4, 24);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(364, 207);
            this.tabPage4.TabIndex = 1;
            this.tabPage4.Text = "点测添加";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(244, 180);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 14);
            this.label3.TabIndex = 20;
            this.label3.Text = "合档";
            // 
            // comboBox_CombineSelect
            // 
            this.comboBox_CombineSelect.Font = new System.Drawing.Font("宋体", 12F);
            this.comboBox_CombineSelect.FormattingEnabled = true;
            this.comboBox_CombineSelect.Items.AddRange(new object[] {
            "点测合档",
            "不合档",
            "参考合档"});
            this.comboBox_CombineSelect.Location = new System.Drawing.Point(270, 173);
            this.comboBox_CombineSelect.Name = "comboBox_CombineSelect";
            this.comboBox_CombineSelect.Size = new System.Drawing.Size(88, 32);
            this.comboBox_CombineSelect.TabIndex = 19;
            // 
            // txt_probeReportName
            // 
            this.txt_probeReportName.Font = new System.Drawing.Font("宋体", 9F);
            this.txt_probeReportName.Location = new System.Drawing.Point(6, 31);
            this.txt_probeReportName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_probeReportName.Multiline = true;
            this.txt_probeReportName.Name = "txt_probeReportName";
            this.txt_probeReportName.Size = new System.Drawing.Size(358, 41);
            this.txt_probeReportName.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F);
            this.label2.Location = new System.Drawing.Point(6, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 24);
            this.label2.TabIndex = 16;
            this.label2.Text = "点测名称";
            // 
            // lbx_probeReportNameItem
            // 
            this.lbx_probeReportNameItem.Font = new System.Drawing.Font("宋体", 8F);
            this.lbx_probeReportNameItem.FormattingEnabled = true;
            this.lbx_probeReportNameItem.ItemHeight = 16;
            this.lbx_probeReportNameItem.Location = new System.Drawing.Point(6, 80);
            this.lbx_probeReportNameItem.Name = "lbx_probeReportNameItem";
            this.lbx_probeReportNameItem.Size = new System.Drawing.Size(358, 68);
            this.lbx_probeReportNameItem.TabIndex = 15;
            this.lbx_probeReportNameItem.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbx_probeReportNameItem_MouseDoubleClick);
            // 
            // btn_saveProbeReportName
            // 
            this.btn_saveProbeReportName.Font = new System.Drawing.Font("宋体", 10F);
            this.btn_saveProbeReportName.Location = new System.Drawing.Point(146, 166);
            this.btn_saveProbeReportName.Name = "btn_saveProbeReportName";
            this.btn_saveProbeReportName.Size = new System.Drawing.Size(95, 34);
            this.btn_saveProbeReportName.TabIndex = 17;
            this.btn_saveProbeReportName.Text = "保存名称";
            this.btn_saveProbeReportName.UseVisualStyleBackColor = true;
            this.btn_saveProbeReportName.Click += new System.EventHandler(this.btn_saveProbeReportName_Click);
            // 
            // btn_delProbeReport
            // 
            this.btn_delProbeReport.Font = new System.Drawing.Font("宋体", 10F);
            this.btn_delProbeReport.Location = new System.Drawing.Point(81, 166);
            this.btn_delProbeReport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_delProbeReport.Name = "btn_delProbeReport";
            this.btn_delProbeReport.Size = new System.Drawing.Size(59, 34);
            this.btn_delProbeReport.TabIndex = 14;
            this.btn_delProbeReport.Text = "删除";
            this.btn_delProbeReport.UseVisualStyleBackColor = true;
            this.btn_delProbeReport.Click += new System.EventHandler(this.btn_delProbeReport_Click);
            // 
            // btn_newProbeReport
            // 
            this.btn_newProbeReport.Font = new System.Drawing.Font("宋体", 10F);
            this.btn_newProbeReport.Location = new System.Drawing.Point(6, 167);
            this.btn_newProbeReport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_newProbeReport.Name = "btn_newProbeReport";
            this.btn_newProbeReport.Size = new System.Drawing.Size(69, 34);
            this.btn_newProbeReport.TabIndex = 12;
            this.btn_newProbeReport.Text = "添加";
            this.btn_newProbeReport.UseVisualStyleBackColor = true;
            this.btn_newProbeReport.Click += new System.EventHandler(this.btn_newProbeReport_Click);
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.txt_MeasureReportName);
            this.tabPage5.Controls.Add(this.label4);
            this.tabPage5.Controls.Add(this.lbx_MeasureReportNameItem);
            this.tabPage5.Controls.Add(this.btn_saveMeasureReportName);
            this.tabPage5.Controls.Add(this.btn_delMeasureReport);
            this.tabPage5.Controls.Add(this.btn_newMeasureReport);
            this.tabPage5.Location = new System.Drawing.Point(4, 24);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(364, 207);
            this.tabPage5.TabIndex = 2;
            this.tabPage5.Text = "量测添加";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // txt_MeasureReportName
            // 
            this.txt_MeasureReportName.Font = new System.Drawing.Font("宋体", 9F);
            this.txt_MeasureReportName.Location = new System.Drawing.Point(3, 21);
            this.txt_MeasureReportName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_MeasureReportName.Multiline = true;
            this.txt_MeasureReportName.Name = "txt_MeasureReportName";
            this.txt_MeasureReportName.Size = new System.Drawing.Size(336, 44);
            this.txt_MeasureReportName.TabIndex = 19;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 12F);
            this.label4.Location = new System.Drawing.Point(3, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 24);
            this.label4.TabIndex = 22;
            this.label4.Text = "量测名称";
            // 
            // lbx_MeasureReportNameItem
            // 
            this.lbx_MeasureReportNameItem.Font = new System.Drawing.Font("宋体", 8F);
            this.lbx_MeasureReportNameItem.FormattingEnabled = true;
            this.lbx_MeasureReportNameItem.ItemHeight = 16;
            this.lbx_MeasureReportNameItem.Location = new System.Drawing.Point(3, 72);
            this.lbx_MeasureReportNameItem.Name = "lbx_MeasureReportNameItem";
            this.lbx_MeasureReportNameItem.Size = new System.Drawing.Size(336, 84);
            this.lbx_MeasureReportNameItem.TabIndex = 21;
            this.lbx_MeasureReportNameItem.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbx_MeasureReportNameItem_MouseDoubleClick);
            // 
            // btn_saveMeasureReportName
            // 
            this.btn_saveMeasureReportName.Font = new System.Drawing.Font("宋体", 10F);
            this.btn_saveMeasureReportName.Location = new System.Drawing.Point(157, 170);
            this.btn_saveMeasureReportName.Name = "btn_saveMeasureReportName";
            this.btn_saveMeasureReportName.Size = new System.Drawing.Size(95, 34);
            this.btn_saveMeasureReportName.TabIndex = 23;
            this.btn_saveMeasureReportName.Text = "保存名称";
            this.btn_saveMeasureReportName.UseVisualStyleBackColor = true;
            this.btn_saveMeasureReportName.Click += new System.EventHandler(this.btn_saveMeasureReportName_Click);
            // 
            // btn_delMeasureReport
            // 
            this.btn_delMeasureReport.Font = new System.Drawing.Font("宋体", 10F);
            this.btn_delMeasureReport.Location = new System.Drawing.Point(92, 170);
            this.btn_delMeasureReport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_delMeasureReport.Name = "btn_delMeasureReport";
            this.btn_delMeasureReport.Size = new System.Drawing.Size(59, 34);
            this.btn_delMeasureReport.TabIndex = 20;
            this.btn_delMeasureReport.Text = "删除";
            this.btn_delMeasureReport.UseVisualStyleBackColor = true;
            this.btn_delMeasureReport.Click += new System.EventHandler(this.btn_delMeasureReport_Click);
            // 
            // btn_newMeasureReport
            // 
            this.btn_newMeasureReport.Font = new System.Drawing.Font("宋体", 10F);
            this.btn_newMeasureReport.Location = new System.Drawing.Point(17, 171);
            this.btn_newMeasureReport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_newMeasureReport.Name = "btn_newMeasureReport";
            this.btn_newMeasureReport.Size = new System.Drawing.Size(69, 34);
            this.btn_newMeasureReport.TabIndex = 18;
            this.btn_newMeasureReport.Text = "添加";
            this.btn_newMeasureReport.UseVisualStyleBackColor = true;
            this.btn_newMeasureReport.Click += new System.EventHandler(this.btn_newMeasureReport_Click);
            // 
            // gbx_yeildReport
            // 
            this.gbx_yeildReport.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gbx_yeildReport.Font = new System.Drawing.Font("宋体", 8F);
            this.gbx_yeildReport.Location = new System.Drawing.Point(0, 403);
            this.gbx_yeildReport.Name = "gbx_yeildReport";
            this.gbx_yeildReport.Size = new System.Drawing.Size(410, 171);
            this.gbx_yeildReport.TabIndex = 12;
            this.gbx_yeildReport.TabStop = false;
            this.gbx_yeildReport.Text = "卡控报表";
            // 
            // gbx_selectReport
            // 
            this.gbx_selectReport.Controls.Add(this.tabControl3);
            this.gbx_selectReport.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gbx_selectReport.Font = new System.Drawing.Font("宋体", 8F);
            this.gbx_selectReport.Location = new System.Drawing.Point(0, 574);
            this.gbx_selectReport.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbx_selectReport.Name = "gbx_selectReport";
            this.gbx_selectReport.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gbx_selectReport.Size = new System.Drawing.Size(410, 448);
            this.gbx_selectReport.TabIndex = 5;
            this.gbx_selectReport.TabStop = false;
            // 
            // tabControl3
            // 
            this.tabControl3.Controls.Add(this.tabPage7);
            this.tabControl3.Controls.Add(this.tabPage8);
            this.tabControl3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tabControl3.Location = new System.Drawing.Point(3, 13);
            this.tabControl3.Name = "tabControl3";
            this.tabControl3.SelectedIndex = 0;
            this.tabControl3.Size = new System.Drawing.Size(404, 433);
            this.tabControl3.TabIndex = 20;
            // 
            // tabPage7
            // 
            this.tabPage7.Controls.Add(this.groupBox2);
            this.tabPage7.Location = new System.Drawing.Point(4, 26);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage7.Size = new System.Drawing.Size(396, 403);
            this.tabPage7.TabIndex = 0;
            this.tabPage7.Text = "报表卡控";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tbc_reportYeildControl);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Font = new System.Drawing.Font("宋体", 8F);
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(390, 397);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "卡控依据";
            // 
            // tbc_reportYeildControl
            // 
            this.tbc_reportYeildControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_reportYeildControl.Location = new System.Drawing.Point(3, 21);
            this.tbc_reportYeildControl.Name = "tbc_reportYeildControl";
            this.tbc_reportYeildControl.SelectedIndex = 0;
            this.tbc_reportYeildControl.Size = new System.Drawing.Size(384, 374);
            this.tbc_reportYeildControl.TabIndex = 0;
            // 
            // tabPage8
            // 
            this.tabPage8.Controls.Add(this.groupBox_Statistic);
            this.tabPage8.Location = new System.Drawing.Point(4, 26);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage8.Size = new System.Drawing.Size(379, 403);
            this.tabPage8.TabIndex = 1;
            this.tabPage8.Text = "报表统计";
            this.tabPage8.UseVisualStyleBackColor = true;
            // 
            // groupBox_Statistic
            // 
            this.groupBox_Statistic.Controls.Add(this.tabControl_Statistic);
            this.groupBox_Statistic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox_Statistic.Font = new System.Drawing.Font("宋体", 8F);
            this.groupBox_Statistic.Location = new System.Drawing.Point(3, 3);
            this.groupBox_Statistic.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox_Statistic.Name = "groupBox_Statistic";
            this.groupBox_Statistic.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox_Statistic.Size = new System.Drawing.Size(373, 397);
            this.groupBox_Statistic.TabIndex = 7;
            this.groupBox_Statistic.TabStop = false;
            this.groupBox_Statistic.Text = "统计依据";
            // 
            // tabControl_Statistic
            // 
            this.tabControl_Statistic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_Statistic.Location = new System.Drawing.Point(3, 21);
            this.tabControl_Statistic.Name = "tabControl_Statistic";
            this.tabControl_Statistic.SelectedIndex = 0;
            this.tabControl_Statistic.Size = new System.Drawing.Size(367, 374);
            this.tabControl_Statistic.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage6);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(3, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1056, 1022);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tbc_report);
            this.tabPage1.Location = new System.Drawing.Point(4, 26);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1048, 992);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "报表文件";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.tbc_ProbeReport);
            this.tabPage2.Location = new System.Drawing.Point(4, 26);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1003, 957);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "点测文件";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tbc_ProbeReport
            // 
            this.tbc_ProbeReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_ProbeReport.Location = new System.Drawing.Point(3, 3);
            this.tbc_ProbeReport.Name = "tbc_ProbeReport";
            this.tbc_ProbeReport.SelectedIndex = 0;
            this.tbc_ProbeReport.Size = new System.Drawing.Size(997, 951);
            this.tbc_ProbeReport.TabIndex = 0;
            this.tbc_ProbeReport.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.tbc_ProbeReport_MouseDoubleClick);
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.tbc_MeasureReport);
            this.tabPage6.Location = new System.Drawing.Point(4, 26);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Size = new System.Drawing.Size(1003, 957);
            this.tabPage6.TabIndex = 2;
            this.tabPage6.Text = "量测文件";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // tbc_MeasureReport
            // 
            this.tbc_MeasureReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_MeasureReport.Location = new System.Drawing.Point(0, 0);
            this.tbc_MeasureReport.Name = "tbc_MeasureReport";
            this.tbc_MeasureReport.SelectedIndex = 0;
            this.tbc_MeasureReport.Size = new System.Drawing.Size(1003, 957);
            this.tbc_MeasureReport.TabIndex = 1;
            this.tbc_MeasureReport.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.tabControl_Measure_MouseDoubleClick);
            // 
            // FormOutReportManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1478, 1028);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("宋体", 8F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormOutReportManager";
            this.Text = "FormOutReportManager";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            this.gbx_selectReport.ResumeLayout(false);
            this.tabControl3.ResumeLayout(false);
            this.tabPage7.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tabPage8.ResumeLayout(false);
            this.groupBox_Statistic.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage6.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabControl tbc_report;
        private System.Windows.Forms.Button btn_newReport;
        private System.Windows.Forms.Button btn_delReport;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ListBox lbx_reportNameItem;
        private System.Windows.Forms.TextBox txt_ReportName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_saveReportName;
        private System.Windows.Forms.GroupBox gbx_yeildReport;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TextBox txt_probeReportName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox lbx_probeReportNameItem;
        private System.Windows.Forms.Button btn_saveProbeReportName;
        private System.Windows.Forms.Button btn_delProbeReport;
        private System.Windows.Forms.Button btn_newProbeReport;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabControl tbc_ProbeReport;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.ComboBox comboBox_CombineSelect;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TextBox txt_MeasureReportName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox lbx_MeasureReportNameItem;
        private System.Windows.Forms.Button btn_saveMeasureReportName;
        private System.Windows.Forms.Button btn_delMeasureReport;
        private System.Windows.Forms.Button btn_newMeasureReport;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.TabControl tbc_MeasureReport;
        private System.Windows.Forms.Button btn_saveSameReportData;
        private System.Windows.Forms.ComboBox cbx_reportCalType;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rbtn_union;
        private System.Windows.Forms.RadioButton rbtn_probedata;
        private System.Windows.Forms.RadioButton rbtn_normal;
        private System.Windows.Forms.GroupBox gbx_selectReport;
        private System.Windows.Forms.TabControl tabControl3;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TabControl tbc_reportYeildControl;
        private System.Windows.Forms.TabPage tabPage8;
        private System.Windows.Forms.GroupBox groupBox_Statistic;
        private System.Windows.Forms.TabControl tabControl_Statistic;
        private System.Windows.Forms.RadioButton rbtn_scan;
        private System.Windows.Forms.Button btn_reset;
    }
}