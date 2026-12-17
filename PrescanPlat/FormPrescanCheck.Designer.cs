namespace PrescanPlat
{
    partial class FormPrescanCheck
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
            this.btn_saveParam = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.gbx_Data = new System.Windows.Forms.GroupBox();
            this.tvw_Data = new System.Windows.Forms.TreeView();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_cal = new System.Windows.Forms.Button();
            this.btn_test = new System.Windows.Forms.Button();
            this.lbx_showPoint = new System.Windows.Forms.ListBox();
            this.cbx_showCameraArea = new System.Windows.Forms.CheckBox();
            this.btn_show = new System.Windows.Forms.Button();
            this.btn_showAll = new System.Windows.Forms.Button();
            this.hWindow_main = new ViewWindow.HWindow_Final();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.ppgt_param = new System.Windows.Forms.PropertyGrid();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            this.gbx_Data.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.hWindow_main);
            this.splitContainer1.Size = new System.Drawing.Size(2227, 1194);
            this.splitContainer1.SplitterDistance = 462;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 0;
            // 
            // btn_saveParam
            // 
            this.btn_saveParam.Location = new System.Drawing.Point(0, 16);
            this.btn_saveParam.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_saveParam.Name = "btn_saveParam";
            this.btn_saveParam.Size = new System.Drawing.Size(156, 29);
            this.btn_saveParam.TabIndex = 14;
            this.btn_saveParam.Text = "保存配置";
            this.btn_saveParam.UseVisualStyleBackColor = true;
            this.btn_saveParam.Click += new System.EventHandler(this.btn_saveParam_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.splitContainer4, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.cbx_showCameraArea, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.lbx_showPoint, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.ppgt_param, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(462, 1096);
            this.tableLayoutPanel2.TabIndex = 13;
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.Location = new System.Drawing.Point(4, 672);
            this.splitContainer4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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
            this.splitContainer4.Size = new System.Drawing.Size(454, 420);
            this.splitContainer4.SplitterDistance = 377;
            this.splitContainer4.SplitterWidth = 5;
            this.splitContainer4.TabIndex = 12;
            // 
            // gbx_Data
            // 
            this.gbx_Data.Controls.Add(this.tvw_Data);
            this.gbx_Data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_Data.Location = new System.Drawing.Point(0, 0);
            this.gbx_Data.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbx_Data.Name = "gbx_Data";
            this.gbx_Data.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbx_Data.Size = new System.Drawing.Size(454, 377);
            this.gbx_Data.TabIndex = 7;
            this.gbx_Data.TabStop = false;
            this.gbx_Data.Text = "处理信息";
            // 
            // tvw_Data
            // 
            this.tvw_Data.CheckBoxes = true;
            this.tvw_Data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvw_Data.Location = new System.Drawing.Point(4, 22);
            this.tvw_Data.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tvw_Data.Name = "tvw_Data";
            this.tvw_Data.Size = new System.Drawing.Size(446, 351);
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
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(454, 38);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btn_cal
            // 
            this.btn_cal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_cal.Location = new System.Drawing.Point(231, 4);
            this.btn_cal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_cal.Name = "btn_cal";
            this.btn_cal.Size = new System.Drawing.Size(219, 30);
            this.btn_cal.TabIndex = 1;
            this.btn_cal.Text = "运行分析";
            this.btn_cal.UseVisualStyleBackColor = true;
            this.btn_cal.Click += new System.EventHandler(this.btn_cal_Click);
            // 
            // btn_test
            // 
            this.btn_test.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_test.Location = new System.Drawing.Point(4, 4);
            this.btn_test.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_test.Name = "btn_test";
            this.btn_test.Size = new System.Drawing.Size(219, 30);
            this.btn_test.TabIndex = 0;
            this.btn_test.Text = "获取晶圆";
            this.btn_test.UseVisualStyleBackColor = true;
            this.btn_test.Click += new System.EventHandler(this.btn_test_Click);
            // 
            // lbx_showPoint
            // 
            this.lbx_showPoint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_showPoint.FormattingEnabled = true;
            this.lbx_showPoint.ItemHeight = 15;
            this.lbx_showPoint.Location = new System.Drawing.Point(4, 324);
            this.lbx_showPoint.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lbx_showPoint.Name = "lbx_showPoint";
            this.lbx_showPoint.Size = new System.Drawing.Size(454, 312);
            this.lbx_showPoint.TabIndex = 2;
            this.lbx_showPoint.SelectedIndexChanged += new System.EventHandler(this.lbx_showPoint_SelectedIndexChanged);
            // 
            // cbx_showCameraArea
            // 
            this.cbx_showCameraArea.AutoSize = true;
            this.cbx_showCameraArea.Location = new System.Drawing.Point(4, 644);
            this.cbx_showCameraArea.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbx_showCameraArea.Name = "cbx_showCameraArea";
            this.cbx_showCameraArea.Size = new System.Drawing.Size(149, 19);
            this.cbx_showCameraArea.TabIndex = 13;
            this.cbx_showCameraArea.Text = "显示相机视野范围";
            this.cbx_showCameraArea.UseVisualStyleBackColor = true;
            // 
            // btn_show
            // 
            this.btn_show.Location = new System.Drawing.Point(207, 16);
            this.btn_show.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_show.Name = "btn_show";
            this.btn_show.Size = new System.Drawing.Size(156, 29);
            this.btn_show.TabIndex = 1;
            this.btn_show.Text = "显示OK区域";
            this.btn_show.UseVisualStyleBackColor = true;
            this.btn_show.Click += new System.EventHandler(this.btn_show_Click);
            // 
            // btn_showAll
            // 
            this.btn_showAll.Location = new System.Drawing.Point(205, 52);
            this.btn_showAll.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_showAll.Name = "btn_showAll";
            this.btn_showAll.Size = new System.Drawing.Size(156, 29);
            this.btn_showAll.TabIndex = 0;
            this.btn_showAll.Text = "显示所有区域";
            this.btn_showAll.UseVisualStyleBackColor = true;
            this.btn_showAll.Click += new System.EventHandler(this.btn_showAll_Click);
            // 
            // hWindow_main
            // 
            this.hWindow_main.AllowDrop = true;
            this.hWindow_main.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_main.IsbarVisible = true;
            this.hWindow_main.Location = new System.Drawing.Point(0, 0);
            this.hWindow_main.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.hWindow_main.Name = "hWindow_main";
            this.hWindow_main.Size = new System.Drawing.Size(1760, 1194);
            this.hWindow_main.TabIndex = 3;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.btn_saveParam);
            this.splitContainer2.Panel1.Controls.Add(this.btn_showAll);
            this.splitContainer2.Panel1.Controls.Add(this.btn_show);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.tableLayoutPanel2);
            this.splitContainer2.Size = new System.Drawing.Size(462, 1194);
            this.splitContainer2.SplitterDistance = 94;
            this.splitContainer2.TabIndex = 15;
            // 
            // ppgt_param
            // 
            this.ppgt_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_param.Location = new System.Drawing.Point(3, 3);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.Size = new System.Drawing.Size(456, 314);
            this.ppgt_param.TabIndex = 14;
            // 
            // FormPrescanCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2227, 1194);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormPrescanCheck";
            this.Text = "FormPrescanCheck";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            this.gbx_Data.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.ListBox lbx_showPoint;
        private System.Windows.Forms.Button btn_show;
        private System.Windows.Forms.Button btn_showAll;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.GroupBox gbx_Data;
        private System.Windows.Forms.TreeView tvw_Data;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btn_cal;
        private System.Windows.Forms.Button btn_test;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btn_saveParam;
        private System.Windows.Forms.CheckBox cbx_showCameraArea;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.PropertyGrid ppgt_param;
    }
}