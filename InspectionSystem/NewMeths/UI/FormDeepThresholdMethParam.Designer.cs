
namespace Inspection_COW.UI
{
    partial class FormDeepThresholdMethParam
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
            this.pnl_thresholdParams = new System.Windows.Forms.Panel();
            this.ckb_isUse = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_clipWidth = new System.Windows.Forms.TextBox();
            this.txt_clipHeight = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ckb_useAllThreshold = new System.Windows.Forms.CheckBox();
            this.nud_allTMin = new System.Windows.Forms.NumericUpDown();
            this.nud_allTMax = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nud_allTMin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_allTMax)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_thresholdParams
            // 
            this.pnl_thresholdParams.Location = new System.Drawing.Point(3, 153);
            this.pnl_thresholdParams.Name = "pnl_thresholdParams";
            this.pnl_thresholdParams.Size = new System.Drawing.Size(462, 260);
            this.pnl_thresholdParams.TabIndex = 23;
            // 
            // ckb_isUse
            // 
            this.ckb_isUse.AutoSize = true;
            this.ckb_isUse.Location = new System.Drawing.Point(4, 4);
            this.ckb_isUse.Name = "ckb_isUse";
            this.ckb_isUse.Size = new System.Drawing.Size(72, 16);
            this.ckb_isUse.TabIndex = 24;
            this.ckb_isUse.Text = "启用方法";
            this.ckb_isUse.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 127);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 12);
            this.label1.TabIndex = 25;
            this.label1.Text = "分割宽:";
            // 
            // txt_clipWidth
            // 
            this.txt_clipWidth.Location = new System.Drawing.Point(60, 124);
            this.txt_clipWidth.Name = "txt_clipWidth";
            this.txt_clipWidth.Size = new System.Drawing.Size(58, 21);
            this.txt_clipWidth.TabIndex = 26;
            // 
            // txt_clipHeight
            // 
            this.txt_clipHeight.Location = new System.Drawing.Point(186, 124);
            this.txt_clipHeight.Name = "txt_clipHeight";
            this.txt_clipHeight.Size = new System.Drawing.Size(58, 21);
            this.txt_clipHeight.TabIndex = 28;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(133, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 12);
            this.label2.TabIndex = 27;
            this.label2.Text = "分割高:";
            // 
            // ckb_useAllThreshold
            // 
            this.ckb_useAllThreshold.AutoSize = true;
            this.ckb_useAllThreshold.Location = new System.Drawing.Point(4, 48);
            this.ckb_useAllThreshold.Name = "ckb_useAllThreshold";
            this.ckb_useAllThreshold.Size = new System.Drawing.Size(72, 16);
            this.ckb_useAllThreshold.TabIndex = 29;
            this.ckb_useAllThreshold.Text = "全局阈值";
            this.ckb_useAllThreshold.UseVisualStyleBackColor = true;
            // 
            // nud_allTMin
            // 
            this.nud_allTMin.Location = new System.Drawing.Point(82, 47);
            this.nud_allTMin.Name = "nud_allTMin";
            this.nud_allTMin.Size = new System.Drawing.Size(57, 21);
            this.nud_allTMin.TabIndex = 30;
            // 
            // nud_allTMax
            // 
            this.nud_allTMax.Location = new System.Drawing.Point(157, 47);
            this.nud_allTMax.Name = "nud_allTMax";
            this.nud_allTMax.Size = new System.Drawing.Size(57, 21);
            this.nud_allTMax.TabIndex = 31;
            // 
            // FormDeepThresholdMethParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.nud_allTMax);
            this.Controls.Add(this.nud_allTMin);
            this.Controls.Add(this.ckb_useAllThreshold);
            this.Controls.Add(this.txt_clipHeight);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_clipWidth);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ckb_isUse);
            this.Controls.Add(this.pnl_thresholdParams);
            this.Name = "FormDeepThresholdMethParam";
            this.Size = new System.Drawing.Size(476, 574);
            ((System.ComponentModel.ISupportInitialize)(this.nud_allTMin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_allTMax)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnl_thresholdParams;
        private System.Windows.Forms.CheckBox ckb_isUse;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_clipWidth;
        private System.Windows.Forms.TextBox txt_clipHeight;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox ckb_useAllThreshold;
        private System.Windows.Forms.NumericUpDown nud_allTMin;
        private System.Windows.Forms.NumericUpDown nud_allTMax;
    }
}
