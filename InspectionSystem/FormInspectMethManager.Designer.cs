
namespace InspectionSystem
{
    partial class FormInspectMethManager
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
            this.参数配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tssl_saveConfig = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.btn_loadModel = new System.Windows.Forms.Button();
            this.btn_outModel = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tv_platConfig = new System.Windows.Forms.TreeView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btn_update = new System.Windows.Forms.Button();
            this.btn_updateMeth = new System.Windows.Forms.Button();
            this.ckb_methIn = new System.Windows.Forms.CheckBox();
            this.trev_methPriority = new System.Windows.Forms.TreeView();
            this.tbp_methForm = new System.Windows.Forms.TabPage();
            this.menuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.参数配置ToolStripMenuItem,
            this.tssl_saveConfig});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(869, 35);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 参数配置ToolStripMenuItem
            // 
            this.参数配置ToolStripMenuItem.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.参数配置ToolStripMenuItem.Name = "参数配置ToolStripMenuItem";
            this.参数配置ToolStripMenuItem.Size = new System.Drawing.Size(146, 31);
            this.参数配置ToolStripMenuItem.Text = "细节参数配置";
            this.参数配置ToolStripMenuItem.Click += new System.EventHandler(this.参数配置ToolStripMenuItem_Click);
            // 
            // tssl_saveConfig
            // 
            this.tssl_saveConfig.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.tssl_saveConfig.Name = "tssl_saveConfig";
            this.tssl_saveConfig.Size = new System.Drawing.Size(106, 31);
            this.tssl_saveConfig.Text = "保存配置";
            this.tssl_saveConfig.Click += new System.EventHandler(this.tssl_saveConfig_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tbp_methForm);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 35);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(869, 930);
            this.tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.splitContainer2);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage1.Size = new System.Drawing.Size(861, 901);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "区域检测项";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(4, 4);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.btn_loadModel);
            this.splitContainer2.Panel1.Controls.Add(this.btn_outModel);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.groupBox2);
            this.splitContainer2.Size = new System.Drawing.Size(853, 893);
            this.splitContainer2.SplitterDistance = 48;
            this.splitContainer2.SplitterWidth = 5;
            this.splitContainer2.TabIndex = 5;
            // 
            // btn_loadModel
            // 
            this.btn_loadModel.Location = new System.Drawing.Point(165, 14);
            this.btn_loadModel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_loadModel.Name = "btn_loadModel";
            this.btn_loadModel.Size = new System.Drawing.Size(132, 29);
            this.btn_loadModel.TabIndex = 1;
            this.btn_loadModel.Text = "配置模板导入";
            this.btn_loadModel.UseVisualStyleBackColor = true;
            this.btn_loadModel.Click += new System.EventHandler(this.btn_loadModel_Click);
            // 
            // btn_outModel
            // 
            this.btn_outModel.Location = new System.Drawing.Point(12, 14);
            this.btn_outModel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_outModel.Name = "btn_outModel";
            this.btn_outModel.Size = new System.Drawing.Size(132, 29);
            this.btn_outModel.TabIndex = 0;
            this.btn_outModel.Text = "配置模板导出";
            this.btn_outModel.UseVisualStyleBackColor = true;
            this.btn_outModel.Click += new System.EventHandler(this.btn_outModel_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel1);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox2.Size = new System.Drawing.Size(853, 840);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "各区域检测项";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.47393F));
            this.tableLayoutPanel1.Controls.Add(this.tv_platConfig, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 20);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 808F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(847, 818);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // tv_platConfig
            // 
            this.tv_platConfig.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tv_platConfig.Location = new System.Drawing.Point(4, 4);
            this.tv_platConfig.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tv_platConfig.Name = "tv_platConfig";
            this.tv_platConfig.Size = new System.Drawing.Size(839, 810);
            this.tv_platConfig.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.splitContainer1);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabPage2.Size = new System.Drawing.Size(861, 901);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "优先级操作";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(4, 4);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.btn_update);
            this.splitContainer1.Panel1.Controls.Add(this.btn_updateMeth);
            this.splitContainer1.Panel1.Controls.Add(this.ckb_methIn);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.trev_methPriority);
            this.splitContainer1.Size = new System.Drawing.Size(853, 893);
            this.splitContainer1.SplitterDistance = 33;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 1;
            // 
            // btn_update
            // 
            this.btn_update.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_update.Location = new System.Drawing.Point(0, 0);
            this.btn_update.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(131, 33);
            this.btn_update.TabIndex = 2;
            this.btn_update.Text = "刷新优先级显示";
            this.btn_update.UseVisualStyleBackColor = true;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // btn_updateMeth
            // 
            this.btn_updateMeth.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_updateMeth.Location = new System.Drawing.Point(722, 0);
            this.btn_updateMeth.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_updateMeth.Name = "btn_updateMeth";
            this.btn_updateMeth.Size = new System.Drawing.Size(131, 33);
            this.btn_updateMeth.TabIndex = 1;
            this.btn_updateMeth.Text = "优先级方法更新";
            this.btn_updateMeth.UseVisualStyleBackColor = true;
            this.btn_updateMeth.Click += new System.EventHandler(this.btn_updateMeth_Click);
            // 
            // ckb_methIn
            // 
            this.ckb_methIn.AutoSize = true;
            this.ckb_methIn.Location = new System.Drawing.Point(616, 11);
            this.ckb_methIn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ckb_methIn.Name = "ckb_methIn";
            this.ckb_methIn.Size = new System.Drawing.Size(89, 19);
            this.ckb_methIn.TabIndex = 0;
            this.ckb_methIn.Text = "方法内嵌";
            this.ckb_methIn.UseVisualStyleBackColor = true;
            // 
            // trev_methPriority
            // 
            this.trev_methPriority.BackColor = System.Drawing.SystemColors.Info;
            this.trev_methPriority.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trev_methPriority.Font = new System.Drawing.Font("宋体", 12F);
            this.trev_methPriority.Location = new System.Drawing.Point(0, 0);
            this.trev_methPriority.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.trev_methPriority.Name = "trev_methPriority";
            this.trev_methPriority.Size = new System.Drawing.Size(853, 855);
            this.trev_methPriority.TabIndex = 0;
            // 
            // tbp_methForm
            // 
            this.tbp_methForm.Location = new System.Drawing.Point(4, 25);
            this.tbp_methForm.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbp_methForm.Name = "tbp_methForm";
            this.tbp_methForm.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbp_methForm.Size = new System.Drawing.Size(861, 900);
            this.tbp_methForm.TabIndex = 2;
            this.tbp_methForm.Text = "方法Bin";
            this.tbp_methForm.UseVisualStyleBackColor = true;
            // 
            // FormInspectMethManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(869, 965);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormInspectMethManager";
            this.Text = "FormInspectMethManager";
            this.Load += new System.EventHandler(this.FormInspectMethManager_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tssl_saveConfig;
        private System.Windows.Forms.ToolStripMenuItem 参数配置ToolStripMenuItem;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TreeView trev_methPriority;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.CheckBox ckb_methIn;
        private System.Windows.Forms.Button btn_updateMeth;
        private System.Windows.Forms.TabPage tbp_methForm;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Button btn_loadModel;
        private System.Windows.Forms.Button btn_outModel;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.TreeView tv_platConfig;
    }
}