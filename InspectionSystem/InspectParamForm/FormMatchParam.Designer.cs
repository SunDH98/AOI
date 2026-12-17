
namespace InspectionSystem
{
    partial class FormMatchParam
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
            this.btn_saveParam = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tbc_matchParam = new System.Windows.Forms.TabControl();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_saveParam
            // 
            this.btn_saveParam.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_saveParam.Location = new System.Drawing.Point(0, 696);
            this.btn_saveParam.Name = "btn_saveParam";
            this.btn_saveParam.Size = new System.Drawing.Size(129, 76);
            this.btn_saveParam.TabIndex = 3;
            this.btn_saveParam.Text = "保存";
            this.btn_saveParam.UseVisualStyleBackColor = true;
            this.btn_saveParam.Click += new System.EventHandler(this.btn_saveParam_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.btn_saveParam);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tbc_matchParam);
            this.splitContainer1.Size = new System.Drawing.Size(1613, 772);
            this.splitContainer1.SplitterDistance = 129;
            this.splitContainer1.SplitterWidth = 6;
            this.splitContainer1.TabIndex = 5;
            // 
            // tbc_matchParam
            // 
            this.tbc_matchParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_matchParam.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tbc_matchParam.Location = new System.Drawing.Point(0, 0);
            this.tbc_matchParam.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbc_matchParam.Name = "tbc_matchParam";
            this.tbc_matchParam.SelectedIndex = 0;
            this.tbc_matchParam.Size = new System.Drawing.Size(1478, 772);
            this.tbc_matchParam.TabIndex = 0;
            this.tbc_matchParam.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tbc_matchParam_DrawItem);
            // 
            // FormMatchParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1613, 772);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormMatchParam";
            this.Text = "FormMatchParam";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMatchParam_FormClosing);
            this.Load += new System.EventHandler(this.FormMatchParam_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_saveParam;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TabControl tbc_matchParam;
    }
}