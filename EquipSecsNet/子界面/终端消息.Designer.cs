namespace EquipSecsNet
{
    partial class TerminalMessagesView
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
            this.label2 = new System.Windows.Forms.Label();
            this.listViewHistory = new System.Windows.Forms.ListView();
            this.textBoxMessage = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxSendMsg = new System.Windows.Forms.TextBox();
            this.buttonEnsureMsg = new System.Windows.Forms.Button();
            this.buttonSendMsg = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(0, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(1180, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "设备发生故障后，主动发送故障ID和故障清除通知";
            // 
            // listViewHistory
            // 
            this.listViewHistory.GridLines = true;
            this.listViewHistory.Location = new System.Drawing.Point(0, 490);
            this.listViewHistory.Name = "listViewHistory";
            this.listViewHistory.Size = new System.Drawing.Size(1180, 150);
            this.listViewHistory.TabIndex = 9;
            this.listViewHistory.UseCompatibleStateImageBehavior = false;
            this.listViewHistory.View = System.Windows.Forms.View.Details;
            // 
            // textBoxMessage
            // 
            this.textBoxMessage.Location = new System.Drawing.Point(20, 80);
            this.textBoxMessage.Multiline = true;
            this.textBoxMessage.Name = "textBoxMessage";
            this.textBoxMessage.Size = new System.Drawing.Size(600, 150);
            this.textBoxMessage.TabIndex = 97;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 16);
            this.label1.TabIndex = 98;
            this.label1.Text = "Host发送过来的消息";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 260);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 16);
            this.label3.TabIndex = 100;
            this.label3.Text = "主动发送消息";
            // 
            // textBoxSendMsg
            // 
            this.textBoxSendMsg.Location = new System.Drawing.Point(20, 290);
            this.textBoxSendMsg.Multiline = true;
            this.textBoxSendMsg.Name = "textBoxSendMsg";
            this.textBoxSendMsg.Size = new System.Drawing.Size(600, 150);
            this.textBoxSendMsg.TabIndex = 99;
            // 
            // buttonEnsureMsg
            // 
            this.buttonEnsureMsg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(213)))), ((int)(((byte)(234)))));
            this.buttonEnsureMsg.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonEnsureMsg.Location = new System.Drawing.Point(675, 200);
            this.buttonEnsureMsg.Name = "buttonEnsureMsg";
            this.buttonEnsureMsg.Size = new System.Drawing.Size(100, 30);
            this.buttonEnsureMsg.TabIndex = 127;
            this.buttonEnsureMsg.Text = "确认信息";
            this.buttonEnsureMsg.UseVisualStyleBackColor = false;
            this.buttonEnsureMsg.Click += new System.EventHandler(this.buttonEnsureMsg_Click);
            // 
            // buttonSendMsg
            // 
            this.buttonSendMsg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(213)))), ((int)(((byte)(234)))));
            this.buttonSendMsg.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonSendMsg.Location = new System.Drawing.Point(675, 410);
            this.buttonSendMsg.Name = "buttonSendMsg";
            this.buttonSendMsg.Size = new System.Drawing.Size(100, 30);
            this.buttonSendMsg.TabIndex = 128;
            this.buttonSendMsg.Text = "发送信息";
            this.buttonSendMsg.UseVisualStyleBackColor = false;
            this.buttonSendMsg.Click += new System.EventHandler(this.buttonSendMsg_Click);
            // 
            // TerminalMessagesView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 640);
            this.Controls.Add(this.buttonSendMsg);
            this.Controls.Add(this.buttonEnsureMsg);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxSendMsg);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxMessage);
            this.Controls.Add(this.listViewHistory);
            this.Controls.Add(this.label2);
            this.Font = new System.Drawing.Font("宋体", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "TerminalMessagesView";
            this.Text = "EventView";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListView listViewHistory;
        private System.Windows.Forms.TextBox textBoxMessage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxSendMsg;
        private System.Windows.Forms.Button buttonEnsureMsg;
        private System.Windows.Forms.Button buttonSendMsg;

    }
}