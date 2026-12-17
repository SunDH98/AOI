
namespace InspectionSystem
{
    partial class FormInspectPlatConfig1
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
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lbx_inspectDieType = new System.Windows.Forms.ListBox();
            this.lbl_curDieType = new System.Windows.Forms.Label();
            this.btn_selectDieTypeColor = new System.Windows.Forms.Button();
            this.txt_newDieTypeName = new System.Windows.Forms.TextBox();
            this.btn_addnewDieType = new System.Windows.Forms.Button();
            this.btn_modiDieTypeColor = new System.Windows.Forms.Button();
            this.btn_modifyDieTypeColor = new System.Windows.Forms.Button();
            this.txt_modifyDieTypeName = new System.Windows.Forms.TextBox();
            this.btn_modifyDieTypeName = new System.Windows.Forms.Button();
            this.btn_delCurDieType = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lbx_inspectItem = new System.Windows.Forms.ListBox();
            this.txt_newInspectItemName = new System.Windows.Forms.TextBox();
            this.btn_delCurInspectItem = new System.Windows.Forms.Button();
            this.txt_newItemName = new System.Windows.Forms.TextBox();
            this.btn_addNewInspectItem = new System.Windows.Forms.Button();
            this.lbl_curItem = new System.Windows.Forms.Label();
            this.btn_modifyItemName = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btn_saveParam = new System.Windows.Forms.Button();
            this.gbx_die = new System.Windows.Forms.GroupBox();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.lbx_inspectDieType);
            this.groupBox5.Controls.Add(this.lbl_curDieType);
            this.groupBox5.Controls.Add(this.btn_selectDieTypeColor);
            this.groupBox5.Controls.Add(this.txt_newDieTypeName);
            this.groupBox5.Controls.Add(this.btn_addnewDieType);
            this.groupBox5.Controls.Add(this.btn_modiDieTypeColor);
            this.groupBox5.Controls.Add(this.btn_modifyDieTypeColor);
            this.groupBox5.Controls.Add(this.txt_modifyDieTypeName);
            this.groupBox5.Controls.Add(this.btn_modifyDieTypeName);
            this.groupBox5.Controls.Add(this.btn_delCurDieType);
            this.groupBox5.Location = new System.Drawing.Point(3, 269);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(191, 449);
            this.groupBox5.TabIndex = 11;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "检测类型";
            // 
            // lbx_inspectDieType
            // 
            this.lbx_inspectDieType.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbx_inspectDieType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.lbx_inspectDieType.FormattingEnabled = true;
            this.lbx_inspectDieType.ItemHeight = 12;
            this.lbx_inspectDieType.Location = new System.Drawing.Point(3, 17);
            this.lbx_inspectDieType.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_inspectDieType.Name = "lbx_inspectDieType";
            this.lbx_inspectDieType.Size = new System.Drawing.Size(185, 148);
            this.lbx_inspectDieType.TabIndex = 37;
            this.lbx_inspectDieType.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lbx_inspectDieType_DrawItem);
            this.lbx_inspectDieType.MeasureItem += new System.Windows.Forms.MeasureItemEventHandler(this.lbx_inspectDieType_MeasureItem);
            this.lbx_inspectDieType.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbx_inspectDieType_MouseDoubleClick);
            // 
            // lbl_curDieType
            // 
            this.lbl_curDieType.AutoSize = true;
            this.lbl_curDieType.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_curDieType.Location = new System.Drawing.Point(7, 174);
            this.lbl_curDieType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_curDieType.Name = "lbl_curDieType";
            this.lbl_curDieType.Size = new System.Drawing.Size(72, 16);
            this.lbl_curDieType.TabIndex = 36;
            this.lbl_curDieType.Text = "当前类型";
            // 
            // btn_selectDieTypeColor
            // 
            this.btn_selectDieTypeColor.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btn_selectDieTypeColor.Location = new System.Drawing.Point(78, 319);
            this.btn_selectDieTypeColor.Margin = new System.Windows.Forms.Padding(2);
            this.btn_selectDieTypeColor.Name = "btn_selectDieTypeColor";
            this.btn_selectDieTypeColor.Size = new System.Drawing.Size(110, 32);
            this.btn_selectDieTypeColor.TabIndex = 35;
            this.btn_selectDieTypeColor.Text = "颜色选择";
            this.btn_selectDieTypeColor.UseVisualStyleBackColor = false;
            this.btn_selectDieTypeColor.Click += new System.EventHandler(this.btn_selectDieTypeColor_Click);
            // 
            // txt_newDieTypeName
            // 
            this.txt_newDieTypeName.Location = new System.Drawing.Point(78, 294);
            this.txt_newDieTypeName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_newDieTypeName.Name = "txt_newDieTypeName";
            this.txt_newDieTypeName.Size = new System.Drawing.Size(110, 21);
            this.txt_newDieTypeName.TabIndex = 34;
            // 
            // btn_addnewDieType
            // 
            this.btn_addnewDieType.Location = new System.Drawing.Point(6, 290);
            this.btn_addnewDieType.Margin = new System.Windows.Forms.Padding(2);
            this.btn_addnewDieType.Name = "btn_addnewDieType";
            this.btn_addnewDieType.Size = new System.Drawing.Size(68, 26);
            this.btn_addnewDieType.TabIndex = 33;
            this.btn_addnewDieType.Text = "添加";
            this.btn_addnewDieType.UseVisualStyleBackColor = true;
            this.btn_addnewDieType.Click += new System.EventHandler(this.btn_addnewDieType_Click);
            // 
            // btn_modiDieTypeColor
            // 
            this.btn_modiDieTypeColor.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btn_modiDieTypeColor.Location = new System.Drawing.Point(78, 230);
            this.btn_modiDieTypeColor.Margin = new System.Windows.Forms.Padding(2);
            this.btn_modiDieTypeColor.Name = "btn_modiDieTypeColor";
            this.btn_modiDieTypeColor.Size = new System.Drawing.Size(110, 26);
            this.btn_modiDieTypeColor.TabIndex = 32;
            this.btn_modiDieTypeColor.Text = "颜色选择";
            this.btn_modiDieTypeColor.UseVisualStyleBackColor = false;
            this.btn_modiDieTypeColor.Click += new System.EventHandler(this.btn_modiDieTypeColor_Click);
            // 
            // btn_modifyDieTypeColor
            // 
            this.btn_modifyDieTypeColor.Location = new System.Drawing.Point(6, 230);
            this.btn_modifyDieTypeColor.Margin = new System.Windows.Forms.Padding(2);
            this.btn_modifyDieTypeColor.Name = "btn_modifyDieTypeColor";
            this.btn_modifyDieTypeColor.Size = new System.Drawing.Size(68, 26);
            this.btn_modifyDieTypeColor.TabIndex = 31;
            this.btn_modifyDieTypeColor.Text = "修改颜色";
            this.btn_modifyDieTypeColor.UseVisualStyleBackColor = true;
            this.btn_modifyDieTypeColor.Click += new System.EventHandler(this.btn_modifyDieTypeColor_Click);
            // 
            // txt_modifyDieTypeName
            // 
            this.txt_modifyDieTypeName.Location = new System.Drawing.Point(78, 203);
            this.txt_modifyDieTypeName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_modifyDieTypeName.Name = "txt_modifyDieTypeName";
            this.txt_modifyDieTypeName.Size = new System.Drawing.Size(110, 21);
            this.txt_modifyDieTypeName.TabIndex = 30;
            // 
            // btn_modifyDieTypeName
            // 
            this.btn_modifyDieTypeName.Location = new System.Drawing.Point(6, 199);
            this.btn_modifyDieTypeName.Margin = new System.Windows.Forms.Padding(2);
            this.btn_modifyDieTypeName.Name = "btn_modifyDieTypeName";
            this.btn_modifyDieTypeName.Size = new System.Drawing.Size(68, 26);
            this.btn_modifyDieTypeName.TabIndex = 29;
            this.btn_modifyDieTypeName.Text = "修改名称";
            this.btn_modifyDieTypeName.UseVisualStyleBackColor = true;
            this.btn_modifyDieTypeName.Click += new System.EventHandler(this.btn_modifyDieTypeName_Click);
            // 
            // btn_delCurDieType
            // 
            this.btn_delCurDieType.Location = new System.Drawing.Point(6, 260);
            this.btn_delCurDieType.Margin = new System.Windows.Forms.Padding(2);
            this.btn_delCurDieType.Name = "btn_delCurDieType";
            this.btn_delCurDieType.Size = new System.Drawing.Size(68, 26);
            this.btn_delCurDieType.TabIndex = 28;
            this.btn_delCurDieType.Text = "删除当前";
            this.btn_delCurDieType.UseVisualStyleBackColor = true;
            this.btn_delCurDieType.Click += new System.EventHandler(this.btn_delCurDieType_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.lbx_inspectItem);
            this.groupBox4.Controls.Add(this.txt_newInspectItemName);
            this.groupBox4.Controls.Add(this.btn_delCurInspectItem);
            this.groupBox4.Controls.Add(this.txt_newItemName);
            this.groupBox4.Controls.Add(this.btn_addNewInspectItem);
            this.groupBox4.Controls.Add(this.lbl_curItem);
            this.groupBox4.Controls.Add(this.btn_modifyItemName);
            this.groupBox4.Location = new System.Drawing.Point(3, 3);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(191, 244);
            this.groupBox4.TabIndex = 10;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "检测项";
            // 
            // lbx_inspectItem
            // 
            this.lbx_inspectItem.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbx_inspectItem.FormattingEnabled = true;
            this.lbx_inspectItem.ItemHeight = 12;
            this.lbx_inspectItem.Location = new System.Drawing.Point(3, 17);
            this.lbx_inspectItem.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_inspectItem.Name = "lbx_inspectItem";
            this.lbx_inspectItem.Size = new System.Drawing.Size(185, 100);
            this.lbx_inspectItem.TabIndex = 10;
            this.lbx_inspectItem.SelectedIndexChanged += new System.EventHandler(this.lbx_inspectItem_SelectedIndexChanged);
            // 
            // txt_newInspectItemName
            // 
            this.txt_newInspectItemName.Location = new System.Drawing.Point(81, 209);
            this.txt_newInspectItemName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_newInspectItemName.Name = "txt_newInspectItemName";
            this.txt_newInspectItemName.Size = new System.Drawing.Size(105, 21);
            this.txt_newInspectItemName.TabIndex = 12;
            // 
            // btn_delCurInspectItem
            // 
            this.btn_delCurInspectItem.Location = new System.Drawing.Point(7, 175);
            this.btn_delCurInspectItem.Margin = new System.Windows.Forms.Padding(2);
            this.btn_delCurInspectItem.Name = "btn_delCurInspectItem";
            this.btn_delCurInspectItem.Size = new System.Drawing.Size(70, 26);
            this.btn_delCurInspectItem.TabIndex = 13;
            this.btn_delCurInspectItem.Text = "删除当前";
            this.btn_delCurInspectItem.UseVisualStyleBackColor = true;
            this.btn_delCurInspectItem.Click += new System.EventHandler(this.btn_delCurInspectItem_Click);
            // 
            // txt_newItemName
            // 
            this.txt_newItemName.Location = new System.Drawing.Point(81, 149);
            this.txt_newItemName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_newItemName.Name = "txt_newItemName";
            this.txt_newItemName.Size = new System.Drawing.Size(105, 21);
            this.txt_newItemName.TabIndex = 16;
            // 
            // btn_addNewInspectItem
            // 
            this.btn_addNewInspectItem.Location = new System.Drawing.Point(7, 205);
            this.btn_addNewInspectItem.Margin = new System.Windows.Forms.Padding(2);
            this.btn_addNewInspectItem.Name = "btn_addNewInspectItem";
            this.btn_addNewInspectItem.Size = new System.Drawing.Size(70, 26);
            this.btn_addNewInspectItem.TabIndex = 11;
            this.btn_addNewInspectItem.Text = "添加";
            this.btn_addNewInspectItem.UseVisualStyleBackColor = true;
            this.btn_addNewInspectItem.Click += new System.EventHandler(this.btn_addNewInspectItem_Click_1);
            // 
            // lbl_curItem
            // 
            this.lbl_curItem.AutoSize = true;
            this.lbl_curItem.BackColor = System.Drawing.Color.Green;
            this.lbl_curItem.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_curItem.Location = new System.Drawing.Point(7, 127);
            this.lbl_curItem.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_curItem.Name = "lbl_curItem";
            this.lbl_curItem.Size = new System.Drawing.Size(88, 16);
            this.lbl_curItem.TabIndex = 14;
            this.lbl_curItem.Text = "当前检测项";
            // 
            // btn_modifyItemName
            // 
            this.btn_modifyItemName.Location = new System.Drawing.Point(7, 145);
            this.btn_modifyItemName.Margin = new System.Windows.Forms.Padding(2);
            this.btn_modifyItemName.Name = "btn_modifyItemName";
            this.btn_modifyItemName.Size = new System.Drawing.Size(70, 26);
            this.btn_modifyItemName.TabIndex = 15;
            this.btn_modifyItemName.Text = "修改名称";
            this.btn_modifyItemName.UseVisualStyleBackColor = true;
            this.btn_modifyItemName.Click += new System.EventHandler(this.btn_modifyItemName_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.btn_saveParam);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox4);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox5);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gbx_die);
            this.splitContainer1.Size = new System.Drawing.Size(1391, 910);
            this.splitContainer1.SplitterDistance = 207;
            this.splitContainer1.TabIndex = 12;
            // 
            // btn_saveParam
            // 
            this.btn_saveParam.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btn_saveParam.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_saveParam.Location = new System.Drawing.Point(0, 865);
            this.btn_saveParam.Margin = new System.Windows.Forms.Padding(2);
            this.btn_saveParam.Name = "btn_saveParam";
            this.btn_saveParam.Size = new System.Drawing.Size(207, 45);
            this.btn_saveParam.TabIndex = 38;
            this.btn_saveParam.Text = "保存配置";
            this.btn_saveParam.UseVisualStyleBackColor = false;
            this.btn_saveParam.Click += new System.EventHandler(this.btn_saveParam_Click);
            // 
            // gbx_die
            // 
            this.gbx_die.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_die.Location = new System.Drawing.Point(0, 0);
            this.gbx_die.Name = "gbx_die";
            this.gbx_die.Size = new System.Drawing.Size(1180, 910);
            this.gbx_die.TabIndex = 0;
            this.gbx_die.TabStop = false;
            // 
            // FormInspectPlatConfig1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1391, 910);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormInspectPlatConfig1";
            this.Text = "FormInspectPlatConfig";
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btn_selectDieTypeColor;
        private System.Windows.Forms.TextBox txt_newDieTypeName;
        private System.Windows.Forms.Button btn_addnewDieType;
        private System.Windows.Forms.Button btn_modiDieTypeColor;
        private System.Windows.Forms.Button btn_modifyDieTypeColor;
        private System.Windows.Forms.TextBox txt_modifyDieTypeName;
        private System.Windows.Forms.Button btn_modifyDieTypeName;
        private System.Windows.Forms.Button btn_delCurDieType;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label lbl_curDieType;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ListBox lbx_inspectItem;
        private System.Windows.Forms.TextBox txt_newInspectItemName;
        private System.Windows.Forms.Button btn_delCurInspectItem;
        private System.Windows.Forms.TextBox txt_newItemName;
        private System.Windows.Forms.Button btn_addNewInspectItem;
        private System.Windows.Forms.Label lbl_curItem;
        private System.Windows.Forms.Button btn_modifyItemName;
        private System.Windows.Forms.ListBox lbx_inspectDieType;
        private System.Windows.Forms.GroupBox gbx_die;
        private System.Windows.Forms.Button btn_saveParam;
    }
}