using PublicFuctionMeth;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml.Serialization;

namespace AutoFocusSystem
{
    public class AutoFocusParam
    {
        public enum FocusMode
        {
            全图对焦,
            中心对焦,
            指定区域对焦,
        }
        public enum FocusType
        {
            快速对焦,
            趋势对焦,
        }


        const string paramFileName = "AutoFocusParam.xml";
        string filePath = "";
        #region 对焦参数
        int mCntPointLesser = 2;
        double mMoveVel = 20;

        [CategoryAttribute("1.基础参数"), DisplayName("使用上次自动对焦位作为起始位置")]
        public bool IsUseLastStartPoint { get; set; } = true;

        [CategoryAttribute("1.基础参数"), DisplayName("对焦后高度补偿")]
        public double AxisSub { get; set; } = 0;


        [CategoryAttribute("1.基础参数"), DisplayName("定位模式")]
        public FocusMode mFocusMode { get; set; } = FocusMode.全图对焦;

        [CategoryAttribute("1.基础参数"), DisplayName("定位类型")]
        public FocusType mFocusType { get; set; } = FocusType.快速对焦;

        [CategoryAttribute("1.基础参数"), DisplayName("起始位置"), Description("0为按当前配方保存的对焦高度进行对焦")]
        public double StartPointPosition { get; set; } = 0;





        [CategoryAttribute("2.对焦参数"), DisplayName("对焦点数")]
        public int PointCount { get; set; } = 20;

 

        [CategoryAttribute("2.对焦参数"), DisplayName("点位间隔/um")]
        public double PointIntervalValue { get; set; } = 1;


        [CategoryAttribute("2.对焦参数"), DisplayName("对焦类型")]
        public PublicFuctionMeth.AutoFocusType AutoFocusType { get; set; } = PublicFuctionMeth.AutoFocusType.Sobel;




        [CategoryAttribute("2.快速对焦参数"), DisplayName("对焦值连续变小计数")]
        [Description("当焦距连续变小超过设定值时,则更换方向进行对焦")]
        public int CntPointLesser
        {
            get { return mCntPointLesser; }
            set { if (value < 1) mCntPointLesser = 1; else mCntPointLesser = value; }
        }
        [CategoryAttribute("2.快速对焦参数"), DisplayName("最小清晰度评估值")]
        public double GenerFocusValue { get; set; } = 10;









        [CategoryAttribute("3.对焦数据保存"), DisplayName("保存对焦图像")]
        public bool SaveImage { get; set; } = false;

        [CategoryAttribute("3.对焦数据保存"), DisplayName("对焦图像文件夹")]
        public string SaveImageDir { get; set; } = "C:\\AutoFocusImgMeasure";

        [CategoryAttribute("4.硬件配置"), DisplayName("对焦轴移动速度:mm/s")]
        [System.ComponentModel.ReadOnly(true)]//sunDH
        [Description("min:1mm/s,max:500mm/s")]
        public double MoveVel
        {
            get { return mMoveVel; }
            set
            {
                if (value < 1) mMoveVel = 1; else if (value > 500) mMoveVel = 500; else mMoveVel = value;

            }
        }
        [System.ComponentModel.ReadOnly(true)]//sunDH
        [CategoryAttribute("4.硬件配置"), DisplayName("到位拍照延时/ms")]
        public uint CameraShotDelay { get; set; } = 50;

     
  
        public double StadnardFocusValue = 10;
        #endregion

        #region 对焦定位参数
        public InspectionSystem.MatchMeths.MatchClassType mMatchClassType { get; set; }
        /// <summary>
        /// 匹配方法对象
        /// </summary>
        [XmlIgnore]
        public InspectionSystem.MatchMeths.MatchItem matchMeth;

        #endregion

        public OPTC.LightConfig config = new OPTC.LightConfig();

        public static bool Load(string fileDir, out AutoFocusParam item, out string mes)
        {
            item = null;
            mes = "";
            try
            {
                string paramFilePath = fileDir + "\\" + paramFileName;

                XmlSerializer xs = new XmlSerializer(typeof(AutoFocusParam));
                if (File.Exists(paramFilePath))
                {
                    Stream stream = new FileStream(paramFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    item = xs.Deserialize(stream) as AutoFocusParam;
                    stream.Close();
                }
                else
                {
                    item = new AutoFocusParam();
                }
                if (item!=null)
                {
                    item.filePath = fileDir;
                    switch (item.mMatchClassType)
                    {
                        case InspectionSystem.MatchMeths.MatchClassType.常规定位:
                            item.matchMeth = new InspectionSystem.MatchMeths.MatchMeth(fileDir,"定位");
                            break;
                        case InspectionSystem.MatchMeths.MatchClassType.模糊定位:
                            item.matchMeth = new InspectionSystem.MatchMeths.NCCMatchMeth(fileDir,"定位");
                            break;
                        default:
                            break;
                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                mes += "加载自动对焦参数文件异常，加载位置:" + fileDir + "|||" + ex.Message;
                return false;
            }

        }
        public bool SaveParam()
        {
            if (filePath == string.Empty)
            {
                Log.Error("保存参数路径为空");
                return false;
            }
            string paramFilePath = filePath + "\\" + paramFileName;
            try
            {

                XmlSerializer<AutoFocusParam>.Save(this, paramFilePath);
                this.matchMeth.SaveParam();
                return true;

            }
            catch (Exception ex)
            {
                Log.Error("自动对焦::保存参数失败||" + ex.Message + paramFilePath);
                return false;
            }
        }

        public void DisposeData()
        {
            matchMeth.DisposeData();
        }
    }
}
