
namespace InspectionSystem.UI
{
    partial class FormRegionLocaParam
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.gbx_thresholdParams = new System.Windows.Forms.GroupBox();
            this.ppgt_dealParam = new System.Windows.Forms.PropertyGrid();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.gbx_thresholdParams);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.ppgt_dealParam);
            this.splitContainer1.Size = new System.Drawing.Size(530, 493);
            this.splitContainer1.SplitterDistance = 289;
            this.splitContainer1.TabIndex = 0;
            // 
            // gbx_thresholdParams
            // 
            this.gbx_thresholdParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_thresholdParams.Location = new System.Drawing.Point(0, 0);
            this.gbx_thresholdParams.Margin = new System.Windows.Forms.Padding(0);
            this.gbx_thresholdParams.Name = "gbx_thresholdParams";
            this.gbx_thresholdParams.Size = new System.Drawing.Size(530, 289);
            this.gbx_thresholdParams.TabIndex = 0;
            this.gbx_thresholdParams.TabStop = false;
            // 
            // ppgt_dealParam
            // 
            this.ppgt_dealParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_dealParam.Location = new System.Drawing.Point(0, 0);
            this.ppgt_dealParam.Name = "ppgt_dealParam";
            this.ppgt_dealParam.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.ppgt_dealParam.Size = new System.Drawing.Size(530, 200);
            this.ppgt_dealParam.TabIndex = 0;
            // 
            // FormRegionLocaParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormRegionLocaParam";
            this.Size = new System.Drawing.Size(530, 493);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox gbx_thresholdParams;
        private System.Windows.Forms.PropertyGrid ppgt_dealParam;
    }
}
