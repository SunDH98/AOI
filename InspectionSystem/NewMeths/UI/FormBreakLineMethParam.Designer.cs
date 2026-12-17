
namespace InspectionSystem.UI
{
    partial class FormBreakLineMethParam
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
            this.ckb_isClosedContour = new System.Windows.Forms.CheckBox();
            this.nud_zoomSize = new System.Windows.Forms.NumericUpDown();
            this.cbx_useZoom = new System.Windows.Forms.CheckBox();
            this.cbx_thickLine = new System.Windows.Forms.CheckBox();
            this.nud_filterSize = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nud_zoomSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_filterSize)).BeginInit();
            this.SuspendLayout();
            // 
            // ckb_breakLineUse
            // 
            this.ckb_breakLineUse.AutoSize = true;
            this.ckb_breakLineUse.Location = new System.Drawing.Point(3, 16);
            this.ckb_breakLineUse.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_breakLineUse.Name = "ckb_breakLineUse";
            this.ckb_breakLineUse.Size = new System.Drawing.Size(72, 16);
            this.ckb_breakLineUse.TabIndex = 12;
            this.ckb_breakLineUse.Text = "启用方法";
            this.ckb_breakLineUse.UseVisualStyleBackColor = true;
            // 
            // pnl_thresholdParams
            // 
            this.pnl_thresholdParams.Location = new System.Drawing.Point(3, 41);
            this.pnl_thresholdParams.Name = "pnl_thresholdParams";
            this.pnl_thresholdParams.Size = new System.Drawing.Size(847, 608);
            this.pnl_thresholdParams.TabIndex = 22;
            // 
            // ckb_isClosedContour
            // 
            this.ckb_isClosedContour.AutoSize = true;
            this.ckb_isClosedContour.Location = new System.Drawing.Point(79, 16);
            this.ckb_isClosedContour.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_isClosedContour.Name = "ckb_isClosedContour";
            this.ckb_isClosedContour.Size = new System.Drawing.Size(72, 16);
            this.ckb_isClosedContour.TabIndex = 23;
            this.ckb_isClosedContour.Text = "闭合轮廓";
            this.ckb_isClosedContour.UseVisualStyleBackColor = true;
            // 
            // nud_zoomSize
            // 
            this.nud_zoomSize.Location = new System.Drawing.Point(287, 14);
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
            this.cbx_useZoom.Location = new System.Drawing.Point(233, 16);
            this.cbx_useZoom.Name = "cbx_useZoom";
            this.cbx_useZoom.Size = new System.Drawing.Size(48, 16);
            this.cbx_useZoom.TabIndex = 24;
            this.cbx_useZoom.Text = "缩放";
            this.cbx_useZoom.UseVisualStyleBackColor = true;
            // 
            // cbx_thickLine
            // 
            this.cbx_thickLine.AutoSize = true;
            this.cbx_thickLine.Location = new System.Drawing.Point(155, 16);
            this.cbx_thickLine.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_thickLine.Name = "cbx_thickLine";
            this.cbx_thickLine.Size = new System.Drawing.Size(60, 16);
            this.cbx_thickLine.TabIndex = 26;
            this.cbx_thickLine.Text = "粗线条";
            this.cbx_thickLine.UseVisualStyleBackColor = true;
            // 
            // nud_filterSize
            // 
            this.nud_filterSize.Location = new System.Drawing.Point(390, 14);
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
            this.nud_filterSize.Size = new System.Drawing.Size(46, 21);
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
            this.label1.Location = new System.Drawing.Point(343, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 28;
            this.label1.Text = "线滤除";
            // 
            // FormBreakLineMethParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nud_filterSize);
            this.Controls.Add(this.cbx_thickLine);
            this.Controls.Add(this.nud_zoomSize);
            this.Controls.Add(this.cbx_useZoom);
            this.Controls.Add(this.ckb_isClosedContour);
            this.Controls.Add(this.pnl_thresholdParams);
            this.Controls.Add(this.ckb_breakLineUse);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormBreakLineMethParam";
            this.Size = new System.Drawing.Size(853, 652);
            ((System.ComponentModel.ISupportInitialize)(this.nud_zoomSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_filterSize)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.CheckBox ckb_breakLineUse;
        private System.Windows.Forms.Panel pnl_thresholdParams;
        private System.Windows.Forms.CheckBox ckb_isClosedContour;
        private System.Windows.Forms.NumericUpDown nud_zoomSize;
        private System.Windows.Forms.CheckBox cbx_useZoom;
        private System.Windows.Forms.CheckBox cbx_thickLine;
        private System.Windows.Forms.NumericUpDown nud_filterSize;
        private System.Windows.Forms.Label label1;
    }
}
