using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Xml.Serialization;
using CameraFactory;
using HalconDotNet;
using System.Runtime.ExceptionServices;

namespace InspectionSystem.MatchMeths
{

    public class MatchParam:MatchItemParam
    {
       
        public MatchParam(int color) : base( color) { }

        public MatchParam() { }

        #region 创建匹配模板参数
        public int CreateNumLevel = 4;
        public double CreateAngleStart = -10;
        public double CreateAngleExtent = 20;
        public double CreateAngleSteps = 0.0175;
        public double CreateScaleMin = 0.99;
        public double CreateScaleMax = 1.01;
        public double CreateMinSize = 5;
        public int CreateContrastMin = 8;
        public int CreateContrastMax = 20;
        public int CreateMinContrast = 5;
        public string CreatePolarity = "use_polarity";
        public string Create0ptimization = "auto";
        public bool useAutoNumlevels = false;
        public bool useAutoAngleSteps = true;
        public bool useAutoContrast = true;
        public bool useAutoMinSize = true;
        public bool useAutoMinContrast = true;
     
      
        #endregion
    }

    public class MatchMeth:MatchItem
    {
        
        public MatchMeth(string InspectRegionPath,string name):base(InspectRegionPath,name)
        {
            try
            {
                matchParamDir = InspectRegionPath + "\\MatchParam\\" + name;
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
        public MatchMeth(string InspectRegionPath,string name,bool flag):base(InspectRegionPath,name,flag)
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
        


        /// <summary>
        /// 匹配参数文件名称
        /// </summary>
        public string paramFileName = "MatchParam.xml";
        
        /// <summary>
        /// 主匹配参数
        /// </summary>
        public MatchParam matchParam = new MatchParam();


        public Stopwatch SW_time = new Stopwatch();

        [XmlIgnore]
        MatchRunStatus status;

        #region 重写方法
        public override bool ShowMatchSearchArea(out HObject area)
        {
            if (matchParam.EnableSearchRegion)
            {
                area = matchParam.SearchRegion.Clone();
                return true;
            }
            else
            {
                area = new HObject();
                return false;
            }
        }

     

        /// <summary>
        /// 保存参数
        /// </summary>
        public override void SaveParam()
        {
            try
            {
                if (!Directory.Exists(matchParamDir))
                {
                    Directory.CreateDirectory(matchParamDir);
                }
                XmlSerializer xs = new XmlSerializer(typeof(MatchParam));
               

                using (Stream stream = new FileStream(matchParamDir + "\\" + paramFileName, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, this.matchParam);
                    stream.Close();
                }

            }
            catch (FileNotFoundException) { }
        }
        /// <summary>
        /// 释放
        /// </summary>
        public override void DisposeData()
        {
            matchParam.DisposeData();
        }
        /// <summary>
        /// 获取初始化状态
        /// </summary>
        /// <returns></returns>
        public override InitStatus GetInitStatus()
        {
            return initStatus;
        }
       
        public override MatchRunStatus StartMatch(List<HObject> imgs, ref MatchResult matchResult)
        {
            HTuple channelNum = new HTuple();
            HObject foundedRegion;
            HOperatorSet.GenEmptyObj(out foundedRegion);
            if (imgs.Count > matchParam.ImageIndex)
            {
                matchResult.matchModelLocalRow = matchParam.MatchBaseLocaRow;
                matchResult.matchModelLocalCol = matchParam.MatchBaseLocaCol;
                matchResult.matchModelLocalAngle = matchParam.MatchBaseLocaPhi;

                try
                {
                    channelNum.Dispose();
                    HOperatorSet.CountChannels(imgs[matchParam.ImageIndex], out channelNum);
                    SW_time.Restart();

                    if (channelNum >= 3)
                    {
                        if (matchParam.IsUse)
                        {
                            if (ColorMatch(imgs[matchParam.ImageIndex], matchParam, ref matchResult, ref foundedRegion) != MatchRunStatus.定位正常)
                            {
                                return MatchRunStatus.定位异常;
                            }
                        }
                    }
                    else
                    {
                        if (matchParam.IsUse)
                        {
                            if (GrayMatch(imgs[matchParam.ImageIndex], matchParam, ref matchResult, ref foundedRegion) != MatchRunStatus.定位正常)
                            {
                                return MatchRunStatus.定位异常;
                            }
                        }
                    }
                    matchResult.StageTime.Add("净匹配:" + SW_time.ElapsedMilliseconds);

                    if (matchResult.Rows.Length > 0)
                    {
                        status = SelectCoordination(imgs[matchParam.ImageIndex], ref matchResult);
                        if (status == MatchRunStatus.定位正常)
                        {
                            ////模板在图像左上角的坐标,,先确认好每个检测项的模板原点坐标
                            //foreach (MatchDiff item in matchParam.MatchDiffs)
                            //{
                            //    MatchLocation matchLocation = new MatchLocation();

                            //    matchLocation.InspectItemName = item.InspectItemName;
                            //    matchLocation.MatchLocaRow = matchParam.MatchBaseLocaRow + item.RowDiff;
                            //    matchLocation.MatchLocaCol = matchParam.MatchBaseLocaCol + item.ColumnDiff;
                            //    matchLocation.MatchLocaPhi = matchParam.MatchBaseLocaPhi + item.AngleDiff;
                            //    matchLocation.MatchLocaRowDiff = item.RowDiff;
                            //    matchLocation.MatchLocaColDiff = item.ColumnDiff;
                            //    matchLocation.MatchLocaPhiDiff = item.AngleDiff;
                            //    matchResult.matchLocations.Add(matchLocation);

                            //}
                            SW_time.Stop();
                            return MatchRunStatus.定位正常;
                        }
                        else
                        {
                            return status;
                        }
                    }
                    else
                    {
                        return MatchRunStatus.定位数目为空;
                    }
                }
                catch
                {
                    matchResult = new MatchResult(Name);
                    return MatchRunStatus.定位异常;
                }
                finally
                {
                    channelNum.Dispose();
                    foundedRegion.Dispose();
                }
            }
            else
            {
                return MatchRunStatus.定位参数未设置正确图像索引;
            }

     
        }

        public override MatchRunStatus StartMatchOnly(List<HObject> imgs, ref MatchResult matchResult)
        {
            HTuple channelNum = new HTuple();
            HObject foundedRegion;
            HOperatorSet.GenEmptyObj(out foundedRegion);
            if (imgs.Count > matchParam.ImageIndex)
            {
                matchResult.matchModelLocalRow = matchParam.MatchBaseLocaRow;
                matchResult.matchModelLocalCol = matchParam.MatchBaseLocaCol;
                matchResult.matchModelLocalAngle = matchParam.MatchBaseLocaPhi;

                try
                {
                    channelNum.Dispose();
                    HOperatorSet.CountChannels(imgs[matchParam.ImageIndex], out channelNum);
                    SW_time.Restart();

                    if (channelNum >= 3)
                    {
                        if (matchParam.IsUse)
                        {
                            if (ColorMatch(imgs[matchParam.ImageIndex], matchParam, ref matchResult, ref foundedRegion) != MatchRunStatus.定位正常)
                            {
                                return MatchRunStatus.定位异常;
                            }
                        }
                    }
                    else
                    {
                        if (matchParam.IsUse)
                        {
                            if (GrayMatch(imgs[matchParam.ImageIndex], matchParam, ref matchResult, ref foundedRegion) != MatchRunStatus.定位正常)
                            {
                                return MatchRunStatus.定位异常;
                            }
                        }
                    }
                    matchResult.StageTime.Add("净匹配:" + SW_time.ElapsedMilliseconds);

                    if (matchResult.Rows.Length > 0)
                    {
                      
                            SW_time.Stop();
                            return MatchRunStatus.定位正常;
                       
                    }
                    else
                    {
                        return MatchRunStatus.定位数目为空;
                    }
                }
                catch
                {
                    matchResult = new MatchResult(Name);
                    return MatchRunStatus.定位异常;
                }
                finally
                {
                    channelNum.Dispose();
                    foundedRegion.Dispose();
                }
            }
            else
            {
                return MatchRunStatus.定位参数未设置正确图像索引;
            }
        }


        public override MatchRunStatus StartSingleImageMatch(HObject img, ref MatchResult matchResult)
        {
            HTuple channelNum = new HTuple();
            HObject foundedRegion;
            HOperatorSet.GenEmptyObj(out foundedRegion);

            matchResult.matchModelLocalRow = matchParam.MatchBaseLocaRow;
            matchResult.matchModelLocalCol = matchParam.MatchBaseLocaCol;
            matchResult.matchModelLocalAngle = matchParam.MatchBaseLocaPhi;

            try
            {
                channelNum.Dispose();
                HOperatorSet.CountChannels(img, out channelNum);
                SW_time.Restart();

                if (channelNum >= 3)
                {
                    if (matchParam.IsUse)
                    {
                        if (ColorMatch(img, matchParam, ref matchResult, ref foundedRegion) != MatchRunStatus.定位正常)
                        {
                            return MatchRunStatus.定位异常;
                        }
                    }
                }
                else
                {
                    if (matchParam.IsUse)
                    {
                        if (GrayMatch(img, matchParam, ref matchResult, ref foundedRegion) != MatchRunStatus.定位正常)
                        {
                            return MatchRunStatus.定位异常;
                        }
                    }
                }
                matchResult.StageTime.Add("净匹配:" + SW_time.ElapsedMilliseconds);

                if (matchResult.Rows.Length > 0)
                {
                    status = SelectCoordination(img, ref matchResult);
                    if (status == MatchRunStatus.定位正常)
                    {
                 
                        SW_time.Stop();
                        return MatchRunStatus.定位正常;
                    }
                    else
                    {
                        return status;
                    }
                }
                else
                {
                    return MatchRunStatus.定位数目为空;
                }
            }
            catch
            {
                matchResult = new MatchResult(Name);
                return MatchRunStatus.定位异常;
            }
            finally
            {
                channelNum.Dispose();
                foundedRegion.Dispose();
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
        public override MatchRunStatus StartMatchOnly(HObject img, ref MatchResult matchResult, string matchReultType, double AngleStartRad = 0, double AngleExtentRad = 0, int numMatches = 0, double score = 0)
        {
            try
            {
                HTuple channelNum = new HTuple();
                HObject foundedRegion;
                HOperatorSet.GenEmptyObj(out foundedRegion);
                channelNum.Dispose();
                HOperatorSet.CountChannels(img, out channelNum);
                SW_time.Restart();
                matchResult.Rows.Dispose(); matchResult.Columns.Dispose(); matchResult.Phis.Dispose(); matchResult.Scores.Dispose();
                if (channelNum >= 3)
                {
                    if (matchParam.IsUse)
                    {
                        if (ColorMatch(img, matchParam, ref matchResult,ref foundedRegion, AngleStartRad, AngleExtentRad, numMatches, score) != MatchRunStatus.定位正常)
                        {
                            return MatchRunStatus.定位异常;
                        }
                    }
                }
                else
                {
                    if (matchParam.IsUse)
                    {
                        if (GrayMatch(img, matchParam, ref matchResult,ref foundedRegion, AngleStartRad, AngleExtentRad, numMatches, score) != MatchRunStatus.定位正常)
                        {
                            return MatchRunStatus.定位异常;
                        }
                    }
                  
                }
            
                matchResult.StageTime.Add("净匹配:" + SW_time.ElapsedMilliseconds);
              
                channelNum.Dispose();
                if (matchResult.Rows.Length > 0)
                {
                    return MatchRunStatus.定位正常;
                }
                else
                {
                    return MatchRunStatus.定位数目为空;
                }

            }
            catch (Exception)
            {
                return MatchRunStatus.定位异常;
            }


        }

        public override MatchRunStatus StartMatchOutAffineRegion(HObject img, ref MatchResult matchResult, string matchReultType,out HObject affineRegion, double AngleStartRad = 0, double AngleExtentRad = 0, int numMatches = 0, double score = 0)
        {
            affineRegion = new HObject();
            try
            {
                HTuple channelNum = new HTuple();
                HObject foundedRegion;
                HOperatorSet.GenEmptyObj(out foundedRegion);
                channelNum.Dispose();
                HOperatorSet.CountChannels(img, out channelNum);
                SW_time.Restart();

                HObject dealImage;
                if (matchParam.EnableSearchRegion)
                {
                    HOperatorSet.ReduceDomain(img, matchParam.SearchRegion, out dealImage);
                }
                else
                {
                    dealImage = img;
                }

                matchResult.Rows.Dispose(); matchResult.Columns.Dispose(); matchResult.Phis.Dispose(); matchResult.Scores.Dispose();
                if (channelNum >= 3)
                {
                    if (matchParam.IsUse)
                    {
                        if (ColorMatch(dealImage, matchParam, ref matchResult, ref foundedRegion) != MatchRunStatus.定位正常)
                        {
                            return MatchRunStatus.定位异常;
                        }
                    }
                }
                else
                {
                    if (matchParam.IsUse)
                    {
                        if (GrayMatch(dealImage, matchParam, ref matchResult, ref foundedRegion) != MatchRunStatus.定位正常)
                        {
                            return MatchRunStatus.定位异常;
                        }
                    }
                }
                if (matchParam.EnalbeAffineRegion)
                {
                    HTuple hom2d = new HTuple();
                    HOperatorSet.GenEmptyRegion(out affineRegion);
                    for (int i = 0; i < matchResult.matchPoint.Count; i++)
                    {
                        hom2d.Dispose();
                        HOperatorSet.VectorAngleToRigid(matchParam.MatchBaseLocaRow, matchParam.MatchBaseLocaCol, matchParam.MatchBaseLocaPhi,
                            matchResult.matchPoint[i].Row, matchResult.matchPoint[i].Col, matchResult.matchPoint[i].Angle, out hom2d);
                        HObject tran;
                        HOperatorSet.AffineTransRegion(matchParam.AffineRegion, out tran, hom2d, "nearest_neighbor");
                        HObject tran2;
                        HOperatorSet.Union2(affineRegion, tran, out tran2);
                        affineRegion.Dispose();
                        affineRegion = tran2;
                        tran.Dispose();

                    }
                    hom2d.Dispose();
                }

                matchResult.StageTime.Add("净匹配:" + SW_time.ElapsedMilliseconds);
                if (matchParam.EnableSearchRegion)
                {
                    dealImage.Dispose();
                }
                channelNum.Dispose();
                if (matchResult.Rows.Length > 0)
                {
                    return MatchRunStatus.定位正常;
                }
                else
                {
                    return MatchRunStatus.定位数目为空;
                }

            }
            catch (Exception)
            {
                return MatchRunStatus.定位异常;
            }


        }

        public override bool GetMatchImage(out HObject img)
        {
            img = new HObject();
            try
            {
                if (File.Exists(matchParamDir + "\\" + "OriMatchImage.bmp"))
                {
                    img.Dispose();
                    HOperatorSet.ReadImage(out img, matchParamDir + "\\" + "OriMatchImage.bmp");
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception)
            {
                return false;
            }
        }

        public override bool ShowMatchArea(HObject img, out HObject area)
        {
            HTuple areaUp, areaDown, areaLeft, areaRight = new HTuple();
            HTuple hv_ImgWidth=new HTuple(), hv_ImgHeight = new HTuple();
            int hv_Width = matchParam.CryWidth;
            int hv_Height = matchParam.CryHeight;
            area = new HObject();
   
            hv_ImgWidth.Dispose();hv_ImgHeight.Dispose();
            HOperatorSet.GetImageSize(img, out hv_ImgWidth, out hv_ImgHeight);

            //求出上界限
            areaUp = matchParam.HeightRedundancy;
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
           
            return true;
        }

        public override MatchItemParam GetMatchParam()
        {
            return matchParam;
        }
        public override HObject GetShapeModelContour()
        {
            HObject modelRegion;
            HOperatorSet.GetShapeModelContours(out modelRegion, matchParam.ModelID, 1);
            return modelRegion;
        }

        public override bool DealImage(HObject img, MatchItemParam param, out HObject dealImage)
        {
            dealImage = new HObject();
            if (param is MatchParam)
            {
                MatchParam mParam = param as MatchParam;
                if (mParam.StartDealFuction)
                {
                    bool isDealImg = false;

                    if (mParam.UseMedian)
                    {
                        dealImage.Dispose();
                        HOperatorSet.MeanImage(img, out dealImage, mParam.MedianSize, mParam.MedianSize);
                        isDealImg = true;
                    }
                    if (mParam.UseGauss)
                    {
                        if (isDealImg)
                        {
                            HObject tran;
                            HOperatorSet.GaussFilter(dealImage, out tran, mParam.GaussSize);
                            dealImage.Dispose();
                            dealImage = tran;
                        }
                        else
                        {
                            dealImage.Dispose();
                            HOperatorSet.GaussFilter(img, out dealImage, mParam.GaussSize);
                            isDealImg = true;
                        }

                    }
                    if (mParam.UseScaleImage)
                    {
                        if (isDealImg)
                        {
                            HObject tran;
                            HOperatorSet.ScaleImage(dealImage, out tran, mParam.ScaleMult, mParam.ScaleAdd);
                            dealImage.Dispose();
                            dealImage = tran;
                        }
                        else
                        {
                            dealImage.Dispose();
                            HOperatorSet.ScaleImage(img, out dealImage, mParam.ScaleMult, mParam.ScaleAdd);
                            isDealImg = true;
                        }

                    }
                    if (mParam.UseEmphasize)
                    {
                        if (isDealImg)
                        {
                            HObject tran;
                            HOperatorSet.Emphasize(dealImage, out tran, mParam.EmphasizeArea, mParam.EmphasizeArea, mParam.EmphasizeFactor);
                            dealImage.Dispose();
                            dealImage = tran;
                        }
                        else
                        {
                            dealImage.Dispose();
                            HOperatorSet.Emphasize(img, out dealImage, mParam.EmphasizeArea, mParam.EmphasizeArea, mParam.EmphasizeFactor);
                            isDealImg = true;
                        }

                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        #endregion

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
     
        #endregion

        [HandleProcessCorruptedStateExceptions]
        private MatchRunStatus ColorMatch(HObject img, MatchItemParam matchParam, ref MatchResult matchResult,ref HObject FoundedArea , double AngleStartRad = 0, double AngleExtentRad = 0, int numMatches = 0, double score = 0)
        {
            try
            {

                HObject dealImage = new HObject();
                HObject matchImg = new HObject();

                #region 定位预处理
                if (matchParam.EnableSearchRegion)
                {
                    dealImage.Dispose();
                    HOperatorSet.ReduceDomain(img, matchParam.SearchRegion, out dealImage);
                    HObject tranre;
                    DealImage(dealImage, matchParam, out tranre);
                    dealImage.Dispose();
                    dealImage = tranre;
                }
                else
                {
                    dealImage.Dispose();
                    if (!DealImage(img, matchParam, out dealImage))
                    {
                        dealImage = img;
                    }
                }
                #endregion

                int hv_Width = matchParam.CryWidth;
                int hv_Height = matchParam.CryHeight;


                HObject imgRed, imgGreen, imgBlue, imgGray;
                VisionInspectPlat.RgbToGray(dealImage, out imgRed, out imgGreen, out imgBlue, out imgGray);


                HTuple rows = new HTuple(), cols = new HTuple(), angles = new HTuple(), scores = new HTuple();
                rows.Dispose(); cols.Dispose(); angles.Dispose(); scores.Dispose();
                matchImg.Dispose();
                #region 主定位

                if (matchParam.ImageType == (int)ImageType.原图)
                {
                    matchImg = dealImage;
                }
                else if (matchParam.ImageType == (int)ImageType.黑白)
                {
                    matchImg = imgGray;
                }
                else
                {
                    switch (matchParam.ImageType)
                    {
                        case (int)ImageType.红:
                            matchImg = imgRed;
                            break;
                        case (int)ImageType.绿:
                            matchImg = imgGreen;
                            break;
                        case (int)ImageType.蓝:
                            matchImg = imgBlue;
                            break;
                    }
                }




                HTuple matchID;
                HTuple matchNumResult;
                if (AngleStartRad != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "angle_start", new HTuple(AngleStartRad).TupleRad());
                }
                if (AngleExtentRad != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "angle_end", new HTuple(AngleExtentRad).TupleRad());
                }
                if (numMatches != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "num_matches", numMatches);
                }
                if (score != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "min_score", new HTuple(score));
                }
                HOperatorSet.FindGenericShapeModel(matchImg, matchParam.ModelID, out matchID, out matchNumResult);
             
                if (matchNumResult.Length > 0)
                {
                    HOperatorSet.GetGenericShapeModelResult(matchID, "all", "row", out rows);
                    HOperatorSet.GetGenericShapeModelResult(matchID, "all", "column", out cols);
                    HOperatorSet.GetGenericShapeModelResult(matchID, "all", "angle", out angles);
                    HOperatorSet.GetGenericShapeModelResult(matchID, "all", "score", out scores);
                }
                if (AngleStartRad != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "angle_start", new HTuple(matchParam.AngleStartRad).TupleRad());
                }
                if (AngleExtentRad != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "angle_end", new HTuple(matchParam.AngleExtentRad).TupleRad());
                }
                if (numMatches != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "num_matches", new HTuple(matchParam.NumMatches));
                }
                if (score != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "min_score", new HTuple(matchParam.ScoreThd));
                }
                matchID.Dispose();
                matchNumResult.Dispose();


                if (matchParam.UseScoreFilter && rows.Length > 0)
                {
                    HTuple hTupleConst;
                    HOperatorSet.TupleGenConst(rows.Length, matchParam.ScoreFilterValue, out hTupleConst);
                    HTuple greatTuple;
                    HOperatorSet.TupleGreaterElem(scores, hTupleConst, out greatTuple);

                    HTuple rowSelect;
                    HOperatorSet.TupleSelectMask(rows, greatTuple, out rowSelect);
                    rows.Dispose();
                    rows = rowSelect;

                    HTuple colSelect;
                    HOperatorSet.TupleSelectMask(cols, greatTuple, out colSelect);
                    cols.Dispose();
                    cols = colSelect;

                    HTuple phiSelect;
                    HOperatorSet.TupleSelectMask(angles, greatTuple, out phiSelect);
                    angles.Dispose();
                    angles = phiSelect;

                    HTuple scoreSelect;
                    HOperatorSet.TupleSelectMask(scores, greatTuple, out scoreSelect);
                    scores.Dispose();
                    scores = scoreSelect;

                    hTupleConst.Dispose();
                    greatTuple.Dispose();

                }
                matchResult.matchPoint.Clear();
                for (int i = 0; i < rows.Length; i++)
                {
                    matchResult.AddMatchPoint(rows[i], cols[i], angles[i], scores[i], 0, Name);
                }

                #endregion

                if (matchParam.EnableSearchRegion || matchParam.StartDealFuction)
                {
                    dealImage.Dispose();
                    matchImg.Dispose();
                }
                imgRed.Dispose();
                imgGreen.Dispose();
                imgBlue.Dispose();
                imgGray.Dispose();

                rows.Dispose();
                cols.Dispose();
                angles.Dispose();
                scores.Dispose();
             
                return MatchRunStatus.定位正常;
            }
            catch (Exception ex)
            {

                Log.Error("进行彩色定位时出现异常!!");
                Log.Exception(ex);

                matchResult = new MatchResult(Name);
                return MatchRunStatus.定位异常;
            }
        }
        [HandleProcessCorruptedStateExceptions]
        private MatchRunStatus GrayMatch(HObject img, MatchItemParam matchParam,ref MatchResult matchResult,ref HObject FoundedArea, double AngleStartRad = 0, double AngleExtentRad = 0, int numMatches = 0, double score = 0)
        {
            try
            {
                HObject dealImage = new HObject();

                #region 定位预处理
                if (matchParam.EnableSearchRegion)
                {
                    dealImage.Dispose();
                    HOperatorSet.ReduceDomain(img, matchParam.SearchRegion, out dealImage);
                    HObject tranre;
                    DealImage(dealImage, matchParam, out tranre);
                    dealImage.Dispose();
                    dealImage = tranre;
                   
                }
                else
                {
                    dealImage.Dispose();
                    if (!DealImage(img, matchParam, out dealImage))
                    {
                        dealImage = img;
                    }
                   
                }
                #endregion

                int hv_Width = matchParam.CryWidth;
                int hv_Height = matchParam.CryHeight;

                HTuple rows = new HTuple(), cols = new HTuple(), angles = new HTuple(), scores = new HTuple();
                rows.Dispose(); cols.Dispose(); angles.Dispose(); scores.Dispose();

                #region 主定位
                HTuple matchID;
                HTuple matchNumResult;
                if (AngleStartRad != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "angle_start", new HTuple(AngleStartRad).TupleRad());
                }
                if (AngleExtentRad != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "angle_end", new HTuple(AngleExtentRad).TupleRad());
                }
                if (numMatches != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "num_matches", numMatches);
                }
                if (score != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "min_score", new HTuple(score));
                }
                HOperatorSet.FindGenericShapeModel(dealImage, matchParam.ModelID, out matchID, out matchNumResult);
                if (matchNumResult.Length > 0)
                {
                    HOperatorSet.GetGenericShapeModelResult(matchID, "all", "row", out rows);
                    HOperatorSet.GetGenericShapeModelResult(matchID, "all", "column", out cols);
                    HOperatorSet.GetGenericShapeModelResult(matchID, "all", "angle", out angles);
                    HOperatorSet.GetGenericShapeModelResult(matchID, "all", "score", out scores);
                }
                if (AngleStartRad != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "angle_start", new HTuple(matchParam.AngleStartRad).TupleRad());
                }
                if (AngleExtentRad != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "angle_end", new HTuple(matchParam.AngleExtentRad).TupleRad());
                }
                if (numMatches != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "num_matches", new HTuple(matchParam.NumMatches));
                }
                if (score != 0)
                {
                    HOperatorSet.SetGenericShapeModelParam(matchParam.ModelID, "min_score", new HTuple(matchParam.ScoreThd));
                }




                if (matchParam.UseScoreFilter && rows.Length > 0)
                {
                    HTuple hTupleConst;
                    HOperatorSet.TupleGenConst(rows.Length, matchParam.ScoreFilterValue, out hTupleConst);
                    HTuple greatTuple;
                    HOperatorSet.TupleGreaterElem(scores, hTupleConst, out greatTuple);

                    HTuple rowSelect;
                    HOperatorSet.TupleSelectMask(rows, greatTuple, out rowSelect);
                    rows.Dispose();
                    rows = rowSelect;

                    HTuple colSelect;
                    HOperatorSet.TupleSelectMask(cols, greatTuple, out colSelect);
                    cols.Dispose();
                    cols = colSelect;

                    HTuple phiSelect;
                    HOperatorSet.TupleSelectMask(angles, greatTuple, out phiSelect);
                    angles.Dispose();
                    angles = phiSelect;

                    HTuple scoreSelect;
                    HOperatorSet.TupleSelectMask(scores, greatTuple, out scoreSelect);
                    scores.Dispose();
                    scores = scoreSelect;

                    hTupleConst.Dispose();
                    greatTuple.Dispose();

                }
                matchResult.matchPoint.Clear();
                for (int i = 0; i < rows.Length; i++)
                {
                    matchResult.AddMatchPoint(rows[i], cols[i], angles[i], scores[i], 0, Name);
                }

                #endregion

                if (matchParam.EnableSearchRegion || matchParam.StartDealFuction )
                {
                    dealImage.Dispose();
                }
           

                rows.Dispose();
                cols.Dispose();
                angles.Dispose();
                scores.Dispose();

                return MatchRunStatus.定位正常;
            }
            catch (Exception ex)
            {
                matchResult = new MatchResult(Name);
                return MatchRunStatus.定位异常;
            }
        }


        #region 私有方法
   
        private MatchRunStatus SelectCoordination(HObject img, ref MatchResult matchResult)
        {
         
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
                int hv_Width = matchParam.CryWidth;
                int hv_Height = matchParam.CryHeight;

                hv_ImgWidth.Dispose(); hv_ImgHeight.Dispose();
                HOperatorSet.GetImageSize(img, out hv_ImgWidth, out hv_ImgHeight);
              
           
                hv_WidthRedundancy.Dispose();
                hv_WidthRedundancy = matchParam.WidthRedundancy;
                hv_HeightRedundancy.Dispose();
                hv_HeightRedundancy = matchParam.HeightRedundancy;

                //求出上界限
                hv_RowToUp.Dispose();
                hv_RowToUp = matchParam.MatchBaseLocaRow + hv_HeightRedundancy;
                //求出下界限
                hv_RowToDown.Dispose();
                hv_RowToDown = hv_ImgHeight - (hv_Height- matchParam.MatchBaseLocaRow)- hv_HeightRedundancy;
                //求出左界限
                hv_ColToLeft.Dispose();
                hv_ColToLeft = matchParam.MatchBaseLocaCol  + hv_WidthRedundancy ;
                //求出右界限
                hv_ColToRight.Dispose();
                hv_ColToRight = hv_ImgWidth - (hv_Width - matchParam.MatchBaseLocaCol) - hv_WidthRedundancy;


                hv_Row.Dispose(); hv_Col.Dispose(); hv_Angle.Dispose(); hv_Score.Dispose();
                int removeCount = 0;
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
                    else
                    {
                        matchResult.matchPoint.RemoveAt(i - removeCount);
                        removeCount++;
                    }
                }

              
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
                    return MatchRunStatus.定位边缘剔除异常;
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

                    return MatchRunStatus.定位正常;
                }
            }
            catch
            {
            
                hv_ImgWidth.Dispose();
                hv_ImgHeight.Dispose();
                hv_WidthRedundancy.Dispose();
                hv_HeightRedundancy.Dispose();
                hv_RowToUp.Dispose();
                hv_RowToDown.Dispose();
                hv_ColToLeft.Dispose();
                hv_ColToRight.Dispose();


                return MatchRunStatus.定位边缘剔除异常;
            }
        }
        #region 排序晶粒
        //private InspectRunStatus Sort_Shape_Coordination(ref MatchResult matchResult, out HTuple AlignedObjinEachRow, out HTuple AlignedObjInEachCol)
        //{
        //    try
        //    {
        //        AlignedObjinEachRow = new HTuple();
        //        AlignedObjInEachCol = new HTuple();

        //        HTuple hv_Row = new HTuple();
        //        HTuple hv_Col = new HTuple();
        //        HTuple hv_Angle = new HTuple();
        //        HTuple hv_Score = new HTuple();
        //        HTuple AlignedRowNum =new HTuple();
        //        HTuple AlignedColNum = new HTuple();


        //        HTuple hv_RowIndices = new HTuple();
        //        HTuple hv_ColIndices = new HTuple();
        //        HTuple hv_Temp = new HTuple();
        //        //初步排序后
        //        HTuple hv_RowSort = new HTuple();
        //        HTuple hv_ColSort = new HTuple();
        //        HTuple hv_AngleSort = new HTuple();
        //        HTuple hv_ScoreSort = new HTuple();

        //        HTuple hv_RowSortTemp = new HTuple();
        //        HTuple hv_ColSortTemp = new HTuple();
        //        HTuple hv_r = new HTuple();
        //        HTuple hv_RowFirstIndex = new HTuple();
        //        HTuple hv_c = new HTuple();
        //        HTuple hv_ColFirstIndex = new HTuple();
        //        HTuple hv_Index = new HTuple();
        //        HTuple hv_left = new HTuple();
        //        HTuple hv_Top = new HTuple();
        //        HTuple hv_Index2 = new HTuple();

        //        if (matchParam.SortType == (int)SortType.SortByRow)
        //        {
        //            #region 行排序
        //            //先按行坐标做整体排序，得到排序的下标
        //            hv_RowIndices.Dispose();
        //            HOperatorSet.TupleSortIndex(matchResult.Rows, out hv_RowIndices);

        //            //得到新的各个参数的排序之后的值
        //            hv_RowSort.Dispose();
        //            HOperatorSet.TupleSelect(matchResult.Rows, hv_RowIndices, out hv_RowSort);
        //            hv_ColSort.Dispose();
        //            HOperatorSet.TupleSelect(matchResult.Columns, hv_RowIndices, out hv_ColSort);
        //            hv_AngleSort.Dispose();
        //            HOperatorSet.TupleSelect(matchResult.Phis, hv_RowIndices, out hv_AngleSort);
        //            hv_ScoreSort.Dispose();
        //            HOperatorSet.TupleSelect(matchResult.Scores, hv_RowIndices, out hv_ScoreSort);

        //            hv_r = 1;
        //            hv_RowFirstIndex = 0;
        //            //相邻两个行差值不能大于设定值，同时当前值也不能大于第一个行坐标的设定高度值
        //            for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(matchResult.Rows.TupleLength())) - 2); hv_Index = (int)hv_Index + 1)
        //            {
        //                if ((int)((new HTuple(((hv_RowSort.TupleSelect(hv_Index))).TupleGreater((hv_RowSort.TupleSelect(
        //                    hv_Index + 1)) - matchParam.RowDistance))).TupleAnd(new HTuple(((hv_RowSort.TupleSelect(
        //                    hv_Index + 1))).TupleLess((hv_RowSort.TupleSelect(hv_RowFirstIndex)) + matchParam.RowMaxDistance)))) != 0)
        //                {
        //                    HTuple temp;
        //                    HOperatorSet.TupleAdd(hv_r, 1, out temp);
        //                    hv_r.Dispose();
        //                    hv_r = temp;
        //                }
        //                else
        //                {
        //                    HTuple temp;
        //                    HOperatorSet.TupleConcat(AlignedObjinEachRow, hv_r, out temp);
        //                    AlignedObjinEachRow.Dispose();
        //                    AlignedObjinEachRow = temp;
        //                    hv_r = 1;
        //                    hv_RowFirstIndex = hv_Index + 1;
        //                }
        //            }
        //            HTuple AlignedObjinEachRowTemp;
        //            HOperatorSet.TupleConcat(AlignedObjinEachRow, hv_r, out AlignedObjinEachRowTemp);
        //            AlignedObjinEachRow.Dispose();
        //            AlignedObjinEachRow = AlignedObjinEachRowTemp;

        //            //得到当前的行列数量
        //            AlignedRowNum.Dispose();
        //            HOperatorSet.TupleLength(AlignedObjinEachRow, out AlignedRowNum);
        //            AlignedColNum.Dispose();
        //            HOperatorSet.TupleMax(AlignedObjinEachRow, out AlignedColNum);


        //            hv_left = 0;
        //            for (hv_Index2 = 0; (int)hv_Index2 <= (int)((new HTuple(AlignedObjinEachRow.TupleLength())) - 1); hv_Index2 = (int)hv_Index2 + 1)
        //            {
        //                hv_ColSortTemp.Dispose();
        //                HOperatorSet.TupleSelectRange(hv_ColSort, hv_left, (hv_left + (AlignedObjinEachRow.TupleSelect(
        //                    hv_Index2))) - 1, out hv_ColSortTemp);
        //                hv_ColIndices.Dispose();
        //                HOperatorSet.TupleSortIndex(hv_ColSortTemp, out hv_ColIndices);
        //                HTuple hv_ColIndicesTemp;
        //                HOperatorSet.TupleAdd(hv_ColIndices, hv_left, out hv_ColIndicesTemp);
        //                hv_ColIndices.Dispose();
        //                hv_ColIndices = hv_ColIndicesTemp;
        //                hv_Temp.Dispose();
        //                HOperatorSet.TupleSelect(hv_RowSort, hv_ColIndices, out hv_Temp);
        //                HTuple hv_RowTemp;
        //                HOperatorSet.TupleConcat(hv_Row, hv_Temp, out hv_RowTemp);
        //                hv_Row.Dispose();
        //                hv_Row = hv_RowTemp;
        //                hv_Temp.Dispose();
        //                HOperatorSet.TupleSelect(hv_ColSort, hv_ColIndices, out hv_Temp);
        //                HTuple hv_ColTemp;
        //                HOperatorSet.TupleConcat(hv_Col, hv_Temp, out hv_ColTemp);
        //                hv_Col.Dispose();
        //                hv_Col = hv_ColTemp;
        //                hv_Temp.Dispose();
        //                HOperatorSet.TupleSelect(hv_AngleSort, hv_ColIndices, out hv_Temp);
        //                HTuple hv_AngleTemp;
        //                HOperatorSet.TupleConcat(hv_Angle, hv_Temp, out hv_AngleTemp);
        //                hv_Angle.Dispose();
        //                hv_Angle = hv_AngleTemp;
        //                hv_Temp.Dispose();
        //                HOperatorSet.TupleSelect(hv_ScoreSort, hv_ColIndices, out hv_Temp);
        //                HTuple hv_ScoreTemp;
        //                HOperatorSet.TupleConcat(hv_Score, hv_Temp, out hv_ScoreTemp);
        //                hv_Score.Dispose();
        //                hv_Score = hv_ScoreTemp;
        //                HTuple hv_leftTemp;
        //                HOperatorSet.TupleAdd(hv_left, AlignedObjinEachRow.TupleSelect(hv_Index2), out hv_leftTemp);
        //                hv_left.Dispose();
        //                hv_left = hv_leftTemp;

        //                matchResult.Rows.Dispose();
        //                matchResult.Rows = hv_Row;
        //                matchResult.Columns.Dispose();
        //                matchResult.Columns = hv_Col;
        //                matchResult.Phis.Dispose();
        //                matchResult.Phis = hv_Angle;
        //                matchResult.Scores.Dispose();
        //                matchResult.Scores = hv_Score;
        //                matchResult.SortedRowNum.Dispose();
        //                matchResult.SortedRowNum = AlignedRowNum;
        //                matchResult.SortedColumnNum.Dispose();
        //                matchResult.SortedColumnNum = AlignedColNum;

        //            }
        //            for (int i = 0; i < hv_Row.Length; i++)
        //            {
        //                matchResult.DRows.Add(hv_Row[i]);
        //                matchResult.DColumns.Add(hv_Col[i]);
        //                matchResult.DPhis.Add(hv_Angle[i]);
        //                matchResult.DScores.Add(hv_Score[i]);
        //            }

        //            matchResult.AlignedObjNuminRow.Clear();
        //            for (int i = 0; i < AlignedRowNum; i++)
        //            {
        //                matchResult.AlignedObjNuminRow.Add(AlignedObjinEachRow[i]);
        //            }
        //            #endregion
        //        }
        //        else if (matchParam.SortType == (int)SortType.SortByCol)
        //        {
        //            #region 列排序
        //            //先按列坐标做整体排序，得到排序的下标
        //            hv_ColIndices.Dispose();
        //            HOperatorSet.TupleSortIndex(matchResult.Columns, out hv_ColIndices);

        //            //得到新的各个参数的排序之后的值
        //            hv_RowSort.Dispose();
        //            HOperatorSet.TupleSelect(matchResult.Rows, hv_ColIndices, out hv_RowSort);
        //            hv_ColSort.Dispose();
        //            HOperatorSet.TupleSelect(matchResult.Columns, hv_ColIndices, out hv_ColSort);
        //            hv_AngleSort.Dispose();
        //            HOperatorSet.TupleSelect(matchResult.Phis, hv_ColIndices, out hv_AngleSort);
        //            hv_ScoreSort.Dispose();
        //            HOperatorSet.TupleSelect(matchResult.Scores, hv_ColIndices, out hv_ScoreSort);

        //            hv_c = 1;
        //            hv_ColFirstIndex = 0;
        //            //相邻两个列差值不能大于设定值，同时当前值也不能大于第一个列坐标的一定设定高度值
        //            for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(matchResult.Columns.TupleLength())) - 2); hv_Index = (int)hv_Index + 1)
        //            {
        //                if ((int)((new HTuple(((hv_ColSort.TupleSelect(hv_Index))).TupleGreater((hv_ColSort.TupleSelect(
        //                    hv_Index + 1)) - matchParam.ColDistance))).TupleAnd(new HTuple(((hv_ColSort.TupleSelect(
        //                    hv_Index + 1))).TupleLess((hv_ColSort.TupleSelect(hv_ColFirstIndex)) + matchParam.ColMaxDistance)))) != 0)
        //                {
        //                    HTuple hv_cTemp;
        //                    HOperatorSet.TupleAdd(hv_c, 1, out hv_cTemp);
        //                    hv_c.Dispose();
        //                    hv_c = hv_cTemp;
        //                }
        //                else
        //                {
        //                    HTuple temp;
        //                    HOperatorSet.TupleConcat(AlignedObjInEachCol, hv_c, out temp);
        //                    AlignedObjInEachCol.Dispose();
        //                    AlignedObjInEachCol = temp;
        //                    hv_c = 1;
        //                    hv_ColFirstIndex = hv_Index + 1;
        //                }
        //            }
        //            HTuple AlignedObjInEachColTemp;
        //            HOperatorSet.TupleConcat(AlignedObjInEachCol, hv_c, out AlignedObjInEachColTemp);
        //            AlignedObjInEachCol.Dispose();
        //            AlignedObjInEachCol = AlignedObjInEachColTemp;

        //            //得到当前的行列数量
        //            AlignedColNum.Dispose();
        //            HOperatorSet.TupleLength(AlignedObjInEachCol, out AlignedColNum);
        //            AlignedRowNum.Dispose();
        //            HOperatorSet.TupleMax(AlignedObjInEachCol, out AlignedRowNum);

        //            hv_Top = 0;
        //            for (hv_Index2 = 0; (int)hv_Index2 <= (int)((new HTuple(AlignedObjInEachCol.TupleLength())) - 1); hv_Index2 = (int)hv_Index2 + 1)
        //            {
        //                hv_RowSortTemp.Dispose();
        //                HOperatorSet.TupleSelectRange(hv_RowSort, hv_Top, (hv_Top + (AlignedObjInEachCol.TupleSelect(
        //                    hv_Index2))) - 1, out hv_RowSortTemp);
        //                hv_RowIndices.Dispose();
        //                HOperatorSet.TupleSortIndex(hv_RowSortTemp, out hv_RowIndices);
        //                HTuple hv_RowIndicesTemp;
        //                HOperatorSet.TupleAdd(hv_RowIndices, hv_Top, out hv_RowIndicesTemp);
        //                hv_RowIndices.Dispose();
        //                hv_RowIndices = hv_RowIndicesTemp;
        //                hv_Temp.Dispose();
        //                HOperatorSet.TupleSelect(hv_RowSort, hv_RowIndices, out hv_Temp);
        //                HTuple hv_RowTemp;
        //                HOperatorSet.TupleConcat(hv_Row, hv_Temp, out hv_RowTemp);
        //                hv_Row.Dispose();
        //                hv_Row = hv_RowTemp;
        //                hv_Temp.Dispose();
        //                HOperatorSet.TupleSelect(hv_ColSort, hv_RowIndices, out hv_Temp);
        //                HTuple hv_ColTemp;
        //                HOperatorSet.TupleConcat(hv_Col, hv_Temp, out hv_ColTemp);
        //                hv_Col.Dispose();
        //                hv_Col = hv_ColTemp;
        //                hv_Temp.Dispose();
        //                HOperatorSet.TupleSelect(hv_AngleSort, hv_RowIndices, out hv_Temp);
        //                HTuple hv_AngleTemp;
        //                HOperatorSet.TupleConcat(hv_Angle, hv_Temp, out hv_AngleTemp);
        //                hv_Angle.Dispose();
        //                hv_Angle = hv_AngleTemp;
        //                hv_Temp.Dispose();
        //                HOperatorSet.TupleSelect(hv_ScoreSort, hv_RowIndices, out hv_Temp);
        //                HTuple hv_ScoreTemp;
        //                HOperatorSet.TupleConcat(hv_Score, hv_Temp, out hv_ScoreTemp);
        //                hv_Score.Dispose();
        //                hv_Score = hv_ScoreTemp;
        //                HTuple hv_TopTemp;
        //                HOperatorSet.TupleAdd(hv_Top, AlignedObjInEachCol.TupleSelect(hv_Index2), out hv_TopTemp);
        //                hv_Top.Dispose();
        //                hv_Top = hv_TopTemp;

        //                matchResult.Rows.Dispose();
        //                matchResult.Rows = hv_Row;
        //                matchResult.Columns.Dispose();
        //                matchResult.Columns = hv_Col;
        //                matchResult.Phis.Dispose();
        //                matchResult.Phis = hv_Angle;
        //                matchResult.Scores.Dispose();
        //                matchResult.Scores = hv_Score;
        //                matchResult.SortedRowNum.Dispose();
        //                matchResult.SortedRowNum = AlignedRowNum;
        //                matchResult.SortedColumnNum.Dispose();
        //                matchResult.SortedColumnNum = AlignedColNum;

        //            }
        //            for (int i = 0; i < hv_Row.Length; i++)
        //            {
        //                matchResult.DRows.Add(hv_Row[i]);
        //                matchResult.DColumns.Add(hv_Col[i]);
        //                matchResult.DPhis.Add(hv_Angle[i]);
        //            }

        //            matchResult.AlignedObjNuminCol.Clear();
        //            for (int i = 0; i < AlignedColNum; i++)
        //            {
        //                matchResult.AlignedObjNuminCol.Add(AlignedColNum[i]);
        //            }
        //            #endregion
        //        }


        //        hv_RowIndices.Dispose();
        //        hv_ColIndices.Dispose();
        //        hv_Temp.Dispose();
        //        hv_RowSort.Dispose();
        //        hv_ColSort.Dispose();
        //        hv_AngleSort.Dispose();
        //        hv_ScoreSort.Dispose();
        //        hv_RowSortTemp.Dispose();
        //        hv_ColSortTemp.Dispose();
        //        hv_r.Dispose();
        //        hv_RowFirstIndex.Dispose();
        //        hv_c.Dispose();
        //        hv_ColFirstIndex.Dispose();
        //        hv_Index.Dispose();
        //        hv_left.Dispose();
        //        hv_Top.Dispose();
        //        hv_Index2.Dispose();

        //        return InspectRunStatus.检测正常;

        //    }
        //    catch (Exception ex)
        //    {
        //        AlignedObjinEachRow = 0;
        //        AlignedObjInEachCol = 0;
        //        return InspectRunStatus.匹配排序异常;
        //    }
        //}
        #endregion
        private bool InitParam()
        {

            XmlSerializer xs = new XmlSerializer(typeof(MatchParam));

            if (File.Exists(matchParamDir + "\\" + paramFileName))
            {
                using (Stream stream = new FileStream(matchParamDir + "\\" + paramFileName, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    matchParam = xs.Deserialize(stream) as MatchParam;
                    stream.Close();
                }
            }
            else
            {
                matchParam = new MatchParam();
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
            if (matchParam.EnableSearchRegion)
            {
                if (File.Exists(matchParamDir + "\\SearchRegion.hobj"))
                {
                    matchParam.SearchRegion.Dispose();
                    HOperatorSet.ReadRegion(out matchParam.SearchRegion, matchParamDir + "\\SearchRegion.hobj");
                }
            }
            if (matchParam.EnalbeAffineRegion)
            {
                if (File.Exists(matchParamDir + "\\AffineRegion.hobj"))
                {
                    matchParam.AffineRegion.Dispose();
                    HOperatorSet.ReadRegion(out matchParam.AffineRegion, matchParamDir + "\\AffineRegion.hobj");
                }
            }
            return true;
           
        }

        public override void SaveModelID()
        {
            if (matchParam.ModelID.Length>0)
            {
                HOperatorSet.WriteShapeModel(matchParam.ModelID, matchParamDir + "\\" + "Model.shm");
            }
          
        }

      


        #endregion
    }
}
