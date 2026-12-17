using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;
using ThridLibray;
namespace CameraFactory
{
    public class DaHua: CameraBase
    {
        public DaHua()
        {
            
        }
        /// <summary>
        /// 大华相机设备对象
        /// </summary>       
        private IDevice m_dev = null;
        /// <summary>
        /// 触发源
        /// </summary>                           
        private CameraTriggerSource m_triggerSource = CameraTriggerSource.Line1;
        private CameraTriggerMode m_triggerMode = CameraTriggerMode.ContinuousShot;//当前触发模式

        ////定义相机触发事件
        //public delegate ImageStruct ImageTrigger(ImageStruct img);
        //private event ImageTrigger ImageTriggerEvent;

        //同步锁
        ManualResetEvent m_metux = new ManualResetEvent (true);//定义软触发同步锁，在软触发时阻塞线程
        int mLock = 0;
        int mSortNum = 0;
        IFrameRawData global_imageData;
        IGrabbedRawData global_grabImageData;
        object imageLock = new object();
        List<ImageStruct> ImgData = new List<ImageStruct>();

        /// <summary>
        /// 相机是否被初始化
        /// </summary>
        private bool b_IsInit = false;

        Thread grabThread = null;           // 取流线程 | image grab thread
        private bool m_bStartGrab = false;//是否开启码流标志位
        private bool m_bGrabLoop = true;  // 主动取图线程控制变量 | thread looping flag  
        System.Diagnostics.Stopwatch m_watch = new System.Diagnostics.Stopwatch();

        private int m_FrameWidth = 0;           //取图图像宽度
        private int m_FrameHeight = 0;          //取图图像高度
        private IntPtr m_pDstRGB = IntPtr.Zero; //图像解码数据
        private IntPtr m_pSrcRGB = IntPtr.Zero; //图像原数据
        private Bitmap m_bitmap = null;         //  取图数据中转
        private IMGCNV_SOpenParam moParam = new IMGCNV_SOpenParam ();//源图像格式

        private const string SdkFilePath = @".\ImageConvert.dll";
        [DllImport (SdkFilePath, CallingConvention = CallingConvention.StdCall)]
        public static extern int IMGCNV_ConvertToBGR24_Ex(IntPtr pSrcData, ref IMGCNV_SOpenParam pOpenParam, IntPtr pDstData, ref int pDstDataSize, IMGCNV_EBayerDemosaic eBayerDemosaic);

        public enum IMGCNV_EBayerDemosaic
        {
            IMGCNV_DEMOSAIC_NEAREST_NEIGHBOR,		 ///< 最近邻 Nearest neighbor
            IMGCNV_DEMOSAIC_BILINEAR,				 ///< 双线性 Bilinear
            IMGCNV_DEMOSAIC_EDGE_SENSING,			 ///< 边缘检测 Edge sensing
            IMGCNV_DEMOSAIC_NOT_SUPPORT = 255,       ///< 不支持 Not support
        }
        [DllImport ("kernel32", SetLastError = true)]
        public static extern IntPtr LocalFree(IntPtr mem);
        //uFlags :0x0040申请内存并初始化为zero    0x0000//申请内存
        //uBytes：内存长度
        [DllImport ("kernel32", SetLastError = true)]
        public static extern IntPtr LocalAlloc(uint uFlags, uint uBytes);

        /// 图片输出选项
        /// </summary>
        [Serializable]
        [StructLayout (LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 4)]
        public struct IMGCNV_SOpenParam
        {
            public int width;                           ///< 图像宽 Image width
            public int height;                          ///< 图像高 Image Height
            public int paddingX;                        ///< 图像宽填充 Padding X
            public int paddingY;                        ///< 图像高填充 Padding Y
            public int dataSize;                        ///< 图像大小   Image size
            public uint pixelForamt;                    ///< 源图像的图像格式 Image format of source image
        }
        /// <summary>
        /// 指针之间进行数据拷贝
        /// </summary>
        /// <param name="pDst">目标地址</param>
        /// <param name="pSrc">源地址</param>
        /// <param name="len">拷贝数据长度</param>
        [DllImport ("Kernel32.dll", EntryPoint = "RtlMoveMemory", CharSet = CharSet.Ansi)]
        internal static extern void CopyMemory(IntPtr pDst, IntPtr pSrc, int len);

