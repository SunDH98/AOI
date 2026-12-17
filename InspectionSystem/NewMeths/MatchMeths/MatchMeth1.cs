using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using CameraFactory;
using HalconDotNet;

namespace InspectionSystem.MatchMeths
{
    public enum SortType
    {
        SortByRow,
        SortByCol
    }

    public class MatchDiff
    {
        public string InspectItemName = "";
        public double ColumnDiff = 0;
        public double RowDiff = 0;
        public double AngleDiff = 0;
    }

    /// <summary>
    /// 每个检测项的模板原点，因各个项不同
    /// </summary>
    public class MatchLocation
    {
        public MatchLocation()
        {
            MatchLocaRow = new HTuple(0);
            MatchLocaCol = new HTuple(0);
            MatchLocaPhi = new HTuple(0);

            MatchLocaRowDiff = new HTuple(0);
            MatchLocaColDiff = new HTuple(0);
            MatchLocaPhiDiff = new HTuple(0);

            MatchRowMakeUpValue = new HTuple(0);
            MatchColMakeUpValue = new HTuple(0);
            MatchPhiMakeUpValue = new HTuple(0);
        }
        public bool MainLocation = false;
        public string InspectItemName = "";

        /// <summary>
        /// 已计算过偏移值得模板中心坐标
        /// </summary>
        public HTuple MatchLocaRow;
        public HTuple MatchLocaCol;
        public HTuple MatchLocaPhi;


        /// <summary>
        /// 保存位置校正的行列角度偏差值
        /// </summary>
        public HTuple MatchLocaRowDiff;
        public HTuple MatchLocaColDiff;
        public HTuple MatchLocaPhiDiff;


        /// <summary>
        /// 行列坐标以及角度的补偿值
        /// </summary>
        public HTuple MatchRowMakeUpValue;
        public HTuple MatchColMakeUpValue;
        public HTuple MatchPhiMakeUpValue;

        public void Dispose()
        {
            MatchLocaRow.Dispose();
            MatchLocaCol.Dispose();
            MatchLocaPhi.Dispose();

            MatchLocaRowDiff.Dispose();
            MatchLocaColDiff.Dispose();
            MatchLocaPhiDiff.Dispose();

            MatchRowMakeUpValue.Dispose();
            MatchColMakeUpValue.Dispose();
            MatchPhiMakeUpValue.Dispose();
        }

    }

    
    public class MatchParam
    {
        #region 检测参数

        public int ImageType = 0;

        public double AngleStartRad = -5;
        public double AngleExtentRad = 10;
        public double ScoreThd = 0.5;
        public int NumMatches = 3000;
        public double MaxOverlap = 1;
        public int NumLevels = 3;
        public int NumLevelMax = 3;
        public double Greedneiss = 0.9;
        public string Subpixel = "least_squares";


        [XmlIgnore]
        public HTuple ModelID = new HTuple();
        [XmlIgnore]
        public HTuple h_AngleStartRad = -10;
        [XmlIgnore]
        public HTuple h_AngleExtentRad = 20;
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
        #endregion

        public double ScoreFilterValue = 0.5;
        public bool UseScoreFilter = false;

        #region 创建匹配模板参数
        public int CreateNumLevel = 4;
        public double CreateAngleStart = -10;
        public double CreateAngleExtent = 20;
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
        public bool UseGrayImage= false;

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

        ///// <summary>
        ///// 模板中心距离图像中心的位置R
        ///// </summary>
        //public double MatchBaseLocaRowDiffToCenter;
        ///// <summary>
        ///// 模板中心距离图像中心的位置C
        ///// </summary>
        //public double MatchBaseLocaColDiffToCenter;
        ///// <summary>
        ///// 模板中心距离图像中心的位置P
        ///// </summary>
        //public double MatchBaseLocaPhiDiffToCenter;

        #endregion

        #region 排序参数
        public int SortType;
        public double RowDistance;
        public double RowMaxDistance;
        public double ColDistance;
        public double ColMaxDistance;
        #endregion
    }

    /// <summary>
    /// 匹配结果
    /// </summary>
    public class MatchResult
    {
        public List<MatchLocation> matchLocations=new List<MatchLocation>();

        public HTuple Rows=new HTuple();
        public List<double> DRows=new List<double>();

        public HTuple Columns=new HTuple();
        public List<double> DColumns=new List<double>();

        public HTuple Phis=new HTuple();
        public List<double> DPhis=new List<double>();

        public HTuple Scores=new HTuple();
        public List<double> DScores = new List<double>();

        //排完序之后总共有几行几列
        public HTuple SortedRowNum=new HTuple();
        public HTuple SortedColumnNum=new HTuple();

        //排完序之后每行有几个，每列有几个
        public List<int> AlignedObjNuminRow = new List<int>();
        public List<int> AlignedObjNuminCol = new List<int>();

        public List<string> StageTime = new List<string>();

        ///// <summary>
        ///// 模板中心距离图像中心的位置R
        ///// </summary>
        //public double MatchBaseLocaRowDiffToCenter;
        ///// <summary>
        ///// 模板中心距离图像中心的位置C
        ///// </summary>
        //public double MatchBaseLocaColDiffToCenter;
        ///// <summary>
        ///// 模板中心距离图像中心的位置P
        ///// </summary>
        //public double MatchBaseLocaPhiDiffToCenter;
        /// <summary>
        /// 图像偏移数据,用于存定位补偿的相关信息
        /// </summary>
        public List<ImageOffset> ImageOffsets = new List<ImageOffset>();
     

