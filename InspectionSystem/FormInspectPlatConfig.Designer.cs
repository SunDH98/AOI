
namespace InspectionSystem
{
    partial class FormInspectPlatConfig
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_newBin = new System.Windows.Forms.TextBox();
            this.btn_modiRegionColor = new System.Windows.Forms.Button();
            this.btn_modifyRegionColor = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_methBin = new System.Windows.Forms.TextBox();
            this.btn_delCurMeth = new System.Windows.Forms.Button();
            this.txt_newMethName = new System.Windows.Forms.TextBox();
            this.btn_modifyMethName = new System.Windows.Forms.Button();
            this.lbl_curMeth = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_newInspectMethName = new System.Windows.Forms.TextBox();
            this.cbx_inspectMethType = new System.Windows.Forms.ComboBox();
            this.btn_addNewMeth = new System.Windows.Forms.Button();
            this.lbx_meth = new System.Windows.Forms.ListBox();
            this.txt_newRegionName = new System.Windows.Forms.TextBox();
            this.btn_modifyRegionName = new System.Windows.Forms.Button();
            this.lbl_curRegion = new System.Windows.Forms.Label();
            this.btn_delCurRegion = new System.Windows.Forms.Button();
            this.btn_selectColor = new System.Windows.Forms.Button();
            this.txt_newCartRegionName = new System.Windows.Forms.TextBox();
            this.btn_addNewRegion = new System.Windows.Forms.Button();
            this.lbx_region = new System.Windows.Forms.ListBox();
            this.lbx_inspectItem = new System.Windows.Forms.ListBox();
            this.txt_newInspectItemName = new System.Windows.Forms.TextBox();
            this.btn_addNewInspectItem = new System.Windows.Forms.Button();
            this.btn_delCurInspectItem = new System.Windows.Forms.Button();
            this.lbl_curItem = new System.Windows.Forms.Label();
            this.btn_modifyItemName = new System.Windows.Forms.Button();
            this.txt_newItemName = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.btn_OKCryColor = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_pixelSize = new System.Windows.Forms.TextBox();
            this.cbx_analyzeUnit = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txt_newBin);
            this.groupBox1.Controls.Add(this.btn_modiRegionColor);
            this.groupBox1.Controls.Add(this.btn_modifyRegionColor);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.txt_newRegionName);
            this.groupBox1.Controls.Add(this.btn_modifyRegionName);
            this.groupBox1.Controls.Add(this.lbl_curRegion);
            this.groupBox1.Controls.Add(this.btn_delCurRegion);
            this.groupBox1.Controls.Add(this.btn_selectColor);
            this.groupBox1.Controls.Add(this.txt_newCartRegionName);
            this.groupBox1.Controls.Add(this.btn_addNewRegion);
            this.groupBox1.Controls.Add(this.lbx_region);
            this.groupBox1.Location = new System.Drawing.Point(11, 124);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(672, 588);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "区域";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 12F);
            this.label2.Location = new System.Drawing.Point(183, 118);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 16);
            this.label2.TabIndex = 27;
            this.label2.Text = "NGBin:";
            // 
            // txt_newBin
            // 
            this.txt_newBin.Location = new System.Drawing.Point(244, 113);
            this.txt_newBin.Margin = new System.Windows.Forms.Padding(2);
            this.txt_newBin.Name = "txt_newBin";
            this.txt_newBin.Size = new System.Drawing.Size(95, 21);
            this.txt_newBin.TabIndex = 26;
            this.txt_newBin.TextChanged += new System.EventHandler(this.txt_newBin_TextChanged);
            // 
            // btn_modiRegionColor
            // 
            this.btn_modiRegionColor.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btn_modiRegionColor.Location = new System.Drawing.Point(245, 83);
            this.btn_modiRegionColor.Margin = new System.Windows.Forms.Padding(2);
            this.btn_modiRegionColor.Name = "btn_modiRegionColor";
            this.btn_modiRegionColor.Size = new System.Drawing.Size(94, 26);
            this.btn_modiRegionColor.TabIndex = 24;
            this.btn_modiRegionColor.Text = "颜色选择";
            this.btn_modiRegionColor.UseVisualStyleBackColor = false;
            this.btn_modiRegionColor.Click += new System.EventHandler(this.btn_modiRegionColor_Click);
            // 
            // btn_modifyRegionColor
            // 
            this.btn_modifyRegionColor.Location = new System.Drawing.Point(148, 83);
            this.btn_modifyRegionColor.Margin = new System.Windows.Forms.Padding(2);
            this.btn_modifyRegionColor.Name = "btn_modifyRegionColor";
            this.btn_modifyRegionColor.Size = new System.Drawing.Size(94, 26);
            this.btn_modifyRegionColor.TabIndex = 23;
            this.btn_modifyRegionColor.Text = "修改颜色";
            this.btn_modifyRegionColor.UseVisualStyleBackColor = true;
            this.btn_modifyRegionColor.Click += new System.EventHandler(this.btn_modifyRegionColor_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txt_methBin);
            this.groupBox2.Controls.Add(this.btn_delCurMeth);
            this.groupBox2.Controls.Add(this.txt_newMethName);
            this.groupBox2.Controls.Add(this.btn_modifyMethName);
            this.groupBox2.Controls.Add(this.lbl_curMeth);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txt_newInspectMethName);
            this.groupBox2.Controls.Add(this.cbx_inspectMethType);
            this.groupBox2.Controls.Add(this.btn_addNewMeth);
            this.groupBox2.Controls.Add(this.lbx_meth);
            this.groupBox2.Location = new System.Drawing.Point(4, 279);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(668, 305);
            this.groupBox2.TabIndex = 22;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "检测方法";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 12F);
            this.label3.Location = new System.Drawing.Point(181, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 16);
            this.label3.TabIndex = 29;
            this.label3.Text = "NGBin:";
            // 
            // txt_methBin
            // 
            this.txt_methBin.Location = new System.Drawing.Point(242, 81);
            this.txt_methBin.Margin = new System.Windows.Forms.Padding(2);
            this.txt_methBin.Name = "txt_methBin";
            this.txt_methBin.Size = new System.Drawing.Size(95, 21);
            this.txt_methBin.TabIndex = 28;
            this.txt_methBin.TextChanged += new System.EventHandler(this.Txt_methBin_TextChanged);
            // 
            // btn_delCurMeth
            // 
            this.btn_delCurMeth.Location = new System.Drawing.Point(146, 113);
            this.btn_delCurMeth.Margin = new System.Windows.Forms.Padding(2);
            this.btn_delCurMeth.Name = "btn_delCurMeth";
            this.btn_delCurMeth.Size = new System.Drawing.Size(101, 26);
            this.btn_delCurMeth.TabIndex = 25;
            this.btn_delCurMeth.Text = "删除当前方法";
            this.btn_delCurMeth.UseVisualStyleBackColor = true;
            this.btn_delCurMeth.Click += new System.EventHandler(this.btn_delCurMeth_Click);
            // 
            // txt_newMethName
            // 
            this.txt_newMethName.Location = new System.Drawing.Point(242, 54);
            this.txt_newMethName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_newMethName.Name = "txt_newMethName";
            this.txt_newMethName.Size = new System.Drawing.Size(95, 21);
            this.txt_newMethName.TabIndex = 24;
            // 
            // btn_modifyMethName
            // 
            this.btn_modifyMethName.Location = new System.Drawing.Point(143, 50);
            this.btn_modifyMethName.Margin = new System.Windows.Forms.Padding(2);
            this.btn_modifyMethName.Name = "btn_modifyMethName";
            this.btn_modifyMethName.Size = new System.Drawing.Size(94, 26);
            this.btn_modifyMethName.TabIndex = 23;
            this.btn_modifyMethName.Text = "修改名称";
            this.btn_modifyMethName.UseVisualStyleBackColor = true;
            this.btn_modifyMethName.Click += new System.EventHandler(this.btn_modifyMethName_Click);
            // 
            // lbl_curMeth
            // 
            this.lbl_curMeth.AutoSize = true;
            this.lbl_curMeth.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_curMeth.Location = new System.Drawing.Point(140, 19);
            this.lbl_curMeth.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_curMeth.Name = "lbl_curMeth";
            this.lbl_curMeth.Size = new System.Drawing.Size(72, 16);
            this.lbl_curMeth.TabIndex = 22;
            this.lbl_curMeth.Text = "当前方法";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(499, 50);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 16;
            this.label4.Text = "方法名";
            // 
            // txt_newInspectMethName
            // 
            this.txt_newInspectMethName.Location = new System.Drawing.Point(552, 45);
            this.txt_newInspectMethName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_newInspectMethName.Name = "txt_newInspectMethName";
            this.txt_newInspectMethName.Size = new System.Drawing.Size(92, 21);
            this.txt_newInspectMethName.TabIndex = 15;
            // 
            // cbx_inspectMethType
            // 
            this.cbx_inspectMethType.FormattingEnabled = true;
            this.cbx_inspectMethType.Location = new System.Drawing.Point(552, 22);
            this.cbx_inspectMethType.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_inspectMethType.Name = "cbx_inspectMethType";
            this.cbx_inspectMethType.Size = new System.Drawing.Size(92, 20);
            this.cbx_inspectMethType.TabIndex = 14;
            // 
            // btn_addNewMeth
            // 
            this.btn_addNewMeth.Location = new System.Drawing.Point(454, 19);
            this.btn_addNewMeth.Margin = new System.Windows.Forms.Padding(2);
            this.btn_addNewMeth.Name = "btn_addNewMeth";
            this.btn_addNewMeth.Size = new System.Drawing.Size(94, 26);
            this.btn_addNewMeth.TabIndex = 13;
            this.btn_addNewMeth.Text = "添加新方法";
            this.btn_addNewMeth.UseVisualStyleBackColor = true;
            this.btn_addNewMeth.Click += new System.EventHandler(this.btn_addNewMeth_Click);
            // 
            // lbx_meth
            // 
            this.lbx_meth.FormattingEnabled = true;
            this.lbx_meth.ItemHeight = 12;
            this.lbx_meth.Location = new System.Drawing.Point(2, 16);
            this.lbx_meth.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_meth.Name = "lbx_meth";
            this.lbx_meth.Size = new System.Drawing.Size(137, 220);
            this.lbx_meth.TabIndex = 2;
            this.lbx_meth.SelectedIndexChanged += new System.EventHandler(this.lbx_meth_SelectedIndexChanged);
            // 
            // txt_newRegionName
            // 
            this.txt_newRegionName.Location = new System.Drawing.Point(245, 57);
            this.txt_newRegionName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_newRegionName.Name = "txt_newRegionName";
            this.txt_newRegionName.Size = new System.Drawing.Size(95, 21);
            this.txt_newRegionName.TabIndex = 21;
            // 
            // btn_modifyRegionName
            // 
            this.btn_modifyRegionName.Location = new System.Drawing.Point(148, 52);
            this.btn_modifyRegionName.Margin = new System.Windows.Forms.Padding(2);
            this.btn_modifyRegionName.Name = "btn_modifyRegionName";
            this.btn_modifyRegionName.Size = new System.Drawing.Size(94, 26);
            this.btn_modifyRegionName.TabIndex = 20;
            this.btn_modifyRegionName.Text = "修改名称";
            this.btn_modifyRegionName.UseVisualStyleBackColor = true;
            this.btn_modifyRegionName.Click += new System.EventHandler(this.btn_modifyRegionName_Click);
            // 
            // lbl_curRegion
            // 
            this.lbl_curRegion.AutoSize = true;
            this.lbl_curRegion.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_curRegion.Location = new System.Drawing.Point(143, 22);
            this.lbl_curRegion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_curRegion.Name = "lbl_curRegion";
            this.lbl_curRegion.Size = new System.Drawing.Size(72, 16);
            this.lbl_curRegion.TabIndex = 19;
            this.lbl_curRegion.Text = "当前区域";
            // 
            // btn_delCurRegion
            // 
            this.btn_delCurRegion.Location = new System.Drawing.Point(150, 174);
            this.btn_delCurRegion.Margin = new System.Windows.Forms.Padding(2);
            this.btn_delCurRegion.Name = "btn_delCurRegion";
            this.btn_delCurRegion.Size = new System.Drawing.Size(101, 26);
            this.btn_delCurRegion.TabIndex = 17;
            this.btn_delCurRegion.Text = "删除当前区域";
            this.btn_delCurRegion.UseVisualStyleBackColor = true;
            this.btn_delCurRegion.Click += new System.EventHandler(this.btn_delCurRegion_Click);
            // 
            // btn_selectColor
            // 
            this.btn_selectColor.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btn_selectColor.Location = new System.Drawing.Point(557, 43);
            this.btn_selectColor.Margin = new System.Windows.Forms.Padding(2);
            this.btn_selectColor.Name = "btn_selectColor";
            this.btn_selectColor.Size = new System.Drawing.Size(91, 32);
            this.btn_selectColor.TabIndex = 14;
            this.btn_selectColor.Text = "颜色选择";
            this.btn_selectColor.UseVisualStyleBackColor = false;
            this.btn_selectColor.Click += new System.EventHandler(this.btn_selectColor_Click);
            // 
            // txt_newCartRegionName
            // 
            this.txt_newCartRegionName.Location = new System.Drawing.Point(557, 18);
            this.txt_newCartRegionName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_newCartRegionName.Name = "txt_newCartRegionName";
            this.txt_newCartRegionName.Size = new System.Drawing.Size(92, 21);
            this.txt_newCartRegionName.TabIndex = 13;
            // 
            // btn_addNewRegion
            // 
            this.btn_addNewRegion.Location = new System.Drawing.Point(453, 16);
            this.btn_addNewRegion.Margin = new System.Windows.Forms.Padding(2);
            this.btn_addNewRegion.Name = "btn_addNewRegion";
            this.btn_addNewRegion.Size = new System.Drawing.Size(94, 26);
            this.btn_addNewRegion.TabIndex = 12;
            this.btn_addNewRegion.Text = "添加新卡通区域";
            this.btn_addNewRegion.UseVisualStyleBackColor = true;
            this.btn_addNewRegion.Click += new System.EventHandler(this.btn_addNewRegion_Click);
            // 
            // lbx_region
            // 
            this.lbx_region.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.lbx_region.Font = new System.Drawing.Font("宋体", 9F);
            this.lbx_region.FormattingEnabled = true;
            this.lbx_region.ItemHeight = 15;
            this.lbx_region.Location = new System.Drawing.Point(6, 16);
            this.lbx_region.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_region.Name = "lbx_region";
            this.lbx_region.Size = new System.Drawing.Size(137, 259);
            this.lbx_region.TabIndex = 1;
            this.lbx_region.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lbx_region_DrawItem);
            this.lbx_region.MeasureItem += new System.Windows.Forms.MeasureItemEventHandler(this.lbx_region_MeasureItem);
            this.lbx_region.SelectedIndexChanged += new System.EventHandler(this.lbx_region_SelectedIndexChanged);
            // 
            // lbx_inspectItem
            // 
            this.lbx_inspectItem.FormattingEnabled = true;
            this.lbx_inspectItem.ItemHeight = 12;
            this.lbx_inspectItem.Location = new System.Drawing.Point(11, 19);
            this.lbx_inspectItem.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_inspectItem.Name = "lbx_inspectItem";
            this.lbx_inspectItem.Size = new System.Drawing.Size(140, 100);
            this.lbx_inspectItem.TabIndex = 0;
            this.lbx_inspectItem.SelectedIndexChanged += new System.EventHandler(this.lbx_inspectItem_SelectedIndexChanged);
            // 
            // txt_newInspectItemName
            // 
            this.txt_newInspectItemName.Location = new System.Drawing.Point(563, 20);
            this.txt_newInspectItemName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_newInspectItemName.Name = "txt_newInspectItemName";
            this.txt_newInspectItemName.Size = new System.Drawing.Size(95, 21);
            this.txt_newInspectItemName.TabIndex = 5;
            // 
            // btn_addNewInspectItem
            // 
            this.btn_addNewInspectItem.Location = new System.Drawing.Point(462, 19);
            this.btn_addNewInspectItem.Margin = new System.Windows.Forms.Padding(2);
            this.btn_addNewInspectItem.Name = "btn_addNewInspectItem";
            this.btn_addNewInspectItem.Size = new System.Drawing.Size(94, 26);
            this.btn_addNewInspectItem.TabIndex = 4;
            this.btn_addNewInspectItem.Text = "添加新检测项";
            this.btn_addNewInspectItem.UseVisualStyleBackColor = true;
            this.btn_addNewInspectItem.Click += new System.EventHandler(this.btn_addNewInspectItem_Click);
            // 
            // btn_delCurInspectItem
            // 
            this.btn_delCurInspectItem.Location = new System.Drawing.Point(154, 93);
            this.btn_delCurInspectItem.Margin = new System.Windows.Forms.Padding(2);
            this.btn_delCurInspectItem.Name = "btn_delCurInspectItem";
            this.btn_delCurInspectItem.Size = new System.Drawing.Size(102, 26);
            this.btn_delCurInspectItem.TabIndex = 6;
            this.btn_delCurInspectItem.Text = "删除当前检测项";
            this.btn_delCurInspectItem.UseVisualStyleBackColor = true;
            this.btn_delCurInspectItem.Click += new System.EventHandler(this.btn_delCurInspectItem_Click);
            // 
            // lbl_curItem
            // 
            this.lbl_curItem.AutoSize = true;
            this.lbl_curItem.BackColor = System.Drawing.Color.Green;
            this.lbl_curItem.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_curItem.Location = new System.Drawing.Point(152, 17);
            this.lbl_curItem.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_curItem.Name = "lbl_curItem";
            this.lbl_curItem.Size = new System.Drawing.Size(88, 16);
            this.lbl_curItem.TabIndex = 7;
            this.lbl_curItem.Text = "当前检测项";
            // 
            // btn_modifyItemName
            // 
            this.btn_modifyItemName.Location = new System.Drawing.Point(152, 35);
            this.btn_modifyItemName.Margin = new System.Windows.Forms.Padding(2);
            this.btn_modifyItemName.Name = "btn_modifyItemName";
            this.btn_modifyItemName.Size = new System.Drawing.Size(94, 26);
            this.btn_modifyItemName.TabIndex = 8;
            this.btn_modifyItemName.Text = "修改名称";
            this.btn_modifyItemName.UseVisualStyleBackColor = true;
            this.btn_modifyItemName.Click += new System.EventHandler(this.btn_modifyItemName_Click);
            // 
            // txt_newItemName
            // 
            this.txt_newItemName.Location = new System.Drawing.Point(260, 40);
            this.txt_newItemName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_newItemName.Name = "txt_newItemName";
            this.txt_newItemName.Size = new System.Drawing.Size(95, 21);
            this.txt_newItemName.TabIndex = 9;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lbx_inspectItem);
            this.groupBox3.Controls.Add(this.txt_newInspectItemName);
            this.groupBox3.Controls.Add(this.btn_delCurInspectItem);
            this.groupBox3.Controls.Add(this.txt_newItemName);
            this.groupBox3.Controls.Add(this.btn_addNewInspectItem);
            this.groupBox3.Controls.Add(this.lbl_curItem);
            this.groupBox3.Controls.Add(this.groupBox1);
            this.groupBox3.Controls.Add(this.btn_modifyItemName);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox3.Location = new System.Drawing.Point(0, 33);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(681, 723);
            this.groupBox3.TabIndex = 12;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "检测项参数";
            // 
            // btn_OKCryColor
            // 
            this.btn_OKCryColor.Location = new System.Drawing.Point(589, 5);
            this.btn_OKCryColor.Name = "btn_OKCryColor";
            this.btn_OKCryColor.Size = new System.Drawing.Size(92, 23);
            this.btn_OKCryColor.TabIndex = 14;
            this.btn_OKCryColor.Text = "OK晶粒颜色";
            this.btn_OKCryColor.UseVisualStyleBackColor = true;
            this.btn_OKCryColor.Click += new System.EventHandler(this.btn_OKCryColor_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 17;
            this.label1.Text = "像素大小:";
            // 
            // txt_pixelSize
            // 
            this.txt_pixelSize.Location = new System.Drawing.Point(80, 7);
            this.txt_pixelSize.Name = "txt_pixelSize";
            this.txt_pixelSize.Size = new System.Drawing.Size(155, 21);
            this.txt_pixelSize.TabIndex = 18;
            this.txt_pixelSize.TextChanged += new System.EventHandler(this.txt_pixelSize_TextChanged);
            // 
            // cbx_analyzeUnit
            // 
            this.cbx_analyzeUnit.FormattingEnabled = true;
            this.cbx_analyzeUnit.Location = new System.Drawing.Point(243, 5);
            this.cbx_analyzeUnit.Name = "cbx_analyzeUnit";
            this.cbx_analyzeUnit.Size = new System.Drawing.Size(117, 20);
            this.cbx_analyzeUnit.TabIndex = 19;
            // 
            // FormInspectPlatConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(681, 756);
            this.Controls.Add(this.cbx_analyzeUnit);
            this.Controls.Add(this.txt_pixelSize);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_OKCryColor);
            this.Controls.Add(this.groupBox3);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormInspectPlatConfig";
            this.Text = "FormInspectPlatConfig";
            this.Load += new System.EventHandler(this.FormInspectPlatConfig_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox lbx_inspectItem;
        private System.Windows.Forms.TextBox txt_newInspectItemName;
        private System.Windows.Forms.Button btn_addNewInspectItem;
        private System.Windows.Forms.ListBox lbx_region;
        private System.Windows.Forms.Button btn_delCurInspectItem;
        private System.Windows.Forms.Label lbl_curItem;
        private System.Windows.Forms.Button btn_modifyItemName;
        private System.Windows.Forms.TextBox txt_newItemName;
        private System.Windows.Forms.Button btn_selectColor;
        private System.Windows.Forms.TextBox txt_newCartRegionName;
        private System.Windows.Forms.Button btn_addNewRegion;
        private System.Windows.Forms.Button btn_delCurRegion;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txt_newRegionName;
        private System.Windows.Forms.Button btn_modifyRegionName;
        private System.Windows.Forms.Label lbl_curRegion;
        private System.Windows.Forms.ListBox lbx_meth;
        private System.Windows.Forms.TextBox txt_newMethName;
        private System.Windows.Forms.Button btn_modifyMethName;
        private System.Windows.Forms.Label lbl_curMeth;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_newInspectMethName;
        private System.Windows.Forms.ComboBox cbx_inspectMethType;
        private System.Windows.Forms.Button btn_addNewMeth;
        private System.Windows.Forms.Button btn_modiRegionColor;
        private System.Windows.Forms.Button btn_modifyRegionColor;
        private System.Windows.Forms.Button btn_delCurMeth;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_newBin;
        private System.Windows.Forms.Button btn_OKCryColor;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_methBin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_pixelSize;
        private System.Windows.Forms.ComboBox cbx_analyzeUnit;
    }
}