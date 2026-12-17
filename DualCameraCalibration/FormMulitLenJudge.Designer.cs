namespace DualCameraCalibration
{
    partial class FormMulitLenJudge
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.hWindow_win2 = new ViewWindow.HWindow_Final();
            this.btn_continue2 = new System.Windows.Forms.Button();
            this.pnl_ = new System.Windows.Forms.Panel();
            this.cbx_baseAdapterIndex = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_calLenDif = new System.Windows.Forms.Button();
            this.btn_openAdapterForm = new System.Windows.Forms.Button();
            this.gbx_adapter = new System.Windows.Forms.GroupBox();
            this.nud_adapterIndex = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.lbl_zAxisDif = new System.Windows.Forms.Label();
            this.label_AOffset = new System.Windows.Forms.Label();
            this.lbl_aAxisDif = new System.Windows.Forms.Label();
            this.label_YOffset = new System.Windows.Forms.Label();
            this.lbl_cAxisDif = new System.Windows.Forms.Label();
            this.label_XOffset = new System.Windows.Forms.Label();
            this.lbl_rAxisDif = new System.Windows.Forms.Label();
            this.btn_getLocal = new System.Windows.Forms.Button();
            this.btn_changeHole = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dtgv_lensDif = new System.Windows.Forms.DataGridView();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.pnl_move = new System.Windows.Forms.Panel();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.pnl_lightForm = new System.Windows.Forms.Panel();
            this.txt_pixel = new System.Windows.Forms.TextBox();
            this.btn_setPixel = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.pnl_.SuspendLayout();
            this.gbx_adapter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_adapterIndex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_lensDif)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 67.91641F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32.08359F));
            this.tableLayoutPanel1.Controls.Add(this.splitContainer2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnl_, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 1127F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1627, 1127);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(4, 4);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.hWindow_win2);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.btn_continue2);
            this.splitContainer2.Size = new System.Drawing.Size(1097, 1119);
            this.splitContainer2.SplitterDistance = 1038;
            this.splitContainer2.SplitterWidth = 5;
            this.splitContainer2.TabIndex = 0;
            // 
            // hWindow_win2
            // 
            this.hWindow_win2.AllowDrop = true;
            this.hWindow_win2.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_win2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_win2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_win2.IsbarVisible = true;
            this.hWindow_win2.Location = new System.Drawing.Point(0, 0);
            this.hWindow_win2.Margin = new System.Windows.Forms.Padding(5);
            this.hWindow_win2.Name = "hWindow_win2";
            this.hWindow_win2.Size = new System.Drawing.Size(1097, 1038);
            this.hWindow_win2.TabIndex = 3;
            this.hWindow_win2.SignalClick += new ViewWindow.HWindow_Final.SignalClickHandle(this.hWindow_win2_SignalClick);
            // 
            // btn_continue2
            // 
            this.btn_continue2.Location = new System.Drawing.Point(13, 11);
            this.btn_continue2.Margin = new System.Windows.Forms.Padding(4);
            this.btn_continue2.Name = "btn_continue2";
            this.btn_continue2.Size = new System.Drawing.Size(100, 47);
            this.btn_continue2.TabIndex = 1;
            this.btn_continue2.Text = "连续采图";
            this.btn_continue2.UseVisualStyleBackColor = true;
            this.btn_continue2.Click += new System.EventHandler(this.btn_continue2_Click);
            // 
            // pnl_
            // 
            this.pnl_.Controls.Add(this.cbx_baseAdapterIndex);
            this.pnl_.Controls.Add(this.label2);
            this.pnl_.Controls.Add(this.btn_calLenDif);
            this.pnl_.Controls.Add(this.btn_openAdapterForm);
            this.pnl_.Controls.Add(this.gbx_adapter);
            this.pnl_.Controls.Add(this.dtgv_lensDif);
            this.pnl_.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_.Location = new System.Drawing.Point(1108, 3);
            this.pnl_.Name = "pnl_";
            this.pnl_.Size = new System.Drawing.Size(516, 1121);
            this.pnl_.TabIndex = 1;
            // 
            // cbx_baseAdapterIndex
            // 
            this.cbx_baseAdapterIndex.FormattingEnabled = true;
            this.cbx_baseAdapterIndex.Location = new System.Drawing.Point(276, 577);
            this.cbx_baseAdapterIndex.Name = "cbx_baseAdapterIndex";
            this.cbx_baseAdapterIndex.Size = new System.Drawing.Size(121, 23);
            this.cbx_baseAdapterIndex.TabIndex = 43;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(204, 581);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 42;
            this.label2.Text = "基础转镜";
            // 
            // btn_calLenDif
            // 
            this.btn_calLenDif.Location = new System.Drawing.Point(13, 566);
            this.btn_calLenDif.Margin = new System.Windows.Forms.Padding(4);
            this.btn_calLenDif.Name = "btn_calLenDif";
            this.btn_calLenDif.Size = new System.Drawing.Size(178, 44);
            this.btn_calLenDif.TabIndex = 5;
            this.btn_calLenDif.Text = "计算转镜距离差值";
            this.btn_calLenDif.UseVisualStyleBackColor = true;
            this.btn_calLenDif.Click += new System.EventHandler(this.btn_calLenDif_Click);
            // 
            // btn_openAdapterForm
            // 
            this.btn_openAdapterForm.Location = new System.Drawing.Point(8, 1055);
            this.btn_openAdapterForm.Margin = new System.Windows.Forms.Padding(4);
            this.btn_openAdapterForm.Name = "btn_openAdapterForm";
            this.btn_openAdapterForm.Size = new System.Drawing.Size(178, 56);
            this.btn_openAdapterForm.TabIndex = 2;
            this.btn_openAdapterForm.Text = "物镜切换器配置界面";
            this.btn_openAdapterForm.UseVisualStyleBackColor = true;
            this.btn_openAdapterForm.Click += new System.EventHandler(this.btn_openAdapterForm_Click);
            // 
            // gbx_adapter
            // 
            this.gbx_adapter.Controls.Add(this.btn_setPixel);
            this.gbx_adapter.Controls.Add(this.txt_pixel);
            this.gbx_adapter.Controls.Add(this.nud_adapterIndex);
            this.gbx_adapter.Controls.Add(this.label8);
            this.gbx_adapter.Controls.Add(this.lbl_zAxisDif);
            this.gbx_adapter.Controls.Add(this.label_AOffset);
            this.gbx_adapter.Controls.Add(this.lbl_aAxisDif);
            this.gbx_adapter.Controls.Add(this.label_YOffset);
            this.gbx_adapter.Controls.Add(this.lbl_cAxisDif);
            this.gbx_adapter.Controls.Add(this.label_XOffset);
            this.gbx_adapter.Controls.Add(this.lbl_rAxisDif);
            this.gbx_adapter.Controls.Add(this.btn_getLocal);
            this.gbx_adapter.Controls.Add(this.btn_changeHole);
            this.gbx_adapter.Controls.Add(this.label1);
            this.gbx_adapter.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbx_adapter.Location = new System.Drawing.Point(0, 298);
            this.gbx_adapter.Name = "gbx_adapter";
            this.gbx_adapter.Size = new System.Drawing.Size(516, 261);
            this.gbx_adapter.TabIndex = 1;
            this.gbx_adapter.TabStop = false;
            this.gbx_adapter.Text = "功能";
            // 
            // nud_adapterIndex
            // 
            this.nud_adapterIndex.Location = new System.Drawing.Point(86, 23);
            this.nud_adapterIndex.Name = "nud_adapterIndex";
            this.nud_adapterIndex.Size = new System.Drawing.Size(120, 25);
            this.nud_adapterIndex.TabIndex = 40;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(10, 117);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(83, 15);
            this.label8.TabIndex = 39;
            this.label8.Text = "高轴位置::";
            // 
            // lbl_zAxisDif
            // 
            this.lbl_zAxisDif.AutoSize = true;
            this.lbl_zAxisDif.Location = new System.Drawing.Point(105, 117);
            this.lbl_zAxisDif.Name = "lbl_zAxisDif";
            this.lbl_zAxisDif.Size = new System.Drawing.Size(111, 15);
            this.lbl_zAxisDif.TabIndex = 38;
            this.lbl_zAxisDif.Text = "label_XOffset";
            // 
            // label_AOffset
            // 
            this.label_AOffset.AutoSize = true;
            this.label_AOffset.Location = new System.Drawing.Point(10, 143);
            this.label_AOffset.Name = "label_AOffset";
            this.label_AOffset.Size = new System.Drawing.Size(83, 15);
            this.label_AOffset.TabIndex = 37;
            this.label_AOffset.Text = "转轴位置::";
            // 
            // lbl_aAxisDif
            // 
            this.lbl_aAxisDif.AutoSize = true;
            this.lbl_aAxisDif.Location = new System.Drawing.Point(105, 143);
            this.lbl_aAxisDif.Name = "lbl_aAxisDif";
            this.lbl_aAxisDif.Size = new System.Drawing.Size(111, 15);
            this.lbl_aAxisDif.TabIndex = 36;
            this.lbl_aAxisDif.Text = "label_XOffset";
            // 
            // label_YOffset
            // 
            this.label_YOffset.AutoSize = true;
            this.label_YOffset.Location = new System.Drawing.Point(10, 92);
            this.label_YOffset.Name = "label_YOffset";
            this.label_YOffset.Size = new System.Drawing.Size(76, 15);
            this.label_YOffset.TabIndex = 35;
            this.label_YOffset.Text = "C轴位置::";
            // 
            // lbl_cAxisDif
            // 
            this.lbl_cAxisDif.AutoSize = true;
            this.lbl_cAxisDif.Location = new System.Drawing.Point(106, 92);
            this.lbl_cAxisDif.Name = "lbl_cAxisDif";
            this.lbl_cAxisDif.Size = new System.Drawing.Size(111, 15);
            this.lbl_cAxisDif.TabIndex = 34;
            this.lbl_cAxisDif.Text = "label_YOffset";
            // 
            // label_XOffset
            // 
            this.label_XOffset.AutoSize = true;
            this.label_XOffset.Location = new System.Drawing.Point(10, 66);
            this.label_XOffset.Name = "label_XOffset";
            this.label_XOffset.Size = new System.Drawing.Size(76, 15);
            this.label_XOffset.TabIndex = 33;
            this.label_XOffset.Text = "R轴位置::";
            // 
            // lbl_rAxisDif
            // 
            this.lbl_rAxisDif.AutoSize = true;
            this.lbl_rAxisDif.Location = new System.Drawing.Point(106, 66);
            this.lbl_rAxisDif.Name = "lbl_rAxisDif";
            this.lbl_rAxisDif.Size = new System.Drawing.Size(111, 15);
            this.lbl_rAxisDif.TabIndex = 32;
            this.lbl_rAxisDif.Text = "label_XOffset";
            // 
            // btn_getLocal
            // 
            this.btn_getLocal.Location = new System.Drawing.Point(8, 187);
            this.btn_getLocal.Margin = new System.Windows.Forms.Padding(4);
            this.btn_getLocal.Name = "btn_getLocal";
            this.btn_getLocal.Size = new System.Drawing.Size(147, 44);
            this.btn_getLocal.TabIndex = 4;
            this.btn_getLocal.Text = "获取当前坐标";
            this.btn_getLocal.UseVisualStyleBackColor = true;
            this.btn_getLocal.Click += new System.EventHandler(this.btn_getLocal_Click);
            // 
            // btn_changeHole
            // 
            this.btn_changeHole.Location = new System.Drawing.Point(212, 20);
            this.btn_changeHole.Margin = new System.Windows.Forms.Padding(4);
            this.btn_changeHole.Name = "btn_changeHole";
            this.btn_changeHole.Size = new System.Drawing.Size(100, 31);
            this.btn_changeHole.TabIndex = 3;
            this.btn_changeHole.Text = "切换孔位";
            this.btn_changeHole.UseVisualStyleBackColor = true;
            this.btn_changeHole.Click += new System.EventHandler(this.btn_changeHole_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "转镜索引:";
            // 
            // dtgv_lensDif
            // 
            this.dtgv_lensDif.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_lensDif.Dock = System.Windows.Forms.DockStyle.Top;
            this.dtgv_lensDif.Location = new System.Drawing.Point(0, 0);
            this.dtgv_lensDif.Name = "dtgv_lensDif";
            this.dtgv_lensDif.RowHeadersWidth = 51;
            this.dtgv_lensDif.RowTemplate.Height = 27;
            this.dtgv_lensDif.Size = new System.Drawing.Size(516, 298);
            this.dtgv_lensDif.TabIndex = 0;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tabControl1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer1.Size = new System.Drawing.Size(2058, 1127);
            this.splitContainer1.SplitterDistance = 426;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 1;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(426, 1127);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.pnl_move);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage1.Size = new System.Drawing.Size(418, 1098);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "运动页";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // pnl_move
            // 
            this.pnl_move.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_move.Location = new System.Drawing.Point(4, 4);
            this.pnl_move.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_move.Name = "pnl_move";
            this.pnl_move.Size = new System.Drawing.Size(410, 1090);
            this.pnl_move.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.pnl_lightForm);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage2.Size = new System.Drawing.Size(418, 1098);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "取图页";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // pnl_lightForm
            // 
            this.pnl_lightForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_lightForm.Location = new System.Drawing.Point(4, 4);
            this.pnl_lightForm.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_lightForm.Name = "pnl_lightForm";
            this.pnl_lightForm.Size = new System.Drawing.Size(410, 1090);
            this.pnl_lightForm.TabIndex = 0;
            // 
            // txt_pixel
            // 
            this.txt_pixel.Location = new System.Drawing.Point(377, 198);
            this.txt_pixel.Name = "txt_pixel";
            this.txt_pixel.Size = new System.Drawing.Size(100, 25);
            this.txt_pixel.TabIndex = 41;
            // 
            // btn_setPixel
            // 
            this.btn_setPixel.Location = new System.Drawing.Point(223, 187);
            this.btn_setPixel.Margin = new System.Windows.Forms.Padding(4);
            this.btn_setPixel.Name = "btn_setPixel";
            this.btn_setPixel.Size = new System.Drawing.Size(147, 44);
            this.btn_setPixel.TabIndex = 42;
            this.btn_setPixel.Text = "设置像素大小:";
            this.btn_setPixel.UseVisualStyleBackColor = true;
            this.btn_setPixel.Click += new System.EventHandler(this.btn_setPixel_Click);
            // 
            // FormMulitLenJudge
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2058, 1127);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormMulitLenJudge";
            this.Text = "多相机标定";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormDoubleCameraJudge_FormClosing);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.pnl_.ResumeLayout(false);
            this.pnl_.PerformLayout();
            this.gbx_adapter.ResumeLayout(false);
            this.gbx_adapter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_adapterIndex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_lensDif)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private ViewWindow.HWindow_Final hWindow_win2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel pnl_lightForm;
        private System.Windows.Forms.Button btn_continue2;
        private System.Windows.Forms.Panel pnl_move;
        private System.Windows.Forms.Panel pnl_;
        private System.Windows.Forms.DataGridView dtgv_lensDif;
        private System.Windows.Forms.GroupBox gbx_adapter;
        private System.Windows.Forms.Button btn_openAdapterForm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_getLocal;
        private System.Windows.Forms.Button btn_changeHole;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbl_zAxisDif;
        private System.Windows.Forms.Label label_AOffset;
        private System.Windows.Forms.Label lbl_aAxisDif;
        private System.Windows.Forms.Label label_YOffset;
        private System.Windows.Forms.Label lbl_cAxisDif;
        private System.Windows.Forms.Label label_XOffset;
        private System.Windows.Forms.Label lbl_rAxisDif;
        private System.Windows.Forms.NumericUpDown nud_adapterIndex;
        private System.Windows.Forms.ComboBox cbx_baseAdapterIndex;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_calLenDif;
        private System.Windows.Forms.Button btn_setPixel;
        private System.Windows.Forms.TextBox txt_pixel;
    }
}