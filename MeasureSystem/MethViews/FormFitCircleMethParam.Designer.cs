namespace MeasureSystem.MethViews
{
    partial class FormFitCircleMethParam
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
            this.btn_setSameParam = new System.Windows.Forms.Button();
            this.ppgt_mainParam = new System.Windows.Forms.PropertyGrid();
            this.cbx_fitType = new System.Windows.Forms.ComboBox();
            this.lbx_fitPointTypes = new System.Windows.Forms.ListBox();
            this.btn_modiRegion = new System.Windows.Forms.Button();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_selectColor = new System.Windows.Forms.Button();
            this.btn_del = new System.Windows.Forms.Button();
            this.ppgt_param = new System.Windows.Forms.PropertyGrid();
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
            this.splitContainer1.Size = new System.Drawing.Size(1933, 1021);
            this.splitContainer1.SplitterDistance = 361;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.splitContainer2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(361, 1021);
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
            this.splitContainer2.Size = new System.Drawing.Size(353, 995);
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
            this.btn_loadImg.Click += new System.EventHandler(this.Btn_loadImg_Click);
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
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.btn_setSameParam);
            this.splitContainer3.Panel1.Controls.Add(this.ppgt_mainParam);
            this.splitContainer3.Panel1.Controls.Add(this.cbx_fitType);
            this.splitContainer3.Panel1.Controls.Add(this.lbx_fitPointTypes);
            this.splitContainer3.Panel1.Controls.Add(this.btn_modiRegion);
            this.splitContainer3.Panel1.Controls.Add(this.btn_add);
            this.splitContainer3.Panel1.Controls.Add(this.btn_selectColor);
            this.splitContainer3.Panel1.Controls.Add(this.btn_del);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.ppgt_param);
            this.splitContainer3.Size = new System.Drawing.Size(353, 965);
            this.splitContainer3.SplitterDistance = 442;
            this.splitContainer3.SplitterWidth = 5;
            this.splitContainer3.TabIndex = 18;
            // 
            // btn_setSameParam
            // 
            this.btn_setSameParam.Location = new System.Drawing.Point(121, 151);
            this.btn_setSameParam.Margin = new System.Windows.Forms.Padding(4);
            this.btn_setSameParam.Name = "btn_setSameParam";
            this.btn_setSameParam.Size = new System.Drawing.Size(161, 31);
            this.btn_setSameParam.TabIndex = 20;
            this.btn_setSameParam.Text = "一致化项通用参数";
            this.btn_setSameParam.UseVisualStyleBackColor = true;
            this.btn_setSameParam.Click += new System.EventHandler(this.btn_setSameParam_Click);
            // 
            // ppgt_mainParam
            // 
            this.ppgt_mainParam.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ppgt_mainParam.Location = new System.Drawing.Point(112, 203);
            this.ppgt_mainParam.Margin = new System.Windows.Forms.Padding(4);
            this.ppgt_mainParam.Name = "ppgt_mainParam";
            this.ppgt_mainParam.Size = new System.Drawing.Size(241, 239);
            this.ppgt_mainParam.TabIndex = 19;
            // 
            // cbx_fitType
            // 
            this.cbx_fitType.FormattingEnabled = true;
            this.cbx_fitType.Location = new System.Drawing.Point(223, 44);
            this.cbx_fitType.Margin = new System.Windows.Forms.Padding(4);
            this.cbx_fitType.Name = "cbx_fitType";
            this.cbx_fitType.Size = new System.Drawing.Size(127, 23);
            this.cbx_fitType.TabIndex = 18;
            // 
            // lbx_fitPointTypes
            // 
            this.lbx_fitPointTypes.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbx_fitPointTypes.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.lbx_fitPointTypes.FormattingEnabled = true;
            this.lbx_fitPointTypes.Location = new System.Drawing.Point(0, 0);
            this.lbx_fitPointTypes.Margin = new System.Windows.Forms.Padding(4);
            this.lbx_fitPointTypes.Name = "lbx_fitPointTypes";
            this.lbx_fitPointTypes.Size = new System.Drawing.Size(112, 442);
            this.lbx_fitPointTypes.TabIndex = 0;
            this.lbx_fitPointTypes.Click += new System.EventHandler(this.Lbx_fitPointTypes_Click);
            this.lbx_fitPointTypes.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.Lbx_fitPointTypes_DrawItem);
            // 
            // btn_modiRegion
            // 
            this.btn_modiRegion.Location = new System.Drawing.Point(223, 76);
            this.btn_modiRegion.Margin = new System.Windows.Forms.Padding(4);
            this.btn_modiRegion.Name = "btn_modiRegion";
            this.btn_modiRegion.Size = new System.Drawing.Size(128, 31);
            this.btn_modiRegion.TabIndex = 17;
            this.btn_modiRegion.Text = "修改区域";
            this.btn_modiRegion.UseVisualStyleBackColor = true;
            this.btn_modiRegion.Click += new System.EventHandler(this.Btn_modiRegion_Click);
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(120, 6);
            this.btn_add.Margin = new System.Windows.Forms.Padding(4);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(95, 62);
            this.btn_add.TabIndex = 1;
            this.btn_add.Text = "添加";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.Btn_add_Click);
            // 
            // btn_selectColor
            // 
            this.btn_selectColor.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btn_selectColor.Location = new System.Drawing.Point(223, 6);
            this.btn_selectColor.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_selectColor.Name = "btn_selectColor";
            this.btn_selectColor.Size = new System.Drawing.Size(128, 31);
            this.btn_selectColor.TabIndex = 15;
            this.btn_selectColor.Text = "颜色选择";
            this.btn_selectColor.UseVisualStyleBackColor = false;
            this.btn_selectColor.Click += new System.EventHandler(this.Btn_selectColor_Click);
            // 
            // btn_del
            // 
            this.btn_del.Location = new System.Drawing.Point(121, 76);
            this.btn_del.Margin = new System.Windows.Forms.Padding(4);
            this.btn_del.Name = "btn_del";
            this.btn_del.Size = new System.Drawing.Size(93, 31);
            this.btn_del.TabIndex = 2;
            this.btn_del.Text = "删除";
            this.btn_del.UseVisualStyleBackColor = true;
            this.btn_del.Click += new System.EventHandler(this.Btn_del_Click);
            // 
            // ppgt_param
            // 
            this.ppgt_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_param.Location = new System.Drawing.Point(0, 0);
            this.ppgt_param.Margin = new System.Windows.Forms.Padding(4);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.Size = new System.Drawing.Size(353, 518);
            this.ppgt_param.TabIndex = 0;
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
            this.hWindow_Final1.Size = new System.Drawing.Size(1567, 1021);
            this.hWindow_Final1.TabIndex = 1;
            // 
            // FormFitCircleMethParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1933, 1021);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormFitCircleMethParam";
            this.Text = "FormFitCircleMethParam";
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
        private System.Windows.Forms.Button btn_loadImg;
        private System.Windows.Forms.CheckBox cbx_use;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.PropertyGrid ppgt_mainParam;
        private System.Windows.Forms.ComboBox cbx_fitType;
        private System.Windows.Forms.ListBox lbx_fitPointTypes;
        private System.Windows.Forms.Button btn_modiRegion;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_selectColor;
        private System.Windows.Forms.Button btn_del;
        private System.Windows.Forms.PropertyGrid ppgt_param;
        private ViewWindow.HWindow_Final hWindow_Final1;
        private System.Windows.Forms.Button btn_setSameParam;
    }
}