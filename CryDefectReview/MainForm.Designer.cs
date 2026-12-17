namespace CryDefectReview
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtn_setParam = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_saveParam = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_imgConvertSet = new System.Windows.Forms.ToolStripButton();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rbtn_id = new System.Windows.Forms.RadioButton();
            this.rbtn_recipeSearch = new System.Windows.Forms.RadioButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbtn_waferIDType = new System.Windows.Forms.RadioButton();
            this.rbtn_cassetIDType = new System.Windows.Forms.RadioButton();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpk_endTime = new System.Windows.Forms.DateTimePicker();
            this.dtpk_startTime = new System.Windows.Forms.DateTimePicker();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn_search = new System.Windows.Forms.Button();
            this.txt_searchMes = new System.Windows.Forms.TextBox();
            this.trvw_findWafers = new System.Windows.Forms.TreeView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.trev_reciewWaferList = new System.Windows.Forms.TreeView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.trvw_recordReviewList = new System.Windows.Forms.TreeView();
            this.gbx_operator = new System.Windows.Forms.GroupBox();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.logForm1 = new LogNetD.LogForm();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtn_setParam,
            this.tsbtn_saveParam,
            this.tsbtn_imgConvertSet});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1709, 25);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tsbtn_setParam
            // 
            this.tsbtn_setParam.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_setParam.Image")));
            this.tsbtn_setParam.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_setParam.Name = "tsbtn_setParam";
            this.tsbtn_setParam.Size = new System.Drawing.Size(76, 22);
            this.tsbtn_setParam.Text = "参数配置";
            this.tsbtn_setParam.Click += new System.EventHandler(this.tsbtn_setParam_Click);
            // 
            // tsbtn_saveParam
            // 
            this.tsbtn_saveParam.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_saveParam.Image")));
            this.tsbtn_saveParam.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_saveParam.Name = "tsbtn_saveParam";
            this.tsbtn_saveParam.Size = new System.Drawing.Size(76, 22);
            this.tsbtn_saveParam.Text = "保存配置";
            this.tsbtn_saveParam.Click += new System.EventHandler(this.tsbtn_saveParam_Click);
            // 
            // tsbtn_imgConvertSet
            // 
            this.tsbtn_imgConvertSet.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_imgConvertSet.Image")));
            this.tsbtn_imgConvertSet.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_imgConvertSet.Name = "tsbtn_imgConvertSet";
            this.tsbtn_imgConvertSet.Size = new System.Drawing.Size(76, 22);
            this.tsbtn_imgConvertSet.Text = "转码配置";
            this.tsbtn_imgConvertSet.Click += new System.EventHandler(this.tsbtn_imgConvertSet_Click);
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
            this.splitContainer1.Panel1.Controls.Add(this.tableLayoutPanel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gbx_operator);
            this.splitContainer1.Size = new System.Drawing.Size(1398, 816);
            this.splitContainer1.SplitterDistance = 202;
            this.splitContainer1.TabIndex = 3;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tabControl1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 43.5049F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56.4951F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(202, 816);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(196, 348);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "操作区";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.panel1, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.panel2, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.panel3, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.panel4, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.trvw_findWafers, 0, 4);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 17);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(190, 328);
            this.tableLayoutPanel2.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rbtn_id);
            this.panel1.Controls.Add(this.rbtn_recipeSearch);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 132);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(184, 26);
            this.panel1.TabIndex = 0;
            // 
            // rbtn_id
            // 
            this.rbtn_id.AutoSize = true;
            this.rbtn_id.Checked = true;
            this.rbtn_id.Location = new System.Drawing.Point(6, 6);
            this.rbtn_id.Name = "rbtn_id";
            this.rbtn_id.Size = new System.Drawing.Size(35, 16);
            this.rbtn_id.TabIndex = 1;
            this.rbtn_id.TabStop = true;
            this.rbtn_id.Text = "ID";
            this.rbtn_id.UseVisualStyleBackColor = true;
            // 
            // rbtn_recipeSearch
            // 
            this.rbtn_recipeSearch.AutoSize = true;
            this.rbtn_recipeSearch.Location = new System.Drawing.Point(58, 6);
            this.rbtn_recipeSearch.Name = "rbtn_recipeSearch";
            this.rbtn_recipeSearch.Size = new System.Drawing.Size(47, 16);
            this.rbtn_recipeSearch.TabIndex = 0;
            this.rbtn_recipeSearch.Text = "配方";
            this.rbtn_recipeSearch.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rbtn_waferIDType);
            this.panel2.Controls.Add(this.rbtn_cassetIDType);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 100);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(184, 26);
            this.panel2.TabIndex = 3;
            // 
            // rbtn_waferIDType
            // 
            this.rbtn_waferIDType.AutoSize = true;
            this.rbtn_waferIDType.Checked = true;
            this.rbtn_waferIDType.Location = new System.Drawing.Point(58, 9);
            this.rbtn_waferIDType.Name = "rbtn_waferIDType";
            this.rbtn_waferIDType.Size = new System.Drawing.Size(47, 16);
            this.rbtn_waferIDType.TabIndex = 2;
            this.rbtn_waferIDType.TabStop = true;
            this.rbtn_waferIDType.Text = "片号";
            this.rbtn_waferIDType.UseVisualStyleBackColor = true;
            // 
            // rbtn_cassetIDType
            // 
            this.rbtn_cassetIDType.AutoSize = true;
            this.rbtn_cassetIDType.Location = new System.Drawing.Point(6, 9);
            this.rbtn_cassetIDType.Name = "rbtn_cassetIDType";
            this.rbtn_cassetIDType.Size = new System.Drawing.Size(47, 16);
            this.rbtn_cassetIDType.TabIndex = 1;
            this.rbtn_cassetIDType.Text = "批号";
            this.rbtn_cassetIDType.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.dtpk_endTime);
            this.panel3.Controls.Add(this.dtpk_startTime);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 35);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(184, 59);
            this.panel3.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 12);
            this.label2.TabIndex = 3;
            this.label2.Text = "结束时间:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "起始时间:";
            // 
            // dtpk_endTime
            // 
            this.dtpk_endTime.Location = new System.Drawing.Point(70, 37);
            this.dtpk_endTime.Name = "dtpk_endTime";
            this.dtpk_endTime.Size = new System.Drawing.Size(111, 21);
            this.dtpk_endTime.TabIndex = 1;
            // 
            // dtpk_startTime
            // 
            this.dtpk_startTime.Location = new System.Drawing.Point(70, 6);
            this.dtpk_startTime.Name = "dtpk_startTime";
            this.dtpk_startTime.Size = new System.Drawing.Size(111, 21);
            this.dtpk_startTime.TabIndex = 0;
            this.dtpk_startTime.Value = new System.DateTime(2024, 7, 5, 0, 0, 0, 0);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btn_search);
            this.panel4.Controls.Add(this.txt_searchMes);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(3, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(184, 26);
            this.panel4.TabIndex = 5;
            // 
            // btn_search
            // 
            this.btn_search.Location = new System.Drawing.Point(3, 3);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(59, 21);
            this.btn_search.TabIndex = 2;
            this.btn_search.Text = "搜索";
            this.btn_search.UseVisualStyleBackColor = true;
            this.btn_search.Click += new System.EventHandler(this.btn_search_Click);
            // 
            // txt_searchMes
            // 
            this.txt_searchMes.Location = new System.Drawing.Point(71, 3);
            this.txt_searchMes.Name = "txt_searchMes";
            this.txt_searchMes.Size = new System.Drawing.Size(110, 21);
            this.txt_searchMes.TabIndex = 1;
            // 
            // trvw_findWafers
            // 
            this.trvw_findWafers.BackColor = System.Drawing.SystemColors.ControlDark;
            this.trvw_findWafers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trvw_findWafers.Location = new System.Drawing.Point(3, 164);
            this.trvw_findWafers.Name = "trvw_findWafers";
            this.trvw_findWafers.Size = new System.Drawing.Size(184, 161);
            this.trvw_findWafers.TabIndex = 6;
            this.trvw_findWafers.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.trvw_findWafers_NodeMouseDoubleClick_1);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(3, 357);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(196, 456);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.trev_reciewWaferList);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(188, 430);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "待复判片号";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // trev_reciewWaferList
            // 
            this.trev_reciewWaferList.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.trev_reciewWaferList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trev_reciewWaferList.Location = new System.Drawing.Point(3, 3);
            this.trev_reciewWaferList.Name = "trev_reciewWaferList";
            this.trev_reciewWaferList.Size = new System.Drawing.Size(182, 424);
            this.trev_reciewWaferList.TabIndex = 0;
            this.trev_reciewWaferList.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.trev_reciewWaferList_NodeMouseDoubleClick);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.trvw_recordReviewList);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(188, 430);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "历史料片";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // trvw_recordReviewList
            // 
            this.trvw_recordReviewList.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.trvw_recordReviewList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trvw_recordReviewList.Location = new System.Drawing.Point(3, 3);
            this.trvw_recordReviewList.Name = "trvw_recordReviewList";
            this.trvw_recordReviewList.Size = new System.Drawing.Size(182, 424);
            this.trvw_recordReviewList.TabIndex = 1;
            this.trvw_recordReviewList.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.trvw_recordReviewList_NodeMouseDoubleClick);
            // 
            // gbx_operator
            // 
            this.gbx_operator.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_operator.Location = new System.Drawing.Point(0, 0);
            this.gbx_operator.Name = "gbx_operator";
            this.gbx_operator.Size = new System.Drawing.Size(1192, 816);
            this.gbx_operator.TabIndex = 0;
            this.gbx_operator.TabStop = false;
            this.gbx_operator.Text = "操作窗体";
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer2.Location = new System.Drawing.Point(0, 25);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.splitContainer1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.logForm1);
            this.splitContainer2.Size = new System.Drawing.Size(1709, 816);
            this.splitContainer2.SplitterDistance = 1398;
            this.splitContainer2.TabIndex = 4;
            // 
            // logForm1
            // 
            this.logForm1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logForm1.font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.logForm1.ItemHeight = 17;
            this.logForm1.Location = new System.Drawing.Point(0, 0);
            this.logForm1.Margin = new System.Windows.Forms.Padding(0);
            this.logForm1.Name = "logForm1";
            this.logForm1.Size = new System.Drawing.Size(307, 816);
            this.logForm1.TabIndex = 1;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1709, 841);
            this.Controls.Add(this.splitContainer2);
            this.Controls.Add(this.toolStrip1);
            this.Name = "MainForm";
            this.Text = "OutlineReviewForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbtn_setParam;
        private System.Windows.Forms.ToolStripButton tsbtn_saveParam;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox gbx_operator;
        private System.Windows.Forms.TreeView trev_reciewWaferList;
        private System.Windows.Forms.ToolStripButton tsbtn_imgConvertSet;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private LogNetD.LogForm logForm1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TreeView trvw_recordReviewList;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rbtn_id;
        private System.Windows.Forms.RadioButton rbtn_recipeSearch;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rbtn_waferIDType;
        private System.Windows.Forms.RadioButton rbtn_cassetIDType;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpk_endTime;
        private System.Windows.Forms.DateTimePicker dtpk_startTime;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btn_search;
        private System.Windows.Forms.TextBox txt_searchMes;
        private System.Windows.Forms.TreeView trvw_findWafers;
    }
}

