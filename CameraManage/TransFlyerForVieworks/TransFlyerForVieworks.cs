using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Avaldata.Tf.Net;

namespace CameraFactory
{
    public class TransFlyerForVieworks : CameraBase
    {
        List<string> cameraList;

        protected ITraFactory traFactory = null;
        protected ITraAcqGrabber grabber = null;
        protected ITraAcqCamera camera = null;
        protected ITraImage image = null;
        protected ITraImage imageLost = null;
        protected ITraFeature feature = null;

        //CameraConfig config;


        //public TransFlyer(CameraConfig config)
        //    : base(config)
        //{

        //}
        public TransFlyerForVieworks()
        {
            config.mCameraType = CameraTypeEnum.TransFlyerForVieworks;
        }

        public override List<string> GetCameraList()
        {
            cameraList = new List<string>();

            uint numCamera;

            if (grabber.GetNumberOfCamera(out numCamera))
            {
                for (int i = 0; i < numCamera; i++)
                {
                    if (grabber.GetCamera((uint)i, out camera))
                    {
                        string DeviceUserID_ = string.Empty;
                        bool bResult = camera.GetValue("DeviceUserID", out DeviceUserID_);
                        if (bResult)
                        {
                            cameraList.Add(DeviceUserID_);
                        }
                    }
                }
            }


            return cameraList;
        }

        public override bool Init()
        {
            if (traFactory != null)
            {
                traFactory.Destroy();
                traFactory.Dispose();
                traFactory = null;
            }

            traFactory = new ITraFactory();
            if (traFactory == null)
            {
                return false;
            }


            bool bChanged;
            uint NumOfGrabber;

            if (traFactory.UpdateInterfaceList(5000, out bChanged) == true)
            {
                if (traFactory.GetNumberOfGrabber(out NumOfGrabber) == true)
                {
                    if (traFactory.GetFirstGrabber(out grabber)) //通过分配的相机ID来绑定特定的相机
                    {
                        if (grabber.Open(OpenAccessModeEnum.OpenAccessControl) == true)
                        {

                            GetCameraList();
                            return true;
                        }
                    }
                }
            }



            return false;
        }

        public override bool OpenCamera()
        {
            int index = cameraList.IndexOf(config.CameraSN);

            if (grabber.GetCamera((uint)index, out camera))
            {
                //grabber.FrameStart += new ITraAcqGrabber.FrameHandler(FrameStart);
                grabber.FrameEnd += new ITraAcqGrabber.FrameHandler(FrameEnd);
                grabber.FrameLost += new ITraAcqGrabber.FrameHandler(FrameLost);
                //grabber.CameraRemoval += new ITraAcqGrabber.FeatureHandler(CameraRemoval);
                //UpdateGrabberBuffers(50);//手动分配缓存

                grabber.GrabPrepared(100);//由api自动分配缓存

                config.IsOpened = true;

                return true;
            }
            else
            {
                return false;
            }
        }


        private void FrameLost(ITraAcqNode pStreamer, ITraImage pImage, IntPtr pContext)
        {
            //throw new NotImplementedException();
            Console.WriteLine("TransFlyer相机丢帧");
        }

        private void FrameEnd(ITraAcqNode pStreamer, ITraImage pImage, IntPtr pContext)
        {
            ImageStruct image = new ImageStruct();
            image.Height = (int)pImage.Height;
            image.Width = (int)pImage.Width;
            byte[] imagebuffer = new byte[image.Height * image.Width];

            Marshal.Copy(pImage.Data, imagebuffer, 0, image.Height * image.Width);
            image.bytes = imagebuffer;

            if(pImage.PixelFormat==null)
            {
                image.pixelformat = PixelFormat.Mono;
            }
            else if (pImage.PixelFormat == "RGB8")
            {
                image.pixelformat = PixelFormat.Color;
            }
            else
            {
                image.pixelformat = PixelFormat.Mono;
            }

            if (ImageReceive != null)
            {
                ImageReceive(image,isContinueCapture);
            }
        }


        public override bool CloseCamera()
        {
            bool bResult = false;
            if (camera != null)
            {
                bResult = camera.Close();
                camera.Dispose();
            }
            if (grabber != null)
            {
                bResult = grabber.Close();
                grabber.Dispose();
            }
            if (traFactory != null)
            {
                bResult = traFactory.Destroy();
                traFactory.Dispose();
            }
            return bResult;
        }

        public override ImageStruct TakePhoto()
        {
            throw new NotImplementedException();
        }
   
        public override void SoftTrigger()
        {
            if (!config.IsOpened) return ;

            grabber.Snap(5000);
     
        }

        public override bool SetProperty(CameraProperty CamProp, double CamProPValue, CameraTriggerMode triggerMode)
        {
            switch (CamProp)
            {
                case CameraProperty.Gain:

                    //if (camera.GetFeatureInfo("Gain", out feature))
                    //{
                    //    feature.SetValue(CamProPValue);
                    //}

                    break;
                case CameraProperty.Exposure:

                    if (camera.GetFeatureInfo("ExposureTime", out feature))
                    {
                        feature.SetValue(CamProPValue);
                    }

                    break;
                case CameraProperty.TriggerMode:
                    ITraFeature acquisitionMode = null;
                    ITraFeature triggerSource = null;
                    camera.GetFeatureInfo("TriggerMode", out feature);
                    camera.GetFeatureInfo("TriggerSource", out triggerSource);
                    //camera.GetFeatureInfo("TriggerSelectorAndActivation", out acquisitionMode);

                    if (triggerMode == CameraTriggerMode.ContinuousShot)
                    {
                        //acquisitionMode.SetValue("AcquisitionMode");
                        feature.SetValue("Off");

                        isContinueCapture = true;

                    }
                    else if (triggerMode == CameraTriggerMode.SoftTrigger)
                    {
                        //acquisitionMode.SetValue("AcquisitionMode");
                        feature.SetValue("Off");
                        //triggerSource.SetValue("Software");

                        isContinueCapture = true;
                    }
                    else if (triggerMode == CameraTriggerMode.ExternalTrigger)
                    {
                        //acquisitionMode.SetValue("FrameStartRisingEdge");
                        feature.SetValue("On");
                        triggerSource.SetValue("LineIn0");

                        isContinueCapture = false;
                    }

                    break;
                default:
                    break;
            }

            return true;
        }

        public override bool GetProperty(CameraProperty CamProp, ref double CamProPValue, ref CameraTriggerMode triggerMode)
        {
            throw new NotImplementedException();
        }

        public override bool AppalySetting()
        {
            SetProperty(CameraProperty.Gain, config.Gain, CameraTriggerMode.ContinuousShot);
            SetProperty(CameraProperty.Exposure, config.ExposureTime, CameraTriggerMode.ContinuousShot);
            SetProperty(CameraProperty.TriggerMode, config.Gain, config.TriggerMode);

            return true;
        }

        public override bool StartCapture()
        {
            if (!config.IsOpened) return false;

            if (grabber.Grab())
            {
                return true;
            }
            else
            {
                return false;
            }


        }

        public override bool StopCapture()
        {
            if (!config.IsOpened) return false;

            if (grabber.GrabStop())
            {
                return true;
            }
            else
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
