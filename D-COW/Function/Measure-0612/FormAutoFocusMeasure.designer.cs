namespace D_AOISystem
{
    partial class FormAutoFocusMeasure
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
            this.AutoFocusButton = new System.Windows.Forms.Button();
            this.OpenCamera = new System.Windows.Forms.Button();
            this.CloseCamera = new System.Windows.Forms.Button();
            this.Set = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
            this.button_Model = new System.Windows.Forms.Button();
            this.hWindow_Final1 = new ViewWindow.HWindow_Final();
            this.SuspendLayout();
            // 
            // AutoFocusButton
            // 
            this.AutoFocusButton.Location = new System.Drawing.Point(820, 174);
            this.AutoFocusButton.Name = "AutoFocusButton";
            this.AutoFocusButton.Size = new System.Drawing.Size(75, 73);
            this.AutoFocusButton.TabIndex = 23;
            this.AutoFocusButton.Text = "自动对焦";
            this.AutoFocusButton.UseVisualStyleBackColor = true;
            this.AutoFocusButton.Click += new System.EventHandler(this.AutoFocusButton_Click);
            // 
            // OpenCamera
            // 
            this.OpenCamera.Location = new System.Drawing.Point(820, 7);
            this.OpenCamera.Name = "OpenCamera";
            this.OpenCamera.Size = new System.Drawing.Size(75, 73);
            this.OpenCamera.TabIndex = 24;
            this.OpenCamera.Text = "打开相机";
            this.OpenCamera.UseVisualStyleBackColor = true;
            this.OpenCamera.Click += new System.EventHandler(this.OpenCamera_Click);
            // 
            // CloseCamera
            // 
            this.CloseCamera.Location = new System.Drawing.Point(820, 90);
            this.CloseCamera.Name = "CloseCamera";
            this.CloseCamera.Size = new System.Drawing.Size(75, 73);
            this.CloseCamera.TabIndex = 25;
            this.CloseCamera.Text = "关闭相机";
            this.CloseCamera.UseVisualStyleBackColor = true;
            this.CloseCamera.Click += new System.EventHandler(this.CloseCamera_Click);
            // 
            // Set
            // 
            this.Set.Location = new System.Drawing.Point(820, 258);
            this.Set.Name = "Set";
            this.Set.Size = new System.Drawing.Size(75, 73);
            this.Set.TabIndex = 35;
            this.Set.Text = "设置";
            this.Set.UseVisualStyleBackColor = true;
            this.Set.Click += new System.EventHandler(this.Set_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.Location = new System.Drawing.Point(901, 5);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.propertyGrid1.Size = new System.Drawing.Size(182, 602);
            this.propertyGrid1.TabIndex = 37;
            this.propertyGrid1.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(this.propertyGrid1_PropertyValueChanged);
            // 
            // button_Model
            // 
            this.button_Model.Location = new System.Drawing.Point(821, 360);
            this.button_Model.Name = "button_Model";
            this.button_Model.Size = new System.Drawing.Size(75, 51);
            this.button_Model.TabIndex = 38;
            this.button_Model.Text = "模板设置";
            this.button_Model.UseVisualStyleBackColor = true;
            this.button_Model.Click += new System.EventHandler(this.button_Model_Click);
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.IsbarVisible = true;
            this.hWindow_Final1.Location = new System.Drawing.Point(8, 8);
            this.hWindow_Final1.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(809, 599);
            this.hWindow_Final1.TabIndex = 39;
            // 
            // FormAutoFocusMeasure
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1092, 612);
            this.Controls.Add(this.hWindow_Final1);
            this.Controls.Add(this.button_Model);
            this.Controls.Add(this.propertyGrid1);
            this.Controls.Add(this.Set);
            this.Controls.Add(this.CloseCamera);
            this.Controls.Add(this.OpenCamera);
            this.Controls.Add(this.AutoFocusButton);
            this.Name = "FormAutoFocusMeasure";
            this.Text = "FormAutoFocus";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormAutoFocus_FormClosing);
            this.Load += new System.EventHandler(this.FormAutoFocus_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button AutoFocusButton;
        private System.Windows.Forms.Button OpenCamera;
        private System.Windows.Forms.Button CloseCamera;
        private System.Windows.Forms.Button Set;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.PropertyGrid propertyGrid1;
        private System.Windows.Forms.Button button_Model;
        private ViewWindow.HWindow_Final hWindow_Final1;
    }
}