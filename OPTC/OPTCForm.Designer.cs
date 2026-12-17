namespace OPTC
{
    partial class OPTCForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tbc_operaUI = new System.Windows.Forms.TabControl();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.groupBox_Connect = new System.Windows.Forms.GroupBox();
            this.txt_lightControlModelConnectStr = new System.Windows.Forms.TextBox();
            this.btn_addLightModel = new System.Windows.Forms.Button();
            this.btn_deleteLightModel = new System.Windows.Forms.Button();
            this.cbx_connectMeth = new System.Windows.Forms.ComboBox();
            this.lbx_lightControlModel = new System.Windows.Forms.ListBox();
            this.btn_delLightGroup = new System.Windows.Forms.Button();
            this.btn_newLightGroup = new System.Windows.Forms.Button();
            this.cbx_lightGroupType = new System.Windows.Forms.ComboBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_set = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.nud_chNum = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nud_modelNum = new System.Windows.Forms.NumericUpDown();
            this.gbx_lightMode = new System.Windows.Forms.GroupBox();
            this.rbtn_trigger = new System.Windows.Forms.RadioButton();
            this.rbtn_continue = new System.Windows.Forms.RadioButton();
            this.button_Connect = new System.Windows.Forms.Button();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lightC4 = new OPTC.LightC();
            this.lightC3 = new OPTC.LightC();
            this.lightC2 = new OPTC.LightC();
            this.lightC1 = new OPTC.LightC();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lightC8 = new OPTC.LightC();
            this.lightC7 = new OPTC.LightC();
            this.lightC6 = new OPTC.LightC();
            this.lightC5 = new OPTC.LightC();
            this.tbc_paramType = new System.Windows.Forms.TabControl();
            this.tbp_font = new System.Windows.Forms.TabPage();
            this.tbp_back = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_writeIn = new System.Windows.Forms.Button();
            this.btn_load = new System.Windows.Forms.Button();
            this.btn_saveLightDescri = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tbc_operaUI.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.groupBox_Connect.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_chNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_modelNum)).BeginInit();
            this.gbx_lightMode.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPage7.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tbc_paramType.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.splitContainer1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 94.08099F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.919003F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(339, 715);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(3, 3);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tbc_operaUI);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tbc_paramType);
            this.splitContainer1.Size = new System.Drawing.Size(333, 666);
            this.splitContainer1.SplitterDistance = 222;
            this.splitContainer1.TabIndex = 1;
            // 
            // tbc_operaUI
            // 
            this.tbc_operaUI.Controls.Add(this.tabPage5);
            this.tbc_operaUI.Controls.Add(this.tabPage6);
            this.tbc_operaUI.Controls.Add(this.tabPage7);
            this.tbc_operaUI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_operaUI.Location = new System.Drawing.Point(0, 0);
            this.tbc_operaUI.Name = "tbc_operaUI";
            this.tbc_operaUI.SelectedIndex = 0;
            this.tbc_operaUI.Size = new System.Drawing.Size(333, 222);
            this.tbc_operaUI.TabIndex = 0;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.groupBox_Connect);
            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(325, 196);
            this.tabPage5.TabIndex = 0;
            this.tabPage5.Text = "基础配置";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // groupBox_Connect
            // 
            this.groupBox_Connect.Controls.Add(this.btn_saveLightDescri);
            this.groupBox_Connect.Controls.Add(this.txt_lightControlModelConnectStr);
            this.groupBox_Connect.Controls.Add(this.btn_addLightModel);
            this.groupBox_Connect.Controls.Add(this.btn_deleteLightModel);
            this.groupBox_Connect.Controls.Add(this.cbx_connectMeth);
            this.groupBox_Connect.Controls.Add(this.lbx_lightControlModel);
            this.groupBox_Connect.Controls.Add(this.btn_delLightGroup);
            this.groupBox_Connect.Controls.Add(this.btn_newLightGroup);
            this.groupBox_Connect.Controls.Add(this.cbx_lightGroupType);
            this.groupBox_Connect.Controls.Add(this.groupBox3);
            this.groupBox_Connect.Controls.Add(this.gbx_lightMode);
            this.groupBox_Connect.Controls.Add(this.button_Connect);
            this.groupBox_Connect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox_Connect.Location = new System.Drawing.Point(3, 3);
            this.groupBox_Connect.Name = "groupBox_Connect";
            this.groupBox_Connect.Size = new System.Drawing.Size(319, 190);
            this.groupBox_Connect.TabIndex = 2;
            this.groupBox_Connect.TabStop = false;
            this.groupBox_Connect.Text = "通讯模式";
            // 
            // txt_lightControlModelConnectStr
            // 
            this.txt_lightControlModelConnectStr.Location = new System.Drawing.Point(110, 91);
            this.txt_lightControlModelConnectStr.Name = "txt_lightControlModelConnectStr";
            this.txt_lightControlModelConnectStr.Size = new System.Drawing.Size(98, 21);
            this.txt_lightControlModelConnectStr.TabIndex = 30;
            // 
            // btn_addLightModel
            // 
            this.btn_addLightModel.Location = new System.Drawing.Point(7, 89);
            this.btn_addLightModel.Name = "btn_addLightModel";
            this.btn_addLightModel.Size = new System.Drawing.Size(47, 23);
            this.btn_addLightModel.TabIndex = 29;
            this.btn_addLightModel.Text = "添加";
            this.btn_addLightModel.UseVisualStyleBackColor = true;
            this.btn_addLightModel.Click += new System.EventHandler(this.btn_addLightModel_Click);
            // 
            // btn_deleteLightModel
            // 
            this.btn_deleteLightModel.Location = new System.Drawing.Point(58, 89);
            this.btn_deleteLightModel.Name = "btn_deleteLightModel";
            this.btn_deleteLightModel.Size = new System.Drawing.Size(46, 23);
            this.btn_deleteLightModel.TabIndex = 28;
            this.btn_deleteLightModel.Text = "删除";
            this.btn_deleteLightModel.UseVisualStyleBackColor = true;
            this.btn_deleteLightModel.Click += new System.EventHandler(this.btn_deleteLightModel_Click);
            // 
            // cbx_connectMeth
            // 
            this.cbx_connectMeth.FormattingEnabled = true;
            this.cbx_connectMeth.Location = new System.Drawing.Point(7, 17);
            this.cbx_connectMeth.Name = "cbx_connectMeth";
            this.cbx_connectMeth.Size = new System.Drawing.Size(97, 20);
            this.cbx_connectMeth.TabIndex = 27;
            // 
            // lbx_lightControlModel
            // 
            this.lbx_lightControlModel.FormattingEnabled = true;
            this.lbx_lightControlModel.ItemHeight = 12;
            this.lbx_lightControlModel.Location = new System.Drawing.Point(7, 44);
            this.lbx_lightControlModel.Name = "lbx_lightControlModel";
            this.lbx_lightControlModel.Size = new System.Drawing.Size(195, 40);
            this.lbx_lightControlModel.TabIndex = 26;
            this.lbx_lightControlModel.SelectedIndexChanged += new System.EventHandler(this.lbx_lightControlModel_SelectedIndexChanged);
            // 
            // btn_delLightGroup
            // 
            this.btn_delLightGroup.Location = new System.Drawing.Point(124, 118);
            this.btn_delLightGroup.Name = "btn_delLightGroup";
            this.btn_delLightGroup.Size = new System.Drawing.Size(84, 23);
            this.btn_delLightGroup.TabIndex = 23;
            this.btn_delLightGroup.Text = "删除光控组";
            this.btn_delLightGroup.UseVisualStyleBackColor = true;
            this.btn_delLightGroup.Click += new System.EventHandler(this.btn_delLightGroup_Click);
            // 
            // btn_newLightGroup
            // 
            this.btn_newLightGroup.Location = new System.Drawing.Point(7, 118);
            this.btn_newLightGroup.Name = "btn_newLightGroup";
            this.btn_newLightGroup.Size = new System.Drawing.Size(97, 23);
            this.btn_newLightGroup.TabIndex = 22;
            this.btn_newLightGroup.Text = "新光控组";
            this.btn_newLightGroup.UseVisualStyleBackColor = true;
            this.btn_newLightGroup.Click += new System.EventHandler(this.btn_newLightGroup_Click);
            // 
            // cbx_lightGroupType
            // 
            this.cbx_lightGroupType.FormattingEnabled = true;
            this.cbx_lightGroupType.Location = new System.Drawing.Point(7, 147);
            this.cbx_lightGroupType.Name = "cbx_lightGroupType";
            this.cbx_lightGroupType.Size = new System.Drawing.Size(201, 20);
            this.cbx_lightGroupType.TabIndex = 21;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btn_set);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.nud_chNum);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.nud_modelNum);
            this.groupBox3.Location = new System.Drawing.Point(204, 6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(109, 82);
            this.groupBox3.TabIndex = 16;
            this.groupBox3.TabStop = false;
            // 
            // btn_set
            // 
            this.btn_set.Location = new System.Drawing.Point(6, 56);
            this.btn_set.Name = "btn_set";
            this.btn_set.Size = new System.Drawing.Size(98, 23);
            this.btn_set.TabIndex = 15;
            this.btn_set.Text = "设置";
            this.btn_set.UseVisualStyleBackColor = true;
            this.btn_set.Click += new System.EventHandler(this.btn_set_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 12);
            this.label1.TabIndex = 10;
            this.label1.Text = "模组数:";
            // 
            // nud_chNum
            // 
            this.nud_chNum.Location = new System.Drawing.Point(57, 35);
            this.nud_chNum.Name = "nud_chNum";
            this.nud_chNum.Size = new System.Drawing.Size(47, 21);
            this.nud_chNum.TabIndex = 14;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 39);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 12);
            this.label2.TabIndex = 12;
            this.label2.Text = "通道数:";
            // 
            // nud_modelNum
            // 
            this.nud_modelNum.Location = new System.Drawing.Point(57, 11);
            this.nud_modelNum.Name = "nud_modelNum";
            this.nud_modelNum.Size = new System.Drawing.Size(47, 21);
            this.nud_modelNum.TabIndex = 13;
            // 
            // gbx_lightMode
            // 
            this.gbx_lightMode.Controls.Add(this.rbtn_trigger);
            this.gbx_lightMode.Controls.Add(this.rbtn_continue);
            this.gbx_lightMode.Location = new System.Drawing.Point(217, 94);
            this.gbx_lightMode.Name = "gbx_lightMode";
            this.gbx_lightMode.Size = new System.Drawing.Size(96, 47);
            this.gbx_lightMode.TabIndex = 9;
            this.gbx_lightMode.TabStop = false;
            this.gbx_lightMode.Text = "光控模式";
            // 
            // rbtn_trigger
            // 
            this.rbtn_trigger.AutoSize = true;
            this.rbtn_trigger.Location = new System.Drawing.Point(48, 17);
            this.rbtn_trigger.Name = "rbtn_trigger";
            this.rbtn_trigger.Size = new System.Drawing.Size(47, 16);
            this.rbtn_trigger.TabIndex = 1;
            this.rbtn_trigger.TabStop = true;
            this.rbtn_trigger.Text = "触发";
            this.rbtn_trigger.UseVisualStyleBackColor = true;
            this.rbtn_trigger.CheckedChanged += new System.EventHandler(this.rbtn_lightMode_CheckedChanged);
            // 
            // rbtn_continue
            // 
            this.rbtn_continue.AutoSize = true;
            this.rbtn_continue.Location = new System.Drawing.Point(3, 17);
            this.rbtn_continue.Name = "rbtn_continue";
            this.rbtn_continue.Size = new System.Drawing.Size(47, 16);
            this.rbtn_continue.TabIndex = 0;
            this.rbtn_continue.TabStop = true;
            this.rbtn_continue.Text = "常亮";
            this.rbtn_continue.UseVisualStyleBackColor = true;
            this.rbtn_continue.CheckedChanged += new System.EventHandler(this.rbtn_lightMode_CheckedChanged);
            // 
            // button_Connect
            // 
            this.button_Connect.Location = new System.Drawing.Point(110, 16);
            this.button_Connect.Name = "button_Connect";
            this.button_Connect.Size = new System.Drawing.Size(92, 23);
            this.button_Connect.TabIndex = 3;
            this.button_Connect.Text = "连接光控";
            this.button_Connect.UseVisualStyleBackColor = true;
            this.button_Connect.Click += new System.EventHandler(this.button_Connect_Click);
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.groupBox1);
            this.tabPage6.Location = new System.Drawing.Point(4, 22);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage6.Size = new System.Drawing.Size(325, 196);
            this.tabPage6.TabIndex = 1;
            this.tabPage6.Text = "CH1-CH4";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lightC4);
            this.groupBox1.Controls.Add(this.lightC3);
            this.groupBox1.Controls.Add(this.lightC2);
            this.groupBox1.Controls.Add(this.lightC1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(319, 190);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CH1-CH4";
            // 
            // lightC4
            // 
            this.lightC4.Channel = 4;
            this.lightC4.Dock = System.Windows.Forms.DockStyle.Left;
            this.lightC4.LightValue = 0;
            this.lightC4.Location = new System.Drawing.Point(218, 17);
            this.lightC4.Margin = new System.Windows.Forms.Padding(4);
            this.lightC4.Name = "lightC4";
            this.lightC4.OnOff = false;
            this.lightC4.Size = new System.Drawing.Size(72, 170);
            this.lightC4.TabIndex = 3;
            // 
            // lightC3
            // 
            this.lightC3.Channel = 3;
            this.lightC3.Dock = System.Windows.Forms.DockStyle.Left;
            this.lightC3.LightValue = 0;
            this.lightC3.Location = new System.Drawing.Point(147, 17);
            this.lightC3.Margin = new System.Windows.Forms.Padding(4);
            this.lightC3.Name = "lightC3";
            this.lightC3.OnOff = false;
            this.lightC3.Size = new System.Drawing.Size(71, 170);
            this.lightC3.TabIndex = 2;
            // 
            // lightC2
            // 
            this.lightC2.Channel = 2;
            this.lightC2.Dock = System.Windows.Forms.DockStyle.Left;
            this.lightC2.LightValue = 0;
            this.lightC2.Location = new System.Drawing.Point(74, 17);
            this.lightC2.Margin = new System.Windows.Forms.Padding(4);
            this.lightC2.Name = "lightC2";
            this.lightC2.OnOff = false;
            this.lightC2.Size = new System.Drawing.Size(73, 170);
            this.lightC2.TabIndex = 1;
            // 
            // lightC1
            // 
            this.lightC1.Channel = 1;
            this.lightC1.Dock = System.Windows.Forms.DockStyle.Left;
            this.lightC1.LightValue = 0;
            this.lightC1.Location = new System.Drawing.Point(3, 17);
            this.lightC1.Margin = new System.Windows.Forms.Padding(4);
            this.lightC1.Name = "lightC1";
            this.lightC1.OnOff = false;
            this.lightC1.Size = new System.Drawing.Size(71, 170);
            this.lightC1.TabIndex = 0;
            // 
            // tabPage7
            // 
            this.tabPage7.Controls.Add(this.groupBox2);
            this.tabPage7.Location = new System.Drawing.Point(4, 22);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage7.Size = new System.Drawing.Size(325, 196);
            this.tabPage7.TabIndex = 2;
            this.tabPage7.Text = "CH5-CH8";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lightC8);
            this.groupBox2.Controls.Add(this.lightC7);
            this.groupBox2.Controls.Add(this.lightC6);
            this.groupBox2.Controls.Add(this.lightC5);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(319, 190);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "CH5-CH8";
            // 
            // lightC8
            // 
            this.lightC8.Channel = 8;
            this.lightC8.Dock = System.Windows.Forms.DockStyle.Left;
            this.lightC8.LightValue = 0;
            this.lightC8.Location = new System.Drawing.Point(218, 17);
            this.lightC8.Margin = new System.Windows.Forms.Padding(4);
            this.lightC8.Name = "lightC8";
            this.lightC8.OnOff = false;
            this.lightC8.Size = new System.Drawing.Size(72, 170);
            this.lightC8.TabIndex = 7;
            // 
            // lightC7
            // 
            this.lightC7.Channel = 7;
            this.lightC7.Dock = System.Windows.Forms.DockStyle.Left;
            this.lightC7.LightValue = 0;
            this.lightC7.Location = new System.Drawing.Point(147, 17);
            this.lightC7.Margin = new System.Windows.Forms.Padding(4);
            this.lightC7.Name = "lightC7";
            this.lightC7.OnOff = false;
            this.lightC7.Size = new System.Drawing.Size(71, 170);
            this.lightC7.TabIndex = 6;
            // 
            // lightC6
            // 
            this.lightC6.Channel = 6;
            this.lightC6.Dock = System.Windows.Forms.DockStyle.Left;
            this.lightC6.LightValue = 0;
            this.lightC6.Location = new System.Drawing.Point(74, 17);
            this.lightC6.Margin = new System.Windows.Forms.Padding(4);
            this.lightC6.Name = "lightC6";
            this.lightC6.OnOff = false;
            this.lightC6.Size = new System.Drawing.Size(73, 170);
            this.lightC6.TabIndex = 5;
            // 
            // lightC5
            // 
            this.lightC5.Channel = 5;
            this.lightC5.Dock = System.Windows.Forms.DockStyle.Left;
            this.lightC5.LightValue = 0;
            this.lightC5.Location = new System.Drawing.Point(3, 17);
            this.lightC5.Margin = new System.Windows.Forms.Padding(4);
            this.lightC5.Name = "lightC5";
            this.lightC5.OnOff = false;
            this.lightC5.Size = new System.Drawing.Size(71, 170);
            this.lightC5.TabIndex = 4;
            // 
            // tbc_paramType
            // 
            this.tbc_paramType.Controls.Add(this.tbp_font);
            this.tbc_paramType.Controls.Add(this.tbp_back);
            this.tbc_paramType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_paramType.Location = new System.Drawing.Point(0, 0);
            this.tbc_paramType.Name = "tbc_paramType";
            this.tbc_paramType.SelectedIndex = 0;
            this.tbc_paramType.Size = new System.Drawing.Size(333, 440);
            this.tbc_paramType.TabIndex = 0;
            this.tbc_paramType.SelectedIndexChanged += new System.EventHandler(this.tbc_paramType_SelectedIndexChanged);
            // 
            // tbp_font
            // 
            this.tbp_font.Location = new System.Drawing.Point(4, 22);
            this.tbp_font.Name = "tbp_font";
            this.tbp_font.Padding = new System.Windows.Forms.Padding(3);
            this.tbp_font.Size = new System.Drawing.Size(325, 414);
            this.tbp_font.TabIndex = 0;
            this.tbp_font.Text = "正检";
            this.tbp_font.UseVisualStyleBackColor = true;
            // 
            // tbp_back
            // 
            this.tbp_back.Location = new System.Drawing.Point(4, 22);
            this.tbp_back.Name = "tbp_back";
            this.tbp_back.Padding = new System.Windows.Forms.Padding(3);
            this.tbp_back.Size = new System.Drawing.Size(325, 414);
            this.tbp_back.TabIndex = 1;
            this.tbp_back.Text = "背检";
            this.tbp_back.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_save);
            this.panel1.Controls.Add(this.btn_delete);
            this.panel1.Controls.Add(this.btn_add);
            this.panel1.Controls.Add(this.btn_writeIn);
            this.panel1.Controls.Add(this.btn_load);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 675);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(333, 37);
            this.panel1.TabIndex = 2;
            // 
            // btn_save
            // 
            this.btn_save.Location = new System.Drawing.Point(260, 7);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(60, 23);
            this.btn_save.TabIndex = 4;
            this.btn_save.Text = "保存";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(196, 7);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(36, 23);
            this.btn_delete.TabIndex = 3;
            this.btn_delete.Text = "-";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(154, 7);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(36, 23);
            this.btn_add.TabIndex = 2;
            this.btn_add.Text = "+";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_writeIn
            // 
            this.btn_writeIn.Location = new System.Drawing.Point(79, 7);
            this.btn_writeIn.Name = "btn_writeIn";
            this.btn_writeIn.Size = new System.Drawing.Size(60, 23);
            this.btn_writeIn.TabIndex = 1;
            this.btn_writeIn.Text = "写入";
            this.btn_writeIn.UseVisualStyleBackColor = true;
            this.btn_writeIn.Click += new System.EventHandler(this.btn_writeIn_Click);
            // 
            // btn_load
            // 
            this.btn_load.Location = new System.Drawing.Point(13, 7);
            this.btn_load.Name = "btn_load";
            this.btn_load.Size = new System.Drawing.Size(60, 23);
            this.btn_load.TabIndex = 0;
            this.btn_load.Text = "读取";
            this.btn_load.UseVisualStyleBackColor = true;
            this.btn_load.Click += new System.EventHandler(this.btn_load_Click);
            // 
            // btn_saveLightDescri
            // 
            this.btn_saveLightDescri.Location = new System.Drawing.Point(217, 147);
            this.btn_saveLightDescri.Name = "btn_saveLightDescri";
            this.btn_saveLightDescri.Size = new System.Drawing.Size(98, 23);
            this.btn_saveLightDescri.TabIndex = 31;
            this.btn_saveLightDescri.Text = "设置光控描述";
            this.btn_saveLightDescri.UseVisualStyleBackColor = true;
            this.btn_saveLightDescri.Click += new System.EventHandler(this.btn_saveLightDescri_Click);
            // 
            // OPTCForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(339, 715);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "OPTCForm";
            this.Text = "OPTCForm";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tbc_operaUI.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            this.groupBox_Connect.ResumeLayout(false);
            this.groupBox_Connect.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_chNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_modelNum)).EndInit();
            this.gbx_lightMode.ResumeLayout(false);
            this.gbx_lightMode.PerformLayout();
            this.tabPage6.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tabPage7.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tbc_paramType.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private LightC lightC1;
        private LightC lightC4;
        private LightC lightC3;
        private LightC lightC2;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TabControl tbc_operaUI;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.GroupBox groupBox_Connect;
        private System.Windows.Forms.Button button_Connect;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.GroupBox groupBox2;
        private LightC lightC8;
        private LightC lightC5;
        private LightC lightC7;
        private LightC lightC6;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_writeIn;
        private System.Windows.Forms.Button btn_load;
        private System.Windows.Forms.GroupBox gbx_lightMode;
        private System.Windows.Forms.RadioButton rbtn_trigger;
        private System.Windows.Forms.RadioButton rbtn_continue;
        private System.Windows.Forms.TabControl tbc_paramType;
        private System.Windows.Forms.TabPage tbp_font;
        private System.Windows.Forms.TabPage tbp_back;
        private System.Windows.Forms.NumericUpDown nud_modelNum;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nud_chNum;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn_set;
        private System.Windows.Forms.Button btn_delLightGroup;
        private System.Windows.Forms.Button btn_newLightGroup;
        private System.Windows.Forms.ComboBox cbx_lightGroupType;
        private System.Windows.Forms.TextBox txt_lightControlModelConnectStr;
        private System.Windows.Forms.Button btn_addLightModel;
        private System.Windows.Forms.Button btn_deleteLightModel;
        private System.Windows.Forms.ComboBox cbx_connectMeth;
        private System.Windows.Forms.ListBox lbx_lightControlModel;
        private System.Windows.Forms.Button btn_saveLightDescri;
    }
}

