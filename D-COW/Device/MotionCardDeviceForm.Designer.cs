namespace D_AOISystem
{
    partial class MotionCardDeviceForm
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
            this.motionCardUC1 = new MotionCard.MotionCardUC();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.propertyGrid_MotionSet = new System.Windows.Forms.PropertyGrid();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // motionCardUC1
            // 
            this.motionCardUC1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.motionCardUC1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.motionCardUC1.Location = new System.Drawing.Point(0, 0);
            this.motionCardUC1.Name = "motionCardUC1";
            this.motionCardUC1.Size = new System.Drawing.Size(536, 549);
            this.motionCardUC1.TabIndex = 0;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.motionCardUC1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.propertyGrid_MotionSet);
            this.splitContainer1.Size = new System.Drawing.Size(828, 549);
            this.splitContainer1.SplitterDistance = 536;
            this.splitContainer1.TabIndex = 1;
            // 
            // propertyGrid_MotionSet
            // 
            this.propertyGrid_MotionSet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid_MotionSet.Location = new System.Drawing.Point(0, 0);
            this.propertyGrid_MotionSet.Name = "propertyGrid_MotionSet";
            this.propertyGrid_MotionSet.Size = new System.Drawing.Size(288, 549);
            this.propertyGrid_MotionSet.TabIndex = 0;
            // 
            // MotionCardDeviceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(828, 549);
            this.Controls.Add(this.splitContainer1);
            this.Name = "MotionCardDeviceForm";
            this.Text = "运动控制卡";
            this.TopMost = true;
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MotionCard.MotionCardUC motionCardUC1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.PropertyGrid propertyGrid_MotionSet;
    }
}