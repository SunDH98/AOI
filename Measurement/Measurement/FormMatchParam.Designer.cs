
namespace Measurement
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txt_mathLevelMax = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txt_testGreediness = new System.Windows.Forms.TextBox();
            this.cbx_subpixel = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txt_matchLevels = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txt_matchOverlap = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_matchExtendAngle = new System.Windows.Forms.TextBox();
            this.txt_matchStartAngle = new System.Windows.Forms.TextBox();
            this.txt_matchNum = new System.Windows.Forms.TextBox();
            this.txt_matchScore = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_MaxRowDistance = new System.Windows.Forms.TextBox();
            this.txt_RowDistance = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbx_sortType = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txt_ColRedundancy = new System.Windows.Forms.TextBox();
            this.txt_RowRedundancy = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.cbx_useGrayImage = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.ckb_useBinaryThreshold = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.ckb_useSmooth = new System.Windows.Forms.CheckBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.txt_smoothSize = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btn_saveParam = new System.Windows.Forms.Button();
            this.cbx_useSearchRegion = new System.Windows.Forms.CheckBox();
            this.label17 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txt_mathLevelMax);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.txt_testGreediness);
            this.groupBox1.Controls.Add(this.cbx_subpixel);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.txt_matchLevels);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.txt_matchOverlap);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txt_matchExtendAngle);
            this.groupBox1.Controls.Add(this.txt_matchStartAngle);
            this.groupBox1.Controls.Add(this.txt_matchNum);
            this.groupBox1.Controls.Add(this.txt_matchScore);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label28);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Location = new System.Drawing.Point(9, 136);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(302, 250);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "匹配定位参数";
            // 
            // txt_mathLevelMax
            // 
            this.txt_mathLevelMax.Location = new System.Drawing.Point(236, 158);
            this.txt_mathLevelMax.Name = "txt_mathLevelMax";
            this.txt_mathLevelMax.Size = new System.Drawing.Size(61, 21);
            this.txt_mathLevelMax.TabIndex = 22;
            this.txt_mathLevelMax.Text = "3";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(14, 191);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(47, 12);
            this.label16.TabIndex = 20;
            this.label16.Text = "贪心度:";
            // 
            // txt_testGreediness
            // 
            this.txt_testGreediness.Location = new System.Drawing.Point(173, 185);
            this.txt_testGreediness.Name = "txt_testGreediness";
            this.txt_testGreediness.Size = new System.Drawing.Size(124, 21);
            this.txt_testGreediness.TabIndex = 21;
            this.txt_testGreediness.Text = "0.9";
            // 
            // cbx_subpixel
            // 
            this.cbx_subpixel.FormattingEnabled = true;
            this.cbx_subpixel.Items.AddRange(new object[] {
            "none",
            "interpolation",
            "least_squares",
            "least_squares_high",
            "least_squares_very_high"});
            this.cbx_subpixel.Location = new System.Drawing.Point(173, 215);
            this.cbx_subpixel.Name = "cbx_subpixel";
            this.cbx_subpixel.Size = new System.Drawing.Size(124, 20);
            this.cbx_subpixel.TabIndex = 19;
            this.cbx_subpixel.Text = "least_squares";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(14, 218);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(77, 12);
            this.label15.TabIndex = 18;
            this.label15.Text = "亚像素模式：";
            // 
            // txt_matchLevels
            // 
            this.txt_matchLevels.Location = new System.Drawing.Point(173, 158);
            this.txt_matchLevels.Name = "txt_matchLevels";
            this.txt_matchLevels.Size = new System.Drawing.Size(57, 21);
            this.txt_matchLevels.TabIndex = 17;
            this.txt_matchLevels.Text = "3";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(13, 166);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(95, 12);
            this.label14.TabIndex = 16;
            this.label14.Text = "金字塔层数(0~5)";
            // 
            // txt_matchOverlap
            // 
            this.txt_matchOverlap.Location = new System.Drawing.Point(175, 127);
            this.txt_matchOverlap.Name = "txt_matchOverlap";
            this.txt_matchOverlap.Size = new System.Drawing.Size(122, 21);
            this.txt_matchOverlap.TabIndex = 15;
            this.txt_matchOverlap.Text = "1";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(13, 135);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(131, 12);
            this.label13.TabIndex = 14;
            this.label13.Text = "重叠度(0~1:0为不重叠)";
            // 
            // txt_matchExtendAngle
            // 
            this.txt_matchExtendAngle.Location = new System.Drawing.Point(175, 101);
            this.txt_matchExtendAngle.Name = "txt_matchExtendAngle";
            this.txt_matchExtendAngle.Size = new System.Drawing.Size(122, 21);
            this.txt_matchExtendAngle.TabIndex = 8;
            this.txt_matchExtendAngle.Text = "20";
            // 
            // txt_matchStartAngle
            // 
            this.txt_matchStartAngle.Location = new System.Drawing.Point(175, 71);
            this.txt_matchStartAngle.Name = "txt_matchStartAngle";
            this.txt_matchStartAngle.Size = new System.Drawing.Size(122, 21);
            this.txt_matchStartAngle.TabIndex = 9;
            this.txt_matchStartAngle.Text = "-10";
            // 
            // txt_matchNum
            // 
            this.txt_matchNum.Location = new System.Drawing.Point(175, 15);
            this.txt_matchNum.Name = "txt_matchNum";
            this.txt_matchNum.Size = new System.Drawing.Size(122, 21);
            this.txt_matchNum.TabIndex = 10;
            this.txt_matchNum.Text = "500";
            // 
            // txt_matchScore
            // 
            this.txt_matchScore.Location = new System.Drawing.Point(175, 43);
            this.txt_matchScore.Name = "txt_matchScore";
            this.txt_matchScore.Size = new System.Drawing.Size(122, 21);
            this.txt_matchScore.TabIndex = 13;
            this.txt_matchScore.Text = "50";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 105);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(125, 12);
            this.label8.TabIndex = 3;
            this.label8.Text = "定位延伸角度（0~20）";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 76);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(137, 12);
            this.label7.TabIndex = 5;
            this.label7.Text = "定位起始角度（-10~10）";
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(13, 21);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(53, 12);
            this.label28.TabIndex = 6;
            this.label28.Text = "定位数量";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 47);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(95, 12);
            this.label6.TabIndex = 7;
            this.label6.Text = "定位分数（0~1）";
            // 
            // txt_MaxRowDistance
            // 
            this.txt_MaxRowDistance.Location = new System.Drawing.Point(114, 134);
            this.txt_MaxRowDistance.Name = "txt_MaxRowDistance";
            this.txt_MaxRowDistance.Size = new System.Drawing.Size(89, 21);
            this.txt_MaxRowDistance.TabIndex = 11;
            this.txt_MaxRowDistance.Text = "50";
            // 
            // txt_RowDistance
            // 
            this.txt_RowDistance.Location = new System.Drawing.Point(114, 96);
            this.txt_RowDistance.Name = "txt_RowDistance";
            this.txt_RowDistance.Size = new System.Drawing.Size(89, 21);
            this.txt_RowDistance.TabIndex = 12;
            this.txt_RowDistance.Text = "50";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 98);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "行间距";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 135);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 12);
            this.label5.TabIndex = 4;
            this.label5.Text = "最大行间距";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cbx_sortType);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.txt_ColRedundancy);
            this.groupBox2.Controls.Add(this.txt_RowRedundancy);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txt_MaxRowDistance);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txt_RowDistance);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new System.Drawing.Point(365, 14);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Size = new System.Drawing.Size(211, 226);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "匹配初排序参数";
            this.groupBox2.Visible = false;
            // 
            // cbx_sortType
            // 
            this.cbx_sortType.FormattingEnabled = true;
            this.cbx_sortType.Location = new System.Drawing.Point(114, 171);
            this.cbx_sortType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbx_sortType.Name = "cbx_sortType";
            this.cbx_sortType.Size = new System.Drawing.Size(89, 20);
            this.cbx_sortType.TabIndex = 15;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(14, 176);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(53, 12);
            this.label12.TabIndex = 14;
            this.label12.Text = "排序方式";
            // 
            // txt_ColRedundancy
            // 
            this.txt_ColRedundancy.Location = new System.Drawing.Point(114, 58);
            this.txt_ColRedundancy.Name = "txt_ColRedundancy";
            this.txt_ColRedundancy.Size = new System.Drawing.Size(89, 21);
            this.txt_ColRedundancy.TabIndex = 4;
            this.txt_ColRedundancy.Text = "10";
            // 
            // txt_RowRedundancy
            // 
            this.txt_RowRedundancy.Location = new System.Drawing.Point(114, 22);
            this.txt_RowRedundancy.Name = "txt_RowRedundancy";
            this.txt_RowRedundancy.Size = new System.Drawing.Size(89, 21);
            this.txt_RowRedundancy.TabIndex = 5;
            this.txt_RowRedundancy.Text = "10";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "列余量";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(14, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 3;
            this.label4.Text = "行余量";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.cbx_useSearchRegion);
            this.groupBox3.Controls.Add(this.label17);
            this.groupBox3.Controls.Add(this.cbx_useGrayImage);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.ckb_useBinaryThreshold);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.ckb_useSmooth);
            this.groupBox3.Controls.Add(this.comboBox1);
            this.groupBox3.Controls.Add(this.txt_smoothSize);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Location = new System.Drawing.Point(9, 7);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox3.Size = new System.Drawing.Size(302, 117);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "匹配预处理参数";
            // 
            // cbx_useGrayImage
            // 
            this.cbx_useGrayImage.AutoSize = true;
            this.cbx_useGrayImage.Location = new System.Drawing.Point(102, 65);
            this.cbx_useGrayImage.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbx_useGrayImage.Name = "cbx_useGrayImage";
            this.cbx_useGrayImage.Size = new System.Drawing.Size(48, 16);
            this.cbx_useGrayImage.TabIndex = 18;
            this.cbx_useGrayImage.Text = "启用";
            this.cbx_useGrayImage.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(15, 65);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(53, 12);
            this.label10.TabIndex = 17;
            this.label10.Text = "黑白定位";
            // 
            // ckb_useBinaryThreshold
            // 
            this.ckb_useBinaryThreshold.AutoSize = true;
            this.ckb_useBinaryThreshold.Location = new System.Drawing.Point(102, 42);
            this.ckb_useBinaryThreshold.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ckb_useBinaryThreshold.Name = "ckb_useBinaryThreshold";
            this.ckb_useBinaryThreshold.Size = new System.Drawing.Size(48, 16);
            this.ckb_useBinaryThreshold.TabIndex = 16;
            this.ckb_useBinaryThreshold.Text = "启用";
            this.ckb_useBinaryThreshold.UseVisualStyleBackColor = true;
            this.ckb_useBinaryThreshold.CheckedChanged += new System.EventHandler(this.Ckb_useBinaryThreshold_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 12);
            this.label3.TabIndex = 15;
            this.label3.Text = "二进制二值化";
            // 
            // ckb_useSmooth
            // 
            this.ckb_useSmooth.AutoSize = true;
            this.ckb_useSmooth.Location = new System.Drawing.Point(102, 18);
            this.ckb_useSmooth.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ckb_useSmooth.Name = "ckb_useSmooth";
            this.ckb_useSmooth.Size = new System.Drawing.Size(48, 16);
            this.ckb_useSmooth.TabIndex = 14;
            this.ckb_useSmooth.Text = "启用";
            this.ckb_useSmooth.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(190, 133);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(66, 20);
            this.comboBox1.TabIndex = 13;
            // 
            // txt_smoothSize
            // 
            this.txt_smoothSize.Location = new System.Drawing.Point(175, 15);
            this.txt_smoothSize.Name = "txt_smoothSize";
            this.txt_smoothSize.Size = new System.Drawing.Size(82, 21);
            this.txt_smoothSize.TabIndex = 5;
            this.txt_smoothSize.Text = "2";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(15, 20);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 12);
            this.label9.TabIndex = 3;
            this.label9.Text = "图像平滑";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(15, 135);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(65, 12);
            this.label11.TabIndex = 4;
            this.label11.Text = "最大行间距";
            // 
            // btn_saveParam
            // 
            this.btn_saveParam.Location = new System.Drawing.Point(365, 332);
            this.btn_saveParam.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_saveParam.Name = "btn_saveParam";
            this.btn_saveParam.Size = new System.Drawing.Size(211, 51);
            this.btn_saveParam.TabIndex = 3;
            this.btn_saveParam.Text = "保存";
            this.btn_saveParam.UseVisualStyleBackColor = true;
            this.btn_saveParam.Click += new System.EventHandler(this.btn_saveParam_Click);
            // 
            // cbx_useSearchRegion
            // 
            this.cbx_useSearchRegion.AutoSize = true;
            this.cbx_useSearchRegion.Location = new System.Drawing.Point(102, 93);
            this.cbx_useSearchRegion.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_useSearchRegion.Name = "cbx_useSearchRegion";
            this.cbx_useSearchRegion.Size = new System.Drawing.Size(48, 16);
            this.cbx_useSearchRegion.TabIndex = 20;
            this.cbx_useSearchRegion.Text = "启用";
            this.cbx_useSearchRegion.UseVisualStyleBackColor = true;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(15, 93);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(65, 12);
            this.label17.TabIndex = 19;
            this.label17.Text = "确定搜索区";
            // 
            // FormMatchParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 394);
            this.Controls.Add(this.btn_saveParam);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FormMatchParam";
            this.Text = "FormMatchParam";
            this.Load += new System.EventHandler(this.FormMatchParam_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txt_matchExtendAngle;
        private System.Windows.Forms.TextBox txt_matchStartAngle;
        private System.Windows.Forms.TextBox txt_matchNum;
        private System.Windows.Forms.TextBox txt_MaxRowDistance;
        private System.Windows.Forms.TextBox txt_RowDistance;
        private System.Windows.Forms.TextBox txt_matchScore;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txt_ColRedundancy;
        private System.Windows.Forms.TextBox txt_RowRedundancy;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txt_smoothSize;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cbx_sortType;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.CheckBox ckb_useSmooth;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox txt_matchOverlap;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txt_matchLevels;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btn_saveParam;
        private System.Windows.Forms.CheckBox ckb_useBinaryThreshold;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txt_testGreediness;
        private System.Windows.Forms.ComboBox cbx_subpixel;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txt_mathLevelMax;
        private System.Windows.Forms.CheckBox cbx_useGrayImage;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.CheckBox cbx_useSearchRegion;
        private System.Windows.Forms.Label label17;
    }
}