namespace RecipeLibrary
{
    partial class FormExpandChipEdit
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView_Expand = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_update = new System.Windows.Forms.Button();
            this.btn_addItem = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cbx_defectType = new System.Windows.Forms.ComboBox();
            this.checkBox_IsUse = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button_SetExpandBin = new System.Windows.Forms.Button();
            this.label_ExpandBin = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_ExpandBin = new System.Windows.Forms.TextBox();
            this.label_NGNum = new System.Windows.Forms.Label();
            this.label_ExpandNumRowShow = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_NGNum = new System.Windows.Forms.TextBox();
            this.label_SelectItem = new System.Windows.Forms.Label();
            this.button_Set = new System.Windows.Forms.Button();
            this.label_ExpandNum = new System.Windows.Forms.Label();
            this.textBox_ExpandNumRow = new System.Windows.Forms.TextBox();
            this.button_Test = new System.Windows.Forms.Button();
            this.Column_IsUse = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_Bin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_IsExpandBin = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Column_ExpandBin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_NGNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_NumRow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_NumCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label_ExpandNumColShow = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_ExpandNumCol = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Expand)).BeginInit();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1200, 750);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView_Expand);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(832, 742);
            this.panel1.TabIndex = 0;
            // 
            // dataGridView_Expand
            // 
            this.dataGridView_Expand.AllowUserToAddRows = false;
            this.dataGridView_Expand.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Expand.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column_IsUse,
            this.Column_Name,
            this.Column_Bin,
            this.Column_IsExpandBin,
            this.Column_ExpandBin,
            this.Column_NGNum,
            this.Column_NumRow,
            this.Column_NumCol});
            this.dataGridView_Expand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_Expand.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_Expand.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridView_Expand.Name = "dataGridView_Expand";
            this.dataGridView_Expand.RowHeadersWidth = 51;
            this.dataGridView_Expand.RowTemplate.Height = 23;
            this.dataGridView_Expand.Size = new System.Drawing.Size(832, 742);
            this.dataGridView_Expand.TabIndex = 0;
            this.dataGridView_Expand.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView_Expand_CellClick);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btn_delete);
            this.panel2.Controls.Add(this.btn_update);
            this.panel2.Controls.Add(this.btn_addItem);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.cbx_defectType);
            this.panel2.Controls.Add(this.checkBox_IsUse);
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Controls.Add(this.button_Test);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(844, 4);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(352, 742);
            this.panel2.TabIndex = 1;
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(4, 626);
            this.btn_delete.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(336, 29);
            this.btn_delete.TabIndex = 16;
            this.btn_delete.Text = "删除";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_update
            // 
            this.btn_update.Location = new System.Drawing.Point(269, 554);
            this.btn_update.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(71, 29);
            this.btn_update.TabIndex = 15;
            this.btn_update.Text = "更新";
            this.btn_update.UseVisualStyleBackColor = true;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // btn_addItem
            // 
            this.btn_addItem.Location = new System.Drawing.Point(4, 590);
            this.btn_addItem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_addItem.Name = "btn_addItem";
            this.btn_addItem.Size = new System.Drawing.Size(336, 29);
            this.btn_addItem.TabIndex = 14;
            this.btn_addItem.Text = "添加";
            this.btn_addItem.UseVisualStyleBackColor = true;
            this.btn_addItem.Click += new System.EventHandler(this.btn_addItem_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 560);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 15);
            this.label2.TabIndex = 8;
            this.label2.Text = "NG项类型：";
            // 
            // cbx_defectType
            // 
            this.cbx_defectType.DropDownWidth = 300;
            this.cbx_defectType.FormattingEnabled = true;
            this.cbx_defectType.ItemHeight = 15;
            this.cbx_defectType.Location = new System.Drawing.Point(100, 556);
            this.cbx_defectType.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbx_defectType.Name = "cbx_defectType";
            this.cbx_defectType.Size = new System.Drawing.Size(160, 23);
            this.cbx_defectType.TabIndex = 7;
            // 
            // checkBox_IsUse
            // 
            this.checkBox_IsUse.AutoSize = true;
            this.checkBox_IsUse.Location = new System.Drawing.Point(5, 6);
            this.checkBox_IsUse.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkBox_IsUse.Name = "checkBox_IsUse";
            this.checkBox_IsUse.Size = new System.Drawing.Size(89, 19);
            this.checkBox_IsUse.TabIndex = 6;
            this.checkBox_IsUse.Text = "是否使用";
            this.checkBox_IsUse.UseVisualStyleBackColor = true;
            this.checkBox_IsUse.CheckedChanged += new System.EventHandler(this.checkBox_IsUse_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label_ExpandNumColShow);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.textBox_ExpandNumCol);
            this.groupBox1.Controls.Add(this.button_SetExpandBin);
            this.groupBox1.Controls.Add(this.label_ExpandBin);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.textBox_ExpandBin);
            this.groupBox1.Controls.Add(this.label_NGNum);
            this.groupBox1.Controls.Add(this.label_ExpandNumRowShow);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBox_NGNum);
            this.groupBox1.Controls.Add(this.label_SelectItem);
            this.groupBox1.Controls.Add(this.button_Set);
            this.groupBox1.Controls.Add(this.label_ExpandNum);
            this.groupBox1.Controls.Add(this.textBox_ExpandNumRow);
            this.groupBox1.Location = new System.Drawing.Point(5, 34);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(312, 249);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "外扩圈数设置";
            // 
            // button_SetExpandBin
            // 
            this.button_SetExpandBin.Location = new System.Drawing.Point(233, 212);
            this.button_SetExpandBin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_SetExpandBin.Name = "button_SetExpandBin";
            this.button_SetExpandBin.Size = new System.Drawing.Size(71, 29);
            this.button_SetExpandBin.TabIndex = 13;
            this.button_SetExpandBin.Text = "设置";
            this.button_SetExpandBin.UseVisualStyleBackColor = true;
            this.button_SetExpandBin.Click += new System.EventHandler(this.button_SetExpandBin_Click);
            // 
            // label_ExpandBin
            // 
            this.label_ExpandBin.AutoSize = true;
            this.label_ExpandBin.Location = new System.Drawing.Point(205, 187);
            this.label_ExpandBin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_ExpandBin.Name = "label_ExpandBin";
            this.label_ExpandBin.Size = new System.Drawing.Size(61, 15);
            this.label_ExpandBin.TabIndex = 12;
            this.label_ExpandBin.Text = "外扩Bin";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 187);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 15);
            this.label5.TabIndex = 10;
            this.label5.Text = "外扩Bin::";
            // 
            // textBox_ExpandBin
            // 
            this.textBox_ExpandBin.Location = new System.Drawing.Point(107, 183);
            this.textBox_ExpandBin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_ExpandBin.Name = "textBox_ExpandBin";
            this.textBox_ExpandBin.Size = new System.Drawing.Size(85, 25);
            this.textBox_ExpandBin.TabIndex = 11;
            this.textBox_ExpandBin.Text = "99";
            // 
            // label_NGNum
            // 
            this.label_NGNum.AutoSize = true;
            this.label_NGNum.Location = new System.Drawing.Point(205, 119);
            this.label_NGNum.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_NGNum.Name = "label_NGNum";
            this.label_NGNum.Size = new System.Drawing.Size(38, 15);
            this.label_NGNum.TabIndex = 9;
            this.label_NGNum.Text = "NG数";
            // 
            // label_ExpandNumRowShow
            // 
            this.label_ExpandNumRowShow.AutoSize = true;
            this.label_ExpandNumRowShow.Location = new System.Drawing.Point(203, 61);
            this.label_ExpandNumRowShow.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_ExpandNumRowShow.Name = "label_ExpandNumRowShow";
            this.label_ExpandNumRowShow.Size = new System.Drawing.Size(37, 15);
            this.label_ExpandNumRowShow.TabIndex = 8;
            this.label_ExpandNumRowShow.Text = "圈数";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 119);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "NG个数::";
            // 
            // textBox_NGNum
            // 
            this.textBox_NGNum.Location = new System.Drawing.Point(107, 115);
            this.textBox_NGNum.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_NGNum.Name = "textBox_NGNum";
            this.textBox_NGNum.Size = new System.Drawing.Size(85, 25);
            this.textBox_NGNum.TabIndex = 7;
            this.textBox_NGNum.Text = "1";
            // 
            // label_SelectItem
            // 
            this.label_SelectItem.AutoSize = true;
            this.label_SelectItem.Location = new System.Drawing.Point(8, 32);
            this.label_SelectItem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_SelectItem.Name = "label_SelectItem";
            this.label_SelectItem.Size = new System.Drawing.Size(68, 15);
            this.label_SelectItem.TabIndex = 5;
            this.label_SelectItem.Text = "选择项::";
            // 
            // button_Set
            // 
            this.button_Set.Location = new System.Drawing.Point(233, 141);
            this.button_Set.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_Set.Name = "button_Set";
            this.button_Set.Size = new System.Drawing.Size(71, 29);
            this.button_Set.TabIndex = 4;
            this.button_Set.Text = "设置";
            this.button_Set.UseVisualStyleBackColor = true;
            this.button_Set.Click += new System.EventHandler(this.Button_Set_Click);
            // 
            // label_ExpandNum
            // 
            this.label_ExpandNum.AutoSize = true;
            this.label_ExpandNum.Location = new System.Drawing.Point(12, 61);
            this.label_ExpandNum.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_ExpandNum.Name = "label_ExpandNum";
            this.label_ExpandNum.Size = new System.Drawing.Size(83, 15);
            this.label_ExpandNum.TabIndex = 2;
            this.label_ExpandNum.Text = "外扩行数::";
            // 
            // textBox_ExpandNumRow
            // 
            this.textBox_ExpandNumRow.Location = new System.Drawing.Point(107, 58);
            this.textBox_ExpandNumRow.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBox_ExpandNumRow.Name = "textBox_ExpandNumRow";
            this.textBox_ExpandNumRow.Size = new System.Drawing.Size(85, 25);
            this.textBox_ExpandNumRow.TabIndex = 3;
            this.textBox_ExpandNumRow.Text = "1";
            // 
            // button_Test
            // 
            this.button_Test.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.button_Test.Location = new System.Drawing.Point(0, 682);
            this.button_Test.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_Test.Name = "button_Test";
            this.button_Test.Size = new System.Drawing.Size(352, 60);
            this.button_Test.TabIndex = 1;
            this.button_Test.Text = "测试";
            this.button_Test.UseVisualStyleBackColor = true;
            this.button_Test.Click += new System.EventHandler(this.Button_Test_Click);
            // 
            // Column_IsUse
            // 
            this.Column_IsUse.DataPropertyName = "isExpand";
            this.Column_IsUse.FalseValue = "false";
            this.Column_IsUse.HeaderText = "启用";
            this.Column_IsUse.IndeterminateValue = "false";
            this.Column_IsUse.MinimumWidth = 6;
            this.Column_IsUse.Name = "Column_IsUse";
            this.Column_IsUse.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column_IsUse.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Column_IsUse.TrueValue = "true";
            this.Column_IsUse.Width = 40;
            // 
            // Column_Name
            // 
            this.Column_Name.DataPropertyName = "NGLog";
            this.Column_Name.HeaderText = "名称";
            this.Column_Name.MinimumWidth = 6;
            this.Column_Name.Name = "Column_Name";
            this.Column_Name.ReadOnly = true;
            this.Column_Name.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column_Name.Width = 200;
            // 
            // Column_Bin
            // 
            this.Column_Bin.DataPropertyName = "NGBin";
            this.Column_Bin.HeaderText = "Bin";
            this.Column_Bin.MinimumWidth = 6;
            this.Column_Bin.Name = "Column_Bin";
            this.Column_Bin.ReadOnly = true;
            this.Column_Bin.Width = 30;
            // 
            // Column_IsExpandBin
            // 
            this.Column_IsExpandBin.DataPropertyName = "IsExpandResetBin";
            this.Column_IsExpandBin.HeaderText = "启用外扩Bin";
            this.Column_IsExpandBin.MinimumWidth = 6;
            this.Column_IsExpandBin.Name = "Column_IsExpandBin";
            this.Column_IsExpandBin.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column_IsExpandBin.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Column_IsExpandBin.Width = 125;
            // 
            // Column_ExpandBin
            // 
            this.Column_ExpandBin.DataPropertyName = "ExpandBin";
            this.Column_ExpandBin.HeaderText = "外扩Bin";
            this.Column_ExpandBin.MinimumWidth = 6;
            this.Column_ExpandBin.Name = "Column_ExpandBin";
            this.Column_ExpandBin.Width = 125;
            // 
            // Column_NGNum
            // 
            this.Column_NGNum.DataPropertyName = "NGNum";
            this.Column_NGNum.HeaderText = "NG个数";
            this.Column_NGNum.MinimumWidth = 6;
            this.Column_NGNum.Name = "Column_NGNum";
            this.Column_NGNum.Width = 125;
            // 
            // Column_NumRow
            // 
            this.Column_NumRow.DataPropertyName = "ExpandNumRow";
            this.Column_NumRow.HeaderText = "外扩行数";
            this.Column_NumRow.MinimumWidth = 6;
            this.Column_NumRow.Name = "Column_NumRow";
            this.Column_NumRow.Width = 80;
            // 
            // Column_NumCol
            // 
            this.Column_NumCol.DataPropertyName = "ExpandNumCol";
            this.Column_NumCol.HeaderText = "外扩列数";
            this.Column_NumCol.MinimumWidth = 6;
            this.Column_NumCol.Name = "Column_NumCol";
            this.Column_NumCol.Width = 80;
            // 
            // label_ExpandNumColShow
            // 
            this.label_ExpandNumColShow.AutoSize = true;
            this.label_ExpandNumColShow.Location = new System.Drawing.Point(203, 90);
            this.label_ExpandNumColShow.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_ExpandNumColShow.Name = "label_ExpandNumColShow";
            this.label_ExpandNumColShow.Size = new System.Drawing.Size(37, 15);
            this.label_ExpandNumColShow.TabIndex = 16;
            this.label_ExpandNumColShow.Text = "圈数";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 90);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 15);
            this.label4.TabIndex = 14;
            this.label4.Text = "外扩列数::";
            // 
            // textBox_ExpandNumCol
            // 
            this.textBox_ExpandNumCol.Location = new System.Drawing.Point(107, 87);
            this.textBox_ExpandNumCol.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_ExpandNumCol.Name = "textBox_ExpandNumCol";
            this.textBox_ExpandNumCol.Size = new System.Drawing.Size(85, 25);
            this.textBox_ExpandNumCol.TabIndex = 15;
            this.textBox_ExpandNumCol.Text = "1";
            // 
            // FormExpandChipEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormExpandChipEdit";
            this.Text = "FormExpandChipEdit";
            this.Load += new System.EventHandler(this.FormExpandChipEdit_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Expand)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button_Test;
        private System.Windows.Forms.DataGridView dataGridView_Expand;
        private System.Windows.Forms.Button button_Set;
        private System.Windows.Forms.TextBox textBox_ExpandNumRow;
        private System.Windows.Forms.Label label_ExpandNum;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label_SelectItem;
        private System.Windows.Forms.CheckBox checkBox_IsUse;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_NGNum;
        private System.Windows.Forms.Button button_SetExpandBin;
        private System.Windows.Forms.Label label_ExpandBin;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox_ExpandBin;
        private System.Windows.Forms.Label label_NGNum;
        private System.Windows.Forms.Label label_ExpandNumRowShow;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbx_defectType;
        private System.Windows.Forms.Button btn_addItem;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column_IsUse;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_Bin;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Column_IsExpandBin;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_ExpandBin;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_NGNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_NumRow;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_NumCol;
        private System.Windows.Forms.Label label_ExpandNumColShow;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_ExpandNumCol;
    }
}