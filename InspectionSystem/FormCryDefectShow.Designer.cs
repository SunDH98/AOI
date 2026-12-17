namespace InspectionSystem
{
    partial class FormCryDefectShow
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbx_inspectItem = new System.Windows.Forms.ListBox();
            this.gbx_resultShow = new System.Windows.Forms.GroupBox();
            this.gbx_inspectRegion = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_varaitionConfig = new System.Windows.Forms.Button();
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
            this.ckb_regionSetFill = new System.Windows.Forms.CheckBox();
            this.btn_clearROI = new System.Windows.Forms.Button();
            this.gbx_mutiChannel = new System.Windows.Forms.GroupBox();
            this.btn_showImgV = new System.Windows.Forms.Button();
            this.btn_showImgS = new System.Windows.Forms.Button();
            this.btn_showImgH = new System.Windows.Forms.Button();
            this.pnl_imageTypes = new System.Windows.Forms.Panel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.tbc_defectMeths = new System.Windows.Forms.TabControl();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.tabPage8 = new System.Windows.Forms.TabPage();
            this.gbx_die = new System.Windows.Forms.GroupBox();
            this.gbx_dieType = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.DieImg_Panel.SuspendLayout();
            this.groupBox1.SuspendLayout();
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
            this.tableLayoutPanel3.SuspendLayout();
            this.panel3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tbc_defectMeths.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            this.SuspendLayout();
            // 
            // DieImg_Panel
            // 
            this.DieImg_Panel.Controls.Add(this.hWindow_main);
            this.DieImg_Panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DieImg_Panel.Location = new System.Drawing.Point(3, 56);
            this.DieImg_Panel.Name = "DieImg_Panel";
            this.DieImg_Panel.Size = new System.Drawing.Size(986, 632);
            this.DieImg_Panel.TabIndex = 0;
            // 
            // hWindow_main
            // 
            this.hWindow_main.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_main.IsbarVisible = true;
            this.hWindow_main.Location = new System.Drawing.Point(0, 0);
            this.hWindow_main.Margin = new System.Windows.Forms.Padding(4);
            this.hWindow_main.Name = "hWindow_main";
            this.hWindow_main.Size = new System.Drawing.Size(986, 632);
            this.hWindow_main.TabIndex = 0;
            this.hWindow_main.SignalClick += new ViewWindow.HWindow_Final.SignalClickHandle(this.hWindow_main_SignalClick);
            // 
            // ColorImg_hWind
            // 
            this.ColorImg_hWind.BackColor = System.Drawing.Color.Black;
            this.ColorImg_hWind.BorderColor = System.Drawing.Color.Black;
            this.ColorImg_hWind.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ColorImg_hWind.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.ColorImg_hWind.Location = new System.Drawing.Point(0, 0);
            this.ColorImg_hWind.Name = "ColorImg_hWind";
            this.ColorImg_hWind.Size = new System.Drawing.Size(441, 199);
            this.ColorImg_hWind.TabIndex = 0;
            this.ColorImg_hWind.WindowSize = new System.Drawing.Size(441, 199);
            // 
            // Location_Button
            // 
            this.Location_Button.Location = new System.Drawing.Point(335, 14);
            this.Location_Button.Name = "Location_Button";
            this.Location_Button.Size = new System.Drawing.Size(75, 32);
            this.Location_Button.TabIndex = 7;
            this.Location_Button.Text = "定位信息";
            this.Location_Button.UseVisualStyleBackColor = true;
            this.Location_Button.Visible = false;
            this.Location_Button.Click += new System.EventHandler(this.Location_Button_Click);
            // 
            // Inspection_Button
            // 
            this.Inspection_Button.Location = new System.Drawing.Point(5, 14);
            this.Inspection_Button.Name = "Inspection_Button";
            this.Inspection_Button.Size = new System.Drawing.Size(74, 32);
            this.Inspection_Button.TabIndex = 8;
            this.Inspection_Button.Text = "检测";
            this.Inspection_Button.UseVisualStyleBackColor = true;
            this.Inspection_Button.Click += new System.EventHandler(this.Inspection_Button_Click);
            // 
            // Analyse_Button
            // 
            this.Analyse_Button.Location = new System.Drawing.Point(254, 14);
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
            this.InspImage_Button.Location = new System.Drawing.Point(173, 14);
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
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbx_inspectItem);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(240, 199);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "检测项选择";
            // 
            // lbx_inspectItem
            // 
            this.lbx_inspectItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_inspectItem.FormattingEnabled = true;
            this.lbx_inspectItem.ItemHeight = 12;
            this.lbx_inspectItem.Location = new System.Drawing.Point(2, 16);
            this.lbx_inspectItem.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_inspectItem.Name = "lbx_inspectItem";
            this.lbx_inspectItem.Size = new System.Drawing.Size(236, 181);
            this.lbx_inspectItem.TabIndex = 6;
            this.lbx_inspectItem.SelectedIndexChanged += new System.EventHandler(this.lbx_image_SelectedIndexChanged);
            // 
            // gbx_resultShow
            // 
            this.gbx_resultShow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_resultShow.Location = new System.Drawing.Point(3, 330);
            this.gbx_resultShow.Name = "gbx_resultShow";
            this.gbx_resultShow.Size = new System.Drawing.Size(685, 352);
            this.gbx_resultShow.TabIndex = 4;
            this.gbx_resultShow.TabStop = false;
            this.gbx_resultShow.Text = "瑕疵数据";
            // 
            // gbx_inspectRegion
            // 
            this.gbx_inspectRegion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_inspectRegion.Location = new System.Drawing.Point(2, 2);
            this.gbx_inspectRegion.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_inspectRegion.Name = "gbx_inspectRegion";
            this.gbx_inspectRegion.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_inspectRegion.Size = new System.Drawing.Size(293, 455);
            this.gbx_inspectRegion.TabIndex = 9;
            this.gbx_inspectRegion.TabStop = false;
            this.gbx_inspectRegion.Text = "区域";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_varaitionConfig);
            this.groupBox2.Controls.Add(this.btn_locaParam);
            this.groupBox2.Controls.Add(this.Inspection_Button);
            this.groupBox2.Controls.Add(this.Location_Button);
            this.groupBox2.Controls.Add(this.Analyse_Button);
            this.groupBox2.Controls.Add(this.InspImage_Button);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(2, 268);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(687, 57);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "操作区";
            // 
            // btn_varaitionConfig
            // 
            this.btn_varaitionConfig.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_varaitionConfig.Location = new System.Drawing.Point(85, 14);
            this.btn_varaitionConfig.Name = "btn_varaitionConfig";
            this.btn_varaitionConfig.Size = new System.Drawing.Size(75, 32);
            this.btn_varaitionConfig.TabIndex = 11;
            this.btn_varaitionConfig.Text = "差异配置";
            this.btn_varaitionConfig.UseVisualStyleBackColor = true;
            this.btn_varaitionConfig.Click += new System.EventHandler(this.btn_varaitionConfig_Click);
            // 
            // btn_locaParam
            // 
            this.btn_locaParam.Location = new System.Drawing.Point(416, 14);
            this.btn_locaParam.Name = "btn_locaParam";
            this.btn_locaParam.Size = new System.Drawing.Size(74, 32);
            this.btn_locaParam.TabIndex = 9;
            this.btn_locaParam.Text = "定位参数";
            this.btn_locaParam.UseVisualStyleBackColor = true;
            this.btn_locaParam.Click += new System.EventHandler(this.btn_locaParam_Click);
            // 
            // gbx_cartRegionShow
            // 
            this.gbx_cartRegionShow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_cartRegionShow.Location = new System.Drawing.Point(150, 2);
            this.gbx_cartRegionShow.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_cartRegionShow.Name = "gbx_cartRegionShow";
            this.gbx_cartRegionShow.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_cartRegionShow.Size = new System.Drawing.Size(144, 687);
            this.gbx_cartRegionShow.TabIndex = 12;
            this.gbx_cartRegionShow.TabStop = false;
            this.gbx_cartRegionShow.Text = "卡通图显示";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rbtn_cartZoomRegion);
            this.panel1.Controls.Add(this.rbtn_cartRegion);
            this.panel1.Location = new System.Drawing.Point(2, 2);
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
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(1000, 699);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(995, 461);
            this.groupBox3.TabIndex = 14;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "瑕疵预览";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 509F));
            this.tableLayoutPanel2.Controls.Add(this.dtgv_defectDataPreview, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(2, 16);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(991, 443);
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
            this.dtgv_defectDataPreview.Location = new System.Drawing.Point(484, 2);
            this.dtgv_defectDataPreview.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_defectDataPreview.Name = "dtgv_defectDataPreview";
            this.dtgv_defectDataPreview.RowHeadersWidth = 51;
            this.dtgv_defectDataPreview.RowTemplate.Height = 27;
            this.dtgv_defectDataPreview.Size = new System.Drawing.Size(505, 439);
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
            this.panel2.Size = new System.Drawing.Size(478, 439);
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
            this.splitContainer2.Size = new System.Drawing.Size(478, 439);
            this.splitContainer2.SplitterDistance = 390;
            this.splitContainer2.TabIndex = 1;
            // 
            // hw_defectForm
            // 
            this.hw_defectForm.BackColor = System.Drawing.Color.Transparent;
            this.hw_defectForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hw_defectForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hw_defectForm.IsbarVisible = false;
            this.hw_defectForm.Location = new System.Drawing.Point(0, 0);
            this.hw_defectForm.Margin = new System.Windows.Forms.Padding(4);
            this.hw_defectForm.Name = "hw_defectForm";
            this.hw_defectForm.Size = new System.Drawing.Size(478, 390);
            this.hw_defectForm.TabIndex = 1;
            // 
            // txt_outPath
            // 
            this.txt_outPath.Font = new System.Drawing.Font("宋体", 12F);
            this.txt_outPath.Location = new System.Drawing.Point(217, 5);
            this.txt_outPath.Name = "txt_outPath";
            this.txt_outPath.Size = new System.Drawing.Size(189, 26);
            this.txt_outPath.TabIndex = 4;
            this.txt_outPath.Text = "D:\\DefectImg";
            // 
            // btn_outImg
            // 
            this.btn_outImg.Location = new System.Drawing.Point(144, 4);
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
            this.label1.Location = new System.Drawing.Point(5, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "截图长宽:";
            // 
            // nud_ImageLength
            // 
            this.nud_ImageLength.Font = new System.Drawing.Font("宋体", 12F);
            this.nud_ImageLength.Location = new System.Drawing.Point(90, 5);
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
            this.nud_ImageLength.Size = new System.Drawing.Size(52, 26);
            this.nud_ImageLength.TabIndex = 1;
            this.nud_ImageLength.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // btn_calDefectInfo
            // 
            this.btn_calDefectInfo.Location = new System.Drawing.Point(408, 5);
            this.btn_calDefectInfo.Margin = new System.Windows.Forms.Padding(2);
            this.btn_calDefectInfo.Name = "btn_calDefectInfo";
            this.btn_calDefectInfo.Size = new System.Drawing.Size(68, 27);
            this.btn_calDefectInfo.TabIndex = 0;
            this.btn_calDefectInfo.Text = "提取信息";
            this.btn_calDefectInfo.UseVisualStyleBackColor = true;
            this.btn_calDefectInfo.Click += new System.EventHandler(this.btn_calDefectInfo_Click);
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
            this.gbx_mutiChannel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_mutiChannel.Location = new System.Drawing.Point(0, 0);
            this.gbx_mutiChannel.Name = "gbx_mutiChannel";
            this.gbx_mutiChannel.Size = new System.Drawing.Size(236, 55);
            this.gbx_mutiChannel.TabIndex = 20;
            this.gbx_mutiChannel.TabStop = false;
            this.gbx_mutiChannel.Text = "HSV图像查看";
            this.gbx_mutiChannel.Visible = false;
            // 
            // btn_showImgV
            // 
            this.btn_showImgV.Location = new System.Drawing.Point(151, 14);
            this.btn_showImgV.Name = "btn_showImgV";
            this.btn_showImgV.Size = new System.Drawing.Size(61, 32);
            this.btn_showImgV.TabIndex = 2;
            this.btn_showImgV.Text = "V(亮度)";
            this.btn_showImgV.UseVisualStyleBackColor = true;
            this.btn_showImgV.Click += new System.EventHandler(this.btn_showImgV_Click);
            // 
            // btn_showImgS
            // 
            this.btn_showImgS.Location = new System.Drawing.Point(78, 14);
            this.btn_showImgS.Name = "btn_showImgS";
            this.btn_showImgS.Size = new System.Drawing.Size(70, 32);
            this.btn_showImgS.TabIndex = 1;
            this.btn_showImgS.Text = "S(饱和度)";
            this.btn_showImgS.UseVisualStyleBackColor = true;
            this.btn_showImgS.Click += new System.EventHandler(this.btn_showImgS_Click);
            // 
            // btn_showImgH
            // 
            this.btn_showImgH.Location = new System.Drawing.Point(8, 14);
            this.btn_showImgH.Name = "btn_showImgH";
            this.btn_showImgH.Size = new System.Drawing.Size(64, 32);
            this.btn_showImgH.TabIndex = 0;
            this.btn_showImgH.Text = "H(颜色)";
            this.btn_showImgH.UseVisualStyleBackColor = true;
            this.btn_showImgH.Click += new System.EventHandler(this.btn_showImgH_Click);
            // 
            // pnl_imageTypes
            // 
            this.pnl_imageTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_imageTypes.Location = new System.Drawing.Point(0, 0);
            this.pnl_imageTypes.Name = "pnl_imageTypes";
            this.pnl_imageTypes.Size = new System.Drawing.Size(445, 55);
            this.pnl_imageTypes.TabIndex = 21;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.panel3, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.DieImg_Panel, 0, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.692307F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 92.30769F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(992, 691);
            this.tableLayoutPanel3.TabIndex = 18;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.StatusInfo_TextBox);
            this.panel3.Controls.Add(this.ckb_regionSetFill);
            this.panel3.Controls.Add(this.btn_clearROI);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 3);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(986, 47);
            this.panel3.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel4.Controls.Add(this.gbx_inspectRegion, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.tbc_defectMeths, 1, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 700);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(992, 459);
            this.tableLayoutPanel4.TabIndex = 11;
            // 
            // tbc_defectMeths
            // 
            this.tbc_defectMeths.Controls.Add(this.tabPage7);
            this.tbc_defectMeths.Controls.Add(this.tabPage8);
            this.tbc_defectMeths.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_defectMeths.Location = new System.Drawing.Point(300, 3);
            this.tbc_defectMeths.Name = "tbc_defectMeths";
            this.tbc_defectMeths.SelectedIndex = 0;
            this.tbc_defectMeths.Size = new System.Drawing.Size(689, 453);
            this.tbc_defectMeths.TabIndex = 10;
            this.tbc_defectMeths.SelectedIndexChanged += new System.EventHandler(this.tbc_defectMeths_SelectedIndexChanged);
            // 
            // tabPage7
            // 
            this.tabPage7.Location = new System.Drawing.Point(4, 22);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage7.Size = new System.Drawing.Size(681, 427);
            this.tabPage7.TabIndex = 0;
            this.tabPage7.Text = "tabPage7";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // tabPage8
            // 
            this.tabPage8.Location = new System.Drawing.Point(4, 22);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage8.Size = new System.Drawing.Size(564, 301);
            this.tabPage8.TabIndex = 1;
            this.tabPage8.Text = "tabPage8";
            this.tabPage8.UseVisualStyleBackColor = true;
            // 
            // gbx_die
            // 
            this.gbx_die.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_die.Location = new System.Drawing.Point(2, 378);
            this.gbx_die.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_die.Name = "gbx_die";
            this.gbx_die.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_die.Size = new System.Drawing.Size(138, 305);
            this.gbx_die.TabIndex = 23;
            this.gbx_die.TabStop = false;
            this.gbx_die.Text = "晶元";
            // 
            // gbx_dieType
            // 
            this.gbx_dieType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_dieType.Location = new System.Drawing.Point(2, 70);
            this.gbx_dieType.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_dieType.Name = "gbx_dieType";
            this.gbx_dieType.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_dieType.Size = new System.Drawing.Size(138, 304);
            this.gbx_dieType.TabIndex = 22;
            this.gbx_dieType.TabStop = false;
            this.gbx_dieType.Text = "类型";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel4, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.groupBox3, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel5, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1997, 1162);
            this.tableLayoutPanel1.TabIndex = 24;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 3;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel5.Controls.Add(this.tableLayoutPanel7, 2, 0);
            this.tableLayoutPanel5.Controls.Add(this.tableLayoutPanel6, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.gbx_cartRegionShow, 1, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(1001, 3);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 1;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(993, 691);
            this.tableLayoutPanel5.TabIndex = 19;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 1;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel6.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.gbx_die, 0, 2);
            this.tableLayoutPanel6.Controls.Add(this.gbx_dieType, 0, 1);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 3;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(142, 685);
            this.tableLayoutPanel6.TabIndex = 24;
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 1;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel7.Controls.Add(this.splitContainer4, 0, 1);
            this.tableLayoutPanel7.Controls.Add(this.gbx_resultShow, 0, 3);
            this.tableLayoutPanel7.Controls.Add(this.groupBox2, 0, 2);
            this.tableLayoutPanel7.Controls.Add(this.splitContainer3, 0, 0);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(299, 3);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 4;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(691, 685);
            this.tableLayoutPanel7.TabIndex = 22;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer3.Location = new System.Drawing.Point(3, 3);
            this.splitContainer3.Name = "splitContainer3";
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.ColorImg_hWind);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer3.Size = new System.Drawing.Size(685, 199);
            this.splitContainer3.SplitterDistance = 441;
            this.splitContainer3.TabIndex = 23;
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer4.Location = new System.Drawing.Point(3, 208);
            this.splitContainer4.Name = "splitContainer4";
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.pnl_imageTypes);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.gbx_mutiChannel);
            this.splitContainer4.Size = new System.Drawing.Size(685, 55);
            this.splitContainer4.SplitterDistance = 445;
            this.splitContainer4.TabIndex = 23;
            // 
            // FormCryDefectShow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1997, 1162);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "FormCryDefectShow";
            this.Text = "DefectDieInfo_Form";
            this.Load += new System.EventHandler(this.FormCryDefectShow_Load);
            this.DieImg_Panel.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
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
            this.tableLayoutPanel3.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tbc_defectMeths.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel7.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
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
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox gbx_resultShow;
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
        private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.CheckBox ckb_regionSetFill;
        private System.Windows.Forms.Button btn_clearROI;
        private System.Windows.Forms.Button btn_locaParam;
        private System.Windows.Forms.GroupBox gbx_mutiChannel;
        private System.Windows.Forms.Button btn_showImgV;
        private System.Windows.Forms.Button btn_showImgS;
        private System.Windows.Forms.Button btn_showImgH;
        private System.Windows.Forms.Panel pnl_imageTypes;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TabControl tbc_defectMeths;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.TabPage tabPage8;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private ViewWindow.HWindow_Final hw_defectForm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nud_ImageLength;
        private System.Windows.Forms.Button btn_outImg;
        private System.Windows.Forms.TextBox txt_outPath;
        private System.Windows.Forms.ListBox lbx_inspectItem;
        private System.Windows.Forms.GroupBox gbx_die;
        private System.Windows.Forms.GroupBox gbx_dieType;
        private System.Windows.Forms.Button btn_varaitionConfig;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
    }
}