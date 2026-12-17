namespace MotionCard
{
    partial class FormMove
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMove));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.FowardMove = new System.Windows.Forms.Button();
            this.BackMove = new System.Windows.Forms.Button();
            this.LeftMove = new System.Windows.Forms.Button();
            this.RightMove = new System.Windows.Forms.Button();
            this.MoveDistancenumericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.MoveDis5 = new System.Windows.Forms.Button();
            this.MoveDis4 = new System.Windows.Forms.Button();
            this.MoveDis3 = new System.Windows.Forms.Button();
            this.MoveDis2 = new System.Windows.Forms.Button();
            this.MoveDis1 = new System.Windows.Forms.Button();
            this.numericUpDown_Speed = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.MoveZDis3 = new System.Windows.Forms.Button();
            this.MoveZDis2 = new System.Windows.Forms.Button();
            this.MoveZDis1 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.UpMove = new System.Windows.Forms.Button();
            this.DownMove = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.MoveQDis3 = new System.Windows.Forms.Button();
            this.MoveQDis2 = new System.Windows.Forms.Button();
            this.MoveQDis1 = new System.Windows.Forms.Button();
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label_Axis = new System.Windows.Forms.Label();
            this.btn_resetDif = new System.Windows.Forms.Button();
            this.btn_getLocal = new System.Windows.Forms.Button();
            this.lbl_zAxisDif = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lbl_aAxisDif = new System.Windows.Forms.Label();
            this.label_AOffset = new System.Windows.Forms.Label();
            this.label_AxisText = new System.Windows.Forms.Label();
            this.label_XOffset = new System.Windows.Forms.Label();
            this.lbl_rAxisDif = new System.Windows.Forms.Label();
            this.label_YOffset = new System.Windows.Forms.Label();
            this.lbl_cAxisDif = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.gbx_focusValue = new System.Windows.Forms.GroupBox();
            this.btn_setCurFocus = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.MoveDistancenumericUpDown1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Speed)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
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
            this.imageList1.Images.SetKeyName(4, "Left.png");
            this.imageList1.Images.SetKeyName(5, "Right.png");
            // 
            // FowardMove
            // 
            this.FowardMove.FlatAppearance.BorderSize = 0;
            this.FowardMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FowardMove.ImageIndex = 3;
            this.FowardMove.ImageList = this.imageList1;
            this.FowardMove.Location = new System.Drawing.Point(73, 50);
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
            this.BackMove.Location = new System.Drawing.Point(73, 147);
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
            this.LeftMove.Location = new System.Drawing.Point(25, 100);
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
            this.RightMove.Location = new System.Drawing.Point(126, 100);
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
            this.MoveDistancenumericUpDown1.Location = new System.Drawing.Point(52, 192);
            this.MoveDistancenumericUpDown1.Margin = new System.Windows.Forms.Padding(4);
            this.MoveDistancenumericUpDown1.Maximum = new decimal(new int[] {
            200000,
            0,
            0,
            0});
            this.MoveDistancenumericUpDown1.Name = "MoveDistancenumericUpDown1";
            this.MoveDistancenumericUpDown1.Size = new System.Drawing.Size(89, 28);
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
            this.label1.Size = new System.Drawing.Size(275, 23);
            this.label1.TabIndex = 24;
            this.label1.Text = "平台运动控制";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.MoveDis5);
            this.panel1.Controls.Add(this.MoveDis4);
            this.panel1.Controls.Add(this.MoveDis3);
            this.panel1.Controls.Add(this.MoveDis2);
            this.panel1.Controls.Add(this.MoveDis1);
            this.panel1.Controls.Add(this.numericUpDown_Speed);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.MoveDistancenumericUpDown1);
            this.panel1.Controls.Add(this.FowardMove);
            this.panel1.Controls.Add(this.RightMove);
            this.panel1.Controls.Add(this.BackMove);
            this.panel1.Controls.Add(this.LeftMove);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(275, 225);
            this.panel1.TabIndex = 25;
            // 
            // MoveDis5
            // 
            this.MoveDis5.Location = new System.Drawing.Point(169, 151);
            this.MoveDis5.Name = "MoveDis5";
            this.MoveDis5.Size = new System.Drawing.Size(59, 23);
            this.MoveDis5.TabIndex = 32;
            this.MoveDis5.Text = "高档";
            this.MoveDis5.UseVisualStyleBackColor = true;
            this.MoveDis5.Click += new System.EventHandler(this.MoveDis5_Click);
            // 
            // MoveDis4
            // 
            this.MoveDis4.Location = new System.Drawing.Point(169, 125);
            this.MoveDis4.Name = "MoveDis4";
            this.MoveDis4.Size = new System.Drawing.Size(59, 23);
            this.MoveDis4.TabIndex = 31;
            this.MoveDis4.Text = "中高档";
            this.MoveDis4.UseVisualStyleBackColor = true;
            this.MoveDis4.Click += new System.EventHandler(this.MoveDis4_Click);
            // 
            // MoveDis3
            // 
            this.MoveDis3.Location = new System.Drawing.Point(169, 96);
            this.MoveDis3.Name = "MoveDis3";
            this.MoveDis3.Size = new System.Drawing.Size(59, 23);
            this.MoveDis3.TabIndex = 30;
            this.MoveDis3.Text = "中档";
            this.MoveDis3.UseVisualStyleBackColor = true;
            this.MoveDis3.Click += new System.EventHandler(this.MoveDis3_Click);
            // 
            // MoveDis2
            // 
            this.MoveDis2.Location = new System.Drawing.Point(169, 67);
            this.MoveDis2.Name = "MoveDis2";
            this.MoveDis2.Size = new System.Drawing.Size(59, 23);
            this.MoveDis2.TabIndex = 29;
            this.MoveDis2.Text = "中低档";
            this.MoveDis2.UseVisualStyleBackColor = true;
            this.MoveDis2.Click += new System.EventHandler(this.MoveDis2_Click);
            // 
            // MoveDis1
            // 
            this.MoveDis1.Location = new System.Drawing.Point(169, 38);
            this.MoveDis1.Name = "MoveDis1";
            this.MoveDis1.Size = new System.Drawing.Size(59, 23);
            this.MoveDis1.TabIndex = 28;
            this.MoveDis1.Text = "低档";
            this.MoveDis1.UseVisualStyleBackColor = true;
            this.MoveDis1.Click += new System.EventHandler(this.MoveDis1_Click);
            // 
            // numericUpDown_Speed
            // 
            this.numericUpDown_Speed.Location = new System.Drawing.Point(76, 27);
            this.numericUpDown_Speed.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDown_Speed.Name = "numericUpDown_Speed";
            this.numericUpDown_Speed.Size = new System.Drawing.Size(49, 25);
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
            this.label7.Location = new System.Drawing.Point(3, 29);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 15);
            this.label7.TabIndex = 26;
            this.label7.Text = "速度(mm/s)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(87, 112);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 18);
            this.label4.TabIndex = 25;
            this.label4.Text = "um";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.MoveZDis3);
            this.panel2.Controls.Add(this.MoveZDis2);
            this.panel2.Controls.Add(this.MoveZDis1);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.numericUpDown1);
            this.panel2.Controls.Add(this.UpMove);
            this.panel2.Controls.Add(this.DownMove);
            this.panel2.Location = new System.Drawing.Point(3, 232);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(109, 148);
            this.panel2.TabIndex = 26;
            // 
            // MoveZDis3
            // 
            this.MoveZDis3.Location = new System.Drawing.Point(49, 92);
            this.MoveZDis3.Name = "MoveZDis3";
            this.MoveZDis3.Size = new System.Drawing.Size(50, 23);
            this.MoveZDis3.TabIndex = 33;
            this.MoveZDis3.Text = "中档";
            this.MoveZDis3.UseVisualStyleBackColor = true;
            this.MoveZDis3.Click += new System.EventHandler(this.MoveZDis3_Click);
            // 
            // MoveZDis2
            // 
            this.MoveZDis2.Location = new System.Drawing.Point(49, 63);
            this.MoveZDis2.Name = "MoveZDis2";
            this.MoveZDis2.Size = new System.Drawing.Size(50, 23);
            this.MoveZDis2.TabIndex = 32;
            this.MoveZDis2.Text = "中低档";
            this.MoveZDis2.UseVisualStyleBackColor = true;
            this.MoveZDis2.Click += new System.EventHandler(this.MoveZDis2_Click);
            // 
            // MoveZDis1
            // 
            this.MoveZDis1.Location = new System.Drawing.Point(49, 34);
            this.MoveZDis1.Name = "MoveZDis1";
            this.MoveZDis1.Size = new System.Drawing.Size(50, 23);
            this.MoveZDis1.TabIndex = 31;
            this.MoveZDis1.Text = "低档";
            this.MoveZDis1.UseVisualStyleBackColor = true;
            this.MoveZDis1.Click += new System.EventHandler(this.MoveZDis1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(11, 61);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 18);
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
            this.label2.Size = new System.Drawing.Size(109, 23);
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
            this.numericUpDown1.Size = new System.Drawing.Size(90, 28);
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
            this.UpMove.Location = new System.Drawing.Point(0, 25);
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
            this.DownMove.Location = new System.Drawing.Point(0, 73);
            this.DownMove.Margin = new System.Windows.Forms.Padding(4);
            this.DownMove.Name = "DownMove";
            this.DownMove.Size = new System.Drawing.Size(42, 40);
            this.DownMove.TabIndex = 17;
            this.DownMove.UseVisualStyleBackColor = true;
            this.DownMove.Click += new System.EventHandler(this.DownMove_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.MoveQDis3);
            this.panel3.Controls.Add(this.MoveQDis2);
            this.panel3.Controls.Add(this.MoveQDis1);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.ClockwiseRotate);
            this.panel3.Controls.Add(this.ContraRotate);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.numericUpDown2);
            this.panel3.Location = new System.Drawing.Point(120, 232);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(150, 148);
            this.panel3.TabIndex = 27;
            // 
            // MoveQDis3
            // 
            this.MoveQDis3.Location = new System.Drawing.Point(90, 92);
            this.MoveQDis3.Name = "MoveQDis3";
            this.MoveQDis3.Size = new System.Drawing.Size(55, 23);
            this.MoveQDis3.TabIndex = 33;
            this.MoveQDis3.Text = "中档";
            this.MoveQDis3.UseVisualStyleBackColor = true;
            this.MoveQDis3.Click += new System.EventHandler(this.MoveQDis3_Click);
            // 
            // MoveQDis2
            // 
            this.MoveQDis2.Location = new System.Drawing.Point(90, 63);
            this.MoveQDis2.Name = "MoveQDis2";
            this.MoveQDis2.Size = new System.Drawing.Size(55, 23);
            this.MoveQDis2.TabIndex = 32;
            this.MoveQDis2.Text = "中低档";
            this.MoveQDis2.UseVisualStyleBackColor = true;
            this.MoveQDis2.Click += new System.EventHandler(this.MoveQDis2_Click);
            // 
            // MoveQDis1
            // 
            this.MoveQDis1.Location = new System.Drawing.Point(90, 34);
            this.MoveQDis1.Name = "MoveQDis1";
            this.MoveQDis1.Size = new System.Drawing.Size(55, 23);
            this.MoveQDis1.TabIndex = 31;
            this.MoveQDis1.Text = "低档";
            this.MoveQDis1.UseVisualStyleBackColor = true;
            this.MoveQDis1.Click += new System.EventHandler(this.MoveQDis1_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(32, 77);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(26, 18);
            this.label6.TabIndex = 27;
            this.label6.Text = "um";
            // 
            // ClockwiseRotate
            // 
            this.ClockwiseRotate.FlatAppearance.BorderSize = 0;
            this.ClockwiseRotate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ClockwiseRotate.ImageIndex = 5;
            this.ClockwiseRotate.ImageList = this.imageList1;
            this.ClockwiseRotate.Location = new System.Drawing.Point(45, 33);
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
            this.ContraRotate.ImageIndex = 4;
            this.ContraRotate.ImageList = this.imageList1;
            this.ContraRotate.Location = new System.Drawing.Point(3, 33);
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
            this.label3.Size = new System.Drawing.Size(150, 23);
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
            this.numericUpDown2.Size = new System.Drawing.Size(96, 28);
            this.numericUpDown2.TabIndex = 23;
            this.numericUpDown2.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // OpenVacuum
            // 
            this.OpenVacuum.Location = new System.Drawing.Point(0, 480);
            this.OpenVacuum.Name = "OpenVacuum";
            this.OpenVacuum.Size = new System.Drawing.Size(77, 24);
            this.OpenVacuum.TabIndex = 26;
            this.OpenVacuum.Text = "开真空";
            this.OpenVacuum.UseVisualStyleBackColor = true;
            this.OpenVacuum.Click += new System.EventHandler(this.OpenVacuum_Click);
            // 
            // CloseVacuum
            // 
            this.CloseVacuum.Location = new System.Drawing.Point(83, 480);
            this.CloseVacuum.Name = "CloseVacuum";
            this.CloseVacuum.Size = new System.Drawing.Size(82, 24);
            this.CloseVacuum.TabIndex = 27;
            this.CloseVacuum.Text = "关真空";
            this.CloseVacuum.UseVisualStyleBackColor = true;
            this.CloseVacuum.Click += new System.EventHandler(this.CloseVacuum_Click);
            // 
            // MoveToPutPosition
            // 
            this.MoveToPutPosition.Location = new System.Drawing.Point(1, 45);
            this.MoveToPutPosition.Name = "MoveToPutPosition";
            this.MoveToPutPosition.Size = new System.Drawing.Size(77, 24);
            this.MoveToPutPosition.TabIndex = 28;
            this.MoveToPutPosition.Text = "上料位";
            this.MoveToPutPosition.UseVisualStyleBackColor = true;
            this.MoveToPutPosition.Click += new System.EventHandler(this.MoveToPutPosition_Click);
            // 
            // MoveToFocusPosition
            // 
            this.MoveToFocusPosition.Location = new System.Drawing.Point(3, 16);
            this.MoveToFocusPosition.Name = "MoveToFocusPosition";
            this.MoveToFocusPosition.Size = new System.Drawing.Size(158, 24);
            this.MoveToFocusPosition.TabIndex = 29;
            this.MoveToFocusPosition.Text = "聚焦位";
            this.MoveToFocusPosition.UseVisualStyleBackColor = true;
            this.MoveToFocusPosition.Click += new System.EventHandler(this.MoveToFocusPosition_Click);
            // 
            // MoveRotatePosition
            // 
            this.MoveRotatePosition.Location = new System.Drawing.Point(78, 45);
            this.MoveRotatePosition.Name = "MoveRotatePosition";
            this.MoveRotatePosition.Size = new System.Drawing.Size(82, 24);
            this.MoveRotatePosition.TabIndex = 30;
            this.MoveRotatePosition.Text = "拍照位";
            this.MoveRotatePosition.UseVisualStyleBackColor = true;
            this.MoveRotatePosition.Click += new System.EventHandler(this.MoveRotatePosition_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel1);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox2.Location = new System.Drawing.Point(0, 658);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(275, 163);
            this.groupBox2.TabIndex = 34;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "位置信息";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.0855F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66.9145F));
            this.tableLayoutPanel1.Controls.Add(this.label_Axis, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_resetDif, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.btn_getLocal, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.lbl_zAxisDif, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label8, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbl_aAxisDif, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.label_AOffset, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label_AxisText, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label_XOffset, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbl_rAxisDif, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label_YOffset, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbl_cAxisDif, 1, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 21);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(269, 139);
            this.tableLayoutPanel1.TabIndex = 32;
            // 
            // label_Axis
            // 
            this.label_Axis.AutoSize = true;
            this.label_Axis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_Axis.Location = new System.Drawing.Point(3, 0);
            this.label_Axis.Name = "label_Axis";
            this.label_Axis.Size = new System.Drawing.Size(83, 19);
            this.label_Axis.TabIndex = 3;
            this.label_Axis.Text = "轴位置::";
            this.label_Axis.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_resetDif
            // 
            this.btn_resetDif.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_resetDif.Location = new System.Drawing.Point(92, 98);
            this.btn_resetDif.Name = "btn_resetDif";
            this.btn_resetDif.Size = new System.Drawing.Size(174, 38);
            this.btn_resetDif.TabIndex = 28;
            this.btn_resetDif.Text = "偏移置空";
            this.btn_resetDif.UseVisualStyleBackColor = true;
            this.btn_resetDif.Click += new System.EventHandler(this.btn_resetDif_Click);
            // 
            // btn_getLocal
            // 
            this.btn_getLocal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_getLocal.Location = new System.Drawing.Point(3, 98);
            this.btn_getLocal.Name = "btn_getLocal";
            this.btn_getLocal.Size = new System.Drawing.Size(83, 38);
            this.btn_getLocal.TabIndex = 29;
            this.btn_getLocal.Text = "设定基准";
            this.btn_getLocal.UseVisualStyleBackColor = true;
            this.btn_getLocal.Click += new System.EventHandler(this.btn_getLocal_Click);
            // 
            // lbl_zAxisDif
            // 
            this.lbl_zAxisDif.AutoSize = true;
            this.lbl_zAxisDif.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_zAxisDif.Location = new System.Drawing.Point(92, 57);
            this.lbl_zAxisDif.Name = "lbl_zAxisDif";
            this.lbl_zAxisDif.Size = new System.Drawing.Size(174, 19);
            this.lbl_zAxisDif.TabIndex = 30;
            this.lbl_zAxisDif.Text = "label_XOffset";
            this.lbl_zAxisDif.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Location = new System.Drawing.Point(3, 57);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(83, 19);
            this.label8.TabIndex = 31;
            this.label8.Text = "Z轴移动量::";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_aAxisDif
            // 
            this.lbl_aAxisDif.AutoSize = true;
            this.lbl_aAxisDif.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_aAxisDif.Location = new System.Drawing.Point(92, 76);
            this.lbl_aAxisDif.Name = "lbl_aAxisDif";
            this.lbl_aAxisDif.Size = new System.Drawing.Size(174, 19);
            this.lbl_aAxisDif.TabIndex = 8;
            this.lbl_aAxisDif.Text = "label_XOffset";
            this.lbl_aAxisDif.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_AOffset
            // 
            this.label_AOffset.AutoSize = true;
            this.label_AOffset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_AOffset.Location = new System.Drawing.Point(3, 76);
            this.label_AOffset.Name = "label_AOffset";
            this.label_AOffset.Size = new System.Drawing.Size(83, 19);
            this.label_AOffset.TabIndex = 9;
            this.label_AOffset.Text = "A轴移动量::";
            this.label_AOffset.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_AxisText
            // 
            this.label_AxisText.AutoSize = true;
            this.label_AxisText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_AxisText.Location = new System.Drawing.Point(92, 0);
            this.label_AxisText.Name = "label_AxisText";
            this.label_AxisText.Size = new System.Drawing.Size(174, 19);
            this.label_AxisText.TabIndex = 2;
            this.label_AxisText.Text = "label_Axis";
            this.label_AxisText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_XOffset
            // 
            this.label_XOffset.AutoSize = true;
            this.label_XOffset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_XOffset.Location = new System.Drawing.Point(3, 19);
            this.label_XOffset.Name = "label_XOffset";
            this.label_XOffset.Size = new System.Drawing.Size(83, 19);
            this.label_XOffset.TabIndex = 5;
            this.label_XOffset.Text = "R轴移动量::";
            this.label_XOffset.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_rAxisDif
            // 
            this.lbl_rAxisDif.AutoSize = true;
            this.lbl_rAxisDif.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_rAxisDif.Location = new System.Drawing.Point(92, 19);
            this.lbl_rAxisDif.Name = "lbl_rAxisDif";
            this.lbl_rAxisDif.Size = new System.Drawing.Size(174, 19);
            this.lbl_rAxisDif.TabIndex = 4;
            this.lbl_rAxisDif.Text = "label_XOffset";
            this.lbl_rAxisDif.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_YOffset
            // 
            this.label_YOffset.AutoSize = true;
            this.label_YOffset.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label_YOffset.Location = new System.Drawing.Point(3, 38);
            this.label_YOffset.Name = "label_YOffset";
            this.label_YOffset.Size = new System.Drawing.Size(83, 19);
            this.label_YOffset.TabIndex = 7;
            this.label_YOffset.Text = "C轴移动量::";
            this.label_YOffset.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_cAxisDif
            // 
            this.lbl_cAxisDif.AutoSize = true;
            this.lbl_cAxisDif.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_cAxisDif.Location = new System.Drawing.Point(92, 38);
            this.lbl_cAxisDif.Name = "lbl_cAxisDif";
            this.lbl_cAxisDif.Size = new System.Drawing.Size(174, 19);
            this.lbl_cAxisDif.TabIndex = 6;
            this.lbl_cAxisDif.Text = "label_YOffset";
            this.lbl_cAxisDif.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.MoveToFocusPosition);
            this.groupBox1.Controls.Add(this.MoveToPutPosition);
            this.groupBox1.Controls.Add(this.MoveRotatePosition);
            this.groupBox1.Location = new System.Drawing.Point(3, 510);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(165, 75);
            this.groupBox1.TabIndex = 35;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "移动至";
            // 
            // gbx_focusValue
            // 
            this.gbx_focusValue.Location = new System.Drawing.Point(3, 409);
            this.gbx_focusValue.Name = "gbx_focusValue";
            this.gbx_focusValue.Size = new System.Drawing.Size(161, 67);
            this.gbx_focusValue.TabIndex = 36;
            this.gbx_focusValue.TabStop = false;
            this.gbx_focusValue.Text = "焦点集";
            // 
            // btn_setCurFocus
            // 
            this.btn_setCurFocus.Location = new System.Drawing.Point(3, 382);
            this.btn_setCurFocus.Name = "btn_setCurFocus";
            this.btn_setCurFocus.Size = new System.Drawing.Size(100, 25);
            this.btn_setCurFocus.TabIndex = 37;
            this.btn_setCurFocus.Text = "设置当前项焦距";
            this.btn_setCurFocus.UseVisualStyleBackColor = true;
            this.btn_setCurFocus.Click += new System.EventHandler(this.btn_setCurFocus_Click);
            // 
            // FormMove
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.btn_setCurFocus);
            this.Controls.Add(this.gbx_focusValue);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.CloseVacuum);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.OpenVacuum);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "FormMove";
            this.Size = new System.Drawing.Size(275, 821);
            this.Load += new System.EventHandler(this.FormMove_Load);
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
            this.groupBox1.ResumeLayout(false);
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
        private System.Windows.Forms.NumericUpDown numericUpDown_Speed;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button MoveDis5;
        private System.Windows.Forms.Button MoveDis4;
        private System.Windows.Forms.Button MoveDis3;
        private System.Windows.Forms.Button MoveDis2;
        private System.Windows.Forms.Button MoveDis1;
        private System.Windows.Forms.Button MoveZDis3;
        private System.Windows.Forms.Button MoveZDis2;
        private System.Windows.Forms.Button MoveZDis1;
        private System.Windows.Forms.Button MoveQDis3;
        private System.Windows.Forms.Button MoveQDis2;
        private System.Windows.Forms.Button MoveQDis1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label_AOffset;
        private System.Windows.Forms.Label lbl_aAxisDif;
        private System.Windows.Forms.Label label_YOffset;
        private System.Windows.Forms.Label lbl_cAxisDif;
        private System.Windows.Forms.Label label_XOffset;
        private System.Windows.Forms.Label lbl_rAxisDif;
        private System.Windows.Forms.Label label_Axis;
        private System.Windows.Forms.Label label_AxisText;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox gbx_focusValue;
        private System.Windows.Forms.Button btn_setCurFocus;
        private System.Windows.Forms.Button btn_resetDif;
        private System.Windows.Forms.Button btn_getLocal;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbl_zAxisDif;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
