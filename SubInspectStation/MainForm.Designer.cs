namespace SubInspectStation
{
    partial class MainForm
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
            this.btn_del = new System.Windows.Forms.Button();
            this.cbx_stationType = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_staionName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_add = new System.Windows.Forms.Button();
            this.lbx_stations = new System.Windows.Forms.ListBox();
            this.gbx_station = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_mulitCameraJudge = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ppgt_stationParam = new System.Windows.Forms.PropertyGrid();
            this.btn_cameraCalibration = new System.Windows.Forms.Button();
            this.btn_save = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_del
            // 
            this.btn_del.Location = new System.Drawing.Point(9, 309);
            this.btn_del.Margin = new System.Windows.Forms.Padding(2);
            this.btn_del.Name = "btn_del";
            this.btn_del.Size = new System.Drawing.Size(154, 24);
            this.btn_del.TabIndex = 6;
            this.btn_del.Text = "删除";
            this.btn_del.UseVisualStyleBackColor = true;
            this.btn_del.Click += new System.EventHandler(this.btn_del_Click);
            // 
            // cbx_stationType
            // 
            this.cbx_stationType.FormattingEnabled = true;
            this.cbx_stationType.Location = new System.Drawing.Point(37, 258);
            this.cbx_stationType.Margin = new System.Windows.Forms.Padding(2);
            this.cbx_stationType.Name = "cbx_stationType";
            this.cbx_stationType.Size = new System.Drawing.Size(128, 20);
            this.cbx_stationType.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(4, 261);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 12);
            this.label2.TabIndex = 4;
            this.label2.Text = "类型:";
            // 
            // txt_staionName
            // 
            this.txt_staionName.Location = new System.Drawing.Point(37, 226);
            this.txt_staionName.Margin = new System.Windows.Forms.Padding(2);
            this.txt_staionName.Name = "txt_staionName";
            this.txt_staionName.Size = new System.Drawing.Size(128, 21);
            this.txt_staionName.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 229);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "名称:";
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(9, 282);
            this.btn_add.Margin = new System.Windows.Forms.Padding(2);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(154, 23);
            this.btn_add.TabIndex = 1;
            this.btn_add.Text = "添加";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // lbx_stations
            // 
            this.lbx_stations.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbx_stations.FormattingEnabled = true;
            this.lbx_stations.ItemHeight = 12;
            this.lbx_stations.Location = new System.Drawing.Point(0, 0);
            this.lbx_stations.Margin = new System.Windows.Forms.Padding(2);
            this.lbx_stations.Name = "lbx_stations";
            this.lbx_stations.Size = new System.Drawing.Size(167, 220);
            this.lbx_stations.TabIndex = 0;
            this.lbx_stations.SelectedIndexChanged += new System.EventHandler(this.lbx_stations_SelectedIndexChanged);
            // 
            // gbx_station
            // 
            this.gbx_station.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_station.Location = new System.Drawing.Point(177, 2);
            this.gbx_station.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_station.Name = "gbx_station";
            this.gbx_station.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_station.Size = new System.Drawing.Size(1414, 895);
            this.gbx_station.TabIndex = 0;
            this.gbx_station.TabStop = false;
            this.gbx_station.Text = "工作台";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 175F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.gbx_station, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1593, 899);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tableLayoutPanel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(2, 2);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(171, 895);
            this.panel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.btn_mulitCameraJudge, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.panel2, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.groupBox1, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.btn_cameraCalibration, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.btn_save, 0, 4);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 350F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(171, 895);
            this.tableLayoutPanel2.TabIndex = 8;
            // 
            // btn_mulitCameraJudge
            // 
            this.btn_mulitCameraJudge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_mulitCameraJudge.Location = new System.Drawing.Point(2, 793);
            this.btn_mulitCameraJudge.Margin = new System.Windows.Forms.Padding(2);
            this.btn_mulitCameraJudge.Name = "btn_mulitCameraJudge";
            this.btn_mulitCameraJudge.Size = new System.Drawing.Size(167, 36);
            this.btn_mulitCameraJudge.TabIndex = 9;
            this.btn_mulitCameraJudge.Text = "多相机标定";
            this.btn_mulitCameraJudge.UseVisualStyleBackColor = true;
            this.btn_mulitCameraJudge.Click += new System.EventHandler(this.btn_mulitCameraJudge_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.txt_staionName);
            this.panel2.Controls.Add(this.lbx_stations);
            this.panel2.Controls.Add(this.btn_del);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.btn_add);
            this.panel2.Controls.Add(this.cbx_stationType);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(2, 2);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(167, 346);
            this.panel2.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ppgt_stationParam);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(2, 352);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(167, 397);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "工作台参数";
            // 
            // ppgt_stationParam
            // 
            this.ppgt_stationParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_stationParam.Location = new System.Drawing.Point(2, 16);
            this.ppgt_stationParam.Margin = new System.Windows.Forms.Padding(2);
            this.ppgt_stationParam.Name = "ppgt_stationParam";
            this.ppgt_stationParam.Size = new System.Drawing.Size(163, 379);
            this.ppgt_stationParam.TabIndex = 8;
            // 
            // btn_cameraCalibration
            // 
            this.btn_cameraCalibration.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_cameraCalibration.Location = new System.Drawing.Point(2, 753);
            this.btn_cameraCalibration.Margin = new System.Windows.Forms.Padding(2);
            this.btn_cameraCalibration.Name = "btn_cameraCalibration";
            this.btn_cameraCalibration.Size = new System.Drawing.Size(167, 36);
            this.btn_cameraCalibration.TabIndex = 8;
            this.btn_cameraCalibration.Text = "主副相机校准";
            this.btn_cameraCalibration.UseVisualStyleBackColor = true;
            this.btn_cameraCalibration.Click += new System.EventHandler(this.Btn_cameraCalibration_Click);
            // 
            // btn_save
            // 
            this.btn_save.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_save.Location = new System.Drawing.Point(2, 833);
            this.btn_save.Margin = new System.Windows.Forms.Padding(2);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(167, 60);
            this.btn_save.TabIndex = 7;
            this.btn_save.Text = "保存参数";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click_1);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1593, 899);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox txt_staionName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.ListBox lbx_stations;
        private System.Windows.Forms.Button btn_del;
        private System.Windows.Forms.ComboBox cbx_stationType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox gbx_station;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.PropertyGrid ppgt_stationParam;
        private System.Windows.Forms.Button btn_cameraCalibration;
        private System.Windows.Forms.Button btn_mulitCameraJudge;
    }
}

