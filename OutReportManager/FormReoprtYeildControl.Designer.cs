namespace OutReportManager
{
    partial class FormReoprtYeildControl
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
            this.gbx_yeildReport = new System.Windows.Forms.GroupBox();
            this.tbc_controlType = new System.Windows.Forms.TabControl();
            this.tabpage1 = new System.Windows.Forms.TabPage();
            this.tabpage2 = new System.Windows.Forms.TabPage();
            this.tbc_reportYeildControl = new System.Windows.Forms.TabControl();
            this.tabControl_Statistic = new System.Windows.Forms.TabControl();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tbc_controlType.SuspendLayout();
            this.tabpage1.SuspendLayout();
            this.tabpage2.SuspendLayout();
            this.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.gbx_yeildReport);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tbc_controlType);
            this.splitContainer1.Size = new System.Drawing.Size(458, 460);
            this.splitContainer1.SplitterDistance = 225;
            this.splitContainer1.TabIndex = 0;
            // 
            // gbx_yeildReport
            // 
            this.gbx_yeildReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_yeildReport.Font = new System.Drawing.Font("宋体", 8F);
            this.gbx_yeildReport.Location = new System.Drawing.Point(0, 0);
            this.gbx_yeildReport.Name = "gbx_yeildReport";
            this.gbx_yeildReport.Size = new System.Drawing.Size(458, 225);
            this.gbx_yeildReport.TabIndex = 13;
            this.gbx_yeildReport.TabStop = false;
            this.gbx_yeildReport.Text = "卡控报表";
            // 
            // tbc_controlType
            // 
            this.tbc_controlType.Controls.Add(this.tabpage1);
            this.tbc_controlType.Controls.Add(this.tabpage2);
            this.tbc_controlType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_controlType.Location = new System.Drawing.Point(0, 0);
            this.tbc_controlType.Name = "tbc_controlType";
            this.tbc_controlType.SelectedIndex = 0;
            this.tbc_controlType.Size = new System.Drawing.Size(458, 231);
            this.tbc_controlType.TabIndex = 0;
            // 
            // tabpage1
            // 
            this.tabpage1.Controls.Add(this.tbc_reportYeildControl);
            this.tabpage1.Location = new System.Drawing.Point(4, 22);
            this.tabpage1.Name = "tabpage1";
            this.tabpage1.Size = new System.Drawing.Size(450, 205);
            this.tabpage1.TabIndex = 0;
            this.tabpage1.Text = "卡控依据";
            this.tabpage1.UseVisualStyleBackColor = true;
            // 
            // tabpage2
            // 
            this.tabpage2.Controls.Add(this.tabControl_Statistic);
            this.tabpage2.Location = new System.Drawing.Point(4, 22);
            this.tabpage2.Name = "tabpage2";
            this.tabpage2.Size = new System.Drawing.Size(450, 205);
            this.tabpage2.TabIndex = 1;
            this.tabpage2.Text = "报表统计";
            this.tabpage2.UseVisualStyleBackColor = true;
            // 
            // tbc_reportYeildControl
            // 
            this.tbc_reportYeildControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_reportYeildControl.Location = new System.Drawing.Point(0, 0);
            this.tbc_reportYeildControl.Name = "tbc_reportYeildControl";
            this.tbc_reportYeildControl.SelectedIndex = 0;
            this.tbc_reportYeildControl.Size = new System.Drawing.Size(450, 205);
            this.tbc_reportYeildControl.TabIndex = 0;
            // 
            // tabControl_Statistic
            // 
            this.tabControl_Statistic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_Statistic.Location = new System.Drawing.Point(0, 0);
            this.tabControl_Statistic.Name = "tabControl_Statistic";
            this.tabControl_Statistic.SelectedIndex = 0;
            this.tabControl_Statistic.Size = new System.Drawing.Size(450, 205);
            this.tabControl_Statistic.TabIndex = 0;
            // 
            // FormReoprtYeildControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormReoprtYeildControl";
            this.Size = new System.Drawing.Size(458, 460);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tbc_controlType.ResumeLayout(false);
            this.tabpage1.ResumeLayout(false);
            this.tabpage2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox gbx_yeildReport;
        private System.Windows.Forms.TabControl tbc_controlType;
        private System.Windows.Forms.TabPage tabpage1;
        private System.Windows.Forms.TabPage tabpage2;
        private System.Windows.Forms.TabControl tbc_reportYeildControl;
        private System.Windows.Forms.TabControl tabControl_Statistic;
    }
}
