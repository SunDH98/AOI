namespace PrescanPlat
{
    partial class FormFindAngle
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
            this.btn_rotate = new System.Windows.Forms.Button();
            this.btn_config = new System.Windows.Forms.Button();
            this.btn_loca = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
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
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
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
            this.splitContainer1.Size = new System.Drawing.Size(1261, 794);
            this.splitContainer1.SplitterDistance = 347;
            this.splitContainer1.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(347, 794);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.splitContainer3);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tabPage1.Size = new System.Drawing.Size(339, 768);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "操作页";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer3.Location = new System.Drawing.Point(3, 3);
            this.splitContainer3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.ppgt_param);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.btn_rotate);
            this.splitContainer3.Panel2.Controls.Add(this.btn_config);
            this.splitContainer3.Panel2.Controls.Add(this.btn_loca);
            this.splitContainer3.Size = new System.Drawing.Size(333, 762);
            this.splitContainer3.SplitterDistance = 570;
            this.splitContainer3.SplitterWidth = 3;
            this.splitContainer3.TabIndex = 2;
            // 
            // ppgt_param
            // 
            this.ppgt_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_param.Location = new System.Drawing.Point(0, 0);
            this.ppgt_param.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.Size = new System.Drawing.Size(333, 570);
            this.ppgt_param.TabIndex = 0;
            // 
            // btn_rotate
            // 
            this.btn_rotate.Location = new System.Drawing.Point(255, 7);
            this.btn_rotate.Name = "btn_rotate";
            this.btn_rotate.Size = new System.Drawing.Size(75, 23);
            this.btn_rotate.TabIndex = 2;
            this.btn_rotate.Text = "转正测试";
            this.btn_rotate.UseVisualStyleBackColor = true;
            this.btn_rotate.Click += new System.EventHandler(this.btn_rotate_Click);
            // 
            // btn_config
            // 
            this.btn_config.Location = new System.Drawing.Point(97, 7);
            this.btn_config.Name = "btn_config";
            this.btn_config.Size = new System.Drawing.Size(75, 23);
            this.btn_config.TabIndex = 0;
            this.btn_config.Text = "配置定位";
            this.btn_config.UseVisualStyleBackColor = true;
            this.btn_config.Click += new System.EventHandler(this.btn_config_Click);
            // 
            // btn_loca
            // 
            this.btn_loca.Location = new System.Drawing.Point(5, 7);
            this.btn_loca.Name = "btn_loca";
            this.btn_loca.Size = new System.Drawing.Size(75, 23);
            this.btn_loca.TabIndex = 1;
            this.btn_loca.Text = "定位测试";
            this.btn_loca.UseVisualStyleBackColor = true;
            this.btn_loca.Click += new System.EventHandler(this.btn_loca_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.splitContainer2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tabPage2.Size = new System.Drawing.Size(339, 768);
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
            this.splitContainer2.Panel1.Controls.Add(this.groupBox2);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.pnl_lightForm);
            this.splitContainer2.Size = new System.Drawing.Size(333, 762);
            this.splitContainer2.SplitterDistance = 68;
            this.splitContainer2.TabIndex = 11;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel1);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(333, 68);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "相机操作";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tableLayoutPanel1.Controls.Add(this.btn_loadImage, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_continue, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_snap, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 17);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(327, 48);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btn_loadImage
            // 
            this.btn_loadImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_loadImage.Location = new System.Drawing.Point(217, 3);
            this.btn_loadImage.Name = "btn_loadImage";
            this.btn_loadImage.Size = new System.Drawing.Size(107, 42);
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
            this.btn_continue.Size = new System.Drawing.Size(101, 42);
            this.btn_continue.TabIndex = 0;
            this.btn_continue.Text = "连续采图";
            this.btn_continue.UseVisualStyleBackColor = true;
            this.btn_continue.Click += new System.EventHandler(this.btn_continue_Click);
            // 
            // btn_snap
            // 
            this.btn_snap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_snap.Location = new System.Drawing.Point(110, 3);
            this.btn_snap.Name = "btn_snap";
            this.btn_snap.Size = new System.Drawing.Size(101, 42);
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
            this.pnl_lightForm.Size = new System.Drawing.Size(333, 690);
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
            this.hWindow_main.Size = new System.Drawing.Size(910, 794);
            this.hWindow_main.TabIndex = 2;
            // 
            // FormFindAngle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1261, 794);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormFindAngle";
            this.Text = "FormFindAngle";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormFindAngle_FormClosing);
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
            this.tabPage2.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.Button btn_snap;
        private System.Windows.Forms.Button btn_continue;
        private System.Windows.Forms.Button btn_loadImage;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel pnl_lightForm;
        private System.Windows.Forms.Button btn_config;
        private System.Windows.Forms.Button btn_loca;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.PropertyGrid ppgt_param;
        private System.Windows.Forms.Button btn_rotate;
    }
}