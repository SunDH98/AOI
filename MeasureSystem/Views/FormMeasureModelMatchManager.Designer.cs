namespace MeasureSystem.Views
{
    partial class FormMeasureModelMatchManager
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
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_matchClassType);
            this.splitContainer1.Panel1.Controls.Add(this.btn_selectColor);
            this.splitContainer1.Panel1.Controls.Add(this.Save_Button);
            this.splitContainer1.Panel1.Controls.Add(this.btn_delete);
            this.splitContainer1.Panel1.Controls.Add(this.txt_matchName);
            this.splitContainer1.Panel1.Controls.Add(this.btn_addSubMatch);
            this.splitContainer1.Panel1.Controls.Add(this.lbx_MatchItems);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gbx_matchParam);
            this.splitContainer1.Size = new System.Drawing.Size(2209, 1024);
            this.splitContainer1.SplitterDistance = 236;
            this.splitContainer1.SplitterWidth = 5;
            this.splitContainer1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 15);
            this.label1.TabIndex = 18;
            this.label1.Text = "定位类型:";
            // 
            // cbx_matchClassType
            // 
            this.cbx_matchClassType.FormattingEnabled = true;
            this.cbx_matchClassType.Location = new System.Drawing.Point(92, 11);
            this.cbx_matchClassType.Margin = new System.Windows.Forms.Padding(4);
            this.cbx_matchClassType.Name = "cbx_matchClassType";
            this.cbx_matchClassType.Size = new System.Drawing.Size(141, 23);
            this.cbx_matchClassType.TabIndex = 17;
            // 
            // btn_selectColor
            // 
            this.btn_selectColor.Location = new System.Drawing.Point(9, 324);
            this.btn_selectColor.Margin = new System.Windows.Forms.Padding(4);
            this.btn_selectColor.Name = "btn_selectColor";
            this.btn_selectColor.Size = new System.Drawing.Size(221, 29);
            this.btn_selectColor.TabIndex = 16;
            this.btn_selectColor.Text = "选择颜色";
            this.btn_selectColor.UseVisualStyleBackColor = true;
            this.btn_selectColor.Click += new System.EventHandler(this.btn_selectColor_Click);
            // 
            // Save_Button
            // 
            this.Save_Button.Location = new System.Drawing.Point(9, 936);
            this.Save_Button.Margin = new System.Windows.Forms.Padding(4);
            this.Save_Button.Name = "Save_Button";
            this.Save_Button.Size = new System.Drawing.Size(221, 32);
            this.Save_Button.TabIndex = 15;
            this.Save_Button.Text = "保存";
            this.Save_Button.UseVisualStyleBackColor = true;
            this.Save_Button.Click += new System.EventHandler(this.Save_Button_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(9, 355);
            this.btn_delete.Margin = new System.Windows.Forms.Padding(4);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(221, 29);
            this.btn_delete.TabIndex = 13;
            this.btn_delete.Text = "删除";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // txt_matchName
            // 
            this.txt_matchName.Location = new System.Drawing.Point(97, 292);
            this.txt_matchName.Margin = new System.Windows.Forms.Padding(4);
            this.txt_matchName.Name = "txt_matchName";
            this.txt_matchName.Size = new System.Drawing.Size(132, 25);
            this.txt_matchName.TabIndex = 12;
            // 
            // btn_addSubMatch
            // 
            this.btn_addSubMatch.Location = new System.Drawing.Point(9, 290);
            this.btn_addSubMatch.Margin = new System.Windows.Forms.Padding(4);
            this.btn_addSubMatch.Name = "btn_addSubMatch";
            this.btn_addSubMatch.Size = new System.Drawing.Size(80, 29);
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
            this.lbx_MatchItems.Location = new System.Drawing.Point(9, 62);
            this.lbx_MatchItems.Margin = new System.Windows.Forms.Padding(4);
            this.lbx_MatchItems.Name = "lbx_MatchItems";
            this.lbx_MatchItems.Size = new System.Drawing.Size(225, 219);
            this.lbx_MatchItems.TabIndex = 9;
            this.lbx_MatchItems.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lbx_subMatch_DrawItem);
            this.lbx_MatchItems.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lbx_subMatch_MouseDoubleClick);
            // 
            // gbx_matchParam
            // 
            this.gbx_matchParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_matchParam.Location = new System.Drawing.Point(0, 0);
            this.gbx_matchParam.Margin = new System.Windows.Forms.Padding(4);
            this.gbx_matchParam.Name = "gbx_matchParam";
            this.gbx_matchParam.Padding = new System.Windows.Forms.Padding(4);
            this.gbx_matchParam.Size = new System.Drawing.Size(1968, 1024);
            this.gbx_matchParam.TabIndex = 0;
            this.gbx_matchParam.TabStop = false;
            this.gbx_matchParam.Text = "参数界面";
            // 
            // FormMeasureModelMatchManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2209, 1024);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormMeasureModelMatchManager";
            this.Text = "FormModelMatchManager";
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
        private System.Windows.Forms.Button Save_Button;
        private System.Windows.Forms.GroupBox gbx_matchParam;
        private System.Windows.Forms.Button btn_selectColor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbx_matchClassType;
    }
}