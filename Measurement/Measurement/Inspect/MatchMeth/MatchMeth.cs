using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using HalconDotNet;
using System.IO;
using System.ComponentModel;
using System.Diagnostics;

namespace Measurement
{

    public enum SortType
    {
        SortByRow,
        SortByCol
    }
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

        #region 检测参数
        public double AngleStartRad = -3;
        public double AngleExtentRad = 6;
        public double ScoreThd = 0.5;
        public int NumMatches = 1;
        public double MaxOverlap = 0;
        public int NumLevels = 3;
        public int NumLevelMax = 3;
        public double Greedneiss = 0.9;
        public string Subpixel = "least_squares";


        [XmlIgnore]
        public HTuple ModelID = new HTuple();
        [XmlIgnore]
        public HTuple h_AngleStartRad = -5;
        [XmlIgnore]
        public HTuple h_AngleExtentRad = 10;
        [XmlIgnore]
        public HTuple h_ScoreThd = 0.5;
        [XmlIgnore]
        public HTuple h_NumMatches = 0;
        [XmlIgnore]
        public HTuple h_MaxOverlap = 0;
        [XmlIgnore]
        public HTuple h_NumLevels = 3;
        [XmlIgnore]
        public HTuple h_Greedneiss = 0.9;
        [XmlIgnore]
        public HTuple h_Subpixel = "least_squares";
        [XmlIgnore]
        public HObject SearchRegion = new HObject();
        #endregion

        #region 创建匹配模板参数
        public int CreateNumLevel = 4;
        public double CreateAngleStart = -5;
        public double CreateAngleExtent = 10;
        public double CreateAngleSteps = 0.0175;
        public double CreateMinSize = 5;
        public int CreateContrastMin = 5;
        public int CreateContrastMax = 80;
        public int CreateMinContrast = 5;
        public string CreatePolarity = "use_polarity";
        public string Create0ptimization = "auto";


        #endregion

        public bool UseMedian = false;
        public int MedianSize = 1;

        /// <summary>
        /// 二进制二值化
        /// </summary>
        public bool UseBinaryThreshold = false;

        /// <summary>
        /// 使用黑白图像定位
        /// </summary>
        public bool UseGrayImage = false;

        public bool UseSearchRegion { get; set; } = false;

        public double WidthRedundancy;
        public double HeightRedundancy;

        /// <summary>
        /// 模板定位坐标的偏差值
        /// </summary>
        public List<MatchDiff> MatchDiffs = new List<MatchDiff>();

        #region 目标模板定位坐标

        public double MatchBaseLocaRow;

        public double MatchBaseLocaCol;

        public double MatchBaseLocaPhi;

        /// <summary>
        /// 模板中心距离图像中心的位置R
        /// </summary>
        public double MatchBaseLocaRowDiffToCenter;
        /// <summary>
        /// 模板中心距离图像中心的位置C
        /// </summary>
        public double MatchBaseLocaColDiffToCenter;
        /// <summary>
        /// 模板中心距离图像中心的位置P
        /// </summary>
        public double MatchBaseLocaPhiDiffToCenter;

        #endregion

        #region 排序参数
        public int SortType;
        public double RowDistance;
        public double RowMaxDistance;
        public double ColDistance;
        public double ColMaxDistance;
        #endregion




        //原参数
        public double m_CreatAngleStart = -5;
        public double m_CreatAngleExtent = 10;
        public double m_CreatContrastMax = 40;
        public double m_CreatContrastMin = 20;
        public int m_CreatNumLevels = 3;
        public int m_CreatNumLevelsLow = 3;
        public int m_CreatMinContrast = 5;
        public int m_CreatComponents = 30;

        public double m_FindMldScore = 0.5;
        public double m_FindMldAngleStart = -3;
        public double m_FindMldAngleExtent = 6;
        public int m_FindMldNumLevels = 3;
        public int m_FindMldNumLevelsLow = 3;
        public int m_FindMldNum = 1;
        //[XmlIgnore]
        //public HTuple ModelID;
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

        //public int MedianSize = 1;

        /// <summary>
        /// 模板定位坐标的偏差值
        /// </summary>
        //public List<MatchDiff> MatchDiffs = new List<MatchDiff>();

        #region 目标模板定位坐标

        //public double MatchBaseLocaRow;

        //public double MatchBaseLocaCol;

        //public double MatchBaseLocaPhi;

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
   


        public HTuple Rows;
        public List<double> DRows = new List<double>();

        public HTuple Columns;
        public List<double> DColumns = new List<double>();

