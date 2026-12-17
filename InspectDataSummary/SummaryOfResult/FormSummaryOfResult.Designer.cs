
namespace InspectDataSummary
{
    partial class FormSummaryOfResult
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
            this.dataGridView_WaferDatas = new System.Windows.Forms.DataGridView();
            this.ctms_wafer = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.重新检测ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.获取详细ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.删除ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cbx_useSaveNGNum = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpk_timeEnd = new System.Windows.Forms.DateTimePicker();
            this.dtpk_timeStart = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.nud_imgSaveNum = new System.Windows.Forms.NumericUpDown();
            this.button_Delete = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.建立差异模板ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_WaferDatas)).BeginInit();
            this.ctms_wafer.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_imgSaveNum)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView_WaferDatas
            // 
            this.dataGridView_WaferDatas.AllowUserToAddRows = false;
            this.dataGridView_WaferDatas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_WaferDatas.ContextMenuStrip = this.ctms_wafer;
            this.dataGridView_WaferDatas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_WaferDatas.Location = new System.Drawing.Point(3, 43);
            this.dataGridView_WaferDatas.Name = "dataGridView_WaferDatas";
            this.dataGridView_WaferDatas.RowHeadersWidth = 20;
            this.dataGridView_WaferDatas.RowTemplate.Height = 23;
            this.dataGridView_WaferDatas.Size = new System.Drawing.Size(892, 531);
            this.dataGridView_WaferDatas.TabIndex = 1;
            this.dataGridView_WaferDatas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_WaferDatas_CellClick);
            // 
            // ctms_wafer
            // 
            this.ctms_wafer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.重新检测ToolStripMenuItem,
            this.获取详细ToolStripMenuItem,
            this.删除ToolStripMenuItem,
            this.建立差异模板ToolStripMenuItem});
            this.ctms_wafer.Name = "ctms_wafer";
            this.ctms_wafer.Size = new System.Drawing.Size(153, 114);
            // 
            // 重新检测ToolStripMenuItem
            // 
            this.重新检测ToolStripMenuItem.Name = "重新检测ToolStripMenuItem";
            this.重新检测ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.重新检测ToolStripMenuItem.Text = "重新检测";
            this.重新检测ToolStripMenuItem.Click += new System.EventHandler(this.重新检测ToolStripMenuItem_Click);
            // 
            // 获取详细ToolStripMenuItem
            // 
            this.获取详细ToolStripMenuItem.Name = "获取详细ToolStripMenuItem";
            this.获取详细ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.获取详细ToolStripMenuItem.Text = "获取详细";
            this.获取详细ToolStripMenuItem.Click += new System.EventHandler(this.获取详细ToolStripMenuItem_Click);
            // 
            // 删除ToolStripMenuItem
            // 
            this.删除ToolStripMenuItem.Name = "删除ToolStripMenuItem";
            this.删除ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.删除ToolStripMenuItem.Text = "删除";
            this.删除ToolStripMenuItem.Click += new System.EventHandler(this.删除ToolStripMenuItem_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.cbx_useSaveNGNum);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.dtpk_timeEnd);
            this.panel2.Controls.Add(this.dtpk_timeStart);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.nud_imgSaveNum);
            this.panel2.Controls.Add(this.button_Delete);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(892, 34);
            this.panel2.TabIndex = 2;
            // 
            // cbx_useSaveNGNum
            // 
            this.cbx_useSaveNGNum.AutoSize = true;
            this.cbx_useSaveNGNum.Location = new System.Drawing.Point(216, 11);
            this.cbx_useSaveNGNum.Name = "cbx_useSaveNGNum";
            this.cbx_useSaveNGNum.Size = new System.Drawing.Size(15, 14);
            this.cbx_useSaveNGNum.TabIndex = 11;
            this.cbx_useSaveNGNum.UseVisualStyleBackColor = true;
            this.cbx_useSaveNGNum.CheckedChanged += new System.EventHandler(this.Cbx_useSaveNGNum_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(438, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(11, 12);
            this.label3.TabIndex = 10;
            this.label3.Text = "-";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(235, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 12);
            this.label2.TabIndex = 9;
            this.label2.Text = "存NG时间段:";
            this.label2.Click += new System.EventHandler(this.Label2_Click);
            // 
            // dtpk_timeEnd
            // 
            this.dtpk_timeEnd.CustomFormat = "HH:mm:ss";
            this.dtpk_timeEnd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpk_timeEnd.Location = new System.Drawing.Point(457, 9);
            this.dtpk_timeEnd.Name = "dtpk_timeEnd";
            this.dtpk_timeEnd.ShowUpDown = true;
            this.dtpk_timeEnd.Size = new System.Drawing.Size(111, 21);
            this.dtpk_timeEnd.TabIndex = 8;
            this.dtpk_timeEnd.ValueChanged += new System.EventHandler(this.Dtpk_timeEnd_ValueChanged);
            // 
            // dtpk_timeStart
            // 
            this.dtpk_timeStart.CustomFormat = "HH:mm:ss";
            this.dtpk_timeStart.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpk_timeStart.Location = new System.Drawing.Point(309, 9);
            this.dtpk_timeStart.Name = "dtpk_timeStart";
            this.dtpk_timeStart.ShowUpDown = true;
            this.dtpk_timeStart.Size = new System.Drawing.Size(122, 21);
            this.dtpk_timeStart.TabIndex = 7;
            this.dtpk_timeStart.Value = new System.DateTime(2022, 8, 28, 16, 36, 0, 0);
            this.dtpk_timeStart.ValueChanged += new System.EventHandler(this.Dtpk_timeStart_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 12);
            this.label1.TabIndex = 6;
            this.label1.Text = "保存原图总数:";
            // 
            // nud_imgSaveNum
            // 
            this.nud_imgSaveNum.Location = new System.Drawing.Point(92, 9);
            this.nud_imgSaveNum.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.nud_imgSaveNum.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nud_imgSaveNum.Name = "nud_imgSaveNum";
            this.nud_imgSaveNum.Size = new System.Drawing.Size(80, 21);
            this.nud_imgSaveNum.TabIndex = 5;
            this.nud_imgSaveNum.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nud_imgSaveNum.ValueChanged += new System.EventHandler(this.Nud_imgSaveNum_ValueChanged);
            // 
            // button_Delete
            // 
            this.button_Delete.Dock = System.Windows.Forms.DockStyle.Right;
            this.button_Delete.Location = new System.Drawing.Point(797, 0);
            this.button_Delete.Name = "button_Delete";
            this.button_Delete.Size = new System.Drawing.Size(95, 34);
            this.button_Delete.TabIndex = 1;
            this.button_Delete.Text = "删除所有";
            this.button_Delete.UseVisualStyleBackColor = true;
            this.button_Delete.Click += new System.EventHandler(this.button_Delete_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.dataGridView_WaferDatas, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 7.105719F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 92.89428F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(898, 577);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // 建立差异模板ToolStripMenuItem
            // 
            this.建立差异模板ToolStripMenuItem.Name = "建立差异模板ToolStripMenuItem";
            this.建立差异模板ToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.建立差异模板ToolStripMenuItem.Text = "建立差异模板";
            this.建立差异模板ToolStripMenuItem.Click += new System.EventHandler(this.建立差异模板ToolStripMenuItem_Click);
            // 
            // FormSummaryOfResult
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FormSummaryOfResult";
            this.Size = new System.Drawing.Size(898, 577);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_WaferDatas)).EndInit();
            this.ctms_wafer.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_imgSaveNum)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView_WaferDatas;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button_Delete;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nud_imgSaveNum;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpk_timeEnd;
        private System.Windows.Forms.DateTimePicker dtpk_timeStart;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox cbx_useSaveNGNum;
        private System.Windows.Forms.ContextMenuStrip ctms_wafer;
        private System.Windows.Forms.ToolStripMenuItem 重新检测ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 获取详细ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 删除ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 建立差异模板ToolStripMenuItem;
    }
}
