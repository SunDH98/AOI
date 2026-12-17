
namespace InspectionSystem.UI
{
    partial class FormScratchMethParam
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.ppgt_param = new System.Windows.Forms.PropertyGrid();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ckb_breakLineUse
            // 
            this.ckb_breakLineUse.AutoSize = true;
            this.ckb_breakLineUse.Location = new System.Drawing.Point(3, 12);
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
            this.pnl_thresholdParams.Size = new System.Drawing.Size(565, 607);
            this.pnl_thresholdParams.TabIndex = 22;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.splitContainer1.Location = new System.Drawing.Point(0, 45);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.ppgt_param);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.pnl_thresholdParams);
            this.splitContainer1.Size = new System.Drawing.Size(853, 607);
            this.splitContainer1.SplitterDistance = 284;
            this.splitContainer1.TabIndex = 23;
            // 
            // ppgt_param
            // 
            this.ppgt_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_param.Location = new System.Drawing.Point(0, 0);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.Size = new System.Drawing.Size(284, 607);
            this.ppgt_param.TabIndex = 0;
            // 
            // FormScratchMethParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.ckb_breakLineUse);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormScratchMethParam";
            this.Size = new System.Drawing.Size(853, 652);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.CheckBox ckb_breakLineUse;
        private System.Windows.Forms.Panel pnl_thresholdParams;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.PropertyGrid ppgt_param;
    }
}
