namespace RecipeManager
{
    partial class ProjectManger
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
            this.txt_currentProject = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.splitContainer5 = new System.Windows.Forms.SplitContainer();
            this.btn_sort = new System.Windows.Forms.Button();
            this.btn_updateUI = new System.Windows.Forms.Button();
            this.trev_recipeList = new System.Windows.Forms.TreeView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.切换另一类型配方ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.btn_addNewProject = new System.Windows.Forms.Button();
            this.txt_newReceipeName = new System.Windows.Forms.TextBox();
            this.btn_tranRecipe = new System.Windows.Forms.Button();
            this.btnSetCurrentProject = new System.Windows.Forms.Button();
            this.btn_saveParam = new System.Windows.Forms.Button();
            this.button_Del = new System.Windows.Forms.Button();
            this.lbl_copyReceipe = new System.Windows.Forms.Label();
            this.ckb_isCopy = new System.Windows.Forms.CheckBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lbx_recipeSearch = new System.Windows.Forms.ListBox();
            this.txt_searchRecipe = new System.Windows.Forms.TextBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_WorkPath = new System.Windows.Forms.TextBox();
            this.btn_saveSolutionBasePath = new System.Windows.Forms.Button();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.tbc_inspectItem = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).BeginInit();
            this.splitContainer5.Panel1.SuspendLayout();
            this.splitContainer5.Panel2.SuspendLayout();
            this.splitContainer5.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tbc_inspectItem.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_currentProject
            // 
            this.txt_currentProject.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_currentProject.Font = new System.Drawing.Font("宋体", 18F);
            this.txt_currentProject.Location = new System.Drawing.Point(4, 22);
            this.txt_currentProject.Margin = new System.Windows.Forms.Padding(4);
            this.txt_currentProject.Name = "txt_currentProject";
            this.txt_currentProject.ReadOnly = true;
            this.txt_currentProject.Size = new System.Drawing.Size(274, 42);
            this.txt_currentProject.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.splitContainer4);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(213, 940);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "所有项目";
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.Location = new System.Drawing.Point(4, 22);
            this.splitContainer4.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.splitContainer5);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.trev_recipeList);
            this.splitContainer4.Size = new System.Drawing.Size(205, 914);
            this.splitContainer4.SplitterDistance = 44;
            this.splitContainer4.SplitterWidth = 5;
            this.splitContainer4.TabIndex = 1;
            // 
            // splitContainer5
            // 
            this.splitContainer5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer5.Location = new System.Drawing.Point(0, 0);
            this.splitContainer5.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer5.Name = "splitContainer5";
            // 
            // splitContainer5.Panel1
            // 
            this.splitContainer5.Panel1.Controls.Add(this.btn_sort);
            // 
            // splitContainer5.Panel2
            // 
            this.splitContainer5.Panel2.Controls.Add(this.btn_updateUI);
            this.splitContainer5.Size = new System.Drawing.Size(205, 44);
            this.splitContainer5.SplitterDistance = 133;
            this.splitContainer5.SplitterWidth = 5;
            this.splitContainer5.TabIndex = 1;
            // 
            // btn_sort
            // 
            this.btn_sort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_sort.Location = new System.Drawing.Point(0, 0);
            this.btn_sort.Margin = new System.Windows.Forms.Padding(4);
            this.btn_sort.Name = "btn_sort";
            this.btn_sort.Size = new System.Drawing.Size(133, 44);
            this.btn_sort.TabIndex = 0;
            this.btn_sort.Text = "排序";
            this.btn_sort.UseVisualStyleBackColor = true;
            this.btn_sort.Click += new System.EventHandler(this.btn_sort_Click);
            // 
            // btn_updateUI
            // 
            this.btn_updateUI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_updateUI.Location = new System.Drawing.Point(0, 0);
            this.btn_updateUI.Margin = new System.Windows.Forms.Padding(4);
            this.btn_updateUI.Name = "btn_updateUI";
            this.btn_updateUI.Size = new System.Drawing.Size(67, 44);
            this.btn_updateUI.TabIndex = 11;
            this.btn_updateUI.Text = "刷新";
            this.btn_updateUI.UseVisualStyleBackColor = true;
            this.btn_updateUI.Click += new System.EventHandler(this.btn_updateUI_Click);
            // 
            // trev_recipeList
            // 
            this.trev_recipeList.AllowDrop = true;
            this.trev_recipeList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.trev_recipeList.ContextMenuStrip = this.contextMenuStrip1;
            this.trev_recipeList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trev_recipeList.DrawMode = System.Windows.Forms.TreeViewDrawMode.OwnerDrawText;
            this.trev_recipeList.Font = new System.Drawing.Font("宋体", 9F);
            this.trev_recipeList.Indent = 25;
            this.trev_recipeList.ItemHeight = 20;
            this.trev_recipeList.Location = new System.Drawing.Point(0, 0);
            this.trev_recipeList.Margin = new System.Windows.Forms.Padding(4);
            this.trev_recipeList.Name = "trev_recipeList";
            this.trev_recipeList.Size = new System.Drawing.Size(205, 865);
            this.trev_recipeList.TabIndex = 0;
            this.trev_recipeList.DrawNode += new System.Windows.Forms.DrawTreeNodeEventHandler(this.trev_recipeList_DrawNode);
            this.trev_recipeList.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.trev_recipeList_ItemDrag);
            this.trev_recipeList.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.trev_recipeList_AfterSelect);
            this.trev_recipeList.DragDrop += new System.Windows.Forms.DragEventHandler(this.trev_recipeList_DragDrop);
            this.trev_recipeList.DragEnter += new System.Windows.Forms.DragEventHandler(this.trev_recipeList_DragEnter);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.切换另一类型配方ToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(199, 28);
            // 
            // 切换另一类型配方ToolStripMenuItem
            // 
            this.切换另一类型配方ToolStripMenuItem.Name = "切换另一类型配方ToolStripMenuItem";
            this.切换另一类型配方ToolStripMenuItem.Size = new System.Drawing.Size(198, 24);
            this.切换另一类型配方ToolStripMenuItem.Text = "切换另一类型配方";
            this.切换另一类型配方ToolStripMenuItem.Click += new System.EventHandler(this.切换另一类型配方ToolStripMenuItem_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.splitContainer3);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(4, 429);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(282, 507);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "项目操作";
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer3.Location = new System.Drawing.Point(4, 22);
            this.splitContainer3.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.btn_addNewProject);
            this.splitContainer3.Panel1.Controls.Add(this.txt_newReceipeName);
            this.splitContainer3.Panel1.Controls.Add(this.btn_tranRecipe);
            this.splitContainer3.Panel1.Controls.Add(this.btnSetCurrentProject);
            this.splitContainer3.Panel1.Controls.Add(this.btn_saveParam);
            this.splitContainer3.Panel1.Controls.Add(this.button_Del);
            this.splitContainer3.Panel1.Controls.Add(this.lbl_copyReceipe);
            this.splitContainer3.Panel1.Controls.Add(this.ckb_isCopy);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.groupBox5);
            this.splitContainer3.Size = new System.Drawing.Size(274, 481);
            this.splitContainer3.SplitterDistance = 217;
            this.splitContainer3.SplitterWidth = 5;
            this.splitContainer3.TabIndex = 14;
            // 
            // btn_addNewProject
            // 
            this.btn_addNewProject.Location = new System.Drawing.Point(4, 44);
            this.btn_addNewProject.Margin = new System.Windows.Forms.Padding(4);
            this.btn_addNewProject.Name = "btn_addNewProject";
            this.btn_addNewProject.Size = new System.Drawing.Size(75, 54);
            this.btn_addNewProject.TabIndex = 4;
            this.btn_addNewProject.Text = "新增项目";
            this.btn_addNewProject.UseVisualStyleBackColor = true;
            this.btn_addNewProject.Click += new System.EventHandler(this.btnAddNewProject_Click);
            // 
            // txt_newReceipeName
            // 
            this.txt_newReceipeName.Location = new System.Drawing.Point(3, 12);
            this.txt_newReceipeName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_newReceipeName.Name = "txt_newReceipeName";
            this.txt_newReceipeName.Size = new System.Drawing.Size(227, 25);
            this.txt_newReceipeName.TabIndex = 8;
            // 
            // btn_tranRecipe
            // 
            this.btn_tranRecipe.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_tranRecipe.Location = new System.Drawing.Point(206, 195);
            this.btn_tranRecipe.Margin = new System.Windows.Forms.Padding(4);
            this.btn_tranRecipe.Name = "btn_tranRecipe";
            this.btn_tranRecipe.Size = new System.Drawing.Size(61, 41);
            this.btn_tranRecipe.TabIndex = 13;
            this.btn_tranRecipe.Text = "转换配方";
            this.btn_tranRecipe.UseVisualStyleBackColor = true;
            this.btn_tranRecipe.Visible = false;
            this.btn_tranRecipe.Click += new System.EventHandler(this.btn_tranRecipe_Click);
            // 
            // btnSetCurrentProject
            // 
            this.btnSetCurrentProject.Location = new System.Drawing.Point(4, 105);
            this.btnSetCurrentProject.Margin = new System.Windows.Forms.Padding(4);
            this.btnSetCurrentProject.Name = "btnSetCurrentProject";
            this.btnSetCurrentProject.Size = new System.Drawing.Size(89, 38);
            this.btnSetCurrentProject.TabIndex = 5;
            this.btnSetCurrentProject.Text = "加载";
            this.btnSetCurrentProject.UseVisualStyleBackColor = true;
            this.btnSetCurrentProject.Click += new System.EventHandler(this.btnSetCurrentProject_Click);
            // 
            // btn_saveParam
            // 
            this.btn_saveParam.Location = new System.Drawing.Point(4, 148);
            this.btn_saveParam.Margin = new System.Windows.Forms.Padding(4);
            this.btn_saveParam.Name = "btn_saveParam";
            this.btn_saveParam.Size = new System.Drawing.Size(192, 41);
            this.btn_saveParam.TabIndex = 12;
            this.btn_saveParam.Text = "保存参数";
            this.btn_saveParam.UseVisualStyleBackColor = true;
            this.btn_saveParam.Click += new System.EventHandler(this.btn_saveParam_Click);
            // 
            // button_Del
            // 
            this.button_Del.Location = new System.Drawing.Point(101, 105);
            this.button_Del.Margin = new System.Windows.Forms.Padding(4);
            this.button_Del.Name = "button_Del";
            this.button_Del.Size = new System.Drawing.Size(95, 38);
            this.button_Del.TabIndex = 6;
            this.button_Del.Text = "删除";
            this.button_Del.UseVisualStyleBackColor = true;
            this.button_Del.Click += new System.EventHandler(this.button_Del_Click);
            // 
            // lbl_copyReceipe
            // 
            this.lbl_copyReceipe.AutoSize = true;
            this.lbl_copyReceipe.Location = new System.Drawing.Point(88, 72);
            this.lbl_copyReceipe.Name = "lbl_copyReceipe";
            this.lbl_copyReceipe.Size = new System.Drawing.Size(39, 15);
            this.lbl_copyReceipe.TabIndex = 9;
            this.lbl_copyReceipe.Text = "null";
            // 
            // ckb_isCopy
            // 
            this.ckb_isCopy.AutoSize = true;
            this.ckb_isCopy.Font = new System.Drawing.Font("宋体", 8F);
            this.ckb_isCopy.Location = new System.Drawing.Point(85, 44);
            this.ckb_isCopy.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ckb_isCopy.Name = "ckb_isCopy";
            this.ckb_isCopy.Size = new System.Drawing.Size(57, 18);
            this.ckb_isCopy.TabIndex = 10;
            this.ckb_isCopy.Text = "复制";
            this.ckb_isCopy.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.lbx_recipeSearch);
            this.groupBox5.Controls.Add(this.txt_searchRecipe);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Location = new System.Drawing.Point(0, 0);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox5.Size = new System.Drawing.Size(274, 259);
            this.groupBox5.TabIndex = 0;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "配方搜索";
            // 
            // lbx_recipeSearch
            // 
            this.lbx_recipeSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_recipeSearch.FormattingEnabled = true;
            this.lbx_recipeSearch.ItemHeight = 15;
            this.lbx_recipeSearch.Location = new System.Drawing.Point(4, 22);
            this.lbx_recipeSearch.Margin = new System.Windows.Forms.Padding(4);
            this.lbx_recipeSearch.Name = "lbx_recipeSearch";
            this.lbx_recipeSearch.Size = new System.Drawing.Size(266, 233);
            this.lbx_recipeSearch.TabIndex = 1;
            this.lbx_recipeSearch.Click += new System.EventHandler(this.lbx_recipeSearch_Click);
            // 
            // txt_searchRecipe
            // 
            this.txt_searchRecipe.Location = new System.Drawing.Point(80, -5);
            this.txt_searchRecipe.Margin = new System.Windows.Forms.Padding(4);
            this.txt_searchRecipe.Name = "txt_searchRecipe";
            this.txt_searchRecipe.Size = new System.Drawing.Size(161, 25);
            this.txt_searchRecipe.TabIndex = 0;
            this.txt_searchRecipe.TextChanged += new System.EventHandler(this.txt_searchRecipe_TextChanged);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tableLayoutPanel2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(508, 974);
            this.splitContainer1.SplitterDistance = 29;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28.87828F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 71.12172F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.textBox_WorkPath, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btn_saveSolutionBasePath, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(508, 29);
            this.tableLayoutPanel2.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(4, 0);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 29);
            this.label2.TabIndex = 0;
            this.label2.Text = "配方基础路径:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // textBox_WorkPath
            // 
            this.textBox_WorkPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox_WorkPath.Location = new System.Drawing.Point(119, 4);
            this.textBox_WorkPath.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_WorkPath.Name = "textBox_WorkPath";
            this.textBox_WorkPath.Size = new System.Drawing.Size(276, 25);
            this.textBox_WorkPath.TabIndex = 1;
            this.textBox_WorkPath.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_saveSolutionBasePath
            // 
            this.btn_saveSolutionBasePath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_saveSolutionBasePath.Location = new System.Drawing.Point(402, 2);
            this.btn_saveSolutionBasePath.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_saveSolutionBasePath.Name = "btn_saveSolutionBasePath";
            this.btn_saveSolutionBasePath.Size = new System.Drawing.Size(103, 25);
            this.btn_saveSolutionBasePath.TabIndex = 4;
            this.btn_saveSolutionBasePath.Text = "S";
            this.btn_saveSolutionBasePath.UseVisualStyleBackColor = true;
            this.btn_saveSolutionBasePath.Click += new System.EventHandler(this.btn_saveSolutionBasePath_Click);
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.groupBox1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer2.Size = new System.Drawing.Size(508, 940);
            this.splitContainer2.SplitterDistance = 213;
            this.splitContainer2.SplitterWidth = 5;
            this.splitContainer2.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.groupBox4, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.groupBox3, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35.38231F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 54.72264F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(290, 940);
            this.tableLayoutPanel1.TabIndex = 6;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.tbc_inspectItem);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox4.Location = new System.Drawing.Point(3, 95);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox4.Size = new System.Drawing.Size(284, 328);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "圆饼图";
            // 
            // tbc_inspectItem
            // 
            this.tbc_inspectItem.Controls.Add(this.tabPage1);
            this.tbc_inspectItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_inspectItem.Location = new System.Drawing.Point(3, 20);
            this.tbc_inspectItem.Margin = new System.Windows.Forms.Padding(4);
            this.tbc_inspectItem.Name = "tbc_inspectItem";
            this.tbc_inspectItem.SelectedIndex = 0;
            this.tbc_inspectItem.Size = new System.Drawing.Size(278, 306);
            this.tbc_inspectItem.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage1.Size = new System.Drawing.Size(270, 277);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txt_currentProject);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(4, 4);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.Size = new System.Drawing.Size(282, 85);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "当前项目";
            // 
            // ProjectManger
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ProjectManger";
            this.Size = new System.Drawing.Size(508, 974);
            this.groupBox1.ResumeLayout(false);
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            this.splitContainer5.Panel1.ResumeLayout(false);
            this.splitContainer5.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).EndInit();
            this.splitContainer5.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel1.PerformLayout();
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.tbc_inspectItem.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox txt_currentProject;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_addNewProject;
        private System.Windows.Forms.Button btnSetCurrentProject;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TextBox textBox_WorkPath;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button_Del;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txt_newReceipeName;
        private System.Windows.Forms.CheckBox ckb_isCopy;
        private System.Windows.Forms.Label lbl_copyReceipe;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btn_saveSolutionBasePath;
        private System.Windows.Forms.Button btn_updateUI;
        private System.Windows.Forms.Button btn_saveParam;
        private System.Windows.Forms.TabControl tbc_inspectItem;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button btn_tranRecipe;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txt_searchRecipe;
        private System.Windows.Forms.ListBox lbx_recipeSearch;
        private System.Windows.Forms.TreeView trev_recipeList;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.Button btn_sort;
        private System.Windows.Forms.SplitContainer splitContainer5;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 切换另一类型配方ToolStripMenuItem;
    }
}