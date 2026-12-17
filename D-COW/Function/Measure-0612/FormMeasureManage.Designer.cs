namespace D_AOISystem
{
    partial class FormMeasureManage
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
            this.ckb_fontInspect = new System.Windows.Forms.CheckBox();
            this.groupBox_MsgPictureView = new System.Windows.Forms.GroupBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.waferGrid_Ori = new WaferDisp.WaferGrid();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.hWindow_Final1 = new ViewWindow.HWindow_Final();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox_MeasureMsg = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_Num = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_AxisY = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_AxisX = new System.Windows.Forms.TextBox();
            this.button_SampleEdit = new System.Windows.Forms.Button();
            this.checkBox_SampleEnable = new System.Windows.Forms.CheckBox();
            this.button_SampleDel = new System.Windows.Forms.Button();
            this.button_SampleAdd = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.dataGridView_Sample = new System.Windows.Forms.DataGridView();
            this.Column_SampleAxisRow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_SampleAxisCol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_SampleNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button_SetGroupProperty = new System.Windows.Forms.Button();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.propertyGrid_GroupParam = new System.Windows.Forms.PropertyGrid();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.button_AutoFocus = new System.Windows.Forms.Button();
            this.button_MeasureItem = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.button_RefreshGroup = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.button_DeleteGroup = new System.Windows.Forms.Button();
            this.button_AddGroup = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_GroupBin = new System.Windows.Forms.TextBox();
            this.comboBox_MeasureGroup = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button_MeasureMsgEdit = new System.Windows.Forms.Button();
            this.button_MeasureMsgAdd = new System.Windows.Forms.Button();
            this.button_MeasureMsgDel = new System.Windows.Forms.Button();
            this.panel_MeasureMsg = new System.Windows.Forms.Panel();
            this.dataGridView_MeasureMsg = new System.Windows.Forms.DataGridView();
            this.Column_Row = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_Col = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column_Bin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button_LoadMap = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button_MeasureParamSet = new System.Windows.Forms.Button();
            this.cbx_useAll = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.groupBox_MeasureMsg.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Sample)).BeginInit();
            this.panel2.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel_MeasureMsg.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_MeasureMsg)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tableLayoutPanel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(798, 659);
            this.panel1.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.ckb_fontInspect, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.groupBox_MsgPictureView, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tabControl1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(798, 659);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // ckb_fontInspect
            // 
            this.ckb_fontInspect.AutoSize = true;
            this.ckb_fontInspect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ckb_fontInspect.Location = new System.Drawing.Point(746, 621);
            this.ckb_fontInspect.Margin = new System.Windows.Forms.Padding(2);
            this.ckb_fontInspect.Name = "ckb_fontInspect";
            this.ckb_fontInspect.Size = new System.Drawing.Size(50, 36);
            this.ckb_fontInspect.TabIndex = 2;
            this.ckb_fontInspect.Text = "查看";
            this.ckb_fontInspect.UseVisualStyleBackColor = true;
            // 
            // groupBox_MsgPictureView
            // 
            this.groupBox_MsgPictureView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox_MsgPictureView.Location = new System.Drawing.Point(3, 622);
            this.groupBox_MsgPictureView.Name = "groupBox_MsgPictureView";
            this.groupBox_MsgPictureView.Size = new System.Drawing.Size(738, 34);
            this.groupBox_MsgPictureView.TabIndex = 3;
            this.groupBox_MsgPictureView.TabStop = false;
            this.groupBox_MsgPictureView.Text = "图片";
            // 
            // tabControl1
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.tabControl1, 2);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(3, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(792, 613);
            this.tabControl1.TabIndex = 4;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.waferGrid_Ori);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(784, 587);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "MAP";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // waferGrid_Ori
            // 
            this.waferGrid_Ori.DetailGridSize = new System.Drawing.Size(0, 0);
            this.waferGrid_Ori.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waferGrid_Ori.IsDetail = false;
            this.waferGrid_Ori.Location = new System.Drawing.Point(3, 3);
            this.waferGrid_Ori.Margin = new System.Windows.Forms.Padding(0);
            this.waferGrid_Ori.Name = "waferGrid_Ori";
            this.waferGrid_Ori.Size = new System.Drawing.Size(778, 581);
            this.waferGrid_Ori.TabIndex = 2;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.hWindow_Final1);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(747, 587);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Image";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_Final1.IsbarVisible = true;
            this.hWindow_Final1.Location = new System.Drawing.Point(3, 3);
            this.hWindow_Final1.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(741, 581);
            this.hWindow_Final1.TabIndex = 5;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel2);
            this.splitContainer1.Size = new System.Drawing.Size(1336, 659);
            this.splitContainer1.SplitterDistance = 798;
            this.splitContainer1.TabIndex = 5;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.panel3, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 12.14953F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 87.85046F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(534, 659);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.tableLayoutPanel3);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 3);
            this.panel3.Name = "panel3";
            this.tableLayoutPanel2.SetRowSpan(this.panel3, 2);
            this.panel3.Size = new System.Drawing.Size(528, 653);
            this.panel3.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44.81132F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.18868F));
            this.tableLayoutPanel3.Controls.Add(this.groupBox_MeasureMsg, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.groupBox1, 0, 1);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 88.18898F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.81102F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(499, 632);
            this.tableLayoutPanel3.TabIndex = 5;
            // 
            // groupBox_MeasureMsg
            // 
            this.tableLayoutPanel3.SetColumnSpan(this.groupBox_MeasureMsg, 2);
            this.groupBox_MeasureMsg.Controls.Add(this.groupBox5);
            this.groupBox_MeasureMsg.Controls.Add(this.panel4);
            this.groupBox_MeasureMsg.Controls.Add(this.panel2);
            this.groupBox_MeasureMsg.Controls.Add(this.groupBox4);
            this.groupBox_MeasureMsg.Controls.Add(this.groupBox3);
            this.groupBox_MeasureMsg.Controls.Add(this.groupBox2);
            this.groupBox_MeasureMsg.Controls.Add(this.panel_MeasureMsg);
            this.groupBox_MeasureMsg.Location = new System.Drawing.Point(3, 3);
            this.groupBox_MeasureMsg.Name = "groupBox_MeasureMsg";
            this.groupBox_MeasureMsg.Size = new System.Drawing.Size(493, 538);
            this.groupBox_MeasureMsg.TabIndex = 2;
            this.groupBox_MeasureMsg.TabStop = false;
            this.groupBox_MeasureMsg.Text = "复检信息";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.cbx_useAll);
            this.groupBox5.Controls.Add(this.label5);
            this.groupBox5.Controls.Add(this.textBox_Num);
            this.groupBox5.Controls.Add(this.label4);
            this.groupBox5.Controls.Add(this.textBox_AxisY);
            this.groupBox5.Controls.Add(this.label3);
            this.groupBox5.Controls.Add(this.textBox_AxisX);
            this.groupBox5.Controls.Add(this.button_SampleEdit);
            this.groupBox5.Controls.Add(this.checkBox_SampleEnable);
            this.groupBox5.Controls.Add(this.button_SampleDel);
            this.groupBox5.Controls.Add(this.button_SampleAdd);
            this.groupBox5.Location = new System.Drawing.Point(209, 361);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(101, 177);
            this.groupBox5.TabIndex = 20;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "抽测";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(2, 97);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 12);
            this.label5.TabIndex = 31;
            this.label5.Text = "数量";
            // 
            // textBox_Num
            // 
            this.textBox_Num.Location = new System.Drawing.Point(41, 93);
            this.textBox_Num.Name = "textBox_Num";
            this.textBox_Num.Size = new System.Drawing.Size(61, 21);
            this.textBox_Num.TabIndex = 30;
            this.textBox_Num.Text = "1";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 74);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 12);
            this.label4.TabIndex = 29;
            this.label4.Text = "Y坐标";
            // 
            // textBox_AxisY
            // 
            this.textBox_AxisY.Location = new System.Drawing.Point(41, 70);
            this.textBox_AxisY.Name = "textBox_AxisY";
            this.textBox_AxisY.Size = new System.Drawing.Size(61, 21);
            this.textBox_AxisY.TabIndex = 28;
            this.textBox_AxisY.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 49);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 12);
            this.label3.TabIndex = 27;
            this.label3.Text = "X坐标";
            // 
            // textBox_AxisX
            // 
            this.textBox_AxisX.Location = new System.Drawing.Point(41, 45);
            this.textBox_AxisX.Name = "textBox_AxisX";
            this.textBox_AxisX.Size = new System.Drawing.Size(61, 21);
            this.textBox_AxisX.TabIndex = 26;
            this.textBox_AxisX.Text = "0";
            // 
            // button_SampleEdit
            // 
            this.button_SampleEdit.Location = new System.Drawing.Point(11, 142);
            this.button_SampleEdit.Name = "button_SampleEdit";
            this.button_SampleEdit.Size = new System.Drawing.Size(41, 23);
            this.button_SampleEdit.TabIndex = 25;
            this.button_SampleEdit.Text = "修改";
            this.button_SampleEdit.UseVisualStyleBackColor = true;
            this.button_SampleEdit.Click += new System.EventHandler(this.Button_SampleEdit_Click);
            // 
            // checkBox_SampleEnable
            // 
            this.checkBox_SampleEnable.AutoSize = true;
            this.checkBox_SampleEnable.Location = new System.Drawing.Point(39, 0);
            this.checkBox_SampleEnable.Name = "checkBox_SampleEnable";
            this.checkBox_SampleEnable.Size = new System.Drawing.Size(48, 16);
            this.checkBox_SampleEnable.TabIndex = 20;
            this.checkBox_SampleEnable.Text = "开启";
            this.checkBox_SampleEnable.UseVisualStyleBackColor = true;
            this.checkBox_SampleEnable.CheckedChanged += new System.EventHandler(this.CheckBox_SampleEnable_CheckedChanged);
            // 
            // button_SampleDel
            // 
            this.button_SampleDel.Location = new System.Drawing.Point(53, 118);
            this.button_SampleDel.Name = "button_SampleDel";
            this.button_SampleDel.Size = new System.Drawing.Size(41, 23);
            this.button_SampleDel.TabIndex = 1;
            this.button_SampleDel.Text = "删除";
            this.button_SampleDel.UseVisualStyleBackColor = true;
            this.button_SampleDel.Click += new System.EventHandler(this.Button_SampleDel_Click);
            // 
            // button_SampleAdd
            // 
            this.button_SampleAdd.Location = new System.Drawing.Point(11, 118);
            this.button_SampleAdd.Name = "button_SampleAdd";
            this.button_SampleAdd.Size = new System.Drawing.Size(41, 23);
            this.button_SampleAdd.TabIndex = 0;
            this.button_SampleAdd.Text = "增加";
            this.button_SampleAdd.UseVisualStyleBackColor = true;
            this.button_SampleAdd.Click += new System.EventHandler(this.Button_SampleAdd_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.dataGridView_Sample);
            this.panel4.Location = new System.Drawing.Point(7, 369);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(195, 160);
            this.panel4.TabIndex = 18;
            // 
            // dataGridView_Sample
            // 
            this.dataGridView_Sample.AllowUserToAddRows = false;
            this.dataGridView_Sample.AllowUserToDeleteRows = false;
            this.dataGridView_Sample.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Sample.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column_SampleAxisRow,
            this.Column_SampleAxisCol,
            this.Column_SampleNum});
            this.dataGridView_Sample.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_Sample.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_Sample.Name = "dataGridView_Sample";
            this.dataGridView_Sample.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dataGridView_Sample.RowTemplate.Height = 23;
            this.dataGridView_Sample.Size = new System.Drawing.Size(195, 160);
            this.dataGridView_Sample.TabIndex = 2;
            // 
            // Column_SampleAxisRow
            // 
            this.Column_SampleAxisRow.FillWeight = 150F;
            this.Column_SampleAxisRow.Frozen = true;
            this.Column_SampleAxisRow.HeaderText = "X坐标";
            this.Column_SampleAxisRow.Name = "Column_SampleAxisRow";
            this.Column_SampleAxisRow.Width = 65;
            // 
            // Column_SampleAxisCol
            // 
            this.Column_SampleAxisCol.FillWeight = 150F;
            this.Column_SampleAxisCol.Frozen = true;
            this.Column_SampleAxisCol.HeaderText = "Y坐标";
            this.Column_SampleAxisCol.Name = "Column_SampleAxisCol";
            this.Column_SampleAxisCol.Width = 65;
            // 
            // Column_SampleNum
            // 
            this.Column_SampleNum.Frozen = true;
            this.Column_SampleNum.HeaderText = "数量";
            this.Column_SampleNum.Name = "Column_SampleNum";
            this.Column_SampleNum.ReadOnly = true;
            this.Column_SampleNum.Width = 65;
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
            this.button_SetGroupProperty.Click += new System.EventHandler(this.button_SetGroupProperty_Click);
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
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.button_AutoFocus);
            this.groupBox4.Controls.Add(this.button_MeasureItem);
            this.groupBox4.Location = new System.Drawing.Point(208, 281);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(102, 82);
            this.groupBox4.TabIndex = 16;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "功能项";
            // 
            // button_AutoFocus
            // 
            this.button_AutoFocus.Location = new System.Drawing.Point(0, 21);
            this.button_AutoFocus.Name = "button_AutoFocus";
            this.button_AutoFocus.Size = new System.Drawing.Size(88, 23);
            this.button_AutoFocus.TabIndex = 5;
            this.button_AutoFocus.Text = "设置自动对焦参数";
            this.button_AutoFocus.UseVisualStyleBackColor = true;
            this.button_AutoFocus.Click += new System.EventHandler(this.button_AutoFocus_Click);
            // 
            // button_MeasureItem
            // 
            this.button_MeasureItem.Location = new System.Drawing.Point(0, 51);
            this.button_MeasureItem.Name = "button_MeasureItem";
            this.button_MeasureItem.Size = new System.Drawing.Size(88, 23);
            this.button_MeasureItem.TabIndex = 13;
            this.button_MeasureItem.Text = "复检项";
            this.button_MeasureItem.UseVisualStyleBackColor = true;
            this.button_MeasureItem.Click += new System.EventHandler(this.button_MeasureItem_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.button_RefreshGroup);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.button_DeleteGroup);
            this.groupBox3.Controls.Add(this.button_AddGroup);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.textBox_GroupBin);
            this.groupBox3.Controls.Add(this.comboBox_MeasureGroup);
            this.groupBox3.Location = new System.Drawing.Point(208, 19);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(102, 152);
            this.groupBox3.TabIndex = 15;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "组";
            // 
            // button_RefreshGroup
            // 
            this.button_RefreshGroup.Location = new System.Drawing.Point(5, 125);
            this.button_RefreshGroup.Name = "button_RefreshGroup";
            this.button_RefreshGroup.Size = new System.Drawing.Size(88, 23);
            this.button_RefreshGroup.TabIndex = 19;
            this.button_RefreshGroup.Text = "刷新组信息";
            this.button_RefreshGroup.UseVisualStyleBackColor = true;
            this.button_RefreshGroup.Click += new System.EventHandler(this.button_RefreshGroup_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(17, 12);
            this.label2.TabIndex = 18;
            this.label2.Text = "组";
            // 
            // button_DeleteGroup
            // 
            this.button_DeleteGroup.Location = new System.Drawing.Point(5, 98);
            this.button_DeleteGroup.Name = "button_DeleteGroup";
            this.button_DeleteGroup.Size = new System.Drawing.Size(88, 23);
            this.button_DeleteGroup.TabIndex = 17;
            this.button_DeleteGroup.Text = "删除组";
            this.button_DeleteGroup.UseVisualStyleBackColor = true;
            this.button_DeleteGroup.Click += new System.EventHandler(this.button_DeleteGroup_Click);
            // 
            // button_AddGroup
            // 
            this.button_AddGroup.Location = new System.Drawing.Point(5, 72);
            this.button_AddGroup.Name = "button_AddGroup";
            this.button_AddGroup.Size = new System.Drawing.Size(88, 23);
            this.button_AddGroup.TabIndex = 16;
            this.button_AddGroup.Text = "增加组";
            this.button_AddGroup.UseVisualStyleBackColor = true;
            this.button_AddGroup.Click += new System.EventHandler(this.button_AddGroup_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 12);
            this.label1.TabIndex = 15;
            this.label1.Text = "Bin";
            // 
            // textBox_GroupBin
            // 
            this.textBox_GroupBin.Location = new System.Drawing.Point(38, 45);
            this.textBox_GroupBin.Name = "textBox_GroupBin";
            this.textBox_GroupBin.Size = new System.Drawing.Size(55, 21);
            this.textBox_GroupBin.TabIndex = 14;
            // 
            // comboBox_MeasureGroup
            // 
            this.comboBox_MeasureGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_MeasureGroup.FormattingEnabled = true;
            this.comboBox_MeasureGroup.Location = new System.Drawing.Point(38, 19);
            this.comboBox_MeasureGroup.Name = "comboBox_MeasureGroup";
            this.comboBox_MeasureGroup.Size = new System.Drawing.Size(55, 20);
            this.comboBox_MeasureGroup.TabIndex = 13;
            this.comboBox_MeasureGroup.SelectedIndexChanged += new System.EventHandler(this.comboBox_MeasureGroup_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button_MeasureMsgEdit);
            this.groupBox2.Controls.Add(this.button_MeasureMsgAdd);
            this.groupBox2.Controls.Add(this.button_MeasureMsgDel);
            this.groupBox2.Location = new System.Drawing.Point(208, 173);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(102, 104);
            this.groupBox2.TabIndex = 14;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "组表格操作";
            // 
            // button_MeasureMsgEdit
            // 
            this.button_MeasureMsgEdit.Location = new System.Drawing.Point(6, 45);
            this.button_MeasureMsgEdit.Name = "button_MeasureMsgEdit";
            this.button_MeasureMsgEdit.Size = new System.Drawing.Size(75, 23);
            this.button_MeasureMsgEdit.TabIndex = 3;
            this.button_MeasureMsgEdit.Text = "修改";
            this.button_MeasureMsgEdit.UseVisualStyleBackColor = true;
            this.button_MeasureMsgEdit.Click += new System.EventHandler(this.button_MeasureMsgEdit_Click);
            // 
            // button_MeasureMsgAdd
            // 
            this.button_MeasureMsgAdd.Location = new System.Drawing.Point(6, 17);
            this.button_MeasureMsgAdd.Name = "button_MeasureMsgAdd";
            this.button_MeasureMsgAdd.Size = new System.Drawing.Size(75, 23);
            this.button_MeasureMsgAdd.TabIndex = 2;
            this.button_MeasureMsgAdd.Text = "增加";
            this.button_MeasureMsgAdd.UseVisualStyleBackColor = true;
            this.button_MeasureMsgAdd.Click += new System.EventHandler(this.button_MeasureMsgAdd_Click);
            // 
            // button_MeasureMsgDel
            // 
            this.button_MeasureMsgDel.Location = new System.Drawing.Point(6, 74);
            this.button_MeasureMsgDel.Name = "button_MeasureMsgDel";
            this.button_MeasureMsgDel.Size = new System.Drawing.Size(75, 23);
            this.button_MeasureMsgDel.TabIndex = 4;
            this.button_MeasureMsgDel.Text = "删除";
            this.button_MeasureMsgDel.UseVisualStyleBackColor = true;
            this.button_MeasureMsgDel.Click += new System.EventHandler(this.button_MeasureMsgDel_Click);
            // 
            // panel_MeasureMsg
            // 
            this.panel_MeasureMsg.AutoScroll = true;
            this.panel_MeasureMsg.Controls.Add(this.dataGridView_MeasureMsg);
            this.panel_MeasureMsg.Location = new System.Drawing.Point(6, 20);
            this.panel_MeasureMsg.Name = "panel_MeasureMsg";
            this.panel_MeasureMsg.Size = new System.Drawing.Size(196, 343);
            this.panel_MeasureMsg.TabIndex = 1;
            // 
            // dataGridView_MeasureMsg
            // 
            this.dataGridView_MeasureMsg.AllowUserToAddRows = false;
            this.dataGridView_MeasureMsg.AllowUserToDeleteRows = false;
            this.dataGridView_MeasureMsg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_MeasureMsg.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column_Row,
            this.Column_Col,
            this.Column_Bin});
            this.dataGridView_MeasureMsg.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_MeasureMsg.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_MeasureMsg.Name = "dataGridView_MeasureMsg";
            this.dataGridView_MeasureMsg.ReadOnly = true;
            this.dataGridView_MeasureMsg.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dataGridView_MeasureMsg.RowTemplate.Height = 23;
            this.dataGridView_MeasureMsg.Size = new System.Drawing.Size(196, 343);
            this.dataGridView_MeasureMsg.TabIndex = 0;
            this.dataGridView_MeasureMsg.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_MeasureMsg_CellDoubleClick);
            this.dataGridView_MeasureMsg.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dataGridView_MeasureMsg_RowsAdded);
            this.dataGridView_MeasureMsg.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dataGridView_MeasureMsg_RowsRemoved);
            // 
            // Column_Row
            // 
            this.Column_Row.FillWeight = 150F;
            this.Column_Row.Frozen = true;
            this.Column_Row.HeaderText = "行坐标";
            this.Column_Row.Name = "Column_Row";
            this.Column_Row.ReadOnly = true;
            this.Column_Row.Width = 65;
            // 
            // Column_Col
            // 
            this.Column_Col.FillWeight = 150F;
            this.Column_Col.Frozen = true;
            this.Column_Col.HeaderText = "列坐标";
            this.Column_Col.Name = "Column_Col";
            this.Column_Col.ReadOnly = true;
            this.Column_Col.Width = 65;
            // 
            // Column_Bin
            // 
            this.Column_Bin.Frozen = true;
            this.Column_Bin.HeaderText = "Bin";
            this.Column_Bin.Name = "Column_Bin";
            this.Column_Bin.ReadOnly = true;
            this.Column_Bin.Width = 65;
            // 
            // groupBox1
            // 
            this.tableLayoutPanel3.SetColumnSpan(this.groupBox1, 2);
            this.groupBox1.Controls.Add(this.button_LoadMap);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.button_MeasureParamSet);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 560);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(493, 69);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "复检参数配置";
            // 
            // button_LoadMap
            // 
            this.button_LoadMap.Location = new System.Drawing.Point(131, 14);
            this.button_LoadMap.Name = "button_LoadMap";
            this.button_LoadMap.Size = new System.Drawing.Size(109, 38);
            this.button_LoadMap.TabIndex = 2;
            this.button_LoadMap.Text = "加载原始Map";
            this.button_LoadMap.UseVisualStyleBackColor = true;
            this.button_LoadMap.Click += new System.EventHandler(this.button_LoadMap_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(246, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(118, 38);
            this.button2.TabIndex = 1;
            this.button2.Text = "复检相机参数设置";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button_MeasureParamSet
            // 
            this.button_MeasureParamSet.Location = new System.Drawing.Point(11, 14);
            this.button_MeasureParamSet.Name = "button_MeasureParamSet";
            this.button_MeasureParamSet.Size = new System.Drawing.Size(114, 38);
            this.button_MeasureParamSet.TabIndex = 0;
            this.button_MeasureParamSet.Text = "保存复检参数配置";
            this.button_MeasureParamSet.UseVisualStyleBackColor = true;
            this.button_MeasureParamSet.Click += new System.EventHandler(this.button_MeasureParamSet_Click);
            // 
            // cbx_useAll
            // 
            this.cbx_useAll.AutoSize = true;
            this.cbx_useAll.Location = new System.Drawing.Point(6, 20);
            this.cbx_useAll.Name = "cbx_useAll";
            this.cbx_useAll.Size = new System.Drawing.Size(72, 16);
            this.cbx_useAll.TabIndex = 32;
            this.cbx_useAll.Text = "适用全组";
            this.cbx_useAll.UseVisualStyleBackColor = true;
            this.cbx_useAll.CheckedChanged += new System.EventHandler(this.cbx_useAll_CheckedChanged);
            // 
            // FormMeasureManage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1336, 659);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormMeasureManage";
            this.Text = "MeasureManage";
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.groupBox_MeasureMsg.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Sample)).EndInit();
            this.panel2.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.panel_MeasureMsg.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_MeasureMsg)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.CheckBox ckb_fontInspect;
        private System.Windows.Forms.GroupBox groupBox_MsgPictureView;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button_MeasureParamSet;
        private System.Windows.Forms.GroupBox groupBox_MeasureMsg;
        private System.Windows.Forms.Button button_MeasureMsgDel;
        private System.Windows.Forms.Button button_MeasureMsgEdit;
        private System.Windows.Forms.Button button_MeasureMsgAdd;
        private System.Windows.Forms.Panel panel_MeasureMsg;
        private System.Windows.Forms.DataGridView dataGridView_MeasureMsg;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button button_LoadMap;
        private System.Windows.Forms.Button button_AutoFocus;
        private System.Windows.Forms.Button button_MeasureItem;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private WaferDisp.WaferGrid waferGrid_Ori;
        private System.Windows.Forms.TabPage tabPage2;
        private ViewWindow.HWindow_Final hWindow_Final1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button_DeleteGroup;
        private System.Windows.Forms.Button button_AddGroup;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_GroupBin;
        private System.Windows.Forms.ComboBox comboBox_MeasureGroup;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.PropertyGrid propertyGrid_GroupParam;
        private System.Windows.Forms.Button button_SetGroupProperty;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_Row;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_Col;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_Bin;
        private System.Windows.Forms.Button button_RefreshGroup;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.CheckBox checkBox_SampleEnable;
        private System.Windows.Forms.Button button_SampleDel;
        private System.Windows.Forms.Button button_SampleAdd;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button button_SampleEdit;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox_Num;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_AxisY;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_AxisX;
        private System.Windows.Forms.DataGridView dataGridView_Sample;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_SampleAxisRow;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_SampleAxisCol;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column_SampleNum;
        private System.Windows.Forms.CheckBox cbx_useAll;
    }
}