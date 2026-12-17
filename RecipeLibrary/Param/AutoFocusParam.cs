using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeLibrary
{
    //public enum AutoFocusType
    //{
    //    Deviation = 0,
    //    Laplace = 1,
    //    Sobel = 2,
    //    Energy = 3,
    //    Brenner = 4,
    //    Tenegrad = 5
    //}
    public class AutoFocusParam
    {
      

        int mCameraID = 0;
        int mAxisID = 2;
        int mPointCount = 10;
        int mFocusImageIndex = 1;
        double mStartPointPosition;
        double mPointIntervalValue = 0.02;
        PublicFuctionMeth.AutoFocusType mAutoFocusType = PublicFuctionMeth.AutoFocusType.Sobel;
        bool saveImage = true;
        string saveImageDir = "C:\\AutoFocusImg";

        [CategoryAttribute("自动对焦参数"), DisplayName("相机ID号")]
        public int CameraID
        {
            get { return mCameraID; }
            set { mCameraID = value; }
        }
        [CategoryAttribute("自动对焦参数"), DisplayName("轴号")]
        public int AxisID
        {
            get { return mAxisID; }
            set { mAxisID = value; }
        }
        [CategoryAttribute("自动对焦参数"), DisplayName("对焦点数")]
        public int PointCount
        {
            get { return mPointCount; }
            set { mPointCount = value; }
        }

        [CategoryAttribute("自动对焦参数"), DisplayName("起始位置")]
        public double StartPointPosition
        {
            get { return mStartPointPosition; }
            set { mStartPointPosition = value; }
        }
        [CategoryAttribute("自动对焦参数"), DisplayName("点位间隔")]
        public double PointIntervalValue
        {
            get { return mPointIntervalValue; }
            set { mPointIntervalValue = value; }
        }

        [CategoryAttribute("自动对焦参数"), DisplayName("对焦类型")]
        public PublicFuctionMeth.AutoFocusType AutoFocusType
        {
            get { return mAutoFocusType; }
            set { mAutoFocusType = value; }
        }


        [CategoryAttribute("自动对焦参数"), DisplayName("第几道光对焦")]
        public int FocusImageIndex
        {
            get { return mFocusImageIndex; }
            set { mFocusImageIndex = value; }
        }
        [CategoryAttribute("自动对焦参数"), DisplayName("保存对焦图像")]
        public bool SaveImage
        {
            get { return saveImage; }
            set { saveImage = value; }
        }
        [CategoryAttribute("自动对焦参数"), DisplayName("对焦图像文件夹")]
        public string SaveImageDir
        {
            get { return saveImageDir; }
            set { saveImageDir = value; }
        }
    }
}
