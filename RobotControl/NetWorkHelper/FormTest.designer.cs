namespace NetWorkHelper
{
    partial class FormTest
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

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.comboBox_clinetList = new System.Windows.Forms.ComboBox();
            this.propertyGrid_TcpServer = new System.Windows.Forms.PropertyGrid();
            this.button_Listen = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.richTextBox_Log = new System.Windows.Forms.RichTextBox();
            this.textBox_OverTime = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.textBox_Port = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_IP = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.richTextBox_ClientLog = new System.Windows.Forms.RichTextBox();
            this.button_ClientSend = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.button_Stop = new System.Windows.Forms.Button();
            this.button_Connect = new System.Windows.Forms.Button();
            this.propertyGrid_TcpClient = new System.Windows.Forms.PropertyGrid();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
            this.axUdpClient1 = new NetWorkHelper.AxUdpClient(this.components);
            this.axUdpClient2 = new NetWorkHelper.AxUdpClient(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.comboBox_clinetList);
            this.groupBox1.Controls.Add(this.propertyGrid_TcpServer);
            this.groupBox1.Controls.Add(this.button_Listen);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.richTextBox_Log);
            this.groupBox1.Controls.Add(this.textBox_OverTime);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.textBox_Port);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.textBox_IP);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(6, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(521, 442);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "服务器端";
            // 
            // comboBox_clinetList
            // 
            this.comboBox_clinetList.FormattingEnabled = true;
            this.comboBox_clinetList.Location = new System.Drawing.Point(18, 216);
            this.comboBox_clinetList.Name = "comboBox_clinetList";
            this.comboBox_clinetList.Size = new System.Drawing.Size(121, 20);
            this.comboBox_clinetList.TabIndex = 12;
            // 
            // propertyGrid_TcpServer
            // 
            this.propertyGrid_TcpServer.Location = new System.Drawing.Point(268, 20);
            this.propertyGrid_TcpServer.Name = "propertyGrid_TcpServer";
            this.propertyGrid_TcpServer.Size = new System.Drawing.Size(228, 403);
            this.propertyGrid_TcpServer.TabIndex = 11;
            // 
            // button_Listen
            // 
            this.button_Listen.Location = new System.Drawing.Point(162, 58);
            this.button_Listen.Name = "button_Listen";
            this.button_Listen.Size = new System.Drawing.Size(75, 23);
            this.button_Listen.TabIndex = 10;
            this.button_Listen.Text = "监听";
            this.button_Listen.UseVisualStyleBackColor = true;
            this.button_Listen.Click += new System.EventHandler(this.button_Listen_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(152, 214);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 9;
            this.button1.Text = "发送";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(18, 137);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(209, 71);
            this.textBox1.TabIndex = 8;
            // 
            // richTextBox_Log
            // 
            this.richTextBox_Log.Location = new System.Drawing.Point(6, 264);
            this.richTextBox_Log.Name = "richTextBox_Log";
            this.richTextBox_Log.Size = new System.Drawing.Size(241, 159);
            this.richTextBox_Log.TabIndex = 7;
            this.richTextBox_Log.Text = "";
            // 
            // textBox_OverTime
            // 
            this.textBox_OverTime.Location = new System.Drawing.Point(138, 97);
            this.textBox_OverTime.Name = "textBox_OverTime";
            this.textBox_OverTime.Size = new System.Drawing.Size(73, 21);
            this.textBox_OverTime.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(97, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 12);
            this.label3.TabIndex = 5;
            this.label3.Text = "超时:";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(18, 102);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(72, 16);
            this.checkBox1.TabIndex = 4;
            this.checkBox1.Text = "心跳检测";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // textBox_Port
            // 
            this.textBox_Port.Location = new System.Drawing.Point(63, 58);
            this.textBox_Port.Name = "textBox_Port";
            this.textBox_Port.Size = new System.Drawing.Size(71, 21);
            this.textBox_Port.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "Port:";
            // 
            // textBox_IP
            // 
            this.textBox_IP.Location = new System.Drawing.Point(63, 31);
            this.textBox_IP.Name = "textBox_IP";
            this.textBox_IP.Size = new System.Drawing.Size(148, 21);
            this.textBox_IP.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "IP:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.richTextBox_ClientLog);
            this.groupBox2.Controls.Add(this.button_ClientSend);
            this.groupBox2.Controls.Add(this.textBox2);
            this.groupBox2.Controls.Add(this.button_Stop);
            this.groupBox2.Controls.Add(this.button_Connect);
            this.groupBox2.Controls.Add(this.propertyGrid_TcpClient);
            this.groupBox2.Location = new System.Drawing.Point(533, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(557, 442);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "客户端";
            // 
            // richTextBox_ClientLog
            // 
            this.richTextBox_ClientLog.Location = new System.Drawing.Point(257, 264);
            this.richTextBox_ClientLog.Name = "richTextBox_ClientLog";
            this.richTextBox_ClientLog.Size = new System.Drawing.Size(281, 159);
            this.richTextBox_ClientLog.TabIndex = 17;
            this.richTextBox_ClientLog.Text = "";
            // 
            // button_ClientSend
            // 
            this.button_ClientSend.Location = new System.Drawing.Point(430, 214);
            this.button_ClientSend.Name = "button_ClientSend";
            this.button_ClientSend.Size = new System.Drawing.Size(75, 23);
            this.button_ClientSend.TabIndex = 16;
            this.button_ClientSend.Text = "发送";
            this.button_ClientSend.UseVisualStyleBackColor = true;
            this.button_ClientSend.Click += new System.EventHandler(this.button_ClientSend_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(257, 114);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(248, 94);
            this.textBox2.TabIndex = 15;
            // 
            // button_Stop
            // 
            this.button_Stop.Location = new System.Drawing.Point(378, 50);
            this.button_Stop.Name = "button_Stop";
            this.button_Stop.Size = new System.Drawing.Size(75, 23);
            this.button_Stop.TabIndex = 14;
            this.button_Stop.Text = "断开";
            this.button_Stop.UseVisualStyleBackColor = true;
            this.button_Stop.Click += new System.EventHandler(this.button_Stop_Click);
            // 
            // button_Connect
            // 
            this.button_Connect.Location = new System.Drawing.Point(268, 50);
            this.button_Connect.Name = "button_Connect";
            this.button_Connect.Size = new System.Drawing.Size(75, 23);
            this.button_Connect.TabIndex = 13;
            this.button_Connect.Text = "连接";
            this.button_Connect.UseVisualStyleBackColor = true;
            this.button_Connect.Click += new System.EventHandler(this.button_Connect_Click);
            // 
            // propertyGrid_TcpClient
            // 
            this.propertyGrid_TcpClient.Location = new System.Drawing.Point(6, 20);
            this.propertyGrid_TcpClient.Name = "propertyGrid_TcpClient";
            this.propertyGrid_TcpClient.Size = new System.Drawing.Size(228, 403);
            this.propertyGrid_TcpClient.TabIndex = 12;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1146, 553);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1138, 527);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "TCP";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox3);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1138, 527);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "UDP";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.propertyGrid1);
            this.groupBox3.Location = new System.Drawing.Point(8, 6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(562, 476);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "groupBox3";
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.Location = new System.Drawing.Point(314, 20);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.Size = new System.Drawing.Size(233, 437);
            this.propertyGrid1.TabIndex = 0;
            // 
            // axUdpClient1
            // 
            this.axUdpClient1.IsAxAgreement = true;
            this.axUdpClient1.LocalPort = 8899;
            this.axUdpClient1.RemoteIp = "127.0.0.1";
            this.axUdpClient1.RemotePort = 8900;
            // 
            // axUdpClient2
            // 
            this.axUdpClient2.IsAxAgreement = true;
            this.axUdpClient2.LocalPort = 8899;
            this.axUdpClient2.RemoteIp = "127.0.0.1";
            this.axUdpClient2.RemotePort = 8900;
            // 
            // FormTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1146, 553);
            this.Controls.Add(this.tabControl1);
            this.Name = "FormTest";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private NetWorkHelper.TCP.ITcpClient iTcpClient1;
        private NetWorkHelper.TCP.ITcpServer iTcpServer1;
        private NetWorkHelper.AxUdpClient axUdpClient1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button_Listen;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.RichTextBox richTextBox_Log;
        private System.Windows.Forms.TextBox textBox_OverTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TextBox textBox_Port;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_IP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PropertyGrid propertyGrid_TcpServer;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RichTextBox richTextBox_ClientLog;
        private System.Windows.Forms.Button button_ClientSend;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button button_Stop;
        private System.Windows.Forms.Button button_Connect;
        private System.Windows.Forms.PropertyGrid propertyGrid_TcpClient;
        private System.Windows.Forms.ComboBox comboBox_clinetList;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.PropertyGrid propertyGrid1;
        private AxUdpClient axUdpClient2;
    }
}

