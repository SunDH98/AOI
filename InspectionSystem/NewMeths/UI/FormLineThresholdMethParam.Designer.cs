
namespace InspectionSystem.UI
{
    partial class FormLineThresholdMethParam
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ckb_useThreshold = new System.Windows.Forms.CheckBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.ppgt_param = new System.Windows.Forms.PropertyGrid();
            this.gbx_thresholdParamDefect = new System.Windows.Forms.GroupBox();
            this.gbx_thresholdParamRegion = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.splitContainer1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5.246913F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 94.75309F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(889, 648);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.ckb_useThreshold);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(883, 27);
            this.panel1.TabIndex = 0;
            // 
            // ckb_useThreshold
            // 
            this.ckb_useThreshold.AutoSize = true;
            this.ckb_useThreshold.Font = new System.Drawing.Font("宋体", 10F);
            this.ckb_useThreshold.Location = new System.Drawing.Point(3, 2);
            this.ckb_useThreshold.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_useThreshold.Name = "ckb_useThreshold";
            this.ckb_useThreshold.Size = new System.Drawing.Size(54, 18);
            this.ckb_useThreshold.TabIndex = 9;
            this.ckb_useThreshold.Text = "启用";
            this.ckb_useThreshold.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(3, 36);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.ppgt_param);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel2);
            this.splitContainer1.Size = new System.Drawing.Size(883, 609);
            this.splitContainer1.SplitterDistance = 266;
            this.splitContainer1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.gbx_thresholdParamRegion, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.gbx_thresholdParamDefect, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(613, 609);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // ppgt_param
            // 
            this.ppgt_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_param.Location = new System.Drawing.Point(0, 0);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.Size = new System.Drawing.Size(266, 609);
            this.ppgt_param.TabIndex = 0;
            // 
            // gbx_thresholdParamDefect
            // 
            this.gbx_thresholdParamDefect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_thresholdParamDefect.Location = new System.Drawing.Point(3, 3);
            this.gbx_thresholdParamDefect.Name = "gbx_thresholdParamDefect";
            this.gbx_thresholdParamDefect.Size = new System.Drawing.Size(607, 298);
            this.gbx_thresholdParamDefect.TabIndex = 0;
            this.gbx_thresholdParamDefect.TabStop = false;
            this.gbx_thresholdParamDefect.Text = "瑕疵提取参数";
            // 
            // gbx_thresholdParamRegion
            // 
            this.gbx_thresholdParamRegion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_thresholdParamRegion.Location = new System.Drawing.Point(3, 307);
            this.gbx_thresholdParamRegion.Name = "gbx_thresholdParamRegion";
            this.gbx_thresholdParamRegion.Size = new System.Drawing.Size(607, 299);
            this.gbx_thresholdParamRegion.TabIndex = 1;
            this.gbx_thresholdParamRegion.TabStop = false;
            this.gbx_thresholdParamRegion.Text = "区域提取参数";
            // 
            // FormLineThresholdMethParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormLineThresholdMethParam";
            this.Size = new System.Drawing.Size(889, 648);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox ckb_useThreshold;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.PropertyGrid ppgt_param;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.GroupBox gbx_thresholdParamRegion;
        private System.Windows.Forms.GroupBox gbx_thresholdParamDefect;
    }
}
