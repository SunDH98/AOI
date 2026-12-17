namespace InspectionSystem
{
    partial class FormGetCryImg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGetCryImg));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.btn_createMatch = new System.Windows.Forms.Button();
            this.LeftMove = new System.Windows.Forms.Button();
            this.nud_moveDistance = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.RightMove = new System.Windows.Forms.Button();
            this.FowardMove = new System.Windows.Forms.Button();
            this.BackMove = new System.Windows.Forms.Button();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.cbx_dies = new System.Windows.Forms.ComboBox();
            this.cbx_dieTypes = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.gbx_regions = new System.Windows.Forms.GroupBox();
            this.btn_showArea = new System.Windows.Forms.Button();
            this.hWindow_main = new ViewWindow.HWindow_Final();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_moveDistance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.hWindow_main);
            this.splitContainer1.Size = new System.Drawing.Size(1406, 814);
            this.splitContainer1.SplitterDistance = 192;
            this.splitContainer1.TabIndex = 0;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.btn_createMatch);
            this.splitContainer2.Panel1.Controls.Add(this.LeftMove);
            this.splitContainer2.Panel1.Controls.Add(this.nud_moveDistance);
            this.splitContainer2.Panel1.Controls.Add(this.label4);
            this.splitContainer2.Panel1.Controls.Add(this.label1);
            this.splitContainer2.Panel1.Controls.Add(this.RightMove);
            this.splitContainer2.Panel1.Controls.Add(this.FowardMove);
            this.splitContainer2.Panel1.Controls.Add(this.BackMove);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.splitContainer3);
            this.splitContainer2.Size = new System.Drawing.Size(192, 814);
            this.splitContainer2.SplitterDistance = 227;
            this.splitContainer2.TabIndex = 33;
            // 
            // btn_createMatch
            // 
            this.btn_createMatch.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btn_createMatch.Location = new System.Drawing.Point(0, 204);
            this.btn_createMatch.Name = "btn_createMatch";
            this.btn_createMatch.Size = new System.Drawing.Size(192, 23);
            this.btn_createMatch.TabIndex = 34;
            this.btn_createMatch.Text = "创建定位(以当前晶粒)";
            this.btn_createMatch.UseVisualStyleBackColor = true;
            this.btn_createMatch.Click += new System.EventHandler(this.btn_createMatch_Click);
            // 
            // LeftMove
            // 
            this.LeftMove.FlatAppearance.BorderSize = 0;
            this.LeftMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.LeftMove.Image = ((System.Drawing.Image)(resources.GetObject("LeftMove.Image")));
            this.LeftMove.Location = new System.Drawing.Point(20, 57);
            this.LeftMove.Margin = new System.Windows.Forms.Padding(4);
            this.LeftMove.Name = "LeftMove";
            this.LeftMove.Size = new System.Drawing.Size(42, 40);
            this.LeftMove.TabIndex = 28;
            this.LeftMove.UseVisualStyleBackColor = true;
            this.LeftMove.Click += new System.EventHandler(this.LeftMove_Click);
            // 
            // nud_moveDistance
            // 
            this.nud_moveDistance.Location = new System.Drawing.Point(81, 151);
            this.nud_moveDistance.Name = "nud_moveDistance";
            this.nud_moveDistance.Size = new System.Drawing.Size(77, 21);
            this.nud_moveDistance.TabIndex = 32;
            this.nud_moveDistance.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(68, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 15);
            this.label4.TabIndex = 30;
            this.label4.Text = "pixel";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 155);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 12);
            this.label1.TabIndex = 31;
            this.label1.Text = "移动范围:";
            // 
            // RightMove
            // 
            this.RightMove.FlatAppearance.BorderSize = 0;
            this.RightMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.RightMove.Image = ((System.Drawing.Image)(resources.GetObject("RightMove.Image")));
            this.RightMove.Location = new System.Drawing.Point(113, 57);
            this.RightMove.Margin = new System.Windows.Forms.Padding(4);
            this.RightMove.Name = "RightMove";
            this.RightMove.Size = new System.Drawing.Size(42, 40);
            this.RightMove.TabIndex = 29;
            this.RightMove.UseVisualStyleBackColor = true;
            this.RightMove.Click += new System.EventHandler(this.RightMove_Click);
            // 
            // FowardMove
            // 
            this.FowardMove.FlatAppearance.BorderSize = 0;
            this.FowardMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FowardMove.Image = ((System.Drawing.Image)(resources.GetObject("FowardMove.Image")));
            this.FowardMove.Location = new System.Drawing.Point(68, 6);
            this.FowardMove.Margin = new System.Windows.Forms.Padding(4);
            this.FowardMove.Name = "FowardMove";
            this.FowardMove.Size = new System.Drawing.Size(42, 40);
            this.FowardMove.TabIndex = 26;
            this.FowardMove.UseVisualStyleBackColor = true;
            this.FowardMove.Click += new System.EventHandler(this.FowardMove_Click);
            // 
            // BackMove
            // 
            this.BackMove.FlatAppearance.BorderSize = 0;
            this.BackMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BackMove.Image = ((System.Drawing.Image)(resources.GetObject("BackMove.Image")));
            this.BackMove.Location = new System.Drawing.Point(68, 104);
            this.BackMove.Margin = new System.Windows.Forms.Padding(4);
            this.BackMove.Name = "BackMove";
            this.BackMove.Size = new System.Drawing.Size(42, 40);
            this.BackMove.TabIndex = 27;
            this.BackMove.UseVisualStyleBackColor = true;
            this.BackMove.Click += new System.EventHandler(this.BackMove_Click);
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.cbx_dies);
            this.splitContainer3.Panel1.Controls.Add(this.cbx_dieTypes);
            this.splitContainer3.Panel1.Controls.Add(this.label3);
            this.splitContainer3.Panel1.Controls.Add(this.label2);
            // 
            // splitContainer3.Panel2
            // 
            this.splitContainer3.Panel2.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer3.Size = new System.Drawing.Size(192, 583);
            this.splitContainer3.SplitterDistance = 58;
            this.splitContainer3.TabIndex = 0;
            // 
            // cbx_dies
            // 
            this.cbx_dies.FormattingEnabled = true;
            this.cbx_dies.Location = new System.Drawing.Point(50, 32);
            this.cbx_dies.Name = "cbx_dies";
            this.cbx_dies.Size = new System.Drawing.Size(121, 20);
            this.cbx_dies.TabIndex = 3;
            this.cbx_dies.SelectedIndexChanged += new System.EventHandler(this.cbx_dies_SelectedIndexChanged);
            // 
            // cbx_dieTypes
            // 
            this.cbx_dieTypes.FormattingEnabled = true;
            this.cbx_dieTypes.Location = new System.Drawing.Point(50, 7);
            this.cbx_dieTypes.Name = "cbx_dieTypes";
            this.cbx_dieTypes.Size = new System.Drawing.Size(121, 20);
            this.cbx_dieTypes.TabIndex = 2;
            this.cbx_dieTypes.SelectedIndexChanged += new System.EventHandler(this.cbx_dieTypes_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(13, 35);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 12);
            this.label3.TabIndex = 1;
            this.label3.Text = "晶粒:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "类型:";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.gbx_regions, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.btn_showArea, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 8.634538F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 91.36546F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(192, 521);
            this.tableLayoutPanel1.TabIndex = 35;
            // 
            // gbx_regions
            // 
            this.gbx_regions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbx_regions.Location = new System.Drawing.Point(3, 47);
            this.gbx_regions.Name = "gbx_regions";
            this.gbx_regions.Size = new System.Drawing.Size(186, 471);
            this.gbx_regions.TabIndex = 0;
            this.gbx_regions.TabStop = false;
            this.gbx_regions.Text = "包含区域";
            // 
            // btn_showArea
            // 
            this.btn_showArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_showArea.Location = new System.Drawing.Point(3, 3);
            this.btn_showArea.Name = "btn_showArea";
            this.btn_showArea.Size = new System.Drawing.Size(186, 38);
            this.btn_showArea.TabIndex = 35;
            this.btn_showArea.Text = "显示位置";
            this.btn_showArea.UseVisualStyleBackColor = true;
            this.btn_showArea.Click += new System.EventHandler(this.btn_showArea_Click);
            // 
            // hWindow_main
            // 
            this.hWindow_main.AllowDrop = true;
            this.hWindow_main.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindow_main.IsbarVisible = true;
            this.hWindow_main.Location = new System.Drawing.Point(0, 0);
            this.hWindow_main.Name = "hWindow_main";
            this.hWindow_main.Size = new System.Drawing.Size(1210, 814);
            this.hWindow_main.TabIndex = 2;
            this.hWindow_main.SignalClick += new ViewWindow.HWindow_Final.SignalClickHandle(this.hWindow_main_SignalClick);
            // 
            // FormGetCryImg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1406, 814);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FormGetCryImg";
            this.Text = "FormGetCryImg";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_moveDistance)).EndInit();
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel1.PerformLayout();
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private ViewWindow.HWindow_Final hWindow_main;
        private System.Windows.Forms.Button FowardMove;
        private System.Windows.Forms.Button LeftMove;
        private System.Windows.Forms.Button BackMove;
        private System.Windows.Forms.Button RightMove;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.NumericUpDown nud_moveDistance;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.ComboBox cbx_dies;
        private System.Windows.Forms.ComboBox cbx_dieTypes;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox gbx_regions;
        private System.Windows.Forms.Button btn_createMatch;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btn_showArea;
    }
}