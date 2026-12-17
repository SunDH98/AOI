namespace EquipSecsNet
{
    partial class VariableView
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
            this.label6 = new System.Windows.Forms.Label();
            this.listViewHistory = new System.Windows.Forms.ListView();
            this.listViewData = new System.Windows.Forms.ListView();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonSetValue = new System.Windows.Forms.Button();
            this.textBoxValue = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxSelID = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.buttonUpdateValue = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(0, 5);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(1180, 20);
            this.label6.TabIndex = 112;
            this.label6.Text = "把设备的数据提供给Host读取，Host只能读取而不能修改这些数据";
            // 
            // listViewHistory
            // 
            this.listViewHistory.GridLines = true;
            this.listViewHistory.Location = new System.Drawing.Point(0, 490);
            this.listViewHistory.Name = "listViewHistory";
            this.listViewHistory.Size = new System.Drawing.Size(1180, 150);
            this.listViewHistory.TabIndex = 113;
            this.listViewHistory.UseCompatibleStateImageBehavior = false;
            this.listViewHistory.View = System.Windows.Forms.View.Details;
            // 
            // listViewData
            // 
            this.listViewData.FullRowSelect = true;
            this.listViewData.GridLines = true;
            this.listViewData.Location = new System.Drawing.Point(0, 30);
            this.listViewData.MultiSelect = false;
            this.listViewData.Name = "listViewData";
            this.listViewData.Size = new System.Drawing.Size(1180, 370);
            this.listViewData.TabIndex = 114;
            this.listViewData.UseCompatibleStateImageBehavior = false;
            this.listViewData.View = System.Windows.Forms.View.Details;
            this.listViewData.SelectedIndexChanged += new System.EventHandler(this.listViewData_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(0, 470);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 16);
            this.label1.TabIndex = 115;
            this.label1.Text = "操作历史";
            // 
            // buttonSetValue
            // 
            this.buttonSetValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(213)))), ((int)(((byte)(234)))));
            this.buttonSetValue.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonSetValue.Location = new System.Drawing.Point(1060, 420);
            this.buttonSetValue.Name = "buttonSetValue";
            this.buttonSetValue.Size = new System.Drawing.Size(100, 30);
            this.buttonSetValue.TabIndex = 126;
            this.buttonSetValue.Text = "设置值";
            this.buttonSetValue.UseVisualStyleBackColor = false;
            this.buttonSetValue.Click += new System.EventHandler(this.buttonSetValue_Click);
            // 
            // textBoxValue
            // 
            this.textBoxValue.Location = new System.Drawing.Point(650, 420);
            this.textBoxValue.Multiline = true;
            this.textBoxValue.Name = "textBoxValue";
            this.textBoxValue.Size = new System.Drawing.Size(400, 30);
            this.textBoxValue.TabIndex = 124;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(120, 428);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 16);
            this.label2.TabIndex = 127;
            this.label2.Text = "选择ID：";
            // 
            // textBoxSelID
            // 
            this.textBoxSelID.Location = new System.Drawing.Point(186, 420);
            this.textBoxSelID.Multiline = true;
            this.textBoxSelID.Name = "textBoxSelID";
            this.textBoxSelID.ReadOnly = true;
            this.textBoxSelID.Size = new System.Drawing.Size(100, 30);
            this.textBoxSelID.TabIndex = 128;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(540, 427);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 16);
            this.label3.TabIndex = 129;
            this.label3.Text = "新的变量值：";
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(359, 420);
            this.textBoxName.Multiline = true;
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.ReadOnly = true;
            this.textBoxName.Size = new System.Drawing.Size(175, 30);
            this.textBoxName.TabIndex = 131;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(297, 428);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 16);
            this.label4.TabIndex = 130;
            this.label4.Text = "名称：";
            // 
            // buttonUpdateValue
            // 
            this.buttonUpdateValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(213)))), ((int)(((byte)(234)))));
            this.buttonUpdateValue.ForeColor = System.Drawing.SystemColors.ControlText;
            this.buttonUpdateValue.Location = new System.Drawing.Point(1060, 455);
            this.buttonUpdateValue.Name = "buttonUpdateValue";
            this.buttonUpdateValue.Size = new System.Drawing.Size(100, 30);
            this.buttonUpdateValue.TabIndex = 132;
            this.buttonUpdateValue.Text = "刷新所有值";
            this.buttonUpdateValue.UseVisualStyleBackColor = false;
            this.buttonUpdateValue.Click += new System.EventHandler(this.buttonUpdateValue_Click);
            // 
            // VariableView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 640);
            this.Controls.Add(this.buttonUpdateValue);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxSelID);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonSetValue);
            this.Controls.Add(this.textBoxValue);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.listViewData);
            this.Controls.Add(this.listViewHistory);
            this.Controls.Add(this.label6);
            this.Font = new System.Drawing.Font("宋体", 12F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "VariableView";
            this.Text = "EventView";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ListView listViewHistory;
        private System.Windows.Forms.ListView listViewData;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonSetValue;
        private System.Windows.Forms.TextBox textBoxValue;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxSelID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttonUpdateValue;
    }
}