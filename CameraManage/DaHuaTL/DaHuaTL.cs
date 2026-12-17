using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using ThridLibray;

namespace CameraFactory
{
    public class DaHuaTL : CameraBase,IAppendConfigSet
    {

        public enum ImgErrorCode
        {
            OK = 0,
            Error = -1001,
            未初始化 = -1002,

        }

        /// <summary>
        /// 触发源
        /// </summary>                           
        private CameraTriggerSource m_triggerSource = CameraTriggerSource.Line1;
        private CameraTriggerMode m_triggerMode = CameraTriggerMode.ContinuousShot;//当前触发模式
        int mLock = 0;

        List<ImageStruct> ImgData = new List<ImageStruct>();
 
        /// <summary>
        /// 设备
        /// </summary>
        IntPtr h_card0 = IntPtr.Zero;
        object imageLock = new object();
        //同步锁
        ManualResetEvent m_metux = new ManualResetEvent(true);
        
        //定义软触发同步锁，在软触发时阻塞线程
        ImageStruct m_ImageStruct = new ImageStruct();

        LibScap.scap_callback capture_callback;

        int FrameNum = 0;
        bool first = true;
        int lostCount = 0;

        void video_callback(IntPtr p_cb_contex, IntPtr h_buf, IntPtr p_base, UInt64 size)
        {
            if (p_cb_contex == IntPtr.Zero)
                return;
            IntPtr h_card0 = p_cb_contex;
            ImageStruct image = null;

            LibScap.cxp_buf_info info = new LibScap.cxp_buf_info();
            bool res = LibScap.scap_get_buf_info(p_cb_contex, h_buf, ref info);
#if DEBUG
            if (first)
            {
                FrameNum = Convert.ToInt32(info.frame_id);
                first = false;
                FrameNum++;
            }
            else
            {
                if (Convert.ToInt32(info.frame_id) != FrameNum)
                {
                    lostCount++;
                    Log.Error("出现丢帧:" + "实际帧号:" + Convert.ToInt32(info.frame_id) + "|||理论帧号:" + FrameNum + "__丢帧数目:" + lostCount);

                    FrameNum = Convert.ToInt32(info.frame_id);
                    FrameNum++;
                }
                else
                {
                    FrameNum++;
                }
            }
#endif
            if (m_triggerMode == CameraTriggerMode.SoftTrigger)
            {
                m_ImageStruct.bytes = new byte[size];
                Marshal.Copy(p_base, m_ImageStruct.bytes, 0, (int)size);
                m_ImageStruct.Height = Convert.ToInt16(info.height);
                m_ImageStruct.Width = Convert.ToInt16(info.width);
                m_ImageStruct.DataLength = (int)info.buf_size;//如果是彩色图片，并且已经转码，应该为3倍
                m_ImageStruct.pixelformat = PixelFormat.Mono;
                m_metux.Set();
                return;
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
                if (image.Height == info.height && image.Width == info.width)
                {

                }
                else
                {
                    image.bytes = new byte[info.height * info.width];
                    image.Height = Convert.ToInt32(info.height);
                    image.Width = Convert.ToInt32(info.width);
                }
                image.Using = true;
                image.DataLength = (int)info.buf_size;
                image.pixelformat = PixelFormat.Mono;
                Marshal.Copy(p_base, image.bytes, 0, (int)size);
            }

            if (ImageReceive != null)
            {
                ImageReceive(image, isContinueCapture);
            }
            else
            {

            }
        }
        #region 接口方法
        public override bool AppalySetting()
        {
            SetProperty(CameraProperty.Exposure, config.ExposureTime, CameraTriggerMode.SoftTrigger);
            SetProperty(CameraProperty.Gain, config.Gain, CameraTriggerMode.SoftTrigger);
            SetProperty(CameraProperty.TriggerSource, (double)config.TriggerSource, CameraTriggerMode.SoftTrigger);
            SetProperty(CameraProperty.TriggerMode, 0, config.TriggerMode);
            SetProperty(CameraProperty.ReverseX, (config.IsImageReverseX == true ? 1 : 0), CameraTriggerMode.SoftTrigger);
            SetProperty(CameraProperty.ReverseY, (config.IsImageReverseY == true ? 1 : 0), CameraTriggerMode.SoftTrigger);
            return true;
        }


