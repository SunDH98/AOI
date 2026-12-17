namespace WaferEditor
{
    partial class FormWaferEditor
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
            this.panel_Global = new System.Windows.Forms.Panel();
            this.splitContainer_Global_1 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel_Map = new System.Windows.Forms.TableLayoutPanel();
            this.waferGrid = new WaferDisp.WaferGrid();
            this.button_Load = new System.Windows.Forms.Button();
            this.button_Save = new System.Windows.Forms.Button();
            this.panel_Global.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer_Global_1)).BeginInit();
            this.splitContainer_Global_1.Panel1.SuspendLayout();
            this.splitContainer_Global_1.Panel2.SuspendLayout();
            this.splitContainer_Global_1.SuspendLayout();
            this.tableLayoutPanel_Map.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_Global
            // 
            this.panel_Global.Controls.Add(this.splitContainer_Global_1);
            this.panel_Global.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Global.Location = new System.Drawing.Point(0, 0);
            this.panel_Global.Name = "panel_Global";
            this.panel_Global.Size = new System.Drawing.Size(1397, 815);
            this.panel_Global.TabIndex = 0;
            // 
            // splitContainer_Global_1
            // 
            this.splitContainer_Global_1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer_Global_1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer_Global_1.Name = "splitContainer_Global_1";
            // 
            // splitContainer_Global_1.Panel1
            // 
            this.splitContainer_Global_1.Panel1.Controls.Add(this.tableLayoutPanel_Map);
            // 
            // splitContainer_Global_1.Panel2
            // 
            this.splitContainer_Global_1.Panel2.Controls.Add(this.button_Load);
            this.splitContainer_Global_1.Panel2.Controls.Add(this.button_Save);
            this.splitContainer_Global_1.Size = new System.Drawing.Size(1397, 815);
            this.splitContainer_Global_1.SplitterDistance = 1223;
            this.splitContainer_Global_1.TabIndex = 0;
            // 
            // tableLayoutPanel_Map
            // 
            this.tableLayoutPanel_Map.ColumnCount = 2;
            this.tableLayoutPanel_Map.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_Map.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_Map.Controls.Add(this.waferGrid, 0, 0);
            this.tableLayoutPanel_Map.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel_Map.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel_Map.Name = "tableLayoutPanel_Map";
            this.tableLayoutPanel_Map.RowCount = 2;
            this.tableLayoutPanel_Map.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_Map.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel_Map.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel_Map.Size = new System.Drawing.Size(1223, 815);
            this.tableLayoutPanel_Map.TabIndex = 0;
            // 
            // waferGrid
            // 
            this.tableLayoutPanel_Map.SetColumnSpan(this.waferGrid, 2);
            this.waferGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.waferGrid.IsDetail = true;
            this.waferGrid.Location = new System.Drawing.Point(0, 0);
            this.waferGrid.Margin = new System.Windows.Forms.Padding(0);
            this.waferGrid.Name = "waferGrid";
            this.tableLayoutPanel_Map.SetRowSpan(this.waferGrid, 2);
            this.waferGrid.Size = new System.Drawing.Size(1223, 815);
            this.waferGrid.TabIndex = 1;
            // 
            // button_Load
            // 
            this.button_Load.Location = new System.Drawing.Point(35, 534);
            this.button_Load.Name = "button_Load";
            this.button_Load.Size = new System.Drawing.Size(75, 61);
            this.button_Load.TabIndex = 1;
            this.button_Load.Text = "加载晶元档";
            this.button_Load.UseVisualStyleBackColor = true;
            this.button_Load.Click += new System.EventHandler(this.Button_Load_Click);
            // 
            // button_Save
            // 
            this.button_Save.Location = new System.Drawing.Point(35, 432);
            this.button_Save.Name = "button_Save";
            this.button_Save.Size = new System.Drawing.Size(75, 61);
            this.button_Save.TabIndex = 0;
            this.button_Save.Text = "保存晶元档";
            this.button_Save.UseVisualStyleBackColor = true;
            this.button_Save.Click += new System.EventHandler(this.Button_Save_Click);
            // 
            // FormWaferEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1397, 815);
            this.Controls.Add(this.panel_Global);
            this.Name = "FormWaferEditor";
            this.Text = "FormWaferEditor";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormWaferEditor_FormClosing);
            this.Load += new System.EventHandler(this.FormWaferEditor_Load);
            this.Shown += new System.EventHandler(this.FormWaferEditor_Shown);
            this.panel_Global.ResumeLayout(false);
            this.splitContainer_Global_1.Panel1.ResumeLayout(false);
            this.splitContainer_Global_1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer_Global_1)).EndInit();
            this.splitContainer_Global_1.ResumeLayout(false);
            this.tableLayoutPanel_Map.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_Global;
        private System.Windows.Forms.SplitContainer splitContainer_Global_1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_Map;
        private WaferDisp.WaferGrid waferGrid;
        private System.Windows.Forms.Button button_Load;
        private System.Windows.Forms.Button button_Save;
    }
}