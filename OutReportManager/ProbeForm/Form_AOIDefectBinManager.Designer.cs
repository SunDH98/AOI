namespace OutReportManager.ProbeForm
{
    partial class Form_AOIDefectBinManager
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dtgv_list = new System.Windows.Forms.DataGridView();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lbl_binValue = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbx_aoiDefectItems = new System.Windows.Forms.ComboBox();
            this.btn_del = new System.Windows.Forms.Button();
            this.btn_add = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_list)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtgv_list
            // 
            this.dtgv_list.AllowUserToAddRows = false;
            this.dtgv_list.AllowUserToDeleteRows = false;
            this.dtgv_list.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_list.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_list.Location = new System.Drawing.Point(0, 0);
            this.dtgv_list.Name = "dtgv_list";
            this.dtgv_list.RowHeadersWidth = 51;
            this.dtgv_list.RowTemplate.Height = 27;
            this.dtgv_list.Size = new System.Drawing.Size(997, 421);
            this.dtgv_list.TabIndex = 0;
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
            this.splitContainer1.Panel1.Controls.Add(this.lbl_binValue);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_aoiDefectItems);
            this.splitContainer1.Panel1.Controls.Add(this.btn_del);
            this.splitContainer1.Panel1.Controls.Add(this.btn_add);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dtgv_list);
            this.splitContainer1.Size = new System.Drawing.Size(997, 485);
            this.splitContainer1.SplitterDistance = 60;
            this.splitContainer1.TabIndex = 1;
            // 
            // lbl_binValue
            // 
            this.lbl_binValue.AutoSize = true;
            this.lbl_binValue.Location = new System.Drawing.Point(462, 33);
            this.lbl_binValue.Name = "lbl_binValue";
            this.lbl_binValue.Size = new System.Drawing.Size(39, 15);
            this.lbl_binValue.TabIndex = 5;
            this.lbl_binValue.Text = "null";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(417, 33);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "Bin:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 15);
            this.label1.TabIndex = 3;
            this.label1.Text = "AOI方法名:";
            // 
            // cbx_aoiDefectItems
            // 
            this.cbx_aoiDefectItems.FormattingEnabled = true;
            this.cbx_aoiDefectItems.Location = new System.Drawing.Point(12, 30);
            this.cbx_aoiDefectItems.Name = "cbx_aoiDefectItems";
            this.cbx_aoiDefectItems.Size = new System.Drawing.Size(399, 23);
            this.cbx_aoiDefectItems.TabIndex = 2;
            this.cbx_aoiDefectItems.SelectedIndexChanged += new System.EventHandler(this.cbx_aoiDefectItems_SelectedIndexChanged);
            // 
            // btn_del
            // 
            this.btn_del.Location = new System.Drawing.Point(919, 13);
            this.btn_del.Name = "btn_del";
            this.btn_del.Size = new System.Drawing.Size(75, 40);
            this.btn_del.TabIndex = 1;
            this.btn_del.Text = "删除";
            this.btn_del.UseVisualStyleBackColor = true;
            this.btn_del.Click += new System.EventHandler(this.btn_del_Click);
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(820, 13);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(75, 40);
            this.btn_add.TabIndex = 0;
            this.btn_add.Text = "添加";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // Form_AOIDefectBinManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(997, 485);
            this.Controls.Add(this.splitContainer1);
            this.Name = "Form_AOIDefectBinManager";
            this.Text = "Form_AOIDefectBinManager";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_AOIDefectBinManager_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_list)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgv_list;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btn_del;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbx_aoiDefectItems;
        private System.Windows.Forms.Label lbl_binValue;
        private System.Windows.Forms.Label label2;
    }
}