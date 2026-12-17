namespace MainFlow
{
    partial class RobotControlForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RobotControlForm));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dScript1 = new DScriptPlus.DscriptPlus();
            this.button1 = new System.Windows.Forms.Button();
            this.flowControl1 = new FlowScript.FlowControl();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.richTextBox_ComInfo = new System.Windows.Forms.RichTextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.richTextBox_ClientLog = new System.Windows.Forms.RichTextBox();
            this.button_ClientSend = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.button_Stop = new System.Windows.Forms.Button();
            this.button_Connect = new System.Windows.Forms.Button();
            this.propertyGrid_TcpClient = new System.Windows.Forms.PropertyGrid();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.robotControl1 = new MainFlow.RobotControl();
            this.stationForm1 = new MainFlow.StationForm();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(3, 3);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dScript1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer1.Size = new System.Drawing.Size(1069, 758);
            this.splitContainer1.SplitterDistance = 791;
            this.splitContainer1.TabIndex = 0;
            // 
            // dScript1
            // 
            this.dScript1.AllowDrop = true;
            this.dScript1.AutoCompleteHeight = 50;
            this.dScript1.AutoCompleteWidth = 50;
            this.dScript1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dScript1.Location = new System.Drawing.Point(0, 0);
            this.dScript1.Name = "dScript1";
            this.dScript1.ScriptCompiled = null;
            this.dScript1.ScriptText = resources.GetString("dScript1.ScriptText");
            this.dScript1.Size = new System.Drawing.Size(791, 758);
            this.dScript1.StationName = "";
            this.dScript1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button1.Location = new System.Drawing.Point(3, 326);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(268, 34);
            this.button1.TabIndex = 1;
            this.button1.Text = "清除报警";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // flowControl1
            // 
            this.flowControl1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowControl1.ID = 0;
            this.flowControl1.IsAuto = false;
            this.flowControl1.IsStart = false;
            this.flowControl1.Location = new System.Drawing.Point(3, 3);
            this.flowControl1.Name = "flowControl1";
            this.flowControl1.Size = new System.Drawing.Size(268, 317);
            this.flowControl1.StationName = "A1   XX工位";
            this.flowControl1.TabIndex = 3;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1083, 790);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.splitContainer1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1075, 764);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "自动控制";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.richTextBox_ComInfo);
            this.tabPage2.Controls.Add(this.groupBox2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1075, 764);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "通讯";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(571, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 12);
            this.label1.TabIndex = 6;
            this.label1.Text = "通讯数据监控:";
            // 
            // richTextBox_ComInfo
            // 
            this.richTextBox_ComInfo.Location = new System.Drawing.Point(571, 26);
            this.richTextBox_ComInfo.Name = "richTextBox_ComInfo";
            this.richTextBox_ComInfo.Size = new System.Drawing.Size(334, 551);
            this.richTextBox_ComInfo.TabIndex = 5;
            this.richTextBox_ComInfo.Text = "";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.richTextBox_ClientLog);
            this.groupBox2.Controls.Add(this.button_ClientSend);
            this.groupBox2.Controls.Add(this.textBox2);
            this.groupBox2.Controls.Add(this.button_Stop);
            this.groupBox2.Controls.Add(this.button_Connect);
            this.groupBox2.Controls.Add(this.propertyGrid_TcpClient);
            this.groupBox2.Location = new System.Drawing.Point(8, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(557, 442);
            this.groupBox2.TabIndex = 2;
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
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.stationForm1);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1075, 764);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "流程";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // robotControl1
            // 
            this.robotControl1.cstNo = 1;
            this.robotControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.robotControl1.Location = new System.Drawing.Point(3, 366);
            this.robotControl1.Name = "robotControl1";
            this.robotControl1.Size = new System.Drawing.Size(268, 389);
            this.robotControl1.TabIndex = 2;
            this.robotControl1.waferNo = 1;
            this.robotControl1.waferSize = 4;
            // 
            // stationForm1
            // 
            this.stationForm1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stationForm1.Location = new System.Drawing.Point(3, 3);
            this.stationForm1.Name = "stationForm1";
            this.stationForm1.Size = new System.Drawing.Size(1069, 758);
            this.stationForm1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.flowControl1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.robotControl1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.button1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(274, 758);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // RobotControlForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1083, 790);
            this.Controls.Add(this.tabControl1);
            this.Name = "RobotControlForm";
            this.Text = "机械手控制";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private NetWorkHelper.TCP.ITcpClient iTcpClient1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RichTextBox richTextBox_ClientLog;
        private System.Windows.Forms.Button button_ClientSend;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button button_Stop;
        private System.Windows.Forms.Button button_Connect;
        private System.Windows.Forms.PropertyGrid propertyGrid_TcpClient;
        private System.Windows.Forms.Button button1;
        private RobotControl robotControl1;
        private System.Windows.Forms.RichTextBox richTextBox_ComInfo;
        private System.Windows.Forms.Label label1;
        private DScriptPlus.DscriptPlus dScript1;
        private FlowScript.FlowControl flowControl1;
        private System.Windows.Forms.TabPage tabPage3;
        private StationForm stationForm1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}

