namespace InspectionSystem
{
    partial class FormInspectDieTypeParamSet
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
            this.tbc_InspectDieType = new System.Windows.Forms.TabControl();
            this.SuspendLayout();
            // 
            // tbc_InspectDieType
            // 
            this.tbc_InspectDieType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_InspectDieType.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tbc_InspectDieType.Location = new System.Drawing.Point(0, 0);
            this.tbc_InspectDieType.Margin = new System.Windows.Forms.Padding(2);
            this.tbc_InspectDieType.Name = "tbc_InspectDieType";
            this.tbc_InspectDieType.SelectedIndex = 0;
            this.tbc_InspectDieType.Size = new System.Drawing.Size(1558, 898);
            this.tbc_InspectDieType.TabIndex = 2;
            this.tbc_InspectDieType.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tbc_InspectDieType_DrawItem);
            // 
            // FormInspectDieTypeParamSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1558, 898);
            this.Controls.Add(this.tbc_InspectDieType);
            this.Name = "FormInspectDieTypeParamSet";
            this.Text = "FormInspectDieTypeParamSet";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbc_InspectDieType;
    }
}