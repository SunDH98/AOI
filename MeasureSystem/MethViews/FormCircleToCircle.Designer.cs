namespace MeasureSystem.MethViews
{
    partial class FormCircleToCircle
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
            this.btn_loadImg = new System.Windows.Forms.Button();
            this.cbx_use = new System.Windows.Forms.CheckBox();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ppgt_mainParam = new System.Windows.Forms.PropertyGrid();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.btn_shape = new System.Windows.Forms.Button();
            this.btn_setRegion = new System.Windows.Forms.Button();
            this.tbc_lineModels = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.ppgt_MeasureLineModel1 = new System.Windows.Forms.PropertyGrid();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.ppgt_measureLineModel2 = new System.Windows.Forms.PropertyGrid();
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
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            this.tbc_lineModels.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.hWindow_Final1);
            this.splitContainer1.Size = new System.Drawing.Size(2069, 1349);
            this.splitContainer1.SplitterDistance = 361;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 6;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.splitContainer2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(361, 1349);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "操作";
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer2.Location = new System.Drawing.Point(4, 22);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.btn_loadImg);
            this.splitContainer2.Panel1.Controls.Add(this.cbx_use);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.splitContainer3);
            this.splitContainer2.Size = new System.Drawing.Size(353, 1323);
            this.splitContainer2.SplitterDistance = 25;
            this.splitContainer2.SplitterWidth = 5;
            this.splitContainer2.TabIndex = 0;
            // 
            // btn_loadImg
            // 
            this.btn_loadImg.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_loadImg.Location = new System.Drawing.Point(260, 0);
            this.btn_loadImg.Margin = new System.Windows.Forms.Padding(4);
            this.btn_loadImg.Name = "btn_loadImg";
            this.btn_loadImg.Size = new System.Drawing.Size(93, 25);
            this.btn_loadImg.TabIndex = 18;
            this.btn_loadImg.Text = "加载图像";
            this.btn_loadImg.UseVisualStyleBackColor = true;
            // 
            // cbx_use
            // 
            this.cbx_use.AutoSize = true;
            this.cbx_use.Location = new System.Drawing.Point(4, 4);
            this.cbx_use.Margin = new System.Windows.Forms.Padding(4);
            this.cbx_use.Name = "cbx_use";
            this.cbx_use.Size = new System.Drawing.Size(59, 19);
            this.cbx_use.TabIndex = 8;
            this.cbx_use.Text = "启用";
            this.cbx_use.UseVisualStyleBackColor = true;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.groupBox2);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.groupBox3);
            this.splitContainer3.Size = new System.Drawing.Size(353, 1293);
            this.splitContainer3.SplitterDistance = 446;
            this.splitContainer3.SplitterWidth = 5;
            this.splitContainer3.TabIndex = 18;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ppgt_mainParam);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(353, 446);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "公共参数";
            // 
            // ppgt_mainParam
            // 
            this.ppgt_mainParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_mainParam.Location = new System.Drawing.Point(3, 21);
            this.ppgt_mainParam.Margin = new System.Windows.Forms.Padding(4);
            this.ppgt_mainParam.Name = "ppgt_mainParam";
            this.ppgt_mainParam.Size = new System.Drawing.Size(347, 422);
            this.ppgt_mainParam.TabIndex = 19;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.splitContainer4);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(0, 0);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(353, 842);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "拟合线宽参数";
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer4.Location = new System.Drawing.Point(3, 21);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.btn_shape);
            this.splitContainer4.Panel1.Controls.Add(this.btn_setRegion);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.tbc_lineModels);
            this.splitContainer4.Size = new System.Drawing.Size(347, 818);
            this.splitContainer4.SplitterDistance = 65;
            this.splitContainer4.TabIndex = 1;
            // 
            // btn_shape
            // 
            this.btn_shape.Location = new System.Drawing.Point(225, 12);
            this.btn_shape.Margin = new System.Windows.Forms.Padding(4);
            this.btn_shape.Name = "btn_shape";
            this.btn_shape.Size = new System.Drawing.Size(118, 42);
            this.btn_shape.TabIndex = 20;
            this.btn_shape.Text = "生效区域细节";
            this.btn_shape.UseVisualStyleBackColor = true;
            this.btn_shape.Click += new System.EventHandler(this.btn_shape_Click);
            // 
            // btn_setRegion
            // 
            this.btn_setRegion.Location = new System.Drawing.Point(6, 12);
            this.btn_setRegion.Margin = new System.Windows.Forms.Padding(4);
            this.btn_setRegion.Name = "btn_setRegion";
            this.btn_setRegion.Size = new System.Drawing.Size(93, 42);
            this.btn_setRegion.TabIndex = 19;
            this.btn_setRegion.Text = "绘制区域";
            this.btn_setRegion.UseVisualStyleBackColor = true;
            this.btn_setRegion.Click += new System.EventHandler(this.btn_setRegion_Click);
            // 
            // tbc_lineModels
            // 
            this.tbc_lineModels.Controls.Add(this.tabPage1);
            this.tbc_lineModels.Controls.Add(this.tabPage2);
            this.tbc_lineModels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_lineModels.Location = new System.Drawing.Point(0, 0);
            this.tbc_lineModels.Name = "tbc_lineModels";
            this.tbc_lineModels.SelectedIndex = 0;
            this.tbc_lineModels.Size = new System.Drawing.Size(347, 749);
            this.tbc_lineModels.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.ppgt_MeasureLineModel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(339, 720);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "圆1配置";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // ppgt_MeasureLineModel1
            // 
            this.ppgt_MeasureLineModel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_MeasureLineModel1.Location = new System.Drawing.Point(0, 0);
            this.ppgt_MeasureLineModel1.Name = "ppgt_MeasureLineModel1";
            this.ppgt_MeasureLineModel1.Size = new System.Drawing.Size(339, 720);
            this.ppgt_MeasureLineModel1.TabIndex = 1;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.ppgt_measureLineModel2);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(339, 592);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "圆2配置";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // ppgt_measureLineModel2
            // 
            this.ppgt_measureLineModel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_measureLineModel2.Location = new System.Drawing.Point(0, 0);
            this.ppgt_measureLineModel2.Name = "ppgt_measureLineModel2";
            this.ppgt_measureLineModel2.Size = new System.Drawing.Size(339, 592);
            this.ppgt_measureLineModel2.TabIndex = 0;
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final1.IsbarVisible = true;
            this.hWindow_Final1.Location = new System.Drawing.Point(0, 0);
            this.hWindow_Final1.Margin = new System.Windows.Forms.Padding(5);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(1703, 1349);
            this.hWindow_Final1.TabIndex = 1;
            // 
            // FormCircleToCircle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2069, 1349);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormCircleToCircle";
            this.Text = "FormCircleToCircle";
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
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            this.tbc_lineModels.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Button btn_loadImg;
        private System.Windows.Forms.CheckBox cbx_use;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.PropertyGrid ppgt_mainParam;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.Button btn_shape;
        private System.Windows.Forms.Button btn_setRegion;
        private System.Windows.Forms.TabControl tbc_lineModels;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.PropertyGrid ppgt_MeasureLineModel1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.PropertyGrid ppgt_measureLineModel2;
        private ViewWindow.HWindow_Final hWindow_Final1;
    }
}