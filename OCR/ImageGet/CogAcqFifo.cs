using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Threading;
using HalconDotNet;
using DTools;

namespace OcrNS
{
    public partial class CogAcqFifo : UserControl
    {

        //public ViewControl.HalconView myview;

        [NonSerialized]
        HTuple hv_AcqHandle = new HTuple();
        [NonSerialized]
        HTuple width, height;

        public HWindow hwin;

        //[NonSerialized]
         HObject ho_Image = null;
        //public static HObject Ho_Image
        //{
        //    get { return ho_Image; }
        //    set { ho_Image = value; }
        //}

        [NonSerialized]
        public static HObject currentImage = null;


        [NonSerialized]
        bool m_bShowFlag = false;//实时采集
        [NonSerialized]
        bool m_bRun = false;

        bool check_mode;
        string imagePath;

        
        public CogAcqFifo()
        {
            InitializeComponent();
            Control.CheckForIllegalCrossThreadCalls = false;
            hv_AcqHandle = null;

            interface_list.Text = "GigEVision";
        }


        /// <summary>
        /// 打开相机
        /// </summary>
        public string OpenCamera_1
        {
            get { return openCamera.Text; }
            set { openCamera.Text = value; }
        }
        //string SnapImage_;
        /// <summary>
        /// 采集一次
        /// </summary>
        public string SnapImage_1
        {
            get { return snapImage.Text; }
            set { snapImage.Text = value; }
        }

        //string GrapImage_;
        /// <summary>
        /// 连续采集
        /// </summary>
        public string GrapImage_1
        {
            get { return grapImage.Text; }
            set { grapImage.Text = value; }
        }


        /// <summary>
        /// 相机设备列表
        /// </summary>
        string[] cameraIDlist;
        public string[] CameraIDlist
        {
            get { return cameraIDlist; }
            set { cameraIDlist = value; }
        }

        string[] paraList;
        public string[] ParaList
        {
            get { return paraList; }
            set { paraList = value; }
        }

        string camerainterface;//
        /// <summary>
        /// 相机接口
        /// </summary>
        public string CameraInterface
        {
            get { return interface_list.Text; }
            set { camerainterface = value; interface_list.Text = value; }
        }
        string cameraID;
        /// <summary>
        /// 相机ID
        /// </summary>
        public string CameraID_1
        {
            get { return device_list.Text; }
            set { cameraID = value; device_list.Text = value; }
        }

        //int check_mode = 0;//采集图片或使用本地图片
        public bool Check_mode
        {
            get { return checkBox1.Checked; }
            //set { check_mode = value; }
        }

        string imgPath;

        string imgPath1;
        public string ImgPath
        {
            get { return imgPath1; }
            set { imgPath1 = value; }

        }

        public bool state = true;//工具窗口显示标志

        /// <summary>
        /// 结果状态
        /// </summary>
        /// <param name="color">Color.Silver.Red</param>
        public void State(Color color)
        {
            this.BackColor = color;
        }

        private void CogAcqFifo_Load(object sender, EventArgs e)
        {
            this.Height = 30;
            state = !state;//隐藏
        }
        /// <summary>
        /// 打开相机
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OpenCamera_Click(object sender, EventArgs e)
        {
            //OpenCameraChangeEvent();
            OpenCamera();
            cameraParaList.Items.Clear();
            if (paraList != null)
            {
                for (int i = 0; i < paraList.Length; i++)
                {
                    cameraParaList.Items.Add(paraList[i]);
                    cameraParaList.Text = paraList[0];
                }
            }
            cameraParaList.Items.Add("ExposureTime");
        }