        public HTuple Phis;
        public List<double> DPhis = new List<double>();

        public HTuple Scores;

        public List<string> StageTime = new List<string>();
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
                    this.matchParam.h_AngleExtentRad.Dispose();
                    this.matchParam.h_AngleExtentRad = new HTuple(matchParam.AngleExtentRad).TupleRad();

                    this.matchParam.h_AngleStartRad.Dispose();
                    this.matchParam.h_AngleStartRad = new HTuple(matchParam.AngleStartRad).TupleRad();

                    this.matchParam.h_Greedneiss.Dispose();
                    this.matchParam.h_Greedneiss = new HTuple(matchParam.Greedneiss);

                    this.matchParam.h_MaxOverlap.Dispose();
                    this.matchParam.h_MaxOverlap = new HTuple(matchParam.MaxOverlap);

                    this.matchParam.h_NumLevels.Dispose();
                    this.matchParam.h_NumLevels = new HTuple(matchParam.NumLevels).TupleConcat(new HTuple(matchParam.NumLevelMax));

                    this.matchParam.h_NumMatches.Dispose();
                    this.matchParam.h_NumMatches = new HTuple(matchParam.NumMatches);

                    this.matchParam.h_ScoreThd.Dispose();
                    this.matchParam.h_ScoreThd = new HTuple(matchParam.ScoreThd);

                    this.matchParam.h_Subpixel.Dispose();
                    this.matchParam.h_Subpixel = new HTuple(matchParam.Subpixel);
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
              
                if (File.Exists(matchParamDir + "\\" + MatchParam.strModelImageName))
                {
                    HOperatorSet.ReadImage (out matchParam.ModelImage, matchParamDir + "\\" + MatchParam.strModelImageName);
                }

