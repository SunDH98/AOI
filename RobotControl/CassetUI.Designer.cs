
namespace MainFlow
{
    partial class CassetUI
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ctms_waferOpera = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.取片ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.寻边OCRToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.寻边载台ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.放片ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_cassetName = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_opID = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_waferSize = new System.Windows.Forms.Label();
            this.lbl_recipeName = new System.Windows.Forms.Label();
            this.lbl_cassetState = new System.Windows.Forms.Label();
            this.dtgv_wafers = new System.Windows.Forms.DataGridView();
            this.col_inspect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.col_waferID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_JudgeMes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_check = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.col_statue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ctms_waferOpera.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_wafers)).BeginInit();
            this.SuspendLayout();
            // 
            // ctms_waferOpera
            // 
            this.ctms_waferOpera.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ctms_waferOpera.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.取片ToolStripMenuItem,
            this.放片ToolStripMenuItem});
            this.ctms_waferOpera.Name = "ctms_waferOpera";
            this.ctms_waferOpera.Size = new System.Drawing.Size(101, 48);
            // 
            // 取片ToolStripMenuItem
            // 
            this.取片ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.寻边OCRToolStripMenuItem,
            this.寻边载台ToolStripMenuItem});
            this.取片ToolStripMenuItem.Name = "取片ToolStripMenuItem";
            this.取片ToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
            this.取片ToolStripMenuItem.Text = "取片";
            this.取片ToolStripMenuItem.Click += new System.EventHandler(this.取片ToolStripMenuItem_Click);
            // 
            // 寻边OCRToolStripMenuItem
            // 
            this.寻边OCRToolStripMenuItem.Name = "寻边OCRToolStripMenuItem";
            this.寻边OCRToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this.寻边OCRToolStripMenuItem.Text = "寻边-OCR";
            this.寻边OCRToolStripMenuItem.Click += new System.EventHandler(this.寻边OCRToolStripMenuItem_Click);
            // 
            // 寻边载台ToolStripMenuItem
            // 
            this.寻边载台ToolStripMenuItem.Name = "寻边载台ToolStripMenuItem";
            this.寻边载台ToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this.寻边载台ToolStripMenuItem.Text = "寻边-载台";
            this.寻边载台ToolStripMenuItem.Click += new System.EventHandler(this.寻边载台ToolStripMenuItem_Click_1);
            // 
            // 放片ToolStripMenuItem
            // 
            this.放片ToolStripMenuItem.Name = "放片ToolStripMenuItem";
            this.放片ToolStripMenuItem.Size = new System.Drawing.Size(100, 22);
            this.放片ToolStripMenuItem.Text = "放片";
            this.放片ToolStripMenuItem.Click += new System.EventHandler(this.放片ToolStripMenuItem_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(268, 683);
            this.panel1.TabIndex = 2;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tableLayoutPanel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dtgv_wafers);
            this.splitContainer1.Size = new System.Drawing.Size(264, 679);
            this.splitContainer1.SplitterDistance = 134;
            this.splitContainer1.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.btn_cassetName, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbl_cassetState, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(264, 134);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // btn_cassetName
            // 
            this.btn_cassetName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btn_cassetName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_cassetName.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_cassetName.Location = new System.Drawing.Point(3, 3);
            this.btn_cassetName.Name = "btn_cassetName";
            this.btn_cassetName.Size = new System.Drawing.Size(258, 45);
            this.btn_cassetName.TabIndex = 0;
            this.btn_cassetName.Text = "料盒1";
            this.btn_cassetName.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32.94574F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 67.05426F));
            this.tableLayoutPanel2.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.lbl_opID, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.lbl_waferSize, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.lbl_recipeName, 1, 2);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 76);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(258, 55);
            this.tableLayoutPanel2.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("宋体", 12F);
            this.label3.Location = new System.Drawing.Point(3, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 19);
            this.label3.TabIndex = 3;
            this.label3.Text = "配方名:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_opID
            // 
            this.lbl_opID.AutoSize = true;
            this.lbl_opID.BackColor = System.Drawing.SystemColors.HighlightText;
            this.lbl_opID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_opID.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_opID.Location = new System.Drawing.Point(88, 0);
            this.lbl_opID.Name = "lbl_opID";
            this.lbl_opID.Size = new System.Drawing.Size(167, 18);
            this.lbl_opID.TabIndex = 1;
            this.lbl_opID.Text = "NONE";
            this.lbl_opID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("宋体", 12F);
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "OPID:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("宋体", 12F);
            this.label2.Location = new System.Drawing.Point(3, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "尺寸:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_waferSize
            // 
            this.lbl_waferSize.AutoSize = true;
            this.lbl_waferSize.BackColor = System.Drawing.SystemColors.HighlightText;
            this.lbl_waferSize.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_waferSize.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_waferSize.Location = new System.Drawing.Point(88, 18);
            this.lbl_waferSize.Name = "lbl_waferSize";
            this.lbl_waferSize.Size = new System.Drawing.Size(167, 18);
            this.lbl_waferSize.TabIndex = 4;
            this.lbl_waferSize.Text = "NONE";
            this.lbl_waferSize.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_recipeName
            // 
            this.lbl_recipeName.AutoSize = true;
            this.lbl_recipeName.BackColor = System.Drawing.SystemColors.HighlightText;
            this.lbl_recipeName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_recipeName.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_recipeName.Location = new System.Drawing.Point(88, 36);
            this.lbl_recipeName.Name = "lbl_recipeName";
            this.lbl_recipeName.Size = new System.Drawing.Size(167, 19);
            this.lbl_recipeName.TabIndex = 5;
            this.lbl_recipeName.Text = "NONE";
            this.lbl_recipeName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_cassetState
            // 
            this.lbl_cassetState.AutoSize = true;
            this.lbl_cassetState.BackColor = System.Drawing.Color.IndianRed;
            this.lbl_cassetState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_cassetState.Font = new System.Drawing.Font("宋体", 12F);
            this.lbl_cassetState.Location = new System.Drawing.Point(3, 51);
            this.lbl_cassetState.Name = "lbl_cassetState";
            this.lbl_cassetState.Size = new System.Drawing.Size(258, 22);
            this.lbl_cassetState.TabIndex = 3;
            this.lbl_cassetState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtgv_wafers
            // 
            this.dtgv_wafers.AllowUserToAddRows = false;
            this.dtgv_wafers.AllowUserToDeleteRows = false;
            this.dtgv_wafers.AllowUserToResizeColumns = false;
            this.dtgv_wafers.AllowUserToResizeRows = false;
            this.dtgv_wafers.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dtgv_wafers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised;
            this.dtgv_wafers.ColumnHeadersHeight = 50;
            this.dtgv_wafers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dtgv_wafers.ColumnHeadersVisible = false;
            this.dtgv_wafers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_inspect,
            this.col_waferID,
            this.col_JudgeMes,
            this.col_check,
            this.col_statue});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgv_wafers.DefaultCellStyle = dataGridViewCellStyle3;
            this.dtgv_wafers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_wafers.GridColor = System.Drawing.Color.Maroon;
            this.dtgv_wafers.Location = new System.Drawing.Point(0, 0);
            this.dtgv_wafers.MultiSelect = false;
            this.dtgv_wafers.Name = "dtgv_wafers";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.DeepSkyBlue;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgv_wafers.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dtgv_wafers.RowHeadersVisible = false;
            this.dtgv_wafers.RowHeadersWidth = 51;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgv_wafers.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dtgv_wafers.RowTemplate.Height = 23;
            this.dtgv_wafers.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.dtgv_wafers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgv_wafers.Size = new System.Drawing.Size(264, 541);
            this.dtgv_wafers.TabIndex = 0;
            this.dtgv_wafers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_wafers_CellClick);
            this.dtgv_wafers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgv_wafers_CellContentClick);
            this.dtgv_wafers.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dtgv_wafers_DataBindingComplete);
            // 
            // col_inspect
            // 
            this.col_inspect.DataPropertyName = "isInspect";
            this.col_inspect.FalseValue = "false";
            this.col_inspect.HeaderText = "检";
            this.col_inspect.IndeterminateValue = "false";
            this.col_inspect.MinimumWidth = 6;
            this.col_inspect.Name = "col_inspect";
            this.col_inspect.TrueValue = "true";
            this.col_inspect.Width = 125;
            // 
            // col_waferID
            // 
            this.col_waferID.DataPropertyName = "WaferID";
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.col_waferID.DefaultCellStyle = dataGridViewCellStyle1;
            this.col_waferID.HeaderText = "料片ID";
            this.col_waferID.MinimumWidth = 6;
            this.col_waferID.Name = "col_waferID";
            this.col_waferID.ReadOnly = true;
            this.col_waferID.Width = 125;
            // 
            // col_JudgeMes
            // 
            this.col_JudgeMes.DataPropertyName = "JudgeMes";
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.col_JudgeMes.DefaultCellStyle = dataGridViewCellStyle2;
            this.col_JudgeMes.HeaderText = "判断信息";
            this.col_JudgeMes.MinimumWidth = 6;
            this.col_JudgeMes.Name = "col_JudgeMes";
            this.col_JudgeMes.ReadOnly = true;
            this.col_JudgeMes.Width = 125;
            // 
            // col_check
            // 
            this.col_check.DataPropertyName = "isCheck";
            this.col_check.FalseValue = "false";
            this.col_check.HeaderText = "启";
            this.col_check.IndeterminateValue = "false";
            this.col_check.MinimumWidth = 6;
            this.col_check.Name = "col_check";
            this.col_check.TrueValue = "true";
            this.col_check.Width = 50;
            // 
            // col_statue
            // 
            this.col_statue.DataPropertyName = "statue";
            this.col_statue.HeaderText = "状态";
            this.col_statue.MinimumWidth = 6;
            this.col_statue.Name = "col_statue";
            this.col_statue.ReadOnly = true;
            this.col_statue.Visible = false;
            this.col_statue.Width = 125;
            // 
            // CassetUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuBar;
            this.Controls.Add(this.panel1);
            this.Name = "CassetUI";
            this.Size = new System.Drawing.Size(268, 683);
            this.Load += new System.EventHandler(this.CassetUI_Load);
            this.Enter += new System.EventHandler(this.CassetUI_Enter);
            this.Resize += new System.EventHandler(this.CassetUI_Resize);
            this.ctms_waferOpera.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_wafers)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip ctms_waferOpera;
        private System.Windows.Forms.ToolStripMenuItem 取片ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 放片ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 寻边OCRToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 寻边载台ToolStripMenuItem;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btn_cassetName;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl_opID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_waferSize;
        private System.Windows.Forms.Label lbl_recipeName;
        private System.Windows.Forms.Label lbl_cassetState;
        private System.Windows.Forms.DataGridView dtgv_wafers;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_inspect;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_waferID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_JudgeMes;
        private System.Windows.Forms.DataGridViewCheckBoxColumn col_check;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_statue;
    }
}
