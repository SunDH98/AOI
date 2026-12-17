namespace D_AOISystem.SummaryOfResult
{
    partial class WaferStatueForm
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_curInspectWafer = new System.Windows.Forms.Label();
            this.btn_exitCurSendWafer = new System.Windows.Forms.Button();
            this.btn_clearAll = new System.Windows.Forms.Button();
            this.btn_start = new System.Windows.Forms.Button();
            this.dataGridView_WaferDatas = new System.Windows.Forms.DataGridView();
            this.waferid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WaferStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CassertteNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LayerNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ImgWriteNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FinishNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SnapPosNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.snapPosAll = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IsFinishAll = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RecipeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ctms_wafer = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.删除ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.上移ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.下移ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.重新检测ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.获取详细ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.pbar_inspect = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_workWafer = new System.Windows.Forms.Label();
            this.lbl_inspectWafer = new System.Windows.Forms.Label();
            this.pbar_run = new System.Windows.Forms.ProgressBar();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_WaferDatas)).BeginInit();
            this.ctms_wafer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 83.50877F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.dataGridView_WaferDatas, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.05263F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 88.94737F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1176, 648);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lbl_curInspectWafer);
            this.panel1.Controls.Add(this.btn_exitCurSendWafer);
            this.panel1.Controls.Add(this.btn_clearAll);
            this.panel1.Controls.Add(this.btn_start);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1170, 65);
            this.panel1.TabIndex = 0;
            // 
            // lbl_curInspectWafer
            // 
            this.lbl_curInspectWafer.AutoSize = true;
            this.lbl_curInspectWafer.Font = new System.Drawing.Font("宋体", 15F);
            this.lbl_curInspectWafer.Location = new System.Drawing.Point(97, 15);
            this.lbl_curInspectWafer.Name = "lbl_curInspectWafer";
            this.lbl_curInspectWafer.Size = new System.Drawing.Size(49, 20);
            this.lbl_curInspectWafer.TabIndex = 10;
            this.lbl_curInspectWafer.Text = "NULL";
            // 
            // btn_exitCurSendWafer
            // 
            this.btn_exitCurSendWafer.Location = new System.Drawing.Point(280, 10);
            this.btn_exitCurSendWafer.Name = "btn_exitCurSendWafer";
            this.btn_exitCurSendWafer.Size = new System.Drawing.Size(115, 37);
            this.btn_exitCurSendWafer.TabIndex = 9;
            this.btn_exitCurSendWafer.Text = "退出Wafer";
            this.btn_exitCurSendWafer.UseVisualStyleBackColor = true;
            this.btn_exitCurSendWafer.Click += new System.EventHandler(this.btn_exitCurSendWafer_Click);
            // 
            // btn_clearAll
            // 
            this.btn_clearAll.Location = new System.Drawing.Point(764, 10);
            this.btn_clearAll.Name = "btn_clearAll";
            this.btn_clearAll.Size = new System.Drawing.Size(75, 37);
            this.btn_clearAll.TabIndex = 7;
            this.btn_clearAll.Text = "清空所有";
            this.btn_clearAll.UseVisualStyleBackColor = true;
            this.btn_clearAll.Click += new System.EventHandler(this.btn_delSelect_Click);
            // 
            // btn_start
            // 
            this.btn_start.BackColor = System.Drawing.Color.Red;
            this.btn_start.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btn_start.Location = new System.Drawing.Point(3, 3);
            this.btn_start.Name = "btn_start";
            this.btn_start.Size = new System.Drawing.Size(75, 50);
            this.btn_start.TabIndex = 4;
            this.btn_start.Text = "启动";
            this.btn_start.UseVisualStyleBackColor = false;
            this.btn_start.Click += new System.EventHandler(this.button5_Click);
            // 
            // dataGridView_WaferDatas
            // 
            this.dataGridView_WaferDatas.AllowUserToAddRows = false;
            this.dataGridView_WaferDatas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_WaferDatas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.waferid,
            this.WaferStatus,
            this.CassertteNo,
            this.LayerNo,
            this.ImgWriteNum,
            this.FinishNum,
            this.SnapPosNum,
            this.snapPosAll,
            this.IsFinishAll,
            this.RecipeName});
            this.dataGridView_WaferDatas.ContextMenuStrip = this.ctms_wafer;
            this.dataGridView_WaferDatas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_WaferDatas.Location = new System.Drawing.Point(3, 74);
            this.dataGridView_WaferDatas.Name = "dataGridView_WaferDatas";
            this.dataGridView_WaferDatas.ReadOnly = true;
            this.dataGridView_WaferDatas.RowHeadersWidth = 20;
            this.dataGridView_WaferDatas.RowTemplate.Height = 23;
            this.dataGridView_WaferDatas.Size = new System.Drawing.Size(1170, 571);
            this.dataGridView_WaferDatas.TabIndex = 2;
            this.dataGridView_WaferDatas.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView_WaferDatas.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_WaferDatas_CellDoubleClick);
            // 
            // waferid
            // 
            this.waferid.DataPropertyName = "WaferID";
            this.waferid.HeaderText = "片名";
            this.waferid.MinimumWidth = 6;
            this.waferid.Name = "waferid";
            this.waferid.ReadOnly = true;
            this.waferid.Width = 125;
            // 
            // WaferStatus
            // 
            this.WaferStatus.DataPropertyName = "Status";
            this.WaferStatus.HeaderText = "状态";
            this.WaferStatus.MinimumWidth = 6;
            this.WaferStatus.Name = "WaferStatus";
            this.WaferStatus.ReadOnly = true;
            this.WaferStatus.Width = 125;
            // 
            // CassertteNo
            // 
            this.CassertteNo.DataPropertyName = "CassertteNo";
            this.CassertteNo.HeaderText = "料框";
            this.CassertteNo.MinimumWidth = 6;
            this.CassertteNo.Name = "CassertteNo";
            this.CassertteNo.ReadOnly = true;
            this.CassertteNo.Width = 60;
            // 
            // LayerNo
            // 
            this.LayerNo.DataPropertyName = "LayerNo";
            this.LayerNo.HeaderText = "层号";
            this.LayerNo.MinimumWidth = 6;
            this.LayerNo.Name = "LayerNo";
            this.LayerNo.ReadOnly = true;
            this.LayerNo.Width = 60;
            // 
            // ImgWriteNum
            // 
            this.ImgWriteNum.DataPropertyName = "ImgWriteNum";
            this.ImgWriteNum.HeaderText = "存图数";
            this.ImgWriteNum.MinimumWidth = 6;
            this.ImgWriteNum.Name = "ImgWriteNum";
            this.ImgWriteNum.ReadOnly = true;
            this.ImgWriteNum.Width = 70;
            // 
            // FinishNum
            // 
            this.FinishNum.DataPropertyName = "FinishNum";
            this.FinishNum.HeaderText = "完成数";
            this.FinishNum.MinimumWidth = 6;
            this.FinishNum.Name = "FinishNum";
            this.FinishNum.ReadOnly = true;
            this.FinishNum.Width = 70;
            // 
            // SnapPosNum
            // 
            this.SnapPosNum.DataPropertyName = "SnapPosNum";
            this.SnapPosNum.HeaderText = "拍照数";
            this.SnapPosNum.MinimumWidth = 6;
            this.SnapPosNum.Name = "SnapPosNum";
            this.SnapPosNum.ReadOnly = true;
            this.SnapPosNum.Width = 70;
            // 
            // snapPosAll
            // 
            this.snapPosAll.DataPropertyName = "SnapPosAll";
            this.snapPosAll.HeaderText = "应拍数";
            this.snapPosAll.Name = "snapPosAll";
            this.snapPosAll.ReadOnly = true;
            // 
            // IsFinishAll
            // 
            this.IsFinishAll.DataPropertyName = "IsFinishAll";
            this.IsFinishAll.HeaderText = "完成？";
            this.IsFinishAll.MinimumWidth = 6;
            this.IsFinishAll.Name = "IsFinishAll";
            this.IsFinishAll.ReadOnly = true;
            this.IsFinishAll.Width = 70;
            // 
            // RecipeName
            // 
            this.RecipeName.DataPropertyName = "RecipeName";
            this.RecipeName.HeaderText = "档案名";
            this.RecipeName.MinimumWidth = 6;
            this.RecipeName.Name = "RecipeName";
            this.RecipeName.ReadOnly = true;
            this.RecipeName.Width = 80;
            // 
            // ctms_wafer
            // 
            this.ctms_wafer.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.删除ToolStripMenuItem,
            this.上移ToolStripMenuItem,
            this.下移ToolStripMenuItem,
            this.重新检测ToolStripMenuItem,
            this.获取详细ToolStripMenuItem});
            this.ctms_wafer.Name = "ctms_wafer";
            this.ctms_wafer.Size = new System.Drawing.Size(125, 114);
            // 
            // 删除ToolStripMenuItem
            // 
            this.删除ToolStripMenuItem.Name = "删除ToolStripMenuItem";
            this.删除ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.删除ToolStripMenuItem.Text = "删除";
            this.删除ToolStripMenuItem.Click += new System.EventHandler(this.删除ToolStripMenuItem_Click);
            // 
            // 上移ToolStripMenuItem
            // 
            this.上移ToolStripMenuItem.Name = "上移ToolStripMenuItem";
            this.上移ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.上移ToolStripMenuItem.Text = "上移";
            this.上移ToolStripMenuItem.Click += new System.EventHandler(this.上移ToolStripMenuItem_Click);
            // 
            // 下移ToolStripMenuItem
            // 
            this.下移ToolStripMenuItem.Name = "下移ToolStripMenuItem";
            this.下移ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.下移ToolStripMenuItem.Text = "下移";
            this.下移ToolStripMenuItem.Click += new System.EventHandler(this.下移ToolStripMenuItem_Click);
            // 
            // 重新检测ToolStripMenuItem
            // 
            this.重新检测ToolStripMenuItem.Name = "重新检测ToolStripMenuItem";
            this.重新检测ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.重新检测ToolStripMenuItem.Text = "重新检测";
            this.重新检测ToolStripMenuItem.Click += new System.EventHandler(this.重新检测ToolStripMenuItem_Click);
            // 
            // 获取详细ToolStripMenuItem
            // 
            this.获取详细ToolStripMenuItem.Name = "获取详细ToolStripMenuItem";
            this.获取详细ToolStripMenuItem.Size = new System.Drawing.Size(124, 22);
            this.获取详细ToolStripMenuItem.Text = "获取详细";
            this.获取详细ToolStripMenuItem.Click += new System.EventHandler(this.获取详细ToolStripMenuItem_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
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
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel2);
            this.splitContainer1.Size = new System.Drawing.Size(1176, 701);
            this.splitContainer1.SplitterDistance = 648;
            this.splitContainer1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75F));
            this.tableLayoutPanel2.Controls.Add(this.pbar_inspect, 2, 1);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.lbl_workWafer, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.lbl_inspectWafer, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.pbar_run, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1176, 49);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // pbar_inspect
            // 
            this.pbar_inspect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbar_inspect.Location = new System.Drawing.Point(296, 27);
            this.pbar_inspect.Name = "pbar_inspect";
            this.pbar_inspect.Size = new System.Drawing.Size(877, 19);
            this.pbar_inspect.TabIndex = 5;
            this.pbar_inspect.Value = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("宋体", 12F);
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "运动进度:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("宋体", 12F);
            this.label2.Location = new System.Drawing.Point(3, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "检测进度:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_workWafer
            // 
            this.lbl_workWafer.AutoSize = true;
            this.lbl_workWafer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_workWafer.Location = new System.Drawing.Point(97, 0);
            this.lbl_workWafer.Name = "lbl_workWafer";
            this.lbl_workWafer.Size = new System.Drawing.Size(193, 24);
            this.lbl_workWafer.TabIndex = 2;
            this.lbl_workWafer.Text = "ID";
            this.lbl_workWafer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_inspectWafer
            // 
            this.lbl_inspectWafer.AutoSize = true;
            this.lbl_inspectWafer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_inspectWafer.Location = new System.Drawing.Point(97, 24);
            this.lbl_inspectWafer.Name = "lbl_inspectWafer";
            this.lbl_inspectWafer.Size = new System.Drawing.Size(193, 25);
            this.lbl_inspectWafer.TabIndex = 3;
            this.lbl_inspectWafer.Text = "ID";
            this.lbl_inspectWafer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbar_run
            // 
            this.pbar_run.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbar_run.Location = new System.Drawing.Point(296, 3);
            this.pbar_run.Name = "pbar_run";
            this.pbar_run.Size = new System.Drawing.Size(877, 18);
            this.pbar_run.TabIndex = 4;
            this.pbar_run.Value = 1;
            // 
            // WaferStatueForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "WaferStatueForm";
            this.Size = new System.Drawing.Size(1176, 701);
            this.Load += new System.EventHandler(this.WaferStatueForm_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_WaferDatas)).EndInit();
            this.ctms_wafer.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView_WaferDatas;
        private System.Windows.Forms.Button btn_start;
        private System.Windows.Forms.Button btn_clearAll;
        private System.Windows.Forms.ContextMenuStrip ctms_wafer;
        private System.Windows.Forms.ToolStripMenuItem 删除ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 上移ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 下移ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 重新检测ToolStripMenuItem;
        private System.Windows.Forms.Label lbl_curInspectWafer;
        private System.Windows.Forms.Button btn_exitCurSendWafer;
        private System.Windows.Forms.ToolStripMenuItem 获取详细ToolStripMenuItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn waferid;
        private System.Windows.Forms.DataGridViewTextBoxColumn WaferStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn CassertteNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn LayerNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ImgWriteNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn FinishNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn SnapPosNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn snapPosAll;
        private System.Windows.Forms.DataGridViewTextBoxColumn IsFinishAll;
        private System.Windows.Forms.DataGridViewTextBoxColumn RecipeName;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.ProgressBar pbar_inspect;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_workWafer;
        private System.Windows.Forms.Label lbl_inspectWafer;
        private System.Windows.Forms.ProgressBar pbar_run;
    }
}
