namespace InspectionSystem
{
    partial class FormGoldenResultShow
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
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.cbx_processResults = new System.Windows.Forms.ComboBox();
            this.txt_newItemName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_del = new System.Windows.Forms.Button();
            this.btn_add = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_show = new System.Windows.Forms.Button();
            this.cbx_itemVarition = new System.Windows.Forms.ComboBox();
            this.cbx_inspectItem = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbx_variationModels = new System.Windows.Forms.ComboBox();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ppgt_VariaParam = new System.Windows.Forms.PropertyGrid();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ppgt_varitionItemParam = new System.Windows.Forms.PropertyGrid();
            this.btn_saveParam = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.hWindow_Mean = new ViewWindow.HWindow_Final();
            this.hWindow_main = new ViewWindow.HWindow_Final();
            this.btn_modiEdgeRegion = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer1.Size = new System.Drawing.Size(1597, 750);
            this.splitContainer1.SplitterDistance = 312;
            this.splitContainer1.TabIndex = 0;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.btn_modiEdgeRegion);
            this.splitContainer2.Panel1.Controls.Add(this.cbx_processResults);
            this.splitContainer2.Panel1.Controls.Add(this.txt_newItemName);
            this.splitContainer2.Panel1.Controls.Add(this.label4);
            this.splitContainer2.Panel1.Controls.Add(this.btn_del);
            this.splitContainer2.Panel1.Controls.Add(this.btn_add);
            this.splitContainer2.Panel1.Controls.Add(this.label1);
            this.splitContainer2.Panel1.Controls.Add(this.label3);
            this.splitContainer2.Panel1.Controls.Add(this.btn_show);
            this.splitContainer2.Panel1.Controls.Add(this.cbx_itemVarition);
            this.splitContainer2.Panel1.Controls.Add(this.cbx_inspectItem);
            this.splitContainer2.Panel1.Controls.Add(this.label2);
            this.splitContainer2.Panel1.Controls.Add(this.cbx_variationModels);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.splitContainer3);
            this.splitContainer2.Size = new System.Drawing.Size(312, 750);
            this.splitContainer2.SplitterDistance = 160;
            this.splitContainer2.TabIndex = 7;
            // 
            // cbx_processResults
            // 
            this.cbx_processResults.FormattingEnabled = true;
            this.cbx_processResults.Location = new System.Drawing.Point(143, 91);
            this.cbx_processResults.Name = "cbx_processResults";
            this.cbx_processResults.Size = new System.Drawing.Size(166, 20);
            this.cbx_processResults.TabIndex = 11;
            this.cbx_processResults.SelectedIndexChanged += new System.EventHandler(this.cbx_processResults_SelectedIndexChanged);
            // 
            // txt_newItemName
            // 
            this.txt_newItemName.Location = new System.Drawing.Point(199, 135);
            this.txt_newItemName.Name = "txt_newItemName";
            this.txt_newItemName.Size = new System.Drawing.Size(110, 21);
            this.txt_newItemName.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(141, 139);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 12);
            this.label4.TabIndex = 9;
            this.label4.Text = "新项名称：";
            // 
            // btn_del
            // 
            this.btn_del.Location = new System.Drawing.Point(230, 115);
            this.btn_del.Name = "btn_del";
            this.btn_del.Size = new System.Drawing.Size(79, 20);
            this.btn_del.TabIndex = 8;
            this.btn_del.Text = "删除";
            this.btn_del.UseVisualStyleBackColor = true;
            this.btn_del.Click += new System.EventHandler(this.btn_del_Click);
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(143, 115);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(81, 20);
            this.btn_add.TabIndex = 7;
            this.btn_add.Text = "添加";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "检测项:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 12);
            this.label3.TabIndex = 6;
            this.label3.Text = "子项名称:";
            // 
            // btn_show
            // 
            this.btn_show.Location = new System.Drawing.Point(143, 5);
            this.btn_show.Name = "btn_show";
            this.btn_show.Size = new System.Drawing.Size(166, 78);
            this.btn_show.TabIndex = 0;
            this.btn_show.Text = "展示";
            this.btn_show.UseVisualStyleBackColor = true;
            this.btn_show.Click += new System.EventHandler(this.btn_show_Click);
            // 
            // cbx_itemVarition
            // 
            this.cbx_itemVarition.FormattingEnabled = true;
            this.cbx_itemVarition.Location = new System.Drawing.Point(7, 106);
            this.cbx_itemVarition.Name = "cbx_itemVarition";
            this.cbx_itemVarition.Size = new System.Drawing.Size(121, 20);
            this.cbx_itemVarition.TabIndex = 5;
            this.cbx_itemVarition.SelectedIndexChanged += new System.EventHandler(this.cbx_itemVarition_SelectedIndexChanged);
            // 
            // cbx_inspectItem
            // 
            this.cbx_inspectItem.FormattingEnabled = true;
            this.cbx_inspectItem.Location = new System.Drawing.Point(7, 22);
            this.cbx_inspectItem.Name = "cbx_inspectItem";
            this.cbx_inspectItem.Size = new System.Drawing.Size(121, 20);
            this.cbx_inspectItem.TabIndex = 1;
            this.cbx_inspectItem.SelectedIndexChanged += new System.EventHandler(this.cbx_inspectItem_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 12);
            this.label2.TabIndex = 4;
            this.label2.Text = "差异项:";
            // 
            // cbx_variationModels
            // 
            this.cbx_variationModels.FormattingEnabled = true;
            this.cbx_variationModels.Location = new System.Drawing.Point(8, 63);
            this.cbx_variationModels.Name = "cbx_variationModels";
            this.cbx_variationModels.Size = new System.Drawing.Size(121, 20);
            this.cbx_variationModels.TabIndex = 3;
            this.cbx_variationModels.SelectedIndexChanged += new System.EventHandler(this.cbx_variationModels_SelectedIndexChanged);
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.splitContainer4);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.btn_saveParam);
            this.splitContainer3.Size = new System.Drawing.Size(312, 586);
            this.splitContainer3.SplitterDistance = 532;
            this.splitContainer3.TabIndex = 3;
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.Location = new System.Drawing.Point(0, 0);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.groupBox2);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer4.Size = new System.Drawing.Size(312, 532);
            this.splitContainer4.SplitterDistance = 242;
            this.splitContainer4.TabIndex = 3;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ppgt_VariaParam);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(312, 242);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "差异项参数";
            // 
            // ppgt_VariaParam
            // 
            this.ppgt_VariaParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_VariaParam.Location = new System.Drawing.Point(3, 17);
            this.ppgt_VariaParam.Name = "ppgt_VariaParam";
            this.ppgt_VariaParam.Size = new System.Drawing.Size(306, 222);
            this.ppgt_VariaParam.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ppgt_varitionItemParam);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(312, 286);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "子项参数";
            // 
            // ppgt_varitionItemParam
            // 
            this.ppgt_varitionItemParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_varitionItemParam.Location = new System.Drawing.Point(3, 17);
            this.ppgt_varitionItemParam.Name = "ppgt_varitionItemParam";
            this.ppgt_varitionItemParam.Size = new System.Drawing.Size(306, 266);
            this.ppgt_varitionItemParam.TabIndex = 2;
            // 
            // btn_saveParam
            // 
            this.btn_saveParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_saveParam.Location = new System.Drawing.Point(0, 0);
            this.btn_saveParam.Name = "btn_saveParam";
            this.btn_saveParam.Size = new System.Drawing.Size(312, 50);
            this.btn_saveParam.TabIndex = 1;
            this.btn_saveParam.Text = "设置并保存";
            this.btn_saveParam.UseVisualStyleBackColor = true;
            this.btn_saveParam.Click += new System.EventHandler(this.btn_saveParam_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.hWindow_Mean, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.hWindow_main, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1281, 750);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // hWindow_Mean
            // 
            this.hWindow_Mean.AllowDrop = true;
            this.hWindow_Mean.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Mean.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Mean.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Mean.IsbarVisible = true;
            this.hWindow_Mean.Location = new System.Drawing.Point(643, 3);
            this.hWindow_Mean.Name = "hWindow_Mean";
            this.hWindow_Mean.Size = new System.Drawing.Size(635, 744);
            this.hWindow_Mean.TabIndex = 3;
            // 
            // hWindow_main
            // 
            this.hWindow_main.AllowDrop = true;
            this.hWindow_main.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_main.IsbarVisible = true;
            this.hWindow_main.Location = new System.Drawing.Point(3, 3);
            this.hWindow_main.Name = "hWindow_main";
            this.hWindow_main.Size = new System.Drawing.Size(634, 744);
            this.hWindow_main.TabIndex = 2;
            // 
            // btn_modiEdgeRegion
            // 
            this.btn_modiEdgeRegion.Location = new System.Drawing.Point(7, 131);
            this.btn_modiEdgeRegion.Name = "btn_modiEdgeRegion";
            this.btn_modiEdgeRegion.Size = new System.Drawing.Size(122, 24);
            this.btn_modiEdgeRegion.TabIndex = 12;
            this.btn_modiEdgeRegion.Text = "修改默认边缘区";
            this.btn_modiEdgeRegion.UseVisualStyleBackColor = true;
            this.btn_modiEdgeRegion.Click += new System.EventHandler(this.btn_modiEdgeRegion_Click);
            // 
            // FormGoldenResultShow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1597, 750);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormGoldenResultShow";
            this.Text = "FormGoldenResultShow";
            this.Load += new System.EventHandler(this.FormGoldenResultShow_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private ViewWindow.HWindow_Final hWindow_Mean;
        private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.Button btn_show;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbx_variationModels;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbx_inspectItem;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbx_itemVarition;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.PropertyGrid ppgt_varitionItemParam;
        private System.Windows.Forms.Button btn_saveParam;
        private System.Windows.Forms.TextBox txt_newItemName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_del;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.ComboBox cbx_processResults;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.PropertyGrid ppgt_VariaParam;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_modiEdgeRegion;
    }
}