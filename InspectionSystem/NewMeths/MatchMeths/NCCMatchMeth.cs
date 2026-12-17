using HalconDotNet;
using PublicFuctionMeth;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace InspectionSystem.MatchMeths
{
    public class NCCMatchParam : MatchItemParam
    {

        public NCCMatchParam(int color) : base(color) { }

        public NCCMatchParam() { }

      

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

        public bool useAutoAngleSteps = true;
        public bool useAutoContrast = true;
        public bool useAutoMinSize = true;
        public bool useAutoMinContrast = true;
        #endregion



        public void DisposeData()
        {
           
            HOperatorSet.ClearNccModel(ModelID);
            ModelID.Dispose();

        }

    }
    public class NCCMatchMeth :MatchItem
    {
        public NCCMatchMeth(string InspectRegionPath,string name):base(InspectRegionPath, name)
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
        public NCCMatchMeth(string InspectRegionPath, string name, bool flag) : base(InspectRegionPath, name, flag)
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
        public string paramFileName = "NCMatchParam.xml";

        /// <summary>
        /// 主匹配参数
        /// </summary>
        public NCCMatchParam matchParam = new NCCMatchParam();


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
                XmlSerializer xs = new XmlSerializer(typeof(NCCMatchParam));
              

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
        /// <summary>
        /// 匹配
        /// </summary>
        /// <param name="img"></param>
        /// <param name="outlineRegion"></param>
        /// <param name="InspectName"></param>
        /// <param name="matchResult"></param>
        /// <returns></returns>
        public override MatchRunStatus StartMatch(List<HObject> imgs, ref MatchResult matchResult)
        {
            HTuple channelNum = new HTuple();
            HObject foundedRegion;
            HOperatorSet.GenEmptyObj(out foundedRegion);
            try
            {
                if (imgs.Count > matchParam.ImageIndex)
                {
                    channelNum.Dispose();
                    HOperatorSet.CountChannels(imgs[matchParam.ImageIndex], out channelNum);
                    SW_time.Restart();
                    matchResult.Rows.Dispose(); matchResult.Columns.Dispose(); matchResult.Phis.Dispose(); matchResult.Scores.Dispose();
                    if (channelNum >= 3)
                    {
                        if (matchParam.IsUse)
                        {
                            if (ColorMatch(imgs[matchParam.ImageIndex], matchParam, ref matchResult, foundedRegion) != MatchRunStatus.定位正常)
                            {
                                return MatchRunStatus.定位异常;
                            }
                        }
                     
                    }
                    else
                    {
                        if (matchParam.IsUse)
                        {
                            if (GrayMatch(imgs[matchParam.ImageIndex], matchParam, ref matchResult, foundedRegion) != MatchRunStatus.定位正常)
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
                            //模板在图像左上角的坐标,,先确认好每个检测项的模板原点坐标
                          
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
                else
                {
                    return MatchRunStatus.定位参数未设置正确图像索引;
                }
            }
            catch
            {
                matchResult = new MatchResult();
                return MatchRunStatus.定位异常;
            }
            finally
            {
                channelNum.Dispose();
                foundedRegion.Dispose();
            }
        }
        public override MatchRunStatus StartMatchOnly(List<HObject> imgs, ref MatchResult matchResult)
        {
            HTuple channelNum = new HTuple();
            HObject foundedRegion;
            HOperatorSet.GenEmptyObj(out foundedRegion);
            try
            {
                if (imgs.Count > matchParam.ImageIndex)
                {
                    channelNum.Dispose();
                    HOperatorSet.CountChannels(imgs[matchParam.ImageIndex], out channelNum);
                    SW_time.Restart();
                    matchResult.Rows.Dispose(); matchResult.Columns.Dispose(); matchResult.Phis.Dispose(); matchResult.Scores.Dispose();
                    if (channelNum >= 3)
                    {
                        if (matchParam.IsUse)
                        {
                            if (ColorMatch(imgs[matchParam.ImageIndex], matchParam, ref matchResult, foundedRegion) != MatchRunStatus.定位正常)
                            {
                                return MatchRunStatus.定位异常;
                            }
                        }

                    }
                    else
                    {
                        if (matchParam.IsUse)
                        {
                            if (GrayMatch(imgs[matchParam.ImageIndex], matchParam, ref matchResult, foundedRegion) != MatchRunStatus.定位正常)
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
                else
                {
                    return MatchRunStatus.定位参数未设置正确图像索引;
                }
            }
            catch
            {
                matchResult = new MatchResult();
                return MatchRunStatus.定位异常;
            }
            finally
            {
                channelNum.Dispose();
                foundedRegion.Dispose();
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
                        if (ColorMatch(img, matchParam, ref matchResult,  foundedRegion) != MatchRunStatus.定位正常)
                        {
                            return MatchRunStatus.定位异常;
                        }
                    }
                }
                else
                {
                    if (matchParam.IsUse)
                    {
                        if (GrayMatch(img, matchParam, ref matchResult,  foundedRegion) != MatchRunStatus.定位正常)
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
                        if (ColorMatch(img, matchParam, ref matchResult, foundedRegion) != MatchRunStatus.定位正常)
                        {
                            return MatchRunStatus.定位异常;
                        }
                    }
                  
                }
                else
                {
                    if (matchParam.IsUse)
                    {
                        if (GrayMatch(img, matchParam, ref matchResult, foundedRegion) != MatchRunStatus.定位正常)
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


        public override MatchRunStatus StartMatchOutAffineRegion(HObject img, ref MatchResult matchResult, string matchReultType, out HObject affineRegion, double AngleStartRad = 0, double AngleExtentRad = 0, int numMatches = 0, double score = 0)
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
                        if (ColorMatch(dealImage, matchParam, ref matchResult,  foundedRegion) != MatchRunStatus.定位正常)
                        {
                            return MatchRunStatus.定位异常;
                        }
                    }
             


                }
                else
                {
                    if (matchParam.IsUse)
                    {
                        if (GrayMatch(dealImage, matchParam, ref matchResult,  foundedRegion) != MatchRunStatus.定位正常)
                        {
                            return MatchRunStatus.定位异常;
                        }
                    }
                
                }
                if (matchParam.EnalbeAffineRegion)
                {
                    HTuple hom2d = new HTuple();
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
            HTuple hv_ImgWidth = new HTuple(), hv_ImgHeight = new HTuple();
            int hv_Width = matchParam.CryWidth;
            int hv_Height = matchParam.CryHeight;
            area = new HObject();

            hv_ImgWidth.Dispose(); hv_ImgHeight.Dispose();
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
            HOperatorSet.GetNccModelRegion(out modelRegion, matchParam.ModelID);

            //HOperatorSet.WriteRegion(modelRegion, "C:\\1.hobj");
            return modelRegion;
        }

        public override bool DealImage(HObject img, MatchItemParam param, out HObject dealImage)
        {
            dealImage = new HObject();
            if (param is MatchItemParam)
            {
                MatchItemParam mParam = param as MatchItemParam;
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


        [HandleProcessCorruptedStateExceptions]
        private MatchRunStatus ColorMatch(HObject img, NCCMatchParam matchParam, ref MatchResult matchResult,HObject FoundedArea, double AngleStartRad = 0, double AngleExtentRad = 0, double numMatches = 0, double score = 0)
        {
            try
            {
                HObject dealImage = new HObject();
                HObject matchImg = new HObject();

                #region 预处理

                dealImage.Dispose();
                if (!DealImage(img, matchParam, out dealImage))
                {
                    dealImage = img;
                }
              
                #endregion

                int hv_Width = matchParam.CryWidth;
                int hv_Height = matchParam.CryHeight;

                HObject matchRectangle = new HObject();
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
                    score = matchParam.ScoreThd;
                }

                HOperatorSet.FindNccModel(matchImg, matchParam.ModelID, AngleStartRad, AngleExtentRad, score, numMatches, matchParam.MaxOverlap, "true", 0, out rows, out cols, out angles, out scores);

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


                matchRectangle.Dispose();
                if (matchParam.StartDealFuction)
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

                matchResult = new MatchResult();
                return MatchRunStatus.定位异常;
            }
        }
        [HandleProcessCorruptedStateExceptions]
        private MatchRunStatus GrayMatch(HObject img, NCCMatchParam matchParam, ref MatchResult matchResult, HObject FoundedArea,  double AngleStartRad = 0, double AngleExtentRad = 0, double numMatches = 0, double score = 0)
        {
            try
            {
                HObject dealImage = new HObject();
                dealImage.Dispose();
                if (!DealImage(img, matchParam, out dealImage))
                {
                    dealImage = img;
                }



                int hv_Width = matchParam.CryWidth;
                int hv_Height = matchParam.CryHeight;
                HObject matchRectangle = new HObject();


                HTuple rows = new HTuple(), cols = new HTuple(), angles = new HTuple(), scores = new HTuple();
                rows.Dispose(); cols.Dispose(); angles.Dispose(); scores.Dispose();
             
                #region 主定位
                if (matchParam.IsUse)
                {
             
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
                        score = matchParam.ScoreThd;
                    }

                    HOperatorSet.FindNccModel(dealImage, matchParam.ModelID, AngleStartRad, AngleExtentRad, score, matchParam.NumMatches, matchParam.MaxOverlap, "true", 0, out rows, out cols, out angles, out scores);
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

                }
                #endregion
            
              
                if (matchParam.StartDealFuction)
                {
                    dealImage.Dispose();
                }
                matchRectangle.Dispose();

                rows.Dispose();
                cols.Dispose();
                angles.Dispose();
                scores.Dispose();

                return MatchRunStatus.定位正常;
            }
            catch (Exception ex)
            {
                matchResult = new MatchResult();
                return MatchRunStatus.定位异常;
            }
        }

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
                hv_RowToDown = hv_ImgHeight - (hv_Height - matchParam.MatchBaseLocaRow) - hv_HeightRedundancy;
                //求出左界限
                hv_ColToLeft.Dispose();
                hv_ColToLeft = matchParam.MatchBaseLocaCol + hv_WidthRedundancy;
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
        private bool InitParam()
        {

            XmlSerializer xs = new XmlSerializer(typeof(NCCMatchParam));

            if (File.Exists(matchParamDir + "\\" + paramFileName))
            {
                using (Stream stream = new FileStream(matchParamDir + "\\" + paramFileName, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    matchParam = xs.Deserialize(stream) as NCCMatchParam;
                    stream.Close();
                }
            

            }
            else
            {
                initStatus = InitStatus.检测项定位参数文件不存在;
                return false;
            }
            if (File.Exists(matchParamDir + "\\" + "Model.shm"))
            {
                matchParam.ModelID.Dispose();
                HOperatorSet.ReadNccModel(matchParamDir + "\\" + "Model.shm", out matchParam.ModelID);
            }
            else
            {
                initStatus = InitStatus.检测项定位部分未创建;
                return false;
            }
            return true;
        }

        public override void SaveModelID()
        {
            throw new NotImplementedException();
        }

     

        #endregion
    }
}
