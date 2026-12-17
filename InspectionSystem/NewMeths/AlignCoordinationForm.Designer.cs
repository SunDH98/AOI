namespace InspectionSystem
{
    partial class AlignCoordinationForm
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
            this.components = new System.ComponentModel.Container();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_matchItemName = new System.Windows.Forms.TextBox();
            this.gbx_inspectItem = new System.Windows.Forms.GroupBox();
            this.nud_AngleRadDeviation = new System.Windows.Forms.NumericUpDown();
            this.nud_colDeviation = new System.Windows.Forms.NumericUpDown();
            this.nud_rowDeviation = new System.Windows.Forms.NumericUpDown();
            this.cbx_SaveAllSame = new System.Windows.Forms.CheckBox();
            this.Save_Button = new System.Windows.Forms.Button();
            this.txt_baseAngle = new System.Windows.Forms.TextBox();
            this.txt_baseColumn = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_baseRow = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tip_tip = new System.Windows.Forms.ToolTip(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.nud_AngleRadDeviation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_colDeviation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_rowDeviation)).BeginInit();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 18);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 12);
            this.label5.TabIndex = 4;
            this.label5.Text = "当前定位项:";
            // 
            // txt_matchItemName
            // 
            this.txt_matchItemName.Location = new System.Drawing.Point(74, 13);
            this.txt_matchItemName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txt_matchItemName.Name = "txt_matchItemName";
            this.txt_matchItemName.Size = new System.Drawing.Size(76, 21);
            this.txt_matchItemName.TabIndex = 5;
            // 
            // gbx_inspectItem
            // 
            this.gbx_inspectItem.Location = new System.Drawing.Point(11, 38);
            this.gbx_inspectItem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbx_inspectItem.Name = "gbx_inspectItem";
            this.gbx_inspectItem.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbx_inspectItem.Size = new System.Drawing.Size(440, 46);
            this.gbx_inspectItem.TabIndex = 6;
            this.gbx_inspectItem.TabStop = false;
            this.gbx_inspectItem.Text = "检测项";
            // 
            // nud_AngleRadDeviation
            // 
            this.nud_AngleRadDeviation.DecimalPlaces = 3;
            this.nud_AngleRadDeviation.Location = new System.Drawing.Point(269, 144);
            this.nud_AngleRadDeviation.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nud_AngleRadDeviation.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.nud_AngleRadDeviation.Minimum = new decimal(new int[] {
            300,
            0,
            0,
            -2147483648});
            this.nud_AngleRadDeviation.Name = "nud_AngleRadDeviation";
            this.nud_AngleRadDeviation.Size = new System.Drawing.Size(66, 21);
            this.nud_AngleRadDeviation.TabIndex = 19;
            // 
            // nud_colDeviation
            // 
            this.nud_colDeviation.DecimalPlaces = 3;
            this.nud_colDeviation.Location = new System.Drawing.Point(269, 117);
            this.nud_colDeviation.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nud_colDeviation.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.nud_colDeviation.Minimum = new decimal(new int[] {
            300,
            0,
            0,
            -2147483648});
            this.nud_colDeviation.Name = "nud_colDeviation";
            this.nud_colDeviation.Size = new System.Drawing.Size(66, 21);
            this.nud_colDeviation.TabIndex = 18;
            // 
            // nud_rowDeviation
            // 
            this.nud_rowDeviation.DecimalPlaces = 3;
            this.nud_rowDeviation.Location = new System.Drawing.Point(269, 90);
            this.nud_rowDeviation.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nud_rowDeviation.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.nud_rowDeviation.Minimum = new decimal(new int[] {
            300,
            0,
            0,
            -2147483648});
            this.nud_rowDeviation.Name = "nud_rowDeviation";
            this.nud_rowDeviation.Size = new System.Drawing.Size(66, 21);
            this.nud_rowDeviation.TabIndex = 17;
            // 
            // cbx_SaveAllSame
            // 
            this.cbx_SaveAllSame.AutoSize = true;
            this.cbx_SaveAllSame.Location = new System.Drawing.Point(373, 142);
            this.cbx_SaveAllSame.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbx_SaveAllSame.Name = "cbx_SaveAllSame";
            this.cbx_SaveAllSame.Size = new System.Drawing.Size(84, 16);
            this.cbx_SaveAllSame.TabIndex = 16;
            this.cbx_SaveAllSame.Text = "所有图一致";
            this.cbx_SaveAllSame.UseVisualStyleBackColor = true;
            this.cbx_SaveAllSame.CheckedChanged += new System.EventHandler(this.cbx_SaveAllSame_CheckedChanged);
            // 
            // Save_Button
            // 
            this.Save_Button.Location = new System.Drawing.Point(373, 89);
            this.Save_Button.Name = "Save_Button";
            this.Save_Button.Size = new System.Drawing.Size(75, 48);
            this.Save_Button.TabIndex = 15;
            this.Save_Button.Text = "Save";
            this.Save_Button.UseVisualStyleBackColor = true;
            this.Save_Button.Click += new System.EventHandler(this.Save_Button_Click_1);
            // 
            // txt_baseAngle
            // 
            this.txt_baseAngle.Enabled = false;
            this.txt_baseAngle.Location = new System.Drawing.Point(70, 144);
            this.txt_baseAngle.Name = "txt_baseAngle";
            this.txt_baseAngle.Size = new System.Drawing.Size(101, 21);
            this.txt_baseAngle.TabIndex = 12;
            // 
            // txt_baseColumn
            // 
            this.txt_baseColumn.Enabled = false;
            this.txt_baseColumn.Location = new System.Drawing.Point(70, 117);
            this.txt_baseColumn.Name = "txt_baseColumn";
            this.txt_baseColumn.Size = new System.Drawing.Size(101, 21);
            this.txt_baseColumn.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(10, 143);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 23);
            this.label4.TabIndex = 8;
            this.label4.Text = "角度值：";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(14, 188);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(434, 98);
            this.label3.TabIndex = 9;
            this.label3.Text = "映射图像中如果区域偏左，则减小列坐标值，如果区域偏上，则减小行坐标值";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(10, 116);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 23);
            this.label2.TabIndex = 10;
            this.label2.Text = "列坐标：";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_baseRow
            // 
            this.txt_baseRow.Enabled = false;
            this.txt_baseRow.Location = new System.Drawing.Point(70, 90);
            this.txt_baseRow.Name = "txt_baseRow";
            this.txt_baseRow.Size = new System.Drawing.Size(101, 21);
            this.txt_baseRow.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(10, 89);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 23);
            this.label1.TabIndex = 11;
            this.label1.Text = "行坐标：";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(208, 143);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 23);
            this.label6.TabIndex = 20;
            this.label6.Text = "角度差：";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.Location = new System.Drawing.Point(208, 116);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(66, 23);
            this.label7.TabIndex = 21;
            this.label7.Text = "列偏差：";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(208, 89);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(66, 23);
            this.label8.TabIndex = 22;
            this.label8.Text = "行偏差：";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AlignCoordinationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 329);
            this.Controls.Add(this.nud_AngleRadDeviation);
            this.Controls.Add(this.nud_colDeviation);
            this.Controls.Add(this.nud_rowDeviation);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cbx_SaveAllSame);
            this.Controls.Add(this.Save_Button);
            this.Controls.Add(this.txt_baseAngle);
            this.Controls.Add(this.txt_baseColumn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_baseRow);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gbx_inspectItem);
            this.Controls.Add(this.txt_matchItemName);
            this.Controls.Add(this.label5);
            this.Name = "AlignCoordinationForm";
            this.Text = "AlignCoordinationForm";
            this.Load += new System.EventHandler(this.AlignCoordinationForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nud_AngleRadDeviation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_colDeviation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_rowDeviation)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_matchItemName;
        private System.Windows.Forms.GroupBox gbx_inspectItem;
        private System.Windows.Forms.NumericUpDown nud_AngleRadDeviation;
        private System.Windows.Forms.NumericUpDown nud_colDeviation;
        private System.Windows.Forms.NumericUpDown nud_rowDeviation;
        private System.Windows.Forms.CheckBox cbx_SaveAllSame;
        private System.Windows.Forms.Button Save_Button;
        private System.Windows.Forms.TextBox txt_baseAngle;
        private System.Windows.Forms.TextBox txt_baseColumn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_baseRow;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ToolTip tip_tip;
    }
}