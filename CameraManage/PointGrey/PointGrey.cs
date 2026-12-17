using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CameraFactory
{
    public class PointGrey : CameraBase
    {
        // CameraConfig config;


        //public PointGrey(CameraConfig config): base(config)
        //{
            
        //}
        public PointGrey()
        {
            config.mCameraType = CameraTypeEnum.PointGrey;
        }


        public override List<string> GetCameraList()
        {
            throw new NotImplementedException();
        }

        public override bool Init()
        {
            throw new NotImplementedException();
        }

        public override bool OpenCamera()
        {
            throw new NotImplementedException();
        }

        public override bool CloseCamera()
        {
            throw new NotImplementedException();
        }

        public override ImageStruct TakePhoto()
        {
            throw new NotImplementedException();
        }
      
        public override void SoftTrigger()
        {
            throw new NotImplementedException();
        }

        public override bool SetProperty(CameraProperty CamProp, double CamProPValue, CameraTriggerMode triggerMode)
        {
            throw new NotImplementedException();
        }

        public override bool GetProperty(CameraProperty CamProp, ref double CamProPValue, ref CameraTriggerMode triggerMode)
        {
            throw new NotImplementedException();
        }

        public override bool AppalySetting()
        {
            throw new NotImplementedException();
        }

        public override bool StartCapture()
        {
            throw new NotImplementedException();
        }

        public override bool StopCapture()
        {
            throw new NotImplementedException();
        }

        public override bool InitImageNum()
        {
            throw new NotImplementedException();
        }
    }
}
