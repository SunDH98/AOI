
namespace IntranetReader
{
    partial class FormReader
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
            this.dtgv_fileData = new System.Windows.Forms.DataGridView();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tblp_paramCan = new System.Windows.Forms.TableLayoutPanel();
            this.ppg_ReadFileParam = new System.Windows.Forms.PropertyGrid();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_testFindRecipe = new System.Windows.Forms.Button();
            this.btn_updateStandard = new System.Windows.Forms.Button();
            this.btn_ReadFile = new System.Windows.Forms.Button();
            this.dataGridView_ReciptData = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_saveStandard = new System.Windows.Forms.Button();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_setRecipe = new System.Windows.Forms.Button();
            this.cbx_recipe = new System.Windows.Forms.ComboBox();
            this.btn_removeCol = new System.Windows.Forms.Button();
            this.btn_delRow = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.btn_addCotrolItem = new System.Windows.Forms.Button();
            this.btn_delControlItem = new System.Windows.Forms.Button();
            this.btn_delControl = new System.Windows.Forms.Button();
            this.txt_ControlName = new System.Windows.Forms.TextBox();
            this.btn_addControl = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cbx_controlType = new System.Windows.Forms.ComboBox();
            this.dtgv_Judge = new System.Windows.Forms.DataGridView();
            this.splitContainer5 = new System.Windows.Forms.SplitContainer();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_fileData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tblp_paramCan.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_ReciptData)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.Panel1.SuspendLayout();
            this.splitContainer4.Panel2.SuspendLayout();
            this.splitContainer4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_Judge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).BeginInit();
            this.splitContainer5.Panel1.SuspendLayout();
            this.splitContainer5.Panel2.SuspendLayout();
            this.splitContainer5.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtgv_fileData
            // 
            this.dtgv_fileData.AllowUserToAddRows = false;
            this.dtgv_fileData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_fileData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_fileData.Location = new System.Drawing.Point(3, 48);
            this.dtgv_fileData.Name = "dtgv_fileData";
            this.dtgv_fileData.RowHeadersVisible = false;
            this.dtgv_fileData.RowTemplate.Height = 23;
            this.dtgv_fileData.Size = new System.Drawing.Size(321, 672);
            this.dtgv_fileData.TabIndex = 0;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tblp_paramCan);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel3);
            this.splitContainer1.Size = new System.Drawing.Size(702, 723);
            this.splitContainer1.SplitterDistance = 371;
            this.splitContainer1.TabIndex = 2;
            // 
            // tblp_paramCan
            // 
            this.tblp_paramCan.ColumnCount = 1;
            this.tblp_paramCan.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblp_paramCan.Controls.Add(this.ppg_ReadFileParam, 0, 0);
            this.tblp_paramCan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblp_paramCan.Location = new System.Drawing.Point(0, 0);
            this.tblp_paramCan.Name = "tblp_paramCan";
            this.tblp_paramCan.RowCount = 1;
            this.tblp_paramCan.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblp_paramCan.Size = new System.Drawing.Size(371, 723);
            this.tblp_paramCan.TabIndex = 0;
            // 
            // ppg_ReadFileParam
            // 
            this.ppg_ReadFileParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppg_ReadFileParam.Location = new System.Drawing.Point(3, 3);
            this.ppg_ReadFileParam.Name = "ppg_ReadFileParam";
            this.ppg_ReadFileParam.Size = new System.Drawing.Size(365, 717);
            this.ppg_ReadFileParam.TabIndex = 5;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.dtgv_fileData, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.352087F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 93.64791F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(327, 723);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(321, 39);
            this.panel2.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_testFindRecipe);
            this.panel1.Controls.Add(this.btn_updateStandard);
            this.panel1.Controls.Add(this.btn_ReadFile);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(321, 39);
            this.panel1.TabIndex = 0;
            // 
            // btn_testFindRecipe
            // 
            this.btn_testFindRecipe.Location = new System.Drawing.Point(159, 9);
            this.btn_testFindRecipe.Name = "btn_testFindRecipe";
            this.btn_testFindRecipe.Size = new System.Drawing.Size(75, 23);
            this.btn_testFindRecipe.TabIndex = 2;
            this.btn_testFindRecipe.Text = "测试";
            this.btn_testFindRecipe.UseVisualStyleBackColor = true;
            this.btn_testFindRecipe.Click += new System.EventHandler(this.btn_testFindRecipe_Click);
            // 
            // btn_updateStandard
            // 
            this.btn_updateStandard.Location = new System.Drawing.Point(240, 9);
            this.btn_updateStandard.Name = "btn_updateStandard";
            this.btn_updateStandard.Size = new System.Drawing.Size(75, 23);
            this.btn_updateStandard.TabIndex = 1;
            this.btn_updateStandard.Text = "更新列表";
            this.btn_updateStandard.UseVisualStyleBackColor = true;
            this.btn_updateStandard.Click += new System.EventHandler(this.btn_updateStandard_Click);
            // 
            // btn_ReadFile
            // 
            this.btn_ReadFile.Location = new System.Drawing.Point(3, 9);
            this.btn_ReadFile.Name = "btn_ReadFile";
            this.btn_ReadFile.Size = new System.Drawing.Size(75, 23);
            this.btn_ReadFile.TabIndex = 0;
            this.btn_ReadFile.Text = "读取文件";
            this.btn_ReadFile.UseVisualStyleBackColor = true;
            this.btn_ReadFile.Click += new System.EventHandler(this.btn_ReadFile_Click);
            // 
            // dataGridView_ReciptData
            // 
            this.dataGridView_ReciptData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_ReciptData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_ReciptData.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_ReciptData.MultiSelect = false;
            this.dataGridView_ReciptData.Name = "dataGridView_ReciptData";
            this.dataGridView_ReciptData.RowHeadersWidth = 70;
            this.dataGridView_ReciptData.RowTemplate.Height = 23;
            this.dataGridView_ReciptData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridView_ReciptData.Size = new System.Drawing.Size(556, 406);
            this.dataGridView_ReciptData.TabIndex = 10;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.splitContainer2);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(562, 723);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "维护列表";
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(3, 17);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.splitContainer3);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.groupBox3);
            this.splitContainer2.Size = new System.Drawing.Size(556, 703);
            this.splitContainer2.SplitterDistance = 445;
            this.splitContainer2.TabIndex = 11;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.dataGridView_ReciptData);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.tableLayoutPanel2);
            this.splitContainer3.Size = new System.Drawing.Size(556, 445);
            this.splitContainer3.SplitterDistance = 406;
            this.splitContainer3.TabIndex = 11;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 5;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.97297F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 77.02702F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 74F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tableLayoutPanel2.Controls.Add(this.btn_saveStandard, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel4, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btn_removeCol, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.btn_delRow, 3, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(556, 35);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btn_saveStandard
            // 
            this.btn_saveStandard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_saveStandard.Location = new System.Drawing.Point(3, 3);
            this.btn_saveStandard.Name = "btn_saveStandard";
            this.btn_saveStandard.Size = new System.Drawing.Size(69, 29);
            this.btn_saveStandard.TabIndex = 0;
            this.btn_saveStandard.Text = "保存列表";
            this.btn_saveStandard.UseVisualStyleBackColor = true;
            this.btn_saveStandard.Click += new System.EventHandler(this.btn_saveStandard_Click);
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.2657F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64.7343F));
            this.tableLayoutPanel4.Controls.Add(this.btn_setRecipe, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.cbx_recipe, 1, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(78, 3);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(247, 29);
            this.tableLayoutPanel4.TabIndex = 1;
            // 
            // btn_setRecipe
            // 
            this.btn_setRecipe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_setRecipe.Location = new System.Drawing.Point(3, 3);
            this.btn_setRecipe.Name = "btn_setRecipe";
            this.btn_setRecipe.Size = new System.Drawing.Size(81, 23);
            this.btn_setRecipe.TabIndex = 1;
            this.btn_setRecipe.Text = "设置配方";
            this.btn_setRecipe.UseVisualStyleBackColor = true;
            this.btn_setRecipe.Click += new System.EventHandler(this.btn_addControl_Click);
            // 
            // cbx_recipe
            // 
            this.cbx_recipe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbx_recipe.FormattingEnabled = true;
            this.cbx_recipe.Location = new System.Drawing.Point(90, 3);
            this.cbx_recipe.Name = "cbx_recipe";
            this.cbx_recipe.Size = new System.Drawing.Size(154, 20);
            this.cbx_recipe.TabIndex = 2;
            // 
            // btn_removeCol
            // 
            this.btn_removeCol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_removeCol.Location = new System.Drawing.Point(331, 3);
            this.btn_removeCol.Name = "btn_removeCol";
            this.btn_removeCol.Size = new System.Drawing.Size(68, 29);
            this.btn_removeCol.TabIndex = 2;
            this.btn_removeCol.Text = "删除列";
            this.btn_removeCol.UseVisualStyleBackColor = true;
            this.btn_removeCol.Click += new System.EventHandler(this.btn_removeCol_Click);
            // 
            // btn_delRow
            // 
            this.btn_delRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_delRow.Location = new System.Drawing.Point(405, 3);
            this.btn_delRow.Name = "btn_delRow";
            this.btn_delRow.Size = new System.Drawing.Size(69, 29);
            this.btn_delRow.TabIndex = 3;
            this.btn_delRow.Text = "删除行";
            this.btn_delRow.UseVisualStyleBackColor = true;
            this.btn_delRow.Click += new System.EventHandler(this.btn_delRow_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.splitContainer4);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(0, 0);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(556, 254);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "卡控";
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer4.Location = new System.Drawing.Point(3, 17);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer4.Panel1
            // 
            this.splitContainer4.Panel1.Controls.Add(this.btn_addCotrolItem);
            this.splitContainer4.Panel1.Controls.Add(this.btn_delControlItem);
            this.splitContainer4.Panel1.Controls.Add(this.btn_delControl);
            this.splitContainer4.Panel1.Controls.Add(this.txt_ControlName);
            this.splitContainer4.Panel1.Controls.Add(this.btn_addControl);
            this.splitContainer4.Panel1.Controls.Add(this.label1);
            this.splitContainer4.Panel1.Controls.Add(this.cbx_controlType);
            // 
            // splitContainer4.Panel2
            // 
            this.splitContainer4.Panel2.Controls.Add(this.dtgv_Judge);
            this.splitContainer4.Size = new System.Drawing.Size(550, 234);
            this.splitContainer4.TabIndex = 12;
            // 
            // btn_addCotrolItem
            // 
            this.btn_addCotrolItem.Font = new System.Drawing.Font("宋体", 12F);
            this.btn_addCotrolItem.Location = new System.Drawing.Point(441, 9);
            this.btn_addCotrolItem.Name = "btn_addCotrolItem";
            this.btn_addCotrolItem.Size = new System.Drawing.Size(26, 23);
            this.btn_addCotrolItem.TabIndex = 7;
            this.btn_addCotrolItem.Text = "+";
            this.btn_addCotrolItem.UseVisualStyleBackColor = true;
            this.btn_addCotrolItem.Click += new System.EventHandler(this.btn_addCotrolItem_Click);
            // 
            // btn_delControlItem
            // 
            this.btn_delControlItem.Font = new System.Drawing.Font("宋体", 12F);
            this.btn_delControlItem.Location = new System.Drawing.Point(473, 9);
            this.btn_delControlItem.Name = "btn_delControlItem";
            this.btn_delControlItem.Size = new System.Drawing.Size(26, 23);
            this.btn_delControlItem.TabIndex = 8;
            this.btn_delControlItem.Text = "-";
            this.btn_delControlItem.UseVisualStyleBackColor = true;
            this.btn_delControlItem.Click += new System.EventHandler(this.btn_delControlItem_Click);
            // 
            // btn_delControl
            // 
            this.btn_delControl.Location = new System.Drawing.Point(354, 11);
            this.btn_delControl.Name = "btn_delControl";
            this.btn_delControl.Size = new System.Drawing.Size(53, 23);
            this.btn_delControl.TabIndex = 4;
            this.btn_delControl.Text = "删除";
            this.btn_delControl.UseVisualStyleBackColor = true;
            this.btn_delControl.Click += new System.EventHandler(this.btn_delControl_Click);
            // 
            // txt_ControlName
            // 
            this.txt_ControlName.Location = new System.Drawing.Point(265, 13);
            this.txt_ControlName.Name = "txt_ControlName";
            this.txt_ControlName.Size = new System.Drawing.Size(83, 21);
            this.txt_ControlName.TabIndex = 3;
            // 
            // btn_addControl
            // 
            this.btn_addControl.Location = new System.Drawing.Point(207, 14);
            this.btn_addControl.Name = "btn_addControl";
            this.btn_addControl.Size = new System.Drawing.Size(52, 23);
            this.btn_addControl.TabIndex = 2;
            this.btn_addControl.Text = "添加";
            this.btn_addControl.UseVisualStyleBackColor = true;
            this.btn_addControl.Click += new System.EventHandler(this.btn_addControl_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 12F);
            this.label1.Location = new System.Drawing.Point(3, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "卡控方式:";
            // 
            // cbx_controlType
            // 
            this.cbx_controlType.Font = new System.Drawing.Font("宋体", 12F);
            this.cbx_controlType.FormattingEnabled = true;
            this.cbx_controlType.Location = new System.Drawing.Point(83, 14);
            this.cbx_controlType.Name = "cbx_controlType";
            this.cbx_controlType.Size = new System.Drawing.Size(118, 24);
            this.cbx_controlType.TabIndex = 0;
            this.cbx_controlType.SelectedIndexChanged += new System.EventHandler(this.cbx_controlType_SelectedIndexChanged);
            // 
            // dtgv_Judge
            // 
            this.dtgv_Judge.AllowUserToAddRows = false;
            this.dtgv_Judge.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_Judge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_Judge.Location = new System.Drawing.Point(0, 0);
            this.dtgv_Judge.MultiSelect = false;
            this.dtgv_Judge.Name = "dtgv_Judge";
            this.dtgv_Judge.RowHeadersVisible = false;
            this.dtgv_Judge.RowTemplate.Height = 23;
            this.dtgv_Judge.Size = new System.Drawing.Size(550, 180);
            this.dtgv_Judge.TabIndex = 11;
            // 
            // splitContainer5
            // 
            this.splitContainer5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer5.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer5.Location = new System.Drawing.Point(0, 0);
            this.splitContainer5.Name = "splitContainer5";
            // 
            // splitContainer5.Panel1
            // 
            this.splitContainer5.Panel1.Controls.Add(this.splitContainer1);
            // 
            // splitContainer5.Panel2
            // 
            this.splitContainer5.Panel2.Controls.Add(this.groupBox2);
            this.splitContainer5.Size = new System.Drawing.Size(1268, 723);
            this.splitContainer5.SplitterDistance = 702;
            this.splitContainer5.TabIndex = 12;
            // 
            // FormReader
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1268, 723);
            this.Controls.Add(this.splitContainer5);
            this.Name = "FormReader";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.FormReader_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_fileData)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tblp_paramCan.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_ReciptData)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.splitContainer4.Panel1.ResumeLayout(false);
            this.splitContainer4.Panel1.PerformLayout();
            this.splitContainer4.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_Judge)).EndInit();
            this.splitContainer5.Panel1.ResumeLayout(false);
            this.splitContainer5.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).EndInit();
            this.splitContainer5.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgv_fileData;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_ReadFile;
        private System.Windows.Forms.DataGridView dataGridView_ReciptData;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView dtgv_Judge;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_updateStandard;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btn_saveStandard;
        private System.Windows.Forms.Button btn_setRecipe;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.ComboBox cbx_recipe;
        private System.Windows.Forms.Button btn_removeCol;
        private System.Windows.Forms.SplitContainer splitContainer4;
        private System.Windows.Forms.Button btn_addControl;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbx_controlType;
        private System.Windows.Forms.TextBox txt_ControlName;
        private System.Windows.Forms.Button btn_delControl;
        private System.Windows.Forms.Button btn_addCotrolItem;
        private System.Windows.Forms.Button btn_delControlItem;
        private System.Windows.Forms.Button btn_testFindRecipe;
        private System.Windows.Forms.Button btn_delRow;
        private System.Windows.Forms.SplitContainer splitContainer5;
        private System.Windows.Forms.TableLayoutPanel tblp_paramCan;
        private System.Windows.Forms.PropertyGrid ppg_ReadFileParam;
    }
}