        /// <summary>
        /// 相机打开回调。进入该回调表示相机打开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnCameraOpen(object sender, EventArgs e)
        {
            Console.WriteLine ("Info::大华相机:相机打开");
            return;
        }
        /// <summary>
        /// 相机关闭回调,进入该回调表示相机关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnCameraClose(object sender, EventArgs e)
        {
            Console.WriteLine ("Info::大华相机;相机关闭");
            return;
        }
        /// <summary>
        /// 相机掉线回调,进入该回调表示相机掉线
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnCameraConnectLoss(object sender, EventArgs e)
        {
            Console.WriteLine ("Info::大华相机:相机掉线");

            //关闭相机操作
            CloseCamera ();
            return;
        }
        /// <summary>
        /// 发布流事件回调
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnStreamChanneEvent(object sender, StreamEventArgs e)
        {
            ulong ulTime = e.Timestamp;
            ulong ulId = e.BlockID;
            uint nChannel = e.Channel;
            StreamEventStatus status = e.StreamEventStatus;
            switch(status)
                {
                case StreamEventStatus.EN_EVENT_STATUS_IMAGE_ERROR:
                case StreamEventStatus.EN_EVENT_STATUS_LOST_FRAME:
                case StreamEventStatus.EN_EVENT_STATUS_LOST_PACKET:
                case StreamEventStatus.EN_EVENT_STATUS_CHANNEL_ERROR:
                    Console.WriteLine("DaHua相机异常事件触发::" + status.ToString());
                    break;
                case StreamEventStatus.EN_EVENT_STATUS_NORMAL:
                    //Console.WriteLine("DaHua相机正常事件触发::" + status.ToString());
                    break;
            }
            return;
        }
        /// <summary>
        /// 发布消息通道事件回调
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMsgChannelEvent(object sender, MsgChannelArgs e)
        {
            ulong ulTime = e.Timestamp;
            ulong ulID = e.BlockID;
            ushort usChannelID = e.ChannelID;
            MsgChannelEvent msgID = e.EventID;
            List<string> list_PName = e.ParamNames;
            string Pname = string.Empty;
            for (int i = 0; i < list_PName.Count; i++)
            {
                Pname += "事件参数[" + i.ToString() + "]_" + list_PName[i];
            }
            Console.WriteLine("Debug::大华相机触发事件时间" + e.Timestamp.ToString() +  "ID::" + msgID.ToString() + Pname);
            return;
        }
        #region old
        /// <summary>
        /// 相机采图回调函数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnImageGrabbed(Object sender, GrabbedEventArgs e)
        {
            ImageStruct image = new ImageStruct();
            IGrabbedRawData imageData = e.GrabResult;
            GvspPixelFormatType imageFormatType = imageData.PixelFmt;

            IStreamStatisticsInfo Caminfo = m_dev.StreamGrabber.getStatisticsInfo();
            if (m_dev != null)
            {

                double fps = Caminfo.Fps;
                uint ImageError = Caminfo.ImageError;
                uint LostPacketBlock = Caminfo.LostPacketBlock;
                uint ImageCnt = Caminfo.ImageReceived;
                double Bandwidth = Caminfo.Bandwidth;
                string time = imageData.TimeStamp.ToString();
                string curTime = DateTime.Now.ToString("HHmmss");
                Console.WriteLine("相机ID" + m_dev.DeviceKey + " 帧率：：" + fps.ToString() + " 图片错误数：：" + ImageError.ToString()
                + " 丢包数：：" + LostPacketBlock.ToString() + " 图片接收数：：" + ImageCnt.ToString() + " 带宽：：" + Bandwidth.ToString()
                + "图片时间戳::" + time + " 获取图片当前时间::" + curTime);

            }
            //如果是软触发
            if (m_triggerMode == CameraTriggerMode.SoftTrigger)
            {
                //mSortNum++;
                //Console.WriteLine("出发次数：：" + mSortNum.ToString());
                //if (global_imageData != null)
                //{
                //    global_imageData.Dispose();
                //    global_imageData = null;
                //}
                ////触发信号
                //global_imageData = imageData;
                //m_metux.Set();
                //continue;
            }

            if (GvspPixelFormatType.gvspPixelMono8 == imageFormatType)
            {
                image.pixelformat = PixelFormat.Mono;
            }
            else
            {
                image.pixelformat = PixelFormat.Color;
            }
            //image.bytes = new byte[imageData.Height * imageData.Width];
            //Marshal.Copy(imageData.RawData, image.bytes, 0, imageData.Height * imageData.Width);
            image.bytes = imageData.Image;
            image.Height = imageData.Height;
            image.Width = imageData.Width;
            image.DataLength = imageData.Height * imageData.Width;//如果是彩色图片，并且已经转码，应该为3倍

            if (ImageReceive != null)
            {
                ImageReceive(image, isContinueCapture);
            }


            return;
        }
        #endregion

