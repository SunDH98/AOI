
namespace MainFlow
{
    partial class RobotParamForm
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
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btn_getAxisLoca = new System.Windows.Forms.Button();
            this.txt_locaT = new System.Windows.Forms.TextBox();
            this.txt_locaZ = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txt_locaR2 = new System.Windows.Forms.TextBox();
            this.txt_locaR1 = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_setOffset = new System.Windows.Forms.Button();
            this.txt_putDownOffsetZ = new System.Windows.Forms.TextBox();
            this.txt_putUpOffsetZ = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_takeDownOffsetZ = new System.Windows.Forms.TextBox();
            this.txt_takeUpOffsetZ = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_putOffsetR = new System.Windows.Forms.TextBox();
            this.txt_takeOffsetR = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbx_stations = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txt_maxSpeedT = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txt_maxSpeedZ = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.btn_setSpeed = new System.Windows.Forms.Button();
            this.btn_getSpeed = new System.Windows.Forms.Button();
            this.txt_maxSpeedR2 = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txt_maxSpeedR1 = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txt_putSpeedRateZ = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txt_takeSpeedRateZ = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_jogSpeedRate = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txt_allSpeedRate = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txt_NoneSpeedRate = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txt_haveSpeedRate = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_homeSpeedRate = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.btn_setWorkPoint = new System.Windows.Forms.Button();
            this.txt_curPointT = new System.Windows.Forms.TextBox();
            this.txt_curPointZ = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.txt_curPointR2 = new System.Windows.Forms.TextBox();
            this.txt_curPointR1 = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label27 = new System.Windows.Forms.Label();
            this.cbx_workPoints = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.groupBox4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btn_getAxisLoca);
            this.groupBox4.Controls.Add(this.txt_locaT);
            this.groupBox4.Controls.Add(this.txt_locaZ);
            this.groupBox4.Controls.Add(this.label15);
            this.groupBox4.Controls.Add(this.label16);
            this.groupBox4.Controls.Add(this.txt_locaR2);
            this.groupBox4.Controls.Add(this.txt_locaR1);
            this.groupBox4.Controls.Add(this.label17);
            this.groupBox4.Controls.Add(this.label18);
            this.groupBox4.Location = new System.Drawing.Point(222, 249);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(121, 151);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "轴当前位置";
            // 
            // btn_getAxisLoca
            // 
            this.btn_getAxisLoca.Location = new System.Drawing.Point(8, 122);
            this.btn_getAxisLoca.Name = "btn_getAxisLoca";
            this.btn_getAxisLoca.Size = new System.Drawing.Size(97, 23);
            this.btn_getAxisLoca.TabIndex = 16;
            this.btn_getAxisLoca.Text = "获取";
            this.btn_getAxisLoca.UseVisualStyleBackColor = true;
            this.btn_getAxisLoca.Click += new System.EventHandler(this.btn_getAxisLoca_Click);
            // 
            // txt_locaT
            // 
            this.txt_locaT.Location = new System.Drawing.Point(29, 91);
            this.txt_locaT.Name = "txt_locaT";
            this.txt_locaT.Size = new System.Drawing.Size(76, 21);
            this.txt_locaT.TabIndex = 15;
            // 
            // txt_locaZ
            // 
            this.txt_locaZ.Location = new System.Drawing.Point(29, 68);
            this.txt_locaZ.Name = "txt_locaZ";
            this.txt_locaZ.Size = new System.Drawing.Size(76, 21);
            this.txt_locaZ.TabIndex = 14;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(6, 94);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(17, 12);
            this.label15.TabIndex = 13;
            this.label15.Text = "T:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(6, 71);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(17, 12);
            this.label16.TabIndex = 12;
            this.label16.Text = "Z:";
            // 
            // txt_locaR2
            // 
            this.txt_locaR2.Location = new System.Drawing.Point(29, 46);
            this.txt_locaR2.Name = "txt_locaR2";
            this.txt_locaR2.Size = new System.Drawing.Size(76, 21);
            this.txt_locaR2.TabIndex = 11;
            // 
            // txt_locaR1
            // 
            this.txt_locaR1.Location = new System.Drawing.Point(29, 23);
            this.txt_locaR1.Name = "txt_locaR1";
            this.txt_locaR1.Size = new System.Drawing.Size(76, 21);
            this.txt_locaR1.TabIndex = 10;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(6, 49);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(23, 12);
            this.label17.TabIndex = 9;
            this.label17.Text = "R2:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(6, 26);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(23, 12);
            this.label18.TabIndex = 8;
            this.label18.Text = "R1:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.cbx_stations);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(222, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(210, 235);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "工站点位";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btn_setOffset);
            this.groupBox3.Controls.Add(this.txt_putDownOffsetZ);
            this.groupBox3.Controls.Add(this.txt_putUpOffsetZ);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.txt_takeDownOffsetZ);
            this.groupBox3.Controls.Add(this.txt_takeUpOffsetZ);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.txt_putOffsetR);
            this.groupBox3.Controls.Add(this.txt_takeOffsetR);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Location = new System.Drawing.Point(6, 44);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(194, 187);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "偏移参数:";
            // 
            // btn_setOffset
            // 
            this.btn_setOffset.Location = new System.Drawing.Point(9, 159);
            this.btn_setOffset.Name = "btn_setOffset";
            this.btn_setOffset.Size = new System.Drawing.Size(176, 23);
            this.btn_setOffset.TabIndex = 3;
            this.btn_setOffset.Text = "设置";
            this.btn_setOffset.UseVisualStyleBackColor = true;
            this.btn_setOffset.Click += new System.EventHandler(this.btn_setOffset_Click);
            // 
            // txt_putDownOffsetZ
            // 
            this.txt_putDownOffsetZ.Location = new System.Drawing.Point(109, 132);
            this.txt_putDownOffsetZ.Name = "txt_putDownOffsetZ";
            this.txt_putDownOffsetZ.Size = new System.Drawing.Size(76, 21);
            this.txt_putDownOffsetZ.TabIndex = 11;
            // 
            // txt_putUpOffsetZ
            // 
            this.txt_putUpOffsetZ.Location = new System.Drawing.Point(109, 109);
            this.txt_putUpOffsetZ.Name = "txt_putUpOffsetZ";
            this.txt_putUpOffsetZ.Size = new System.Drawing.Size(76, 21);
            this.txt_putUpOffsetZ.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 135);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(101, 12);
            this.label6.TabIndex = 9;
            this.label6.Text = "(Z)放片下偏移量:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 112);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(101, 12);
            this.label7.TabIndex = 8;
            this.label7.Text = "(Z)放片上偏移量:";
            // 
            // txt_takeDownOffsetZ
            // 
            this.txt_takeDownOffsetZ.Location = new System.Drawing.Point(109, 86);
            this.txt_takeDownOffsetZ.Name = "txt_takeDownOffsetZ";
            this.txt_takeDownOffsetZ.Size = new System.Drawing.Size(76, 21);
            this.txt_takeDownOffsetZ.TabIndex = 7;
            // 
            // txt_takeUpOffsetZ
            // 
            this.txt_takeUpOffsetZ.Location = new System.Drawing.Point(109, 63);
            this.txt_takeUpOffsetZ.Name = "txt_takeUpOffsetZ";
            this.txt_takeUpOffsetZ.Size = new System.Drawing.Size(76, 21);
            this.txt_takeUpOffsetZ.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 89);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 12);
            this.label4.TabIndex = 5;
            this.label4.Text = "(Z)取片下偏移量:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 66);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(101, 12);
            this.label5.TabIndex = 4;
            this.label5.Text = "(Z)取片上偏移量:";
            // 
            // txt_putOffsetR
            // 
            this.txt_putOffsetR.Location = new System.Drawing.Point(109, 41);
            this.txt_putOffsetR.Name = "txt_putOffsetR";
            this.txt_putOffsetR.Size = new System.Drawing.Size(76, 21);
            this.txt_putOffsetR.TabIndex = 3;
            // 
            // txt_takeOffsetR
            // 
            this.txt_takeOffsetR.Location = new System.Drawing.Point(109, 18);
            this.txt_takeOffsetR.Name = "txt_takeOffsetR";
            this.txt_takeOffsetR.Size = new System.Drawing.Size(76, 21);
            this.txt_takeOffsetR.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 12);
            this.label3.TabIndex = 1;
            this.label3.Text = "(R)放片偏移量:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "(R)取片偏移量:";
            // 
            // cbx_stations
            // 
            this.cbx_stations.FormattingEnabled = true;
            this.cbx_stations.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9"});
            this.cbx_stations.Location = new System.Drawing.Point(60, 18);
            this.cbx_stations.Name = "cbx_stations";
            this.cbx_stations.Size = new System.Drawing.Size(61, 20);
            this.cbx_stations.TabIndex = 1;
            this.cbx_stations.SelectedIndexChanged += new System.EventHandler(this.cbx_stations_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "工站号:";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txt_maxSpeedT);
            this.groupBox5.Controls.Add(this.label19);
            this.groupBox5.Controls.Add(this.txt_maxSpeedZ);
            this.groupBox5.Controls.Add(this.label20);
            this.groupBox5.Controls.Add(this.btn_setSpeed);
            this.groupBox5.Controls.Add(this.btn_getSpeed);
            this.groupBox5.Controls.Add(this.txt_maxSpeedR2);
            this.groupBox5.Controls.Add(this.label21);
            this.groupBox5.Controls.Add(this.txt_maxSpeedR1);
            this.groupBox5.Controls.Add(this.label22);
            this.groupBox5.Controls.Add(this.groupBox2);
            this.groupBox5.Location = new System.Drawing.Point(12, 12);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(204, 369);
            this.groupBox5.TabIndex = 6;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "速度";
            // 
            // txt_maxSpeedT
            // 
            this.txt_maxSpeedT.Location = new System.Drawing.Point(101, 90);
            this.txt_maxSpeedT.Name = "txt_maxSpeedT";
            this.txt_maxSpeedT.Size = new System.Drawing.Size(98, 21);
            this.txt_maxSpeedT.TabIndex = 24;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(9, 93);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(89, 12);
            this.label19.TabIndex = 23;
            this.label19.Text = "T最大定位速度:";
            // 
            // txt_maxSpeedZ
            // 
            this.txt_maxSpeedZ.Location = new System.Drawing.Point(101, 67);
            this.txt_maxSpeedZ.Name = "txt_maxSpeedZ";
            this.txt_maxSpeedZ.Size = new System.Drawing.Size(98, 21);
            this.txt_maxSpeedZ.TabIndex = 22;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(9, 70);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(89, 12);
            this.label20.TabIndex = 21;
            this.label20.Text = "Z最大定位速度:";
            // 
            // btn_setSpeed
            // 
            this.btn_setSpeed.Location = new System.Drawing.Point(99, 340);
            this.btn_setSpeed.Name = "btn_setSpeed";
            this.btn_setSpeed.Size = new System.Drawing.Size(98, 23);
            this.btn_setSpeed.TabIndex = 14;
            this.btn_setSpeed.Text = "设置";
            this.btn_setSpeed.UseVisualStyleBackColor = true;
            this.btn_setSpeed.Click += new System.EventHandler(this.btn_setSpeed_Click_1);
            // 
            // btn_getSpeed
            // 
            this.btn_getSpeed.Location = new System.Drawing.Point(6, 340);
            this.btn_getSpeed.Name = "btn_getSpeed";
            this.btn_getSpeed.Size = new System.Drawing.Size(90, 23);
            this.btn_getSpeed.TabIndex = 13;
            this.btn_getSpeed.Text = "获取";
            this.btn_getSpeed.UseVisualStyleBackColor = true;
            this.btn_getSpeed.Click += new System.EventHandler(this.btn_getSpeed_Click);
            // 
            // txt_maxSpeedR2
            // 
            this.txt_maxSpeedR2.Location = new System.Drawing.Point(101, 43);
            this.txt_maxSpeedR2.Name = "txt_maxSpeedR2";
            this.txt_maxSpeedR2.Size = new System.Drawing.Size(98, 21);
            this.txt_maxSpeedR2.TabIndex = 20;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(9, 46);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(95, 12);
            this.label21.TabIndex = 19;
            this.label21.Text = "R2最大定位速度:";
            // 
            // txt_maxSpeedR1
            // 
            this.txt_maxSpeedR1.Location = new System.Drawing.Point(101, 18);
            this.txt_maxSpeedR1.Name = "txt_maxSpeedR1";
            this.txt_maxSpeedR1.Size = new System.Drawing.Size(98, 21);
            this.txt_maxSpeedR1.TabIndex = 18;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(9, 21);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(95, 12);
            this.label22.TabIndex = 17;
            this.label22.Text = "R1最大定位速度:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txt_putSpeedRateZ);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.txt_takeSpeedRateZ);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.txt_jogSpeedRate);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.txt_allSpeedRate);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.txt_NoneSpeedRate);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.txt_haveSpeedRate);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.txt_homeSpeedRate);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Location = new System.Drawing.Point(6, 117);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(193, 217);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "运动速度";
            // 
            // txt_putSpeedRateZ
            // 
            this.txt_putSpeedRateZ.Location = new System.Drawing.Point(93, 133);
            this.txt_putSpeedRateZ.Name = "txt_putSpeedRateZ";
            this.txt_putSpeedRateZ.Size = new System.Drawing.Size(98, 21);
            this.txt_putSpeedRateZ.TabIndex = 18;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(13, 139);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(77, 12);
            this.label14.TabIndex = 17;
            this.label14.Text = "Z放速度比例:";
            // 
            // txt_takeSpeedRateZ
            // 
            this.txt_takeSpeedRateZ.Location = new System.Drawing.Point(93, 106);
            this.txt_takeSpeedRateZ.Name = "txt_takeSpeedRateZ";
            this.txt_takeSpeedRateZ.Size = new System.Drawing.Size(98, 21);
            this.txt_takeSpeedRateZ.TabIndex = 16;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(13, 112);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(77, 12);
            this.label13.TabIndex = 15;
            this.label13.Text = "Z取速度比例:";
            // 
            // txt_jogSpeedRate
            // 
            this.txt_jogSpeedRate.Location = new System.Drawing.Point(93, 191);
            this.txt_jogSpeedRate.Name = "txt_jogSpeedRate";
            this.txt_jogSpeedRate.Size = new System.Drawing.Size(98, 21);
            this.txt_jogSpeedRate.TabIndex = 12;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(13, 197);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(83, 12);
            this.label12.TabIndex = 11;
            this.label12.Text = "点动速度比例:";
            // 
            // txt_allSpeedRate
            // 
            this.txt_allSpeedRate.Location = new System.Drawing.Point(93, 163);
            this.txt_allSpeedRate.Name = "txt_allSpeedRate";
            this.txt_allSpeedRate.Size = new System.Drawing.Size(98, 21);
            this.txt_allSpeedRate.TabIndex = 10;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(13, 169);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(83, 12);
            this.label11.TabIndex = 9;
            this.label11.Text = "整体速度比例:";
            // 
            // txt_NoneSpeedRate
            // 
            this.txt_NoneSpeedRate.Location = new System.Drawing.Point(93, 79);
            this.txt_NoneSpeedRate.Name = "txt_NoneSpeedRate";
            this.txt_NoneSpeedRate.Size = new System.Drawing.Size(98, 21);
            this.txt_NoneSpeedRate.TabIndex = 8;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(13, 85);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(83, 12);
            this.label10.TabIndex = 7;
            this.label10.Text = "无片速度比例:";
            // 
            // txt_haveSpeedRate
            // 
            this.txt_haveSpeedRate.Location = new System.Drawing.Point(93, 49);
            this.txt_haveSpeedRate.Name = "txt_haveSpeedRate";
            this.txt_haveSpeedRate.Size = new System.Drawing.Size(98, 21);
            this.txt_haveSpeedRate.TabIndex = 6;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(13, 55);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(83, 12);
            this.label9.TabIndex = 5;
            this.label9.Text = "有片速度比例:";
            // 
            // txt_homeSpeedRate
            // 
            this.txt_homeSpeedRate.Location = new System.Drawing.Point(93, 23);
            this.txt_homeSpeedRate.Name = "txt_homeSpeedRate";
            this.txt_homeSpeedRate.Size = new System.Drawing.Size(98, 21);
            this.txt_homeSpeedRate.TabIndex = 4;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 26);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(83, 12);
            this.label8.TabIndex = 3;
            this.label8.Text = "回零速度比例:";
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.btn_setWorkPoint);
            this.groupBox6.Controls.Add(this.txt_curPointT);
            this.groupBox6.Controls.Add(this.txt_curPointZ);
            this.groupBox6.Controls.Add(this.label24);
            this.groupBox6.Controls.Add(this.label25);
            this.groupBox6.Controls.Add(this.txt_curPointR2);
            this.groupBox6.Controls.Add(this.txt_curPointR1);
            this.groupBox6.Controls.Add(this.label26);
            this.groupBox6.Controls.Add(this.label27);
            this.groupBox6.Controls.Add(this.cbx_workPoints);
            this.groupBox6.Controls.Add(this.label23);
            this.groupBox6.Location = new System.Drawing.Point(438, 12);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(144, 235);
            this.groupBox6.TabIndex = 7;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "工位点";
            // 
            // btn_setWorkPoint
            // 
            this.btn_setWorkPoint.Location = new System.Drawing.Point(6, 191);
            this.btn_setWorkPoint.Name = "btn_setWorkPoint";
            this.btn_setWorkPoint.Size = new System.Drawing.Size(133, 23);
            this.btn_setWorkPoint.TabIndex = 24;
            this.btn_setWorkPoint.Text = "设置为当前轴位";
            this.btn_setWorkPoint.UseVisualStyleBackColor = true;
            this.btn_setWorkPoint.Click += new System.EventHandler(this.btn_setWorkPoint_Click);
            // 
            // txt_curPointT
            // 
            this.txt_curPointT.Location = new System.Drawing.Point(37, 145);
            this.txt_curPointT.Name = "txt_curPointT";
            this.txt_curPointT.Size = new System.Drawing.Size(76, 21);
            this.txt_curPointT.TabIndex = 23;
            // 
            // txt_curPointZ
            // 
            this.txt_curPointZ.Location = new System.Drawing.Point(37, 122);
            this.txt_curPointZ.Name = "txt_curPointZ";
            this.txt_curPointZ.Size = new System.Drawing.Size(76, 21);
            this.txt_curPointZ.TabIndex = 22;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(14, 148);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(17, 12);
            this.label24.TabIndex = 21;
            this.label24.Text = "T:";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(14, 125);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(17, 12);
            this.label25.TabIndex = 20;
            this.label25.Text = "Z:";
            // 
            // txt_curPointR2
            // 
            this.txt_curPointR2.Location = new System.Drawing.Point(37, 100);
            this.txt_curPointR2.Name = "txt_curPointR2";
            this.txt_curPointR2.Size = new System.Drawing.Size(76, 21);
            this.txt_curPointR2.TabIndex = 19;
            // 
            // txt_curPointR1
            // 
            this.txt_curPointR1.Location = new System.Drawing.Point(37, 77);
            this.txt_curPointR1.Name = "txt_curPointR1";
            this.txt_curPointR1.Size = new System.Drawing.Size(76, 21);
            this.txt_curPointR1.TabIndex = 18;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(14, 103);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(23, 12);
            this.label26.TabIndex = 17;
            this.label26.Text = "R2:";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(14, 80);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(23, 12);
            this.label27.TabIndex = 16;
            this.label27.Text = "R1:";
            // 
            // cbx_workPoints
            // 
            this.cbx_workPoints.Font = new System.Drawing.Font("宋体", 12F);
            this.cbx_workPoints.FormattingEnabled = true;
            this.cbx_workPoints.Location = new System.Drawing.Point(6, 41);
            this.cbx_workPoints.Name = "cbx_workPoints";
            this.cbx_workPoints.Size = new System.Drawing.Size(133, 24);
            this.cbx_workPoints.TabIndex = 1;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(7, 26);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(59, 12);
            this.label23.TabIndex = 0;
            this.label23.Text = "点位选择:";
            // 
            // RobotParamForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 538);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox1);
            this.Name = "RobotParamForm";
            this.Text = "RobotParamForm";
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btn_getAxisLoca;
        private System.Windows.Forms.TextBox txt_locaT;
        private System.Windows.Forms.TextBox txt_locaZ;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txt_locaR2;
        private System.Windows.Forms.TextBox txt_locaR1;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn_setOffset;
        private System.Windows.Forms.TextBox txt_putDownOffsetZ;
        private System.Windows.Forms.TextBox txt_putUpOffsetZ;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_takeDownOffsetZ;
        private System.Windows.Forms.TextBox txt_takeUpOffsetZ;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_putOffsetR;
        private System.Windows.Forms.TextBox txt_takeOffsetR;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbx_stations;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txt_maxSpeedT;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txt_maxSpeedZ;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Button btn_setSpeed;
        private System.Windows.Forms.Button btn_getSpeed;
        private System.Windows.Forms.TextBox txt_maxSpeedR2;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txt_maxSpeedR1;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txt_putSpeedRateZ;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txt_takeSpeedRateZ;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txt_jogSpeedRate;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txt_allSpeedRate;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txt_NoneSpeedRate;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txt_haveSpeedRate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_homeSpeedRate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.ComboBox cbx_workPoints;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Button btn_setWorkPoint;
        private System.Windows.Forms.TextBox txt_curPointT;
        private System.Windows.Forms.TextBox txt_curPointZ;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txt_curPointR2;
        private System.Windows.Forms.TextBox txt_curPointR1;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label27;
    }
}