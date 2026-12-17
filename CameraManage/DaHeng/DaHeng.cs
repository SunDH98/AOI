/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2021 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：b1dd929f-3f38-48fb-bc88-eff68731e4b1
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2021/3/14 9:55:23
**       描述：
*=======================================================================================================================================================================================================================================================
*修改标记
*修改时间：time
*修改人： username
*版本号： V1.0.0.0
*描述：
*************************************************************************************************************************************************************************************************************************************************************/



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using GxIAPINET;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading;

namespace CameraFactory
{
    public class DaHeng : CameraBase
    {


        List<IGXDeviceInfo> m_listIGXDeviceInfo = new List<IGXDeviceInfo>();        ///<设备信息列表
        IGXFactory m_objIGXFactory = null;                            ///<Factory对像
        IGXDevice m_objIGXDevice = null;                            ///<设备对像
        IGXStream m_objIGXStream = null;                            ///<流对像
        IGXFeatureControl m_objIGXFeatureControl = null;                            ///<远端设备属性控制器对像

        object imageLock = new object();

        /// <summary>
        /// 触发源
        /// </summary>                           
        private CameraTriggerSource m_triggerSource = CameraTriggerSource.Line1;
        private CameraTriggerMode m_triggerMode = CameraTriggerMode.ContinuousShot;//当前触发模式
        List<ImageStruct> ImgData = new List<ImageStruct>();
        //定义软触发同步锁，在软触发时阻塞线程
        ImageStruct m_ImageStruct = new ImageStruct();
        //同步锁
        ManualResetEvent m_metux = new ManualResetEvent(true);
        int mLock = 0;
        int FrameNum = 0;
        bool first = true;
        int lostCount = 0;

        public DaHeng() 
        {
            config.mCameraType = CameraTypeEnum.DaHeng;
        }


        public override List<string> GetCameraList()
        {
            List<string> cameraList = new List<string>();

            try
            {
                m_listIGXDeviceInfo.Clear();
                if (null != m_objIGXFactory)
                {
                    m_objIGXFactory.UpdateDeviceList(200, m_listIGXDeviceInfo);
                }

                foreach (var item in m_listIGXDeviceInfo)
                {
                    cameraList.Add(item.GetSN());
                }

                return cameraList;

            }
            catch (Exception)
            {
                return cameraList;
            }

        }

        public override bool Init()
        {
            try
            {
                m_objIGXFactory = IGXFactory.GetInstance();
                m_objIGXFactory.Init();

                if (null != m_objIGXFactory)
                {
                    m_objIGXFactory.UpdateDeviceList(200, m_listIGXDeviceInfo);
                }
                config.mCameraType = CameraTypeEnum.DaHeng;
                ImgData.Clear();
                for (int i = 0; i < config.ImageNum; i++)
                {
                    ImgData.Add(new ImageStruct());

                }
                return true;
            }
            catch (CGalaxyException objError)
            {
                String strErrorInfo = "错误码为:" + objError.GetErrorCode().ToString() +
                 "错误描述信息为:" + objError.Message;
                Log.Error("DaHeng:" + strErrorInfo);
                return false;
            }

        }

        public override bool OpenCamera()
        {
            if (config.CameraSN == "")
            {
                MessageBox.Show("请先选择相机SN。");
                return false;
            }

            try
            {
                //关闭流
                if (null != m_objIGXStream)
                {
                    m_objIGXStream.Close();
                    m_objIGXStream = null;
                }

                //关闭设备
                if (null != m_objIGXDevice)
                {
                    m_objIGXDevice.Close();
                    m_objIGXDevice = null;
                }

                //打开设备
                m_objIGXDevice = m_objIGXFactory.OpenDeviceBySN(config.CameraSN, GX_ACCESS_MODE.GX_ACCESS_EXCLUSIVE);
                m_objIGXFeatureControl = m_objIGXDevice.GetRemoteFeatureControl();

                //打开流
                if (null != m_objIGXDevice)
                {
                    UInt32 ui32StreamNum = m_objIGXDevice.GetStreamCount();
                    if (ui32StreamNum > 0)
                    {
                        m_objIGXStream = m_objIGXDevice.OpenStream(0);
                        m_objIGXStream.SetAcqusitionBufferNumber((ulong)config.BuffCount);
                    }
                  
                }

                //开启采集流通道
                if (null != m_objIGXStream)
                {
                    //RegisterCaptureCallback第一个参数属于用户自定参数(类型必须为引用
                    //类型)，若用户想用这个参数可以在委托函数中进行使用
                    m_objIGXStream.RegisterCaptureCallback(null, CaptureCallbackPro);
                    m_objIGXStream.StartGrab();
                }

                
                config.IsOpened = true;
                return true;
            }
            catch (CGalaxyException objError)
            {
                String strErrorInfo = "错误码为:" + objError.GetErrorCode().ToString() +
                 "错误描述信息为:" + objError.Message;
                Log.Error("DaHeng:" + strErrorInfo);
                config.IsOpened = false;
                return false;
            }
        }

        


