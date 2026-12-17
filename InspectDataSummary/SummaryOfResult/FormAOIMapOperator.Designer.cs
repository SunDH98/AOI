namespace InspectDataSummary
{
    partial class FormAOIMapOperator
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
            this.wfg_AOIMap = new WaferDisp.WaferGrid();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.hw_defectImage = new ViewWindow.HWindow_Final();
            this.cbx_inspect = new System.Windows.Forms.CheckBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.gbx_dieType = new System.Windows.Forms.GroupBox();
            this.gbx_defectCategory = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.lbx_inspectErrorLocals = new System.Windows.Forms.ListBox();
            this.txt_errorBin = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_errorLocals = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // wfg_AOIMap
            // 
            this.wfg_AOIMap.DetailGridSize = new System.Drawing.Size(0, 0);
            this.wfg_AOIMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wfg_AOIMap.IsDetail = false;
            this.wfg_AOIMap.Location = new System.Drawing.Point(869, 5);
            this.wfg_AOIMap.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.wfg_AOIMap.Name = "wfg_AOIMap";
            this.tableLayoutPanel1.SetRowSpan(this.wfg_AOIMap, 3);
            this.wfg_AOIMap.Size = new System.Drawing.Size(1230, 1345);
            this.wfg_AOIMap.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel1.Controls.Add(this.hw_defectImage, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.cbx_inspect, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.splitContainer1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.wfg_AOIMap, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(2104, 1355);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // hw_defectImage
            // 
            this.hw_defectImage.AllowDrop = true;
            this.hw_defectImage.BackColor = System.Drawing.Color.Transparent;
            this.hw_defectImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hw_defectImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hw_defectImage.IsbarVisible = false;
            this.hw_defectImage.Location = new System.Drawing.Point(338, 5);
            this.hw_defectImage.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.hw_defectImage.Name = "hw_defectImage";
            this.hw_defectImage.Size = new System.Drawing.Size(521, 648);
            this.hw_defectImage.TabIndex = 2;
            // 
            // cbx_inspect
            // 
            this.cbx_inspect.AutoSize = true;
            this.cbx_inspect.Checked = true;
            this.cbx_inspect.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbx_inspect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbx_inspect.Location = new System.Drawing.Point(337, 1320);
            this.cbx_inspect.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbx_inspect.Name = "cbx_inspect";
            this.cbx_inspect.Size = new System.Drawing.Size(523, 31);
            this.cbx_inspect.TabIndex = 0;
            this.cbx_inspect.Text = "检测测试";
            this.cbx_inspect.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(4, 4);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.gbx_dieType);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gbx_defectCategory);
            this.tableLayoutPanel1.SetRowSpan(this.splitContainer1, 3);
            this.splitContainer1.Size = new System.Drawing.Size(325, 1347);
            this.splitContainer1.SplitterDistance = 601;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 5;
            // 
            // gbx_dieType
            // 
            this.gbx_dieType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_dieType.Location = new System.Drawing.Point(0, 0);
            this.gbx_dieType.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbx_dieType.Name = "gbx_dieType";
            this.gbx_dieType.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbx_dieType.Size = new System.Drawing.Size(325, 601);
            this.gbx_dieType.TabIndex = 7;
            this.gbx_dieType.TabStop = false;
            this.gbx_dieType.Text = "类型切换";
            // 
            // gbx_defectCategory
            // 
            this.gbx_defectCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_defectCategory.Location = new System.Drawing.Point(0, 0);
            this.gbx_defectCategory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbx_defectCategory.Name = "gbx_defectCategory";
            this.gbx_defectCategory.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbx_defectCategory.Size = new System.Drawing.Size(325, 741);
            this.gbx_defectCategory.TabIndex = 0;
            this.gbx_defectCategory.TabStop = false;
            this.gbx_defectCategory.Text = "Map组别";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tableLayoutPanel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(337, 662);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(523, 650);
            this.panel1.TabIndex = 6;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.lbx_inspectErrorLocals, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.txt_errorBin, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.txt_errorLocals, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 80F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(523, 650);
            this.tableLayoutPanel2.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(4, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(515, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "NG异常：";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbx_inspectErrorLocals
            // 
            this.lbx_inspectErrorLocals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_inspectErrorLocals.FormattingEnabled = true;
            this.lbx_inspectErrorLocals.ItemHeight = 15;
            this.lbx_inspectErrorLocals.Location = new System.Drawing.Point(4, 174);
            this.lbx_inspectErrorLocals.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lbx_inspectErrorLocals.Name = "lbx_inspectErrorLocals";
            this.lbx_inspectErrorLocals.Size = new System.Drawing.Size(515, 472);
            this.lbx_inspectErrorLocals.TabIndex = 2;
            // 
            // txt_errorBin
            // 
            this.txt_errorBin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_errorBin.Font = new System.Drawing.Font("宋体", 15F);
            this.txt_errorBin.Location = new System.Drawing.Point(4, 114);
            this.txt_errorBin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_errorBin.Name = "txt_errorBin";
            this.txt_errorBin.Size = new System.Drawing.Size(515, 36);
            this.txt_errorBin.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(4, 85);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(515, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Bin值：";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_errorLocals
            // 
            this.txt_errorLocals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_errorLocals.Font = new System.Drawing.Font("宋体", 15F);
            this.txt_errorLocals.Location = new System.Drawing.Point(4, 29);
            this.txt_errorLocals.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_errorLocals.Name = "txt_errorLocals";
            this.txt_errorLocals.Size = new System.Drawing.Size(515, 36);
            this.txt_errorLocals.TabIndex = 0;
            // 
            // FormAOIMapOperator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormAOIMapOperator";
            this.Size = new System.Drawing.Size(2104, 1355);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private WaferDisp.WaferGrid wfg_AOIMap;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private ViewWindow.HWindow_Final hw_defectImage;
        private System.Windows.Forms.GroupBox gbx_defectCategory;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox cbx_inspect;
        private System.Windows.Forms.GroupBox gbx_dieType;
        private System.Windows.Forms.TextBox txt_errorBin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox lbx_inspectErrorLocals;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_errorLocals;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
    }
}
