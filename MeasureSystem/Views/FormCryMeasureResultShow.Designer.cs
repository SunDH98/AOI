namespace MeasureSystem.Views
{
    partial class FormCryMeasureResultShow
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
            this.tbc_methResults = new System.Windows.Forms.TabControl();
            this.SuspendLayout();
            // 
            // tbc_methResults
            // 
            this.tbc_methResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_methResults.Location = new System.Drawing.Point(0, 0);
            this.tbc_methResults.Name = "tbc_methResults";
            this.tbc_methResults.SelectedIndex = 0;
            this.tbc_methResults.Size = new System.Drawing.Size(668, 424);
            this.tbc_methResults.TabIndex = 0;
            // 
            // FormCryResultShow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tbc_methResults);
            this.Name = "FormCryResultShow";
            this.Size = new System.Drawing.Size(668, 424);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbc_methResults;
    }
}
