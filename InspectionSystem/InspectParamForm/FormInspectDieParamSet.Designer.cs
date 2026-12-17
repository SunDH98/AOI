namespace InspectionSystem
{
    partial class FormInspectDieParamSet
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
            this.tbc_InspectRegion = new System.Windows.Forms.TabControl();
            this.SuspendLayout();
            // 
            // tbc_InspectRegion
            // 
            this.tbc_InspectRegion.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.tbc_InspectRegion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_InspectRegion.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tbc_InspectRegion.Location = new System.Drawing.Point(0, 0);
            this.tbc_InspectRegion.Margin = new System.Windows.Forms.Padding(2);
            this.tbc_InspectRegion.Multiline = true;
            this.tbc_InspectRegion.Name = "tbc_InspectRegion";
            this.tbc_InspectRegion.SelectedIndex = 0;
            this.tbc_InspectRegion.Size = new System.Drawing.Size(1105, 639);
            this.tbc_InspectRegion.TabIndex = 2;
            this.tbc_InspectRegion.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tbc_InspectRegion_DrawItem);
            // 
            // FormInspectDieParamSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1105, 639);
            this.Controls.Add(this.tbc_InspectRegion);
            this.Name = "FormInspectDieParamSet";
            this.Text = "FormInspectDieParamSet";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbc_InspectRegion;
    }
}