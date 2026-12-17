namespace InspectionSystem
{
    partial class DefectFlow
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
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.btn_methConfig = new System.Windows.Forms.Button();
            this.ppgt_platParam = new System.Windows.Forms.PropertyGrid();
            this.button1 = new System.Windows.Forms.Button();
            this.PlayBackTest_Button = new System.Windows.Forms.Button();
            this.ModelButton = new System.Windows.Forms.Button();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.gbx_inspectItemSet = new System.Windows.Forms.GroupBox();
            this.clbx_inspectItems = new System.Windows.Forms.CheckedListBox();
            this.gbx_useVariationModel = new System.Windows.Forms.GroupBox();
            this.clbx_variaModel = new System.Windows.Forms.CheckedListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.clbx_matchItems = new System.Windows.Forms.CheckedListBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cbx_inspectItem = new System.Windows.Forms.ComboBox();
            this.btn_saveParam = new System.Windows.Forms.Button();
            this.btn_LoadJudge = new System.Windows.Forms.Button();
            this.btn_loadMatch = new System.Windows.Forms.Button();
            this.btn_loadInspect = new System.Windows.Forms.Button();
            this.ProductSelectTabPage = new System.Windows.Forms.TabControl();
            this.tabPage6.SuspendLayout();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.gbx_inspectItemSet.SuspendLayout();
            this.gbx_useVariationModel.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.ProductSelectTabPage.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.btn_methConfig);
            this.tabPage6.Controls.Add(this.ppgt_platParam);
            this.tabPage6.Controls.Add(this.button1);
            this.tabPage6.Controls.Add(this.PlayBackTest_Button);
            this.tabPage6.Controls.Add(this.ModelButton);
            this.tabPage6.Location = new System.Drawing.Point(4, 29);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tabPage6.Size = new System.Drawing.Size(972, 386);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "其它";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // btn_methConfig
            // 
            this.btn_methConfig.Location = new System.Drawing.Point(301, 20);
            this.btn_methConfig.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_methConfig.Name = "btn_methConfig";
            this.btn_methConfig.Size = new System.Drawing.Size(127, 40);
            this.btn_methConfig.TabIndex = 6;
            this.btn_methConfig.Text = "检测项配置";
            this.btn_methConfig.UseVisualStyleBackColor = true;
            this.btn_methConfig.Click += new System.EventHandler(this.btn_methConfig_Click);
            // 
            // ppgt_platParam
            // 
            this.ppgt_platParam.Dock = System.Windows.Forms.DockStyle.Right;
            this.ppgt_platParam.Location = new System.Drawing.Point(716, 3);
            this.ppgt_platParam.Name = "ppgt_platParam";
            this.ppgt_platParam.Size = new System.Drawing.Size(253, 380);
            this.ppgt_platParam.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(165, 20);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(111, 40);
            this.button1.TabIndex = 4;
            this.button1.Text = "功能编辑";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // PlayBackTest_Button
            // 
            this.PlayBackTest_Button.BackColor = System.Drawing.Color.Transparent;
            this.PlayBackTest_Button.Location = new System.Drawing.Point(22, 94);
            this.PlayBackTest_Button.Name = "PlayBackTest_Button";
            this.PlayBackTest_Button.Size = new System.Drawing.Size(254, 40);
            this.PlayBackTest_Button.TabIndex = 2;
            this.PlayBackTest_Button.Text = "检测效果测试";
            this.PlayBackTest_Button.UseVisualStyleBackColor = false;
            this.PlayBackTest_Button.Click += new System.EventHandler(this.PlayBackTest_Button_Click);
            // 
            // ModelButton
            // 
            this.ModelButton.Location = new System.Drawing.Point(22, 20);
            this.ModelButton.Name = "ModelButton";
            this.ModelButton.Size = new System.Drawing.Size(111, 40);
            this.ModelButton.TabIndex = 0;
            this.ModelButton.Text = "创建模板";
            this.ModelButton.UseVisualStyleBackColor = true;
            this.ModelButton.Click += new System.EventHandler(this.ModelButton_Click);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.splitContainer1);
            this.tabPage4.Location = new System.Drawing.Point(4, 29);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(972, 386);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "检测分析设定";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tableLayoutPanel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.label9);
            this.splitContainer1.Panel2.Controls.Add(this.cbx_inspectItem);
            this.splitContainer1.Panel2.Controls.Add(this.btn_saveParam);
            this.splitContainer1.Panel2.Controls.Add(this.btn_LoadJudge);
            this.splitContainer1.Panel2.Controls.Add(this.btn_loadMatch);
            this.splitContainer1.Panel2.Controls.Add(this.btn_loadInspect);
            this.splitContainer1.Size = new System.Drawing.Size(972, 386);
            this.splitContainer1.SplitterDistance = 291;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 12;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.Controls.Add(this.gbx_inspectItemSet, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.gbx_useVariationModel, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(972, 291);
            this.tableLayoutPanel1.TabIndex = 11;
            // 
            // gbx_inspectItemSet
            // 
            this.gbx_inspectItemSet.Controls.Add(this.clbx_inspectItems);
            this.gbx_inspectItemSet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_inspectItemSet.Location = new System.Drawing.Point(3, 3);
            this.gbx_inspectItemSet.Name = "gbx_inspectItemSet";
            this.gbx_inspectItemSet.Size = new System.Drawing.Size(285, 285);
            this.gbx_inspectItemSet.TabIndex = 5;
            this.gbx_inspectItemSet.TabStop = false;
            this.gbx_inspectItemSet.Text = "检测项启用设定";
            // 
            // clbx_inspectItems
            // 
            this.clbx_inspectItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbx_inspectItems.FormattingEnabled = true;
            this.clbx_inspectItems.Location = new System.Drawing.Point(3, 25);
            this.clbx_inspectItems.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.clbx_inspectItems.Name = "clbx_inspectItems";
            this.clbx_inspectItems.Size = new System.Drawing.Size(279, 257);
            this.clbx_inspectItems.TabIndex = 0;
            // 
            // gbx_useVariationModel
            // 
            this.gbx_useVariationModel.Controls.Add(this.clbx_variaModel);
            this.gbx_useVariationModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_useVariationModel.Location = new System.Drawing.Point(294, 3);
            this.gbx_useVariationModel.Name = "gbx_useVariationModel";
            this.gbx_useVariationModel.Size = new System.Drawing.Size(285, 285);
            this.gbx_useVariationModel.TabIndex = 10;
            this.gbx_useVariationModel.TabStop = false;
            this.gbx_useVariationModel.Text = "差异对比启用设定";
            // 
            // clbx_variaModel
            // 
            this.clbx_variaModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbx_variaModel.FormattingEnabled = true;
            this.clbx_variaModel.Location = new System.Drawing.Point(3, 25);
            this.clbx_variaModel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.clbx_variaModel.Name = "clbx_variaModel";
            this.clbx_variaModel.Size = new System.Drawing.Size(279, 257);
            this.clbx_variaModel.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.clbx_matchItems);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(584, 2);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(386, 287);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "定位项";
            // 
            // clbx_matchItems
            // 
            this.clbx_matchItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbx_matchItems.FormattingEnabled = true;
            this.clbx_matchItems.Location = new System.Drawing.Point(2, 24);
            this.clbx_matchItems.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.clbx_matchItems.Name = "clbx_matchItems";
            this.clbx_matchItems.Size = new System.Drawing.Size(382, 261);
            this.clbx_matchItems.TabIndex = 2;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(2, 15);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 19);
            this.label9.TabIndex = 2;
            this.label9.Text = "检测项:";
            // 
            // cbx_inspectItem
            // 
            this.cbx_inspectItem.FormattingEnabled = true;
            this.cbx_inspectItem.Location = new System.Drawing.Point(82, 13);
            this.cbx_inspectItem.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbx_inspectItem.Name = "cbx_inspectItem";
            this.cbx_inspectItem.Size = new System.Drawing.Size(106, 27);
            this.cbx_inspectItem.TabIndex = 1;
            this.cbx_inspectItem.SelectedIndexChanged += new System.EventHandler(this.cbx_inspectItem_SelectedIndexChanged);
            // 
            // btn_saveParam
            // 
            this.btn_saveParam.Location = new System.Drawing.Point(799, 3);
            this.btn_saveParam.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_saveParam.Name = "btn_saveParam";
            this.btn_saveParam.Size = new System.Drawing.Size(160, 43);
            this.btn_saveParam.TabIndex = 9;
            this.btn_saveParam.Text = "保存设置";
            this.btn_saveParam.UseVisualStyleBackColor = true;
            this.btn_saveParam.Click += new System.EventHandler(this.button2_Click);
            // 
            // btn_LoadJudge
            // 
            this.btn_LoadJudge.Location = new System.Drawing.Point(207, 3);
            this.btn_LoadJudge.Name = "btn_LoadJudge";
            this.btn_LoadJudge.Size = new System.Drawing.Size(145, 43);
            this.btn_LoadJudge.TabIndex = 0;
            this.btn_LoadJudge.Text = "分析条件设定";
            this.btn_LoadJudge.UseVisualStyleBackColor = true;
            this.btn_LoadJudge.Click += new System.EventHandler(this.ImageAnalysisSet1_Click);
            // 
            // btn_loadMatch
            // 
            this.btn_loadMatch.Location = new System.Drawing.Point(510, 3);
            this.btn_loadMatch.Name = "btn_loadMatch";
            this.btn_loadMatch.Size = new System.Drawing.Size(160, 43);
            this.btn_loadMatch.TabIndex = 0;
            this.btn_loadMatch.Text = "匹配条件设定";
            this.btn_loadMatch.UseVisualStyleBackColor = true;
            this.btn_loadMatch.Click += new System.EventHandler(this.btn_loadMatch_Click);
            // 
            // btn_loadInspect
            // 
            this.btn_loadInspect.Location = new System.Drawing.Point(363, 3);
            this.btn_loadInspect.Name = "btn_loadInspect";
            this.btn_loadInspect.Size = new System.Drawing.Size(137, 43);
            this.btn_loadInspect.TabIndex = 0;
            this.btn_loadInspect.Text = "检测条件设定";
            this.btn_loadInspect.UseVisualStyleBackColor = true;
            this.btn_loadInspect.Click += new System.EventHandler(this.ImageDetectionSet1_Click);
            // 
            // ProductSelectTabPage
            // 
            this.ProductSelectTabPage.Controls.Add(this.tabPage4);
            this.ProductSelectTabPage.Controls.Add(this.tabPage6);
            this.ProductSelectTabPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ProductSelectTabPage.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ProductSelectTabPage.Location = new System.Drawing.Point(0, 0);
            this.ProductSelectTabPage.Name = "ProductSelectTabPage";
            this.ProductSelectTabPage.SelectedIndex = 0;
            this.ProductSelectTabPage.Size = new System.Drawing.Size(980, 419);
            this.ProductSelectTabPage.TabIndex = 0;
            // 
            // DefectFlow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 419);
            this.Controls.Add(this.ProductSelectTabPage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "DefectFlow";
            this.Text = "检测流程选择";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DefectFlow_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.DefectFlow_FormClosed);
            this.Load += new System.EventHandler(this.DefectFlow_Load);
            this.tabPage6.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.gbx_inspectItemSet.ResumeLayout(false);
            this.gbx_useVariationModel.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.ProductSelectTabPage.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.Button PlayBackTest_Button;
        private System.Windows.Forms.Button ModelButton;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Button btn_LoadJudge;
        private System.Windows.Forms.Button btn_loadInspect;
        private System.Windows.Forms.TabControl ProductSelectTabPage;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbx_inspectItem;
        private System.Windows.Forms.Button btn_loadMatch;
        private System.Windows.Forms.GroupBox gbx_inspectItemSet;
        private System.Windows.Forms.Button btn_saveParam;
        private System.Windows.Forms.GroupBox gbx_useVariationModel;
        private System.Windows.Forms.PropertyGrid ppgt_platParam;
        private System.Windows.Forms.Button btn_methConfig;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.CheckedListBox clbx_inspectItems;
        private System.Windows.Forms.CheckedListBox clbx_variaModel;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckedListBox clbx_matchItems;
    }
}