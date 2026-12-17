namespace PrescanPlat
{
    partial class FormPrescanPlat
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

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tbc_param = new System.Windows.Forms.TabControl();
            this.tbp_param = new System.Windows.Forms.TabPage();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.ppgt_param = new System.Windows.Forms.PropertyGrid();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.nud_rotateValue = new System.Windows.Forms.NumericUpDown();
            this.button1 = new System.Windows.Forms.Button();
            this.btn_cylinderOff = new System.Windows.Forms.Button();
            this.btn_cylinderOn = new System.Windows.Forms.Button();
            this.btn_dualCameraCalibra = new System.Windows.Forms.Button();
            this.btn_saveParam = new System.Windows.Forms.Button();
            this.tbp_move = new System.Windows.Forms.TabPage();
            this.tbc_fuction = new System.Windows.Forms.TabControl();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tbc_param.SuspendLayout();
            this.tbp_param.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_rotateValue)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tbc_param);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tbc_fuction);
            this.splitContainer1.Size = new System.Drawing.Size(1470, 902);
            this.splitContainer1.SplitterDistance = 324;
            this.splitContainer1.TabIndex = 0;
            // 
            // tbc_param
            // 
            this.tbc_param.Controls.Add(this.tbp_param);
            this.tbc_param.Controls.Add(this.tbp_move);
            this.tbc_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_param.Location = new System.Drawing.Point(0, 0);
            this.tbc_param.Name = "tbc_param";
            this.tbc_param.SelectedIndex = 0;
            this.tbc_param.Size = new System.Drawing.Size(324, 902);
            this.tbc_param.TabIndex = 0;
            // 
            // tbp_param
            // 
            this.tbp_param.Controls.Add(this.splitContainer2);
            this.tbp_param.Location = new System.Drawing.Point(4, 22);
            this.tbp_param.Name = "tbp_param";
            this.tbp_param.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tbp_param.Size = new System.Drawing.Size(316, 876);
            this.tbp_param.TabIndex = 0;
            this.tbp_param.Text = "操作页";
            this.tbp_param.UseVisualStyleBackColor = true;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(3, 3);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.groupBox3);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer2.Panel2.Controls.Add(this.btn_saveParam);
            this.splitContainer2.Size = new System.Drawing.Size(310, 870);
            this.splitContainer2.SplitterDistance = 465;
            this.splitContainer2.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.ppgt_param);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(0, 0);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox3.Size = new System.Drawing.Size(310, 465);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "公共参数";
            // 
            // ppgt_param
            // 
            this.ppgt_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_param.Location = new System.Drawing.Point(2, 16);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.Size = new System.Drawing.Size(306, 447);
            this.ppgt_param.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.btn_dualCameraCalibra);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(310, 360);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "功能页";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.nud_rotateValue);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Controls.Add(this.btn_cylinderOff);
            this.groupBox2.Controls.Add(this.btn_cylinderOn);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox2.Location = new System.Drawing.Point(3, 17);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(304, 75);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "预扫台操作";
            // 
            // nud_rotateValue
            // 
            this.nud_rotateValue.DecimalPlaces = 2;
            this.nud_rotateValue.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.nud_rotateValue.Location = new System.Drawing.Point(164, 22);
            this.nud_rotateValue.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nud_rotateValue.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            this.nud_rotateValue.Name = "nud_rotateValue";
            this.nud_rotateValue.Size = new System.Drawing.Size(56, 21);
            this.nud_rotateValue.TabIndex = 5;
            this.nud_rotateValue.Value = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(97, 21);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(62, 23);
            this.button1.TabIndex = 4;
            this.button1.Text = "载台旋转";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_cylinderOff
            // 
            this.btn_cylinderOff.Location = new System.Drawing.Point(4, 47);
            this.btn_cylinderOff.Name = "btn_cylinderOff";
            this.btn_cylinderOff.Size = new System.Drawing.Size(85, 23);
            this.btn_cylinderOff.TabIndex = 2;
            this.btn_cylinderOff.Text = "气缸关闭";
            this.btn_cylinderOff.UseVisualStyleBackColor = true;
            this.btn_cylinderOff.Click += new System.EventHandler(this.btn_cylinderOff_Click);
            // 
            // btn_cylinderOn
            // 
            this.btn_cylinderOn.Location = new System.Drawing.Point(4, 18);
            this.btn_cylinderOn.Name = "btn_cylinderOn";
            this.btn_cylinderOn.Size = new System.Drawing.Size(85, 23);
            this.btn_cylinderOn.TabIndex = 1;
            this.btn_cylinderOn.Text = "气缸打开";
            this.btn_cylinderOn.UseVisualStyleBackColor = true;
            this.btn_cylinderOn.Click += new System.EventHandler(this.btn_cylinderOn_Click);
            // 
            // btn_dualCameraCalibra
            // 
            this.btn_dualCameraCalibra.Location = new System.Drawing.Point(6, 99);
            this.btn_dualCameraCalibra.Name = "btn_dualCameraCalibra";
            this.btn_dualCameraCalibra.Size = new System.Drawing.Size(124, 23);
            this.btn_dualCameraCalibra.TabIndex = 0;
            this.btn_dualCameraCalibra.Text = "主检预扫相机校准";
            this.btn_dualCameraCalibra.UseVisualStyleBackColor = true;
            this.btn_dualCameraCalibra.Click += new System.EventHandler(this.btn_dualCameraCalibra_Click);
            // 
            // btn_saveParam
            // 
            this.btn_saveParam.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_saveParam.Location = new System.Drawing.Point(0, 360);
            this.btn_saveParam.Name = "btn_saveParam";
            this.btn_saveParam.Size = new System.Drawing.Size(310, 41);
            this.btn_saveParam.TabIndex = 0;
            this.btn_saveParam.Text = "保存参数";
            this.btn_saveParam.UseVisualStyleBackColor = true;
            this.btn_saveParam.Click += new System.EventHandler(this.btn_saveParam_Click);
            // 
            // tbp_move
            // 
            this.tbp_move.Location = new System.Drawing.Point(4, 22);
            this.tbp_move.Name = "tbp_move";
            this.tbp_move.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tbp_move.Size = new System.Drawing.Size(235, 876);
            this.tbp_move.TabIndex = 2;
            this.tbp_move.Text = "运动";
            this.tbp_move.UseVisualStyleBackColor = true;
            // 
            // tbc_fuction
            // 
            this.tbc_fuction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_fuction.Location = new System.Drawing.Point(0, 0);
            this.tbc_fuction.Name = "tbc_fuction";
            this.tbc_fuction.SelectedIndex = 0;
            this.tbc_fuction.Size = new System.Drawing.Size(1142, 902);
            this.tbc_fuction.TabIndex = 0;
            this.tbc_fuction.SelectedIndexChanged += new System.EventHandler(this.tbc_fuction_SelectedIndexChanged);
            // 
            // FormPrescanPlat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1470, 902);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormPrescanPlat";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormPrescanPlat_FormClosing);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tbc_param.ResumeLayout(false);
            this.tbp_param.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_rotateValue)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TabControl tbc_fuction;
        private System.Windows.Forms.TabControl tbc_param;
        private System.Windows.Forms.TabPage tbp_param;
        private System.Windows.Forms.TabPage tbp_move;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.PropertyGrid ppgt_param;
        private System.Windows.Forms.Button btn_saveParam;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_dualCameraCalibra;
        private System.Windows.Forms.Button btn_cylinderOn;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_cylinderOff;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.NumericUpDown nud_rotateValue;
        private System.Windows.Forms.GroupBox groupBox3;
    }
}

