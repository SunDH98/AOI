/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2021 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：d3fb92d1-4196-4d0f-98f4-fd514409c83c
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2021/3/14 9:41:49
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
using System.Xml.Serialization;

namespace CameraFactory
{
    [XmlInclude(typeof(Basler))]
    [XmlInclude(typeof(DaHeng))]
    [XmlInclude(typeof(Euresy))]
    [XmlInclude(typeof(PointGrey))]
    [XmlInclude(typeof(TransFlyer))]
    [XmlInclude(typeof(TransFlyerForVieworks))]
    [XmlInclude(typeof(HIK))]
    [XmlInclude(typeof(HikTL))]
    [XmlInclude(typeof(DaHua))]
    [XmlInclude(typeof(DaHuaTL))]

    public abstract class CameraBase
    {

        public CameraConfig config = new CameraConfig();

        [XmlIgnore]
        public Action<ImageStruct,bool> ImageReceive;//第一个参数图片内容，第二个参数是判断是否是连续采图

        public bool isOpened = false;

        [XmlIgnore]
        public bool isContinueCapture = true;//是否是连续采图

     
        public CameraBase()
        {
            //this.config = config;
        }


        /// <summary>
        /// 获取相机列表
        /// </summary>
        /// <param name="CameraId"></param>
        /// <returns></returns>
        public abstract List<string> GetCameraList();


        /// <summary>
        /// 初始化相机
        /// </summary>
        /// <param name="CameraId"></param>
        /// <returns></returns>
        public abstract bool Init();


        /// <summary>
        /// 打开相机
        /// </summary>
        /// <param name="CameraId"></param>
        /// <returns></returns>
        public abstract bool OpenCamera();

        /// <summary>
        /// 关闭相机
        /// </summary>
        /// <param name="CameraId"></param>
        /// <returns></returns>
        public abstract bool CloseCamera();

        /// <summary>
        /// 初始化相机缓存数目
        /// </summary>
        /// <returns></returns>
        public abstract bool InitImageNum();

        /// <summary>
        /// 取一张图片，返回图像指针，同步采图
        /// </summary>
        /// <param name="CameraId"></param>
        /// <returns></returns>
        public abstract ImageStruct TakePhoto();


        /// <summary>
        /// 软触发
        /// </summary>
        public abstract void SoftTrigger();


        /// <summary>
        /// 设置相机属性
        /// </summary>
        /// <param name="CameraId"></param>
        /// <param name="CamProp"></param>
        /// <param name="CamProPValue"></param>
        /// <returns></returns>
        public abstract bool SetProperty(CameraProperty CamProp, double CamProPValue, CameraTriggerMode triggerMode);

        /// <summary>
        /// 获取相机属性
        /// </summary>
        /// <param name="CameraId"></param>
        /// <param name="CamProp"></param>
        /// <param name="CamProPValue"></param>
        /// <returns></returns>
        public abstract bool GetProperty(CameraProperty CamProp, ref double CamProPValue, ref CameraTriggerMode triggerMode);

        /// <summary>
        /// 开始预览
        /// </summary>
        /// <param name="CameraId"></param>
        /// <returns></returns>
        public abstract bool StartCapture();

        /// <summary>
        /// 停止预览
        /// </summary>
        /// <param name="CameraId"></param>
        /// <returns></returns>
        public abstract bool StopCapture();

        /// <summary>
        /// 应用参数
        /// </summary>
        /// <returns></returns>
        public abstract bool AppalySetting();

    }
}
