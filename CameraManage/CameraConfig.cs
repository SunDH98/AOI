/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2021 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：83d3f8d9-aa40-4ec3-9495-da17b725cb95
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2021/3/14 9:36:43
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
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using HalconDotNet;

namespace CameraFactory
{
    public class CameraConfig
    {
        private double mExposureTime = 1000;
        private double mGain = 0;
        private string mCameraSN;
        private bool mStartUpFlag = false;
        private string mCameraName = "cam1";
        private string mFilePath = Directory.GetCurrentDirectory() + "\\filepath";
        public CameraTypeEnum mCameraType = CameraTypeEnum.DaHeng;
        private int mCameraIndex = 0;
        private bool m_bIsInitialized = false;
        private bool isOpened = false;
        private CameraTriggerMode triggerMode = CameraTriggerMode.ExternalTrigger;
        CameraTriggerSource triggerSource = CameraTriggerSource.Line1;
        //CameraImageFormat mImageFormat = CameraImageFormat.Mono8;//图片输出格式
        bool mImageReverseX = false;//图像X镜像
        bool mImageReverseY = false;//图像Y镜像
        CameraImageRotate mImageRotate = CameraImageRotate.noRotate;     //图像旋转

        [CategoryAttribute("相机参数"), DisplayName("相机缓存数目")]
        public int BuffCount { get; set; } = 150;

        [CategoryAttribute("相机参数"), DisplayName("触发方式")]
        public CameraTriggerMode TriggerMode
        {
            get { return triggerMode; }
            set { triggerMode = value; }
        }
        [CategoryAttribute("相机参数"), DisplayName("触发源")]
        public CameraTriggerSource TriggerSource
        {
            get{ return triggerSource; }
            set { triggerSource = value; }
        }
    
        [CategoryAttribute ("相机参数"), DisplayName ("图像X镜像")]
        public bool IsImageReverseX
        {
            get { return mImageReverseX; }
            set { mImageReverseX = value; }
        }
        [CategoryAttribute("相机参数"), DisplayName("图像Y镜像")]
        public bool IsImageReverseY
        {
            get { return mImageReverseY; }
            set { mImageReverseY = value; }
        }

        [CategoryAttribute("相机参数"), DisplayName("图像旋转")]
        public CameraImageRotate ImageRotate
        {
            get{ return mImageRotate; }
            set { mImageRotate = value; }
        }

        [CategoryAttribute("状态参数"), DisplayName("是否初始化")]
        public bool IsOpened
        {
            get { return isOpened; }
            set { isOpened = value; }
        }

        [CategoryAttribute("相机参数"), DisplayName("相机SN")]
        public string CameraSN
        {
            get { return mCameraSN; }
            set { mCameraSN = value; }
        }
        [CategoryAttribute("相机参数"), DisplayName("曝光")]
        public double ExposureTime
        {
            get { return mExposureTime; }
            set { mExposureTime = value; }
        }
        [CategoryAttribute("相机参数"), DisplayName("增益")]
        public double Gain
        {
            get { return mGain; }
            set { mGain = value; }
        }

     
        [CategoryAttribute("相机参数"), DisplayName("相机索引")]
        public int CameraIndex
        {
            get { return mCameraIndex; }
            set { mCameraIndex = value; }
        }


        [CategoryAttribute("相机参数"), DisplayName("是否启用相机")]
        public bool StartUpFlag
        {
            get { return mStartUpFlag; }
            set { mStartUpFlag = value; }
        }

        [CategoryAttribute("相机参数"), DisplayName("名称")]
        public string CameraName
        {
            get { return mCameraName; }
            set { mCameraName = value; }
        }
        [CategoryAttribute("相机参数"), DisplayName("类型")]
        public CameraTypeEnum CameraType
        {
            get { return mCameraType; }
            //set 
            //{
            //    mCameraType = value;
            //    if(isOpened)
            //    {
            //        camera.CloseCamera();
            //    }

            //    GetCamera(); 
            //}
        }

        [DisplayName("图像高度(Pix)")]
        public int ImageHeight { set; get; } = 5120;

        [DisplayName("图像宽度(Pix)")]
        public int ImageWidth { set; get; } = 5120;

        [DisplayName("每个像素的大小(mm)")]
        public double PixelRate { set; get; } = 0.0015;
        [DisplayName("缓存图像数")]
        public int ImageNum { get; set; } = 100;

        [DisplayName("图像高度(mm)")]
        public double ImageHeightMM { get { return ImageHeight * PixelRate; } }
        [DisplayName("图像宽度(mm)")]
        public double ImageWidthMM { get { return ImageWidth * PixelRate; } }

        [CategoryAttribute("相机参数"), DisplayName("配置文件路径")]
        [Editor(typeof(System.Windows.Forms.Design.FolderNameEditor), typeof(System.Drawing.Design.UITypeEditor))]
        public string FilePath
        {
            get { return mFilePath; }
            set { mFilePath = value; }
        }


        public bool IsInitialized
        {
            get { return m_bIsInitialized; }
            set { m_bIsInitialized = value; }
        }

        [XmlIgnore]
        public List<string> CameraDeviceList = new List<string>();

        ///// <summary>
        ///// 当前的图像
        ///// </summary>
        //[XmlIgnore]
        //public HObject CurrentImage;


    }




    public class XMLSerializer<T>
    {
        public static bool Save(T obj, string flieName)
        {
            string dir = Path.GetDirectoryName(flieName);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            try
            {
                if (flieName.Trim().Length == 0)
                    return false;
                string strFolder = Path.GetDirectoryName(flieName);

                if (strFolder.Length > 0)
                {
                    if (File.Exists(flieName) == false)
                    {
                        File.Create(flieName);
                        //Directory.CreateDirectory(strFolder);
                    }
                }
                else
                {
                    return false;
                    //strFolder = System.Windows.Forms.Application.StartupPath;
                }
                XmlSerializer xs = new XmlSerializer(typeof(T));
                using (FileStream fs = new FileStream(flieName, FileMode.Create))
                {
                    xs.Serialize(fs, obj);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static T Load(string fileName)
        {
            if (File.Exists(fileName) == false)
            {
                return default(T);
            }

            T obj = default(T);
            try
            {
                XmlSerializer xml = new XmlSerializer(typeof(T));
                using (FileStream fs = new FileStream(fileName, FileMode.Open))
                {
                    obj = (T)xml.Deserialize(fs);
                }
            }
            catch (Exception)
            {
                return default(T);
            }
            return obj;
        }
    }
}
