namespace InspectionSystem
{
    partial class FormModelMatchManager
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
            this.label1 = new System.Windows.Forms.Label();
            this.cbx_matchClassType = new System.Windows.Forms.ComboBox();
            this.btn_selectColor = new System.Windows.Forms.Button();
            this.Save_Button = new System.Windows.Forms.Button();
            this.btn_testModel = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.txt_matchName = new System.Windows.Forms.TextBox();
            this.btn_addSubMatch = new System.Windows.Forms.Button();
            this.lbx_MatchItems = new System.Windows.Forms.ListBox();
            this.gbx_matchParam = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_matchClassType);
            this.splitContainer1.Panel1.Controls.Add(this.btn_selectColor);
            this.splitContainer1.Panel1.Controls.Add(this.Save_Button);
            this.splitContainer1.Panel1.Controls.Add(this.btn_testModel);
            this.splitContainer1.Panel1.Controls.Add(this.btn_delete);
            this.splitContainer1.Panel1.Controls.Add(this.txt_matchName);
            this.splitContainer1.Panel1.Controls.Add(this.btn_addSubMatch);
            this.splitContainer1.Panel1.Controls.Add(this.lbx_MatchItems);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gbx_matchParam);
            this.splitContainer1.Size = new System.Drawing.Size(1443, 819);
            this.splitContainer1.SplitterDistance = 193;
            this.splitContainer1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(5, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 18;
            this.label1.Text = "定位类型:";
            // 
            // cbx_matchClassType
            // 
            this.cbx_matchClassType.FormattingEnabled = true;
            this.cbx_matchClassType.Location = new System.Drawing.Point(69, 9);
            this.cbx_matchClassType.Name = "cbx_matchClassType";
            this.cbx_matchClassType.Size = new System.Drawing.Size(107, 20);
            this.cbx_matchClassType.TabIndex = 17;
            // 
            // btn_selectColor
            // 
            this.btn_selectColor.Location = new System.Drawing.Point(7, 259);
            this.btn_selectColor.Name = "btn_selectColor";
            this.btn_selectColor.Size = new System.Drawing.Size(166, 23);
            this.btn_selectColor.TabIndex = 16;
            this.btn_selectColor.Text = "选择颜色";
            this.btn_selectColor.UseVisualStyleBackColor = true;
            this.btn_selectColor.Click += new System.EventHandler(this.btn_selectColor_Click);
            // 
            // Save_Button
            // 
            this.Save_Button.Location = new System.Drawing.Point(7, 749);
            this.Save_Button.Name = "Save_Button";
            this.Save_Button.Size = new System.Drawing.Size(166, 26);
            this.Save_Button.TabIndex = 15;
            this.Save_Button.Text = "保存";
            this.Save_Button.UseVisualStyleBackColor = true;
            this.Save_Button.Click += new System.EventHandler(this.Save_Button_Click);
            // 
            // btn_testModel
            // 
            this.btn_testModel.Location = new System.Drawing.Point(7, 781);
            this.btn_testModel.Name = "btn_testModel";
            this.btn_testModel.Size = new System.Drawing.Size(166, 26);
            this.btn_testModel.TabIndex = 14;
            this.btn_testModel.Text = "测试界面";
            this.btn_testModel.UseVisualStyleBackColor = true;
            this.btn_testModel.Click += new System.EventHandler(this.btn_testModel_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(7, 284);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(166, 23);
            this.btn_delete.TabIndex = 13;
            this.btn_delete.Text = "删除";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // txt_matchName
            // 
            this.txt_matchName.Location = new System.Drawing.Point(73, 234);
            this.txt_matchName.Name = "txt_matchName";
            this.txt_matchName.Size = new System.Drawing.Size(100, 21);
            this.txt_matchName.TabIndex = 12;
            // 
            // btn_addSubMatch
            // 
            this.btn_addSubMatch.Location = new System.Drawing.Point(7, 232);
            this.btn_addSubMatch.Name = "btn_addSubMatch";
            this.btn_addSubMatch.Size = new System.Drawing.Size(60, 23);
            this.btn_addSubMatch.TabIndex = 11;
            this.btn_addSubMatch.Text = "添加";
            this.btn_addSubMatch.UseVisualStyleBackColor = true;
            this.btn_addSubMatch.Click += new System.EventHandler(this.btn_addSubMatch_Click);
            // 
            // lbx_MatchItems
            // 
            this.lbx_MatchItems.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.lbx_MatchItems.FormattingEnabled = true;
            this.lbx_MatchItems.ItemHeight = 12;
            this.lbx_MatchItems.Location = new System.Drawing.Point(7, 50);
            this.lbx_MatchItems.Name = "lbx_MatchItems";
            this.lbx_MatchItems.Size = new System.Drawing.Size(170, 176);
            this.lbx_MatchItems.TabIndex = 9;
            this.lbx_MatchItems.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lbx_subMatch_DrawItem);
            this.lbx_MatchItems.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbx_subMatch_MouseDoubleClick);
            // 
            // gbx_matchParam
            // 
            this.gbx_matchParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_matchParam.Location = new System.Drawing.Point(0, 0);
            this.gbx_matchParam.Name = "gbx_matchParam";
            this.gbx_matchParam.Size = new System.Drawing.Size(1246, 819);
            this.gbx_matchParam.TabIndex = 0;
            this.gbx_matchParam.TabStop = false;
            this.gbx_matchParam.Text = "参数界面";
            // 
            // FormModelMatchManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1443, 819);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormModelMatchManager";
            this.Text = "FormModelMatchManager";
            this.Load += new System.EventHandler(this.FormModelMatchManager_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.TextBox txt_matchName;
        private System.Windows.Forms.Button btn_addSubMatch;
        private System.Windows.Forms.ListBox lbx_MatchItems;
        private System.Windows.Forms.Button btn_testModel;
        private System.Windows.Forms.Button Save_Button;
        private System.Windows.Forms.GroupBox gbx_matchParam;
        private System.Windows.Forms.Button btn_selectColor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbx_matchClassType;
    }
}