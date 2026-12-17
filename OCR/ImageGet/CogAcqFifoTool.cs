using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HalconDotNet;
using System.Windows.Forms;
using System.Threading;
using System.Drawing;


namespace HansLaserAOI
{
    [Serializable]
    class CogAcqFifoTool : ImageTool
    {

        public ViewControl.HalconView myview;


       [NonSerialized]
          HTuple hv_AcqHandle = new HTuple();
         [NonSerialized]
          HTuple width, height;
 
          [NonSerialized]
          static HObject ho_Image = null;
          public static HObject Ho_Image
          {
              get { return ho_Image; }
              set { ho_Image = value; }
          }

          [NonSerialized]
        bool m_bShowFlag = false;//实时采集
          [NonSerialized]
        bool m_bRun = false;
     
        bool check_mode;
        string imagePath;

        ///// <summary>
        ///// 相机设备列表
        ///// </summary>
        //public string[] camlist;

        public string camerainterface, cameraID;

      

        [NonSerialized]
        public CogAcqFifo con  ;
        

        public CogAcqFifoTool()
        {
            con = new CogAcqFifo();
            
            con.RemoveEvent += new CogAcqFifo.RemoveHandler(remove);
            con.OpenCameraChangeEvent += new CogAcqFifo.OpenCameraHandler(OpenCamera);//打开相机
            con.GrapImageChangeEvent += new CogAcqFifo.GrapImageHandler(GrapImage);//连续采集
            con.SnapImageChangeEvent += new CogAcqFifo.SnapImageHandler(SnapImage);//采集一次
            con.CameraIDChangeEvent += new CogAcqFifo.CameraIDHandler(CameraID);//获取相机ID
            con.ImgChangeEvent += new CogAcqFifo.imgcheckHandler(method);//
            con1 = con;
            hv_AcqHandle = null;
            Control.CheckForIllegalCrossThreadCalls = false;
        }

        /// <summary>
        /// 
        /// </summary>
        private void remove()
        {
            pannel.Controls.Remove(con);
            temp.Remove(this);
        }
  
