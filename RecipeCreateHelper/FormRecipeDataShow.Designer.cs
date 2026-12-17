namespace RecipeCreateHelper
{
    partial class FormRecipeDataShow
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tsmi_save = new System.Windows.Forms.ToolStripMenuItem();
            this.tbc_recipeParam = new System.Windows.Forms.TabControl();
            this.tbp_lightControlParam = new System.Windows.Forms.TabPage();
            this.tbp_waferParam = new System.Windows.Forms.TabPage();
            this.pptg_waferParam = new System.Windows.Forms.PropertyGrid();
            this.menuStrip1.SuspendLayout();
            this.tbc_recipeParam.SuspendLayout();
            this.tbp_waferParam.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmi_save});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(592, 29);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // tsmi_save
            // 
            this.tsmi_save.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F);
            this.tsmi_save.Name = "tsmi_save";
            this.tsmi_save.Size = new System.Drawing.Size(86, 25);
            this.tsmi_save.Text = "保存参数";
            this.tsmi_save.Click += new System.EventHandler(this.tsmi_save_Click);
            // 
            // tbc_recipeParam
            // 
            this.tbc_recipeParam.Controls.Add(this.tbp_lightControlParam);
            this.tbc_recipeParam.Controls.Add(this.tbp_waferParam);
            this.tbc_recipeParam.Location = new System.Drawing.Point(0, 35);
            this.tbc_recipeParam.Margin = new System.Windows.Forms.Padding(2);
            this.tbc_recipeParam.Name = "tbc_recipeParam";
            this.tbc_recipeParam.SelectedIndex = 0;
            this.tbc_recipeParam.Size = new System.Drawing.Size(592, 663);
            this.tbc_recipeParam.TabIndex = 4;
            // 
            // tbp_lightControlParam
            // 
            this.tbp_lightControlParam.Location = new System.Drawing.Point(4, 22);
            this.tbp_lightControlParam.Margin = new System.Windows.Forms.Padding(2);
            this.tbp_lightControlParam.Name = "tbp_lightControlParam";
            this.tbp_lightControlParam.Size = new System.Drawing.Size(584, 637);
            this.tbp_lightControlParam.TabIndex = 1;
            this.tbp_lightControlParam.Text = "光控参数";
            this.tbp_lightControlParam.UseVisualStyleBackColor = true;
            // 
            // tbp_waferParam
            // 
            this.tbp_waferParam.Controls.Add(this.pptg_waferParam);
            this.tbp_waferParam.Location = new System.Drawing.Point(4, 22);
            this.tbp_waferParam.Margin = new System.Windows.Forms.Padding(2);
            this.tbp_waferParam.Name = "tbp_waferParam";
            this.tbp_waferParam.Size = new System.Drawing.Size(584, 637);
            this.tbp_waferParam.TabIndex = 2;
            this.tbp_waferParam.Text = "晶圆参数";
            this.tbp_waferParam.UseVisualStyleBackColor = true;
            // 
            // pptg_waferParam
            // 
            this.pptg_waferParam.Dock = System.Windows.Forms.DockStyle.Left;
            this.pptg_waferParam.Location = new System.Drawing.Point(0, 0);
            this.pptg_waferParam.Margin = new System.Windows.Forms.Padding(2);
            this.pptg_waferParam.Name = "pptg_waferParam";
            this.pptg_waferParam.Size = new System.Drawing.Size(480, 637);
            this.pptg_waferParam.TabIndex = 0;
            // 
            // FormRecipeDataShow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 732);
            this.Controls.Add(this.tbc_recipeParam);
            this.Controls.Add(this.menuStrip1);
            this.Name = "FormRecipeDataShow";
            this.Text = "FormRecipeDataShow";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tbc_recipeParam.ResumeLayout(false);
            this.tbp_waferParam.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsmi_save;
        private System.Windows.Forms.TabControl tbc_recipeParam;
        private System.Windows.Forms.TabPage tbp_lightControlParam;
        private System.Windows.Forms.TabPage tbp_waferParam;
        private System.Windows.Forms.PropertyGrid pptg_waferParam;
    }
}