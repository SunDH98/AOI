
namespace InspectionSystem.UI
{
    partial class FormDefectBreakMethParam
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
            this.ckb_breakLineUse = new System.Windows.Forms.CheckBox();
            this.pnl_thresholdParams = new System.Windows.Forms.Panel();
            this.nud_zoomSize = new System.Windows.Forms.NumericUpDown();
            this.cbx_useZoom = new System.Windows.Forms.CheckBox();
            this.nud_filterSize = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.label2 = new System.Windows.Forms.Label();
            this.nud_ClipHW = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nud_judgeStep = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nud_zoomSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_filterSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_ClipHW)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_judgeStep)).BeginInit();
            this.SuspendLayout();
            // 
            // ckb_breakLineUse
            // 
            this.ckb_breakLineUse.AutoSize = true;
            this.ckb_breakLineUse.Location = new System.Drawing.Point(11, 17);
            this.ckb_breakLineUse.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_breakLineUse.Name = "ckb_breakLineUse";
            this.ckb_breakLineUse.Size = new System.Drawing.Size(72, 16);
            this.ckb_breakLineUse.TabIndex = 12;
            this.ckb_breakLineUse.Text = "启用方法";
            this.ckb_breakLineUse.UseVisualStyleBackColor = true;
            // 
            // pnl_thresholdParams
            // 
            this.pnl_thresholdParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_thresholdParams.Location = new System.Drawing.Point(0, 0);
            this.pnl_thresholdParams.Name = "pnl_thresholdParams";
            this.pnl_thresholdParams.Size = new System.Drawing.Size(853, 599);
            this.pnl_thresholdParams.TabIndex = 22;
            // 
            // nud_zoomSize
            // 
            this.nud_zoomSize.Location = new System.Drawing.Point(142, 15);
            this.nud_zoomSize.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nud_zoomSize.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            -2147483648});
            this.nud_zoomSize.Name = "nud_zoomSize";
            this.nud_zoomSize.Size = new System.Drawing.Size(46, 21);
            this.nud_zoomSize.TabIndex = 25;
            // 
            // cbx_useZoom
            // 
            this.cbx_useZoom.AutoSize = true;
            this.cbx_useZoom.Location = new System.Drawing.Point(88, 17);
            this.cbx_useZoom.Name = "cbx_useZoom";
            this.cbx_useZoom.Size = new System.Drawing.Size(48, 16);
            this.cbx_useZoom.TabIndex = 24;
            this.cbx_useZoom.Text = "缩放";
            this.cbx_useZoom.UseVisualStyleBackColor = true;
            // 
            // nud_filterSize
            // 
            this.nud_filterSize.Location = new System.Drawing.Point(350, 17);
            this.nud_filterSize.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_filterSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_filterSize.Name = "nud_filterSize";
            this.nud_filterSize.Size = new System.Drawing.Size(51, 21);
            this.nud_filterSize.TabIndex = 27;
            this.nud_filterSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(285, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 28;
            this.label1.Text = "瑕疵滤除:";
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
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.nud_judgeStep);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.nud_ClipHW);
            this.splitContainer1.Panel1.Controls.Add(this.ckb_breakLineUse);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_useZoom);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.nud_zoomSize);
            this.splitContainer1.Panel1.Controls.Add(this.nud_filterSize);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.pnl_thresholdParams);
            this.splitContainer1.Size = new System.Drawing.Size(853, 652);
            this.splitContainer1.SplitterDistance = 49;
            this.splitContainer1.TabIndex = 31;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(421, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 12);
            this.label2.TabIndex = 30;
            this.label2.Text = "分割窗口大小:";
            // 
            // nud_ClipHW
            // 
            this.nud_ClipHW.Location = new System.Drawing.Point(510, 17);
            this.nud_ClipHW.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_ClipHW.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nud_ClipHW.Name = "nud_ClipHW";
            this.nud_ClipHW.Size = new System.Drawing.Size(51, 21);
            this.nud_ClipHW.TabIndex = 29;
            this.nud_ClipHW.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(577, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 12);
            this.label3.TabIndex = 32;
            this.label3.Text = "判断步距:";
            // 
            // nud_judgeStep
            // 
            this.nud_judgeStep.Location = new System.Drawing.Point(642, 19);
            this.nud_judgeStep.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nud_judgeStep.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nud_judgeStep.Name = "nud_judgeStep";
            this.nud_judgeStep.Size = new System.Drawing.Size(51, 21);
            this.nud_judgeStep.TabIndex = 31;
            this.nud_judgeStep.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // FormDefectBreakMethParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormDefectBreakMethParam";
            this.Size = new System.Drawing.Size(853, 652);
            ((System.ComponentModel.ISupportInitialize)(this.nud_zoomSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_filterSize)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_ClipHW)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_judgeStep)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.CheckBox ckb_breakLineUse;
        private System.Windows.Forms.Panel pnl_thresholdParams;
        private System.Windows.Forms.NumericUpDown nud_zoomSize;
        private System.Windows.Forms.CheckBox cbx_useZoom;
        private System.Windows.Forms.NumericUpDown nud_filterSize;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nud_ClipHW;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nud_judgeStep;
    }
}
