namespace D_AOISystem
{
    partial class FormAutoDeleteDir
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbx_autoDeleteDir = new System.Windows.Forms.ListBox();
            this.btn_addDirPath = new System.Windows.Forms.Button();
            this.fbg_selectDeleteDir = new System.Windows.Forms.FolderBrowserDialog();
            this.btn_saveSetting = new System.Windows.Forms.Button();
            this.btn_DeleteDirPath = new System.Windows.Forms.Button();
            this.nud_saveDay = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.nud_deleteTimeMinute = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nud_deleteTimeHour = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_saveDay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_deleteTimeMinute)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_deleteTimeHour)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbx_autoDeleteDir);
            this.groupBox1.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(550, 394);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "自动删除文件夹列表";
            // 
            // lbx_autoDeleteDir
            // 
            this.lbx_autoDeleteDir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_autoDeleteDir.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold);
            this.lbx_autoDeleteDir.FormattingEnabled = true;
            this.lbx_autoDeleteDir.ItemHeight = 20;
            this.lbx_autoDeleteDir.Location = new System.Drawing.Point(3, 26);
            this.lbx_autoDeleteDir.Name = "lbx_autoDeleteDir";
            this.lbx_autoDeleteDir.Size = new System.Drawing.Size(544, 365);
            this.lbx_autoDeleteDir.TabIndex = 0;
            // 
            // btn_addDirPath
            // 
            this.btn_addDirPath.Location = new System.Drawing.Point(581, 232);
            this.btn_addDirPath.Name = "btn_addDirPath";
            this.btn_addDirPath.Size = new System.Drawing.Size(252, 53);
            this.btn_addDirPath.TabIndex = 1;
            this.btn_addDirPath.Text = "添加路径";
            this.btn_addDirPath.UseVisualStyleBackColor = true;
            this.btn_addDirPath.Click += new System.EventHandler(this.btn_addDirPath_Click);
            // 
            // btn_saveSetting
            // 
            this.btn_saveSetting.Location = new System.Drawing.Point(581, 350);
            this.btn_saveSetting.Name = "btn_saveSetting";
            this.btn_saveSetting.Size = new System.Drawing.Size(252, 53);
            this.btn_saveSetting.TabIndex = 2;
            this.btn_saveSetting.Text = "保存设置";
            this.btn_saveSetting.UseVisualStyleBackColor = true;
            this.btn_saveSetting.Click += new System.EventHandler(this.btn_saveSetting_Click);
            // 
            // btn_DeleteDirPath
            // 
            this.btn_DeleteDirPath.Location = new System.Drawing.Point(581, 291);
            this.btn_DeleteDirPath.Name = "btn_DeleteDirPath";
            this.btn_DeleteDirPath.Size = new System.Drawing.Size(252, 53);
            this.btn_DeleteDirPath.TabIndex = 3;
            this.btn_DeleteDirPath.Text = "删除指定路径";
            this.btn_DeleteDirPath.UseVisualStyleBackColor = true;
            this.btn_DeleteDirPath.Click += new System.EventHandler(this.btn_DeleteDirPath_Click);
            // 
            // nud_saveDay
            // 
            this.nud_saveDay.Location = new System.Drawing.Point(697, 47);
            this.nud_saveDay.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_saveDay.Name = "nud_saveDay";
            this.nud_saveDay.Size = new System.Drawing.Size(54, 21);
            this.nud_saveDay.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12F);
            this.label1.Location = new System.Drawing.Point(578, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "文件保存时间:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F);
            this.label2.Location = new System.Drawing.Point(757, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(24, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "天";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F);
            this.label5.Location = new System.Drawing.Point(765, 128);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(24, 16);
            this.label5.TabIndex = 16;
            this.label5.Text = "分";
            // 
            // nud_deleteTimeMinute
            // 
            this.nud_deleteTimeMinute.Location = new System.Drawing.Point(723, 125);
            this.nud_deleteTimeMinute.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.nud_deleteTimeMinute.Name = "nud_deleteTimeMinute";
            this.nud_deleteTimeMinute.Size = new System.Drawing.Size(40, 21);
            this.nud_deleteTimeMinute.TabIndex = 15;
            this.nud_deleteTimeMinute.ValueChanged += new System.EventHandler(this.nud_deleteTimeMinute_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 12F);
            this.label4.Location = new System.Drawing.Point(701, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(24, 16);
            this.label4.TabIndex = 14;
            this.label4.Text = "时";
            // 
            // nud_deleteTimeHour
            // 
            this.nud_deleteTimeHour.Location = new System.Drawing.Point(655, 125);
            this.nud_deleteTimeHour.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.nud_deleteTimeHour.Name = "nud_deleteTimeHour";
            this.nud_deleteTimeHour.Size = new System.Drawing.Size(45, 21);
            this.nud_deleteTimeHour.TabIndex = 13;
            this.nud_deleteTimeHour.ValueChanged += new System.EventHandler(this.nud_deleteTimeHour_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 12F);
            this.label3.Location = new System.Drawing.Point(578, 128);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 16);
            this.label3.TabIndex = 12;
            this.label3.Text = "删除时间:";
            // 
            // FormAutoDeleteDir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(845, 421);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.nud_deleteTimeMinute);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nud_deleteTimeHour);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nud_saveDay);
            this.Controls.Add(this.btn_DeleteDirPath);
            this.Controls.Add(this.btn_saveSetting);
            this.Controls.Add(this.btn_addDirPath);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormAutoDeleteDir";
            this.Text = "FormAutoDeleteDir";
            this.Load += new System.EventHandler(this.FormAutoDeleteDir_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_saveDay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_deleteTimeMinute)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_deleteTimeHour)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox lbx_autoDeleteDir;
        private System.Windows.Forms.Button btn_addDirPath;
        private System.Windows.Forms.FolderBrowserDialog fbg_selectDeleteDir;
        private System.Windows.Forms.Button btn_saveSetting;
        private System.Windows.Forms.Button btn_DeleteDirPath;
        private System.Windows.Forms.NumericUpDown nud_saveDay;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nud_deleteTimeMinute;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nud_deleteTimeHour;
        private System.Windows.Forms.Label label3;
    }
}