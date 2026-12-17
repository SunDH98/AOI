
namespace InspectionSystem.UI
{
    partial class FormDeepDefectCheckMethParam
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.gbx_thresholdParams = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbx_varitionItem = new System.Windows.Forms.ComboBox();
            this.cbx_useVariaResult = new System.Windows.Forms.CheckBox();
            this.nud_zoomSize = new System.Windows.Forms.NumericUpDown();
            this.cbx_useZoom = new System.Windows.Forms.CheckBox();
            this.cbx_use = new System.Windows.Forms.CheckBox();
            this.ppgt_inspectParam = new System.Windows.Forms.PropertyGrid();
            this.btn_selectModel = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_zoomSize)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Controls.Add(this.splitContainer1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.ppgt_inspectParam, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.btn_selectModel, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1345, 793);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(2, 52);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(2);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.gbx_thresholdParams);
            this.splitContainer1.Size = new System.Drawing.Size(1072, 739);
            this.splitContainer1.SplitterDistance = 529;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 0;
            // 
            // gbx_thresholdParams
            // 
            this.gbx_thresholdParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_thresholdParams.Location = new System.Drawing.Point(0, 0);
            this.gbx_thresholdParams.Name = "gbx_thresholdParams";
            this.gbx_thresholdParams.Size = new System.Drawing.Size(1072, 529);
            this.gbx_thresholdParams.TabIndex = 1;
            this.gbx_thresholdParams.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbx_varitionItem);
            this.panel1.Controls.Add(this.cbx_useVariaResult);
            this.panel1.Controls.Add(this.nud_zoomSize);
            this.panel1.Controls.Add(this.cbx_useZoom);
            this.panel1.Controls.Add(this.cbx_use);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1070, 44);
            this.panel1.TabIndex = 0;
            // 
            // cbx_varitionItem
            // 
            this.cbx_varitionItem.FormattingEnabled = true;
            this.cbx_varitionItem.Location = new System.Drawing.Point(197, 13);
            this.cbx_varitionItem.Name = "cbx_varitionItem";
            this.cbx_varitionItem.Size = new System.Drawing.Size(121, 20);
            this.cbx_varitionItem.TabIndex = 17;
            // 
            // cbx_useVariaResult
            // 
            this.cbx_useVariaResult.AutoSize = true;
            this.cbx_useVariaResult.Dock = System.Windows.Forms.DockStyle.Left;
            this.cbx_useVariaResult.Font = new System.Drawing.Font("宋体", 10F);
            this.cbx_useVariaResult.Location = new System.Drawing.Point(54, 0);
            this.cbx_useVariaResult.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_useVariaResult.Name = "cbx_useVariaResult";
            this.cbx_useVariaResult.Size = new System.Drawing.Size(138, 44);
            this.cbx_useVariaResult.TabIndex = 16;
            this.cbx_useVariaResult.Text = "使用差异对比结果";
            this.cbx_useVariaResult.UseVisualStyleBackColor = true;
            // 
            // nud_zoomSize
            // 
            this.nud_zoomSize.Location = new System.Drawing.Point(387, 14);
            this.nud_zoomSize.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nud_zoomSize.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            -2147483648});
            this.nud_zoomSize.Name = "nud_zoomSize";
            this.nud_zoomSize.Size = new System.Drawing.Size(46, 21);
            this.nud_zoomSize.TabIndex = 11;
            // 
            // cbx_useZoom
            // 
            this.cbx_useZoom.AutoSize = true;
            this.cbx_useZoom.Location = new System.Drawing.Point(333, 15);
            this.cbx_useZoom.Name = "cbx_useZoom";
            this.cbx_useZoom.Size = new System.Drawing.Size(48, 16);
            this.cbx_useZoom.TabIndex = 10;
            this.cbx_useZoom.Text = "缩放";
            this.cbx_useZoom.UseVisualStyleBackColor = true;
            // 
            // cbx_use
            // 
            this.cbx_use.AutoSize = true;
            this.cbx_use.Dock = System.Windows.Forms.DockStyle.Left;
            this.cbx_use.Font = new System.Drawing.Font("宋体", 10F);
            this.cbx_use.Location = new System.Drawing.Point(0, 0);
            this.cbx_use.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_use.Name = "cbx_use";
            this.cbx_use.Size = new System.Drawing.Size(54, 44);
            this.cbx_use.TabIndex = 9;
            this.cbx_use.Text = "启用";
            this.cbx_use.UseVisualStyleBackColor = true;
            // 
            // ppgt_inspectParam
            // 
            this.ppgt_inspectParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_inspectParam.Location = new System.Drawing.Point(1079, 53);
            this.ppgt_inspectParam.Name = "ppgt_inspectParam";
            this.ppgt_inspectParam.Size = new System.Drawing.Size(263, 737);
            this.ppgt_inspectParam.TabIndex = 2;
            // 
            // btn_selectModel
            // 
            this.btn_selectModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_selectModel.Location = new System.Drawing.Point(1079, 3);
            this.btn_selectModel.Name = "btn_selectModel";
            this.btn_selectModel.Size = new System.Drawing.Size(263, 44);
            this.btn_selectModel.TabIndex = 3;
            this.btn_selectModel.Text = "选择模型";
            this.btn_selectModel.UseVisualStyleBackColor = true;
            this.btn_selectModel.Click += new System.EventHandler(this.btn_selectModel_Click);
            // 
            // FormDeepDefectCheckMethParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormDeepDefectCheckMethParam";
            this.Size = new System.Drawing.Size(1345, 793);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_zoomSize)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox gbx_thresholdParams;
        private System.Windows.Forms.CheckBox cbx_use;
        private System.Windows.Forms.NumericUpDown nud_zoomSize;
        private System.Windows.Forms.CheckBox cbx_useZoom;
        private System.Windows.Forms.PropertyGrid ppgt_inspectParam;
        private System.Windows.Forms.Button btn_selectModel;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ComboBox cbx_varitionItem;
        private System.Windows.Forms.CheckBox cbx_useVariaResult;
    }
}
