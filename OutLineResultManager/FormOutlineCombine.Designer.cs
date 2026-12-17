namespace OutLineResultManager
{
    partial class FormOutlineCombine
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
            this.tbc_combines = new System.Windows.Forms.TabControl();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btn_configCombineCheckParam = new System.Windows.Forms.Button();
            this.btn_combine = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbc_combines
            // 
            this.tbc_combines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_combines.Location = new System.Drawing.Point(0, 0);
            this.tbc_combines.Margin = new System.Windows.Forms.Padding(4);
            this.tbc_combines.Name = "tbc_combines";
            this.tbc_combines.SelectedIndex = 0;
            this.tbc_combines.Size = new System.Drawing.Size(2346, 1175);
            this.tbc_combines.TabIndex = 0;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tbc_combines);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.btn_configCombineCheckParam);
            this.splitContainer1.Panel2.Controls.Add(this.btn_combine);
            this.splitContainer1.Size = new System.Drawing.Size(2485, 1175);
            this.splitContainer1.SplitterDistance = 2346;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 1;
            // 
            // btn_configCombineCheckParam
            // 
            this.btn_configCombineCheckParam.BackColor = System.Drawing.Color.Lavender;
            this.btn_configCombineCheckParam.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_configCombineCheckParam.Location = new System.Drawing.Point(0, 1059);
            this.btn_configCombineCheckParam.Margin = new System.Windows.Forms.Padding(4);
            this.btn_configCombineCheckParam.Name = "btn_configCombineCheckParam";
            this.btn_configCombineCheckParam.Size = new System.Drawing.Size(134, 58);
            this.btn_configCombineCheckParam.TabIndex = 5;
            this.btn_configCombineCheckParam.Text = "合档自检参数";
            this.btn_configCombineCheckParam.UseVisualStyleBackColor = false;
            this.btn_configCombineCheckParam.Click += new System.EventHandler(this.btn_configCombineCheckParam_Click);
            // 
            // btn_combine
            // 
            this.btn_combine.BackColor = System.Drawing.Color.IndianRed;
            this.btn_combine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_combine.Location = new System.Drawing.Point(0, 1117);
            this.btn_combine.Margin = new System.Windows.Forms.Padding(4);
            this.btn_combine.Name = "btn_combine";
            this.btn_combine.Size = new System.Drawing.Size(134, 58);
            this.btn_combine.TabIndex = 4;
            this.btn_combine.Text = "开始合档";
            this.btn_combine.UseVisualStyleBackColor = false;
            this.btn_combine.Click += new System.EventHandler(this.btn_combine_Click);
            // 
            // FormOutlineCombine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2485, 1175);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormOutlineCombine";
            this.Text = "FormOutlineCombine";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormOutlineCombine_FormClosing);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbc_combines;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btn_combine;
        private System.Windows.Forms.Button btn_configCombineCheckParam;
    }
}