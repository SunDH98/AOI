namespace InspectionSystem
{
    partial class FormSetMatchSearchRegion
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
            this.btn_clearAffineRegion = new System.Windows.Forms.Button();
            this.btn_drawAffineRegion = new System.Windows.Forms.Button();
            this.hWindow_main = new ViewWindow.HWindow_Final();
            this.btn_SaveRegion = new System.Windows.Forms.Button();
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
            this.splitContainer1.Panel1.Controls.Add(this.btn_SaveRegion);
            this.splitContainer1.Panel1.Controls.Add(this.btn_clearAffineRegion);
            this.splitContainer1.Panel1.Controls.Add(this.btn_drawAffineRegion);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.hWindow_main);
            this.splitContainer1.Size = new System.Drawing.Size(1273, 763);
            this.splitContainer1.SplitterDistance = 96;
            this.splitContainer1.TabIndex = 0;
            // 
            // btn_clearAffineRegion
            // 
            this.btn_clearAffineRegion.Location = new System.Drawing.Point(12, 55);
            this.btn_clearAffineRegion.Name = "btn_clearAffineRegion";
            this.btn_clearAffineRegion.Size = new System.Drawing.Size(64, 27);
            this.btn_clearAffineRegion.TabIndex = 42;
            this.btn_clearAffineRegion.Text = "清除区域";
            this.btn_clearAffineRegion.UseVisualStyleBackColor = true;
            this.btn_clearAffineRegion.Click += new System.EventHandler(this.btn_clearAffineRegion_Click);
            // 
            // btn_drawAffineRegion
            // 
            this.btn_drawAffineRegion.Location = new System.Drawing.Point(12, 12);
            this.btn_drawAffineRegion.Name = "btn_drawAffineRegion";
            this.btn_drawAffineRegion.Size = new System.Drawing.Size(68, 27);
            this.btn_drawAffineRegion.TabIndex = 38;
            this.btn_drawAffineRegion.Text = "设置区域";
            this.btn_drawAffineRegion.UseVisualStyleBackColor = true;
            this.btn_drawAffineRegion.Click += new System.EventHandler(this.btn_drawAffineRegion_Click);
            // 
            // hWindow_main
            // 
            this.hWindow_main.AllowDrop = true;
            this.hWindow_main.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_main.IsbarVisible = true;
            this.hWindow_main.Location = new System.Drawing.Point(0, 0);
            this.hWindow_main.Name = "hWindow_main";
            this.hWindow_main.Size = new System.Drawing.Size(1173, 763);
            this.hWindow_main.TabIndex = 2;
            this.hWindow_main.DragDrop += new System.Windows.Forms.DragEventHandler(this.hWindow_main_DragDrop);
            this.hWindow_main.DragEnter += new System.Windows.Forms.DragEventHandler(this.hWindow_main_DragEnter);
            // 
            // btn_SaveRegion
            // 
            this.btn_SaveRegion.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_SaveRegion.Location = new System.Drawing.Point(0, 727);
            this.btn_SaveRegion.Name = "btn_SaveRegion";
            this.btn_SaveRegion.Size = new System.Drawing.Size(96, 36);
            this.btn_SaveRegion.TabIndex = 43;
            this.btn_SaveRegion.Text = "保存区域";
            this.btn_SaveRegion.UseVisualStyleBackColor = true;
            this.btn_SaveRegion.Click += new System.EventHandler(this.btn_SaveRegion_Click);
            // 
            // FormSetMatchSearchRegion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1273, 763);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormSetMatchSearchRegion";
            this.Text = "FormSetMatchSearchRegion";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.Button btn_drawAffineRegion;
        private System.Windows.Forms.Button btn_clearAffineRegion;
        private System.Windows.Forms.Button btn_SaveRegion;
    }
}