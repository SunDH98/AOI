/**********************************************

      类 名 称:HIK
      命名空间:CameraFactory.HIK
      创建时间:2021/5/31 15:54:52
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using MvCamCtrl.NET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace CameraFactory
{
    public class HIK : CameraBase
    {

        public static MyCamera.cbOutputExdelegate ImageCallback;
        public static MyCamera device = new MyCamera();

        /// <summary>
        /// 触发源
        /// </summary>                           
        private CameraTriggerSource m_triggerSource = CameraTriggerSource.Line1;
        private CameraTriggerMode m_triggerMode = CameraTriggerMode.ContinuousShot;//当前触发模式
        //同步锁
        ManualResetEvent m_metux = new ManualResetEvent(true);//定义软触发同步锁，在软触发时阻塞线程
        ImageStruct m_ImageStruct = new ImageStruct();
        MyCamera.MV_CC_DEVICE_INFO_LIST stDevList = new MyCamera.MV_CC_DEVICE_INFO_LIST();
        int FrameNum = 0;
        bool first = true;
        int lostCount = 0;
        void ImageCallbackFunc(IntPtr pData, ref MyCamera.MV_FRAME_OUT_INFO_EX pFrameInfo, IntPtr pUser)
        {
            //Console.WriteLine(DateTime.Now + "tuxs:" + pFrameInfo.nFrameNum);

            ImageStruct image = new ImageStruct();

#if DEBUG
            //if (first)
            //{
            //    FrameNum = Convert.ToInt32(pFrameInfo.nFrameNum);
            //    first = false;
            //    FrameNum++;
            //}
            //else
            //{
            //    if (pFrameInfo.nFrameNum != FrameNum)
            //    {
            //        lostCount++;
            //        Console.WriteLine(DateTime.Now+"出现丢帧:" + "实际帧号:" + pFrameInfo.nFrameNum + "|||理论帧号:" + FrameNum + "__丢帧数目:" + lostCount);

            //        FrameNum = Convert.ToInt32(pFrameInfo.nFrameNum);
            //        FrameNum++;
            //    }
            //    else
            //    {
            //        FrameNum++;
            //    }

            //}
#endif
            byte[] imagebuffer = new byte[pFrameInfo.nHeight * pFrameInfo.nWidth];
            Marshal.Copy(pData, imagebuffer, 0, pFrameInfo.nHeight * pFrameInfo.nWidth);
            if (pFrameInfo.enPixelType == MyCamera.MvGvspPixelType.PixelType_Gvsp_BayerBG8)
            {
                image.pixelformat = PixelFormat.Color;
            }
            else
            {
                image.pixelformat = PixelFormat.Mono;
            }
            //如果是软触发,则取图
            if (m_triggerMode == CameraTriggerMode.SoftTrigger)
            {
                //触发信号
                m_ImageStruct.bytes = imagebuffer;
                m_ImageStruct.Height = pFrameInfo.nHeight;
                m_ImageStruct.Width = pFrameInfo.nWidth;
                m_ImageStruct.DataLength = (int)pFrameInfo.nFrameLen;//如果是彩色图片，并且已经转码，应该为3倍
                m_ImageStruct.pixelformat = image.pixelformat;
                m_metux.Set();
                return;
            }
            image.bytes = imagebuffer;
            image.Height = pFrameInfo.nHeight;
            image.Width = pFrameInfo.nWidth;
            image.DataLength = (int)pFrameInfo.nFrameLen;

            if (ImageReceive != null)
            {
                ImageReceive(image, isContinueCapture);
            }

        }

        public override List<string> GetCameraList()
        {
            List<string> cameraList = new List<string>();
            //throw new NotImplementedException();
            int nRet = MyCamera.MV_CC_EnumDevices_NET(MyCamera.MV_GIGE_DEVICE | MyCamera.MV_USB_DEVICE, ref stDevList);

            if (MyCamera.MV_OK != nRet)
            {
                return cameraList;
            }

            MyCamera.MV_CC_DEVICE_INFO stDevInfo;                            // 通用设备信息

            for (int i = 0; i < stDevList.nDeviceNum; i++)
            {
                stDevInfo = (MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(stDevList.pDeviceInfo[i], typeof(MyCamera.MV_CC_DEVICE_INFO));

                if (MyCamera.MV_GIGE_DEVICE == stDevInfo.nTLayerType)
                {
                    MyCamera.MV_GIGE_DEVICE_INFO stGigEDeviceInfo = (MyCamera.MV_GIGE_DEVICE_INFO)MyCamera.ByteToStruct(stDevInfo.SpecialInfo.stGigEInfo, typeof(MyCamera.MV_GIGE_DEVICE_INFO));

                    cameraList.Add(stGigEDeviceInfo.chSerialNumber);
                }
                else if (MyCamera.MV_USB_DEVICE == stDevInfo.nTLayerType)
                {
                    MyCamera.MV_USB3_DEVICE_INFO stUsb3DeviceInfo = (MyCamera.MV_USB3_DEVICE_INFO)MyCamera.ByteToStruct(stDevInfo.SpecialInfo.stUsb3VInfo, typeof(MyCamera.MV_USB3_DEVICE_INFO));

                    cameraList.Add(stUsb3DeviceInfo.chSerialNumber);
                }
            }

            return cameraList;


        }

        public override bool Init()
        {
            //throw new NotImplementedException();
            GetCameraList();

            return true;


        }

        public override bool OpenCamera()
        {
            //throw new NotImplementedException();
            if (config.CameraSN == "")
            {
                MessageBox.Show("请先选择相机SN。");
                return false;
            }

            MyCamera.MV_CC_DEVICE_INFO stDevInfo = FindCameraBySN(config.CameraSN);

            // ch:创建设备 | en:Create device
            int nRet = device.MV_CC_CreateDevice_NET(ref stDevInfo);
            if (MyCamera.MV_OK != nRet)
            {
                return false;
            }

            // ch:打开设备 | en:Open device
            nRet = device.MV_CC_OpenDevice_NET();
            if (MyCamera.MV_OK != nRet)
            {
                return false;
            }


            // ch:探测网络最佳包大小(只对GigE相机有效) | en:Detection network optimal package size(It only works for the GigE camera)
            if (stDevInfo.nTLayerType == MyCamera.MV_GIGE_DEVICE)
            {
                int nPacketSize = device.MV_CC_GetOptimalPacketSize_NET();
                if (nPacketSize > 0)
                {
                    nRet = device.MV_CC_SetIntValue_NET("GevSCPSPacketSize", (uint)nPacketSize);
                    if (nRet != MyCamera.MV_OK)
                    {
                        Console.WriteLine("Warning: Set Packet Size failed {0:x8}", nRet);
                    }
                }
                else
                {
                    Console.WriteLine("Warning: Get Packet Size failed {0:x8}", nPacketSize);
                }
            }


            // ch:注册回调函数 | en:Register image callback
            ImageCallback = new MyCamera.cbOutputExdelegate(ImageCallbackFunc);
            nRet = device.MV_CC_SetImageNodeNum_NET((uint)config.BuffCount);
            if (MyCamera.MV_OK != nRet)
            {
                return false;
            }
            nRet = device.MV_CC_RegisterImageCallBackEx_NET(ImageCallback, IntPtr.Zero);
            if (MyCamera.MV_OK != nRet)
            {
                return false;
            }

            isOpened = true;

            return true;
        }


        public MyCamera.MV_CC_DEVICE_INFO FindCameraBySN(string sn)
        {
            MyCamera.MV_CC_DEVICE_INFO stDevInfo = new MyCamera.MV_CC_DEVICE_INFO();                            // 通用设备信息

            // ch:打印设备信息 en:Print device info
            for (Int32 i = 0; i < stDevList.nDeviceNum; i++)
            {
                stDevInfo = (MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(stDevList.pDeviceInfo[i], typeof(MyCamera.MV_CC_DEVICE_INFO));

                if (MyCamera.MV_GIGE_DEVICE == stDevInfo.nTLayerType)
                {
                    MyCamera.MV_GIGE_DEVICE_INFO stGigEDeviceInfo = (MyCamera.MV_GIGE_DEVICE_INFO)MyCamera.ByteToStruct(stDevInfo.SpecialInfo.stGigEInfo, typeof(MyCamera.MV_GIGE_DEVICE_INFO));

                    if (stGigEDeviceInfo.chSerialNumber == sn)
                    {
                        return stDevInfo;
                    }
                }
                else if (MyCamera.MV_USB_DEVICE == stDevInfo.nTLayerType)
                {
                    MyCamera.MV_USB3_DEVICE_INFO stUsb3DeviceInfo = (MyCamera.MV_USB3_DEVICE_INFO)MyCamera.ByteToStruct(stDevInfo.SpecialInfo.stUsb3VInfo, typeof(MyCamera.MV_USB3_DEVICE_INFO));

                    if (stUsb3DeviceInfo.chSerialNumber == sn)
                    {
                        return stDevInfo;
                    }
                }
            }

            return stDevInfo;
        }

        public override bool CloseCamera()
        {

            // ch:关闭设备 | en:Close device
            int nRet = device.MV_CC_CloseDevice_NET();
            if (MyCamera.MV_OK != nRet)
            {
                return false;
            }

            // ch:销毁设备 | en:Destroy device
            nRet = device.MV_CC_DestroyDevice_NET();
            if (MyCamera.MV_OK != nRet)
            {
                return false;
            }

            return true;
        }

        public override ImageStruct TakePhoto()
        {
            int nRet = device.MV_CC_SetCommandValue_NET("TriggerSoftware");
            if (MyCamera.MV_OK != nRet)
            {
                Console.WriteLine("Trigger Software Fail!", nRet);
            }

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
                    Console.WriteLine("Error::海康相机ID::" + config.CameraSN + "软触发超时失败");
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
                    Console.WriteLine("Error::海康相机ID::" + config.CameraSN + "软触发超时失败");
                }


            }
            catch (Exception exception)
            {
                Console.WriteLine("Error::大华相机ID软触发异常" + exception.ToString());
                //Catcher.Show (exception);
            }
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
                                    nRet = device.MV_CC_SetEnumValue_NET("TriggerMode", 1);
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
                                    nRet = device.MV_CC_SetEnumValue_NET("TriggerMode", 1);
                                    nRet += device.MV_CC_SetEnumValue_NET("TriggerSource", (uint)MyCamera.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_LINE0);
                                    if (MyCamera.MV_OK != nRet)
                                    {
                                        return false;
                                    }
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

                                }
                                break;
                            case CameraTriggerMode.ContinuousShot:
                                {
                                    isContinueCapture = true;
                                    nRet = device.MV_CC_SetEnumValue_NET("TriggerMode", 0);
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
                        break;
                    }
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

        public override bool StartCapture()
        {
            // ch:开启抓图 || en: start grab image
            int nRet = device.MV_CC_StartGrabbing_NET();
            if (MyCamera.MV_OK != nRet)
            {
                return false;
            }

            return true;
        }

        public override bool StopCapture()
        {
            // ch:停止抓图 | en:Stop grabbing
            int nRet = device.MV_CC_StopGrabbing_NET();
            if (MyCamera.MV_OK != nRet)
            {
                return false;
            }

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

        public override bool InitImageNum()
        {
            throw new NotImplementedException();
        }
    }
}
