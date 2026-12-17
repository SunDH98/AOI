
namespace InspectionSystem
{
    partial class FormImgReduced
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
            this.hWindow_Final1 = new ViewWindow.HWindow_Final();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.lbx_imgs = new System.Windows.Forms.ListBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.nud_angle = new System.Windows.Forms.NumericUpDown();
            this.btn_right = new System.Windows.Forms.Button();
            this.btn_left = new System.Windows.Forms.Button();
            this.btn_imgReduce = new System.Windows.Forms.Button();
            this.btn_drawRec1 = new System.Windows.Forms.Button();
            this.btn_drawRec2 = new System.Windows.Forms.Button();
            this.btn_loadImg = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.btn_reset = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_angle)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 288F));
            this.tableLayoutPanel1.Controls.Add(this.hWindow_Final1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1803, 926);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final1.IsbarVisible = true;
            this.hWindow_Final1.Location = new System.Drawing.Point(5, 5);
            this.hWindow_Final1.Margin = new System.Windows.Forms.Padding(5);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(1505, 916);
            this.hWindow_Final1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.lbx_imgs, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(1518, 2);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45.76271F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 54.23729F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(282, 922);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // lbx_imgs
            // 
            this.lbx_imgs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_imgs.FormattingEnabled = true;
            this.lbx_imgs.ItemHeight = 15;
            this.lbx_imgs.Location = new System.Drawing.Point(3, 2);
            this.lbx_imgs.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lbx_imgs.Name = "lbx_imgs";
            this.lbx_imgs.Size = new System.Drawing.Size(276, 417);
            this.lbx_imgs.TabIndex = 0;
            this.lbx_imgs.SelectedIndexChanged += new System.EventHandler(this.lbx_imgs_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_reset);
            this.panel1.Controls.Add(this.nud_angle);
            this.panel1.Controls.Add(this.btn_right);
            this.panel1.Controls.Add(this.btn_left);
            this.panel1.Controls.Add(this.btn_imgReduce);
            this.panel1.Controls.Add(this.btn_drawRec1);
            this.panel1.Controls.Add(this.btn_drawRec2);
            this.panel1.Controls.Add(this.btn_loadImg);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 423);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(276, 497);
            this.panel1.TabIndex = 1;
            // 
            // nud_angle
            // 
            this.nud_angle.DecimalPlaces = 2;
            this.nud_angle.Location = new System.Drawing.Point(87, 83);
            this.nud_angle.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.nud_angle.Name = "nud_angle";
            this.nud_angle.Size = new System.Drawing.Size(76, 25);
            this.nud_angle.TabIndex = 6;
            // 
            // btn_right
            // 
            this.btn_right.Location = new System.Drawing.Point(169, 69);
            this.btn_right.Name = "btn_right";
            this.btn_right.Size = new System.Drawing.Size(58, 47);
            this.btn_right.TabIndex = 5;
            this.btn_right.Text = "→";
            this.btn_right.UseVisualStyleBackColor = true;
            this.btn_right.Click += new System.EventHandler(this.btn_right_Click);
            // 
            // btn_left
            // 
            this.btn_left.Location = new System.Drawing.Point(23, 69);
            this.btn_left.Name = "btn_left";
            this.btn_left.Size = new System.Drawing.Size(58, 47);
            this.btn_left.TabIndex = 4;
            this.btn_left.Text = "←";
            this.btn_left.UseVisualStyleBackColor = true;
            this.btn_left.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_imgReduce
            // 
            this.btn_imgReduce.Location = new System.Drawing.Point(3, 388);
            this.btn_imgReduce.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_imgReduce.Name = "btn_imgReduce";
            this.btn_imgReduce.Size = new System.Drawing.Size(272, 46);
            this.btn_imgReduce.TabIndex = 3;
            this.btn_imgReduce.Text = "小图生成";
            this.btn_imgReduce.UseVisualStyleBackColor = true;
            this.btn_imgReduce.Click += new System.EventHandler(this.btn_imgReduce_Click);
            // 
            // btn_drawRec1
            // 
            this.btn_drawRec1.Location = new System.Drawing.Point(3, 336);
            this.btn_drawRec1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_drawRec1.Name = "btn_drawRec1";
            this.btn_drawRec1.Size = new System.Drawing.Size(272, 46);
            this.btn_drawRec1.TabIndex = 2;
            this.btn_drawRec1.Text = "画区域";
            this.btn_drawRec1.UseVisualStyleBackColor = true;
            this.btn_drawRec1.Click += new System.EventHandler(this.btn_drawRec1_Click);
            // 
            // btn_drawRec2
            // 
            this.btn_drawRec2.Location = new System.Drawing.Point(3, 285);
            this.btn_drawRec2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_drawRec2.Name = "btn_drawRec2";
            this.btn_drawRec2.Size = new System.Drawing.Size(272, 46);
            this.btn_drawRec2.TabIndex = 1;
            this.btn_drawRec2.Text = "画区域";
            this.btn_drawRec2.UseVisualStyleBackColor = true;
            this.btn_drawRec2.Click += new System.EventHandler(this.btn_drawRec2_Click);
            // 
            // btn_loadImg
            // 
            this.btn_loadImg.Location = new System.Drawing.Point(3, 235);
            this.btn_loadImg.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_loadImg.Name = "btn_loadImg";
            this.btn_loadImg.Size = new System.Drawing.Size(272, 45);
            this.btn_loadImg.TabIndex = 0;
            this.btn_loadImg.Text = "载入图像";
            this.btn_loadImg.UseVisualStyleBackColor = true;
            this.btn_loadImg.Click += new System.EventHandler(this.btn_loadImg_Click);
            // 
            // btn_reset
            // 
            this.btn_reset.Location = new System.Drawing.Point(98, 114);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(58, 47);
            this.btn_reset.TabIndex = 7;
            this.btn_reset.Text = "重置";
            this.btn_reset.UseVisualStyleBackColor = true;
            this.btn_reset.Click += new System.EventHandler(this.btn_reset_Click);
            // 
            // FormImgReduced
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1803, 926);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormImgReduced";
            this.Text = "FormImgReduced";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormImgReduced_FormClosing);
            this.Load += new System.EventHandler(this.FormImgReduced_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_angle)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private ViewWindow.HWindow_Final hWindow_Final1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.ListBox lbx_imgs;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_loadImg;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Button btn_drawRec2;
        private System.Windows.Forms.Button btn_drawRec1;
        private System.Windows.Forms.Button btn_imgReduce;
        private System.Windows.Forms.NumericUpDown nud_angle;
        private System.Windows.Forms.Button btn_right;
        private System.Windows.Forms.Button btn_left;
        private System.Windows.Forms.Button btn_reset;
    }
}