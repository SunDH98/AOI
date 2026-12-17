namespace D_AOISystem
{
    partial class FormImageDisp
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

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormImageDisp));
            this.toolStrip_MainStrip = new System.Windows.Forms.ToolStrip();
            this.tsbtn_inWork = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_outWork = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtn_continueFont = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_SingleCaptureFont = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_SaveImage = new System.Windows.Forms.ToolStripButton();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.hWindow_Final2 = new ViewWindow.HWindow_Final();
            this.hWindow_Final1 = new ViewWindow.HWindow_Final();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.gbx_fontImg = new System.Windows.Forms.GroupBox();
            this.ckb_fontImgScan = new System.Windows.Forms.CheckBox();
            this.tsbtn_LoadGroupImage = new System.Windows.Forms.ToolStripButton();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.toolStrip_MainStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip_MainStrip
            // 
            this.toolStrip_MainStrip.BackColor = System.Drawing.Color.DarkGray;
            this.toolStrip_MainStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip_MainStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtn_inWork,
            this.tsbtn_outWork,
            this.toolStripSeparator1,
            this.tsbtn_continueFont,
            this.tsbtn_SingleCaptureFont,
            this.tsbtn_SaveImage,
            this.tsbtn_LoadGroupImage});
            this.toolStrip_MainStrip.Location = new System.Drawing.Point(0, 0);
            this.toolStrip_MainStrip.Name = "toolStrip_MainStrip";
            this.toolStrip_MainStrip.Size = new System.Drawing.Size(1398, 103);
            this.toolStrip_MainStrip.TabIndex = 1;
            this.toolStrip_MainStrip.Text = "toolStrip1";
            // 
            // tsbtn_inWork
            // 
            this.tsbtn_inWork.AutoSize = false;
            this.tsbtn_inWork.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_inWork.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_inWork.Image")));
            this.tsbtn_inWork.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_inWork.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_inWork.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_inWork.Name = "tsbtn_inWork";
            this.tsbtn_inWork.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_inWork.Text = "进片";
            this.tsbtn_inWork.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_inWork.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_inWork.Click += new System.EventHandler(this.tsbtn_inWork_Click);
            // 
            // tsbtn_outWork
            // 
            this.tsbtn_outWork.AutoSize = false;
            this.tsbtn_outWork.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_outWork.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_outWork.Image")));
            this.tsbtn_outWork.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_outWork.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_outWork.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_outWork.Name = "tsbtn_outWork";
            this.tsbtn_outWork.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_outWork.Text = "退片";
            this.tsbtn_outWork.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_outWork.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_outWork.Click += new System.EventHandler(this.tsbtn_outWork_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 103);
            // 
            // tsbtn_continueFont
            // 
            this.tsbtn_continueFont.AutoSize = false;
            this.tsbtn_continueFont.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_continueFont.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_continueFont.Image")));
            this.tsbtn_continueFont.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_continueFont.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_continueFont.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_continueFont.Name = "tsbtn_continueFont";
            this.tsbtn_continueFont.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_continueFont.Text = "连续采图";
            this.tsbtn_continueFont.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_continueFont.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_continueFont.Click += new System.EventHandler(this.tsbtn_continueFont_Click);
            // 
            // tsbtn_SingleCaptureFont
            // 
            this.tsbtn_SingleCaptureFont.AutoSize = false;
            this.tsbtn_SingleCaptureFont.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_SingleCaptureFont.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_SingleCaptureFont.Image")));
            this.tsbtn_SingleCaptureFont.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_SingleCaptureFont.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_SingleCaptureFont.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_SingleCaptureFont.Name = "tsbtn_SingleCaptureFont";
            this.tsbtn_SingleCaptureFont.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_SingleCaptureFont.Text = "单张采图";
            this.tsbtn_SingleCaptureFont.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_SingleCaptureFont.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_SingleCaptureFont.Click += new System.EventHandler(this.tsbtn_SingleCaptureFont_Click);
            // 
            // tsbtn_SaveImage
            // 
            this.tsbtn_SaveImage.AutoSize = false;
            this.tsbtn_SaveImage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_SaveImage.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_SaveImage.Image")));
            this.tsbtn_SaveImage.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_SaveImage.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_SaveImage.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_SaveImage.Name = "tsbtn_SaveImage";
            this.tsbtn_SaveImage.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_SaveImage.Text = "存图";
            this.tsbtn_SaveImage.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_SaveImage.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_SaveImage.Click += new System.EventHandler(this.tsbtn_SaveImage_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 103);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tableLayoutPanel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1398, 817);
            this.splitContainer1.SplitterDistance = 738;
            this.splitContainer1.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.Controls.Add(this.hWindow_Final2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.hWindow_Final1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1398, 738);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // hWindow_Final2
            // 
            this.hWindow_Final2.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final2.IsbarVisible = true;
            this.hWindow_Final2.Location = new System.Drawing.Point(838, 3);
            this.hWindow_Final2.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.hWindow_Final2.Name = "hWindow_Final2";
            this.hWindow_Final2.Size = new System.Drawing.Size(560, 735);
            this.hWindow_Final2.TabIndex = 3;
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final1.IsbarVisible = true;
            this.hWindow_Final1.Location = new System.Drawing.Point(0, 3);
            this.hWindow_Final1.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(838, 735);
            this.hWindow_Final1.TabIndex = 2;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.gbx_fontImg);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.ckb_fontImgScan);
            this.splitContainer2.Size = new System.Drawing.Size(1398, 75);
            this.splitContainer2.SplitterDistance = 1325;
            this.splitContainer2.TabIndex = 5;
            // 
            // gbx_fontImg
            // 
            this.gbx_fontImg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_fontImg.Location = new System.Drawing.Point(0, 0);
            this.gbx_fontImg.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_fontImg.Name = "gbx_fontImg";
            this.gbx_fontImg.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_fontImg.Size = new System.Drawing.Size(1325, 75);
            this.gbx_fontImg.TabIndex = 3;
            this.gbx_fontImg.TabStop = false;
            this.gbx_fontImg.Text = "正检图";
            // 
            // ckb_fontImgScan
            // 
            this.ckb_fontImgScan.AutoSize = true;
            this.ckb_fontImgScan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ckb_fontImgScan.Location = new System.Drawing.Point(0, 0);
            this.ckb_fontImgScan.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_fontImgScan.Name = "ckb_fontImgScan";
            this.ckb_fontImgScan.Size = new System.Drawing.Size(69, 75);
            this.ckb_fontImgScan.TabIndex = 4;
            this.ckb_fontImgScan.Text = "查看";
            this.ckb_fontImgScan.UseVisualStyleBackColor = true;
            // 
            // tsbtn_LoadGroupImage
            // 
            this.tsbtn_LoadGroupImage.AutoSize = false;
            this.tsbtn_LoadGroupImage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.tsbtn_LoadGroupImage.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_LoadGroupImage.Image")));
            this.tsbtn_LoadGroupImage.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.tsbtn_LoadGroupImage.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsbtn_LoadGroupImage.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_LoadGroupImage.Name = "tsbtn_LoadGroupImage";
            this.tsbtn_LoadGroupImage.Size = new System.Drawing.Size(70, 100);
            this.tsbtn_LoadGroupImage.Text = "载图";
            this.tsbtn_LoadGroupImage.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.tsbtn_LoadGroupImage.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.tsbtn_LoadGroupImage.Click += new System.EventHandler(this.tsbtn_LoadGroupImage_Click);
            // 
            // FormImageDisp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.toolStrip_MainStrip);
            this.Name = "FormImageDisp";
            this.Size = new System.Drawing.Size(1398, 920);
            this.toolStrip_MainStrip.ResumeLayout(false);
            this.toolStrip_MainStrip.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip_MainStrip;
        private System.Windows.Forms.ToolStripButton tsbtn_inWork;
        private System.Windows.Forms.ToolStripButton tsbtn_outWork;
        private System.Windows.Forms.ToolStripButton tsbtn_continueFont;
        private System.Windows.Forms.ToolStripButton tsbtn_SingleCaptureFont;
        private System.Windows.Forms.ToolStripButton tsbtn_SaveImage;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox gbx_fontImg;
        private System.Windows.Forms.CheckBox ckb_fontImgScan;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private ViewWindow.HWindow_Final hWindow_Final1;
        private ViewWindow.HWindow_Final hWindow_Final2;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbtn_LoadGroupImage;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
    }
}
