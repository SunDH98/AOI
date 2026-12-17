/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2021 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：a47f0543-980a-475d-8140-3925d1e8db02
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2021/3/14 9:34:59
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

namespace CameraFactory
{


    public enum CameraTypeEnum
    {
        DaHeng,
        PointGrey,
        Basler,
        Euresy,
        TransFlyer,
        TransFlyerForVieworks,
        DaHua,
        DaHuaTL,
        HikTL,
    }

    public enum CameraProperty
    {
        /// <summary>
        /// 增益
        /// </summary>
        Gain,

        /// <summary>
        /// 曝光
        /// </summary>
        Exposure,

        /// <summary>
        /// 触发模式 0，实时触发，1 软件触发，2 外部触发
        /// </summary>
        TriggerMode,
        /// <summary>
        /// 触发源
        /// </summary>
        TriggerSource,
        /// <summary>
        /// X镜像
        /// </summary>
        ReverseX,
        /// <summary>
        /// Y镜像
        /// </summary>
        ReverseY,
        /// <summary>
        /// 旋转
        /// </summary>
        Rotate,

    }

    public enum CameraTriggerMode
    {
        /// <summary>
        /// 软件触发
        /// </summary>
        SoftTrigger,

        /// <summary>
        /// 外部触发
        /// </summary>
        ExternalTrigger,

        /// <summary>
        /// 实时采集
        /// </summary>
        ContinuousShot


    }
    public enum CameraTriggerSource
    {
           Line0,
           Line1,
           Line2,
           Line3,
           Line4,
           Line5,
           Line6,
           SoftWare,
    }
    ////图像格式(读取RAW文件的图像格式)
    //public enum CameraImageFormat
    //{
    //    Mono8,
    //    BayerGB8,
    //}
    //相机内部的图像格式
    public enum PixelFormat
    {
        Mono,
        Color
    }
    public enum CameraImageRotate
    {
        noRotate = 0,
        rotation90Degrees,  //顺时针旋转90度
        rotation180Degrees, //2 顺时针旋转180度
        rotation270Degrees, //3 顺时针旋转270度
    }

    public enum DataSaveType
    {
        Intptr,
        Byte
    }

    public class ImageStruct
    {
        public byte[] bytes = new byte[0];
        public int Width;
        public int Height;
        public PixelFormat pixelformat;
        public int DataLength;
        public int CameraIndex;
        public bool Using;
        public void Init()
        {
            bytes = new byte[0];
            Width = 0;
            Height = 0;
            DataLength = 0;
            CameraIndex = 0;
            Using = false;
        }
    }

}
