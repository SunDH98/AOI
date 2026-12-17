
namespace Inspection_COW.UI
{
    partial class FormBreakLineParam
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
            this.label63 = new System.Windows.Forms.Label();
            this.txt_breakLineTMax = new System.Windows.Forms.TextBox();
            this.label62 = new System.Windows.Forms.Label();
            this.txt_breakLineTMin = new System.Windows.Forms.TextBox();
            this.label61 = new System.Windows.Forms.Label();
            this.cbx_breakLineType = new System.Windows.Forms.ComboBox();
            this.label59 = new System.Windows.Forms.Label();
            this.txt_breakLineRatio = new System.Windows.Forms.TextBox();
            this.ckb_breakLineUse = new System.Windows.Forms.CheckBox();
            this.ckb_useLimitThres = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label63
            // 
            this.label63.AutoSize = true;
            this.label63.Location = new System.Drawing.Point(206, 161);
            this.label63.Name = "label63";
            this.label63.Size = new System.Drawing.Size(47, 15);
            this.label63.TabIndex = 20;
            this.label63.Text = "TMax:";
            // 
            // txt_breakLineTMax
            // 
            this.txt_breakLineTMax.Location = new System.Drawing.Point(271, 152);
            this.txt_breakLineTMax.Name = "txt_breakLineTMax";
            this.txt_breakLineTMax.Size = new System.Drawing.Size(100, 25);
            this.txt_breakLineTMax.TabIndex = 19;
            this.txt_breakLineTMax.Text = "255";
            // 
            // label62
            // 
            this.label62.AutoSize = true;
            this.label62.Location = new System.Drawing.Point(20, 161);
            this.label62.Name = "label62";
            this.label62.Size = new System.Drawing.Size(47, 15);
            this.label62.TabIndex = 18;
            this.label62.Text = "TMin:";
            // 
            // txt_breakLineTMin
            // 
            this.txt_breakLineTMin.Location = new System.Drawing.Point(85, 152);
            this.txt_breakLineTMin.Name = "txt_breakLineTMin";
            this.txt_breakLineTMin.Size = new System.Drawing.Size(100, 25);
            this.txt_breakLineTMin.TabIndex = 17;
            this.txt_breakLineTMin.Text = "0";
            // 
            // label61
            // 
            this.label61.AutoSize = true;
            this.label61.Location = new System.Drawing.Point(205, 75);
            this.label61.Name = "label61";
            this.label61.Size = new System.Drawing.Size(45, 15);
            this.label61.TabIndex = 16;
            this.label61.Text = "类型:";
            // 
            // cbx_breakLineType
            // 
            this.cbx_breakLineType.FormattingEnabled = true;
            this.cbx_breakLineType.Location = new System.Drawing.Point(270, 71);
            this.cbx_breakLineType.Name = "cbx_breakLineType";
            this.cbx_breakLineType.Size = new System.Drawing.Size(101, 23);
            this.cbx_breakLineType.TabIndex = 15;
            this.cbx_breakLineType.Text = "亮";
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.Location = new System.Drawing.Point(19, 78);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(45, 15);
            this.label59.TabIndex = 14;
            this.label59.Text = "系数:";
            // 
            // txt_breakLineRatio
            // 
            this.txt_breakLineRatio.Location = new System.Drawing.Point(84, 69);
            this.txt_breakLineRatio.Name = "txt_breakLineRatio";
            this.txt_breakLineRatio.Size = new System.Drawing.Size(100, 25);
            this.txt_breakLineRatio.TabIndex = 13;
            this.txt_breakLineRatio.Text = "1";
            // 
            // ckb_breakLineUse
            // 
            this.ckb_breakLineUse.AutoSize = true;
            this.ckb_breakLineUse.Location = new System.Drawing.Point(23, 19);
            this.ckb_breakLineUse.Name = "ckb_breakLineUse";
            this.ckb_breakLineUse.Size = new System.Drawing.Size(59, 19);
            this.ckb_breakLineUse.TabIndex = 12;
            this.ckb_breakLineUse.Text = "启用";
            this.ckb_breakLineUse.UseVisualStyleBackColor = true;
            // 
            // ckb_useLimitThres
            // 
            this.ckb_useLimitThres.AutoSize = true;
            this.ckb_useLimitThres.Location = new System.Drawing.Point(23, 198);
            this.ckb_useLimitThres.Name = "ckb_useLimitThres";
            this.ckb_useLimitThres.Size = new System.Drawing.Size(150, 19);
            this.ckb_useLimitThres.TabIndex = 21;
            this.ckb_useLimitThres.Text = "启用界限法(辅助)";
            this.ckb_useLimitThres.UseVisualStyleBackColor = true;
            // 
            // FormBreakLineParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ckb_useLimitThres);
            this.Controls.Add(this.label63);
            this.Controls.Add(this.txt_breakLineTMax);
            this.Controls.Add(this.label62);
            this.Controls.Add(this.txt_breakLineTMin);
            this.Controls.Add(this.label61);
            this.Controls.Add(this.cbx_breakLineType);
            this.Controls.Add(this.label59);
            this.Controls.Add(this.txt_breakLineRatio);
            this.Controls.Add(this.ckb_breakLineUse);
            this.Name = "FormBreakLineParam";
            this.Size = new System.Drawing.Size(726, 388);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label63;
        private System.Windows.Forms.TextBox txt_breakLineTMax;
        private System.Windows.Forms.Label label62;
        private System.Windows.Forms.TextBox txt_breakLineTMin;
        private System.Windows.Forms.Label label61;
        private System.Windows.Forms.ComboBox cbx_breakLineType;
        private System.Windows.Forms.Label label59;
        private System.Windows.Forms.TextBox txt_breakLineRatio;
        private System.Windows.Forms.CheckBox ckb_breakLineUse;
        private System.Windows.Forms.CheckBox ckb_useLimitThres;
    }
}
