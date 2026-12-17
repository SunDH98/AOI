namespace Measurement.Inspect.MethUI
{
    partial class FormFitLineWidthParam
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.btn_saveParam = new System.Windows.Forms.Button();
            this.btn_loadImg = new System.Windows.Forms.Button();
            this.cbx_use = new System.Windows.Forms.CheckBox();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.ppgt_fitOne = new System.Windows.Forms.PropertyGrid();
            this.ppgt_fitTwo = new System.Windows.Forms.PropertyGrid();
            this.ppgt_mainParam = new System.Windows.Forms.PropertyGrid();
            this.btn_draw2 = new System.Windows.Forms.Button();
            this.btn_drawObj = new System.Windows.Forms.Button();
            this.hWindow_Final1 = new ViewWindow.HWindow_Final();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.hWindow_Final1);
            this.splitContainer1.Size = new System.Drawing.Size(1472, 1047);
            this.splitContainer1.SplitterDistance = 316;
            this.splitContainer1.TabIndex = 5;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.splitContainer2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(316, 1047);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "操作";
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer2.Location = new System.Drawing.Point(3, 17);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.btn_saveParam);
            this.splitContainer2.Panel1.Controls.Add(this.btn_loadImg);
            this.splitContainer2.Panel1.Controls.Add(this.cbx_use);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.splitContainer3);
            this.splitContainer2.Panel2.Controls.Add(this.ppgt_mainParam);
            this.splitContainer2.Panel2.Controls.Add(this.btn_draw2);
            this.splitContainer2.Panel2.Controls.Add(this.btn_drawObj);
            this.splitContainer2.Size = new System.Drawing.Size(310, 1027);
            this.splitContainer2.SplitterDistance = 25;
            this.splitContainer2.TabIndex = 0;
            // 
            // btn_saveParam
            // 
            this.btn_saveParam.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_saveParam.Location = new System.Drawing.Point(170, 0);
            this.btn_saveParam.Name = "btn_saveParam";
            this.btn_saveParam.Size = new System.Drawing.Size(70, 25);
            this.btn_saveParam.TabIndex = 19;
            this.btn_saveParam.Text = "保存参数";
            this.btn_saveParam.UseVisualStyleBackColor = true;
            this.btn_saveParam.Click += new System.EventHandler(this.btn_saveParam_Click);
            // 
            // btn_loadImg
            // 
            this.btn_loadImg.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_loadImg.Location = new System.Drawing.Point(240, 0);
            this.btn_loadImg.Name = "btn_loadImg";
            this.btn_loadImg.Size = new System.Drawing.Size(70, 25);
            this.btn_loadImg.TabIndex = 18;
            this.btn_loadImg.Text = "加载图像";
            this.btn_loadImg.UseVisualStyleBackColor = true;
            // 
            // cbx_use
            // 
            this.cbx_use.AutoSize = true;
            this.cbx_use.Location = new System.Drawing.Point(3, 3);
            this.cbx_use.Name = "cbx_use";
            this.cbx_use.Size = new System.Drawing.Size(48, 16);
            this.cbx_use.TabIndex = 8;
            this.cbx_use.Text = "启用";
            this.cbx_use.UseVisualStyleBackColor = true;
            this.cbx_use.CheckedChanged += new System.EventHandler(this.cbx_use_CheckedChanged);
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.splitContainer3.Location = new System.Drawing.Point(0, 411);
            this.splitContainer3.Name = "splitContainer3";
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.ppgt_fitOne);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.ppgt_fitTwo);
            this.splitContainer3.Size = new System.Drawing.Size(310, 587);
            this.splitContainer3.SplitterDistance = 145;
            this.splitContainer3.TabIndex = 27;
            // 
            // ppgt_fitOne
            // 
            this.ppgt_fitOne.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_fitOne.Location = new System.Drawing.Point(0, 0);
            this.ppgt_fitOne.Name = "ppgt_fitOne";
            this.ppgt_fitOne.Size = new System.Drawing.Size(145, 587);
            this.ppgt_fitOne.TabIndex = 26;
            // 
            // ppgt_fitTwo
            // 
            this.ppgt_fitTwo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_fitTwo.Location = new System.Drawing.Point(0, 0);
            this.ppgt_fitTwo.Name = "ppgt_fitTwo";
            this.ppgt_fitTwo.Size = new System.Drawing.Size(161, 587);
            this.ppgt_fitTwo.TabIndex = 27;
            // 
            // ppgt_mainParam
            // 
            this.ppgt_mainParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.ppgt_mainParam.Location = new System.Drawing.Point(0, 0);
            this.ppgt_mainParam.Name = "ppgt_mainParam";
            this.ppgt_mainParam.Size = new System.Drawing.Size(310, 278);
            this.ppgt_mainParam.TabIndex = 24;
            this.ppgt_mainParam.Click += new System.EventHandler(this.ppgt_mainParam_Click);
            // 
            // btn_draw2
            // 
            this.btn_draw2.Location = new System.Drawing.Point(236, 284);
            this.btn_draw2.Name = "btn_draw2";
            this.btn_draw2.Size = new System.Drawing.Size(71, 38);
            this.btn_draw2.TabIndex = 25;
            this.btn_draw2.Text = "绘制2号边";
            this.btn_draw2.UseVisualStyleBackColor = true;
            this.btn_draw2.Click += new System.EventHandler(this.btn_draw2_Click);
            // 
            // btn_drawObj
            // 
            this.btn_drawObj.Location = new System.Drawing.Point(0, 284);
            this.btn_drawObj.Name = "btn_drawObj";
            this.btn_drawObj.Size = new System.Drawing.Size(71, 38);
            this.btn_drawObj.TabIndex = 20;
            this.btn_drawObj.Text = "绘制1号边";
            this.btn_drawObj.UseVisualStyleBackColor = true;
            this.btn_drawObj.Click += new System.EventHandler(this.btn_drawObj1_Click);
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final1.IsbarVisible = true;
            this.hWindow_Final1.Location = new System.Drawing.Point(0, 0);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(1152, 1047);
            this.hWindow_Final1.TabIndex = 1;
            // 
            // FormFitLineWidthParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1472, 1047);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormFitLineWidthParam";
            this.Text = "FormPositionOffsetSet";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Button btn_saveParam;
        private System.Windows.Forms.Button btn_loadImg;
        private System.Windows.Forms.CheckBox cbx_use;
        private ViewWindow.HWindow_Final hWindow_Final1;
        private System.Windows.Forms.Button btn_drawObj;
        private System.Windows.Forms.PropertyGrid ppgt_mainParam;
        private System.Windows.Forms.Button btn_draw2;
        private System.Windows.Forms.PropertyGrid ppgt_fitOne;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.PropertyGrid ppgt_fitTwo;
    }
}