                if (File.Exists(matchParamDir + "\\SearchRegion.hobj"))
                {
                    HOperatorSet.ReadObject(out matchParam.SearchRegion, matchParamDir + "\\SearchRegion.hobj");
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
                
                XmlSerializer xs = new XmlSerializer(typeof(MatchParam));
                this.matchParam.h_AngleExtentRad = new HTuple(matchParam.AngleExtentRad).TupleRad();
                this.matchParam.h_AngleStartRad = new HTuple(matchParam.AngleStartRad).TupleRad();
                this.matchParam.h_Greedneiss = new HTuple(matchParam.Greedneiss);
                this.matchParam.h_MaxOverlap = new HTuple(matchParam.MaxOverlap);
                this.matchParam.h_NumLevels = new HTuple(matchParam.NumLevels).TupleConcat(new HTuple(matchParam.NumLevelMax));
                this.matchParam.h_NumMatches = new HTuple(matchParam.NumMatches);
                this.matchParam.h_ScoreThd = new HTuple(matchParam.ScoreThd);
                this.matchParam.h_Subpixel = new HTuple(matchParam.Subpixel);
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
        public InspectRunStatus StartMatchOnly(HObject img, ref MatchResult matchResult, double AngleStartRad = 0, double AngleExtentRad = 0, double numMatches = 0, double score = 0)
        {
            try
            {
                #region 预处理
                HObject dealImage;
                HOperatorSet.GenEmptyObj(out dealImage);
                if (matchParam.UseMedian || matchParam.UseBinaryThreshold || matchParam.UseGrayImage|| matchParam.UseSearchRegion)
                {
                    if (matchParam.UseMedian)
                    {
                        SW_time.Start();
                        //中值滤波确保轮廓对比度下降不明显，特别是暗场照明
                        HObject imgTemp;
                        HOperatorSet.MedianImage(img, out imgTemp, "square", matchParam.MedianSize, "continued");
                        dealImage.Dispose();
                        dealImage = imgTemp;
                        matchResult.StageTime.Add("中值处理:" + SW_time.ElapsedMilliseconds);
                    }
                    else if (matchParam.UseBinaryThreshold)
                    {
                        SW_time.Start();
                        HObject binaryDarkRegion = new HObject();
                        HOperatorSet.GenEmptyObj(out binaryDarkRegion);
                        HObject tranRegion = new HObject();
                        HOperatorSet.GenEmptyObj(out tranRegion);
                        HObject tranImg = new HObject();
                        HOperatorSet.GenEmptyObj(out tranImg);
                        HTuple thresValue = new HTuple();

                        binaryDarkRegion.Dispose(); thresValue.Dispose();
                        HOperatorSet.BinaryThreshold(img, out binaryDarkRegion, "smooth_histo", "dark", out thresValue);
                        tranRegion.Dispose();
                        HOperatorSet.Connection(binaryDarkRegion, out tranRegion);
                        binaryDarkRegion.Dispose();
                        HOperatorSet.OpeningRectangle1(tranRegion, out binaryDarkRegion, 40, 40);
                        tranRegion.Dispose();
                        HOperatorSet.Union1(binaryDarkRegion, out tranRegion);
                        tranImg.Dispose();
                        HOperatorSet.PaintRegion(tranRegion, img, out tranImg, 0, "fill");

                        binaryDarkRegion.Dispose();
                        HOperatorSet.Complement(tranRegion, out binaryDarkRegion);
                        dealImage.Dispose();
                        HOperatorSet.PaintRegion(binaryDarkRegion, tranImg, out dealImage, 255, "fill");

                        binaryDarkRegion.Dispose();
                        tranImg.Dispose();
                        tranRegion.Dispose();

                        thresValue.Dispose();
                        matchResult.StageTime.Add("二值化预处理:" + SW_time.ElapsedMilliseconds);

                    }
                    else if (matchParam.UseGrayImage)
                    {
                        dealImage.Dispose();
                        HOperatorSet.Rgb1ToGray(img, out dealImage);
                    }
                    else if (matchParam.UseSearchRegion)
                    {
                        dealImage.Dispose();
                        HOperatorSet.ReduceDomain(img, matchParam.SearchRegion, out dealImage);
                    }
                }
                else
                {
                    dealImage.Dispose();
                    dealImage = img;
                }
                #endregion
                if (AngleStartRad == 0)
                {
                    AngleStartRad = matchParam.AngleStartRad;
                }
                if (AngleExtentRad == 0)
                {
                    AngleExtentRad = matchParam.AngleExtentRad;
                }
                if (numMatches == 0)
                {
                    numMatches = matchParam.NumMatches;
                }
                if (score == 0)
                {
                    score = matchParam.h_ScoreThd;
                }
                HOperatorSet.FindShapeModel(dealImage, matchParam.ModelID, AngleStartRad, AngleExtentRad, score, numMatches, matchParam.h_MaxOverlap, matchParam.Subpixel, 
                        matchParam.h_NumLevels, matchParam.h_Greedneiss,out matchResult.Rows, out matchResult.Columns, out matchResult.Phis, out matchResult.Scores);
                
                if (matchParam.UseMedian || matchParam.UseBinaryThreshold || matchParam.UseGrayImage||matchParam.UseSearchRegion)
                {
                    dealImage.Dispose();
                }
                matchResult.MatchBaseLocaRowDiffToCenter = matchParam.MatchBaseLocaRowDiffToCenter;
                matchResult.MatchBaseLocaColDiffToCenter = matchParam.MatchBaseLocaColDiffToCenter;
                if (matchResult.Rows.Length > 0)
                {
                    if (matchResult.Rows.Length < matchParam.m_FindMldNum)
                    {
                        for (int i = 0; i < matchParam.m_FindMldNum - matchResult.Rows.Length; i++)
                        {
                            matchResult.Rows.Append(-1000);
                            matchResult.Columns.Append(-1000);
                            matchResult.Phis.Append(0);
                            matchResult.Scores.Append(0);
                        }
                    }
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
                    int num = matchParam.m_FindMldNum == 0 ? 1 : matchParam.m_FindMldNum;
                    for (int i = 0; i < num; i++)
                    {
                        matchResult.Rows.Append(-1000);
                        matchResult.Columns.Append(-1000);
                        matchResult.Phis.Append(0);
                        matchResult.Scores.Append(0);
                    }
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
                    return InspectRunStatus.匹配数目为空;
                }

            }
            catch (Exception ex)
            {
                return InspectRunStatus.匹配异常;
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

        public Stopwatch SW_time = new Stopwatch();

        private InitStatus initStatus;

        
        #region 过渡变量
        HObject dealImage;
        #endregion
        public void DisposeData()
        {
            try
            {
                if (dealImage != null)
                    dealImage.Dispose();
                if (matchParam.ModelRegion != null)
                    matchParam.ModelRegion.Dispose();
                if (matchParam.ModelImage != null)
                    matchParam.ModelImage.Dispose();
                if (matchParam.ModelID != null)
                    HOperatorSet.ClearShapeModel(matchParam.ModelID);
                matchParam.ModelID.Dispose();

                if (matchParam.SearchRegion!=null)
                {
                    matchParam.SearchRegion.Dispose();
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}
