namespace RecipeManager
{
    partial class frmInputText
    {






        /// <summary>        /// Required designer variable.        /// </summary>        private System.ComponentModel.IContainer components = null;









        /// <summary>        /// Clean up any resources being used.        /// </summary>        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>        protected override void Dispose(bool disposing)        {            if (disposing && (components != null))            {                components.Dispose();            }            base.Dispose(disposing);        }











        #region Windows Form Designer generated code
        /// <summary>        /// Required method for Designer support - do not modify        /// the contents of this method with the code editor.        /// </summary>        private void InitializeComponent()        {            this.txtData = new System.Windows.Forms.TextBox();            this.btnOk = new System.Windows.Forms.Button();            this.button_Cancel = new System.Windows.Forms.Button();            this.SuspendLayout();
            // 
            // txtData
            // 
            this.txtData.Location = new System.Drawing.Point(12, 22);            this.txtData.Name = "txtData";            this.txtData.Size = new System.Drawing.Size(341, 21);            this.txtData.TabIndex = 0;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(197, 65);            this.btnOk.Name = "btnOk";            this.btnOk.Size = new System.Drawing.Size(75, 23);            this.btnOk.TabIndex = 1;            this.btnOk.Text = "确定";            this.btnOk.UseVisualStyleBackColor = true;            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // button_Cancel
            // 
            this.button_Cancel.Location = new System.Drawing.Point(278, 65);            this.button_Cancel.Name = "button_Cancel";            this.button_Cancel.Size = new System.Drawing.Size(75, 23);            this.button_Cancel.TabIndex = 2;            this.button_Cancel.Text = "取消";            this.button_Cancel.UseVisualStyleBackColor = true;            this.button_Cancel.Click += new System.EventHandler(this.button_Cancel_Click);
            // 
            // frmImputText
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;            this.ClientSize = new System.Drawing.Size(369, 103);            this.Controls.Add(this.button_Cancel);            this.Controls.Add(this.btnOk);            this.Controls.Add(this.txtData);            this.Name = "frmImputText";            this.Text = "请输入:";            this.ResumeLayout(false);            this.PerformLayout();        }



        #endregion
        private System.Windows.Forms.TextBox txtData;        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button button_Cancel;
    }
}