        int FrameNum = 0;
        bool first = true;
        int lostCount = 0;
        //相机主动取图
        private void GrabThread()
        {
            while(m_bGrabLoop)
            {
                if(!m_bStartGrab || m_dev == null)
                {
                    Thread.Sleep(10);
                    continue;
                }
         

                IFrameRawData imageData = null;
                int timeOut = 500;
                if(mLock != 1)
                {
                    if (m_dev.WaitForFrameTriggerReady(out imageData, timeOut))
                    {
                        GvspPixelFormatType imageFormatType = imageData.PixelFmt;


                        if (first)
                        {
                            FrameNum = Convert.ToInt32(imageData.BlockID);
                            first = false;
                            FrameNum++;
                        }
                        else
                        {
                            if (imageData.BlockID != FrameNum)
                            {
                                lostCount++;
                                Log.Error(config.CameraName + "出现丢帧:" + "实际帧号:" + imageData.BlockID + "|||理论帧号:" + FrameNum + "__丢帧数目:" + lostCount);
                                FrameNum = Convert.ToInt32(imageData.BlockID);
                                FrameNum++;
                            }
                            else
                            {
                                FrameNum++;
                            }
                        }


                        ImageStruct image = null;
                        //如果是软触发
                        if (m_triggerMode == CameraTriggerMode.SoftTrigger)
                        {
                            mSortNum++;
                            Console.WriteLine("出发次数：：" + mSortNum.ToString());
                            if (global_imageData != null)
                            {
                                global_imageData.Dispose();
                                global_imageData = null;
                            }
                            //触发信号
                            global_imageData = imageData;
                            m_metux.Set();
                            continue;
                        }
                        else
                        {
                            image = ImgData.Find(s => s.Using == false);
                            if (image == null)
                            {
                                image = new ImageStruct();
                                ImgData.Add(image);
                                Log.Error("缓存图像数目不够使用:" + ImgData.Count);
                            }
                            if (image.Height == imageData.Height && image.Width == imageData.Width)
                            {

                            }
                            else
                            {
                                image.bytes = new byte[imageData.Height * imageData.Width];
                                image.Height = image.Height = imageData.Height;
                                image.Width = imageData.Width;
                            }
                            image.Using = true;
                            image.DataLength = imageData.Height * imageData.Width;
                            image.CameraIndex = config.CameraIndex;
                            if (GvspPixelFormatType.gvspPixelMono8 == imageFormatType)
                            {
                                image.pixelformat = PixelFormat.Mono;
                            }
                            else
                            {
                                image.pixelformat = PixelFormat.Color;
                            }
                            Marshal.Copy(imageData.RawData, image.bytes, 0, image.DataLength);
                        }

                        if (ImageReceive != null)
                        {
                            ImageReceive(image, isContinueCapture);
                        }

                    }
                }
                if(imageData !=null)
                {
                    imageData.Dispose();
                }
           
            } 
        }
      
      
     
