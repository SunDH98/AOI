namespace OutReportManager
{
    partial class FormComBineSelfFile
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
                components.Dispose ();
            }
            base.Dispose (disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ckb_isOutProbeFile = new System.Windows.Forms.CheckBox();
            this.dtgv_fontMes = new System.Windows.Forms.DataGridView();
            this.col_fontHeadText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_fontData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.dtgv_mes = new System.Windows.Forms.DataGridView();
            this.col_headText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_data = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_outProbeDataModel = new System.Windows.Forms.Button();
            this.btn_loadProbeDataModel = new System.Windows.Forms.Button();
            this.btn_saveManager = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lbx_publicDataFormItem = new System.Windows.Forms.ListBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txt_dataItemComponent = new System.Windows.Forms.TextBox();
            this.lbl_selectItem = new System.Windows.Forms.Label();
            this.txt_newItemName = new System.Windows.Forms.TextBox();
            this.btn_delSelectItem = new System.Windows.Forms.Button();
            this.btn_addNewItem = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txt_unit = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_outProbeHeadModel = new System.Windows.Forms.Button();
            this.btn_saveFontManager = new System.Windows.Forms.Button();
            this.btn_loadProbeHeadModel = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lbx_publicFontDataFromItem = new System.Windows.Forms.ListBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txt_fontDataItemComponent = new System.Windows.Forms.TextBox();
            this.lbl_selectFontItem = new System.Windows.Forms.Label();
            this.txt_newFontItemName = new System.Windows.Forms.TextBox();
            this.btn_delSelectFontItem = new System.Windows.Forms.Button();
            this.btn_addNewFontItem = new System.Windows.Forms.Button();
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_fontMes)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_mes)).BeginInit();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ckb_isOutProbeFile);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(2, 575);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(727, 112);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "文件参数";
            // 
            // ckb_isOutProbeFile
            // 
            this.ckb_isOutProbeFile.AutoSize = true;
            this.ckb_isOutProbeFile.Font = new System.Drawing.Font("宋体", 10F);
            this.ckb_isOutProbeFile.Location = new System.Drawing.Point(6, 18);
            this.ckb_isOutProbeFile.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_isOutProbeFile.Name = "ckb_isOutProbeFile";
            this.ckb_isOutProbeFile.Size = new System.Drawing.Size(110, 18);
            this.ckb_isOutProbeFile.TabIndex = 5;
            this.ckb_isOutProbeFile.Text = "是否输出文件";
            this.ckb_isOutProbeFile.UseVisualStyleBackColor = true;
            this.ckb_isOutProbeFile.Click += new System.EventHandler(this.ckb_isOutProbeFile_CheckedChanged);
            // 
            // dtgv_fontMes
            // 
            this.dtgv_fontMes.AllowUserToAddRows = false;
            this.dtgv_fontMes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_fontMes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_fontHeadText,
            this.col_fontData});
            this.dtgv_fontMes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_fontMes.Location = new System.Drawing.Point(3, 3);
            this.dtgv_fontMes.Name = "dtgv_fontMes";
            this.dtgv_fontMes.RowHeadersWidth = 51;
            this.dtgv_fontMes.RowTemplate.Height = 23;
            this.dtgv_fontMes.Size = new System.Drawing.Size(324, 254);
            this.dtgv_fontMes.TabIndex = 0;
            this.dtgv_fontMes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_fontMes_CellClick);
            // 
            // col_fontHeadText
            // 
            this.col_fontHeadText.HeaderText = "前标题";
            this.col_fontHeadText.MinimumWidth = 6;
            this.col_fontHeadText.Name = "col_fontHeadText";
            this.col_fontHeadText.Width = 150;
            // 
            // col_fontData
            // 
            this.col_fontData.HeaderText = "内容";
            this.col_fontData.MinimumWidth = 6;
            this.col_fontData.Name = "col_fontData";
            this.col_fontData.Width = 250;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 198F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.propertyGrid1, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 83.16401F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.83599F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(929, 689);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel4, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(2, 2);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46.81979F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 53.18021F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(727, 569);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46.25213F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 53.74787F));
            this.tableLayoutPanel4.Controls.Add(this.dtgv_mes, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.panel2, 1, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 269);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 297F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 297F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 297F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(721, 297);
            this.tableLayoutPanel4.TabIndex = 2;
            // 
            // dtgv_mes
            // 
            this.dtgv_mes.AllowUserToAddRows = false;
            this.dtgv_mes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_mes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_headText,
            this.col_data});
            this.dtgv_mes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_mes.Location = new System.Drawing.Point(3, 3);
            this.dtgv_mes.Name = "dtgv_mes";
            this.dtgv_mes.RowHeadersWidth = 51;
            this.dtgv_mes.RowTemplate.Height = 23;
            this.dtgv_mes.Size = new System.Drawing.Size(327, 291);
            this.dtgv_mes.TabIndex = 1;
            this.dtgv_mes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_mes_CellClick);
            // 
            // col_headText
            // 
            this.col_headText.HeaderText = "数据标题";
            this.col_headText.MinimumWidth = 6;
            this.col_headText.Name = "col_headText";
            this.col_headText.Width = 150;
            // 
            // col_data
            // 
            this.col_data.HeaderText = "数据";
            this.col_data.MinimumWidth = 6;
            this.col_data.Name = "col_data";
            this.col_data.Width = 250;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btn_outProbeDataModel);
            this.panel2.Controls.Add(this.btn_loadProbeDataModel);
            this.panel2.Controls.Add(this.btn_saveManager);
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Controls.Add(this.groupBox5);
            this.panel2.Controls.Add(this.lbl_selectItem);
            this.panel2.Controls.Add(this.txt_newItemName);
            this.panel2.Controls.Add(this.btn_delSelectItem);
            this.panel2.Controls.Add(this.btn_addNewItem);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(336, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(382, 291);
            this.panel2.TabIndex = 2;
            // 
            // btn_outProbeDataModel
            // 
            this.btn_outProbeDataModel.Location = new System.Drawing.Point(292, 84);
            this.btn_outProbeDataModel.Name = "btn_outProbeDataModel";
            this.btn_outProbeDataModel.Size = new System.Drawing.Size(89, 33);
            this.btn_outProbeDataModel.TabIndex = 33;
            this.btn_outProbeDataModel.Text = "输出内容模板";
            this.btn_outProbeDataModel.UseVisualStyleBackColor = true;
            this.btn_outProbeDataModel.Click += new System.EventHandler(this.btn_outProbeDataModel_Click);
            // 
            // btn_loadProbeDataModel
            // 
            this.btn_loadProbeDataModel.Location = new System.Drawing.Point(198, 84);
            this.btn_loadProbeDataModel.Name = "btn_loadProbeDataModel";
            this.btn_loadProbeDataModel.Size = new System.Drawing.Size(91, 33);
            this.btn_loadProbeDataModel.TabIndex = 32;
            this.btn_loadProbeDataModel.Text = "加载内容模板";
            this.btn_loadProbeDataModel.UseVisualStyleBackColor = true;
            this.btn_loadProbeDataModel.Click += new System.EventHandler(this.btn_loadProbeDataModel_Click);
            // 
            // btn_saveManager
            // 
            this.btn_saveManager.Location = new System.Drawing.Point(4, 82);
            this.btn_saveManager.Margin = new System.Windows.Forms.Padding(2);
            this.btn_saveManager.Name = "btn_saveManager";
            this.btn_saveManager.Size = new System.Drawing.Size(75, 26);
            this.btn_saveManager.TabIndex = 31;
            this.btn_saveManager.Text = "保存编辑";
            this.btn_saveManager.UseVisualStyleBackColor = true;
            this.btn_saveManager.Click += new System.EventHandler(this.btn_saveManager_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lbx_publicDataFormItem);
            this.groupBox2.Location = new System.Drawing.Point(4, 110);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(400, 117);
            this.groupBox2.TabIndex = 30;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "公用类型数据";
            // 
            // lbx_publicDataFormItem
            // 
            this.lbx_publicDataFormItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_publicDataFormItem.FormattingEnabled = true;
            this.lbx_publicDataFormItem.ItemHeight = 12;
            this.lbx_publicDataFormItem.Location = new System.Drawing.Point(2, 16);
            this.lbx_publicDataFormItem.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_publicDataFormItem.Name = "lbx_publicDataFormItem";
            this.lbx_publicDataFormItem.Size = new System.Drawing.Size(396, 99);
            this.lbx_publicDataFormItem.TabIndex = 8;
            this.lbx_publicDataFormItem.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbx_publicDataFormItem_MouseDoubleClick);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txt_dataItemComponent);
            this.groupBox5.Location = new System.Drawing.Point(4, 30);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox5.Size = new System.Drawing.Size(405, 50);
            this.groupBox5.TabIndex = 29;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "当前项数据组成";
            // 
            // txt_dataItemComponent
            // 
            this.txt_dataItemComponent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_dataItemComponent.Location = new System.Drawing.Point(2, 16);
            this.txt_dataItemComponent.Margin = new System.Windows.Forms.Padding(2);
            this.txt_dataItemComponent.Multiline = true;
            this.txt_dataItemComponent.Name = "txt_dataItemComponent";
            this.txt_dataItemComponent.Size = new System.Drawing.Size(401, 32);
            this.txt_dataItemComponent.TabIndex = 14;
            // 
            // lbl_selectItem
            // 
            this.lbl_selectItem.AutoSize = true;
            this.lbl_selectItem.Font = new System.Drawing.Font("宋体", 15F);
            this.lbl_selectItem.Location = new System.Drawing.Point(3, 4);
            this.lbl_selectItem.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_selectItem.Name = "lbl_selectItem";
            this.lbl_selectItem.Size = new System.Drawing.Size(79, 20);
            this.lbl_selectItem.TabIndex = 28;
            this.lbl_selectItem.Text = "选择项:";
            // 
            // txt_newItemName
            // 
            this.txt_newItemName.Font = new System.Drawing.Font("宋体", 12F);
            this.txt_newItemName.Location = new System.Drawing.Point(90, 234);
            this.txt_newItemName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_newItemName.Name = "txt_newItemName";
            this.txt_newItemName.Size = new System.Drawing.Size(137, 26);
            this.txt_newItemName.TabIndex = 27;
            // 
            // btn_delSelectItem
            // 
            this.btn_delSelectItem.Location = new System.Drawing.Point(233, 231);
            this.btn_delSelectItem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_delSelectItem.Name = "btn_delSelectItem";
            this.btn_delSelectItem.Size = new System.Drawing.Size(137, 33);
            this.btn_delSelectItem.TabIndex = 26;
            this.btn_delSelectItem.Text = "删除选中项";
            this.btn_delSelectItem.UseVisualStyleBackColor = true;
            this.btn_delSelectItem.Click += new System.EventHandler(this.btn_delSelectItem_Click);
            // 
            // btn_addNewItem
            // 
            this.btn_addNewItem.Location = new System.Drawing.Point(4, 231);
            this.btn_addNewItem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_addNewItem.Name = "btn_addNewItem";
            this.btn_addNewItem.Size = new System.Drawing.Size(80, 33);
            this.btn_addNewItem.TabIndex = 25;
            this.btn_addNewItem.Text = "添加新项";
            this.btn_addNewItem.UseVisualStyleBackColor = true;
            this.btn_addNewItem.Click += new System.EventHandler(this.btn_addNewItem_Click);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.86057F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54.13943F));
            this.tableLayoutPanel3.Controls.Add(this.dtgv_fontMes, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.panel1, 1, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 260F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(721, 260);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txt_unit);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btn_outProbeHeadModel);
            this.panel1.Controls.Add(this.btn_saveFontManager);
            this.panel1.Controls.Add(this.btn_loadProbeHeadModel);
            this.panel1.Controls.Add(this.groupBox3);
            this.panel1.Controls.Add(this.groupBox4);
            this.panel1.Controls.Add(this.lbl_selectFontItem);
            this.panel1.Controls.Add(this.txt_newFontItemName);
            this.panel1.Controls.Add(this.btn_delSelectFontItem);
            this.panel1.Controls.Add(this.btn_addNewFontItem);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(333, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(385, 254);
            this.panel1.TabIndex = 1;
            // 
            // txt_unit
            // 
            this.txt_unit.Location = new System.Drawing.Point(143, 79);
            this.txt_unit.Name = "txt_unit";
            this.txt_unit.Size = new System.Drawing.Size(33, 21);
            this.txt_unit.TabIndex = 30;
            this.txt_unit.TextChanged += new System.EventHandler(this.Txt_unit_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(90, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 12);
            this.label2.TabIndex = 29;
            this.label2.Text = "分隔符:";
            // 
            // btn_outProbeHeadModel
            // 
            this.btn_outProbeHeadModel.Location = new System.Drawing.Point(287, 79);
            this.btn_outProbeHeadModel.Name = "btn_outProbeHeadModel";
            this.btn_outProbeHeadModel.Size = new System.Drawing.Size(98, 33);
            this.btn_outProbeHeadModel.TabIndex = 28;
            this.btn_outProbeHeadModel.Text = "输出标题模板";
            this.btn_outProbeHeadModel.UseVisualStyleBackColor = true;
            this.btn_outProbeHeadModel.Click += new System.EventHandler(this.btn_outProbeHeadModel_Click);
            // 
            // btn_saveFontManager
            // 
            this.btn_saveFontManager.Location = new System.Drawing.Point(3, 78);
            this.btn_saveFontManager.Margin = new System.Windows.Forms.Padding(2);
            this.btn_saveFontManager.Name = "btn_saveFontManager";
            this.btn_saveFontManager.Size = new System.Drawing.Size(75, 26);
            this.btn_saveFontManager.TabIndex = 24;
            this.btn_saveFontManager.Text = "保存编辑";
            this.btn_saveFontManager.UseVisualStyleBackColor = true;
            this.btn_saveFontManager.Click += new System.EventHandler(this.btn_saveFontManager_Click);
            // 
            // btn_loadProbeHeadModel
            // 
            this.btn_loadProbeHeadModel.Location = new System.Drawing.Point(190, 79);
            this.btn_loadProbeHeadModel.Name = "btn_loadProbeHeadModel";
            this.btn_loadProbeHeadModel.Size = new System.Drawing.Size(91, 33);
            this.btn_loadProbeHeadModel.TabIndex = 27;
            this.btn_loadProbeHeadModel.Text = "加载标题模板";
            this.btn_loadProbeHeadModel.UseVisualStyleBackColor = true;
            this.btn_loadProbeHeadModel.Click += new System.EventHandler(this.btn_loadProbeHeadModel_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lbx_publicFontDataFromItem);
            this.groupBox3.Location = new System.Drawing.Point(3, 107);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(400, 110);
            this.groupBox3.TabIndex = 17;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "公用类型数据";
            // 
            // lbx_publicFontDataFromItem
            // 
            this.lbx_publicFontDataFromItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_publicFontDataFromItem.FormattingEnabled = true;
            this.lbx_publicFontDataFromItem.ItemHeight = 12;
            this.lbx_publicFontDataFromItem.Location = new System.Drawing.Point(2, 16);
            this.lbx_publicFontDataFromItem.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_publicFontDataFromItem.Name = "lbx_publicFontDataFromItem";
            this.lbx_publicFontDataFromItem.Size = new System.Drawing.Size(396, 92);
            this.lbx_publicFontDataFromItem.TabIndex = 8;
            this.lbx_publicFontDataFromItem.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbx_publicFontDataFromItem_MouseDoubleClick);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txt_fontDataItemComponent);
            this.groupBox4.Location = new System.Drawing.Point(3, 31);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox4.Size = new System.Drawing.Size(405, 47);
            this.groupBox4.TabIndex = 16;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "当前项数据组成";
            // 
            // txt_fontDataItemComponent
            // 
            this.txt_fontDataItemComponent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_fontDataItemComponent.Location = new System.Drawing.Point(2, 16);
            this.txt_fontDataItemComponent.Margin = new System.Windows.Forms.Padding(2);
            this.txt_fontDataItemComponent.Multiline = true;
            this.txt_fontDataItemComponent.Name = "txt_fontDataItemComponent";
            this.txt_fontDataItemComponent.Size = new System.Drawing.Size(401, 29);
            this.txt_fontDataItemComponent.TabIndex = 14;
            // 
            // lbl_selectFontItem
            // 
            this.lbl_selectFontItem.AutoSize = true;
            this.lbl_selectFontItem.Font = new System.Drawing.Font("宋体", 15F);
            this.lbl_selectFontItem.Location = new System.Drawing.Point(2, 6);
            this.lbl_selectFontItem.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_selectFontItem.Name = "lbl_selectFontItem";
            this.lbl_selectFontItem.Size = new System.Drawing.Size(79, 20);
            this.lbl_selectFontItem.TabIndex = 11;
            this.lbl_selectFontItem.Text = "选择项:";
            // 
            // txt_newFontItemName
            // 
            this.txt_newFontItemName.Font = new System.Drawing.Font("宋体", 12F);
            this.txt_newFontItemName.Location = new System.Drawing.Point(88, 220);
            this.txt_newFontItemName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_newFontItemName.Name = "txt_newFontItemName";
            this.txt_newFontItemName.Size = new System.Drawing.Size(137, 26);
            this.txt_newFontItemName.TabIndex = 10;
            // 
            // btn_delSelectFontItem
            // 
            this.btn_delSelectFontItem.Location = new System.Drawing.Point(231, 219);
            this.btn_delSelectFontItem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_delSelectFontItem.Name = "btn_delSelectFontItem";
            this.btn_delSelectFontItem.Size = new System.Drawing.Size(158, 27);
            this.btn_delSelectFontItem.TabIndex = 9;
            this.btn_delSelectFontItem.Text = "删除选中项";
            this.btn_delSelectFontItem.UseVisualStyleBackColor = true;
            this.btn_delSelectFontItem.Click += new System.EventHandler(this.btn_delSelectFontItem_Click);
            // 
            // btn_addNewFontItem
            // 
            this.btn_addNewFontItem.Location = new System.Drawing.Point(6, 218);
            this.btn_addNewFontItem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_addNewFontItem.Name = "btn_addNewFontItem";
            this.btn_addNewFontItem.Size = new System.Drawing.Size(80, 33);
            this.btn_addNewFontItem.TabIndex = 8;
            this.btn_addNewFontItem.Text = "添加新项";
            this.btn_addNewFontItem.UseVisualStyleBackColor = true;
            this.btn_addNewFontItem.Click += new System.EventHandler(this.btn_addNewFontItem_Click);
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid1.Location = new System.Drawing.Point(734, 3);
            this.propertyGrid1.Name = "propertyGrid1";
            this.tableLayoutPanel1.SetRowSpan(this.propertyGrid1, 2);
            this.propertyGrid1.Size = new System.Drawing.Size(192, 683);
            this.propertyGrid1.TabIndex = 2;
            this.propertyGrid1.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(this.propertyGrid1_PropertyValueChanged);
            // 
            // FormComBineSelfFile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormComBineSelfFile";
            this.Size = new System.Drawing.Size(929, 689);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_fontMes)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_mes)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox ckb_isOutProbeFile;
        private System.Windows.Forms.DataGridView dtgv_fontMes;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_fontHeadText;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_fontData;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.DataGridView dtgv_mes;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_headText;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_data;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_outProbeDataModel;
        private System.Windows.Forms.Button btn_loadProbeDataModel;
        private System.Windows.Forms.Button btn_saveManager;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox lbx_publicDataFormItem;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txt_dataItemComponent;
        private System.Windows.Forms.Label lbl_selectItem;
        private System.Windows.Forms.TextBox txt_newItemName;
        private System.Windows.Forms.Button btn_delSelectItem;
        private System.Windows.Forms.Button btn_addNewItem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_outProbeHeadModel;
        private System.Windows.Forms.Button btn_saveFontManager;
        private System.Windows.Forms.Button btn_loadProbeHeadModel;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ListBox lbx_publicFontDataFromItem;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txt_fontDataItemComponent;
        private System.Windows.Forms.Label lbl_selectFontItem;
        private System.Windows.Forms.TextBox txt_newFontItemName;
        private System.Windows.Forms.Button btn_delSelectFontItem;
        private System.Windows.Forms.Button btn_addNewFontItem;
        private System.Windows.Forms.PropertyGrid propertyGrid1;
        private System.Windows.Forms.TextBox txt_unit;
        private System.Windows.Forms.Label label2;
    }
}
