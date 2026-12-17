
namespace InspectionSystem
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
            this.components = new System.ComponentModel.Container();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ptb_modelImg = new System.Windows.Forms.PictureBox();
            this.btn_paramSet = new System.Windows.Forms.Button();
            this.tbc_InspectRegion = new System.Windows.Forms.TabControl();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.上移ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.下移ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbx_followMatchModelName = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptb_modelImg)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 85F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.tbc_InspectRegion, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1797, 850);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.groupBox2, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btn_paramSet, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.groupBox1, 0, 2);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(1530, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(264, 844);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ptb_modelImg);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(4, 4);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Size = new System.Drawing.Size(256, 414);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "CAD影像";
            // 
            // ptb_modelImg
            // 
            this.ptb_modelImg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ptb_modelImg.Location = new System.Drawing.Point(4, 25);
            this.ptb_modelImg.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ptb_modelImg.Name = "ptb_modelImg";
            this.ptb_modelImg.Size = new System.Drawing.Size(248, 385);
            this.ptb_modelImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ptb_modelImg.TabIndex = 0;
            this.ptb_modelImg.TabStop = false;
            // 
            // btn_paramSet
            // 
            this.btn_paramSet.Location = new System.Drawing.Point(4, 426);
            this.btn_paramSet.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btn_paramSet.Name = "btn_paramSet";
            this.btn_paramSet.Size = new System.Drawing.Size(255, 82);
            this.btn_paramSet.TabIndex = 3;
            this.btn_paramSet.Text = "存储";
            this.btn_paramSet.UseVisualStyleBackColor = true;
            this.btn_paramSet.Click += new System.EventHandler(this.btn_paramSet_Click);
            // 
            // tbc_InspectRegion
            // 
            this.tbc_InspectRegion.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.tbc_InspectRegion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_InspectRegion.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tbc_InspectRegion.Location = new System.Drawing.Point(3, 3);
            this.tbc_InspectRegion.Multiline = true;
            this.tbc_InspectRegion.Name = "tbc_InspectRegion";
            this.tbc_InspectRegion.SelectedIndex = 0;
            this.tbc_InspectRegion.Size = new System.Drawing.Size(1521, 844);
            this.tbc_InspectRegion.TabIndex = 1;
            this.tbc_InspectRegion.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tbc_InspectRegion_DrawItem);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.上移ToolStripMenuItem,
            this.下移ToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(117, 64);
            // 
            // 上移ToolStripMenuItem
            // 
            this.上移ToolStripMenuItem.Name = "上移ToolStripMenuItem";
            this.上移ToolStripMenuItem.Size = new System.Drawing.Size(116, 30);
            this.上移ToolStripMenuItem.Text = "上移";
            // 
            // 下移ToolStripMenuItem
            // 
            this.下移ToolStripMenuItem.Name = "下移ToolStripMenuItem";
            this.下移ToolStripMenuItem.Size = new System.Drawing.Size(116, 30);
            this.下移ToolStripMenuItem.Text = "下移";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbx_followMatchModelName);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 593);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(258, 248);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "参数";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "跟随定位名：";
            // 
            // cbx_followMatchModelName
            // 
            this.cbx_followMatchModelName.FormattingEnabled = true;
            this.cbx_followMatchModelName.Location = new System.Drawing.Point(9, 74);
            this.cbx_followMatchModelName.Name = "cbx_followMatchModelName";
            this.cbx_followMatchModelName.Size = new System.Drawing.Size(237, 26);
            this.cbx_followMatchModelName.TabIndex = 1;
            // 
            // FormInspectParamSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1797, 850);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormInspectParamSet";
            this.Text = "FormInspectParamSet";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormInspectParamSet_FormClosing_1);
            this.Load += new System.EventHandler(this.FormInspectParamSet_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ptb_modelImg)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_paramSet;
        private System.Windows.Forms.TabControl tbc_InspectRegion;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 上移ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 下移ToolStripMenuItem;
        private System.Windows.Forms.PictureBox ptb_modelImg;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cbx_followMatchModelName;
        private System.Windows.Forms.Label label1;
    }
}