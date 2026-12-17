namespace InspectionSystem.UI
{
    partial class FormRoughnessMethParam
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
            this.cbx_use = new System.Windows.Forms.CheckBox();
            this.ppgt_param = new System.Windows.Forms.PropertyGrid();
            this.SuspendLayout();
            // 
            // cbx_use
            // 
            this.cbx_use.AutoSize = true;
            this.cbx_use.Location = new System.Drawing.Point(3, 3);
            this.cbx_use.Name = "cbx_use";
            this.cbx_use.Size = new System.Drawing.Size(48, 16);
            this.cbx_use.TabIndex = 9;
            this.cbx_use.Text = "启用";
            this.cbx_use.UseVisualStyleBackColor = true;
            // 
            // ppgt_param
            // 
            this.ppgt_param.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ppgt_param.Location = new System.Drawing.Point(3, 34);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.Size = new System.Drawing.Size(199, 494);
            this.ppgt_param.TabIndex = 10;
            // 
            // FormRoughnessMethParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ppgt_param);
            this.Controls.Add(this.cbx_use);
            this.Name = "FormRoughnessMethParam";
            this.Size = new System.Drawing.Size(578, 531);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox cbx_use;
        private System.Windows.Forms.PropertyGrid ppgt_param;
    }
}
