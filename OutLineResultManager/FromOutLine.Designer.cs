
using System.Windows.Forms;

namespace OutLineResultManager
{
    partial class FromOutLine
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
        #region 隐藏关闭按钮的代码
        private const int CP_NOCLOSE_BUTTON = 0x200;
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams myCp = base.CreateParams;
                myCp.ClassStyle = myCp.ClassStyle | CP_NOCLOSE_BUTTON;
                return myCp;
            }
        }
        # endregion
        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FromOutLine));
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("节点0");
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbtn_Upload = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_setClient = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_setCombineClient = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_paramSet = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_imgConvertSet = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbtn_exitSystem = new System.Windows.Forms.ToolStripButton();
            this.tsbtn_ClearWindow = new System.Windows.Forms.ToolStripButton();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.treeView_cassets = new System.Windows.Forms.TreeView();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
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
            this.lsw_findItem = new System.Windows.Forms.ListView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbx_waitCombineWafer = new System.Windows.Forms.ListBox();
            this.logForm1 = new LogNetD.LogForm();
            this.ctms_RemovedCasset = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ceshiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.ctms_RemovedCasset.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbtn_Upload,
            this.tsbtn_setClient,
            this.tsbtn_setCombineClient,
            this.toolStripSeparator2,
            this.toolStripButton2,
            this.tsbtn_paramSet,
            this.toolStripButton1,
            this.tsbtn_imgConvertSet,
            this.toolStripSeparator1,
            this.tsbtn_exitSystem,
            this.tsbtn_ClearWindow});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1710, 27);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "多档网络配置";
            // 
            // tsbtn_Upload
            // 
            this.tsbtn_Upload.BackColor = System.Drawing.Color.Red;
            this.tsbtn_Upload.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_Upload.Image")));
            this.tsbtn_Upload.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_Upload.Name = "tsbtn_Upload";
            this.tsbtn_Upload.Size = new System.Drawing.Size(104, 24);
            this.tsbtn_Upload.Text = "文件上传状态";
            this.tsbtn_Upload.Click += new System.EventHandler(this.tsbtn_Upload_Click);
            // 
            // tsbtn_setClient
            // 
            this.tsbtn_setClient.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_setClient.Image")));
            this.tsbtn_setClient.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_setClient.Name = "tsbtn_setClient";
            this.tsbtn_setClient.Size = new System.Drawing.Size(80, 24);
            this.tsbtn_setClient.Text = "网络配置";
            this.tsbtn_setClient.Click += new System.EventHandler(this.tsbtn_setClient_Click);
            // 
            // tsbtn_setCombineClient
            // 
            this.tsbtn_setCombineClient.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_setCombineClient.Image")));
            this.tsbtn_setCombineClient.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_setCombineClient.Name = "tsbtn_setCombineClient";
            this.tsbtn_setCombineClient.Size = new System.Drawing.Size(104, 24);
            this.tsbtn_setCombineClient.Text = "多档网络配置";
            this.tsbtn_setCombineClient.Click += new System.EventHandler(this.Tsbtn_setCombineClient_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 27);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(80, 24);
            this.toolStripButton2.Text = "复判配置";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // tsbtn_paramSet
            // 
            this.tsbtn_paramSet.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_paramSet.Image")));
            this.tsbtn_paramSet.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_paramSet.Name = "tsbtn_paramSet";
            this.tsbtn_paramSet.Size = new System.Drawing.Size(80, 24);
            this.tsbtn_paramSet.Text = "参数配置";
            this.tsbtn_paramSet.Click += new System.EventHandler(this.tsbtn_paramSet_Click);
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(80, 24);
            this.toolStripButton1.Text = "读取料盒";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // tsbtn_imgConvertSet
            // 
            this.tsbtn_imgConvertSet.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_imgConvertSet.Image")));
            this.tsbtn_imgConvertSet.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_imgConvertSet.Name = "tsbtn_imgConvertSet";
            this.tsbtn_imgConvertSet.Size = new System.Drawing.Size(80, 24);
            this.tsbtn_imgConvertSet.Text = "转码配置";
            this.tsbtn_imgConvertSet.Click += new System.EventHandler(this.tsbtn_imgConvertSet_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 27);
            // 
            // tsbtn_exitSystem
            // 
            this.tsbtn_exitSystem.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_exitSystem.Image")));
            this.tsbtn_exitSystem.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_exitSystem.Name = "tsbtn_exitSystem";
            this.tsbtn_exitSystem.Size = new System.Drawing.Size(80, 24);
            this.tsbtn_exitSystem.Text = "退出系统";
            this.tsbtn_exitSystem.Click += new System.EventHandler(this.tsbtn_exitSystem_Click);
            // 
            // tsbtn_ClearWindow
            // 
            this.tsbtn_ClearWindow.Image = ((System.Drawing.Image)(resources.GetObject("tsbtn_ClearWindow.Image")));
            this.tsbtn_ClearWindow.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tsbtn_ClearWindow.Name = "tsbtn_ClearWindow";
            this.tsbtn_ClearWindow.Size = new System.Drawing.Size(104, 24);
            this.tsbtn_ClearWindow.Text = "一键清除窗体";
            this.tsbtn_ClearWindow.Click += new System.EventHandler(this.tsbtn_ClearWindow_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(0, 27);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.logForm1);
            this.splitContainer1.Size = new System.Drawing.Size(1710, 915);
            this.splitContainer1.SplitterDistance = 1383;
            this.splitContainer1.TabIndex = 2;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.splitContainer3);
            this.splitContainer2.Panel1.Controls.Add(this.groupBox1);
            this.splitContainer2.Size = new System.Drawing.Size(1383, 915);
            this.splitContainer2.SplitterDistance = 230;
            this.splitContainer2.TabIndex = 1;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer3.Location = new System.Drawing.Point(0, 98);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.splitContainer4);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.lsw_findItem);
            this.splitContainer3.Size = new System.Drawing.Size(230, 817);
            this.splitContainer3.SplitterDistance = 551;
            this.splitContainer3.TabIndex = 2;
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer4.Location = new System.Drawing.Point(0, 0);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.treeView_cassets);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer4.Size = new System.Drawing.Size(230, 551);
            this.splitContainer4.SplitterDistance = 317;
            this.splitContainer4.TabIndex = 0;
            // 
            // treeView_cassets
            // 
            this.treeView_cassets.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.treeView_cassets.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.treeView_cassets.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView_cassets.FullRowSelect = true;
            this.treeView_cassets.ItemHeight = 25;
            this.treeView_cassets.Location = new System.Drawing.Point(0, 0);
            this.treeView_cassets.Name = "treeView_cassets";
            treeNode2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            treeNode2.ForeColor = System.Drawing.Color.Red;
            treeNode2.Name = "节点0";
            treeNode2.Text = "节点0";
            this.treeView_cassets.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode2});
            this.treeView_cassets.ShowLines = false;
            this.treeView_cassets.ShowPlusMinus = false;
            this.treeView_cassets.ShowRootLines = false;
            this.treeView_cassets.Size = new System.Drawing.Size(230, 317);
            this.treeView_cassets.TabIndex = 1;
            this.treeView_cassets.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView_cassets_AfterSelect);
            this.treeView_cassets.ControlAdded += new System.Windows.Forms.ControlEventHandler(this.treeView_cassets_ControlAdded);
            this.treeView_cassets.ControlRemoved += new System.Windows.Forms.ControlEventHandler(this.treeView_cassets_ControlRemoved);
            this.treeView_cassets.MouseDown += new System.Windows.Forms.MouseEventHandler(this.treeView_cassets_MouseDown);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.panel3, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel4, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(230, 230);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rbtn_id);
            this.panel1.Controls.Add(this.rbtn_recipeSearch);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 187);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(224, 40);
            this.panel1.TabIndex = 0;
            // 
            // rbtn_id
            // 
            this.rbtn_id.AutoSize = true;
            this.rbtn_id.Location = new System.Drawing.Point(6, 6);
            this.rbtn_id.Name = "rbtn_id";
            this.rbtn_id.Size = new System.Drawing.Size(35, 16);
            this.rbtn_id.TabIndex = 1;
            this.rbtn_id.TabStop = true;
            this.rbtn_id.Text = "ID";
            this.rbtn_id.UseVisualStyleBackColor = true;
            this.rbtn_id.CheckedChanged += new System.EventHandler(this.rbtn_cassetIDType_CheckedChanged);
            // 
            // rbtn_recipeSearch
            // 
            this.rbtn_recipeSearch.AutoSize = true;
            this.rbtn_recipeSearch.Location = new System.Drawing.Point(58, 6);
            this.rbtn_recipeSearch.Name = "rbtn_recipeSearch";
            this.rbtn_recipeSearch.Size = new System.Drawing.Size(47, 16);
            this.rbtn_recipeSearch.TabIndex = 0;
            this.rbtn_recipeSearch.TabStop = true;
            this.rbtn_recipeSearch.Text = "配方";
            this.rbtn_recipeSearch.UseVisualStyleBackColor = true;
            this.rbtn_recipeSearch.CheckedChanged += new System.EventHandler(this.rbtn_cassetIDType_CheckedChanged);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rbtn_waferIDType);
            this.panel2.Controls.Add(this.rbtn_cassetIDType);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 141);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(224, 40);
            this.panel2.TabIndex = 3;
            // 
            // rbtn_waferIDType
            // 
            this.rbtn_waferIDType.AutoSize = true;
            this.rbtn_waferIDType.Location = new System.Drawing.Point(58, 9);
            this.rbtn_waferIDType.Name = "rbtn_waferIDType";
            this.rbtn_waferIDType.Size = new System.Drawing.Size(47, 16);
            this.rbtn_waferIDType.TabIndex = 2;
            this.rbtn_waferIDType.TabStop = true;
            this.rbtn_waferIDType.Text = "片号";
            this.rbtn_waferIDType.UseVisualStyleBackColor = true;
            this.rbtn_waferIDType.CheckedChanged += new System.EventHandler(this.rbtn_cassetIDType_CheckedChanged);
            // 
            // rbtn_cassetIDType
            // 
            this.rbtn_cassetIDType.AutoSize = true;
            this.rbtn_cassetIDType.Location = new System.Drawing.Point(6, 9);
            this.rbtn_cassetIDType.Name = "rbtn_cassetIDType";
            this.rbtn_cassetIDType.Size = new System.Drawing.Size(47, 16);
            this.rbtn_cassetIDType.TabIndex = 1;
            this.rbtn_cassetIDType.TabStop = true;
            this.rbtn_cassetIDType.Text = "批号";
            this.rbtn_cassetIDType.UseVisualStyleBackColor = true;
            this.rbtn_cassetIDType.CheckedChanged += new System.EventHandler(this.rbtn_cassetIDType_CheckedChanged);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.dtpk_endTime);
            this.panel3.Controls.Add(this.dtpk_startTime);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 49);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(224, 86);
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
            this.dtpk_endTime.Size = new System.Drawing.Size(148, 21);
            this.dtpk_endTime.TabIndex = 1;
            // 
            // dtpk_startTime
            // 
            this.dtpk_startTime.Location = new System.Drawing.Point(70, 6);
            this.dtpk_startTime.Name = "dtpk_startTime";
            this.dtpk_startTime.Size = new System.Drawing.Size(148, 21);
            this.dtpk_startTime.TabIndex = 0;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.btn_search);
            this.panel4.Controls.Add(this.txt_searchMes);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(3, 3);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(224, 40);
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
            this.txt_searchMes.Size = new System.Drawing.Size(147, 21);
            this.txt_searchMes.TabIndex = 1;
            // 
            // lsw_findItem
            // 
            this.lsw_findItem.BackColor = System.Drawing.Color.LightGray;
            this.lsw_findItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsw_findItem.HideSelection = false;
            this.lsw_findItem.Location = new System.Drawing.Point(0, 0);
            this.lsw_findItem.Name = "lsw_findItem";
            this.lsw_findItem.Size = new System.Drawing.Size(230, 262);
            this.lsw_findItem.TabIndex = 0;
            this.lsw_findItem.UseCompatibleStateImageBehavior = false;
            this.lsw_findItem.View = System.Windows.Forms.View.List;
            this.lsw_findItem.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lsw_findItem_MouseDoubleClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbx_waitCombineWafer);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(230, 98);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "待合档料片";
            // 
            // lbx_waitCombineWafer
            // 
            this.lbx_waitCombineWafer.BackColor = System.Drawing.Color.Silver;
            this.lbx_waitCombineWafer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_waitCombineWafer.FormattingEnabled = true;
            this.lbx_waitCombineWafer.ItemHeight = 12;
            this.lbx_waitCombineWafer.Location = new System.Drawing.Point(3, 17);
            this.lbx_waitCombineWafer.Name = "lbx_waitCombineWafer";
            this.lbx_waitCombineWafer.Size = new System.Drawing.Size(224, 78);
            this.lbx_waitCombineWafer.TabIndex = 0;
            // 
            // logForm1
            // 
            this.logForm1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logForm1.font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.logForm1.ItemHeight = 17;
            this.logForm1.Location = new System.Drawing.Point(0, 0);
            this.logForm1.Margin = new System.Windows.Forms.Padding(0);
            this.logForm1.Name = "logForm1";
            this.logForm1.Size = new System.Drawing.Size(323, 915);
            this.logForm1.TabIndex = 1;
            // 
            // ctms_RemovedCasset
            // 
            this.ctms_RemovedCasset.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ceshiToolStripMenuItem});
            this.ctms_RemovedCasset.Name = "ctms_RemovedCasset";
            this.ctms_RemovedCasset.Size = new System.Drawing.Size(181, 48);
            // 
            // ceshiToolStripMenuItem
            // 
            this.ceshiToolStripMenuItem.Name = "ceshiToolStripMenuItem";
            this.ceshiToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.ceshiToolStripMenuItem.Text = "删除";
            this.ceshiToolStripMenuItem.Click += new System.EventHandler(this.ceshiToolStripMenuItem_Click);
            // 
            // FromOutLine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1710, 942);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.toolStrip1);
            this.Name = "FromOutLine";
            this.Text = "离线数据统计系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FromOutLine_FormClosing);
            this.Load += new System.EventHandler(this.FromOutLine_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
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
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.ctms_RemovedCasset.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbtn_setClient;
        private System.Windows.Forms.ToolStripButton tsbtn_paramSet;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton tsbtn_exitSystem;
        private ToolStripButton tsbtn_imgConvertSet;
        private ToolStripButton tsbtn_setCombineClient;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton tsbtn_ClearWindow;
        private ToolStripButton toolStripButton2;
        private SplitContainer splitContainer1;
        private SplitContainer splitContainer2;
        private SplitContainer splitContainer3;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private RadioButton rbtn_id;
        private RadioButton rbtn_recipeSearch;
        private Panel panel2;
        private RadioButton rbtn_waferIDType;
        private RadioButton rbtn_cassetIDType;
        private Panel panel3;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpk_endTime;
        private DateTimePicker dtpk_startTime;
        private Panel panel4;
        private Button btn_search;
        private TextBox txt_searchMes;
        private GroupBox groupBox1;
        private ListBox lbx_waitCombineWafer;
        private LogNetD.LogForm logForm1;
        private ListView lsw_findItem;
        private SplitContainer splitContainer4;
        private TreeView treeView_cassets;
        private ToolStripButton tsbtn_Upload;
        private ContextMenuStrip ctms_RemovedCasset;
        private ToolStripMenuItem ceshiToolStripMenuItem;
    }
}

