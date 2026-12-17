/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2021 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：454055f0-f990-48ef-be9d-b29a1a7cc5a0
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2021/3/14 9:39:59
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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CameraFactory
{
    public class CameraManager
    {
        public List<CameraBase> CameraList { set; get; } = new List<CameraBase>();


        public bool OpenCameras(ref string mes)
        {
            bool retAll = true;
            for (int i = 0; i < CameraList.Count; i++)
            {
                CameraBase item = CameraList[i];

                bool ret = true;
                item.CloseCamera();
                Thread.Sleep(3000);
                ret &= item.Init();
                Thread.Sleep(100);
                ret &= item.OpenCamera();
                Thread.Sleep(100);
                ret &= item.AppalySetting();
                //ret &= item.SetProperty(CameraProperty.TriggerMode, 0, CameraTriggerMode.ExternalTrigger);
                Thread.Sleep(100);
                ret &= item.StartCapture();
                item.config.CameraIndex = i;
                Thread.Sleep(100);

                if(!ret)
                {
                    mes += "相机" + i.ToString() + " 打开失败\r\n";
                }

                retAll &= ret;
            }

            return retAll;
        }

        public void CloseCameras()
        {
            foreach (var item in CameraList)
            {
                item.CloseCamera();
            }
        }
        public void InitCamerasImageNum()
        {
            foreach (var item in CameraList)
            {
                item.InitImageNum();
            }

        }

        public CameraBase CreateCamera(CameraTypeEnum cameraType)
        {
            CameraBase camera;

            switch (cameraType)
            {
                case CameraTypeEnum.DaHeng:
                    camera = new DaHeng();
                    break;
                case CameraTypeEnum.PointGrey:
                    camera = new PointGrey();
                    break;
                case CameraTypeEnum.Basler:
                    camera = new Basler();
                    break;
                case CameraTypeEnum.Euresy:
                    camera = new Euresy();
                    break;
                case CameraTypeEnum.TransFlyer:
                    camera = new TransFlyer();
                    break;
                case CameraTypeEnum.DaHua:
                    camera = new DaHua ();
                    break;
                default:
                    camera = new DaHeng();
                    break;
            }

            return camera;
        }

        public void DeleteCamera(CameraBase camera)
        {
            camera.CloseCamera();

            CameraList.Remove(camera);

        }



    }
}
