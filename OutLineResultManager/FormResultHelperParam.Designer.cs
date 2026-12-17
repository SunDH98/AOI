
namespace OutLineResultManager
{
    partial class FormResultHelperParam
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
            this.pptg_param = new System.Windows.Forms.PropertyGrid();
            this.SuspendLayout();
            // 
            // pptg_param
            // 
            this.pptg_param.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pptg_param.Location = new System.Drawing.Point(0, 0);
            this.pptg_param.Name = "pptg_param";
            this.pptg_param.Size = new System.Drawing.Size(279, 555);
            this.pptg_param.TabIndex = 0;
            // 
            // FormResultHelperParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(279, 555);
            this.Controls.Add(this.pptg_param);
            this.Name = "FormResultHelperParam";
            this.Text = "FormResultHelperParam";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PropertyGrid pptg_param;
    }
}