        public override List<string> GetCameraList()
        {
            List<string> list_CameraID = new List<string> ();
            List<IDeviceInfo> list_Device = Enumerator.EnumerateDevices ();
            for (int i = 0; i < list_Device.Count; i++)
            {
                list_CameraID.Add (list_Device[i].Key);
            }
            return list_CameraID;
        }

        public override bool Init()
        {
            GetCameraList ();

            b_IsInit = true;
            config.mCameraType = CameraTypeEnum.DaHua;
            ImgData.Clear();
            for (int i = 0; i < config.ImageNum; i++)
            {
                ImgData.Add(new ImageStruct());

            }
            return true;
        }

        public override bool OpenCamera()
        {
            if(null != m_dev)
            {
                //相机已经打开,关闭相机
               bool ret =  CloseCamera ();
            }
            //打开相机先初始化一下相机,不然会报异常
            if(true != b_IsInit )
                Init ();
            string cameraID = config.CameraSN;
            if (cameraID == "")
            {
                MessageBox.Show ("请先选择相机SN。");
                return false;
            }
            m_dev = Enumerator.GetDeviceByKey (cameraID);
            
            if (null != m_dev)
            {
                //注册相机操作事件
                m_dev.CameraOpened += OnCameraOpen;
                m_dev.CameraClosed += OnCameraClose;
                m_dev.ConnectionLost += OnCameraConnectLoss;

                //注册流事件
                m_dev.StreamArgEvent += OnStreamChanneEvent;
                //注册消息事件
                m_dev.MsgChannelArgEvent += OnMsgChannelEvent;
                               
                if(true != m_dev.Open())
                {
                    MessageBox.Show ("Error::大华相机:连接失败");
                    return false;
                }
                else 
                {
                    //相机打开成功,设置配置参数
                    // 设置缓存个数为8（默认值为16） 
                    // set buffer count to 8 (default 16) 
                    if (config.BuffCount>200)
                    {
                        m_dev.StreamGrabber.SetBufferCount(200);
                    }
                    else
                    {
                        m_dev.StreamGrabber.SetBufferCount(config.BuffCount);
                    }
                    //注册码流回调事件
                    //m_dev.StreamGrabber.ImageGrabbed += OnImageGrabbed;
                    if (grabThread != null)
                    {
                        m_bGrabLoop = false;
                        grabThread.Join();
                        if (grabThread.IsAlive == true)
                            grabThread.Abort();
                        grabThread = null;
                    }
                    if (null == grabThread)
                    {
                        grabThread = new Thread(new ThreadStart(GrabThread));
                        m_bGrabLoop = true;
                        grabThread.Start();
                    }
                }
            }
            else 
            {
                MessageBox.Show ("Error::大华相机:相机ID不存在!!");
                return false;
            }

            return true;
        }

        public override bool CloseCamera()
        {
           try 
           {
                if (null == m_dev)
                {
                    return false;
                }
                if (true == m_dev.IsOpen)
                {                  
                    if (grabThread != null)
                    {
                        m_bStartGrab = false;
                        m_bGrabLoop = false;
                        grabThread.Join();
                        if (grabThread.IsAlive == true)
                            grabThread.Abort();
                        grabThread = null;
                    }
            
                    Thread.Sleep(10);
                    m_dev.ShutdownGrab();                                      //关闭码流       
                                                                    
                    Thread.Sleep(10);
                    m_dev.Close ();                                             //关闭相机
                    Thread.Sleep(10);
                    m_dev.Dispose ();
                    m_dev = null;
                }
                if (null != m_dev)
                {
                    m_dev.Dispose ();
                    m_dev = null;
                }
                b_IsInit = false;
            }
            catch(Exception e)
            {
                Console.WriteLine ("Error::大华相机:关闭异常" + e.ToString ());
                Catcher.Show(e);
            }
             return true;
        }

