using System;
using System.Collections.Generic;
using System.ComponentModel;


namespace D_AOISystem
{
    public class FocusParamMeasure
    {
        int mCameraID = 1;
        int mAxisID = 2;
        int mLightTime = 1;
        int mPointCount = 10;
        int mFocusImageIndex = 1;
        double mStartPointPosition;
        double mPointIntervalValue = 0.001;
        PublicFuctionMeth.AutoFocusType mAutoFocusType = PublicFuctionMeth.AutoFocusType.Sobel;
        int mUseMode = 0;
        bool isUseAutoFocus = true;
        bool saveImage = false;
        string saveImageDir = "C:\\AutoFocusImgMeasure";
        int mCntPointLesser = 2;
        double mMoveVel = 20;
        bool mIsUseFocusLastStartPoint = true;

        [CategoryAttribute("其他"), DisplayName("使用上次自动对焦位作为起始位置")]
        public bool IsUseLastStartPoint
        {
            get { return mIsUseFocusLastStartPoint; }
            set { mIsUseFocusLastStartPoint = value; }
        }
        [CategoryAttribute("其他"), DisplayName("对焦后高度补偿")]
        public double AxisSub { get; set; } = 0;

        [CategoryAttribute("其他"), DisplayName("启用自动对焦")]
        public bool IsUseAutoFocus
        {
            get { return isUseAutoFocus; }
            set { isUseAutoFocus = value; }
        }
        [CategoryAttribute("其他"), DisplayName("定位模式"),
        Description("模式0_全图对焦,模式1_图像中心位置对焦,模式2_匹配对焦")]
        public int UseMode
        {
            get { return mUseMode; }
            set { if (value >= 0) mUseMode = value; }
        }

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
        [CategoryAttribute("自动对焦参数"), DisplayName("第几道光")]
        public int LightTime
        {
            get { return mLightTime; }
            set { mLightTime = value; }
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
        [CategoryAttribute("自动对焦参数"), DisplayName("点位间隔/us")]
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
        [CategoryAttribute("自动对焦参数"), DisplayName("对焦值连续变小计数")]
        [Description("当焦距连续变小超过设定值时,则更换方向进行对焦")]
        public int CntPointLesser
        {
            get { return mCntPointLesser; }
            set { if (value < 1) mCntPointLesser = 1; else mCntPointLesser = value; }
        }
        [CategoryAttribute("自动对焦参数"), DisplayName("对焦轴移动速度:mm/s")]
        [Description("min:1mm/s,max:500mm/s")]
        public double MoveVel
        {
            get { return mMoveVel; }
            set
            {
                if (value < 1) mMoveVel = 1; else if (value > 500) mMoveVel = 500; else mMoveVel = value;

            }
        }
        [CategoryAttribute("自动对焦参数"), DisplayName("到位拍照延时/ms")]
        public uint CameraShotDelay { get; set; } = 50;

    }


}