        public void DisposeData()
        {
            Rows.Dispose();
            Columns.Dispose();
            Phis.Dispose();
            Scores.Dispose();
            SortedRowNum.Dispose();
            SortedColumnNum.Dispose();

            foreach (ImageOffset item in ImageOffsets)
            {
                item.DisposeData();
            }
            ImageOffsets.Clear();
            ImageOffsets = null;
            foreach (MatchLocation item in matchLocations)
            {
                item.Dispose();
            }
            matchLocations.Clear();
            matchLocations = null;

            DRows.Clear();
            DRows = null;

            DColumns.Clear();
            DColumns = null;

            DPhis.Clear();
            DPhis = null;

            DScores.Clear();
            DScores = null;

            AlignedObjNuminRow.Clear();
            AlignedObjNuminRow = null;

            AlignedObjNuminCol.Clear();
            AlignedObjNuminCol = null;

            StageTime.Clear();
            StageTime = null;
        }
    }
    public class ImageOffset
    {
        public ImageOffset(string name)
        {
            Name = name;
        }
        public string Name = "";

        //用于定位补偿晶粒位置
        public List<double> OffsetCryRows = new List<double>();
        public List<double> OffsetCryColumns = new List<double>();
        public List<double> OffsetCryPhis = new List<double>();

        //在当前光的定位到的晶粒数据
        public List<double> MatchOffsetCryRows = new List<double>();
        public List<double> MatchOffsetCryColumns = new List<double>();
        public List<double> MatchOffsetCryPhis = new List<double>();

        /// <summary>
        /// 跟主定位模板之间的中心差
        /// </summary>
        public double BaseModelCenterOffsetRow = 0;
        public double BaseModelCenterOffsetCol = 0;

        //补偿的值
        public double OffsetRowValue = 0;
        public double OffsetColValue = 0;

        //迭代数目
        public int IteraNum = 0;

        public void DisposeData()
        {
       
        }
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
        public MatchMeth(string InspectRegionPath,bool flag)
        {
            try
            {
                matchParamDir = InspectRegionPath;
                //HOperatorSet.SetSystem("border_shape_models", "true");
                InitParam();
            }
            catch
            {
              
            }

        }
        /// <summary>
        /// 匹配参数文件路径
        /// </summary>
        public string matchParamDir;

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

        [XmlIgnore]
        InspectRunStatus status;



