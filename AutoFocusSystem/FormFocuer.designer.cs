namespace AutoFocusSystem
{
    partial class FormFocuer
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
            this.AutoFocusButton = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.ppgt_param = new System.Windows.Forms.PropertyGrid();
            this.button_Model = new System.Windows.Forms.Button();
            this.hWindow_Final1 = new ViewWindow.HWindow_Final();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btn_preFocus = new System.Windows.Forms.Button();
            this.btn_ContinueDetect = new System.Windows.Forms.Button();
            this.btn_SnapDetect = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tbp_lightControl = new System.Windows.Forms.TabPage();
            this.tbp_cardMove = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // AutoFocusButton
            // 
            this.AutoFocusButton.Location = new System.Drawing.Point(4, 799);
            this.AutoFocusButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.AutoFocusButton.Name = "AutoFocusButton";
            this.AutoFocusButton.Size = new System.Drawing.Size(185, 52);
            this.AutoFocusButton.TabIndex = 23;
            this.AutoFocusButton.Text = "对焦测试";
            this.AutoFocusButton.UseVisualStyleBackColor = true;
            this.AutoFocusButton.Click += new System.EventHandler(this.AutoFocusButton_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // ppgt_param
            // 
            this.ppgt_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_param.Location = new System.Drawing.Point(0, 0);
            this.ppgt_param.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ppgt_param.Name = "ppgt_param";
            this.ppgt_param.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.ppgt_param.Size = new System.Drawing.Size(483, 937);
            this.ppgt_param.TabIndex = 37;
            // 
            // button_Model
            // 
            this.button_Model.Location = new System.Drawing.Point(4, 135);
            this.button_Model.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_Model.Name = "button_Model";
            this.button_Model.Size = new System.Drawing.Size(185, 52);
            this.button_Model.TabIndex = 38;
            this.button_Model.Text = "模板设置";
            this.button_Model.UseVisualStyleBackColor = true;
            this.button_Model.Click += new System.EventHandler(this.button_Model_Click);
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final1.IsbarVisible = true;
            this.hWindow_Final1.Location = new System.Drawing.Point(0, 0);
            this.hWindow_Final1.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(1415, 966);
            this.hWindow_Final1.TabIndex = 39;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.hWindow_Final1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.btn_preFocus);
            this.splitContainer1.Panel2.Controls.Add(this.btn_ContinueDetect);
            this.splitContainer1.Panel2.Controls.Add(this.btn_SnapDetect);
            this.splitContainer1.Panel2.Controls.Add(this.btn_save);
            this.splitContainer1.Panel2.Controls.Add(this.AutoFocusButton);
            this.splitContainer1.Panel2.Controls.Add(this.button_Model);
            this.splitContainer1.Size = new System.Drawing.Size(1629, 966);
            this.splitContainer1.SplitterDistance = 1415;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 40;
            // 
            // btn_preFocus
            // 
            this.btn_preFocus.Location = new System.Drawing.Point(4, 724);
            this.btn_preFocus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_preFocus.Name = "btn_preFocus";
            this.btn_preFocus.Size = new System.Drawing.Size(185, 52);
            this.btn_preFocus.TabIndex = 43;
            this.btn_preFocus.Text = "预对焦";
            this.btn_preFocus.UseVisualStyleBackColor = true;
            this.btn_preFocus.Click += new System.EventHandler(this.btn_preFocus_Click);
            // 
            // btn_ContinueDetect
            // 
            this.btn_ContinueDetect.Location = new System.Drawing.Point(4, 15);
            this.btn_ContinueDetect.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_ContinueDetect.Name = "btn_ContinueDetect";
            this.btn_ContinueDetect.Size = new System.Drawing.Size(185, 52);
            this.btn_ContinueDetect.TabIndex = 42;
            this.btn_ContinueDetect.Text = "连续取图";
            this.btn_ContinueDetect.UseVisualStyleBackColor = true;
            this.btn_ContinueDetect.Click += new System.EventHandler(this.btn_ContinueDetect_Click);
            // 
            // btn_SnapDetect
            // 
            this.btn_SnapDetect.Location = new System.Drawing.Point(4, 75);
            this.btn_SnapDetect.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_SnapDetect.Name = "btn_SnapDetect";
            this.btn_SnapDetect.Size = new System.Drawing.Size(185, 52);
            this.btn_SnapDetect.TabIndex = 41;
            this.btn_SnapDetect.Text = "单次取图";
            this.btn_SnapDetect.UseVisualStyleBackColor = true;
            this.btn_SnapDetect.Click += new System.EventHandler(this.btn_SnapDetect_Click);
            // 
            // btn_save
            // 
            this.btn_save.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_save.Location = new System.Drawing.Point(0, 910);
            this.btn_save.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(209, 56);
            this.btn_save.TabIndex = 39;
            this.btn_save.Text = "保存参数";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.splitContainer1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.tabControl1);
            this.splitContainer2.Size = new System.Drawing.Size(2125, 966);
            this.splitContainer2.SplitterDistance = 1629;
            this.splitContainer2.SplitterWidth = 5;
            this.splitContainer2.TabIndex = 41;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tbp_lightControl);
            this.tabControl1.Controls.Add(this.tbp_cardMove);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(491, 966);
            this.tabControl1.TabIndex = 0;
            // 
            // tbp_lightControl
            // 
            this.tbp_lightControl.Location = new System.Drawing.Point(4, 25);
            this.tbp_lightControl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbp_lightControl.Name = "tbp_lightControl";
            this.tbp_lightControl.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbp_lightControl.Size = new System.Drawing.Size(483, 937);
            this.tbp_lightControl.TabIndex = 0;
            this.tbp_lightControl.Text = "光源控制";
            this.tbp_lightControl.UseVisualStyleBackColor = true;
            // 
            // tbp_cardMove
            // 
            this.tbp_cardMove.Location = new System.Drawing.Point(4, 25);
            this.tbp_cardMove.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbp_cardMove.Name = "tbp_cardMove";
            this.tbp_cardMove.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbp_cardMove.Size = new System.Drawing.Size(483, 937);
            this.tbp_cardMove.TabIndex = 1;
            this.tbp_cardMove.Text = "轴控制";
            this.tbp_cardMove.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.ppgt_param);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(483, 937);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "参数";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // FormAutoFocusPlat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2125, 966);
            this.Controls.Add(this.splitContainer2);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormAutoFocusPlat";
            this.Text = "FormAutoFocus";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormAutoFocusPlat_FormClosed);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button AutoFocusButton;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.PropertyGrid ppgt_param;
        private System.Windows.Forms.Button button_Model;
        private ViewWindow.HWindow_Final hWindow_Final1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tbp_lightControl;
        private System.Windows.Forms.TabPage tbp_cardMove;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btn_SnapDetect;
        private System.Windows.Forms.Button btn_ContinueDetect;
        private System.Windows.Forms.Button btn_preFocus;
    }
}