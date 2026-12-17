using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace InspectionSystem.MatchMeths
{
    public enum MatchRunStatus
    {

        定位正常,
        定位数目为空,
        图像为空,
        定位参数未设置正确图像索引,
        定位异常,
        定位边缘剔除异常,
        中值滤波异常,
        未设定定位项,
        定位测试异常,

    }
    public enum MatchClassType
    {
        常规定位,
        模糊定位
    }

    public abstract class MatchItem
    {
        public MatchItem(string matchDir,string name)
        {
            matchParamDir = matchDir;
            Name = name;
        }
        public MatchItem(string matchDir,string name, bool flag)
        {
            matchParamDir = matchDir;
            Name = name;
        }

        protected InitStatus initStatus;
        /// <summary>
        /// 匹配参数文件路径
        /// </summary>
        public string matchParamDir;

        public MatchClassType mMatchClassType { get; set; }

        public string Name { get; set; }

        public abstract bool GetMatchImage(out HObject img);
        public abstract void SaveParam();
        public abstract void SaveModelID();

        public abstract void DisposeData();
        public abstract InitStatus GetInitStatus();

        public abstract MatchRunStatus StartMatchOnly(HObject img, ref MatchResult matchResult, string matchReultType, double AngleStartRad = 0, double AngleExtentRad = 0, int numMatches = 0, double score = 0);
        public abstract MatchRunStatus StartMatchOutAffineRegion(HObject img, ref MatchResult matchResult, string matchReultType,out HObject affineRegion, double AngleStartRad = 0, double AngleExtentRad = 0, int numMatches = 0, double score = 0);

        public abstract MatchRunStatus StartMatch(List<HObject> img, ref MatchResult matchResult);
        public abstract MatchRunStatus StartMatchOnly(List<HObject> img, ref MatchResult matchResult);
        public abstract MatchRunStatus StartSingleImageMatch(HObject img, ref MatchResult matchResult);

        public abstract bool ShowMatchArea(HObject img, out HObject area);
        public abstract bool ShowMatchSearchArea(out HObject area);
        public abstract MatchItemParam GetMatchParam();
        public abstract HObject GetShapeModelContour();
    

        public abstract bool DealImage(HObject img, MatchItemParam param, out HObject dealImage);
    }
  
    [XmlInclude(typeof(MatchParam))]
    [XmlInclude(typeof(NCCMatchParam))]
    public class MatchItemParam
    {
       
        public enum MatchModelCreateType
        {
            图像,
            轮廓
        }

        public MatchItemParam(int color)
        {
           
            Color = color;
        }
        public MatchItemParam() { }

   
        public MatchModelCreateType mMatchModelCreateType { get; set; } = MatchModelCreateType.图像;

        public int Color = -65536;
        public bool IsUse = true;
        /// <summary>
        /// 选用哪道光进行定位
        /// </summary>
        public int ImageIndex { get; set; } = 0;

        #region 目标模板定位坐标
        ///// <summary>
        ///// 模板定位坐标的偏差值
        ///// </summary>
        //public List<MatchDiff> MatchDiffs = new List<MatchDiff>();

        public double MatchBaseLocaRow;

        public double MatchBaseLocaCol;

        public double MatchBaseLocaPhi;

        #endregion

        #region 预处理参数

        /// <summary>
        /// 预处理总开关
        /// </summary>
        public bool StartDealFuction { get; set; }

        public double ScoreFilterValue = 0.5;
        public bool UseScoreFilter = false;

  

        public bool UseMedian = false;
        public int MedianSize = 1;

        public bool UseScaleImage { get; set; }
        public int ScaleMult { get; set; }
        public double ScaleAdd { get; set; }


        public bool UseGauss = false;
        public int GaussSize = 3;


        public bool UseEmphasize = false;
        public int EmphasizeArea = 3;
        public int EmphasizeFactor = 3;
        /// <summary>
        /// 二进制二值化
        /// </summary>
        public bool UseBinaryThreshold = false;

        #endregion


        public int CryWidth;
        public int CryHeight;
        public double WidthRedundancy = -1;
        public double HeightRedundancy = -1;


        #region 检测参数

        public int ImageType = 0;

        public double AngleStartRad = -2;
        public double AngleExtentRad = 4;
        public double ScoreThd = 0.5;
        public int NumMatches = 3000;
        public double MaxOverlap = 0;
        public int NumLevels = 3;
        public int NumLevelMax = 3;
        public double Greedneiss = 0.9;
        public string Subpixel = "least_squares";
        public bool UseAutoFindNumlevels = false;

        [XmlIgnore]
        public HTuple ModelID = new HTuple();
      

        #endregion

        public bool EnableSearchRegion = false;
        public bool EnalbeAffineRegion = false;
        [XmlIgnore]
        public HObject SearchRegion = new HObject();
        [XmlIgnore]
        public HObject AffineRegion = new HObject();
        [XmlIgnore]
        public HObject ModelImage = new HObject();


        public void DisposeData()
        {
            SearchRegion.Dispose();
            AffineRegion.Dispose();
            ModelImage.Dispose();
         
            HOperatorSet.ClearShapeModel(ModelID);
            ModelID.Dispose();
          
        }
    }


}
