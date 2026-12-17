namespace MainFlow
{
    partial class CassetteControl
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

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.col_check = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.LayNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_isAlign = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.cbx_recipes = new System.Windows.Forms.ComboBox();
            this.button_CheckAll = new System.Windows.Forms.Button();
            this.button_UnCheckAll = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cbx_waferSize = new System.Windows.Forms.ComboBox();
            this.btn_setRecipe = new System.Windows.Forms.Button();
            this.lbl_casseName = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.but_upEvent = new System.Windows.Forms.Button();
            this.btnMapping = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbx_CassetteSetWaferID = new System.Windows.Forms.CheckBox();
            this.nud_alingerAngle = new System.Windows.Forms.NumericUpDown();
            this.cbx_returnAlingerProcess = new System.Windows.Forms.CheckBox();
            this.cbx_CryEro = new System.Windows.Forms.CheckBox();
            this.cbx_cassetIDFollowTime = new System.Windows.Forms.CheckBox();
            this.cbx_followRecipe = new System.Windows.Forms.CheckBox();
            this.btn_delete_two = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_addStation = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.cbx_stationType = new System.Windows.Forms.ComboBox();
            this.btn_setInspectPos = new System.Windows.Forms.Button();
            this.txt_cassetID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_setAlignPost = new System.Windows.Forms.Button();
            this.btn_Reset = new System.Windows.Forms.Button();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbx_data = new System.Windows.Forms.ListBox();
            this.txt_eapcasssetID = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_alingerAngle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_check,
            this.Column1,
            this.LayNo,
            this.col_isAlign,
            this.column6,
            this.Column2,
            this.Column5,
            this.Column3,
            this.Column4});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Silver;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.Size = new System.Drawing.Size(743, 316);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValueChanged);
            // 
            // col_check
            // 
            this.col_check.DataPropertyName = "IsInspect";
            this.col_check.HeaderText = "检测";
            this.col_check.MinimumWidth = 6;
            this.col_check.Name = "col_check";
            this.col_check.Width = 40;
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "IsCheck";
            this.Column1.HeaderText = "选中";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Column1.Width = 40;
            // 
            // LayNo
            // 
            this.LayNo.DataPropertyName = "LayerNo";
            this.LayNo.HeaderText = "层号";
            this.LayNo.MinimumWidth = 6;
            this.LayNo.Name = "LayNo";
            this.LayNo.Width = 40;
            // 
            // col_isAlign
            // 
            this.col_isAlign.DataPropertyName = "IsAlign";
            this.col_isAlign.HeaderText = "量测";
            this.col_isAlign.MinimumWidth = 6;
            this.col_isAlign.Name = "col_isAlign";
            this.col_isAlign.Width = 40;
            // 
            // column6
            // 
            this.column6.DataPropertyName = "WaferID";
            this.column6.HeaderText = "片号";
            this.column6.MinimumWidth = 6;
            this.column6.Name = "column6";
            this.column6.Width = 125;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "OCRID";
            this.Column2.HeaderText = "识别镭刻号";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 90;
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "JudgeMes";
            this.Column5.HeaderText = "判断信息";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.Width = 250;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "Result";
            this.Column3.HeaderText = "结果";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.Width = 25;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "statue";
            this.Column4.HeaderText = "状态";
            this.Column4.Items.AddRange(new object[] {
            "NULL",
            "UnProcess",
            "Processing",
            "NG",
            "OK"});
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Column4.Width = 125;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 12);
            this.label1.TabIndex = 3;
            this.label1.Text = "配方:";
            // 
            // cbx_recipes
            // 
            this.cbx_recipes.DropDownWidth = 300;
            this.cbx_recipes.FormattingEnabled = true;
            this.cbx_recipes.Location = new System.Drawing.Point(45, 35);
            this.cbx_recipes.Name = "cbx_recipes";
            this.cbx_recipes.Size = new System.Drawing.Size(211, 20);
            this.cbx_recipes.TabIndex = 4;
            this.cbx_recipes.SelectedIndexChanged += new System.EventHandler(this.cbx_recipes_SelectedIndexChanged);
            // 
            // button_CheckAll
            // 
            this.button_CheckAll.Location = new System.Drawing.Point(184, 338);
            this.button_CheckAll.Name = "button_CheckAll";
            this.button_CheckAll.Size = new System.Drawing.Size(66, 23);
            this.button_CheckAll.TabIndex = 5;
            this.button_CheckAll.Text = "全部选中";
            this.button_CheckAll.UseVisualStyleBackColor = true;
            this.button_CheckAll.Click += new System.EventHandler(this.button_CheckAll_Click);
            // 
            // button_UnCheckAll
            // 
            this.button_UnCheckAll.Location = new System.Drawing.Point(13, 338);
            this.button_UnCheckAll.Name = "button_UnCheckAll";
            this.button_UnCheckAll.Size = new System.Drawing.Size(66, 23);
            this.button_UnCheckAll.TabIndex = 6;
            this.button_UnCheckAll.Text = "全部不选";
            this.button_UnCheckAll.UseVisualStyleBackColor = true;
            this.button_UnCheckAll.Click += new System.EventHandler(this.button_UnCheckAll_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 67);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 12);
            this.label2.TabIndex = 10;
            this.label2.Text = "尺寸:";
            // 
            // cbx_waferSize
            // 
            this.cbx_waferSize.FormattingEnabled = true;
            this.cbx_waferSize.Items.AddRange(new object[] {
            "4",
            "6"});
            this.cbx_waferSize.Location = new System.Drawing.Point(45, 64);
            this.cbx_waferSize.Name = "cbx_waferSize";
            this.cbx_waferSize.Size = new System.Drawing.Size(211, 20);
            this.cbx_waferSize.TabIndex = 11;
            this.cbx_waferSize.Text = "4";
            // 
            // btn_setRecipe
            // 
            this.btn_setRecipe.Location = new System.Drawing.Point(13, 309);
            this.btn_setRecipe.Name = "btn_setRecipe";
            this.btn_setRecipe.Size = new System.Drawing.Size(238, 23);
            this.btn_setRecipe.TabIndex = 9;
            this.btn_setRecipe.Text = "设置";
            this.btn_setRecipe.UseVisualStyleBackColor = true;
            this.btn_setRecipe.Click += new System.EventHandler(this.btn_setRecipe_Click);
            // 
            // lbl_casseName
            // 
            this.lbl_casseName.AutoSize = true;
            this.lbl_casseName.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_casseName.Location = new System.Drawing.Point(13, 9);
            this.lbl_casseName.Name = "lbl_casseName";
            this.lbl_casseName.Size = new System.Drawing.Size(55, 16);
            this.lbl_casseName.TabIndex = 7;
            this.lbl_casseName.Text = "label2";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.txt_eapcasssetID);
            this.splitContainer1.Panel1.Controls.Add(this.label5);
            this.splitContainer1.Panel1.Controls.Add(this.but_upEvent);
            this.splitContainer1.Panel1.Controls.Add(this.btnMapping);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox2);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_cassetIDFollowTime);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_followRecipe);
            this.splitContainer1.Panel1.Controls.Add(this.btn_delete_two);
            this.splitContainer1.Panel1.Controls.Add(this.btn_delete);
            this.splitContainer1.Panel1.Controls.Add(this.btn_addStation);
            this.splitContainer1.Panel1.Controls.Add(this.lbl_casseName);
            this.splitContainer1.Panel1.Controls.Add(this.label4);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_recipes);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_stationType);
            this.splitContainer1.Panel1.Controls.Add(this.button_CheckAll);
            this.splitContainer1.Panel1.Controls.Add(this.btn_setInspectPos);
            this.splitContainer1.Panel1.Controls.Add(this.btn_setRecipe);
            this.splitContainer1.Panel1.Controls.Add(this.txt_cassetID);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_waferSize);
            this.splitContainer1.Panel1.Controls.Add(this.btn_setAlignPost);
            this.splitContainer1.Panel1.Controls.Add(this.button_UnCheckAll);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.btn_Reset);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1013, 574);
            this.splitContainer1.SplitterDistance = 266;
            this.splitContainer1.TabIndex = 12;
            // 
            // but_upEvent
            // 
            this.but_upEvent.Location = new System.Drawing.Point(9, 465);
            this.but_upEvent.Name = "but_upEvent";
            this.but_upEvent.Size = new System.Drawing.Size(238, 23);
            this.but_upEvent.TabIndex = 27;
            this.but_upEvent.Text = "上报EAP";
            this.but_upEvent.UseVisualStyleBackColor = true;
            this.but_upEvent.Click += new System.EventHandler(this.but_upEvent_Click);
            // 
            // btnMapping
            // 
            this.btnMapping.Location = new System.Drawing.Point(11, 395);
            this.btnMapping.Name = "btnMapping";
            this.btnMapping.Size = new System.Drawing.Size(238, 23);
            this.btnMapping.TabIndex = 26;
            this.btnMapping.Text = "Mapping";
            this.btnMapping.UseVisualStyleBackColor = true;
            this.btnMapping.Click += new System.EventHandler(this.btnMapping_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cbx_CassetteSetWaferID);
            this.groupBox2.Controls.Add(this.nud_alingerAngle);
            this.groupBox2.Controls.Add(this.cbx_returnAlingerProcess);
            this.groupBox2.Controls.Add(this.cbx_CryEro);
            this.groupBox2.Location = new System.Drawing.Point(9, 175);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(240, 102);
            this.groupBox2.TabIndex = 25;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "主动功能设置";
            // 
            // cbx_CassetteSetWaferID
            // 
            this.cbx_CassetteSetWaferID.AutoSize = true;
            this.cbx_CassetteSetWaferID.Location = new System.Drawing.Point(7, 71);
            this.cbx_CassetteSetWaferID.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_CassetteSetWaferID.Name = "cbx_CassetteSetWaferID";
            this.cbx_CassetteSetWaferID.Size = new System.Drawing.Size(96, 16);
            this.cbx_CassetteSetWaferID.TabIndex = 27;
            this.cbx_CassetteSetWaferID.Text = "一键设置片号";
            this.cbx_CassetteSetWaferID.UseVisualStyleBackColor = true;
            // 
            // nud_alingerAngle
            // 
            this.nud_alingerAngle.Location = new System.Drawing.Point(124, 38);
            this.nud_alingerAngle.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.nud_alingerAngle.Name = "nud_alingerAngle";
            this.nud_alingerAngle.Size = new System.Drawing.Size(104, 21);
            this.nud_alingerAngle.TabIndex = 26;
            this.nud_alingerAngle.Visible = false;
            // 
            // cbx_returnAlingerProcess
            // 
            this.cbx_returnAlingerProcess.AutoSize = true;
            this.cbx_returnAlingerProcess.Location = new System.Drawing.Point(7, 39);
            this.cbx_returnAlingerProcess.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_returnAlingerProcess.Name = "cbx_returnAlingerProcess";
            this.cbx_returnAlingerProcess.Size = new System.Drawing.Size(96, 16);
            this.cbx_returnAlingerProcess.TabIndex = 1;
            this.cbx_returnAlingerProcess.Text = "返回料盒寻边";
            this.cbx_returnAlingerProcess.UseVisualStyleBackColor = true;
            this.cbx_returnAlingerProcess.Visible = false;
            // 
            // cbx_CryEro
            // 
            this.cbx_CryEro.AutoSize = true;
            this.cbx_CryEro.Location = new System.Drawing.Point(7, 19);
            this.cbx_CryEro.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_CryEro.Name = "cbx_CryEro";
            this.cbx_CryEro.Size = new System.Drawing.Size(96, 16);
            this.cbx_CryEro.TabIndex = 0;
            this.cbx_CryEro.Text = "晶圆结果内缩";
            this.cbx_CryEro.UseVisualStyleBackColor = true;
            this.cbx_CryEro.Visible = false;
            // 
            // cbx_cassetIDFollowTime
            // 
            this.cbx_cassetIDFollowTime.AutoSize = true;
            this.cbx_cassetIDFollowTime.Location = new System.Drawing.Point(184, 98);
            this.cbx_cassetIDFollowTime.Name = "cbx_cassetIDFollowTime";
            this.cbx_cassetIDFollowTime.Size = new System.Drawing.Size(72, 16);
            this.cbx_cassetIDFollowTime.TabIndex = 24;
            this.cbx_cassetIDFollowTime.Text = "跟随时间";
            this.cbx_cassetIDFollowTime.UseVisualStyleBackColor = true;
            // 
            // cbx_followRecipe
            // 
            this.cbx_followRecipe.AutoSize = true;
            this.cbx_followRecipe.Location = new System.Drawing.Point(184, 120);
            this.cbx_followRecipe.Name = "cbx_followRecipe";
            this.cbx_followRecipe.Size = new System.Drawing.Size(72, 16);
            this.cbx_followRecipe.TabIndex = 23;
            this.cbx_followRecipe.Text = "跟随配方";
            this.cbx_followRecipe.UseVisualStyleBackColor = true;
            // 
            // btn_delete_two
            // 
            this.btn_delete_two.Location = new System.Drawing.Point(171, 146);
            this.btn_delete_two.Name = "btn_delete_two";
            this.btn_delete_two.Size = new System.Drawing.Size(80, 23);
            this.btn_delete_two.TabIndex = 22;
            this.btn_delete_two.Text = "删除";
            this.btn_delete_two.UseVisualStyleBackColor = true;
            this.btn_delete_two.Click += new System.EventHandler(this.btn_delete_two_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(575, 165);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(57, 23);
            this.btn_delete.TabIndex = 21;
            this.btn_delete.Text = "删除";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_addStation
            // 
            this.btn_addStation.Location = new System.Drawing.Point(11, 146);
            this.btn_addStation.Name = "btn_addStation";
            this.btn_addStation.Size = new System.Drawing.Size(80, 23);
            this.btn_addStation.TabIndex = 20;
            this.btn_addStation.Text = "默认项添加";
            this.btn_addStation.UseVisualStyleBackColor = true;
            this.btn_addStation.Click += new System.EventHandler(this.btn_addStation_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 123);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 12);
            this.label4.TabIndex = 18;
            this.label4.Text = "站点:";
            // 
            // cbx_stationType
            // 
            this.cbx_stationType.FormattingEnabled = true;
            this.cbx_stationType.Items.AddRange(new object[] {
            "AOI"});
            this.cbx_stationType.Location = new System.Drawing.Point(43, 120);
            this.cbx_stationType.Name = "cbx_stationType";
            this.cbx_stationType.Size = new System.Drawing.Size(137, 20);
            this.cbx_stationType.TabIndex = 19;
            this.cbx_stationType.Text = "AOI";
            // 
            // btn_setInspectPos
            // 
            this.btn_setInspectPos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_setInspectPos.Location = new System.Drawing.Point(10, 546);
            this.btn_setInspectPos.Name = "btn_setInspectPos";
            this.btn_setInspectPos.Size = new System.Drawing.Size(239, 23);
            this.btn_setInspectPos.TabIndex = 17;
            this.btn_setInspectPos.Text = "设为抽检料片位置";
            this.btn_setInspectPos.UseVisualStyleBackColor = true;
            this.btn_setInspectPos.Visible = false;
            this.btn_setInspectPos.Click += new System.EventHandler(this.Btn_setInspectPos_Click);
            // 
            // txt_cassetID
            // 
            this.txt_cassetID.Location = new System.Drawing.Point(54, 93);
            this.txt_cassetID.Name = "txt_cassetID";
            this.txt_cassetID.Size = new System.Drawing.Size(126, 21);
            this.txt_cassetID.TabIndex = 16;
            this.txt_cassetID.Text = "DefaultCasset";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 12);
            this.label3.TabIndex = 15;
            this.label3.Text = "批号ID:";
            // 
            // btn_setAlignPost
            // 
            this.btn_setAlignPost.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_setAlignPost.Location = new System.Drawing.Point(11, 516);
            this.btn_setAlignPost.Name = "btn_setAlignPost";
            this.btn_setAlignPost.Size = new System.Drawing.Size(238, 23);
            this.btn_setAlignPost.TabIndex = 14;
            this.btn_setAlignPost.Text = "设为量测位置";
            this.btn_setAlignPost.UseVisualStyleBackColor = true;
            this.btn_setAlignPost.Visible = false;
            this.btn_setAlignPost.Click += new System.EventHandler(this.btn_setAlignPost_Click);
            // 
            // btn_Reset
            // 
            this.btn_Reset.Location = new System.Drawing.Point(13, 366);
            this.btn_Reset.Name = "btn_Reset";
            this.btn_Reset.Size = new System.Drawing.Size(238, 23);
            this.btn_Reset.TabIndex = 12;
            this.btn_Reset.Text = "清空重置";
            this.btn_Reset.UseVisualStyleBackColor = true;
            this.btn_Reset.Visible = false;
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.dataGridView1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer2.Size = new System.Drawing.Size(743, 574);
            this.splitContainer2.SplitterDistance = 316;
            this.splitContainer2.SplitterWidth = 3;
            this.splitContainer2.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbx_data);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(743, 255);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "瑕疵检测";
            // 
            // lbx_data
            // 
            this.lbx_data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_data.FormattingEnabled = true;
            this.lbx_data.ItemHeight = 12;
            this.lbx_data.Location = new System.Drawing.Point(2, 16);
            this.lbx_data.Name = "lbx_data";
            this.lbx_data.ScrollAlwaysVisible = true;
            this.lbx_data.Size = new System.Drawing.Size(739, 237);
            this.lbx_data.TabIndex = 13;
            // 
            // txt_eapcasssetID
            // 
            this.txt_eapcasssetID.Location = new System.Drawing.Point(54, 438);
            this.txt_eapcasssetID.Name = "txt_eapcasssetID";
            this.txt_eapcasssetID.Size = new System.Drawing.Size(183, 21);
            this.txt_eapcasssetID.TabIndex = 29;
            this.txt_eapcasssetID.Text = "CassetID";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 441);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 12);
            this.label5.TabIndex = 28;
            this.label5.Text = "料盒ID:";
            // 
            // CassetteControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "CassetteControl";
            this.Size = new System.Drawing.Size(1013, 574);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_alingerAngle)).EndInit();
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbx_recipes;
        private System.Windows.Forms.Button button_CheckAll;
        private System.Windows.Forms.Button button_UnCheckAll;
        private System.Windows.Forms.Label lbl_casseName;
        private System.Windows.Forms.Button btn_setRecipe;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbx_waferSize;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btn_Reset;
        private System.Windows.Forms.ListBox lbx_data;
        private System.Windows.Forms.Button btn_setAlignPost;
        private System.Windows.Forms.TextBox txt_cassetID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_setInspectPos;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbx_stationType;
        private System.Windows.Forms.Button btn_addStation;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_delete_two;
        private System.Windows.Forms.CheckBox cbx_followRecipe;
        private System.Windows.Forms.CheckBox cbx_cassetIDFollowTime;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox cbx_CryEro;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_check;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn LayNo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_isAlign;
        private System.Windows.Forms.DataGridViewTextBoxColumn column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewComboBoxColumn Column4;
        private System.Windows.Forms.NumericUpDown nud_alingerAngle;
        private System.Windows.Forms.CheckBox cbx_returnAlingerProcess;
        private System.Windows.Forms.CheckBox cbx_CassetteSetWaferID;
        private System.Windows.Forms.Button btnMapping;
        private System.Windows.Forms.Button but_upEvent;
        private System.Windows.Forms.TextBox txt_eapcasssetID;
        private System.Windows.Forms.Label label5;
    }
}
