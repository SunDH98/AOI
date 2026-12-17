namespace MainFlow
{
    partial class StationForm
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tabControl_station = new System.Windows.Forms.TabControl();
            this.groupBox_SysTcpStatue = new System.Windows.Forms.GroupBox();
            this.label_OutLine = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label_Robot = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label_8 = new System.Windows.Forms.Label();
            this.label_7 = new System.Windows.Forms.Label();
            this.label_6 = new System.Windows.Forms.Label();
            this.label_5 = new System.Windows.Forms.Label();
            this.label_4 = new System.Windows.Forms.Label();
            this.label_3 = new System.Windows.Forms.Label();
            this.label_2 = new System.Windows.Forms.Label();
            this.label_1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbx_useAutoRunTest = new System.Windows.Forms.CheckBox();
            this.nud_delayTime = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_batchFile = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.cbx_recipeLoca = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label_MesState = new System.Windows.Forms.Label();
            this.checkBox_Mes = new System.Windows.Forms.CheckBox();
            this.cbx_inverse = new System.Windows.Forms.CheckBox();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_remove = new System.Windows.Forms.Button();
            this.ckb_muiltAdd = new System.Windows.Forms.CheckBox();
            this.lbx_cassetIDs = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_opID = new System.Windows.Forms.TextBox();
            this.btn_loadCassetFile = new System.Windows.Forms.Button();
            this.lbl_showCasset = new System.Windows.Forms.Label();
            this.txt_cassetID = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtgv_inspectCasset = new System.Windows.Forms.DataGridView();
            this.colCassetName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox_SysTcpStatue.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_delayTime)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_inspectCasset)).BeginInit();
            this.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.tabControl_station);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBox_SysTcpStatue);
            this.splitContainer1.Panel2.Controls.Add(this.groupBox2);
            this.splitContainer1.Panel2.Controls.Add(this.cbx_recipeLoca);
            this.splitContainer1.Panel2.Controls.Add(this.label5);
            this.splitContainer1.Panel2.Controls.Add(this.label_MesState);
            this.splitContainer1.Panel2.Controls.Add(this.checkBox_Mes);
            this.splitContainer1.Panel2.Controls.Add(this.cbx_inverse);
            this.splitContainer1.Panel2.Controls.Add(this.btn_add);
            this.splitContainer1.Panel2.Controls.Add(this.btn_remove);
            this.splitContainer1.Panel2.Controls.Add(this.ckb_muiltAdd);
            this.splitContainer1.Panel2.Controls.Add(this.lbx_cassetIDs);
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Panel2.Controls.Add(this.txt_opID);
            this.splitContainer1.Panel2.Controls.Add(this.btn_loadCassetFile);
            this.splitContainer1.Panel2.Controls.Add(this.lbl_showCasset);
            this.splitContainer1.Panel2.Controls.Add(this.txt_cassetID);
            this.splitContainer1.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer1.Panel2.Controls.Add(this.button2);
            this.splitContainer1.Panel2.Controls.Add(this.button1);
            this.splitContainer1.Size = new System.Drawing.Size(1495, 902);
            this.splitContainer1.SplitterDistance = 1148;
            this.splitContainer1.TabIndex = 0;
            // 
            // tabControl_station
            // 
            this.tabControl_station.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_station.Location = new System.Drawing.Point(0, 0);
            this.tabControl_station.Name = "tabControl_station";
            this.tabControl_station.SelectedIndex = 0;
            this.tabControl_station.Size = new System.Drawing.Size(1148, 902);
            this.tabControl_station.TabIndex = 0;
            this.tabControl_station.SelectedIndexChanged += new System.EventHandler(this.tabControl_station_SelectedIndexChanged);
            // 
            // groupBox_SysTcpStatue
            // 
            this.groupBox_SysTcpStatue.Controls.Add(this.label_OutLine);
            this.groupBox_SysTcpStatue.Controls.Add(this.label16);
            this.groupBox_SysTcpStatue.Controls.Add(this.label_Robot);
            this.groupBox_SysTcpStatue.Controls.Add(this.label13);
            this.groupBox_SysTcpStatue.Controls.Add(this.label_8);
            this.groupBox_SysTcpStatue.Controls.Add(this.label_7);
            this.groupBox_SysTcpStatue.Controls.Add(this.label_6);
            this.groupBox_SysTcpStatue.Controls.Add(this.label_5);
            this.groupBox_SysTcpStatue.Controls.Add(this.label_4);
            this.groupBox_SysTcpStatue.Controls.Add(this.label_3);
            this.groupBox_SysTcpStatue.Controls.Add(this.label_2);
            this.groupBox_SysTcpStatue.Controls.Add(this.label_1);
            this.groupBox_SysTcpStatue.Controls.Add(this.label4);
            this.groupBox_SysTcpStatue.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox_SysTcpStatue.Location = new System.Drawing.Point(0, 671);
            this.groupBox_SysTcpStatue.Name = "groupBox_SysTcpStatue";
            this.groupBox_SysTcpStatue.Size = new System.Drawing.Size(343, 106);
            this.groupBox_SysTcpStatue.TabIndex = 32;
            this.groupBox_SysTcpStatue.TabStop = false;
            this.groupBox_SysTcpStatue.Text = "TCP连接状态";
            // 
            // label_OutLine
            // 
            this.label_OutLine.BackColor = System.Drawing.Color.Orange;
            this.label_OutLine.Location = new System.Drawing.Point(60, 82);
            this.label_OutLine.Name = "label_OutLine";
            this.label_OutLine.Size = new System.Drawing.Size(26, 19);
            this.label_OutLine.TabIndex = 12;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(11, 86);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(41, 12);
            this.label16.TabIndex = 11;
            this.label16.Text = "离线：";
            // 
            // label_Robot
            // 
            this.label_Robot.BackColor = System.Drawing.Color.Orange;
            this.label_Robot.Location = new System.Drawing.Point(60, 60);
            this.label_Robot.Name = "label_Robot";
            this.label_Robot.Size = new System.Drawing.Size(26, 19);
            this.label_Robot.TabIndex = 10;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(6, 64);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(53, 12);
            this.label13.TabIndex = 9;
            this.label13.Text = "机械手：";
            // 
            // label_8
            // 
            this.label_8.BackColor = System.Drawing.Color.Orange;
            this.label_8.Location = new System.Drawing.Point(163, 39);
            this.label_8.Name = "label_8";
            this.label_8.Size = new System.Drawing.Size(26, 19);
            this.label_8.TabIndex = 8;
            // 
            // label_7
            // 
            this.label_7.BackColor = System.Drawing.Color.Orange;
            this.label_7.Location = new System.Drawing.Point(128, 39);
            this.label_7.Name = "label_7";
            this.label_7.Size = new System.Drawing.Size(26, 19);
            this.label_7.TabIndex = 7;
            // 
            // label_6
            // 
            this.label_6.BackColor = System.Drawing.Color.Orange;
            this.label_6.Location = new System.Drawing.Point(94, 39);
            this.label_6.Name = "label_6";
            this.label_6.Size = new System.Drawing.Size(26, 19);
            this.label_6.TabIndex = 6;
            // 
            // label_5
            // 
            this.label_5.BackColor = System.Drawing.Color.Orange;
            this.label_5.Location = new System.Drawing.Point(60, 39);
            this.label_5.Name = "label_5";
            this.label_5.Size = new System.Drawing.Size(26, 19);
            this.label_5.TabIndex = 5;
            // 
            // label_4
            // 
            this.label_4.BackColor = System.Drawing.Color.Orange;
            this.label_4.Location = new System.Drawing.Point(163, 17);
            this.label_4.Name = "label_4";
            this.label_4.Size = new System.Drawing.Size(26, 19);
            this.label_4.TabIndex = 4;
            // 
            // label_3
            // 
            this.label_3.BackColor = System.Drawing.Color.Orange;
            this.label_3.Location = new System.Drawing.Point(128, 17);
            this.label_3.Name = "label_3";
            this.label_3.Size = new System.Drawing.Size(26, 19);
            this.label_3.TabIndex = 3;
            // 
            // label_2
            // 
            this.label_2.BackColor = System.Drawing.Color.Orange;
            this.label_2.Location = new System.Drawing.Point(94, 17);
            this.label_2.Name = "label_2";
            this.label_2.Size = new System.Drawing.Size(26, 19);
            this.label_2.TabIndex = 2;
            // 
            // label_1
            // 
            this.label_1.BackColor = System.Drawing.Color.Orange;
            this.label_1.Location = new System.Drawing.Point(60, 17);
            this.label_1.Name = "label_1";
            this.label_1.Size = new System.Drawing.Size(26, 19);
            this.label_1.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 12);
            this.label4.TabIndex = 0;
            this.label4.Text = "子机:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cbx_useAutoRunTest);
            this.groupBox2.Controls.Add(this.nud_delayTime);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txt_batchFile);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.textBox2);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox2.Location = new System.Drawing.Point(0, 777);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(343, 125);
            this.groupBox2.TabIndex = 31;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "跑料测试";
            this.groupBox2.Visible = false;
            // 
            // cbx_useAutoRunTest
            // 
            this.cbx_useAutoRunTest.AutoSize = true;
            this.cbx_useAutoRunTest.Location = new System.Drawing.Point(17, 96);
            this.cbx_useAutoRunTest.Name = "cbx_useAutoRunTest";
            this.cbx_useAutoRunTest.Size = new System.Drawing.Size(120, 16);
            this.cbx_useAutoRunTest.TabIndex = 9;
            this.cbx_useAutoRunTest.Text = "开启自动跑料测试";
            this.cbx_useAutoRunTest.UseVisualStyleBackColor = true;
            // 
            // nud_delayTime
            // 
            this.nud_delayTime.Location = new System.Drawing.Point(150, 96);
            this.nud_delayTime.Name = "nud_delayTime";
            this.nud_delayTime.Size = new System.Drawing.Size(62, 21);
            this.nud_delayTime.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 12);
            this.label2.TabIndex = 5;
            this.label2.Text = "批号文件名:";
            // 
            // txt_batchFile
            // 
            this.txt_batchFile.Location = new System.Drawing.Point(87, 20);
            this.txt_batchFile.Name = "txt_batchFile";
            this.txt_batchFile.Size = new System.Drawing.Size(125, 21);
            this.txt_batchFile.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 3;
            this.label1.Text = "检测料盒:";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(87, 48);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(125, 21);
            this.textBox2.TabIndex = 2;
            // 
            // cbx_recipeLoca
            // 
            this.cbx_recipeLoca.AutoSize = true;
            this.cbx_recipeLoca.Location = new System.Drawing.Point(251, 628);
            this.cbx_recipeLoca.Name = "cbx_recipeLoca";
            this.cbx_recipeLoca.Size = new System.Drawing.Size(72, 16);
            this.cbx_recipeLoca.TabIndex = 27;
            this.cbx_recipeLoca.Text = "自动调档";
            this.cbx_recipeLoca.UseVisualStyleBackColor = true;
            this.cbx_recipeLoca.Visible = false;
            this.cbx_recipeLoca.CheckedChanged += new System.EventHandler(this.cbx_recipeLoca_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 254);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 12);
            this.label5.TabIndex = 26;
            this.label5.Text = "EAP状态";
            // 
            // label_MesState
            // 
            this.label_MesState.BackColor = System.Drawing.Color.Red;
            this.label_MesState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_MesState.Location = new System.Drawing.Point(73, 253);
            this.label_MesState.Name = "label_MesState";
            this.label_MesState.Size = new System.Drawing.Size(47, 17);
            this.label_MesState.TabIndex = 25;
            // 
            // checkBox_Mes
            // 
            this.checkBox_Mes.AutoSize = true;
            this.checkBox_Mes.Location = new System.Drawing.Point(251, 606);
            this.checkBox_Mes.Name = "checkBox_Mes";
            this.checkBox_Mes.Size = new System.Drawing.Size(72, 16);
            this.checkBox_Mes.TabIndex = 24;
            this.checkBox_Mes.Text = "是否在线";
            this.checkBox_Mes.UseVisualStyleBackColor = true;
            this.checkBox_Mes.Visible = false;
            this.checkBox_Mes.CheckedChanged += new System.EventHandler(this.CheckBox_Mes_CheckedChanged);
            // 
            // cbx_inverse
            // 
            this.cbx_inverse.AutoSize = true;
            this.cbx_inverse.Location = new System.Drawing.Point(251, 562);
            this.cbx_inverse.Name = "cbx_inverse";
            this.cbx_inverse.Size = new System.Drawing.Size(72, 16);
            this.cbx_inverse.TabIndex = 20;
            this.cbx_inverse.Text = "数据反转";
            this.cbx_inverse.UseVisualStyleBackColor = true;
            this.cbx_inverse.Visible = false;
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(17, 562);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(47, 23);
            this.btn_add.TabIndex = 19;
            this.btn_add.Text = "添加";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Visible = false;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_remove
            // 
            this.btn_remove.Location = new System.Drawing.Point(175, 565);
            this.btn_remove.Name = "btn_remove";
            this.btn_remove.Size = new System.Drawing.Size(37, 20);
            this.btn_remove.TabIndex = 18;
            this.btn_remove.Text = "移除";
            this.btn_remove.UseVisualStyleBackColor = true;
            this.btn_remove.Visible = false;
            this.btn_remove.Click += new System.EventHandler(this.btn_remove_Click);
            // 
            // ckb_muiltAdd
            // 
            this.ckb_muiltAdd.AutoSize = true;
            this.ckb_muiltAdd.Location = new System.Drawing.Point(251, 584);
            this.ckb_muiltAdd.Name = "ckb_muiltAdd";
            this.ckb_muiltAdd.Size = new System.Drawing.Size(60, 16);
            this.ckb_muiltAdd.TabIndex = 17;
            this.ckb_muiltAdd.Text = "多批次";
            this.ckb_muiltAdd.UseVisualStyleBackColor = true;
            this.ckb_muiltAdd.Visible = false;
            this.ckb_muiltAdd.CheckedChanged += new System.EventHandler(this.ckb_muiltAdd_CheckedChanged);
            // 
            // lbx_cassetIDs
            // 
            this.lbx_cassetIDs.FormattingEnabled = true;
            this.lbx_cassetIDs.ItemHeight = 12;
            this.lbx_cassetIDs.Location = new System.Drawing.Point(15, 540);
            this.lbx_cassetIDs.Name = "lbx_cassetIDs";
            this.lbx_cassetIDs.Size = new System.Drawing.Size(197, 16);
            this.lbx_cassetIDs.TabIndex = 16;
            this.lbx_cassetIDs.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 462);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 15;
            this.label3.Text = "OP ID:";
            this.label3.Visible = false;
            // 
            // txt_opID
            // 
            this.txt_opID.Location = new System.Drawing.Point(74, 459);
            this.txt_opID.Name = "txt_opID";
            this.txt_opID.Size = new System.Drawing.Size(147, 21);
            this.txt_opID.TabIndex = 14;
            this.txt_opID.Visible = false;
            this.txt_opID.TextChanged += new System.EventHandler(this.txt_opID_TextChanged);
            // 
            // btn_loadCassetFile
            // 
            this.btn_loadCassetFile.Location = new System.Drawing.Point(13, 606);
            this.btn_loadCassetFile.Name = "btn_loadCassetFile";
            this.btn_loadCassetFile.Size = new System.Drawing.Size(125, 43);
            this.btn_loadCassetFile.TabIndex = 10;
            this.btn_loadCassetFile.Text = "加载料盒文件";
            this.btn_loadCassetFile.UseVisualStyleBackColor = true;
            this.btn_loadCassetFile.Visible = false;
            this.btn_loadCassetFile.Click += new System.EventHandler(this.btn_loadCassetFile_Click);
            // 
            // lbl_showCasset
            // 
            this.lbl_showCasset.AutoSize = true;
            this.lbl_showCasset.Font = new System.Drawing.Font("宋体", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_showCasset.Location = new System.Drawing.Point(12, 483);
            this.lbl_showCasset.Name = "lbl_showCasset";
            this.lbl_showCasset.Size = new System.Drawing.Size(72, 27);
            this.lbl_showCasset.TabIndex = 12;
            this.lbl_showCasset.Text = "Null";
            this.lbl_showCasset.Visible = false;
            this.lbl_showCasset.TextChanged += new System.EventHandler(this.lbl_showCasset_TextChanged);
            // 
            // txt_cassetID
            // 
            this.txt_cassetID.Location = new System.Drawing.Point(11, 513);
            this.txt_cassetID.Name = "txt_cassetID";
            this.txt_cassetID.Size = new System.Drawing.Size(197, 21);
            this.txt_cassetID.TabIndex = 11;
            this.txt_cassetID.Visible = false;
            this.txt_cassetID.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_cassetID_KeyDown);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtgv_inspectCasset);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(343, 209);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "待检料框";
            // 
            // dtgv_inspectCasset
            // 
            this.dtgv_inspectCasset.AllowUserToAddRows = false;
            this.dtgv_inspectCasset.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_inspectCasset.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCassetName});
            this.dtgv_inspectCasset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_inspectCasset.Location = new System.Drawing.Point(3, 17);
            this.dtgv_inspectCasset.Name = "dtgv_inspectCasset";
            this.dtgv_inspectCasset.ReadOnly = true;
            this.dtgv_inspectCasset.RowHeadersVisible = false;
            this.dtgv_inspectCasset.RowHeadersWidth = 62;
            this.dtgv_inspectCasset.RowTemplate.Height = 23;
            this.dtgv_inspectCasset.Size = new System.Drawing.Size(337, 189);
            this.dtgv_inspectCasset.TabIndex = 6;
            // 
            // colCassetName
            // 
            this.colCassetName.DataPropertyName = "CassetName";
            this.colCassetName.HeaderText = "料框";
            this.colCassetName.MinimumWidth = 8;
            this.colCassetName.Name = "colCassetName";
            this.colCassetName.ReadOnly = true;
            this.colCassetName.Width = 150;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(74, 210);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(72, 23);
            this.button2.TabIndex = 3;
            this.button2.Text = "删除流程";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(3, 210);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(71, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "加入流程";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // StationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "StationForm";
            this.Size = new System.Drawing.Size(1495, 902);
            this.Load += new System.EventHandler(this.StationForm_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.StationForm_Paint);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox_SysTcpStatue.ResumeLayout(false);
            this.groupBox_SysTcpStatue.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_delayTime)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_inspectCasset)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TabControl tabControl_station;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dtgv_inspectCasset;
        private System.Windows.Forms.TextBox txt_cassetID;
        private System.Windows.Forms.Button btn_loadCassetFile;
        private System.Windows.Forms.Label lbl_showCasset;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_opID;
        private System.Windows.Forms.ListBox lbx_cassetIDs;
        private System.Windows.Forms.CheckBox ckb_muiltAdd;
        private System.Windows.Forms.Button btn_remove;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.CheckBox cbx_inverse;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label_MesState;
        private System.Windows.Forms.CheckBox checkBox_Mes;
        private System.Windows.Forms.CheckBox cbx_recipeLoca;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCassetName;
        private System.Windows.Forms.GroupBox groupBox_SysTcpStatue;
        private System.Windows.Forms.Label label_OutLine;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label_Robot;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label_8;
        private System.Windows.Forms.Label label_7;
        private System.Windows.Forms.Label label_6;
        private System.Windows.Forms.Label label_5;
        private System.Windows.Forms.Label label_4;
        private System.Windows.Forms.Label label_3;
        private System.Windows.Forms.Label label_2;
        private System.Windows.Forms.Label label_1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox cbx_useAutoRunTest;
        private System.Windows.Forms.NumericUpDown nud_delayTime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_batchFile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox2;
    }
}