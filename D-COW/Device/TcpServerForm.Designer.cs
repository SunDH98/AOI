namespace D_AOISystem
{
    partial class TcpServerForm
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.propertyGrid_TcpServer = new System.Windows.Forms.PropertyGrid();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox_Log = new System.Windows.Forms.TextBox();
            this.textBox_Info = new System.Windows.Forms.TextBox();
            this.button_Send = new System.Windows.Forms.Button();
            this.comboBox_clinetList = new System.Windows.Forms.ComboBox();
            this.button_Listen = new System.Windows.Forms.Button();
            this.collectionEditControl1 = new DTools.CollectionEditControl();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.propertyGrid_TcpServer);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.collectionEditControl1);
            this.splitContainer1.Size = new System.Drawing.Size(812, 516);
            this.splitContainer1.SplitterDistance = 258;
            this.splitContainer1.TabIndex = 0;
            // 
            // propertyGrid_TcpServer
            // 
            this.propertyGrid_TcpServer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid_TcpServer.Location = new System.Drawing.Point(0, 203);
            this.propertyGrid_TcpServer.Name = "propertyGrid_TcpServer";
            this.propertyGrid_TcpServer.Size = new System.Drawing.Size(258, 313);
            this.propertyGrid_TcpServer.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox_Log);
            this.groupBox1.Controls.Add(this.textBox_Info);
            this.groupBox1.Controls.Add(this.button_Send);
            this.groupBox1.Controls.Add(this.comboBox_clinetList);
            this.groupBox1.Controls.Add(this.button_Listen);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(258, 203);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "操作";
            // 
            // textBox_Log
            // 
            this.textBox_Log.Location = new System.Drawing.Point(13, 49);
            this.textBox_Log.Name = "textBox_Log";
            this.textBox_Log.Size = new System.Drawing.Size(241, 21);
            this.textBox_Log.TabIndex = 16;
            // 
            // textBox_Info
            // 
            this.textBox_Info.Location = new System.Drawing.Point(12, 77);
            this.textBox_Info.Multiline = true;
            this.textBox_Info.Name = "textBox_Info";
            this.textBox_Info.Size = new System.Drawing.Size(242, 92);
            this.textBox_Info.TabIndex = 15;
            // 
            // button_Send
            // 
            this.button_Send.Location = new System.Drawing.Point(179, 175);
            this.button_Send.Name = "button_Send";
            this.button_Send.Size = new System.Drawing.Size(75, 23);
            this.button_Send.TabIndex = 14;
            this.button_Send.Text = "发送";
            this.button_Send.UseVisualStyleBackColor = true;
            this.button_Send.Click += new System.EventHandler(this.button_Send_Click);
            // 
            // comboBox_clinetList
            // 
            this.comboBox_clinetList.FormattingEnabled = true;
            this.comboBox_clinetList.Location = new System.Drawing.Point(12, 177);
            this.comboBox_clinetList.Name = "comboBox_clinetList";
            this.comboBox_clinetList.Size = new System.Drawing.Size(121, 20);
            this.comboBox_clinetList.TabIndex = 13;
            // 
            // button_Listen
            // 
            this.button_Listen.Location = new System.Drawing.Point(12, 20);
            this.button_Listen.Name = "button_Listen";
            this.button_Listen.Size = new System.Drawing.Size(75, 23);
            this.button_Listen.TabIndex = 0;
            this.button_Listen.Text = "开始监听";
            this.button_Listen.UseVisualStyleBackColor = true;
            this.button_Listen.Click += new System.EventHandler(this.button_Listen_Click);
            // 
            // collectionEditControl1
            // 
            this.collectionEditControl1.BackColor = System.Drawing.SystemColors.Control;
            this.collectionEditControl1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.collectionEditControl1.CurrentIndex = 0;
            this.collectionEditControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.collectionEditControl1.EditLevel = DTools.EditLevel.FullEdit;
            this.collectionEditControl1.Location = new System.Drawing.Point(0, 0);
            this.collectionEditControl1.Name = "collectionEditControl1";
            this.collectionEditControl1.PropertyName = "";
            this.collectionEditControl1.ShowPropertyName = "ClientName";
            this.collectionEditControl1.Size = new System.Drawing.Size(550, 516);
            this.collectionEditControl1.TabIndex = 0;
            // 
            // TcpServerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(812, 516);
            this.Controls.Add(this.splitContainer1);
            this.Name = "TcpServerForm";
            this.Text = "Tcp服务器";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TcpServerForm_FormClosing);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.PropertyGrid propertyGrid_TcpServer;
        private System.Windows.Forms.GroupBox groupBox1;
        private DTools.CollectionEditControl collectionEditControl1;
        private System.Windows.Forms.Button button_Listen;
        private System.Windows.Forms.TextBox textBox_Info;
        private System.Windows.Forms.Button button_Send;
        private System.Windows.Forms.ComboBox comboBox_clinetList;
        private System.Windows.Forms.TextBox textBox_Log;
    }
}