namespace EquipSecsNet
{
    partial class RecipeView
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
            this.textBoxRecipeDir = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.buttonSelectRecipeDir = new System.Windows.Forms.Button();
            this.listBoxProcessProgram = new System.Windows.Forms.ListBox();
            this.buttonResfeshRecipeList = new System.Windows.Forms.Button();
            this.buttonUpload = new System.Windows.Forms.Button();
            this.buttonDownload = new System.Windows.Forms.Button();
            this.checkBoxAllowDowmload = new System.Windows.Forms.CheckBox();
            this.checkBoxRecipeIsFile = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(0, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(1170, 30);
            this.label2.TabIndex = 8;
            this.label2.Text = "设备加个产品时候所使用的参数";
            // 
            // listViewHistory
            // 
            this.listViewHistory.GridLines = true;
            this.listViewHistory.Location = new System.Drawing.Point(0, 490);
            this.listViewHistory.Name = "listViewHistory";
            this.listViewHistory.Size = new System.Drawing.Size(1180, 150);
            this.listViewHistory.TabIndex = 31;
            this.listViewHistory.UseCompatibleStateImageBehavior = false;
            this.listViewHistory.View = System.Windows.Forms.View.Details;
            // 
            // textBoxRecipeDir
            // 
            this.textBoxRecipeDir.Location = new System.Drawing.Point(150, 60);
            this.textBoxRecipeDir.Multiline = true;
            this.textBoxRecipeDir.Name = "textBoxRecipeDir";
            this.textBoxRecipeDir.Size = new System.Drawing.Size(600, 30);
            this.textBoxRecipeDir.TabIndex = 93;
            this.textBoxRecipeDir.Text = "D:\\";
            // 
            // label13
            // 
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label13.Location = new System.Drawing.Point(50, 60);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(101, 30);
            this.label13.TabIndex = 94;
            this.label13.Text = "配方路径";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonSelectRecipeDir
            // 
            this.buttonSelectRecipeDir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(213)))), ((int)(((byte)(234)))));
            this.buttonSelectRecipeDir.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonSelectRecipeDir.Location = new System.Drawing.Point(750, 60);
            this.buttonSelectRecipeDir.Name = "buttonSelectRecipeDir";
            this.buttonSelectRecipeDir.Size = new System.Drawing.Size(100, 30);
            this.buttonSelectRecipeDir.TabIndex = 134;
            this.buttonSelectRecipeDir.Text = "...";
            this.buttonSelectRecipeDir.UseVisualStyleBackColor = false;
            this.buttonSelectRecipeDir.Click += new System.EventHandler(this.buttonSelectRecipeDir_Click);
            // 
            // listBoxProcessProgram
            // 
            this.listBoxProcessProgram.FormattingEnabled = true;
            this.listBoxProcessProgram.ItemHeight = 16;
            this.listBoxProcessProgram.Location = new System.Drawing.Point(50, 100);
            this.listBoxProcessProgram.Name = "listBoxProcessProgram";
            this.listBoxProcessProgram.Size = new System.Drawing.Size(800, 260);
            this.listBoxProcessProgram.TabIndex = 135;
            // 
            // buttonResfeshRecipeList
            // 
            this.buttonResfeshRecipeList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(213)))), ((int)(((byte)(234)))));
            this.buttonResfeshRecipeList.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonResfeshRecipeList.Location = new System.Drawing.Point(50, 440);
            this.buttonResfeshRecipeList.Name = "buttonResfeshRecipeList";
            this.buttonResfeshRecipeList.Size = new System.Drawing.Size(100, 30);
            this.buttonResfeshRecipeList.TabIndex = 136;
            this.buttonResfeshRecipeList.Text = "刷新";
            this.buttonResfeshRecipeList.UseVisualStyleBackColor = false;
            this.buttonResfeshRecipeList.Click += new System.EventHandler(this.buttonResfeshRecipeList_Click);
            // 
            // buttonUpload
            // 
            this.buttonUpload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(213)))), ((int)(((byte)(234)))));
            this.buttonUpload.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonUpload.Location = new System.Drawing.Point(200, 440);
            this.buttonUpload.Name = "buttonUpload";
            this.buttonUpload.Size = new System.Drawing.Size(100, 30);
            this.buttonUpload.TabIndex = 137;
            this.buttonUpload.Text = "上传";
            this.buttonUpload.UseVisualStyleBackColor = false;
            this.buttonUpload.Click += new System.EventHandler(this.buttonUpload_Click);
            // 
            // buttonDownload
            // 
            this.buttonDownload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(213)))), ((int)(((byte)(234)))));
            this.buttonDownload.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonDownload.Location = new System.Drawing.Point(350, 440);
            this.buttonDownload.Name = "buttonDownload";
            this.buttonDownload.Size = new System.Drawing.Size(100, 30);
            this.buttonDownload.TabIndex = 138;
            this.buttonDownload.Text = "下载";
            this.buttonDownload.UseVisualStyleBackColor = false;
            this.buttonDownload.Click += new System.EventHandler(this.buttonDownload_Click);
            // 
            // checkBoxAllowDowmload
            // 
            this.checkBoxAllowDowmload.AutoSize = true;
            this.checkBoxAllowDowmload.Location = new System.Drawing.Point(50, 370);
            this.checkBoxAllowDowmload.Name = "checkBoxAllowDowmload";
            this.checkBoxAllowDowmload.Size = new System.Drawing.Size(123, 20);
            this.checkBoxAllowDowmload.TabIndex = 139;
            this.checkBoxAllowDowmload.Text = "允许主机下载";
            this.checkBoxAllowDowmload.UseVisualStyleBackColor = true;
            this.checkBoxAllowDowmload.CheckedChanged += new System.EventHandler(this.checkBoxAllowDowmload_CheckedChanged);
            // 
            // checkBoxRecipeIsFile
            // 
            this.checkBoxRecipeIsFile.AutoSize = true;
            this.checkBoxRecipeIsFile.Location = new System.Drawing.Point(50, 400);
            this.checkBoxRecipeIsFile.Name = "checkBoxRecipeIsFile";
            this.checkBoxRecipeIsFile.Size = new System.Drawing.Size(555, 20);
            this.checkBoxRecipeIsFile.TabIndex = 140;
            this.checkBoxRecipeIsFile.Text = "配方存储方式。（打勾：配方是文件夹方式存储。不勾：配方是单个文件）";
            this.checkBoxRecipeIsFile.UseVisualStyleBackColor = true;
            this.checkBoxRecipeIsFile.CheckedChanged += new System.EventHandler(this.checkBoxRecipeIsFile_CheckedChanged);
            // 
            // RecipeView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 640);
            this.Controls.Add(this.checkBoxRecipeIsFile);
            this.Controls.Add(this.checkBoxAllowDowmload);
            this.Controls.Add(this.buttonDownload);
            this.Controls.Add(this.buttonUpload);
            this.Controls.Add(this.buttonResfeshRecipeList);
            this.Controls.Add(this.listBoxProcessProgram);
            this.Controls.Add(this.buttonSelectRecipeDir);
            this.Controls.Add(this.textBoxRecipeDir);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.listViewHistory);
            this.Controls.Add(this.label2);
            this.Font = new System.Drawing.Font("宋体", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "RecipeView";
            this.Text = "EventView";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListView listViewHistory;
        private System.Windows.Forms.TextBox textBoxRecipeDir;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button buttonSelectRecipeDir;
        private System.Windows.Forms.ListBox listBoxProcessProgram;
        private System.Windows.Forms.Button buttonResfeshRecipeList;
        private System.Windows.Forms.Button buttonUpload;
        private System.Windows.Forms.Button buttonDownload;
        private System.Windows.Forms.CheckBox checkBoxAllowDowmload;
        private System.Windows.Forms.CheckBox checkBoxRecipeIsFile;
    }
}