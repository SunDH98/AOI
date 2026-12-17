using System.Drawing;
using System.Windows.Forms;

namespace LenAdapterSystem.UI
{
    partial class FormMvotemAdapter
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMvotemAdapter));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDisConnect = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.cbx_bund = new System.Windows.Forms.ComboBox();
            this.cbx_com = new System.Windows.Forms.ComboBox();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tslbl_connectState = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
            this.tslbl_curPosition = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripSplitButton2 = new System.Windows.Forms.ToolStripSplitButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.Pos_Frou = new System.Windows.Forms.TextBox();
            this.Pos_Three = new System.Windows.Forms.TextBox();
            this.Pos_Tow = new System.Windows.Forms.TextBox();
            this.Pos_One = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btn_moveAbs = new System.Windows.Forms.Button();
            this.btn_moveRelative = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btn_readMotorParam = new System.Windows.Forms.Button();
            this.btn_setMotorParam = new System.Windows.Forms.Button();
            this.txt_negativeLimit = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_positiveLimit = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_acc = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_speed = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_setPosition = new System.Windows.Forms.Button();
            this.statusStrip2 = new System.Windows.Forms.StatusStrip();
            this.tslbl_motorEnablestate = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslbl_motorState = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslbl_motorNegativeLimit = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslbl_motorPositiveLimit = new System.Windows.Forms.ToolStripStatusLabel();
            this.btn_motorDisable = new System.Windows.Forms.Button();
            this.btn_motorEnable = new System.Windows.Forms.Button();
            this.btn_switchChannel = new System.Windows.Forms.Button();
            this.cbxChannel = new System.Windows.Forms.ComboBox();
            this.btn_reset = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.nud_moveDistance = new System.Windows.Forms.NumericUpDown();
            this.txt_Point = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.statusStrip2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_moveDistance)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnDisConnect);
            this.groupBox1.Controls.Add(this.btnConnect);
            this.groupBox1.Controls.Add(this.cbx_bund);
            this.groupBox1.Controls.Add(this.cbx_com);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(4, 2);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.groupBox1.Size = new System.Drawing.Size(911, 95);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "串口";
            // 
            // btnDisConnect
            // 
            this.btnDisConnect.Location = new System.Drawing.Point(153, 50);
            this.btnDisConnect.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnDisConnect.Name = "btnDisConnect";
            this.btnDisConnect.Size = new System.Drawing.Size(85, 39);
            this.btnDisConnect.TabIndex = 3;
            this.btnDisConnect.Text = "断开";
            this.btnDisConnect.UseVisualStyleBackColor = true;
            this.btnDisConnect.Click += new System.EventHandler(this.btnDisConnect_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(21, 50);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(85, 39);
            this.btnConnect.TabIndex = 2;
            this.btnConnect.Text = "连接";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // cbx_bund
            // 
            this.cbx_bund.FormattingEnabled = true;
            this.cbx_bund.Items.AddRange(new object[] {
            "1200",
            "2400",
            "4800",
            "9600",
            "19200",
            "38400",
            "57600"});
            this.cbx_bund.Location = new System.Drawing.Point(141, 22);
            this.cbx_bund.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.cbx_bund.Name = "cbx_bund";
            this.cbx_bund.Size = new System.Drawing.Size(109, 23);
            this.cbx_bund.TabIndex = 1;
            // 
            // cbx_com
            // 
            this.cbx_com.FormattingEnabled = true;
            this.cbx_com.Location = new System.Drawing.Point(11, 22);
            this.cbx_com.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.cbx_com.Name = "cbx_com";
            this.cbx_com.Size = new System.Drawing.Size(109, 23);
            this.cbx_com.TabIndex = 0;
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslbl_connectState,
            this.toolStripSplitButton1,
            this.tslbl_curPosition,
            this.toolStripSplitButton2});
            this.statusStrip1.Location = new System.Drawing.Point(0, 394);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 16, 0);
            this.statusStrip1.Size = new System.Drawing.Size(919, 26);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // tslbl_connectState
            // 
            this.tslbl_connectState.Name = "tslbl_connectState";
            this.tslbl_connectState.Size = new System.Drawing.Size(69, 20);
            this.tslbl_connectState.Text = "连接状态";
            // 
            // toolStripSplitButton1
            // 
            this.toolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.None;
            this.toolStripSplitButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripSplitButton1.Image")));
            this.toolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSplitButton1.Name = "toolStripSplitButton1";
            this.toolStripSplitButton1.Size = new System.Drawing.Size(19, 24);
            this.toolStripSplitButton1.Text = "toolStripSplitButton1";
            // 
            // tslbl_curPosition
            // 
            this.tslbl_curPosition.Name = "tslbl_curPosition";
            this.tslbl_curPosition.Size = new System.Drawing.Size(73, 20);
            this.tslbl_curPosition.Text = "当前位置:";
            // 
            // toolStripSplitButton2
            // 
            this.toolStripSplitButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.None;
            this.toolStripSplitButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripSplitButton2.Image")));
            this.toolStripSplitButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripSplitButton2.Name = "toolStripSplitButton2";
            this.toolStripSplitButton2.Size = new System.Drawing.Size(19, 24);
            this.toolStripSplitButton2.Text = "toolStripSplitButton2";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Controls.Add(this.btn_readMotorParam);
            this.groupBox2.Controls.Add(this.btn_setMotorParam);
            this.groupBox2.Controls.Add(this.txt_negativeLimit);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txt_positiveLimit);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txt_acc);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txt_speed);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.btn_setPosition);
            this.groupBox2.Controls.Add(this.statusStrip2);
            this.groupBox2.Controls.Add(this.btn_motorDisable);
            this.groupBox2.Controls.Add(this.btn_motorEnable);
            this.groupBox2.Controls.Add(this.btn_switchChannel);
            this.groupBox2.Controls.Add(this.cbxChannel);
            this.groupBox2.Controls.Add(this.btn_reset);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(4, 101);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.groupBox2.Size = new System.Drawing.Size(911, 291);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "功能";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.Pos_Frou);
            this.groupBox4.Controls.Add(this.Pos_Three);
            this.groupBox4.Controls.Add(this.Pos_Tow);
            this.groupBox4.Controls.Add(this.Pos_One);
            this.groupBox4.Controls.Add(this.button1);
            this.groupBox4.Controls.Add(this.btn_moveAbs);
            this.groupBox4.Controls.Add(this.btn_moveRelative);
            this.groupBox4.Controls.Add(this.textBox1);
            this.groupBox4.Controls.Add(this.textBox2);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Location = new System.Drawing.Point(4, 124);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.groupBox4.Size = new System.Drawing.Size(643, 111);
            this.groupBox4.TabIndex = 20;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "运动控制";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(505, 72);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(38, 15);
            this.label12.TabIndex = 26;
            this.label12.Text = "轴3:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(355, 72);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(38, 15);
            this.label11.TabIndex = 25;
            this.label11.Text = "轴3:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(505, 26);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(38, 15);
            this.label10.TabIndex = 24;
            this.label10.Text = "轴2:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(355, 26);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(38, 15);
            this.label9.TabIndex = 23;
            this.label9.Text = "轴1:";
            // 
            // Pos_Frou
            // 
            this.Pos_Frou.Location = new System.Drawing.Point(552, 69);
            this.Pos_Frou.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.Pos_Frou.Name = "Pos_Frou";
            this.Pos_Frou.Size = new System.Drawing.Size(81, 25);
            this.Pos_Frou.TabIndex = 22;
            // 
            // Pos_Three
            // 
            this.Pos_Three.Location = new System.Drawing.Point(393, 69);
            this.Pos_Three.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.Pos_Three.Name = "Pos_Three";
            this.Pos_Three.Size = new System.Drawing.Size(81, 25);
            this.Pos_Three.TabIndex = 21;
            // 
            // Pos_Tow
            // 
            this.Pos_Tow.Location = new System.Drawing.Point(552, 22);
            this.Pos_Tow.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.Pos_Tow.Name = "Pos_Tow";
            this.Pos_Tow.Size = new System.Drawing.Size(81, 25);
            this.Pos_Tow.TabIndex = 20;
            // 
            // Pos_One
            // 
            this.Pos_One.Location = new System.Drawing.Point(393, 22);
            this.Pos_One.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.Pos_One.Name = "Pos_One";
            this.Pos_One.Size = new System.Drawing.Size(81, 25);
            this.Pos_One.TabIndex = 19;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(277, 18);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(69, 80);
            this.button1.TabIndex = 18;
            this.button1.Text = "获取各孔位置";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_moveAbs
            // 
            this.btn_moveAbs.Location = new System.Drawing.Point(171, 64);
            this.btn_moveAbs.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btn_moveAbs.Name = "btn_moveAbs";
            this.btn_moveAbs.Size = new System.Drawing.Size(99, 34);
            this.btn_moveAbs.TabIndex = 17;
            this.btn_moveAbs.Text = "走绝对位置";
            this.btn_moveAbs.UseVisualStyleBackColor = true;
            this.btn_moveAbs.Click += new System.EventHandler(this.btn_moveRelative_Click);
            // 
            // btn_moveRelative
            // 
            this.btn_moveRelative.Location = new System.Drawing.Point(171, 18);
            this.btn_moveRelative.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btn_moveRelative.Name = "btn_moveRelative";
            this.btn_moveRelative.Size = new System.Drawing.Size(99, 39);
            this.btn_moveRelative.TabIndex = 16;
            this.btn_moveRelative.Text = "走相对位置";
            this.btn_moveRelative.UseVisualStyleBackColor = true;
            this.btn_moveRelative.Click += new System.EventHandler(this.btn_moveAbs_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(80, 69);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(81, 25);
            this.textBox1.TabIndex = 15;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(81, 25);
            this.textBox2.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(81, 25);
            this.textBox2.TabIndex = 14;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(4, 72);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 15);
            this.label8.TabIndex = 1;
            this.label8.Text = "绝对位置:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(4, 29);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 15);
            this.label7.TabIndex = 0;
            this.label7.Text = "相对位置:";
            // 
            // btn_readMotorParam
            // 
            this.btn_readMotorParam.Location = new System.Drawing.Point(395, 76);
            this.btn_readMotorParam.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btn_readMotorParam.Name = "btn_readMotorParam";
            this.btn_readMotorParam.Size = new System.Drawing.Size(113, 35);
            this.btn_readMotorParam.TabIndex = 19;
            this.btn_readMotorParam.Text = "读取电机参数";
            this.btn_readMotorParam.UseVisualStyleBackColor = true;
            this.btn_readMotorParam.Click += new System.EventHandler(this.btn_readMotorParam_Click);
            // 
            // btn_setMotorParam
            // 
            this.btn_setMotorParam.Location = new System.Drawing.Point(533, 76);
            this.btn_setMotorParam.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btn_setMotorParam.Name = "btn_setMotorParam";
            this.btn_setMotorParam.Size = new System.Drawing.Size(113, 35);
            this.btn_setMotorParam.TabIndex = 18;
            this.btn_setMotorParam.Text = "设置电机参数";
            this.btn_setMotorParam.UseVisualStyleBackColor = true;
            this.btn_setMotorParam.Click += new System.EventHandler(this.btn_setMotorParam_Click);
            // 
            // txt_negativeLimit
            // 
            this.txt_negativeLimit.Location = new System.Drawing.Point(595, 38);
            this.txt_negativeLimit.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.txt_negativeLimit.Name = "txt_negativeLimit";
            this.txt_negativeLimit.Size = new System.Drawing.Size(81, 25);
            this.txt_negativeLimit.TabIndex = 17;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(533, 40);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 15);
            this.label3.TabIndex = 16;
            this.label3.Text = "负限位:";
            // 
            // txt_positiveLimit
            // 
            this.txt_positiveLimit.Location = new System.Drawing.Point(595, 16);
            this.txt_positiveLimit.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.txt_positiveLimit.Name = "txt_positiveLimit";
            this.txt_positiveLimit.Size = new System.Drawing.Size(81, 25);
            this.txt_positiveLimit.TabIndex = 15;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(533, 19);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 15);
            this.label4.TabIndex = 14;
            this.label4.Text = "正限位:";
            // 
            // txt_acc
            // 
            this.txt_acc.Location = new System.Drawing.Point(441, 38);
            this.txt_acc.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.txt_acc.Name = "txt_acc";
            this.txt_acc.Size = new System.Drawing.Size(81, 25);
            this.txt_acc.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(380, 40);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 15);
            this.label2.TabIndex = 12;
            this.label2.Text = "加速度:";
            // 
            // txt_speed
            // 
            this.txt_speed.Location = new System.Drawing.Point(441, 16);
            this.txt_speed.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.txt_speed.Name = "txt_speed";
            this.txt_speed.Size = new System.Drawing.Size(81, 25);
            this.txt_speed.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(395, 19);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 15);
            this.label1.TabIndex = 10;
            this.label1.Text = "速度:";
            // 
            // btn_setPosition
            // 
            this.btn_setPosition.Location = new System.Drawing.Point(235, 22);
            this.btn_setPosition.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btn_setPosition.Name = "btn_setPosition";
            this.btn_setPosition.Size = new System.Drawing.Size(85, 36);
            this.btn_setPosition.TabIndex = 9;
            this.btn_setPosition.Text = "孔位设定";
            this.btn_setPosition.UseVisualStyleBackColor = true;
            this.btn_setPosition.Click += new System.EventHandler(this.btn_setPosition_Click);
            // 
            // statusStrip2
            // 
            this.statusStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslbl_motorEnablestate,
            this.tslbl_motorState,
            this.tslbl_motorNegativeLimit,
            this.tslbl_motorPositiveLimit});
            this.statusStrip2.Location = new System.Drawing.Point(4, 263);
            this.statusStrip2.Name = "statusStrip2";
            this.statusStrip2.Padding = new System.Windows.Forms.Padding(1, 0, 16, 0);
            this.statusStrip2.Size = new System.Drawing.Size(903, 26);
            this.statusStrip2.TabIndex = 8;
            this.statusStrip2.Text = "statusStrip2";
            // 
            // tslbl_motorEnablestate
            // 
            this.tslbl_motorEnablestate.Name = "tslbl_motorEnablestate";
            this.tslbl_motorEnablestate.Size = new System.Drawing.Size(99, 20);
            this.tslbl_motorEnablestate.Text = "电机使能状态";
            // 
            // tslbl_motorState
            // 
            this.tslbl_motorState.Name = "tslbl_motorState";
            this.tslbl_motorState.Size = new System.Drawing.Size(69, 20);
            this.tslbl_motorState.Text = "电机状态";
            // 
            // tslbl_motorNegativeLimit
            // 
            this.tslbl_motorNegativeLimit.Name = "tslbl_motorNegativeLimit";
            this.tslbl_motorNegativeLimit.Size = new System.Drawing.Size(84, 20);
            this.tslbl_motorNegativeLimit.Text = "电机负限位";
            // 
            // tslbl_motorPositiveLimit
            // 
            this.tslbl_motorPositiveLimit.Name = "tslbl_motorPositiveLimit";
            this.tslbl_motorPositiveLimit.Size = new System.Drawing.Size(84, 20);
            this.tslbl_motorPositiveLimit.Text = "电机正限位";
            // 
            // btn_motorDisable
            // 
            this.btn_motorDisable.Location = new System.Drawing.Point(221, 75);
            this.btn_motorDisable.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btn_motorDisable.Name = "btn_motorDisable";
            this.btn_motorDisable.Size = new System.Drawing.Size(116, 36);
            this.btn_motorDisable.TabIndex = 7;
            this.btn_motorDisable.Text = "电机使能Off";
            this.btn_motorDisable.UseVisualStyleBackColor = true;
            this.btn_motorDisable.Click += new System.EventHandler(this.btn_motorDisable_Click);
            // 
            // btn_motorEnable
            // 
            this.btn_motorEnable.Location = new System.Drawing.Point(115, 75);
            this.btn_motorEnable.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btn_motorEnable.Name = "btn_motorEnable";
            this.btn_motorEnable.Size = new System.Drawing.Size(97, 36);
            this.btn_motorEnable.TabIndex = 6;
            this.btn_motorEnable.Text = "电机使能On";
            this.btn_motorEnable.UseVisualStyleBackColor = true;
            this.btn_motorEnable.Click += new System.EventHandler(this.btn_motorEnable_Click);
            // 
            // btn_switchChannel
            // 
            this.btn_switchChannel.Location = new System.Drawing.Point(129, 22);
            this.btn_switchChannel.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btn_switchChannel.Name = "btn_switchChannel";
            this.btn_switchChannel.Size = new System.Drawing.Size(85, 36);
            this.btn_switchChannel.TabIndex = 5;
            this.btn_switchChannel.Text = "孔位切换";
            this.btn_switchChannel.UseVisualStyleBackColor = true;
            this.btn_switchChannel.Click += new System.EventHandler(this.btn_switchChannel_Click);
            // 
            // cbxChannel
            // 
            this.cbxChannel.FormattingEnabled = true;
            this.cbxChannel.Location = new System.Drawing.Point(8, 30);
            this.cbxChannel.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.cbxChannel.Name = "cbxChannel";
            this.cbxChannel.Size = new System.Drawing.Size(112, 23);
            this.cbxChannel.TabIndex = 4;
            // 
            // btn_reset
            // 
            this.btn_reset.Location = new System.Drawing.Point(11, 75);
            this.btn_reset.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(97, 36);
            this.btn_reset.TabIndex = 0;
            this.btn_reset.Text = "电机复位";
            this.btn_reset.UseVisualStyleBackColor = true;
            this.btn_reset.Click += new System.EventHandler(this.btn_reset_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.nud_moveDistance);
            this.groupBox3.Controls.Add(this.txt_Point);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Location = new System.Drawing.Point(9, 99);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(424, 77);
            this.groupBox3.TabIndex = 23;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "运动控制";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 15);
            this.label6.TabIndex = 27;
            this.label6.Text = "相对坐标:";
            // 
            // nud_moveDistance
            // 
            this.nud_moveDistance.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nud_moveDistance.Location = new System.Drawing.Point(67, 22);
            this.nud_moveDistance.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nud_moveDistance.Name = "nud_moveDistance";
            this.nud_moveDistance.Size = new System.Drawing.Size(72, 25);
            this.nud_moveDistance.TabIndex = 26;
            // 
            // txt_Point
            // 
            this.txt_Point.Location = new System.Drawing.Point(67, 51);
            this.txt_Point.Name = "txt_Point";
            this.txt_Point.Size = new System.Drawing.Size(72, 25);
            this.txt_Point.TabIndex = 24;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 54);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 15);
            this.label5.TabIndex = 23;
            this.label5.Text = "绝对坐标:";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 99F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(919, 394);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // FormMvotemAdapter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(919, 420);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.statusStrip1);
            this.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.Name = "FormMvotemAdapter";
            this.Text = "FormMvotemAdapter";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMvotemAdapter_FormClosing);
            this.Load += new System.EventHandler(this.FormMvotemAdapter_Load);
            this.groupBox1.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.statusStrip2.ResumeLayout(false);
            this.statusStrip2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_moveDistance)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private GroupBox groupBox1;
        private Button btnDisConnect;
        private Button btnConnect;
        private ComboBox cbx_bund;
        private ComboBox cbx_com;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tslbl_connectState;
        private ToolStripSplitButton toolStripSplitButton1;
        private ToolStripStatusLabel tslbl_curPosition;
        private GroupBox groupBox2;
        private Button btn_motorDisable;
        private Button btn_motorEnable;
        private Button btn_switchChannel;
        private ComboBox cbxChannel;
        private Button btn_reset;
        private TableLayoutPanel tableLayoutPanel1;
        private ToolStripSplitButton toolStripSplitButton2;
        private StatusStrip statusStrip2;
        private ToolStripStatusLabel tslbl_motorEnablestate;
        private ToolStripStatusLabel tslbl_motorState;
        private ToolStripStatusLabel tslbl_motorNegativeLimit;
        private ToolStripStatusLabel tslbl_motorPositiveLimit;
        private Button btn_setPosition;
        private TextBox txt_acc;
        private Label label2;
        private TextBox txt_speed;
        private Label label1;
        private Button btn_readMotorParam;
        private Button btn_setMotorParam;
        private TextBox txt_negativeLimit;
        private Label label3;
        private TextBox txt_positiveLimit;
        private Label label4;
        private GroupBox groupBox3;
        private Label label5;
        private TextBox txt_Point;
        private NumericUpDown nud_moveDistance;
        private Label label6;
        private GroupBox groupBox4;
        private Button btn_moveAbs;
        private Button btn_moveRelative;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label8;
        private Label label7;
        private Button button1;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private TextBox Pos_Frou;
        private TextBox Pos_Three;
        private TextBox Pos_Tow;
        private TextBox Pos_One;
    }
}