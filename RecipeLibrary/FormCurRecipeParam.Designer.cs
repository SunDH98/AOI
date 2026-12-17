
namespace RecipeLibrary
{
    partial class FormCurRecipeParam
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
            this.tbc_recipeParam = new System.Windows.Forms.TabControl();
            this.tbp_lightControlParam = new System.Windows.Forms.TabPage();
            this.tbp_waferParam = new System.Windows.Forms.TabPage();
            this.pptg_waferParam = new System.Windows.Forms.PropertyGrid();
            this.tbp_reportYeildControl = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbx_recipeCombineParamFollow = new System.Windows.Forms.CheckBox();
            this.tbc_reportYeildControl = new System.Windows.Forms.TabControl();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_updateReportYeild = new System.Windows.Forms.Button();
            this.cbx_yeildControlFollowRecipe = new System.Windows.Forms.CheckBox();
            this.ppgt_recipeCombineParam = new System.Windows.Forms.PropertyGrid();
            this.tbp_chipExpand = new System.Windows.Forms.TabPage();
            this.tbp_combineCheck = new System.Windows.Forms.TabPage();
            this.tbp_upload = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cbx_uploadFileFollowRecipe = new System.Windows.Forms.CheckBox();
            this.cbx_uploadNGImageFollowRecipe = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.ppgt_uploadCol = new System.Windows.Forms.PropertyGrid();
            this.pnl_recipeManagerForm = new System.Windows.Forms.Panel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.模板类参数配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1.SuspendLayout();
            this.tbc_recipeParam.SuspendLayout();
            this.tbp_waferParam.SuspendLayout();
            this.tbp_reportYeildControl.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tbp_upload.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.26703F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 76.73297F));
            this.tableLayoutPanel1.Controls.Add(this.tbc_recipeParam, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.pnl_recipeManagerForm, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 28);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(2034, 1100);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tbc_recipeParam
            // 
            this.tbc_recipeParam.Controls.Add(this.tbp_lightControlParam);
            this.tbc_recipeParam.Controls.Add(this.tbp_waferParam);
            this.tbc_recipeParam.Controls.Add(this.tbp_reportYeildControl);
            this.tbc_recipeParam.Controls.Add(this.tbp_chipExpand);
            this.tbc_recipeParam.Controls.Add(this.tbp_combineCheck);
            this.tbc_recipeParam.Controls.Add(this.tbp_upload);
            this.tbc_recipeParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_recipeParam.Location = new System.Drawing.Point(476, 2);
            this.tbc_recipeParam.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbc_recipeParam.Name = "tbc_recipeParam";
            this.tbc_recipeParam.SelectedIndex = 0;
            this.tbc_recipeParam.Size = new System.Drawing.Size(1555, 1096);
            this.tbc_recipeParam.TabIndex = 1;
            // 
            // tbp_lightControlParam
            // 
            this.tbp_lightControlParam.Location = new System.Drawing.Point(4, 25);
            this.tbp_lightControlParam.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbp_lightControlParam.Name = "tbp_lightControlParam";
            this.tbp_lightControlParam.Size = new System.Drawing.Size(1547, 1067);
            this.tbp_lightControlParam.TabIndex = 1;
            this.tbp_lightControlParam.Text = "光控参数";
            this.tbp_lightControlParam.UseVisualStyleBackColor = true;
            // 
            // tbp_waferParam
            // 
            this.tbp_waferParam.Controls.Add(this.pptg_waferParam);
            this.tbp_waferParam.Location = new System.Drawing.Point(4, 25);
            this.tbp_waferParam.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbp_waferParam.Name = "tbp_waferParam";
            this.tbp_waferParam.Size = new System.Drawing.Size(1547, 1065);
            this.tbp_waferParam.TabIndex = 2;
            this.tbp_waferParam.Text = "晶圆参数";
            this.tbp_waferParam.UseVisualStyleBackColor = true;
            // 
            // pptg_waferParam
            // 
            this.pptg_waferParam.Dock = System.Windows.Forms.DockStyle.Left;
            this.pptg_waferParam.Location = new System.Drawing.Point(0, 0);
            this.pptg_waferParam.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pptg_waferParam.Name = "pptg_waferParam";
            this.pptg_waferParam.Size = new System.Drawing.Size(307, 1065);
            this.pptg_waferParam.TabIndex = 0;
            // 
            // tbp_reportYeildControl
            // 
            this.tbp_reportYeildControl.Controls.Add(this.tableLayoutPanel4);
            this.tbp_reportYeildControl.Location = new System.Drawing.Point(4, 25);
            this.tbp_reportYeildControl.Margin = new System.Windows.Forms.Padding(4);
            this.tbp_reportYeildControl.Name = "tbp_reportYeildControl";
            this.tbp_reportYeildControl.Padding = new System.Windows.Forms.Padding(4);
            this.tbp_reportYeildControl.Size = new System.Drawing.Size(1547, 1067);
            this.tbp_reportYeildControl.TabIndex = 3;
            this.tbp_reportYeildControl.Text = "报表卡控";
            this.tbp_reportYeildControl.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46.65367F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 53.34633F));
            this.tableLayoutPanel4.Controls.Add(this.groupBox2, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.tbc_reportYeildControl, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.ppgt_recipeCombineParam, 1, 1);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(4, 4);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(1539, 1059);
            this.tableLayoutPanel4.TabIndex = 1;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cbx_recipeCombineParamFollow);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(721, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(815, 69);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "合档公共参数设置";
            // 
            // cbx_recipeCombineParamFollow
            // 
            this.cbx_recipeCombineParamFollow.AutoSize = true;
            this.cbx_recipeCombineParamFollow.Location = new System.Drawing.Point(9, 25);
            this.cbx_recipeCombineParamFollow.Margin = new System.Windows.Forms.Padding(4);
            this.cbx_recipeCombineParamFollow.Name = "cbx_recipeCombineParamFollow";
            this.cbx_recipeCombineParamFollow.Size = new System.Drawing.Size(149, 19);
            this.cbx_recipeCombineParamFollow.TabIndex = 0;
            this.cbx_recipeCombineParamFollow.Text = "启用跟随配方设置";
            this.cbx_recipeCombineParamFollow.UseVisualStyleBackColor = true;
            this.cbx_recipeCombineParamFollow.CheckedChanged += new System.EventHandler(this.cbx_recipeCombineParamFollow_CheckedChanged);
            // 
            // tbc_reportYeildControl
            // 
            this.tbc_reportYeildControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_reportYeildControl.Location = new System.Drawing.Point(4, 79);
            this.tbc_reportYeildControl.Margin = new System.Windows.Forms.Padding(4);
            this.tbc_reportYeildControl.Name = "tbc_reportYeildControl";
            this.tbc_reportYeildControl.SelectedIndex = 0;
            this.tbc_reportYeildControl.Size = new System.Drawing.Size(710, 976);
            this.tbc_reportYeildControl.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_updateReportYeild);
            this.groupBox1.Controls.Add(this.cbx_yeildControlFollowRecipe);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(712, 69);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "良率卡控";
            // 
            // btn_updateReportYeild
            // 
            this.btn_updateReportYeild.Location = new System.Drawing.Point(166, 12);
            this.btn_updateReportYeild.Margin = new System.Windows.Forms.Padding(4);
            this.btn_updateReportYeild.Name = "btn_updateReportYeild";
            this.btn_updateReportYeild.Size = new System.Drawing.Size(197, 42);
            this.btn_updateReportYeild.TabIndex = 1;
            this.btn_updateReportYeild.Text = "同步配方模板报表数据";
            this.btn_updateReportYeild.UseVisualStyleBackColor = true;
            this.btn_updateReportYeild.Click += new System.EventHandler(this.btn_updateReportYeild_Click);
            // 
            // cbx_yeildControlFollowRecipe
            // 
            this.cbx_yeildControlFollowRecipe.AutoSize = true;
            this.cbx_yeildControlFollowRecipe.Location = new System.Drawing.Point(9, 25);
            this.cbx_yeildControlFollowRecipe.Margin = new System.Windows.Forms.Padding(4);
            this.cbx_yeildControlFollowRecipe.Name = "cbx_yeildControlFollowRecipe";
            this.cbx_yeildControlFollowRecipe.Size = new System.Drawing.Size(149, 19);
            this.cbx_yeildControlFollowRecipe.TabIndex = 0;
            this.cbx_yeildControlFollowRecipe.Text = "良率卡控跟随配方";
            this.cbx_yeildControlFollowRecipe.UseVisualStyleBackColor = true;
            this.cbx_yeildControlFollowRecipe.CheckedChanged += new System.EventHandler(this.cbx_yeildControlFollowRecipe_CheckedChanged);
            // 
            // ppgt_recipeCombineParam
            // 
            this.ppgt_recipeCombineParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_recipeCombineParam.Location = new System.Drawing.Point(721, 78);
            this.ppgt_recipeCombineParam.Name = "ppgt_recipeCombineParam";
            this.ppgt_recipeCombineParam.Size = new System.Drawing.Size(815, 978);
            this.ppgt_recipeCombineParam.TabIndex = 2;
            // 
            // tbp_chipExpand
            // 
            this.tbp_chipExpand.Location = new System.Drawing.Point(4, 25);
            this.tbp_chipExpand.Margin = new System.Windows.Forms.Padding(4);
            this.tbp_chipExpand.Name = "tbp_chipExpand";
            this.tbp_chipExpand.Size = new System.Drawing.Size(1547, 1065);
            this.tbp_chipExpand.TabIndex = 4;
            this.tbp_chipExpand.Text = "晶粒外扩参数";
            this.tbp_chipExpand.UseVisualStyleBackColor = true;
            // 
            // tbp_combineCheck
            // 
            this.tbp_combineCheck.Location = new System.Drawing.Point(4, 25);
            this.tbp_combineCheck.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbp_combineCheck.Name = "tbp_combineCheck";
            this.tbp_combineCheck.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tbp_combineCheck.Size = new System.Drawing.Size(1547, 1065);
            this.tbp_combineCheck.TabIndex = 5;
            this.tbp_combineCheck.Text = "合档自检参数";
            this.tbp_combineCheck.UseVisualStyleBackColor = true;
            // 
            // tbp_upload
            // 
            this.tbp_upload.Controls.Add(this.tableLayoutPanel2);
            this.tbp_upload.Location = new System.Drawing.Point(4, 25);
            this.tbp_upload.Margin = new System.Windows.Forms.Padding(4);
            this.tbp_upload.Name = "tbp_upload";
            this.tbp_upload.Padding = new System.Windows.Forms.Padding(4);
            this.tbp_upload.Size = new System.Drawing.Size(1547, 1065);
            this.tbp_upload.TabIndex = 6;
            this.tbp_upload.Text = "数据上传路径";
            this.tbp_upload.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.64888F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 83.35112F));
            this.tableLayoutPanel2.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(4, 4);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1539, 1057);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cbx_uploadFileFollowRecipe);
            this.panel1.Controls.Add(this.cbx_uploadNGImageFollowRecipe);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(248, 1049);
            this.panel1.TabIndex = 0;
            // 
            // cbx_uploadFileFollowRecipe
            // 
            this.cbx_uploadFileFollowRecipe.AutoSize = true;
            this.cbx_uploadFileFollowRecipe.Location = new System.Drawing.Point(4, 69);
            this.cbx_uploadFileFollowRecipe.Margin = new System.Windows.Forms.Padding(4);
            this.cbx_uploadFileFollowRecipe.Name = "cbx_uploadFileFollowRecipe";
            this.cbx_uploadFileFollowRecipe.Size = new System.Drawing.Size(179, 19);
            this.cbx_uploadFileFollowRecipe.TabIndex = 1;
            this.cbx_uploadFileFollowRecipe.Text = "文件上传设置跟随配方";
            this.cbx_uploadFileFollowRecipe.UseVisualStyleBackColor = true;
            this.cbx_uploadFileFollowRecipe.CheckedChanged += new System.EventHandler(this.cbx_uploadFileFollowRecipe_CheckedChanged);
            // 
            // cbx_uploadNGImageFollowRecipe
            // 
            this.cbx_uploadNGImageFollowRecipe.AutoSize = true;
            this.cbx_uploadNGImageFollowRecipe.Location = new System.Drawing.Point(4, 26);
            this.cbx_uploadNGImageFollowRecipe.Margin = new System.Windows.Forms.Padding(4);
            this.cbx_uploadNGImageFollowRecipe.Name = "cbx_uploadNGImageFollowRecipe";
            this.cbx_uploadNGImageFollowRecipe.Size = new System.Drawing.Size(180, 19);
            this.cbx_uploadNGImageFollowRecipe.TabIndex = 0;
            this.cbx_uploadNGImageFollowRecipe.Text = "NG图上传路径跟随配方";
            this.cbx_uploadNGImageFollowRecipe.UseVisualStyleBackColor = true;
            this.cbx_uploadNGImageFollowRecipe.CheckedChanged += new System.EventHandler(this.cbx_uploadNGImageFollowRecipe_CheckedChanged);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.ppgt_uploadCol, 0, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(260, 4);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(1275, 1049);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // ppgt_uploadCol
            // 
            this.ppgt_uploadCol.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_uploadCol.Location = new System.Drawing.Point(4, 4);
            this.ppgt_uploadCol.Margin = new System.Windows.Forms.Padding(4);
            this.ppgt_uploadCol.Name = "ppgt_uploadCol";
            this.ppgt_uploadCol.Size = new System.Drawing.Size(1267, 1041);
            this.ppgt_uploadCol.TabIndex = 0;
            // 
            // pnl_recipeManagerForm
            // 
            this.pnl_recipeManagerForm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_recipeManagerForm.Location = new System.Drawing.Point(3, 2);
            this.pnl_recipeManagerForm.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pnl_recipeManagerForm.Name = "pnl_recipeManagerForm";
            this.pnl_recipeManagerForm.Size = new System.Drawing.Size(467, 1096);
            this.pnl_recipeManagerForm.TabIndex = 2;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.模板类参数配置ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(2034, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 模板类参数配置ToolStripMenuItem
            // 
            this.模板类参数配置ToolStripMenuItem.Name = "模板类参数配置ToolStripMenuItem";
            this.模板类参数配置ToolStripMenuItem.Size = new System.Drawing.Size(128, 24);
            this.模板类参数配置ToolStripMenuItem.Text = "模板类参数配置";
            this.模板类参数配置ToolStripMenuItem.Click += new System.EventHandler(this.模板类参数配置ToolStripMenuItem_Click);
            // 
            // FormCurRecipeParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2034, 1128);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MinimizeBox = false;
            this.Name = "FormCurRecipeParam";
            this.Text = "FormCurRecipeParam";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tbc_recipeParam.ResumeLayout(false);
            this.tbp_waferParam.ResumeLayout(false);
            this.tbp_reportYeildControl.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tbp_upload.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TabControl tbc_recipeParam;
        private System.Windows.Forms.TabPage tbp_lightControlParam;
        private System.Windows.Forms.TabPage tbp_waferParam;
        private System.Windows.Forms.PropertyGrid pptg_waferParam;
        private System.Windows.Forms.Panel pnl_recipeManagerForm;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 模板类参数配置ToolStripMenuItem;
        private System.Windows.Forms.TabPage tbp_reportYeildControl;
        private System.Windows.Forms.CheckBox cbx_yeildControlFollowRecipe;
        private System.Windows.Forms.TabControl tbc_reportYeildControl;
        private System.Windows.Forms.Button btn_updateReportYeild;
        private System.Windows.Forms.TabPage tbp_chipExpand;
        private System.Windows.Forms.TabPage tbp_combineCheck;
        private System.Windows.Forms.TabPage tbp_upload;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox cbx_uploadFileFollowRecipe;
        private System.Windows.Forms.CheckBox cbx_uploadNGImageFollowRecipe;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.PropertyGrid ppgt_uploadCol;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox cbx_recipeCombineParamFollow;
        private System.Windows.Forms.PropertyGrid ppgt_recipeCombineParam;
    }
}