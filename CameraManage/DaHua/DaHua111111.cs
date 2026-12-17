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

        //定义相机触发事件
        public delegate ImageStruct ImageTrigger(ImageStruct img);
        private event ImageTrigger ImageTriggerEvent;

        //同步锁
        ManualResetEvent m_metux = new ManualResetEvent (true);//定义软触发同步锁，在软触发时阻塞线程
        ImageStruct m_ImageStruct = new ImageStruct ();
        /// <summary>
        /// 相机是否被初始化
        /// </summary>
        private bool b_IsInit = false;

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
                    Console.WriteLine("DaHua相机事件触发::" + status.ToString());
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
        /// <summary>
        /// 相机采图回调函数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnImageGrabbed(Object sender, GrabbedEventArgs e)
        {
            //return;
            bool bRetGetData = false;
            ImageStruct image = new ImageStruct ();
            IGrabbedRawData imageData = e.GrabResult.Clone ();
            long nBlockId = imageData.BlockID;
            GvspPixelFormatType imageFormatType = imageData.PixelFmt;

            //记录当前取图的源图像格式,用做离线转码参数
            //moParam = new IMGCNV_SOpenParam ();
            moParam.width = imageData.Width;
            moParam.height = imageData.Height;
            moParam.paddingX = 0;
            moParam.paddingY = 0;
            moParam.dataSize = imageData.ImageSize;
            moParam.pixelForamt = (uint)imageData.PixelFmt;

            if (GvspPixelFormatType.gvspPixelMono8 == imageFormatType )
            {
                image.pixelformat = PixelFormat.Mono;
                //申请内存,并获取数据内存
                bRetGetData = CreateOrUpdateBitmapData (imageData, image.pixelformat, ref m_pDstRGB);
            }
            else
            {
                image.pixelformat = PixelFormat.Color;
                //bRetGetData = ImageConvert (imageData, image.pixelformat, ref m_pDstRGB);
                bRetGetData = CreateOrUpdateBitmapData (imageData, image.pixelformat, ref m_pDstRGB);//获取源图像的数据指针
            }
           
            
            image.ImageIntptr = m_pDstRGB;
            image.Height = imageData.Height;
            image.Width = imageData.Width;
            image.DataLength = imageData.Height * imageData.Width;//如果是彩色图片，并且已经转码，应该为3倍
#if DEBUG
            if(m_dev != null)
            {
                IStreamStatisticsInfo Caminfo = m_dev.StreamGrabber.getStatisticsInfo();
                if(Caminfo.ImageError > 0 || Caminfo.LostPacketBlock > 0)
                {
                    double fps = Caminfo.Fps;
                    uint ImageError = Caminfo.ImageError;
                    uint LostPacketBlock = Caminfo.LostPacketBlock;
                    uint ImageCnt = Caminfo.ImageReceived;
                    double Bandwidth = Caminfo.Bandwidth;
                    string time = imageData.TimeStamp.ToString();
                    string curTime = DateTime.Now.ToString("HHmmss");
                    Console.WriteLine("ID" + m_dev.DeviceKey + " 帧率：：" + fps.ToString()+ " 图片错误数：：" + ImageError.ToString()
                    + " 丢包数：：" + LostPacketBlock.ToString() + " 图片接收数：：" + ImageCnt.ToString() + " 带宽：：" + Bandwidth.ToString() 
                    + "图片时间戳::" + time + " 获取图片当前时间::" + curTime);
                    //Console.WriteLine("图片错误数：：" + ImageError.ToString());
                    //Console.WriteLine("丢包数：：" + LostPacketBlock.ToString());
                    //Console.WriteLine("图片接收数：：" + ImageCnt.ToString());
                    //Console.WriteLine("带宽：：" + Bandwidth.ToString());
                }                
            }
#endif
            //System.Diagnostics.Stopwatch stopW = new System.Diagnostics.Stopwatch();
            //stopW.Start();
            //while(true)
            //    {
            //        if(stopW.ElapsedMilliseconds > 20000)
            //        {
            //        break;
            //        }
            //    }
            //如果是软触发,则取图
            if (m_triggerMode == CameraTriggerMode.SoftTrigger)
            {
                //触发信号
                m_ImageStruct.ImageIntptr = m_pDstRGB;
                m_ImageStruct.Height = imageData.Height;
                m_ImageStruct.Width = imageData.Width;
                m_ImageStruct.DataLength = imageData.Height * imageData.Width;//如果是彩色图片，并且已经转码，应该为3倍
                m_ImageStruct.bytes = (byte[])imageData.Image;
                m_ImageStruct.pixelformat = image.pixelformat;
                m_metux.Set ();
                return;
            }
            if (ImageReceive != null && bRetGetData == true)
            {    
                 ImageReceive (image, isContinueCapture);
            }
            
            //if(m_pDstRGB != IntPtr.Zero)
            //{
            //    Marshal.FreeHGlobal(m_pDstRGB);
            //    m_pDstRGB = IntPtr.Zero;
            //}
            
            return;
        }
        //申请裸数据内存空间
        private bool CreateOrUpdateMemory(IGrabbedRawData imageData, PixelFormat format)
        {
            if (imageData.Width != m_FrameWidth || imageData.Height != m_FrameHeight)
            {
                if (IntPtr.Zero != m_pDstRGB)
                    Marshal.FreeHGlobal (m_pDstRGB);
                int ImageSize = 0;
                if (PixelFormat.Mono == format)
                     ImageSize = RGBFactory.EncodeLen (imageData.Width, imageData.Height, false);
                else
                    ImageSize = RGBFactory.EncodeLen (imageData.Width, imageData.Height, true);
                try
                {
                    m_pDstRGB =  Marshal.AllocHGlobal (ImageSize);
                }
                catch
                {
                    return false;
                }
            }
            m_FrameWidth = imageData.Width;
            m_FrameHeight = imageData.Height;
            return true;
        }
        //生成Bitmap，然后获取图像裸数据
        private bool CreateOrUpdateBitmapData(IGrabbedRawData imageData, PixelFormat format, ref IntPtr pDstRGB)
        {
            try {
                if (null != m_bitmap)
                    m_bitmap.Dispose ();
                if (null != imageData)
                {
                    if (pDstRGB == IntPtr.Zero)
                    {
                        ////提前申请足够大的内存空间
                        //if(PixelFormat.Mono == format)
                        //{
                        //    int nRGB = RGBFactory.EncodeLen (imageData.Width, imageData.Height, false);
                        //    pDstRGB = Marshal.AllocHGlobal (nRGB);
                        //}
                        //else
                        //{
                        //    int nRGB = RGBFactory.EncodeLen (imageData.Width, imageData.Height, true);
                        //    pDstRGB = Marshal.AllocHGlobal (nRGB);
                        //}
                        pDstRGB = Marshal.AllocHGlobal (15000 * 15000 * 3);
                    }
                    Marshal.Copy (imageData.Image, 0, pDstRGB, imageData.Image.Length);//把图像内存拷贝到指针

 
                    //if (PixelFormat.Mono == format)
                    //    m_bitmap = imageData.ToBitmap (false);
                    //else
                    //    m_bitmap = imageData.ToBitmap (true);
                    ////CreateOrUpdateMemory (imageData, format);
                    //BitmapData bmpData = m_bitmap.LockBits (new Rectangle (0, 0, m_bitmap.Width, m_bitmap.Height), ImageLockMode.ReadOnly, m_bitmap.PixelFormat);
                    //pDstRGB = bmpData.Scan0;
                    //m_bitmap.UnlockBits (bmpData);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine ("大华相机::获取图像数据失败" + ex.ToString ());
                return false;
            }
            return true;
        }
        //转码
        private bool ImageConvert(IGrabbedRawData imageData, PixelFormat format, ref IntPtr pDstRGB)
        {
            try
            {
               // DateTime s = DateTime.Now;
                if (m_pSrcRGB == IntPtr.Zero)
                    m_pSrcRGB = Marshal.AllocHGlobal (imageData.Image.Length);
                Marshal.Copy (imageData.Image, 0, m_pSrcRGB, imageData.Image.Length);
                //转码目标内存
                if(pDstRGB == IntPtr.Zero)
                {
                    //获取RGB编码后数据长度
                    int nRGB = RGBFactory.EncodeLen (imageData.Width, imageData.Height, true);
                    pDstRGB = Marshal.AllocHGlobal (nRGB);
                }

                // 转码参数
                IMGCNV_SOpenParam oParam = new IMGCNV_SOpenParam ();
                oParam.width = imageData.Width;
                oParam.height = imageData.Height;
                oParam.paddingX = 0;
                oParam.paddingY = 0;
                oParam.dataSize = imageData.ImageSize;
                oParam.pixelForamt = (uint)imageData.PixelFmt;

                int nDesDataSize = 0;
                // 转码
                int ret = IMGCNV_ConvertToBGR24_Ex (m_pSrcRGB, ref oParam, pDstRGB, ref nDesDataSize, IMGCNV_EBayerDemosaic.IMGCNV_DEMOSAIC_EDGE_SENSING);

                Marshal.FreeHGlobal(m_pSrcRGB);
                m_pSrcRGB = IntPtr.Zero;

                //DateTime e = DateTime.Now;
                //Console.WriteLine("转码时间::" + (e - s).TotalMilliseconds.ToString());
                if (ret != 0)
                {
                    // 转码出错
                    return false;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine ("Error::大华相机::转码失败___" + ex.ToString());
                return false;
            }
            return true;
        }

        private bool ImageConvert(byte[] bytes, int bytesLength,ref PixelFormat imageFormat, ref IntPtr pDstRGB, ref int nDesDataSize )
        {
           
            int ret = 0;
            if (bytes == null)
            {             
                return false;
            }
            if(bytes.Length == 0 )
            {                
                return false;
            }
            
            try 
            {
                if (bytes.Length < bytesLength)
                {
                    bytesLength = bytes.Length;
                }
                //为目标指针申请空间            

                IntPtr pScrRGB = IntPtr.Zero;
                if(pScrRGB == IntPtr.Zero)
                    pScrRGB = Marshal.AllocHGlobal (bytesLength);
                Marshal.Copy (bytes, 0, pScrRGB, bytesLength);

                if (moParam.pixelForamt == (uint)GvspPixelFormatType.gvspPixelMono8)
                {
                    if (pDstRGB == IntPtr.Zero)
                        pDstRGB = Marshal.AllocHGlobal (bytesLength * 1);
                    nDesDataSize = bytesLength * 1;
                    imageFormat = PixelFormat.Mono;
                    Marshal.Copy (bytes, 0, pDstRGB, bytesLength);
                }
                else
                {
                    if (pDstRGB == IntPtr.Zero)
                        pDstRGB = Marshal.AllocHGlobal (bytesLength * 3);
                    nDesDataSize = bytesLength * 3;
                    imageFormat = PixelFormat.Color;
                    ret = IMGCNV_ConvertToBGR24_Ex (pScrRGB, ref moParam, pDstRGB, ref nDesDataSize, IMGCNV_EBayerDemosaic.IMGCNV_DEMOSAIC_EDGE_SENSING);
                }
               
                if (pScrRGB != IntPtr.Zero)
                {
                    Marshal.FreeHGlobal (pScrRGB);
                    pScrRGB = IntPtr.Zero;
                }
            }
            catch(Exception ex)
            {
                return false;
            }
            return ret == 0 ? true :false ;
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
                    m_dev.StreamGrabber.SetBufferCount (200);
                    // 注册码流回调事件 
                    m_dev.StreamGrabber.ImageGrabbed += OnImageGrabbed;
                    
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
                    m_dev.ShutdownGrab();                                      //关闭码流      
                    m_dev.StreamGrabber.ImageGrabbed -= OnImageGrabbed;         //反注册回调                               
                    m_dev.Close ();                                             //关闭相机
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
            //throw new NotImplementedException ();
            ImageStruct imgStruct = new ImageStruct();
            if (m_dev == null)
                {
                Console.WriteLine("Error::大华相机对象丢失");
                return imgStruct;
                }
            try
            {
               
                m_ImageStruct.bytes = null;
                m_metux.Reset ();//阻塞线程
                SoftTrigger();//软触发一次
                //然后等待获取图片             
                //和异步一样,在外部进行转码
                int overTime = 1000;
                bool bret = m_metux.WaitOne (overTime);//等待有信号
                if(bret == false)
                {
                    Console.WriteLine("Error::大华相机ID::" + m_dev.DeviceKey + "软触发超时失败");
                    return imgStruct;
                }
                if (m_ImageStruct.bytes != null)
                {
                    if(m_ImageStruct.pixelformat == PixelFormat.Mono)
                    {
                        //直接传出源图像信息,                                              
                        imgStruct.DataLength = m_ImageStruct.DataLength;
                        imgStruct.Height = m_ImageStruct.Height;
                        imgStruct.Width = m_ImageStruct.Width;
                        imgStruct.pixelformat = m_ImageStruct.pixelformat;
                        if(m_ImageStruct.ImageIntptr != IntPtr.Zero)
                        {
                            //imgStruct.ImageIntptr = Marshal.AllocHGlobal(m_ImageStruct.DataLength);
                            //byte[] bytes = new byte[m_ImageStruct.DataLength];
                            //Marshal.Copy(m_ImageStruct.ImageIntptr, bytes, 0, m_ImageStruct.DataLength);
                            // Marshal.Copy(m_ImageStruct.bytes, 0, imgStruct.ImageIntptr, m_ImageStruct.DataLength);
                            imgStruct.ImageIntptr = m_ImageStruct.ImageIntptr;
                        }  
                        else
                        {
                            imgStruct.ImageIntptr = IntPtr.Zero;
                        }                                                 
                    }
                    else {
                        //Console.WriteLine("Error::大华相机软触发数据为NULL，ID为::" + m_dev.DeviceKey + string.Format("数据长度为{0},图像高度{1},图像宽度为{2}", m_ImageStruct.DataLength, m_ImageStruct.Height, m_ImageStruct.Width));
                        imgStruct = m_ImageStruct;          
                    }
                    
                }           
            }
            catch(Exception e)
            {
                Console.WriteLine("Error::大华相机::触发取图失败" + e.ToString());
               // Catcher.Show(e);
                return imgStruct;
            }
            return imgStruct;
        }
        /// <summary>
        /// 对源图像进行转码输出
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="bytesLength"></param>
        /// <param name="imageFormat"></param>
        /// <param name="pDstRGB"></param>
        /// <param name="nDesDataSize"></param>
        /// <returns></returns>
        public override bool CameraImageConvert(byte[] bytes, int bytesLength, ref PixelFormat imageFormat, ref IntPtr pDstRGB, ref int nDesDataSize)
        {
            bool ret = false;
            ret = ImageConvert (bytes, bytesLength, ref imageFormat, ref pDstRGB, ref nDesDataSize);
            return ret;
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
                        int SumRet = 0;
                        Console.WriteLine("Info::大华相机切换触发模式:" + triggerMode.ToString() + "ID为：" + m_dev.DeviceKey);
                        switch (triggerMode)
                        {
                            
                            case CameraTriggerMode.SoftTrigger:
                                {                                   
                                    using (IEnumParameter p = m_dev.ParameterCollection[ParametrizeNameSet.TriggerMode])
                                    {
                                        bRet = p.SetValue (TriggerModeEnum.On);
                                        nRet += Convert.ToInt32(bRet);
                                        SumRet += 1;
                                    }
                                    bRet = m_dev.TriggerSet.Open (TriggerSourceEnum.Software);
                                    nRet += Convert.ToInt32 (bRet);
                                    SumRet += 1;
                                   
                                    //StopCapture();
                                    isContinueCapture = false;
                                    //开启码流采集图像
                                    //if (true == bRet)
                                    //    StartCapture ();

                                    if (SumRet != nRet)
                                    {
                                        //StopCapture();
                                        return false;
                                    }
                                }
                                break;
                            case CameraTriggerMode.ExternalTrigger:
                                {
                                    
                                    using (IEnumParameter p = m_dev.ParameterCollection[ParametrizeNameSet.TriggerMode])
                                    {
                                        bRet = p.SetValue (TriggerModeEnum.On);
                                        nRet = Convert.ToInt32 (bRet);
                                        SumRet += 1;
                                    }
                                    
                                    switch(m_triggerSource)
                                    {
                                        case CameraTriggerSource.Line1:
                                            bRet = m_dev.TriggerSet.Open(TriggerSourceEnum.Line1);
                                            break;
                                        case CameraTriggerSource.Line2:
                                            bRet = m_dev.TriggerSet.Open(TriggerSourceEnum.Line2);
                                            break;
                                        case CameraTriggerSource.Line3:
                                            bRet = m_dev.TriggerSet.Open(TriggerSourceEnum.Line3);
                                            break;
                                        case CameraTriggerSource.Line4:
                                            bRet = m_dev.TriggerSet.Open(TriggerSourceEnum.Line4);
                                            break;
                                        case CameraTriggerSource.Line5:
                                            bRet = m_dev.TriggerSet.Open(TriggerSourceEnum.Line5);
                                            break;
                                        case CameraTriggerSource.Line6:
                                            bRet = m_dev.TriggerSet.Open(TriggerSourceEnum.Line6);
                                            break;
                                        //case CameraTriggerSource.SoftWare:
                                        //    bRet = m_dev.TriggerSet.Open(TriggerSourceEnum.Software);
                                            //break;
                                        default:
                                            bRet = m_dev.TriggerSet.Open(TriggerSourceEnum.Line1);
                                            break;
                                    }
                                    
                                    nRet += Convert.ToInt32 (bRet);
                                    SumRet += 1;
                                    //StopCapture();
                                    isContinueCapture = false;
                                    //开启码流采集图像
                                    //if (true == bRet)
                                        //StartCapture ();

                                    if (SumRet != nRet)
                                    {
                                        //StopCapture();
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
                                        nRet += Convert.ToInt32 (bRet);
                                        SumRet += 1;
                                    }
                                    //if (true == bRet)
                                    //    StartCapture();
                                    if (SumRet != nRet)
                                    {
                                        //StopCapture();
                                        return false;
                                    }                                       
                                }
                                break;
                            default:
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
                if (true != m_dev.GrabUsingGrabLoopThread ())
                {
                    Console.WriteLine ("Error::大华相机ID:" + m_dev.DeviceKey + "开启码流失败");
                    return false;
                }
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
            
            return m_dev.ShutdownGrab ();
        }
    }
}
