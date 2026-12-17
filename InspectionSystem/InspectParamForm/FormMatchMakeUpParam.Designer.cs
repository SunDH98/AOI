
namespace InspectionSystem
{
    partial class FormMatchMakeUpParam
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
            this.label5 = new System.Windows.Forms.Label();
            this.nud_iteraCount = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nud_colAllowDiifRange = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nud_rowAllowDiifRange = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nud_dilaSize = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.nud_inspectNum = new System.Windows.Forms.NumericUpDown();
            this.ckb_isUse = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.nud_iteraCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_colAllowDiifRange)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_rowAllowDiifRange)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_dilaSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_inspectNum)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_saveParam
            // 
            this.btn_saveParam.Location = new System.Drawing.Point(77, 344);
            this.btn_saveParam.Name = "btn_saveParam";
            this.btn_saveParam.Size = new System.Drawing.Size(100, 38);
            this.btn_saveParam.TabIndex = 23;
            this.btn_saveParam.Text = "保存参数";
            this.btn_saveParam.UseVisualStyleBackColor = true;
            this.btn_saveParam.Click += new System.EventHandler(this.btn_saveParam_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 277);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 15);
            this.label5.TabIndex = 22;
            this.label5.Text = "迭代数目:";
            // 
            // nud_iteraCount
            // 
            this.nud_iteraCount.Location = new System.Drawing.Point(127, 275);
            this.nud_iteraCount.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nud_iteraCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_iteraCount.Name = "nud_iteraCount";
            this.nud_iteraCount.Size = new System.Drawing.Size(120, 25);
            this.nud_iteraCount.TabIndex = 21;
            this.nud_iteraCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 224);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 15);
            this.label4.TabIndex = 20;
            this.label4.Text = "列偏差允许值:";
            // 
            // nud_colAllowDiifRange
            // 
            this.nud_colAllowDiifRange.DecimalPlaces = 2;
            this.nud_colAllowDiifRange.Location = new System.Drawing.Point(127, 222);
            this.nud_colAllowDiifRange.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nud_colAllowDiifRange.Name = "nud_colAllowDiifRange";
            this.nud_colAllowDiifRange.Size = new System.Drawing.Size(120, 25);
            this.nud_colAllowDiifRange.TabIndex = 19;
            this.nud_colAllowDiifRange.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 173);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 15);
            this.label3.TabIndex = 18;
            this.label3.Text = "行偏差允许值:";
            // 
            // nud_rowAllowDiifRange
            // 
            this.nud_rowAllowDiifRange.DecimalPlaces = 2;
            this.nud_rowAllowDiifRange.Location = new System.Drawing.Point(127, 171);
            this.nud_rowAllowDiifRange.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nud_rowAllowDiifRange.Name = "nud_rowAllowDiifRange";
            this.nud_rowAllowDiifRange.Size = new System.Drawing.Size(120, 25);
            this.nud_rowAllowDiifRange.TabIndex = 17;
            this.nud_rowAllowDiifRange.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 120);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 15);
            this.label2.TabIndex = 16;
            this.label2.Text = "范围大小:";
            // 
            // nud_dilaSize
            // 
            this.nud_dilaSize.Location = new System.Drawing.Point(127, 118);
            this.nud_dilaSize.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nud_dilaSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_dilaSize.Name = "nud_dilaSize";
            this.nud_dilaSize.Size = new System.Drawing.Size(120, 25);
            this.nud_dilaSize.TabIndex = 15;
            this.nud_dilaSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 15);
            this.label1.TabIndex = 14;
            this.label1.Text = "补偿数目设定:";
            // 
            // nud_inspectNum
            // 
            this.nud_inspectNum.Location = new System.Drawing.Point(127, 69);
            this.nud_inspectNum.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.nud_inspectNum.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_inspectNum.Name = "nud_inspectNum";
            this.nud_inspectNum.Size = new System.Drawing.Size(120, 25);
            this.nud_inspectNum.TabIndex = 13;
            this.nud_inspectNum.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // ckb_isUse
            // 
            this.ckb_isUse.AutoSize = true;
            this.ckb_isUse.Location = new System.Drawing.Point(16, 16);
            this.ckb_isUse.Name = "ckb_isUse";
            this.ckb_isUse.Size = new System.Drawing.Size(59, 19);
            this.ckb_isUse.TabIndex = 12;
            this.ckb_isUse.Text = "启用";
            this.ckb_isUse.UseVisualStyleBackColor = true;
            this.ckb_isUse.CheckedChanged += new System.EventHandler(this.ckb_isUse_CheckedChanged);
            // 
            // FormMatchMakeUpParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(279, 405);
            this.Controls.Add(this.btn_saveParam);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.nud_iteraCount);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nud_colAllowDiifRange);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nud_rowAllowDiifRange);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.nud_dilaSize);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nud_inspectNum);
            this.Controls.Add(this.ckb_isUse);
            this.Name = "FormMatchMakeUpParam";
            this.Text = "FormMatchMakeUpParam";
            ((System.ComponentModel.ISupportInitialize)(this.nud_iteraCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_colAllowDiifRange)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_rowAllowDiifRange)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_dilaSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_inspectNum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_saveParam;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nud_iteraCount;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nud_colAllowDiifRange;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nud_rowAllowDiifRange;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nud_dilaSize;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nud_inspectNum;
        private System.Windows.Forms.CheckBox ckb_isUse;
    }
}