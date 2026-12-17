
namespace InspectionSystem
{
    partial class FormShowTime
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
            this.tv_times = new System.Windows.Forms.TreeView();
            this.SuspendLayout();
            // 
            // tv_times
            // 
            this.tv_times.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tv_times.Location = new System.Drawing.Point(0, 0);
            this.tv_times.Name = "tv_times";
            this.tv_times.Size = new System.Drawing.Size(800, 450);
            this.tv_times.TabIndex = 0;
            // 
            // FormShowTime
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tv_times);
            this.Name = "FormShowTime";
            this.Text = "FormShowTime";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView tv_times;
    }
}