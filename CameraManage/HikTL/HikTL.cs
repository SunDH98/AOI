/**********************************************

      类 名 称:HikTL
      命名空间:CameraFactory.HikTL
      创建时间:2022/1/18 10:26:24
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MvCamCtrl.NET;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.IO;
using System.Threading;
using ThridLibray;

namespace CameraFactory
{
    public class HikTL : CameraBase
    {
        MyCamera.MV_GENTL_DEV_INFO_LIST m_stDeviceList = new MyCamera.MV_GENTL_DEV_INFO_LIST();
        MyCamera.MV_GENTL_IF_INFO_LIST m_stIFInfoList = new MyCamera.MV_GENTL_IF_INFO_LIST();

        /// <summary>
        /// 触发源
        /// </summary>                           
        private CameraTriggerSource m_triggerSource = CameraTriggerSource.Line1;
        private CameraTriggerMode m_triggerMode = CameraTriggerMode.ContinuousShot;//当前触发模式

        List<ImageStruct> ImgData = new List<ImageStruct>();

        private MyCamera device = new MyCamera();
        object imageLock = new object();
        MyCamera.MV_GENTL_DEV_INFO stDevInfo;
        //同步锁
        ManualResetEvent m_metux = new ManualResetEvent(true);//定义软触发同步锁，在软触发时阻塞线程
        ImageStruct m_ImageStruct = new ImageStruct();

        public static MyCamera.cbOutputExdelegate ImageCallback;

        List<string> cameraList = new List<string>();
      
        int FrameNum = 0;
        bool first = true;
        int lostCount = 0;
        void ImageCallbackFunc(IntPtr pData, ref MyCamera.MV_FRAME_OUT_INFO_EX pFrameInfo, IntPtr pUser)
        {
            ImageStruct image = null;


            if (first)
            {
                FrameNum = Convert.ToInt32(pFrameInfo.nFrameNum);
                first = false;
                FrameNum++;
            }
            else
            {
                if (pFrameInfo.nFrameNum == 65535 && pFrameInfo.nFrameNum == FrameNum)
                {
                    FrameNum = 0;
                }
                else
                {
                    if (pFrameInfo.nFrameNum != FrameNum)
                    {
                        lostCount++;
                        Log.Error(config.CameraName + "出现丢帧:" + "实际帧号:" + pFrameInfo.nFrameNum + "|||理论帧号:" + FrameNum + "__丢帧数目:" + lostCount);
                        FrameNum = Convert.ToInt32(pFrameInfo.nFrameNum);
                        FrameNum++;
                    }
                    else
                    {
                        FrameNum++;
                    }
                }
            }

            //如果是软触发,则取图
            if (m_triggerMode == CameraTriggerMode.SoftTrigger)
            {
                //触发信号
                m_ImageStruct.bytes = new byte[pFrameInfo.nHeight * pFrameInfo.nWidth];
                Marshal.Copy(pData, m_ImageStruct.bytes, 0, pFrameInfo.nHeight * pFrameInfo.nWidth);
                m_ImageStruct.Height = pFrameInfo.nHeight;
                m_ImageStruct.Width = pFrameInfo.nWidth;
                m_ImageStruct.DataLength = (int)pFrameInfo.nFrameLen;//如果是彩色图片，并且已经转码，应该为3倍

                if (pFrameInfo.enPixelType == MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerBG8)
                {
                    m_ImageStruct.pixelformat = PixelFormat.Color;
                }
                else
                {
                    m_ImageStruct.pixelformat = PixelFormat.Mono;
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
                if (image.Height == pFrameInfo.nHeight && image.Width == pFrameInfo.nWidth)
                {

                }
                else
                {
                    image.bytes = new byte[pFrameInfo.nHeight * pFrameInfo.nWidth];
                    image.Height = Convert.ToInt32(pFrameInfo.nHeight);
                    image.Width = Convert.ToInt32(pFrameInfo.nWidth);
                }
                image.Using = true;
                image.DataLength = (int)pFrameInfo.nFrameLen; 
                image.pixelformat = PixelFormat.Mono;
                Marshal.Copy(pData, image.bytes, 0, image.DataLength);
            }
           
            if (ImageReceive != null)
            {
                ImageReceive(image, isContinueCapture);
            }

        }

        public override bool AppalySetting()
        {
            try
            {
                SetProperty(CameraProperty.Exposure, config.ExposureTime, CameraTriggerMode.SoftTrigger);
                //SetProperty(CameraProperty.Gain, config.Gain, CameraTriggerMode.SoftTrigger);
                SetProperty(CameraProperty.TriggerSource, (double)config.TriggerSource, CameraTriggerMode.SoftTrigger);
                SetProperty(CameraProperty.TriggerMode, 0, config.TriggerMode);
                //SetProperty(CameraProperty.ReverseX, (config.IsImageReverseX == true ? 1 : 0), CameraTriggerMode.SoftTrigger);
                //SetProperty(CameraProperty.ReverseY, (config.IsImageReverseY == true ? 1 : 0), CameraTriggerMode.SoftTrigger);


                return true;
            }
            catch (Exception ex)
            {
                Log.Error(config.CameraName + "设置相机属性异常:" + ex.ToString());
                return false;
            }
        }

        public override bool CloseCamera()
        {
            if (device.GetCameraHandle()!=IntPtr.Zero)
            {  
                // ch:关闭设备 | en:Close device
                int nRet = device.MV_CC_CloseDevice_NET();
                if (MyCamera.MV_OK != nRet)
                {
                    Log.Error(config.CameraName + "关闭采集卡失败");
                    return false;
                }

                // ch:销毁设备 | en:Destroy device
                nRet = device.MV_CC_DestroyDevice_NET();
                if (MyCamera.MV_OK != nRet)
                {
                    Log.Error(config.CameraName + "销毁采集卡失败");
                    return false;
                }

                return true;

            }
            else
            {
                return false;
            }
            
          
        }

        public override List<string> GetCameraList()
        {
            // ch:在窗体列表中显示设备名 | en:Display device name in the form list
            for (int i = 0; i < m_stDeviceList.nDeviceNum; i++)
            {
                MyCamera.MV_GENTL_DEV_INFO device = (MyCamera.MV_GENTL_DEV_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[i], typeof(MyCamera.MV_GENTL_DEV_INFO));

                if(!cameraList.Contains(device.chSerialNumber))
                {
                    cameraList.Add(device.chSerialNumber);
                }

            }

            return cameraList;
        }

        public override bool Init()
        {
            string CtiPath = Directory.GetCurrentDirectory() + "\\MvFGProducerCXP.cti";

            int nRet = MyCamera.MV_CC_EnumInterfacesByGenTL_NET(ref m_stIFInfoList, CtiPath);

            if (0 != nRet)
            {
                Log.Error(config.CameraName + "获取采集卡接口失败,ErrorCode:" + nRet);
                return false;
            }

            if (m_stIFInfoList.pIFInfo.Count() == 0)
            {
                Log.Error(config.CameraName + "无法获取到采集卡对象,请检查CXP.CTI文件版本是否正确,或者被后台遗留软件占用");
                return false;
            }
            //获取第一块卡的信息
            MyCamera.MV_GENTL_IF_INFO stIFInfo = (MyCamera.MV_GENTL_IF_INFO)Marshal.PtrToStructure(m_stIFInfoList.pIFInfo[0], typeof(MyCamera.MV_GENTL_IF_INFO));
         
            //打开采集卡//枚举相机
            nRet = MyCamera.MV_CC_EnumDevicesByGenTL_NET(ref stIFInfo, ref m_stDeviceList);

            if (0 != nRet)
            {
                Log.Error(config.CameraName + "打开采集卡失败,ErrorCode:" + nRet);
                return false;
            }

            config.mCameraType = CameraTypeEnum.HikTL;
            ImgData.Clear();
            for (int i = 0; i < config.ImageNum; i++)
            {
                ImgData.Add(new ImageStruct());

            }
            return true;
        }

        public override bool OpenCamera()
        {
            if (config.CameraSN == "")
            {
                MessageBox.Show("请先选择相机SN。");
                return false;
            }


            stDevInfo = FindCameraBySN(config.CameraSN);


            // ch:打开设备 | en:Open device
            if (null == device)
            {
                device = new MyCamera();
                if (null == device)
                {
                    return false;
                }
            }

            int nRet = device.MV_CC_CreateDeviceByGenTL_NET(ref stDevInfo);
            if (MyCamera.MV_OK != nRet)
            {
                Log.Error(config.CameraName + "采集卡创建相机对象失败,ErrorCode:" + nRet);
                return false;
            }

            nRet = device.MV_CC_OpenDevice_NET();
            if (MyCamera.MV_OK != nRet)
            {
                device.MV_CC_DestroyDevice_NET();
                Log.Error(config.CameraName + "采集卡打开相机对象失败,ErrorCode:" + nRet);
                return false;
            }
            device.MV_CC_SetEnumValueByString_NET("UserSetSelector", "UserSet1");
            //device.MV_CC_SetEnumValueByString_NET("UserSetDefault", "UserSet1");
            //device.MV_CC_SetCommandValue_NET("UserSetSave");
            device.MV_CC_SetCommandValue_NET("UserSetLoad");

            //注册回调
            ImageCallback = new MyCamera.cbOutputExdelegate(ImageCallbackFunc);
 
            nRet = device.MV_CC_SetImageNodeNum_NET((uint)config.BuffCount);
            if (MyCamera.MV_OK != nRet)
            {
                Log.Error(config.CameraName + "相机设置缓存失败,ErrorCode:" + nRet);
                return false;
            }
            nRet = device.MV_CC_RegisterImageCallBackEx_NET(ImageCallback, IntPtr.Zero);
            if (MyCamera.MV_OK != nRet)
            {
                Log.Error(config.CameraName + "相机注册回调失败,ErrorCode:" + nRet);
                return false;
            }

            isOpened = true;


            return true;
        }

        public MyCamera.MV_GENTL_DEV_INFO FindCameraBySN(string sn)
        {
            MyCamera.MV_GENTL_DEV_INFO stDevInfo = new MyCamera.MV_GENTL_DEV_INFO();                            // 通用设备信息

            // ch:打印设备信息 en:Print device info
            for (int i = 0; i < m_stDeviceList.nDeviceNum; i++)
            {
                MyCamera.MV_GENTL_DEV_INFO device = (MyCamera.MV_GENTL_DEV_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[i], typeof(MyCamera.MV_GENTL_DEV_INFO));

                if (device.chSerialNumber == sn)
                {
                    stDevInfo = device;
                    return stDevInfo;
                }

            }

            return stDevInfo;
        }

        public override bool SetProperty(CameraProperty CamProp, double CamProPValue, CameraTriggerMode triggerMode)
        {
            int nRet;
            switch (CamProp)
            {
                case CameraProperty.Gain:
                    {
                        device.MV_CC_SetEnumValue_NET("GainAuto", 0);
                        nRet = device.MV_CC_SetFloatValue_NET("Gain", (float)CamProPValue);
                        if (nRet != MyCamera.MV_OK)
                        {
                            return false;
                        }
                    }
                    break;
                case CameraProperty.Exposure:
                    {
                        device.MV_CC_SetEnumValue_NET("ExposureAuto", 0);
                        nRet = device.MV_CC_SetFloatValue_NET("ExposureTime", (float)CamProPValue);
                        if (nRet != MyCamera.MV_OK)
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
                        switch (triggerMode)
                        {
                            case CameraTriggerMode.SoftTrigger:
                                {
                                    isContinueCapture = true;
                                    nRet = device.MV_CC_SetEnumValue_NET("TriggerMode", (uint)MyCamera.MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_ON);
                                    nRet += device.MV_CC_SetEnumValue_NET("TriggerSource", (uint)MyCamera.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_SOFTWARE);
                                    if (MyCamera.MV_OK != nRet)
                                    {
                                        return false;
                                    }
                                }
                                break;
                            case CameraTriggerMode.ExternalTrigger:
                                {
                                    isContinueCapture = false;
                                    nRet = device.MV_CC_SetEnumValue_NET("TriggerMode", (uint)MyCamera.MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_ON);
                                    switch (m_triggerSource)
                                    {
                                        case CameraTriggerSource.Line0:
                                            nRet += device.MV_CC_SetEnumValue_NET("TriggerSource", (uint)MyCamera.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_LINE0);
                                            break;
                                        case CameraTriggerSource.Line1:
                                            nRet += device.MV_CC_SetEnumValue_NET("TriggerSource", (uint)MyCamera.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_LINE1);
                                            break;
                                        case CameraTriggerSource.Line2:
                                            nRet += device.MV_CC_SetEnumValue_NET("TriggerSource", (uint)MyCamera.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_LINE2);
                                            break;
                                        case CameraTriggerSource.Line3:
                                            nRet += device.MV_CC_SetEnumValue_NET("TriggerSource", (uint)MyCamera.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_LINE3);
                                            break;
                                        default:
                                            nRet += device.MV_CC_SetEnumValue_NET("TriggerSource", (uint)MyCamera.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_LINE0);
                                            break;
                                    }
                                    
                                    //链路触发为(uint)21 --- 正常触发为(uint)MyCamera.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_FrequencyConverter
                                    //nRet += device.MV_CC_SetEnumValue_NET("TriggerSource", (uint)21);
                                    if (MyCamera.MV_OK != nRet)
                                    {
                                        return false;
                                    }
                                }
                                break;
                            case CameraTriggerMode.ContinuousShot:
                                {
                                    isContinueCapture = true;
                                    nRet = device.MV_CC_SetEnumValue_NET("TriggerMode", (uint)MyCamera.MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_OFF);
                                    if (MyCamera.MV_OK != nRet)
                                    {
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
                        nRet = device.MV_CC_SetBoolValue_NET("ReverseX", IsReverseX);
                        if (nRet != MyCamera.MV_OK)
                        {
                            return false;
                        }
                    }
                    break;
                case CameraProperty.ReverseY:
                    {
                        bool IsReverSeY = CamProPValue == (double)0 ? false : true;
                        nRet = device.MV_CC_SetBoolValue_NET("ReverseX", IsReverSeY);
                        if (nRet != MyCamera.MV_OK)
                        {
                            return false;
                        }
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
            MyCamera.MVCC_FLOATVALUE stParam = new MyCamera.MVCC_FLOATVALUE();

            switch (CamProp)
            {
                case CameraProperty.Gain:
                    {
                        int nRet = device.MV_CC_GetFloatValue_NET("Gain", ref stParam);
                        if (MyCamera.MV_OK == nRet)
                        {
                            CamProPValue = stParam.fCurValue;
                            return true;
                        }
                    }
                    break;
                case CameraProperty.Exposure:
                    {
                        int nRet = device.MV_CC_GetFloatValue_NET("ExposureTime", ref stParam);
                        if (MyCamera.MV_OK == nRet)
                        {
                            CamProPValue = stParam.fCurValue;
                            return true;
                        }
                    }
                    break;
                case CameraProperty.TriggerMode:
                    {
                        int nRet = device.MV_CC_GetFloatValue_NET("TriggerMode", ref stParam);
                        if (MyCamera.MV_OK == nRet)
                        {
                            if (stParam.fCurValue == 1)
                            {
                                triggerMode = CameraTriggerMode.ExternalTrigger;
                                return true;
                            }
                            else
                            {
                                triggerMode = CameraTriggerMode.ContinuousShot;
                                return true;
                            }
                        }
                    }
                    break;
                default:
                    {
                        return false;
                    }
                    break;
            }
            return false;
        }

        public override void SoftTrigger()
        {
            // ch:触发命令 | en:Trigger command
            
            try
            {
                double dval = 0;
                CameraTriggerMode curtriggerMode = CameraTriggerMode.ContinuousShot;
                GetProperty(CameraProperty.TriggerMode, ref dval, ref curtriggerMode);
                if (curtriggerMode != CameraTriggerMode.SoftTrigger)
                {
                    SetProperty(CameraProperty.TriggerMode, dval, CameraTriggerMode.SoftTrigger);
                }
                //软触发一次
                int nRet = device.MV_CC_SetCommandValue_NET("TriggerSoftware");
                if (MyCamera.MV_OK != nRet)
                {
                    Console.WriteLine("Error::海康相机ID::" + stDevInfo.chDeviceID + "软触发超时失败");
                }
                

            }
            catch (Exception exception)
            {
                Console.WriteLine("Error::大华相机ID软触发异常" + exception.ToString());
                //Catcher.Show (exception);
            }
        }

        public override bool StartCapture()
        {
            // ch:开始采集 | en:Start Grabbing
            int nRet = device.MV_CC_StartGrabbing_NET();
            if (MyCamera.MV_OK != nRet)
            {
                Console.WriteLine("Start Grabbing Fail!", nRet);
                return false;
            }
            return true;
        }

        public override bool StopCapture()
        {
            // ch:停止采集 | en:Stop Grabbing
            int nRet = device.MV_CC_StopGrabbing_NET();
            if (nRet != MyCamera.MV_OK)
            {
                Console.WriteLine("Stop Grabbing Fail!", nRet);
                return false;
            }
            return true;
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
                    Console.WriteLine("Error::海康相机ID::" + stDevInfo.chDeviceID + "软触发超时失败");
                    return imgStruct;
                }
                if (m_ImageStruct.DataLength != 0)
                {
                    //直接传出源图像信息,                                              
                    imgStruct.DataLength = m_ImageStruct.DataLength;
                    imgStruct.Height = m_ImageStruct.Height;
                    imgStruct.Width = m_ImageStruct.Width;
                    imgStruct.pixelformat = m_ImageStruct.pixelformat;
                    imgStruct.bytes = m_ImageStruct.bytes;
                }
                return imgStruct;
            }
            catch (Exception e)
            {
                Console.WriteLine("Error::海康相机::触发取图失败" + e.ToString());
                // Catcher.Show(e);
                return imgStruct;
            }



            //throw new NotImplementedException();
        }
      
    }
}
