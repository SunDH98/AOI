namespace OcrNS
{
    partial class FormOCRManage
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
            this.tabControl_OCR = new System.Windows.Forms.TabControl();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button_CamDownContinues = new System.Windows.Forms.Button();
            this.button_CamUpContinues = new System.Windows.Forms.Button();
            this.textBox_CurOCRId = new System.Windows.Forms.TextBox();
            this.button_ReadImageDown = new System.Windows.Forms.Button();
            this.button_ReadImageUp = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button_CamDown = new System.Windows.Forms.Button();
            this.button_CamUp = new System.Windows.Forms.Button();
            this.propertyGrid_OCRParam = new System.Windows.Forms.PropertyGrid();
            this.tbp_lightControl = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl_OCR
            // 
            this.tabControl_OCR.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_OCR.Location = new System.Drawing.Point(3, 3);
            this.tabControl_OCR.Name = "tabControl_OCR";
            this.tabControl_OCR.SelectedIndex = 0;
            this.tabControl_OCR.Size = new System.Drawing.Size(1117, 733);
            this.tabControl_OCR.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tbp_lightControl);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(1126, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(259, 733);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.tableLayoutPanel3);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(251, 707);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "基础配置";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.panel2, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.propertyGrid_OCRParam, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 76.74751F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 23.2525F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(245, 701);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.button_CamDownContinues);
            this.panel2.Controls.Add(this.button_CamUpContinues);
            this.panel2.Controls.Add(this.textBox_CurOCRId);
            this.panel2.Controls.Add(this.button_ReadImageDown);
            this.panel2.Controls.Add(this.button_ReadImageUp);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.button_CamDown);
            this.panel2.Controls.Add(this.button_CamUp);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 540);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(239, 158);
            this.panel2.TabIndex = 2;
            // 
            // button_CamDownContinues
            // 
            this.button_CamDownContinues.Location = new System.Drawing.Point(110, 12);
            this.button_CamDownContinues.Name = "button_CamDownContinues";
            this.button_CamDownContinues.Size = new System.Drawing.Size(112, 23);
            this.button_CamDownContinues.TabIndex = 7;
            this.button_CamDownContinues.Text = "下相机连续取图";
            this.button_CamDownContinues.UseVisualStyleBackColor = true;
            this.button_CamDownContinues.Click += new System.EventHandler(this.button_CamDownContinues_Click);
            // 
            // button_CamUpContinues
            // 
            this.button_CamUpContinues.Location = new System.Drawing.Point(4, 13);
            this.button_CamUpContinues.Name = "button_CamUpContinues";
            this.button_CamUpContinues.Size = new System.Drawing.Size(100, 23);
            this.button_CamUpContinues.TabIndex = 6;
            this.button_CamUpContinues.Text = "上相机连续取图";
            this.button_CamUpContinues.UseVisualStyleBackColor = true;
            this.button_CamUpContinues.Click += new System.EventHandler(this.button_CamUpContinues_Click);
            // 
            // textBox_CurOCRId
            // 
            this.textBox_CurOCRId.Location = new System.Drawing.Point(4, 115);
            this.textBox_CurOCRId.Name = "textBox_CurOCRId";
            this.textBox_CurOCRId.Size = new System.Drawing.Size(100, 21);
            this.textBox_CurOCRId.TabIndex = 5;
            // 
            // button_ReadImageDown
            // 
            this.button_ReadImageDown.Location = new System.Drawing.Point(110, 42);
            this.button_ReadImageDown.Name = "button_ReadImageDown";
            this.button_ReadImageDown.Size = new System.Drawing.Size(112, 23);
            this.button_ReadImageDown.TabIndex = 4;
            this.button_ReadImageDown.Text = "下相机读图";
            this.button_ReadImageDown.UseVisualStyleBackColor = true;
            this.button_ReadImageDown.Click += new System.EventHandler(this.button_ReadImageDown_Click);
            // 
            // button_ReadImageUp
            // 
            this.button_ReadImageUp.Location = new System.Drawing.Point(4, 42);
            this.button_ReadImageUp.Name = "button_ReadImageUp";
            this.button_ReadImageUp.Size = new System.Drawing.Size(100, 23);
            this.button_ReadImageUp.TabIndex = 3;
            this.button_ReadImageUp.Text = "上相机读图";
            this.button_ReadImageUp.UseVisualStyleBackColor = true;
            this.button_ReadImageUp.Click += new System.EventHandler(this.button_ReadImageUp_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(110, 115);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "运行测试";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button_CamDown
            // 
            this.button_CamDown.Location = new System.Drawing.Point(110, 71);
            this.button_CamDown.Name = "button_CamDown";
            this.button_CamDown.Size = new System.Drawing.Size(112, 23);
            this.button_CamDown.TabIndex = 1;
            this.button_CamDown.Text = "下相机离线测试";
            this.button_CamDown.UseVisualStyleBackColor = true;
            this.button_CamDown.Click += new System.EventHandler(this.button_CamDown_Click);
            // 
            // button_CamUp
            // 
            this.button_CamUp.Location = new System.Drawing.Point(3, 71);
            this.button_CamUp.Name = "button_CamUp";
            this.button_CamUp.Size = new System.Drawing.Size(101, 23);
            this.button_CamUp.TabIndex = 0;
            this.button_CamUp.Text = "上相机离线测试";
            this.button_CamUp.UseVisualStyleBackColor = true;
            this.button_CamUp.Click += new System.EventHandler(this.button_CamUp_Click);
            // 
            // propertyGrid_OCRParam
            // 
            this.propertyGrid_OCRParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid_OCRParam.HelpVisible = false;
            this.propertyGrid_OCRParam.Location = new System.Drawing.Point(3, 3);
            this.propertyGrid_OCRParam.Name = "propertyGrid_OCRParam";
            this.propertyGrid_OCRParam.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.propertyGrid_OCRParam.Size = new System.Drawing.Size(239, 531);
            this.propertyGrid_OCRParam.TabIndex = 1;
            // 
            // tbp_lightControl
            // 
            this.tbp_lightControl.Location = new System.Drawing.Point(4, 22);
            this.tbp_lightControl.Name = "tbp_lightControl";
            this.tbp_lightControl.Padding = new System.Windows.Forms.Padding(3);
            this.tbp_lightControl.Size = new System.Drawing.Size(251, 707);
            this.tbp_lightControl.TabIndex = 0;
            this.tbp_lightControl.Text = "光源控制";
            this.tbp_lightControl.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80.90778F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19.09222F));
            this.tableLayoutPanel2.Controls.Add(this.tabControl1, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.tabControl_OCR, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1388, 739);
            this.tableLayoutPanel2.TabIndex = 3;
            // 
            // FormOCRManage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1388, 739);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Name = "FormOCRManage";
            this.Text = "FormOCRManage";
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabControl tabControl_OCR;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button_CamDownContinues;
        private System.Windows.Forms.Button button_CamUpContinues;
        private System.Windows.Forms.TextBox textBox_CurOCRId;
        private System.Windows.Forms.Button button_ReadImageDown;
        private System.Windows.Forms.Button button_ReadImageUp;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button_CamDown;
        private System.Windows.Forms.Button button_CamUp;
        private System.Windows.Forms.PropertyGrid propertyGrid_OCRParam;
        private System.Windows.Forms.TabPage tbp_lightControl;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
    }
}