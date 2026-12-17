using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using HalconDotNet;
using System.IO;
using System.ComponentModel;

namespace Measurement
{

    /// <summary>
    /// 每个检测项的模板原点，因各个项不同
    /// </summary>
    public class MatchLocation
    {
        public bool MainLocation = false;
        public string InspectItemName = "";
        public HTuple MatchLocaRow = 0;
        public HTuple MatchLocaCol = 0;
        public HTuple MatchLocaPhi = 0;


        /// <summary>
        /// 保存位置校正的行列角度偏差值
        /// </summary>
        public HTuple MatchLocaRowDiff = 0;
        public HTuple MatchLocaColDiff = 0;
        public HTuple MatchLocaPhiDiff = 0;


        /// <summary>
        /// 行列坐标以及角度的补偿值
        /// </summary>
        public HTuple MatchRowMakeUpValue = 0;
        public HTuple MatchColMakeUpValue = 0;
        public HTuple MatchPhiMakeUpValue = 0;

    }

    public class MatchDiff
    {
        public string InspectItemName = "";
        public double ColumnDiff = 0;
        public double RowDiff = 0;
        public double AngleDiff = 0;
    }

    public class MatchParam
    {
        public double m_CreatAngleStart = -10;
        public double m_CreatAngleExtent = 20;
        public double m_CreatContrastMax = 40;
        public double m_CreatContrastMin = 20;
        public int m_CreatNumLevels = 3;
        public int m_CreatNumLevelsLow = 3;
        public int m_CreatMinContrast = 5;
        public int m_CreatComponents = 30;

        public double m_FindMldScore = 0.5;
        public double m_FindMldAngleStart = -10;
        public double m_FindMldAngleExtent = 20;
        public int m_FindMldNumLevels = 3;
        public int m_FindMldNumLevelsLow = 3;
        public int m_FindMldNum = 1;
        [XmlIgnore]
        public HTuple ModelID;
        [XmlIgnore]
        public const string strModelIDName = "ModelID";
        [XmlIgnore]
        public HObject ModelRegion;
        [XmlIgnore]
        public const string strModelRegionName = "ModelRgion.hobj";
        [XmlIgnore]
        public HObject ModelImage;
        [XmlIgnore]
        public const string strModelImageName = "MatchImage.bmp";

        public int MedianSize = 1;

        /// <summary>
        /// 模板定位坐标的偏差值
        /// </summary>
        public List<MatchDiff> MatchDiffs = new List<MatchDiff>();

        #region 目标模板定位坐标

        public double MatchBaseLocaRow;

        public double MatchBaseLocaCol;

        public double MatchBaseLocaPhi;

        #endregion


        [CategoryAttribute("创建模板信息"), DisplayName("起始角度")]
        public double dCreatAngleStart
        {
            get { return m_CreatAngleStart; }
            set { m_CreatAngleStart = value; }
        }
        [CategoryAttribute("创建模板信息"), DisplayName("终末角度")]
        public double dCreatAngleExtent
        {
            get { return m_CreatAngleExtent; }
            set { m_CreatAngleExtent = value; }
        }
        [CategoryAttribute("创建模板信息"), DisplayName("对比度最大值")]
        public double dCreatContrastMax
        {
            get { return m_CreatContrastMax; }
            set { m_CreatContrastMax = value; }
        }
        [CategoryAttribute("创建模板信息"), DisplayName("对比度最小值")]
        public double dCreatContrastMin
        {
            get { return m_CreatContrastMin; }
            set { m_CreatContrastMin = value; }
        }
        [CategoryAttribute ("创建模板信息"),DisplayName("组件尺寸")]
        public int nCreaetComponent
        {
            get { return m_CreatComponents; }
            set { m_CreatComponents = value; }
        }
        [CategoryAttribute("创建模板信息"), DisplayName("最大金字塔层数")]
        public int dCreatNumLevels
        {
            get { return m_CreatNumLevels; }
            set { m_CreatNumLevels = value; }
        }
        [CategoryAttribute ("创建模板信息"), DisplayName ("最小金字塔层数")]
        public int nCreatNumLevelsLow
        {
            get { return m_CreatNumLevelsLow; }
            set { m_CreatNumLevelsLow = value; }
        }
        [CategoryAttribute ("创建模板信息"), DisplayName ("最小对比度")]
        public int nCreatMinContrast
        {
            get { return m_CreatMinContrast; }
            set { m_CreatMinContrast = value; }
        }

        [CategoryAttribute("寻找模板信息"), DisplayName("模板分数")]
        public double dFindMldScore
        {
            get { return m_FindMldScore; }
            set { m_FindMldScore = value; }
        }

        [CategoryAttribute("寻找模板信息"), DisplayName("起始角度")]
        public double dFindMldAngleStart
        {
            get { return m_FindMldAngleStart; }
            set { m_FindMldAngleStart = value; }
        }

