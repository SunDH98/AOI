namespace OutReportManager
{
    partial class FormProbeReport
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
            this.tbc_reportColDatas = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.dtgv_resultClass = new System.Windows.Forms.DataGridView();
            this.col_out = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.col_reportItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_reportDataFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.v = new System.Windows.Forms.GroupBox();
            this.nud_floatCount = new System.Windows.Forms.NumericUpDown();
            this.txt_unit = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.txt_headTextSpiltSymbol = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.nud_headTextIndex = new System.Windows.Forms.NumericUpDown();
            this.btn_getReportHeadText = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nud_insertRowIndex = new System.Windows.Forms.NumericUpDown();
            this.rbtn_insertRowAt = new System.Windows.Forms.RadioButton();
            this.rbtn_insertLastRow = new System.Windows.Forms.RadioButton();
            this.btn_saveManager = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txt_dataItemComponent = new System.Windows.Forms.TextBox();
            this.txt_newReportItemName = new System.Windows.Forms.TextBox();
            this.btn_delItem = new System.Windows.Forms.Button();
            this.btn_addNewItem = new System.Windows.Forms.Button();
            this.lbl_selectItem = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btn_outReportModel = new System.Windows.Forms.Button();
            this.btn_loadReportModel = new System.Windows.Forms.Button();
            this.ckb_isOutReport = new System.Windows.Forms.CheckBox();
            this.ckb_saveOnSameReport = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tbc_reportColDatas.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_resultClass)).BeginInit();
            this.v.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_floatCount)).BeginInit();
            this.groupBox7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_headTextIndex)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_insertRowIndex)).BeginInit();
            this.groupBox4.SuspendLayout();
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
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 84.8421F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15.1579F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1025, 924);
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
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1019, 777);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tbc_reportColDatas);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 2);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(551, 773);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "报表";
            // 
            // tbc_reportColDatas
            // 
            this.tbc_reportColDatas.Controls.Add(this.tabPage1);
            this.tbc_reportColDatas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_reportColDatas.Location = new System.Drawing.Point(3, 16);
            this.tbc_reportColDatas.Name = "tbc_reportColDatas";
            this.tbc_reportColDatas.SelectedIndex = 0;
            this.tbc_reportColDatas.Size = new System.Drawing.Size(545, 755);
            this.tbc_reportColDatas.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.dtgv_resultClass);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(537, 729);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "方法类型统计";
            this.tabPage1.UseVisualStyleBackColor = true;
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
            this.dtgv_resultClass.Location = new System.Drawing.Point(3, 3);
            this.dtgv_resultClass.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtgv_resultClass.Name = "dtgv_resultClass";
            this.dtgv_resultClass.RowHeadersWidth = 51;
            this.dtgv_resultClass.RowTemplate.Height = 27;
            this.dtgv_resultClass.Size = new System.Drawing.Size(531, 723);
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
            this.col_reportDataFrom.DataPropertyName = "DataComponent";
            this.col_reportDataFrom.HeaderText = "统计来源";
            this.col_reportDataFrom.MinimumWidth = 6;
            this.col_reportDataFrom.Name = "col_reportDataFrom";
            this.col_reportDataFrom.Width = 550;
            // 
            // v
            // 
            this.v.Controls.Add(this.nud_floatCount);
            this.v.Controls.Add(this.txt_unit);
            this.v.Controls.Add(this.label2);
            this.v.Controls.Add(this.label1);
            this.v.Controls.Add(this.groupBox7);
            this.v.Controls.Add(this.panel1);
            this.v.Controls.Add(this.btn_saveManager);
            this.v.Controls.Add(this.groupBox4);
            this.v.Controls.Add(this.txt_newReportItemName);
            this.v.Controls.Add(this.btn_delItem);
            this.v.Controls.Add(this.btn_addNewItem);
            this.v.Controls.Add(this.lbl_selectItem);
            this.v.Dock = System.Windows.Forms.DockStyle.Fill;
            this.v.Location = new System.Drawing.Point(560, 2);
            this.v.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.v.Name = "v";
            this.v.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.v.Size = new System.Drawing.Size(456, 773);
            this.v.TabIndex = 2;
            this.v.TabStop = false;
            this.v.Text = "操作";
            // 
            // nud_floatCount
            // 
            this.nud_floatCount.Location = new System.Drawing.Point(87, 222);
            this.nud_floatCount.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nud_floatCount.Name = "nud_floatCount";
            this.nud_floatCount.Size = new System.Drawing.Size(56, 21);
            this.nud_floatCount.TabIndex = 33;
            // 
            // txt_unit
            // 
            this.txt_unit.Location = new System.Drawing.Point(241, 221);
            this.txt_unit.Name = "txt_unit";
            this.txt_unit.Size = new System.Drawing.Size(56, 21);
            this.txt_unit.TabIndex = 32;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(160, 224);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 12);
            this.label2.TabIndex = 31;
            this.label2.Text = "数据单位符:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 224);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 12);
            this.label1.TabIndex = 30;
            this.label1.Text = "小数点位数:";
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.txt_headTextSpiltSymbol);
            this.groupBox7.Controls.Add(this.label7);
            this.groupBox7.Controls.Add(this.label6);
            this.groupBox7.Controls.Add(this.nud_headTextIndex);
            this.groupBox7.Controls.Add(this.btn_getReportHeadText);
            this.groupBox7.Location = new System.Drawing.Point(280, 675);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(152, 100);
            this.groupBox7.TabIndex = 29;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "标题获取";
            // 
            // txt_headTextSpiltSymbol
            // 
            this.txt_headTextSpiltSymbol.Font = new System.Drawing.Font("宋体", 9F);
            this.txt_headTextSpiltSymbol.Location = new System.Drawing.Point(56, 76);
            this.txt_headTextSpiltSymbol.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_headTextSpiltSymbol.Name = "txt_headTextSpiltSymbol";
            this.txt_headTextSpiltSymbol.Size = new System.Drawing.Size(89, 21);
            this.txt_headTextSpiltSymbol.TabIndex = 31;
            this.txt_headTextSpiltSymbol.Text = ",";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 81);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 12);
            this.label7.TabIndex = 30;
            this.label7.Text = "分割符:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 60);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 12);
            this.label6.TabIndex = 29;
            this.label6.Text = "标题行:";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_headTextIndex
            // 
            this.nud_headTextIndex.Location = new System.Drawing.Point(56, 54);
            this.nud_headTextIndex.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_headTextIndex.Name = "nud_headTextIndex";
            this.nud_headTextIndex.Size = new System.Drawing.Size(89, 21);
            this.nud_headTextIndex.TabIndex = 28;
            // 
            // btn_getReportHeadText
            // 
            this.btn_getReportHeadText.Location = new System.Drawing.Point(6, 19);
            this.btn_getReportHeadText.Name = "btn_getReportHeadText";
            this.btn_getReportHeadText.Size = new System.Drawing.Size(140, 33);
            this.btn_getReportHeadText.TabIndex = 27;
            this.btn_getReportHeadText.Text = "获取报表标题";
            this.btn_getReportHeadText.UseVisualStyleBackColor = true;
            this.btn_getReportHeadText.Click += new System.EventHandler(this.btn_getReportHeadText_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.nud_insertRowIndex);
            this.panel1.Controls.Add(this.rbtn_insertRowAt);
            this.panel1.Controls.Add(this.rbtn_insertLastRow);
            this.panel1.Location = new System.Drawing.Point(87, 719);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(187, 32);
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
            // btn_saveManager
            // 
            this.btn_saveManager.Location = new System.Drawing.Point(7, 250);
            this.btn_saveManager.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_saveManager.Name = "btn_saveManager";
            this.btn_saveManager.Size = new System.Drawing.Size(100, 33);
            this.btn_saveManager.TabIndex = 23;
            this.btn_saveManager.Text = "保存编辑";
            this.btn_saveManager.UseVisualStyleBackColor = true;
            this.btn_saveManager.Click += new System.EventHandler(this.btn_saveManager_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txt_dataItemComponent);
            this.groupBox4.Location = new System.Drawing.Point(4, 56);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(427, 151);
            this.groupBox4.TabIndex = 15;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "当前项数据组成";
            // 
            // txt_dataItemComponent
            // 
            this.txt_dataItemComponent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_dataItemComponent.Location = new System.Drawing.Point(3, 17);
            this.txt_dataItemComponent.Multiline = true;
            this.txt_dataItemComponent.Name = "txt_dataItemComponent";
            this.txt_dataItemComponent.Size = new System.Drawing.Size(421, 131);
            this.txt_dataItemComponent.TabIndex = 14;
            // 
            // txt_newReportItemName
            // 
            this.txt_newReportItemName.Font = new System.Drawing.Font("宋体", 9F);
            this.txt_newReportItemName.Location = new System.Drawing.Point(87, 692);
            this.txt_newReportItemName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_newReportItemName.Name = "txt_newReportItemName";
            this.txt_newReportItemName.Size = new System.Drawing.Size(187, 21);
            this.txt_newReportItemName.TabIndex = 7;
            // 
            // btn_delItem
            // 
            this.btn_delItem.Location = new System.Drawing.Point(4, 718);
            this.btn_delItem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_delItem.Name = "btn_delItem";
            this.btn_delItem.Size = new System.Drawing.Size(79, 33);
            this.btn_delItem.TabIndex = 6;
            this.btn_delItem.Text = "删除选中项";
            this.btn_delItem.UseVisualStyleBackColor = true;
            this.btn_delItem.Click += new System.EventHandler(this.btn_delItem_Click);
            // 
            // btn_addNewItem
            // 
            this.btn_addNewItem.Location = new System.Drawing.Point(3, 684);
            this.btn_addNewItem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_addNewItem.Name = "btn_addNewItem";
            this.btn_addNewItem.Size = new System.Drawing.Size(80, 33);
            this.btn_addNewItem.TabIndex = 5;
            this.btn_addNewItem.Text = "添加新项";
            this.btn_addNewItem.UseVisualStyleBackColor = true;
            this.btn_addNewItem.Click += new System.EventHandler(this.btn_addNewItem_Click);
            // 
            // lbl_selectItem
            // 
            this.lbl_selectItem.AutoSize = true;
            this.lbl_selectItem.Font = new System.Drawing.Font("宋体", 15F);
            this.lbl_selectItem.Location = new System.Drawing.Point(10, 16);
            this.lbl_selectItem.Name = "lbl_selectItem";
            this.lbl_selectItem.Size = new System.Drawing.Size(79, 20);
            this.lbl_selectItem.TabIndex = 0;
            this.lbl_selectItem.Text = "选择项:";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.btn_outReportModel);
            this.groupBox5.Controls.Add(this.btn_loadReportModel);
            this.groupBox5.Controls.Add(this.ckb_isOutReport);
            this.groupBox5.Controls.Add(this.ckb_saveOnSameReport);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Location = new System.Drawing.Point(3, 786);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(1019, 135);
            this.groupBox5.TabIndex = 4;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "文件参数";
            // 
            // btn_outReportModel
            // 
            this.btn_outReportModel.Location = new System.Drawing.Point(150, 96);
            this.btn_outReportModel.Name = "btn_outReportModel";
            this.btn_outReportModel.Size = new System.Drawing.Size(137, 33);
            this.btn_outReportModel.TabIndex = 26;
            this.btn_outReportModel.Text = "输出报表模板";
            this.btn_outReportModel.UseVisualStyleBackColor = true;
            this.btn_outReportModel.Click += new System.EventHandler(this.btn_outReportModel_Click);
            // 
            // btn_loadReportModel
            // 
            this.btn_loadReportModel.Location = new System.Drawing.Point(150, 20);
            this.btn_loadReportModel.Name = "btn_loadReportModel";
            this.btn_loadReportModel.Size = new System.Drawing.Size(137, 33);
            this.btn_loadReportModel.TabIndex = 25;
            this.btn_loadReportModel.Text = "加载报表模板";
            this.btn_loadReportModel.UseVisualStyleBackColor = true;
            this.btn_loadReportModel.Click += new System.EventHandler(this.btn_loadReportModel_Click);
            // 
            // ckb_isOutReport
            // 
            this.ckb_isOutReport.AutoSize = true;
            this.ckb_isOutReport.Font = new System.Drawing.Font("宋体", 10F);
            this.ckb_isOutReport.Location = new System.Drawing.Point(10, 47);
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
            this.ckb_saveOnSameReport.Location = new System.Drawing.Point(10, 23);
            this.ckb_saveOnSameReport.Name = "ckb_saveOnSameReport";
            this.ckb_saveOnSameReport.Size = new System.Drawing.Size(124, 18);
            this.ckb_saveOnSameReport.TabIndex = 24;
            this.ckb_saveOnSameReport.Text = "保存到同一文件";
            this.ckb_saveOnSameReport.UseVisualStyleBackColor = true;
            this.ckb_saveOnSameReport.CheckedChanged += new System.EventHandler(this.ckb_saveOnSameReport_CheckedChanged);
            // 
            // FormProbeReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Name = "FormProbeReport";
            this.Size = new System.Drawing.Size(1025, 924);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tbc_reportColDatas.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_resultClass)).EndInit();
            this.v.ResumeLayout(false);
            this.v.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_floatCount)).EndInit();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_headTextIndex)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_insertRowIndex)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TabControl tbc_reportColDatas;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dtgv_resultClass;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_out;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_reportItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_reportDataFrom;
        private System.Windows.Forms.GroupBox v;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.TextBox txt_headTextSpiltSymbol;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nud_headTextIndex;
        private System.Windows.Forms.Button btn_getReportHeadText;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nud_insertRowIndex;
        private System.Windows.Forms.RadioButton rbtn_insertRowAt;
        private System.Windows.Forms.RadioButton rbtn_insertLastRow;
        private System.Windows.Forms.Button btn_saveManager;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txt_dataItemComponent;
        private System.Windows.Forms.TextBox txt_newReportItemName;
        private System.Windows.Forms.Button btn_delItem;
        private System.Windows.Forms.Button btn_addNewItem;
        private System.Windows.Forms.Label lbl_selectItem;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btn_outReportModel;
        private System.Windows.Forms.Button btn_loadReportModel;
        private System.Windows.Forms.CheckBox ckb_isOutReport;
        private System.Windows.Forms.CheckBox ckb_saveOnSameReport;
        private System.Windows.Forms.NumericUpDown nud_floatCount;
        private System.Windows.Forms.TextBox txt_unit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}