        #region 公共方法
        /// <summary>
        /// 彩图转三通道，灰度图
        /// </summary>
        /// <param name="rgbImg">彩色图</param>
        /// <param name="imgRed"></param>
        /// <param name="imgGreen"></param>
        /// <param name="imgBlue"></param>
        /// <param name="imgGray"></param>
        public void RgbToGray(HObject rgbImg, out HObject imgRed, out HObject imgGreen, out HObject imgBlue, out HObject imgGray)
        {
            HOperatorSet.GenEmptyObj(out imgRed);
            HOperatorSet.GenEmptyObj(out imgGreen);
            HOperatorSet.GenEmptyObj(out imgBlue);
            HOperatorSet.GenEmptyObj(out imgGray);

            imgRed.Dispose(); imgGreen.Dispose(); imgBlue.Dispose();
            HOperatorSet.Decompose3(rgbImg, out imgRed, out imgGreen, out imgBlue);
            imgGray.Dispose();
            HOperatorSet.Rgb1ToGray(rgbImg, out imgGray);
        }
        public bool ShowMatchArea(HObject img, HObject outlineRegion,string inspectName,out HObject area)
        {
            HTuple areaUp, areaDown, areaLeft, areaRight = new HTuple();
            HTuple hv_ImgWidth, hv_ImgHeight = new HTuple();
            HTuple hv_Width, hv_Height = new HTuple();
            area = new HObject();
            MatchDiff matchDiff = new MatchDiff();
            foreach (var item in matchParam.MatchDiffs)
            {
                if (item.InspectItemName == inspectName)
                {
                    matchDiff = item;
                }
            }
            HOperatorSet.GetImageSize(img, out hv_ImgWidth, out hv_ImgHeight);
            HOperatorSet.RegionFeatures(outlineRegion, "width", out hv_Width);
            HOperatorSet.RegionFeatures(outlineRegion, "height", out hv_Height);

            //求出上界限
            areaUp =  matchParam.HeightRedundancy;
            //求出下界限

            areaDown = hv_ImgHeight - matchParam.HeightRedundancy;
            //求出左界限

            areaLeft = matchParam.WidthRedundancy;
            //求出右界限

            areaRight = hv_ImgWidth - matchParam.WidthRedundancy;
            area.Dispose();
            HOperatorSet.GenRectangle1(out area, areaUp, areaLeft, areaDown, areaRight);

            areaUp.Dispose();
            areaDown.Dispose();
            areaLeft.Dispose();
            areaRight.Dispose();
            hv_ImgWidth.Dispose();
            hv_ImgHeight.Dispose();
            hv_Width.Dispose();
            hv_Height.Dispose();
            return true;
        }
        /// <summary>
        /// 匹配
        /// </summary>
        /// <param name="img"></param>
        /// <param name="outlineRegion"></param>
        /// <param name="InspectName"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartMatch(HObject img, HObject outlineRegion, string InspectName, ref MatchResult matchResult)
        {
            HTuple AlignedObjinEachRow = new HTuple();
            HTuple AlignedObjInEachCol = new HTuple();
            HTuple channelNum = new HTuple(); 
            try
            {
                HObject dealImage;
                #region 预处理
                HOperatorSet.GenEmptyObj(out dealImage);
                if (matchParam.UseMedian|| matchParam.UseBinaryThreshold||matchParam.UseGrayImage)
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
                        HOperatorSet.Rgb1ToGray(img,out dealImage);
                    }
                }
                else
                {
                    dealImage.Dispose();
                    dealImage = img;
                }
                channelNum.Dispose();
                HOperatorSet.CountChannels(dealImage, out channelNum);
                SW_time.Restart();
                matchResult.Rows.Dispose(); matchResult.Columns.Dispose(); matchResult.Phis.Dispose(); matchResult.Scores.Dispose();
                if (channelNum>=3)
                {
                    if (matchParam.ImageType== (int)ImageType.原图)
                    {
                        HOperatorSet.FindShapeModel(dealImage, matchParam.ModelID, matchParam.h_AngleStartRad, matchParam.h_AngleExtentRad, matchParam.h_ScoreThd, matchParam.h_NumMatches, matchParam.h_MaxOverlap, matchParam.h_Subpixel, matchParam.h_NumLevels, matchParam.h_Greedneiss, out matchResult.Rows, out matchResult.Columns, out matchResult.Phis, out matchResult.Scores);
                    }
                    else if(matchParam.ImageType == (int)ImageType.黑白)
                    {
                        HObject tran;
                        HOperatorSet.Rgb1ToGray(dealImage, out tran);
                        HOperatorSet.FindShapeModel(tran, matchParam.ModelID, matchParam.h_AngleStartRad, matchParam.h_AngleExtentRad, matchParam.h_ScoreThd, matchParam.h_NumMatches, matchParam.h_MaxOverlap, matchParam.h_Subpixel, matchParam.h_NumLevels, matchParam.h_Greedneiss, out matchResult.Rows, out matchResult.Columns, out matchResult.Phis, out matchResult.Scores);
                        tran.Dispose();
                    }
                    else
                    {
                        HObject imgRed, imgGreen, imgBlue;
                        HOperatorSet.Decompose3(dealImage, out imgRed, out imgGreen, out imgBlue);
                        switch (matchParam.ImageType)
                        {
                            case (int)ImageType.红:
                                HOperatorSet.FindShapeModel(imgRed, matchParam.ModelID, matchParam.h_AngleStartRad, matchParam.h_AngleExtentRad, matchParam.h_ScoreThd, matchParam.h_NumMatches, matchParam.h_MaxOverlap, matchParam.h_Subpixel, matchParam.h_NumLevels, matchParam.h_Greedneiss, out matchResult.Rows, out matchResult.Columns, out matchResult.Phis, out matchResult.Scores);
                                break;
                            case (int)ImageType.绿:
                                HOperatorSet.FindShapeModel(imgGreen, matchParam.ModelID, matchParam.h_AngleStartRad, matchParam.h_AngleExtentRad, matchParam.h_ScoreThd, matchParam.h_NumMatches, matchParam.h_MaxOverlap, matchParam.h_Subpixel, matchParam.h_NumLevels, matchParam.h_Greedneiss, out matchResult.Rows, out matchResult.Columns, out matchResult.Phis, out matchResult.Scores);
                                break;
                            case (int)ImageType.蓝:
                                HOperatorSet.FindShapeModel(imgBlue, matchParam.ModelID, matchParam.h_AngleStartRad, matchParam.h_AngleExtentRad, matchParam.h_ScoreThd, matchParam.h_NumMatches, matchParam.h_MaxOverlap, matchParam.h_Subpixel, matchParam.h_NumLevels, matchParam.h_Greedneiss, out matchResult.Rows, out matchResult.Columns, out matchResult.Phis, out matchResult.Scores);
                                break;
                        }
                        imgRed.Dispose();
                        imgGreen.Dispose();
                        imgBlue.Dispose();
                    }
                }
                else
                {
                    HOperatorSet.FindShapeModel(dealImage, matchParam.ModelID, matchParam.h_AngleStartRad, matchParam.h_AngleExtentRad, matchParam.h_ScoreThd, matchParam.h_NumMatches, matchParam.h_MaxOverlap, matchParam.h_Subpixel, matchParam.h_NumLevels, matchParam.h_Greedneiss, out matchResult.Rows, out matchResult.Columns, out matchResult.Phis, out matchResult.Scores);
                }
                matchResult.StageTime.Add("净匹配:" + SW_time.ElapsedMilliseconds);
                #endregion
                if (matchParam.UseMedian || matchParam.UseBinaryThreshold||matchParam.UseGrayImage)
                {
                    dealImage.Dispose();
                }
                if (matchResult.Rows.Length > 0)
                {
                    if (matchParam.UseScoreFilter)
                    {
                        HTuple hTupleConst;
                        HOperatorSet.TupleGenConst(matchResult.Rows.Length, matchParam.ScoreFilterValue, out hTupleConst);
                        HTuple greatTuple;
                        HOperatorSet.TupleGreaterElem(matchResult.Scores, hTupleConst, out greatTuple);

                        HTuple rowSelect;
                        HOperatorSet.TupleSelectMask(matchResult.Rows, greatTuple, out rowSelect);
                        matchResult.Rows.Dispose();
                        matchResult.Rows = rowSelect;

                        HTuple colSelect;
                        HOperatorSet.TupleSelectMask(matchResult.Columns, greatTuple, out colSelect);
                        matchResult.Columns.Dispose();
                        matchResult.Columns = colSelect;

                        HTuple phiSelect;
                        HOperatorSet.TupleSelectMask(matchResult.Phis, greatTuple, out phiSelect);
                        matchResult.Phis.Dispose();
                        matchResult.Phis = phiSelect;

                        HTuple scoreSelect;
                        HOperatorSet.TupleSelectMask(matchResult.Scores, greatTuple, out scoreSelect);
                        matchResult.Scores.Dispose();
                        matchResult.Scores = scoreSelect;

                        hTupleConst.Dispose();
                        greatTuple.Dispose();
                    }

                    status = SelectCoordination(img, ref matchResult, outlineRegion, InspectName);
                    if (status == InspectRunStatus.检测正常)
                    {
                        AlignedObjinEachRow.Dispose(); AlignedObjInEachCol.Dispose();
                        status = Sort_Shape_Coordination(ref matchResult, out AlignedObjinEachRow, out AlignedObjInEachCol);
                        if (status == InspectRunStatus.检测正常)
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

                                if (item.InspectItemName == InspectName)
                                {
                                    matchLocation.MainLocation = true;
                                }
                                else
                                {
                                    matchLocation.MainLocation = false;
                                }
                                matchResult.matchLocations.Add(matchLocation);
                                //matchResult.MatchBaseLocaRowDiffToCenter = matchParam.MatchBaseLocaRowDiffToCenter;
                                //matchResult.MatchBaseLocaColDiffToCenter = matchParam.MatchBaseLocaColDiffToCenter;

                            }
                            SW_time.Stop();
                            return InspectRunStatus.检测正常;
                        }
                        else
                        {
                            return status;
                        }
                    }
                    else
                    {
                        return status;
                    }
                }
                else
                {
                    return InspectRunStatus.匹配数目为空;
                }
            }
            catch 
            {
                matchResult = new MatchResult();
                return InspectRunStatus.匹配异常;
            }
            finally
            {
                AlignedObjinEachRow.Dispose();
                AlignedObjInEachCol.Dispose();
                channelNum.Dispose();
            }
        }

        /// <summary>
        /// 匹配
        /// </summary>
        /// <param name="img"></param>
        /// <param name="outlineRegion"></param>
        /// <param name="InspectName"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public InspectRunStatus StartMatch(HObject img, HObject outlineRegion, string InspectName,out HObject dealImage, ref MatchResult matchResult)
        {
            HTuple AlignedObjinEachRow, AlignedObjInEachCol, ID;
            try
            {
                #region 预处理
                HOperatorSet.GenEmptyObj(out dealImage);
                dealImage = img.Clone();

                if (matchParam.UseMedian)
                {
                    //中值滤波确保轮廓对比度下降不明显，特别是暗场照明
                    MedianImg(ref dealImage);
                }

                if (matchParam.UseBinaryThreshold)
                {
                    BinaryThresholdImg(ref dealImage);
                }
                #endregion
             
                HOperatorSet.FindShapeModels(dealImage, matchParam.ModelID, matchParam.AngleStartRad, matchParam.AngleExtentRad, matchParam.ScoreThd, matchParam.NumMatches, matchParam.MaxOverlap, "least_squares", matchParam.NumLevels, 0.9,
             out matchResult.Rows, out matchResult.Columns, out matchResult.Phis, out matchResult.Scores, out ID);
                
                dealImage.Dispose();
                
                if (matchResult.Rows.Length > 0)
                {
                    status = SelectCoordination(img, ref matchResult, outlineRegion, InspectName);
                    if (status == InspectRunStatus.检测正常)
                    {
                        status = Sort_Shape_Coordination(ref matchResult, out AlignedObjinEachRow, out AlignedObjInEachCol);
                        if (status == InspectRunStatus.检测正常)
                        {
                            //模板在图像左上角的坐标,,先确认好每个检测项的模板原点坐标
                            foreach (var item in matchParam.MatchDiffs)
                            {
                                MatchLocation matchLocation = new MatchLocation();
                                matchLocation.InspectItemName = item.InspectItemName;
                                matchLocation.MatchLocaRow = matchParam.MatchBaseLocaRow + item.RowDiff;
                                matchLocation.MatchLocaCol = matchParam.MatchBaseLocaCol + item.ColumnDiff;
                                matchLocation.MatchLocaPhi = matchParam.MatchBaseLocaPhi + item.AngleDiff;

                                matchResult.matchLocations.Add(matchLocation);

                            }
                            return InspectRunStatus.检测正常;
                        }
                        else
                        {
                            return status;
                        }
                    }
                    else
                    {
                        return status;
                    }
                }
                else
                {
                    return InspectRunStatus.匹配数目为空;
                }
            }
            catch (Exception)
            {

                throw;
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
        public InspectRunStatus StartMatchOnly(HObject img, ref MatchResult matchResult, double AngleStartRad = 0, double AngleExtentRad = 0, double numMatches = 0,double score=0)
        {
            try
            {
                #region 预处理
                HObject dealImage;
                HOperatorSet.GenEmptyObj(out dealImage);
                if (matchParam.UseMedian || matchParam.UseBinaryThreshold||matchParam.UseGrayImage)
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
                }
                else
                {
                    dealImage.Dispose();
                    dealImage = img;
                }
                #endregion
                if (AngleStartRad ==0)
                {
                    AngleStartRad = matchParam.AngleStartRad;
                }
                if (AngleExtentRad==0)
                {
                    AngleExtentRad = matchParam.AngleExtentRad;
                }
                if (numMatches == 0)
                {
                    numMatches = matchParam.NumMatches;
                }
                if (score==0)
                {
                    score = matchParam.h_ScoreThd;
                }
                HOperatorSet.FindShapeModel(dealImage, matchParam.ModelID, AngleStartRad, AngleExtentRad, score, numMatches, matchParam.h_MaxOverlap, matchParam.Subpixel, matchParam.h_NumLevels, matchParam.h_Greedneiss, out matchResult.Rows, out matchResult.Columns, out matchResult.Phis, out matchResult.Scores);

                if (matchParam.UseMedian || matchParam.UseBinaryThreshold||matchParam.UseGrayImage)
                {
                    dealImage.Dispose();
                }
                //matchResult.MatchBaseLocaRowDiffToCenter = matchParam.MatchBaseLocaRowDiffToCenter;
                //matchResult.MatchBaseLocaColDiffToCenter = matchParam.MatchBaseLocaColDiffToCenter;
                if (matchResult.Rows.Length > 0)
                {
                    return InspectRunStatus.检测正常;
                }
                else
                {
                    return InspectRunStatus.匹配数目为空;
                }
              
            }
            catch (Exception)
            {

                throw;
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
        /// 保存参数
        /// </summary>
        public void SaveParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(MatchParam));
                this.matchParam.h_AngleExtentRad = new HTuple(matchParam.AngleExtentRad).TupleRad();
                this.matchParam.h_AngleStartRad = new HTuple(matchParam.AngleStartRad).TupleRad();
                this.matchParam.h_Greedneiss = new HTuple(matchParam.Greedneiss);
                this.matchParam.h_MaxOverlap = new HTuple(matchParam.MaxOverlap);
                this.matchParam.h_NumLevels = new HTuple(matchParam.NumLevels).TupleConcat(new HTuple(matchParam.NumLevelMax));
                this.matchParam.h_NumMatches = new HTuple(matchParam.NumMatches);
                this.matchParam.h_ScoreThd = new HTuple(matchParam.ScoreThd);
                this.matchParam.h_Subpixel = new HTuple(matchParam.Subpixel);

                using (Stream stream = new FileStream(matchParamDir + "\\" + paramFileName, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, this.matchParam);
                    stream.Close();
                }
            }
            catch (FileNotFoundException) { }
        }
        /// <summary>
        /// 获取初始化状态
        /// </summary>
        /// <returns></returns>
        public InitStatus GetInitStatus()
        {
            return initStatus;
        }
        public void DisposeData()
        {
            matchParam.h_AngleExtentRad.Dispose();
            matchParam.h_AngleStartRad.Dispose();
            matchParam.h_Greedneiss.Dispose();
            matchParam.h_MaxOverlap.Dispose();
            matchParam.h_NumLevels.Dispose();
            matchParam.h_NumMatches.Dispose();
            matchParam.h_ScoreThd.Dispose();
            matchParam.h_Subpixel.Dispose();
            matchParam.ModelID.Dispose();
        
        }
        #endregion

        #region 私有方法
   
        private InspectRunStatus SelectCoordination(HObject img, ref MatchResult matchResult, HObject outlineRegion, string inspectName)
        {
            HTuple hv_Width = new HTuple();
            HTuple hv_Height = new HTuple();
            HTuple hv_ImgWidth = new HTuple();
            HTuple hv_ImgHeight = new HTuple();
            HTuple hv_WidthRedundancy = new HTuple();
            HTuple hv_HeightRedundancy = new HTuple();
            HTuple hv_RowToUp = new HTuple();
            HTuple hv_RowToDown = new HTuple();
            HTuple hv_ColToLeft = new HTuple();
            HTuple hv_ColToRight = new HTuple();

            try
            {
                HTuple hv_Row = new HTuple();
                HTuple hv_Col = new HTuple();
                HTuple hv_Angle = new HTuple();
                HTuple hv_Score = new HTuple();

            

                hv_ImgWidth.Dispose(); hv_ImgHeight.Dispose();
                HOperatorSet.GetImageSize(img, out hv_ImgWidth, out hv_ImgHeight);
                hv_Width.Dispose();
                HOperatorSet.RegionFeatures(outlineRegion, "width", out hv_Width);
                hv_Height.Dispose();
                HOperatorSet.RegionFeatures(outlineRegion, "height", out hv_Height);


              
                MatchDiff matchDiff = new MatchDiff();
                foreach (var item in matchParam.MatchDiffs)
                {
                    if (item.InspectItemName == inspectName)
                    {
                        matchDiff = item;
                    }
                }
                hv_WidthRedundancy.Dispose();
                hv_WidthRedundancy = matchParam.WidthRedundancy;
                hv_HeightRedundancy.Dispose();
                hv_HeightRedundancy = matchParam.HeightRedundancy;

                //求出上界限
                hv_RowToUp.Dispose();
                hv_RowToUp = (matchParam.MatchBaseLocaRow + matchDiff.RowDiff) + hv_HeightRedundancy;
                //求出下界限
                hv_RowToDown.Dispose();
                hv_RowToDown = hv_ImgHeight - (hv_Height- matchParam.MatchBaseLocaRow - matchDiff.RowDiff)- hv_HeightRedundancy;
                //求出左界限
                hv_ColToLeft.Dispose();
                hv_ColToLeft = (matchParam.MatchBaseLocaCol + matchDiff.ColumnDiff) + hv_WidthRedundancy ;
                //求出右界限
                hv_ColToRight.Dispose();
                hv_ColToRight = hv_ImgWidth - (hv_Width - matchParam.MatchBaseLocaCol - matchDiff.ColumnDiff) - hv_WidthRedundancy;


                hv_Row.Dispose(); hv_Col.Dispose(); hv_Angle.Dispose(); hv_Score.Dispose();
                for (int i = 0; i < matchResult.Rows.TupleLength(); i++)
                {
                    //使用固定值做判断
                    if (matchResult.Rows[i] >= hv_RowToUp && matchResult.Rows[i] <= hv_RowToDown && matchResult.Columns[i] >= hv_ColToLeft && matchResult.Columns[i] <= hv_ColToRight)
                    {
                        hv_Row.Append(matchResult.Rows[i]);
                        hv_Col.Append(matchResult.Columns[i]);
                        hv_Angle.Append(matchResult.Phis[i]);
                        hv_Score.Append(matchResult.Scores[i]);
                    }
                }
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_ImgWidth.Dispose();
                hv_ImgHeight.Dispose();
                hv_WidthRedundancy.Dispose();
                hv_HeightRedundancy.Dispose();
                hv_RowToUp.Dispose();
                hv_RowToDown.Dispose();
                hv_ColToLeft.Dispose();
                hv_ColToRight.Dispose();

                if (hv_Row.TupleLength() == 0)
                {
                    return InspectRunStatus.匹配边缘剔除异常;
                }
                else
                {
                    matchResult.Rows.Dispose();
                    matchResult.Rows = hv_Row;
                    matchResult.Columns.Dispose();
                    matchResult.Columns = hv_Col;
                    matchResult.Scores.Dispose();
                    matchResult.Scores = hv_Score;
                    matchResult.Phis.Dispose();
                    matchResult.Phis = hv_Angle;

                    return InspectRunStatus.检测正常;
                }
            }
            catch
            {
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_ImgWidth.Dispose();
                hv_ImgHeight.Dispose();
                hv_WidthRedundancy.Dispose();
                hv_HeightRedundancy.Dispose();
                hv_RowToUp.Dispose();
                hv_RowToDown.Dispose();
                hv_ColToLeft.Dispose();
                hv_ColToRight.Dispose();


                return InspectRunStatus.匹配边缘剔除异常;
            }
        }
        private InspectRunStatus Sort_Shape_Coordination(ref MatchResult matchResult, out HTuple AlignedObjinEachRow, out HTuple AlignedObjInEachCol)
        {
            try
            {
                AlignedObjinEachRow = new HTuple();
                AlignedObjInEachCol = new HTuple();

                HTuple hv_Row = new HTuple();
                HTuple hv_Col = new HTuple();
                HTuple hv_Angle = new HTuple();
                HTuple hv_Score = new HTuple();
                HTuple AlignedRowNum =new HTuple();
                HTuple AlignedColNum = new HTuple();


                HTuple hv_RowIndices = new HTuple();
                HTuple hv_ColIndices = new HTuple();
                HTuple hv_Temp = new HTuple();
                //初步排序后
                HTuple hv_RowSort = new HTuple();
                HTuple hv_ColSort = new HTuple();
                HTuple hv_AngleSort = new HTuple();
                HTuple hv_ScoreSort = new HTuple();

                HTuple hv_RowSortTemp = new HTuple();
                HTuple hv_ColSortTemp = new HTuple();
                HTuple hv_r = new HTuple();
                HTuple hv_RowFirstIndex = new HTuple();
                HTuple hv_c = new HTuple();
                HTuple hv_ColFirstIndex = new HTuple();
                HTuple hv_Index = new HTuple();
                HTuple hv_left = new HTuple();
                HTuple hv_Top = new HTuple();
                HTuple hv_Index2 = new HTuple();

                if (matchParam.SortType == (int)SortType.SortByRow)
                {
                    #region 行排序
                    //先按行坐标做整体排序，得到排序的下标
                    hv_RowIndices.Dispose();
                    HOperatorSet.TupleSortIndex(matchResult.Rows, out hv_RowIndices);

                    //得到新的各个参数的排序之后的值
                    hv_RowSort.Dispose();
                    HOperatorSet.TupleSelect(matchResult.Rows, hv_RowIndices, out hv_RowSort);
                    hv_ColSort.Dispose();
                    HOperatorSet.TupleSelect(matchResult.Columns, hv_RowIndices, out hv_ColSort);
                    hv_AngleSort.Dispose();
                    HOperatorSet.TupleSelect(matchResult.Phis, hv_RowIndices, out hv_AngleSort);
                    hv_ScoreSort.Dispose();
                    HOperatorSet.TupleSelect(matchResult.Scores, hv_RowIndices, out hv_ScoreSort);

                    hv_r = 1;
                    hv_RowFirstIndex = 0;
                    //相邻两个行差值不能大于设定值，同时当前值也不能大于第一个行坐标的设定高度值
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(matchResult.Rows.TupleLength())) - 2); hv_Index = (int)hv_Index + 1)
                    {
                        if ((int)((new HTuple(((hv_RowSort.TupleSelect(hv_Index))).TupleGreater((hv_RowSort.TupleSelect(
                            hv_Index + 1)) - matchParam.RowDistance))).TupleAnd(new HTuple(((hv_RowSort.TupleSelect(
                            hv_Index + 1))).TupleLess((hv_RowSort.TupleSelect(hv_RowFirstIndex)) + matchParam.RowMaxDistance)))) != 0)
                        {
                            HTuple temp;
                            HOperatorSet.TupleAdd(hv_r, 1, out temp);
                            hv_r.Dispose();
                            hv_r = temp;
                        }
                        else
                        {
                            HTuple temp;
                            HOperatorSet.TupleConcat(AlignedObjinEachRow, hv_r, out temp);
                            AlignedObjinEachRow.Dispose();
                            AlignedObjinEachRow = temp;
                            hv_r = 1;
                            hv_RowFirstIndex = hv_Index + 1;
                        }
                    }
                    HTuple AlignedObjinEachRowTemp;
                    HOperatorSet.TupleConcat(AlignedObjinEachRow, hv_r, out AlignedObjinEachRowTemp);
                    AlignedObjinEachRow.Dispose();
                    AlignedObjinEachRow = AlignedObjinEachRowTemp;

                    //得到当前的行列数量
                    AlignedRowNum.Dispose();
                    HOperatorSet.TupleLength(AlignedObjinEachRow, out AlignedRowNum);
                    AlignedColNum.Dispose();
                    HOperatorSet.TupleMax(AlignedObjinEachRow, out AlignedColNum);


                    hv_left = 0;
                    for (hv_Index2 = 0; (int)hv_Index2 <= (int)((new HTuple(AlignedObjinEachRow.TupleLength())) - 1); hv_Index2 = (int)hv_Index2 + 1)
                    {
                        hv_ColSortTemp.Dispose();
                        HOperatorSet.TupleSelectRange(hv_ColSort, hv_left, (hv_left + (AlignedObjinEachRow.TupleSelect(
                            hv_Index2))) - 1, out hv_ColSortTemp);
                        hv_ColIndices.Dispose();
                        HOperatorSet.TupleSortIndex(hv_ColSortTemp, out hv_ColIndices);
                        HTuple hv_ColIndicesTemp;
                        HOperatorSet.TupleAdd(hv_ColIndices, hv_left, out hv_ColIndicesTemp);
                        hv_ColIndices.Dispose();
                        hv_ColIndices = hv_ColIndicesTemp;
                        hv_Temp.Dispose();
                        HOperatorSet.TupleSelect(hv_RowSort, hv_ColIndices, out hv_Temp);
                        HTuple hv_RowTemp;
                        HOperatorSet.TupleConcat(hv_Row, hv_Temp, out hv_RowTemp);
                        hv_Row.Dispose();
                        hv_Row = hv_RowTemp;
                        hv_Temp.Dispose();
                        HOperatorSet.TupleSelect(hv_ColSort, hv_ColIndices, out hv_Temp);
                        HTuple hv_ColTemp;
                        HOperatorSet.TupleConcat(hv_Col, hv_Temp, out hv_ColTemp);
                        hv_Col.Dispose();
                        hv_Col = hv_ColTemp;
                        hv_Temp.Dispose();
                        HOperatorSet.TupleSelect(hv_AngleSort, hv_ColIndices, out hv_Temp);
                        HTuple hv_AngleTemp;
                        HOperatorSet.TupleConcat(hv_Angle, hv_Temp, out hv_AngleTemp);
                        hv_Angle.Dispose();
                        hv_Angle = hv_AngleTemp;
                        hv_Temp.Dispose();
                        HOperatorSet.TupleSelect(hv_ScoreSort, hv_ColIndices, out hv_Temp);
                        HTuple hv_ScoreTemp;
                        HOperatorSet.TupleConcat(hv_Score, hv_Temp, out hv_ScoreTemp);
                        hv_Score.Dispose();
                        hv_Score = hv_ScoreTemp;
                        HTuple hv_leftTemp;
                        HOperatorSet.TupleAdd(hv_left, AlignedObjinEachRow.TupleSelect(hv_Index2), out hv_leftTemp);
                        hv_left.Dispose();
                        hv_left = hv_leftTemp;

                        matchResult.Rows.Dispose();
                        matchResult.Rows = hv_Row;
                        matchResult.Columns.Dispose();
                        matchResult.Columns = hv_Col;
                        matchResult.Phis.Dispose();
                        matchResult.Phis = hv_Angle;
                        matchResult.Scores.Dispose();
                        matchResult.Scores = hv_Score;
                        matchResult.SortedRowNum.Dispose();
                        matchResult.SortedRowNum = AlignedRowNum;
                        matchResult.SortedColumnNum.Dispose();
                        matchResult.SortedColumnNum = AlignedColNum;

                    }
                    for (int i = 0; i < hv_Row.Length; i++)
                    {
                        matchResult.DRows.Add(hv_Row[i]);
                        matchResult.DColumns.Add(hv_Col[i]);
                        matchResult.DPhis.Add(hv_Angle[i]);
                        matchResult.DScores.Add(hv_Score[i]);
                    }

                    matchResult.AlignedObjNuminRow.Clear();
                    for (int i = 0; i < AlignedRowNum; i++)
                    {
                        matchResult.AlignedObjNuminRow.Add(AlignedObjinEachRow[i]);
                    }
                    #endregion
                }
                else if (matchParam.SortType == (int)SortType.SortByCol)
                {
                    #region 列排序
                    //先按列坐标做整体排序，得到排序的下标
                    hv_ColIndices.Dispose();
                    HOperatorSet.TupleSortIndex(matchResult.Columns, out hv_ColIndices);

                    //得到新的各个参数的排序之后的值
                    hv_RowSort.Dispose();
                    HOperatorSet.TupleSelect(matchResult.Rows, hv_ColIndices, out hv_RowSort);
                    hv_ColSort.Dispose();
                    HOperatorSet.TupleSelect(matchResult.Columns, hv_ColIndices, out hv_ColSort);
                    hv_AngleSort.Dispose();
                    HOperatorSet.TupleSelect(matchResult.Phis, hv_ColIndices, out hv_AngleSort);
                    hv_ScoreSort.Dispose();
                    HOperatorSet.TupleSelect(matchResult.Scores, hv_ColIndices, out hv_ScoreSort);

                    hv_c = 1;
                    hv_ColFirstIndex = 0;
                    //相邻两个列差值不能大于设定值，同时当前值也不能大于第一个列坐标的一定设定高度值
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(matchResult.Columns.TupleLength())) - 2); hv_Index = (int)hv_Index + 1)
                    {
                        if ((int)((new HTuple(((hv_ColSort.TupleSelect(hv_Index))).TupleGreater((hv_ColSort.TupleSelect(
                            hv_Index + 1)) - matchParam.ColDistance))).TupleAnd(new HTuple(((hv_ColSort.TupleSelect(
                            hv_Index + 1))).TupleLess((hv_ColSort.TupleSelect(hv_ColFirstIndex)) + matchParam.ColMaxDistance)))) != 0)
                        {
                            HTuple hv_cTemp;
                            HOperatorSet.TupleAdd(hv_c, 1, out hv_cTemp);
                            hv_c.Dispose();
                            hv_c = hv_cTemp;
                        }
                        else
                        {
                            HTuple temp;
                            HOperatorSet.TupleConcat(AlignedObjInEachCol, hv_c, out temp);
                            AlignedObjInEachCol.Dispose();
                            AlignedObjInEachCol = temp;
                            hv_c = 1;
                            hv_ColFirstIndex = hv_Index + 1;
                        }
                    }
                    HTuple AlignedObjInEachColTemp;
                    HOperatorSet.TupleConcat(AlignedObjInEachCol, hv_c, out AlignedObjInEachColTemp);
                    AlignedObjInEachCol.Dispose();
                    AlignedObjInEachCol = AlignedObjInEachColTemp;

                    //得到当前的行列数量
                    AlignedColNum.Dispose();
                    HOperatorSet.TupleLength(AlignedObjInEachCol, out AlignedColNum);
                    AlignedRowNum.Dispose();
                    HOperatorSet.TupleMax(AlignedObjInEachCol, out AlignedRowNum);

                    hv_Top = 0;
                    for (hv_Index2 = 0; (int)hv_Index2 <= (int)((new HTuple(AlignedObjInEachCol.TupleLength())) - 1); hv_Index2 = (int)hv_Index2 + 1)
                    {
                        hv_RowSortTemp.Dispose();
                        HOperatorSet.TupleSelectRange(hv_RowSort, hv_Top, (hv_Top + (AlignedObjInEachCol.TupleSelect(
                            hv_Index2))) - 1, out hv_RowSortTemp);
                        hv_RowIndices.Dispose();
                        HOperatorSet.TupleSortIndex(hv_RowSortTemp, out hv_RowIndices);
                        HTuple hv_RowIndicesTemp;
                        HOperatorSet.TupleAdd(hv_RowIndices, hv_Top, out hv_RowIndicesTemp);
                        hv_RowIndices.Dispose();
                        hv_RowIndices = hv_RowIndicesTemp;
                        hv_Temp.Dispose();
                        HOperatorSet.TupleSelect(hv_RowSort, hv_RowIndices, out hv_Temp);
                        HTuple hv_RowTemp;
                        HOperatorSet.TupleConcat(hv_Row, hv_Temp, out hv_RowTemp);
                        hv_Row.Dispose();
                        hv_Row = hv_RowTemp;
                        hv_Temp.Dispose();
                        HOperatorSet.TupleSelect(hv_ColSort, hv_RowIndices, out hv_Temp);
                        HTuple hv_ColTemp;
                        HOperatorSet.TupleConcat(hv_Col, hv_Temp, out hv_ColTemp);
                        hv_Col.Dispose();
                        hv_Col = hv_ColTemp;
                        hv_Temp.Dispose();
                        HOperatorSet.TupleSelect(hv_AngleSort, hv_RowIndices, out hv_Temp);
                        HTuple hv_AngleTemp;
                        HOperatorSet.TupleConcat(hv_Angle, hv_Temp, out hv_AngleTemp);
                        hv_Angle.Dispose();
                        hv_Angle = hv_AngleTemp;
                        hv_Temp.Dispose();
                        HOperatorSet.TupleSelect(hv_ScoreSort, hv_RowIndices, out hv_Temp);
                        HTuple hv_ScoreTemp;
                        HOperatorSet.TupleConcat(hv_Score, hv_Temp, out hv_ScoreTemp);
                        hv_Score.Dispose();
                        hv_Score = hv_ScoreTemp;
                        HTuple hv_TopTemp;
                        HOperatorSet.TupleAdd(hv_Top, AlignedObjInEachCol.TupleSelect(hv_Index2), out hv_TopTemp);
                        hv_Top.Dispose();
                        hv_Top = hv_TopTemp;

                        matchResult.Rows.Dispose();
                        matchResult.Rows = hv_Row;
                        matchResult.Columns.Dispose();
                        matchResult.Columns = hv_Col;
                        matchResult.Phis.Dispose();
                        matchResult.Phis = hv_Angle;
                        matchResult.Scores.Dispose();
                        matchResult.Scores = hv_Score;
                        matchResult.SortedRowNum.Dispose();
                        matchResult.SortedRowNum = AlignedRowNum;
                        matchResult.SortedColumnNum.Dispose();
                        matchResult.SortedColumnNum = AlignedColNum;

                    }
                    for (int i = 0; i < hv_Row.Length; i++)
                    {
                        matchResult.DRows.Add(hv_Row[i]);
                        matchResult.DColumns.Add(hv_Col[i]);
                        matchResult.DPhis.Add(hv_Angle[i]);
                    }

                    matchResult.AlignedObjNuminCol.Clear();
                    for (int i = 0; i < AlignedColNum; i++)
                    {
                        matchResult.AlignedObjNuminCol.Add(AlignedColNum[i]);
                    }
                    #endregion
                }

        
                hv_RowIndices.Dispose();
                hv_ColIndices.Dispose();
                hv_Temp.Dispose();
                hv_RowSort.Dispose();
                hv_ColSort.Dispose();
                hv_AngleSort.Dispose();
                hv_ScoreSort.Dispose();
                hv_RowSortTemp.Dispose();
                hv_ColSortTemp.Dispose();
                hv_r.Dispose();
                hv_RowFirstIndex.Dispose();
                hv_c.Dispose();
                hv_ColFirstIndex.Dispose();
                hv_Index.Dispose();
                hv_left.Dispose();
                hv_Top.Dispose();
                hv_Index2.Dispose();

                return InspectRunStatus.检测正常;

            }
            catch (Exception ex)
            {
                AlignedObjinEachRow = 0;
                AlignedObjInEachCol = 0;
                return InspectRunStatus.匹配排序异常;
            }
        }
        private bool InitParam()
        {

            XmlSerializer xs = new XmlSerializer(typeof(MatchParam));
            if (!Directory.Exists(matchParamDir))
            {
                Directory.CreateDirectory(matchParamDir);
            }
            if (File.Exists(matchParamDir + "\\" + paramFileName))
            {
                using (Stream stream = new FileStream(matchParamDir + "\\" + paramFileName, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    matchParam = xs.Deserialize(stream) as MatchParam;
                    stream.Close();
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
            if (File.Exists(matchParamDir + "\\" + "Model.shm"))
            {
                matchParam.ModelID.Dispose();
                HOperatorSet.ReadShapeModel(matchParamDir + "\\" + "Model.shm", out matchParam.ModelID);
            }
            else
            {
                initStatus = InitStatus.检测项定位部分未创建;
                return false;
            }
            return true;
        }
        #endregion
    }
}
