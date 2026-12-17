namespace LightWeakDetection
{
    partial class FormImageGrayMonitor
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
            this.hWindow_DispImg = new ViewWindow.HWindow_Final();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.label13 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cbx_defectionCategory = new System.Windows.Forms.ComboBox();
            this.cbx_cameras = new System.Windows.Forms.ComboBox();
            this.btn_add = new System.Windows.Forms.Button();
            this.textBox_Gray = new System.Windows.Forms.TextBox();
            this.btn_delete = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button_SaveData = new System.Windows.Forms.Button();
            this.button_RecordGray = new System.Windows.Forms.Button();
            this.button_LoadData = new System.Windows.Forms.Button();
            this.button_Cal = new System.Windows.Forms.Button();
            this.dtgv_InspectLight = new System.Windows.Forms.DataGridView();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column_Index = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_Time = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_Machine = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_LightIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_LightType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_LightColor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_LightValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_LightName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_StandardData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_ControlRange = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_Gray = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_ErrorValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_Result = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button_setPath = new System.Windows.Forms.Button();
            this.textBox_savePath = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.button_Monitor = new System.Windows.Forms.Button();
            this.formMove1 = new MotionCard.FormMove();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.splitContainer5 = new System.Windows.Forms.SplitContainer();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.btn_moveTo = new System.Windows.Forms.Button();
            this.btn_imageSnap = new System.Windows.Forms.Button();
            this.btn_setPositioon = new System.Windows.Forms.Button();
            this.col_isCheck = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.col_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_lightUpValueSet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_lightIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_lightName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_standardValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_range = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_imageChannel = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_lightType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_lightColor = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_InspectLight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).BeginInit();
            this.splitContainer5.Panel1.SuspendLayout();
            this.splitContainer5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            this.SuspendLayout();
            // 
            // hWindow_DispImg
            // 
            this.hWindow_DispImg.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_DispImg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_DispImg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_DispImg.IsbarVisible = true;
            this.hWindow_DispImg.Location = new System.Drawing.Point(0, 0);
            this.hWindow_DispImg.Name = "hWindow_DispImg";
            this.hWindow_DispImg.Size = new System.Drawing.Size(608, 638);
            this.hWindow_DispImg.TabIndex = 3;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(792, 890);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Controls.Add(this.dataGridView1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(784, 864);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "数据操作";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.splitContainer3);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 253);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(778, 608);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "操作";
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(3, 17);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.label13);
            this.splitContainer3.Panel1.Controls.Add(this.label3);
            this.splitContainer3.Panel1.Controls.Add(this.cbx_defectionCategory);
            this.splitContainer3.Panel1.Controls.Add(this.cbx_cameras);
            this.splitContainer3.Panel1.Controls.Add(this.btn_add);
            this.splitContainer3.Panel1.Controls.Add(this.textBox_Gray);
            this.splitContainer3.Panel1.Controls.Add(this.btn_delete);
            this.splitContainer3.Panel1.Controls.Add(this.label1);
            this.splitContainer3.Panel1.Controls.Add(this.button_SaveData);
            this.splitContainer3.Panel1.Controls.Add(this.button_RecordGray);
            this.splitContainer3.Panel1.Controls.Add(this.button_LoadData);
            this.splitContainer3.Panel1.Controls.Add(this.button_Cal);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.dtgv_InspectLight);
            this.splitContainer3.Size = new System.Drawing.Size(772, 588);
            this.splitContainer3.SplitterDistance = 97;
            this.splitContainer3.TabIndex = 31;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(3, 9);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(83, 12);
            this.label13.TabIndex = 25;
            this.label13.Text = "光源点检类别:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 31);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 12);
            this.label3.TabIndex = 30;
            this.label3.Text = "相机列表:";
            // 
            // cbx_defectionCategory
            // 
            this.cbx_defectionCategory.FormattingEnabled = true;
            this.cbx_defectionCategory.Location = new System.Drawing.Point(86, 5);
            this.cbx_defectionCategory.Name = "cbx_defectionCategory";
            this.cbx_defectionCategory.Size = new System.Drawing.Size(92, 20);
            this.cbx_defectionCategory.TabIndex = 24;
            this.cbx_defectionCategory.SelectedIndexChanged += new System.EventHandler(this.cbx_defectionCategory_SelectedIndexChanged);
            // 
            // cbx_cameras
            // 
            this.cbx_cameras.FormattingEnabled = true;
            this.cbx_cameras.Location = new System.Drawing.Point(86, 28);
            this.cbx_cameras.Name = "cbx_cameras";
            this.cbx_cameras.Size = new System.Drawing.Size(92, 20);
            this.cbx_cameras.TabIndex = 29;
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(5, 56);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(75, 23);
            this.btn_add.TabIndex = 27;
            this.btn_add.Text = "添加";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // textBox_Gray
            // 
            this.textBox_Gray.Location = new System.Drawing.Point(312, 8);
            this.textBox_Gray.Name = "textBox_Gray";
            this.textBox_Gray.Size = new System.Drawing.Size(75, 21);
            this.textBox_Gray.TabIndex = 5;
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(86, 56);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(75, 23);
            this.btn_delete.TabIndex = 28;
            this.btn_delete.Text = "删除";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(223, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 12);
            this.label1.TabIndex = 4;
            this.label1.Text = "当前计算灰阶:";
            // 
            // button_SaveData
            // 
            this.button_SaveData.Location = new System.Drawing.Point(387, 41);
            this.button_SaveData.Name = "button_SaveData";
            this.button_SaveData.Size = new System.Drawing.Size(75, 36);
            this.button_SaveData.TabIndex = 3;
            this.button_SaveData.Text = "保存数据";
            this.button_SaveData.UseVisualStyleBackColor = true;
            this.button_SaveData.Click += new System.EventHandler(this.Button_SaveData_Click);
            // 
            // button_RecordGray
            // 
            this.button_RecordGray.Location = new System.Drawing.Point(470, 40);
            this.button_RecordGray.Name = "button_RecordGray";
            this.button_RecordGray.Size = new System.Drawing.Size(75, 37);
            this.button_RecordGray.TabIndex = 6;
            this.button_RecordGray.Text = "记录灰阶";
            this.button_RecordGray.UseVisualStyleBackColor = true;
            this.button_RecordGray.Click += new System.EventHandler(this.Button_RecordGray_Click);
            // 
            // button_LoadData
            // 
            this.button_LoadData.Location = new System.Drawing.Point(223, 40);
            this.button_LoadData.Name = "button_LoadData";
            this.button_LoadData.Size = new System.Drawing.Size(75, 37);
            this.button_LoadData.TabIndex = 1;
            this.button_LoadData.Text = "加载数据";
            this.button_LoadData.UseVisualStyleBackColor = true;
            this.button_LoadData.Click += new System.EventHandler(this.Button_LoadData_Click);
            // 
            // button_Cal
            // 
            this.button_Cal.Location = new System.Drawing.Point(306, 40);
            this.button_Cal.Name = "button_Cal";
            this.button_Cal.Size = new System.Drawing.Size(75, 37);
            this.button_Cal.TabIndex = 0;
            this.button_Cal.Text = "计算灰阶";
            this.button_Cal.UseVisualStyleBackColor = true;
            this.button_Cal.Click += new System.EventHandler(this.Button_Cal_Click);
            // 
            // dtgv_InspectLight
            // 
            this.dtgv_InspectLight.AllowUserToAddRows = false;
            this.dtgv_InspectLight.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_InspectLight.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_isCheck,
            this.col_name,
            this.col_lightUpValueSet,
            this.col_lightIndex,
            this.col_lightName,
            this.col_standardValue,
            this.col_range,
            this.col_imageChannel,
            this.col_lightType,
            this.col_lightColor});
            this.dtgv_InspectLight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_InspectLight.Location = new System.Drawing.Point(0, 0);
            this.dtgv_InspectLight.Name = "dtgv_InspectLight";
            this.dtgv_InspectLight.RowHeadersVisible = false;
            this.dtgv_InspectLight.RowTemplate.Height = 23;
            this.dtgv_InspectLight.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgv_InspectLight.Size = new System.Drawing.Size(772, 487);
            this.dtgv_InspectLight.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column_Index,
            this.Column_Time,
            this.Column_Machine,
            this.Column_LightIndex,
            this.Column_LightType,
            this.Column_LightColor,
            this.Column_LightValue,
            this.Column_Position,
            this.Column_LightName,
            this.Column_StandardData,
            this.Column_ControlRange,
            this.Column_Gray,
            this.Column_ErrorValue,
            this.Column_Result});
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Top;
            this.dataGridView1.Location = new System.Drawing.Point(3, 3);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 23;
            this.dataGridView1.Size = new System.Drawing.Size(778, 250);
            this.dataGridView1.TabIndex = 0;
            // 
            // Column_Index
            // 
            this.Column_Index.DataPropertyName = "Index";
            this.Column_Index.HeaderText = "编号";
            this.Column_Index.Name = "Column_Index";
            // 
            // Column_Time
            // 
            this.Column_Time.DataPropertyName = "DataTime";
            this.Column_Time.HeaderText = "时间";
            this.Column_Time.Name = "Column_Time";
            // 
            // Column_Machine
            // 
            this.Column_Machine.DataPropertyName = "MichineID";
            this.Column_Machine.HeaderText = "机台号";
            this.Column_Machine.Name = "Column_Machine";
            // 
            // Column_LightIndex
            // 
            this.Column_LightIndex.DataPropertyName = "LightIndex";
            this.Column_LightIndex.HeaderText = "光源编号";
            this.Column_LightIndex.Name = "Column_LightIndex";
            // 
            // Column_LightType
            // 
            this.Column_LightType.DataPropertyName = "LightType";
            this.Column_LightType.HeaderText = "光源种类";
            this.Column_LightType.Name = "Column_LightType";
            // 
            // Column_LightColor
            // 
            this.Column_LightColor.DataPropertyName = "LightColor";
            this.Column_LightColor.HeaderText = "光源颜色";
            this.Column_LightColor.Name = "Column_LightColor";
            // 
            // Column_LightValue
            // 
            this.Column_LightValue.DataPropertyName = "LightValue";
            this.Column_LightValue.HeaderText = "光源强度";
            this.Column_LightValue.Name = "Column_LightValue";
            // 
            // Column_Position
            // 
            this.Column_Position.DataPropertyName = "PositonIndex";
            this.Column_Position.HeaderText = "位置";
            this.Column_Position.Name = "Column_Position";
            // 
            // Column_LightName
            // 
            this.Column_LightName.DataPropertyName = "LightName";
            this.Column_LightName.HeaderText = "光源名称";
            this.Column_LightName.Name = "Column_LightName";
            // 
            // Column_StandardData
            // 
            this.Column_StandardData.DataPropertyName = "StandardData";
            this.Column_StandardData.HeaderText = "标准值";
            this.Column_StandardData.Name = "Column_StandardData";
            // 
            // Column_ControlRange
            // 
            this.Column_ControlRange.DataPropertyName = "ControlRange";
            this.Column_ControlRange.HeaderText = "标准值范围";
            this.Column_ControlRange.Name = "Column_ControlRange";
            // 
            // Column_Gray
            // 
            this.Column_Gray.DataPropertyName = "GrayValue";
            this.Column_Gray.HeaderText = "检测值";
            this.Column_Gray.Name = "Column_Gray";
            // 
            // Column_ErrorValue
            // 
            this.Column_ErrorValue.DataPropertyName = "ErrorRange";
            this.Column_ErrorValue.HeaderText = "误差值";
            this.Column_ErrorValue.Name = "Column_ErrorValue";
            // 
            // Column_Result
            // 
            this.Column_Result.DataPropertyName = "Result";
            this.Column_Result.HeaderText = "检测结果";
            this.Column_Result.Name = "Column_Result";
            // 
            // button_setPath
            // 
            this.button_setPath.Location = new System.Drawing.Point(551, 136);
            this.button_setPath.Name = "button_setPath";
            this.button_setPath.Size = new System.Drawing.Size(38, 23);
            this.button_setPath.TabIndex = 12;
            this.button_setPath.Text = "设置";
            this.button_setPath.UseVisualStyleBackColor = true;
            this.button_setPath.Click += new System.EventHandler(this.button_setPath_Click);
            // 
            // textBox_savePath
            // 
            this.textBox_savePath.Location = new System.Drawing.Point(459, 138);
            this.textBox_savePath.Name = "textBox_savePath";
            this.textBox_savePath.Size = new System.Drawing.Size(86, 21);
            this.textBox_savePath.TabIndex = 11;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(457, 123);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(107, 12);
            this.label12.TabIndex = 10;
            this.label12.Text = "监控数据保存路径:";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(512, 98);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(86, 21);
            this.numericUpDown1.TabIndex = 9;
            this.numericUpDown1.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(465, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "次数：";
            // 
            // button_Monitor
            // 
            this.button_Monitor.Location = new System.Drawing.Point(459, 165);
            this.button_Monitor.Name = "button_Monitor";
            this.button_Monitor.Size = new System.Drawing.Size(86, 51);
            this.button_Monitor.TabIndex = 8;
            this.button_Monitor.Text = "一键监控";
            this.button_Monitor.UseVisualStyleBackColor = true;
            this.button_Monitor.Click += new System.EventHandler(this.Button_Monitor_Click);
            // 
            // formMove1
            // 
            this.formMove1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formMove1.Location = new System.Drawing.Point(0, 0);
            this.formMove1.Name = "formMove1";
            this.formMove1.Size = new System.Drawing.Size(307, 616);
            this.formMove1.TabIndex = 0;
            this.formMove1.Load += new System.EventHandler(this.formMove1_Load);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tabControl1);
            this.splitContainer1.Size = new System.Drawing.Size(1715, 890);
            this.splitContainer1.SplitterDistance = 919;
            this.splitContainer1.TabIndex = 2;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.splitContainer5);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.splitContainer4);
            this.splitContainer2.Size = new System.Drawing.Size(919, 890);
            this.splitContainer2.SplitterDistance = 307;
            this.splitContainer2.TabIndex = 4;
            // 
            // splitContainer5
            // 
            this.splitContainer5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer5.Location = new System.Drawing.Point(0, 0);
            this.splitContainer5.Name = "splitContainer5";
            this.splitContainer5.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer5.Panel1
            // 
            this.splitContainer5.Panel1.Controls.Add(this.formMove1);
            this.splitContainer5.Size = new System.Drawing.Size(307, 890);
            this.splitContainer5.SplitterDistance = 616;
            this.splitContainer5.TabIndex = 1;
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.Location = new System.Drawing.Point(0, 0);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.hWindow_DispImg);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.btn_moveTo);
            this.splitContainer4.Panel2.Controls.Add(this.btn_imageSnap);
            this.splitContainer4.Panel2.Controls.Add(this.btn_setPositioon);
            this.splitContainer4.Panel2.Controls.Add(this.button_setPath);
            this.splitContainer4.Panel2.Controls.Add(this.button_Monitor);
            this.splitContainer4.Panel2.Controls.Add(this.label2);
            this.splitContainer4.Panel2.Controls.Add(this.textBox_savePath);
            this.splitContainer4.Panel2.Controls.Add(this.numericUpDown1);
            this.splitContainer4.Panel2.Controls.Add(this.label12);
            this.splitContainer4.Size = new System.Drawing.Size(608, 890);
            this.splitContainer4.SplitterDistance = 638;
            this.splitContainer4.TabIndex = 4;
            // 
            // btn_moveTo
            // 
            this.btn_moveTo.Location = new System.Drawing.Point(14, 12);
            this.btn_moveTo.Name = "btn_moveTo";
            this.btn_moveTo.Size = new System.Drawing.Size(123, 51);
            this.btn_moveTo.TabIndex = 15;
            this.btn_moveTo.Text = "移动至拍摄坐标";
            this.btn_moveTo.UseVisualStyleBackColor = true;
            this.btn_moveTo.Click += new System.EventHandler(this.btn_moveTo_Click);
            // 
            // btn_imageSnap
            // 
            this.btn_imageSnap.Location = new System.Drawing.Point(14, 173);
            this.btn_imageSnap.Name = "btn_imageSnap";
            this.btn_imageSnap.Size = new System.Drawing.Size(123, 51);
            this.btn_imageSnap.TabIndex = 14;
            this.btn_imageSnap.Text = "连续取图";
            this.btn_imageSnap.UseVisualStyleBackColor = true;
            this.btn_imageSnap.Click += new System.EventHandler(this.btn_imageSnap_Click);
            // 
            // btn_setPositioon
            // 
            this.btn_setPositioon.Location = new System.Drawing.Point(14, 78);
            this.btn_setPositioon.Name = "btn_setPositioon";
            this.btn_setPositioon.Size = new System.Drawing.Size(123, 51);
            this.btn_setPositioon.TabIndex = 13;
            this.btn_setPositioon.Text = "设置为拍摄坐标";
            this.btn_setPositioon.UseVisualStyleBackColor = true;
            this.btn_setPositioon.Click += new System.EventHandler(this.btn_setPositioon_Click);
            // 
            // col_isCheck
            // 
            this.col_isCheck.DataPropertyName = "IsCheck";
            this.col_isCheck.FalseValue = "false";
            this.col_isCheck.HeaderText = "检测";
            this.col_isCheck.Name = "col_isCheck";
            this.col_isCheck.Width = 50;
            // 
            // col_name
            // 
            this.col_name.DataPropertyName = "LightShowName";
            this.col_name.HeaderText = "名称";
            this.col_name.Name = "col_name";
            // 
            // col_lightUpValueSet
            // 
            this.col_lightUpValueSet.DataPropertyName = "LightUpValueSet";
            this.col_lightUpValueSet.HeaderText = "光源触发强度";
            this.col_lightUpValueSet.Name = "col_lightUpValueSet";
            // 
            // col_lightIndex
            // 
            this.col_lightIndex.DataPropertyName = "LightIndex";
            this.col_lightIndex.HeaderText = "光源索引";
            this.col_lightIndex.Name = "col_lightIndex";
            this.col_lightIndex.Width = 80;
            // 
            // col_lightName
            // 
            this.col_lightName.DataPropertyName = "LightName";
            this.col_lightName.HeaderText = "光源名称";
            this.col_lightName.Name = "col_lightName";
            // 
            // col_standardValue
            // 
            this.col_standardValue.DataPropertyName = "StandardData";
            this.col_standardValue.HeaderText = "标准值";
            this.col_standardValue.Name = "col_standardValue";
            this.col_standardValue.Width = 80;
            // 
            // col_range
            // 
            this.col_range.DataPropertyName = "ControlRange";
            this.col_range.HeaderText = "标准范围";
            this.col_range.Name = "col_range";
            this.col_range.Width = 80;
            // 
            // col_imageChannel
            // 
            this.col_imageChannel.DataPropertyName = "ImageChannelType";
            this.col_imageChannel.HeaderText = "图像通道";
            this.col_imageChannel.Name = "col_imageChannel";
            // 
            // col_lightType
            // 
            this.col_lightType.DataPropertyName = "LightType";
            this.col_lightType.HeaderText = "光源类型";
            this.col_lightType.Name = "col_lightType";
            // 
            // col_lightColor
            // 
            this.col_lightColor.DataPropertyName = "LightColor";
            this.col_lightColor.HeaderText = "光源颜色";
            this.col_lightColor.Name = "col_lightColor";
            // 
            // FormImageGrayMonitor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1715, 890);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormImageGrayMonitor";
            this.Text = "FormImageGrayMonitor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormImageGrayMonitor_FormClosing);
         
            this.Load += new System.EventHandler(this.FormImageGrayMonitor_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel1.PerformLayout();
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_InspectLight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.splitContainer5.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).EndInit();
            this.splitContainer5.ResumeLayout(false);
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel2.ResumeLayout(false);
            this.splitContainer4.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private ViewWindow.HWindow_Final hWindow_DispImg;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private MotionCard.FormMove formMove1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button_RecordGray;
        private System.Windows.Forms.TextBox textBox_Gray;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_SaveData;
        private System.Windows.Forms.Button button_LoadData;
        private System.Windows.Forms.Button button_Cal;
        private System.Windows.Forms.Button button_Monitor;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.TextBox textBox_savePath;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button button_setPath;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_Index;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_Time;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_Machine;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_LightIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_LightType;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_LightColor;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_LightValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_Position;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_LightName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_StandardData;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_ControlRange;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_Gray;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_ErrorValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_Result;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cbx_defectionCategory;
        private System.Windows.Forms.DataGridView dtgv_InspectLight;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbx_cameras;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.Button btn_imageSnap;
        private System.Windows.Forms.Button btn_setPositioon;
        private System.Windows.Forms.Button btn_moveTo;
        private System.Windows.Forms.SplitContainer splitContainer5;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_isCheck;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_lightUpValueSet;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_lightIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_lightName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_standardValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_range;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_imageChannel;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_lightType;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_lightColor;
    }
}