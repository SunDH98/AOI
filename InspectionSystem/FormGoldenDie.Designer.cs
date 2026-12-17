namespace InspectionSystem
{
    partial class FormGoldenDie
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGoldenDie));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer6 = new System.Windows.Forms.SplitContainer();
            this.btn_saveModel = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.txt_modelName = new System.Windows.Forms.TextBox();
            this.btn_addVariationModel = new System.Windows.Forms.Button();
            this.lbx_variationModels = new System.Windows.Forms.ListBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.hw_modelMean = new ViewWindow.HWindow_Final();
            this.hw_modelVar = new ViewWindow.HWindow_Final();
            this.ppgt_param = new System.Windows.Forms.PropertyGrid();
            this.lbx_imageList = new System.Windows.Forms.ListBox();
            this.cbx_inspectItem = new System.Windows.Forms.ComboBox();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.hw_modelImageShow = new ViewWindow.HWindow_Final();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_startAdd = new System.Windows.Forms.Button();
            this.btn_del = new System.Windows.Forms.Button();
            this.btn_loadLocalImg = new System.Windows.Forms.Button();
            this.btn_train = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cbx_model_type = new System.Windows.Forms.ComboBox();
            this.lbx_dieLists = new System.Windows.Forms.ListBox();
            this.cbx_imgType = new System.Windows.Forms.ComboBox();
            this.tbc_operaPage = new System.Windows.Forms.TabControl();
            this.tbp_getCry = new System.Windows.Forms.TabPage();
            this.splitContainer5 = new System.Windows.Forms.SplitContainer();
            this.btn_getCry = new System.Windows.Forms.Button();
            this.btn_mach = new System.Windows.Forms.Button();
            this.hw_matchTestView = new ViewWindow.HWindow_Final();
            this.tbp_modelManager = new System.Windows.Forms.TabPage();
            this.splitContainer8 = new System.Windows.Forms.SplitContainer();
            this.btn_setBackRegion = new System.Windows.Forms.Button();
            this.btn_clearMainRegion = new System.Windows.Forms.Button();
            this.btn_setFontRegion = new System.Windows.Forms.Button();
            this.hw_variaModelManager = new ViewWindow.HWindow_Final();
            this.tbp_newModelImage = new System.Windows.Forms.TabPage();
            this.imglsv_image = new ImageListViewDemo.ImageListView();
            this.tbp_waferMap = new System.Windows.Forms.TabPage();
            this.splitContainer7 = new System.Windows.Forms.SplitContainer();
            this.btn_GetCryImg = new System.Windows.Forms.Button();
            this.btn_loadList = new System.Windows.Forms.Button();
            this.nud_lightIndex = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.wfg_waferMap = new WaferDisp.WaferGrid();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer6)).BeginInit();
            this.splitContainer6.Panel1.SuspendLayout();
            this.splitContainer6.Panel2.SuspendLayout();
            this.splitContainer6.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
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
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tbc_operaPage.SuspendLayout();
            this.tbp_getCry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).BeginInit();
            this.splitContainer5.Panel1.SuspendLayout();
            this.splitContainer5.Panel2.SuspendLayout();
            this.splitContainer5.SuspendLayout();
            this.tbp_modelManager.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer8)).BeginInit();
            this.splitContainer8.Panel1.SuspendLayout();
            this.splitContainer8.Panel2.SuspendLayout();
            this.splitContainer8.SuspendLayout();
            this.tbp_newModelImage.SuspendLayout();
            this.tbp_waferMap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer7)).BeginInit();
            this.splitContainer7.Panel1.SuspendLayout();
            this.splitContainer7.Panel2.SuspendLayout();
            this.splitContainer7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_lightIndex)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer6);
            this.splitContainer1.Panel1.Controls.Add(this.lbx_imageList);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_inspectItem);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1924, 1061);
            this.splitContainer1.SplitterDistance = 228;
            this.splitContainer1.TabIndex = 0;
            // 
            // splitContainer6
            // 
            this.splitContainer6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer6.Location = new System.Drawing.Point(0, 60);
            this.splitContainer6.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainer6.Name = "splitContainer6";
            this.splitContainer6.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer6.Panel1
            // 
            this.splitContainer6.Panel1.Controls.Add(this.btn_saveModel);
            this.splitContainer6.Panel1.Controls.Add(this.btn_delete);
            this.splitContainer6.Panel1.Controls.Add(this.txt_modelName);
            this.splitContainer6.Panel1.Controls.Add(this.btn_addVariationModel);
            this.splitContainer6.Panel1.Controls.Add(this.lbx_variationModels);
            // 
            // splitContainer6.Panel2
            // 
            this.splitContainer6.Panel2.Controls.Add(this.tableLayoutPanel2);
            this.splitContainer6.Size = new System.Drawing.Size(228, 1001);
            this.splitContainer6.SplitterDistance = 276;
            this.splitContainer6.TabIndex = 3;
            // 
            // btn_saveModel
            // 
            this.btn_saveModel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_saveModel.Location = new System.Drawing.Point(0, 240);
            this.btn_saveModel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_saveModel.Name = "btn_saveModel";
            this.btn_saveModel.Size = new System.Drawing.Size(228, 36);
            this.btn_saveModel.TabIndex = 5;
            this.btn_saveModel.Text = "保存模板";
            this.btn_saveModel.UseVisualStyleBackColor = true;
            this.btn_saveModel.Click += new System.EventHandler(this.btn_saveModel_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(3, 114);
            this.btn_delete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(233, 22);
            this.btn_delete.TabIndex = 20;
            this.btn_delete.Text = "删除";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // txt_modelName
            // 
            this.txt_modelName.Location = new System.Drawing.Point(69, 86);
            this.txt_modelName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_modelName.Name = "txt_modelName";
            this.txt_modelName.Size = new System.Drawing.Size(150, 21);
            this.txt_modelName.TabIndex = 19;
            // 
            // btn_addVariationModel
            // 
            this.btn_addVariationModel.Location = new System.Drawing.Point(3, 86);
            this.btn_addVariationModel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_addVariationModel.Name = "btn_addVariationModel";
            this.btn_addVariationModel.Size = new System.Drawing.Size(60, 22);
            this.btn_addVariationModel.TabIndex = 18;
            this.btn_addVariationModel.Text = "添加";
            this.btn_addVariationModel.UseVisualStyleBackColor = true;
            this.btn_addVariationModel.Click += new System.EventHandler(this.btn_addVariationModel_Click);
            // 
            // lbx_variationModels
            // 
            this.lbx_variationModels.FormattingEnabled = true;
            this.lbx_variationModels.ItemHeight = 12;
            this.lbx_variationModels.Items.AddRange(new object[] {
            "111"});
            this.lbx_variationModels.Location = new System.Drawing.Point(3, 6);
            this.lbx_variationModels.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lbx_variationModels.Name = "lbx_variationModels";
            this.lbx_variationModels.Size = new System.Drawing.Size(233, 76);
            this.lbx_variationModels.TabIndex = 17;
            this.lbx_variationModels.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbx_variationModels_MouseDoubleClick);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.hw_modelMean, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.hw_modelVar, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.ppgt_param, 0, 2);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(228, 721);
            this.tableLayoutPanel2.TabIndex = 2;
            // 
            // hw_modelMean
            // 
            this.hw_modelMean.AllowDrop = true;
            this.hw_modelMean.BackColor = System.Drawing.Color.Transparent;
            this.hw_modelMean.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hw_modelMean.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hw_modelMean.IsbarVisible = false;
            this.hw_modelMean.Location = new System.Drawing.Point(4, 4);
            this.hw_modelMean.Margin = new System.Windows.Forms.Padding(4);
            this.hw_modelMean.Name = "hw_modelMean";
            this.hw_modelMean.Size = new System.Drawing.Size(220, 208);
            this.hw_modelMean.TabIndex = 5;
            // 
            // hw_modelVar
            // 
            this.hw_modelVar.AllowDrop = true;
            this.hw_modelVar.BackColor = System.Drawing.Color.Transparent;
            this.hw_modelVar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hw_modelVar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hw_modelVar.IsbarVisible = false;
            this.hw_modelVar.Location = new System.Drawing.Point(4, 220);
            this.hw_modelVar.Margin = new System.Windows.Forms.Padding(4);
            this.hw_modelVar.Name = "hw_modelVar";
            this.hw_modelVar.Size = new System.Drawing.Size(220, 208);
            this.hw_modelVar.TabIndex = 6;
            // 
            // ppgt_param
            // 
            this.ppgt_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_param.Location = new System.Drawing.Point(3, 434);
            this.ppgt_param.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.Size = new System.Drawing.Size(222, 285);
            this.ppgt_param.TabIndex = 7;
            // 
            // lbx_imageList
            // 
            this.lbx_imageList.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbx_imageList.FormattingEnabled = true;
            this.lbx_imageList.ItemHeight = 12;
            this.lbx_imageList.Location = new System.Drawing.Point(0, 20);
            this.lbx_imageList.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lbx_imageList.Name = "lbx_imageList";
            this.lbx_imageList.Size = new System.Drawing.Size(228, 40);
            this.lbx_imageList.TabIndex = 1;
            // 
            // cbx_inspectItem
            // 
            this.cbx_inspectItem.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbx_inspectItem.FormattingEnabled = true;
            this.cbx_inspectItem.Location = new System.Drawing.Point(0, 0);
            this.cbx_inspectItem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_inspectItem.Name = "cbx_inspectItem";
            this.cbx_inspectItem.Size = new System.Drawing.Size(228, 20);
            this.cbx_inspectItem.TabIndex = 0;
            this.cbx_inspectItem.SelectedIndexChanged += new System.EventHandler(this.cbx_inspectItem_SelectedIndexChanged);
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.splitContainer3);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.tbc_operaPage);
            this.splitContainer2.Size = new System.Drawing.Size(1692, 1061);
            this.splitContainer2.SplitterDistance = 297;
            this.splitContainer2.TabIndex = 3;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.hw_modelImageShow);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.splitContainer4);
            this.splitContainer3.Size = new System.Drawing.Size(297, 1061);
            this.splitContainer3.SplitterDistance = 273;
            this.splitContainer3.TabIndex = 0;
            // 
            // hw_modelImageShow
            // 
            this.hw_modelImageShow.AllowDrop = true;
            this.hw_modelImageShow.BackColor = System.Drawing.Color.Transparent;
            this.hw_modelImageShow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hw_modelImageShow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hw_modelImageShow.IsbarVisible = false;
            this.hw_modelImageShow.Location = new System.Drawing.Point(0, 0);
            this.hw_modelImageShow.Margin = new System.Windows.Forms.Padding(4);
            this.hw_modelImageShow.Name = "hw_modelImageShow";
            this.hw_modelImageShow.Size = new System.Drawing.Size(297, 273);
            this.hw_modelImageShow.TabIndex = 3;
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer4.Location = new System.Drawing.Point(0, 0);
            this.splitContainer4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainer4.Name = "splitContainer4";
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.tableLayoutPanel1);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.lbx_dieLists);
            this.splitContainer4.Panel2.Controls.Add(this.cbx_imgType);
            this.splitContainer4.Size = new System.Drawing.Size(297, 784);
            this.splitContainer4.SplitterDistance = 154;
            this.splitContainer4.TabIndex = 7;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.btn_startAdd, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btn_del, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.btn_loadLocalImg, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.btn_train, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 4);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 5F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(154, 784);
            this.tableLayoutPanel1.TabIndex = 8;
            // 
            // btn_startAdd
            // 
            this.btn_startAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_startAdd.Location = new System.Drawing.Point(3, 2);
            this.btn_startAdd.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_startAdd.Name = "btn_startAdd";
            this.btn_startAdd.Size = new System.Drawing.Size(148, 35);
            this.btn_startAdd.TabIndex = 3;
            this.btn_startAdd.Text = "开始添加";
            this.btn_startAdd.UseVisualStyleBackColor = true;
            this.btn_startAdd.Click += new System.EventHandler(this.btn_train_Click);
            // 
            // btn_del
            // 
            this.btn_del.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_del.Location = new System.Drawing.Point(3, 41);
            this.btn_del.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_del.Name = "btn_del";
            this.btn_del.Size = new System.Drawing.Size(148, 35);
            this.btn_del.TabIndex = 2;
            this.btn_del.Text = "删除";
            this.btn_del.UseVisualStyleBackColor = true;
            this.btn_del.Click += new System.EventHandler(this.btn_del_Click);
            // 
            // btn_loadLocalImg
            // 
            this.btn_loadLocalImg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_loadLocalImg.Location = new System.Drawing.Point(3, 80);
            this.btn_loadLocalImg.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_loadLocalImg.Name = "btn_loadLocalImg";
            this.btn_loadLocalImg.Size = new System.Drawing.Size(148, 35);
            this.btn_loadLocalImg.TabIndex = 5;
            this.btn_loadLocalImg.Text = "加载缓存图片";
            this.btn_loadLocalImg.UseVisualStyleBackColor = true;
            this.btn_loadLocalImg.Click += new System.EventHandler(this.btn_loadLocalImg_Click);
            // 
            // btn_train
            // 
            this.btn_train.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_train.Location = new System.Drawing.Point(3, 746);
            this.btn_train.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_train.Name = "btn_train";
            this.btn_train.Size = new System.Drawing.Size(148, 36);
            this.btn_train.TabIndex = 4;
            this.btn_train.Text = "训练";
            this.btn_train.UseVisualStyleBackColor = true;
            this.btn_train.Click += new System.EventHandler(this.btn_train_Click_1);
            // 
            // groupBox1
            // 
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 120);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(148, 582);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cbx_model_type);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 708);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(148, 33);
            this.panel1.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 12);
            this.label1.TabIndex = 6;
            this.label1.Text = "类型:";
            // 
            // cbx_model_type
            // 
            this.cbx_model_type.FormattingEnabled = true;
            this.cbx_model_type.Items.AddRange(new object[] {
            "标准型",
            "稳健型"});
            this.cbx_model_type.Location = new System.Drawing.Point(49, 11);
            this.cbx_model_type.Name = "cbx_model_type";
            this.cbx_model_type.Size = new System.Drawing.Size(95, 20);
            this.cbx_model_type.TabIndex = 7;
            // 
            // lbx_dieLists
            // 
            this.lbx_dieLists.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_dieLists.FormattingEnabled = true;
            this.lbx_dieLists.ItemHeight = 12;
            this.lbx_dieLists.Location = new System.Drawing.Point(0, 20);
            this.lbx_dieLists.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lbx_dieLists.Name = "lbx_dieLists";
            this.lbx_dieLists.Size = new System.Drawing.Size(139, 764);
            this.lbx_dieLists.TabIndex = 0;
            this.lbx_dieLists.SelectedIndexChanged += new System.EventHandler(this.lbx_dieLists_SelectedIndexChanged);
            // 
            // cbx_imgType
            // 
            this.cbx_imgType.Dock = System.Windows.Forms.DockStyle.Top;
            this.cbx_imgType.FormattingEnabled = true;
            this.cbx_imgType.Location = new System.Drawing.Point(0, 0);
            this.cbx_imgType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_imgType.Name = "cbx_imgType";
            this.cbx_imgType.Size = new System.Drawing.Size(139, 20);
            this.cbx_imgType.TabIndex = 6;
            // 
            // tbc_operaPage
            // 
            this.tbc_operaPage.Controls.Add(this.tbp_getCry);
            this.tbc_operaPage.Controls.Add(this.tbp_modelManager);
            this.tbc_operaPage.Controls.Add(this.tbp_newModelImage);
            this.tbc_operaPage.Controls.Add(this.tbp_waferMap);
            this.tbc_operaPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_operaPage.Location = new System.Drawing.Point(0, 0);
            this.tbc_operaPage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbc_operaPage.Name = "tbc_operaPage";
            this.tbc_operaPage.SelectedIndex = 0;
            this.tbc_operaPage.Size = new System.Drawing.Size(1391, 1061);
            this.tbc_operaPage.TabIndex = 0;
            // 
            // tbp_getCry
            // 
            this.tbp_getCry.Controls.Add(this.splitContainer5);
            this.tbp_getCry.Location = new System.Drawing.Point(4, 22);
            this.tbp_getCry.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbp_getCry.Name = "tbp_getCry";
            this.tbp_getCry.Size = new System.Drawing.Size(1383, 1035);
            this.tbp_getCry.TabIndex = 3;
            this.tbp_getCry.Text = "晶粒获取界面";
            this.tbp_getCry.UseVisualStyleBackColor = true;
            // 
            // splitContainer5
            // 
            this.splitContainer5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer5.Location = new System.Drawing.Point(0, 0);
            this.splitContainer5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainer5.Name = "splitContainer5";
            // 
            // splitContainer5.Panel1
            // 
            this.splitContainer5.Panel1.Controls.Add(this.btn_getCry);
            this.splitContainer5.Panel1.Controls.Add(this.btn_mach);
            // 
            // splitContainer5.Panel2
            // 
            this.splitContainer5.Panel2.Controls.Add(this.hw_matchTestView);
            this.splitContainer5.Size = new System.Drawing.Size(1383, 1035);
            this.splitContainer5.SplitterDistance = 154;
            this.splitContainer5.TabIndex = 6;
            // 
            // btn_getCry
            // 
            this.btn_getCry.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_getCry.Location = new System.Drawing.Point(0, 42);
            this.btn_getCry.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_getCry.Name = "btn_getCry";
            this.btn_getCry.Size = new System.Drawing.Size(154, 42);
            this.btn_getCry.TabIndex = 1;
            this.btn_getCry.Text = "获取晶粒图";
            this.btn_getCry.UseVisualStyleBackColor = true;
            this.btn_getCry.Click += new System.EventHandler(this.btn_getCry_Click);
            // 
            // btn_mach
            // 
            this.btn_mach.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_mach.Location = new System.Drawing.Point(0, 0);
            this.btn_mach.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_mach.Name = "btn_mach";
            this.btn_mach.Size = new System.Drawing.Size(154, 42);
            this.btn_mach.TabIndex = 0;
            this.btn_mach.Text = "定位";
            this.btn_mach.UseVisualStyleBackColor = true;
            this.btn_mach.Click += new System.EventHandler(this.btn_mach_Click);
            // 
            // hw_matchTestView
            // 
            this.hw_matchTestView.AllowDrop = true;
            this.hw_matchTestView.BackColor = System.Drawing.Color.Transparent;
            this.hw_matchTestView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hw_matchTestView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hw_matchTestView.IsbarVisible = false;
            this.hw_matchTestView.Location = new System.Drawing.Point(0, 0);
            this.hw_matchTestView.Margin = new System.Windows.Forms.Padding(4);
            this.hw_matchTestView.Name = "hw_matchTestView";
            this.hw_matchTestView.Size = new System.Drawing.Size(1225, 1035);
            this.hw_matchTestView.TabIndex = 5;
            this.hw_matchTestView.DragDrop += new System.Windows.Forms.DragEventHandler(this.hw_matchTestView_DragDrop);
            this.hw_matchTestView.DragEnter += new System.Windows.Forms.DragEventHandler(this.hw_matchTestView_DragDrop);
            // 
            // tbp_modelManager
            // 
            this.tbp_modelManager.Controls.Add(this.splitContainer8);
            this.tbp_modelManager.Location = new System.Drawing.Point(4, 22);
            this.tbp_modelManager.Name = "tbp_modelManager";
            this.tbp_modelManager.Padding = new System.Windows.Forms.Padding(3);
            this.tbp_modelManager.Size = new System.Drawing.Size(1760, 1146);
            this.tbp_modelManager.TabIndex = 5;
            this.tbp_modelManager.Text = "模板晶粒编辑";
            this.tbp_modelManager.UseVisualStyleBackColor = true;
            // 
            // splitContainer8
            // 
            this.splitContainer8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer8.Location = new System.Drawing.Point(3, 3);
            this.splitContainer8.Name = "splitContainer8";
            // 
            // splitContainer8.Panel1
            // 
            this.splitContainer8.Panel1.Controls.Add(this.btn_setBackRegion);
            this.splitContainer8.Panel1.Controls.Add(this.btn_clearMainRegion);
            this.splitContainer8.Panel1.Controls.Add(this.btn_setFontRegion);
            // 
            // splitContainer8.Panel2
            // 
            this.splitContainer8.Panel2.Controls.Add(this.hw_variaModelManager);
            this.splitContainer8.Size = new System.Drawing.Size(1754, 1140);
            this.splitContainer8.SplitterDistance = 164;
            this.splitContainer8.TabIndex = 0;
            // 
            // btn_setBackRegion
            // 
            this.btn_setBackRegion.Location = new System.Drawing.Point(12, 47);
            this.btn_setBackRegion.Name = "btn_setBackRegion";
            this.btn_setBackRegion.Size = new System.Drawing.Size(106, 23);
            this.btn_setBackRegion.TabIndex = 2;
            this.btn_setBackRegion.Text = "绘制背景区域";
            this.btn_setBackRegion.UseVisualStyleBackColor = true;
            this.btn_setBackRegion.Click += new System.EventHandler(this.btn_setBackRegion_Click);
            // 
            // btn_clearMainRegion
            // 
            this.btn_clearMainRegion.Location = new System.Drawing.Point(12, 78);
            this.btn_clearMainRegion.Name = "btn_clearMainRegion";
            this.btn_clearMainRegion.Size = new System.Drawing.Size(106, 23);
            this.btn_clearMainRegion.TabIndex = 1;
            this.btn_clearMainRegion.Text = "重置主要区域";
            this.btn_clearMainRegion.UseVisualStyleBackColor = true;
            this.btn_clearMainRegion.Click += new System.EventHandler(this.btn_clearMainRegion_Click);
            // 
            // btn_setFontRegion
            // 
            this.btn_setFontRegion.Location = new System.Drawing.Point(12, 12);
            this.btn_setFontRegion.Name = "btn_setFontRegion";
            this.btn_setFontRegion.Size = new System.Drawing.Size(106, 23);
            this.btn_setFontRegion.TabIndex = 0;
            this.btn_setFontRegion.Text = "绘制前景区域";
            this.btn_setFontRegion.UseVisualStyleBackColor = true;
            this.btn_setFontRegion.Click += new System.EventHandler(this.btn_setMainRegion_Click);
            // 
            // hw_variaModelManager
            // 
            this.hw_variaModelManager.AllowDrop = true;
            this.hw_variaModelManager.BackColor = System.Drawing.Color.Transparent;
            this.hw_variaModelManager.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hw_variaModelManager.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hw_variaModelManager.IsbarVisible = false;
            this.hw_variaModelManager.Location = new System.Drawing.Point(0, 0);
            this.hw_variaModelManager.Margin = new System.Windows.Forms.Padding(4);
            this.hw_variaModelManager.Name = "hw_variaModelManager";
            this.hw_variaModelManager.Size = new System.Drawing.Size(1586, 1140);
            this.hw_variaModelManager.TabIndex = 6;
            // 
            // tbp_newModelImage
            // 
            this.tbp_newModelImage.Controls.Add(this.imglsv_image);
            this.tbp_newModelImage.Location = new System.Drawing.Point(4, 22);
            this.tbp_newModelImage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbp_newModelImage.Name = "tbp_newModelImage";
            this.tbp_newModelImage.Size = new System.Drawing.Size(1760, 1146);
            this.tbp_newModelImage.TabIndex = 1;
            this.tbp_newModelImage.Text = "新图片";
            this.tbp_newModelImage.UseVisualStyleBackColor = true;
            // 
            // imglsv_image
            // 
            this.imglsv_image.DefaultImage = ((System.Drawing.Image)(resources.GetObject("imglsv_image.DefaultImage")));
            this.imglsv_image.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imglsv_image.ErrorImage = ((System.Drawing.Image)(resources.GetObject("imglsv_image.ErrorImage")));
            this.imglsv_image.HeaderFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.imglsv_image.Location = new System.Drawing.Point(0, 0);
            this.imglsv_image.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.imglsv_image.Name = "imglsv_image";
            this.imglsv_image.Size = new System.Drawing.Size(1760, 1146);
            this.imglsv_image.TabIndex = 1;
            this.imglsv_image.ItemClick += new ImageListViewDemo.ItemClickEventHandler(this.imglsv_image_ItemClick);
            // 
            // tbp_waferMap
            // 
            this.tbp_waferMap.Controls.Add(this.splitContainer7);
            this.tbp_waferMap.Location = new System.Drawing.Point(4, 22);
            this.tbp_waferMap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbp_waferMap.Name = "tbp_waferMap";
            this.tbp_waferMap.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbp_waferMap.Size = new System.Drawing.Size(1383, 1035);
            this.tbp_waferMap.TabIndex = 4;
            this.tbp_waferMap.Text = "检测Map";
            this.tbp_waferMap.UseVisualStyleBackColor = true;
            // 
            // splitContainer7
            // 
            this.splitContainer7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer7.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer7.Location = new System.Drawing.Point(3, 2);
            this.splitContainer7.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainer7.Name = "splitContainer7";
            // 
            // splitContainer7.Panel1
            // 
            this.splitContainer7.Panel1.Controls.Add(this.btn_GetCryImg);
            this.splitContainer7.Panel1.Controls.Add(this.btn_loadList);
            this.splitContainer7.Panel1.Controls.Add(this.nud_lightIndex);
            this.splitContainer7.Panel1.Controls.Add(this.label2);
            // 
            // splitContainer7.Panel2
            // 
            this.splitContainer7.Panel2.Controls.Add(this.wfg_waferMap);
            this.splitContainer7.Size = new System.Drawing.Size(1377, 1031);
            this.splitContainer7.SplitterDistance = 189;
            this.splitContainer7.TabIndex = 0;
            // 
            // btn_GetCryImg
            // 
            this.btn_GetCryImg.Location = new System.Drawing.Point(8, 62);
            this.btn_GetCryImg.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_GetCryImg.Name = "btn_GetCryImg";
            this.btn_GetCryImg.Size = new System.Drawing.Size(170, 34);
            this.btn_GetCryImg.TabIndex = 6;
            this.btn_GetCryImg.Text = "获取所选晶粒图片";
            this.btn_GetCryImg.UseVisualStyleBackColor = true;
            this.btn_GetCryImg.Click += new System.EventHandler(this.btn_GetCryImg_Click);
            // 
            // btn_loadList
            // 
            this.btn_loadList.Location = new System.Drawing.Point(8, 6);
            this.btn_loadList.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_loadList.Name = "btn_loadList";
            this.btn_loadList.Size = new System.Drawing.Size(170, 22);
            this.btn_loadList.TabIndex = 5;
            this.btn_loadList.Text = "加载晶粒数据";
            this.btn_loadList.UseVisualStyleBackColor = true;
            this.btn_loadList.Click += new System.EventHandler(this.btn_loadList_Click);
            // 
            // nud_lightIndex
            // 
            this.nud_lightIndex.Location = new System.Drawing.Point(43, 34);
            this.nud_lightIndex.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nud_lightIndex.Name = "nud_lightIndex";
            this.nud_lightIndex.Size = new System.Drawing.Size(135, 21);
            this.nud_lightIndex.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 12);
            this.label2.TabIndex = 3;
            this.label2.Text = "道次:";
            // 
            // wfg_waferMap
            // 
            this.wfg_waferMap.DetailGridSize = new System.Drawing.Size(0, 0);
            this.wfg_waferMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wfg_waferMap.IsDetail = false;
            this.wfg_waferMap.Location = new System.Drawing.Point(0, 0);
            this.wfg_waferMap.Margin = new System.Windows.Forms.Padding(4);
            this.wfg_waferMap.Name = "wfg_waferMap";
            this.wfg_waferMap.Size = new System.Drawing.Size(1184, 1031);
            this.wfg_waferMap.TabIndex = 2;
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // FormGoldenDie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1061);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormGoldenDie";
            this.Text = "FormGoldenDie";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormGoldenDie_FormClosing);
            this.Load += new System.EventHandler(this.FormGoldenDie_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer6.Panel1.ResumeLayout(false);
            this.splitContainer6.Panel1.PerformLayout();
            this.splitContainer6.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer6)).EndInit();
            this.splitContainer6.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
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
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tbc_operaPage.ResumeLayout(false);
            this.tbp_getCry.ResumeLayout(false);
            this.splitContainer5.Panel1.ResumeLayout(false);
            this.splitContainer5.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).EndInit();
            this.splitContainer5.ResumeLayout(false);
            this.tbp_modelManager.ResumeLayout(false);
            this.splitContainer8.Panel1.ResumeLayout(false);
            this.splitContainer8.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer8)).EndInit();
            this.splitContainer8.ResumeLayout(false);
            this.tbp_newModelImage.ResumeLayout(false);
            this.tbp_waferMap.ResumeLayout(false);
            this.splitContainer7.Panel1.ResumeLayout(false);
            this.splitContainer7.Panel1.PerformLayout();
            this.splitContainer7.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer7)).EndInit();
            this.splitContainer7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_lightIndex)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ComboBox cbx_inspectItem;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private ViewWindow.HWindow_Final hw_modelImageShow;
        private System.Windows.Forms.Button btn_del;
        private System.Windows.Forms.ListBox lbx_dieLists;
        private System.Windows.Forms.TabControl tbc_operaPage;
        private System.Windows.Forms.TabPage tbp_newModelImage;
        private System.Windows.Forms.TabPage tbp_getCry;
        private System.Windows.Forms.SplitContainer splitContainer5;
        private System.Windows.Forms.ListBox lbx_imageList;
        private System.Windows.Forms.Button btn_mach;
        private ViewWindow.HWindow_Final hw_matchTestView;
        private System.Windows.Forms.Button btn_getCry;
        private System.Windows.Forms.Button btn_startAdd;
        private System.Windows.Forms.Button btn_train;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private ViewWindow.HWindow_Final hw_modelMean;
        private ViewWindow.HWindow_Final hw_modelVar;
        private System.Windows.Forms.PropertyGrid ppgt_param;
        private System.Windows.Forms.Button btn_saveModel;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.ComboBox cbx_imgType;
        private System.Windows.Forms.SplitContainer splitContainer6;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.TextBox txt_modelName;
        private System.Windows.Forms.Button btn_addVariationModel;
        private System.Windows.Forms.ListBox lbx_variationModels;
        private System.Windows.Forms.TabPage tbp_waferMap;
        private System.Windows.Forms.SplitContainer splitContainer7;
        private WaferDisp.WaferGrid wfg_waferMap;
        private System.Windows.Forms.NumericUpDown nud_lightIndex;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_loadList;
        private System.Windows.Forms.Button btn_GetCryImg;
        private ImageListViewDemo.ImageListView imglsv_image;
        private System.Windows.Forms.Button btn_loadLocalImg;
        private System.Windows.Forms.ComboBox cbx_model_type;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabPage tbp_modelManager;
        private System.Windows.Forms.SplitContainer splitContainer8;
        private System.Windows.Forms.Button btn_setFontRegion;
        private ViewWindow.HWindow_Final hw_variaModelManager;
        private System.Windows.Forms.Button btn_clearMainRegion;
        private System.Windows.Forms.Button btn_setBackRegion;
    }
}