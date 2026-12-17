namespace D_AOISystem
{
    partial class FormAutoFocus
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
            this.hWind = new HalconDotNet.HWindowControl();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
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
            // hWind
            // 
            this.hWind.BackColor = System.Drawing.Color.Black;
            this.hWind.BorderColor = System.Drawing.Color.Black;
            this.hWind.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWind.Location = new System.Drawing.Point(12, 5);
            this.hWind.Name = "hWind";
            this.hWind.Size = new System.Drawing.Size(802, 646);
            this.hWind.TabIndex = 36;
            this.hWind.WindowSize = new System.Drawing.Size(802, 646);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.Location = new System.Drawing.Point(901, 5);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.Size = new System.Drawing.Size(182, 602);
            this.propertyGrid1.TabIndex = 37;
            this.propertyGrid1.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(this.propertyGrid1_PropertyValueChanged);
            // 
            // FormAutoFocus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1092, 656);
            this.Controls.Add(this.propertyGrid1);
            this.Controls.Add(this.hWind);
            this.Controls.Add(this.Set);
            this.Controls.Add(this.CloseCamera);
            this.Controls.Add(this.OpenCamera);
            this.Controls.Add(this.AutoFocusButton);
            this.Name = "FormAutoFocus";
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
        private HalconDotNet.HWindowControl hWind;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.PropertyGrid propertyGrid1;

    }
}