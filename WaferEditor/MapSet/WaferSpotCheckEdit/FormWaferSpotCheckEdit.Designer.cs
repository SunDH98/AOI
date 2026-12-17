namespace WaferEditor
{
    partial class FormWaferSpotCheckEdit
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.waferGrid = new WaferDisp.WaferGrid();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox_SpotCheck = new System.Windows.Forms.GroupBox();
            this.panel_SpotCheck = new System.Windows.Forms.Panel();
            this.tableLayoutPanel_SpotGroup = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button_DelGroup = new System.Windows.Forms.Button();
            this.button_AddGroup = new System.Windows.Forms.Button();
            this.button_Save = new System.Windows.Forms.Button();
            this.button_SetCurGroup = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_CurCol = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_CurRow = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_AxisY = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_AxisX = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox_SpotCheck.SuspendLayout();
            this.panel_SpotCheck.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.waferGrid);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer1.Size = new System.Drawing.Size(1586, 687);
            this.splitContainer1.SplitterDistance = 625;
            this.splitContainer1.TabIndex = 0;
            // 
            // waferGrid
            // 
            this.waferGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waferGrid.IsDetail = false;
            this.waferGrid.Location = new System.Drawing.Point(0, 0);
            this.waferGrid.Margin = new System.Windows.Forms.Padding(0);
            this.waferGrid.Name = "waferGrid";
            this.waferGrid.Size = new System.Drawing.Size(625, 687);
            this.waferGrid.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80.48781F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox_SpotCheck, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 17.85029F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 82.14971F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(957, 687);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // groupBox_SpotCheck
            // 
            this.groupBox_SpotCheck.Controls.Add(this.panel_SpotCheck);
            this.groupBox_SpotCheck.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox_SpotCheck.Location = new System.Drawing.Point(3, 125);
            this.groupBox_SpotCheck.Name = "groupBox_SpotCheck";
            this.groupBox_SpotCheck.Size = new System.Drawing.Size(951, 559);
            this.groupBox_SpotCheck.TabIndex = 1;
            this.groupBox_SpotCheck.TabStop = false;
            this.groupBox_SpotCheck.Text = "自定义组";
            // 
            // panel_SpotCheck
            // 
            this.panel_SpotCheck.AutoScroll = true;
            this.panel_SpotCheck.Controls.Add(this.tableLayoutPanel_SpotGroup);
            this.panel_SpotCheck.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_SpotCheck.Location = new System.Drawing.Point(3, 17);
            this.panel_SpotCheck.Name = "panel_SpotCheck";
            this.panel_SpotCheck.Size = new System.Drawing.Size(945, 539);
            this.panel_SpotCheck.TabIndex = 0;
            // 
            // tableLayoutPanel_SpotGroup
            // 
            this.tableLayoutPanel_SpotGroup.AutoScroll = true;
            this.tableLayoutPanel_SpotGroup.ColumnCount = 1;
            this.tableLayoutPanel_SpotGroup.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 945F));
            this.tableLayoutPanel_SpotGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_SpotGroup.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel_SpotGroup.Name = "tableLayoutPanel_SpotGroup";
            this.tableLayoutPanel_SpotGroup.RowCount = 1;
            this.tableLayoutPanel_SpotGroup.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel_SpotGroup.Size = new System.Drawing.Size(945, 539);
            this.tableLayoutPanel_SpotGroup.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button_DelGroup);
            this.panel1.Controls.Add(this.button_AddGroup);
            this.panel1.Controls.Add(this.button_Save);
            this.panel1.Controls.Add(this.button_SetCurGroup);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.textBox_CurCol);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.textBox_CurRow);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.textBox_AxisY);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.textBox_AxisX);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(951, 116);
            this.panel1.TabIndex = 2;
            // 
            // button_DelGroup
            // 
            this.button_DelGroup.Location = new System.Drawing.Point(911, 90);
            this.button_DelGroup.Name = "button_DelGroup";
            this.button_DelGroup.Size = new System.Drawing.Size(37, 23);
            this.button_DelGroup.TabIndex = 11;
            this.button_DelGroup.Text = "删除组";
            this.button_DelGroup.UseVisualStyleBackColor = true;
            this.button_DelGroup.Click += new System.EventHandler(this.Button_DelGroup_Click);
            // 
            // button_AddGroup
            // 
            this.button_AddGroup.Location = new System.Drawing.Point(870, 90);
            this.button_AddGroup.Name = "button_AddGroup";
            this.button_AddGroup.Size = new System.Drawing.Size(42, 23);
            this.button_AddGroup.TabIndex = 10;
            this.button_AddGroup.Text = "增加组";
            this.button_AddGroup.UseVisualStyleBackColor = true;
            this.button_AddGroup.Click += new System.EventHandler(this.Button_AddGroup_Click);
            // 
            // button_Save
            // 
            this.button_Save.Location = new System.Drawing.Point(462, 21);
            this.button_Save.Name = "button_Save";
            this.button_Save.Size = new System.Drawing.Size(100, 46);
            this.button_Save.TabIndex = 9;
            this.button_Save.Text = "保存";
            this.button_Save.UseVisualStyleBackColor = true;
            this.button_Save.Click += new System.EventHandler(this.Button_Save_Click);
            // 
            // button_SetCurGroup
            // 
            this.button_SetCurGroup.Location = new System.Drawing.Point(286, 16);
            this.button_SetCurGroup.Name = "button_SetCurGroup";
            this.button_SetCurGroup.Size = new System.Drawing.Size(94, 51);
            this.button_SetCurGroup.TabIndex = 8;
            this.button_SetCurGroup.Text = "设置到当前组";
            this.button_SetCurGroup.UseVisualStyleBackColor = true;
            this.button_SetCurGroup.Click += new System.EventHandler(this.Button_SetCurGroup_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(152, 51);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 7;
            this.label4.Text = "当前列";
            // 
            // textBox_CurCol
            // 
            this.textBox_CurCol.Location = new System.Drawing.Point(199, 46);
            this.textBox_CurCol.Name = "textBox_CurCol";
            this.textBox_CurCol.ReadOnly = true;
            this.textBox_CurCol.Size = new System.Drawing.Size(59, 21);
            this.textBox_CurCol.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(152, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 12);
            this.label3.TabIndex = 5;
            this.label3.Text = "当前行";
            // 
            // textBox_CurRow
            // 
            this.textBox_CurRow.Location = new System.Drawing.Point(199, 16);
            this.textBox_CurRow.Name = "textBox_CurRow";
            this.textBox_CurRow.ReadOnly = true;
            this.textBox_CurRow.Size = new System.Drawing.Size(59, 21);
            this.textBox_CurRow.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(59, 12);
            this.label2.TabIndex = 3;
            this.label2.Text = "当前Y坐标";
            // 
            // textBox_AxisY
            // 
            this.textBox_AxisY.Location = new System.Drawing.Point(73, 46);
            this.textBox_AxisY.Name = "textBox_AxisY";
            this.textBox_AxisY.ReadOnly = true;
            this.textBox_AxisY.Size = new System.Drawing.Size(59, 21);
            this.textBox_AxisY.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "当前X坐标";
            // 
            // textBox_AxisX
            // 
            this.textBox_AxisX.Location = new System.Drawing.Point(73, 16);
            this.textBox_AxisX.Name = "textBox_AxisX";
            this.textBox_AxisX.ReadOnly = true;
            this.textBox_AxisX.Size = new System.Drawing.Size(59, 21);
            this.textBox_AxisX.TabIndex = 0;
            // 
            // FormWaferSpotCheckEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1586, 687);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormWaferSpotCheckEdit";
            this.Text = "FormWaferSpotCheckEdit";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormWaferSpotCheckEdit_FormClosing);
            this.Load += new System.EventHandler(this.FormWaferSpotCheckEdit_Load);
            this.Shown += new System.EventHandler(this.FormWaferSpotCheckEdit_Shown);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox_SpotCheck.ResumeLayout(false);
            this.panel_SpotCheck.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private WaferDisp.WaferGrid waferGrid;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox_SpotCheck;
        private System.Windows.Forms.Panel panel_SpotCheck;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox textBox_AxisX;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_CurCol;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_CurRow;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_AxisY;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_SetCurGroup;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_SpotGroup;
        private System.Windows.Forms.Button button_Save;
        private System.Windows.Forms.Button button_DelGroup;
        private System.Windows.Forms.Button button_AddGroup;
    }
}