        /// <summary>
        /// 相机初始化打开相机
        /// </summary>
        public void OpenCamera()
        {
            Thread.Sleep(100);
            try
            {
                if (OpenCamera_1 == "打开相机")
                {
                    HOperatorSet.OpenFramegrabber(CameraInterface, 0, 0, 0, 0, 0, 0, "progressive", -1,
                    "default", -1, "false", "default", CameraID_1, 0, -1, out hv_AcqHandle);
                    if (hv_AcqHandle.Length>0)
                    {
                        HOperatorSet.GrabImageStart(hv_AcqHandle, -1);
                        OpenCamera_1 = "关闭相机";
                        State(Color.Silver);

                        HTuple info, valuelist;
                        HOperatorSet.InfoFramegrabber(CameraInterface, "parameters", out info, out valuelist);
                        ParaList = valuelist;
                    }
                    else
                        return;
                }
                else
                {
                    StopCamera();//关闭相机
                    OpenCamera_1 = "打开相机";
                    GrapImage_1 = "连续采集";
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
                OpenCamera_1 = "打开相机";
                GrapImage_1 = "连续采集";
                State(Color.Red);
            }
        }


        /// <summary>
        /// 关闭相机
        /// </summary>
        public  void StopCamera()
        {
            try
            {
                if (hThread != null)
                    hThread.Abort();

                m_bShowFlag = false;
                m_bRun = false;
                if (hv_AcqHandle != null)
                {
                    HOperatorSet.CloseFramegrabber(hv_AcqHandle);
                    hv_AcqHandle = null;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        /// <summary>
        /// 采集一次
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SnapImage_Click(object sender, EventArgs e)
        {
            SnapImage();
        }

        /// <summary>
        ///  抓取一张图片
        /// </summary>
        public bool SnapImage()
        {
            try
            {
                camerainterface = CameraInterface;
                cameraID = CameraID_1;

                if (hv_AcqHandle != null)
                {
                    stopgrap();
                    if (ho_Image != null)
                    {
                        ho_Image.Dispose();
                    }
                    HOperatorSet.GrabImage(out ho_Image, hv_AcqHandle);
                    HOperatorSet.GetImageSize(ho_Image, out width, out height);

                    FitImage(ho_Image);

                    GrapImage_1 = "连续采集";
                }
                return true;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }



        /// <summary>
        /// 连续采集
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void GrapImage_Click(object sender, EventArgs e)
        {
            //GrapImageChangeEvent();
            GrapImage();
        }

        //连续采集
        [NonSerialized]
        Thread hThread;
        /// <summary>
        /// 连续采集
        /// </summary>
        public void GrapImage()
        {
            camerainterface = CameraInterface;
            cameraID = CameraID_1;

            if (m_bRun == true)//相机是否打开/连续采集
            {
                stopgrap();//停止连续采集
                GrapImage_1 = "连续采集";
            }
            else
            {
                if (hv_AcqHandle != null)//相机是否打开
                {
                    hThread = new Thread(GrapImageMethod);//连续采集
                    hThread.Start();
                }
            }
        }
        /// <summary>
        /// 线程函数
        /// </summary>
        void GrapImageMethod()
        {
            m_bShowFlag = true;//设置运行状态
            m_bRun = true;
            if (ho_Image != null)
            {
                ho_Image.Dispose();
            }
            HOperatorSet.GrabImage(out ho_Image, hv_AcqHandle);
            HOperatorSet.GetImageSize(ho_Image, out width, out height);
            FitImage(ho_Image);


            while (m_bShowFlag)
            {
                try
                {
                    if (m_bRun)
                    {
                        if (ho_Image != null)
                        {
                            ho_Image.Dispose();
                        }
                        HOperatorSet.GrabImageAsync(out ho_Image, hv_AcqHandle, -1);
                        HOperatorSet.GetImageSize(ho_Image, out width, out height);
                        Thread.Sleep(50);
                        GrapImage_1 = "停止采集";
                        //HOperatorSet.DispObj(ho_Image, hwin);
                        FitImage(ho_Image);
                    }
                }
                catch (HalconException)
                {

                }
            }
        }



        /// <summary>
        /// 获取相机信息
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CameraInfo_Click(object sender, EventArgs e)
        {
            //CameraIDChangeEvent();
            CameraID();
            device_list.Items.Clear();
            if (cameraIDlist != null)
            {
                for (int i = 0; i < cameraIDlist.Length; i++)
                {
                    device_list.Items.Add(cameraIDlist[i]);
                    device_list.Text = cameraIDlist[0];
                }
            }
        }

        /// <summary>
        /// 获取相机设备
        /// </summary>
        private void CameraID()
        {
            HTuple hv_Information, hv_ValueList;
            try
            {
                HOperatorSet.InfoFramegrabber(CameraInterface, "device", out hv_Information, out hv_ValueList);
                CameraIDlist = hv_ValueList;
                camerainterface = CameraInterface;
                cameraID = CameraID_1;

            }
            catch (HalconException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int imageIndex = listBox1.SelectedIndex;
            string listBox1_path = listBox1.Items[imageIndex].ToString();
            imgPath1 = imgPath + "\\" + listBox1_path;
            //if (ImgChangeEvent != null)
            //    ImgChangeEvent();
            method();
        }

        private void button7_Click(object sender, EventArgs e)
        {

            listBox1.SelectedIndexChanged -= new EventHandler(listBox1_SelectedIndexChanged);
            if (checkBox1.Checked == false)
            {
                MessageBox.Show("使用本地图片,请打钩！");
                return;
            }
            string imgtype = "*.BMP|*.JPG|*.GIF|*.PNG";

            //VistaFolderBrowserDialog fb = new VistaFolderBrowserDialog();

            ////FolderBrowserDialog fb = new FolderBrowserDialog();
            ////fb.SelectedPath = Application.StartupPath;
            //if (fb.ShowDialog() == DialogResult.OK)
            //{
            //    if (Directory.Exists(fb.SelectedPath))
            //    {
            //        listBox1.Items.Clear();
            //        string[] ImageType = imgtype.Split('|');
            //        for (int i = 0; i < ImageType.Length; i++)
            //        {
            //            string[] dirs = Directory.GetFiles(fb.SelectedPath, ImageType[i]);
            //            imgPath = fb.SelectedPath;
                        
            //            foreach (string s in dirs)
            //            {
            //                listBox1.Items.Add(new FileInfo(s).Name);
            //            }

            //        }
            //        foreach (TabPage tp in tabControl1.TabPages)
            //        {
            //            if (tp.Text == "本地图片")
            //            {
            //                tabControl1.SelectedTab = tp;
            //                break;
            //            }
            //        }
            //        listBox1.SelectedIndexChanged += new EventHandler(listBox1_SelectedIndexChanged);
            //        string listBox1_path = listBox1.Items[0].ToString();
            //        imgPath1 = imgPath + "\\" + listBox1_path;


            //        method();
            //    }
            //}
        }

        /// <summary>
        /// 方法
        /// </summary>
        public  void method()
        {
            check_mode = Check_mode;

            if (check_mode == false)
            {
                try
                {
                    if (CameraInterface != "")
                    {
                        camerainterface = CameraInterface;
                        cameraID = CameraID_1;

                        if (hv_AcqHandle == null && OpenCamera_1 == "打开相机")
                        {
                            State(Color.Silver);
                            HOperatorSet.OpenFramegrabber(camerainterface, 0, 0, 0, 0, 0, 0, "default", -1,
                              "default", -1, "false", "default", cameraID, 0, -1, out hv_AcqHandle);
                            HOperatorSet.GrabImageStart(hv_AcqHandle, -1);
                            OpenCamera_1 = "关闭相机";
                            FitImage(ho_Image);
                        }
                        else
                        {
                            SnapImage();
                        }

                    }
                }
                catch (Exception e)
                {
                    State(Color.Red);
                    MessageBox.Show(e.ToString(), "err");
                }
            }
            else
            {
                if (ho_Image != null)
                {
                    ho_Image.Dispose();
                }
                if (ImgPath != null)
                    imagePath = ImgPath;
                HOperatorSet.ReadImage(out ho_Image, imagePath);// 读取本地图片
                //Tool_info.CogAcqFifo_img.Add(ho_Image);
                FitImage(ho_Image);
            }
        }



        private void button2_Click(object sender, EventArgs e)
        {
            if (state)
            {
                this.Height = 30;
                state = !state;//隐藏
                button2.Text = "设定";
            }
            else
            {
                this.Height = 280;
                state = !state;//设定
                button2.Text = "隐藏";
            }
        }


        private void interface_list_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void device_list_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
        public void setval(string _interface_list, string _device_list, bool _check_mode)
        {
            interface_list.SelectedIndexChanged -= new EventHandler(interface_list_SelectedIndexChanged);
            device_list.SelectedIndexChanged -= new EventHandler(device_list_SelectedIndexChanged);
            checkBox1.CheckedChanged -= new EventHandler(checkBox1_CheckedChanged);
            interface_list.Text = _interface_list;
            device_list.Text = _device_list;

            checkBox1.Checked = _check_mode;

            interface_list.SelectedIndexChanged += new EventHandler(interface_list_SelectedIndexChanged);
            device_list.SelectedIndexChanged += new EventHandler(device_list_SelectedIndexChanged);
            checkBox1.CheckedChanged += new EventHandler(checkBox1_CheckedChanged);

        }

        /// <summary>
        ///  关闭连续采集显示
        /// </summary>
        void stopgrap()
        {
            if (hThread != null)
                hThread.Abort();

            m_bShowFlag = false;
            m_bRun = false;
        }


        private void button_paraRead_Click(object sender, EventArgs e)
        {
            HTuple hv_Value;
            try
            {
                if (hv_AcqHandle != null)
                {
                    HOperatorSet.GetFramegrabberParam(hv_AcqHandle, cameraParaList.Text, out hv_Value);
                    textBox_cameraParaVal.Text = hv_Value.ToString();
                }

                //HOperatorSet.InfoFramegrabber(con.CameraInterface, "device", out hv_Information, out hv_ValueList);
                //con.CameraIDlist = hv_ValueList;
                //camerainterface = con.CameraInterface;
                //cameraID = con.CameraID;

            }
            catch (HalconException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void button_paraSet_Click(object sender, EventArgs e)
        {
            HTuple hv_Value;
            try
            {
                if (hv_AcqHandle != null)
                {
                    hv_Value = int.Parse(textBox_cameraParaVal.Text);
                    HOperatorSet.SetFramegrabberParam(hv_AcqHandle, cameraParaList.Text, hv_Value);

                }

                //HOperatorSet.InfoFramegrabber(con.CameraInterface, "device", out hv_Information, out hv_ValueList);
                //con.CameraIDlist = hv_ValueList;
                //camerainterface = con.CameraInterface;
                //cameraID = con.CameraID;

            }
            catch (HalconException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        public Action<HObject> ImgChangeEvent;

        /// <summary>
        ///  适应图片
        /// </summary>
        public void FitImage(HObject image)
        {
            if (image != null)
            {
                double angle = double.Parse(textBox_Angle.Text);

                if(angle!=0)
                {
                    HObject imageRotate;
                    HOperatorSet.RotateImage(image, out imageRotate, angle, "constant");

                    this.ho_Image = imageRotate;
                }

                //myview.DispImage(this.ho_Image, true);


                if (ImgChangeEvent != null)
                    ImgChangeEvent(this.ho_Image);
                currentImage = this.ho_Image;
            }
        }

    }
}
