namespace OPTC
{
    partial class ModuleTrig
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
            this.dataGridView_Data = new System.Windows.Forms.DataGridView();
            this.button_DEL = new System.Windows.Forms.Button();
            this.button_ADD = new System.Windows.Forms.Button();
            this.button_Save = new System.Windows.Forms.Button();
            this.button_Read = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Data)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dataGridView_Data);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.button_DEL);
            this.splitContainer1.Panel2.Controls.Add(this.button_ADD);
            this.splitContainer1.Panel2.Controls.Add(this.button_Save);
            this.splitContainer1.Panel2.Controls.Add(this.button_Read);
            this.splitContainer1.Size = new System.Drawing.Size(761, 465);
            this.splitContainer1.SplitterDistance = 419;
            this.splitContainer1.TabIndex = 0;
            // 
            // dataGridView_Data
            // 
            this.dataGridView_Data.AllowUserToAddRows = false;
            this.dataGridView_Data.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Data.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_Data.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_Data.Name = "dataGridView_Data";
            this.dataGridView_Data.RowTemplate.Height = 23;
            this.dataGridView_Data.Size = new System.Drawing.Size(761, 419);
            this.dataGridView_Data.TabIndex = 0;
            this.dataGridView_Data.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dataGridView_Data_CellValidating);
            this.dataGridView_Data.RowStateChanged += new System.Windows.Forms.DataGridViewRowStateChangedEventHandler(this.dataGridView_Data_RowStateChanged);
            this.dataGridView_Data.Resize += new System.EventHandler(this.dataGridView_Data_Resize);
            // 
            // button_DEL
            // 
            this.button_DEL.Location = new System.Drawing.Point(202, 10);
            this.button_DEL.Name = "button_DEL";
            this.button_DEL.Size = new System.Drawing.Size(40, 23);
            this.button_DEL.TabIndex = 3;
            this.button_DEL.Text = "-";
            this.button_DEL.UseVisualStyleBackColor = true;
            this.button_DEL.Click += new System.EventHandler(this.button_DEL_Click);
            // 
            // button_ADD
            // 
            this.button_ADD.Location = new System.Drawing.Point(156, 10);
            this.button_ADD.Name = "button_ADD";
            this.button_ADD.Size = new System.Drawing.Size(40, 23);
            this.button_ADD.TabIndex = 2;
            this.button_ADD.Text = "+";
            this.button_ADD.UseVisualStyleBackColor = true;
            this.button_ADD.Click += new System.EventHandler(this.button_ADD_Click);
            // 
            // button_Save
            // 
            this.button_Save.Location = new System.Drawing.Point(75, 10);
            this.button_Save.Name = "button_Save";
            this.button_Save.Size = new System.Drawing.Size(60, 23);
            this.button_Save.TabIndex = 1;
            this.button_Save.Text = "写入";
            this.button_Save.UseVisualStyleBackColor = true;
            this.button_Save.Click += new System.EventHandler(this.button_Save_Click);
            // 
            // button_Read
            // 
            this.button_Read.Location = new System.Drawing.Point(9, 10);
            this.button_Read.Name = "button_Read";
            this.button_Read.Size = new System.Drawing.Size(60, 23);
            this.button_Read.TabIndex = 0;
            this.button_Read.Text = "读取";
            this.button_Read.UseVisualStyleBackColor = true;
            this.button_Read.Click += new System.EventHandler(this.button_Read_Click);
            // 
            // ModuleTrig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "ModuleTrig";
            this.Size = new System.Drawing.Size(761, 465);
            this.Load += new System.EventHandler(this.ModuleTrig_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Data)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dataGridView_Data;
        private System.Windows.Forms.Button button_DEL;
        private System.Windows.Forms.Button button_ADD;
        private System.Windows.Forms.Button button_Save;
        private System.Windows.Forms.Button button_Read;
    }
}
