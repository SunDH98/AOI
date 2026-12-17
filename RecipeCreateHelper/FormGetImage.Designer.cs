namespace RecipeCreateHelper
{
    partial class FormGetImage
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
            this.gbx_platMove = new System.Windows.Forms.GroupBox();
            this.gbx_lightControl = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.gbx_imageDisp = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbx_platMove
            // 
            this.gbx_platMove.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_platMove.Location = new System.Drawing.Point(1471, 3);
            this.gbx_platMove.Name = "gbx_platMove";
            this.gbx_platMove.Size = new System.Drawing.Size(254, 1006);
            this.gbx_platMove.TabIndex = 0;
            this.gbx_platMove.TabStop = false;
            this.gbx_platMove.Text = "载台运动";
            // 
            // gbx_lightControl
            // 
            this.gbx_lightControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_lightControl.Location = new System.Drawing.Point(3, 3);
            this.gbx_lightControl.Name = "gbx_lightControl";
            this.gbx_lightControl.Size = new System.Drawing.Size(339, 1006);
            this.gbx_lightControl.TabIndex = 1;
            this.gbx_lightControl.TabStop = false;
            this.gbx_lightControl.Text = "光控";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel1.Controls.Add(this.gbx_lightControl, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.gbx_platMove, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.gbx_imageDisp, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1728, 1012);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // gbx_imageDisp
            // 
            this.gbx_imageDisp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_imageDisp.Location = new System.Drawing.Point(348, 3);
            this.gbx_imageDisp.Name = "gbx_imageDisp";
            this.gbx_imageDisp.Size = new System.Drawing.Size(1117, 1006);
            this.gbx_imageDisp.TabIndex = 2;
            this.gbx_imageDisp.TabStop = false;
            this.gbx_imageDisp.Text = "图像界面";
            // 
            // FormGetImage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1728, 1012);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormGetImage";
            this.Text = "FormGetImage";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormGetImage_FormClosing);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbx_platMove;
        private System.Windows.Forms.GroupBox gbx_lightControl;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox gbx_imageDisp;
    }
}