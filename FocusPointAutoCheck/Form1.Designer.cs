namespace FocusPointAutoCheck
{
    partial class formfocusValueCheck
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.ppgt_param = new System.Windows.Forms.PropertyGrid();
            this.btn_setfocusPoint = new System.Windows.Forms.Button();
            this.btn_moveToFocusPoint = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBox2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer1.Size = new System.Drawing.Size(1443, 849);
            this.splitContainer1.SplitterDistance = 165;
            this.splitContainer1.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.splitContainer2);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(165, 849);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "基础参数";
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(3, 17);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.ppgt_param);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.btn_setfocusPoint);
            this.splitContainer2.Panel2.Controls.Add(this.btn_moveToFocusPoint);
            this.splitContainer2.Size = new System.Drawing.Size(159, 829);
            this.splitContainer2.SplitterDistance = 542;
            this.splitContainer2.TabIndex = 1;
            // 
            // ppgt_param
            // 
            this.ppgt_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_param.Location = new System.Drawing.Point(0, 0);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.Size = new System.Drawing.Size(159, 542);
            this.ppgt_param.TabIndex = 0;
            // 
            // btn_setfocusPoint
            // 
            this.btn_setfocusPoint.Location = new System.Drawing.Point(9, 91);
            this.btn_setfocusPoint.Name = "btn_setfocusPoint";
            this.btn_setfocusPoint.Size = new System.Drawing.Size(152, 47);
            this.btn_setfocusPoint.TabIndex = 1;
            this.btn_setfocusPoint.Text = "设置为对焦检测位置";
            this.btn_setfocusPoint.UseVisualStyleBackColor = true;
            this.btn_setfocusPoint.Click += new System.EventHandler(this.btn_setfocusPoint_Click);
            // 
            // btn_moveToFocusPoint
            // 
            this.btn_moveToFocusPoint.Location = new System.Drawing.Point(9, 17);
            this.btn_moveToFocusPoint.Name = "btn_moveToFocusPoint";
            this.btn_moveToFocusPoint.Size = new System.Drawing.Size(152, 47);
            this.btn_moveToFocusPoint.TabIndex = 0;
            this.btn_moveToFocusPoint.Text = "移动至对焦检测位置";
            this.btn_moveToFocusPoint.UseVisualStyleBackColor = true;
            this.btn_moveToFocusPoint.Click += new System.EventHandler(this.btn_moveToFocusPoint_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1274, 849);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "对焦界面";
            // 
            // formfocusValueCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1443, 849);
            this.Controls.Add(this.splitContainer1);
            this.Name = "formfocusValueCheck";
            this.Text = "对焦监控";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormfocusValueCheck_FormClosed);
            this.Load += new System.EventHandler(this.formfocusValueCheck_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.PropertyGrid ppgt_param;
        private System.Windows.Forms.Button btn_setfocusPoint;
        private System.Windows.Forms.Button btn_moveToFocusPoint;
    }
}

