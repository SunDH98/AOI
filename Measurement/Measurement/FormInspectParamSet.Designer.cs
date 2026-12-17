namespace Measurement
{
    partial class FormInspectParamSet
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_paramSet = new System.Windows.Forms.Button();
            this.tbc_InspectRegion = new System.Windows.Forms.TabControl();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 83.25667F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.74333F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.tbc_InspectRegion, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1205, 713);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_paramSet);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(1006, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(196, 707);
            this.panel1.TabIndex = 0;
            // 
            // btn_paramSet
            // 
            this.btn_paramSet.Location = new System.Drawing.Point(3, 309);
            this.btn_paramSet.Name = "btn_paramSet";
            this.btn_paramSet.Size = new System.Drawing.Size(170, 55);
            this.btn_paramSet.TabIndex = 4;
            this.btn_paramSet.Text = "存储";
            this.btn_paramSet.UseVisualStyleBackColor = true;
            this.btn_paramSet.Click += new System.EventHandler(this.btn_paramSet_Click);
            // 
            // tbc_InspectRegion
            // 
            this.tbc_InspectRegion.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.tbc_InspectRegion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_InspectRegion.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tbc_InspectRegion.ItemSize = new System.Drawing.Size(18, 0);
            this.tbc_InspectRegion.Location = new System.Drawing.Point(3, 3);
            this.tbc_InspectRegion.Multiline = true;
            this.tbc_InspectRegion.Name = "tbc_InspectRegion";
            this.tbc_InspectRegion.SelectedIndex = 0;
            this.tbc_InspectRegion.Size = new System.Drawing.Size(997, 707);
            this.tbc_InspectRegion.TabIndex = 1;
            this.tbc_InspectRegion.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tbc_InspectRegion_DrawItem);
            // 
            // FormInspectParamSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1205, 713);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormInspectParamSet";
            this.Text = "FormInspectParamSet";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormInspectParamSet_FormClosing);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_paramSet;
        private System.Windows.Forms.TabControl tbc_InspectRegion;
    }
}