namespace InspectionSystem.UI
{
    partial class FormAreaClosureMethParam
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nud_zoomSize = new System.Windows.Forms.NumericUpDown();
            this.cbx_useZoom = new System.Windows.Forms.CheckBox();
            this.nud_innerContourZoomSize = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nud_clipHW = new System.Windows.Forms.NumericUpDown();
            this.cbx_innerContourZoom = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.nud_connectSize = new System.Windows.Forms.NumericUpDown();
            this.nud_outContourZoomSize = new System.Windows.Forms.NumericUpDown();
            this.cbx_outContourZoom = new System.Windows.Forms.CheckBox();
            this.cbx_use = new System.Windows.Forms.CheckBox();
            this.pnl_thres = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.nud_defectJudgeArea = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nud_defectRatio = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nud_judgeFilterSize = new System.Windows.Forms.NumericUpDown();
            this.cbx_defectFilter = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.nud_defectJudgeSize = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_zoomSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_innerContourZoomSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_clipHW)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_connectSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_outContourZoomSize)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_defectJudgeArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_defectRatio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_judgeFilterSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_defectJudgeSize)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnl_thres, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 159F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1208, 798);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.nud_defectJudgeSize);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.nud_zoomSize);
            this.panel1.Controls.Add(this.cbx_useZoom);
            this.panel1.Controls.Add(this.nud_innerContourZoomSize);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.nud_clipHW);
            this.panel1.Controls.Add(this.cbx_innerContourZoom);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.nud_connectSize);
            this.panel1.Controls.Add(this.nud_outContourZoomSize);
            this.panel1.Controls.Add(this.cbx_outContourZoom);
            this.panel1.Controls.Add(this.cbx_use);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1200, 42);
            this.panel1.TabIndex = 0;
            // 
            // nud_zoomSize
            // 
            this.nud_zoomSize.Location = new System.Drawing.Point(175, 10);
            this.nud_zoomSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nud_zoomSize.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nud_zoomSize.Name = "nud_zoomSize";
            this.nud_zoomSize.Size = new System.Drawing.Size(61, 25);
            this.nud_zoomSize.TabIndex = 19;
            this.nud_zoomSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // cbx_useZoom
            // 
            this.cbx_useZoom.AutoSize = true;
            this.cbx_useZoom.Location = new System.Drawing.Point(107, 12);
            this.cbx_useZoom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbx_useZoom.Name = "cbx_useZoom";
            this.cbx_useZoom.Size = new System.Drawing.Size(59, 19);
            this.cbx_useZoom.TabIndex = 18;
            this.cbx_useZoom.Text = "缩放";
            this.cbx_useZoom.UseVisualStyleBackColor = true;
            // 
            // nud_innerContourZoomSize
            // 
            this.nud_innerContourZoomSize.Location = new System.Drawing.Point(576, 9);
            this.nud_innerContourZoomSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nud_innerContourZoomSize.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nud_innerContourZoomSize.Name = "nud_innerContourZoomSize";
            this.nud_innerContourZoomSize.Size = new System.Drawing.Size(61, 25);
            this.nud_innerContourZoomSize.TabIndex = 17;
            this.nud_innerContourZoomSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(808, 14);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 15);
            this.label2.TabIndex = 15;
            this.label2.Text = "切割宽高:";
            // 
            // nud_clipHW
            // 
            this.nud_clipHW.Location = new System.Drawing.Point(896, 9);
            this.nud_clipHW.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nud_clipHW.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nud_clipHW.Name = "nud_clipHW";
            this.nud_clipHW.Size = new System.Drawing.Size(61, 25);
            this.nud_clipHW.TabIndex = 14;
            // 
            // cbx_innerContourZoom
            // 
            this.cbx_innerContourZoom.AutoSize = true;
            this.cbx_innerContourZoom.Location = new System.Drawing.Point(463, 12);
            this.cbx_innerContourZoom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbx_innerContourZoom.Name = "cbx_innerContourZoom";
            this.cbx_innerContourZoom.Size = new System.Drawing.Size(104, 19);
            this.cbx_innerContourZoom.TabIndex = 16;
            this.cbx_innerContourZoom.Text = "内轮廓放大";
            this.cbx_innerContourZoom.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(648, 14);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 15);
            this.label1.TabIndex = 13;
            this.label1.Text = "连接大小:";
            // 
            // nud_connectSize
            // 
            this.nud_connectSize.Location = new System.Drawing.Point(735, 9);
            this.nud_connectSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nud_connectSize.Maximum = new decimal(new int[] {
            99999999,
            0,
            0,
            0});
            this.nud_connectSize.Name = "nud_connectSize";
            this.nud_connectSize.Size = new System.Drawing.Size(61, 25);
            this.nud_connectSize.TabIndex = 12;
            // 
            // nud_outContourZoomSize
            // 
            this.nud_outContourZoomSize.Location = new System.Drawing.Point(376, 9);
            this.nud_outContourZoomSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nud_outContourZoomSize.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nud_outContourZoomSize.Name = "nud_outContourZoomSize";
            this.nud_outContourZoomSize.Size = new System.Drawing.Size(61, 25);
            this.nud_outContourZoomSize.TabIndex = 11;
            this.nud_outContourZoomSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // cbx_outContourZoom
            // 
            this.cbx_outContourZoom.AutoSize = true;
            this.cbx_outContourZoom.Location = new System.Drawing.Point(263, 12);
            this.cbx_outContourZoom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbx_outContourZoom.Name = "cbx_outContourZoom";
            this.cbx_outContourZoom.Size = new System.Drawing.Size(104, 19);
            this.cbx_outContourZoom.TabIndex = 10;
            this.cbx_outContourZoom.Text = "外轮廓放大";
            this.cbx_outContourZoom.UseVisualStyleBackColor = true;
            // 
            // cbx_use
            // 
            this.cbx_use.AutoSize = true;
            this.cbx_use.Dock = System.Windows.Forms.DockStyle.Left;
            this.cbx_use.Font = new System.Drawing.Font("宋体", 10F);
            this.cbx_use.Location = new System.Drawing.Point(0, 0);
            this.cbx_use.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_use.Name = "cbx_use";
            this.cbx_use.Size = new System.Drawing.Size(64, 42);
            this.cbx_use.TabIndex = 9;
            this.cbx_use.Text = "启用";
            this.cbx_use.UseVisualStyleBackColor = true;
            // 
            // pnl_thres
            // 
            this.pnl_thres.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_thres.Location = new System.Drawing.Point(4, 213);
            this.pnl_thres.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnl_thres.Name = "pnl_thres";
            this.pnl_thres.Size = new System.Drawing.Size(1200, 581);
            this.pnl_thres.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.nud_defectJudgeArea);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.nud_defectRatio);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.nud_judgeFilterSize);
            this.groupBox1.Controls.Add(this.cbx_defectFilter);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(4, 54);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(1200, 151);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "瑕疵过滤:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(357, 40);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 15);
            this.label5.TabIndex = 20;
            this.label5.Text = "判断范围:";
            // 
            // nud_defectJudgeArea
            // 
            this.nud_defectJudgeArea.Location = new System.Drawing.Point(444, 36);
            this.nud_defectJudgeArea.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nud_defectJudgeArea.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nud_defectJudgeArea.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_defectJudgeArea.Name = "nud_defectJudgeArea";
            this.nud_defectJudgeArea.Size = new System.Drawing.Size(67, 25);
            this.nud_defectJudgeArea.TabIndex = 19;
            this.nud_defectJudgeArea.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 76);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 15);
            this.label4.TabIndex = 18;
            this.label4.Text = "待瑕疵最大长宽比:";
            // 
            // nud_defectRatio
            // 
            this.nud_defectRatio.Location = new System.Drawing.Point(175, 74);
            this.nud_defectRatio.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nud_defectRatio.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nud_defectRatio.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_defectRatio.Name = "nud_defectRatio";
            this.nud_defectRatio.Size = new System.Drawing.Size(115, 25);
            this.nud_defectRatio.TabIndex = 17;
            this.nud_defectRatio.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 40);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 15);
            this.label3.TabIndex = 16;
            this.label3.Text = "待过滤瑕疵最小面积:";
            // 
            // nud_judgeFilterSize
            // 
            this.nud_judgeFilterSize.Location = new System.Drawing.Point(175, 36);
            this.nud_judgeFilterSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nud_judgeFilterSize.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.nud_judgeFilterSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_judgeFilterSize.Name = "nud_judgeFilterSize";
            this.nud_judgeFilterSize.Size = new System.Drawing.Size(115, 25);
            this.nud_judgeFilterSize.TabIndex = 12;
            this.nud_judgeFilterSize.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // cbx_defectFilter
            // 
            this.cbx_defectFilter.AutoSize = true;
            this.cbx_defectFilter.Font = new System.Drawing.Font("宋体", 10F);
            this.cbx_defectFilter.Location = new System.Drawing.Point(99, -1);
            this.cbx_defectFilter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_defectFilter.Name = "cbx_defectFilter";
            this.cbx_defectFilter.Size = new System.Drawing.Size(64, 21);
            this.cbx_defectFilter.TabIndex = 10;
            this.cbx_defectFilter.Text = "启用";
            this.cbx_defectFilter.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(981, 13);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 15);
            this.label6.TabIndex = 21;
            this.label6.Text = "瑕疵判定范围：";
            // 
            // nud_defectJudgeSize
            // 
            this.nud_defectJudgeSize.DecimalPlaces = 1;
            this.nud_defectJudgeSize.Location = new System.Drawing.Point(1088, 9);
            this.nud_defectJudgeSize.Margin = new System.Windows.Forms.Padding(4);
            this.nud_defectJudgeSize.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nud_defectJudgeSize.Name = "nud_defectJudgeSize";
            this.nud_defectJudgeSize.Size = new System.Drawing.Size(61, 25);
            this.nud_defectJudgeSize.TabIndex = 20;
            this.nud_defectJudgeSize.Value = new decimal(new int[] {
            25,
            0,
            0,
            65536});
            this.nud_defectJudgeSize.ValueChanged += new System.EventHandler(this.nud_defectJudgeSize_ValueChanged);
            // 
            // FormAreaClosureMethParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormAreaClosureMethParam";
            this.Size = new System.Drawing.Size(1208, 798);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_zoomSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_innerContourZoomSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_clipHW)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_connectSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_outContourZoomSize)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_defectJudgeArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_defectRatio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_judgeFilterSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_defectJudgeSize)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nud_outContourZoomSize;
        private System.Windows.Forms.CheckBox cbx_outContourZoom;
        private System.Windows.Forms.CheckBox cbx_use;
        private System.Windows.Forms.Panel pnl_thres;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nud_connectSize;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nud_clipHW;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nud_defectRatio;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nud_judgeFilterSize;
        private System.Windows.Forms.CheckBox cbx_defectFilter;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nud_defectJudgeArea;
        private System.Windows.Forms.NumericUpDown nud_innerContourZoomSize;
        private System.Windows.Forms.CheckBox cbx_innerContourZoom;
        private System.Windows.Forms.NumericUpDown nud_zoomSize;
        private System.Windows.Forms.CheckBox cbx_useZoom;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nud_defectJudgeSize;
    }
}
