
namespace InspectionSystem.UI
{
    partial class FormThresholdParam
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_delCurLimitItem = new System.Windows.Forms.Button();
            this.btn_addNewLimit = new System.Windows.Forms.Button();
            this.txt_newLimitName = new System.Windows.Forms.TextBox();
            this.gbx_thresParam = new System.Windows.Forms.GroupBox();
            this.tbc_thresholdParam = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.gbx_thresParam.SuspendLayout();
            this.tbc_thresholdParam.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.splitContainer1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(792, 641);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "阈值检测参数";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(3, 20);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tableLayoutPanel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gbx_thresParam);
            this.splitContainer1.Size = new System.Drawing.Size(786, 619);
            this.splitContainer1.SplitterDistance = 25;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.27119F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 53.8983F));
            this.tableLayoutPanel1.Controls.Add(this.btn_delCurLimitItem, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_addNewLimit, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.txt_newLimitName, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(786, 25);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btn_delCurLimitItem
            // 
            this.btn_delCurLimitItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_delCurLimitItem.Location = new System.Drawing.Point(237, 2);
            this.btn_delCurLimitItem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_delCurLimitItem.Name = "btn_delCurLimitItem";
            this.btn_delCurLimitItem.Size = new System.Drawing.Size(121, 21);
            this.btn_delCurLimitItem.TabIndex = 19;
            this.btn_delCurLimitItem.Text = "删除当前卡控";
            this.btn_delCurLimitItem.UseVisualStyleBackColor = true;
            this.btn_delCurLimitItem.Click += new System.EventHandler(this.btn_delCurLimitItem_Click);
            // 
            // btn_addNewLimit
            // 
            this.btn_addNewLimit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_addNewLimit.Location = new System.Drawing.Point(3, 2);
            this.btn_addNewLimit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_addNewLimit.Name = "btn_addNewLimit";
            this.btn_addNewLimit.Size = new System.Drawing.Size(111, 21);
            this.btn_addNewLimit.TabIndex = 17;
            this.btn_addNewLimit.Text = "添加新卡控";
            this.btn_addNewLimit.UseVisualStyleBackColor = true;
            this.btn_addNewLimit.Click += new System.EventHandler(this.btn_addNewLimit_Click);
            // 
            // txt_newLimitName
            // 
            this.txt_newLimitName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_newLimitName.Location = new System.Drawing.Point(120, 2);
            this.txt_newLimitName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_newLimitName.Name = "txt_newLimitName";
            this.txt_newLimitName.Size = new System.Drawing.Size(111, 25);
            this.txt_newLimitName.TabIndex = 18;
            // 
            // gbx_thresParam
            // 
            this.gbx_thresParam.Controls.Add(this.tbc_thresholdParam);
            this.gbx_thresParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_thresParam.Location = new System.Drawing.Point(0, 0);
            this.gbx_thresParam.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbx_thresParam.Name = "gbx_thresParam";
            this.gbx_thresParam.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbx_thresParam.Size = new System.Drawing.Size(786, 589);
            this.gbx_thresParam.TabIndex = 20;
            this.gbx_thresParam.TabStop = false;
            this.gbx_thresParam.Text = "检测参数";
            // 
            // tbc_thresholdParam
            // 
            this.tbc_thresholdParam.Controls.Add(this.tabPage1);
            this.tbc_thresholdParam.Controls.Add(this.tabPage2);
            this.tbc_thresholdParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_thresholdParam.Location = new System.Drawing.Point(4, 22);
            this.tbc_thresholdParam.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbc_thresholdParam.Name = "tbc_thresholdParam";
            this.tbc_thresholdParam.SelectedIndex = 0;
            this.tbc_thresholdParam.Size = new System.Drawing.Size(778, 563);
            this.tbc_thresholdParam.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage1.Size = new System.Drawing.Size(770, 534);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage2.Size = new System.Drawing.Size(771, 529);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // FormThresholdParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormThresholdParam";
            this.Size = new System.Drawing.Size(792, 641);
            this.Load += new System.EventHandler(this.FormThresholdParam_Load);
            this.groupBox1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.gbx_thresParam.ResumeLayout(false);
            this.tbc_thresholdParam.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txt_newLimitName;
        private System.Windows.Forms.Button btn_addNewLimit;
        private System.Windows.Forms.Button btn_delCurLimitItem;
        private System.Windows.Forms.GroupBox gbx_thresParam;
        private System.Windows.Forms.TabControl tbc_thresholdParam;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
