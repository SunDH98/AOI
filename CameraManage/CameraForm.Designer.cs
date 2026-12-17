namespace CameraFactory
{
    partial class CameraForm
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
            this.button_FindCamera = new System.Windows.Forms.Button();
            this.button_SetPara = new System.Windows.Forms.Button();
            this.button_init = new System.Windows.Forms.Button();
            this.button_OpenCamera = new System.Windows.Forms.Button();
            this.button_CloseCamera = new System.Windows.Forms.Button();
            this.button_StartCapture = new System.Windows.Forms.Button();
            this.button_StopCapture = new System.Windows.Forms.Button();
            this.button_SoftTrig = new System.Windows.Forms.Button();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.button_Show = new System.Windows.Forms.Button();
            this.collectionEditControl1 = new DTools.CollectionEditControl();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // button_FindCamera
            // 
            this.button_FindCamera.Location = new System.Drawing.Point(12, 37);
            this.button_FindCamera.Name = "button_FindCamera";
            this.button_FindCamera.Size = new System.Drawing.Size(75, 23);
            this.button_FindCamera.TabIndex = 1;
            this.button_FindCamera.Text = "查找相机";
            this.button_FindCamera.UseVisualStyleBackColor = true;
            this.button_FindCamera.Click += new System.EventHandler(this.button_FindCamera_Click);
            // 
            // button_SetPara
            // 
            this.button_SetPara.Location = new System.Drawing.Point(484, 10);
            this.button_SetPara.Name = "button_SetPara";
            this.button_SetPara.Size = new System.Drawing.Size(75, 23);
            this.button_SetPara.TabIndex = 3;
            this.button_SetPara.Text = "应用参数";
            this.button_SetPara.UseVisualStyleBackColor = true;
            this.button_SetPara.Click += new System.EventHandler(this.button_SetPara_Click);
            // 
            // button_init
            // 
            this.button_init.Location = new System.Drawing.Point(12, 10);
            this.button_init.Name = "button_init";
            this.button_init.Size = new System.Drawing.Size(75, 23);
            this.button_init.TabIndex = 4;
            this.button_init.Text = "初始化";
            this.button_init.UseVisualStyleBackColor = true;
            this.button_init.Click += new System.EventHandler(this.button_init_Click);
            // 
            // button_OpenCamera
            // 
            this.button_OpenCamera.Location = new System.Drawing.Point(115, 10);
            this.button_OpenCamera.Name = "button_OpenCamera";
            this.button_OpenCamera.Size = new System.Drawing.Size(75, 23);
            this.button_OpenCamera.TabIndex = 5;
            this.button_OpenCamera.Text = "打开相机";
            this.button_OpenCamera.UseVisualStyleBackColor = true;
            this.button_OpenCamera.Click += new System.EventHandler(this.button_OpenCamera_Click);
            // 
            // button_CloseCamera
            // 
            this.button_CloseCamera.Location = new System.Drawing.Point(115, 39);
            this.button_CloseCamera.Name = "button_CloseCamera";
            this.button_CloseCamera.Size = new System.Drawing.Size(75, 23);
            this.button_CloseCamera.TabIndex = 6;
            this.button_CloseCamera.Text = "关闭相机";
            this.button_CloseCamera.UseVisualStyleBackColor = true;
            this.button_CloseCamera.Click += new System.EventHandler(this.button_CloseCamera_Click);
            // 
            // button_StartCapture
            // 
            this.button_StartCapture.Location = new System.Drawing.Point(213, 10);
            this.button_StartCapture.Name = "button_StartCapture";
            this.button_StartCapture.Size = new System.Drawing.Size(75, 23);
            this.button_StartCapture.TabIndex = 7;
            this.button_StartCapture.Text = "开始采集";
            this.button_StartCapture.UseVisualStyleBackColor = true;
            this.button_StartCapture.Click += new System.EventHandler(this.button_StartCapture_Click);
            // 
            // button_StopCapture
            // 
            this.button_StopCapture.Location = new System.Drawing.Point(213, 39);
            this.button_StopCapture.Name = "button_StopCapture";
            this.button_StopCapture.Size = new System.Drawing.Size(75, 23);
            this.button_StopCapture.TabIndex = 8;
            this.button_StopCapture.Text = "停止采集";
            this.button_StopCapture.UseVisualStyleBackColor = true;
            this.button_StopCapture.Click += new System.EventHandler(this.button_StopCapture_Click);
            // 
            // button_SoftTrig
            // 
            this.button_SoftTrig.Location = new System.Drawing.Point(365, 10);
            this.button_SoftTrig.Name = "button_SoftTrig";
            this.button_SoftTrig.Size = new System.Drawing.Size(75, 23);
            this.button_SoftTrig.TabIndex = 9;
            this.button_SoftTrig.Text = "软触发";
            this.button_SoftTrig.UseVisualStyleBackColor = true;
            this.button_SoftTrig.Click += new System.EventHandler(this.button_SoftTrig_Click);
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(365, 40);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(42, 21);
            this.numericUpDown1.TabIndex = 10;
            // 
            // button_Show
            // 
            this.button_Show.Location = new System.Drawing.Point(413, 37);
            this.button_Show.Name = "button_Show";
            this.button_Show.Size = new System.Drawing.Size(75, 23);
            this.button_Show.TabIndex = 11;
            this.button_Show.Text = "显示图片";
            this.button_Show.UseVisualStyleBackColor = true;
            this.button_Show.Click += new System.EventHandler(this.button_Show_Click);
            // 
            // collectionEditControl1
            // 
            this.collectionEditControl1.BackColor = System.Drawing.SystemColors.Control;
            this.collectionEditControl1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.collectionEditControl1.CurrentIndex = 0;
            this.collectionEditControl1.EditLevel = DTools.EditLevel.FullEdit;
            this.collectionEditControl1.Location = new System.Drawing.Point(12, 66);
            this.collectionEditControl1.MinimumSize = new System.Drawing.Size(576, 323);
            this.collectionEditControl1.Name = "collectionEditControl1";
            this.collectionEditControl1.PropertyName = "config";
            this.collectionEditControl1.ShowPropertyName = "CameraName";
            this.collectionEditControl1.Size = new System.Drawing.Size(576, 395);
            this.collectionEditControl1.TabIndex = 0;
            this.collectionEditControl1.ItemRemoved += new DTools.CollectionEditControl.InstanceEventHandler(this.collectionEditControl1_ItemRemoved);
            this.collectionEditControl1.ItemSelectedChange += new DTools.CollectionEditControl.InstanceEventHandler(this.collectionEditControl1_ItemSelectedChange);
            this.collectionEditControl1.Load += new System.EventHandler(this.collectionEditControl1_Load);
            // 
            // CameraForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(595, 473);
            this.Controls.Add(this.button_Show);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.button_SoftTrig);
            this.Controls.Add(this.button_StopCapture);
            this.Controls.Add(this.button_StartCapture);
            this.Controls.Add(this.button_CloseCamera);
            this.Controls.Add(this.button_OpenCamera);
            this.Controls.Add(this.button_init);
            this.Controls.Add(this.button_SetPara);
            this.Controls.Add(this.button_FindCamera);
            this.Controls.Add(this.collectionEditControl1);
            this.Name = "CameraForm";
            this.Text = "相机管理";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.CameraForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DTools.CollectionEditControl collectionEditControl1;
        private System.Windows.Forms.Button button_FindCamera;
        private System.Windows.Forms.Button button_SetPara;
        private System.Windows.Forms.Button button_init;
        private System.Windows.Forms.Button button_OpenCamera;
        private System.Windows.Forms.Button button_CloseCamera;
        private System.Windows.Forms.Button button_StartCapture;
        private System.Windows.Forms.Button button_StopCapture;
        private System.Windows.Forms.Button button_SoftTrig;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button button_Show;
    }
}

