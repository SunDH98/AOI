
namespace InspectionSystem
{
    partial class FormRegionJudgeParamSet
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
            this.tbc_meths = new System.Windows.Forms.TabControl();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btn_setSameParam = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbc_meths
            // 
            this.tbc_meths.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_meths.Location = new System.Drawing.Point(0, 0);
            this.tbc_meths.Margin = new System.Windows.Forms.Padding(2);
            this.tbc_meths.Name = "tbc_meths";
            this.tbc_meths.SelectedIndex = 0;
            this.tbc_meths.Size = new System.Drawing.Size(755, 515);
            this.tbc_meths.TabIndex = 0;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tbc_meths);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.btn_setSameParam);
            this.splitContainer1.Size = new System.Drawing.Size(755, 556);
            this.splitContainer1.SplitterDistance = 515;
            this.splitContainer1.TabIndex = 1;
            // 
            // btn_setSameParam
            // 
            this.btn_setSameParam.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_setSameParam.Location = new System.Drawing.Point(0, 0);
            this.btn_setSameParam.Name = "btn_setSameParam";
            this.btn_setSameParam.Size = new System.Drawing.Size(124, 37);
            this.btn_setSameParam.TabIndex = 0;
            this.btn_setSameParam.Text = "参数一致化";
            this.btn_setSameParam.UseVisualStyleBackColor = true;
            this.btn_setSameParam.Click += new System.EventHandler(this.btn_setSameParam_Click);
            // 
            // FormRegionJudgeParamSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormRegionJudgeParamSet";
            this.Size = new System.Drawing.Size(755, 556);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbc_meths;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btn_setSameParam;
    }
}
