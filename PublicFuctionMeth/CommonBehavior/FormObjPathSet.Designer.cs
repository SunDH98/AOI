namespace PublicFuctionMeth.CommonBehavior
{
    partial class FormObjPathSet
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
            System.Windows.Forms.GroupBox gbx_name;
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            gbx_name = new System.Windows.Forms.GroupBox();
            gbx_name.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbx_name
            // 
            gbx_name.Controls.Add(this.tableLayoutPanel1);
            gbx_name.Dock = System.Windows.Forms.DockStyle.Fill;
            gbx_name.Location = new System.Drawing.Point(0, 0);
            gbx_name.Name = "gbx_name";
            gbx_name.Size = new System.Drawing.Size(929, 672);
            gbx_name.TabIndex = 0;
            gbx_name.TabStop = false;
            gbx_name.Text = "name";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 17);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(923, 652);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // FormObjPathSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(gbx_name);
            this.Name = "FormObjPathSet";
            this.Size = new System.Drawing.Size(929, 672);
            gbx_name.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
