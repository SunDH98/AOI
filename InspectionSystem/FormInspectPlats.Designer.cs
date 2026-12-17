
namespace InspectionSystem
{
    partial class FormInspectPlats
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
            this.tbc_inspectPlat = new System.Windows.Forms.TabControl();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_imgReduce = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbc_inspectPlat
            // 
            this.tbc_inspectPlat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_inspectPlat.Font = new System.Drawing.Font("宋体", 10F);
            this.tbc_inspectPlat.Location = new System.Drawing.Point(2, 62);
            this.tbc_inspectPlat.Margin = new System.Windows.Forms.Padding(2);
            this.tbc_inspectPlat.Name = "tbc_inspectPlat";
            this.tbc_inspectPlat.SelectedIndex = 0;
            this.tbc_inspectPlat.Size = new System.Drawing.Size(1309, 536);
            this.tbc_inspectPlat.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tbc_inspectPlat, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 90F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1313, 600);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_imgReduce);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(2, 2);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1309, 56);
            this.panel1.TabIndex = 1;
            // 
            // btn_imgReduce
            // 
            this.btn_imgReduce.Location = new System.Drawing.Point(2, 2);
            this.btn_imgReduce.Margin = new System.Windows.Forms.Padding(2);
            this.btn_imgReduce.Name = "btn_imgReduce";
            this.btn_imgReduce.Size = new System.Drawing.Size(76, 39);
            this.btn_imgReduce.TabIndex = 0;
            this.btn_imgReduce.Text = "抠图工具";
            this.btn_imgReduce.UseVisualStyleBackColor = true;
            this.btn_imgReduce.Click += new System.EventHandler(this.btn_imgReduce_Click);
            // 
            // FormInspectPlats
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1313, 600);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "FormInspectPlats";
            this.Text = "FormInspectPlats";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormInspectPlats_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormInspectPlats_FormClosed);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbc_inspectPlat;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_imgReduce;
    }
}