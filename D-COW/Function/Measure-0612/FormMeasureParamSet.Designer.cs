namespace D_AOISystem
{
    partial class FormMeasureParamSet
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
                components.Dispose ();
            }
            base.Dispose (disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage_Image = new System.Windows.Forms.TabPage();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.hWindow_Final1 = new ViewWindow.HWindow_Final();
            this.hWindow_Final2 = new ViewWindow.HWindow_Final();
            this.tabPage_OriMap = new System.Windows.Forms.TabPage();
            this.waferGrid_Ori = new WaferDisp.WaferGrid();
            this.button_SnapDetect = new System.Windows.Forms.Button();
            this.button_SnapMeasure = new System.Windows.Forms.Button();
            this.button_ContinueMeasure = new System.Windows.Forms.Button();
            this.button_ContinueDetect = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage_CalParam = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.textBox_RecordMeasurePoint = new System.Windows.Forms.TextBox();
            this.textBox_RecordDetectPoint = new System.Windows.Forms.TextBox();
            this.button_RecordMeasurePoint = new System.Windows.Forms.Button();
            this.button_RecordDetectPoint = new System.Windows.Forms.Button();
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
            this.tabPage_MoveControl = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label_AOffset = new System.Windows.Forms.Label();
            this.label_AOffsetText = new System.Windows.Forms.Label();
            this.label_YOffset = new System.Windows.Forms.Label();
            this.label_YOffsetText = new System.Windows.Forms.Label();
            this.label_XOffset = new System.Windows.Forms.Label();
            this.label_XOffsetText = new System.Windows.Forms.Label();
            this.label_Axis = new System.Windows.Forms.Label();
            this.label_AxisText = new System.Windows.Forms.Label();
            this.label_WaferPos = new System.Windows.Forms.Label();
            this.label_WaferPosText = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.formMove1 = new D_AOISystem.FormMove();
            this.tabPage_LightControl = new System.Windows.Forms.TabPage();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage_Image.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tabPage_OriMap.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage_CalParam.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tabPage_MoveControl.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tableLayoutPanel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1069, 635);
            this.panel1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48.04754F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 51.95246F));
            this.tableLayoutPanel1.Controls.Add(this.tabControl2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 54.5098F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45.4902F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1069, 635);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tabControl2
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.tabControl2, 2);
            this.tabControl2.Controls.Add(this.tabPage_Image);
            this.tabControl2.Controls.Add(this.tabPage_OriMap);
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.Location = new System.Drawing.Point(3, 3);
            this.tabControl2.Name = "tabControl2";
            this.tableLayoutPanel1.SetRowSpan(this.tabControl2, 2);
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(1063, 629);
            this.tabControl2.TabIndex = 0;
            this.tabControl2.SelectedIndexChanged += new System.EventHandler(this.tabControl2_SelectedIndexChanged);
            // 
            // tabPage_Image
            // 
            this.tabPage_Image.Controls.Add(this.splitContainer1);
            this.tabPage_Image.Location = new System.Drawing.Point(4, 22);
            this.tabPage_Image.Name = "tabPage_Image";
            this.tabPage_Image.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Image.Size = new System.Drawing.Size(1055, 603);
            this.tabPage_Image.TabIndex = 0;
            this.tabPage_Image.Text = "Image";
            this.tabPage_Image.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(3, 3);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.hWindow_Final1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.hWindow_Final2);
            this.splitContainer1.Size = new System.Drawing.Size(1049, 597);
            this.splitContainer1.SplitterDistance = 531;
            this.splitContainer1.TabIndex = 0;
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final1.IsbarVisible = true;
            this.hWindow_Final1.Location = new System.Drawing.Point(0, 0);
            this.hWindow_Final1.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(531, 597);
            this.hWindow_Final1.TabIndex = 7;
            // 
            // hWindow_Final2
            // 
            this.hWindow_Final2.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final2.IsbarVisible = true;
            this.hWindow_Final2.Location = new System.Drawing.Point(0, 0);
            this.hWindow_Final2.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.hWindow_Final2.Name = "hWindow_Final2";
            this.hWindow_Final2.Size = new System.Drawing.Size(514, 597);
            this.hWindow_Final2.TabIndex = 8;
            // 
            // tabPage_OriMap
            // 
            this.tabPage_OriMap.Controls.Add(this.waferGrid_Ori);
            this.tabPage_OriMap.Location = new System.Drawing.Point(4, 22);
            this.tabPage_OriMap.Name = "tabPage_OriMap";
            this.tabPage_OriMap.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_OriMap.Size = new System.Drawing.Size(1055, 603);
            this.tabPage_OriMap.TabIndex = 1;
            this.tabPage_OriMap.Text = "Map";
            this.tabPage_OriMap.UseVisualStyleBackColor = true;
            // 
            // waferGrid_Ori
            // 
            this.waferGrid_Ori.DetailGridSize = new System.Drawing.Size(0, 0);
            this.waferGrid_Ori.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waferGrid_Ori.IsDetail = false;
            this.waferGrid_Ori.Location = new System.Drawing.Point(3, 3);
            this.waferGrid_Ori.Margin = new System.Windows.Forms.Padding(0);
            this.waferGrid_Ori.Name = "waferGrid_Ori";
            this.waferGrid_Ori.Size = new System.Drawing.Size(1049, 597);
            this.waferGrid_Ori.TabIndex = 3;
            // 
            // button_SnapDetect
            // 
            this.button_SnapDetect.Location = new System.Drawing.Point(387, 14);
            this.button_SnapDetect.Name = "button_SnapDetect";
            this.button_SnapDetect.Size = new System.Drawing.Size(75, 42);
            this.button_SnapDetect.TabIndex = 1;
            this.button_SnapDetect.Text = "检测相机单次取图";
            this.button_SnapDetect.UseVisualStyleBackColor = true;
            this.button_SnapDetect.Click += new System.EventHandler(this.button_SnapDetect_Click);
            // 
            // button_SnapMeasure
            // 
            this.button_SnapMeasure.Location = new System.Drawing.Point(987, 14);
            this.button_SnapMeasure.Name = "button_SnapMeasure";
            this.button_SnapMeasure.Size = new System.Drawing.Size(75, 42);
            this.button_SnapMeasure.TabIndex = 3;
            this.button_SnapMeasure.Text = "复检相机单次取图";
            this.button_SnapMeasure.UseVisualStyleBackColor = true;
            this.button_SnapMeasure.Click += new System.EventHandler(this.button_SnapMeasure_Click);
            // 
            // button_ContinueMeasure
            // 
            this.button_ContinueMeasure.Location = new System.Drawing.Point(600, 14);
            this.button_ContinueMeasure.Name = "button_ContinueMeasure";
            this.button_ContinueMeasure.Size = new System.Drawing.Size(75, 42);
            this.button_ContinueMeasure.TabIndex = 2;
            this.button_ContinueMeasure.Text = "复检相机连续取图";
            this.button_ContinueMeasure.UseVisualStyleBackColor = true;
            this.button_ContinueMeasure.Click += new System.EventHandler(this.button_ContinueMeasure_Click);
            // 
            // button_ContinueDetect
            // 
            this.button_ContinueDetect.Location = new System.Drawing.Point(60, 14);
            this.button_ContinueDetect.Name = "button_ContinueDetect";
            this.button_ContinueDetect.Size = new System.Drawing.Size(75, 42);
            this.button_ContinueDetect.TabIndex = 0;
            this.button_ContinueDetect.Text = "检测相机连续取图";
            this.button_ContinueDetect.UseVisualStyleBackColor = true;
            this.button_ContinueDetect.Click += new System.EventHandler(this.button_ContinueDetect_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage_CalParam);
            this.tabControl1.Controls.Add(this.tabPage_MoveControl);
            this.tabControl1.Controls.Add(this.tabPage_LightControl);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(363, 718);
            this.tabControl1.TabIndex = 5;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage_CalParam
            // 
            this.tabPage_CalParam.Controls.Add(this.groupBox1);
            this.tabPage_CalParam.Location = new System.Drawing.Point(4, 22);
            this.tabPage_CalParam.Name = "tabPage_CalParam";
            this.tabPage_CalParam.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_CalParam.Size = new System.Drawing.Size(355, 692);
            this.tabPage_CalParam.TabIndex = 0;
            this.tabPage_CalParam.Text = "计算参数";
            this.tabPage_CalParam.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.panel2);
            this.groupBox1.Location = new System.Drawing.Point(1, -50);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(270, 648);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "操作";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.textBox_RecordMeasurePoint);
            this.panel2.Controls.Add(this.textBox_RecordDetectPoint);
            this.panel2.Controls.Add(this.button_RecordMeasurePoint);
            this.panel2.Controls.Add(this.button_RecordDetectPoint);
            this.panel2.Controls.Add(this.propertyGrid1);
            this.panel2.Location = new System.Drawing.Point(1, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(260, 524);
            this.panel2.TabIndex = 0;
            // 
            // textBox_RecordMeasurePoint
            // 
            this.textBox_RecordMeasurePoint.Location = new System.Drawing.Point(132, 482);
            this.textBox_RecordMeasurePoint.Name = "textBox_RecordMeasurePoint";
            this.textBox_RecordMeasurePoint.ReadOnly = true;
            this.textBox_RecordMeasurePoint.Size = new System.Drawing.Size(125, 21);
            this.textBox_RecordMeasurePoint.TabIndex = 6;
            // 
            // textBox_RecordDetectPoint
            // 
            this.textBox_RecordDetectPoint.Location = new System.Drawing.Point(5, 482);
            this.textBox_RecordDetectPoint.Name = "textBox_RecordDetectPoint";
            this.textBox_RecordDetectPoint.ReadOnly = true;
            this.textBox_RecordDetectPoint.Size = new System.Drawing.Size(121, 21);
            this.textBox_RecordDetectPoint.TabIndex = 5;
            // 
            // button_RecordMeasurePoint
            // 
            this.button_RecordMeasurePoint.Location = new System.Drawing.Point(132, 438);
            this.button_RecordMeasurePoint.Name = "button_RecordMeasurePoint";
            this.button_RecordMeasurePoint.Size = new System.Drawing.Size(125, 26);
            this.button_RecordMeasurePoint.TabIndex = 4;
            this.button_RecordMeasurePoint.Text = "记录量测点";
            this.button_RecordMeasurePoint.UseVisualStyleBackColor = true;
            this.button_RecordMeasurePoint.Click += new System.EventHandler(this.button_RecordMeasurePoint_Click);
            // 
            // button_RecordDetectPoint
            // 
            this.button_RecordDetectPoint.Location = new System.Drawing.Point(5, 438);
            this.button_RecordDetectPoint.Name = "button_RecordDetectPoint";
            this.button_RecordDetectPoint.Size = new System.Drawing.Size(121, 26);
            this.button_RecordDetectPoint.TabIndex = 3;
            this.button_RecordDetectPoint.Text = "记录检测点";
            this.button_RecordDetectPoint.UseVisualStyleBackColor = true;
            this.button_RecordDetectPoint.Click += new System.EventHandler(this.button_RecordDetectPoint_Click);
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.Location = new System.Drawing.Point(4, 44);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.propertyGrid1.Size = new System.Drawing.Size(247, 377);
            this.propertyGrid1.TabIndex = 1;
            // 
            // tabPage_MoveControl
            // 
            this.tabPage_MoveControl.Controls.Add(this.groupBox2);
            this.tabPage_MoveControl.Controls.Add(this.panel4);
            this.tabPage_MoveControl.Location = new System.Drawing.Point(4, 22);
            this.tabPage_MoveControl.Name = "tabPage_MoveControl";
            this.tabPage_MoveControl.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_MoveControl.Size = new System.Drawing.Size(355, 692);
            this.tabPage_MoveControl.TabIndex = 1;
            this.tabPage_MoveControl.Text = "移动轴";
            this.tabPage_MoveControl.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label_AOffset);
            this.groupBox2.Controls.Add(this.label_AOffsetText);
            this.groupBox2.Controls.Add(this.label_YOffset);
            this.groupBox2.Controls.Add(this.label_YOffsetText);
            this.groupBox2.Controls.Add(this.label_XOffset);
            this.groupBox2.Controls.Add(this.label_XOffsetText);
            this.groupBox2.Controls.Add(this.label_Axis);
            this.groupBox2.Controls.Add(this.label_AxisText);
            this.groupBox2.Controls.Add(this.label_WaferPos);
            this.groupBox2.Controls.Add(this.label_WaferPosText);
            this.groupBox2.Location = new System.Drawing.Point(6, 505);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(261, 140);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "位置信息";
            // 
            // label_AOffset
            // 
            this.label_AOffset.AutoSize = true;
            this.label_AOffset.Location = new System.Drawing.Point(6, 122);
            this.label_AOffset.Name = "label_AOffset";
            this.label_AOffset.Size = new System.Drawing.Size(59, 12);
            this.label_AOffset.TabIndex = 9;
            this.label_AOffset.Text = "A轴移动::";
            // 
            // label_AOffsetText
            // 
            this.label_AOffsetText.AutoSize = true;
            this.label_AOffsetText.Location = new System.Drawing.Point(74, 122);
            this.label_AOffsetText.Name = "label_AOffsetText";
            this.label_AOffsetText.Size = new System.Drawing.Size(83, 12);
            this.label_AOffsetText.TabIndex = 8;
            this.label_AOffsetText.Text = "label_XOffset";
            // 
            // label_YOffset
            // 
            this.label_YOffset.AutoSize = true;
            this.label_YOffset.Location = new System.Drawing.Point(6, 94);
            this.label_YOffset.Name = "label_YOffset";
            this.label_YOffset.Size = new System.Drawing.Size(59, 12);
            this.label_YOffset.TabIndex = 7;
            this.label_YOffset.Text = "Y轴移动::";
            // 
            // label_YOffsetText
            // 
            this.label_YOffsetText.AutoSize = true;
            this.label_YOffsetText.Location = new System.Drawing.Point(74, 94);
            this.label_YOffsetText.Name = "label_YOffsetText";
            this.label_YOffsetText.Size = new System.Drawing.Size(83, 12);
            this.label_YOffsetText.TabIndex = 6;
            this.label_YOffsetText.Text = "label_YOffset";
            // 
            // label_XOffset
            // 
            this.label_XOffset.AutoSize = true;
            this.label_XOffset.Location = new System.Drawing.Point(6, 68);
            this.label_XOffset.Name = "label_XOffset";
            this.label_XOffset.Size = new System.Drawing.Size(59, 12);
            this.label_XOffset.TabIndex = 5;
            this.label_XOffset.Text = "X轴移动::";
            // 
            // label_XOffsetText
            // 
            this.label_XOffsetText.AutoSize = true;
            this.label_XOffsetText.Location = new System.Drawing.Point(74, 68);
            this.label_XOffsetText.Name = "label_XOffsetText";
            this.label_XOffsetText.Size = new System.Drawing.Size(83, 12);
            this.label_XOffsetText.TabIndex = 4;
            this.label_XOffsetText.Text = "label_XOffset";
            // 
            // label_Axis
            // 
            this.label_Axis.AutoSize = true;
            this.label_Axis.Location = new System.Drawing.Point(6, 17);
            this.label_Axis.Name = "label_Axis";
            this.label_Axis.Size = new System.Drawing.Size(53, 12);
            this.label_Axis.TabIndex = 3;
            this.label_Axis.Text = "轴位置::";
            // 
            // label_AxisText
            // 
            this.label_AxisText.AutoSize = true;
            this.label_AxisText.Location = new System.Drawing.Point(74, 17);
            this.label_AxisText.Name = "label_AxisText";
            this.label_AxisText.Size = new System.Drawing.Size(65, 12);
            this.label_AxisText.TabIndex = 2;
            this.label_AxisText.Text = "label_Axis";
            // 
            // label_WaferPos
            // 
            this.label_WaferPos.AutoSize = true;
            this.label_WaferPos.Location = new System.Drawing.Point(6, 40);
            this.label_WaferPos.Name = "label_WaferPos";
            this.label_WaferPos.Size = new System.Drawing.Size(65, 12);
            this.label_WaferPos.TabIndex = 1;
            this.label_WaferPos.Text = "晶粒位置::";
            // 
            // label_WaferPosText
            // 
            this.label_WaferPosText.AutoSize = true;
            this.label_WaferPosText.Location = new System.Drawing.Point(74, 40);
            this.label_WaferPosText.Name = "label_WaferPosText";
            this.label_WaferPosText.Size = new System.Drawing.Size(59, 12);
            this.label_WaferPosText.TabIndex = 0;
            this.label_WaferPosText.Text = "label_Pos";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.formMove1);
            this.panel4.Location = new System.Drawing.Point(-3, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(280, 498);
            this.panel4.TabIndex = 0;
            // 
            // formMove1
            // 
            this.formMove1.Location = new System.Drawing.Point(18, -1);
            this.formMove1.Name = "formMove1";
            this.formMove1.Size = new System.Drawing.Size(245, 485);
            this.formMove1.TabIndex = 4;
            // 
            // tabPage_LightControl
            // 
            this.tabPage_LightControl.Location = new System.Drawing.Point(4, 22);
            this.tabPage_LightControl.Name = "tabPage_LightControl";
            this.tabPage_LightControl.Size = new System.Drawing.Size(355, 692);
            this.tabPage_LightControl.TabIndex = 2;
            this.tabPage_LightControl.Text = "光控";
            this.tabPage_LightControl.UseVisualStyleBackColor = true;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.tableLayoutPanel2);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.tabControl1);
            this.splitContainer2.Size = new System.Drawing.Size(1442, 718);
            this.splitContainer2.SplitterDistance = 1075;
            this.splitContainer2.TabIndex = 6;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.groupBox3, 0, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 89.41504F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10.58496F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1075, 718);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.button_SnapDetect);
            this.groupBox3.Controls.Add(this.button_ContinueDetect);
            this.groupBox3.Controls.Add(this.button_SnapMeasure);
            this.groupBox3.Controls.Add(this.button_ContinueMeasure);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox3.Location = new System.Drawing.Point(3, 644);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1069, 71);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "相机操作";
            // 
            // FormMeasureParamSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1442, 718);
            this.Controls.Add(this.splitContainer2);
            this.Name = "FormMeasureParamSet";
            this.Text = "MeasureParamSet";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMeasureParamSet_FormClosing);
            this.Load += new System.EventHandler(this.FormMeasureParamSet_Load);
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tabPage_Image.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tabPage_OriMap.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage_CalParam.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tabPage_MoveControl.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button button_SnapMeasure;
        private System.Windows.Forms.Button button_ContinueMeasure;
        private System.Windows.Forms.Button button_SnapDetect;
        private System.Windows.Forms.Button button_ContinueDetect;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage_CalParam;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox textBox_RecordMeasurePoint;
        private System.Windows.Forms.TextBox textBox_RecordDetectPoint;
        private System.Windows.Forms.Button button_RecordMeasurePoint;
        private System.Windows.Forms.Button button_RecordDetectPoint;
        private System.Windows.Forms.PropertyGrid propertyGrid1;
        private System.Windows.Forms.TabPage tabPage_MoveControl;
        private System.Windows.Forms.TabPage tabPage_LightControl;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage_Image;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private ViewWindow.HWindow_Final hWindow_Final1;
        private ViewWindow.HWindow_Final hWindow_Final2;
        private System.Windows.Forms.TabPage tabPage_OriMap;
        private WaferDisp.WaferGrid waferGrid_Ori;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label_XOffset;
        private System.Windows.Forms.Label label_XOffsetText;
        private System.Windows.Forms.Label label_Axis;
        private System.Windows.Forms.Label label_AxisText;
        private System.Windows.Forms.Label label_WaferPos;
        private System.Windows.Forms.Label label_WaferPosText;
        private System.Windows.Forms.Panel panel4;
        private FormMove formMove1;
        private System.Windows.Forms.Label label_AOffset;
        private System.Windows.Forms.Label label_AOffsetText;
        private System.Windows.Forms.Label label_YOffset;
        private System.Windows.Forms.Label label_YOffsetText;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.GroupBox groupBox3;
    }
}