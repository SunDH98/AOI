
namespace Inspection_COW.UI
{
    partial class FormRegionCompleteParam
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
            this.gbx_LookType = new System.Windows.Forms.GroupBox();
            this.rbtn_NoDisp = new System.Windows.Forms.RadioButton();
            this.rbtn_maxArea = new System.Windows.Forms.RadioButton();
            this.rbtn_shapTranRegion = new System.Windows.Forms.RadioButton();
            this.rbtn_getLimitRegion = new System.Windows.Forms.RadioButton();
            this.rbtn_inspectArea = new System.Windows.Forms.RadioButton();
            this.ckb_use = new System.Windows.Forms.CheckBox();
            this.groupBox23 = new System.Windows.Forms.GroupBox();
            this.label27 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.txt_FilterSizeMin = new System.Windows.Forms.TextBox();
            this.txt_FilterSizeMax = new System.Windows.Forms.TextBox();
            this.label53 = new System.Windows.Forms.Label();
            this.nud_TMax = new System.Windows.Forms.NumericUpDown();
            this.label52 = new System.Windows.Forms.Label();
            this.nud_TMin = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.gbx_LookType.SuspendLayout();
            this.groupBox23.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_TMax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_TMin)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbx_LookType
            // 
            this.gbx_LookType.Controls.Add(this.rbtn_NoDisp);
            this.gbx_LookType.Controls.Add(this.rbtn_maxArea);
            this.gbx_LookType.Controls.Add(this.rbtn_shapTranRegion);
            this.gbx_LookType.Controls.Add(this.rbtn_getLimitRegion);
            this.gbx_LookType.Controls.Add(this.rbtn_inspectArea);
            this.gbx_LookType.Location = new System.Drawing.Point(324, 45);
            this.gbx_LookType.Name = "gbx_LookType";
            this.gbx_LookType.Size = new System.Drawing.Size(166, 158);
            this.gbx_LookType.TabIndex = 48;
            this.gbx_LookType.TabStop = false;
            this.gbx_LookType.Text = "查看区选择";
            // 
            // rbtn_NoDisp
            // 
            this.rbtn_NoDisp.AutoSize = true;
            this.rbtn_NoDisp.Checked = true;
            this.rbtn_NoDisp.Location = new System.Drawing.Point(6, 123);
            this.rbtn_NoDisp.Name = "rbtn_NoDisp";
            this.rbtn_NoDisp.Size = new System.Drawing.Size(73, 19);
            this.rbtn_NoDisp.TabIndex = 4;
            this.rbtn_NoDisp.TabStop = true;
            this.rbtn_NoDisp.Text = "不查看";
            this.rbtn_NoDisp.UseVisualStyleBackColor = true;
            // 
            // rbtn_maxArea
            // 
            this.rbtn_maxArea.AutoSize = true;
            this.rbtn_maxArea.Location = new System.Drawing.Point(6, 98);
            this.rbtn_maxArea.Name = "rbtn_maxArea";
            this.rbtn_maxArea.Size = new System.Drawing.Size(103, 19);
            this.rbtn_maxArea.TabIndex = 3;
            this.rbtn_maxArea.Text = "面积最大区";
            this.rbtn_maxArea.UseVisualStyleBackColor = true;
            // 
            // rbtn_shapTranRegion
            // 
            this.rbtn_shapTranRegion.AutoSize = true;
            this.rbtn_shapTranRegion.Location = new System.Drawing.Point(6, 73);
            this.rbtn_shapTranRegion.Name = "rbtn_shapTranRegion";
            this.rbtn_shapTranRegion.Size = new System.Drawing.Size(103, 19);
            this.rbtn_shapTranRegion.TabIndex = 2;
            this.rbtn_shapTranRegion.Text = "形状转换区";
            this.rbtn_shapTranRegion.UseVisualStyleBackColor = true;
            // 
            // rbtn_getLimitRegion
            // 
            this.rbtn_getLimitRegion.AutoSize = true;
            this.rbtn_getLimitRegion.Location = new System.Drawing.Point(6, 46);
            this.rbtn_getLimitRegion.Name = "rbtn_getLimitRegion";
            this.rbtn_getLimitRegion.Size = new System.Drawing.Size(103, 19);
            this.rbtn_getLimitRegion.TabIndex = 1;
            this.rbtn_getLimitRegion.Text = "界限提取区";
            this.rbtn_getLimitRegion.UseVisualStyleBackColor = true;
            // 
            // rbtn_inspectArea
            // 
            this.rbtn_inspectArea.AutoSize = true;
            this.rbtn_inspectArea.Location = new System.Drawing.Point(6, 21);
            this.rbtn_inspectArea.Name = "rbtn_inspectArea";
            this.rbtn_inspectArea.Size = new System.Drawing.Size(88, 19);
            this.rbtn_inspectArea.TabIndex = 0;
            this.rbtn_inspectArea.Text = "检测区域";
            this.rbtn_inspectArea.UseVisualStyleBackColor = true;
            // 
            // ckb_use
            // 
            this.ckb_use.AutoSize = true;
            this.ckb_use.Location = new System.Drawing.Point(13, 31);
            this.ckb_use.Name = "ckb_use";
            this.ckb_use.Size = new System.Drawing.Size(59, 19);
            this.ckb_use.TabIndex = 49;
            this.ckb_use.Text = "启用";
            this.ckb_use.UseVisualStyleBackColor = true;
            // 
            // groupBox23
            // 
            this.groupBox23.Controls.Add(this.label27);
            this.groupBox23.Controls.Add(this.label24);
            this.groupBox23.Controls.Add(this.txt_FilterSizeMin);
            this.groupBox23.Controls.Add(this.txt_FilterSizeMax);
            this.groupBox23.Location = new System.Drawing.Point(3, 68);
            this.groupBox23.Name = "groupBox23";
            this.groupBox23.Size = new System.Drawing.Size(119, 135);
            this.groupBox23.TabIndex = 50;
            this.groupBox23.TabStop = false;
            this.groupBox23.Text = "面积筛选";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(7, 102);
            this.label27.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(31, 15);
            this.label27.TabIndex = 36;
            this.label27.Text = "Max";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(7, 46);
            this.label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(31, 15);
            this.label24.TabIndex = 35;
            this.label24.Text = "Min";
            // 
            // txt_FilterSizeMin
            // 
            this.txt_FilterSizeMin.Location = new System.Drawing.Point(48, 43);
            this.txt_FilterSizeMin.Margin = new System.Windows.Forms.Padding(4);
            this.txt_FilterSizeMin.Name = "txt_FilterSizeMin";
            this.txt_FilterSizeMin.Size = new System.Drawing.Size(59, 25);
            this.txt_FilterSizeMin.TabIndex = 32;
            this.txt_FilterSizeMin.Text = "10";
            // 
            // txt_FilterSizeMax
            // 
            this.txt_FilterSizeMax.Location = new System.Drawing.Point(46, 99);
            this.txt_FilterSizeMax.Margin = new System.Windows.Forms.Padding(4);
            this.txt_FilterSizeMax.Name = "txt_FilterSizeMax";
            this.txt_FilterSizeMax.Size = new System.Drawing.Size(59, 25);
            this.txt_FilterSizeMax.TabIndex = 34;
            this.txt_FilterSizeMax.Text = "99999";
            // 
            // label53
            // 
            this.label53.AutoSize = true;
            this.label53.Location = new System.Drawing.Point(7, 102);
            this.label53.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(71, 15);
            this.label53.TabIndex = 53;
            this.label53.Text = "ThresMax";
            // 
            // nud_TMax
            // 
            this.nud_TMax.Location = new System.Drawing.Point(97, 100);
            this.nud_TMax.Margin = new System.Windows.Forms.Padding(4);
            this.nud_TMax.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nud_TMax.Name = "nud_TMax";
            this.nud_TMax.Size = new System.Drawing.Size(60, 25);
            this.nud_TMax.TabIndex = 54;
            this.nud_TMax.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label52
            // 
            this.label52.AutoSize = true;
            this.label52.Location = new System.Drawing.Point(7, 46);
            this.label52.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(71, 15);
            this.label52.TabIndex = 51;
            this.label52.Text = "ThresMin";
            // 
            // nud_TMin
            // 
            this.nud_TMin.Location = new System.Drawing.Point(97, 44);
            this.nud_TMin.Margin = new System.Windows.Forms.Padding(4);
            this.nud_TMin.Maximum = new decimal(new int[] {
            254,
            0,
            0,
            0});
            this.nud_TMin.Name = "nud_TMin";
            this.nud_TMin.Size = new System.Drawing.Size(60, 25);
            this.nud_TMin.TabIndex = 52;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label52);
            this.groupBox1.Controls.Add(this.label53);
            this.groupBox1.Controls.Add(this.nud_TMin);
            this.groupBox1.Controls.Add(this.nud_TMax);
            this.groupBox1.Location = new System.Drawing.Point(128, 68);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(168, 135);
            this.groupBox1.TabIndex = 55;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "界限提取";
            // 
            // FormRegionCompleteParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox23);
            this.Controls.Add(this.ckb_use);
            this.Controls.Add(this.gbx_LookType);
            this.Name = "FormRegionCompleteParam";
            this.Size = new System.Drawing.Size(777, 499);
            this.gbx_LookType.ResumeLayout(false);
            this.gbx_LookType.PerformLayout();
            this.groupBox23.ResumeLayout(false);
            this.groupBox23.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_TMax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_TMin)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbx_LookType;
        private System.Windows.Forms.RadioButton rbtn_NoDisp;
        private System.Windows.Forms.RadioButton rbtn_maxArea;
        private System.Windows.Forms.RadioButton rbtn_shapTranRegion;
        private System.Windows.Forms.RadioButton rbtn_getLimitRegion;
        private System.Windows.Forms.RadioButton rbtn_inspectArea;
        private System.Windows.Forms.CheckBox ckb_use;
        private System.Windows.Forms.GroupBox groupBox23;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txt_FilterSizeMin;
        private System.Windows.Forms.TextBox txt_FilterSizeMax;
        private System.Windows.Forms.Label label53;
        private System.Windows.Forms.NumericUpDown nud_TMax;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.NumericUpDown nud_TMin;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}