        /// <summary>
        /// 回调函数,用于获取图像信息和显示图像
        /// </summary>
        /// <param name="obj">用户自定义传入参数</param>
        /// <param name="objIFrameData">图像信息对象</param>
        private void CaptureCallbackPro(object objUserParam, IFrameData objIFrameData)
        {
            try
            {
                ImageStruct image = null;
#if DEBUG
                if (first)
                {
                    FrameNum = Convert.ToInt32(objIFrameData.GetFrameID());
                    first = false;
                    FrameNum++;
                }
                else
                {
                    if (Convert.ToInt32(objIFrameData.GetFrameID()) != FrameNum)
                    {
                        lostCount++;
                        Log.Error("出现丢帧:" + "实际帧号:" + Convert.ToInt32(objIFrameData.GetFrameID()) + "|||理论帧号:" + FrameNum + "__丢帧数目:" + lostCount);

                        FrameNum = Convert.ToInt32(objIFrameData.GetFrameID());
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
                    m_ImageStruct.Height = Convert.ToInt16(objIFrameData.GetHeight());
                    m_ImageStruct.Width = Convert.ToInt16(objIFrameData.GetWidth());
                    int size = m_ImageStruct.Height * m_ImageStruct.Width;
                    m_ImageStruct.bytes = new byte[size];
                    Marshal.Copy(objIFrameData.GetBuffer(), m_ImageStruct.bytes, 0, (int)size);
                  
                    m_ImageStruct.DataLength = size;//如果是彩色图片，并且已经转码，应该为3倍
                    GX_PIXEL_FORMAT_ENTRY pixel = objIFrameData.GetPixelFormat();
                    if (pixel == GX_PIXEL_FORMAT_ENTRY.GX_PIXEL_FORMAT_MONO8)
                    {
                        m_ImageStruct.pixelformat = PixelFormat.Mono;
                    }
                    else
                    {
                        m_ImageStruct.pixelformat = PixelFormat.Color;
                    }
                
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
                    if (image.Height == (int)objIFrameData.GetHeight() && image.Width == (int)objIFrameData.GetWidth())
                    {

                    }
                    else
                    {
                        image.bytes = new byte[(int)objIFrameData.GetHeight() * (int)objIFrameData.GetWidth()];
                        image.Height = Convert.ToInt32((int)objIFrameData.GetHeight());
                        image.Width = Convert.ToInt32((int)objIFrameData.GetWidth());
                    }
                    image.Using = true;
                    image.DataLength = (int)objIFrameData.GetHeight() * (int)objIFrameData.GetWidth();
                    image.pixelformat = PixelFormat.Mono;
                    Marshal.Copy(objIFrameData.GetBuffer(), image.bytes, 0, (int)image.DataLength);
                }

                if (ImageReceive != null)
                {
                    ImageReceive(image, isContinueCapture);
                }

            }
            catch (Exception)
            {
            }
        }



        public override bool CloseCamera()
        {
            try
            {
                if (null != m_objIGXFeatureControl)
                {
                    m_objIGXFeatureControl.GetCommandFeature("AcquisitionStop").Execute();
                    m_objIGXFeatureControl = null;
                }


                //停止流通道、注销采集回调和关闭流
                if (null != m_objIGXStream)
                {
                    m_objIGXStream.StopGrab();
                    //注销采集回调函数
                    m_objIGXStream.UnregisterCaptureCallback();
                    m_objIGXStream.Close();
                    m_objIGXStream = null;
                }

                //关闭设备
                if (null != m_objIGXDevice)
                {
                    m_objIGXDevice.Close();
                    m_objIGXDevice = null;
                }

                config.IsOpened = false;

                return true;

            }
            catch (Exception ex)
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
                    Console.WriteLine("Error::DaHeng::" + "软触发超时失败");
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
     
        public override void SoftTrigger()
        {
            if (!config.IsOpened) return;


            try
            {
                double dval = 0;

                SetProperty(CameraProperty.TriggerMode, dval, CameraTriggerMode.SoftTrigger);

                Interlocked.Exchange(ref mLock, 0);

                //发送软触发命令
                if (null != m_objIGXFeatureControl)
                {
                    m_objIGXFeatureControl.GetCommandFeature("TriggerSoftware").Execute();
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine("Error::大华相机ID软触发异常" + exception.ToString());
            }


       
        }

        public override bool SetProperty(CameraProperty CamProp, double CamProPValue,CameraTriggerMode triggerMode)
        {
            if (!config.IsOpened) return false;

            if (null != m_objIGXFeatureControl)
            {
                switch (CamProp)
                {
                    case CameraProperty.Gain:
                        
                        //设置当前功能值
                        m_objIGXFeatureControl.GetFloatFeature("Gain").SetValue(CamProPValue);
                        break;
                    case CameraProperty.Exposure:

                        //设置当前功能值

                        m_objIGXFeatureControl.GetFloatFeature("ExposureTime").SetValue(CamProPValue);
                        break;
                    case CameraProperty.TriggerSource:
                        m_triggerSource = (CameraTriggerSource)CamProPValue;
                        break;
                    case CameraProperty.TriggerMode:

                        if(triggerMode==CameraTriggerMode.ExternalTrigger)
                        {
                            //设置当前功能值
                            m_objIGXFeatureControl.GetEnumFeature("TriggerMode").SetValue("On");

                            m_objIGXFeatureControl.GetEnumFeature("TriggerSource").SetValue("Software");
                            m_triggerMode = CameraTriggerMode.ExternalTrigger;
                            isContinueCapture = false;
                        }
                        else if (triggerMode == CameraTriggerMode.SoftTrigger)
                        {
                            //设置当前功能值
                            m_objIGXFeatureControl.GetEnumFeature("TriggerMode").SetValue("On");

                            m_objIGXFeatureControl.GetEnumFeature("TriggerSource").SetValue("Software");
                            m_triggerMode = CameraTriggerMode.SoftTrigger;
                            isContinueCapture = false;
                        }
                        else if (triggerMode == CameraTriggerMode.ContinuousShot)
                        {
                            //设置当前功能值
                            m_objIGXFeatureControl.GetEnumFeature("TriggerMode").SetValue("Off");
                            m_triggerMode = CameraTriggerMode.ContinuousShot;
                            isContinueCapture = true;
                        }
                        break;
                    default:
                        break;
                }


                return true;
            }
            else
            {
                return false;
            }

        }

        


        public override bool GetProperty(CameraProperty CamProp, ref double CamProPValue,ref CameraTriggerMode triggerMode)
        {
            return true;
        }

        public override bool AppalySetting()
        {
            try
            {
                SetProperty(CameraProperty.Exposure, config.ExposureTime, CameraTriggerMode.ContinuousShot);
                SetProperty(CameraProperty.Gain, config.Gain, CameraTriggerMode.ContinuousShot);
                SetProperty(CameraProperty.TriggerMode, 0, config.TriggerMode);

                return true;
            }
            catch (Exception)
            {

                return false;
            }

           
        }

        public override bool StartCapture()
        {

            if (!config.IsOpened) return false;

            try
            {
                //发送开采命令
                if (null != m_objIGXFeatureControl)
                {
                    m_objIGXFeatureControl.GetCommandFeature("AcquisitionStart").Execute();
                }

                return true;
            }
            catch (Exception)
            {

                return false;
            }

        }

        public override bool StopCapture()
        {
            if (!config.IsOpened) return false;

            try
            {
                //发送停采命令
                if (null != m_objIGXFeatureControl)
                {
                    m_objIGXFeatureControl.GetCommandFeature("AcquisitionStop").Execute();
                }


                //关闭采集流通道
                if (null != m_objIGXStream)
                {
                    m_objIGXStream.StopGrab();
                    //注销采集回调函数
                    m_objIGXStream.UnregisterCaptureCallback();
                }

                return true;

            }
            catch (Exception ex)
            {
                return false;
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


                return true;
            }
            else
            {
                return false;
            }
        }
    }

}
