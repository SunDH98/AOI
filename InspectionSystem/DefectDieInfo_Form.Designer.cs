namespace InspectionSystem
{
    partial class DefectDieInfo_Form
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
            this.DieImg_Panel = new System.Windows.Forms.Panel();
            this.hWindow_main = new ViewWindow.HWindow_Final();
            this.ColorImg_hWind = new HalconDotNet.HWindowControl();
            this.Location_Button = new System.Windows.Forms.Button();
            this.Inspection_Button = new System.Windows.Forms.Button();
            this.Analyse_Button = new System.Windows.Forms.Button();
            this.InspImage_Button = new System.Windows.Forms.Button();
            this.StatusInfo_TextBox = new System.Windows.Forms.TextBox();
            this.lbx_image = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.cbx_curInspectItems = new System.Windows.Forms.ComboBox();
            this.gbx_resultShow = new System.Windows.Forms.GroupBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dtgv_cryThresholdInfo = new System.Windows.Forms.DataGridView();
            this.colRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMethName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThresholdType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDefectMaxArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDefectNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDefectAreaRation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_circularityMin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_maxHoleNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_maxSkeRation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.collengNGMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.collengNGNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dtgv_breakLineInfo = new System.Windows.Forms.DataGridView();
            this.colRegion2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMethName2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBreakLineType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineRation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBreakNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.dtgv_cryMoreInfo = new System.Windows.Forms.DataGridView();
            this.colRegion3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMethName3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCryMoreType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCryMoreHeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCryMoreWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.dtgv_cryLackOfInfo = new System.Windows.Forms.DataGridView();
            this.colRegion4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMethName4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMethType4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLackOfArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLackOfNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.dtgv_regionCompleteInfo = new System.Windows.Forms.DataGridView();
            this.colCompleteRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCompleteName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCompleteType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCompleteNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCompleteArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCompleteAreaRatio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage11 = new System.Windows.Forms.TabPage();
            this.dtgv_measure = new System.Windows.Forms.DataGridView();
            this.col_measureRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_measureName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_measureDistance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage12 = new System.Windows.Forms.TabPage();
            this.dtgv_fitMeasure = new System.Windows.Forms.DataGridView();
            this.col_fitMeasureRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_fitMeasureName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_fitMeasureDistance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.dtgv_colorDiff = new System.Windows.Forms.DataGridView();
            this.col_colorDiffRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_colorDiffName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_colorDiffType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_colorDiffMaxArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_colorDiffNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_colorDiffAreaRatio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage9 = new System.Windows.Forms.TabPage();
            this.dtgv_edgeSize = new System.Windows.Forms.DataGridView();
            this.col_edgeSizeRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_edgeSizeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_edgeSizeType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_edgeSizeWidthRatio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_edgeSizeHeightRatio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage10 = new System.Windows.Forms.TabPage();
            this.dtgv_circleRing = new System.Windows.Forms.DataGridView();
            this.col_circleRingRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_circleRingName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_circleRingType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_circleRingSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_circleRingLength = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_circleRingBreakNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage13 = new System.Windows.Forms.TabPage();
            this.dtgv_marginCheck = new System.Windows.Forms.DataGridView();
            this.col_marginCheckRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_MarginCheckRation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_marginCheckAngle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gbx_inspectRegion = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_locaParam = new System.Windows.Forms.Button();
            this.gbx_cartRegionShow = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rbtn_cartZoomRegion = new System.Windows.Forms.RadioButton();
            this.rbtn_cartRegion = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.dtgv_defectDataPreview = new System.Windows.Forms.DataGridView();
            this.colInfoType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDefectValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDefectUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.hw_defectForm = new ViewWindow.HWindow_Final();
            this.txt_outPath = new System.Windows.Forms.TextBox();
            this.btn_outImg = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.nud_ImageLength = new System.Windows.Forms.NumericUpDown();
            this.btn_calDefectInfo = new System.Windows.Forms.Button();
            this.ckb_singModel = new System.Windows.Forms.CheckBox();
            this.ckb_regionSetFill = new System.Windows.Forms.CheckBox();
            this.btn_clearROI = new System.Windows.Forms.Button();
            this.gbx_mutiChannel = new System.Windows.Forms.GroupBox();
            this.btn_showImgV = new System.Windows.Forms.Button();
            this.btn_showImgS = new System.Windows.Forms.Button();
            this.btn_showImgH = new System.Windows.Forms.Button();
            this.pnl_imageTypes = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.tbc_defectMeths = new System.Windows.Forms.TabControl();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.tabPage8 = new System.Windows.Forms.TabPage();
            this.DieImg_Panel.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.gbx_resultShow.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_cryThresholdInfo)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_breakLineInfo)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_cryMoreInfo)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_cryLackOfInfo)).BeginInit();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_regionCompleteInfo)).BeginInit();
            this.tabPage11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_measure)).BeginInit();
            this.tabPage12.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_fitMeasure)).BeginInit();
            this.tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_colorDiff)).BeginInit();
            this.tabPage9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_edgeSize)).BeginInit();
            this.tabPage10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_circleRing)).BeginInit();
            this.tabPage13.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_marginCheck)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_defectDataPreview)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_ImageLength)).BeginInit();
            this.gbx_mutiChannel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tbc_defectMeths.SuspendLayout();
            this.SuspendLayout();
            // 
            // DieImg_Panel
            // 
            this.DieImg_Panel.Controls.Add(this.hWindow_main);
            this.DieImg_Panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DieImg_Panel.Location = new System.Drawing.Point(3, 51);
            this.DieImg_Panel.Name = "DieImg_Panel";
            this.DieImg_Panel.Size = new System.Drawing.Size(912, 574);
            this.DieImg_Panel.TabIndex = 0;
            // 
            // hWindow_main
            // 
            this.hWindow_main.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_main.IsbarVisible = true;
            this.hWindow_main.Location = new System.Drawing.Point(0, 0);
            this.hWindow_main.Name = "hWindow_main";
            this.hWindow_main.Size = new System.Drawing.Size(912, 574);
            this.hWindow_main.TabIndex = 0;
            this.hWindow_main.SignalClick += new ViewWindow.HWindow_Final.SignalClickHandle(this.hWindow_main_SignalClick);
            // 
            // ColorImg_hWind
            // 
            this.ColorImg_hWind.BackColor = System.Drawing.Color.Black;
            this.ColorImg_hWind.BorderColor = System.Drawing.Color.Black;
            this.ColorImg_hWind.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.ColorImg_hWind.Location = new System.Drawing.Point(204, 9);
            this.ColorImg_hWind.Name = "ColorImg_hWind";
            this.ColorImg_hWind.Size = new System.Drawing.Size(428, 126);
            this.ColorImg_hWind.TabIndex = 0;
            this.ColorImg_hWind.WindowSize = new System.Drawing.Size(428, 126);
            // 
            // Location_Button
            // 
            this.Location_Button.Location = new System.Drawing.Point(5, 135);
            this.Location_Button.Name = "Location_Button";
            this.Location_Button.Size = new System.Drawing.Size(75, 32);
            this.Location_Button.TabIndex = 7;
            this.Location_Button.Text = "定位信息";
            this.Location_Button.UseVisualStyleBackColor = true;
            this.Location_Button.Click += new System.EventHandler(this.Location_Button_Click);
            // 
            // Inspection_Button
            // 
            this.Inspection_Button.Location = new System.Drawing.Point(5, 20);
            this.Inspection_Button.Name = "Inspection_Button";
            this.Inspection_Button.Size = new System.Drawing.Size(74, 32);
            this.Inspection_Button.TabIndex = 8;
            this.Inspection_Button.Text = "检测";
            this.Inspection_Button.UseVisualStyleBackColor = true;
            this.Inspection_Button.Click += new System.EventHandler(this.Inspection_Button_Click);
            // 
            // Analyse_Button
            // 
            this.Analyse_Button.Location = new System.Drawing.Point(5, 97);
            this.Analyse_Button.Name = "Analyse_Button";
            this.Analyse_Button.Size = new System.Drawing.Size(75, 32);
            this.Analyse_Button.TabIndex = 9;
            this.Analyse_Button.Text = "分析参数";
            this.Analyse_Button.UseVisualStyleBackColor = true;
            this.Analyse_Button.Click += new System.EventHandler(this.Analyse_Button_Click);
            // 
            // InspImage_Button
            // 
            this.InspImage_Button.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.InspImage_Button.Location = new System.Drawing.Point(5, 58);
            this.InspImage_Button.Name = "InspImage_Button";
            this.InspImage_Button.Size = new System.Drawing.Size(75, 32);
            this.InspImage_Button.TabIndex = 10;
            this.InspImage_Button.Text = "检测参数";
            this.InspImage_Button.UseVisualStyleBackColor = true;
            this.InspImage_Button.Click += new System.EventHandler(this.InspImage_Button_Click);
            // 
            // StatusInfo_TextBox
            // 
            this.StatusInfo_TextBox.BackColor = System.Drawing.SystemColors.Info;
            this.StatusInfo_TextBox.Font = new System.Drawing.Font("宋体", 11F);
            this.StatusInfo_TextBox.Location = new System.Drawing.Point(9, 9);
            this.StatusInfo_TextBox.Multiline = true;
            this.StatusInfo_TextBox.Name = "StatusInfo_TextBox";
            this.StatusInfo_TextBox.Size = new System.Drawing.Size(481, 27);
            this.StatusInfo_TextBox.TabIndex = 3;
            // 
            // lbx_image
            // 
            this.lbx_image.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_image.FormattingEnabled = true;
            this.lbx_image.ItemHeight = 12;
            this.lbx_image.Location = new System.Drawing.Point(2, 27);
            this.lbx_image.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_image.Name = "lbx_image";
            this.lbx_image.Size = new System.Drawing.Size(195, 85);
            this.lbx_image.TabIndex = 6;
            this.lbx_image.SelectedIndexChanged += new System.EventHandler(this.lbx_image_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel1);
            this.groupBox1.Location = new System.Drawing.Point(637, 3);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(203, 132);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "检测项选择";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.lbx_image, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.cbx_curInspectItems, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(2, 16);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 22.69504F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 77.30496F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(199, 114);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // cbx_curInspectItems
            // 
            this.cbx_curInspectItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbx_curInspectItems.FormattingEnabled = true;
            this.cbx_curInspectItems.Location = new System.Drawing.Point(2, 2);
            this.cbx_curInspectItems.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_curInspectItems.Name = "cbx_curInspectItems";
            this.cbx_curInspectItems.Size = new System.Drawing.Size(195, 20);
            this.cbx_curInspectItems.TabIndex = 7;
            this.cbx_curInspectItems.SelectedIndexChanged += new System.EventHandler(this.cbx_curInspectItems_SelectedIndexChanged);
            // 
            // gbx_resultShow
            // 
            this.gbx_resultShow.Controls.Add(this.tabControl1);
            this.gbx_resultShow.Location = new System.Drawing.Point(209, 196);
            this.gbx_resultShow.Name = "gbx_resultShow";
            this.gbx_resultShow.Size = new System.Drawing.Size(627, 296);
            this.gbx_resultShow.TabIndex = 4;
            this.gbx_resultShow.TabStop = false;
            this.gbx_resultShow.Text = "瑕疵数据";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage11);
            this.tabControl1.Controls.Add(this.tabPage12);
            this.tabControl1.Controls.Add(this.tabPage6);
            this.tabControl1.Controls.Add(this.tabPage9);
            this.tabControl1.Controls.Add(this.tabPage10);
            this.tabControl1.Controls.Add(this.tabPage13);
            this.tabControl1.Location = new System.Drawing.Point(3, 257);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(621, 120);
            this.tabControl1.TabIndex = 2;
            this.tabControl1.Visible = false;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dtgv_cryThresholdInfo);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(613, 94);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "二值化";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // dtgv_cryThresholdInfo
            // 
            this.dtgv_cryThresholdInfo.AllowUserToAddRows = false;
            this.dtgv_cryThresholdInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_cryThresholdInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRegion,
            this.colMethName,
            this.colThresholdType,
            this.colDefectMaxArea,
            this.colDefectNum,
            this.colDefectAreaRation,
            this.col_circularityMin,
            this.col_maxHoleNum,
            this.col_maxSkeRation,
            this.collengNGMax,
            this.collengNGNum});
            this.dtgv_cryThresholdInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_cryThresholdInfo.Location = new System.Drawing.Point(2, 2);
            this.dtgv_cryThresholdInfo.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_cryThresholdInfo.Name = "dtgv_cryThresholdInfo";
            this.dtgv_cryThresholdInfo.RowHeadersVisible = false;
            this.dtgv_cryThresholdInfo.RowHeadersWidth = 51;
            this.dtgv_cryThresholdInfo.RowTemplate.Height = 27;
            this.dtgv_cryThresholdInfo.Size = new System.Drawing.Size(609, 90);
            this.dtgv_cryThresholdInfo.TabIndex = 1;
            // 
            // colRegion
            // 
            this.colRegion.HeaderText = "区域";
            this.colRegion.MinimumWidth = 6;
            this.colRegion.Name = "colRegion";
            this.colRegion.Width = 60;
            // 
            // colMethName
            // 
            this.colMethName.HeaderText = "方法名";
            this.colMethName.MinimumWidth = 6;
            this.colMethName.Name = "colMethName";
            this.colMethName.ReadOnly = true;
            this.colMethName.Width = 60;
            // 
            // colThresholdType
            // 
            this.colThresholdType.HeaderText = "类型";
            this.colThresholdType.MinimumWidth = 6;
            this.colThresholdType.Name = "colThresholdType";
            this.colThresholdType.Width = 50;
            // 
            // colDefectMaxArea
            // 
            this.colDefectMaxArea.HeaderText = "最大瑕疵面积";
            this.colDefectMaxArea.MinimumWidth = 6;
            this.colDefectMaxArea.Name = "colDefectMaxArea";
            this.colDefectMaxArea.Width = 50;
            // 
            // colDefectNum
            // 
            this.colDefectNum.HeaderText = "瑕疵数目";
            this.colDefectNum.MinimumWidth = 6;
            this.colDefectNum.Name = "colDefectNum";
            this.colDefectNum.Width = 50;
            // 
            // colDefectAreaRation
            // 
            this.colDefectAreaRation.HeaderText = "瑕疵比例";
            this.colDefectAreaRation.MinimumWidth = 6;
            this.colDefectAreaRation.Name = "colDefectAreaRation";
            this.colDefectAreaRation.Width = 50;
            // 
            // col_circularityMin
            // 
            this.col_circularityMin.HeaderText = "最小圆度范围";
            this.col_circularityMin.Name = "col_circularityMin";
            this.col_circularityMin.Width = 50;
            // 
            // col_maxHoleNum
            // 
            this.col_maxHoleNum.HeaderText = "最多空洞数";
            this.col_maxHoleNum.Name = "col_maxHoleNum";
            this.col_maxHoleNum.Width = 50;
            // 
            // col_maxSkeRation
            // 
            this.col_maxSkeRation.HeaderText = "密集占比";
            this.col_maxSkeRation.Name = "col_maxSkeRation";
            this.col_maxSkeRation.Width = 50;
            // 
            // collengNGMax
            // 
            this.collengNGMax.HeaderText = "最长长度异常";
            this.collengNGMax.MinimumWidth = 6;
            this.collengNGMax.Name = "collengNGMax";
            this.collengNGMax.ReadOnly = true;
            this.collengNGMax.Width = 50;
            // 
            // collengNGNum
            // 
            this.collengNGNum.HeaderText = "长度异常数目";
            this.collengNGNum.MinimumWidth = 6;
            this.collengNGNum.Name = "collengNGNum";
            this.collengNGNum.ReadOnly = true;
            this.collengNGNum.Width = 50;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dtgv_breakLineInfo);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage2.Size = new System.Drawing.Size(613, 94);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "断线";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dtgv_breakLineInfo
            // 
            this.dtgv_breakLineInfo.AllowUserToAddRows = false;
            this.dtgv_breakLineInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_breakLineInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRegion2,
            this.colMethName2,
            this.colBreakLineType,
            this.colLineRation,
            this.colBreakNum});
            this.dtgv_breakLineInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_breakLineInfo.Location = new System.Drawing.Point(2, 2);
            this.dtgv_breakLineInfo.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_breakLineInfo.Name = "dtgv_breakLineInfo";
            this.dtgv_breakLineInfo.RowHeadersVisible = false;
            this.dtgv_breakLineInfo.RowHeadersWidth = 51;
            this.dtgv_breakLineInfo.RowTemplate.Height = 27;
            this.dtgv_breakLineInfo.Size = new System.Drawing.Size(609, 90);
            this.dtgv_breakLineInfo.TabIndex = 1;
            // 
            // colRegion2
            // 
            this.colRegion2.HeaderText = "区域";
            this.colRegion2.MinimumWidth = 6;
            this.colRegion2.Name = "colRegion2";
            this.colRegion2.ReadOnly = true;
            this.colRegion2.Width = 60;
            // 
            // colMethName2
            // 
            this.colMethName2.HeaderText = "方法名";
            this.colMethName2.MinimumWidth = 6;
            this.colMethName2.Name = "colMethName2";
            this.colMethName2.ReadOnly = true;
            this.colMethName2.Width = 80;
            // 
            // colBreakLineType
            // 
            this.colBreakLineType.HeaderText = "类型";
            this.colBreakLineType.MinimumWidth = 6;
            this.colBreakLineType.Name = "colBreakLineType";
            this.colBreakLineType.ReadOnly = true;
            this.colBreakLineType.Width = 80;
            // 
            // colLineRation
            // 
            this.colLineRation.HeaderText = "线长度%";
            this.colLineRation.MinimumWidth = 6;
            this.colLineRation.Name = "colLineRation";
            this.colLineRation.ReadOnly = true;
            this.colLineRation.Width = 60;
            // 
            // colBreakNum
            // 
            this.colBreakNum.HeaderText = "断开数";
            this.colBreakNum.MinimumWidth = 6;
            this.colBreakNum.Name = "colBreakNum";
            this.colBreakNum.ReadOnly = true;
            this.colBreakNum.Width = 60;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.dtgv_cryMoreInfo);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage3.Size = new System.Drawing.Size(613, 94);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "多晶";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // dtgv_cryMoreInfo
            // 
            this.dtgv_cryMoreInfo.AllowUserToAddRows = false;
            this.dtgv_cryMoreInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_cryMoreInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRegion3,
            this.colMethName3,
            this.colCryMoreType,
            this.colCryMoreHeight,
            this.colCryMoreWidth});
            this.dtgv_cryMoreInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_cryMoreInfo.Location = new System.Drawing.Point(2, 2);
            this.dtgv_cryMoreInfo.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_cryMoreInfo.Name = "dtgv_cryMoreInfo";
            this.dtgv_cryMoreInfo.RowHeadersVisible = false;
            this.dtgv_cryMoreInfo.RowHeadersWidth = 51;
            this.dtgv_cryMoreInfo.RowTemplate.Height = 27;
            this.dtgv_cryMoreInfo.Size = new System.Drawing.Size(609, 90);
            this.dtgv_cryMoreInfo.TabIndex = 0;
            // 
            // colRegion3
            // 
            this.colRegion3.HeaderText = "区域";
            this.colRegion3.MinimumWidth = 6;
            this.colRegion3.Name = "colRegion3";
            this.colRegion3.ReadOnly = true;
            this.colRegion3.Width = 60;
            // 
            // colMethName3
            // 
            this.colMethName3.HeaderText = "方法名";
            this.colMethName3.MinimumWidth = 6;
            this.colMethName3.Name = "colMethName3";
            this.colMethName3.ReadOnly = true;
            this.colMethName3.Width = 80;
            // 
            // colCryMoreType
            // 
            this.colCryMoreType.HeaderText = "类型";
            this.colCryMoreType.MinimumWidth = 6;
            this.colCryMoreType.Name = "colCryMoreType";
            this.colCryMoreType.Width = 80;
            // 
            // colCryMoreHeight
            // 
            this.colCryMoreHeight.HeaderText = "高度";
            this.colCryMoreHeight.MinimumWidth = 6;
            this.colCryMoreHeight.Name = "colCryMoreHeight";
            this.colCryMoreHeight.ReadOnly = true;
            this.colCryMoreHeight.Width = 60;
            // 
            // colCryMoreWidth
            // 
            this.colCryMoreWidth.HeaderText = "宽度";
            this.colCryMoreWidth.MinimumWidth = 6;
            this.colCryMoreWidth.Name = "colCryMoreWidth";
            this.colCryMoreWidth.ReadOnly = true;
            this.colCryMoreWidth.Width = 60;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.dtgv_cryLackOfInfo);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(613, 94);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "磊缺";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // dtgv_cryLackOfInfo
            // 
            this.dtgv_cryLackOfInfo.AllowUserToAddRows = false;
            this.dtgv_cryLackOfInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_cryLackOfInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRegion4,
            this.colMethName4,
            this.colMethType4,
            this.colLackOfArea,
            this.colLackOfNum});
            this.dtgv_cryLackOfInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_cryLackOfInfo.Location = new System.Drawing.Point(0, 0);
            this.dtgv_cryLackOfInfo.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_cryLackOfInfo.Name = "dtgv_cryLackOfInfo";
            this.dtgv_cryLackOfInfo.RowHeadersVisible = false;
            this.dtgv_cryLackOfInfo.RowHeadersWidth = 51;
            this.dtgv_cryLackOfInfo.RowTemplate.Height = 27;
            this.dtgv_cryLackOfInfo.Size = new System.Drawing.Size(613, 94);
            this.dtgv_cryLackOfInfo.TabIndex = 1;
            // 
            // colRegion4
            // 
            this.colRegion4.HeaderText = "区域";
            this.colRegion4.MinimumWidth = 6;
            this.colRegion4.Name = "colRegion4";
            this.colRegion4.ReadOnly = true;
            this.colRegion4.Width = 60;
            // 
            // colMethName4
            // 
            this.colMethName4.HeaderText = "方法名";
            this.colMethName4.MinimumWidth = 6;
            this.colMethName4.Name = "colMethName4";
            this.colMethName4.ReadOnly = true;
            this.colMethName4.Width = 80;
            // 
            // colMethType4
            // 
            this.colMethType4.HeaderText = "类型";
            this.colMethType4.MinimumWidth = 6;
            this.colMethType4.Name = "colMethType4";
            this.colMethType4.ReadOnly = true;
            this.colMethType4.Width = 80;
            // 
            // colLackOfArea
            // 
            this.colLackOfArea.HeaderText = "磊缺大小";
            this.colLackOfArea.MinimumWidth = 6;
            this.colLackOfArea.Name = "colLackOfArea";
            this.colLackOfArea.ReadOnly = true;
            this.colLackOfArea.Width = 80;
            // 
            // colLackOfNum
            // 
            this.colLackOfNum.HeaderText = "磊缺数量";
            this.colLackOfNum.MinimumWidth = 6;
            this.colLackOfNum.Name = "colLackOfNum";
            this.colLackOfNum.ReadOnly = true;
            this.colLackOfNum.Width = 80;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.dtgv_regionCompleteInfo);
            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage5.Size = new System.Drawing.Size(613, 94);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "完整性";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // dtgv_regionCompleteInfo
            // 
            this.dtgv_regionCompleteInfo.AllowUserToAddRows = false;
            this.dtgv_regionCompleteInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_regionCompleteInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCompleteRegion,
            this.colCompleteName,
            this.colCompleteType,
            this.colCompleteNum,
            this.colCompleteArea,
            this.colCompleteAreaRatio});
            this.dtgv_regionCompleteInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_regionCompleteInfo.Location = new System.Drawing.Point(2, 2);
            this.dtgv_regionCompleteInfo.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_regionCompleteInfo.Name = "dtgv_regionCompleteInfo";
            this.dtgv_regionCompleteInfo.RowHeadersVisible = false;
            this.dtgv_regionCompleteInfo.RowHeadersWidth = 51;
            this.dtgv_regionCompleteInfo.RowTemplate.Height = 27;
            this.dtgv_regionCompleteInfo.Size = new System.Drawing.Size(609, 90);
            this.dtgv_regionCompleteInfo.TabIndex = 1;
            // 
            // colCompleteRegion
            // 
            this.colCompleteRegion.HeaderText = "区域";
            this.colCompleteRegion.MinimumWidth = 6;
            this.colCompleteRegion.Name = "colCompleteRegion";
            this.colCompleteRegion.ReadOnly = true;
            this.colCompleteRegion.Width = 60;
            // 
            // colCompleteName
            // 
            this.colCompleteName.HeaderText = "方法名";
            this.colCompleteName.MinimumWidth = 6;
            this.colCompleteName.Name = "colCompleteName";
            this.colCompleteName.ReadOnly = true;
            this.colCompleteName.Width = 80;
            // 
            // colCompleteType
            // 
            this.colCompleteType.HeaderText = "类型";
            this.colCompleteType.MinimumWidth = 6;
            this.colCompleteType.Name = "colCompleteType";
            this.colCompleteType.ReadOnly = true;
            this.colCompleteType.Width = 80;
            // 
            // colCompleteNum
            // 
            this.colCompleteNum.HeaderText = "数目";
            this.colCompleteNum.MinimumWidth = 6;
            this.colCompleteNum.Name = "colCompleteNum";
            this.colCompleteNum.ReadOnly = true;
            this.colCompleteNum.Width = 60;
            // 
            // colCompleteArea
            // 
            this.colCompleteArea.HeaderText = "面积";
            this.colCompleteArea.MinimumWidth = 6;
            this.colCompleteArea.Name = "colCompleteArea";
            this.colCompleteArea.ReadOnly = true;
            this.colCompleteArea.Width = 60;
            // 
            // colCompleteAreaRatio
            // 
            this.colCompleteAreaRatio.HeaderText = "面积比例";
            this.colCompleteAreaRatio.MinimumWidth = 6;
            this.colCompleteAreaRatio.Name = "colCompleteAreaRatio";
            this.colCompleteAreaRatio.ReadOnly = true;
            this.colCompleteAreaRatio.Width = 80;
            // 
            // tabPage11
            // 
            this.tabPage11.Controls.Add(this.dtgv_measure);
            this.tabPage11.Location = new System.Drawing.Point(4, 22);
            this.tabPage11.Name = "tabPage11";
            this.tabPage11.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage11.Size = new System.Drawing.Size(613, 94);
            this.tabPage11.TabIndex = 8;
            this.tabPage11.Text = "测量";
            this.tabPage11.UseVisualStyleBackColor = true;
            // 
            // dtgv_measure
            // 
            this.dtgv_measure.AllowUserToAddRows = false;
            this.dtgv_measure.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_measure.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_measureRegion,
            this.col_measureName,
            this.col_measureDistance});
            this.dtgv_measure.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_measure.Location = new System.Drawing.Point(3, 3);
            this.dtgv_measure.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_measure.Name = "dtgv_measure";
            this.dtgv_measure.RowHeadersVisible = false;
            this.dtgv_measure.RowHeadersWidth = 51;
            this.dtgv_measure.RowTemplate.Height = 27;
            this.dtgv_measure.Size = new System.Drawing.Size(607, 88);
            this.dtgv_measure.TabIndex = 3;
            // 
            // col_measureRegion
            // 
            this.col_measureRegion.HeaderText = "区域";
            this.col_measureRegion.MinimumWidth = 6;
            this.col_measureRegion.Name = "col_measureRegion";
            this.col_measureRegion.ReadOnly = true;
            this.col_measureRegion.Width = 60;
            // 
            // col_measureName
            // 
            this.col_measureName.HeaderText = "方法名";
            this.col_measureName.MinimumWidth = 6;
            this.col_measureName.Name = "col_measureName";
            this.col_measureName.ReadOnly = true;
            this.col_measureName.Width = 80;
            // 
            // col_measureDistance
            // 
            this.col_measureDistance.HeaderText = "测量距离";
            this.col_measureDistance.MinimumWidth = 6;
            this.col_measureDistance.Name = "col_measureDistance";
            this.col_measureDistance.ReadOnly = true;
            this.col_measureDistance.Width = 200;
            // 
            // tabPage12
            // 
            this.tabPage12.Controls.Add(this.dtgv_fitMeasure);
            this.tabPage12.Location = new System.Drawing.Point(4, 22);
            this.tabPage12.Name = "tabPage12";
            this.tabPage12.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage12.Size = new System.Drawing.Size(613, 94);
            this.tabPage12.TabIndex = 9;
            this.tabPage12.Text = "拟合";
            this.tabPage12.UseVisualStyleBackColor = true;
            // 
            // dtgv_fitMeasure
            // 
            this.dtgv_fitMeasure.AllowUserToAddRows = false;
            this.dtgv_fitMeasure.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_fitMeasure.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_fitMeasureRegion,
            this.col_fitMeasureName,
            this.col_fitMeasureDistance});
            this.dtgv_fitMeasure.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_fitMeasure.Location = new System.Drawing.Point(3, 3);
            this.dtgv_fitMeasure.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_fitMeasure.Name = "dtgv_fitMeasure";
            this.dtgv_fitMeasure.RowHeadersVisible = false;
            this.dtgv_fitMeasure.RowHeadersWidth = 51;
            this.dtgv_fitMeasure.RowTemplate.Height = 27;
            this.dtgv_fitMeasure.Size = new System.Drawing.Size(607, 88);
            this.dtgv_fitMeasure.TabIndex = 6;
            // 
            // col_fitMeasureRegion
            // 
            this.col_fitMeasureRegion.HeaderText = "区域";
            this.col_fitMeasureRegion.MinimumWidth = 6;
            this.col_fitMeasureRegion.Name = "col_fitMeasureRegion";
            this.col_fitMeasureRegion.ReadOnly = true;
            this.col_fitMeasureRegion.Width = 60;
            // 
            // col_fitMeasureName
            // 
            this.col_fitMeasureName.HeaderText = "方法名";
            this.col_fitMeasureName.MinimumWidth = 6;
            this.col_fitMeasureName.Name = "col_fitMeasureName";
            this.col_fitMeasureName.ReadOnly = true;
            this.col_fitMeasureName.Width = 80;
            // 
            // col_fitMeasureDistance
            // 
            this.col_fitMeasureDistance.HeaderText = "拟合大小";
            this.col_fitMeasureDistance.MinimumWidth = 6;
            this.col_fitMeasureDistance.Name = "col_fitMeasureDistance";
            this.col_fitMeasureDistance.ReadOnly = true;
            this.col_fitMeasureDistance.Width = 200;
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.dtgv_colorDiff);
            this.tabPage6.Location = new System.Drawing.Point(4, 22);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage6.Size = new System.Drawing.Size(613, 94);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "色差";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // dtgv_colorDiff
            // 
            this.dtgv_colorDiff.AllowUserToAddRows = false;
            this.dtgv_colorDiff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_colorDiff.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_colorDiffRegion,
            this.col_colorDiffName,
            this.col_colorDiffType,
            this.col_colorDiffMaxArea,
            this.col_colorDiffNum,
            this.col_colorDiffAreaRatio});
            this.dtgv_colorDiff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_colorDiff.Location = new System.Drawing.Point(3, 3);
            this.dtgv_colorDiff.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_colorDiff.Name = "dtgv_colorDiff";
            this.dtgv_colorDiff.RowHeadersVisible = false;
            this.dtgv_colorDiff.RowHeadersWidth = 51;
            this.dtgv_colorDiff.RowTemplate.Height = 27;
            this.dtgv_colorDiff.Size = new System.Drawing.Size(607, 88);
            this.dtgv_colorDiff.TabIndex = 3;
            // 
            // col_colorDiffRegion
            // 
            this.col_colorDiffRegion.HeaderText = "区域";
            this.col_colorDiffRegion.MinimumWidth = 6;
            this.col_colorDiffRegion.Name = "col_colorDiffRegion";
            this.col_colorDiffRegion.Width = 60;
            // 
            // col_colorDiffName
            // 
            this.col_colorDiffName.HeaderText = "方法名";
            this.col_colorDiffName.MinimumWidth = 6;
            this.col_colorDiffName.Name = "col_colorDiffName";
            this.col_colorDiffName.ReadOnly = true;
            this.col_colorDiffName.Width = 80;
            // 
            // col_colorDiffType
            // 
            this.col_colorDiffType.HeaderText = "类型";
            this.col_colorDiffType.MinimumWidth = 6;
            this.col_colorDiffType.Name = "col_colorDiffType";
            this.col_colorDiffType.Width = 80;
            // 
            // col_colorDiffMaxArea
            // 
            this.col_colorDiffMaxArea.HeaderText = "最大瑕疵面积";
            this.col_colorDiffMaxArea.MinimumWidth = 6;
            this.col_colorDiffMaxArea.Name = "col_colorDiffMaxArea";
            this.col_colorDiffMaxArea.Width = 50;
            // 
            // col_colorDiffNum
            // 
            this.col_colorDiffNum.HeaderText = "瑕疵数目";
            this.col_colorDiffNum.MinimumWidth = 6;
            this.col_colorDiffNum.Name = "col_colorDiffNum";
            this.col_colorDiffNum.Width = 50;
            // 
            // col_colorDiffAreaRatio
            // 
            this.col_colorDiffAreaRatio.HeaderText = "瑕疵比例";
            this.col_colorDiffAreaRatio.MinimumWidth = 6;
            this.col_colorDiffAreaRatio.Name = "col_colorDiffAreaRatio";
            this.col_colorDiffAreaRatio.Width = 50;
            // 
            // tabPage9
            // 
            this.tabPage9.Controls.Add(this.dtgv_edgeSize);
            this.tabPage9.Location = new System.Drawing.Point(4, 22);
            this.tabPage9.Name = "tabPage9";
            this.tabPage9.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage9.Size = new System.Drawing.Size(613, 94);
            this.tabPage9.TabIndex = 6;
            this.tabPage9.Text = "大小边";
            this.tabPage9.UseVisualStyleBackColor = true;
            // 
            // dtgv_edgeSize
            // 
            this.dtgv_edgeSize.AllowUserToAddRows = false;
            this.dtgv_edgeSize.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_edgeSize.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_edgeSizeRegion,
            this.col_edgeSizeName,
            this.col_edgeSizeType,
            this.col_edgeSizeWidthRatio,
            this.col_edgeSizeHeightRatio});
            this.dtgv_edgeSize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_edgeSize.Location = new System.Drawing.Point(3, 3);
            this.dtgv_edgeSize.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_edgeSize.Name = "dtgv_edgeSize";
            this.dtgv_edgeSize.RowHeadersVisible = false;
            this.dtgv_edgeSize.RowHeadersWidth = 51;
            this.dtgv_edgeSize.RowTemplate.Height = 27;
            this.dtgv_edgeSize.Size = new System.Drawing.Size(607, 88);
            this.dtgv_edgeSize.TabIndex = 2;
            // 
            // col_edgeSizeRegion
            // 
            this.col_edgeSizeRegion.HeaderText = "区域";
            this.col_edgeSizeRegion.MinimumWidth = 6;
            this.col_edgeSizeRegion.Name = "col_edgeSizeRegion";
            this.col_edgeSizeRegion.ReadOnly = true;
            this.col_edgeSizeRegion.Width = 60;
            // 
            // col_edgeSizeName
            // 
            this.col_edgeSizeName.HeaderText = "方法名";
            this.col_edgeSizeName.MinimumWidth = 6;
            this.col_edgeSizeName.Name = "col_edgeSizeName";
            this.col_edgeSizeName.ReadOnly = true;
            this.col_edgeSizeName.Width = 80;
            // 
            // col_edgeSizeType
            // 
            this.col_edgeSizeType.HeaderText = "类型";
            this.col_edgeSizeType.MinimumWidth = 6;
            this.col_edgeSizeType.Name = "col_edgeSizeType";
            this.col_edgeSizeType.ReadOnly = true;
            this.col_edgeSizeType.Width = 80;
            // 
            // col_edgeSizeWidthRatio
            // 
            this.col_edgeSizeWidthRatio.HeaderText = "水平比例%";
            this.col_edgeSizeWidthRatio.MinimumWidth = 6;
            this.col_edgeSizeWidthRatio.Name = "col_edgeSizeWidthRatio";
            this.col_edgeSizeWidthRatio.ReadOnly = true;
            this.col_edgeSizeWidthRatio.Width = 60;
            // 
            // col_edgeSizeHeightRatio
            // 
            this.col_edgeSizeHeightRatio.HeaderText = "竖直比例%";
            this.col_edgeSizeHeightRatio.MinimumWidth = 6;
            this.col_edgeSizeHeightRatio.Name = "col_edgeSizeHeightRatio";
            this.col_edgeSizeHeightRatio.ReadOnly = true;
            this.col_edgeSizeHeightRatio.Width = 60;
            // 
            // tabPage10
            // 
            this.tabPage10.Controls.Add(this.dtgv_circleRing);
            this.tabPage10.Location = new System.Drawing.Point(4, 22);
            this.tabPage10.Name = "tabPage10";
            this.tabPage10.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage10.Size = new System.Drawing.Size(613, 94);
            this.tabPage10.TabIndex = 7;
            this.tabPage10.Text = "环大小";
            this.tabPage10.UseVisualStyleBackColor = true;
            // 
            // dtgv_circleRing
            // 
            this.dtgv_circleRing.AllowUserToAddRows = false;
            this.dtgv_circleRing.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_circleRing.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_circleRingRegion,
            this.col_circleRingName,
            this.col_circleRingType,
            this.col_circleRingSize,
            this.col_circleRingLength,
            this.col_circleRingBreakNum});
            this.dtgv_circleRing.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_circleRing.Location = new System.Drawing.Point(3, 3);
            this.dtgv_circleRing.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_circleRing.Name = "dtgv_circleRing";
            this.dtgv_circleRing.RowHeadersVisible = false;
            this.dtgv_circleRing.RowHeadersWidth = 51;
            this.dtgv_circleRing.RowTemplate.Height = 27;
            this.dtgv_circleRing.Size = new System.Drawing.Size(607, 88);
            this.dtgv_circleRing.TabIndex = 3;
            // 
            // col_circleRingRegion
            // 
            this.col_circleRingRegion.HeaderText = "区域";
            this.col_circleRingRegion.MinimumWidth = 6;
            this.col_circleRingRegion.Name = "col_circleRingRegion";
            this.col_circleRingRegion.ReadOnly = true;
            this.col_circleRingRegion.Width = 60;
            // 
            // col_circleRingName
            // 
            this.col_circleRingName.HeaderText = "方法名";
            this.col_circleRingName.MinimumWidth = 6;
            this.col_circleRingName.Name = "col_circleRingName";
            this.col_circleRingName.ReadOnly = true;
            this.col_circleRingName.Width = 80;
            // 
            // col_circleRingType
            // 
            this.col_circleRingType.HeaderText = "类型";
            this.col_circleRingType.MinimumWidth = 6;
            this.col_circleRingType.Name = "col_circleRingType";
            this.col_circleRingType.ReadOnly = true;
            this.col_circleRingType.Width = 60;
            // 
            // col_circleRingSize
            // 
            this.col_circleRingSize.HeaderText = "环大小";
            this.col_circleRingSize.MinimumWidth = 6;
            this.col_circleRingSize.Name = "col_circleRingSize";
            this.col_circleRingSize.ReadOnly = true;
            this.col_circleRingSize.Width = 60;
            // 
            // col_circleRingLength
            // 
            this.col_circleRingLength.HeaderText = "环长度%";
            this.col_circleRingLength.Name = "col_circleRingLength";
            this.col_circleRingLength.Width = 60;
            // 
            // col_circleRingBreakNum
            // 
            this.col_circleRingBreakNum.HeaderText = "断开数目";
            this.col_circleRingBreakNum.Name = "col_circleRingBreakNum";
            this.col_circleRingBreakNum.Width = 60;
            // 
            // tabPage13
            // 
            this.tabPage13.Controls.Add(this.dtgv_marginCheck);
            this.tabPage13.Location = new System.Drawing.Point(4, 22);
            this.tabPage13.Name = "tabPage13";
            this.tabPage13.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage13.Size = new System.Drawing.Size(613, 94);
            this.tabPage13.TabIndex = 10;
            this.tabPage13.Text = "边缘检测";
            this.tabPage13.UseVisualStyleBackColor = true;
            // 
            // dtgv_marginCheck
            // 
            this.dtgv_marginCheck.AllowUserToAddRows = false;
            this.dtgv_marginCheck.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_marginCheck.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_marginCheckRegion,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.col_MarginCheckRation,
            this.col_marginCheckAngle});
            this.dtgv_marginCheck.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_marginCheck.Location = new System.Drawing.Point(3, 3);
            this.dtgv_marginCheck.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_marginCheck.Name = "dtgv_marginCheck";
            this.dtgv_marginCheck.RowHeadersVisible = false;
            this.dtgv_marginCheck.RowHeadersWidth = 51;
            this.dtgv_marginCheck.RowTemplate.Height = 27;
            this.dtgv_marginCheck.Size = new System.Drawing.Size(607, 88);
            this.dtgv_marginCheck.TabIndex = 4;
            // 
            // col_marginCheckRegion
            // 
            this.col_marginCheckRegion.HeaderText = "区域";
            this.col_marginCheckRegion.MinimumWidth = 6;
            this.col_marginCheckRegion.Name = "col_marginCheckRegion";
            this.col_marginCheckRegion.ReadOnly = true;
            this.col_marginCheckRegion.Width = 60;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "方法名";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 80;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "类型";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 60;
            // 
            // col_MarginCheckRation
            // 
            this.col_MarginCheckRation.HeaderText = "直线异常比例";
            this.col_MarginCheckRation.MinimumWidth = 6;
            this.col_MarginCheckRation.Name = "col_MarginCheckRation";
            this.col_MarginCheckRation.ReadOnly = true;
            this.col_MarginCheckRation.Width = 60;
            // 
            // col_marginCheckAngle
            // 
            this.col_marginCheckAngle.HeaderText = "边缘角度";
            this.col_marginCheckAngle.Name = "col_marginCheckAngle";
            this.col_marginCheckAngle.Width = 60;
            // 
            // gbx_inspectRegion
            // 
            this.gbx_inspectRegion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_inspectRegion.Location = new System.Drawing.Point(2, 2);
            this.gbx_inspectRegion.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_inspectRegion.Name = "gbx_inspectRegion";
            this.gbx_inspectRegion.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_inspectRegion.Size = new System.Drawing.Size(269, 330);
            this.gbx_inspectRegion.TabIndex = 9;
            this.gbx_inspectRegion.TabStop = false;
            this.gbx_inspectRegion.Text = "区域";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_locaParam);
            this.groupBox2.Controls.Add(this.Inspection_Button);
            this.groupBox2.Controls.Add(this.Location_Button);
            this.groupBox2.Controls.Add(this.Analyse_Button);
            this.groupBox2.Controls.Add(this.InspImage_Button);
            this.groupBox2.Location = new System.Drawing.Point(101, 123);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(90, 228);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "操作区";
            // 
            // btn_locaParam
            // 
            this.btn_locaParam.Location = new System.Drawing.Point(5, 173);
            this.btn_locaParam.Name = "btn_locaParam";
            this.btn_locaParam.Size = new System.Drawing.Size(74, 32);
            this.btn_locaParam.TabIndex = 9;
            this.btn_locaParam.Text = "定位参数";
            this.btn_locaParam.UseVisualStyleBackColor = true;
            this.btn_locaParam.Click += new System.EventHandler(this.btn_locaParam_Click);
            // 
            // gbx_cartRegionShow
            // 
            this.gbx_cartRegionShow.Location = new System.Drawing.Point(8, 56);
            this.gbx_cartRegionShow.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_cartRegionShow.Name = "gbx_cartRegionShow";
            this.gbx_cartRegionShow.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_cartRegionShow.Size = new System.Drawing.Size(88, 520);
            this.gbx_cartRegionShow.TabIndex = 12;
            this.gbx_cartRegionShow.TabStop = false;
            this.gbx_cartRegionShow.Text = "卡通图显示";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rbtn_cartZoomRegion);
            this.panel1.Controls.Add(this.rbtn_cartRegion);
            this.panel1.Location = new System.Drawing.Point(8, 6);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(88, 45);
            this.panel1.TabIndex = 13;
            // 
            // rbtn_cartZoomRegion
            // 
            this.rbtn_cartZoomRegion.AutoSize = true;
            this.rbtn_cartZoomRegion.Location = new System.Drawing.Point(13, 23);
            this.rbtn_cartZoomRegion.Margin = new System.Windows.Forms.Padding(2);
            this.rbtn_cartZoomRegion.Name = "rbtn_cartZoomRegion";
            this.rbtn_cartZoomRegion.Size = new System.Drawing.Size(59, 16);
            this.rbtn_cartZoomRegion.TabIndex = 1;
            this.rbtn_cartZoomRegion.Text = "缩放区";
            this.rbtn_cartZoomRegion.UseVisualStyleBackColor = true;
            this.rbtn_cartZoomRegion.CheckedChanged += new System.EventHandler(this.rbtn_cartRegion_CheckedChanged_1);
            // 
            // rbtn_cartRegion
            // 
            this.rbtn_cartRegion.AutoSize = true;
            this.rbtn_cartRegion.Checked = true;
            this.rbtn_cartRegion.Location = new System.Drawing.Point(13, 3);
            this.rbtn_cartRegion.Margin = new System.Windows.Forms.Padding(2);
            this.rbtn_cartRegion.Name = "rbtn_cartRegion";
            this.rbtn_cartRegion.Size = new System.Drawing.Size(59, 16);
            this.rbtn_cartRegion.TabIndex = 0;
            this.rbtn_cartRegion.TabStop = true;
            this.rbtn_cartRegion.Text = "卡通区";
            this.rbtn_cartRegion.UseVisualStyleBackColor = true;
            this.rbtn_cartRegion.CheckedChanged += new System.EventHandler(this.rbtn_cartRegion_CheckedChanged_1);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tableLayoutPanel2);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox3.Location = new System.Drawing.Point(0, 497);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(848, 471);
            this.groupBox3.TabIndex = 14;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "瑕疵预览";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 294F));
            this.tableLayoutPanel2.Controls.Add(this.dtgv_defectDataPreview, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(2, 16);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(844, 453);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // dtgv_defectDataPreview
            // 
            this.dtgv_defectDataPreview.AllowUserToAddRows = false;
            this.dtgv_defectDataPreview.AllowUserToDeleteRows = false;
            this.dtgv_defectDataPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_defectDataPreview.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colInfoType,
            this.colDefectValue,
            this.colDefectUnit});
            this.dtgv_defectDataPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_defectDataPreview.EnableHeadersVisualStyles = false;
            this.dtgv_defectDataPreview.Location = new System.Drawing.Point(552, 2);
            this.dtgv_defectDataPreview.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_defectDataPreview.Name = "dtgv_defectDataPreview";
            this.dtgv_defectDataPreview.RowHeadersWidth = 51;
            this.dtgv_defectDataPreview.RowTemplate.Height = 27;
            this.dtgv_defectDataPreview.Size = new System.Drawing.Size(290, 449);
            this.dtgv_defectDataPreview.TabIndex = 0;
            // 
            // colInfoType
            // 
            this.colInfoType.HeaderText = "类型";
            this.colInfoType.MinimumWidth = 6;
            this.colInfoType.Name = "colInfoType";
            this.colInfoType.Width = 125;
            // 
            // colDefectValue
            // 
            this.colDefectValue.HeaderText = "值";
            this.colDefectValue.MinimumWidth = 6;
            this.colDefectValue.Name = "colDefectValue";
            this.colDefectValue.Width = 125;
            // 
            // colDefectUnit
            // 
            this.colDefectUnit.HeaderText = "单位";
            this.colDefectUnit.MinimumWidth = 6;
            this.colDefectUnit.Name = "colDefectUnit";
            this.colDefectUnit.Width = 70;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.splitContainer2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(2, 2);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(546, 449);
            this.panel2.TabIndex = 1;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.hw_defectForm);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.txt_outPath);
            this.splitContainer2.Panel2.Controls.Add(this.btn_outImg);
            this.splitContainer2.Panel2.Controls.Add(this.label1);
            this.splitContainer2.Panel2.Controls.Add(this.nud_ImageLength);
            this.splitContainer2.Panel2.Controls.Add(this.btn_calDefectInfo);
            this.splitContainer2.Size = new System.Drawing.Size(546, 449);
            this.splitContainer2.SplitterDistance = 416;
            this.splitContainer2.TabIndex = 1;
            // 
            // hw_defectForm
            // 
            this.hw_defectForm.BackColor = System.Drawing.Color.Transparent;
            this.hw_defectForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hw_defectForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hw_defectForm.IsbarVisible = false;
            this.hw_defectForm.Location = new System.Drawing.Point(0, 0);
            this.hw_defectForm.Name = "hw_defectForm";
            this.hw_defectForm.Size = new System.Drawing.Size(546, 416);
            this.hw_defectForm.TabIndex = 1;
            // 
            // txt_outPath
            // 
            this.txt_outPath.Font = new System.Drawing.Font("宋体", 12F);
            this.txt_outPath.Location = new System.Drawing.Point(248, 8);
            this.txt_outPath.Name = "txt_outPath";
            this.txt_outPath.Size = new System.Drawing.Size(189, 26);
            this.txt_outPath.TabIndex = 4;
            this.txt_outPath.Text = "D:\\DefectImg";
            // 
            // btn_outImg
            // 
            this.btn_outImg.Location = new System.Drawing.Point(175, 7);
            this.btn_outImg.Margin = new System.Windows.Forms.Padding(2);
            this.btn_outImg.Name = "btn_outImg";
            this.btn_outImg.Size = new System.Drawing.Size(68, 27);
            this.btn_outImg.TabIndex = 3;
            this.btn_outImg.Text = "图片导出";
            this.btn_outImg.UseVisualStyleBackColor = true;
            this.btn_outImg.Click += new System.EventHandler(this.btn_outImg_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12F);
            this.label1.Location = new System.Drawing.Point(5, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "截图长宽:";
            // 
            // nud_ImageLength
            // 
            this.nud_ImageLength.Font = new System.Drawing.Font("宋体", 12F);
            this.nud_ImageLength.Location = new System.Drawing.Point(87, 8);
            this.nud_ImageLength.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nud_ImageLength.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nud_ImageLength.Name = "nud_ImageLength";
            this.nud_ImageLength.Size = new System.Drawing.Size(83, 26);
            this.nud_ImageLength.TabIndex = 1;
            this.nud_ImageLength.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // btn_calDefectInfo
            // 
            this.btn_calDefectInfo.Location = new System.Drawing.Point(442, 5);
            this.btn_calDefectInfo.Margin = new System.Windows.Forms.Padding(2);
            this.btn_calDefectInfo.Name = "btn_calDefectInfo";
            this.btn_calDefectInfo.Size = new System.Drawing.Size(68, 27);
            this.btn_calDefectInfo.TabIndex = 0;
            this.btn_calDefectInfo.Text = "提取信息";
            this.btn_calDefectInfo.UseVisualStyleBackColor = true;
            this.btn_calDefectInfo.Click += new System.EventHandler(this.btn_calDefectInfo_Click);
            // 
            // ckb_singModel
            // 
            this.ckb_singModel.AutoSize = true;
            this.ckb_singModel.Location = new System.Drawing.Point(655, 14);
            this.ckb_singModel.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_singModel.Name = "ckb_singModel";
            this.ckb_singModel.Size = new System.Drawing.Size(72, 16);
            this.ckb_singModel.TabIndex = 15;
            this.ckb_singModel.Text = "单颗视图";
            this.ckb_singModel.UseVisualStyleBackColor = true;
            this.ckb_singModel.CheckedChanged += new System.EventHandler(this.ckb_singModel_CheckedChanged);
            // 
            // ckb_regionSetFill
            // 
            this.ckb_regionSetFill.AutoSize = true;
            this.ckb_regionSetFill.Location = new System.Drawing.Point(577, 14);
            this.ckb_regionSetFill.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_regionSetFill.Name = "ckb_regionSetFill";
            this.ckb_regionSetFill.Size = new System.Drawing.Size(72, 16);
            this.ckb_regionSetFill.TabIndex = 16;
            this.ckb_regionSetFill.Text = "填充区域";
            this.ckb_regionSetFill.UseVisualStyleBackColor = true;
            this.ckb_regionSetFill.CheckedChanged += new System.EventHandler(this.ckb_regionSetFill_CheckedChanged);
            // 
            // btn_clearROI
            // 
            this.btn_clearROI.Location = new System.Drawing.Point(494, 9);
            this.btn_clearROI.Margin = new System.Windows.Forms.Padding(2);
            this.btn_clearROI.Name = "btn_clearROI";
            this.btn_clearROI.Size = new System.Drawing.Size(70, 26);
            this.btn_clearROI.TabIndex = 17;
            this.btn_clearROI.Text = "清空区域";
            this.btn_clearROI.UseVisualStyleBackColor = true;
            this.btn_clearROI.Click += new System.EventHandler(this.btn_clearROI_Click);
            // 
            // gbx_mutiChannel
            // 
            this.gbx_mutiChannel.Controls.Add(this.btn_showImgV);
            this.gbx_mutiChannel.Controls.Add(this.btn_showImgS);
            this.gbx_mutiChannel.Controls.Add(this.btn_showImgH);
            this.gbx_mutiChannel.Location = new System.Drawing.Point(101, 6);
            this.gbx_mutiChannel.Name = "gbx_mutiChannel";
            this.gbx_mutiChannel.Size = new System.Drawing.Size(90, 112);
            this.gbx_mutiChannel.TabIndex = 20;
            this.gbx_mutiChannel.TabStop = false;
            this.gbx_mutiChannel.Text = "HSV图像查看";
            this.gbx_mutiChannel.Visible = false;
            // 
            // btn_showImgV
            // 
            this.btn_showImgV.Location = new System.Drawing.Point(8, 78);
            this.btn_showImgV.Name = "btn_showImgV";
            this.btn_showImgV.Size = new System.Drawing.Size(75, 23);
            this.btn_showImgV.TabIndex = 2;
            this.btn_showImgV.Text = "V(亮度)";
            this.btn_showImgV.UseVisualStyleBackColor = true;
            this.btn_showImgV.Click += new System.EventHandler(this.btn_showImgV_Click);
            // 
            // btn_showImgS
            // 
            this.btn_showImgS.Location = new System.Drawing.Point(8, 49);
            this.btn_showImgS.Name = "btn_showImgS";
            this.btn_showImgS.Size = new System.Drawing.Size(75, 23);
            this.btn_showImgS.TabIndex = 1;
            this.btn_showImgS.Text = "S(饱和度)";
            this.btn_showImgS.UseVisualStyleBackColor = true;
            this.btn_showImgS.Click += new System.EventHandler(this.btn_showImgS_Click);
            // 
            // btn_showImgH
            // 
            this.btn_showImgH.Location = new System.Drawing.Point(8, 17);
            this.btn_showImgH.Name = "btn_showImgH";
            this.btn_showImgH.Size = new System.Drawing.Size(75, 23);
            this.btn_showImgH.TabIndex = 0;
            this.btn_showImgH.Text = "H(颜色)";
            this.btn_showImgH.UseVisualStyleBackColor = true;
            this.btn_showImgH.Click += new System.EventHandler(this.btn_showImgH_Click);
            // 
            // pnl_imageTypes
            // 
            this.pnl_imageTypes.Location = new System.Drawing.Point(207, 142);
            this.pnl_imageTypes.Name = "pnl_imageTypes";
            this.pnl_imageTypes.Size = new System.Drawing.Size(629, 48);
            this.pnl_imageTypes.TabIndex = 21;
            this.pnl_imageTypes.Visible = false;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tableLayoutPanel3);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBox2);
            this.splitContainer1.Panel2.Controls.Add(this.pnl_imageTypes);
            this.splitContainer1.Panel2.Controls.Add(this.panel1);
            this.splitContainer1.Panel2.Controls.Add(this.gbx_mutiChannel);
            this.splitContainer1.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer1.Panel2.Controls.Add(this.gbx_resultShow);
            this.splitContainer1.Panel2.Controls.Add(this.groupBox3);
            this.splitContainer1.Panel2.Controls.Add(this.ColorImg_hWind);
            this.splitContainer1.Panel2.Controls.Add(this.gbx_cartRegionShow);
            this.splitContainer1.Size = new System.Drawing.Size(1770, 968);
            this.splitContainer1.SplitterDistance = 918;
            this.splitContainer1.TabIndex = 0;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.panel3, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.DieImg_Panel, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.panel4, 0, 2);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(918, 968);
            this.tableLayoutPanel3.TabIndex = 18;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.StatusInfo_TextBox);
            this.panel3.Controls.Add(this.ckb_singModel);
            this.panel3.Controls.Add(this.ckb_regionSetFill);
            this.panel3.Controls.Add(this.btn_clearROI);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(912, 42);
            this.panel3.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.tableLayoutPanel4);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(3, 631);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(912, 334);
            this.panel4.TabIndex = 1;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel4.Controls.Add(this.gbx_inspectRegion, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.tbc_defectMeths, 1, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(912, 334);
            this.tableLayoutPanel4.TabIndex = 11;
            // 
            // tbc_defectMeths
            // 
            this.tbc_defectMeths.Controls.Add(this.tabPage7);
            this.tbc_defectMeths.Controls.Add(this.tabPage8);
            this.tbc_defectMeths.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_defectMeths.Location = new System.Drawing.Point(276, 3);
            this.tbc_defectMeths.Name = "tbc_defectMeths";
            this.tbc_defectMeths.SelectedIndex = 0;
            this.tbc_defectMeths.Size = new System.Drawing.Size(633, 328);
            this.tbc_defectMeths.TabIndex = 10;
            this.tbc_defectMeths.SelectedIndexChanged += new System.EventHandler(this.tbc_defectMeths_SelectedIndexChanged);
            // 
            // tabPage7
            // 
            this.tabPage7.Location = new System.Drawing.Point(4, 22);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage7.Size = new System.Drawing.Size(625, 302);
            this.tabPage7.TabIndex = 0;
            this.tabPage7.Text = "tabPage7";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // tabPage8
            // 
            this.tabPage8.Location = new System.Drawing.Point(4, 22);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage8.Size = new System.Drawing.Size(625, 302);
            this.tabPage8.TabIndex = 1;
            this.tabPage8.Text = "tabPage8";
            this.tabPage8.UseVisualStyleBackColor = true;
            // 
            // DefectDieInfo_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1770, 968);
            this.Controls.Add(this.splitContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "DefectDieInfo_Form";
            this.Text = "DefectDieInfo_Form";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DefectDieInfo_Form_FormClosing);
            this.Load += new System.EventHandler(this.DefectDieInfo_Form_Load);
            this.DieImg_Panel.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.gbx_resultShow.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_cryThresholdInfo)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_breakLineInfo)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_cryMoreInfo)).EndInit();
            this.tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_cryLackOfInfo)).EndInit();
            this.tabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_regionCompleteInfo)).EndInit();
            this.tabPage11.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_measure)).EndInit();
            this.tabPage12.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_fitMeasure)).EndInit();
            this.tabPage6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_colorDiff)).EndInit();
            this.tabPage9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_edgeSize)).EndInit();
            this.tabPage10.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_circleRing)).EndInit();
            this.tabPage13.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_marginCheck)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_defectDataPreview)).EndInit();
            this.panel2.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_ImageLength)).EndInit();
            this.gbx_mutiChannel.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tbc_defectMeths.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel DieImg_Panel;
        private HalconDotNet.HWindowControl ColorImg_hWind;
        private System.Windows.Forms.Button Location_Button;
        private System.Windows.Forms.Button Inspection_Button;
        private System.Windows.Forms.Button Analyse_Button;
        private System.Windows.Forms.Button InspImage_Button;
        private System.Windows.Forms.TextBox StatusInfo_TextBox;
        private System.Windows.Forms.ListBox lbx_image;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.ComboBox cbx_curInspectItems;
        private System.Windows.Forms.GroupBox gbx_resultShow;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dtgv_cryThresholdInfo;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dtgv_breakLineInfo;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dtgv_cryMoreInfo;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.DataGridView dtgv_cryLackOfInfo;
        private System.Windows.Forms.GroupBox gbx_inspectRegion;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox gbx_cartRegionShow;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rbtn_cartZoomRegion;
        private System.Windows.Forms.RadioButton rbtn_cartRegion;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.DataGridView dtgv_defectDataPreview;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInfoType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDefectValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDefectUnit;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_calDefectInfo;
        //private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegion2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMethName2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBreakLineType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineRation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBreakNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegion3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMethName3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCryMoreType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCryMoreHeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCryMoreWidth;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegion4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMethName4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMethType4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLackOfArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLackOfNum;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.DataGridView dtgv_regionCompleteInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCompleteRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCompleteName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCompleteType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCompleteNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCompleteArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCompleteAreaRatio;
        private System.Windows.Forms.CheckBox ckb_singModel;
        private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.CheckBox ckb_regionSetFill;
        private System.Windows.Forms.Button btn_clearROI;
        private System.Windows.Forms.Button btn_locaParam;
        private System.Windows.Forms.GroupBox gbx_mutiChannel;
        private System.Windows.Forms.Button btn_showImgV;
        private System.Windows.Forms.Button btn_showImgS;
        private System.Windows.Forms.Button btn_showImgH;
        private System.Windows.Forms.Panel pnl_imageTypes;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.DataGridView dtgv_colorDiff;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_colorDiffRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_colorDiffName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_colorDiffType;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_colorDiffMaxArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_colorDiffNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_colorDiffAreaRatio;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TabControl tbc_defectMeths;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.TabPage tabPage8;
        private System.Windows.Forms.TabPage tabPage9;
        private System.Windows.Forms.DataGridView dtgv_edgeSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_edgeSizeRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_edgeSizeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_edgeSizeType;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_edgeSizeWidthRatio;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_edgeSizeHeightRatio;
        private System.Windows.Forms.TabPage tabPage10;
        private System.Windows.Forms.DataGridView dtgv_circleRing;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_circleRingRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_circleRingName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_circleRingType;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_circleRingSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_circleRingLength;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_circleRingBreakNum;
        private System.Windows.Forms.TabPage tabPage11;
        private System.Windows.Forms.DataGridView dtgv_measure;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_measureRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_measureName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_measureDistance;
        private System.Windows.Forms.TabPage tabPage12;
        private System.Windows.Forms.DataGridView dtgv_fitMeasure;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_fitMeasureRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_fitMeasureName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_fitMeasureDistance;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMethName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThresholdType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDefectMaxArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDefectNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDefectAreaRation;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_circularityMin;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_maxHoleNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_maxSkeRation;
        private System.Windows.Forms.DataGridViewTextBoxColumn collengNGMax;
        private System.Windows.Forms.DataGridViewTextBoxColumn collengNGNum;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private ViewWindow.HWindow_Final hw_defectForm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nud_ImageLength;
        private System.Windows.Forms.Button btn_outImg;
        private System.Windows.Forms.TextBox txt_outPath;
        private System.Windows.Forms.TabPage tabPage13;
        private System.Windows.Forms.DataGridView dtgv_marginCheck;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_marginCheckRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_MarginCheckRation;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_marginCheckAngle;
    }
}