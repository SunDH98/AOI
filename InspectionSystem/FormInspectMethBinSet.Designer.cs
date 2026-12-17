namespace InspectionSystem
{
    partial class FormInspectMethBinSet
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
            this.dtgv_MethBinSet = new System.Windows.Forms.DataGridView();
            this.col_methType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_methBin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_MethBinSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgv_MethBinSet
            // 
            this.dtgv_MethBinSet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_MethBinSet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_methType,
            this.col_methBin});
            this.dtgv_MethBinSet.Dock = System.Windows.Forms.DockStyle.Left;
            this.dtgv_MethBinSet.Location = new System.Drawing.Point(0, 0);
            this.dtgv_MethBinSet.Name = "dtgv_MethBinSet";
            this.dtgv_MethBinSet.RowTemplate.Height = 23;
            this.dtgv_MethBinSet.Size = new System.Drawing.Size(553, 678);
            this.dtgv_MethBinSet.TabIndex = 0;
            this.dtgv_MethBinSet.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_MethBinSet_CellEndEdit);
            this.dtgv_MethBinSet.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_MethBinSet_CellEnter);
            // 
            // col_methType
            // 
            this.col_methType.HeaderText = "方法名";
            this.col_methType.Name = "col_methType";
            this.col_methType.ReadOnly = true;
            this.col_methType.Width = 300;
            // 
            // col_methBin
            // 
            this.col_methBin.HeaderText = "瑕疵Bin";
            this.col_methBin.Name = "col_methBin";
            // 
            // FormInspectMethBinSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(737, 678);
            this.Controls.Add(this.dtgv_MethBinSet);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormInspectMethBinSet";
            this.Text = "FormInspectMethBinSet";
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_MethBinSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgv_MethBinSet;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_methType;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_methBin;
    }
}