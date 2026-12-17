
namespace InspectionSystem
{
    partial class FormCartRegionManager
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
            this.hWindow_Final1 = new ViewWindow.HWindow_Final();
            this.gbx_regions = new System.Windows.Forms.GroupBox();
            this.btn_addRegion = new System.Windows.Forms.Button();
            this.btn_delRegion = new System.Windows.Forms.Button();
            this.btn_reback = new System.Windows.Forms.Button();
            this.nud_Size = new System.Windows.Forms.NumericUpDown();
            this.btn_saveModiRegion = new System.Windows.Forms.Button();
            this.lbl_modiRegionName = new System.Windows.Forms.Label();
            this.ckb_fillRegion = new System.Windows.Forms.CheckBox();
            this.btn_loadImg = new System.Windows.Forms.Button();
            this.ckb_drawModel = new System.Windows.Forms.CheckBox();
            this.gbx_mutiChannel = new System.Windows.Forms.GroupBox();
            this.btn_showImgV = new System.Windows.Forms.Button();
            this.btn_showImgS = new System.Windows.Forms.Button();
            this.btn_showImgH = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbtn_delte = new System.Windows.Forms.RadioButton();
            this.rbtn_add = new System.Windows.Forms.RadioButton();
            this.gbx_fuction = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.btn_DisConnectRegion = new System.Windows.Forms.Button();
            this.nud_ClosingValue = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.checkBox_ThConnect = new System.Windows.Forms.CheckBox();
            this.nud_relation = new System.Windows.Forms.NumericUpDown();
            this.checkBox_MagicWand = new System.Windows.Forms.CheckBox();
            this.btn_ConnectRegion = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_closeForm = new System.Windows.Forms.Button();
            this.btn_dila = new System.Windows.Forms.Button();
            this.btn_ero = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.nud_countorSize = new System.Windows.Forms.NumericUpDown();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.nud_innerConuntorSize = new System.Windows.Forms.NumericUpDown();
            this.btn_innerDila = new System.Windows.Forms.Button();
            this.btn_innerEro = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btn_showImgGray = new System.Windows.Forms.Button();
            this.btn_showImgB = new System.Windows.Forms.Button();
            this.btn_showImgG = new System.Windows.Forms.Button();
            this.btn_showImgR = new System.Windows.Forms.Button();
            this.btn_showImgOri = new System.Windows.Forms.Button();
            this.btn_ClearRoi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Size)).BeginInit();
            this.gbx_mutiChannel.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.gbx_fuction.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_ClosingValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_relation)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_countorSize)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_innerConuntorSize)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.IsbarVisible = true;
            this.hWindow_Final1.Location = new System.Drawing.Point(250, 12);
            this.hWindow_Final1.Margin = new System.Windows.Forms.Padding(4);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(1141, 722);
            this.hWindow_Final1.TabIndex = 0;
            // 
            // gbx_regions
            // 
            this.gbx_regions.Dock = System.Windows.Forms.DockStyle.Left;
            this.gbx_regions.Location = new System.Drawing.Point(0, 0);
            this.gbx_regions.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_regions.Name = "gbx_regions";
            this.gbx_regions.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_regions.Size = new System.Drawing.Size(122, 833);
            this.gbx_regions.TabIndex = 1;
            this.gbx_regions.TabStop = false;
            this.gbx_regions.Text = "已有区域";
            // 
            // btn_addRegion
            // 
            this.btn_addRegion.BackColor = System.Drawing.Color.Green;
            this.btn_addRegion.Location = new System.Drawing.Point(132, 640);
            this.btn_addRegion.Margin = new System.Windows.Forms.Padding(2);
            this.btn_addRegion.Name = "btn_addRegion";
            this.btn_addRegion.Size = new System.Drawing.Size(68, 31);
            this.btn_addRegion.TabIndex = 2;
            this.btn_addRegion.Text = "添加";
            this.btn_addRegion.UseVisualStyleBackColor = false;
            this.btn_addRegion.Visible = false;
            this.btn_addRegion.Click += new System.EventHandler(this.btn_addRegion_Click);
            // 
            // btn_delRegion
            // 
            this.btn_delRegion.BackColor = System.Drawing.Color.Green;
            this.btn_delRegion.Location = new System.Drawing.Point(132, 675);
            this.btn_delRegion.Margin = new System.Windows.Forms.Padding(2);
            this.btn_delRegion.Name = "btn_delRegion";
            this.btn_delRegion.Size = new System.Drawing.Size(68, 31);
            this.btn_delRegion.TabIndex = 3;
            this.btn_delRegion.Text = "删除";
            this.btn_delRegion.UseVisualStyleBackColor = false;
            this.btn_delRegion.Visible = false;
            this.btn_delRegion.Click += new System.EventHandler(this.btn_delRegion_Click);
            // 
            // btn_reback
            // 
            this.btn_reback.Location = new System.Drawing.Point(840, 17);
            this.btn_reback.Margin = new System.Windows.Forms.Padding(2);
            this.btn_reback.Name = "btn_reback";
            this.btn_reback.Size = new System.Drawing.Size(68, 31);
            this.btn_reback.TabIndex = 4;
            this.btn_reback.Text = "还原";
            this.btn_reback.UseVisualStyleBackColor = true;
            this.btn_reback.Click += new System.EventHandler(this.btn_reback_Click);
            // 
            // nud_Size
            // 
            this.nud_Size.Location = new System.Drawing.Point(246, 29);
            this.nud_Size.Margin = new System.Windows.Forms.Padding(2);
            this.nud_Size.Name = "nud_Size";
            this.nud_Size.Size = new System.Drawing.Size(38, 21);
            this.nud_Size.TabIndex = 5;
            this.nud_Size.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // btn_saveModiRegion
            // 
            this.btn_saveModiRegion.Location = new System.Drawing.Point(1082, 19);
            this.btn_saveModiRegion.Margin = new System.Windows.Forms.Padding(2);
            this.btn_saveModiRegion.Name = "btn_saveModiRegion";
            this.btn_saveModiRegion.Size = new System.Drawing.Size(68, 31);
            this.btn_saveModiRegion.TabIndex = 6;
            this.btn_saveModiRegion.Text = "保存编辑";
            this.btn_saveModiRegion.UseVisualStyleBackColor = true;
            this.btn_saveModiRegion.Visible = false;
            this.btn_saveModiRegion.Click += new System.EventHandler(this.btn_saveModiRegion_Click);
            // 
            // lbl_modiRegionName
            // 
            this.lbl_modiRegionName.AutoSize = true;
            this.lbl_modiRegionName.Font = new System.Drawing.Font("宋体", 15F);
            this.lbl_modiRegionName.Location = new System.Drawing.Point(136, 0);
            this.lbl_modiRegionName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_modiRegionName.Name = "lbl_modiRegionName";
            this.lbl_modiRegionName.Size = new System.Drawing.Size(69, 20);
            this.lbl_modiRegionName.TabIndex = 7;
            this.lbl_modiRegionName.Text = "第二区";
            // 
            // ckb_fillRegion
            // 
            this.ckb_fillRegion.AutoSize = true;
            this.ckb_fillRegion.Location = new System.Drawing.Point(921, 27);
            this.ckb_fillRegion.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_fillRegion.Name = "ckb_fillRegion";
            this.ckb_fillRegion.Size = new System.Drawing.Size(72, 16);
            this.ckb_fillRegion.TabIndex = 8;
            this.ckb_fillRegion.Text = "填充区域";
            this.ckb_fillRegion.UseVisualStyleBackColor = true;
            this.ckb_fillRegion.CheckedChanged += new System.EventHandler(this.ckb_fillRegion_CheckedChanged);
            // 
            // btn_loadImg
            // 
            this.btn_loadImg.Location = new System.Drawing.Point(5, 27);
            this.btn_loadImg.Margin = new System.Windows.Forms.Padding(2);
            this.btn_loadImg.Name = "btn_loadImg";
            this.btn_loadImg.Size = new System.Drawing.Size(99, 28);
            this.btn_loadImg.TabIndex = 9;
            this.btn_loadImg.Text = "载入图像";
            this.btn_loadImg.UseVisualStyleBackColor = true;
            this.btn_loadImg.Click += new System.EventHandler(this.btn_loadImg_Click);
            // 
            // ckb_drawModel
            // 
            this.ckb_drawModel.AutoSize = true;
            this.ckb_drawModel.Checked = true;
            this.ckb_drawModel.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckb_drawModel.Location = new System.Drawing.Point(1004, 27);
            this.ckb_drawModel.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_drawModel.Name = "ckb_drawModel";
            this.ckb_drawModel.Size = new System.Drawing.Size(72, 16);
            this.ckb_drawModel.TabIndex = 10;
            this.ckb_drawModel.Text = "移动缩放";
            this.ckb_drawModel.UseVisualStyleBackColor = true;
            this.ckb_drawModel.CheckedChanged += new System.EventHandler(this.ckb_drawModel_CheckedChanged);
            // 
            // gbx_mutiChannel
            // 
            this.gbx_mutiChannel.Controls.Add(this.btn_showImgV);
            this.gbx_mutiChannel.Controls.Add(this.btn_showImgS);
            this.gbx_mutiChannel.Controls.Add(this.btn_showImgH);
            this.gbx_mutiChannel.Location = new System.Drawing.Point(131, 66);
            this.gbx_mutiChannel.Name = "gbx_mutiChannel";
            this.gbx_mutiChannel.Size = new System.Drawing.Size(86, 111);
            this.gbx_mutiChannel.TabIndex = 21;
            this.gbx_mutiChannel.TabStop = false;
            this.gbx_mutiChannel.Text = "HSV图像查看";
            this.gbx_mutiChannel.Enter += new System.EventHandler(this.gbx_mutiChannel_Enter);
            // 
            // btn_showImgV
            // 
            this.btn_showImgV.Location = new System.Drawing.Point(7, 76);
            this.btn_showImgV.Name = "btn_showImgV";
            this.btn_showImgV.Size = new System.Drawing.Size(75, 23);
            this.btn_showImgV.TabIndex = 2;
            this.btn_showImgV.Text = "V(亮度)";
            this.btn_showImgV.UseVisualStyleBackColor = true;
            this.btn_showImgV.Click += new System.EventHandler(this.Btn_showImgV_Click);
            // 
            // btn_showImgS
            // 
            this.btn_showImgS.Location = new System.Drawing.Point(8, 46);
            this.btn_showImgS.Name = "btn_showImgS";
            this.btn_showImgS.Size = new System.Drawing.Size(75, 23);
            this.btn_showImgS.TabIndex = 1;
            this.btn_showImgS.Text = "S(饱和度)";
            this.btn_showImgS.UseVisualStyleBackColor = true;
            this.btn_showImgS.Click += new System.EventHandler(this.Btn_showImgS_Click);
            // 
            // btn_showImgH
            // 
            this.btn_showImgH.Location = new System.Drawing.Point(8, 17);
            this.btn_showImgH.Name = "btn_showImgH";
            this.btn_showImgH.Size = new System.Drawing.Size(75, 23);
            this.btn_showImgH.TabIndex = 0;
            this.btn_showImgH.Text = "H(颜色)";
            this.btn_showImgH.UseVisualStyleBackColor = true;
            this.btn_showImgH.Click += new System.EventHandler(this.Btn_showImgH_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbtn_delte);
            this.groupBox1.Controls.Add(this.rbtn_add);
            this.groupBox1.Location = new System.Drawing.Point(109, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(132, 47);
            this.groupBox1.TabIndex = 22;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "方式";
            // 
            // rbtn_delte
            // 
            this.rbtn_delte.AutoSize = true;
            this.rbtn_delte.Location = new System.Drawing.Point(79, 21);
            this.rbtn_delte.Name = "rbtn_delte";
            this.rbtn_delte.Size = new System.Drawing.Size(47, 16);
            this.rbtn_delte.TabIndex = 1;
            this.rbtn_delte.TabStop = true;
            this.rbtn_delte.Text = "删除";
            this.rbtn_delte.UseVisualStyleBackColor = true;
            this.rbtn_delte.CheckedChanged += new System.EventHandler(this.rbtn_maskEdit_CheckedChanged);
            // 
            // rbtn_add
            // 
            this.rbtn_add.AutoSize = true;
            this.rbtn_add.Location = new System.Drawing.Point(16, 21);
            this.rbtn_add.Name = "rbtn_add";
            this.rbtn_add.Size = new System.Drawing.Size(47, 16);
            this.rbtn_add.TabIndex = 0;
            this.rbtn_add.TabStop = true;
            this.rbtn_add.Text = "增加";
            this.rbtn_add.UseVisualStyleBackColor = true;
            this.rbtn_add.CheckedChanged += new System.EventHandler(this.rbtn_maskEdit_CheckedChanged);
            // 
            // gbx_fuction
            // 
            this.gbx_fuction.Controls.Add(this.groupBox5);
            this.gbx_fuction.Controls.Add(this.btn_closeForm);
            this.gbx_fuction.Controls.Add(this.btn_loadImg);
            this.gbx_fuction.Controls.Add(this.btn_reback);
            this.gbx_fuction.Controls.Add(this.nud_Size);
            this.gbx_fuction.Controls.Add(this.groupBox1);
            this.gbx_fuction.Controls.Add(this.btn_saveModiRegion);
            this.gbx_fuction.Controls.Add(this.ckb_fillRegion);
            this.gbx_fuction.Controls.Add(this.ckb_drawModel);
            this.gbx_fuction.Location = new System.Drawing.Point(140, 755);
            this.gbx_fuction.Name = "gbx_fuction";
            this.gbx_fuction.Size = new System.Drawing.Size(1237, 66);
            this.gbx_fuction.TabIndex = 25;
            this.gbx_fuction.TabStop = false;
            this.gbx_fuction.Text = "操作页";
            this.gbx_fuction.Enter += new System.EventHandler(this.gbx_fuction_Enter);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.btn_DisConnectRegion);
            this.groupBox5.Controls.Add(this.nud_ClosingValue);
            this.groupBox5.Controls.Add(this.label2);
            this.groupBox5.Controls.Add(this.checkBox_ThConnect);
            this.groupBox5.Controls.Add(this.nud_relation);
            this.groupBox5.Controls.Add(this.checkBox_MagicWand);
            this.groupBox5.Controls.Add(this.btn_ConnectRegion);
            this.groupBox5.Controls.Add(this.label1);
            this.groupBox5.Location = new System.Drawing.Point(311, 13);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(524, 51);
            this.groupBox5.TabIndex = 27;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "区域提取";
            // 
            // btn_DisConnectRegion
            // 
            this.btn_DisConnectRegion.Location = new System.Drawing.Point(475, 16);
            this.btn_DisConnectRegion.Margin = new System.Windows.Forms.Padding(2);
            this.btn_DisConnectRegion.Name = "btn_DisConnectRegion";
            this.btn_DisConnectRegion.Size = new System.Drawing.Size(44, 28);
            this.btn_DisConnectRegion.TabIndex = 41;
            this.btn_DisConnectRegion.Text = "剔除";
            this.btn_DisConnectRegion.UseVisualStyleBackColor = true;
            this.btn_DisConnectRegion.Click += new System.EventHandler(this.Btn_DisConnectRegion_Click);
            // 
            // nud_ClosingValue
            // 
            this.nud_ClosingValue.Location = new System.Drawing.Point(191, 17);
            this.nud_ClosingValue.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nud_ClosingValue.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_ClosingValue.Name = "nud_ClosingValue";
            this.nud_ClosingValue.Size = new System.Drawing.Size(55, 21);
            this.nud_ClosingValue.TabIndex = 40;
            this.nud_ClosingValue.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(133, 22);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 39;
            this.label2.Text = "连接强度";
            // 
            // checkBox_ThConnect
            // 
            this.checkBox_ThConnect.AutoSize = true;
            this.checkBox_ThConnect.Checked = true;
            this.checkBox_ThConnect.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_ThConnect.Location = new System.Drawing.Point(278, 22);
            this.checkBox_ThConnect.Margin = new System.Windows.Forms.Padding(2);
            this.checkBox_ThConnect.Name = "checkBox_ThConnect";
            this.checkBox_ThConnect.Size = new System.Drawing.Size(48, 16);
            this.checkBox_ThConnect.TabIndex = 38;
            this.checkBox_ThConnect.Text = "连接";
            this.checkBox_ThConnect.UseVisualStyleBackColor = true;
            // 
            // nud_relation
            // 
            this.nud_relation.Location = new System.Drawing.Point(60, 16);
            this.nud_relation.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nud_relation.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_relation.Name = "nud_relation";
            this.nud_relation.Size = new System.Drawing.Size(55, 21);
            this.nud_relation.TabIndex = 37;
            this.nud_relation.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // checkBox_MagicWand
            // 
            this.checkBox_MagicWand.AutoSize = true;
            this.checkBox_MagicWand.Location = new System.Drawing.Point(344, 22);
            this.checkBox_MagicWand.Margin = new System.Windows.Forms.Padding(2);
            this.checkBox_MagicWand.Name = "checkBox_MagicWand";
            this.checkBox_MagicWand.Size = new System.Drawing.Size(60, 16);
            this.checkBox_MagicWand.TabIndex = 36;
            this.checkBox_MagicWand.Text = "魔术棒";
            this.checkBox_MagicWand.UseVisualStyleBackColor = true;
            this.checkBox_MagicWand.CheckedChanged += new System.EventHandler(this.CheckBox_MagicWand_CheckedChanged);
            // 
            // btn_ConnectRegion
            // 
            this.btn_ConnectRegion.Location = new System.Drawing.Point(425, 17);
            this.btn_ConnectRegion.Margin = new System.Windows.Forms.Padding(2);
            this.btn_ConnectRegion.Name = "btn_ConnectRegion";
            this.btn_ConnectRegion.Size = new System.Drawing.Size(44, 28);
            this.btn_ConnectRegion.TabIndex = 35;
            this.btn_ConnectRegion.Text = "拼接";
            this.btn_ConnectRegion.UseVisualStyleBackColor = true;
            this.btn_ConnectRegion.Click += new System.EventHandler(this.Btn_fillRegion_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 21);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 30;
            this.label1.Text = "关联度";
            // 
            // btn_closeForm
            // 
            this.btn_closeForm.Location = new System.Drawing.Point(1154, 19);
            this.btn_closeForm.Margin = new System.Windows.Forms.Padding(2);
            this.btn_closeForm.Name = "btn_closeForm";
            this.btn_closeForm.Size = new System.Drawing.Size(68, 31);
            this.btn_closeForm.TabIndex = 25;
            this.btn_closeForm.Text = "关闭窗体";
            this.btn_closeForm.UseVisualStyleBackColor = true;
            this.btn_closeForm.Click += new System.EventHandler(this.btn_closeForm_Click);
            // 
            // btn_dila
            // 
            this.btn_dila.Location = new System.Drawing.Point(13, 20);
            this.btn_dila.Name = "btn_dila";
            this.btn_dila.Size = new System.Drawing.Size(75, 23);
            this.btn_dila.TabIndex = 26;
            this.btn_dila.Text = "外扩";
            this.btn_dila.UseVisualStyleBackColor = true;
            this.btn_dila.Click += new System.EventHandler(this.Btn_dila_Click);
            // 
            // btn_ero
            // 
            this.btn_ero.Location = new System.Drawing.Point(13, 49);
            this.btn_ero.Name = "btn_ero";
            this.btn_ero.Size = new System.Drawing.Size(75, 23);
            this.btn_ero.TabIndex = 27;
            this.btn_ero.Text = "内缩";
            this.btn_ero.UseVisualStyleBackColor = true;
            this.btn_ero.Click += new System.EventHandler(this.Btn_ero_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.nud_countorSize);
            this.groupBox2.Controls.Add(this.btn_dila);
            this.groupBox2.Controls.Add(this.btn_ero);
            this.groupBox2.Location = new System.Drawing.Point(132, 337);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(112, 78);
            this.groupBox2.TabIndex = 28;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "外轮廓";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // nud_countorSize
            // 
            this.nud_countorSize.Location = new System.Drawing.Point(51, -3);
            this.nud_countorSize.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nud_countorSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_countorSize.Name = "nud_countorSize";
            this.nud_countorSize.Size = new System.Drawing.Size(55, 21);
            this.nud_countorSize.TabIndex = 28;
            this.nud_countorSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.nud_innerConuntorSize);
            this.groupBox3.Controls.Add(this.btn_innerDila);
            this.groupBox3.Controls.Add(this.btn_innerEro);
            this.groupBox3.Location = new System.Drawing.Point(131, 425);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(112, 78);
            this.groupBox3.TabIndex = 29;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "内轮廓";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // nud_innerConuntorSize
            // 
            this.nud_innerConuntorSize.Location = new System.Drawing.Point(51, -3);
            this.nud_innerConuntorSize.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nud_innerConuntorSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_innerConuntorSize.Name = "nud_innerConuntorSize";
            this.nud_innerConuntorSize.Size = new System.Drawing.Size(55, 21);
            this.nud_innerConuntorSize.TabIndex = 28;
            this.nud_innerConuntorSize.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btn_innerDila
            // 
            this.btn_innerDila.Location = new System.Drawing.Point(13, 20);
            this.btn_innerDila.Name = "btn_innerDila";
            this.btn_innerDila.Size = new System.Drawing.Size(75, 23);
            this.btn_innerDila.TabIndex = 26;
            this.btn_innerDila.Text = "外扩";
            this.btn_innerDila.UseVisualStyleBackColor = true;
            this.btn_innerDila.Click += new System.EventHandler(this.Btn_innerDila_Click);
            // 
            // btn_innerEro
            // 
            this.btn_innerEro.Location = new System.Drawing.Point(13, 49);
            this.btn_innerEro.Name = "btn_innerEro";
            this.btn_innerEro.Size = new System.Drawing.Size(75, 23);
            this.btn_innerEro.TabIndex = 27;
            this.btn_innerEro.Text = "内缩";
            this.btn_innerEro.UseVisualStyleBackColor = true;
            this.btn_innerEro.Click += new System.EventHandler(this.Btn_innerEro_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btn_showImgGray);
            this.groupBox4.Controls.Add(this.btn_showImgB);
            this.groupBox4.Controls.Add(this.btn_showImgG);
            this.groupBox4.Controls.Add(this.btn_showImgR);
            this.groupBox4.Location = new System.Drawing.Point(132, 184);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(86, 143);
            this.groupBox4.TabIndex = 30;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "RGB图像查看";
            this.groupBox4.Enter += new System.EventHandler(this.groupBox4_Enter);
            // 
            // btn_showImgGray
            // 
            this.btn_showImgGray.Location = new System.Drawing.Point(7, 106);
            this.btn_showImgGray.Name = "btn_showImgGray";
            this.btn_showImgGray.Size = new System.Drawing.Size(75, 23);
            this.btn_showImgGray.TabIndex = 3;
            this.btn_showImgGray.Text = "Gray(灰度)";
            this.btn_showImgGray.UseVisualStyleBackColor = true;
            this.btn_showImgGray.Click += new System.EventHandler(this.Btn_showImgGray_Click);
            // 
            // btn_showImgB
            // 
            this.btn_showImgB.Location = new System.Drawing.Point(8, 76);
            this.btn_showImgB.Name = "btn_showImgB";
            this.btn_showImgB.Size = new System.Drawing.Size(75, 23);
            this.btn_showImgB.TabIndex = 2;
            this.btn_showImgB.Text = "B";
            this.btn_showImgB.UseVisualStyleBackColor = true;
            this.btn_showImgB.Click += new System.EventHandler(this.Btn_showImgB_Click);
            // 
            // btn_showImgG
            // 
            this.btn_showImgG.Location = new System.Drawing.Point(8, 46);
            this.btn_showImgG.Name = "btn_showImgG";
            this.btn_showImgG.Size = new System.Drawing.Size(75, 23);
            this.btn_showImgG.TabIndex = 1;
            this.btn_showImgG.Text = "G";
            this.btn_showImgG.UseVisualStyleBackColor = true;
            this.btn_showImgG.Click += new System.EventHandler(this.Btn_showImgG_Click);
            // 
            // btn_showImgR
            // 
            this.btn_showImgR.Location = new System.Drawing.Point(8, 17);
            this.btn_showImgR.Name = "btn_showImgR";
            this.btn_showImgR.Size = new System.Drawing.Size(75, 23);
            this.btn_showImgR.TabIndex = 0;
            this.btn_showImgR.Text = "R";
            this.btn_showImgR.UseVisualStyleBackColor = true;
            this.btn_showImgR.Click += new System.EventHandler(this.Btn_showImgR_Click);
            // 
            // btn_showImgOri
            // 
            this.btn_showImgOri.Location = new System.Drawing.Point(138, 37);
            this.btn_showImgOri.Name = "btn_showImgOri";
            this.btn_showImgOri.Size = new System.Drawing.Size(75, 23);
            this.btn_showImgOri.TabIndex = 31;
            this.btn_showImgOri.Text = "原图";
            this.btn_showImgOri.UseVisualStyleBackColor = true;
            this.btn_showImgOri.Click += new System.EventHandler(this.Btn_showImgOri_Click);
            // 
            // btn_ClearRoi
            // 
            this.btn_ClearRoi.Location = new System.Drawing.Point(145, 538);
            this.btn_ClearRoi.Name = "btn_ClearRoi";
            this.btn_ClearRoi.Size = new System.Drawing.Size(75, 23);
            this.btn_ClearRoi.TabIndex = 32;
            this.btn_ClearRoi.Text = "清空区域";
            this.btn_ClearRoi.UseVisualStyleBackColor = true;
            this.btn_ClearRoi.Click += new System.EventHandler(this.Btn_ClearRoi_Click);
            // 
            // FormCartRegionManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1403, 833);
            this.ControlBox = false;
            this.Controls.Add(this.btn_ClearRoi);
            this.Controls.Add(this.btn_showImgOri);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.gbx_fuction);
            this.Controls.Add(this.gbx_mutiChannel);
            this.Controls.Add(this.lbl_modiRegionName);
            this.Controls.Add(this.btn_delRegion);
            this.Controls.Add(this.btn_addRegion);
            this.Controls.Add(this.gbx_regions);
            this.Controls.Add(this.hWindow_Final1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCartRegionManager";
            this.ShowInTaskbar = false;
            this.Text = "FormCartRegionManager";
            ((System.ComponentModel.ISupportInitialize)(this.nud_Size)).EndInit();
            this.gbx_mutiChannel.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gbx_fuction.ResumeLayout(false);
            this.gbx_fuction.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_ClosingValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_relation)).EndInit();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_countorSize)).EndInit();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_innerConuntorSize)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ViewWindow.HWindow_Final hWindow_Final1;
        private System.Windows.Forms.GroupBox gbx_regions;
        private System.Windows.Forms.Button btn_addRegion;
        private System.Windows.Forms.Button btn_delRegion;
        private System.Windows.Forms.Button btn_reback;
        private System.Windows.Forms.NumericUpDown nud_Size;
        private System.Windows.Forms.Button btn_saveModiRegion;
        private System.Windows.Forms.Label lbl_modiRegionName;
        private System.Windows.Forms.CheckBox ckb_fillRegion;
        private System.Windows.Forms.Button btn_loadImg;
        private System.Windows.Forms.CheckBox ckb_drawModel;
        private System.Windows.Forms.GroupBox gbx_mutiChannel;
        private System.Windows.Forms.Button btn_showImgV;
        private System.Windows.Forms.Button btn_showImgS;
        private System.Windows.Forms.Button btn_showImgH;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbtn_delte;
        private System.Windows.Forms.RadioButton rbtn_add;
        private System.Windows.Forms.GroupBox gbx_fuction;
        private System.Windows.Forms.Button btn_closeForm;
        private System.Windows.Forms.Button btn_dila;
        private System.Windows.Forms.Button btn_ero;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.NumericUpDown nud_countorSize;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.NumericUpDown nud_innerConuntorSize;
        private System.Windows.Forms.Button btn_innerDila;
        private System.Windows.Forms.Button btn_innerEro;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btn_showImgB;
        private System.Windows.Forms.Button btn_showImgG;
        private System.Windows.Forms.Button btn_showImgR;
        private System.Windows.Forms.Button btn_showImgGray;
        private System.Windows.Forms.Button btn_showImgOri;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btn_ConnectRegion;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkBox_MagicWand;
        private System.Windows.Forms.CheckBox checkBox_ThConnect;
        private System.Windows.Forms.NumericUpDown nud_relation;
        private System.Windows.Forms.Button btn_ClearRoi;
        private System.Windows.Forms.NumericUpDown nud_ClosingValue;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_DisConnectRegion;
    }
}