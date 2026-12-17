namespace RecipeLibrary
{
    partial class FormRecipeModelParam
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
            this.btn_del = new System.Windows.Forms.Button();
            this.txt_name = new System.Windows.Forms.TextBox();
            this.btn_add = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbx_paramModel = new System.Windows.Forms.ListBox();
            this.txt_curModelName = new System.Windows.Forms.TextBox();
            this.tbc_recipeParam = new System.Windows.Forms.TabControl();
            this.tbp_reportManager = new System.Windows.Forms.TabPage();
            this.tbp_waferParam = new System.Windows.Forms.TabPage();
            this.cbx_copy = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tbc_recipeParam.SuspendLayout();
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
            this.splitContainer1.Panel1.Controls.Add(this.cbx_copy);
            this.splitContainer1.Panel1.Controls.Add(this.btn_save);
            this.splitContainer1.Panel1.Controls.Add(this.btn_del);
            this.splitContainer1.Panel1.Controls.Add(this.txt_name);
            this.splitContainer1.Panel1.Controls.Add(this.btn_add);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tbc_recipeParam);
            this.splitContainer1.Size = new System.Drawing.Size(1689, 1021);
            this.splitContainer1.SplitterDistance = 217;
            this.splitContainer1.TabIndex = 0;
            // 
            // btn_save
            // 
            this.btn_save.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_save.Location = new System.Drawing.Point(0, 965);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(217, 56);
            this.btn_save.TabIndex = 4;
            this.btn_save.Text = "保存";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_del
            // 
            this.btn_del.Location = new System.Drawing.Point(4, 344);
            this.btn_del.Name = "btn_del";
            this.btn_del.Size = new System.Drawing.Size(208, 31);
            this.btn_del.TabIndex = 3;
            this.btn_del.Text = "删除";
            this.btn_del.UseVisualStyleBackColor = true;
            this.btn_del.Click += new System.EventHandler(this.btn_del_Click);
            // 
            // txt_name
            // 
            this.txt_name.Font = new System.Drawing.Font("宋体", 12F);
            this.txt_name.Location = new System.Drawing.Point(64, 308);
            this.txt_name.Name = "txt_name";
            this.txt_name.Size = new System.Drawing.Size(94, 26);
            this.txt_name.TabIndex = 2;
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(4, 303);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(58, 35);
            this.btn_add.TabIndex = 1;
            this.btn_add.Text = "添加";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbx_paramModel);
            this.groupBox1.Controls.Add(this.txt_curModelName);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(217, 302);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "模板列表";
            // 
            // lbx_paramModel
            // 
            this.lbx_paramModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_paramModel.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.lbx_paramModel.FormattingEnabled = true;
            this.lbx_paramModel.ItemHeight = 20;
            this.lbx_paramModel.Location = new System.Drawing.Point(3, 47);
            this.lbx_paramModel.Name = "lbx_paramModel";
            this.lbx_paramModel.Size = new System.Drawing.Size(211, 252);
            this.lbx_paramModel.TabIndex = 2;
            this.lbx_paramModel.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lbx_paramModel_DrawItem);
            this.lbx_paramModel.DoubleClick += new System.EventHandler(this.lbx_paramModel_DoubleClick);
            // 
            // txt_curModelName
            // 
            this.txt_curModelName.Dock = System.Windows.Forms.DockStyle.Top;
            this.txt_curModelName.Font = new System.Drawing.Font("宋体", 15F);
            this.txt_curModelName.Location = new System.Drawing.Point(3, 17);
            this.txt_curModelName.Name = "txt_curModelName";
            this.txt_curModelName.Size = new System.Drawing.Size(211, 30);
            this.txt_curModelName.TabIndex = 1;
            // 
            // tbc_recipeParam
            // 
            this.tbc_recipeParam.Controls.Add(this.tbp_reportManager);
            this.tbc_recipeParam.Controls.Add(this.tbp_waferParam);
            this.tbc_recipeParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_recipeParam.Location = new System.Drawing.Point(0, 0);
            this.tbc_recipeParam.Margin = new System.Windows.Forms.Padding(2);
            this.tbc_recipeParam.Name = "tbc_recipeParam";
            this.tbc_recipeParam.SelectedIndex = 0;
            this.tbc_recipeParam.Size = new System.Drawing.Size(1468, 1021);
            this.tbc_recipeParam.TabIndex = 2;
            // 
            // tbp_reportManager
            // 
            this.tbp_reportManager.Location = new System.Drawing.Point(4, 22);
            this.tbp_reportManager.Margin = new System.Windows.Forms.Padding(2);
            this.tbp_reportManager.Name = "tbp_reportManager";
            this.tbp_reportManager.Size = new System.Drawing.Size(1460, 995);
            this.tbp_reportManager.TabIndex = 0;
            this.tbp_reportManager.Text = "报表自定义";
            this.tbp_reportManager.UseVisualStyleBackColor = true;
            // 
            // tbp_waferParam
            // 
            this.tbp_waferParam.Location = new System.Drawing.Point(4, 22);
            this.tbp_waferParam.Margin = new System.Windows.Forms.Padding(2);
            this.tbp_waferParam.Name = "tbp_waferParam";
            this.tbp_waferParam.Size = new System.Drawing.Size(1460, 995);
            this.tbp_waferParam.TabIndex = 2;
            this.tbp_waferParam.Text = "其他参数";
            this.tbp_waferParam.UseVisualStyleBackColor = true;
            // 
            // cbx_copy
            // 
            this.cbx_copy.AutoSize = true;
            this.cbx_copy.Location = new System.Drawing.Point(164, 314);
            this.cbx_copy.Name = "cbx_copy";
            this.cbx_copy.Size = new System.Drawing.Size(48, 16);
            this.cbx_copy.TabIndex = 5;
            this.cbx_copy.Text = "复制";
            this.cbx_copy.UseVisualStyleBackColor = true;
            // 
            // FormRecipeModelParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1689, 1021);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormRecipeModelParam";
            this.Text = "FormRecipeModelParam";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormRecipeModelParam_FormClosing);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tbc_recipeParam.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btn_del;
        private System.Windows.Forms.TextBox txt_name;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox lbx_paramModel;
        private System.Windows.Forms.TextBox txt_curModelName;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.TabControl tbc_recipeParam;
        private System.Windows.Forms.TabPage tbp_reportManager;
        private System.Windows.Forms.TabPage tbp_waferParam;
        private System.Windows.Forms.CheckBox cbx_copy;
    }
}