
namespace OutReportManager
{
    partial class FormYeildControl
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
            this.btn_delYeildControl = new System.Windows.Forms.Button();
            this.btn_addYeildControl = new System.Windows.Forms.Button();
            this.dtgv_OKRate = new System.Windows.Forms.DataGridView();
            this.isUsed = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.yeildControlMin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.yeildControlMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_OKRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_delYeildControl
            // 
            this.btn_delYeildControl.Location = new System.Drawing.Point(100, 7);
            this.btn_delYeildControl.Name = "btn_delYeildControl";
            this.btn_delYeildControl.Size = new System.Drawing.Size(113, 29);
            this.btn_delYeildControl.TabIndex = 2;
            this.btn_delYeildControl.Text = "删除卡控项";
            this.btn_delYeildControl.UseVisualStyleBackColor = true;
            this.btn_delYeildControl.Click += new System.EventHandler(this.btn_delYeildControl_Click);
            // 
            // btn_addYeildControl
            // 
            this.btn_addYeildControl.Location = new System.Drawing.Point(3, 7);
            this.btn_addYeildControl.Name = "btn_addYeildControl";
            this.btn_addYeildControl.Size = new System.Drawing.Size(91, 29);
            this.btn_addYeildControl.TabIndex = 1;
            this.btn_addYeildControl.Text = "添加卡控项";
            this.btn_addYeildControl.UseVisualStyleBackColor = true;
            this.btn_addYeildControl.Click += new System.EventHandler(this.btn_addYeildControl_Click);
            // 
            // dtgv_OKRate
            // 
            this.dtgv_OKRate.AllowUserToAddRows = false;
            this.dtgv_OKRate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_OKRate.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.isUsed,
            this.yeildControlMin,
            this.yeildControlMax});
            this.dtgv_OKRate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_OKRate.Location = new System.Drawing.Point(0, 0);
            this.dtgv_OKRate.Name = "dtgv_OKRate";
            this.dtgv_OKRate.RowHeadersWidth = 51;
            this.dtgv_OKRate.RowTemplate.Height = 23;
            this.dtgv_OKRate.Size = new System.Drawing.Size(408, 232);
            this.dtgv_OKRate.TabIndex = 0;
            // 
            // isUsed
            // 
            this.isUsed.DataPropertyName = "isUsed";
            this.isUsed.HeaderText = "启用";
            this.isUsed.MinimumWidth = 6;
            this.isUsed.Name = "isUsed";
            this.isUsed.Width = 50;
            // 
            // yeildControlMin
            // 
            this.yeildControlMin.DataPropertyName = "ValueMin";
            this.yeildControlMin.HeaderText = "Min";
            this.yeildControlMin.MinimumWidth = 6;
            this.yeildControlMin.Name = "yeildControlMin";
            this.yeildControlMin.Width = 50;
            // 
            // yeildControlMax
            // 
            this.yeildControlMax.DataPropertyName = "ValueMax";
            this.yeildControlMax.HeaderText = "Max";
            this.yeildControlMax.MinimumWidth = 6;
            this.yeildControlMax.Name = "yeildControlMax";
            this.yeildControlMax.Width = 50;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.btn_addYeildControl);
            this.splitContainer1.Panel1.Controls.Add(this.btn_delYeildControl);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dtgv_OKRate);
            this.splitContainer1.Size = new System.Drawing.Size(408, 278);
            this.splitContainer1.SplitterDistance = 42;
            this.splitContainer1.TabIndex = 3;
            // 
            // FormYeildControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(408, 278);
            this.Controls.Add(this.splitContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormYeildControl";
            this.Text = "FormYeildControl";
            this.Load += new System.EventHandler(this.FormYeildControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_OKRate)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_delYeildControl;
        private System.Windows.Forms.Button btn_addYeildControl;
        private System.Windows.Forms.DataGridView dtgv_OKRate;
        private System.Windows.Forms.DataGridViewCheckBoxColumn isUsed;
        private System.Windows.Forms.DataGridViewTextBoxColumn yeildControlMin;
        private System.Windows.Forms.DataGridViewTextBoxColumn yeildControlMax;
        private System.Windows.Forms.SplitContainer splitContainer1;
    }
}