namespace OutLineResultManager
{
    partial class FormCombineOffsetSet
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
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.wfg_sub = new WaferDisp.WaferGrid();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.wfg_main = new WaferDisp.WaferGrid();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.btn_checkDif = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_g2Dif = new System.Windows.Forms.Label();
            this.lbl_g2Point2 = new System.Windows.Forms.Label();
            this.lbl_g2Point1 = new System.Windows.Forms.Label();
            this.lbl_g1DIf = new System.Windows.Forms.Label();
            this.lbl_g1point2 = new System.Windows.Forms.Label();
            this.rbtn_checkGroup1 = new System.Windows.Forms.RadioButton();
            this.lbl_g1Point1 = new System.Windows.Forms.Label();
            this.rbtn_checkGroup2 = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.nud_searchSize = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_combineState = new System.Windows.Forms.Label();
            this.lbl_offsetRow = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nud_offsetRow = new System.Windows.Forms.NumericUpDown();
            this.nud_offsetCol = new System.Windows.Forms.NumericUpDown();
            this.cbx_setOffset = new System.Windows.Forms.CheckBox();
            this.cbx_manualNoCheckCombine = new System.Windows.Forms.CheckBox();
            this.btn_combine = new System.Windows.Forms.Button();
            this.gbx_Main = new System.Windows.Forms.GroupBox();
            this.lbl_mainLocaCol = new System.Windows.Forms.Label();
            this.lbl_mainLocaRow = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbx_subMap = new System.Windows.Forms.GroupBox();
            this.lbl_subLocaCol = new System.Windows.Forms.Label();
            this.lbl_subLocaRow = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.hWindow_main = new ViewWindow.HWindow_Final();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_searchSize)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_offsetRow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_offsetCol)).BeginInit();
            this.gbx_Main.SuspendLayout();
            this.gbx_subMap.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.tableLayoutPanel2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1455, 880);
            this.splitContainer1.SplitterDistance = 1019;
            this.splitContainer1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.groupBox4, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.groupBox3, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1019, 880);
            this.tableLayoutPanel2.TabIndex = 3;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.wfg_sub);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Location = new System.Drawing.Point(512, 3);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(504, 874);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "副Map";
            // 
            // wfg_sub
            // 
            this.wfg_sub.DetailGridSize = new System.Drawing.Size(0, 0);
            this.wfg_sub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wfg_sub.IsDetail = false;
            this.wfg_sub.Location = new System.Drawing.Point(3, 17);
            this.wfg_sub.Margin = new System.Windows.Forms.Padding(4);
            this.wfg_sub.Name = "wfg_sub";
            this.wfg_sub.Size = new System.Drawing.Size(498, 854);
            this.wfg_sub.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.wfg_main);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(3, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(503, 874);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "主Map";
            // 
            // wfg_main
            // 
            this.wfg_main.DetailGridSize = new System.Drawing.Size(0, 0);
            this.wfg_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wfg_main.IsDetail = false;
            this.wfg_main.Location = new System.Drawing.Point(3, 17);
            this.wfg_main.Margin = new System.Windows.Forms.Padding(4);
            this.wfg_main.Name = "wfg_main";
            this.wfg_main.Size = new System.Drawing.Size(497, 854);
            this.wfg_main.TabIndex = 1;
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
            this.splitContainer2.Panel1.Controls.Add(this.btn_checkDif);
            this.splitContainer2.Panel1.Controls.Add(this.tableLayoutPanel3);
            this.splitContainer2.Panel1.Controls.Add(this.label4);
            this.splitContainer2.Panel1.Controls.Add(this.nud_searchSize);
            this.splitContainer2.Panel1.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer2.Panel1.Controls.Add(this.cbx_setOffset);
            this.splitContainer2.Panel1.Controls.Add(this.cbx_manualNoCheckCombine);
            this.splitContainer2.Panel1.Controls.Add(this.btn_combine);
            this.splitContainer2.Panel1.Controls.Add(this.gbx_Main);
            this.splitContainer2.Panel1.Controls.Add(this.gbx_subMap);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.hWindow_main);
            this.splitContainer2.Size = new System.Drawing.Size(432, 880);
            this.splitContainer2.SplitterDistance = 322;
            this.splitContainer2.TabIndex = 6;
            // 
            // btn_checkDif
            // 
            this.btn_checkDif.Location = new System.Drawing.Point(74, 207);
            this.btn_checkDif.Name = "btn_checkDif";
            this.btn_checkDif.Size = new System.Drawing.Size(63, 66);
            this.btn_checkDif.TabIndex = 14;
            this.btn_checkDif.Text = "校验偏差";
            this.btn_checkDif.UseVisualStyleBackColor = true;
            this.btn_checkDif.Click += new System.EventHandler(this.btn_checkDif_Click);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 4;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tableLayoutPanel3.Controls.Add(this.lbl_g2Dif, 3, 1);
            this.tableLayoutPanel3.Controls.Add(this.lbl_g2Point2, 2, 1);
            this.tableLayoutPanel3.Controls.Add(this.lbl_g2Point1, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.lbl_g1DIf, 3, 0);
            this.tableLayoutPanel3.Controls.Add(this.lbl_g1point2, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.rbtn_checkGroup1, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.lbl_g1Point1, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.rbtn_checkGroup2, 0, 1);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(143, 207);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(242, 66);
            this.tableLayoutPanel3.TabIndex = 13;
            // 
            // lbl_g2Dif
            // 
            this.lbl_g2Dif.AutoSize = true;
            this.lbl_g2Dif.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_g2Dif.Location = new System.Drawing.Point(178, 33);
            this.lbl_g2Dif.Name = "lbl_g2Dif";
            this.lbl_g2Dif.Size = new System.Drawing.Size(61, 33);
            this.lbl_g2Dif.TabIndex = 7;
            this.lbl_g2Dif.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_g2Point2
            // 
            this.lbl_g2Point2.AutoSize = true;
            this.lbl_g2Point2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_g2Point2.Location = new System.Drawing.Point(113, 33);
            this.lbl_g2Point2.Name = "lbl_g2Point2";
            this.lbl_g2Point2.Size = new System.Drawing.Size(59, 33);
            this.lbl_g2Point2.TabIndex = 6;
            this.lbl_g2Point2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_g2Point1
            // 
            this.lbl_g2Point1.AutoSize = true;
            this.lbl_g2Point1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_g2Point1.Location = new System.Drawing.Point(48, 33);
            this.lbl_g2Point1.Name = "lbl_g2Point1";
            this.lbl_g2Point1.Size = new System.Drawing.Size(59, 33);
            this.lbl_g2Point1.TabIndex = 5;
            this.lbl_g2Point1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_g1DIf
            // 
            this.lbl_g1DIf.AutoSize = true;
            this.lbl_g1DIf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_g1DIf.Location = new System.Drawing.Point(178, 0);
            this.lbl_g1DIf.Name = "lbl_g1DIf";
            this.lbl_g1DIf.Size = new System.Drawing.Size(61, 33);
            this.lbl_g1DIf.TabIndex = 4;
            this.lbl_g1DIf.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_g1point2
            // 
            this.lbl_g1point2.AutoSize = true;
            this.lbl_g1point2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_g1point2.Location = new System.Drawing.Point(113, 0);
            this.lbl_g1point2.Name = "lbl_g1point2";
            this.lbl_g1point2.Size = new System.Drawing.Size(59, 33);
            this.lbl_g1point2.TabIndex = 3;
            this.lbl_g1point2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rbtn_checkGroup1
            // 
            this.rbtn_checkGroup1.AutoSize = true;
            this.rbtn_checkGroup1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rbtn_checkGroup1.Location = new System.Drawing.Point(2, 2);
            this.rbtn_checkGroup1.Margin = new System.Windows.Forms.Padding(2);
            this.rbtn_checkGroup1.Name = "rbtn_checkGroup1";
            this.rbtn_checkGroup1.Size = new System.Drawing.Size(41, 29);
            this.rbtn_checkGroup1.TabIndex = 0;
            this.rbtn_checkGroup1.TabStop = true;
            this.rbtn_checkGroup1.Text = "组1";
            this.rbtn_checkGroup1.UseVisualStyleBackColor = true;
            // 
            // lbl_g1Point1
            // 
            this.lbl_g1Point1.AutoSize = true;
            this.lbl_g1Point1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_g1Point1.Location = new System.Drawing.Point(48, 0);
            this.lbl_g1Point1.Name = "lbl_g1Point1";
            this.lbl_g1Point1.Size = new System.Drawing.Size(59, 33);
            this.lbl_g1Point1.TabIndex = 2;
            this.lbl_g1Point1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rbtn_checkGroup2
            // 
            this.rbtn_checkGroup2.AutoSize = true;
            this.rbtn_checkGroup2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rbtn_checkGroup2.Location = new System.Drawing.Point(2, 35);
            this.rbtn_checkGroup2.Margin = new System.Windows.Forms.Padding(2);
            this.rbtn_checkGroup2.Name = "rbtn_checkGroup2";
            this.rbtn_checkGroup2.Size = new System.Drawing.Size(41, 29);
            this.rbtn_checkGroup2.TabIndex = 1;
            this.rbtn_checkGroup2.TabStop = true;
            this.rbtn_checkGroup2.Text = "组2";
            this.rbtn_checkGroup2.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(147, 283);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 12);
            this.label4.TabIndex = 11;
            this.label4.Text = "合档确认范围:";
            // 
            // nud_searchSize
            // 
            this.nud_searchSize.Location = new System.Drawing.Point(230, 279);
            this.nud_searchSize.Margin = new System.Windows.Forms.Padding(2);
            this.nud_searchSize.Name = "nud_searchSize";
            this.nud_searchSize.Size = new System.Drawing.Size(51, 21);
            this.nud_searchSize.TabIndex = 10;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.13953F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61.86047F));
            this.tableLayoutPanel1.Controls.Add(this.lbl_combineState, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lbl_offsetRow, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.nud_offsetRow, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.nud_offsetCol, 1, 2);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(5, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(380, 86);
            this.tableLayoutPanel1.TabIndex = 9;
            // 
            // lbl_combineState
            // 
            this.lbl_combineState.AutoSize = true;
            this.lbl_combineState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_combineState.Font = new System.Drawing.Font("宋体", 17F);
            this.lbl_combineState.Location = new System.Drawing.Point(147, 0);
            this.lbl_combineState.Name = "lbl_combineState";
            this.lbl_combineState.Size = new System.Drawing.Size(230, 28);
            this.lbl_combineState.TabIndex = 0;
            this.lbl_combineState.Text = "合档状态";
            this.lbl_combineState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_offsetRow
            // 
            this.lbl_offsetRow.AutoSize = true;
            this.lbl_offsetRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_offsetRow.Font = new System.Drawing.Font("宋体", 10F);
            this.lbl_offsetRow.Location = new System.Drawing.Point(3, 28);
            this.lbl_offsetRow.Name = "lbl_offsetRow";
            this.lbl_offsetRow.Size = new System.Drawing.Size(138, 28);
            this.lbl_offsetRow.TabIndex = 1;
            this.lbl_offsetRow.Text = "行偏移:";
            this.lbl_offsetRow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("宋体", 10F);
            this.label1.Location = new System.Drawing.Point(3, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(138, 30);
            this.label1.TabIndex = 3;
            this.label1.Text = "列偏移:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nud_offsetRow
            // 
            this.nud_offsetRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_offsetRow.Location = new System.Drawing.Point(147, 31);
            this.nud_offsetRow.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nud_offsetRow.Minimum = new decimal(new int[] {
            999999,
            0,
            0,
            -2147483648});
            this.nud_offsetRow.Name = "nud_offsetRow";
            this.nud_offsetRow.Size = new System.Drawing.Size(230, 21);
            this.nud_offsetRow.TabIndex = 5;
            // 
            // nud_offsetCol
            // 
            this.nud_offsetCol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nud_offsetCol.Location = new System.Drawing.Point(147, 59);
            this.nud_offsetCol.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nud_offsetCol.Minimum = new decimal(new int[] {
            999999,
            0,
            0,
            -2147483648});
            this.nud_offsetCol.Name = "nud_offsetCol";
            this.nud_offsetCol.Size = new System.Drawing.Size(230, 21);
            this.nud_offsetCol.TabIndex = 6;
            // 
            // cbx_setOffset
            // 
            this.cbx_setOffset.AutoSize = true;
            this.cbx_setOffset.Location = new System.Drawing.Point(5, 93);
            this.cbx_setOffset.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_setOffset.Name = "cbx_setOffset";
            this.cbx_setOffset.Size = new System.Drawing.Size(234, 16);
            this.cbx_setOffset.TabIndex = 8;
            this.cbx_setOffset.Text = "设置偏差(勾选上才可以指定map间差距)";
            this.cbx_setOffset.UseVisualStyleBackColor = true;
            // 
            // cbx_manualNoCheckCombine
            // 
            this.cbx_manualNoCheckCombine.AutoSize = true;
            this.cbx_manualNoCheckCombine.Location = new System.Drawing.Point(5, 280);
            this.cbx_manualNoCheckCombine.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_manualNoCheckCombine.Name = "cbx_manualNoCheckCombine";
            this.cbx_manualNoCheckCombine.Size = new System.Drawing.Size(108, 16);
            this.cbx_manualNoCheckCombine.TabIndex = 6;
            this.cbx_manualNoCheckCombine.Text = "手动合档不自检";
            this.cbx_manualNoCheckCombine.UseVisualStyleBackColor = true;
            this.cbx_manualNoCheckCombine.CheckedChanged += new System.EventHandler(this.cbx_manualNoCheckCombine_CheckedChanged);
            // 
            // btn_combine
            // 
            this.btn_combine.Location = new System.Drawing.Point(5, 207);
            this.btn_combine.Name = "btn_combine";
            this.btn_combine.Size = new System.Drawing.Size(63, 66);
            this.btn_combine.TabIndex = 5;
            this.btn_combine.Text = "模拟合档";
            this.btn_combine.UseVisualStyleBackColor = true;
            this.btn_combine.Click += new System.EventHandler(this.btn_combine_Click);
            // 
            // gbx_Main
            // 
            this.gbx_Main.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.gbx_Main.Controls.Add(this.lbl_mainLocaCol);
            this.gbx_Main.Controls.Add(this.lbl_mainLocaRow);
            this.gbx_Main.Controls.Add(this.label3);
            this.gbx_Main.Controls.Add(this.label2);
            this.gbx_Main.Location = new System.Drawing.Point(5, 122);
            this.gbx_Main.Name = "gbx_Main";
            this.gbx_Main.Size = new System.Drawing.Size(160, 79);
            this.gbx_Main.TabIndex = 0;
            this.gbx_Main.TabStop = false;
            this.gbx_Main.Text = "主Map信息";
            // 
            // lbl_mainLocaCol
            // 
            this.lbl_mainLocaCol.AutoSize = true;
            this.lbl_mainLocaCol.Location = new System.Drawing.Point(69, 45);
            this.lbl_mainLocaCol.Name = "lbl_mainLocaCol";
            this.lbl_mainLocaCol.Size = new System.Drawing.Size(0, 12);
            this.lbl_mainLocaCol.TabIndex = 3;
            // 
            // lbl_mainLocaRow
            // 
            this.lbl_mainLocaRow.AutoSize = true;
            this.lbl_mainLocaRow.Location = new System.Drawing.Point(68, 21);
            this.lbl_mainLocaRow.Name = "lbl_mainLocaRow";
            this.lbl_mainLocaRow.Size = new System.Drawing.Size(0, 12);
            this.lbl_mainLocaRow.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 45);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 12);
            this.label3.TabIndex = 1;
            this.label3.Text = "列坐标C：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "行坐标R：";
            // 
            // gbx_subMap
            // 
            this.gbx_subMap.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.gbx_subMap.Controls.Add(this.lbl_subLocaCol);
            this.gbx_subMap.Controls.Add(this.lbl_subLocaRow);
            this.gbx_subMap.Controls.Add(this.label6);
            this.gbx_subMap.Controls.Add(this.label7);
            this.gbx_subMap.Location = new System.Drawing.Point(207, 122);
            this.gbx_subMap.Name = "gbx_subMap";
            this.gbx_subMap.Size = new System.Drawing.Size(176, 79);
            this.gbx_subMap.TabIndex = 1;
            this.gbx_subMap.TabStop = false;
            this.gbx_subMap.Text = "副Map信息";
            // 
            // lbl_subLocaCol
            // 
            this.lbl_subLocaCol.AutoSize = true;
            this.lbl_subLocaCol.Location = new System.Drawing.Point(69, 50);
            this.lbl_subLocaCol.Name = "lbl_subLocaCol";
            this.lbl_subLocaCol.Size = new System.Drawing.Size(0, 12);
            this.lbl_subLocaCol.TabIndex = 7;
            // 
            // lbl_subLocaRow
            // 
            this.lbl_subLocaRow.AutoSize = true;
            this.lbl_subLocaRow.Location = new System.Drawing.Point(68, 26);
            this.lbl_subLocaRow.Name = "lbl_subLocaRow";
            this.lbl_subLocaRow.Size = new System.Drawing.Size(0, 12);
            this.lbl_subLocaRow.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 50);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 12);
            this.label6.TabIndex = 5;
            this.label6.Text = "列坐标C：";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 26);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 12);
            this.label7.TabIndex = 4;
            this.label7.Text = "行坐标R：";
            // 
            // hWindow_main
            // 
            this.hWindow_main.AllowDrop = true;
            this.hWindow_main.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_main.IsbarVisible = true;
            this.hWindow_main.Location = new System.Drawing.Point(0, 0);
            this.hWindow_main.Margin = new System.Windows.Forms.Padding(4);
            this.hWindow_main.Name = "hWindow_main";
            this.hWindow_main.Size = new System.Drawing.Size(432, 554);
            this.hWindow_main.TabIndex = 2;
            // 
            // FormCombineOffsetSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1455, 880);
            this.Controls.Add(this.splitContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormCombineOffsetSet";
            this.Text = "FormCombineOffsetSet";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_searchSize)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_offsetRow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_offsetCol)).EndInit();
            this.gbx_Main.ResumeLayout(false);
            this.gbx_Main.PerformLayout();
            this.gbx_subMap.ResumeLayout(false);
            this.gbx_subMap.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.GroupBox gbx_subMap;
        private System.Windows.Forms.Label lbl_subLocaCol;
        private System.Windows.Forms.Label lbl_subLocaRow;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox gbx_Main;
        private System.Windows.Forms.Label lbl_mainLocaCol;
        private System.Windows.Forms.Label lbl_mainLocaRow;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox3;
        private WaferDisp.WaferGrid wfg_main;
        private System.Windows.Forms.GroupBox groupBox4;
        private WaferDisp.WaferGrid wfg_sub;
        private System.Windows.Forms.Button btn_combine;
        private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.CheckBox cbx_manualNoCheckCombine;
        private System.Windows.Forms.CheckBox cbx_setOffset;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lbl_combineState;
        private System.Windows.Forms.Label lbl_offsetRow;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nud_offsetRow;
        private System.Windows.Forms.NumericUpDown nud_offsetCol;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nud_searchSize;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label lbl_g2Dif;
        private System.Windows.Forms.Label lbl_g2Point2;
        private System.Windows.Forms.Label lbl_g2Point1;
        private System.Windows.Forms.Label lbl_g1DIf;
        private System.Windows.Forms.Label lbl_g1point2;
        private System.Windows.Forms.RadioButton rbtn_checkGroup1;
        private System.Windows.Forms.Label lbl_g1Point1;
        private System.Windows.Forms.RadioButton rbtn_checkGroup2;
        private System.Windows.Forms.Button btn_checkDif;
    }
}