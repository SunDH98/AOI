namespace OcrNS
{
    partial class CogAcqFifo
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

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.button2 = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.device_list = new System.Windows.Forms.ComboBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button7 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.cameraInfo = new System.Windows.Forms.Button();
            this.interface_list = new System.Windows.Forms.ComboBox();
            this.grapImage = new System.Windows.Forms.Button();
            this.snapImage = new System.Windows.Forms.Button();
            this.openCamera = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.button_paraSet = new System.Windows.Forms.Button();
            this.button_paraRead = new System.Windows.Forms.Button();
            this.textBox_cameraParaVal = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cameraParaList = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox_Angle = new System.Windows.Forms.TextBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // button2
            // 
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Location = new System.Drawing.Point(222, 0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(60, 25);
            this.button2.TabIndex = 48;
            this.button2.Text = "设定";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(3, 31);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(289, 246);
            this.tabControl1.TabIndex = 50;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.tabPage1.Controls.Add(this.device_list);
            this.tabPage1.Controls.Add(this.textBox1);
            this.tabPage1.Controls.Add(this.button7);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.checkBox1);
            this.tabPage1.Controls.Add(this.cameraInfo);
            this.tabPage1.Controls.Add(this.interface_list);
            this.tabPage1.Controls.Add(this.grapImage);
            this.tabPage1.Controls.Add(this.snapImage);
            this.tabPage1.Controls.Add(this.openCamera);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(281, 220);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "相机 ";
            // 
            // device_list
            // 
            this.device_list.BackColor = System.Drawing.SystemColors.Info;
            this.device_list.FormattingEnabled = true;
            this.device_list.Location = new System.Drawing.Point(6, 91);
            this.device_list.Name = "device_list";
            this.device_list.Size = new System.Drawing.Size(269, 20);
            this.device_list.TabIndex = 11;
            this.device_list.SelectedIndexChanged += new System.EventHandler(this.device_list_SelectedIndexChanged);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(3, 193);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(269, 21);
            this.textBox1.TabIndex = 10;
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button7.Location = new System.Drawing.Point(8, 155);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(75, 32);
            this.button7.TabIndex = 9;
            this.button7.Text = "选择文件夹";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 8;
            this.label2.Text = "相机端口";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(89, 171);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(96, 16);
            this.checkBox1.TabIndex = 7;
            this.checkBox1.Text = "使用本地图片";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // cameraInfo
            // 
            this.cameraInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.cameraInfo.Location = new System.Drawing.Point(8, 117);
            this.cameraInfo.Name = "cameraInfo";
            this.cameraInfo.Size = new System.Drawing.Size(75, 32);
            this.cameraInfo.TabIndex = 6;
            this.cameraInfo.Text = "获取相机";
            this.cameraInfo.UseVisualStyleBackColor = false;
            this.cameraInfo.Click += new System.EventHandler(this.CameraInfo_Click);
            // 
            // interface_list
            // 
            this.interface_list.BackColor = System.Drawing.SystemColors.Info;
            this.interface_list.FormattingEnabled = true;
            this.interface_list.Items.AddRange(new object[] {
            "DirectShow",
            "GigEVision",
            "DahengCAM",
            "pylon",
            "TWAIN",
            "1394IIDC",
            "ABS",
            "Andor",
            "Argos3D-P1xx",
            "BitFlow",
            "Crevis",
            "DirectFile",
            "Ensenso-NxLib",
            "File",
            "GenICamTL",
            "Ginga++",
            "GingaDG",
            "LinX",
            "LPS36",
            "LuCam",
            "MatrixVisionAcquire",
            "MILLite",
            "MultiCam",
            "Opteon",
            "PixeLINK",
            "SaperaLT",
            "Sentech",
            "ShapeDrive",
            "SICK-3DCamera",
            "SICK-ScanningRuler",
            "SiliconSoftware",
            "SwissRanger",
            "uEye",
            "USB3Vision",
            "VRmUsbCam"});
            this.interface_list.Location = new System.Drawing.Point(6, 60);
            this.interface_list.Name = "interface_list";
            this.interface_list.Size = new System.Drawing.Size(269, 20);
            this.interface_list.TabIndex = 5;
            this.interface_list.SelectedIndexChanged += new System.EventHandler(this.interface_list_SelectedIndexChanged);
            // 
            // grapImage
            // 
            this.grapImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.grapImage.Location = new System.Drawing.Point(101, 6);
            this.grapImage.Name = "grapImage";
            this.grapImage.Size = new System.Drawing.Size(75, 32);
            this.grapImage.TabIndex = 4;
            this.grapImage.Text = "连续采集";
            this.grapImage.UseVisualStyleBackColor = false;
            this.grapImage.Click += new System.EventHandler(this.GrapImage_Click);
            // 
            // snapImage
            // 
            this.snapImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.snapImage.Location = new System.Drawing.Point(200, 6);
            this.snapImage.Name = "snapImage";
            this.snapImage.Size = new System.Drawing.Size(75, 32);
            this.snapImage.TabIndex = 3;
            this.snapImage.Text = "采集一次";
            this.snapImage.UseVisualStyleBackColor = false;
            this.snapImage.Click += new System.EventHandler(this.SnapImage_Click);
            // 
            // openCamera
            // 
            this.openCamera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.openCamera.Location = new System.Drawing.Point(6, 6);
            this.openCamera.Name = "openCamera";
            this.openCamera.Size = new System.Drawing.Size(75, 32);
            this.openCamera.TabIndex = 1;
            this.openCamera.Text = "打开相机";
            this.openCamera.UseVisualStyleBackColor = false;
            this.openCamera.Click += new System.EventHandler(this.OpenCamera_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.tabPage2.Controls.Add(this.listBox1);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(281, 220);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "本地图片";
            // 
            // listBox1
            // 
            this.listBox1.BackColor = System.Drawing.Color.Silver;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 12;
            this.listBox1.Location = new System.Drawing.Point(6, 7);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(269, 208);
            this.listBox1.TabIndex = 0;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.tabPage3.Controls.Add(this.textBox_Angle);
            this.tabPage3.Controls.Add(this.label5);
            this.tabPage3.Controls.Add(this.button_paraSet);
            this.tabPage3.Controls.Add(this.button_paraRead);
            this.tabPage3.Controls.Add(this.textBox_cameraParaVal);
            this.tabPage3.Controls.Add(this.label4);
            this.tabPage3.Controls.Add(this.cameraParaList);
            this.tabPage3.Controls.Add(this.label3);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(281, 220);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "相机参数";
            // 
            // button_paraSet
            // 
            this.button_paraSet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button_paraSet.Location = new System.Drawing.Point(203, 66);
            this.button_paraSet.Name = "button_paraSet";
            this.button_paraSet.Size = new System.Drawing.Size(70, 32);
            this.button_paraSet.TabIndex = 10;
            this.button_paraSet.Text = "设定";
            this.button_paraSet.UseVisualStyleBackColor = false;
            this.button_paraSet.Click += new System.EventHandler(this.button_paraSet_Click);
            // 
            // button_paraRead
            // 
            this.button_paraRead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button_paraRead.Location = new System.Drawing.Point(123, 66);
            this.button_paraRead.Name = "button_paraRead";
            this.button_paraRead.Size = new System.Drawing.Size(70, 32);
            this.button_paraRead.TabIndex = 9;
            this.button_paraRead.Text = "获取";
            this.button_paraRead.UseVisualStyleBackColor = false;
            this.button_paraRead.Click += new System.EventHandler(this.button_paraRead_Click);
            // 
            // textBox_cameraParaVal
            // 
            this.textBox_cameraParaVal.Location = new System.Drawing.Point(42, 73);
            this.textBox_cameraParaVal.Name = "textBox_cameraParaVal";
            this.textBox_cameraParaVal.Size = new System.Drawing.Size(75, 21);
            this.textBox_cameraParaVal.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 76);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 12);
            this.label4.TabIndex = 7;
            this.label4.Text = "数值：";
            // 
            // cameraParaList
            // 
            this.cameraParaList.BackColor = System.Drawing.SystemColors.Info;
            this.cameraParaList.FormattingEnabled = true;
            this.cameraParaList.Location = new System.Drawing.Point(6, 40);
            this.cameraParaList.Name = "cameraParaList";
            this.cameraParaList.Size = new System.Drawing.Size(269, 20);
            this.cameraParaList.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 12);
            this.label3.TabIndex = 0;
            this.label3.Text = "相机参数：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(47, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 7;
            this.label1.Text = "取相";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 137);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 12);
            this.label5.TabIndex = 11;
            this.label5.Text = "旋转角度:";
            // 
            // textBox_Angle
            // 
            this.textBox_Angle.Location = new System.Drawing.Point(73, 134);
            this.textBox_Angle.Name = "textBox_Angle";
            this.textBox_Angle.Size = new System.Drawing.Size(86, 21);
            this.textBox_Angle.TabIndex = 12;
            this.textBox_Angle.Text = "0";
            // 
            // CogAcqFifo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.button2);
            this.Name = "CogAcqFifo";
            this.Size = new System.Drawing.Size(295, 280);
            this.Load += new System.EventHandler(this.CogAcqFifo_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button grapImage;
        private System.Windows.Forms.Button snapImage;
        private System.Windows.Forms.Button openCamera;
        private System.Windows.Forms.Button cameraInfo;
        private System.Windows.Forms.ComboBox interface_list;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.ComboBox device_list;
        private System.Windows.Forms.ListBox listBox1;

        private System.Windows.Forms.TabPage tabPage3;
        public System.Windows.Forms.ComboBox cameraParaList;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox textBox_cameraParaVal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button_paraSet;
        private System.Windows.Forms.Button button_paraRead;
        private System.Windows.Forms.TextBox textBox_Angle;
        private System.Windows.Forms.Label label5;
    }
}
