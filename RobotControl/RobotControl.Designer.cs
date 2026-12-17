namespace MainFlow
{
    partial class RobotControl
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_scanReadyPoint = new System.Windows.Forms.Button();
            this.btn_putReadyPoint = new System.Windows.Forms.Button();
            this.btn_takeReadyPoint = new System.Windows.Forms.Button();
            this.comboBox_robotType = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button_GetWafer = new System.Windows.Forms.Button();
            this.button_PutWafer = new System.Windows.Forms.Button();
            this.comboBox_WaferSize = new System.Windows.Forms.ComboBox();
            this.comboBox_WaferIdx = new System.Windows.Forms.ComboBox();
            this.comboBox_CstIdx = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_Mapping = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button_upClose = new System.Windows.Forms.Button();
            this.button_upOpen = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_enableOff = new System.Windows.Forms.Button();
            this.btn_enableOn = new System.Windows.Forms.Button();
            this.nud_speed = new System.Windows.Forms.NumericUpDown();
            this.btn_home = new System.Windows.Forms.Button();
            this.button_MoveInc = new System.Windows.Forms.Button();
            this.txt_moveDist = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.button_SetSpeed = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.button_JogD = new System.Windows.Forms.Button();
            this.button_JogP = new System.Windows.Forms.Button();
            this.comboBox_axisType = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.button_Stop = new System.Windows.Forms.Button();
            this.button_ClrAlarm = new System.Windows.Forms.Button();
            this.button_Init = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_downClose = new System.Windows.Forms.Button();
            this.btn_downOpen = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btn_moreSet = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btn_moveWorkPoint = new System.Windows.Forms.Button();
            this.cbx_workPoints = new System.Windows.Forms.ComboBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btn_pause = new System.Windows.Forms.Button();
            this.btn_align = new System.Windows.Forms.Button();
            this.btn_alignHome = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_speed)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_align);
            this.groupBox1.Controls.Add(this.btn_scanReadyPoint);
            this.groupBox1.Controls.Add(this.btn_putReadyPoint);
            this.groupBox1.Controls.Add(this.btn_takeReadyPoint);
            this.groupBox1.Controls.Add(this.comboBox_robotType);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.button_GetWafer);
            this.groupBox1.Controls.Add(this.button_PutWafer);
            this.groupBox1.Controls.Add(this.comboBox_WaferSize);
            this.groupBox1.Controls.Add(this.comboBox_WaferIdx);
            this.groupBox1.Controls.Add(this.comboBox_CstIdx);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.btn_Mapping);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(275, 124);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "机械手流程控制";
            // 
            // btn_scanReadyPoint
            // 
            this.btn_scanReadyPoint.Location = new System.Drawing.Point(136, 64);
            this.btn_scanReadyPoint.Name = "btn_scanReadyPoint";
            this.btn_scanReadyPoint.Size = new System.Drawing.Size(77, 27);
            this.btn_scanReadyPoint.TabIndex = 27;
            this.btn_scanReadyPoint.Text = "扫描准备位";
            this.btn_scanReadyPoint.UseVisualStyleBackColor = true;
            // 
            // btn_putReadyPoint
            // 
            this.btn_putReadyPoint.Location = new System.Drawing.Point(4, 92);
            this.btn_putReadyPoint.Name = "btn_putReadyPoint";
            this.btn_putReadyPoint.Size = new System.Drawing.Size(77, 27);
            this.btn_putReadyPoint.TabIndex = 11;
            this.btn_putReadyPoint.Text = "放料准备位";
            this.btn_putReadyPoint.UseVisualStyleBackColor = true;
            // 
            // btn_takeReadyPoint
            // 
            this.btn_takeReadyPoint.Location = new System.Drawing.Point(4, 63);
            this.btn_takeReadyPoint.Name = "btn_takeReadyPoint";
            this.btn_takeReadyPoint.Size = new System.Drawing.Size(77, 27);
            this.btn_takeReadyPoint.TabIndex = 10;
            this.btn_takeReadyPoint.Text = "取料准备位";
            this.btn_takeReadyPoint.UseVisualStyleBackColor = true;
            this.btn_takeReadyPoint.Click += new System.EventHandler(this.btn_readyPoint_Click);
            // 
            // comboBox_robotType
            // 
            this.comboBox_robotType.FormattingEnabled = true;
            this.comboBox_robotType.Items.AddRange(new object[] {
            "1",
            "2"});
            this.comboBox_robotType.Location = new System.Drawing.Point(196, 38);
            this.comboBox_robotType.Name = "comboBox_robotType";
            this.comboBox_robotType.Size = new System.Drawing.Size(60, 20);
            this.comboBox_robotType.TabIndex = 9;
            this.comboBox_robotType.SelectedIndexChanged += new System.EventHandler(this.comboBox_ArmNo_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(137, 41);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 12);
            this.label4.TabIndex = 8;
            this.label4.Text = "手臂类型:";
            // 
            // button_GetWafer
            // 
            this.button_GetWafer.Location = new System.Drawing.Point(87, 63);
            this.button_GetWafer.Name = "button_GetWafer";
            this.button_GetWafer.Size = new System.Drawing.Size(43, 27);
            this.button_GetWafer.TabIndex = 7;
            this.button_GetWafer.Text = "取片";
            this.button_GetWafer.UseVisualStyleBackColor = true;
            this.button_GetWafer.Click += new System.EventHandler(this.button_GetWafer_Click);
            // 
            // button_PutWafer
            // 
            this.button_PutWafer.Location = new System.Drawing.Point(87, 92);
            this.button_PutWafer.Name = "button_PutWafer";
            this.button_PutWafer.Size = new System.Drawing.Size(43, 27);
            this.button_PutWafer.TabIndex = 6;
            this.button_PutWafer.Text = "放片";
            this.button_PutWafer.UseVisualStyleBackColor = true;
            this.button_PutWafer.Click += new System.EventHandler(this.button_PutWafer_Click);
            // 
            // comboBox_WaferSize
            // 
            this.comboBox_WaferSize.AutoCompleteCustomSource.AddRange(new string[] {
            "4",
            "6"});
            this.comboBox_WaferSize.FormattingEnabled = true;
            this.comboBox_WaferSize.Items.AddRange(new object[] {
            "4",
            "6"});
            this.comboBox_WaferSize.Location = new System.Drawing.Point(196, 14);
            this.comboBox_WaferSize.Name = "comboBox_WaferSize";
            this.comboBox_WaferSize.Size = new System.Drawing.Size(59, 20);
            this.comboBox_WaferSize.TabIndex = 5;
            this.comboBox_WaferSize.Text = "4";
            // 
            // comboBox_WaferIdx
            // 
            this.comboBox_WaferIdx.FormattingEnabled = true;
            this.comboBox_WaferIdx.Items.AddRange(new object[] {
            "-1",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25"});
            this.comboBox_WaferIdx.Location = new System.Drawing.Point(65, 37);
            this.comboBox_WaferIdx.Name = "comboBox_WaferIdx";
            this.comboBox_WaferIdx.Size = new System.Drawing.Size(59, 20);
            this.comboBox_WaferIdx.TabIndex = 4;
            this.comboBox_WaferIdx.Text = "1";
            // 
            // comboBox_CstIdx
            // 
            this.comboBox_CstIdx.FormattingEnabled = true;
            this.comboBox_CstIdx.Items.AddRange(new object[] {
            "Null",
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "寻边器",
            "载台"});
            this.comboBox_CstIdx.Location = new System.Drawing.Point(65, 16);
            this.comboBox_CstIdx.Name = "comboBox_CstIdx";
            this.comboBox_CstIdx.Size = new System.Drawing.Size(59, 20);
            this.comboBox_CstIdx.TabIndex = 3;
            this.comboBox_CstIdx.Text = "1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 41);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "料层:";
            // 
            // btn_Mapping
            // 
            this.btn_Mapping.Location = new System.Drawing.Point(219, 64);
            this.btn_Mapping.Name = "btn_Mapping";
            this.btn_Mapping.Size = new System.Drawing.Size(43, 27);
            this.btn_Mapping.TabIndex = 22;
            this.btn_Mapping.Text = "扫描";
            this.btn_Mapping.UseVisualStyleBackColor = true;
            this.btn_Mapping.Click += new System.EventHandler(this.button_Mapping_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(137, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "晶片大小:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "料框:";
            // 
            // button_upClose
            // 
            this.button_upClose.Location = new System.Drawing.Point(125, 15);
            this.button_upClose.Name = "button_upClose";
            this.button_upClose.Size = new System.Drawing.Size(60, 24);
            this.button_upClose.TabIndex = 11;
            this.button_upClose.Text = "关闭";
            this.button_upClose.UseVisualStyleBackColor = true;
            this.button_upClose.Click += new System.EventHandler(this.button_upClose_Click);
            // 
            // button_upOpen
            // 
            this.button_upOpen.Location = new System.Drawing.Point(62, 15);
            this.button_upOpen.Name = "button_upOpen";
            this.button_upOpen.Size = new System.Drawing.Size(60, 24);
            this.button_upOpen.TabIndex = 10;
            this.button_upOpen.Text = "打开";
            this.button_upOpen.UseVisualStyleBackColor = true;
            this.button_upOpen.Click += new System.EventHandler(this.button_upOpen_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_enableOff);
            this.groupBox2.Controls.Add(this.btn_enableOn);
            this.groupBox2.Controls.Add(this.nud_speed);
            this.groupBox2.Controls.Add(this.btn_home);
            this.groupBox2.Controls.Add(this.button_MoveInc);
            this.groupBox2.Controls.Add(this.txt_moveDist);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.button_SetSpeed);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.button_JogD);
            this.groupBox2.Controls.Add(this.button_JogP);
            this.groupBox2.Controls.Add(this.comboBox_axisType);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new System.Drawing.Point(0, 203);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(275, 103);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "单项控制";
            // 
            // btn_enableOff
            // 
            this.btn_enableOff.Location = new System.Drawing.Point(187, 47);
            this.btn_enableOff.Name = "btn_enableOff";
            this.btn_enableOff.Size = new System.Drawing.Size(82, 23);
            this.btn_enableOff.TabIndex = 30;
            this.btn_enableOff.Text = "使能OFF";
            this.btn_enableOff.UseVisualStyleBackColor = true;
            this.btn_enableOff.Click += new System.EventHandler(this.btn_enableOff_Click);
            // 
            // btn_enableOn
            // 
            this.btn_enableOn.Location = new System.Drawing.Point(187, 20);
            this.btn_enableOn.Name = "btn_enableOn";
            this.btn_enableOn.Size = new System.Drawing.Size(82, 23);
            this.btn_enableOn.TabIndex = 29;
            this.btn_enableOn.Text = "使能ON";
            this.btn_enableOn.UseVisualStyleBackColor = true;
            this.btn_enableOn.Click += new System.EventHandler(this.btn_enableOn_Click);
            // 
            // nud_speed
            // 
            this.nud_speed.Location = new System.Drawing.Point(50, 73);
            this.nud_speed.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nud_speed.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nud_speed.Name = "nud_speed";
            this.nud_speed.Size = new System.Drawing.Size(52, 21);
            this.nud_speed.TabIndex = 27;
            this.nud_speed.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // btn_home
            // 
            this.btn_home.Location = new System.Drawing.Point(187, 73);
            this.btn_home.Name = "btn_home";
            this.btn_home.Size = new System.Drawing.Size(82, 22);
            this.btn_home.TabIndex = 28;
            this.btn_home.Text = "回零";
            this.btn_home.UseVisualStyleBackColor = true;
            this.btn_home.Click += new System.EventHandler(this.btn_home_Click);
            // 
            // button_MoveInc
            // 
            this.button_MoveInc.Location = new System.Drawing.Point(104, 47);
            this.button_MoveInc.Name = "button_MoveInc";
            this.button_MoveInc.Size = new System.Drawing.Size(83, 23);
            this.button_MoveInc.TabIndex = 21;
            this.button_MoveInc.Text = "相对运动";
            this.button_MoveInc.UseVisualStyleBackColor = true;
            this.button_MoveInc.Click += new System.EventHandler(this.button_MoveInc_Click);
            // 
            // txt_moveDist
            // 
            this.txt_moveDist.Location = new System.Drawing.Point(50, 47);
            this.txt_moveDist.Name = "txt_moveDist";
            this.txt_moveDist.Size = new System.Drawing.Size(52, 21);
            this.txt_moveDist.TabIndex = 20;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(0, 50);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 12);
            this.label7.TabIndex = 19;
            this.label7.Text = "位移量:";
            // 
            // button_SetSpeed
            // 
            this.button_SetSpeed.Location = new System.Drawing.Point(104, 73);
            this.button_SetSpeed.Name = "button_SetSpeed";
            this.button_SetSpeed.Size = new System.Drawing.Size(83, 23);
            this.button_SetSpeed.TabIndex = 18;
            this.button_SetSpeed.Text = "设定速度";
            this.button_SetSpeed.UseVisualStyleBackColor = true;
            this.button_SetSpeed.Click += new System.EventHandler(this.button_SetSpeed_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(0, 78);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 12);
            this.label6.TabIndex = 16;
            this.label6.Text = "Speed:";
            // 
            // button_JogD
            // 
            this.button_JogD.Location = new System.Drawing.Point(147, 20);
            this.button_JogD.Name = "button_JogD";
            this.button_JogD.Size = new System.Drawing.Size(40, 23);
            this.button_JogD.TabIndex = 15;
            this.button_JogD.Text = "Jog-";
            this.button_JogD.UseVisualStyleBackColor = true;
            this.button_JogD.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button_JogD_MouseDown);
            this.button_JogD.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button_JogD_MouseUp);
            // 
            // button_JogP
            // 
            this.button_JogP.Location = new System.Drawing.Point(104, 20);
            this.button_JogP.Name = "button_JogP";
            this.button_JogP.Size = new System.Drawing.Size(40, 23);
            this.button_JogP.TabIndex = 14;
            this.button_JogP.Text = "Jog+";
            this.button_JogP.UseVisualStyleBackColor = true;
            this.button_JogP.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button_JogP_MouseDown);
            this.button_JogP.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button_JogP_MouseUp);
            // 
            // comboBox_axisType
            // 
            this.comboBox_axisType.FormattingEnabled = true;
            this.comboBox_axisType.Location = new System.Drawing.Point(50, 22);
            this.comboBox_axisType.Name = "comboBox_axisType";
            this.comboBox_axisType.Size = new System.Drawing.Size(52, 20);
            this.comboBox_axisType.TabIndex = 13;
            this.comboBox_axisType.SelectedIndexChanged += new System.EventHandler(this.comboBox_AxisNo_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 12);
            this.label5.TabIndex = 12;
            this.label5.Text = "AxisNo:";
            // 
            // button_Stop
            // 
            this.button_Stop.Location = new System.Drawing.Point(83, 17);
            this.button_Stop.Name = "button_Stop";
            this.button_Stop.Size = new System.Drawing.Size(65, 25);
            this.button_Stop.TabIndex = 25;
            this.button_Stop.Text = "停止";
            this.button_Stop.UseVisualStyleBackColor = true;
            this.button_Stop.Click += new System.EventHandler(this.button_Stop_Click);
            // 
            // button_ClrAlarm
            // 
            this.button_ClrAlarm.Location = new System.Drawing.Point(83, 50);
            this.button_ClrAlarm.Name = "button_ClrAlarm";
            this.button_ClrAlarm.Size = new System.Drawing.Size(65, 24);
            this.button_ClrAlarm.TabIndex = 24;
            this.button_ClrAlarm.Text = "清除报警";
            this.button_ClrAlarm.UseVisualStyleBackColor = true;
            this.button_ClrAlarm.Click += new System.EventHandler(this.button_ClrAlarm_Click);
            // 
            // button_Init
            // 
            this.button_Init.Location = new System.Drawing.Point(12, 50);
            this.button_Init.Name = "button_Init";
            this.button_Init.Size = new System.Drawing.Size(65, 23);
            this.button_Init.TabIndex = 23;
            this.button_Init.Text = "初始化";
            this.button_Init.UseVisualStyleBackColor = true;
            this.button_Init.Click += new System.EventHandler(this.button_Init_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btn_downClose);
            this.groupBox3.Controls.Add(this.btn_downOpen);
            this.groupBox3.Controls.Add(this.button_upClose);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.button_upOpen);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Location = new System.Drawing.Point(3, 366);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(188, 71);
            this.groupBox3.TabIndex = 5;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "气缸控制";
            // 
            // btn_downClose
            // 
            this.btn_downClose.Location = new System.Drawing.Point(125, 42);
            this.btn_downClose.Name = "btn_downClose";
            this.btn_downClose.Size = new System.Drawing.Size(60, 24);
            this.btn_downClose.TabIndex = 13;
            this.btn_downClose.Text = "关闭";
            this.btn_downClose.UseVisualStyleBackColor = true;
            this.btn_downClose.Click += new System.EventHandler(this.btn_downClose_Click);
            // 
            // btn_downOpen
            // 
            this.btn_downOpen.Location = new System.Drawing.Point(63, 42);
            this.btn_downOpen.Name = "btn_downOpen";
            this.btn_downOpen.Size = new System.Drawing.Size(60, 24);
            this.btn_downOpen.TabIndex = 12;
            this.btn_downOpen.Text = "打开";
            this.btn_downOpen.UseVisualStyleBackColor = true;
            this.btn_downOpen.Click += new System.EventHandler(this.btn_downOpen_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(7, 48);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 12);
            this.label9.TabIndex = 1;
            this.label9.Text = "下手臂:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(7, 21);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(47, 12);
            this.label8.TabIndex = 0;
            this.label8.Text = "上手臂:";
            // 
            // btn_moreSet
            // 
            this.btn_moreSet.Location = new System.Drawing.Point(194, 366);
            this.btn_moreSet.Name = "btn_moreSet";
            this.btn_moreSet.Size = new System.Drawing.Size(73, 71);
            this.btn_moreSet.TabIndex = 6;
            this.btn_moreSet.Text = "更多设置";
            this.btn_moreSet.UseVisualStyleBackColor = true;
            this.btn_moreSet.Click += new System.EventHandler(this.btn_moreSet_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btn_moveWorkPoint);
            this.groupBox4.Controls.Add(this.cbx_workPoints);
            this.groupBox4.Location = new System.Drawing.Point(0, 313);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(275, 50);
            this.groupBox4.TabIndex = 27;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "工位点运动";
            // 
            // btn_moveWorkPoint
            // 
            this.btn_moveWorkPoint.Location = new System.Drawing.Point(9, 17);
            this.btn_moveWorkPoint.Name = "btn_moveWorkPoint";
            this.btn_moveWorkPoint.Size = new System.Drawing.Size(93, 28);
            this.btn_moveWorkPoint.TabIndex = 1;
            this.btn_moveWorkPoint.Text = "移动至该点位";
            this.btn_moveWorkPoint.UseVisualStyleBackColor = true;
            this.btn_moveWorkPoint.Click += new System.EventHandler(this.btn_moveWorkPoint_Click);
            // 
            // cbx_workPoints
            // 
            this.cbx_workPoints.Font = new System.Drawing.Font("宋体", 15F);
            this.cbx_workPoints.FormattingEnabled = true;
            this.cbx_workPoints.Location = new System.Drawing.Point(108, 18);
            this.cbx_workPoints.Name = "cbx_workPoints";
            this.cbx_workPoints.Size = new System.Drawing.Size(161, 28);
            this.cbx_workPoints.TabIndex = 0;
            this.cbx_workPoints.SelectedIndexChanged += new System.EventHandler(this.cbx_workPoints_SelectedIndexChanged);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.btn_alignHome);
            this.groupBox5.Controls.Add(this.btn_pause);
            this.groupBox5.Controls.Add(this.button_ClrAlarm);
            this.groupBox5.Controls.Add(this.button_Init);
            this.groupBox5.Controls.Add(this.button_Stop);
            this.groupBox5.Location = new System.Drawing.Point(4, 125);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(271, 76);
            this.groupBox5.TabIndex = 29;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "机器手控制";
            // 
            // btn_pause
            // 
            this.btn_pause.Location = new System.Drawing.Point(12, 17);
            this.btn_pause.Name = "btn_pause";
            this.btn_pause.Size = new System.Drawing.Size(65, 25);
            this.btn_pause.TabIndex = 26;
            this.btn_pause.Text = "暂停";
            this.btn_pause.UseVisualStyleBackColor = true;
            this.btn_pause.Click += new System.EventHandler(this.btn_pause_Click);
            // 
            // btn_align
            // 
            this.btn_align.Location = new System.Drawing.Point(136, 92);
            this.btn_align.Name = "btn_align";
            this.btn_align.Size = new System.Drawing.Size(77, 27);
            this.btn_align.TabIndex = 28;
            this.btn_align.Text = "寻边";
            this.btn_align.UseVisualStyleBackColor = true;
            this.btn_align.Click += new System.EventHandler(this.Brtn_align_Click);
            // 
            // btn_alignHome
            // 
            this.btn_alignHome.Location = new System.Drawing.Point(154, 18);
            this.btn_alignHome.Name = "btn_alignHome";
            this.btn_alignHome.Size = new System.Drawing.Size(82, 22);
            this.btn_alignHome.TabIndex = 29;
            this.btn_alignHome.Text = "寻边器回零";
            this.btn_alignHome.UseVisualStyleBackColor = true;
            this.btn_alignHome.Click += new System.EventHandler(this.Btn_alignHome_Click);
            // 
            // RobotControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.btn_moreSet);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "RobotControl";
            this.Size = new System.Drawing.Size(275, 445);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_speed)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button_upClose;
        private System.Windows.Forms.Button button_upOpen;
        private System.Windows.Forms.ComboBox comboBox_robotType;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button_GetWafer;
        private System.Windows.Forms.Button button_PutWafer;
        private System.Windows.Forms.ComboBox comboBox_WaferSize;
        private System.Windows.Forms.ComboBox comboBox_WaferIdx;
        private System.Windows.Forms.ComboBox comboBox_CstIdx;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button_SetSpeed;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button_JogD;
        private System.Windows.Forms.Button button_JogP;
        private System.Windows.Forms.ComboBox comboBox_axisType;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button_MoveInc;
        private System.Windows.Forms.TextBox txt_moveDist;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btn_Mapping;
        private System.Windows.Forms.Button button_Stop;
        private System.Windows.Forms.Button button_ClrAlarm;
        private System.Windows.Forms.Button button_Init;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn_downClose;
        private System.Windows.Forms.Button btn_downOpen;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown nud_speed;
        private System.Windows.Forms.Button btn_moreSet;
        private System.Windows.Forms.Button btn_home;
        private System.Windows.Forms.Button btn_takeReadyPoint;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btn_moveWorkPoint;
        private System.Windows.Forms.ComboBox cbx_workPoints;
        private System.Windows.Forms.Button btn_enableOff;
        private System.Windows.Forms.Button btn_enableOn;
        private System.Windows.Forms.Button btn_putReadyPoint;
        private System.Windows.Forms.Button btn_scanReadyPoint;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btn_pause;
        private System.Windows.Forms.Button btn_align;
        private System.Windows.Forms.Button btn_alignHome;
    }
}
