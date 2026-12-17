namespace InspectionSystem.UI
{
    partial class FormChipOffsetMethParam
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
            this.ckb_isUse = new System.Windows.Forms.CheckBox();
            this.nud_ColDist = new System.Windows.Forms.NumericUpDown();
            this.nud_RowDist = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nud_RefNearNum = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nud_ColDist)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RowDist)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RefNearNum)).BeginInit();
            this.SuspendLayout();
            // 
            // ckb_isUse
            // 
            this.ckb_isUse.AutoSize = true;
            this.ckb_isUse.Location = new System.Drawing.Point(21, 15);
            this.ckb_isUse.Name = "ckb_isUse";
            this.ckb_isUse.Size = new System.Drawing.Size(72, 16);
            this.ckb_isUse.TabIndex = 1;
            this.ckb_isUse.Text = "启用方法";
            this.ckb_isUse.UseVisualStyleBackColor = true;
            // 
            // nud_ColDist
            // 
            this.nud_ColDist.Location = new System.Drawing.Point(136, 85);
            this.nud_ColDist.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nud_ColDist.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_ColDist.Name = "nud_ColDist";
            this.nud_ColDist.Size = new System.Drawing.Size(43, 21);
            this.nud_ColDist.TabIndex = 9;
            this.nud_ColDist.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nud_RowDist
            // 
            this.nud_RowDist.Location = new System.Drawing.Point(136, 42);
            this.nud_RowDist.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nud_RowDist.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_RowDist.Name = "nud_RowDist";
            this.nud_RowDist.Size = new System.Drawing.Size(43, 21);
            this.nud_RowDist.TabIndex = 8;
            this.nud_RowDist.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(65, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 10;
            this.label1.Text = "晶粒行间距";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(65, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 11;
            this.label2.Text = "晶粒列间距";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(67, 116);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 12;
            this.label3.Text = "参考邻域";
            // 
            // nud_RefNearNum
            // 
            this.nud_RefNearNum.Location = new System.Drawing.Point(136, 114);
            this.nud_RefNearNum.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nud_RefNearNum.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_RefNearNum.Name = "nud_RefNearNum";
            this.nud_RefNearNum.Size = new System.Drawing.Size(43, 21);
            this.nud_RefNearNum.TabIndex = 13;
            this.nud_RefNearNum.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // FormChipOffsetMethParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.nud_RefNearNum);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nud_ColDist);
            this.Controls.Add(this.nud_RowDist);
            this.Controls.Add(this.ckb_isUse);
            this.Name = "FormChipOffsetMethParam";
            this.Size = new System.Drawing.Size(612, 193);
            ((System.ComponentModel.ISupportInitialize)(this.nud_ColDist)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RowDist)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RefNearNum)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox ckb_isUse;
        private System.Windows.Forms.NumericUpDown nud_ColDist;
        private System.Windows.Forms.NumericUpDown nud_RowDist;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nud_RefNearNum;
    }
}