        [CategoryAttribute("寻找模板信息"), DisplayName("终末角度")]
        public double dFindMldAngleExtent
        {
            get { return m_FindMldAngleExtent; }
            set { m_FindMldAngleExtent = value; }
        }

        [CategoryAttribute("寻找模板信息"), DisplayName("金字塔层数")]
        public int dFindMldNumLevels
        {
            get { return m_FindMldNumLevels; }
            set { m_FindMldNumLevels = value; }
        }
        [CategoryAttribute("寻找模板信息"), DisplayName("匹配个数")]
        public int dFindMldNum
        {
            get { return m_FindMldNum; }
            set { m_FindMldNum = value; }
        }
    }

    public class MatchResult
    {

        public List<MatchLocation> matchLocations = new List<MatchLocation>();
        //匹配参考点
        public HTuple MatchLocaRow;
        public HTuple MatchLocaCol;
        public HTuple MatchLocaPhi;


        public HTuple Rows;
        public List<double> DRows = new List<double>();

        public HTuple Columns;
        public List<double> DColumns = new List<double>();

        public HTuple Phis;
        public List<double> DPhis = new List<double>();

        public HTuple Scores;



    }
    public class MatchMeth
    {
        public MatchMeth(string InspectRegionPath)
        {
            try
            {
                matchParamDir = InspectRegionPath;
                if (InitParam())
                {
                    initStatus = InitStatus.初始化完成;
                }
            }
            catch
            {
                initStatus = InitStatus.检测项定位部分初始化异常;
            }
        }
        public MatchMeth(string InspectRegionPath, bool flag)
        {
            try
            {
                matchParamDir = InspectRegionPath;
                InitParam();
            }
            catch
            {

            }

        }
        //加载参数
        private bool InitParam()
        {
            try 
            {
                HOperatorSet.GenEmptyObj (out dealImage);
                XmlSerializer xs = new XmlSerializer (typeof (MatchParam));
                if (!Directory.Exists (matchParamDir))
                {
                    //Directory.CreateDirectory(matchParamDir);
                }
                if (File.Exists (matchParamDir + "\\" + paramFileName))
                {
                    using (Stream stream = new FileStream (matchParamDir + "\\" + paramFileName, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        matchParam = xs.Deserialize (stream) as MatchParam;
                        stream.Close ();
                    }
                }
                else
                {
                    initStatus = InitStatus.检测项定位参数文件不存在;
                    return false;
                }
                if (File.Exists (matchParamDir + "\\" + MatchParam.strModelIDName))
                {
                    HOperatorSet.ReadShapeModel (matchParamDir + "\\" + MatchParam.strModelIDName, out matchParam.ModelID);//加载模板
                }
                else
                {
                    initStatus = InitStatus.检测项定位部分未创建;
                    return false;
                }
                if (File.Exists (matchParamDir + "\\" + MatchParam.strModelRegionName))
                {
                    HOperatorSet.ReadObject (out matchParam.ModelRegion, matchParamDir + "\\" + MatchParam.strModelRegionName);
                }
                if(File.Exists(matchParamDir + "\\" + MatchParam.strModelImageName))
                {
                    HOperatorSet.ReadImage (out matchParam.ModelImage, matchParamDir + "\\" + MatchParam.strModelImageName);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show (ex.ToString ());
                return false;
            }
            
            return true;
        }
        /// <summary>
        /// 保存参数
        /// </summary>
        public void SaveParam()
        {
            try
            {
                if (!Directory.Exists (matchParamDir))
                {
                    Directory.CreateDirectory (matchParamDir);
                }
                XmlSerializer xs = new XmlSerializer (typeof (MatchParam));
                using (Stream stream = new FileStream (matchParamDir + "\\" + paramFileName, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize (stream, this.matchParam);
                    stream.Close ();
                }
                //保存模板ID
                if(matchParam.ModelID != null)
                {
                    HOperatorSet.WriteShapeModel (matchParam.ModelID, matchParamDir + "\\" + MatchParam.strModelIDName);//保存模板
                }
                else
                {
                    if(File.Exists(matchParamDir + "\\" + MatchParam.strModelIDName))
                    {
                        File.Delete(matchParamDir + "\\" + MatchParam.strModelIDName);
                    }
                }
                //保存模板区域
                if(matchParam.ModelRegion != null)
                {
                    if(matchParam.ModelRegion.IsInitialized() == true)
                    {
                        HOperatorSet.WriteObject (matchParam.ModelRegion, matchParamDir + "\\" + MatchParam.strModelRegionName);
                    }
                }
                else
                {
                    //if (File.Exists (matchParamDir + "\\" + MatchParam.strModelRegionName))
                    //{
                    //    File.Delete (matchParamDir + "\\" + MatchParam.strModelRegionName);
                    //}
                }
                if(matchParam.ModelImage != null)
                {
                    if(matchParam.ModelImage.IsInitialized() == true)
                    {
                        HOperatorSet.WriteObject (matchParam.ModelImage, matchParamDir + "\\" + MatchParam.strModelImageName); 
                    }
                }
                else
                {
                    //if (File.Exists (matchParamDir + "\\" + MatchParam.strModelImageName))
                    //{
                    //    File.Delete (matchParamDir + "\\" + MatchParam.strModelImageName);
                    //}  
                }
            }
            catch (FileNotFoundException)
            {
                
            }
        }
        /// <summary>
        /// 只进行匹配功能
        /// </summary>
        /// <param name="img"></param>
        /// <param name="outlineRegion"></param>
        /// <param name="InspectName"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartMatchOnly(HObject img, ref MatchResult matchResult, double AngleStartRad = 0, double AngleExtentRad = 0)
        {
            HTuple ID;
            try
            {
                dealImage = img.Clone();

                if (AngleStartRad == 0)
                {
                    AngleStartRad = matchParam.dFindMldAngleStart;
                }
                if (AngleExtentRad == 0)
                {
                    AngleExtentRad = matchParam.dFindMldAngleExtent;
                }
                HOperatorSet.FindShapeModels(dealImage, matchParam.ModelID, AngleStartRad, AngleExtentRad, matchParam.m_FindMldScore, matchParam.m_FindMldNum, 0, "least_squares", matchParam.m_FindMldNumLevels, 0.9,
             out matchResult.Rows, out matchResult.Columns, out matchResult.Phis, out matchResult.Scores, out ID);
                dealImage.Dispose();
                HOperatorSet.GenEmptyObj(out dealImage);
                if (matchResult.Rows.Length > 0)
                {
                    //模板在图像左上角的坐标,,先确认好每个检测项的模板原点坐标
                    foreach (var item in matchParam.MatchDiffs)
                    {
                        MatchLocation matchLocation = new MatchLocation();

                        matchLocation.InspectItemName = item.InspectItemName;
                        matchLocation.MatchLocaRow = matchParam.MatchBaseLocaRow + item.RowDiff;
                        matchLocation.MatchLocaCol = matchParam.MatchBaseLocaCol + item.ColumnDiff;
                        matchLocation.MatchLocaPhi = matchParam.MatchBaseLocaPhi + item.AngleDiff;
                        matchLocation.MatchLocaRowDiff = item.RowDiff;
                        matchLocation.MatchLocaColDiff = item.ColumnDiff;
                        matchLocation.MatchLocaPhiDiff = item.AngleDiff;
                        
                        matchResult.matchLocations.Add(matchLocation);
                    }

                        return InspectRunStatus.检测正常;
                }
                else
                {
                    return InspectRunStatus.匹配数目为空;
                }

            }
            catch (Exception)
            {
                return InspectRunStatus.匹配异常;
                //throw;
            }


        }

        public void MedianImg(ref HObject dealImg)
        {
            //中值滤波确保轮廓对比度下降不明显，特别是暗场照明
            HOperatorSet.MedianImage(dealImg, out dealImg, "square", matchParam.MedianSize, "continued");
        }
        public void BinaryThresholdImg(ref HObject dealImg)
        {
            HObject binaryDarkRegion;
            HOperatorSet.GenEmptyObj(out binaryDarkRegion);
            HTuple thresValue;

            HOperatorSet.BinaryThreshold(dealImg, out binaryDarkRegion, "smooth_histo", "dark", out thresValue);
            HOperatorSet.Connection(binaryDarkRegion, out binaryDarkRegion);
            HOperatorSet.OpeningRectangle1(binaryDarkRegion, out binaryDarkRegion, 40, 40);
            HOperatorSet.Union1(binaryDarkRegion, out binaryDarkRegion);
            HOperatorSet.PaintRegion(binaryDarkRegion, dealImg, out dealImg, 0, "fill");
            HOperatorSet.Complement(binaryDarkRegion, out binaryDarkRegion);
            HOperatorSet.PaintRegion(binaryDarkRegion, dealImg, out dealImg, 255, "fill");
            binaryDarkRegion.Dispose();
        }

        /// <summary>
        /// 获取初始化状态
        /// </summary>
        /// <returns></returns>
        public InitStatus GetInitStatus()
        {
            return initStatus;
        }
        /// <summary>
        /// 匹配参数文件路径
        /// </summary>
        public string matchParamDir = null;

        /// <summary>
        /// 匹配参数文件名称
        /// </summary>
        public string paramFileName = "MatchParam.xml";

        /// <summary>
        /// 匹配参数
        /// </summary>
        public MatchParam matchParam = new MatchParam();


        private InitStatus initStatus;

        
        #region 过渡变量
        HObject dealImage;
        #endregion


    }
}
