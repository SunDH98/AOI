using DataStructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace D_AOISystem.Function.Measure
{
    //量测平台固定参数设置-相机偏移
    public class CMeasureManageParam
    {
        //量测/复检组参数
        private List<CMeasureParam> list_MeasureParam = new List<CMeasureParam>();
        //量测相机参数配置
        private MeasureParamSet m_MeasureCameraParamSet = new MeasureParamSet();

        //
        public List<CMeasureParam> pListMeasureParam
        {
            get { return list_MeasureParam; }
            set { list_MeasureParam = value; }
        }
        public MeasureParamSet pMeasureSysParam
        {
            get { return m_MeasureCameraParamSet; }
            set { m_MeasureCameraParamSet = value; }
        }
        public bool IsSample { get; set; } = false;

        public bool AllGroup { get; set; } = false;
    }
    //量测系统设置参数,设置相机间距
    public class MeasureParamSet
    {
        public MeasureParamSet()
        {

        }
        public MeasureParamSet(string fileRootPath)
        {
            Init(fileRootPath);
        }
        #region 用户参数
        //检测相机与量测相机中点Row偏移/mm
        private double m_RowOffset = 0;
        //检测相机与量测相机中点Col偏移/mm
        private double m_ColOffset = 0;
        //修正值Row/mm-检测位置修正值
        private double m_RowCorrection = 0;
        //修正值Y/mm-检测位置修正值
        private double m_ColCorrection = 0;
        //检测相机分辨率
        private double m_DetectCameraPixelRate = 0.0015;
        //量测相机分辨率
        private double m_MeasureCameraPixelRate = 0.0001;
        //测量系统误差
        private double m_SystemDiffScale = 1;
        //是否保存量测图片
        private bool m_isSaveScreenShotImg = false;
        //是否使用新合档
        private int m_NewCombineType = 2;
        //合档超时时间
        private uint m_CombineTimeOut = 120000;
        #endregion

        bool Init(string fileRootPath)
        {
            this.Load(fileRootPath);
            return true;
        }

        #region 属性访问器

        public double pRowOffset
        {
            get { return m_RowOffset; }
            set { m_RowOffset = value; return; }
        }
        public double pColOffset
        {
            get { return m_ColOffset; }
            set { m_ColOffset = value; return; }
        }
        public double pRowCorrection
        {
            get { return m_RowCorrection; }
            set { m_RowCorrection = value; }
        }
        public double pColCorrection
        {
            get { return m_ColCorrection; }
            set { m_ColCorrection = value; }
        }
        public double pDetectPixelRate
        {
            get { return m_DetectCameraPixelRate; }
            set { m_DetectCameraPixelRate = value; }
        }
        public double pMeasurePixelRate
        {
            get { return m_MeasureCameraPixelRate; }
            set { m_MeasureCameraPixelRate = value; }
        }
        public double pSystemRate
        {
            get { return m_SystemDiffScale; }
            set { if (value > 0) m_SystemDiffScale = value; }
        }
        public bool pIsSaveScreenShotImg
        {
            get { return m_isSaveScreenShotImg; }
            set { m_isSaveScreenShotImg = value; }
        }
        public int pNewCombineType
        {
            get { return m_NewCombineType; }
            set { m_NewCombineType = value; }
        }
        public uint pCombineTimeOut
        {
            get { return m_CombineTimeOut; }
            set { m_CombineTimeOut = value; }
        }
        #endregion

        public bool Save(string filePath)
        {
            string fileFullName = filePath + "MeasureParamSet.Xml";
            XMLSerializer<MeasureParamSet>.Save(this, fileFullName);
            return true;
        }
        public bool Load(string filePath)
        {
            //反序列化会返回一个新的对象
            string fileFullName = filePath + "MeasureParamSet.Xml";
            MeasureParamSet obj = XMLSerializer<MeasureParamSet>.Load(fileFullName);
            if (obj == null)
                return false;
            this.m_RowOffset = obj.m_RowOffset;
            this.m_ColOffset = obj.m_ColOffset;
            this.m_RowCorrection = obj.m_RowCorrection;
            this.m_ColCorrection = obj.m_ColCorrection;
            this.m_SystemDiffScale = obj.m_SystemDiffScale;
            this.m_isSaveScreenShotImg = obj.m_isSaveScreenShotImg;
            this.m_NewCombineType = obj.m_NewCombineType;
            this.m_CombineTimeOut = obj.m_CombineTimeOut;
            return true;
        }

    }
    //每组量测项的数据
    public class CMeasureParam
    {
        public enum MeasureFunctionModel
        {
            DisEnable = 0,
            Measure = 1,
            Inspect = 2,
        }
        //当前组的Bin
        public int m_nGroupBin = 10;
        //当前组的Name
        public string m_strGroupName = "DX_0";
        //拍照时的XYA运动偏移量(每一组也有一个自己的位置补偿，用于测量不同位置)
        public double m_OffsetX = 0;
        public double m_OffsetY = 0;
        public double m_OffsetA = 0;
        //量测补偿偏移
        public double m_MeasureOffsetX = 0;
        public double m_MeasureOffsetY = 0;
        public double m_MeasureOffsetDist = 0;
        //标准值差
        public double m_StandardMax = 0;
        public double m_StandardMin = 0;
        public int m_StandardCount = 0;
        public bool m_StandardIsOpen = false;

        //方法启用功能项,0不启用，1,启用量测，2，启用复检
        public MeasureFunctionModel m_nEnableFunction = MeasureFunctionModel.Measure;

        //量测方法，或者复检方法
        [XmlIgnore]
        public object m_MeasureMethor { get; set; } = null;

        //每个点还需要对应一个自动对焦数据
        [XmlIgnore]
        public MeasureAutoFocusManage m_AutoFocusMethor { get; set; } = new MeasureAutoFocusManage();
        public ChipInfo m_Chip { get; set; } = null;
        //检测晶粒列表
        [XmlIgnore]
        public List<ChipInfo> m_listChip { get; set; } = new List<ChipInfo>();
        //public List<MeasureSampleParam> m_SamPlingParams { get; set; } = new List<MeasureSampleParam>();
        public List<CMeasureSampleAxisParam> m_SampleAxisParams { get; set; } = new List<CMeasureSampleAxisParam>();
    }
    public class CMeasureSampleAxisParam
    {
        public CMeasureSampleAxisParam() { }
        public CMeasureSampleAxisParam(double axisRow, double axisCol, int num)
        {
            AxisRow = axisRow;
            AxisCol = axisCol;
            Num = num;
        }
        public double AxisRow = 0;
        public double AxisCol = 0;
        public int Num = 1;
    }
    public class MeasureSampleParam
    {
        public MeasureSampleParam() { }
        public MeasureSampleParam(int index, int num)
        {
            RegionIndex = index;
            Num = num;
        }
        public int RegionIndex = 0;
        public int Num = 1;
    }
    public class StaticMtd
    {
        public static string[] Split(char separator, string Text)
        {
            char[] chArray = new char[] { separator };
            return Text.Split(chArray, StringSplitOptions.None);
        }

        public static string[] Split(string separator, string Text)
        {
            string[] strArray = new string[] { separator };
            return Text.Split(strArray, StringSplitOptions.None);
        }

        public static string RemoveNonDigit(string strWord)
        {

            return strWord;// digitsOnly.Replace(strWord, "");
        }
    }

}
