
namespace OPTC
{
    partial class FormLightConfig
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtgv_lights = new System.Windows.Forms.DataGridView();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_modifyName = new System.Windows.Forms.Button();
            this.txt_newName = new System.Windows.Forms.TextBox();
            this.nud_triggerSouce = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.colCH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescribe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_lights)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_triggerSouce)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtgv_lights);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(296, 366);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "光控设置";
            // 
            // dtgv_lights
            // 
            this.dtgv_lights.AllowUserToAddRows = false;
            this.dtgv_lights.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_lights.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCH,
            this.colValue,
            this.colTime,
            this.colDescribe});
            this.dtgv_lights.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_lights.Location = new System.Drawing.Point(3, 17);
            this.dtgv_lights.Name = "dtgv_lights";
            this.dtgv_lights.RowHeadersVisible = false;
            this.dtgv_lights.RowTemplate.Height = 23;
            this.dtgv_lights.Size = new System.Drawing.Size(290, 346);
            this.dtgv_lights.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(302, 532);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btn_modifyName);
            this.panel1.Controls.Add(this.txt_newName);
            this.panel1.Controls.Add(this.nud_triggerSouce);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 375);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(296, 154);
            this.panel1.TabIndex = 1;
            // 
            // btn_modifyName
            // 
            this.btn_modifyName.Location = new System.Drawing.Point(0, 45);
            this.btn_modifyName.Name = "btn_modifyName";
            this.btn_modifyName.Size = new System.Drawing.Size(75, 23);
            this.btn_modifyName.TabIndex = 3;
            this.btn_modifyName.Text = "修改名称";
            this.btn_modifyName.UseVisualStyleBackColor = true;
            this.btn_modifyName.Click += new System.EventHandler(this.btn_modifyName_Click);
            // 
            // txt_newName
            // 
            this.txt_newName.Location = new System.Drawing.Point(81, 47);
            this.txt_newName.Name = "txt_newName";
            this.txt_newName.Size = new System.Drawing.Size(66, 21);
            this.txt_newName.TabIndex = 2;
            // 
            // nud_triggerSouce
            // 
            this.nud_triggerSouce.Location = new System.Drawing.Point(56, 9);
            this.nud_triggerSouce.Maximum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nud_triggerSouce.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_triggerSouce.Name = "nud_triggerSouce";
            this.nud_triggerSouce.Size = new System.Drawing.Size(66, 21);
            this.nud_triggerSouce.TabIndex = 1;
            this.nud_triggerSouce.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_triggerSouce.ValueChanged += new System.EventHandler(this.nud_triggerSouce_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "触发源:";
            // 
            // colCH
            // 
            this.colCH.HeaderText = "通道";
            this.colCH.Name = "colCH";
            this.colCH.Width = 65;
            // 
            // colValue
            // 
            this.colValue.HeaderText = "亮度";
            this.colValue.Name = "colValue";
            this.colValue.Width = 65;
            // 
            // colTime
            // 
            this.colTime.HeaderText = "时间ms";
            this.colTime.Name = "colTime";
            this.colTime.Width = 65;
            // 
            // colDescribe
            // 
            this.colDescribe.HeaderText = "备注";
            this.colDescribe.Name = "colDescribe";
            this.colDescribe.Width = 80;
            // 
            // FormLightConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormLightConfig";
            this.Size = new System.Drawing.Size(302, 532);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_lights)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_triggerSouce)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dtgv_lights;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown nud_triggerSouce;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_modifyName;
        private System.Windows.Forms.TextBox txt_newName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescribe;
    }
}