        public override ImageStruct TakePhoto()
        {
            ImageStruct imgStruct = new ImageStruct();
            if (m_dev == null)
            {
                Console.WriteLine("Error::大华相机对象丢失");
                return imgStruct;
            }
            try
            {
                m_metux.Reset();//阻塞线程
                SoftTrigger();//软触发一次
                //然后等待获取图片             
                //和异步一样,在外部进行转码
                int overTime = 1000;
                bool bret = m_metux.WaitOne(overTime);//等待有信号
                if (bret == false)
                {
                    Console.WriteLine("Error::大华相机ID::" + config.CameraSN + "_软触发超时失败");
                    return imgStruct;
                }
                if (global_imageData != null)
                {
                    if (GvspPixelFormatType.gvspPixelMono8 == global_imageData.PixelFmt)
                    {
                        //直接传出源图像信息,                                              
                        imgStruct.DataLength = global_imageData.Height * global_imageData.Width;
                        imgStruct.Height = global_imageData.Height;
                        imgStruct.Width = global_imageData.Width;
                        imgStruct.pixelformat = PixelFormat.Mono;
                        imgStruct.bytes = global_imageData.GrabResult.Image;
                    }
                    else
                    {
                        imgStruct.DataLength = global_imageData.Height * global_imageData.Width;
                        imgStruct.Height = global_imageData.Height;
                        imgStruct.Width = global_imageData.Width;
                        imgStruct.pixelformat = PixelFormat.Color;
                        imgStruct.bytes = global_imageData.GrabResult.Image;

                        //imgStruct.ImageIntptr = global_imageData.RawData;
                    }
                }
                else
                {
                    Console.WriteLine("Error::大华相机软触发数据为NULL，ID为::" + m_dev.DeviceKey);
                    imgStruct = new ImageStruct();
                }
                if (global_imageData != null)
                {
                    global_imageData.Dispose();
                    global_imageData = null;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error::大华相机::触发取图失败" + e.ToString());
                // Catcher.Show(e);
                return imgStruct;
            }
            return imgStruct;
        }



        public override void SoftTrigger()
        {
            if (m_dev == null)
                {
                Console.WriteLine("Error::大华相机对象丢失");
                return;
                }
            if (true != m_dev.IsOpen)
                {
                Console.WriteLine("Error::大华相机ID::" + m_dev.DeviceKey + "未打开");
                return;
                }
            try 
            {
                double dval = 0;
                CameraTriggerMode curtriggerMode = CameraTriggerMode.ContinuousShot;
                GetProperty (CameraProperty.TriggerMode, ref dval, ref curtriggerMode);
                if (curtriggerMode != CameraTriggerMode.SoftTrigger) 
                {
                    SetProperty (CameraProperty.TriggerMode, dval,  CameraTriggerMode.SoftTrigger);
                }
                Interlocked.Exchange(ref mLock, 0);
                //软触发一次
               bool bret =  m_dev.ExecuteSoftwareTrigger ();
               if(bret != true)
               {
                    Console.WriteLine("Error::大华相机ID::" + m_dev.DeviceKey + "软触发失败");
                }
                
            }
            catch(Exception exception)
            {
                Console.WriteLine("Error::大华相机ID软触发异常" + exception.ToString());
                //Catcher.Show (exception);
            }

        }

        public override bool SetProperty(CameraProperty CamProp, double CamProPValue, CameraTriggerMode triggerMode)
        {
            if (null == m_dev) return false;
            if (m_dev.IsOpen == false) return false;
            int nRet = 0;
            switch (CamProp)
            {
                case CameraProperty.Gain:
                    {
                        bool bRet = false;
                        using (IFloatParameter p = m_dev.ParameterCollection[ParametrizeNameSet.GainRaw])
                        {
                            bRet = p.SetValue ((double)CamProPValue);
                        }
                        if (false == bRet)
                            return false;
                    }
                    break;
                case CameraProperty.Exposure:
                    {
                        bool bRet = false;
                        using (IFloatParameter p = m_dev.ParameterCollection[ParametrizeNameSet.ExposureTime])
                        {
                            bRet = p.SetValue ((double)CamProPValue);
                        }
                        if (false == bRet)
                            return false;
                    }
                    break;
                case CameraProperty.TriggerSource:
                    m_triggerSource = (CameraTriggerSource)CamProPValue;
                    break;
                case CameraProperty.TriggerMode:
                    {
                        bool bRet = false;
                        
                        Console.WriteLine("Info::大华相机切换触发模式:" + triggerMode.ToString() + "ID为：" + m_dev.DeviceKey);
                        switch (triggerMode)
                        {
                            
                            case CameraTriggerMode.SoftTrigger:
                                {                                   
                                    using (IEnumParameter p = m_dev.ParameterCollection[ParametrizeNameSet.TriggerMode])
                                    {
                                        bRet = p.SetValue (TriggerModeEnum.On);
      
                                    }
                                    bRet &= m_dev.TriggerSet.Open (TriggerSourceEnum.Software);

                                    if (isContinueCapture == true)
                                    {
                                        mSortNum = 0;
                                        //Interlocked.Exchange(ref mLock, 1);
                                    }

                                    isContinueCapture = false;                                  
                                    Thread.Sleep(400);
                                    bRet &= m_dev.StreamGrabber.clearFrameBuffer();
                                    Thread.Sleep(100);
            
                                    if (bRet != true)
                                    {
                                        return false;
                                    }
                                }
                                break;
                            case CameraTriggerMode.ExternalTrigger:
                                {
                                    
                                    using (IEnumParameter p = m_dev.ParameterCollection[ParametrizeNameSet.TriggerMode])
                                    {
                                        bRet = p.SetValue (TriggerModeEnum.On);
                                    }
                                    
                                    switch(m_triggerSource)
                                    {
                                        case CameraTriggerSource.Line1:
                                            bRet &= m_dev.TriggerSet.Open(TriggerSourceEnum.Line1);
                                            break;
                                        case CameraTriggerSource.Line2:
                                            bRet &= m_dev.TriggerSet.Open(TriggerSourceEnum.Line2);
                                            break;
                                        case CameraTriggerSource.Line3:
                                            bRet &= m_dev.TriggerSet.Open(TriggerSourceEnum.Line3);
                                            break;
                                        case CameraTriggerSource.Line4:
                                            bRet &= m_dev.TriggerSet.Open(TriggerSourceEnum.Line4);
                                            break;
                                        case CameraTriggerSource.Line5:
                                            bRet &= m_dev.TriggerSet.Open(TriggerSourceEnum.Line5);
                                            break;
                                        case CameraTriggerSource.Line6:
                                            bRet &= m_dev.TriggerSet.Open(TriggerSourceEnum.Line6);
                                            break;
                                        default:
                                            break;
                                    }
                                      
                                    isContinueCapture = false;

                                    if (bRet != true)
                                    {
                                        return false;
                                    }
                                }
                                break;
                            case CameraTriggerMode.ContinuousShot:
                                {
                                    isContinueCapture = true;
                                    using (IEnumParameter p = m_dev.ParameterCollection[ParametrizeNameSet.TriggerMode])
                                    {
                                        bRet = p.SetValue (TriggerModeEnum.Off);
                                    }
                                    //Interlocked.Exchange(ref mLock, 0);
                                    //bRet = m_dev.StreamGrabber.clearFrameBuffer();
                                    Thread.Sleep(10);
 
                                    if (bRet != true)
                                    {
                                        return false;
                                    }                                       
                                }
                                break;
                            default:
                                if(bRet != true)
                                    return bRet;
                                break;
                        }
                        //设置当前的触发模式
                        m_triggerMode = triggerMode;
                    }
                    break;
                case CameraProperty.ReverseX:
                    {
                        bool IsReverseX = CamProPValue == (double)0 ? false : true;
                        bool bret = false;
                        using (IBooleanParameter p = m_dev.ParameterCollection[ParametrizeNameSet.ImageReverseX])
                        {                          
                                bret = p.SetValue (IsReverseX);                          
                        }
                        if (bret == false)
                            return false;
                    }
                    break;
                case CameraProperty.ReverseY:
                    {
                        bool IsReverSeY = CamProPValue == (double)0 ? false : true;
                        bool bret = false;
                        using (IBooleanParameter p = m_dev.ParameterCollection[ParametrizeNameSet.ImageReverseY])
                        {
                            bret = p.SetValue (IsReverSeY);
                        }
                        if (bret == false)
                            return false;
                    }
                    break;
                case CameraProperty.Rotate:
                    {
                        ImageRotateEnum rotateAngle = (ImageRotateEnum)CamProPValue;
                        bool bret = m_dev.StreamGrabber.SetImageRotate ((ImageRotateEnum)rotateAngle);
                        if (bret == false)
                            return false;             
                    }
                    break;
                default:
                    {
                        return false;

                    }
            }
            return true;
        }

        public override bool GetProperty(CameraProperty CamProp, ref double CamProPValue, ref CameraTriggerMode triggerMode)
        {
            if (null == m_dev) return false;
            int nRet = 0; ;
            switch (CamProp)
            {
                case CameraProperty.Gain:
                    {                       
                        using (IFloatParameter p = m_dev.ParameterCollection[ParametrizeNameSet.GainRaw])
                        {
                            CamProPValue = p.GetValue ();
                        }         
                    }
                    break;
                case CameraProperty.Exposure:
                    {                        
                        using (IFloatParameter p = m_dev.ParameterCollection[ParametrizeNameSet.ExposureTime])
                        {
                            CamProPValue = p.GetValue ();
                        }                        
                    }
                    break;
                case CameraProperty.TriggerMode:
                    {
                       
                        using (IEnumParameter p = m_dev.ParameterCollection[ParametrizeNameSet.TriggerMode])
                        {
                            string strTriggerModel = p.GetValue();
                            if (TriggerModeEnum.On == strTriggerModel)
                            {
                                using (IEnumParameter pl = m_dev.ParameterCollection[ParametrizeNameSet.TriggerSource])
                                {
                                    string str = pl.GetValue();
                                    if (TriggerSourceEnum.Software == str)
                                        triggerMode = CameraTriggerMode.SoftTrigger;
                                    else
                                        triggerMode = CameraTriggerMode.ExternalTrigger;
                                }
                                m_triggerMode = triggerMode;                         
                            }
                            else
                            {
                                if (isContinueCapture == true)
                                    triggerMode = CameraTriggerMode.ContinuousShot;
                                else
                                    triggerMode = CameraTriggerMode.ExternalTrigger;
                                m_triggerMode = triggerMode;
                            }
                        }
                    }
                    break;
                case CameraProperty.ReverseX:
                    {
                        bool IsReverseX = false;
                        bool bret = false;
                        using (IBooleanParameter p = m_dev.ParameterCollection[ParametrizeNameSet.ImageReverseX])
                        {
                            IsReverseX = p.GetValue();
                        }
                        CamProPValue = IsReverseX == true ? 1 : 0;
                        if (bret == false)
                            return false;
                    }
                    break;
                case CameraProperty.ReverseY:
                    {
                        bool IsReverSeY = false;
                        bool bret = false;
                        using (IBooleanParameter p = m_dev.ParameterCollection[ParametrizeNameSet.ImageReverseY])
                        {
                            IsReverSeY = p.GetValue ();
                        }
                        CamProPValue = IsReverSeY == true ? 1 : 0;                      
                    }
                    break;
                default:
                    {
                        return false;
                    }
            }
            return true;
        }

        public override bool AppalySetting()
        {
            try
            {
                SetProperty (CameraProperty.Exposure, config.ExposureTime, CameraTriggerMode.SoftTrigger);
                SetProperty (CameraProperty.Gain, config.Gain, CameraTriggerMode.SoftTrigger);
                SetProperty(CameraProperty.TriggerSource, (double)config.TriggerSource, CameraTriggerMode.SoftTrigger);
                SetProperty (CameraProperty.TriggerMode, 0, config.TriggerMode);
                SetProperty (CameraProperty.ReverseX, (config.IsImageReverseX == true ? 1 : 0), CameraTriggerMode.SoftTrigger);
                SetProperty (CameraProperty.ReverseY, (config.IsImageReverseY == true ? 1 : 0), CameraTriggerMode.SoftTrigger);
                SetProperty (CameraProperty.Rotate, (double)config.ImageRotate, CameraTriggerMode.SoftTrigger);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public override bool StartCapture()
        {
            if (null == m_dev)
                {
                Console.WriteLine("Error::大华相机对象为NULL");
                return false;
                }
            try 
            {

                if (true == m_dev.IsGrabbing)
                    {
                    Console.WriteLine("Info::大华相机ID:"+ m_dev.DeviceKey + "已经启动码流");
                    return true;
                    }
                if (true != m_dev.StreamGrabber.Start(GrabStrategyEnum.grabStrartegySequential, GrabLoop.ProvidedByUser))
                {
                    Console.WriteLine("Error::大华相机ID:" + m_dev.DeviceKey + "开启码流失败");
                    return false;
                }

                //// 开启码流 
                //// start grabbing 
                //if (!m_dev.GrabUsingGrabLoopThread())
                //{
                //    Console.WriteLine("Error::大华相机ID:" + m_dev.DeviceKey + "开启码流失败");
                //    return false;
                //}
                m_bStartGrab = true;
                Console.WriteLine("Info::大华相机ID:" + m_dev.DeviceKey + "开启码流成功");
            }
            catch(Exception)
            {
                Console.WriteLine ("Error::大华相机:开启码流异常");
                return false;
            }
            return true;
        }

        public override bool StopCapture()
        {
            if (null == m_dev) return false;
            if (!m_dev.IsGrabbing) return true;

            m_bStartGrab = false;
            Thread.Sleep (50);
            return m_dev.ShutdownGrab ();
        }
        public override bool InitImageNum()
        {
            if (ImgData.Count > config.ImageNum)
            {
                lock (imageLock)
                {
                    for (int i = config.ImageNum; i < ImgData.Count; i++)
                    {
                        if (!ImgData[i].Using)
                        {
                            ImgData[i].Init();
                        }
                    }
                }


                return true;
            }
            else
            {
                return false;
            }
        }

        public bool AppendConfigSet(AppendParam appendParam, object value, out string mes)
        {
            mes = "";
            try
            {
                bool bRet = false;
                switch (appendParam)
                {
                    case AppendParam.增益:
                        double gain = config.Gain + (double)value;
                       
                        using (IFloatParameter p = m_dev.ParameterCollection[ParametrizeNameSet.GainRaw])
                        {
                            bRet = p.SetValue((double)gain);
                        }
                        if (false == bRet)
                        {
                            mes += config.CameraName + "补偿增益失败！";
                            return false;
                        }
                        break;
                    case AppendParam.曝光:
                        double explosion = config.ExposureTime + (double)value;
                        using (IFloatParameter p = m_dev.ParameterCollection[ParametrizeNameSet.ExposureTime])
                        {
                            bRet = p.SetValue((double)explosion);
                        }
                        if (false == bRet)
                        {
                            mes += config.CameraName + "补偿曝光失败！";
                            return false;
                        }
                        break;
                    default:
                        break;
                }
                return true;
            }
            catch (Exception ex)
            {
                mes += config.CameraName + "补偿" + appendParam.ToString() + "出现异常:" + ex.Message;
                return false;
            }

        }
    }
}
