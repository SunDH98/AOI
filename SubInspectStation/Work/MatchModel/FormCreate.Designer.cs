namespace SubInspectStation.Work.MatchModel
{
    partial class FormCreate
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
                components.Dispose ();
            }
            base.Dispose (disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.hWindow_Final1 = new ViewWindow.HWindow_Final();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button_DrawDetect = new System.Windows.Forms.Button();
            this.comboBox_DrawType = new System.Windows.Forms.ComboBox();
            this.button_DrawModel = new System.Windows.Forms.Button();
            this.button_Test = new System.Windows.Forms.Button();
            this.button_InspectModel = new System.Windows.Forms.Button();
            this.button_CreateModel = new System.Windows.Forms.Button();
            this.button_ReadImage = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.propertyGrid_ModelParam = new System.Windows.Forms.PropertyGrid();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 72.71365F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.28636F));
            this.tableLayoutPanel1.Controls.Add(this.hWindow_Final1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.459869F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 91.54013F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1381, 761);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final1.IsbarVisible = true;
            this.hWindow_Final1.Location = new System.Drawing.Point(0, 67);
            this.hWindow_Final1.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(1004, 694);
            this.hWindow_Final1.TabIndex = 2;
            // 
            // panel1
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.panel1, 2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.button_DrawDetect);
            this.panel1.Controls.Add(this.comboBox_DrawType);
            this.panel1.Controls.Add(this.button_DrawModel);
            this.panel1.Controls.Add(this.button_Test);
            this.panel1.Controls.Add(this.button_InspectModel);
            this.panel1.Controls.Add(this.button_CreateModel);
            this.panel1.Controls.Add(this.button_ReadImage);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1375, 58);
            this.panel1.TabIndex = 0;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(526, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(88, 23);
            this.button1.TabIndex = 7;
            this.button1.Text = "绘制搜索区域";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(656, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "显示";
            // 
            // button_DrawDetect
            // 
            this.button_DrawDetect.Location = new System.Drawing.Point(428, 4);
            this.button_DrawDetect.Name = "button_DrawDetect";
            this.button_DrawDetect.Size = new System.Drawing.Size(92, 23);
            this.button_DrawDetect.TabIndex = 6;
            this.button_DrawDetect.Text = "绘制检测区域";
            this.button_DrawDetect.UseVisualStyleBackColor = true;
            this.button_DrawDetect.Click += new System.EventHandler(this.button_DrawDetect_Click);
            // 
            // comboBox_DrawType
            // 
            this.comboBox_DrawType.FormattingEnabled = true;
            this.comboBox_DrawType.Items.AddRange(new object[] {
            "矩形",
            "圆形",
            "斜矩形",
            "椭圆形"});
            this.comboBox_DrawType.Location = new System.Drawing.Point(691, 9);
            this.comboBox_DrawType.Name = "comboBox_DrawType";
            this.comboBox_DrawType.Size = new System.Drawing.Size(76, 20);
            this.comboBox_DrawType.TabIndex = 5;
            this.comboBox_DrawType.SelectedIndexChanged += new System.EventHandler(this.comboBox_DrawType_SelectedIndexChanged);
            // 
            // button_DrawModel
            // 
            this.button_DrawModel.Location = new System.Drawing.Point(334, 4);
            this.button_DrawModel.Name = "button_DrawModel";
            this.button_DrawModel.Size = new System.Drawing.Size(87, 23);
            this.button_DrawModel.TabIndex = 4;
            this.button_DrawModel.Text = "绘制模板区域";
            this.button_DrawModel.UseVisualStyleBackColor = true;
            this.button_DrawModel.Click += new System.EventHandler(this.button_DrawModel_Click);
            // 
            // button_Test
            // 
            this.button_Test.Location = new System.Drawing.Point(253, 4);
            this.button_Test.Name = "button_Test";
            this.button_Test.Size = new System.Drawing.Size(75, 23);
            this.button_Test.TabIndex = 3;
            this.button_Test.Text = "测试";
            this.button_Test.UseVisualStyleBackColor = true;
            this.button_Test.Click += new System.EventHandler(this.button_Test_Click);
            // 
            // button_InspectModel
            // 
            this.button_InspectModel.Location = new System.Drawing.Point(91, 3);
            this.button_InspectModel.Name = "button_InspectModel";
            this.button_InspectModel.Size = new System.Drawing.Size(75, 23);
            this.button_InspectModel.TabIndex = 2;
            this.button_InspectModel.Text = "预览模板";
            this.button_InspectModel.UseVisualStyleBackColor = true;
            this.button_InspectModel.Click += new System.EventHandler(this.button_InspectModel_Click);
            // 
            // button_CreateModel
            // 
            this.button_CreateModel.Location = new System.Drawing.Point(168, 4);
            this.button_CreateModel.Name = "button_CreateModel";
            this.button_CreateModel.Size = new System.Drawing.Size(75, 23);
            this.button_CreateModel.TabIndex = 1;
            this.button_CreateModel.Text = "创建模板";
            this.button_CreateModel.UseVisualStyleBackColor = true;
            this.button_CreateModel.Click += new System.EventHandler(this.button_CreateModel_Click);
            // 
            // button_ReadImage
            // 
            this.button_ReadImage.Location = new System.Drawing.Point(10, 4);
            this.button_ReadImage.Name = "button_ReadImage";
            this.button_ReadImage.Size = new System.Drawing.Size(75, 23);
            this.button_ReadImage.TabIndex = 0;
            this.button_ReadImage.Text = "读图";
            this.button_ReadImage.UseVisualStyleBackColor = true;
            this.button_ReadImage.Click += new System.EventHandler(this.button_ReadImage_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.propertyGrid_ModelParam);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(1007, 67);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(371, 691);
            this.panel2.TabIndex = 1;
            // 
            // propertyGrid_ModelParam
            // 
            this.propertyGrid_ModelParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid_ModelParam.Location = new System.Drawing.Point(0, 0);
            this.propertyGrid_ModelParam.Name = "propertyGrid_ModelParam";
            this.propertyGrid_ModelParam.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.propertyGrid_ModelParam.Size = new System.Drawing.Size(371, 691);
            this.propertyGrid_ModelParam.TabIndex = 0;
            // 
            // FormCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1381, 761);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormCreate";
            this.Text = "FormCreate";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormCreate_FormClosing);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PropertyGrid propertyGrid_ModelParam;
        //private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.Button button_ReadImage;
        private System.Windows.Forms.Button button_Test;
        private System.Windows.Forms.Button button_InspectModel;
        private System.Windows.Forms.Button button_CreateModel;
        private System.Windows.Forms.Button button_DrawDetect;
        private System.Windows.Forms.ComboBox comboBox_DrawType;
        private System.Windows.Forms.Button button_DrawModel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private ViewWindow.HWindow_Final hWindow_Final1;
    }
}