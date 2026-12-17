namespace PublicFuctionMeth.FileDelete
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
            this.btn_DeleteDirPath = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.ppgt_fileDeleteItemParam = new System.Windows.Forms.PropertyGrid();
            this.label5 = new System.Windows.Forms.Label();
            this.nud_deleteTimeMinute = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nud_deleteTimeHour = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_deleteTimeMinute)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_deleteTimeHour)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbx_autoDeleteDir);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(419, 557);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "文件夹列表";
            // 
            // lbx_autoDeleteDir
            // 
            this.lbx_autoDeleteDir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_autoDeleteDir.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold);
            this.lbx_autoDeleteDir.FormattingEnabled = true;
            this.lbx_autoDeleteDir.ItemHeight = 20;
            this.lbx_autoDeleteDir.Location = new System.Drawing.Point(3, 26);
            this.lbx_autoDeleteDir.Name = "lbx_autoDeleteDir";
            this.lbx_autoDeleteDir.Size = new System.Drawing.Size(413, 528);
            this.lbx_autoDeleteDir.TabIndex = 0;
            this.lbx_autoDeleteDir.SelectedIndexChanged += new System.EventHandler(this.lbx_autoDeleteDir_SelectedIndexChanged);
            // 
            // btn_addDirPath
            // 
            this.btn_addDirPath.Location = new System.Drawing.Point(22, 62);
            this.btn_addDirPath.Name = "btn_addDirPath";
            this.btn_addDirPath.Size = new System.Drawing.Size(109, 53);
            this.btn_addDirPath.TabIndex = 1;
            this.btn_addDirPath.Text = "添加路径";
            this.btn_addDirPath.UseVisualStyleBackColor = true;
            this.btn_addDirPath.Click += new System.EventHandler(this.btn_addDirPath_Click);
            // 
            // btn_DeleteDirPath
            // 
            this.btn_DeleteDirPath.Location = new System.Drawing.Point(137, 62);
            this.btn_DeleteDirPath.Name = "btn_DeleteDirPath";
            this.btn_DeleteDirPath.Size = new System.Drawing.Size(109, 53);
            this.btn_DeleteDirPath.TabIndex = 3;
            this.btn_DeleteDirPath.Text = "删除指定路径";
            this.btn_DeleteDirPath.UseVisualStyleBackColor = true;
            this.btn_DeleteDirPath.Click += new System.EventHandler(this.btn_DeleteDirPath_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(999, 557);
            this.splitContainer1.SplitterDistance = 419;
            this.splitContainer1.TabIndex = 17;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.ppgt_fileDeleteItemParam);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.label5);
            this.splitContainer2.Panel2.Controls.Add(this.nud_deleteTimeMinute);
            this.splitContainer2.Panel2.Controls.Add(this.label4);
            this.splitContainer2.Panel2.Controls.Add(this.nud_deleteTimeHour);
            this.splitContainer2.Panel2.Controls.Add(this.label3);
            this.splitContainer2.Panel2.Controls.Add(this.btn_addDirPath);
            this.splitContainer2.Panel2.Controls.Add(this.btn_DeleteDirPath);
            this.splitContainer2.Size = new System.Drawing.Size(576, 557);
            this.splitContainer2.SplitterDistance = 306;
            this.splitContainer2.TabIndex = 0;
            // 
            // ppgt_fileDeleteItemParam
            // 
            this.ppgt_fileDeleteItemParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_fileDeleteItemParam.Location = new System.Drawing.Point(0, 0);
            this.ppgt_fileDeleteItemParam.Name = "ppgt_fileDeleteItemParam";
            this.ppgt_fileDeleteItemParam.Size = new System.Drawing.Size(576, 306);
            this.ppgt_fileDeleteItemParam.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 12F);
            this.label5.Location = new System.Drawing.Point(212, 15);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(24, 16);
            this.label5.TabIndex = 21;
            this.label5.Text = "分";
            // 
            // nud_deleteTimeMinute
            // 
            this.nud_deleteTimeMinute.Location = new System.Drawing.Point(170, 12);
            this.nud_deleteTimeMinute.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.nud_deleteTimeMinute.Name = "nud_deleteTimeMinute";
            this.nud_deleteTimeMinute.Size = new System.Drawing.Size(40, 21);
            this.nud_deleteTimeMinute.TabIndex = 20;
            this.nud_deleteTimeMinute.ValueChanged += new System.EventHandler(this.nud_deleteTimeMinute_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 12F);
            this.label4.Location = new System.Drawing.Point(148, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(24, 16);
            this.label4.TabIndex = 19;
            this.label4.Text = "时";
            // 
            // nud_deleteTimeHour
            // 
            this.nud_deleteTimeHour.Location = new System.Drawing.Point(102, 12);
            this.nud_deleteTimeHour.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.nud_deleteTimeHour.Name = "nud_deleteTimeHour";
            this.nud_deleteTimeHour.Size = new System.Drawing.Size(45, 21);
            this.nud_deleteTimeHour.TabIndex = 18;
            this.nud_deleteTimeHour.ValueChanged += new System.EventHandler(this.nud_deleteTimeHour_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 12F);
            this.label3.Location = new System.Drawing.Point(25, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 16);
            this.label3.TabIndex = 17;
            this.label3.Text = "删除时间:";
            // 
            // FormAutoDeleteDir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(999, 557);
            this.Controls.Add(this.splitContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormAutoDeleteDir";
            this.Text = "FormAutoDeleteDir";
            this.Load += new System.EventHandler(this.FormAutoDeleteDir_Load);
            this.groupBox1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_deleteTimeMinute)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_deleteTimeHour)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox lbx_autoDeleteDir;
        private System.Windows.Forms.Button btn_addDirPath;
        private System.Windows.Forms.FolderBrowserDialog fbg_selectDeleteDir;
        private System.Windows.Forms.Button btn_DeleteDirPath;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.PropertyGrid ppgt_fileDeleteItemParam;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nud_deleteTimeMinute;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nud_deleteTimeHour;
        private System.Windows.Forms.Label label3;
    }
}