namespace D_AOISystem
{
    partial class FormWaferAlignCheck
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
            this.hWindow_Final1 = new ViewWindow.HWindow_Final();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.ppgt_param = new System.Windows.Forms.PropertyGrid();
            this.gbx_Data = new System.Windows.Forms.GroupBox();
            this.tvw_Data = new System.Windows.Forms.TreeView();
            this.btn_dealImg = new System.Windows.Forms.Button();
            this.btn_readImg = new System.Windows.Forms.Button();
            this.btn_drawRec = new System.Windows.Forms.Button();
            this.btn_test = new System.Windows.Forms.Button();
            this.comboBox_choice = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.gbx_Data.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.hWindow_Final1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1302, 748);
            this.splitContainer1.SplitterDistance = 1085;
            this.splitContainer1.TabIndex = 0;
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final1.IsbarVisible = true;
            this.hWindow_Final1.Location = new System.Drawing.Point(0, 0);
            this.hWindow_Final1.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(1085, 748);
            this.hWindow_Final1.TabIndex = 2;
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
            this.splitContainer2.Panel1.Controls.Add(this.ppgt_param);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.label1);
            this.splitContainer2.Panel2.Controls.Add(this.comboBox_choice);
            this.splitContainer2.Panel2.Controls.Add(this.gbx_Data);
            this.splitContainer2.Panel2.Controls.Add(this.btn_dealImg);
            this.splitContainer2.Panel2.Controls.Add(this.btn_test);
            this.splitContainer2.Panel2.Controls.Add(this.btn_readImg);
            this.splitContainer2.Panel2.Controls.Add(this.btn_drawRec);
            this.splitContainer2.Size = new System.Drawing.Size(213, 748);
            this.splitContainer2.SplitterDistance = 408;
            this.splitContainer2.TabIndex = 0;
            // 
            // ppgt_param
            // 
            this.ppgt_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_param.Location = new System.Drawing.Point(0, 0);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.Size = new System.Drawing.Size(213, 408);
            this.ppgt_param.TabIndex = 0;
            // 
            // gbx_Data
            // 
            this.gbx_Data.Controls.Add(this.tvw_Data);
            this.gbx_Data.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gbx_Data.Location = new System.Drawing.Point(0, 80);
            this.gbx_Data.Name = "gbx_Data";
            this.gbx_Data.Size = new System.Drawing.Size(213, 225);
            this.gbx_Data.TabIndex = 6;
            this.gbx_Data.TabStop = false;
            this.gbx_Data.Text = "处理信息";
            // 
            // tvw_Data
            // 
            this.tvw_Data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvw_Data.Location = new System.Drawing.Point(3, 17);
            this.tvw_Data.Name = "tvw_Data";
            this.tvw_Data.Size = new System.Drawing.Size(207, 205);
            this.tvw_Data.TabIndex = 0;
            // 
            // btn_dealImg
            // 
            this.btn_dealImg.Location = new System.Drawing.Point(126, 3);
            this.btn_dealImg.Name = "btn_dealImg";
            this.btn_dealImg.Size = new System.Drawing.Size(75, 23);
            this.btn_dealImg.TabIndex = 4;
            this.btn_dealImg.Text = "预处理";
            this.btn_dealImg.UseVisualStyleBackColor = true;
            this.btn_dealImg.Click += new System.EventHandler(this.Btn_dealImg_Click);
            // 
            // btn_readImg
            // 
            this.btn_readImg.Location = new System.Drawing.Point(5, 3);
            this.btn_readImg.Name = "btn_readImg";
            this.btn_readImg.Size = new System.Drawing.Size(75, 23);
            this.btn_readImg.TabIndex = 1;
            this.btn_readImg.Text = "读取图片";
            this.btn_readImg.UseVisualStyleBackColor = true;
            this.btn_readImg.Click += new System.EventHandler(this.Btn_readImg_Click);
            // 
            // btn_drawRec
            // 
            this.btn_drawRec.Location = new System.Drawing.Point(126, 32);
            this.btn_drawRec.Name = "btn_drawRec";
            this.btn_drawRec.Size = new System.Drawing.Size(75, 23);
            this.btn_drawRec.TabIndex = 0;
            this.btn_drawRec.Text = "画区域";
            this.btn_drawRec.UseVisualStyleBackColor = true;
            this.btn_drawRec.Click += new System.EventHandler(this.Btn_drawRec_Click);
            // 
            // btn_test
            // 
            this.btn_test.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_test.Location = new System.Drawing.Point(0, 305);
            this.btn_test.Name = "btn_test";
            this.btn_test.Size = new System.Drawing.Size(213, 31);
            this.btn_test.TabIndex = 2;
            this.btn_test.Text = "测试";
            this.btn_test.UseVisualStyleBackColor = true;
            this.btn_test.Click += new System.EventHandler(this.Btn_test_Click);
            // 
            // comboBox_choice
            // 
            this.comboBox_choice.FormattingEnabled = true;
            this.comboBox_choice.Items.AddRange(new object[] {
            "平边测试",
            "找大晶体切割道"});
            this.comboBox_choice.Location = new System.Drawing.Point(98, 61);
            this.comboBox_choice.Name = "comboBox_choice";
            this.comboBox_choice.Size = new System.Drawing.Size(103, 20);
            this.comboBox_choice.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 65);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 12);
            this.label1.TabIndex = 8;
            this.label1.Text = "当前测试项:";
            // 
            // FormWaferAlignCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1302, 748);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormWaferAlignCheck";
            this.Text = "FormWaferAlignCheck";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormWaferAlignCheck_FormClosing);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.gbx_Data.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private ViewWindow.HWindow_Final hWindow_Final1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.PropertyGrid ppgt_param;
        private System.Windows.Forms.Button btn_drawRec;
        private System.Windows.Forms.Button btn_readImg;
        private System.Windows.Forms.Button btn_dealImg;
        private System.Windows.Forms.GroupBox gbx_Data;
        private System.Windows.Forms.TreeView tvw_Data;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox_choice;
        private System.Windows.Forms.Button btn_test;
    }
}