namespace PublicFuctionMeth
{
    partial class FormProcessShow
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
            this.pbr_ProcessValue = new System.Windows.Forms.ProgressBar();
            this.txt_message = new System.Windows.Forms.TextBox();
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
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.txt_message);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.pbr_ProcessValue);
            this.splitContainer1.Size = new System.Drawing.Size(1046, 90);
            this.splitContainer1.SplitterDistance = 33;
            this.splitContainer1.TabIndex = 0;
            // 
            // pbr_ProcessValue
            // 
            this.pbr_ProcessValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbr_ProcessValue.Location = new System.Drawing.Point(0, 0);
            this.pbr_ProcessValue.Name = "pbr_ProcessValue";
            this.pbr_ProcessValue.Size = new System.Drawing.Size(1046, 53);
            this.pbr_ProcessValue.TabIndex = 0;
            // 
            // txt_message
            // 
            this.txt_message.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_message.Location = new System.Drawing.Point(0, 0);
            this.txt_message.Multiline = true;
            this.txt_message.Name = "txt_message";
            this.txt_message.Size = new System.Drawing.Size(1046, 33);
            this.txt_message.TabIndex = 0;
            this.txt_message.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // FormProcessShow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1046, 90);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormProcessShow";
            this.Text = "FormProcessShow";
            this.Load += new System.EventHandler(this.FormProcessShow_Load);
            this.Shown += new System.EventHandler(this.FormProcessShow_Shown);
            this.Enter += new System.EventHandler(this.FormProcessShow_Enter);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ProgressBar pbr_ProcessValue;
        private System.Windows.Forms.TextBox txt_message;
    }
}