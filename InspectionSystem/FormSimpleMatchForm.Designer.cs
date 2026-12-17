namespace InspectionSystem
{
    partial class FormSimpleMatchForm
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
            this.btn_configMatch = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cbx_matchClassType = new System.Windows.Forms.ComboBox();
            this.Save_Button = new System.Windows.Forms.Button();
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
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.btn_configMatch);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.cbx_matchClassType);
            this.splitContainer1.Panel1.Controls.Add(this.Save_Button);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gbx_matchParam);
            this.splitContainer1.Size = new System.Drawing.Size(2432, 1356);
            this.splitContainer1.SplitterDistance = 196;
            this.splitContainer1.SplitterWidth = 6;
            this.splitContainer1.TabIndex = 1;
            // 
            // btn_configMatch
            // 
            this.btn_configMatch.Location = new System.Drawing.Point(9, 90);
            this.btn_configMatch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_configMatch.Name = "btn_configMatch";
            this.btn_configMatch.Size = new System.Drawing.Size(174, 51);
            this.btn_configMatch.TabIndex = 21;
            this.btn_configMatch.Text = "配置定位";
            this.btn_configMatch.UseVisualStyleBackColor = true;
            this.btn_configMatch.Click += new System.EventHandler(this.btn_configMatch_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 18);
            this.label1.TabIndex = 20;
            this.label1.Text = "定位类型:";
            // 
            // cbx_matchClassType
            // 
            this.cbx_matchClassType.FormattingEnabled = true;
            this.cbx_matchClassType.Location = new System.Drawing.Point(9, 51);
            this.cbx_matchClassType.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbx_matchClassType.Name = "cbx_matchClassType";
            this.cbx_matchClassType.Size = new System.Drawing.Size(172, 26);
            this.cbx_matchClassType.TabIndex = 19;
            this.cbx_matchClassType.SelectedIndexChanged += new System.EventHandler(this.cbx_matchClassType_SelectedIndexChanged);
            // 
            // Save_Button
            // 
            this.Save_Button.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Save_Button.Location = new System.Drawing.Point(0, 1269);
            this.Save_Button.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Save_Button.Name = "Save_Button";
            this.Save_Button.Size = new System.Drawing.Size(196, 87);
            this.Save_Button.TabIndex = 15;
            this.Save_Button.Text = "保存";
            this.Save_Button.UseVisualStyleBackColor = true;
            this.Save_Button.Click += new System.EventHandler(this.Save_Button_Click);
            // 
            // gbx_matchParam
            // 
            this.gbx_matchParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_matchParam.Location = new System.Drawing.Point(0, 0);
            this.gbx_matchParam.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbx_matchParam.Name = "gbx_matchParam";
            this.gbx_matchParam.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbx_matchParam.Size = new System.Drawing.Size(2230, 1356);
            this.gbx_matchParam.TabIndex = 0;
            this.gbx_matchParam.TabStop = false;
            this.gbx_matchParam.Text = "参数界面";
            // 
            // FormSimpleMatchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2432, 1356);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormSimpleMatchForm";
            this.Text = "FormSimpleMatchForm";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Button Save_Button;
        private System.Windows.Forms.GroupBox gbx_matchParam;
        private System.Windows.Forms.Button btn_configMatch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbx_matchClassType;
    }
}