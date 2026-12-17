
namespace InspectionSystem.UI
{
    partial class FormRegionClipMethParam
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.ckb_use = new System.Windows.Forms.CheckBox();
            this.btn_setDIffRegion = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.gbx_thresholdParams = new System.Windows.Forms.GroupBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.hWind = new ViewWindow.HWindow_Final();
            this.ppgt_inspectParam = new System.Windows.Forms.PropertyGrid();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // ckb_use
            // 
            this.ckb_use.AutoSize = true;
            this.ckb_use.Location = new System.Drawing.Point(9, 9);
            this.ckb_use.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_use.Name = "ckb_use";
            this.ckb_use.Size = new System.Drawing.Size(48, 16);
            this.ckb_use.TabIndex = 27;
            this.ckb_use.Text = "启用";
            this.ckb_use.UseVisualStyleBackColor = true;
            // 
            // btn_setDIffRegion
            // 
            this.btn_setDIffRegion.Dock = System.Windows.Forms.DockStyle.Left;
            this.btn_setDIffRegion.Location = new System.Drawing.Point(0, 0);
            this.btn_setDIffRegion.Name = "btn_setDIffRegion";
            this.btn_setDIffRegion.Size = new System.Drawing.Size(118, 205);
            this.btn_setDIffRegion.TabIndex = 36;
            this.btn_setDIffRegion.Text = "配置剔除区域";
            this.btn_setDIffRegion.UseVisualStyleBackColor = true;
            this.btn_setDIffRegion.Click += new System.EventHandler(this.btn_setDIffRegion_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.splitContainer1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.47482F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 93.52518F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(841, 593);
            this.tableLayoutPanel1.TabIndex = 35;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.ckb_use);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(835, 32);
            this.panel1.TabIndex = 0;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(3, 41);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tableLayoutPanel2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.ppgt_inspectParam);
            this.splitContainer1.Size = new System.Drawing.Size(835, 549);
            this.splitContainer1.SplitterDistance = 470;
            this.splitContainer1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.gbx_thresholdParams, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.panel2, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 61.56649F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38.43351F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(470, 549);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // gbx_thresholdParams
            // 
            this.gbx_thresholdParams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_thresholdParams.Location = new System.Drawing.Point(3, 3);
            this.gbx_thresholdParams.Name = "gbx_thresholdParams";
            this.gbx_thresholdParams.Size = new System.Drawing.Size(464, 332);
            this.gbx_thresholdParams.TabIndex = 2;
            this.gbx_thresholdParams.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.hWind);
            this.panel2.Controls.Add(this.btn_setDIffRegion);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 341);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(464, 205);
            this.panel2.TabIndex = 3;
            // 
            // hWind
            // 
            this.hWind.AllowDrop = true;
            this.hWind.BackColor = System.Drawing.Color.Transparent;
            this.hWind.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWind.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWind.IsbarVisible = false;
            this.hWind.Location = new System.Drawing.Point(118, 0);
            this.hWind.Name = "hWind";
            this.hWind.Size = new System.Drawing.Size(346, 205);
            this.hWind.TabIndex = 37;
            // 
            // ppgt_inspectParam
            // 
            this.ppgt_inspectParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_inspectParam.Location = new System.Drawing.Point(0, 0);
            this.ppgt_inspectParam.Name = "ppgt_inspectParam";
            this.ppgt_inspectParam.Size = new System.Drawing.Size(361, 549);
            this.ppgt_inspectParam.TabIndex = 3;
            // 
            // FormRegionClipMethParam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormRegionClipMethParam";
            this.Size = new System.Drawing.Size(841, 593);
            this.Load += new System.EventHandler(this.FormRegionClipParam_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.CheckBox ckb_use;
        private System.Windows.Forms.Button btn_setDIffRegion;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.GroupBox gbx_thresholdParams;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PropertyGrid ppgt_inspectParam;
        private ViewWindow.HWindow_Final hWind;
    }
}
