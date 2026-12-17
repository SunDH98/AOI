namespace RecipeCreateHelper
{
    partial class FormPlatMove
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
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPlatMove));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.FowardMove = new System.Windows.Forms.Button();
            this.BackMove = new System.Windows.Forms.Button();
            this.LeftMove = new System.Windows.Forms.Button();
            this.RightMove = new System.Windows.Forms.Button();
            this.MoveDistancenumericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.numericUpDown_Speed = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.button_ZPos = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.UpMove = new System.Windows.Forms.Button();
            this.DownMove = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.ClockwiseRotate = new System.Windows.Forms.Button();
            this.ContraRotate = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.OpenVacuum = new System.Windows.Forms.Button();
            this.CloseVacuum = new System.Windows.Forms.Button();
            this.MoveToPutPosition = new System.Windows.Forms.Button();
            this.MoveToFocusPosition = new System.Windows.Forms.Button();
            this.MoveRotatePosition = new System.Windows.Forms.Button();
            this.button_Measure = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label_YOffset = new System.Windows.Forms.Label();
            this.lbl_3AxisLoca = new System.Windows.Forms.Label();
            this.label_XOffset = new System.Windows.Forms.Label();
            this.lbl_2AxisLoca = new System.Windows.Forms.Label();
            this.label_Axis = new System.Windows.Forms.Label();
            this.lbl_0AxisLoca = new System.Windows.Forms.Label();
            this.label_WaferPos = new System.Windows.Forms.Label();
            this.lbl_1AxisLoca = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.MoveDistancenumericUpDown1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Speed)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "down_arrow_128px_1209033_easyicon.net.ico");
            this.imageList1.Images.SetKeyName(1, "left_arrow_128px_1209023_easyicon.net.ico");
            this.imageList1.Images.SetKeyName(2, "right_arrow_128px_1209015_easyicon.net.ico");
            this.imageList1.Images.SetKeyName(3, "up_arrow_128px_1209004_easyicon.net.ico");
            // 
            // FowardMove
            // 
            this.FowardMove.FlatAppearance.BorderSize = 0;
            this.FowardMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FowardMove.ImageIndex = 3;
            this.FowardMove.ImageList = this.imageList1;
            this.FowardMove.Location = new System.Drawing.Point(63, 27);
            this.FowardMove.Margin = new System.Windows.Forms.Padding(4);
            this.FowardMove.Name = "FowardMove";
            this.FowardMove.Size = new System.Drawing.Size(42, 40);
            this.FowardMove.TabIndex = 16;
            this.FowardMove.UseVisualStyleBackColor = true;
            this.FowardMove.Click += new System.EventHandler(this.FowardMove_Click);
            // 
            // BackMove
            // 
            this.BackMove.FlatAppearance.BorderSize = 0;
            this.BackMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BackMove.ImageIndex = 0;
            this.BackMove.ImageList = this.imageList1;
            this.BackMove.Location = new System.Drawing.Point(63, 125);
            this.BackMove.Margin = new System.Windows.Forms.Padding(4);
            this.BackMove.Name = "BackMove";
            this.BackMove.Size = new System.Drawing.Size(42, 40);
            this.BackMove.TabIndex = 17;
            this.BackMove.UseVisualStyleBackColor = true;
            this.BackMove.Click += new System.EventHandler(this.BackMove_Click);
            // 
            // LeftMove
            // 
            this.LeftMove.FlatAppearance.BorderSize = 0;
            this.LeftMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LeftMove.ImageIndex = 1;
            this.LeftMove.ImageList = this.imageList1;
            this.LeftMove.Location = new System.Drawing.Point(15, 78);
            this.LeftMove.Margin = new System.Windows.Forms.Padding(4);
            this.LeftMove.Name = "LeftMove";
            this.LeftMove.Size = new System.Drawing.Size(42, 40);
            this.LeftMove.TabIndex = 18;
            this.LeftMove.UseVisualStyleBackColor = true;
            this.LeftMove.Click += new System.EventHandler(this.LeftMove_Click);
            // 
            // RightMove
            // 
            this.RightMove.FlatAppearance.BorderSize = 0;
            this.RightMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RightMove.ImageIndex = 2;
            this.RightMove.ImageList = this.imageList1;
            this.RightMove.Location = new System.Drawing.Point(108, 78);
            this.RightMove.Margin = new System.Windows.Forms.Padding(4);
            this.RightMove.Name = "RightMove";
            this.RightMove.Size = new System.Drawing.Size(42, 40);
            this.RightMove.TabIndex = 19;
            this.RightMove.UseVisualStyleBackColor = true;
            this.RightMove.Click += new System.EventHandler(this.RightMove_Click);
            // 
            // MoveDistancenumericUpDown1
            // 
            this.MoveDistancenumericUpDown1.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.MoveDistancenumericUpDown1.Location = new System.Drawing.Point(4, 175);
            this.MoveDistancenumericUpDown1.Margin = new System.Windows.Forms.Padding(4);
            this.MoveDistancenumericUpDown1.Maximum = new decimal(new int[] {
            200000,
            0,
            0,
            0});
            this.MoveDistancenumericUpDown1.Name = "MoveDistancenumericUpDown1";
            this.MoveDistancenumericUpDown1.Size = new System.Drawing.Size(85, 24);
            this.MoveDistancenumericUpDown1.TabIndex = 23;
            this.MoveDistancenumericUpDown1.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(237, 23);
            this.label1.TabIndex = 24;
            this.label1.Text = "平台运动控制";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.numericUpDown_Speed);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.MoveDistancenumericUpDown1);
            this.panel1.Controls.Add(this.FowardMove);
            this.panel1.Controls.Add(this.RightMove);
            this.panel1.Controls.Add(this.BackMove);
            this.panel1.Controls.Add(this.LeftMove);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(237, 202);
            this.panel1.TabIndex = 25;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(3, 153);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(53, 12);
            this.label8.TabIndex = 28;
            this.label8.Text = "距离(um)";
            // 
            // numericUpDown_Speed
            // 
            this.numericUpDown_Speed.Location = new System.Drawing.Point(105, 175);
            this.numericUpDown_Speed.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDown_Speed.Name = "numericUpDown_Speed";
            this.numericUpDown_Speed.Size = new System.Drawing.Size(72, 21);
            this.numericUpDown_Speed.TabIndex = 27;
            this.numericUpDown_Speed.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(106, 153);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 12);
            this.label7.TabIndex = 26;
            this.label7.Text = "速度(mm/s)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(77, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(23, 15);
            this.label4.TabIndex = 25;
            this.label4.Text = "um";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.button_ZPos);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.numericUpDown1);
            this.panel2.Controls.Add(this.UpMove);
            this.panel2.Controls.Add(this.DownMove);
            this.panel2.Location = new System.Drawing.Point(3, 206);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(120, 143);
            this.panel2.TabIndex = 26;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(59, 30);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(48, 37);
            this.button1.TabIndex = 28;
            this.button1.Text = "量测焦点";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button_ZPos
            // 
            this.button_ZPos.Location = new System.Drawing.Point(59, 73);
            this.button_ZPos.Name = "button_ZPos";
            this.button_ZPos.Size = new System.Drawing.Size(48, 37);
            this.button_ZPos.TabIndex = 27;
            this.button_ZPos.Text = "检测焦点";
            this.button_ZPos.UseVisualStyleBackColor = true;
            this.button_ZPos.Click += new System.EventHandler(this.button_ZPos_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(21, 61);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(23, 15);
            this.label5.TabIndex = 26;
            this.label5.Text = "um";
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.ControlDark;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 23);
            this.label2.TabIndex = 24;
            this.label2.Text = "相机对焦";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numericUpDown1.Location = new System.Drawing.Point(4, 117);
            this.numericUpDown1.Margin = new System.Windows.Forms.Padding(4);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(96, 24);
            this.numericUpDown1.TabIndex = 23;
            this.numericUpDown1.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // UpMove
            // 
            this.UpMove.FlatAppearance.BorderSize = 0;
            this.UpMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.UpMove.ImageIndex = 3;
            this.UpMove.ImageList = this.imageList1;
            this.UpMove.Location = new System.Drawing.Point(10, 25);
            this.UpMove.Margin = new System.Windows.Forms.Padding(4);
            this.UpMove.Name = "UpMove";
            this.UpMove.Size = new System.Drawing.Size(42, 40);
            this.UpMove.TabIndex = 16;
            this.UpMove.UseVisualStyleBackColor = true;
            this.UpMove.Click += new System.EventHandler(this.UpMove_Click);
            // 
            // DownMove
            // 
            this.DownMove.FlatAppearance.BorderSize = 0;
            this.DownMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DownMove.ImageIndex = 0;
            this.DownMove.ImageList = this.imageList1;
            this.DownMove.Location = new System.Drawing.Point(10, 73);
            this.DownMove.Margin = new System.Windows.Forms.Padding(4);
            this.DownMove.Name = "DownMove";
            this.DownMove.Size = new System.Drawing.Size(42, 40);
            this.DownMove.TabIndex = 17;
            this.DownMove.UseVisualStyleBackColor = true;
            this.DownMove.Click += new System.EventHandler(this.DownMove_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.ClockwiseRotate);
            this.panel3.Controls.Add(this.ContraRotate);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.numericUpDown2);
            this.panel3.Location = new System.Drawing.Point(124, 206);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(116, 143);
            this.panel3.TabIndex = 27;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(45, 60);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(23, 15);
            this.label6.TabIndex = 27;
            this.label6.Text = "um";
            // 
            // ClockwiseRotate
            // 
            this.ClockwiseRotate.FlatAppearance.BorderSize = 0;
            this.ClockwiseRotate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ClockwiseRotate.ImageIndex = 2;
            this.ClockwiseRotate.ImageList = this.imageList1;
            this.ClockwiseRotate.Location = new System.Drawing.Point(64, 48);
            this.ClockwiseRotate.Margin = new System.Windows.Forms.Padding(4);
            this.ClockwiseRotate.Name = "ClockwiseRotate";
            this.ClockwiseRotate.Size = new System.Drawing.Size(42, 40);
            this.ClockwiseRotate.TabIndex = 26;
            this.ClockwiseRotate.UseVisualStyleBackColor = true;
            this.ClockwiseRotate.Click += new System.EventHandler(this.ClockwiseRotate_Click);
            // 
            // ContraRotate
            // 
            this.ContraRotate.FlatAppearance.BorderSize = 0;
            this.ContraRotate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ContraRotate.ImageIndex = 1;
            this.ContraRotate.ImageList = this.imageList1;
            this.ContraRotate.Location = new System.Drawing.Point(2, 48);
            this.ContraRotate.Margin = new System.Windows.Forms.Padding(4);
            this.ContraRotate.Name = "ContraRotate";
            this.ContraRotate.Size = new System.Drawing.Size(42, 40);
            this.ContraRotate.TabIndex = 25;
            this.ContraRotate.UseVisualStyleBackColor = true;
            this.ContraRotate.Click += new System.EventHandler(this.ContraRotate_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.SystemColors.ControlDark;
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 23);
            this.label3.TabIndex = 24;
            this.label3.Text = "转盘";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numericUpDown2.Location = new System.Drawing.Point(6, 117);
            this.numericUpDown2.Margin = new System.Windows.Forms.Padding(4);
            this.numericUpDown2.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(96, 24);
            this.numericUpDown2.TabIndex = 23;
            this.numericUpDown2.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // OpenVacuum
            // 
            this.OpenVacuum.Location = new System.Drawing.Point(6, 355);
            this.OpenVacuum.Name = "OpenVacuum";
            this.OpenVacuum.Size = new System.Drawing.Size(59, 24);
            this.OpenVacuum.TabIndex = 26;
            this.OpenVacuum.Text = "开真空";
            this.OpenVacuum.UseVisualStyleBackColor = true;
            this.OpenVacuum.Click += new System.EventHandler(this.OpenVacuum_Click);
            // 
            // CloseVacuum
            // 
            this.CloseVacuum.Location = new System.Drawing.Point(71, 355);
            this.CloseVacuum.Name = "CloseVacuum";
            this.CloseVacuum.Size = new System.Drawing.Size(59, 24);
            this.CloseVacuum.TabIndex = 27;
            this.CloseVacuum.Text = "关真空";
            this.CloseVacuum.UseVisualStyleBackColor = true;
            this.CloseVacuum.Click += new System.EventHandler(this.CloseVacuum_Click);
            // 
            // MoveToPutPosition
            // 
            this.MoveToPutPosition.Location = new System.Drawing.Point(9, 415);
            this.MoveToPutPosition.Name = "MoveToPutPosition";
            this.MoveToPutPosition.Size = new System.Drawing.Size(114, 24);
            this.MoveToPutPosition.TabIndex = 28;
            this.MoveToPutPosition.Text = "移动到上料位";
            this.MoveToPutPosition.UseVisualStyleBackColor = true;
            this.MoveToPutPosition.Click += new System.EventHandler(this.MoveToPutPosition_Click);
            // 
            // MoveToFocusPosition
            // 
            this.MoveToFocusPosition.Location = new System.Drawing.Point(9, 385);
            this.MoveToFocusPosition.Name = "MoveToFocusPosition";
            this.MoveToFocusPosition.Size = new System.Drawing.Size(114, 24);
            this.MoveToFocusPosition.TabIndex = 29;
            this.MoveToFocusPosition.Text = "移动到检测聚焦位";
            this.MoveToFocusPosition.UseVisualStyleBackColor = true;
            this.MoveToFocusPosition.Click += new System.EventHandler(this.MoveToFocusPosition_Click);
            // 
            // MoveRotatePosition
            // 
            this.MoveRotatePosition.Location = new System.Drawing.Point(124, 415);
            this.MoveRotatePosition.Name = "MoveRotatePosition";
            this.MoveRotatePosition.Size = new System.Drawing.Size(113, 24);
            this.MoveRotatePosition.TabIndex = 30;
            this.MoveRotatePosition.Text = "移动到拍照位";
            this.MoveRotatePosition.UseVisualStyleBackColor = true;
            this.MoveRotatePosition.Click += new System.EventHandler(this.MoveRotatePosition_Click);
            // 
            // button_Measure
            // 
            this.button_Measure.Location = new System.Drawing.Point(124, 385);
            this.button_Measure.Name = "button_Measure";
            this.button_Measure.Size = new System.Drawing.Size(114, 24);
            this.button_Measure.TabIndex = 33;
            this.button_Measure.Text = "移动到量测聚焦位";
            this.button_Measure.UseVisualStyleBackColor = true;
            this.button_Measure.Click += new System.EventHandler(this.button_Measure_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel1);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox2.Location = new System.Drawing.Point(0, 461);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(240, 152);
            this.groupBox2.TabIndex = 34;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "位置信息";
            // 
            // label_YOffset
            // 
            this.label_YOffset.AutoSize = true;
            this.label_YOffset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_YOffset.Location = new System.Drawing.Point(3, 99);
            this.label_YOffset.Name = "label_YOffset";
            this.label_YOffset.Size = new System.Drawing.Size(87, 33);
            this.label_YOffset.TabIndex = 7;
            this.label_YOffset.Text = "R轴(3)位置::";
            this.label_YOffset.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_3AxisLoca
            // 
            this.lbl_3AxisLoca.AutoSize = true;
            this.lbl_3AxisLoca.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_3AxisLoca.Location = new System.Drawing.Point(96, 99);
            this.lbl_3AxisLoca.Name = "lbl_3AxisLoca";
            this.lbl_3AxisLoca.Size = new System.Drawing.Size(135, 33);
            this.lbl_3AxisLoca.TabIndex = 6;
            this.lbl_3AxisLoca.Text = "null";
            this.lbl_3AxisLoca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_XOffset
            // 
            this.label_XOffset.AutoSize = true;
            this.label_XOffset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_XOffset.Location = new System.Drawing.Point(3, 66);
            this.label_XOffset.Name = "label_XOffset";
            this.label_XOffset.Size = new System.Drawing.Size(87, 33);
            this.label_XOffset.TabIndex = 5;
            this.label_XOffset.Text = "Z轴(2)位置::";
            this.label_XOffset.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_2AxisLoca
            // 
            this.lbl_2AxisLoca.AutoSize = true;
            this.lbl_2AxisLoca.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_2AxisLoca.Location = new System.Drawing.Point(96, 66);
            this.lbl_2AxisLoca.Name = "lbl_2AxisLoca";
            this.lbl_2AxisLoca.Size = new System.Drawing.Size(135, 33);
            this.lbl_2AxisLoca.TabIndex = 4;
            this.lbl_2AxisLoca.Text = "null";
            this.lbl_2AxisLoca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Axis
            // 
            this.label_Axis.AutoSize = true;
            this.label_Axis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Axis.Location = new System.Drawing.Point(3, 0);
            this.label_Axis.Name = "label_Axis";
            this.label_Axis.Size = new System.Drawing.Size(87, 33);
            this.label_Axis.TabIndex = 3;
            this.label_Axis.Text = "X轴(0)位置::";
            this.label_Axis.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_0AxisLoca
            // 
            this.lbl_0AxisLoca.AutoSize = true;
            this.lbl_0AxisLoca.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_0AxisLoca.Location = new System.Drawing.Point(96, 0);
            this.lbl_0AxisLoca.Name = "lbl_0AxisLoca";
            this.lbl_0AxisLoca.Size = new System.Drawing.Size(135, 33);
            this.lbl_0AxisLoca.TabIndex = 2;
            this.lbl_0AxisLoca.Text = "null";
            this.lbl_0AxisLoca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_WaferPos
            // 
            this.label_WaferPos.AutoSize = true;
            this.label_WaferPos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_WaferPos.Location = new System.Drawing.Point(3, 33);
            this.label_WaferPos.Name = "label_WaferPos";
            this.label_WaferPos.Size = new System.Drawing.Size(87, 33);
            this.label_WaferPos.TabIndex = 1;
            this.label_WaferPos.Text = "Y轴(1)位置::";
            this.label_WaferPos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_1AxisLoca
            // 
            this.lbl_1AxisLoca.AutoSize = true;
            this.lbl_1AxisLoca.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_1AxisLoca.Location = new System.Drawing.Point(96, 33);
            this.lbl_1AxisLoca.Name = "lbl_1AxisLoca";
            this.lbl_1AxisLoca.Size = new System.Drawing.Size(135, 33);
            this.lbl_1AxisLoca.TabIndex = 0;
            this.lbl_1AxisLoca.Text = "null";
            this.lbl_1AxisLoca.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.Controls.Add(this.label_Axis, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lbl_2AxisLoca, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.label_YOffset, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.label_WaferPos, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbl_1AxisLoca, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbl_0AxisLoca, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label_XOffset, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbl_3AxisLoca, 1, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 17);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(234, 132);
            this.tableLayoutPanel1.TabIndex = 8;
            // 
            // FormPlatMove
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.button_Measure);
            this.Controls.Add(this.MoveRotatePosition);
            this.Controls.Add(this.MoveToFocusPosition);
            this.Controls.Add(this.MoveToPutPosition);
            this.Controls.Add(this.CloseVacuum);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.OpenVacuum);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "FormPlatMove";
            this.Size = new System.Drawing.Size(240, 613);
            ((System.ComponentModel.ISupportInitialize)(this.MoveDistancenumericUpDown1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Speed)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button FowardMove;
        private System.Windows.Forms.Button BackMove;
        private System.Windows.Forms.Button LeftMove;
        private System.Windows.Forms.Button RightMove;
        private System.Windows.Forms.NumericUpDown MoveDistancenumericUpDown1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button UpMove;
        private System.Windows.Forms.Button DownMove;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
        private System.Windows.Forms.Button ClockwiseRotate;
        private System.Windows.Forms.Button ContraRotate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button CloseVacuum;
        private System.Windows.Forms.Button OpenVacuum;
        private System.Windows.Forms.Button MoveToPutPosition;
        private System.Windows.Forms.Button MoveToFocusPosition;
        private System.Windows.Forms.Button MoveRotatePosition;
        private System.Windows.Forms.Button button_ZPos;
        private System.Windows.Forms.NumericUpDown numericUpDown_Speed;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button_Measure;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label_YOffset;
        private System.Windows.Forms.Label lbl_3AxisLoca;
        private System.Windows.Forms.Label label_XOffset;
        private System.Windows.Forms.Label lbl_2AxisLoca;
        private System.Windows.Forms.Label label_Axis;
        private System.Windows.Forms.Label lbl_0AxisLoca;
        private System.Windows.Forms.Label label_WaferPos;
        private System.Windows.Forms.Label lbl_1AxisLoca;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
