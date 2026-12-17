
namespace InspectionSystem
{
    partial class FormJudgeParamSet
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ptb_modelImg = new System.Windows.Forms.PictureBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dtgv_regionMes = new System.Windows.Forms.DataGridView();
            this.col_regionName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_regionSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_unit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_saveParam = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tbc_DieType = new System.Windows.Forms.TabControl();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ptb_modelImg)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_regionMes)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(920, 393);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "CAD图资讯";
            // 
            // ptb_modelImg
            // 
            this.ptb_modelImg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ptb_modelImg.Location = new System.Drawing.Point(3, 3);
            this.ptb_modelImg.Name = "ptb_modelImg";
            this.ptb_modelImg.Size = new System.Drawing.Size(451, 288);
            this.ptb_modelImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ptb_modelImg.TabIndex = 8;
            this.ptb_modelImg.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.dtgv_regionMes);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Font = new System.Drawing.Font("宋体", 8F);
            this.groupBox3.Location = new System.Drawing.Point(459, 2);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel2.SetRowSpan(this.groupBox3, 2);
            this.groupBox3.Size = new System.Drawing.Size(453, 364);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "区域信息";
            // 
            // dtgv_regionMes
            // 
            this.dtgv_regionMes.AllowDrop = true;
            this.dtgv_regionMes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_regionMes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_regionName,
            this.col_regionSize,
            this.col_unit});
            this.dtgv_regionMes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_regionMes.Location = new System.Drawing.Point(2, 15);
            this.dtgv_regionMes.Margin = new System.Windows.Forms.Padding(2);
            this.dtgv_regionMes.Name = "dtgv_regionMes";
            this.dtgv_regionMes.RowHeadersWidth = 51;
            this.dtgv_regionMes.RowTemplate.Height = 27;
            this.dtgv_regionMes.Size = new System.Drawing.Size(449, 347);
            this.dtgv_regionMes.TabIndex = 0;
            // 
            // col_regionName
            // 
            this.col_regionName.Frozen = true;
            this.col_regionName.HeaderText = "名称";
            this.col_regionName.MinimumWidth = 6;
            this.col_regionName.Name = "col_regionName";
            this.col_regionName.ReadOnly = true;
            this.col_regionName.Width = 80;
            // 
            // col_regionSize
            // 
            this.col_regionSize.HeaderText = "大小";
            this.col_regionSize.MinimumWidth = 6;
            this.col_regionSize.Name = "col_regionSize";
            this.col_regionSize.Width = 125;
            // 
            // col_unit
            // 
            this.col_unit.HeaderText = "单位";
            this.col_unit.MinimumWidth = 6;
            this.col_unit.Name = "col_unit";
            this.col_unit.Width = 70;
            // 
            // btn_saveParam
            // 
            this.btn_saveParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_saveParam.Location = new System.Drawing.Point(3, 297);
            this.btn_saveParam.Name = "btn_saveParam";
            this.btn_saveParam.Size = new System.Drawing.Size(451, 68);
            this.btn_saveParam.TabIndex = 5;
            this.btn_saveParam.Text = "参数保存";
            this.btn_saveParam.UseVisualStyleBackColor = true;
            this.btn_saveParam.Click += new System.EventHandler(this.btn_saveParam_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tbc_DieType, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(926, 1332);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // tbc_DieType
            // 
            this.tbc_DieType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbc_DieType.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tbc_DieType.Location = new System.Drawing.Point(2, 401);
            this.tbc_DieType.Margin = new System.Windows.Forms.Padding(2);
            this.tbc_DieType.Name = "tbc_DieType";
            this.tbc_DieType.SelectedIndex = 0;
            this.tbc_DieType.Size = new System.Drawing.Size(922, 929);
            this.tbc_DieType.TabIndex = 2;
            this.tbc_DieType.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.tbc_region_DrawItem);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.ptb_modelImg, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.groupBox3, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btn_saveParam, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 22);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 80F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(914, 368);
            this.tableLayoutPanel2.TabIndex = 9;
            // 
            // FormJudgeParamSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(926, 1332);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormJudgeParamSet";
            this.Text = "FormJudgeParamSet";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormJudgeParamSet_FormClosing);
            this.Load += new System.EventHandler(this.FormJudgeParamSet_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ptb_modelImg)).EndInit();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_regionMes)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView dtgv_regionMes;
        private System.Windows.Forms.Button btn_saveParam;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TabControl tbc_DieType;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_regionName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_regionSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_unit;
        private System.Windows.Forms.PictureBox ptb_modelImg;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
    }
}