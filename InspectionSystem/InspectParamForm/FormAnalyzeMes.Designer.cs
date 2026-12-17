namespace InspectionSystem
{
    partial class FormAnalyzeMes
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
            this.cbx_judgeAndOrType = new System.Windows.Forms.ComboBox();
            this.txt_classFlag = new System.Windows.Forms.TextBox();
            this.cbx_analyzeType = new System.Windows.Forms.ComboBox();
            this.txt_describe = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41.36622F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.70968F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 139F));
            this.tableLayoutPanel1.Controls.Add(this.cbx_judgeAndOrType, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.txt_classFlag, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.cbx_analyzeType, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.txt_describe, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(796, 35);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // cbx_judgeAndOrType
            // 
            this.cbx_judgeAndOrType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbx_judgeAndOrType.FormattingEnabled = true;
            this.cbx_judgeAndOrType.Location = new System.Drawing.Point(660, 4);
            this.cbx_judgeAndOrType.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbx_judgeAndOrType.Name = "cbx_judgeAndOrType";
            this.cbx_judgeAndOrType.Size = new System.Drawing.Size(132, 23);
            this.cbx_judgeAndOrType.TabIndex = 3;
            // 
            // txt_classFlag
            // 
            this.txt_classFlag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_classFlag.Location = new System.Drawing.Point(4, 4);
            this.txt_classFlag.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_classFlag.Name = "txt_classFlag";
            this.txt_classFlag.Size = new System.Drawing.Size(123, 25);
            this.txt_classFlag.TabIndex = 2;
            // 
            // cbx_analyzeType
            // 
            this.cbx_analyzeType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbx_analyzeType.FormattingEnabled = true;
            this.cbx_analyzeType.Location = new System.Drawing.Point(406, 4);
            this.cbx_analyzeType.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbx_analyzeType.Name = "cbx_analyzeType";
            this.cbx_analyzeType.Size = new System.Drawing.Size(246, 23);
            this.cbx_analyzeType.TabIndex = 1;
            // 
            // txt_describe
            // 
            this.txt_describe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_describe.Location = new System.Drawing.Point(135, 4);
            this.txt_describe.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txt_describe.Name = "txt_describe";
            this.txt_describe.Size = new System.Drawing.Size(263, 25);
            this.txt_describe.TabIndex = 0;
            // 
            // FormAnalyzeMes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormAnalyzeMes";
            this.Size = new System.Drawing.Size(796, 35);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox txt_describe;
        private System.Windows.Forms.ComboBox cbx_analyzeType;
        private System.Windows.Forms.TextBox txt_classFlag;
        private System.Windows.Forms.ComboBox cbx_judgeAndOrType;
    }
}
