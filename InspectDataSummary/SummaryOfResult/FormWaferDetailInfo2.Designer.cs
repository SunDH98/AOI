
namespace InspectDataSummary
{
    partial class FormWaferDetailInfo2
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
            this.pnl_win = new System.Windows.Forms.Panel();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.lbx_fuction = new System.Windows.Forms.ListBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tbp_reportFile = new System.Windows.Forms.TabPage();
            this.formSimpleResultInfo = new InspectDataSummary.FormSimpleResultInfo();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_openNGImg = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_station = new System.Windows.Forms.TextBox();
            this.lbl_cassetID = new System.Windows.Forms.Label();
            this.txt_cassetID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_waferID = new System.Windows.Forms.TextBox();
            this.btn_loadWafer = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.43112F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 81.56888F));
            this.tableLayoutPanel1.Controls.Add(this.pnl_win, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.splitContainer2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1924, 1061);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // pnl_win
            // 
            this.pnl_win.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_win.Location = new System.Drawing.Point(357, 3);
            this.pnl_win.Name = "pnl_win";
            this.pnl_win.Size = new System.Drawing.Size(1564, 1055);
            this.pnl_win.TabIndex = 0;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(3, 3);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.lbx_fuction);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.tabControl1);
            this.splitContainer2.Size = new System.Drawing.Size(348, 1055);
            this.splitContainer2.SplitterDistance = 214;
            this.splitContainer2.TabIndex = 3;
            // 
            // lbx_fuction
            // 
            this.lbx_fuction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_fuction.Font = new System.Drawing.Font("宋体", 12F);
            this.lbx_fuction.FormattingEnabled = true;
            this.lbx_fuction.ItemHeight = 16;
            this.lbx_fuction.Location = new System.Drawing.Point(0, 0);
            this.lbx_fuction.Name = "lbx_fuction";
            this.lbx_fuction.Size = new System.Drawing.Size(348, 214);
            this.lbx_fuction.TabIndex = 0;
            this.lbx_fuction.DoubleClick += new System.EventHandler(this.lbx_fuction_DoubleClick);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(348, 837);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tableLayoutPanel2);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(340, 811);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "信息";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.tabControl2, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.formSimpleResultInfo, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 42.66278F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 57.33722F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(334, 805);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tbp_reportFile);
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.Location = new System.Drawing.Point(2, 345);
            this.tabControl2.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(330, 458);
            this.tabControl2.TabIndex = 0;
            // 
            // tbp_reportFile
            // 
            this.tbp_reportFile.Location = new System.Drawing.Point(4, 22);
            this.tbp_reportFile.Margin = new System.Windows.Forms.Padding(2);
            this.tbp_reportFile.Name = "tbp_reportFile";
            this.tbp_reportFile.Padding = new System.Windows.Forms.Padding(2);
            this.tbp_reportFile.Size = new System.Drawing.Size(322, 432);
            this.tbp_reportFile.TabIndex = 0;
            this.tbp_reportFile.Text = "报表文件";
            this.tbp_reportFile.UseVisualStyleBackColor = true;
            // 
            // formSimpleResultInfo
            // 
            this.formSimpleResultInfo.AutoSize = true;
            this.formSimpleResultInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.formSimpleResultInfo.Location = new System.Drawing.Point(2, 2);
            this.formSimpleResultInfo.Margin = new System.Windows.Forms.Padding(2);
            this.formSimpleResultInfo.Name = "formSimpleResultInfo";
            this.formSimpleResultInfo.Size = new System.Drawing.Size(330, 339);
            this.formSimpleResultInfo.TabIndex = 1;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.panel1);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(340, 811);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "操作";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_openNGImg);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.txt_station);
            this.panel1.Controls.Add(this.lbl_cassetID);
            this.panel1.Controls.Add(this.txt_cassetID);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txt_waferID);
            this.panel1.Controls.Add(this.btn_loadWafer);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(334, 805);
            this.panel1.TabIndex = 0;
            // 
            // btn_openNGImg
            // 
            this.btn_openNGImg.Location = new System.Drawing.Point(21, 159);
            this.btn_openNGImg.Name = "btn_openNGImg";
            this.btn_openNGImg.Size = new System.Drawing.Size(90, 23);
            this.btn_openNGImg.TabIndex = 0;
            this.btn_openNGImg.Text = "打开NG图文件夹";
            this.btn_openNGImg.UseVisualStyleBackColor = true;
            this.btn_openNGImg.Click += new System.EventHandler(this.btn_openNGImg_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 12);
            this.label1.TabIndex = 6;
            this.label1.Text = "Station(站点)：";
            // 
            // txt_station
            // 
            this.txt_station.Location = new System.Drawing.Point(120, 73);
            this.txt_station.Name = "txt_station";
            this.txt_station.Size = new System.Drawing.Size(95, 21);
            this.txt_station.TabIndex = 5;
            // 
            // lbl_cassetID
            // 
            this.lbl_cassetID.AutoSize = true;
            this.lbl_cassetID.Location = new System.Drawing.Point(19, 49);
            this.lbl_cassetID.Name = "lbl_cassetID";
            this.lbl_cassetID.Size = new System.Drawing.Size(101, 12);
            this.lbl_cassetID.TabIndex = 4;
            this.lbl_cassetID.Text = "cassetID(批号)：";
            // 
            // txt_cassetID
            // 
            this.txt_cassetID.Location = new System.Drawing.Point(120, 46);
            this.txt_cassetID.Name = "txt_cassetID";
            this.txt_cassetID.Size = new System.Drawing.Size(95, 21);
            this.txt_cassetID.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "WaferID(片号)：";
            // 
            // txt_waferID
            // 
            this.txt_waferID.Location = new System.Drawing.Point(120, 16);
            this.txt_waferID.Name = "txt_waferID";
            this.txt_waferID.Size = new System.Drawing.Size(95, 21);
            this.txt_waferID.TabIndex = 1;
            // 
            // btn_loadWafer
            // 
            this.btn_loadWafer.Location = new System.Drawing.Point(21, 111);
            this.btn_loadWafer.Name = "btn_loadWafer";
            this.btn_loadWafer.Size = new System.Drawing.Size(90, 23);
            this.btn_loadWafer.TabIndex = 0;
            this.btn_loadWafer.Text = "加载检测结果";
            this.btn_loadWafer.UseVisualStyleBackColor = true;
            this.btn_loadWafer.Click += new System.EventHandler(this.btn_loadWafer_Click);
            // 
            // FormWaferDetailInfo2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1061);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormWaferDetailInfo2";
            this.Text = "FormWaferDetailInfo";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormWaferDetailInfo_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormWaferDetailInfo_FormClosed);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.tabControl2.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tbp_reportFile;
        private FormSimpleResultInfo formSimpleResultInfo;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_waferID;
        private System.Windows.Forms.Button btn_loadWafer;
        private System.Windows.Forms.Label lbl_cassetID;
        private System.Windows.Forms.TextBox txt_cassetID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_station;
        private System.Windows.Forms.Button btn_openNGImg;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.ListBox lbx_fuction;
        private System.Windows.Forms.Panel pnl_win;
    }
}