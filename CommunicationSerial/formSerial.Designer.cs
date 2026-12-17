namespace CommunicationSerial
{
    partial class formSerial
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
                components.Dispose ();
            }
            base.Dispose (disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button_OpenSerialPort = new System.Windows.Forms.Button();
            this.comboBox_Parity = new System.Windows.Forms.ComboBox();
            this.comboBox_DataBits = new System.Windows.Forms.ComboBox();
            this.comboBox_StopBit = new System.Windows.Forms.ComboBox();
            this.comboBox_BaudRate = new System.Windows.Forms.ComboBox();
            this.comboBox_Ports = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_Receive = new System.Windows.Forms.TextBox();
            this.checkBox_IsHex = new System.Windows.Forms.CheckBox();
            this.button_ClearReceIveArea = new System.Windows.Forms.Button();
            this.textBox_Send = new System.Windows.Forms.TextBox();
            this.button_Send = new System.Windows.Forms.Button();
            this.button_ClearSendArea = new System.Windows.Forms.Button();
            this.checkBox_SendHex = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.button_Save = new System.Windows.Forms.Button();
            this.button_Load = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button_OpenSerialPort);
            this.groupBox1.Controls.Add(this.comboBox_Parity);
            this.groupBox1.Controls.Add(this.comboBox_DataBits);
            this.groupBox1.Controls.Add(this.comboBox_StopBit);
            this.groupBox1.Controls.Add(this.comboBox_BaudRate);
            this.groupBox1.Controls.Add(this.comboBox_Ports);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(402, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(175, 246);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "串口配置";
            // 
            // button_OpenSerialPort
            // 
            this.button_OpenSerialPort.Location = new System.Drawing.Point(63, 206);
            this.button_OpenSerialPort.Name = "button_OpenSerialPort";
            this.button_OpenSerialPort.Size = new System.Drawing.Size(103, 23);
            this.button_OpenSerialPort.TabIndex = 11;
            this.button_OpenSerialPort.Text = "打开串口";
            this.button_OpenSerialPort.UseVisualStyleBackColor = true;
            this.button_OpenSerialPort.Click += new System.EventHandler(this.button_OpenSerialPort_Click);
            // 
            // comboBox_Parity
            // 
            this.comboBox_Parity.FormattingEnabled = true;
            this.comboBox_Parity.Items.AddRange(new object[] {
            "None",
            "Odd",
            "Even"});
            this.comboBox_Parity.Location = new System.Drawing.Point(63, 173);
            this.comboBox_Parity.Name = "comboBox_Parity";
            this.comboBox_Parity.Size = new System.Drawing.Size(103, 20);
            this.comboBox_Parity.TabIndex = 10;
            // 
            // comboBox_DataBits
            // 
            this.comboBox_DataBits.FormattingEnabled = true;
            this.comboBox_DataBits.Items.AddRange(new object[] {
            "8",
            "7",
            "6",
            "5"});
            this.comboBox_DataBits.Location = new System.Drawing.Point(63, 138);
            this.comboBox_DataBits.Name = "comboBox_DataBits";
            this.comboBox_DataBits.Size = new System.Drawing.Size(103, 20);
            this.comboBox_DataBits.TabIndex = 9;
            // 
            // comboBox_StopBit
            // 
            this.comboBox_StopBit.FormattingEnabled = true;
            this.comboBox_StopBit.Items.AddRange(new object[] {
            "0",
            "1",
            "1.5",
            "2"});
            this.comboBox_StopBit.Location = new System.Drawing.Point(63, 103);
            this.comboBox_StopBit.Name = "comboBox_StopBit";
            this.comboBox_StopBit.Size = new System.Drawing.Size(103, 20);
            this.comboBox_StopBit.TabIndex = 8;
            // 
            // comboBox_BaudRate
            // 
            this.comboBox_BaudRate.FormattingEnabled = true;
            this.comboBox_BaudRate.Items.AddRange(new object[] {
            "115200",
            "57600",
            "38400",
            "19200",
            "9600",
            "4800",
            "1200"});
            this.comboBox_BaudRate.Location = new System.Drawing.Point(63, 63);
            this.comboBox_BaudRate.Name = "comboBox_BaudRate";
            this.comboBox_BaudRate.Size = new System.Drawing.Size(103, 20);
            this.comboBox_BaudRate.TabIndex = 7;
            // 
            // comboBox_Ports
            // 
            this.comboBox_Ports.FormattingEnabled = true;
            this.comboBox_Ports.Location = new System.Drawing.Point(63, 28);
            this.comboBox_Ports.Name = "comboBox_Ports";
            this.comboBox_Ports.Size = new System.Drawing.Size(103, 20);
            this.comboBox_Ports.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(7, 211);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 12);
            this.label6.TabIndex = 5;
            this.label6.Text = "操  作";
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(7, 176);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 12);
            this.label5.TabIndex = 4;
            this.label5.Text = "校验位";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(7, 141);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 3;
            this.label4.Text = "数据位";
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(7, 106);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "停止位";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(7, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "波特率";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(7, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "端口号";
            // 
            // textBox_Receive
            // 
            this.textBox_Receive.BackColor = System.Drawing.Color.Black;
            this.textBox_Receive.ForeColor = System.Drawing.Color.LimeGreen;
            this.textBox_Receive.Location = new System.Drawing.Point(13, 13);
            this.textBox_Receive.Multiline = true;
            this.textBox_Receive.Name = "textBox_Receive";
            this.textBox_Receive.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox_Receive.Size = new System.Drawing.Size(383, 281);
            this.textBox_Receive.TabIndex = 1;
            // 
            // checkBox_IsHex
            // 
            this.checkBox_IsHex.AutoSize = true;
            this.checkBox_IsHex.Location = new System.Drawing.Point(411, 269);
            this.checkBox_IsHex.Name = "checkBox_IsHex";
            this.checkBox_IsHex.Size = new System.Drawing.Size(84, 16);
            this.checkBox_IsHex.TabIndex = 2;
            this.checkBox_IsHex.Text = "16进制数据";
            this.checkBox_IsHex.UseVisualStyleBackColor = true;
            this.checkBox_IsHex.CheckedChanged += new System.EventHandler(this.checkBox_IsHex_CheckedChanged);
            // 
            // button_ClearReceIveArea
            // 
            this.button_ClearReceIveArea.Location = new System.Drawing.Point(502, 265);
            this.button_ClearReceIveArea.Name = "button_ClearReceIveArea";
            this.button_ClearReceIveArea.Size = new System.Drawing.Size(75, 23);
            this.button_ClearReceIveArea.TabIndex = 3;
            this.button_ClearReceIveArea.Text = "清空接收";
            this.button_ClearReceIveArea.UseVisualStyleBackColor = true;
            this.button_ClearReceIveArea.Click += new System.EventHandler(this.button_ClearReceIveArea_Click);
            // 
            // textBox_Send
            // 
            this.textBox_Send.Location = new System.Drawing.Point(13, 300);
            this.textBox_Send.Multiline = true;
            this.textBox_Send.Name = "textBox_Send";
            this.textBox_Send.Size = new System.Drawing.Size(383, 101);
            this.textBox_Send.TabIndex = 4;
            // 
            // button_Send
            // 
            this.button_Send.Location = new System.Drawing.Point(411, 304);
            this.button_Send.Name = "button_Send";
            this.button_Send.Size = new System.Drawing.Size(75, 23);
            this.button_Send.TabIndex = 5;
            this.button_Send.Text = "发送";
            this.button_Send.UseVisualStyleBackColor = true;
            this.button_Send.Click += new System.EventHandler(this.button_Send_Click);
            // 
            // button_ClearSendArea
            // 
            this.button_ClearSendArea.Location = new System.Drawing.Point(411, 333);
            this.button_ClearSendArea.Name = "button_ClearSendArea";
            this.button_ClearSendArea.Size = new System.Drawing.Size(75, 23);
            this.button_ClearSendArea.TabIndex = 6;
            this.button_ClearSendArea.Text = "清空发送";
            this.button_ClearSendArea.UseVisualStyleBackColor = true;
            this.button_ClearSendArea.Click += new System.EventHandler(this.button_ClearSendArea_Click);
            // 
            // checkBox_SendHex
            // 
            this.checkBox_SendHex.AutoSize = true;
            this.checkBox_SendHex.Location = new System.Drawing.Point(412, 374);
            this.checkBox_SendHex.Name = "checkBox_SendHex";
            this.checkBox_SendHex.Size = new System.Drawing.Size(84, 16);
            this.checkBox_SendHex.TabIndex = 7;
            this.checkBox_SendHex.Text = "16进制发送";
            this.checkBox_SendHex.UseVisualStyleBackColor = true;
            this.checkBox_SendHex.CheckedChanged += new System.EventHandler(this.checkBox_SendHex_CheckedChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(565, 304);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(13, 23);
            this.button1.TabIndex = 8;
            this.button1.Text = "...";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(519, 305);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(47, 21);
            this.textBox1.TabIndex = 9;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(490, 309);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(29, 12);
            this.label7.TabIndex = 10;
            this.label7.Text = "路径";
            // 
            // button_Save
            // 
            this.button_Save.Location = new System.Drawing.Point(492, 332);
            this.button_Save.Name = "button_Save";
            this.button_Save.Size = new System.Drawing.Size(86, 23);
            this.button_Save.TabIndex = 11;
            this.button_Save.Text = "保存";
            this.button_Save.UseVisualStyleBackColor = true;
            this.button_Save.Click += new System.EventHandler(this.button_Save_Click);
            // 
            // button_Load
            // 
            this.button_Load.Location = new System.Drawing.Point(492, 367);
            this.button_Load.Name = "button_Load";
            this.button_Load.Size = new System.Drawing.Size(86, 23);
            this.button_Load.TabIndex = 12;
            this.button_Load.Text = "加载";
            this.button_Load.UseVisualStyleBackColor = true;
            this.button_Load.Click += new System.EventHandler(this.button_Load_Click);
            // 
            // formSerial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(587, 413);
            this.Controls.Add(this.button_Load);
            this.Controls.Add(this.button_Save);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.checkBox_SendHex);
            this.Controls.Add(this.button_ClearSendArea);
            this.Controls.Add(this.button_Send);
            this.Controls.Add(this.textBox_Send);
            this.Controls.Add(this.button_ClearReceIveArea);
            this.Controls.Add(this.checkBox_IsHex);
            this.Controls.Add(this.textBox_Receive);
            this.Controls.Add(this.groupBox1);
            this.Name = "formSerial";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.formSerial_FormClosing);
           
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button_OpenSerialPort;
        private System.Windows.Forms.ComboBox comboBox_Parity;
        private System.Windows.Forms.ComboBox comboBox_DataBits;
        private System.Windows.Forms.ComboBox comboBox_StopBit;
        private System.Windows.Forms.ComboBox comboBox_BaudRate;
        private System.Windows.Forms.ComboBox comboBox_Ports;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_Receive;
        private System.Windows.Forms.CheckBox checkBox_IsHex;
        private System.Windows.Forms.Button button_ClearReceIveArea;
        private System.Windows.Forms.TextBox textBox_Send;
        private System.Windows.Forms.Button button_Send;
        private System.Windows.Forms.Button button_ClearSendArea;
        private System.Windows.Forms.CheckBox checkBox_SendHex;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button_Save;
        private System.Windows.Forms.Button button_Load;
    }
}

