namespace OutReportManager
{
    partial class FormUnionReport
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtgv_resultClass = new System.Windows.Forms.DataGridView();
            this.col_out = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.col_reportItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_reportDataFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.v = new System.Windows.Forms.GroupBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.btn_updateReport = new System.Windows.Forms.Button();
            this.tbc_reports = new System.Windows.Forms.TabControl();
            this.btn_outReportModel = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nud_insertRowIndex = new System.Windows.Forms.NumericUpDown();
            this.rbtn_insertRowAt = new System.Windows.Forms.RadioButton();
            this.rbtn_insertLastRow = new System.Windows.Forms.RadioButton();
            this.btn_delItem = new System.Windows.Forms.Button();
            this.btn_loadReportModel = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.ckb_isOutReport = new System.Windows.Forms.CheckBox();
            this.ckb_saveOnSameReport = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_resultClass)).BeginInit();
            this.v.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_insertRowIndex)).BeginInit();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.groupBox5, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 85.16483F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.83517F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(946, 910);
            this.tableLayoutPanel2.TabIndex = 5;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54.71349F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.28651F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.v, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(940, 768);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtgv_resultClass);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 2);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(508, 764);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "报表";
            // 
            // dtgv_resultClass
            // 
            this.dtgv_resultClass.AllowUserToAddRows = false;
            this.dtgv_resultClass.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_resultClass.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_out,
            this.col_reportItemName,
            this.col_reportDataFrom});
            this.dtgv_resultClass.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_resultClass.Location = new System.Drawing.Point(3, 16);
            this.dtgv_resultClass.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtgv_resultClass.Name = "dtgv_resultClass";
            this.dtgv_resultClass.RowHeadersWidth = 51;
            this.dtgv_resultClass.RowTemplate.Height = 27;
            this.dtgv_resultClass.Size = new System.Drawing.Size(502, 746);
            this.dtgv_resultClass.TabIndex = 0;
            this.dtgv_resultClass.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_resultClass_CellClick);
            this.dtgv_resultClass.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dtgv_resultClass_RowPostPaint);
            // 
            // col_out
            // 
            this.col_out.DataPropertyName = "IsOut";
            this.col_out.FalseValue = "false";
            this.col_out.HeaderText = "输出";
            this.col_out.IndeterminateValue = "false";
            this.col_out.Name = "col_out";
            this.col_out.TrueValue = "true";
            this.col_out.Width = 40;
            // 
            // col_reportItemName
            // 
            this.col_reportItemName.DataPropertyName = "HeadText";
            this.col_reportItemName.HeaderText = "结果名称";
            this.col_reportItemName.MinimumWidth = 6;
            this.col_reportItemName.Name = "col_reportItemName";
            this.col_reportItemName.Width = 200;
            // 
            // col_reportDataFrom
            // 
            this.col_reportDataFrom.DataPropertyName = "ReportForm";
            this.col_reportDataFrom.HeaderText = "统计来源";
            this.col_reportDataFrom.MinimumWidth = 6;
            this.col_reportDataFrom.Name = "col_reportDataFrom";
            this.col_reportDataFrom.Width = 550;
            // 
            // v
            // 
            this.v.Controls.Add(this.splitContainer1);
            this.v.Dock = System.Windows.Forms.DockStyle.Fill;
            this.v.Location = new System.Drawing.Point(517, 2);
            this.v.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.v.Name = "v";
            this.v.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.v.Size = new System.Drawing.Size(420, 764);
            this.v.TabIndex = 2;
            this.v.TabStop = false;
            this.v.Text = "操作";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(3, 16);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.btn_outReportModel);
            this.splitContainer1.Panel2.Controls.Add(this.panel1);
            this.splitContainer1.Panel2.Controls.Add(this.btn_delItem);
            this.splitContainer1.Panel2.Controls.Add(this.btn_loadReportModel);
            this.splitContainer1.Size = new System.Drawing.Size(414, 746);
            this.splitContainer1.SplitterDistance = 657;
            this.splitContainer1.TabIndex = 28;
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
            this.splitContainer2.Panel1.Controls.Add(this.btn_updateReport);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.tbc_reports);
            this.splitContainer2.Size = new System.Drawing.Size(414, 657);
            this.splitContainer2.SplitterDistance = 44;
            this.splitContainer2.TabIndex = 1;
            // 
            // btn_updateReport
            // 
            this.btn_updateReport.Location = new System.Drawing.Point(8, 3);
            this.btn_updateReport.Name = "btn_updateReport";
            this.btn_updateReport.Size = new System.Drawing.Size(95, 38);
            this.btn_updateReport.TabIndex = 0;
            this.btn_updateReport.Text = "更新报表数据";
            this.btn_updateReport.UseVisualStyleBackColor = true;
            this.btn_updateReport.Click += new System.EventHandler(this.btn_updateReport_Click);
            // 
            // tbc_reports
            // 
            this.tbc_reports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_reports.Location = new System.Drawing.Point(0, 0);
            this.tbc_reports.Name = "tbc_reports";
            this.tbc_reports.SelectedIndex = 0;
            this.tbc_reports.Size = new System.Drawing.Size(414, 609);
            this.tbc_reports.TabIndex = 0;
            // 
            // btn_outReportModel
            // 
            this.btn_outReportModel.Location = new System.Drawing.Point(147, 4);
            this.btn_outReportModel.Name = "btn_outReportModel";
            this.btn_outReportModel.Size = new System.Drawing.Size(137, 33);
            this.btn_outReportModel.TabIndex = 26;
            this.btn_outReportModel.Text = "输出报表模板";
            this.btn_outReportModel.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.nud_insertRowIndex);
            this.panel1.Controls.Add(this.rbtn_insertRowAt);
            this.panel1.Controls.Add(this.rbtn_insertLastRow);
            this.panel1.Location = new System.Drawing.Point(147, 43);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(191, 32);
            this.panel1.TabIndex = 27;
            // 
            // nud_insertRowIndex
            // 
            this.nud_insertRowIndex.Location = new System.Drawing.Point(133, 6);
            this.nud_insertRowIndex.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_insertRowIndex.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_insertRowIndex.Name = "nud_insertRowIndex";
            this.nud_insertRowIndex.Size = new System.Drawing.Size(45, 21);
            this.nud_insertRowIndex.TabIndex = 2;
            this.nud_insertRowIndex.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // rbtn_insertRowAt
            // 
            this.rbtn_insertRowAt.AutoSize = true;
            this.rbtn_insertRowAt.Location = new System.Drawing.Point(76, 8);
            this.rbtn_insertRowAt.Name = "rbtn_insertRowAt";
            this.rbtn_insertRowAt.Size = new System.Drawing.Size(59, 16);
            this.rbtn_insertRowAt.TabIndex = 1;
            this.rbtn_insertRowAt.TabStop = true;
            this.rbtn_insertRowAt.Text = "指定行";
            this.rbtn_insertRowAt.UseVisualStyleBackColor = true;
            // 
            // rbtn_insertLastRow
            // 
            this.rbtn_insertLastRow.AutoSize = true;
            this.rbtn_insertLastRow.Checked = true;
            this.rbtn_insertLastRow.Location = new System.Drawing.Point(3, 8);
            this.rbtn_insertLastRow.Name = "rbtn_insertLastRow";
            this.rbtn_insertLastRow.Size = new System.Drawing.Size(71, 16);
            this.rbtn_insertLastRow.TabIndex = 0;
            this.rbtn_insertLastRow.TabStop = true;
            this.rbtn_insertLastRow.Text = "最后一行";
            this.rbtn_insertLastRow.UseVisualStyleBackColor = true;
            // 
            // btn_delItem
            // 
            this.btn_delItem.Location = new System.Drawing.Point(4, 42);
            this.btn_delItem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_delItem.Name = "btn_delItem";
            this.btn_delItem.Size = new System.Drawing.Size(137, 33);
            this.btn_delItem.TabIndex = 6;
            this.btn_delItem.Text = "删除选中项";
            this.btn_delItem.UseVisualStyleBackColor = true;
            this.btn_delItem.Click += new System.EventHandler(this.btn_delItem_Click);
            // 
            // btn_loadReportModel
            // 
            this.btn_loadReportModel.Location = new System.Drawing.Point(4, 4);
            this.btn_loadReportModel.Name = "btn_loadReportModel";
            this.btn_loadReportModel.Size = new System.Drawing.Size(137, 33);
            this.btn_loadReportModel.TabIndex = 25;
            this.btn_loadReportModel.Text = "加载报表模板";
            this.btn_loadReportModel.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.ckb_isOutReport);
            this.groupBox5.Controls.Add(this.ckb_saveOnSameReport);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Location = new System.Drawing.Point(3, 777);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(940, 130);
            this.groupBox5.TabIndex = 4;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "文件参数";
            // 
            // ckb_isOutReport
            // 
            this.ckb_isOutReport.AutoSize = true;
            this.ckb_isOutReport.Font = new System.Drawing.Font("宋体", 10F);
            this.ckb_isOutReport.Location = new System.Drawing.Point(6, 44);
            this.ckb_isOutReport.Name = "ckb_isOutReport";
            this.ckb_isOutReport.Size = new System.Drawing.Size(110, 18);
            this.ckb_isOutReport.TabIndex = 20;
            this.ckb_isOutReport.Text = "是否输出报表";
            this.ckb_isOutReport.UseVisualStyleBackColor = true;
            this.ckb_isOutReport.CheckedChanged += new System.EventHandler(this.ckb_isOutReport_CheckedChanged);
            // 
            // ckb_saveOnSameReport
            // 
            this.ckb_saveOnSameReport.AutoSize = true;
            this.ckb_saveOnSameReport.Font = new System.Drawing.Font("宋体", 10F);
            this.ckb_saveOnSameReport.Location = new System.Drawing.Point(6, 20);
            this.ckb_saveOnSameReport.Name = "ckb_saveOnSameReport";
            this.ckb_saveOnSameReport.Size = new System.Drawing.Size(124, 18);
            this.ckb_saveOnSameReport.TabIndex = 24;
            this.ckb_saveOnSameReport.Text = "保存到同一文件";
            this.ckb_saveOnSameReport.UseVisualStyleBackColor = true;
            this.ckb_saveOnSameReport.CheckedChanged += new System.EventHandler(this.ckb_saveOnSameReport_CheckedChanged);
            // 
            // FormUnionReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Name = "FormUnionReport";
            this.Size = new System.Drawing.Size(946, 910);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_resultClass)).EndInit();
            this.v.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_insertRowIndex)).EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dtgv_resultClass;
        private System.Windows.Forms.GroupBox v;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Button btn_updateReport;
        private System.Windows.Forms.TabControl tbc_reports;
        private System.Windows.Forms.Button btn_outReportModel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nud_insertRowIndex;
        private System.Windows.Forms.RadioButton rbtn_insertRowAt;
        private System.Windows.Forms.RadioButton rbtn_insertLastRow;
        private System.Windows.Forms.Button btn_delItem;
        private System.Windows.Forms.Button btn_loadReportModel;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.CheckBox ckb_isOutReport;
        private System.Windows.Forms.CheckBox ckb_saveOnSameReport;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_out;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_reportItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_reportDataFrom;
    }
}
