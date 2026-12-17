
namespace MachineRunState
{
    partial class FormMachineStateData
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

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_dowmTime = new System.Windows.Forms.Label();
            this.lbl_equipStatusChangeTime = new System.Windows.Forms.Label();
            this.lbl_ProStatus = new System.Windows.Forms.Label();
            this.lbl_equipStatus = new System.Windows.Forms.Label();
            this.lbl_warnNum = new System.Windows.Forms.Label();
            this.lbl_mapNGNum = new System.Windows.Forms.Label();
            this.lbl_AOING = new System.Windows.Forms.Label();
            this.lbl_AOIOK = new System.Windows.Forms.Label();
            this.lbl_AOITotal = new System.Windows.Forms.Label();
            this.lbl_ProOpenTime = new System.Windows.Forms.Label();
            this.lbl_warnTime = new System.Windows.Forms.Label();
            this.lbl_waitTime = new System.Windows.Forms.Label();
            this.lbl_stopTime = new System.Windows.Forms.Label();
            this.btn_resetCount = new System.Windows.Forms.Button();
            this.btn_resetTime = new System.Windows.Forms.Button();
            this.btn_update = new System.Windows.Forms.Button();
            this.lbl_manaulTime = new System.Windows.Forms.Label();
            this.lbl_autoRunTime = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dtgv_peocessData = new System.Windows.Forms.DataGridView();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.dtgv_waferRecord = new System.Windows.Forms.DataGridView();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
            this.col_index = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Mes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_startTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_endTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.WaferID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_peocessData)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_waferRecord)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_dowmTime
            // 
            this.lbl_dowmTime.AutoSize = true;
            this.lbl_dowmTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_dowmTime.Location = new System.Drawing.Point(3, 285);
            this.lbl_dowmTime.Name = "lbl_dowmTime";
            this.lbl_dowmTime.Size = new System.Drawing.Size(278, 57);
            this.lbl_dowmTime.TabIndex = 16;
            this.lbl_dowmTime.Text = "宕机时间:";
            this.lbl_dowmTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_equipStatusChangeTime
            // 
            this.lbl_equipStatusChangeTime.AutoSize = true;
            this.lbl_equipStatusChangeTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_equipStatusChangeTime.Location = new System.Drawing.Point(3, 399);
            this.lbl_equipStatusChangeTime.Name = "lbl_equipStatusChangeTime";
            this.lbl_equipStatusChangeTime.Size = new System.Drawing.Size(278, 57);
            this.lbl_equipStatusChangeTime.TabIndex = 14;
            this.lbl_equipStatusChangeTime.Text = "机台状态切换时间:";
            this.lbl_equipStatusChangeTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_ProStatus
            // 
            this.lbl_ProStatus.AutoSize = true;
            this.lbl_ProStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_ProStatus.Location = new System.Drawing.Point(287, 456);
            this.lbl_ProStatus.Name = "lbl_ProStatus";
            this.lbl_ProStatus.Size = new System.Drawing.Size(506, 65);
            this.lbl_ProStatus.TabIndex = 13;
            this.lbl_ProStatus.Text = "软件状态:";
            this.lbl_ProStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_equipStatus
            // 
            this.lbl_equipStatus.AutoSize = true;
            this.lbl_equipStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_equipStatus.Location = new System.Drawing.Point(3, 456);
            this.lbl_equipStatus.Name = "lbl_equipStatus";
            this.lbl_equipStatus.Size = new System.Drawing.Size(278, 65);
            this.lbl_equipStatus.TabIndex = 12;
            this.lbl_equipStatus.Text = "机台状态:";
            this.lbl_equipStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_warnNum
            // 
            this.lbl_warnNum.AutoSize = true;
            this.lbl_warnNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_warnNum.Location = new System.Drawing.Point(287, 228);
            this.lbl_warnNum.Name = "lbl_warnNum";
            this.lbl_warnNum.Size = new System.Drawing.Size(506, 57);
            this.lbl_warnNum.TabIndex = 11;
            this.lbl_warnNum.Text = "报警次数:";
            this.lbl_warnNum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_mapNGNum
            // 
            this.lbl_mapNGNum.AutoSize = true;
            this.lbl_mapNGNum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_mapNGNum.Location = new System.Drawing.Point(287, 171);
            this.lbl_mapNGNum.Name = "lbl_mapNGNum";
            this.lbl_mapNGNum.Size = new System.Drawing.Size(506, 57);
            this.lbl_mapNGNum.TabIndex = 10;
            this.lbl_mapNGNum.Text = "AOIMapNG数:";
            this.lbl_mapNGNum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_AOING
            // 
            this.lbl_AOING.AutoSize = true;
            this.lbl_AOING.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_AOING.Location = new System.Drawing.Point(287, 114);
            this.lbl_AOING.Name = "lbl_AOING";
            this.lbl_AOING.Size = new System.Drawing.Size(506, 57);
            this.lbl_AOING.TabIndex = 9;
            this.lbl_AOING.Text = "AOING数:";
            this.lbl_AOING.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_AOIOK
            // 
            this.lbl_AOIOK.AutoSize = true;
            this.lbl_AOIOK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_AOIOK.Location = new System.Drawing.Point(287, 57);
            this.lbl_AOIOK.Name = "lbl_AOIOK";
            this.lbl_AOIOK.Size = new System.Drawing.Size(506, 57);
            this.lbl_AOIOK.TabIndex = 8;
            this.lbl_AOIOK.Text = "AOIOK数:";
            this.lbl_AOIOK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_AOITotal
            // 
            this.lbl_AOITotal.AutoSize = true;
            this.lbl_AOITotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_AOITotal.Location = new System.Drawing.Point(287, 0);
            this.lbl_AOITotal.Name = "lbl_AOITotal";
            this.lbl_AOITotal.Size = new System.Drawing.Size(506, 57);
            this.lbl_AOITotal.TabIndex = 7;
            this.lbl_AOITotal.Text = "AOI总数:";
            this.lbl_AOITotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_ProOpenTime
            // 
            this.lbl_ProOpenTime.AutoSize = true;
            this.lbl_ProOpenTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_ProOpenTime.Location = new System.Drawing.Point(3, 342);
            this.lbl_ProOpenTime.Name = "lbl_ProOpenTime";
            this.lbl_ProOpenTime.Size = new System.Drawing.Size(278, 57);
            this.lbl_ProOpenTime.TabIndex = 5;
            this.lbl_ProOpenTime.Text = "程序开启时间:";
            this.lbl_ProOpenTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_warnTime
            // 
            this.lbl_warnTime.AutoSize = true;
            this.lbl_warnTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_warnTime.Location = new System.Drawing.Point(3, 228);
            this.lbl_warnTime.Name = "lbl_warnTime";
            this.lbl_warnTime.Size = new System.Drawing.Size(278, 57);
            this.lbl_warnTime.TabIndex = 4;
            this.lbl_warnTime.Text = "报警时间:";
            this.lbl_warnTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_waitTime
            // 
            this.lbl_waitTime.AutoSize = true;
            this.lbl_waitTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_waitTime.Location = new System.Drawing.Point(3, 171);
            this.lbl_waitTime.Name = "lbl_waitTime";
            this.lbl_waitTime.Size = new System.Drawing.Size(278, 57);
            this.lbl_waitTime.TabIndex = 3;
            this.lbl_waitTime.Text = "等待时间:";
            this.lbl_waitTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_stopTime
            // 
            this.lbl_stopTime.AutoSize = true;
            this.lbl_stopTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_stopTime.Location = new System.Drawing.Point(3, 114);
            this.lbl_stopTime.Name = "lbl_stopTime";
            this.lbl_stopTime.Size = new System.Drawing.Size(278, 57);
            this.lbl_stopTime.TabIndex = 2;
            this.lbl_stopTime.Text = "停止时间:";
            this.lbl_stopTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_resetCount
            // 
            this.btn_resetCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_resetCount.Location = new System.Drawing.Point(268, 3);
            this.btn_resetCount.Name = "btn_resetCount";
            this.btn_resetCount.Size = new System.Drawing.Size(259, 64);
            this.btn_resetCount.TabIndex = 17;
            this.btn_resetCount.Text = "重新计数";
            this.btn_resetCount.UseVisualStyleBackColor = true;
            this.btn_resetCount.Click += new System.EventHandler(this.btn_resetCount_Click);
            // 
            // btn_resetTime
            // 
            this.btn_resetTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_resetTime.Location = new System.Drawing.Point(3, 3);
            this.btn_resetTime.Name = "btn_resetTime";
            this.btn_resetTime.Size = new System.Drawing.Size(259, 64);
            this.btn_resetTime.TabIndex = 15;
            this.btn_resetTime.Text = "重新计时";
            this.btn_resetTime.UseVisualStyleBackColor = true;
            this.btn_resetTime.Click += new System.EventHandler(this.btn_recount_Click);
            // 
            // btn_update
            // 
            this.btn_update.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_update.Location = new System.Drawing.Point(533, 3);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(260, 64);
            this.btn_update.TabIndex = 1;
            this.btn_update.Text = "更新数据";
            this.btn_update.UseVisualStyleBackColor = true;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // lbl_manaulTime
            // 
            this.lbl_manaulTime.AutoSize = true;
            this.lbl_manaulTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_manaulTime.Location = new System.Drawing.Point(3, 57);
            this.lbl_manaulTime.Name = "lbl_manaulTime";
            this.lbl_manaulTime.Size = new System.Drawing.Size(278, 57);
            this.lbl_manaulTime.TabIndex = 6;
            this.lbl_manaulTime.Text = "手动运行时间:";
            this.lbl_manaulTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_autoRunTime
            // 
            this.lbl_autoRunTime.AutoSize = true;
            this.lbl_autoRunTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_autoRunTime.Location = new System.Drawing.Point(3, 0);
            this.lbl_autoRunTime.Name = "lbl_autoRunTime";
            this.lbl_autoRunTime.Size = new System.Drawing.Size(278, 57);
            this.lbl_autoRunTime.TabIndex = 0;
            this.lbl_autoRunTime.Text = "自动运行时间:";
            this.lbl_autoRunTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.77332F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64.22668F));
            this.tableLayoutPanel1.Controls.Add(this.lbl_ProStatus, 1, 8);
            this.tableLayoutPanel1.Controls.Add(this.lbl_equipStatusChangeTime, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.lbl_equipStatus, 0, 8);
            this.tableLayoutPanel1.Controls.Add(this.lbl_dowmTime, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.lbl_autoRunTime, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lbl_manaulTime, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbl_ProOpenTime, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.lbl_warnNum, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.lbl_stopTime, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbl_mapNGNum, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbl_waitTime, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lbl_AOING, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.lbl_warnTime, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.lbl_AOIOK, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lbl_AOITotal, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 1, 5);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 9;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.11111F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(796, 521);
            this.tableLayoutPanel1.TabIndex = 24;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dtgv_peocessData);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(287, 288);
            this.panel1.Name = "panel1";
            this.tableLayoutPanel1.SetRowSpan(this.panel1, 3);
            this.panel1.Size = new System.Drawing.Size(506, 165);
            this.panel1.TabIndex = 17;
            // 
            // dtgv_peocessData
            // 
            this.dtgv_peocessData.AllowUserToAddRows = false;
            this.dtgv_peocessData.AllowUserToDeleteRows = false;
            this.dtgv_peocessData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_peocessData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_index,
            this.col_status,
            this.Mes,
            this.col_startTime,
            this.col_endTime,
            this.WaferID});
            this.dtgv_peocessData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_peocessData.Location = new System.Drawing.Point(0, 0);
            this.dtgv_peocessData.Name = "dtgv_peocessData";
            this.dtgv_peocessData.ReadOnly = true;
            this.dtgv_peocessData.RowHeadersVisible = false;
            this.dtgv_peocessData.RowTemplate.Height = 23;
            this.dtgv_peocessData.Size = new System.Drawing.Size(506, 165);
            this.dtgv_peocessData.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 63.78078F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36.21922F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.dtgv_waferRecord, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 87.5F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.5F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1259, 603);
            this.tableLayoutPanel2.TabIndex = 25;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 3;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel3.Controls.Add(this.btn_resetTime, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.btn_update, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.btn_resetCount, 1, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 530);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(796, 70);
            this.tableLayoutPanel3.TabIndex = 25;
            // 
            // dtgv_waferRecord
            // 
            this.dtgv_waferRecord.AllowUserToAddRows = false;
            this.dtgv_waferRecord.AllowUserToDeleteRows = false;
            this.dtgv_waferRecord.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_waferRecord.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_waferRecord.Location = new System.Drawing.Point(805, 3);
            this.dtgv_waferRecord.Name = "dtgv_waferRecord";
            this.dtgv_waferRecord.ReadOnly = true;
            this.dtgv_waferRecord.RowTemplate.Height = 23;
            this.dtgv_waferRecord.Size = new System.Drawing.Size(451, 521);
            this.dtgv_waferRecord.TabIndex = 26;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.tableLayoutPanel2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.propertyGrid1);
            this.splitContainer1.Size = new System.Drawing.Size(1259, 802);
            this.splitContainer1.SplitterDistance = 603;
            this.splitContainer1.TabIndex = 26;
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid1.Location = new System.Drawing.Point(0, 0);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.Size = new System.Drawing.Size(1259, 195);
            this.propertyGrid1.TabIndex = 0;
            // 
            // col_index
            // 
            this.col_index.HeaderText = "Index";
            this.col_index.Name = "col_index";
            this.col_index.ReadOnly = true;
            this.col_index.Width = 50;
            // 
            // col_status
            // 
            this.col_status.HeaderText = "Status";
            this.col_status.Name = "col_status";
            this.col_status.ReadOnly = true;
            // 
            // Mes
            // 
            this.Mes.HeaderText = "信息";
            this.Mes.Name = "Mes";
            this.Mes.ReadOnly = true;
            // 
            // col_startTime
            // 
            this.col_startTime.HeaderText = "StartTime";
            this.col_startTime.Name = "col_startTime";
            this.col_startTime.ReadOnly = true;
            this.col_startTime.Width = 130;
            // 
            // col_endTime
            // 
            this.col_endTime.HeaderText = "EndTime";
            this.col_endTime.Name = "col_endTime";
            this.col_endTime.ReadOnly = true;
            this.col_endTime.Width = 130;
            // 
            // WaferID
            // 
            this.WaferID.HeaderText = "ID";
            this.WaferID.Name = "WaferID";
            this.WaferID.ReadOnly = true;
            // 
            // FormMachineStateData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1259, 802);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormMachineStateData";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMachineStateData_FormClosing);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_peocessData)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_waferRecord)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_resetCount;
        private System.Windows.Forms.Label lbl_dowmTime;
        private System.Windows.Forms.Button btn_resetTime;
        private System.Windows.Forms.Label lbl_equipStatusChangeTime;
        private System.Windows.Forms.Button btn_update;
        private System.Windows.Forms.Label lbl_ProStatus;
        private System.Windows.Forms.Label lbl_equipStatus;
        private System.Windows.Forms.Label lbl_warnNum;
        private System.Windows.Forms.Label lbl_mapNGNum;
        private System.Windows.Forms.Label lbl_AOING;
        private System.Windows.Forms.Label lbl_AOIOK;
        private System.Windows.Forms.Label lbl_AOITotal;
        private System.Windows.Forms.Label lbl_manaulTime;
        private System.Windows.Forms.Label lbl_ProOpenTime;
        private System.Windows.Forms.Label lbl_warnTime;
        private System.Windows.Forms.Label lbl_waitTime;
        private System.Windows.Forms.Label lbl_stopTime;
        private System.Windows.Forms.Label lbl_autoRunTime;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.PropertyGrid propertyGrid1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dtgv_peocessData;
        private System.Windows.Forms.DataGridView dtgv_waferRecord;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_index;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Mes;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_startTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_endTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn WaferID;
    }
}

