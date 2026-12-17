namespace CryDefectReview
{
    partial class FormDefectCateGoryManager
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
            this.dtgv_defectCategorys = new System.Windows.Forms.DataGridView();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_del = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.ppgt_param = new System.Windows.Forms.PropertyGrid();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_defectCategorys)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtgv_defectCategorys
            // 
            this.dtgv_defectCategorys.AllowUserToAddRows = false;
            this.dtgv_defectCategorys.AllowUserToDeleteRows = false;
            this.dtgv_defectCategorys.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_defectCategorys.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_defectCategorys.Location = new System.Drawing.Point(0, 0);
            this.dtgv_defectCategorys.Name = "dtgv_defectCategorys";
            this.dtgv_defectCategorys.RowTemplate.Height = 23;
            this.dtgv_defectCategorys.Size = new System.Drawing.Size(753, 413);
            this.dtgv_defectCategorys.TabIndex = 0;
            this.dtgv_defectCategorys.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dtgv_defectCategorys_CellBeginEdit);
            this.dtgv_defectCategorys.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_defectCategorys_CellContentClick);
            this.dtgv_defectCategorys.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dtgv_defectCategorys_CellPainting);
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(3, 26);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(94, 33);
            this.btn_add.TabIndex = 1;
            this.btn_add.Text = "添加";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_del
            // 
            this.btn_del.Location = new System.Drawing.Point(113, 26);
            this.btn_del.Name = "btn_del";
            this.btn_del.Size = new System.Drawing.Size(94, 33);
            this.btn_del.TabIndex = 2;
            this.btn_del.Text = "删除";
            this.btn_del.UseVisualStyleBackColor = true;
            this.btn_del.Click += new System.EventHandler(this.btn_del_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.ppgt_param);
            this.splitContainer1.Size = new System.Drawing.Size(992, 488);
            this.splitContainer1.SplitterDistance = 753;
            this.splitContainer1.TabIndex = 4;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.dtgv_defectCategorys);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.btn_add);
            this.splitContainer2.Panel2.Controls.Add(this.btn_del);
            this.splitContainer2.Size = new System.Drawing.Size(753, 488);
            this.splitContainer2.SplitterDistance = 413;
            this.splitContainer2.TabIndex = 3;
            // 
            // ppgt_param
            // 
            this.ppgt_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_param.Location = new System.Drawing.Point(0, 0);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.Size = new System.Drawing.Size(235, 488);
            this.ppgt_param.TabIndex = 0;
            // 
            // FormDefectCateGoryManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 488);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormDefectCateGoryManager";
            this.Text = "FormDefectCateGoryManager";
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_defectCategorys)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgv_defectCategorys;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_del;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.PropertyGrid ppgt_param;
    }
}