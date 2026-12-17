namespace EquipSecsNet
{
    partial class ComunicationView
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
            this.checkBoxEnableLog = new System.Windows.Forms.CheckBox();
            this.textBoxDeviceID = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.textBoxMDLN = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBoxT7 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.textBoxT6 = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.textBoxT5 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBoxT4 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBoxT3 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxT2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxT1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxPort = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxIP = new System.Windows.Forms.TextBox();
            this.checkBoxComunication = new System.Windows.Forms.CheckBox();
            this.comboBoxControl = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.radioButtonActive = new System.Windows.Forms.RadioButton();
            this.radioButtonPassive = new System.Windows.Forms.RadioButton();
            this.btn_setParam = new System.Windows.Forms.Button();
            this.textBoxSOFTREV = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // checkBoxEnableLog
            // 
            this.checkBoxEnableLog.AutoSize = true;
            this.checkBoxEnableLog.Location = new System.Drawing.Point(530, 370);
            this.checkBoxEnableLog.Name = "checkBoxEnableLog";
            this.checkBoxEnableLog.Size = new System.Drawing.Size(114, 20);
            this.checkBoxEnableLog.TabIndex = 93;
            this.checkBoxEnableLog.Text = "启用LOG记录";
            this.checkBoxEnableLog.UseVisualStyleBackColor = true;
            this.checkBoxEnableLog.CheckedChanged += new System.EventHandler(this.checkBoxEnableLog_CheckedChanged);
            // 
            // textBoxDeviceID
            // 
            this.textBoxDeviceID.Location = new System.Drawing.Point(150, 195);
            this.textBoxDeviceID.Multiline = true;
            this.textBoxDeviceID.Name = "textBoxDeviceID";
            this.textBoxDeviceID.Size = new System.Drawing.Size(200, 31);
            this.textBoxDeviceID.TabIndex = 91;
            this.textBoxDeviceID.Text = "0";
            // 
            // label13
            // 
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label13.Location = new System.Drawing.Point(50, 195);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(101, 31);
            this.label13.TabIndex = 92;
            this.label13.Text = "设备号";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.Location = new System.Drawing.Point(50, 165);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(101, 31);
            this.label11.TabIndex = 88;
            this.label11.Text = "设备型号";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBoxMDLN
            // 
            this.textBoxMDLN.Location = new System.Drawing.Point(150, 165);
            this.textBoxMDLN.Multiline = true;
            this.textBoxMDLN.Name = "textBoxMDLN";
            this.textBoxMDLN.Size = new System.Drawing.Size(200, 31);
            this.textBoxMDLN.TabIndex = 87;
            this.textBoxMDLN.Text = "JNG SECS";
            // 
            // label8
            // 
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Location = new System.Drawing.Point(530, 220);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(221, 31);
            this.label8.TabIndex = 86;
            this.label8.Text = " T7 selected state";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxT7
            // 
            this.textBoxT7.Location = new System.Drawing.Point(750, 220);
            this.textBoxT7.Multiline = true;
            this.textBoxT7.Name = "textBoxT7";
            this.textBoxT7.Size = new System.Drawing.Size(80, 31);
            this.textBoxT7.TabIndex = 85;
            this.textBoxT7.Text = "10000";
            // 
            // label9
            // 
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Location = new System.Drawing.Point(530, 190);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(221, 31);
            this.label9.TabIndex = 84;
            this.label9.Text = " T6 control transaction";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxT6
            // 
            this.textBoxT6.Location = new System.Drawing.Point(750, 190);
            this.textBoxT6.Multiline = true;
            this.textBoxT6.Name = "textBoxT6";
            this.textBoxT6.Size = new System.Drawing.Size(80, 31);
            this.textBoxT6.TabIndex = 83;
            this.textBoxT6.Text = "5000";
            // 
            // label10
            // 
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Location = new System.Drawing.Point(530, 160);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(221, 31);
            this.label10.TabIndex = 82;
            this.label10.Text = " T5 connect retry";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxT5
            // 
            this.textBoxT5.Location = new System.Drawing.Point(750, 160);
            this.textBoxT5.Multiline = true;
            this.textBoxT5.Name = "textBoxT5";
            this.textBoxT5.Size = new System.Drawing.Size(80, 31);
            this.textBoxT5.TabIndex = 81;
            this.textBoxT5.Text = "10000";
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Location = new System.Drawing.Point(530, 130);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(221, 31);
            this.label5.TabIndex = 80;
            this.label5.Text = " T4 interblock";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxT4
            // 
            this.textBoxT4.Location = new System.Drawing.Point(750, 130);
            this.textBoxT4.Multiline = true;
            this.textBoxT4.Name = "textBoxT4";
            this.textBoxT4.Size = new System.Drawing.Size(80, 31);
            this.textBoxT4.TabIndex = 79;
            this.textBoxT4.Text = "10000";
            // 
            // label6
            // 
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Location = new System.Drawing.Point(530, 100);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(221, 31);
            this.label6.TabIndex = 78;
            this.label6.Text = " T3 conversation reply";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxT3
            // 
            this.textBoxT3.Location = new System.Drawing.Point(750, 100);
            this.textBoxT3.Multiline = true;
            this.textBoxT3.Name = "textBoxT3";
            this.textBoxT3.Size = new System.Drawing.Size(80, 31);
            this.textBoxT3.TabIndex = 77;
            this.textBoxT3.Text = "45000";
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Location = new System.Drawing.Point(530, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(221, 31);
            this.label4.TabIndex = 76;
            this.label4.Text = " T2 block";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxT2
            // 
            this.textBoxT2.Location = new System.Drawing.Point(750, 70);
            this.textBoxT2.Multiline = true;
            this.textBoxT2.Name = "textBoxT2";
            this.textBoxT2.Size = new System.Drawing.Size(80, 31);
            this.textBoxT2.TabIndex = 75;
            this.textBoxT2.Text = "10000";
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Location = new System.Drawing.Point(530, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(221, 31);
            this.label3.TabIndex = 73;
            this.label3.Text = " T1 intercharacter";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxT1
            // 
            this.textBoxT1.Location = new System.Drawing.Point(750, 40);
            this.textBoxT1.Multiline = true;
            this.textBoxT1.Name = "textBoxT1";
            this.textBoxT1.Size = new System.Drawing.Size(80, 31);
            this.textBoxT1.TabIndex = 72;
            this.textBoxT1.Text = "500";
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Location = new System.Drawing.Point(50, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 31);
            this.label2.TabIndex = 71;
            this.label2.Text = "端口";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBoxPort
            // 
            this.textBoxPort.Location = new System.Drawing.Point(150, 70);
            this.textBoxPort.Multiline = true;
            this.textBoxPort.Name = "textBoxPort";
            this.textBoxPort.Size = new System.Drawing.Size(200, 31);
            this.textBoxPort.TabIndex = 70;
            this.textBoxPort.Text = "5555";
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Location = new System.Drawing.Point(50, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 31);
            this.label1.TabIndex = 69;
            this.label1.Text = "地址";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBoxIP
            // 
            this.textBoxIP.Location = new System.Drawing.Point(150, 40);
            this.textBoxIP.Multiline = true;
            this.textBoxIP.Name = "textBoxIP";
            this.textBoxIP.Size = new System.Drawing.Size(200, 31);
            this.textBoxIP.TabIndex = 68;
            this.textBoxIP.Text = "0.0.0.0";
            // 
            // checkBoxComunication
            // 
            this.checkBoxComunication.AutoSize = true;
            this.checkBoxComunication.Location = new System.Drawing.Point(50, 370);
            this.checkBoxComunication.Name = "checkBoxComunication";
            this.checkBoxComunication.Size = new System.Drawing.Size(90, 20);
            this.checkBoxComunication.TabIndex = 39;
            this.checkBoxComunication.Text = "启用通讯";
            this.checkBoxComunication.UseVisualStyleBackColor = true;
            this.checkBoxComunication.CheckedChanged += new System.EventHandler(this.checkBoxComunication_CheckedChanged);
            // 
            // comboBoxControl
            // 
            this.comboBoxControl.FormattingEnabled = true;
            this.comboBoxControl.Location = new System.Drawing.Point(239, 370);
            this.comboBoxControl.Name = "comboBoxControl";
            this.comboBoxControl.Size = new System.Drawing.Size(167, 24);
            this.comboBoxControl.TabIndex = 40;
            this.comboBoxControl.SelectedIndexChanged += new System.EventHandler(this.comboBoxControl_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(243, 351);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 16);
            this.label7.TabIndex = 41;
            this.label7.Text = "控制模式";
            // 
            // radioButtonActive
            // 
            this.radioButtonActive.AutoSize = true;
            this.radioButtonActive.Location = new System.Drawing.Point(50, 130);
            this.radioButtonActive.Name = "radioButtonActive";
            this.radioButtonActive.Size = new System.Drawing.Size(89, 20);
            this.radioButtonActive.TabIndex = 94;
            this.radioButtonActive.Text = "主动模式";
            this.radioButtonActive.UseVisualStyleBackColor = true;
            // 
            // radioButtonPassive
            // 
            this.radioButtonPassive.AutoSize = true;
            this.radioButtonPassive.Checked = true;
            this.radioButtonPassive.Location = new System.Drawing.Point(185, 130);
            this.radioButtonPassive.Name = "radioButtonPassive";
            this.radioButtonPassive.Size = new System.Drawing.Size(89, 20);
            this.radioButtonPassive.TabIndex = 95;
            this.radioButtonPassive.TabStop = true;
            this.radioButtonPassive.Text = "被动模式";
            this.radioButtonPassive.UseVisualStyleBackColor = true;
            // 
            // btn_setParam
            // 
            this.btn_setParam.Location = new System.Drawing.Point(755, 368);
            this.btn_setParam.Name = "btn_setParam";
            this.btn_setParam.Size = new System.Drawing.Size(75, 23);
            this.btn_setParam.TabIndex = 96;
            this.btn_setParam.Text = "设置";
            this.btn_setParam.UseVisualStyleBackColor = true;
            this.btn_setParam.Click += new System.EventHandler(this.btn_setParam_Click);
            // 
            // textBoxSOFTREV
            // 
            this.textBoxSOFTREV.Location = new System.Drawing.Point(150, 224);
            this.textBoxSOFTREV.Multiline = true;
            this.textBoxSOFTREV.Name = "textBoxSOFTREV";
            this.textBoxSOFTREV.Size = new System.Drawing.Size(200, 31);
            this.textBoxSOFTREV.TabIndex = 97;
            this.textBoxSOFTREV.Text = "0";
            // 
            // label12
            // 
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Location = new System.Drawing.Point(50, 224);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(101, 31);
            this.label12.TabIndex = 98;
            this.label12.Text = "软件版本";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ComunicationView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 640);
            this.Controls.Add(this.textBoxSOFTREV);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.btn_setParam);
            this.Controls.Add(this.radioButtonPassive);
            this.Controls.Add(this.radioButtonActive);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.checkBoxEnableLog);
            this.Controls.Add(this.comboBoxControl);
            this.Controls.Add(this.textBoxDeviceID);
            this.Controls.Add(this.checkBoxComunication);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.textBoxMDLN);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.textBoxT7);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.textBoxT6);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.textBoxT5);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBoxT4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBoxT3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBoxT2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxT1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxPort);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxIP);
            this.Font = new System.Drawing.Font("宋体", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ComunicationView";
            this.Text = "EventView";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox checkBoxEnableLog;
        private System.Windows.Forms.TextBox textBoxDeviceID;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBoxMDLN;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBoxT7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBoxT6;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBoxT5;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxT4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBoxT3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxT2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxT1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxPort;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxIP;
        private System.Windows.Forms.CheckBox checkBoxComunication;
        private System.Windows.Forms.ComboBox comboBoxControl;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.RadioButton radioButtonActive;
        private System.Windows.Forms.RadioButton radioButtonPassive;
        private System.Windows.Forms.Button btn_setParam;
        private System.Windows.Forms.TextBox textBoxSOFTREV;
        private System.Windows.Forms.Label label12;
    }
}