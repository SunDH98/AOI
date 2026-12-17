namespace Aligner.AlignerForm
{
    partial class Form_AlignerIn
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
                components.Dispose ();
            }
            base.Dispose (disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.comboBox_Type = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button_WaferSet = new System.Windows.Forms.Button();
            this.comboBox_Size = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.comboBox_PositionNum = new System.Windows.Forms.ComboBox();
            this.textBox_XOffset = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.textBox_YOffset = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox_ROffset = new System.Windows.Forms.TextBox();
            this.button_WafferOffset = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button_Home = new System.Windows.Forms.Button();
            this.button_VacuumOn = new System.Windows.Forms.Button();
            this.button_VacuumOff = new System.Windows.Forms.Button();
            this.button_Reset = new System.Windows.Forms.Button();
            this.button_Stop = new System.Windows.Forms.Button();
            this.button_Align = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.textBox_XSpeed = new System.Windows.Forms.TextBox();
            this.textBox_RSpeed = new System.Windows.Forms.TextBox();
            this.textBox_ZSpeed = new System.Windows.Forms.TextBox();
            this.checkBox_IsSetSpeed = new System.Windows.Forms.CheckBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBox_Type
            // 
            this.comboBox_Type.FormattingEnabled = true;
            this.comboBox_Type.Items.AddRange(new object[] {
            "缺角",
            "平边"});
            this.comboBox_Type.Location = new System.Drawing.Point(72, 28);
            this.comboBox_Type.Name = "comboBox_Type";
            this.comboBox_Type.Size = new System.Drawing.Size(66, 20);
            this.comboBox_Type.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.button_WaferSet);
            this.groupBox1.Controls.Add(this.comboBox_Size);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.comboBox_Type);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(188, 145);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "wafer配置";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(141, 31);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 12);
            this.label6.TabIndex = 5;
            this.label6.Text = "type";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(141, 84);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 12);
            this.label5.TabIndex = 4;
            this.label5.Text = "inch";
            // 
            // button_WaferSet
            // 
            this.button_WaferSet.Location = new System.Drawing.Point(140, 116);
            this.button_WaferSet.Name = "button_WaferSet";
            this.button_WaferSet.Size = new System.Drawing.Size(42, 23);
            this.button_WaferSet.TabIndex = 3;
            this.button_WaferSet.Text = "设定";
            this.button_WaferSet.UseVisualStyleBackColor = true;
            this.button_WaferSet.Click += new System.EventHandler(this.button_WaferSet_Click);
            // 
            // comboBox_Size
            // 
            this.comboBox_Size.FormattingEnabled = true;
            this.comboBox_Size.Items.AddRange(new object[] {
            "2",
            "4",
            "5",
            "6",
            "8"});
            this.comboBox_Size.Location = new System.Drawing.Point(72, 80);
            this.comboBox_Size.Name = "comboBox_Size";
            this.comboBox_Size.Size = new System.Drawing.Size(66, 20);
            this.comboBox_Size.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "WaferSize";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "WaferType";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.comboBox_PositionNum);
            this.groupBox2.Controls.Add(this.textBox_XOffset);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.textBox_YOffset);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.textBox_ROffset);
            this.groupBox2.Controls.Add(this.button_WafferOffset);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Location = new System.Drawing.Point(206, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(174, 145);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Wafer位置偏移";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(0, 21);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(29, 12);
            this.label12.TabIndex = 12;
            this.label12.Text = "点位";
            // 
            // comboBox_PositionNum
            // 
            this.comboBox_PositionNum.FormattingEnabled = true;
            this.comboBox_PositionNum.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.comboBox_PositionNum.Location = new System.Drawing.Point(35, 18);
            this.comboBox_PositionNum.Name = "comboBox_PositionNum";
            this.comboBox_PositionNum.Size = new System.Drawing.Size(89, 20);
            this.comboBox_PositionNum.TabIndex = 11;
            // 
            // textBox_XOffset
            // 
            this.textBox_XOffset.Location = new System.Drawing.Point(35, 44);
            this.textBox_XOffset.Name = "textBox_XOffset";
            this.textBox_XOffset.Size = new System.Drawing.Size(65, 21);
            this.textBox_XOffset.TabIndex = 10;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(107, 47);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(17, 12);
            this.label10.TabIndex = 9;
            this.label10.Text = "mm";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(0, 47);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(11, 12);
            this.label11.TabIndex = 8;
            this.label11.Text = "X";
            // 
            // textBox_YOffset
            // 
            this.textBox_YOffset.Location = new System.Drawing.Point(35, 71);
            this.textBox_YOffset.Name = "textBox_YOffset";
            this.textBox_YOffset.Size = new System.Drawing.Size(65, 21);
            this.textBox_YOffset.TabIndex = 7;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(107, 74);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(17, 12);
            this.label8.TabIndex = 6;
            this.label8.Text = "mm";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(0, 74);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(11, 12);
            this.label9.TabIndex = 5;
            this.label9.Text = "Y";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(33, 123);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(53, 12);
            this.label7.TabIndex = 4;
            this.label7.Text = "(0~3600)";
            // 
            // textBox_ROffset
            // 
            this.textBox_ROffset.Location = new System.Drawing.Point(35, 99);
            this.textBox_ROffset.Name = "textBox_ROffset";
            this.textBox_ROffset.Size = new System.Drawing.Size(65, 21);
            this.textBox_ROffset.TabIndex = 3;
            // 
            // button_WafferOffset
            // 
            this.button_WafferOffset.Location = new System.Drawing.Point(122, 118);
            this.button_WafferOffset.Name = "button_WafferOffset";
            this.button_WafferOffset.Size = new System.Drawing.Size(42, 23);
            this.button_WafferOffset.TabIndex = 2;
            this.button_WafferOffset.Text = "设定";
            this.button_WafferOffset.UseVisualStyleBackColor = true;
            this.button_WafferOffset.Click += new System.EventHandler(this.button_WafferOffset_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(107, 102);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 1;
            this.label4.Text = "x0.1度";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(0, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 0;
            this.label3.Text = "角度";
            // 
            // button_Home
            // 
            this.button_Home.Location = new System.Drawing.Point(12, 163);
            this.button_Home.Name = "button_Home";
            this.button_Home.Size = new System.Drawing.Size(75, 23);
            this.button_Home.TabIndex = 5;
            this.button_Home.Text = "回零";
            this.button_Home.UseVisualStyleBackColor = true;
            this.button_Home.Click += new System.EventHandler(this.button_Home_Click);
            // 
            // button_VacuumOn
            // 
            this.button_VacuumOn.Location = new System.Drawing.Point(189, 163);
            this.button_VacuumOn.Name = "button_VacuumOn";
            this.button_VacuumOn.Size = new System.Drawing.Size(87, 23);
            this.button_VacuumOn.TabIndex = 6;
            this.button_VacuumOn.Text = "获取料片状态";
            this.button_VacuumOn.UseVisualStyleBackColor = true;
            this.button_VacuumOn.Click += new System.EventHandler(this.button_VacuumOn_Click);
            // 
            // button_VacuumOff
            // 
            this.button_VacuumOff.Location = new System.Drawing.Point(189, 203);
            this.button_VacuumOff.Name = "button_VacuumOff";
            this.button_VacuumOff.Size = new System.Drawing.Size(87, 23);
            this.button_VacuumOff.TabIndex = 7;
            this.button_VacuumOff.Text = "真空关闭";
            this.button_VacuumOff.UseVisualStyleBackColor = true;
            this.button_VacuumOff.Click += new System.EventHandler(this.button_VacuumOff_Click);
            // 
            // button_Reset
            // 
            this.button_Reset.Location = new System.Drawing.Point(93, 163);
            this.button_Reset.Name = "button_Reset";
            this.button_Reset.Size = new System.Drawing.Size(75, 61);
            this.button_Reset.TabIndex = 8;
            this.button_Reset.Text = "复位";
            this.button_Reset.UseVisualStyleBackColor = true;
            this.button_Reset.Click += new System.EventHandler(this.button_Reset_Click);
            // 
            // button_Stop
            // 
            this.button_Stop.Location = new System.Drawing.Point(12, 203);
            this.button_Stop.Name = "button_Stop";
            this.button_Stop.Size = new System.Drawing.Size(75, 23);
            this.button_Stop.TabIndex = 9;
            this.button_Stop.Text = "停止";
            this.button_Stop.UseVisualStyleBackColor = true;
            this.button_Stop.Click += new System.EventHandler(this.button_Stop_Click);
            // 
            // button_Align
            // 
            this.button_Align.Location = new System.Drawing.Point(282, 163);
            this.button_Align.Name = "button_Align";
            this.button_Align.Size = new System.Drawing.Size(98, 61);
            this.button_Align.TabIndex = 4;
            this.button_Align.Text = "寻边";
            this.button_Align.UseVisualStyleBackColor = true;
            this.button_Align.Click += new System.EventHandler(this.button_Align_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(173, 272);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 23);
            this.button1.TabIndex = 11;
            this.button1.Text = "设置运行速度";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(173, 237);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(97, 23);
            this.button2.TabIndex = 12;
            this.button2.Text = "获取运行速度";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.Button2_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(12, 234);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(11, 12);
            this.label13.TabIndex = 13;
            this.label13.Text = "X";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(12, 259);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(11, 12);
            this.label14.TabIndex = 14;
            this.label14.Text = "R";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(12, 284);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(11, 12);
            this.label15.TabIndex = 15;
            this.label15.Text = "Z";
            // 
            // textBox_XSpeed
            // 
            this.textBox_XSpeed.Location = new System.Drawing.Point(30, 230);
            this.textBox_XSpeed.Name = "textBox_XSpeed";
            this.textBox_XSpeed.Size = new System.Drawing.Size(100, 21);
            this.textBox_XSpeed.TabIndex = 16;
            this.textBox_XSpeed.Text = "80000";
            // 
            // textBox_RSpeed
            // 
            this.textBox_RSpeed.Location = new System.Drawing.Point(30, 255);
            this.textBox_RSpeed.Name = "textBox_RSpeed";
            this.textBox_RSpeed.Size = new System.Drawing.Size(100, 21);
            this.textBox_RSpeed.TabIndex = 17;
            this.textBox_RSpeed.Text = "60000";
            // 
            // textBox_ZSpeed
            // 
            this.textBox_ZSpeed.Location = new System.Drawing.Point(30, 280);
            this.textBox_ZSpeed.Name = "textBox_ZSpeed";
            this.textBox_ZSpeed.Size = new System.Drawing.Size(100, 21);
            this.textBox_ZSpeed.TabIndex = 18;
            this.textBox_ZSpeed.Text = "40000";
            // 
            // checkBox_IsSetSpeed
            // 
            this.checkBox_IsSetSpeed.AutoSize = true;
            this.checkBox_IsSetSpeed.Location = new System.Drawing.Point(276, 255);
            this.checkBox_IsSetSpeed.Name = "checkBox_IsSetSpeed";
            this.checkBox_IsSetSpeed.Size = new System.Drawing.Size(108, 16);
            this.checkBox_IsSetSpeed.TabIndex = 19;
            this.checkBox_IsSetSpeed.Text = "运行时写入速度";
            this.checkBox_IsSetSpeed.UseVisualStyleBackColor = true;
            this.checkBox_IsSetSpeed.CheckedChanged += new System.EventHandler(this.CheckBox_IsSetSpeed_CheckedChanged);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(131, 283);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(35, 12);
            this.label16.TabIndex = 22;
            this.label16.Text = "pulse";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(131, 258);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(35, 12);
            this.label17.TabIndex = 21;
            this.label17.Text = "pulse";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(131, 233);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(35, 12);
            this.label18.TabIndex = 20;
            this.label18.Text = "pulse";
            // 
            // Form_AlignerIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(395, 304);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.checkBox_IsSetSpeed);
            this.Controls.Add(this.textBox_ZSpeed);
            this.Controls.Add(this.textBox_RSpeed);
            this.Controls.Add(this.textBox_XSpeed);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button_Stop);
            this.Controls.Add(this.button_Reset);
            this.Controls.Add(this.button_VacuumOff);
            this.Controls.Add(this.button_VacuumOn);
            this.Controls.Add(this.button_Home);
            this.Controls.Add(this.button_Align);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form_AlignerIn";
            this.Text = "Form_Aligner";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox_Type;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button_WaferSet;
        private System.Windows.Forms.ComboBox comboBox_Size;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox_ROffset;
        private System.Windows.Forms.Button button_WafferOffset;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_Home;
        private System.Windows.Forms.Button button_VacuumOn;
        private System.Windows.Forms.Button button_VacuumOff;
        private System.Windows.Forms.Button button_Reset;
        private System.Windows.Forms.Button button_Stop;
        private System.Windows.Forms.TextBox textBox_XOffset;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBox_YOffset;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox comboBox_PositionNum;
        private System.Windows.Forms.Button button_Align;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox textBox_XSpeed;
        private System.Windows.Forms.TextBox textBox_RSpeed;
        private System.Windows.Forms.TextBox textBox_ZSpeed;
        private System.Windows.Forms.CheckBox checkBox_IsSetSpeed;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
    }
}