namespace Measurement
{
    partial class SettingParameter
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
            this.SaveModelParam_button = new System.Windows.Forms.Button();
            this.propertyGrid_InspData = new System.Windows.Forms.PropertyGrid();
            this.SuspendLayout();
            // 
            // SaveModelParam_button
            // 
            this.SaveModelParam_button.Location = new System.Drawing.Point(292, 436);
            this.SaveModelParam_button.Margin = new System.Windows.Forms.Padding(2);
            this.SaveModelParam_button.Name = "SaveModelParam_button";
            this.SaveModelParam_button.Size = new System.Drawing.Size(89, 30);
            this.SaveModelParam_button.TabIndex = 7;
            this.SaveModelParam_button.Text = "修改参数";
            this.SaveModelParam_button.UseVisualStyleBackColor = true;
            this.SaveModelParam_button.Click += new System.EventHandler(this.SaveModelParam_button_Click);
            // 
            // propertyGrid_InspData
            // 
            this.propertyGrid_InspData.Location = new System.Drawing.Point(-3, -3);
            this.propertyGrid_InspData.Margin = new System.Windows.Forms.Padding(2);
            this.propertyGrid_InspData.Name = "propertyGrid_InspData";
            this.propertyGrid_InspData.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.propertyGrid_InspData.Size = new System.Drawing.Size(412, 434);
            this.propertyGrid_InspData.TabIndex = 8;
            // 
            // SettingParameter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(409, 465);
            this.Controls.Add(this.propertyGrid_InspData);
            this.Controls.Add(this.SaveModelParam_button);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "SettingParameter";
            this.Text = "模板参数";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button SaveModelParam_button;
        private System.Windows.Forms.PropertyGrid propertyGrid_InspData;
    }
}