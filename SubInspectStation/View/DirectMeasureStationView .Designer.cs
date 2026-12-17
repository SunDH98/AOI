using System.ComponentModel;

namespace SubInspectStation.View
{
    partial class DirectMeasureStationView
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
            if (disposing)
            {
                _DevicesCol._SubCameraOperator.CameraContinueShotControl(false);
                _DevicesCol._SubCameraOperator.UnsubscribeDisplay(DispSubImage);
                _DevicesCol._MainCameraOperator.CameraContinueShotControl(false);
                _DevicesCol._MainCameraOperator.UnsubscribeDisplay(DispMainImage);

                foreach (PublicFuctionMeth.ImageInfo item in _MainImages)
                {
                    item.Image.Dispose();
                }
                _MainImages.Clear();
                foreach (PublicFuctionMeth.ImageInfo item in _SubImage)
                {
                    item.Image.Dispose();
                }
                _SubImage.Clear();

                if (_CurCryWorkFuctionParam != null)
                {
                    _CurCryWorkFuctionParam._LightConfigs.ListChanged -= SubMeasureLightListChange;
                    _WorkerParam.MainLightConfigs.ListChanged -= MainLightTimesChange;
                }
            }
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tbp_measureCamera = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.button_SnapMeasure = new System.Windows.Forms.Button();
            this.hw_sub = new ViewWindow.HWindow_Final();
            this.button_ContinueMeasure = new System.Windows.Forms.Button();
            this.gbx_meaureImageChannel = new System.Windows.Forms.GroupBox();
            this.tbp_mainCamera = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.btn_test = new System.Windows.Forms.Button();
            this.btn_saveImage = new System.Windows.Forms.Button();
            this.hw_main = new ViewWindow.HWindow_Final();
            this.btn_continueMain = new System.Windows.Forms.Button();
            this.btn_snapMain = new System.Windows.Forms.Button();
            this.gbx_mainImageChannel = new System.Windows.Forms.GroupBox();
            this.btn_configMatch = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tbp_move = new System.Windows.Forms.TabPage();
            this.tbp_lightControl = new System.Windows.Forms.TabPage();
            this.tbp_fuction = new System.Windows.Forms.TabPage();
            this.gbx_stationParam = new System.Windows.Forms.GroupBox();
            this.ppgt_WorkerParam = new System.Windows.Forms.PropertyGrid();
            this.tbp_roateParam = new System.Windows.Forms.TabPage();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.ppgt_rotateParam = new System.Windows.Forms.PropertyGrid();
            this.btn_roateTest = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.cbx_enableMovePlat = new System.Windows.Forms.CheckBox();
            this.groupBox_MeasureMsg = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.dtgv_workPoints = new System.Windows.Forms.DataGridView();
            this.btn_showAll = new System.Windows.Forms.Button();
            this.lbl_curCol = new System.Windows.Forms.Label();
            this.lbl_curRow = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_addWorkPoint = new System.Windows.Forms.Button();
            this.btn_delWorkPoint = new System.Windows.Forms.Button();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.txt_cryFuctionName = new System.Windows.Forms.TextBox();
            this.lbx_cryFuction = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_delCryFuction = new System.Windows.Forms.Button();
            this.txt_cryFuctionBin = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btn_focusSet = new System.Windows.Forms.Button();
            this.btn_inspectSet = new System.Windows.Forms.Button();
            this.btn_addCryFuction = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ppgt_cryFuctionParam = new System.Windows.Forms.PropertyGrid();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button_SetGroupProperty = new System.Windows.Forms.Button();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.propertyGrid_GroupParam = new System.Windows.Forms.PropertyGrid();
            this.tabControl1.SuspendLayout();
            this.tbp_measureCamera.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tbp_mainCamera.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tbp_fuction.SuspendLayout();
            this.gbx_stationParam.SuspendLayout();
            this.tbp_roateParam.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.groupBox_MeasureMsg.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_workPoints)).BeginInit();
            this.groupBox7.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tbp_measureCamera);
            this.tabControl1.Controls.Add(this.tbp_mainCamera);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(347, 2);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(630, 979);
            this.tabControl1.TabIndex = 1;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tbp_measureCamera
            // 
            this.tbp_measureCamera.Controls.Add(this.tableLayoutPanel4);
            this.tbp_measureCamera.Location = new System.Drawing.Point(4, 22);
            this.tbp_measureCamera.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbp_measureCamera.Name = "tbp_measureCamera";
            this.tbp_measureCamera.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbp_measureCamera.Size = new System.Drawing.Size(622, 953);
            this.tbp_measureCamera.TabIndex = 0;
            this.tbp_measureCamera.Text = "副检相机";
            this.tbp_measureCamera.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 3;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Controls.Add(this.button_SnapMeasure, 1, 2);
            this.tableLayoutPanel4.Controls.Add(this.hw_sub, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.button_ContinueMeasure, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.gbx_meaureImageChannel, 0, 1);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(2, 2);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 3;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(618, 949);
            this.tableLayoutPanel4.TabIndex = 9;
            // 
            // button_SnapMeasure
            // 
            this.button_SnapMeasure.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_SnapMeasure.Location = new System.Drawing.Point(78, 904);
            this.button_SnapMeasure.Name = "button_SnapMeasure";
            this.button_SnapMeasure.Size = new System.Drawing.Size(69, 42);
            this.button_SnapMeasure.TabIndex = 5;
            this.button_SnapMeasure.Text = "单次取图";
            this.button_SnapMeasure.UseVisualStyleBackColor = true;
            this.button_SnapMeasure.Click += new System.EventHandler(this.button_SnapMeasure_Click);
            // 
            // hw_sub
            // 
            this.hw_sub.BackColor = System.Drawing.Color.Transparent;
            this.hw_sub.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel4.SetColumnSpan(this.hw_sub, 3);
            this.hw_sub.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hw_sub.IsbarVisible = true;
            this.hw_sub.Location = new System.Drawing.Point(0, 3);
            this.hw_sub.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.hw_sub.Name = "hw_sub";
            this.hw_sub.Size = new System.Drawing.Size(618, 850);
            this.hw_sub.TabIndex = 7;
            // 
            // button_ContinueMeasure
            // 
            this.button_ContinueMeasure.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button_ContinueMeasure.Location = new System.Drawing.Point(3, 904);
            this.button_ContinueMeasure.Name = "button_ContinueMeasure";
            this.button_ContinueMeasure.Size = new System.Drawing.Size(69, 42);
            this.button_ContinueMeasure.TabIndex = 4;
            this.button_ContinueMeasure.Text = "连续取图";
            this.button_ContinueMeasure.UseVisualStyleBackColor = true;
            this.button_ContinueMeasure.Click += new System.EventHandler(this.button_ContinueMeasure_Click);
            // 
            // gbx_meaureImageChannel
            // 
            this.tableLayoutPanel4.SetColumnSpan(this.gbx_meaureImageChannel, 3);
            this.gbx_meaureImageChannel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_meaureImageChannel.Location = new System.Drawing.Point(2, 855);
            this.gbx_meaureImageChannel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbx_meaureImageChannel.Name = "gbx_meaureImageChannel";
            this.gbx_meaureImageChannel.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbx_meaureImageChannel.Size = new System.Drawing.Size(614, 44);
            this.gbx_meaureImageChannel.TabIndex = 8;
            this.gbx_meaureImageChannel.TabStop = false;
            this.gbx_meaureImageChannel.Text = "通道图像";
            // 
            // tbp_mainCamera
            // 
            this.tbp_mainCamera.Controls.Add(this.tableLayoutPanel3);
            this.tbp_mainCamera.Location = new System.Drawing.Point(4, 22);
            this.tbp_mainCamera.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbp_mainCamera.Name = "tbp_mainCamera";
            this.tbp_mainCamera.Size = new System.Drawing.Size(622, 954);
            this.tbp_mainCamera.TabIndex = 1;
            this.tbp_mainCamera.Text = "主检相机";
            this.tbp_mainCamera.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 5;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.btn_test, 3, 2);
            this.tableLayoutPanel3.Controls.Add(this.btn_saveImage, 2, 2);
            this.tableLayoutPanel3.Controls.Add(this.hw_main, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.btn_continueMain, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.btn_snapMain, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.gbx_mainImageChannel, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.btn_configMatch, 4, 2);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(622, 954);
            this.tableLayoutPanel3.TabIndex = 8;
            // 
            // btn_test
            // 
            this.btn_test.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_test.Location = new System.Drawing.Point(228, 909);
            this.btn_test.Name = "btn_test";
            this.btn_test.Size = new System.Drawing.Size(69, 42);
            this.btn_test.TabIndex = 11;
            this.btn_test.Text = "测试定位";
            this.btn_test.UseVisualStyleBackColor = true;
            this.btn_test.Click += new System.EventHandler(this.btn_test_Click);
            // 
            // btn_saveImage
            // 
            this.btn_saveImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_saveImage.Location = new System.Drawing.Point(153, 909);
            this.btn_saveImage.Name = "btn_saveImage";
            this.btn_saveImage.Size = new System.Drawing.Size(69, 42);
            this.btn_saveImage.TabIndex = 10;
            this.btn_saveImage.Text = "存图";
            this.btn_saveImage.UseVisualStyleBackColor = true;
            this.btn_saveImage.Click += new System.EventHandler(this.btn_saveImage_Click);
            // 
            // hw_main
            // 
            this.hw_main.BackColor = System.Drawing.Color.Transparent;
            this.hw_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel3.SetColumnSpan(this.hw_main, 5);
            this.hw_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hw_main.IsbarVisible = true;
            this.hw_main.Location = new System.Drawing.Point(0, 3);
            this.hw_main.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.hw_main.Name = "hw_main";
            this.hw_main.Size = new System.Drawing.Size(622, 855);
            this.hw_main.TabIndex = 7;
            // 
            // btn_continueMain
            // 
            this.btn_continueMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_continueMain.Location = new System.Drawing.Point(3, 909);
            this.btn_continueMain.Name = "btn_continueMain";
            this.btn_continueMain.Size = new System.Drawing.Size(69, 42);
            this.btn_continueMain.TabIndex = 4;
            this.btn_continueMain.Text = "连续取图";
            this.btn_continueMain.UseVisualStyleBackColor = true;
            this.btn_continueMain.Click += new System.EventHandler(this.btn_continueMain_Click);
            // 
            // btn_snapMain
            // 
            this.btn_snapMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_snapMain.Location = new System.Drawing.Point(78, 909);
            this.btn_snapMain.Name = "btn_snapMain";
            this.btn_snapMain.Size = new System.Drawing.Size(69, 42);
            this.btn_snapMain.TabIndex = 5;
            this.btn_snapMain.Text = "单次取图";
            this.btn_snapMain.UseVisualStyleBackColor = true;
            this.btn_snapMain.Click += new System.EventHandler(this.btn_snapMain_Click);
            // 
            // gbx_mainImageChannel
            // 
            this.tableLayoutPanel3.SetColumnSpan(this.gbx_mainImageChannel, 5);
            this.gbx_mainImageChannel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_mainImageChannel.Location = new System.Drawing.Point(2, 860);
            this.gbx_mainImageChannel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbx_mainImageChannel.Name = "gbx_mainImageChannel";
            this.gbx_mainImageChannel.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbx_mainImageChannel.Size = new System.Drawing.Size(618, 44);
            this.gbx_mainImageChannel.TabIndex = 8;
            this.gbx_mainImageChannel.TabStop = false;
            this.gbx_mainImageChannel.Text = "通道图像";
            // 
            // btn_configMatch
            // 
            this.btn_configMatch.Dock = System.Windows.Forms.DockStyle.Right;
            this.btn_configMatch.Location = new System.Drawing.Point(544, 909);
            this.btn_configMatch.Name = "btn_configMatch";
            this.btn_configMatch.Size = new System.Drawing.Size(75, 42);
            this.btn_configMatch.TabIndex = 9;
            this.btn_configMatch.Text = "配置定位";
            this.btn_configMatch.UseVisualStyleBackColor = true;
            this.btn_configMatch.Click += new System.EventHandler(this.btn_configMatch_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tabControl2);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(2, 2);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(341, 979);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "操作页";
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tbp_move);
            this.tabControl2.Controls.Add(this.tbp_lightControl);
            this.tabControl2.Controls.Add(this.tbp_fuction);
            this.tabControl2.Controls.Add(this.tbp_roateParam);
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.Location = new System.Drawing.Point(2, 16);
            this.tabControl2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(337, 961);
            this.tabControl2.TabIndex = 0;
            // 
            // tbp_move
            // 
            this.tbp_move.Location = new System.Drawing.Point(4, 22);
            this.tbp_move.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbp_move.Name = "tbp_move";
            this.tbp_move.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbp_move.Size = new System.Drawing.Size(329, 935);
            this.tbp_move.TabIndex = 0;
            this.tbp_move.Text = "轴移动";
            this.tbp_move.UseVisualStyleBackColor = true;
            // 
            // tbp_lightControl
            // 
            this.tbp_lightControl.Location = new System.Drawing.Point(4, 22);
            this.tbp_lightControl.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbp_lightControl.Name = "tbp_lightControl";
            this.tbp_lightControl.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbp_lightControl.Size = new System.Drawing.Size(329, 935);
            this.tbp_lightControl.TabIndex = 1;
            this.tbp_lightControl.Text = "光源控制";
            this.tbp_lightControl.UseVisualStyleBackColor = true;
            // 
            // tbp_fuction
            // 
            this.tbp_fuction.Controls.Add(this.gbx_stationParam);
            this.tbp_fuction.Location = new System.Drawing.Point(4, 22);
            this.tbp_fuction.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbp_fuction.Name = "tbp_fuction";
            this.tbp_fuction.Size = new System.Drawing.Size(329, 935);
            this.tbp_fuction.TabIndex = 2;
            this.tbp_fuction.Text = "功能页";
            this.tbp_fuction.UseVisualStyleBackColor = true;
            // 
            // gbx_stationParam
            // 
            this.gbx_stationParam.Controls.Add(this.ppgt_WorkerParam);
            this.gbx_stationParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbx_stationParam.Location = new System.Drawing.Point(0, 0);
            this.gbx_stationParam.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbx_stationParam.Name = "gbx_stationParam";
            this.gbx_stationParam.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbx_stationParam.Size = new System.Drawing.Size(329, 472);
            this.gbx_stationParam.TabIndex = 1;
            this.gbx_stationParam.TabStop = false;
            this.gbx_stationParam.Text = "工作台参数";
            // 
            // ppgt_WorkerParam
            // 
            this.ppgt_WorkerParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_WorkerParam.Location = new System.Drawing.Point(2, 16);
            this.ppgt_WorkerParam.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ppgt_WorkerParam.Name = "ppgt_WorkerParam";
            this.ppgt_WorkerParam.Size = new System.Drawing.Size(325, 454);
            this.ppgt_WorkerParam.TabIndex = 0;
            // 
            // tbp_roateParam
            // 
            this.tbp_roateParam.Controls.Add(this.splitContainer3);
            this.tbp_roateParam.Location = new System.Drawing.Point(4, 22);
            this.tbp_roateParam.Name = "tbp_roateParam";
            this.tbp_roateParam.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tbp_roateParam.Size = new System.Drawing.Size(329, 935);
            this.tbp_roateParam.TabIndex = 3;
            this.tbp_roateParam.Text = "转正参数";
            this.tbp_roateParam.UseVisualStyleBackColor = true;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(3, 3);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.ppgt_rotateParam);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.btn_roateTest);
            this.splitContainer3.Size = new System.Drawing.Size(323, 929);
            this.splitContainer3.SplitterDistance = 484;
            this.splitContainer3.TabIndex = 0;
            // 
            // ppgt_rotateParam
            // 
            this.ppgt_rotateParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_rotateParam.Location = new System.Drawing.Point(0, 0);
            this.ppgt_rotateParam.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ppgt_rotateParam.Name = "ppgt_rotateParam";
            this.ppgt_rotateParam.Size = new System.Drawing.Size(323, 484);
            this.ppgt_rotateParam.TabIndex = 1;
            // 
            // btn_roateTest
            // 
            this.btn_roateTest.Location = new System.Drawing.Point(17, 22);
            this.btn_roateTest.Name = "btn_roateTest";
            this.btn_roateTest.Size = new System.Drawing.Size(75, 23);
            this.btn_roateTest.TabIndex = 0;
            this.btn_roateTest.Text = "转正测试";
            this.btn_roateTest.UseVisualStyleBackColor = true;
            this.btn_roateTest.Click += new System.EventHandler(this.Btn_roateTest_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 345F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.tableLayoutPanel2.Controls.Add(this.splitContainer2, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.tabControl1, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.groupBox_MeasureMsg, 3, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1914, 983);
            this.tableLayoutPanel2.TabIndex = 3;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer2.Location = new System.Drawing.Point(981, 2);
            this.splitContainer2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.cbx_enableMovePlat);
            this.splitContainer2.Size = new System.Drawing.Size(630, 979);
            this.splitContainer2.SplitterDistance = 925;
            this.splitContainer2.SplitterWidth = 3;
            this.splitContainer2.TabIndex = 0;
            // 
            // cbx_enableMovePlat
            // 
            this.cbx_enableMovePlat.AutoSize = true;
            this.cbx_enableMovePlat.Location = new System.Drawing.Point(14, 17);
            this.cbx_enableMovePlat.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbx_enableMovePlat.Name = "cbx_enableMovePlat";
            this.cbx_enableMovePlat.Size = new System.Drawing.Size(72, 16);
            this.cbx_enableMovePlat.TabIndex = 0;
            this.cbx_enableMovePlat.Text = "平台移动";
            this.cbx_enableMovePlat.UseVisualStyleBackColor = true;
            // 
            // groupBox_MeasureMsg
            // 
            this.groupBox_MeasureMsg.Controls.Add(this.tableLayoutPanel1);
            this.groupBox_MeasureMsg.Controls.Add(this.panel2);
            this.groupBox_MeasureMsg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox_MeasureMsg.Location = new System.Drawing.Point(1616, 3);
            this.groupBox_MeasureMsg.Name = "groupBox_MeasureMsg";
            this.groupBox_MeasureMsg.Size = new System.Drawing.Size(295, 977);
            this.groupBox_MeasureMsg.TabIndex = 4;
            this.groupBox_MeasureMsg.TabStop = false;
            this.groupBox_MeasureMsg.Text = "复检信息";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.splitContainer1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox7, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 17);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.22422F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 49.77578F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 285F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(289, 957);
            this.tableLayoutPanel1.TabIndex = 20;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(2, 2);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBox5);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.btn_showAll);
            this.splitContainer1.Panel2.Controls.Add(this.lbl_curCol);
            this.splitContainer1.Panel2.Controls.Add(this.lbl_curRow);
            this.splitContainer1.Panel2.Controls.Add(this.label4);
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Panel2.Controls.Add(this.btn_addWorkPoint);
            this.splitContainer1.Panel2.Controls.Add(this.btn_delWorkPoint);
            this.splitContainer1.Size = new System.Drawing.Size(285, 333);
            this.splitContainer1.SplitterDistance = 162;
            this.splitContainer1.SplitterWidth = 3;
            this.splitContainer1.TabIndex = 21;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.dtgv_workPoints);
            this.groupBox5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox5.Location = new System.Drawing.Point(0, 0);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox5.Size = new System.Drawing.Size(162, 333);
            this.groupBox5.TabIndex = 18;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "工作晶粒列表";
            // 
            // dtgv_workPoints
            // 
            this.dtgv_workPoints.AllowUserToAddRows = false;
            this.dtgv_workPoints.AllowUserToDeleteRows = false;
            this.dtgv_workPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgv_workPoints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtgv_workPoints.Location = new System.Drawing.Point(2, 16);
            this.dtgv_workPoints.Name = "dtgv_workPoints";
            this.dtgv_workPoints.ReadOnly = true;
            this.dtgv_workPoints.RowHeadersVisible = false;
            this.dtgv_workPoints.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dtgv_workPoints.RowTemplate.Height = 23;
            this.dtgv_workPoints.Size = new System.Drawing.Size(158, 315);
            this.dtgv_workPoints.TabIndex = 0;
            this.dtgv_workPoints.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dtgv_workPoints_CellMouseClick);
            // 
            // btn_showAll
            // 
            this.btn_showAll.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_showAll.Location = new System.Drawing.Point(0, 303);
            this.btn_showAll.Name = "btn_showAll";
            this.btn_showAll.Size = new System.Drawing.Size(120, 30);
            this.btn_showAll.TabIndex = 9;
            this.btn_showAll.Text = "显示所有区域";
            this.btn_showAll.UseVisualStyleBackColor = true;
            this.btn_showAll.Click += new System.EventHandler(this.btn_showAll_Click);
            // 
            // lbl_curCol
            // 
            this.lbl_curCol.AutoSize = true;
            this.lbl_curCol.Location = new System.Drawing.Point(32, 38);
            this.lbl_curCol.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_curCol.Name = "lbl_curCol";
            this.lbl_curCol.Size = new System.Drawing.Size(0, 12);
            this.lbl_curCol.TabIndex = 8;
            // 
            // lbl_curRow
            // 
            this.lbl_curRow.AutoSize = true;
            this.lbl_curRow.Location = new System.Drawing.Point(32, 16);
            this.lbl_curRow.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_curRow.Name = "lbl_curRow";
            this.lbl_curRow.Size = new System.Drawing.Size(0, 12);
            this.lbl_curRow.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 38);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(17, 12);
            this.label4.TabIndex = 6;
            this.label4.Text = "C:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 17);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(17, 12);
            this.label3.TabIndex = 5;
            this.label3.Text = "R:";
            // 
            // btn_addWorkPoint
            // 
            this.btn_addWorkPoint.Location = new System.Drawing.Point(12, 73);
            this.btn_addWorkPoint.Name = "btn_addWorkPoint";
            this.btn_addWorkPoint.Size = new System.Drawing.Size(75, 30);
            this.btn_addWorkPoint.TabIndex = 2;
            this.btn_addWorkPoint.Text = "增加";
            this.btn_addWorkPoint.UseVisualStyleBackColor = true;
            this.btn_addWorkPoint.Click += new System.EventHandler(this.button_MeasureMsgAdd_Click);
            // 
            // btn_delWorkPoint
            // 
            this.btn_delWorkPoint.Location = new System.Drawing.Point(12, 110);
            this.btn_delWorkPoint.Name = "btn_delWorkPoint";
            this.btn_delWorkPoint.Size = new System.Drawing.Size(75, 32);
            this.btn_delWorkPoint.TabIndex = 4;
            this.btn_delWorkPoint.Text = "删除";
            this.btn_delWorkPoint.UseVisualStyleBackColor = true;
            this.btn_delWorkPoint.Click += new System.EventHandler(this.btn_delWorkPoint_Click);
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.txt_cryFuctionName);
            this.groupBox7.Controls.Add(this.lbx_cryFuction);
            this.groupBox7.Controls.Add(this.label2);
            this.groupBox7.Controls.Add(this.btn_delCryFuction);
            this.groupBox7.Controls.Add(this.txt_cryFuctionBin);
            this.groupBox7.Controls.Add(this.groupBox4);
            this.groupBox7.Controls.Add(this.btn_addCryFuction);
            this.groupBox7.Controls.Add(this.label1);
            this.groupBox7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox7.Location = new System.Drawing.Point(2, 339);
            this.groupBox7.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox7.Size = new System.Drawing.Size(285, 330);
            this.groupBox7.TabIndex = 19;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "晶粒工作组";
            // 
            // txt_cryFuctionName
            // 
            this.txt_cryFuctionName.Location = new System.Drawing.Point(148, 16);
            this.txt_cryFuctionName.Name = "txt_cryFuctionName";
            this.txt_cryFuctionName.Size = new System.Drawing.Size(55, 21);
            this.txt_cryFuctionName.TabIndex = 19;
            // 
            // lbx_cryFuction
            // 
            this.lbx_cryFuction.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbx_cryFuction.FormattingEnabled = true;
            this.lbx_cryFuction.ItemHeight = 12;
            this.lbx_cryFuction.Location = new System.Drawing.Point(2, 16);
            this.lbx_cryFuction.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lbx_cryFuction.Name = "lbx_cryFuction";
            this.lbx_cryFuction.Size = new System.Drawing.Size(106, 312);
            this.lbx_cryFuction.TabIndex = 0;
            this.lbx_cryFuction.SelectedIndexChanged += new System.EventHandler(this.lbx_cryFuction_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(111, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 12);
            this.label2.TabIndex = 18;
            this.label2.Text = "名称:";
            // 
            // btn_delCryFuction
            // 
            this.btn_delCryFuction.Location = new System.Drawing.Point(115, 95);
            this.btn_delCryFuction.Name = "btn_delCryFuction";
            this.btn_delCryFuction.Size = new System.Drawing.Size(88, 23);
            this.btn_delCryFuction.TabIndex = 17;
            this.btn_delCryFuction.Text = "删除组";
            this.btn_delCryFuction.UseVisualStyleBackColor = true;
            this.btn_delCryFuction.Click += new System.EventHandler(this.btn_delCryFuction_Click);
            // 
            // txt_cryFuctionBin
            // 
            this.txt_cryFuctionBin.Location = new System.Drawing.Point(148, 42);
            this.txt_cryFuctionBin.Name = "txt_cryFuctionBin";
            this.txt_cryFuctionBin.Size = new System.Drawing.Size(55, 21);
            this.txt_cryFuctionBin.TabIndex = 14;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btn_focusSet);
            this.groupBox4.Controls.Add(this.btn_inspectSet);
            this.groupBox4.Location = new System.Drawing.Point(112, 125);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(90, 82);
            this.groupBox4.TabIndex = 16;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "功能项";
            // 
            // btn_focusSet
            // 
            this.btn_focusSet.Location = new System.Drawing.Point(0, 21);
            this.btn_focusSet.Name = "btn_focusSet";
            this.btn_focusSet.Size = new System.Drawing.Size(88, 23);
            this.btn_focusSet.TabIndex = 5;
            this.btn_focusSet.Text = "设置自动对焦参数";
            this.btn_focusSet.UseVisualStyleBackColor = true;
            this.btn_focusSet.Click += new System.EventHandler(this.btn_focusSet_Click);
            // 
            // btn_inspectSet
            // 
            this.btn_inspectSet.Location = new System.Drawing.Point(0, 51);
            this.btn_inspectSet.Name = "btn_inspectSet";
            this.btn_inspectSet.Size = new System.Drawing.Size(88, 23);
            this.btn_inspectSet.TabIndex = 13;
            this.btn_inspectSet.Text = "复检项";
            this.btn_inspectSet.UseVisualStyleBackColor = true;
            this.btn_inspectSet.Click += new System.EventHandler(this.btn_inspectSet_Click);
            // 
            // btn_addCryFuction
            // 
            this.btn_addCryFuction.Location = new System.Drawing.Point(115, 70);
            this.btn_addCryFuction.Name = "btn_addCryFuction";
            this.btn_addCryFuction.Size = new System.Drawing.Size(88, 23);
            this.btn_addCryFuction.TabIndex = 16;
            this.btn_addCryFuction.Text = "增加组";
            this.btn_addCryFuction.UseVisualStyleBackColor = true;
            this.btn_addCryFuction.Click += new System.EventHandler(this.btn_addCryFuction_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(118, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 12);
            this.label1.TabIndex = 15;
            this.label1.Text = "Bin";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ppgt_cryFuctionParam);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(2, 673);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox2.Size = new System.Drawing.Size(285, 282);
            this.groupBox2.TabIndex = 22;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "晶粒组参数";
            // 
            // ppgt_cryFuctionParam
            // 
            this.ppgt_cryFuctionParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ppgt_cryFuctionParam.Location = new System.Drawing.Point(2, 16);
            this.ppgt_cryFuctionParam.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ppgt_cryFuctionParam.Name = "ppgt_cryFuctionParam";
            this.ppgt_cryFuctionParam.Size = new System.Drawing.Size(281, 264);
            this.ppgt_cryFuctionParam.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.button_SetGroupProperty);
            this.panel2.Controls.Add(this.groupBox6);
            this.panel2.Location = new System.Drawing.Point(321, 22);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(174, 510);
            this.panel2.TabIndex = 17;
            // 
            // button_SetGroupProperty
            // 
            this.button_SetGroupProperty.Location = new System.Drawing.Point(8, 484);
            this.button_SetGroupProperty.Name = "button_SetGroupProperty";
            this.button_SetGroupProperty.Size = new System.Drawing.Size(160, 23);
            this.button_SetGroupProperty.TabIndex = 18;
            this.button_SetGroupProperty.Text = "设置属性";
            this.button_SetGroupProperty.UseVisualStyleBackColor = true;
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.propertyGrid_GroupParam);
            this.groupBox6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox6.Location = new System.Drawing.Point(0, 0);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(174, 510);
            this.groupBox6.TabIndex = 0;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "组参数";
            // 
            // propertyGrid_GroupParam
            // 
            this.propertyGrid_GroupParam.Location = new System.Drawing.Point(2, 19);
            this.propertyGrid_GroupParam.Name = "propertyGrid_GroupParam";
            this.propertyGrid_GroupParam.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.propertyGrid_GroupParam.Size = new System.Drawing.Size(163, 455);
            this.propertyGrid_GroupParam.TabIndex = 1;
            // 
            // DirectMeasureStationView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "DirectMeasureStationView";
            this.Size = new System.Drawing.Size(1914, 983);
            this.Load += new System.EventHandler(this.DirectMeasureStationView_Load);
            this.tabControl1.ResumeLayout(false);
            this.tbp_measureCamera.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tbp_mainCamera.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tbp_fuction.ResumeLayout(false);
            this.gbx_stationParam.ResumeLayout(false);
            this.tbp_roateParam.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.groupBox_MeasureMsg.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgv_workPoints)).EndInit();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tbp_measureCamera;
        private ViewWindow.HWindow_Final hw_sub;
        private System.Windows.Forms.Button button_SnapMeasure;
        private System.Windows.Forms.Button button_ContinueMeasure;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tbp_move;
        private System.Windows.Forms.TabPage tbp_lightControl;
        private System.Windows.Forms.TabPage tbp_fuction;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.GroupBox groupBox_MeasureMsg;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.DataGridView dtgv_workPoints;
        private System.Windows.Forms.Button btn_delWorkPoint;
        private System.Windows.Forms.Button btn_addWorkPoint;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button_SetGroupProperty;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.PropertyGrid propertyGrid_GroupParam;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btn_focusSet;
        private System.Windows.Forms.Button btn_inspectSet;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_delCryFuction;
        private System.Windows.Forms.Button btn_addCryFuction;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_cryFuctionBin;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.TextBox txt_cryFuctionName;
        private System.Windows.Forms.ListBox lbx_cryFuction;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.PropertyGrid ppgt_cryFuctionParam;
        private System.Windows.Forms.Label lbl_curCol;
        private System.Windows.Forms.Label lbl_curRow;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.CheckBox cbx_enableMovePlat;
        private System.Windows.Forms.TabPage tbp_mainCamera;
        private ViewWindow.HWindow_Final hw_main;
        private System.Windows.Forms.Button btn_snapMain;
        private System.Windows.Forms.Button btn_continueMain;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.GroupBox gbx_meaureImageChannel;
        private System.Windows.Forms.GroupBox gbx_mainImageChannel;
        private System.Windows.Forms.GroupBox gbx_stationParam;
        private System.Windows.Forms.PropertyGrid ppgt_WorkerParam;
        private System.Windows.Forms.Button btn_showAll;
        private System.Windows.Forms.Button btn_configMatch;
        private System.Windows.Forms.Button btn_saveImage;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.PropertyGrid ppgt_rotateParam;
        private System.Windows.Forms.TabPage tbp_roateParam;
        private System.Windows.Forms.Button btn_roateTest;
        private System.Windows.Forms.Button btn_test;
    }
}
