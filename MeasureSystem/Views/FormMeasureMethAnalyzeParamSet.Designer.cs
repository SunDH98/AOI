namespace MeasureSystem.Views
{
    partial class FormMeasureMethAnalyzeParamSet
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
            this.btn_color = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtgv_analyzeSet = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.dtgv_unionAnalyzeItems = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbx_ItemAnalyzeType = new System.Windows.Forms.ComboBox();
            this.btn_delUnionItem = new System.Windows.Forms.Button();
            this.btn_addUnionItem = new System.Windows.Forms.Button();
            this.gbx_MethType = new System.Windows.Forms.GroupBox();
            this.pnl_analyzeType = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_analyzeSet)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_unionAnalyzeItems)).BeginInit();
            this.panel1.SuspendLayout();
            this.gbx_MethType.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.btn_color, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.pnl_analyzeType, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 22);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(996, 1142);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btn_color
            // 
            this.btn_color.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_color.Location = new System.Drawing.Point(3, 1115);
            this.btn_color.Name = "btn_color";
            this.btn_color.Size = new System.Drawing.Size(990, 24);
            this.btn_color.TabIndex = 1;
            this.btn_color.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtgv_analyzeSet);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(990, 530);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "单项卡控";
            // 
            // dtgv_analyzeSet
            // 
            this.dtgv_analyzeSet.AllowUserToAddRows = false;
            this.dtgv_analyzeSet.AllowUserToDeleteRows = false;
            this.dtgv_analyzeSet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_analyzeSet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_analyzeSet.Location = new System.Drawing.Point(3, 22);
            this.dtgv_analyzeSet.Name = "dtgv_analyzeSet";
            this.dtgv_analyzeSet.RowTemplate.Height = 23;
            this.dtgv_analyzeSet.Size = new System.Drawing.Size(984, 505);
            this.dtgv_analyzeSet.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel2);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(3, 539);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(990, 530);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "联合卡控";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.dtgv_unionAnalyzeItems, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 22);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(984, 505);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // dtgv_unionAnalyzeItems
            // 
            this.dtgv_unionAnalyzeItems.AllowUserToAddRows = false;
            this.dtgv_unionAnalyzeItems.AllowUserToDeleteRows = false;
            this.dtgv_unionAnalyzeItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_unionAnalyzeItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_unionAnalyzeItems.Location = new System.Drawing.Point(3, 3);
            this.dtgv_unionAnalyzeItems.Name = "dtgv_unionAnalyzeItems";
            this.dtgv_unionAnalyzeItems.RowTemplate.Height = 23;
            this.dtgv_unionAnalyzeItems.Size = new System.Drawing.Size(978, 439);
            this.dtgv_unionAnalyzeItems.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbx_ItemAnalyzeType);
            this.panel1.Controls.Add(this.btn_delUnionItem);
            this.panel1.Controls.Add(this.btn_addUnionItem);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 448);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(978, 54);
            this.panel1.TabIndex = 2;
            // 
            // cbx_ItemAnalyzeType
            // 
            this.cbx_ItemAnalyzeType.Font = new System.Drawing.Font("宋体", 15F);
            this.cbx_ItemAnalyzeType.FormattingEnabled = true;
            this.cbx_ItemAnalyzeType.Location = new System.Drawing.Point(149, 11);
            this.cbx_ItemAnalyzeType.Name = "cbx_ItemAnalyzeType";
            this.cbx_ItemAnalyzeType.Size = new System.Drawing.Size(246, 28);
            this.cbx_ItemAnalyzeType.TabIndex = 4;
            // 
            // btn_delUnionItem
            // 
            this.btn_delUnionItem.Location = new System.Drawing.Point(424, 8);
            this.btn_delUnionItem.Name = "btn_delUnionItem";
            this.btn_delUnionItem.Size = new System.Drawing.Size(130, 38);
            this.btn_delUnionItem.TabIndex = 3;
            this.btn_delUnionItem.Text = "删除卡控项";
            this.btn_delUnionItem.UseVisualStyleBackColor = true;
            this.btn_delUnionItem.Click += new System.EventHandler(this.btn_delUnionItem_Click);
            // 
            // btn_addUnionItem
            // 
            this.btn_addUnionItem.Location = new System.Drawing.Point(13, 8);
            this.btn_addUnionItem.Name = "btn_addUnionItem";
            this.btn_addUnionItem.Size = new System.Drawing.Size(130, 38);
            this.btn_addUnionItem.TabIndex = 2;
            this.btn_addUnionItem.Text = "添加联合卡控项";
            this.btn_addUnionItem.UseVisualStyleBackColor = true;
            this.btn_addUnionItem.Click += new System.EventHandler(this.btn_addUnionItem_Click);
            // 
            // gbx_MethType
            // 
            this.gbx_MethType.Controls.Add(this.tableLayoutPanel1);
            this.gbx_MethType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_MethType.Font = new System.Drawing.Font("宋体", 12F);
            this.gbx_MethType.Location = new System.Drawing.Point(0, 0);
            this.gbx_MethType.Name = "gbx_MethType";
            this.gbx_MethType.Size = new System.Drawing.Size(1002, 1167);
            this.gbx_MethType.TabIndex = 1;
            this.gbx_MethType.TabStop = false;
            // 
            // pnl_analyzeType
            // 
            this.pnl_analyzeType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_analyzeType.Location = new System.Drawing.Point(3, 1075);
            this.pnl_analyzeType.Name = "pnl_analyzeType";
            this.pnl_analyzeType.Size = new System.Drawing.Size(990, 34);
            this.pnl_analyzeType.TabIndex = 2;
            // 
            // FormMethAnalyzeParamSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.gbx_MethType);
            this.Name = "FormMethAnalyzeParamSet";
            this.Size = new System.Drawing.Size(1002, 1167);
            this.Load += new System.EventHandler(this.FormMethAnalyzeParamSet_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_analyzeSet)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_unionAnalyzeItems)).EndInit();
            this.panel1.ResumeLayout(false);
            this.gbx_MethType.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dtgv_analyzeSet;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.DataGridView dtgv_unionAnalyzeItems;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_delUnionItem;
        private System.Windows.Forms.Button btn_addUnionItem;
        private System.Windows.Forms.ComboBox cbx_ItemAnalyzeType;
        private System.Windows.Forms.GroupBox gbx_MethType;
        private System.Windows.Forms.Button btn_color;
        private System.Windows.Forms.Panel pnl_analyzeType;
    }
}
