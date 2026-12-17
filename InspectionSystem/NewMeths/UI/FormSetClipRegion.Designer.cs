
namespace InspectionSystem.UI
{
    partial class FormSetClipRegion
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
            this.label1 = new System.Windows.Forms.Label();
            this.cbx_inspectItem = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // ckb_use
            // 
            this.ckb_use.AutoSize = true;
            this.ckb_use.Location = new System.Drawing.Point(4, 6);
            this.ckb_use.Name = "ckb_use";
            this.ckb_use.Size = new System.Drawing.Size(59, 19);
            this.ckb_use.TabIndex = 0;
            this.ckb_use.Text = "启用";
            this.ckb_use.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(86, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "分割区:";
            // 
            // cbx_inspectItem
            // 
            this.cbx_inspectItem.FormattingEnabled = true;
            this.cbx_inspectItem.Location = new System.Drawing.Point(157, 5);
            this.cbx_inspectItem.Name = "cbx_inspectItem";
            this.cbx_inspectItem.Size = new System.Drawing.Size(230, 23);
            this.cbx_inspectItem.TabIndex = 2;
            // 
            // FormSetClipRegion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cbx_inspectItem);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ckb_use);
            this.Name = "FormSetClipRegion";
            this.Size = new System.Drawing.Size(474, 36);
            this.Load += new System.EventHandler(this.FormSetClipRegion_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox ckb_use;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbx_inspectItem;
    }
}
