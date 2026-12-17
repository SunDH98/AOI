namespace D_AOISystem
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
            this.cbx_baseOnImage = new System.Windows.Forms.CheckBox();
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
            this.button_ZPos = new System.Windows.Forms.Button();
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
            ((System.ComponentModel.ISupportInitialize)(this.MoveDistancenumericUpDown1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_Speed)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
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
            this.FowardMove.Location = new System.Drawing.Point(55, 27);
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
            this.BackMove.Location = new System.Drawing.Point(55, 125);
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
            this.LeftMove.Location = new System.Drawing.Point(7, 78);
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
            this.RightMove.Location = new System.Drawing.Point(100, 78);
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
            this.MoveDistancenumericUpDown1.Location = new System.Drawing.Point(11, 174);
            this.MoveDistancenumericUpDown1.Margin = new System.Windows.Forms.Padding(4);
            this.MoveDistancenumericUpDown1.Maximum = new decimal(new int[] {
            200000,
            0,
            0,
            0});
            this.MoveDistancenumericUpDown1.Name = "MoveDistancenumericUpDown1";
            this.MoveDistancenumericUpDown1.Size = new System.Drawing.Size(131, 24);
            this.MoveDistancenumericUpDown1.TabIndex = 23;
            this.MoveDistancenumericUpDown1.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.MoveDistancenumericUpDown1.ValueChanged += new System.EventHandler(this.MoveDistancenumericUpDown1_ValueChanged);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(312, 23);
            this.label1.TabIndex = 24;
            this.label1.Text = "平台运动控制";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbx_baseOnImage);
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
            this.panel1.Size = new System.Drawing.Size(312, 202);
            this.panel1.TabIndex = 25;
            // 
            // cbx_baseOnImage
            // 
            this.cbx_baseOnImage.AutoSize = true;
            this.cbx_baseOnImage.Location = new System.Drawing.Point(153, 83);
            this.cbx_baseOnImage.Name = "cbx_baseOnImage";
            this.cbx_baseOnImage.Size = new System.Drawing.Size(72, 16);
            this.cbx_baseOnImage.TabIndex = 33;
            this.cbx_baseOnImage.Text = "载台基准";
            this.cbx_baseOnImage.UseVisualStyleBackColor = true;
            this.cbx_baseOnImage.CheckedChanged += new System.EventHandler(this.cbx_baseOnImage_CheckedChanged);
            // 
            // MoveDis5
            // 
            this.MoveDis5.Location = new System.Drawing.Point(237, 173);
            this.MoveDis5.Name = "MoveDis5";
            this.MoveDis5.Size = new System.Drawing.Size(41, 23);
            this.MoveDis5.TabIndex = 32;
            this.MoveDis5.Text = "高档";
            this.MoveDis5.UseVisualStyleBackColor = true;
            this.MoveDis5.Click += new System.EventHandler(this.MoveDis5_Click);
            // 
            // MoveDis4
            // 
            this.MoveDis4.Location = new System.Drawing.Point(237, 144);
            this.MoveDis4.Name = "MoveDis4";
            this.MoveDis4.Size = new System.Drawing.Size(41, 23);
            this.MoveDis4.TabIndex = 31;
            this.MoveDis4.Text = "中高档";
            this.MoveDis4.UseVisualStyleBackColor = true;
            this.MoveDis4.Click += new System.EventHandler(this.MoveDis4_Click);
            // 
            // MoveDis3
            // 
            this.MoveDis3.Location = new System.Drawing.Point(237, 115);
            this.MoveDis3.Name = "MoveDis3";
            this.MoveDis3.Size = new System.Drawing.Size(41, 23);
            this.MoveDis3.TabIndex = 30;
            this.MoveDis3.Text = "中档";
            this.MoveDis3.UseVisualStyleBackColor = true;
            this.MoveDis3.Click += new System.EventHandler(this.MoveDis3_Click);
            // 
            // MoveDis2
            // 
            this.MoveDis2.Location = new System.Drawing.Point(237, 86);
            this.MoveDis2.Name = "MoveDis2";
            this.MoveDis2.Size = new System.Drawing.Size(41, 23);
            this.MoveDis2.TabIndex = 29;
            this.MoveDis2.Text = "中低档";
            this.MoveDis2.UseVisualStyleBackColor = true;
            this.MoveDis2.Click += new System.EventHandler(this.MoveDis2_Click);
            // 
            // MoveDis1
            // 
            this.MoveDis1.Location = new System.Drawing.Point(237, 57);
            this.MoveDis1.Name = "MoveDis1";
            this.MoveDis1.Size = new System.Drawing.Size(41, 23);
            this.MoveDis1.TabIndex = 28;
            this.MoveDis1.Text = "低档";
            this.MoveDis1.UseVisualStyleBackColor = true;
            this.MoveDis1.Click += new System.EventHandler(this.MoveDis1_Click);
            // 
            // numericUpDown_Speed
            // 
            this.numericUpDown_Speed.Location = new System.Drawing.Point(152, 56);
            this.numericUpDown_Speed.Maximum = new decimal(new int[] {
            150,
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
            this.label7.Location = new System.Drawing.Point(153, 34);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 12);
            this.label7.TabIndex = 26;
            this.label7.Text = "速度(mm/s)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(69, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(23, 15);
            this.label4.TabIndex = 25;
            this.label4.Text = "um";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.MoveZDis3);
            this.panel2.Controls.Add(this.MoveZDis2);
            this.panel2.Controls.Add(this.MoveZDis1);
            this.panel2.Controls.Add(this.button_ZPos);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.numericUpDown1);
            this.panel2.Controls.Add(this.UpMove);
            this.panel2.Controls.Add(this.DownMove);
            this.panel2.Location = new System.Drawing.Point(3, 206);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(153, 143);
            this.panel2.TabIndex = 26;
            // 
            // MoveZDis3
            // 
            this.MoveZDis3.Location = new System.Drawing.Point(108, 92);
            this.MoveZDis3.Name = "MoveZDis3";
            this.MoveZDis3.Size = new System.Drawing.Size(41, 23);
            this.MoveZDis3.TabIndex = 33;
            this.MoveZDis3.Text = "高档";
            this.MoveZDis3.UseVisualStyleBackColor = true;
            this.MoveZDis3.Click += new System.EventHandler(this.MoveZDis3_Click);
            // 
            // MoveZDis2
            // 
            this.MoveZDis2.Location = new System.Drawing.Point(108, 63);
            this.MoveZDis2.Name = "MoveZDis2";
            this.MoveZDis2.Size = new System.Drawing.Size(41, 23);
            this.MoveZDis2.TabIndex = 32;
            this.MoveZDis2.Text = "中低档";
            this.MoveZDis2.UseVisualStyleBackColor = true;
            this.MoveZDis2.Click += new System.EventHandler(this.MoveZDis2_Click);
            // 
            // MoveZDis1
            // 
            this.MoveZDis1.Location = new System.Drawing.Point(108, 34);
            this.MoveZDis1.Name = "MoveZDis1";
            this.MoveZDis1.Size = new System.Drawing.Size(41, 23);
            this.MoveZDis1.TabIndex = 31;
            this.MoveZDis1.Text = "低档";
            this.MoveZDis1.UseVisualStyleBackColor = true;
            this.MoveZDis1.Click += new System.EventHandler(this.MoveZDis1_Click);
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
            this.label2.Size = new System.Drawing.Size(153, 23);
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
            this.panel3.Controls.Add(this.MoveQDis3);
            this.panel3.Controls.Add(this.MoveQDis2);
            this.panel3.Controls.Add(this.MoveQDis1);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.ClockwiseRotate);
            this.panel3.Controls.Add(this.ContraRotate);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.numericUpDown2);
            this.panel3.Location = new System.Drawing.Point(163, 206);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(144, 143);
            this.panel3.TabIndex = 27;
            // 
            // MoveQDis3
            // 
            this.MoveQDis3.Location = new System.Drawing.Point(103, 92);
            this.MoveQDis3.Name = "MoveQDis3";
            this.MoveQDis3.Size = new System.Drawing.Size(41, 23);
            this.MoveQDis3.TabIndex = 33;
            this.MoveQDis3.Text = "高档";
            this.MoveQDis3.UseVisualStyleBackColor = true;
            this.MoveQDis3.Click += new System.EventHandler(this.MoveQDis3_Click);
            // 
            // MoveQDis2
            // 
            this.MoveQDis2.Location = new System.Drawing.Point(103, 63);
            this.MoveQDis2.Name = "MoveQDis2";
            this.MoveQDis2.Size = new System.Drawing.Size(41, 23);
            this.MoveQDis2.TabIndex = 32;
            this.MoveQDis2.Text = "中低档";
            this.MoveQDis2.UseVisualStyleBackColor = true;
            this.MoveQDis2.Click += new System.EventHandler(this.MoveQDis2_Click);
            // 
            // MoveQDis1
            // 
            this.MoveQDis1.Location = new System.Drawing.Point(103, 34);
            this.MoveQDis1.Name = "MoveQDis1";
            this.MoveQDis1.Size = new System.Drawing.Size(41, 23);
            this.MoveQDis1.TabIndex = 31;
            this.MoveQDis1.Text = "低档";
            this.MoveQDis1.UseVisualStyleBackColor = true;
            this.MoveQDis1.Click += new System.EventHandler(this.MoveQDis1_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(41, 58);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(23, 15);
            this.label6.TabIndex = 27;
            this.label6.Text = "um";
            // 
            // ClockwiseRotate
            // 
            this.ClockwiseRotate.FlatAppearance.BorderSize = 0;
            this.ClockwiseRotate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ClockwiseRotate.ImageIndex = 5;
            this.ClockwiseRotate.ImageList = this.imageList1;
            this.ClockwiseRotate.Location = new System.Drawing.Point(0, 46);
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
            this.ContraRotate.Location = new System.Drawing.Point(60, 46);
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
            this.label3.Size = new System.Drawing.Size(144, 23);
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
            this.MoveToPutPosition.Location = new System.Drawing.Point(9, 439);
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
            this.MoveRotatePosition.Location = new System.Drawing.Point(9, 469);
            this.MoveRotatePosition.Name = "MoveRotatePosition";
            this.MoveRotatePosition.Size = new System.Drawing.Size(114, 24);
            this.MoveRotatePosition.TabIndex = 30;
            this.MoveRotatePosition.Text = "移动到拍照位";
            this.MoveRotatePosition.UseVisualStyleBackColor = true;
            this.MoveRotatePosition.Click += new System.EventHandler(this.MoveRotatePosition_Click);
            // 
            // FormMove
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.MoveRotatePosition);
            this.Controls.Add(this.MoveToFocusPosition);
            this.Controls.Add(this.MoveToPutPosition);
            this.Controls.Add(this.CloseVacuum);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.OpenVacuum);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "FormMove";
            this.Size = new System.Drawing.Size(312, 507);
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
        private System.Windows.Forms.CheckBox cbx_baseOnImage;
    }
}
