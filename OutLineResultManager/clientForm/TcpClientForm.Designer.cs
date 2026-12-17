namespace OutLineResultManager
{
    partial class TcpClientForm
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
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.richTextBox_ClientLog = new System.Windows.Forms.RichTextBox();
            this.button_ClientSend = new System.Windows.Forms.Button();
            this.textBox_Info = new System.Windows.Forms.TextBox();
            this.button_DisConnect = new System.Windows.Forms.Button();
            this.button_Connect = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid1.Location = new System.Drawing.Point(0, 0);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.Size = new System.Drawing.Size(176, 399);
            this.propertyGrid1.TabIndex = 0;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.propertyGrid1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.richTextBox_ClientLog);
            this.splitContainer1.Panel2.Controls.Add(this.button_ClientSend);
            this.splitContainer1.Panel2.Controls.Add(this.textBox_Info);
            this.splitContainer1.Panel2.Controls.Add(this.button_DisConnect);
            this.splitContainer1.Panel2.Controls.Add(this.button_Connect);
            this.splitContainer1.Size = new System.Drawing.Size(476, 399);
            this.splitContainer1.SplitterDistance = 176;
            this.splitContainer1.TabIndex = 1;
            // 
            // richTextBox_ClientLog
            // 
            this.richTextBox_ClientLog.Location = new System.Drawing.Point(5, 215);
            this.richTextBox_ClientLog.Name = "richTextBox_ClientLog";
            this.richTextBox_ClientLog.Size = new System.Drawing.Size(281, 159);
            this.richTextBox_ClientLog.TabIndex = 19;
            this.richTextBox_ClientLog.Text = "";
            // 
            // button_ClientSend
            // 
            this.button_ClientSend.Location = new System.Drawing.Point(194, 175);
            this.button_ClientSend.Name = "button_ClientSend";
            this.button_ClientSend.Size = new System.Drawing.Size(75, 23);
            this.button_ClientSend.TabIndex = 18;
            this.button_ClientSend.Text = "发送";
            this.button_ClientSend.UseVisualStyleBackColor = true;
            this.button_ClientSend.Click += new System.EventHandler(this.button_ClientSend_Click);
            // 
            // textBox_Info
            // 
            this.textBox_Info.Location = new System.Drawing.Point(21, 75);
            this.textBox_Info.Multiline = true;
            this.textBox_Info.Name = "textBox_Info";
            this.textBox_Info.Size = new System.Drawing.Size(248, 94);
            this.textBox_Info.TabIndex = 17;
            // 
            // button_DisConnect
            // 
            this.button_DisConnect.Location = new System.Drawing.Point(161, 12);
            this.button_DisConnect.Name = "button_DisConnect";
            this.button_DisConnect.Size = new System.Drawing.Size(75, 23);
            this.button_DisConnect.TabIndex = 1;
            this.button_DisConnect.Text = "断开";
            this.button_DisConnect.UseVisualStyleBackColor = true;
            this.button_DisConnect.Click += new System.EventHandler(this.button_DisConnect_Click);
            // 
            // button_Connect
            // 
            this.button_Connect.Location = new System.Drawing.Point(33, 12);
            this.button_Connect.Name = "button_Connect";
            this.button_Connect.Size = new System.Drawing.Size(75, 23);
            this.button_Connect.TabIndex = 0;
            this.button_Connect.Text = "连接";
            this.button_Connect.UseVisualStyleBackColor = true;
            this.button_Connect.Click += new System.EventHandler(this.button_Connect_Click);
            // 
            // TcpClientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(476, 399);
            this.Controls.Add(this.splitContainer1);
            this.Name = "TcpClientForm";
            this.Text = "Tcp客户端";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TcpClientForm_FormClosing);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PropertyGrid propertyGrid1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.RichTextBox richTextBox_ClientLog;
        private System.Windows.Forms.Button button_ClientSend;
        private System.Windows.Forms.TextBox textBox_Info;
        private System.Windows.Forms.Button button_DisConnect;
        private System.Windows.Forms.Button button_Connect;
    }
}