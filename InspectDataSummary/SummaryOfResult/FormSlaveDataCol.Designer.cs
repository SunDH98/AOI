
namespace InspectDataSummary
{
    partial class FormSlaveDataCol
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
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.lbx_recImgInfo = new System.Windows.Forms.ListBox();
            this.lbx_sendImgInfo = new System.Windows.Forms.ListBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_sendNum = new System.Windows.Forms.Label();
            this.lbl_reciveNum = new System.Windows.Forms.Label();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.lbx_recImgInfo, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.lbx_sendImgInfo, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel1, 0, 2);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(219, 488);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // lbx_recImgInfo
            // 
            this.lbx_recImgInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_recImgInfo.FormattingEnabled = true;
            this.lbx_recImgInfo.HorizontalScrollbar = true;
            this.lbx_recImgInfo.ItemHeight = 12;
            this.lbx_recImgInfo.Location = new System.Drawing.Point(2, 197);
            this.lbx_recImgInfo.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_recImgInfo.Name = "lbx_recImgInfo";
            this.lbx_recImgInfo.Size = new System.Drawing.Size(215, 191);
            this.lbx_recImgInfo.TabIndex = 1;
            // 
            // lbx_sendImgInfo
            // 
            this.lbx_sendImgInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbx_sendImgInfo.FormattingEnabled = true;
            this.lbx_sendImgInfo.HorizontalScrollbar = true;
            this.lbx_sendImgInfo.ItemHeight = 12;
            this.lbx_sendImgInfo.Location = new System.Drawing.Point(2, 2);
            this.lbx_sendImgInfo.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_sendImgInfo.Name = "lbx_sendImgInfo";
            this.lbx_sendImgInfo.Size = new System.Drawing.Size(215, 191);
            this.lbx_sendImgInfo.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lbl_reciveNum);
            this.panel1.Controls.Add(this.lbl_sendNum);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 393);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(213, 92);
            this.panel1.TabIndex = 2;
            // 
            // lbl_sendNum
            // 
            this.lbl_sendNum.AutoSize = true;
            this.lbl_sendNum.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_sendNum.Location = new System.Drawing.Point(9, 11);
            this.lbl_sendNum.Name = "lbl_sendNum";
            this.lbl_sendNum.Size = new System.Drawing.Size(80, 16);
            this.lbl_sendNum.TabIndex = 0;
            this.lbl_sendNum.Text = "发送数目:";
            // 
            // lbl_reciveNum
            // 
            this.lbl_reciveNum.AutoSize = true;
            this.lbl_reciveNum.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_reciveNum.Location = new System.Drawing.Point(9, 39);
            this.lbl_reciveNum.Name = "lbl_reciveNum";
            this.lbl_reciveNum.Size = new System.Drawing.Size(80, 16);
            this.lbl_reciveNum.TabIndex = 1;
            this.lbl_reciveNum.Text = "接受数目:";
            // 
            // FormSlaveDataCol
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(219, 488);
            this.Controls.Add(this.tableLayoutPanel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormSlaveDataCol";
            this.Text = "FormSlaveDataCol";
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.ListBox lbx_recImgInfo;
        private System.Windows.Forms.ListBox lbx_sendImgInfo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_reciveNum;
        private System.Windows.Forms.Label lbl_sendNum;
    }
}