        public override bool CloseCamera()
        {
            if (h_card0 != IntPtr.Zero)
            {
                LibScap.scap_stop_capture(h_card0);
                LibScap.scap_close_by_card(h_card0);
            }
            return true;
        }

        public override List<string> GetCameraList()
        {
            return new List<string>();
        }

        public override bool GetProperty(CameraProperty CamProp, ref double CamProPValue, ref CameraTriggerMode triggerMode)
        {
            switch (CamProp)
            {
                case CameraProperty.Gain:
                    {
                        StringBuilder value = new StringBuilder();
                        ulong size = 10;
                        if (!LibScap.scap_get_string(h_card0, LibScap.scap_level.scap_camera, "Gain", value,ref size))
                        {
                            return false;
                        }
                        CamProPValue = Convert.ToDouble(value.ToString());
                    }
                    break;
                case CameraProperty.Exposure:
                    {
                        StringBuilder value = new StringBuilder();
                        ulong size = 10;
                        if (!LibScap.scap_get_string(h_card0, LibScap.scap_level.scap_camera, "Exposure", value,ref size))
                        {
                            return false;
                        }
                        CamProPValue = Convert.ToDouble(value.ToString());
                    }
                    break;
                case CameraProperty.TriggerMode:
                    {
                    
                        StringBuilder value = new StringBuilder();
                        ulong size = 10;
                        if (!LibScap.scap_get_string(h_card0, LibScap.scap_level.scap_camera, "TriggerMode", value,ref size))
                        {
                            int a= LibScap.scap_get_last_error(h_card0);
                            return false;
                        }
                        if (value.ToString() == "On")//sunDH
                        {
                            triggerMode = CameraTriggerMode.ExternalTrigger;
                        }
                        else
                        {
                            triggerMode = CameraTriggerMode.ContinuousShot;
                        }
                        size = 20;
                        if (!LibScap.scap_get_string(h_card0, LibScap.scap_level.scap_camera, "AcquisitionMode", value, ref size))
                        {
                            int a = LibScap.scap_get_last_error(h_card0);
                            return false;
                        }
                        if (value.ToString() != "Continuous")//sunDH
                        {
                            Log.Error("DaHuaTL::相机采集模式不为Continuous————" + value.ToString());
                        }
                    }
                    break;
                default:
                    {
                    }
                    break;
            }
            return true;
        }

        public override bool Init()
        {
            try
            {
                if (LibScap.scap_init())
                {

                    Thread.Sleep(1000);
                    h_card0 = LibScap.scap_create_by_card(0);
                    if (h_card0 == IntPtr.Zero)
                    {
                        System.Windows.Forms.MessageBox.Show("DaHuaTL采集卡初始化失败");
                        return false;
                    }
                    //开启日志记录
                    LibScap.scap_init_log("D:\\Log\\Camera", LibScap.scap_log_level.scap_info);
                    config.mCameraType = CameraTypeEnum.DaHuaTL;
                    ImgData.Clear();
                    for (int i = 0; i < config.ImageNum; i++)
                    {
                        ImgData.Add(new ImageStruct());

                    }

                    return true;
                }
                else
                {
                    return false;
                }
          
            }
            catch (Exception)
            {
                return false;
            }
        }

        public override bool OpenCamera()
        {
            if (h_card0 == IntPtr.Zero)
            {
                System.Windows.Forms.MessageBox.Show("DaHuaTL采集卡对象为空");
                return false;
            }
            LibScap.cxp_std_features param = new LibScap.cxp_std_features();
            if (!LibScap.scap_get_camera_info(h_card0, ref param))  
            {
                int code= LibScap.scap_get_last_error(h_card0);
                return false;
            }
            config.CameraSN = param.device_serial_number;
            config.CameraName = param.device_vendor_name;
            config.ImageHeight = Convert.ToInt16(param.height);
            config.ImageWidth = Convert.ToInt16(param.width);
         
            return true;
        }

