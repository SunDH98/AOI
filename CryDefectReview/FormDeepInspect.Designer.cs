namespace CryDefectReview
{
    partial class FormDeepInspect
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
            this.pgb_reviewProcess = new System.Windows.Forms.ProgressBar();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.nud_confidence = new System.Windows.Forms.NumericUpDown();
            this.cbx_judgeConfidence = new System.Windows.Forms.CheckBox();
            this.btn_selectModel = new System.Windows.Forms.Button();
            this.txt_modelName = new System.Windows.Forms.TextBox();
            this.btn_deepJudge = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_confidence)).BeginInit();
            this.SuspendLayout();
            // 
            // pgb_reviewProcess
            // 
            this.pgb_reviewProcess.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pgb_reviewProcess.Location = new System.Drawing.Point(0, 0);
            this.pgb_reviewProcess.Name = "pgb_reviewProcess";
            this.pgb_reviewProcess.Size = new System.Drawing.Size(797, 61);
            this.pgb_reviewProcess.TabIndex = 0;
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
            this.splitContainer1.Panel1.Controls.Add(this.nud_confidence);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_judgeConfidence);
            this.splitContainer1.Panel1.Controls.Add(this.btn_selectModel);
            this.splitContainer1.Panel1.Controls.Add(this.txt_modelName);
            this.splitContainer1.Panel1.Controls.Add(this.btn_deepJudge);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.pgb_reviewProcess);
            this.splitContainer1.Size = new System.Drawing.Size(797, 127);
            this.splitContainer1.SplitterDistance = 62;
            this.splitContainer1.TabIndex = 1;
            // 
            // nud_confidence
            // 
            this.nud_confidence.DecimalPlaces = 2;
            this.nud_confidence.Location = new System.Drawing.Point(140, 30);
            this.nud_confidence.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_confidence.Name = "nud_confidence";
            this.nud_confidence.Size = new System.Drawing.Size(97, 21);
            this.nud_confidence.TabIndex = 7;
            this.nud_confidence.Value = new decimal(new int[] {
            8,
            0,
            0,
            65536});
            this.nud_confidence.ValueChanged += new System.EventHandler(this.nud_confidence_ValueChanged);
            // 
            // cbx_judgeConfidence
            // 
            this.cbx_judgeConfidence.AutoSize = true;
            this.cbx_judgeConfidence.Location = new System.Drawing.Point(140, 8);
            this.cbx_judgeConfidence.Name = "cbx_judgeConfidence";
            this.cbx_judgeConfidence.Size = new System.Drawing.Size(66, 16);
            this.cbx_judgeConfidence.TabIndex = 6;
            this.cbx_judgeConfidence.Text = "可信度:";
            this.cbx_judgeConfidence.UseVisualStyleBackColor = true;
            // 
            // btn_selectModel
            // 
            this.btn_selectModel.Location = new System.Drawing.Point(264, 5);
            this.btn_selectModel.Name = "btn_selectModel";
            this.btn_selectModel.Size = new System.Drawing.Size(66, 38);
            this.btn_selectModel.TabIndex = 3;
            this.btn_selectModel.Text = "选择模型";
            this.btn_selectModel.UseVisualStyleBackColor = true;
            this.btn_selectModel.Click += new System.EventHandler(this.btn_selectModel_Click);
            // 
            // txt_modelName
            // 
            this.txt_modelName.Location = new System.Drawing.Point(336, 15);
            this.txt_modelName.Name = "txt_modelName";
            this.txt_modelName.Size = new System.Drawing.Size(458, 21);
            this.txt_modelName.TabIndex = 4;
            // 
            // btn_deepJudge
            // 
            this.btn_deepJudge.Location = new System.Drawing.Point(3, 3);
            this.btn_deepJudge.Name = "btn_deepJudge";
            this.btn_deepJudge.Size = new System.Drawing.Size(131, 56);
            this.btn_deepJudge.TabIndex = 5;
            this.btn_deepJudge.Text = "进行复判";
            this.btn_deepJudge.UseVisualStyleBackColor = true;
            this.btn_deepJudge.Click += new System.EventHandler(this.btn_deepJudge_Click);
            // 
            // FormDeepInspect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(797, 127);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormDeepInspect";
            this.Text = "FormDeepInspect";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormDeepInspect_FormClosing);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_confidence)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ProgressBar pgb_reviewProcess;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btn_selectModel;
        private System.Windows.Forms.TextBox txt_modelName;
        private System.Windows.Forms.Button btn_deepJudge;
        private System.Windows.Forms.NumericUpDown nud_confidence;
        private System.Windows.Forms.CheckBox cbx_judgeConfidence;
    }
}