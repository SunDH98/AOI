namespace OutReportManager
{
    partial class FormStatisticControl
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.button_Del = new System.Windows.Forms.Button();
            this.button_Add = new System.Windows.Forms.Button();
            this.dataGridView_StatisticData = new System.Windows.Forms.DataGridView();
            this.Column_IsUse = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_StatisticData)).BeginInit();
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
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dataGridView_StatisticData);
            this.splitContainer1.Size = new System.Drawing.Size(396, 243);
            this.splitContainer1.SplitterDistance = 52;
            this.splitContainer1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button_Del);
            this.panel1.Controls.Add(this.button_Add);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(396, 52);
            this.panel1.TabIndex = 0;
            // 
            // button_Del
            // 
            this.button_Del.Location = new System.Drawing.Point(130, 11);
            this.button_Del.Name = "button_Del";
            this.button_Del.Size = new System.Drawing.Size(100, 38);
            this.button_Del.TabIndex = 1;
            this.button_Del.Text = "删除";
            this.button_Del.UseVisualStyleBackColor = true;
            this.button_Del.Click += new System.EventHandler(this.Button_Del_Click);
            // 
            // button_Add
            // 
            this.button_Add.Location = new System.Drawing.Point(24, 11);
            this.button_Add.Name = "button_Add";
            this.button_Add.Size = new System.Drawing.Size(100, 38);
            this.button_Add.TabIndex = 0;
            this.button_Add.Text = "添加";
            this.button_Add.UseVisualStyleBackColor = true;
            this.button_Add.Click += new System.EventHandler(this.Button_Add_Click);
            // 
            // dataGridView_StatisticData
            // 
            this.dataGridView_StatisticData.AllowUserToAddRows = false;
            this.dataGridView_StatisticData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_StatisticData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column_IsUse});
            this.dataGridView_StatisticData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_StatisticData.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_StatisticData.Name = "dataGridView_StatisticData";
            this.dataGridView_StatisticData.RowTemplate.Height = 23;
            this.dataGridView_StatisticData.Size = new System.Drawing.Size(396, 187);
            this.dataGridView_StatisticData.TabIndex = 0;
            // 
            // Column_IsUse
            // 
            this.Column_IsUse.DataPropertyName = "IsUse";
            this.Column_IsUse.HeaderText = "选中";
            this.Column_IsUse.Name = "Column_IsUse";
            this.Column_IsUse.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column_IsUse.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // FormStatisticControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormStatisticControl";
            this.Size = new System.Drawing.Size(396, 243);
            this.Load += new System.EventHandler(this.FormStatisticControl_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormStatisticControl_Paint);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_StatisticData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button_Del;
        private System.Windows.Forms.Button button_Add;
        private System.Windows.Forms.DataGridView dataGridView_StatisticData;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column_IsUse;
    }
}