        public override bool SetProperty(CameraProperty CamProp, double CamProPValue, CameraTriggerMode triggerMode)
        {
            if (IntPtr.Zero == h_card0) return false;
            switch (CamProp)
            {
                case CameraProperty.Gain:
                    {
                        if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "GainRaw", CamProPValue.ToString()))
                        {
                            return false;
                        }
                    }
                    break;
                case CameraProperty.Exposure:
                    {
                        if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "ExposureTime", CamProPValue.ToString()))
                        {
                            return false;
                        }
                    }
                    break;
                case CameraProperty.TriggerSource:
                    m_triggerSource = (CameraTriggerSource)CamProPValue;
                    break;
                case CameraProperty.TriggerMode:
                    {
                        bool bRet = false;
                        Console.WriteLine("Info::大华相机切换触发模式:" + triggerMode.ToString());
                        switch (triggerMode)
                        {
                            case CameraTriggerMode.SoftTrigger:
                                {
                                    if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "TriggerMode", "On"))
                                    {
                                        return false;
                                    }
                              
                                    if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "TriggerSource", "Software"))
                                    {
                                        return false;
                                    }
                                    isContinueCapture = false;
                                }
                                break;
                            case CameraTriggerMode.ExternalTrigger:
                                {
                                    if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "TriggerMode", "On"))
                                    {
                                        return false;
                                    }
                                    switch (m_triggerSource)
                                    {
                                        case CameraTriggerSource.Line0:
                                            if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "TriggerSource", "Line0"))
                                            {
                                                return false;
                                            }
                                            break;
                                        case CameraTriggerSource.Line1:
                                            if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "TriggerSource", "Line1"))
                                            {
                                                return false;
                                            }
                                            break;
                                        case CameraTriggerSource.Line2:
                                            if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "TriggerSource", "Line2"))
                                            {
                                                return false;
                                            }
                                            break;
                                        case CameraTriggerSource.Line3:
                                            if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "TriggerSource", "Line3"))
                                            {
                                                return false;
                                            }
                                            break;
                                        case CameraTriggerSource.Line4:
                                            if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "TriggerSource", "Line4"))
                                            {
                                                return false;
                                            }
                                            break;
                                        case CameraTriggerSource.Line5:
                                            if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "TriggerSource", "Line5"))
                                            {
                                                return false;
                                            }
                                            break;
                                        case CameraTriggerSource.Line6:
                                            if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "TriggerSource", "Line6"))
                                            {
                                                return false;
                                            }
                                            break;
                                        default:
                                            break;
                                    }
                                    isContinueCapture = false;
                                }
                                break;
                            case CameraTriggerMode.ContinuousShot:
                                {
                                    if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "TriggerMode", "Off"))
                                    {
                                        return false;
                                    }
                                    isContinueCapture = true;
                                }
                                break;
                            default:
                                if (bRet != true)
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
                        if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "ReverseX", IsReverseX.ToString()))
                        {
                            return false;
                        }
                    }
                    break;
                case CameraProperty.ReverseY:
                    {
                        bool ReverseY = CamProPValue == (double)0 ? false : true;
                        if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "ReverseY", ReverseY.ToString()))
                        {
                            return false;
                        }
                    }
                    break;
            }
            return true;
        }

        public override void SoftTrigger()
        {
            if (h_card0 == IntPtr.Zero)
            {
                Console.WriteLine("Error::DaHuaTL对象丢失");
                return;
            }
           
            try
            {
                double dval = 0;
                CameraTriggerMode curtriggerMode = CameraTriggerMode.SoftTrigger;
                if (GetProperty(CameraProperty.TriggerMode, ref dval, ref curtriggerMode))
                {
                    if (curtriggerMode != CameraTriggerMode.SoftTrigger)
                    {
                       
                        SetProperty(CameraProperty.TriggerMode, dval, CameraTriggerMode.SoftTrigger);//sunDH
                        //Log.Info("设置后触发模式" + curtriggerMode.ToString());
                    }
                } 
                else
                {
                    SetProperty(CameraProperty.TriggerMode, dval, CameraTriggerMode.SoftTrigger);
                }
              
                Interlocked.Exchange(ref mLock, 0);
                //软触发一次
                bool bret = LibScap.scap_set_command(h_card0,LibScap.scap_level.scap_camera, "TriggerSoftware");
                if (bret != true)
                {
                    Console.WriteLine("Error::大华相机ID::"  + "软触发失败");
                }

            }
            catch (Exception exception)
            {
                Console.WriteLine("Error::大华相机ID软触发异常" + exception.ToString());
            }
        }

        public override bool StartCapture()
        {
            capture_callback = new LibScap.scap_callback(video_callback);//
            uint buffcount = (uint)(config.BuffCount > 32 ? 32 : config.BuffCount);
            StringBuilder value = new StringBuilder();
            ulong size =20;
            if (!LibScap.scap_get_string(h_card0, LibScap.scap_level.scap_camera, "AcquisitionMode", value, ref size))
            {
                int a = LibScap.scap_get_last_error(h_card0);
                return false;
            }
            if (value.ToString() != "Continuous")//sunDH
            {
                Log.Error("DaHuaTL::相机采集模式不为Continuous————" + value.ToString());
                if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "AcquisitionMode", "Continuous"))
                {
                    int a = LibScap.scap_get_last_error(h_card0);
                    System.Windows.Forms.MessageBox.Show("DaHuaTL:开始采集失败:无法设置为连续采集模式");
                    return false;
                }
            }

            //开始采集
            if (!LibScap.scap_start_capture(h_card0, capture_callback, h_card0, buffcount, 0xffffffffffffffff,false))
            {
                System.Windows.Forms.MessageBox.Show("DaHuaTL:开始采集失败");
                return false;
            } 
            return true;
        }

        public override bool StopCapture()
        {
            if (LibScap.scap_stop_capture(h_card0))//缓存32帧， 采集100帧结束)
            {
                return true;
            }  
            else
            {
                return false;
            }
           
        }

        public override ImageStruct TakePhoto()
        {
            ImageStruct imgStruct = new ImageStruct();
            try
            {

                m_ImageStruct.DataLength = 0;
                m_metux.Reset();//阻塞线程
                SoftTrigger();//软触发一次
                //然后等待获取图片             
                //和异步一样,在外部进行转码
                int overTime = 1000;
                bool bret = m_metux.WaitOne(overTime);//等待有信号
                if (bret == false)
                {
                    Log.Info("Error::DaHuaTL::" + "软触发超时失败");
                  //  Console.WriteLine("Error::DaHuaTL::" + "软触发超时失败");
                    return imgStruct;
                }
                if (m_ImageStruct.DataLength != 0)
                {
                    if (m_ImageStruct.pixelformat == PixelFormat.Mono)
                    {
                        //直接传出源图像信息,                                              
                        imgStruct.DataLength = m_ImageStruct.DataLength;
                        imgStruct.Height = m_ImageStruct.Height;
                        imgStruct.Width = m_ImageStruct.Width;
                        imgStruct.pixelformat = m_ImageStruct.pixelformat;
                        imgStruct.bytes = m_ImageStruct.bytes;

                    }
                    else
                    {
                        imgStruct = m_ImageStruct;
                    }
                }
               
                return imgStruct;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error::海康相机::触发取图失败" + e.ToString());
                return imgStruct;
            }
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
                Log.Info("定期清理图像缓存");
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool AppendConfigSet(AppendParam appendParam, object value,out string mes)
        {
            mes = "";
            try
            {
                switch (appendParam)
                {
                    case AppendParam.增益:
                        double gain = config.Gain + (double)value;
                        if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "GainRaw", gain.ToString()))
                        {
                            mes += config.CameraName + "补偿增益失败！";
                            return false;
                        }
                        break;
                    case AppendParam.曝光:
                        double explosion = config.ExposureTime + (double)value;
                        if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "ExposureTime", explosion.ToString()))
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

        public bool InitConfigSet(out string mes)
        {
            mes = "";
         
            if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "GainRaw", config.Gain.ToString()))
            {
                mes += config.CameraName + "补偿增益失败！";
                return false;
            }

            if (!LibScap.scap_set_string(h_card0, LibScap.scap_level.scap_camera, "ExposureTime", config.ExposureTime.ToString()))
            {
                mes += config.CameraName + "补偿曝光失败！";
                return false;
            }

            return true;
        }
        #endregion 

    }
}
