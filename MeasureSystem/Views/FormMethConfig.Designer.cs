namespace MeasureSystem.Views
{
    partial class FormMethConfig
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
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_delMeth = new System.Windows.Forms.Button();
            this.btn_addMeth = new System.Windows.Forms.Button();
            this.cbx_methType = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_methName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbx_meths = new System.Windows.Forms.ListBox();
            this.gbx_defectForm = new System.Windows.Forms.GroupBox();
            this.cbx_matchFollow = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.cbx_matchFollow);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.btn_save);
            this.splitContainer1.Panel1.Controls.Add(this.btn_delMeth);
            this.splitContainer1.Panel1.Controls.Add(this.btn_addMeth);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_methType);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.txt_methName);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.lbx_meths);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gbx_defectForm);
            this.splitContainer1.Size = new System.Drawing.Size(2247, 1439);
            this.splitContainer1.SplitterDistance = 305;
            this.splitContainer1.TabIndex = 0;
            // 
            // btn_save
            // 
            this.btn_save.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_save.Location = new System.Drawing.Point(0, 1376);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(305, 63);
            this.btn_save.TabIndex = 7;
            this.btn_save.Text = "保存设置";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_delMeth
            // 
            this.btn_delMeth.Location = new System.Drawing.Point(50, 579);
            this.btn_delMeth.Name = "btn_delMeth";
            this.btn_delMeth.Size = new System.Drawing.Size(199, 40);
            this.btn_delMeth.TabIndex = 6;
            this.btn_delMeth.Text = "删除方法";
            this.btn_delMeth.UseVisualStyleBackColor = true;
            this.btn_delMeth.Click += new System.EventHandler(this.btn_delMeth_Click);
            // 
            // btn_addMeth
            // 
            this.btn_addMeth.Location = new System.Drawing.Point(50, 533);
            this.btn_addMeth.Name = "btn_addMeth";
            this.btn_addMeth.Size = new System.Drawing.Size(199, 40);
            this.btn_addMeth.TabIndex = 5;
            this.btn_addMeth.Text = "添加方法";
            this.btn_addMeth.UseVisualStyleBackColor = true;
            this.btn_addMeth.Click += new System.EventHandler(this.btn_addMeth_Click);
            // 
            // cbx_methType
            // 
            this.cbx_methType.FormattingEnabled = true;
            this.cbx_methType.Location = new System.Drawing.Point(89, 488);
            this.cbx_methType.Name = "cbx_methType";
            this.cbx_methType.Size = new System.Drawing.Size(191, 23);
            this.cbx_methType.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 491);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "方法类型:";
            // 
            // txt_methName
            // 
            this.txt_methName.Location = new System.Drawing.Point(89, 443);
            this.txt_methName.Name = "txt_methName";
            this.txt_methName.Size = new System.Drawing.Size(191, 25);
            this.txt_methName.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 446);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "方法名:";
            // 
            // lbx_meths
            // 
            this.lbx_meths.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbx_meths.Font = new System.Drawing.Font("宋体", 12F);
            this.lbx_meths.FormattingEnabled = true;
            this.lbx_meths.ItemHeight = 20;
            this.lbx_meths.Location = new System.Drawing.Point(0, 0);
            this.lbx_meths.Name = "lbx_meths";
            this.lbx_meths.Size = new System.Drawing.Size(305, 424);
            this.lbx_meths.TabIndex = 0;
            this.lbx_meths.SelectedIndexChanged += new System.EventHandler(this.lbx_meths_SelectedIndexChanged);
            // 
            // gbx_defectForm
            // 
            this.gbx_defectForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_defectForm.Location = new System.Drawing.Point(0, 0);
            this.gbx_defectForm.Name = "gbx_defectForm";
            this.gbx_defectForm.Size = new System.Drawing.Size(1938, 1439);
            this.gbx_defectForm.TabIndex = 0;
            this.gbx_defectForm.TabStop = false;
            this.gbx_defectForm.Text = "瑕疵方法";
            // 
            // cbx_matchFollow
            // 
            this.cbx_matchFollow.FormattingEnabled = true;
            this.cbx_matchFollow.Location = new System.Drawing.Point(101, 1347);
            this.cbx_matchFollow.Name = "cbx_matchFollow";
            this.cbx_matchFollow.Size = new System.Drawing.Size(191, 23);
            this.cbx_matchFollow.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 1350);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 15);
            this.label3.TabIndex = 8;
            this.label3.Text = "定位项跟随:";
            // 
            // FormMethConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2247, 1439);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormMethConfig";
            this.Text = "FormMethConfig";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormMethConfig_FormClosed);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btn_delMeth;
        private System.Windows.Forms.Button btn_addMeth;
        private System.Windows.Forms.ComboBox cbx_methType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_methName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lbx_meths;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.GroupBox gbx_defectForm;
        private System.Windows.Forms.ComboBox cbx_matchFollow;
        private System.Windows.Forms.Label label3;
    }
}