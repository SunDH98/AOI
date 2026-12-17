namespace WaferEditor
{
    partial class FormWaferEditPlat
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
            this.button_OriWaferEditor = new System.Windows.Forms.Button();
            this.button_SpotCheck = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button_OriWaferEditor
            // 
            this.button_OriWaferEditor.Location = new System.Drawing.Point(22, 27);
            this.button_OriWaferEditor.Name = "button_OriWaferEditor";
            this.button_OriWaferEditor.Size = new System.Drawing.Size(110, 45);
            this.button_OriWaferEditor.TabIndex = 0;
            this.button_OriWaferEditor.Text = "编辑原始晶元";
            this.button_OriWaferEditor.UseVisualStyleBackColor = true;
            this.button_OriWaferEditor.Click += new System.EventHandler(this.Button_OriWaferEditor_Click);
            // 
            // button_SpotCheck
            // 
            this.button_SpotCheck.Location = new System.Drawing.Point(406, 27);
            this.button_SpotCheck.Name = "button_SpotCheck";
            this.button_SpotCheck.Size = new System.Drawing.Size(110, 45);
            this.button_SpotCheck.TabIndex = 1;
            this.button_SpotCheck.Text = "设置抽检区域";
            this.button_SpotCheck.UseVisualStyleBackColor = true;
            this.button_SpotCheck.Click += new System.EventHandler(this.Button_SpotCheck_Click);
            // 
            // FormWaferEditPlat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(548, 108);
            this.Controls.Add(this.button_SpotCheck);
            this.Controls.Add(this.button_OriWaferEditor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormWaferEditPlat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WaferEditPlat";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormWaferEditPlat_FormClosing);
            this.Load += new System.EventHandler(this.FormWaferEditPlat_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button_OriWaferEditor;
        private System.Windows.Forms.Button button_SpotCheck;
    }
}

