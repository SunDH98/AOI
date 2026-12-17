namespace InspectionSystem
{
    partial class ModelMatch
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
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.ColorImagehWind = new ViewWindow.HWindow_Final();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.RegionhWind = new ViewWindow.HWindow_Final();
            this.CreateMarkModel_Button = new System.Windows.Forms.Button();
            this.gbx_InspectItem = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.gbx_die = new System.Windows.Forms.GroupBox();
            this.gbx_dieType = new System.Windows.Forms.GroupBox();
            this.btn_reset = new System.Windows.Forms.Button();
            this.btn_updateSelectRegion = new System.Windows.Forms.Button();
            this.btn_LoadCartImg = new System.Windows.Forms.Button();
            this.btn_SaveInspectItem = new System.Windows.Forms.Button();
            this.gbx_regionSelect = new System.Windows.Forms.GroupBox();
            this.lbx_regions = new System.Windows.Forms.ListBox();
            this.lbx_CartImg = new System.Windows.Forms.ListBox();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.ColorImagehWind);
            this.groupBox4.Location = new System.Drawing.Point(994, 3);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(300, 340);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "影像显示";
            // 
            // ColorImagehWind
            // 
            this.ColorImagehWind.AllowDrop = true;
            this.ColorImagehWind.BackColor = System.Drawing.Color.Transparent;
            this.ColorImagehWind.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ColorImagehWind.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ColorImagehWind.IsbarVisible = false;
            this.ColorImagehWind.Location = new System.Drawing.Point(3, 17);
            this.ColorImagehWind.Name = "ColorImagehWind";
            this.ColorImagehWind.Size = new System.Drawing.Size(294, 320);
            this.ColorImagehWind.TabIndex = 15;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.RegionhWind);
            this.groupBox5.Location = new System.Drawing.Point(1300, 3);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(300, 340);
            this.groupBox5.TabIndex = 3;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "选取区域";
            // 
            // RegionhWind
            // 
            this.RegionhWind.AllowDrop = true;
            this.RegionhWind.BackColor = System.Drawing.Color.Transparent;
            this.RegionhWind.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.RegionhWind.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RegionhWind.IsbarVisible = false;
            this.RegionhWind.Location = new System.Drawing.Point(3, 17);
            this.RegionhWind.Name = "RegionhWind";
            this.RegionhWind.Size = new System.Drawing.Size(294, 320);
            this.RegionhWind.TabIndex = 14;
            // 
            // CreateMarkModel_Button
            // 
            this.CreateMarkModel_Button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CreateMarkModel_Button.Location = new System.Drawing.Point(1500, 579);
            this.CreateMarkModel_Button.Name = "CreateMarkModel_Button";
            this.CreateMarkModel_Button.Size = new System.Drawing.Size(97, 60);
            this.CreateMarkModel_Button.TabIndex = 4;
            this.CreateMarkModel_Button.Text = "创建其它模板";
            this.CreateMarkModel_Button.UseVisualStyleBackColor = true;
            this.CreateMarkModel_Button.Click += new System.EventHandler(this.CreateMarkModel_Button_Click);
            // 
            // gbx_InspectItem
            // 
            this.gbx_InspectItem.Location = new System.Drawing.Point(4, 19);
            this.gbx_InspectItem.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_InspectItem.Name = "gbx_InspectItem";
            this.gbx_InspectItem.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_InspectItem.Size = new System.Drawing.Size(849, 54);
            this.gbx_InspectItem.TabIndex = 9;
            this.gbx_InspectItem.TabStop = false;
            this.gbx_InspectItem.Text = "检测项";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.gbx_die);
            this.groupBox2.Controls.Add(this.gbx_dieType);
            this.groupBox2.Controls.Add(this.btn_reset);
            this.groupBox2.Controls.Add(this.btn_updateSelectRegion);
            this.groupBox2.Controls.Add(this.btn_LoadCartImg);
            this.groupBox2.Controls.Add(this.btn_SaveInspectItem);
            this.groupBox2.Controls.Add(this.gbx_regionSelect);
            this.groupBox2.Controls.Add(this.gbx_InspectItem);
            this.groupBox2.Location = new System.Drawing.Point(9, 3);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(857, 344);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "操作页";
            // 
            // gbx_die
            // 
            this.gbx_die.Location = new System.Drawing.Point(4, 176);
            this.gbx_die.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_die.Name = "gbx_die";
            this.gbx_die.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_die.Size = new System.Drawing.Size(846, 64);
            this.gbx_die.TabIndex = 16;
            this.gbx_die.TabStop = false;
            this.gbx_die.Text = "晶元选择";
            // 
            // gbx_dieType
            // 
            this.gbx_dieType.Location = new System.Drawing.Point(4, 108);
            this.gbx_dieType.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_dieType.Name = "gbx_dieType";
            this.gbx_dieType.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_dieType.Size = new System.Drawing.Size(846, 64);
            this.gbx_dieType.TabIndex = 15;
            this.gbx_dieType.TabStop = false;
            this.gbx_dieType.Text = "晶元类型选择";
            // 
            // btn_reset
            // 
            this.btn_reset.Location = new System.Drawing.Point(636, 314);
            this.btn_reset.Margin = new System.Windows.Forms.Padding(2);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(75, 26);
            this.btn_reset.TabIndex = 14;
            this.btn_reset.Text = "重置选中";
            this.btn_reset.UseVisualStyleBackColor = true;
            this.btn_reset.Click += new System.EventHandler(this.btn_reset_Click);
            // 
            // btn_updateSelectRegion
            // 
            this.btn_updateSelectRegion.Location = new System.Drawing.Point(715, 314);
            this.btn_updateSelectRegion.Margin = new System.Windows.Forms.Padding(2);
            this.btn_updateSelectRegion.Name = "btn_updateSelectRegion";
            this.btn_updateSelectRegion.Size = new System.Drawing.Size(135, 26);
            this.btn_updateSelectRegion.TabIndex = 13;
            this.btn_updateSelectRegion.Text = "保存选中卡通区域";
            this.btn_updateSelectRegion.UseVisualStyleBackColor = true;
            this.btn_updateSelectRegion.Click += new System.EventHandler(this.btn_updateSelectRegion_Click);
            // 
            // btn_LoadCartImg
            // 
            this.btn_LoadCartImg.Enabled = false;
            this.btn_LoadCartImg.Location = new System.Drawing.Point(4, 77);
            this.btn_LoadCartImg.Margin = new System.Windows.Forms.Padding(2);
            this.btn_LoadCartImg.Name = "btn_LoadCartImg";
            this.btn_LoadCartImg.Size = new System.Drawing.Size(79, 26);
            this.btn_LoadCartImg.TabIndex = 10;
            this.btn_LoadCartImg.Text = "载入CAD图";
            this.btn_LoadCartImg.UseVisualStyleBackColor = true;
            this.btn_LoadCartImg.Click += new System.EventHandler(this.btn_LoadCartImg_Click);
            // 
            // btn_SaveInspectItem
            // 
            this.btn_SaveInspectItem.Enabled = false;
            this.btn_SaveInspectItem.Location = new System.Drawing.Point(87, 78);
            this.btn_SaveInspectItem.Margin = new System.Windows.Forms.Padding(2);
            this.btn_SaveInspectItem.Name = "btn_SaveInspectItem";
            this.btn_SaveInspectItem.Size = new System.Drawing.Size(135, 26);
            this.btn_SaveInspectItem.TabIndex = 11;
            this.btn_SaveInspectItem.Text = "保存所有卡通区域";
            this.btn_SaveInspectItem.UseVisualStyleBackColor = true;
            this.btn_SaveInspectItem.Click += new System.EventHandler(this.btn_SaveInspectItem_Click);
            // 
            // gbx_regionSelect
            // 
            this.gbx_regionSelect.Location = new System.Drawing.Point(4, 244);
            this.gbx_regionSelect.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_regionSelect.Name = "gbx_regionSelect";
            this.gbx_regionSelect.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_regionSelect.Size = new System.Drawing.Size(846, 64);
            this.gbx_regionSelect.TabIndex = 11;
            this.gbx_regionSelect.TabStop = false;
            this.gbx_regionSelect.Text = "区域选择";
            // 
            // lbx_regions
            // 
            this.lbx_regions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbx_regions.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.lbx_regions.Font = new System.Drawing.Font("宋体", 11F);
            this.lbx_regions.FormattingEnabled = true;
            this.lbx_regions.Location = new System.Drawing.Point(9, 352);
            this.lbx_regions.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_regions.Name = "lbx_regions";
            this.lbx_regions.Size = new System.Drawing.Size(131, 267);
            this.lbx_regions.TabIndex = 12;
            this.lbx_regions.Click += new System.EventHandler(this.lbx_regions_Click);
            this.lbx_regions.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lbx_regions_DrawItem);
            this.lbx_regions.MeasureItem += new System.Windows.Forms.MeasureItemEventHandler(this.lbx_regions_MeasureItem);
            this.lbx_regions.DoubleClick += new System.EventHandler(this.lbx_regions_DoubleClick);
            // 
            // lbx_CartImg
            // 
            this.lbx_CartImg.FormattingEnabled = true;
            this.lbx_CartImg.ItemHeight = 12;
            this.lbx_CartImg.Location = new System.Drawing.Point(871, 9);
            this.lbx_CartImg.Name = "lbx_CartImg";
            this.lbx_CartImg.Size = new System.Drawing.Size(120, 340);
            this.lbx_CartImg.TabIndex = 13;
            this.lbx_CartImg.SelectedIndexChanged += new System.EventHandler(this.lbx_CartImg_SelectedIndexChanged_1);
            // 
            // ModelMatch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1605, 651);
            this.Controls.Add(this.lbx_CartImg);
            this.Controls.Add(this.lbx_regions);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.CreateMarkModel_Button);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ModelMatch";
            this.Text = "ModelMatch";
            this.Load += new System.EventHandler(this.ModelMatch_Load);
            this.ParentChanged += new System.EventHandler(this.ModelMatch_ParentChanged);
            this.groupBox4.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button CreateMarkModel_Button;
        private System.Windows.Forms.GroupBox gbx_InspectItem;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_LoadCartImg;
        private System.Windows.Forms.Button btn_SaveInspectItem;
        private System.Windows.Forms.GroupBox gbx_regionSelect;
        private System.Windows.Forms.ListBox lbx_regions;
        private System.Windows.Forms.Button btn_updateSelectRegion;
        private System.Windows.Forms.Button btn_reset;
        private System.Windows.Forms.ListBox lbx_CartImg;
        private System.Windows.Forms.GroupBox gbx_die;
        private System.Windows.Forms.GroupBox gbx_dieType;
        private ViewWindow.HWindow_Final ColorImagehWind;
        private ViewWindow.HWindow_Final RegionhWind;
    }
}