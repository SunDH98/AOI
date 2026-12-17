
namespace InspectionSystem.UI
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
            this.ckb_use = new System.Windows.Forms.CheckBox();
            this.groupBox23 = new System.Windows.Forms.GroupBox();
            this.label27 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.txt_FilterSizeMin = new System.Windows.Forms.TextBox();
            this.txt_FilterSizeMax = new System.Windows.Forms.TextBox();
            this.pnl_thresholdParams = new System.Windows.Forms.Panel();
            this.nud_zoomSize = new System.Windows.Forms.NumericUpDown();
            this.cbx_useZoom = new System.Windows.Forms.CheckBox();
            this.groupBox23.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_zoomSize)).BeginInit();
            this.SuspendLayout();
            // 
            // ckb_use
            // 
            this.ckb_use.AutoSize = true;
            this.ckb_use.Location = new System.Drawing.Point(9, 17);
            this.ckb_use.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_use.Name = "ckb_use";
            this.ckb_use.Size = new System.Drawing.Size(72, 16);
            this.ckb_use.TabIndex = 49;
            this.ckb_use.Text = "启用方法";
            this.ckb_use.UseVisualStyleBackColor = true;
            this.ckb_use.CheckedChanged += new System.EventHandler(this.ckb_use_CheckedChanged);
            // 
            // groupBox23
            // 
            this.groupBox23.Controls.Add(this.label27);
            this.groupBox23.Controls.Add(this.label24);
            this.groupBox23.Controls.Add(this.txt_FilterSizeMin);
            this.groupBox23.Controls.Add(this.txt_FilterSizeMax);
            this.groupBox23.Location = new System.Drawing.Point(9, 358);
            this.groupBox23.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox23.Name = "groupBox23";
            this.groupBox23.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox23.Size = new System.Drawing.Size(183, 49);
            this.groupBox23.TabIndex = 50;
            this.groupBox23.TabStop = false;
            this.groupBox23.Text = "瑕疵过滤";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(105, 23);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(23, 12);
            this.label27.TabIndex = 36;
            this.label27.Text = "Max";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(5, 23);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(23, 12);
            this.label24.TabIndex = 35;
            this.label24.Text = "Min";
            // 
            // txt_FilterSizeMin
            // 
            this.txt_FilterSizeMin.Location = new System.Drawing.Point(36, 20);
            this.txt_FilterSizeMin.Name = "txt_FilterSizeMin";
            this.txt_FilterSizeMin.Size = new System.Drawing.Size(45, 21);
            this.txt_FilterSizeMin.TabIndex = 32;
            this.txt_FilterSizeMin.Text = "10";
            // 
            // txt_FilterSizeMax
            // 
            this.txt_FilterSizeMax.Location = new System.Drawing.Point(134, 20);
            this.txt_FilterSizeMax.Name = "txt_FilterSizeMax";
            this.txt_FilterSizeMax.Size = new System.Drawing.Size(45, 21);
            this.txt_FilterSizeMax.TabIndex = 34;
            this.txt_FilterSizeMax.Text = "99999";
            // 
            // pnl_thresholdParams
            // 
            this.pnl_thresholdParams.Location = new System.Drawing.Point(9, 39);
            this.pnl_thresholdParams.Name = "pnl_thresholdParams";
            this.pnl_thresholdParams.Size = new System.Drawing.Size(694, 300);
            this.pnl_thresholdParams.TabIndex = 56;
            // 
            // nud_zoomSize
            // 
            this.nud_zoomSize.Location = new System.Drawing.Point(170, 16);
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
            this.nud_zoomSize.TabIndex = 58;
            // 
            // cbx_useZoom
            // 
            this.cbx_useZoom.AutoSize = true;
            this.cbx_useZoom.Location = new System.Drawing.Point(116, 17);
            this.cbx_useZoom.Name = "cbx_useZoom";
            this.cbx_useZoom.Size = new System.Drawing.Size(48, 16);
            this.cbx_useZoom.TabIndex = 57;
            this.cbx_useZoom.Text = "缩放";
            this.cbx_useZoom.UseVisualStyleBackColor = true;
            this.cbx_useZoom.CheckedChanged += new System.EventHandler(this.cbx_useZoom_CheckedChanged);
            // 
            // FormRegionCompleteParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.nud_zoomSize);
            this.Controls.Add(this.cbx_useZoom);
            this.Controls.Add(this.pnl_thresholdParams);
            this.Controls.Add(this.groupBox23);
            this.Controls.Add(this.ckb_use);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormRegionCompleteParam";
            this.Size = new System.Drawing.Size(706, 417);
            this.groupBox23.ResumeLayout(false);
            this.groupBox23.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_zoomSize)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.CheckBox ckb_use;
        private System.Windows.Forms.GroupBox groupBox23;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txt_FilterSizeMin;
        private System.Windows.Forms.TextBox txt_FilterSizeMax;
        private System.Windows.Forms.Panel pnl_thresholdParams;
        private System.Windows.Forms.NumericUpDown nud_zoomSize;
        private System.Windows.Forms.CheckBox cbx_useZoom;
    }
}
