namespace OPTC
{
    partial class LightC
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
            this.groupBox_CH = new System.Windows.Forms.GroupBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.trackBar_LightValue = new System.Windows.Forms.TrackBar();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDown_LightValue = new System.Windows.Forms.NumericUpDown();
            this.checkBox_Switch = new System.Windows.Forms.CheckBox();
            this.groupBox_CH.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_LightValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_LightValue)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox_CH
            // 
            this.groupBox_CH.Controls.Add(this.splitContainer1);
            this.groupBox_CH.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox_CH.Location = new System.Drawing.Point(0, 0);
            this.groupBox_CH.Name = "groupBox_CH";
            this.groupBox_CH.Size = new System.Drawing.Size(73, 200);
            this.groupBox_CH.TabIndex = 0;
            this.groupBox_CH.TabStop = false;
            this.groupBox_CH.Text = "CH1";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(3, 17);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.trackBar_LightValue);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.numericUpDown_LightValue);
            this.splitContainer1.Panel2.Controls.Add(this.checkBox_Switch);
            this.splitContainer1.Size = new System.Drawing.Size(67, 180);
            this.splitContainer1.SplitterDistance = 135;
            this.splitContainer1.TabIndex = 5;
            // 
            // trackBar_LightValue
            // 
            this.trackBar_LightValue.Dock = System.Windows.Forms.DockStyle.Right;
            this.trackBar_LightValue.Location = new System.Drawing.Point(22, 0);
            this.trackBar_LightValue.Maximum = 255;
            this.trackBar_LightValue.Name = "trackBar_LightValue";
            this.trackBar_LightValue.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.trackBar_LightValue.Size = new System.Drawing.Size(45, 135);
            this.trackBar_LightValue.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 101);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(11, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "255";
            // 
            // numericUpDown_LightValue
            // 
            this.numericUpDown_LightValue.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.numericUpDown_LightValue.Location = new System.Drawing.Point(0, 4);
            this.numericUpDown_LightValue.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDown_LightValue.Name = "numericUpDown_LightValue";
            this.numericUpDown_LightValue.Size = new System.Drawing.Size(67, 21);
            this.numericUpDown_LightValue.TabIndex = 3;
            this.numericUpDown_LightValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // checkBox_Switch
            // 
            this.checkBox_Switch.AutoSize = true;
            this.checkBox_Switch.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.checkBox_Switch.Location = new System.Drawing.Point(0, 25);
            this.checkBox_Switch.Name = "checkBox_Switch";
            this.checkBox_Switch.Size = new System.Drawing.Size(67, 16);
            this.checkBox_Switch.TabIndex = 4;
            this.checkBox_Switch.Text = "开关";
            this.checkBox_Switch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox_Switch.UseVisualStyleBackColor = true;
            this.checkBox_Switch.CheckedChanged += new System.EventHandler(this.checkBox_Switch_CheckedChanged);
            // 
            // LightC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox_CH);
            this.Name = "LightC";
            this.Size = new System.Drawing.Size(73, 200);
            this.Load += new System.EventHandler(this.LightC_Load);
            this.groupBox_CH.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_LightValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_LightValue)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox_CH;
        private System.Windows.Forms.TrackBar trackBar_LightValue;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkBox_Switch;
        private System.Windows.Forms.NumericUpDown numericUpDown_LightValue;
        private System.Windows.Forms.SplitContainer splitContainer1;
       
    }
}
