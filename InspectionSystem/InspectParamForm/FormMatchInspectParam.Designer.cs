namespace InspectionSystem.InspectParamForm
{
    partial class FormMatchInspectParam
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
            this.cbx_imgChannel = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.nud_scoreFilterValue = new System.Windows.Forms.NumericUpDown();
            this.nud_matchScore = new System.Windows.Forms.NumericUpDown();
            this.cbx_ScoreFilter = new System.Windows.Forms.CheckBox();
            this.txt_mathLevelMax = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txt_testGreediness = new System.Windows.Forms.TextBox();
            this.cbx_subpixel = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txt_matchLevels = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txt_matchOverlap = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_matchExtendAngle = new System.Windows.Forms.TextBox();
            this.txt_matchStartAngle = new System.Windows.Forms.TextBox();
            this.txt_matchNum = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cbx_use = new System.Windows.Forms.CheckBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.hWindow_main = new ViewWindow.HWindow_Final();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.nud_gaussSize = new System.Windows.Forms.NumericUpDown();
            this.nud_emphasizeFactor = new System.Windows.Forms.NumericUpDown();
            this.nud_emphasizeArea = new System.Windows.Forms.NumericUpDown();
            this.cbx_enableEmphasize = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbx_enableGauss = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.nud_meanSize = new System.Windows.Forms.NumericUpDown();
            this.nud_add = new System.Windows.Forms.NumericUpDown();
            this.nud_meanNum = new System.Windows.Forms.NumericUpDown();
            this.cbx_useScaleImage = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.ckb_useSmooth = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cbx_matchedFilter = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.nud_imageIndex = new System.Windows.Forms.NumericUpDown();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txt_ColRedundancy = new System.Windows.Forms.TextBox();
            this.txt_RowRedundancy = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.cbx_autoNumLevels = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_scoreFilterValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_matchScore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_gaussSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_emphasizeFactor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_emphasizeArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_meanSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_add)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_meanNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_imageIndex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbx_imgChannel
            // 
            this.cbx_imgChannel.FormattingEnabled = true;
            this.cbx_imgChannel.Location = new System.Drawing.Point(74, 71);
            this.cbx_imgChannel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_imgChannel.Name = "cbx_imgChannel";
            this.cbx_imgChannel.Size = new System.Drawing.Size(59, 20);
            this.cbx_imgChannel.TabIndex = 21;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(3, 74);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 12);
            this.label10.TabIndex = 20;
            this.label10.Text = "定位通道：";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbx_autoNumLevels);
            this.groupBox1.Controls.Add(this.nud_scoreFilterValue);
            this.groupBox1.Controls.Add(this.nud_matchScore);
            this.groupBox1.Controls.Add(this.cbx_ScoreFilter);
            this.groupBox1.Controls.Add(this.txt_mathLevelMax);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.txt_testGreediness);
            this.groupBox1.Controls.Add(this.cbx_subpixel);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.txt_matchLevels);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.txt_matchOverlap);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txt_matchExtendAngle);
            this.groupBox1.Controls.Add(this.txt_matchStartAngle);
            this.groupBox1.Controls.Add(this.txt_matchNum);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label28);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(310, 341);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "匹配定位参数";
            // 
            // nud_scoreFilterValue
            // 
            this.nud_scoreFilterValue.DecimalPlaces = 2;
            this.nud_scoreFilterValue.Location = new System.Drawing.Point(228, 42);
            this.nud_scoreFilterValue.Margin = new System.Windows.Forms.Padding(2);
            this.nud_scoreFilterValue.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_scoreFilterValue.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nud_scoreFilterValue.Name = "nud_scoreFilterValue";
            this.nud_scoreFilterValue.Size = new System.Drawing.Size(50, 21);
            this.nud_scoreFilterValue.TabIndex = 25;
            this.nud_scoreFilterValue.Value = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            // 
            // nud_matchScore
            // 
            this.nud_matchScore.DecimalPlaces = 2;
            this.nud_matchScore.Location = new System.Drawing.Point(175, 42);
            this.nud_matchScore.Margin = new System.Windows.Forms.Padding(2);
            this.nud_matchScore.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_matchScore.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nud_matchScore.Name = "nud_matchScore";
            this.nud_matchScore.Size = new System.Drawing.Size(50, 21);
            this.nud_matchScore.TabIndex = 24;
            this.nud_matchScore.Value = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            // 
            // cbx_ScoreFilter
            // 
            this.cbx_ScoreFilter.AutoSize = true;
            this.cbx_ScoreFilter.Location = new System.Drawing.Point(280, 46);
            this.cbx_ScoreFilter.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_ScoreFilter.Name = "cbx_ScoreFilter";
            this.cbx_ScoreFilter.Size = new System.Drawing.Size(15, 14);
            this.cbx_ScoreFilter.TabIndex = 23;
            this.cbx_ScoreFilter.UseVisualStyleBackColor = true;
            // 
            // txt_mathLevelMax
            // 
            this.txt_mathLevelMax.Location = new System.Drawing.Point(217, 158);
            this.txt_mathLevelMax.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_mathLevelMax.Name = "txt_mathLevelMax";
            this.txt_mathLevelMax.Size = new System.Drawing.Size(44, 21);
            this.txt_mathLevelMax.TabIndex = 22;
            this.txt_mathLevelMax.Text = "3";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(14, 190);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(47, 12);
            this.label16.TabIndex = 20;
            this.label16.Text = "贪心度:";
            // 
            // txt_testGreediness
            // 
            this.txt_testGreediness.Location = new System.Drawing.Point(173, 186);
            this.txt_testGreediness.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_testGreediness.Name = "txt_testGreediness";
            this.txt_testGreediness.Size = new System.Drawing.Size(124, 21);
            this.txt_testGreediness.TabIndex = 21;
            this.txt_testGreediness.Text = "0.9";
            // 
            // cbx_subpixel
            // 
            this.cbx_subpixel.FormattingEnabled = true;
            this.cbx_subpixel.Items.AddRange(new object[] {
            "none",
            "interpolation",
            "least_squares",
            "least_squares_high",
            "least_squares_very_high"});
            this.cbx_subpixel.Location = new System.Drawing.Point(173, 214);
            this.cbx_subpixel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_subpixel.Name = "cbx_subpixel";
            this.cbx_subpixel.Size = new System.Drawing.Size(124, 20);
            this.cbx_subpixel.TabIndex = 19;
            this.cbx_subpixel.Text = "least_squares";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(14, 218);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(77, 12);
            this.label15.TabIndex = 18;
            this.label15.Text = "亚像素模式：";
            // 
            // txt_matchLevels
            // 
            this.txt_matchLevels.Location = new System.Drawing.Point(173, 158);
            this.txt_matchLevels.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_matchLevels.Name = "txt_matchLevels";
            this.txt_matchLevels.Size = new System.Drawing.Size(39, 21);
            this.txt_matchLevels.TabIndex = 17;
            this.txt_matchLevels.Text = "3";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(14, 166);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(95, 12);
            this.label14.TabIndex = 16;
            this.label14.Text = "金字塔层数(0~5)";
            // 
            // txt_matchOverlap
            // 
            this.txt_matchOverlap.Location = new System.Drawing.Point(175, 126);
            this.txt_matchOverlap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_matchOverlap.Name = "txt_matchOverlap";
            this.txt_matchOverlap.Size = new System.Drawing.Size(122, 21);
            this.txt_matchOverlap.TabIndex = 15;
            this.txt_matchOverlap.Text = "1";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(14, 134);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(131, 12);
            this.label13.TabIndex = 14;
            this.label13.Text = "重叠度(0~1:0为不重叠)";
            // 
            // txt_matchExtendAngle
            // 
            this.txt_matchExtendAngle.Location = new System.Drawing.Point(175, 102);
            this.txt_matchExtendAngle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_matchExtendAngle.Name = "txt_matchExtendAngle";
            this.txt_matchExtendAngle.Size = new System.Drawing.Size(122, 21);
            this.txt_matchExtendAngle.TabIndex = 8;
            this.txt_matchExtendAngle.Text = "20";
            // 
            // txt_matchStartAngle
            // 
            this.txt_matchStartAngle.Location = new System.Drawing.Point(175, 70);
            this.txt_matchStartAngle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_matchStartAngle.Name = "txt_matchStartAngle";
            this.txt_matchStartAngle.Size = new System.Drawing.Size(122, 21);
            this.txt_matchStartAngle.TabIndex = 9;
            this.txt_matchStartAngle.Text = "-10";
            // 
            // txt_matchNum
            // 
            this.txt_matchNum.Location = new System.Drawing.Point(175, 14);
            this.txt_matchNum.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_matchNum.Name = "txt_matchNum";
            this.txt_matchNum.Size = new System.Drawing.Size(122, 21);
            this.txt_matchNum.TabIndex = 10;
            this.txt_matchNum.Text = "500";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(14, 106);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(125, 12);
            this.label8.TabIndex = 3;
            this.label8.Text = "定位延伸角度（0~20）";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(14, 76);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(137, 12);
            this.label7.TabIndex = 5;
            this.label7.Text = "定位起始角度（-10~10）";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(14, 22);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(53, 12);
            this.label28.TabIndex = 6;
            this.label28.Text = "定位数量";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(14, 46);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(95, 12);
            this.label6.TabIndex = 7;
            this.label6.Text = "定位分数（0~1）";
            // 
            // cbx_use
            // 
            this.cbx_use.AutoSize = true;
            this.cbx_use.Font = new System.Drawing.Font("宋体", 12F);
            this.cbx_use.Location = new System.Drawing.Point(4, 2);
            this.cbx_use.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_use.Name = "cbx_use";
            this.cbx_use.Size = new System.Drawing.Size(58, 20);
            this.cbx_use.TabIndex = 7;
            this.cbx_use.Text = "启用";
            this.cbx_use.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.hWindow_main);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox3);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer1.Size = new System.Drawing.Size(671, 341);
            this.splitContainer1.SplitterDistance = 357;
            this.splitContainer1.TabIndex = 8;
            // 
            // hWindow_main
            // 
            this.hWindow_main.AllowDrop = true;
            this.hWindow_main.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_main.IsbarVisible = true;
            this.hWindow_main.Location = new System.Drawing.Point(0, 120);
            this.hWindow_main.Margin = new System.Windows.Forms.Padding(4);
            this.hWindow_main.Name = "hWindow_main";
            this.hWindow_main.Size = new System.Drawing.Size(357, 221);
            this.hWindow_main.TabIndex = 4;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.nud_gaussSize);
            this.groupBox3.Controls.Add(this.nud_emphasizeFactor);
            this.groupBox3.Controls.Add(this.nud_emphasizeArea);
            this.groupBox3.Controls.Add(this.cbx_enableEmphasize);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.cbx_enableGauss);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.nud_meanSize);
            this.groupBox3.Controls.Add(this.nud_add);
            this.groupBox3.Controls.Add(this.nud_meanNum);
            this.groupBox3.Controls.Add(this.cbx_useScaleImage);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.ckb_useSmooth);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox3.Location = new System.Drawing.Point(0, 0);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(357, 120);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "匹配预处理参数";
            // 
            // nud_gaussSize
            // 
            this.nud_gaussSize.Location = new System.Drawing.Point(92, 38);
            this.nud_gaussSize.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nud_gaussSize.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nud_gaussSize.Name = "nud_gaussSize";
            this.nud_gaussSize.Size = new System.Drawing.Size(38, 21);
            this.nud_gaussSize.TabIndex = 37;
            this.nud_gaussSize.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // nud_emphasizeFactor
            // 
            this.nud_emphasizeFactor.Location = new System.Drawing.Point(149, 86);
            this.nud_emphasizeFactor.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nud_emphasizeFactor.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nud_emphasizeFactor.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_emphasizeFactor.Name = "nud_emphasizeFactor";
            this.nud_emphasizeFactor.Size = new System.Drawing.Size(52, 21);
            this.nud_emphasizeFactor.TabIndex = 36;
            this.nud_emphasizeFactor.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // nud_emphasizeArea
            // 
            this.nud_emphasizeArea.Location = new System.Drawing.Point(92, 84);
            this.nud_emphasizeArea.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nud_emphasizeArea.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nud_emphasizeArea.Name = "nud_emphasizeArea";
            this.nud_emphasizeArea.Size = new System.Drawing.Size(51, 21);
            this.nud_emphasizeArea.TabIndex = 35;
            this.nud_emphasizeArea.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // cbx_enableEmphasize
            // 
            this.cbx_enableEmphasize.AutoSize = true;
            this.cbx_enableEmphasize.Location = new System.Drawing.Point(9, 86);
            this.cbx_enableEmphasize.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_enableEmphasize.Name = "cbx_enableEmphasize";
            this.cbx_enableEmphasize.Size = new System.Drawing.Size(15, 14);
            this.cbx_enableEmphasize.TabIndex = 34;
            this.cbx_enableEmphasize.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 33;
            this.label1.Text = "灰度增强";
            // 
            // cbx_enableGauss
            // 
            this.cbx_enableGauss.AutoSize = true;
            this.cbx_enableGauss.Location = new System.Drawing.Point(9, 40);
            this.cbx_enableGauss.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_enableGauss.Name = "cbx_enableGauss";
            this.cbx_enableGauss.Size = new System.Drawing.Size(15, 14);
            this.cbx_enableGauss.TabIndex = 32;
            this.cbx_enableGauss.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 12);
            this.label3.TabIndex = 31;
            this.label3.Text = "平滑";
            // 
            // nud_meanSize
            // 
            this.nud_meanSize.Location = new System.Drawing.Point(92, 16);
            this.nud_meanSize.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nud_meanSize.Name = "nud_meanSize";
            this.nud_meanSize.Size = new System.Drawing.Size(38, 21);
            this.nud_meanSize.TabIndex = 30;
            this.nud_meanSize.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // nud_add
            // 
            this.nud_add.Location = new System.Drawing.Point(149, 60);
            this.nud_add.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nud_add.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nud_add.Minimum = new decimal(new int[] {
            5000,
            0,
            0,
            -2147483648});
            this.nud_add.Name = "nud_add";
            this.nud_add.Size = new System.Drawing.Size(52, 21);
            this.nud_add.TabIndex = 29;
            this.nud_add.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // nud_meanNum
            // 
            this.nud_meanNum.DecimalPlaces = 2;
            this.nud_meanNum.Location = new System.Drawing.Point(92, 58);
            this.nud_meanNum.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nud_meanNum.Name = "nud_meanNum";
            this.nud_meanNum.Size = new System.Drawing.Size(51, 21);
            this.nud_meanNum.TabIndex = 28;
            this.nud_meanNum.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // cbx_useScaleImage
            // 
            this.cbx_useScaleImage.AutoSize = true;
            this.cbx_useScaleImage.Location = new System.Drawing.Point(9, 62);
            this.cbx_useScaleImage.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_useScaleImage.Name = "cbx_useScaleImage";
            this.cbx_useScaleImage.Size = new System.Drawing.Size(15, 14);
            this.cbx_useScaleImage.TabIndex = 18;
            this.cbx_useScaleImage.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(28, 62);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 17;
            this.label5.Text = "灰度缩放";
            // 
            // ckb_useSmooth
            // 
            this.ckb_useSmooth.AutoSize = true;
            this.ckb_useSmooth.Location = new System.Drawing.Point(9, 18);
            this.ckb_useSmooth.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_useSmooth.Name = "ckb_useSmooth";
            this.ckb_useSmooth.Size = new System.Drawing.Size(15, 14);
            this.ckb_useSmooth.TabIndex = 14;
            this.ckb_useSmooth.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(28, 18);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 12);
            this.label9.TabIndex = 3;
            this.label9.Text = "噪音滤除";
            // 
            // cbx_matchedFilter
            // 
            this.cbx_matchedFilter.AutoSize = true;
            this.cbx_matchedFilter.Font = new System.Drawing.Font("宋体", 12F);
            this.cbx_matchedFilter.Location = new System.Drawing.Point(4, 26);
            this.cbx_matchedFilter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_matchedFilter.Name = "cbx_matchedFilter";
            this.cbx_matchedFilter.Size = new System.Drawing.Size(106, 20);
            this.cbx_matchedFilter.TabIndex = 8;
            this.cbx_matchedFilter.Text = "剔除已定位";
            this.cbx_matchedFilter.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 22;
            this.label2.Text = "定位索引：";
            // 
            // nud_imageIndex
            // 
            this.nud_imageIndex.Location = new System.Drawing.Point(73, 51);
            this.nud_imageIndex.Margin = new System.Windows.Forms.Padding(2);
            this.nud_imageIndex.Name = "nud_imageIndex";
            this.nud_imageIndex.Size = new System.Drawing.Size(58, 21);
            this.nud_imageIndex.TabIndex = 23;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.groupBox2);
            this.splitContainer2.Panel1.Controls.Add(this.cbx_matchedFilter);
            this.splitContainer2.Panel1.Controls.Add(this.nud_imageIndex);
            this.splitContainer2.Panel1.Controls.Add(this.cbx_use);
            this.splitContainer2.Panel1.Controls.Add(this.label10);
            this.splitContainer2.Panel1.Controls.Add(this.label2);
            this.splitContainer2.Panel1.Controls.Add(this.cbx_imgChannel);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.splitContainer1);
            this.splitContainer2.Size = new System.Drawing.Size(827, 341);
            this.splitContainer2.SplitterDistance = 153;
            this.splitContainer2.SplitterWidth = 3;
            this.splitContainer2.TabIndex = 9;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txt_ColRedundancy);
            this.groupBox2.Controls.Add(this.txt_RowRedundancy);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox2.Location = new System.Drawing.Point(0, 251);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(153, 90);
            this.groupBox2.TabIndex = 24;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "匹配初排序参数";
            // 
            // txt_ColRedundancy
            // 
            this.txt_ColRedundancy.Location = new System.Drawing.Point(60, 58);
            this.txt_ColRedundancy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_ColRedundancy.Name = "txt_ColRedundancy";
            this.txt_ColRedundancy.Size = new System.Drawing.Size(64, 21);
            this.txt_ColRedundancy.TabIndex = 4;
            this.txt_ColRedundancy.Text = "10";
            // 
            // txt_RowRedundancy
            // 
            this.txt_RowRedundancy.Location = new System.Drawing.Point(60, 22);
            this.txt_RowRedundancy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_RowRedundancy.Name = "txt_RowRedundancy";
            this.txt_RowRedundancy.Size = new System.Drawing.Size(64, 21);
            this.txt_RowRedundancy.TabIndex = 5;
            this.txt_RowRedundancy.Text = "10";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 62);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 2;
            this.label4.Text = "列余量";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(5, 26);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(41, 12);
            this.label11.TabIndex = 3;
            this.label11.Text = "行余量";
            // 
            // cbx_autoNumLevels
            // 
            this.cbx_autoNumLevels.AutoSize = true;
            this.cbx_autoNumLevels.Location = new System.Drawing.Point(266, 161);
            this.cbx_autoNumLevels.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_autoNumLevels.Name = "cbx_autoNumLevels";
            this.cbx_autoNumLevels.Size = new System.Drawing.Size(30, 16);
            this.cbx_autoNumLevels.TabIndex = 26;
            this.cbx_autoNumLevels.Text = "A";
            this.cbx_autoNumLevels.UseVisualStyleBackColor = true;
            // 
            // FormMatchInspectParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer2);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormMatchInspectParam";
            this.Size = new System.Drawing.Size(827, 341);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_scoreFilterValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_matchScore)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_gaussSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_emphasizeFactor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_emphasizeArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_meanSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_add)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_meanNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_imageIndex)).EndInit();
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox cbx_imgChannel;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox cbx_ScoreFilter;
        private System.Windows.Forms.TextBox txt_mathLevelMax;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txt_testGreediness;
        private System.Windows.Forms.ComboBox cbx_subpixel;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txt_matchLevels;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txt_matchOverlap;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txt_matchExtendAngle;
        private System.Windows.Forms.TextBox txt_matchStartAngle;
        private System.Windows.Forms.TextBox txt_matchNum;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox cbx_use;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.NumericUpDown nud_gaussSize;
        private System.Windows.Forms.NumericUpDown nud_emphasizeFactor;
        private System.Windows.Forms.NumericUpDown nud_emphasizeArea;
        private System.Windows.Forms.CheckBox cbx_enableEmphasize;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox cbx_enableGauss;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nud_meanSize;
        private System.Windows.Forms.NumericUpDown nud_add;
        private System.Windows.Forms.NumericUpDown nud_meanNum;
        private System.Windows.Forms.CheckBox cbx_useScaleImage;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox ckb_useSmooth;
        private System.Windows.Forms.Label label9;
        private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.CheckBox cbx_matchedFilter;
        private System.Windows.Forms.NumericUpDown nud_scoreFilterValue;
        private System.Windows.Forms.NumericUpDown nud_matchScore;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nud_imageIndex;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txt_ColRedundancy;
        private System.Windows.Forms.TextBox txt_RowRedundancy;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.CheckBox cbx_autoNumLevels;
    }
}
