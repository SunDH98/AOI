namespace PrescanPlat
{
    partial class FormFindWafer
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.ppgt_param = new System.Windows.Forms.PropertyGrid();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.splitContainer5 = new System.Windows.Forms.SplitContainer();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_moveToPrescan = new System.Windows.Forms.Button();
            this.btn_getPlatCenter = new System.Windows.Forms.Button();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.gbx_Data = new System.Windows.Forms.GroupBox();
            this.tvw_Data = new System.Windows.Forms.TreeView();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_cal = new System.Windows.Forms.Button();
            this.btn_test = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_loadImage = new System.Windows.Forms.Button();
            this.btn_continue = new System.Windows.Forms.Button();
            this.btn_snap = new System.Windows.Forms.Button();
            this.pnl_lightForm = new System.Windows.Forms.Panel();
            this.hWindow_main = new ViewWindow.HWindow_Final();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).BeginInit();
            this.splitContainer5.Panel1.SuspendLayout();
            this.splitContainer5.Panel2.SuspendLayout();
            this.splitContainer5.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            this.gbx_Data.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.tabControl1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.hWindow_main);
            this.splitContainer1.Size = new System.Drawing.Size(1286, 763);
            this.splitContainer1.SplitterDistance = 382;
            this.splitContainer1.TabIndex = 1;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(382, 763);
            this.tabControl1.TabIndex = 3;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.splitContainer3);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tabPage1.Size = new System.Drawing.Size(374, 737);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "操作页";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(3, 3);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.ppgt_param);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.groupBox2);
            this.splitContainer3.Size = new System.Drawing.Size(368, 731);
            this.splitContainer3.SplitterDistance = 251;
            this.splitContainer3.TabIndex = 2;
            // 
            // ppgt_param
            // 
            this.ppgt_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_param.Location = new System.Drawing.Point(0, 0);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.Size = new System.Drawing.Size(368, 251);
            this.ppgt_param.TabIndex = 2;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.splitContainer5);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(368, 476);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            // 
            // splitContainer5
            // 
            this.splitContainer5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer5.Location = new System.Drawing.Point(3, 17);
            this.splitContainer5.Name = "splitContainer5";
            this.splitContainer5.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer5.Panel1
            // 
            this.splitContainer5.Panel1.Controls.Add(this.groupBox3);
            // 
            // splitContainer5.Panel2
            // 
            this.splitContainer5.Panel2.Controls.Add(this.splitContainer4);
            this.splitContainer5.Size = new System.Drawing.Size(362, 456);
            this.splitContainer5.SplitterDistance = 226;
            this.splitContainer5.TabIndex = 12;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btn_moveToPrescan);
            this.groupBox3.Controls.Add(this.btn_getPlatCenter);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(0, 0);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(362, 226);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "操作";
            // 
            // btn_moveToPrescan
            // 
            this.btn_moveToPrescan.Location = new System.Drawing.Point(6, 20);
            this.btn_moveToPrescan.Name = "btn_moveToPrescan";
            this.btn_moveToPrescan.Size = new System.Drawing.Size(125, 23);
            this.btn_moveToPrescan.TabIndex = 10;
            this.btn_moveToPrescan.Text = "移动至预扫位";
            this.btn_moveToPrescan.UseVisualStyleBackColor = true;
            this.btn_moveToPrescan.Click += new System.EventHandler(this.btn_moveToPrescan_Click);
            // 
            // btn_getPlatCenter
            // 
            this.btn_getPlatCenter.Location = new System.Drawing.Point(6, 49);
            this.btn_getPlatCenter.Name = "btn_getPlatCenter";
            this.btn_getPlatCenter.Size = new System.Drawing.Size(125, 23);
            this.btn_getPlatCenter.TabIndex = 9;
            this.btn_getPlatCenter.Text = "获取载台中心";
            this.btn_getPlatCenter.UseVisualStyleBackColor = true;
            this.btn_getPlatCenter.Click += new System.EventHandler(this.btn_getPlatCenter_Click);
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.Location = new System.Drawing.Point(0, 0);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.gbx_Data);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer4.Size = new System.Drawing.Size(362, 226);
            this.splitContainer4.SplitterDistance = 187;
            this.splitContainer4.TabIndex = 11;
            // 
            // gbx_Data
            // 
            this.gbx_Data.Controls.Add(this.tvw_Data);
            this.gbx_Data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_Data.Location = new System.Drawing.Point(0, 0);
            this.gbx_Data.Name = "gbx_Data";
            this.gbx_Data.Size = new System.Drawing.Size(362, 187);
            this.gbx_Data.TabIndex = 7;
            this.gbx_Data.TabStop = false;
            this.gbx_Data.Text = "处理信息";
            // 
            // tvw_Data
            // 
            this.tvw_Data.CheckBoxes = true;
            this.tvw_Data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvw_Data.Location = new System.Drawing.Point(3, 17);
            this.tvw_Data.Name = "tvw_Data";
            this.tvw_Data.Size = new System.Drawing.Size(356, 167);
            this.tvw_Data.TabIndex = 0;
            this.tvw_Data.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.tvw_Data_AfterCheck);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btn_cal, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_test, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(362, 35);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btn_cal
            // 
            this.btn_cal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_cal.Location = new System.Drawing.Point(184, 3);
            this.btn_cal.Name = "btn_cal";
            this.btn_cal.Size = new System.Drawing.Size(175, 29);
            this.btn_cal.TabIndex = 1;
            this.btn_cal.Text = "运行分析";
            this.btn_cal.UseVisualStyleBackColor = true;
            this.btn_cal.Click += new System.EventHandler(this.btn_cal_Click);
            // 
            // btn_test
            // 
            this.btn_test.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_test.Location = new System.Drawing.Point(3, 3);
            this.btn_test.Name = "btn_test";
            this.btn_test.Size = new System.Drawing.Size(175, 29);
            this.btn_test.TabIndex = 0;
            this.btn_test.Text = "获取晶圆";
            this.btn_test.UseVisualStyleBackColor = true;
            this.btn_test.Click += new System.EventHandler(this.btn_getWafer_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.splitContainer2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tabPage2.Size = new System.Drawing.Size(374, 737);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "取图";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer2.Location = new System.Drawing.Point(3, 3);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.groupBox1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.pnl_lightForm);
            this.splitContainer2.Size = new System.Drawing.Size(368, 731);
            this.splitContainer2.SplitterDistance = 80;
            this.splitContainer2.TabIndex = 10;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(368, 80);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "相机操作";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tableLayoutPanel2.Controls.Add(this.btn_loadImage, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.btn_continue, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btn_snap, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 17);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(362, 60);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btn_loadImage
            // 
            this.btn_loadImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_loadImage.Location = new System.Drawing.Point(241, 3);
            this.btn_loadImage.Name = "btn_loadImage";
            this.btn_loadImage.Size = new System.Drawing.Size(118, 54);
            this.btn_loadImage.TabIndex = 2;
            this.btn_loadImage.Text = "加载图片";
            this.btn_loadImage.UseVisualStyleBackColor = true;
            this.btn_loadImage.Click += new System.EventHandler(this.btn_loadImage_Click);
            // 
            // btn_continue
            // 
            this.btn_continue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_continue.Location = new System.Drawing.Point(3, 3);
            this.btn_continue.Name = "btn_continue";
            this.btn_continue.Size = new System.Drawing.Size(113, 54);
            this.btn_continue.TabIndex = 0;
            this.btn_continue.Text = "连续采图";
            this.btn_continue.UseVisualStyleBackColor = true;
            this.btn_continue.Click += new System.EventHandler(this.btn_continue_Click);
            // 
            // btn_snap
            // 
            this.btn_snap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_snap.Location = new System.Drawing.Point(122, 3);
            this.btn_snap.Name = "btn_snap";
            this.btn_snap.Size = new System.Drawing.Size(113, 54);
            this.btn_snap.TabIndex = 1;
            this.btn_snap.Text = "单帧采集";
            this.btn_snap.UseVisualStyleBackColor = true;
            this.btn_snap.Click += new System.EventHandler(this.btn_snap_Click);
            // 
            // pnl_lightForm
            // 
            this.pnl_lightForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_lightForm.Location = new System.Drawing.Point(0, 0);
            this.pnl_lightForm.Name = "pnl_lightForm";
            this.pnl_lightForm.Size = new System.Drawing.Size(368, 647);
            this.pnl_lightForm.TabIndex = 0;
            // 
            // hWindow_main
            // 
            this.hWindow_main.AllowDrop = true;
            this.hWindow_main.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_main.IsbarVisible = true;
            this.hWindow_main.Location = new System.Drawing.Point(0, 0);
            this.hWindow_main.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hWindow_main.Name = "hWindow_main";
            this.hWindow_main.Size = new System.Drawing.Size(900, 763);
            this.hWindow_main.TabIndex = 2;
            // 
            // FormFindWafer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1286, 763);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormFindWafer";
            this.Text = "FormFindWafer";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormFindWafer_FormClosing);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.splitContainer5.Panel1.ResumeLayout(false);
            this.splitContainer5.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).EndInit();
            this.splitContainer5.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            this.gbx_Data.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_loadImage;
        private System.Windows.Forms.Button btn_snap;
        private System.Windows.Forms.Button btn_continue;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_test;
        private System.Windows.Forms.GroupBox gbx_Data;
        private System.Windows.Forms.TreeView tvw_Data;
        private System.Windows.Forms.Button btn_getPlatCenter;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.PropertyGrid ppgt_param;
        private System.Windows.Forms.Panel pnl_lightForm;
        private System.Windows.Forms.Button btn_moveToPrescan;
        private System.Windows.Forms.SplitContainer splitContainer5;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btn_cal;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
    }
}