namespace SubInspectStation.View
{
    partial class ReviewStationView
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
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ppgt_cryFuctionParam = new System.Windows.Forms.PropertyGrid();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.btn_focusSet = new System.Windows.Forms.Button();
            this.cbx_enableMovePlat = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tbp_move = new System.Windows.Forms.TabPage();
            this.tbp_lightControl = new System.Windows.Forms.TabPage();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tbp_mainCamera = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_saveImage = new System.Windows.Forms.Button();
            this.hw_sub = new ViewWindow.HWindow_Final();
            this.btn_continueMain = new System.Windows.Forms.Button();
            this.btn_snapMain = new System.Windows.Forms.Button();
            this.gbx_mainImageChannel = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tbp_mainCamera.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 345F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.tableLayoutPanel2.Controls.Add(this.splitContainer2, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.tabControl1, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1520, 773);
            this.tableLayoutPanel2.TabIndex = 4;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ppgt_cryFuctionParam);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(296, 717);
            this.groupBox2.TabIndex = 22;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "参数";
            // 
            // ppgt_cryFuctionParam
            // 
            this.ppgt_cryFuctionParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_cryFuctionParam.Location = new System.Drawing.Point(2, 16);
            this.ppgt_cryFuctionParam.Margin = new System.Windows.Forms.Padding(2);
            this.ppgt_cryFuctionParam.Name = "ppgt_cryFuctionParam";
            this.ppgt_cryFuctionParam.Size = new System.Drawing.Size(292, 699);
            this.ppgt_cryFuctionParam.TabIndex = 0;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer2.Location = new System.Drawing.Point(1222, 2);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.groupBox2);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.btn_focusSet);
            this.splitContainer2.Panel2.Controls.Add(this.cbx_enableMovePlat);
            this.splitContainer2.Size = new System.Drawing.Size(296, 769);
            this.splitContainer2.SplitterDistance = 717;
            this.splitContainer2.SplitterWidth = 3;
            this.splitContainer2.TabIndex = 0;
            // 
            // btn_focusSet
            // 
            this.btn_focusSet.Location = new System.Drawing.Point(207, 13);
            this.btn_focusSet.Name = "btn_focusSet";
            this.btn_focusSet.Size = new System.Drawing.Size(86, 23);
            this.btn_focusSet.TabIndex = 5;
            this.btn_focusSet.Text = "设置自动对焦参数";
            this.btn_focusSet.UseVisualStyleBackColor = true;
            this.btn_focusSet.Click += new System.EventHandler(this.Btn_focusSet_Click);
            // 
            // cbx_enableMovePlat
            // 
            this.cbx_enableMovePlat.AutoSize = true;
            this.cbx_enableMovePlat.Location = new System.Drawing.Point(14, 17);
            this.cbx_enableMovePlat.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_enableMovePlat.Name = "cbx_enableMovePlat";
            this.cbx_enableMovePlat.Size = new System.Drawing.Size(72, 16);
            this.cbx_enableMovePlat.TabIndex = 0;
            this.cbx_enableMovePlat.Text = "平台移动";
            this.cbx_enableMovePlat.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tabControl2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(2, 2);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(341, 769);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "操作页";
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tbp_move);
            this.tabControl2.Controls.Add(this.tbp_lightControl);
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.Location = new System.Drawing.Point(2, 16);
            this.tabControl2.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(337, 751);
            this.tabControl2.TabIndex = 0;
            // 
            // tbp_move
            // 
            this.tbp_move.Location = new System.Drawing.Point(4, 22);
            this.tbp_move.Margin = new System.Windows.Forms.Padding(2);
            this.tbp_move.Name = "tbp_move";
            this.tbp_move.Padding = new System.Windows.Forms.Padding(2);
            this.tbp_move.Size = new System.Drawing.Size(329, 725);
            this.tbp_move.TabIndex = 0;
            this.tbp_move.Text = "轴移动";
            this.tbp_move.UseVisualStyleBackColor = true;
            // 
            // tbp_lightControl
            // 
            this.tbp_lightControl.Location = new System.Drawing.Point(4, 22);
            this.tbp_lightControl.Margin = new System.Windows.Forms.Padding(2);
            this.tbp_lightControl.Name = "tbp_lightControl";
            this.tbp_lightControl.Padding = new System.Windows.Forms.Padding(2);
            this.tbp_lightControl.Size = new System.Drawing.Size(329, 725);
            this.tbp_lightControl.TabIndex = 1;
            this.tbp_lightControl.Text = "光源控制";
            this.tbp_lightControl.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tbp_mainCamera);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(347, 2);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(871, 769);
            this.tabControl1.TabIndex = 1;
            // 
            // tbp_mainCamera
            // 
            this.tbp_mainCamera.Controls.Add(this.tableLayoutPanel3);
            this.tbp_mainCamera.Location = new System.Drawing.Point(4, 22);
            this.tbp_mainCamera.Margin = new System.Windows.Forms.Padding(2);
            this.tbp_mainCamera.Name = "tbp_mainCamera";
            this.tbp_mainCamera.Size = new System.Drawing.Size(863, 743);
            this.tbp_mainCamera.TabIndex = 1;
            this.tbp_mainCamera.Text = "相机";
            this.tbp_mainCamera.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 5;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.btn_saveImage, 2, 2);
            this.tableLayoutPanel3.Controls.Add(this.hw_sub, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.btn_continueMain, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.btn_snapMain, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.gbx_mainImageChannel, 0, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(863, 743);
            this.tableLayoutPanel3.TabIndex = 8;
            // 
            // btn_saveImage
            // 
            this.btn_saveImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_saveImage.Location = new System.Drawing.Point(153, 698);
            this.btn_saveImage.Name = "btn_saveImage";
            this.btn_saveImage.Size = new System.Drawing.Size(69, 42);
            this.btn_saveImage.TabIndex = 10;
            this.btn_saveImage.Text = "存图";
            this.btn_saveImage.UseVisualStyleBackColor = true;
            // 
            // hw_sub
            // 
            this.hw_sub.BackColor = System.Drawing.Color.Transparent;
            this.hw_sub.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel3.SetColumnSpan(this.hw_sub, 5);
            this.hw_sub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hw_sub.IsbarVisible = true;
            this.hw_sub.Location = new System.Drawing.Point(0, 3);
            this.hw_sub.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.hw_sub.Name = "hw_sub";
            this.hw_sub.Size = new System.Drawing.Size(863, 644);
            this.hw_sub.TabIndex = 7;
            // 
            // btn_continueMain
            // 
            this.btn_continueMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_continueMain.Location = new System.Drawing.Point(3, 698);
            this.btn_continueMain.Name = "btn_continueMain";
            this.btn_continueMain.Size = new System.Drawing.Size(69, 42);
            this.btn_continueMain.TabIndex = 4;
            this.btn_continueMain.Text = "连续取图";
            this.btn_continueMain.UseVisualStyleBackColor = true;
            this.btn_continueMain.Click += new System.EventHandler(this.Btn_continueMain_Click);
            // 
            // btn_snapMain
            // 
            this.btn_snapMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_snapMain.Location = new System.Drawing.Point(78, 698);
            this.btn_snapMain.Name = "btn_snapMain";
            this.btn_snapMain.Size = new System.Drawing.Size(69, 42);
            this.btn_snapMain.TabIndex = 5;
            this.btn_snapMain.Text = "单次取图";
            this.btn_snapMain.UseVisualStyleBackColor = true;
            this.btn_snapMain.Click += new System.EventHandler(this.Btn_snapMain_Click);
            // 
            // gbx_mainImageChannel
            // 
            this.tableLayoutPanel3.SetColumnSpan(this.gbx_mainImageChannel, 5);
            this.gbx_mainImageChannel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_mainImageChannel.Location = new System.Drawing.Point(2, 649);
            this.gbx_mainImageChannel.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_mainImageChannel.Name = "gbx_mainImageChannel";
            this.gbx_mainImageChannel.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_mainImageChannel.Size = new System.Drawing.Size(859, 44);
            this.gbx_mainImageChannel.TabIndex = 8;
            this.gbx_mainImageChannel.TabStop = false;
            this.gbx_mainImageChannel.Text = "通道图像";
            // 
            // ReviewStationView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Name = "ReviewStationView";
            this.Size = new System.Drawing.Size(1520, 773);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tbp_mainCamera.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.CheckBox cbx_enableMovePlat;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tbp_move;
        private System.Windows.Forms.TabPage tbp_lightControl;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tbp_mainCamera;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button btn_saveImage;
        private ViewWindow.HWindow_Final hw_sub;
        private System.Windows.Forms.Button btn_continueMain;
        private System.Windows.Forms.Button btn_snapMain;
        private System.Windows.Forms.GroupBox gbx_mainImageChannel;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.PropertyGrid ppgt_cryFuctionParam;
        private System.Windows.Forms.Button btn_focusSet;
    }
}
