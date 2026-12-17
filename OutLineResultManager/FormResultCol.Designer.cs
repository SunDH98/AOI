
namespace OutLineResultManager
{
    partial class FormResultCol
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

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormResultCol));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.gbx_singleManager = new System.Windows.Forms.GroupBox();
            this.btn_readWafer = new System.Windows.Forms.Button();
            this.ckb_waferIDManagerEnable = new System.Windows.Forms.CheckBox();
            this.ckb_showBig = new System.Windows.Forms.CheckBox();
            this.btn_clearCasset = new System.Windows.Forms.Button();
            this.btn_uploadSingle = new System.Windows.Forms.Button();
            this.btn_allUpload = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.gbx_waferOCRImg = new System.Windows.Forms.GroupBox();
            this.pbx_imgOCR = new System.Windows.Forms.PictureBox();
            this.btn_modiMatchID = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.cbx_readWaferIDs = new System.Windows.Forms.ComboBox();
            this.txt_matchWaferID = new System.Windows.Forms.TextBox();
            this.btn_setWaferID = new System.Windows.Forms.Button();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.dtgv_result = new System.Windows.Forms.DataGridView();
            this.ctms_waferOpera = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.删除ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.查看详细ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.重新合档ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.重新合档ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.指定点位合档ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.复判进行ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dtgv_readDatas = new System.Windows.Forms.DataGridView();
            this.imglsv_mapImg = new ImageListViewDemo.ImageListView();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            this.gbx_singleManager.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            this.gbx_waferOCRImg.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbx_imgOCR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_result)).BeginInit();
            this.ctms_waferOpera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_readDatas)).BeginInit();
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
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1353, 767);
            this.splitContainer1.SplitterDistance = 279;
            this.splitContainer1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.splitContainer3);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(279, 767);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "操作";
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer3.Location = new System.Drawing.Point(3, 17);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.BackColor = System.Drawing.Color.Silver;
            this.splitContainer3.Panel1.Controls.Add(this.gbx_singleManager);
            this.splitContainer3.Panel1.Controls.Add(this.ckb_waferIDManagerEnable);
            this.splitContainer3.Panel1.Controls.Add(this.ckb_showBig);
            this.splitContainer3.Panel1.Controls.Add(this.btn_clearCasset);
            this.splitContainer3.Panel1.Controls.Add(this.btn_uploadSingle);
            this.splitContainer3.Panel1.Controls.Add(this.btn_allUpload);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.groupBox2);
            this.splitContainer3.Size = new System.Drawing.Size(273, 747);
            this.splitContainer3.SplitterDistance = 244;
            this.splitContainer3.TabIndex = 3;
            // 
            // gbx_singleManager
            // 
            this.gbx_singleManager.Controls.Add(this.btn_readWafer);
            this.gbx_singleManager.Dock = System.Windows.Forms.DockStyle.Right;
            this.gbx_singleManager.Location = new System.Drawing.Point(134, 0);
            this.gbx_singleManager.Name = "gbx_singleManager";
            this.gbx_singleManager.Size = new System.Drawing.Size(139, 244);
            this.gbx_singleManager.TabIndex = 5;
            this.gbx_singleManager.TabStop = false;
            this.gbx_singleManager.Text = "操作";
            this.gbx_singleManager.Visible = false;
            // 
            // btn_readWafer
            // 
            this.btn_readWafer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_readWafer.Location = new System.Drawing.Point(3, 207);
            this.btn_readWafer.Name = "btn_readWafer";
            this.btn_readWafer.Size = new System.Drawing.Size(133, 34);
            this.btn_readWafer.TabIndex = 4;
            this.btn_readWafer.Text = "读取料片";
            this.btn_readWafer.UseVisualStyleBackColor = true;
            this.btn_readWafer.Click += new System.EventHandler(this.btn_readWafer_Click);
            // 
            // ckb_waferIDManagerEnable
            // 
            this.ckb_waferIDManagerEnable.AutoSize = true;
            this.ckb_waferIDManagerEnable.Location = new System.Drawing.Point(6, 5);
            this.ckb_waferIDManagerEnable.Name = "ckb_waferIDManagerEnable";
            this.ckb_waferIDManagerEnable.Size = new System.Drawing.Size(90, 16);
            this.ckb_waferIDManagerEnable.TabIndex = 3;
            this.ckb_waferIDManagerEnable.Text = "waferID编辑";
            this.ckb_waferIDManagerEnable.UseVisualStyleBackColor = true;
            this.ckb_waferIDManagerEnable.CheckedChanged += new System.EventHandler(this.cbx_waferIDManagerEnable_CheckedChanged);
            // 
            // ckb_showBig
            // 
            this.ckb_showBig.AutoSize = true;
            this.ckb_showBig.Location = new System.Drawing.Point(6, 27);
            this.ckb_showBig.Name = "ckb_showBig";
            this.ckb_showBig.Size = new System.Drawing.Size(48, 16);
            this.ckb_showBig.TabIndex = 1;
            this.ckb_showBig.Text = "大图";
            this.ckb_showBig.UseVisualStyleBackColor = true;
            // 
            // btn_clearCasset
            // 
            this.btn_clearCasset.Location = new System.Drawing.Point(6, 165);
            this.btn_clearCasset.Name = "btn_clearCasset";
            this.btn_clearCasset.Size = new System.Drawing.Size(85, 43);
            this.btn_clearCasset.TabIndex = 2;
            this.btn_clearCasset.Text = "完成清除";
            this.btn_clearCasset.UseVisualStyleBackColor = true;
            this.btn_clearCasset.Click += new System.EventHandler(this.btn_clearCasset_Click);
            // 
            // btn_uploadSingle
            // 
            this.btn_uploadSingle.Location = new System.Drawing.Point(6, 67);
            this.btn_uploadSingle.Name = "btn_uploadSingle";
            this.btn_uploadSingle.Size = new System.Drawing.Size(85, 43);
            this.btn_uploadSingle.TabIndex = 0;
            this.btn_uploadSingle.Text = "单片上传";
            this.btn_uploadSingle.UseVisualStyleBackColor = true;
            this.btn_uploadSingle.Click += new System.EventHandler(this.btn_uploadSingle_Click);
            // 
            // btn_allUpload
            // 
            this.btn_allUpload.Location = new System.Drawing.Point(6, 116);
            this.btn_allUpload.Name = "btn_allUpload";
            this.btn_allUpload.Size = new System.Drawing.Size(85, 43);
            this.btn_allUpload.TabIndex = 1;
            this.btn_allUpload.Text = "整体上传";
            this.btn_allUpload.UseVisualStyleBackColor = true;
            this.btn_allUpload.Click += new System.EventHandler(this.btn_allUpload_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.splitContainer4);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(273, 499);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "WaferID操作";
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer4.Location = new System.Drawing.Point(3, 17);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.gbx_waferOCRImg);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.BackColor = System.Drawing.Color.Silver;
            this.splitContainer4.Panel2.Controls.Add(this.btn_modiMatchID);
            this.splitContainer4.Panel2.Controls.Add(this.label3);
            this.splitContainer4.Panel2.Controls.Add(this.cbx_readWaferIDs);
            this.splitContainer4.Panel2.Controls.Add(this.txt_matchWaferID);
            this.splitContainer4.Panel2.Controls.Add(this.btn_setWaferID);
            this.splitContainer4.Size = new System.Drawing.Size(267, 479);
            this.splitContainer4.SplitterDistance = 354;
            this.splitContainer4.TabIndex = 9;
            // 
            // gbx_waferOCRImg
            // 
            this.gbx_waferOCRImg.Controls.Add(this.pbx_imgOCR);
            this.gbx_waferOCRImg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_waferOCRImg.Font = new System.Drawing.Font("宋体", 11F);
            this.gbx_waferOCRImg.Location = new System.Drawing.Point(0, 0);
            this.gbx_waferOCRImg.Name = "gbx_waferOCRImg";
            this.gbx_waferOCRImg.Size = new System.Drawing.Size(267, 354);
            this.gbx_waferOCRImg.TabIndex = 8;
            this.gbx_waferOCRImg.TabStop = false;
            this.gbx_waferOCRImg.Text = "OCRID：";
            // 
            // pbx_imgOCR
            // 
            this.pbx_imgOCR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbx_imgOCR.Location = new System.Drawing.Point(3, 20);
            this.pbx_imgOCR.Name = "pbx_imgOCR";
            this.pbx_imgOCR.Size = new System.Drawing.Size(261, 331);
            this.pbx_imgOCR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbx_imgOCR.TabIndex = 0;
            this.pbx_imgOCR.TabStop = false;
            // 
            // btn_modiMatchID
            // 
            this.btn_modiMatchID.BackColor = System.Drawing.Color.Tomato;
            this.btn_modiMatchID.Location = new System.Drawing.Point(8, 43);
            this.btn_modiMatchID.Name = "btn_modiMatchID";
            this.btn_modiMatchID.Size = new System.Drawing.Size(104, 28);
            this.btn_modiMatchID.TabIndex = 8;
            this.btn_modiMatchID.Text = "修改匹配WaferID";
            this.btn_modiMatchID.UseVisualStyleBackColor = false;
            this.btn_modiMatchID.Click += new System.EventHandler(this.btn_modiMatchID_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 10F);
            this.label3.Location = new System.Drawing.Point(23, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 14);
            this.label3.TabIndex = 3;
            this.label3.Text = "匹配片号:";
            // 
            // cbx_readWaferIDs
            // 
            this.cbx_readWaferIDs.Font = new System.Drawing.Font("宋体", 10F);
            this.cbx_readWaferIDs.FormattingEnabled = true;
            this.cbx_readWaferIDs.Location = new System.Drawing.Point(120, 50);
            this.cbx_readWaferIDs.Name = "cbx_readWaferIDs";
            this.cbx_readWaferIDs.Size = new System.Drawing.Size(137, 21);
            this.cbx_readWaferIDs.TabIndex = 0;
            this.cbx_readWaferIDs.SelectedIndexChanged += new System.EventHandler(this.cbx_readWaferIDs_SelectedIndexChanged);
            // 
            // txt_matchWaferID
            // 
            this.txt_matchWaferID.Location = new System.Drawing.Point(118, 12);
            this.txt_matchWaferID.Name = "txt_matchWaferID";
            this.txt_matchWaferID.Size = new System.Drawing.Size(139, 21);
            this.txt_matchWaferID.TabIndex = 7;
            // 
            // btn_setWaferID
            // 
            this.btn_setWaferID.BackColor = System.Drawing.Color.Salmon;
            this.btn_setWaferID.Location = new System.Drawing.Point(8, 77);
            this.btn_setWaferID.Name = "btn_setWaferID";
            this.btn_setWaferID.Size = new System.Drawing.Size(249, 39);
            this.btn_setWaferID.TabIndex = 6;
            this.btn_setWaferID.Text = "设置WaferID";
            this.btn_setWaferID.UseVisualStyleBackColor = false;
            this.btn_setWaferID.Click += new System.EventHandler(this.btn_setWaferID_Click);
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.tableLayoutPanel1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.imglsv_mapImg);
            this.splitContainer2.Size = new System.Drawing.Size(1070, 767);
            this.splitContainer2.SplitterDistance = 780;
            this.splitContainer2.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.dtgv_result, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.dtgv_readDatas, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 76.92308F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 23.07692F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(780, 767);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // dtgv_result
            // 
            this.dtgv_result.AllowUserToAddRows = false;
            this.dtgv_result.AllowUserToResizeRows = false;
            this.dtgv_result.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dtgv_result.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dtgv_result.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_result.ContextMenuStrip = this.ctms_waferOpera;
            this.dtgv_result.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_result.Location = new System.Drawing.Point(3, 3);
            this.dtgv_result.MultiSelect = false;
            this.dtgv_result.Name = "dtgv_result";
            this.dtgv_result.RowHeadersVisible = false;
            this.dtgv_result.RowTemplate.Height = 23;
            this.dtgv_result.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgv_result.Size = new System.Drawing.Size(774, 584);
            this.dtgv_result.TabIndex = 0;
            this.dtgv_result.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_result_CellClick);
            this.dtgv_result.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_result_CellContentClick);
            this.dtgv_result.SelectionChanged += new System.EventHandler(this.dtgv_result_SelectionChanged);
            this.dtgv_result.Paint += new System.Windows.Forms.PaintEventHandler(this.Dtgv_result_Paint);
            // 
            // ctms_waferOpera
            // 
            this.ctms_waferOpera.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.删除ToolStripMenuItem,
            this.查看详细ToolStripMenuItem,
            this.重新合档ToolStripMenuItem,
            this.复判进行ToolStripMenuItem});
            this.ctms_waferOpera.Name = "ctms_waferOpera";
            this.ctms_waferOpera.Size = new System.Drawing.Size(125, 92);
            // 
            // 删除ToolStripMenuItem
            // 
            this.删除ToolStripMenuItem.Name = "删除ToolStripMenuItem";
            this.删除ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.删除ToolStripMenuItem.Text = "删除";
            this.删除ToolStripMenuItem.Click += new System.EventHandler(this.删除ToolStripMenuItem_Click);
            // 
            // 查看详细ToolStripMenuItem
            // 
            this.查看详细ToolStripMenuItem.Name = "查看详细ToolStripMenuItem";
            this.查看详细ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.查看详细ToolStripMenuItem.Text = "查看详细";
            this.查看详细ToolStripMenuItem.Click += new System.EventHandler(this.查看详细ToolStripMenuItem_Click);
            // 
            // 重新合档ToolStripMenuItem
            // 
            this.重新合档ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.重新合档ToolStripMenuItem1,
            this.指定点位合档ToolStripMenuItem1});
            this.重新合档ToolStripMenuItem.Name = "重新合档ToolStripMenuItem";
            this.重新合档ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.重新合档ToolStripMenuItem.Text = "合档";
            // 
            // 重新合档ToolStripMenuItem1
            // 
            this.重新合档ToolStripMenuItem1.Name = "重新合档ToolStripMenuItem1";
            this.重新合档ToolStripMenuItem1.Size = new System.Drawing.Size(148, 22);
            this.重新合档ToolStripMenuItem1.Text = "重新合档";
            this.重新合档ToolStripMenuItem1.Click += new System.EventHandler(this.重新合档ToolStripMenuItem_Click);
            // 
            // 指定点位合档ToolStripMenuItem1
            // 
            this.指定点位合档ToolStripMenuItem1.Name = "指定点位合档ToolStripMenuItem1";
            this.指定点位合档ToolStripMenuItem1.Size = new System.Drawing.Size(148, 22);
            this.指定点位合档ToolStripMenuItem1.Text = "指定点位合档";
            this.指定点位合档ToolStripMenuItem1.Click += new System.EventHandler(this.指定点位合档ToolStripMenuItem1_Click);
            // 
            // 复判进行ToolStripMenuItem
            // 
            this.复判进行ToolStripMenuItem.Name = "复判进行ToolStripMenuItem";
            this.复判进行ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.复判进行ToolStripMenuItem.Text = "复判进行";
            this.复判进行ToolStripMenuItem.Click += new System.EventHandler(this.复判进行ToolStripMenuItem_Click);
            // 
            // dtgv_readDatas
            // 
            this.dtgv_readDatas.AllowUserToAddRows = false;
            this.dtgv_readDatas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_readDatas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_readDatas.Location = new System.Drawing.Point(3, 593);
            this.dtgv_readDatas.Name = "dtgv_readDatas";
            this.dtgv_readDatas.RowTemplate.Height = 23;
            this.dtgv_readDatas.Size = new System.Drawing.Size(774, 171);
            this.dtgv_readDatas.TabIndex = 1;
            // 
            // imglsv_mapImg
            // 
            this.imglsv_mapImg.DefaultImage = ((System.Drawing.Image)(resources.GetObject("imglsv_mapImg.DefaultImage")));
            this.imglsv_mapImg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imglsv_mapImg.ErrorImage = ((System.Drawing.Image)(resources.GetObject("imglsv_mapImg.ErrorImage")));
            this.imglsv_mapImg.HeaderFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.imglsv_mapImg.Location = new System.Drawing.Point(0, 0);
            this.imglsv_mapImg.Name = "imglsv_mapImg";
            this.imglsv_mapImg.Size = new System.Drawing.Size(286, 767);
            this.imglsv_mapImg.TabIndex = 0;
            this.imglsv_mapImg.ItemClick += new ImageListViewDemo.ItemClickEventHandler(this.imglsv_mapImg_ItemClick);
            // 
            // FormResultCol
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormResultCol";
            this.Size = new System.Drawing.Size(1353, 767);
            this.Load += new System.EventHandler(this.FormResultCol_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel1.PerformLayout();
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.gbx_singleManager.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel2.ResumeLayout(false);
            this.splitContainer4.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            this.gbx_waferOCRImg.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbx_imgOCR)).EndInit();
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_result)).EndInit();
            this.ctms_waferOpera.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_readDatas)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView dtgv_result;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_uploadSingle;
        private System.Windows.Forms.Button btn_allUpload;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.DataGridView dtgv_readDatas;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cbx_readWaferIDs;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_matchWaferID;
        private System.Windows.Forms.Button btn_setWaferID;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private ImageListViewDemo.ImageListView imglsv_mapImg;
        private System.Windows.Forms.GroupBox gbx_waferOCRImg;
        private System.Windows.Forms.PictureBox pbx_imgOCR;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.Button btn_clearCasset;
        private System.Windows.Forms.CheckBox ckb_showBig;
        private System.Windows.Forms.Button btn_modiMatchID;
        private System.Windows.Forms.ContextMenuStrip ctms_waferOpera;
        private System.Windows.Forms.ToolStripMenuItem 删除ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 查看详细ToolStripMenuItem;
        private System.Windows.Forms.CheckBox ckb_waferIDManagerEnable;
        private System.Windows.Forms.ToolStripMenuItem 重新合档ToolStripMenuItem;
        private System.Windows.Forms.Button btn_readWafer;
        private System.Windows.Forms.ToolStripMenuItem 重新合档ToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem 指定点位合档ToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem 复判进行ToolStripMenuItem;
        private System.Windows.Forms.GroupBox gbx_singleManager;
    }
}
