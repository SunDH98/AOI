namespace InspectionSystem
{
    partial class MainForm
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
            this.txt_recipePath = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_recipeName = new System.Windows.Forms.TextBox();
            this.btn_load = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txt_recipePath
            // 
            this.txt_recipePath.Location = new System.Drawing.Point(93, 30);
            this.txt_recipePath.Name = "txt_recipePath";
            this.txt_recipePath.Size = new System.Drawing.Size(198, 25);
            this.txt_recipePath.TabIndex = 0;
            this.txt_recipePath.Text = "E:\\\\RecipeParam";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "配方路径:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "配方名称:";
            // 
            // txt_recipeName
            // 
            this.txt_recipeName.Location = new System.Drawing.Point(93, 61);
            this.txt_recipeName.Name = "txt_recipeName";
            this.txt_recipeName.Size = new System.Drawing.Size(198, 25);
            this.txt_recipeName.TabIndex = 2;
            this.txt_recipeName.Text = "default";
            // 
            // btn_load
            // 
            this.btn_load.Location = new System.Drawing.Point(79, 106);
            this.btn_load.Name = "btn_load";
            this.btn_load.Size = new System.Drawing.Size(122, 47);
            this.btn_load.TabIndex = 4;
            this.btn_load.Text = "加载配方";
            this.btn_load.UseVisualStyleBackColor = true;
            this.btn_load.Click += new System.EventHandler(this.btn_load_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(306, 165);
            this.Controls.Add(this.btn_load);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_recipeName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_recipePath);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_recipePath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_recipeName;
        private System.Windows.Forms.Button btn_load;
    }
}