        /// <summary>
        /// 获取相机设备
        /// </summary>
        private void CameraID()
        {
            HTuple hv_Information, hv_ValueList;
            try
            {
                HOperatorSet.InfoFramegrabber(con.CameraInterface, "device", out hv_Information, out hv_ValueList);
                con.CameraIDlist = hv_ValueList;
                camerainterface = con.CameraInterface;
                cameraID = con.CameraID;

            }
            catch (HalconException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// 相机初始化打开相机
        /// </summary>
        public void OpenCamera()
        {
            Thread.Sleep(100);
            try
            {
                if (con.OpenCamera_1 == "打开相机")
                {
                    HOperatorSet.OpenFramegrabber(con.CameraInterface, 0, 0, 0, 0, 0, 0, "default", -1,
                    "default", -1, "false", "default", con.CameraID, 0, -1, out hv_AcqHandle);
                    if (hv_AcqHandle)
                    {
                        HOperatorSet.GrabImageStart(hv_AcqHandle, -1);
                        con.OpenCamera_1 = "关闭相机";
                        con.State(Color.Silver);
                    }
                    else
                        return;
                 }
                else
                {
                    StopCamera();//关闭相机
                    con.OpenCamera_1 = "打开相机";
                    con.GrapImage_1 = "连续采集";
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.OpenCamera_1 = "打开相机";
                con.GrapImage_1 = "连续采集";
                con.State(Color.Red);
            }
        }
        //连续采集
        [NonSerialized]
        Thread hThread;
        /// <summary>
        /// 连续采集
        /// </summary>
        void GrapImage()
        {
            camerainterface = con.CameraInterface;
            cameraID = con.CameraID;

            if (m_bRun == true)//相机是否打开/连续采集
            {
                stopgrap();//停止连续采集
                con.GrapImage_1 = "连续采集";
            }
            else
            {
                if (hv_AcqHandle != null)//相机是否打开
                {
                    hThread = new Thread(grapImage);//连续采集
                    hThread.Start();
                }
            }
        }
        /// <summary>
        /// 线程函数
        /// </summary>
        void grapImage()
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
                        con.GrapImage_1 = "停止采集";
                        HOperatorSet.DispObj(ho_Image, hwin);
                       
                    }
                }
                catch (HalconException)
                {
                   
                }
            }
        }
        /// <summary>
        ///  抓取一张图片
        /// </summary>
        void SnapImage()
        {
            try
            {
                camerainterface = con.CameraInterface;
                cameraID = con.CameraID;

                if (hv_AcqHandle != null)
                {
                    stopgrap();
                    if (ho_Image != null)
                    {
                        ho_Image.Dispose();
                    }
                    HOperatorSet.GrabImage(out ho_Image, hv_AcqHandle);
                    HOperatorSet.GetImageSize(ho_Image, out width, out height);

                    //Tool_info.CogAcqFifo_img.Add(ho_Image);
                    //FitImage(ho_Image);
                    
                    myview.DispImage(ho_Image);
                    con.GrapImage_1 = "连续采集";
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

        /// <summary>
        /// 关闭相机
        /// </summary>
        public override void StopCamera()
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
        /// 方法
        /// </summary>
        public override void method()
        {
            check_mode = con.Check_mode;
          
            if(check_mode==false)
            {
                try
                {
                    if (con.CameraInterface != "")
                    {
                        camerainterface = con.CameraInterface;
                        cameraID = con.CameraID;

                        if (hv_AcqHandle == null && con.OpenCamera_1 == "打开相机")
                        {
                            con.State(Color.Silver);
                            HOperatorSet.OpenFramegrabber(camerainterface, 0, 0, 0, 0, 0, 0, "default", -1,
                              "default", -1, "false", "default", cameraID, 0, -1, out hv_AcqHandle);
                            HOperatorSet.GrabImageStart(hv_AcqHandle, -1);
                            con.OpenCamera_1 = "关闭相机";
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
                    con.State(Color.Red);
                    MessageBox.Show(e.ToString(), "err");
                }
            }
            else
            {
                if (ho_Image != null)
                {
                    ho_Image.Dispose();
                }
                if(con.ImgPath!= null)
                imagePath = con.ImgPath;
                HOperatorSet.ReadImage(out ho_Image, imagePath);// 读取本地图片
                //Tool_info.CogAcqFifo_img.Add(ho_Image);
                FitImage(ho_Image);
            }
        }

        /// <summary>
        ///  适应图片
        /// </summary>
        public void FitImage(HObject ho_Image)
        {
            if (ho_Image != null)
            {
                ////frm_Tool f_mian = new frm_Tool();
                //Form1 f_mian = new Form1();
                //double ratio_win, ratio_img;
                //HOperatorSet.GetImageSize(ho_Image, out width, out height);
                //ratio_win = (double)f_mian.halconView1.Width / (double)f_mian.halconView1.Height;

                //ratio_img = (double)width / (double)height;

                //int _beginRow, _begin_Col, _endRow, _endCol;

                //if (ratio_win >= ratio_img)
                //{
                //    _beginRow = 0;
                //    _endRow = (int)height.D - 1;
                //    _begin_Col = (int)(-width.D * (ratio_win / ratio_img - 1d) / 2d);
                //    _endCol = (int)(width.D + width.D * (ratio_win / ratio_img - 1d) / 2d);
                //}
                //else
                //{
                //    _begin_Col = 0;
                //    _endCol = (int)width.D - 1;
                //    _beginRow = (int)(-height.D * (ratio_img / ratio_win - 1d) / 2d);
                //    _endRow = (int)(height.D + height.D * (ratio_img / ratio_win - 1d) / 2d);
                //}
                //hwin.SetPart(_beginRow, _begin_Col, _endRow, _endCol);
                hwin.ClearWindow();
                HOperatorSet.DispObj(ho_Image, hwin);
                //myview.ho_img = ho_Image;


            }
        }
         /// <summary>
        /// 调用委托事件
        /// </summary>
        public override void recon()
        {
            con = new CogAcqFifo();
            con.setval(camerainterface, cameraID, check_mode);
            con.RemoveEvent += new CogAcqFifo.RemoveHandler(remove);
            con.OpenCameraChangeEvent += new CogAcqFifo.OpenCameraHandler(OpenCamera);//打开相机
            con.GrapImageChangeEvent += new CogAcqFifo.GrapImageHandler(GrapImage);//连续采集
            con.SnapImageChangeEvent += new CogAcqFifo.SnapImageHandler(SnapImage);//采集一次
            con.CameraIDChangeEvent += new CogAcqFifo.CameraIDHandler(CameraID);//获取相机ID
            con.ImgChangeEvent += new CogAcqFifo.imgcheckHandler(method);//
            con1 = con;
            Control.CheckForIllegalCrossThreadCalls = false;
            method();
        }

    }
}
