
namespace InspectionSystem.UI
{
    partial class FormMinMaxParam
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbx_useGlobalAverageGray = new System.Windows.Forms.CheckBox();
            this.nud_clipHeight = new System.Windows.Forms.NumericUpDown();
            this.btn_addLimit = new System.Windows.Forms.Button();
            this.nud_clipWidth = new System.Windows.Forms.NumericUpDown();
            this.btn_delLimit = new System.Windows.Forms.Button();
            this.ckb_useClip = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dtgv_thresholdParam = new System.Windows.Forms.DataGridView();
            this.col_useLimit = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.col_min = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Max = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_useGain = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colGainRatio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGainValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAverageValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.nud_PassArea = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nud_borderArea = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.cbx_filterBorderDefect = new System.Windows.Forms.CheckBox();
            this.cbx_useResultDeal = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_clipHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_clipWidth)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_thresholdParam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_PassArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_borderArea)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbx_useGlobalAverageGray);
            this.groupBox1.Controls.Add(this.nud_clipHeight);
            this.groupBox1.Controls.Add(this.btn_addLimit);
            this.groupBox1.Controls.Add(this.nud_clipWidth);
            this.groupBox1.Controls.Add(this.btn_delLimit);
            this.groupBox1.Controls.Add(this.ckb_useClip);
            this.groupBox1.Controls.Add(this.panel1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("宋体", 10F);
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(675, 116);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "参数";
            // 
            // cbx_useGlobalAverageGray
            // 
            this.cbx_useGlobalAverageGray.AutoSize = true;
            this.cbx_useGlobalAverageGray.Location = new System.Drawing.Point(409, 1);
            this.cbx_useGlobalAverageGray.Name = "cbx_useGlobalAverageGray";
            this.cbx_useGlobalAverageGray.Size = new System.Drawing.Size(96, 18);
            this.cbx_useGlobalAverageGray.TabIndex = 36;
            this.cbx_useGlobalAverageGray.Text = "整图均匀值";
            this.cbx_useGlobalAverageGray.UseVisualStyleBackColor = true;
            this.cbx_useGlobalAverageGray.CheckedChanged += new System.EventHandler(this.cbx_useGlobalAverageGray_CheckedChanged);
            // 
            // nud_clipHeight
            // 
            this.nud_clipHeight.Location = new System.Drawing.Point(327, 0);
            this.nud_clipHeight.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nud_clipHeight.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nud_clipHeight.Name = "nud_clipHeight";
            this.nud_clipHeight.Size = new System.Drawing.Size(50, 23);
            this.nud_clipHeight.TabIndex = 35;
            this.nud_clipHeight.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nud_clipHeight.ValueChanged += new System.EventHandler(this.nud_clipHeight_ValueChanged);
            // 
            // btn_addLimit
            // 
            this.btn_addLimit.Font = new System.Drawing.Font("宋体", 12F);
            this.btn_addLimit.Location = new System.Drawing.Point(57, -5);
            this.btn_addLimit.Name = "btn_addLimit";
            this.btn_addLimit.Size = new System.Drawing.Size(26, 23);
            this.btn_addLimit.TabIndex = 1;
            this.btn_addLimit.Text = "+";
            this.btn_addLimit.UseVisualStyleBackColor = true;
            this.btn_addLimit.Click += new System.EventHandler(this.btn_addLimit_Click);
            // 
            // nud_clipWidth
            // 
            this.nud_clipWidth.Location = new System.Drawing.Point(211, 0);
            this.nud_clipWidth.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nud_clipWidth.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nud_clipWidth.Name = "nud_clipWidth";
            this.nud_clipWidth.Size = new System.Drawing.Size(50, 23);
            this.nud_clipWidth.TabIndex = 34;
            this.nud_clipWidth.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nud_clipWidth.ValueChanged += new System.EventHandler(this.nud_clipWidth_ValueChanged);
            // 
            // btn_delLimit
            // 
            this.btn_delLimit.Font = new System.Drawing.Font("宋体", 12F);
            this.btn_delLimit.Location = new System.Drawing.Point(89, -5);
            this.btn_delLimit.Name = "btn_delLimit";
            this.btn_delLimit.Size = new System.Drawing.Size(26, 23);
            this.btn_delLimit.TabIndex = 6;
            this.btn_delLimit.Text = "-";
            this.btn_delLimit.UseVisualStyleBackColor = true;
            this.btn_delLimit.Click += new System.EventHandler(this.btn_delLimit_Click);
            // 
            // ckb_useClip
            // 
            this.ckb_useClip.AutoSize = true;
            this.ckb_useClip.Location = new System.Drawing.Point(137, 3);
            this.ckb_useClip.Name = "ckb_useClip";
            this.ckb_useClip.Size = new System.Drawing.Size(15, 14);
            this.ckb_useClip.TabIndex = 33;
            this.ckb_useClip.UseVisualStyleBackColor = true;
            this.ckb_useClip.CheckedChanged += new System.EventHandler(this.ckb_useClip_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dtgv_thresholdParam);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 19);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(669, 94);
            this.panel1.TabIndex = 7;
            // 
            // dtgv_thresholdParam
            // 
            this.dtgv_thresholdParam.AllowUserToAddRows = false;
            this.dtgv_thresholdParam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_thresholdParam.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_useLimit,
            this.col_min,
            this.col_Max,
            this.col_useGain,
            this.colGainRatio,
            this.colGainValue,
            this.colAverageValue});
            this.dtgv_thresholdParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_thresholdParam.Location = new System.Drawing.Point(0, 0);
            this.dtgv_thresholdParam.Name = "dtgv_thresholdParam";
            this.dtgv_thresholdParam.RowHeadersVisible = false;
            this.dtgv_thresholdParam.RowTemplate.Height = 23;
            this.dtgv_thresholdParam.Size = new System.Drawing.Size(669, 94);
            this.dtgv_thresholdParam.TabIndex = 0;
            // 
            // col_useLimit
            // 
            this.col_useLimit.DataPropertyName = "UseLimit";
            this.col_useLimit.FalseValue = "false";
            this.col_useLimit.HeaderText = "界限";
            this.col_useLimit.IndeterminateValue = "false";
            this.col_useLimit.Name = "col_useLimit";
            this.col_useLimit.TrueValue = "true";
            this.col_useLimit.Width = 50;
            // 
            // col_min
            // 
            this.col_min.DataPropertyName = "Min";
            this.col_min.HeaderText = "TMin";
            this.col_min.Name = "col_min";
            this.col_min.Width = 60;
            // 
            // col_Max
            // 
            this.col_Max.DataPropertyName = "Max";
            this.col_Max.HeaderText = "TMax";
            this.col_Max.Name = "col_Max";
            this.col_Max.Width = 60;
            // 
            // col_useGain
            // 
            this.col_useGain.DataPropertyName = "UseGain";
            this.col_useGain.FalseValue = "false";
            this.col_useGain.HeaderText = "Gain";
            this.col_useGain.IndeterminateValue = "false";
            this.col_useGain.Name = "col_useGain";
            this.col_useGain.TrueValue = "true";
            this.col_useGain.Width = 50;
            // 
            // colGainRatio
            // 
            this.colGainRatio.DataPropertyName = "GainRatio";
            this.colGainRatio.HeaderText = "系数";
            this.colGainRatio.Name = "colGainRatio";
            this.colGainRatio.Width = 70;
            // 
            // colGainValue
            // 
            this.colGainValue.DataPropertyName = "GainValue";
            this.colGainValue.HeaderText = "补偿值";
            this.colGainValue.Name = "colGainValue";
            // 
            // colAverageValue
            // 
            this.colAverageValue.DataPropertyName = "AverageValue";
            this.colAverageValue.HeaderText = "安全值";
            this.colAverageValue.Name = "colAverageValue";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(274, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 14);
            this.label2.TabIndex = 31;
            this.label2.Text = "切割高:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(158, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 14);
            this.label1.TabIndex = 29;
            this.label1.Text = "切割宽:";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            this.splitContainer1.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.splitContainer1_Panel1_Paint);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBox2);
            this.splitContainer1.Size = new System.Drawing.Size(675, 314);
            this.splitContainer1.SplitterDistance = 116;
            this.splitContainer1.TabIndex = 1;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.groupBox3);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(675, 194);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.nud_PassArea);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.nud_borderArea);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.cbx_filterBorderDefect);
            this.groupBox3.Controls.Add(this.cbx_useResultDeal);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(3, 17);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(669, 174);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "结果处理";
            // 
            // nud_PassArea
            // 
            this.nud_PassArea.Location = new System.Drawing.Point(346, 17);
            this.nud_PassArea.Name = "nud_PassArea";
            this.nud_PassArea.Size = new System.Drawing.Size(59, 21);
            this.nud_PassArea.TabIndex = 5;
            this.nud_PassArea.ValueChanged += new System.EventHandler(this.nud_PassArea_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(248, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 12);
            this.label4.TabIndex = 4;
            this.label4.Text = "正常瑕疵比例(%):";
            // 
            // nud_borderArea
            // 
            this.nud_borderArea.Location = new System.Drawing.Point(174, 17);
            this.nud_borderArea.Name = "nud_borderArea";
            this.nud_borderArea.Size = new System.Drawing.Size(59, 21);
            this.nud_borderArea.TabIndex = 3;
            this.nud_borderArea.ValueChanged += new System.EventHandler(this.nud_borderArea_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(109, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "边缘范围:";
            // 
            // cbx_filterBorderDefect
            // 
            this.cbx_filterBorderDefect.AutoSize = true;
            this.cbx_filterBorderDefect.Location = new System.Drawing.Point(7, 21);
            this.cbx_filterBorderDefect.Name = "cbx_filterBorderDefect";
            this.cbx_filterBorderDefect.Size = new System.Drawing.Size(96, 16);
            this.cbx_filterBorderDefect.TabIndex = 1;
            this.cbx_filterBorderDefect.Text = "边缘瑕疵过滤";
            this.cbx_filterBorderDefect.UseVisualStyleBackColor = true;
            this.cbx_filterBorderDefect.CheckedChanged += new System.EventHandler(this.cbx_filterBorderDefect_CheckedChanged);
            // 
            // cbx_useResultDeal
            // 
            this.cbx_useResultDeal.AutoSize = true;
            this.cbx_useResultDeal.Location = new System.Drawing.Point(64, 0);
            this.cbx_useResultDeal.Name = "cbx_useResultDeal";
            this.cbx_useResultDeal.Size = new System.Drawing.Size(48, 16);
            this.cbx_useResultDeal.TabIndex = 0;
            this.cbx_useResultDeal.Text = "启用";
            this.cbx_useResultDeal.UseVisualStyleBackColor = true;
            this.cbx_useResultDeal.CheckedChanged += new System.EventHandler(this.cbx_useResultDeal_CheckedChanged);
            // 
            // FormMinMaxParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormMinMaxParam";
            this.Size = new System.Drawing.Size(675, 314);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_clipHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_clipWidth)).EndInit();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_thresholdParam)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_PassArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_borderArea)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_delLimit;
        private System.Windows.Forms.Button btn_addLimit;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dtgv_thresholdParam;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox ckb_useClip;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nud_clipHeight;
        private System.Windows.Forms.NumericUpDown nud_clipWidth;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_useLimit;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_min;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Max;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_useGain;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGainRatio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGainValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAverageValue;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox cbx_useResultDeal;
        private System.Windows.Forms.CheckBox cbx_filterBorderDefect;
        private System.Windows.Forms.NumericUpDown nud_borderArea;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nud_PassArea;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox cbx_useGlobalAverageGray;
    }
}
