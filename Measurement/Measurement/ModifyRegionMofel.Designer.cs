namespace Measurement
{
    partial class ModifyRegionMofel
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
            this.components = new System.ComponentModel.Container();
            this.hWindow_main = new ViewWindow.HWindow_Final();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.numericUpDown_InspectLightTime = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_inspParam = new System.Windows.Forms.Button();
            this.lbx_inspectItem = new System.Windows.Forms.ListBox();
            this.nud_inspectImgIndex = new System.Windows.Forms.NumericUpDown();
            this.txt_newInspectItemName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_delCurInspectItem = new System.Windows.Forms.Button();
            this.txt_newItemName = new System.Windows.Forms.TextBox();
            this.btn_addNewInspectItem = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_modiRegionColor = new System.Windows.Forms.Button();
            this.btn_modifyRegionColor = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button_MethJudge = new System.Windows.Forms.Button();
            this.btn_methParam = new System.Windows.Forms.Button();
            this.btn_delCurMeth = new System.Windows.Forms.Button();
            this.txt_newMethName = new System.Windows.Forms.TextBox();
            this.btn_modifyMethName = new System.Windows.Forms.Button();
            this.lbl_curMeth = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_newInspectMethName = new System.Windows.Forms.TextBox();
            this.cbx_inspectMethType = new System.Windows.Forms.ComboBox();
            this.btn_addNewMeth = new System.Windows.Forms.Button();
            this.lbx_meth = new System.Windows.Forms.ListBox();
            this.txt_newRegionName = new System.Windows.Forms.TextBox();
            this.btn_modifyRegionName = new System.Windows.Forms.Button();
            this.lbl_curRegion = new System.Windows.Forms.Label();
            this.btn_delCurRegion = new System.Windows.Forms.Button();
            this.btn_selectColor = new System.Windows.Forms.Button();
            this.txt_newCartRegionName = new System.Windows.Forms.TextBox();
            this.btn_addNewRegion = new System.Windows.Forms.Button();
            this.lbx_region = new System.Windows.Forms.ListBox();
            this.lbl_curItem = new System.Windows.Forms.Label();
            this.btn_modifyItemName = new System.Windows.Forms.Button();
            this.CreateModel_Button = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.画区域ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.画矩形ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.画圆形ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.RegionSelect_button = new System.Windows.Forms.Button();
            this.groupBox_DrawClass = new System.Windows.Forms.GroupBox();
            this.checkBox_Mask = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox_DrawShape = new System.Windows.Forms.ComboBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_InspectLightTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_inspectImgIndex)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.groupBox_DrawClass.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // hWindow_main
            // 
            this.hWindow_main.AllowDrop = true;
            this.hWindow_main.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_main.IsbarVisible = true;
            this.hWindow_main.Location = new System.Drawing.Point(7, 82);
            this.hWindow_main.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hWindow_main.Name = "hWindow_main";
            this.hWindow_main.Size = new System.Drawing.Size(573, 497);
            this.hWindow_main.TabIndex = 1;
            this.hWindow_main.SignalClick += new ViewWindow.HWindow_Final.SignalClickHandle(this.hWindow_main_MouseClick);
            this.hWindow_main.DragDrop += new System.Windows.Forms.DragEventHandler(this.hWindow_main_DragDrop);
            this.hWindow_main.DragEnter += new System.Windows.Forms.DragEventHandler(this.hWindow_main_DragEnter);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.numericUpDown_InspectLightTime);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.btn_inspParam);
            this.groupBox3.Controls.Add(this.lbx_inspectItem);
            this.groupBox3.Controls.Add(this.nud_inspectImgIndex);
            this.groupBox3.Controls.Add(this.txt_newInspectItemName);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.btn_delCurInspectItem);
            this.groupBox3.Controls.Add(this.txt_newItemName);
            this.groupBox3.Controls.Add(this.btn_addNewInspectItem);
            this.groupBox3.Controls.Add(this.groupBox1);
            this.groupBox3.Controls.Add(this.lbl_curItem);
            this.groupBox3.Controls.Add(this.btn_modifyItemName);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(2, 2);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox3.Size = new System.Drawing.Size(761, 603);
            this.groupBox3.TabIndex = 13;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "ioiuy";
            // 
            // numericUpDown_InspectLightTime
            // 
            this.numericUpDown_InspectLightTime.Location = new System.Drawing.Point(365, 69);
            this.numericUpDown_InspectLightTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_InspectLightTime.Name = "numericUpDown_InspectLightTime";
            this.numericUpDown_InspectLightTime.Size = new System.Drawing.Size(31, 21);
            this.numericUpDown_InspectLightTime.TabIndex = 14;
            this.numericUpDown_InspectLightTime.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown_InspectLightTime.ValueChanged += new System.EventHandler(this.numericUpDown_InspectLightTime_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(314, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 13;
            this.label3.Text = "光控索引";
            // 
            // btn_inspParam
            // 
            this.btn_inspParam.Location = new System.Drawing.Point(391, 93);
            this.btn_inspParam.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_inspParam.Name = "btn_inspParam";
            this.btn_inspParam.Size = new System.Drawing.Size(94, 26);
            this.btn_inspParam.TabIndex = 12;
            this.btn_inspParam.Text = "检测项参数";
            this.btn_inspParam.UseVisualStyleBackColor = true;
            this.btn_inspParam.Click += new System.EventHandler(this.btn_inspParam_Click);
            // 
            // lbx_inspectItem
            // 
            this.lbx_inspectItem.FormattingEnabled = true;
            this.lbx_inspectItem.ItemHeight = 12;
            this.lbx_inspectItem.Location = new System.Drawing.Point(11, 19);
            this.lbx_inspectItem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lbx_inspectItem.Name = "lbx_inspectItem";
            this.lbx_inspectItem.Size = new System.Drawing.Size(140, 100);
            this.lbx_inspectItem.TabIndex = 0;
            this.lbx_inspectItem.SelectedIndexChanged += new System.EventHandler(this.lbx_inspectItem_SelectedIndexChanged);
            // 
            // nud_inspectImgIndex
            // 
            this.nud_inspectImgIndex.Location = new System.Drawing.Point(249, 69);
            this.nud_inspectImgIndex.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nud_inspectImgIndex.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_inspectImgIndex.Name = "nud_inspectImgIndex";
            this.nud_inspectImgIndex.Size = new System.Drawing.Size(46, 21);
            this.nud_inspectImgIndex.TabIndex = 11;
            this.nud_inspectImgIndex.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_inspectImgIndex.ValueChanged += new System.EventHandler(this.nud_inspectImgIndex_ValueChanged);
            // 
            // txt_newInspectItemName
            // 
            this.txt_newInspectItemName.Location = new System.Drawing.Point(492, 20);
            this.txt_newInspectItemName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txt_newInspectItemName.Name = "txt_newInspectItemName";
            this.txt_newInspectItemName.Size = new System.Drawing.Size(95, 21);
            this.txt_newInspectItemName.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12F);
            this.label1.Location = new System.Drawing.Point(152, 69);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "检测图像索引";
            // 
            // btn_delCurInspectItem
            // 
            this.btn_delCurInspectItem.Location = new System.Drawing.Point(154, 93);
            this.btn_delCurInspectItem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_delCurInspectItem.Name = "btn_delCurInspectItem";
            this.btn_delCurInspectItem.Size = new System.Drawing.Size(94, 26);
            this.btn_delCurInspectItem.TabIndex = 6;
            this.btn_delCurInspectItem.Text = "删除当前检测项";
            this.btn_delCurInspectItem.UseVisualStyleBackColor = true;
            this.btn_delCurInspectItem.Click += new System.EventHandler(this.btn_delCurInspectItem_Click);
            // 
            // txt_newItemName
            // 
            this.txt_newItemName.Location = new System.Drawing.Point(249, 40);
            this.txt_newItemName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txt_newItemName.Name = "txt_newItemName";
            this.txt_newItemName.Size = new System.Drawing.Size(95, 21);
            this.txt_newItemName.TabIndex = 9;
            // 
            // btn_addNewInspectItem
            // 
            this.btn_addNewInspectItem.Location = new System.Drawing.Point(391, 19);
            this.btn_addNewInspectItem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_addNewInspectItem.Name = "btn_addNewInspectItem";
            this.btn_addNewInspectItem.Size = new System.Drawing.Size(94, 26);
            this.btn_addNewInspectItem.TabIndex = 4;
            this.btn_addNewInspectItem.Text = "添加新检测项";
            this.btn_addNewInspectItem.UseVisualStyleBackColor = true;
            this.btn_addNewInspectItem.Click += new System.EventHandler(this.btn_addNewInspectItem_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_modiRegionColor);
            this.groupBox1.Controls.Add(this.btn_modifyRegionColor);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.txt_newRegionName);
            this.groupBox1.Controls.Add(this.btn_modifyRegionName);
            this.groupBox1.Controls.Add(this.lbl_curRegion);
            this.groupBox1.Controls.Add(this.btn_delCurRegion);
            this.groupBox1.Controls.Add(this.btn_selectColor);
            this.groupBox1.Controls.Add(this.txt_newCartRegionName);
            this.groupBox1.Controls.Add(this.btn_addNewRegion);
            this.groupBox1.Controls.Add(this.lbx_region);
            this.groupBox1.Location = new System.Drawing.Point(11, 123);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(611, 385);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "区域";
            // 
            // btn_modiRegionColor
            // 
            this.btn_modiRegionColor.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btn_modiRegionColor.Location = new System.Drawing.Point(245, 86);
            this.btn_modiRegionColor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_modiRegionColor.Name = "btn_modiRegionColor";
            this.btn_modiRegionColor.Size = new System.Drawing.Size(94, 26);
            this.btn_modiRegionColor.TabIndex = 24;
            this.btn_modiRegionColor.Text = "颜色选择";
            this.btn_modiRegionColor.UseVisualStyleBackColor = false;
            this.btn_modiRegionColor.Click += new System.EventHandler(this.btn_modiRegionColor_Click);
            // 
            // btn_modifyRegionColor
            // 
            this.btn_modifyRegionColor.Location = new System.Drawing.Point(148, 86);
            this.btn_modifyRegionColor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_modifyRegionColor.Name = "btn_modifyRegionColor";
            this.btn_modifyRegionColor.Size = new System.Drawing.Size(94, 26);
            this.btn_modifyRegionColor.TabIndex = 23;
            this.btn_modifyRegionColor.Text = "修改颜色";
            this.btn_modifyRegionColor.UseVisualStyleBackColor = true;
            this.btn_modifyRegionColor.Click += new System.EventHandler(this.btn_modifyRegionColor_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button_MethJudge);
            this.groupBox2.Controls.Add(this.btn_methParam);
            this.groupBox2.Controls.Add(this.btn_delCurMeth);
            this.groupBox2.Controls.Add(this.txt_newMethName);
            this.groupBox2.Controls.Add(this.btn_modifyMethName);
            this.groupBox2.Controls.Add(this.lbl_curMeth);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txt_newInspectMethName);
            this.groupBox2.Controls.Add(this.cbx_inspectMethType);
            this.groupBox2.Controls.Add(this.btn_addNewMeth);
            this.groupBox2.Controls.Add(this.lbx_meth);
            this.groupBox2.Location = new System.Drawing.Point(4, 207);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Size = new System.Drawing.Size(629, 206);
            this.groupBox2.TabIndex = 22;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "检测方法";
            // 
            // button_MethJudge
            // 
            this.button_MethJudge.Location = new System.Drawing.Point(478, 107);
            this.button_MethJudge.Name = "button_MethJudge";
            this.button_MethJudge.Size = new System.Drawing.Size(75, 32);
            this.button_MethJudge.TabIndex = 27;
            this.button_MethJudge.Text = "方法分析";
            this.button_MethJudge.UseVisualStyleBackColor = true;
            this.button_MethJudge.Click += new System.EventHandler(this.button_MethJudge_Click);
            // 
            // btn_methParam
            // 
            this.btn_methParam.Location = new System.Drawing.Point(380, 107);
            this.btn_methParam.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_methParam.Name = "btn_methParam";
            this.btn_methParam.Size = new System.Drawing.Size(92, 32);
            this.btn_methParam.TabIndex = 26;
            this.btn_methParam.Text = "方法参数";
            this.btn_methParam.UseVisualStyleBackColor = true;
            this.btn_methParam.Click += new System.EventHandler(this.btn_methParam_Click);
            // 
            // btn_delCurMeth
            // 
            this.btn_delCurMeth.Location = new System.Drawing.Point(143, 114);
            this.btn_delCurMeth.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_delCurMeth.Name = "btn_delCurMeth";
            this.btn_delCurMeth.Size = new System.Drawing.Size(94, 26);
            this.btn_delCurMeth.TabIndex = 25;
            this.btn_delCurMeth.Text = "删除当前方法";
            this.btn_delCurMeth.UseVisualStyleBackColor = true;
            this.btn_delCurMeth.Click += new System.EventHandler(this.btn_delCurMeth_Click);
            // 
            // txt_newMethName
            // 
            this.txt_newMethName.Location = new System.Drawing.Point(242, 54);
            this.txt_newMethName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txt_newMethName.Name = "txt_newMethName";
            this.txt_newMethName.Size = new System.Drawing.Size(95, 21);
            this.txt_newMethName.TabIndex = 24;
            // 
            // btn_modifyMethName
            // 
            this.btn_modifyMethName.Location = new System.Drawing.Point(143, 50);
            this.btn_modifyMethName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_modifyMethName.Name = "btn_modifyMethName";
            this.btn_modifyMethName.Size = new System.Drawing.Size(94, 26);
            this.btn_modifyMethName.TabIndex = 23;
            this.btn_modifyMethName.Text = "修改名称";
            this.btn_modifyMethName.UseVisualStyleBackColor = true;
            this.btn_modifyMethName.Click += new System.EventHandler(this.btn_modifyMethName_Click);
            // 
            // lbl_curMeth
            // 
            this.lbl_curMeth.AutoSize = true;
            this.lbl_curMeth.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_curMeth.Location = new System.Drawing.Point(140, 19);
            this.lbl_curMeth.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_curMeth.Name = "lbl_curMeth";
            this.lbl_curMeth.Size = new System.Drawing.Size(72, 16);
            this.lbl_curMeth.TabIndex = 22;
            this.lbl_curMeth.Text = "当前方法";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(425, 50);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 16;
            this.label4.Text = "方法名";
            // 
            // txt_newInspectMethName
            // 
            this.txt_newInspectMethName.Location = new System.Drawing.Point(478, 45);
            this.txt_newInspectMethName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txt_newInspectMethName.Name = "txt_newInspectMethName";
            this.txt_newInspectMethName.Size = new System.Drawing.Size(92, 21);
            this.txt_newInspectMethName.TabIndex = 15;
            // 
            // cbx_inspectMethType
            // 
            this.cbx_inspectMethType.FormattingEnabled = true;
            this.cbx_inspectMethType.Location = new System.Drawing.Point(478, 22);
            this.cbx_inspectMethType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbx_inspectMethType.Name = "cbx_inspectMethType";
            this.cbx_inspectMethType.Size = new System.Drawing.Size(92, 20);
            this.cbx_inspectMethType.TabIndex = 14;
            // 
            // btn_addNewMeth
            // 
            this.btn_addNewMeth.Location = new System.Drawing.Point(380, 19);
            this.btn_addNewMeth.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_addNewMeth.Name = "btn_addNewMeth";
            this.btn_addNewMeth.Size = new System.Drawing.Size(94, 26);
            this.btn_addNewMeth.TabIndex = 13;
            this.btn_addNewMeth.Text = "添加新方法";
            this.btn_addNewMeth.UseVisualStyleBackColor = true;
            this.btn_addNewMeth.Click += new System.EventHandler(this.btn_addNewMeth_Click);
            // 
            // lbx_meth
            // 
            this.lbx_meth.FormattingEnabled = true;
            this.lbx_meth.ItemHeight = 12;
            this.lbx_meth.Location = new System.Drawing.Point(4, 19);
            this.lbx_meth.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lbx_meth.Name = "lbx_meth";
            this.lbx_meth.Size = new System.Drawing.Size(135, 124);
            this.lbx_meth.TabIndex = 2;
            this.lbx_meth.SelectedIndexChanged += new System.EventHandler(this.lbx_meth_SelectedIndexChanged);
            // 
            // txt_newRegionName
            // 
            this.txt_newRegionName.Location = new System.Drawing.Point(245, 60);
            this.txt_newRegionName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txt_newRegionName.Name = "txt_newRegionName";
            this.txt_newRegionName.Size = new System.Drawing.Size(95, 21);
            this.txt_newRegionName.TabIndex = 21;
            // 
            // btn_modifyRegionName
            // 
            this.btn_modifyRegionName.Location = new System.Drawing.Point(148, 55);
            this.btn_modifyRegionName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_modifyRegionName.Name = "btn_modifyRegionName";
            this.btn_modifyRegionName.Size = new System.Drawing.Size(94, 26);
            this.btn_modifyRegionName.TabIndex = 20;
            this.btn_modifyRegionName.Text = "修改名称";
            this.btn_modifyRegionName.UseVisualStyleBackColor = true;
            this.btn_modifyRegionName.Click += new System.EventHandler(this.btn_modifyRegionName_Click);
            // 
            // lbl_curRegion
            // 
            this.lbl_curRegion.AutoSize = true;
            this.lbl_curRegion.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_curRegion.Location = new System.Drawing.Point(143, 25);
            this.lbl_curRegion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_curRegion.Name = "lbl_curRegion";
            this.lbl_curRegion.Size = new System.Drawing.Size(72, 16);
            this.lbl_curRegion.TabIndex = 19;
            this.lbl_curRegion.Text = "当前区域";
            // 
            // btn_delCurRegion
            // 
            this.btn_delCurRegion.Location = new System.Drawing.Point(148, 177);
            this.btn_delCurRegion.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_delCurRegion.Name = "btn_delCurRegion";
            this.btn_delCurRegion.Size = new System.Drawing.Size(94, 26);
            this.btn_delCurRegion.TabIndex = 17;
            this.btn_delCurRegion.Text = "删除当前区域";
            this.btn_delCurRegion.UseVisualStyleBackColor = true;
            this.btn_delCurRegion.Click += new System.EventHandler(this.btn_delCurRegion_Click);
            // 
            // btn_selectColor
            // 
            this.btn_selectColor.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btn_selectColor.Location = new System.Drawing.Point(489, 46);
            this.btn_selectColor.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_selectColor.Name = "btn_selectColor";
            this.btn_selectColor.Size = new System.Drawing.Size(91, 32);
            this.btn_selectColor.TabIndex = 14;
            this.btn_selectColor.Text = "颜色选择";
            this.btn_selectColor.UseVisualStyleBackColor = false;
            this.btn_selectColor.Click += new System.EventHandler(this.btn_selectColor_Click);
            // 
            // txt_newCartRegionName
            // 
            this.txt_newCartRegionName.Location = new System.Drawing.Point(489, 21);
            this.txt_newCartRegionName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txt_newCartRegionName.Name = "txt_newCartRegionName";
            this.txt_newCartRegionName.Size = new System.Drawing.Size(92, 21);
            this.txt_newCartRegionName.TabIndex = 13;
            // 
            // btn_addNewRegion
            // 
            this.btn_addNewRegion.Location = new System.Drawing.Point(385, 19);
            this.btn_addNewRegion.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_addNewRegion.Name = "btn_addNewRegion";
            this.btn_addNewRegion.Size = new System.Drawing.Size(94, 26);
            this.btn_addNewRegion.TabIndex = 12;
            this.btn_addNewRegion.Text = "添加新区域";
            this.btn_addNewRegion.UseVisualStyleBackColor = true;
            this.btn_addNewRegion.Click += new System.EventHandler(this.btn_addNewRegion_Click);
            // 
            // lbx_region
            // 
            this.lbx_region.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.lbx_region.Font = new System.Drawing.Font("宋体", 9F);
            this.lbx_region.FormattingEnabled = true;
            this.lbx_region.ItemHeight = 15;
            this.lbx_region.Location = new System.Drawing.Point(4, 19);
            this.lbx_region.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lbx_region.Name = "lbx_region";
            this.lbx_region.Size = new System.Drawing.Size(135, 184);
            this.lbx_region.TabIndex = 1;
            this.lbx_region.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lbx_region_DrawItem);
            this.lbx_region.MeasureItem += new System.Windows.Forms.MeasureItemEventHandler(this.lbx_region_MeasureItem);
            this.lbx_region.SelectedIndexChanged += new System.EventHandler(this.lbx_region_SelectedIndexChanged);
            this.lbx_region.DoubleClick += new System.EventHandler(this.Lbx_region_DoubleClick);
            // 
            // lbl_curItem
            // 
            this.lbl_curItem.AutoSize = true;
            this.lbl_curItem.BackColor = System.Drawing.Color.Green;
            this.lbl_curItem.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_curItem.Location = new System.Drawing.Point(152, 17);
            this.lbl_curItem.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_curItem.Name = "lbl_curItem";
            this.lbl_curItem.Size = new System.Drawing.Size(88, 16);
            this.lbl_curItem.TabIndex = 7;
            this.lbl_curItem.Text = "当前检测项";
            // 
            // btn_modifyItemName
            // 
            this.btn_modifyItemName.Location = new System.Drawing.Point(152, 35);
            this.btn_modifyItemName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_modifyItemName.Name = "btn_modifyItemName";
            this.btn_modifyItemName.Size = new System.Drawing.Size(94, 26);
            this.btn_modifyItemName.TabIndex = 8;
            this.btn_modifyItemName.Text = "修改名称";
            this.btn_modifyItemName.UseVisualStyleBackColor = true;
            this.btn_modifyItemName.Click += new System.EventHandler(this.btn_modifyItemName_Click);
            // 
            // CreateModel_Button
            // 
            this.CreateModel_Button.Location = new System.Drawing.Point(180, 22);
            this.CreateModel_Button.Name = "CreateModel_Button";
            this.CreateModel_Button.Size = new System.Drawing.Size(75, 34);
            this.CreateModel_Button.TabIndex = 16;
            this.CreateModel_Button.Text = "创建模板";
            this.CreateModel_Button.UseVisualStyleBackColor = true;
            this.CreateModel_Button.Click += new System.EventHandler(this.CreateModel_Button_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.画区域ToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(113, 26);
            // 
            // 画区域ToolStripMenuItem
            // 
            this.画区域ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.画矩形ToolStripMenuItem,
            this.画圆形ToolStripMenuItem});
            this.画区域ToolStripMenuItem.Name = "画区域ToolStripMenuItem";
            this.画区域ToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.画区域ToolStripMenuItem.Text = "画区域";
            // 
            // 画矩形ToolStripMenuItem
            // 
            this.画矩形ToolStripMenuItem.Name = "画矩形ToolStripMenuItem";
            this.画矩形ToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.画矩形ToolStripMenuItem.Text = "画矩形";
            this.画矩形ToolStripMenuItem.Click += new System.EventHandler(this.画矩形ToolStripMenuItem_Click);
            // 
            // 画圆形ToolStripMenuItem
            // 
            this.画圆形ToolStripMenuItem.Name = "画圆形ToolStripMenuItem";
            this.画圆形ToolStripMenuItem.Size = new System.Drawing.Size(112, 22);
            this.画圆形ToolStripMenuItem.Text = "画圆形";
            // 
            // RegionSelect_button
            // 
            this.RegionSelect_button.Location = new System.Drawing.Point(99, 22);
            this.RegionSelect_button.Name = "RegionSelect_button";
            this.RegionSelect_button.Size = new System.Drawing.Size(75, 34);
            this.RegionSelect_button.TabIndex = 20;
            this.RegionSelect_button.Text = "选择区域";
            this.RegionSelect_button.UseVisualStyleBackColor = true;
            this.RegionSelect_button.Click += new System.EventHandler(this.RegionSelect_button_Click);
            // 
            // groupBox_DrawClass
            // 
            this.groupBox_DrawClass.Controls.Add(this.checkBox_Mask);
            this.groupBox_DrawClass.Controls.Add(this.label2);
            this.groupBox_DrawClass.Controls.Add(this.comboBox_DrawShape);
            this.groupBox_DrawClass.Location = new System.Drawing.Point(0, 7);
            this.groupBox_DrawClass.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox_DrawClass.Name = "groupBox_DrawClass";
            this.groupBox_DrawClass.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox_DrawClass.Size = new System.Drawing.Size(94, 62);
            this.groupBox_DrawClass.TabIndex = 21;
            this.groupBox_DrawClass.TabStop = false;
            // 
            // checkBox_Mask
            // 
            this.checkBox_Mask.AutoSize = true;
            this.checkBox_Mask.Location = new System.Drawing.Point(32, 38);
            this.checkBox_Mask.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.checkBox_Mask.Name = "checkBox_Mask";
            this.checkBox_Mask.Size = new System.Drawing.Size(60, 16);
            this.checkBox_Mask.TabIndex = 2;
            this.checkBox_Mask.Text = "画掩模";
            this.checkBox_Mask.UseVisualStyleBackColor = true;
            this.checkBox_Mask.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "形状";
            // 
            // comboBox_DrawShape
            // 
            this.comboBox_DrawShape.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_DrawShape.FormattingEnabled = true;
            this.comboBox_DrawShape.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.comboBox_DrawShape.Items.AddRange(new object[] {
            "斜矩形",
            "圆",
            "正矩形"});
            this.comboBox_DrawShape.Location = new System.Drawing.Point(32, 17);
            this.comboBox_DrawShape.Name = "comboBox_DrawShape";
            this.comboBox_DrawShape.Size = new System.Drawing.Size(54, 20);
            this.comboBox_DrawShape.TabIndex = 0;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.hWindow_main);
            this.groupBox4.Controls.Add(this.groupBox_DrawClass);
            this.groupBox4.Controls.Add(this.CreateModel_Button);
            this.groupBox4.Controls.Add(this.RegionSelect_button);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Location = new System.Drawing.Point(767, 2);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox4.Size = new System.Drawing.Size(674, 603);
            this.groupBox4.TabIndex = 23;
            this.groupBox4.TabStop = false;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 53.04716F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46.95284F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox3, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox4, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1443, 607);
            this.tableLayoutPanel1.TabIndex = 24;
            // 
            // ModifyRegionMofel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1443, 607);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "ModifyRegionMofel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "CreatModel";
            this.Load += new System.EventHandler(this.CreatModel_Load);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_InspectLightTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_inspectImgIndex)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.groupBox_DrawClass.ResumeLayout(false);
            this.groupBox_DrawClass.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ListBox lbx_inspectItem;
        private System.Windows.Forms.NumericUpDown nud_inspectImgIndex;
        private System.Windows.Forms.TextBox txt_newInspectItemName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_delCurInspectItem;
        private System.Windows.Forms.TextBox txt_newItemName;
        private System.Windows.Forms.Button btn_addNewInspectItem;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_modiRegionColor;
        private System.Windows.Forms.Button btn_modifyRegionColor;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_delCurMeth;
        private System.Windows.Forms.TextBox txt_newMethName;
        private System.Windows.Forms.Button btn_modifyMethName;
        private System.Windows.Forms.Label lbl_curMeth;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_newInspectMethName;
        private System.Windows.Forms.ComboBox cbx_inspectMethType;
        private System.Windows.Forms.Button btn_addNewMeth;
        private System.Windows.Forms.TextBox txt_newRegionName;
        private System.Windows.Forms.Button btn_modifyRegionName;
        private System.Windows.Forms.Label lbl_curRegion;
        private System.Windows.Forms.Button btn_delCurRegion;
        private System.Windows.Forms.Button btn_selectColor;
        private System.Windows.Forms.TextBox txt_newCartRegionName;
        private System.Windows.Forms.Button btn_addNewRegion;
        private System.Windows.Forms.ListBox lbx_region;
        private System.Windows.Forms.Label lbl_curItem;
        private System.Windows.Forms.Button btn_modifyItemName;
        private System.Windows.Forms.Button CreateModel_Button;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 画区域ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 画矩形ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 画圆形ToolStripMenuItem;
        private System.Windows.Forms.Button btn_inspParam;
        private System.Windows.Forms.Button RegionSelect_button;
        private System.Windows.Forms.GroupBox groupBox_DrawClass;
        private System.Windows.Forms.ListBox lbx_meth;
        private System.Windows.Forms.Button btn_methParam;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox_DrawShape;
        private System.Windows.Forms.Button button_MethJudge;
        private System.Windows.Forms.NumericUpDown numericUpDown_InspectLightTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox checkBox_Mask;
    }
}