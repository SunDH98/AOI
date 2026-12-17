using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using InspectionSystem.MatchMeths;
namespace Measurement
{

    public class Meth_CircularMeasure : CowInspectMethInterface
    {
        public Meth_CircularMeasure(string regionDir, string methName, LogNetD.ILogNet logNet = null)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.圆形检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.圆形检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.圆形检测 + "_" + methName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = regionDir + "\\" + InspectMethType.矩形检测 + "_" + methName;
                baseParam.MethType = InspectMethType.圆形检测;
                baseParam.MethName = methName;
                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                if (logNet != null)
                {
                    this.logNet = logNet;
                }
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.圆形检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.圆形检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;
                if (this.logNet != null)
                {
                    if (this.logNet != null)
                    {
                        logNet.WriteError("方法:" + InspectMethType.圆形检测.ToString() + "_" + methName + "初始化失败");
                        logNet.WriteException(ex);
                    }
                }
            }

        }

        //halcon helper
        HalconWindowHelper halconWindowHelper = new HalconWindowHelper();
        /// <summary>
        /// 检测参数文件路径
        /// </summary>
        public string InspectParamFilePath;

        /// <summary>
        /// 判断参数文件路径
        /// </summary>
        public string JudgeParamFilePath;

        /// <summary>
        /// 基础参数文件路径
        /// </summary>
        public string BaseParamFilePath;

        //public string MethorParamFilePath;

        public CircularMeasureBaseParam baseParam = new CircularMeasureBaseParam();
        public CircularMeasureInspectParam inspectParam = new CircularMeasureInspectParam();
        public CircularMeasureJudgeParam judgeParam = new CircularMeasureJudgeParam();

        public LogNetD.ILogNet logNet;

        public InitStatus initStatus;

        //量测系统参数,由检测台类获取
        [XmlIgnore]
        private InspectSystemParam inspectSystemParam = new InspectSystemParam();
        #region 过渡变量
        double PI = 3.1415926535897932384626433832795;
        HObject thresSingleGainRegion;
        HObject thresSingleRegion;
        HObject aimRegion;
        HObject emptyRegion;

        HTuple gainMin, gainMax;
        HTuple num;
        HTuple hv_SkeletonContLength;
        HTuple isEqual;


        double LineRation;
        double breakNum;

        CircularMeasureInspectedInfo InspectedInfo;
        #endregion

        #region 接口方法


        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.矩形检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.矩形检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.矩形检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";

                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("方法:" + InspectMethType.矩形检测 + "_" + baseParam.MethName + "更新路径异常");
                    logNet.WriteException(ex);
                }
                return false;
            }

        }


        public InitStatus GetInitStatus()
        {
            return initStatus;
        }

        public bool InitParam()
        {
            try
            {
                HOperatorSet.GenEmptyObj(out thresSingleGainRegion);
                HOperatorSet.GenEmptyObj(out thresSingleRegion);
                HOperatorSet.GenEmptyObj(out aimRegion);
                HOperatorSet.GenEmptyObj(out emptyRegion);
                inspectParam.MeasureOutputParam = new List<CircleMeasureOutputParam> { new CircleMeasureOutputParam(true, CircleResultDataType.半径, "半径"),
                    new CircleMeasureOutputParam(true, CircleResultDataType.直径, "直径"),
                    new CircleMeasureOutputParam(true, CircleResultDataType.周长, "周长"),
                    new CircleMeasureOutputParam(true, CircleResultDataType.面积, "面积")};
                XmlSerializer xsInspect = new XmlSerializer(typeof(CircularMeasureInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CircularMeasureBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CircularMeasureJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    // Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as CircularMeasureInspectParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法检测参数文件不存在;
                    return false;
                }
                if (File.Exists(JudgeParamFilePath))
                {
                    using (Stream stream = new FileStream(JudgeParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        judgeParam = xsJudge.Deserialize(stream) as CircularMeasureJudgeParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法判断参数文件不存在;
                    return false;
                }
                if (File.Exists(BaseParamFilePath))
                {
                    using (Stream stream = new FileStream(BaseParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        baseParam = xsBase.Deserialize(stream) as CircularMeasureBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("方法参数初始化异常");
                    logNet.WriteException(ex);
                }
                return false;
            }

        }

        public bool SaveParam(InspectParam inspectParam = null, JudgeParam judgeParam = null, BaseParam baseParam = null)
        {
            try
            {
                if (inspectParam != null)
                {
                    if (inspectParam is CircularMeasureInspectParam)
                    {
                        this.inspectParam = inspectParam as CircularMeasureInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is CircularMeasureJudgeParam)
                    {
                        this.judgeParam = judgeParam as CircularMeasureJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is CircularMeasureBaseParam)
                    {
                        this.baseParam = baseParam as CircularMeasureBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(CircularMeasureInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CircularMeasureJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CircularMeasureBaseParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xsInspect.Serialize(stream, this.inspectParam);
                    stream.Close();
                }
                using (Stream stream = new FileStream(JudgeParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                {

                    xsJudge.Serialize(stream, this.judgeParam);
                    stream.Close();
                }
                using (Stream stream = new FileStream(BaseParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                {

                    xsBase.Serialize(stream, this.baseParam);
                    stream.Close();
                }

                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("方法参数保存异常");
                    logNet.WriteException(ex);
                }
                return false;
            }
        }


        public bool StartInspect(HObject img, MatchResultCol matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {

            Inspect(img, regionParam, ref inspectResult, ref commonDatas, runMode);
            return true;
        }


        public InspectParam GetInspectParam()
        {
            return inspectParam;
        }

        public JudgeParam GetJudgeParam()
        {
            return judgeParam;
        }

        public BaseParam GetBaseParam()
        {
            return baseParam;
        }

        public void SetSysParam(InspectSystemParam sys)
        {
            inspectSystemParam.MeasureSystemScale = sys.MeasureSystemScale;
            inspectSystemParam.CamerePixRatio = sys.CamerePixRatio;
        }
        public bool DeleteParamFile()
        {
            try
            {
                string filePath = InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"));
                if (Directory.Exists(filePath))
                {
                    Directory.Delete(filePath, true);
                }
            }
            catch (Exception ex)
            {

                return false;
            }
            return true;
        }
        public void DisposeData()
        {
            if (thresSingleGainRegion != null)
                thresSingleGainRegion.Dispose();
            if (thresSingleRegion != null)
                thresSingleRegion.Dispose();
            if (aimRegion != null)
                aimRegion.Dispose();
            if (emptyRegion != null)
                emptyRegion.Dispose();
            if (gainMin != null)
                gainMin.Dispose();
            if (gainMax != null)
                gainMax.Dispose();
            if (num != null)
                num.Dispose();
            if (hv_SkeletonContLength != null)
                hv_SkeletonContLength.Dispose();
            if (isEqual != null)
                isEqual.Dispose();
        }
        #endregion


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
        /// <summary>
        /// 选择检测的时候的图像通道
        /// </summary>
        /// <param name="ho_oriImg"></param>
        /// <param name="ho_dstImg"></param>
        public void ChoiceImgChanl(HObject ho_oriImg, out HObject ho_dstImg)
        {
            HObject dispImgRed;
            HObject dispImgGreen;
            HObject dispImgBlue;
            HObject dispImgGray;

            HOperatorSet.GenEmptyObj(out ho_dstImg);
            HOperatorSet.GenEmptyObj(out dispImgRed);
            HOperatorSet.GenEmptyObj(out dispImgGreen);
            HOperatorSet.GenEmptyObj(out dispImgBlue);
            HOperatorSet.GenEmptyObj(out dispImgGray);

            dispImgRed.Dispose(); dispImgGreen.Dispose(); dispImgBlue.Dispose(); dispImgGray.Dispose();
            halconWindowHelper.RgbToGray(ho_oriImg, out dispImgRed, out dispImgGreen, out dispImgBlue, out dispImgGray);

            switch (inspectParam.emImgChanl)
            {
                case CircularMeasureInspectParam.ImgChanl.原:
                    ho_dstImg = ho_oriImg.Clone();
                    break;
                case CircularMeasureInspectParam.ImgChanl.灰:
                    ho_dstImg = dispImgGray.Clone();
                    break;
                case CircularMeasureInspectParam.ImgChanl.红:
                    ho_dstImg = dispImgRed.Clone();
                    break;
                case CircularMeasureInspectParam.ImgChanl.绿:
                    ho_dstImg = dispImgGreen.Clone();
                    break;
                case CircularMeasureInspectParam.ImgChanl.蓝:
                    ho_dstImg = dispImgBlue.Clone();
                    break;

                default:
                    ho_dstImg = ho_oriImg.Clone();
                    break;
            }
            dispImgRed.Dispose(); dispImgGreen.Dispose(); dispImgBlue.Dispose(); dispImgGray.Dispose();
        }
        /// <summary>
        /// 运行
        /// </summary>
        /// <param name="img"></param>
        /// <param name="regionParam"></param>
        /// <param name="inspectResult"></param>
        /// <param name="runMode"></param>
        private void Inspect(HObject img, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {
            HObject ho_Contours = null, ho_UnionContors = null;

            double dResultRowCenter = -1;
            double dResultColCenter = -1;
            double dResultRadius = -1;
            string sMsg = "";

            HOperatorSet.GenEmptyObj(out ho_UnionContors);
            HOperatorSet.GenEmptyObj(out ho_Contours);


            try
            {
                if (inspectParam.bisOpenInsp)
                {


                    #region 变量定义
                    //Meth_CircleDistancesInspectedInfo InspectedInfo;

                    HObject emptyRegion;
                    HObject measureItemAfRegion;

                    HObject pointCountorXlD;
                    HObject CircleCountorXLD;

                    HObject MeasureLinePoint;
                    HObject MeasureLineRemovePoint;
                    HObject MeasureLineRegion;
                    HObject MeasureRec;
                    HObject MaskRegion;

                    HOperatorSet.GenEmptyRegion(out emptyRegion);
                    HOperatorSet.GenEmptyObj(out measureItemAfRegion);
                    HOperatorSet.GenEmptyObj(out MeasureLineRemovePoint);
                    HOperatorSet.GenEmptyObj(out MeasureLinePoint);
                    HOperatorSet.GenEmptyObj(out MeasureLineRegion);
                    HOperatorSet.GenEmptyObj(out pointCountorXlD);
                    HOperatorSet.GenEmptyObj(out CircleCountorXLD);
                    HOperatorSet.GenEmptyObj(out MeasureRec);
                    HOperatorSet.GenEmptyObj(out MaskRegion);


                    HTuple imgWidth = new HTuple();
                    HTuple imgHeight = new HTuple();
                    HTuple MeasureHandle = new HTuple();
                    HTuple measureItemRow = new HTuple(), measureItemCol = new HTuple(), measureItemPhi = new HTuple(), measureItemArea = new HTuple();
                    HTuple RowEdgeFirst = new HTuple(), ColEdgeFirst = new HTuple(), AmplitudeFirst = new HTuple();
                    HTuple RowEdgeSecond = new HTuple(), ColEdgeSecond = new HTuple(), AmplitudeSecond = new HTuple();
                    HTuple intraDistance = new HTuple(), interDistance = new HTuple();

                    HTuple RowEdge = new HTuple(), ColEdge = new HTuple(), Amplitude = new HTuple(), distance = new HTuple();

                    HTuple FitCircleRow = new HTuple(), FitCircleCol = new HTuple(), FitCircleRa = new HTuple(), FitCircleStartPhi = new HTuple(), FitCircleEndPhi = new HTuple(), FitCirclePointOrder = new HTuple();

                    HTuple circleDis = new HTuple(), circleDifRow1 = new HTuple(), circleDifRow2 = new HTuple(), circleDifCol1 = new HTuple(), circleDifCol2 = new HTuple();

                    HTuple measureDist = new HTuple();
                    HTuple isEqual = new HTuple();


                    List<HObject> measureImg = new List<HObject>();

                    List<HObject> FitCircleCountor = new List<HObject>();

                    imgWidth.Dispose(); imgHeight.Dispose();
                    HOperatorSet.GetImageSize(img, out imgWidth, out imgHeight);

                    HObject imgR;
                    HObject imgG;
                    HObject imgB;
                    HObject imgGray;
                    halconWindowHelper.RgbToGray(img, out imgR, out imgG, out imgB, out imgGray);
                    measureImg.Add(imgR);
                    measureImg.Add(imgR);
                    measureImg.Add(imgG);
                    measureImg.Add(imgB);
                    measureImg.Add(imgGray);

                    double Circlesdistance = 99;
                    double pixelValue = inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.dCompensation;
                    #endregion

                    DefectRegion processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.圆形检测);
                    for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                    {
                        CryInspectMes Crymes = inspectResult.CryInspectMes[CryIndex];

                        InspectedInfo = new CircularMeasureInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        InspectedInfo.RegionColor = regionParam.RegionColor;
                        InspectedInfo.InspectMethType = baseParam.MethType;
                        InspectedInfo.MethsName = baseParam.MethName;
                        InspectedInfo.RegionName = regionParam.RegionName;
                        //要使用映射后的区域进行检测                       

                        HObject measureRegion = Crymes.AffineRegion;
                        //HTuple Hom2d = Crymes.Homat2D;//

                        HTuple row, col, radius;
                        HOperatorSet.SmallestCircle(measureRegion, out row, out col, out radius);

                        HObject channelImg, reduceImg;
                        ChoiceImgChanl(img, out channelImg);
                        HOperatorSet.ReduceDomain(channelImg, inspectResult.CryInspectMes[CryIndex].CryImg, out reduceImg);
                        channelImg.Dispose();
                        channelImg = reduceImg;
                        if (GetCircularRa(channelImg, regionParam, row, col, radius,
                             ref Crymes, out dResultRowCenter, out dResultColCenter, out dResultRadius, out ho_Contours, out sMsg))
                        {

                            #region OLD
                            //judgeParam.MeasureCircleRow = dResultRowCenter;
                            //judgeParam.MeasureCircleCol = dResultColCenter;
                            //judgeParam.MeasureCircleRadius = dResultRadius;
                            // HTuple selectRow = new HTuple(), selectCol = new HTuple();
                            //#region 生成剔除区域
                            //if (judgeParam.UseMask)
                            //{
                            //    HObject circle;
                            //    HObject circleTran;
                            //    HObject imgReduced;
                            //    HObject mask;




                            //    HOperatorSet.GenCircle(out circle, judgeParam.MeasureCircleRow, judgeParam.MeasureCircleCol, judgeParam.MeasureCircleRadius);
                            //    HOperatorSet.AffineTransRegion(circle, out circleTran, inspectResult.CryInspectMes[CryIndex].Homat2D, "nearest_neighbor");
                            //    processRegion.defectRegionInfos.Add(new DefectRegionInfo(judgeParam.Name + "拟合位置", PreRegionName.中间过程区域, circleTran.Clone()));
                            //    HOperatorSet.ReduceDomain(measureImg[(int)judgeParam.imageType], circleTran, out imgReduced);
                            //    HOperatorSet.Threshold(imgReduced, out mask, judgeParam.ThresMin, judgeParam.ThresMax);
                            //    if (judgeParam.UseMaxRegion)
                            //    {
                            //        circle.Dispose();
                            //        HOperatorSet.Connection(mask, out circle);
                            //        mask.Dispose();
                            //        HOperatorSet.SelectShapeStd(circle, out mask, "max_area", 70);
                            //    }

                            //    if (judgeParam.FillUpRegion)
                            //    {
                            //        HObject tran;
                            //        HOperatorSet.FillUp(mask, out tran);
                            //        mask.Dispose();
                            //        mask = tran;
                            //    }
                            //    if (judgeParam.CircleTran)
                            //    {
                            //        HObject tran;
                            //        HOperatorSet.ShapeTrans(mask, out tran, "inner_circle");
                            //        mask.Dispose();
                            //        mask = tran;
                            //    }
                            //    MaskRegion.Dispose();
                            //    if (judgeParam.DilaSize == 0)
                            //    {
                            //        MaskRegion = mask;
                            //    }
                            //    else if (judgeParam.DilaSize > 0)
                            //    {
                            //        HOperatorSet.DilationCircle(mask, out MaskRegion, judgeParam.DilaSize);
                            //        mask.Dispose();
                            //    }
                            //    else
                            //    {
                            //        HOperatorSet.ErosionCircle(mask, out MaskRegion, Math.Abs(judgeParam.DilaSize));
                            //        mask.Dispose();
                            //    }
                            //    circle.Dispose();
                            //    circleTran.Dispose();
                            //    imgReduced.Dispose();
                            //    processRegion.defectRegionInfos.Add(new DefectRegionInfo(judgeParam.Name + "剔除区域", PreRegionName.中间过程区域, MaskRegion.Clone()));
                            //}
                            //#endregion

                            //foreach (CircularMeasureJudgeParam.MeasureItem measureItem in judgeParam.measureItems)
                            //{
                            //    try
                            //    {
                            //        measureItemAfRegion.Dispose();
                            //        HOperatorSet.AffineTransRegion(measureItem.MeasureRectangle, out measureItemAfRegion, inspectResult.CryInspectMes[CryIndex].Homat2D, "nearest_neighbor");

                            //        HObject tranrec;
                            //        HOperatorSet.Union2(MeasureRec, measureItemAfRegion, out tranrec);
                            //        MeasureRec.Dispose();
                            //        MeasureRec = tranrec;

                            //        measureItemArea.Dispose(); measureItemRow.Dispose(); measureItemCol.Dispose();
                            //        HOperatorSet.AreaCenter(measureItemAfRegion, out measureItemArea, out measureItemRow, out measureItemCol);
                            //        measureItemPhi.Dispose();
                            //        HOperatorSet.RegionFeatures(measureItemAfRegion, "phi", out measureItemPhi);
                            //        MeasureHandle.Dispose();
                            //        HOperatorSet.GenMeasureRectangle2(measureItemRow, measureItemCol, measureItem.Phi, judgeParam.Length1, judgeParam.Length2, imgWidth, imgHeight, "nearest_neighbor", out MeasureHandle);
                            //        RowEdge.Dispose(); ColEdge.Dispose(); Amplitude.Dispose(); distance.Dispose();
                            //        if (judgeParam.PaintGray)
                            //        {

                            //                        HObject paintImg;
                            //            HOperatorSet.PaintRegion(MaskRegion, measureImg[(int)judgeParam.imageType], out paintImg, judgeParam.PaintGrayValue, "fill");
                            //            HOperatorSet.MeasurePos(paintImg, MeasureHandle, judgeParam.Sigma, judgeParam.ThresholdValue, judgeParam.transition.ToString(), judgeParam.pointSelect.ToString(), out RowEdge, out ColEdge, out Amplitude, out distance);
                            //            paintImg.Dispose();
                            //        }
                            //        else
                            //        {
                            //            HOperatorSet.MeasurePos(measureImg[(int)judgeParam.imageType], MeasureHandle, judgeParam.Sigma, judgeParam.ThresholdValue, judgeParam.transition.ToString(), judgeParam.pointSelect.ToString(), out RowEdge, out ColEdge, out Amplitude, out distance);
                            //        }

                            //        #region 移除在剔除区域里面的测量点
                            //        if (judgeParam.UseMask)
                            //        {
                            //            if (RowEdge.Length > 0)
                            //            {
                            //                HTuple index;
                            //                for (int i = 0; i < RowEdge.Length; i++)
                            //                {
                            //                    HOperatorSet.TestRegionPoint(MaskRegion, RowEdge[i], ColEdge[i], out index);
                            //                    if (index == 1)
                            //                    {
                            //                        RowEdge = RowEdge.TupleRemove(i);
                            //                        ColEdge = ColEdge.TupleRemove(i);
                            //                        i--;
                            //                    }
                            //                }
                            //            }
                            //        }
                            //        #endregion
                            //        HObject crossRegion;
                            //        GenCrossRegion(RowEdge, ColEdge, out crossRegion);
                            //        HObject tran3;
                            //        HOperatorSet.Union2(crossRegion, MeasureLinePoint, out tran3);
                            //        MeasureLinePoint.Dispose();
                            //        MeasureLinePoint = tran3;
                            //        crossRegion.Dispose();

                            //        if (RowEdge.Length > judgeParam.PointSelectIndex)
                            //        {
                            //            HTuple tran;
                            //            HOperatorSet.TupleConcat(selectRow, RowEdge[judgeParam.PointSelectIndex - 1], out tran);
                            //            selectRow.Dispose();
                            //            selectRow = tran;

                            //            HTuple tran1;
                            //            HOperatorSet.TupleConcat(selectCol, ColEdge[judgeParam.PointSelectIndex - 1], out tran1);
                            //            selectCol.Dispose();
                            //            selectCol = tran1;
                            //        }
                            //        else if (RowEdge.Length > 0)
                            //        {
                            //            HTuple tran;
                            //            HOperatorSet.TupleConcat(selectRow, RowEdge[RowEdge.Length - 1], out tran);
                            //            selectRow.Dispose();
                            //            selectRow = tran;

                            //            HTuple tran1;
                            //            HOperatorSet.TupleConcat(selectCol, ColEdge[ColEdge.Length - 1], out tran1);
                            //            selectCol.Dispose();
                            //            selectCol = tran1;
                            //        }
                            //    }
                            //    catch (Exception ex)
                            //    {

                            //    }


                            //}

                            //processRegion.defectRegionInfos.Add(new DefectRegionInfo(judgeParam.Name + "测量位置", PreRegionName.中间过程区域, MeasureRec.Clone()));

                            //processRegion.defectRegionInfos.Add(new DefectRegionInfo(judgeParam.Name + "_测量点", PreRegionName.中间过程区域, MeasureLinePoint.Clone()));
                            //FitCircleData circleData = new FitCircleData();
                            //if (selectRow.Length > 3)
                            //{
                            //    pointCountorXlD.Dispose();
                            //    HOperatorSet.GenContourPolygonXld(out pointCountorXlD, selectRow.TupleConcat(selectRow.TupleSelect(0)), selectCol.TupleConcat(selectCol.TupleSelect(0)));

                            //    processRegion.defectRegionInfos.Add(new DefectRegionInfo(judgeParam.Name + "_点初圆", PreRegionName.中间过程区域, pointCountorXlD.Clone()));


                            //    try
                            //    {
                            //        FitCircleRow.Dispose(); FitCircleCol.Dispose(); FitCircleRa.Dispose(); FitCircleStartPhi.Dispose(); FitCircleEndPhi.Dispose(); FitCirclePointOrder.Dispose();
                            //        int ignoreNum = 0;
                            //        if (judgeParam.IgnorePoint > 0)
                            //        {
                            //            ignoreNum = selectRow.Length / judgeParam.IgnorePoint;
                            //        }

                            //        HOperatorSet.FitCircleContourXld(pointCountorXlD, judgeParam.fitCircleMeth.ToString(), -1, 0, ignoreNum, 3, 2, out FitCircleRow, out FitCircleCol, out FitCircleRa, out FitCircleStartPhi, out FitCircleEndPhi, out FitCirclePointOrder);


                            //        CircleCountorXLD.Dispose();

                            //        HOperatorSet.GenCircleContourXld(out CircleCountorXLD, FitCircleRow, FitCircleCol, FitCircleRa, FitCircleStartPhi, FitCircleEndPhi, FitCirclePointOrder, 1);
                            //        FitCircleCountor.Add(CircleCountorXLD.Clone());
                            //        processRegion.defectRegionInfos.Add(new DefectRegionInfo(judgeParam.Name + "_拟合圆", PreRegionName.中间过程区域, CircleCountorXLD.Clone()));

                            //    }
                            //    catch (Exception)
                            //    {

                            //        throw;
                            //    }


                            //}
                            #endregion
                 
                            radius = dResultRadius * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale;

                            InspectedInfo.dResultRowCenter = dResultRowCenter;
                            InspectedInfo.dResultColCenter = dResultColCenter;
                            InspectedInfo.dResultRadius = radius * inspectParam.dCompensation;
                            InspectedInfo.dResultDiameter = InspectedInfo.dResultRadius * 2;
                            InspectedInfo.dResultArea = PI * InspectedInfo.dResultRadius * InspectedInfo.dResultRadius;
                            InspectedInfo.dResultCircumference = PI * InspectedInfo.dResultRadius * 2;

                            InspectedInfo.dResultRadius = Math.Round(InspectedInfo.dResultRadius, inspectParam.nDecimalPlaces);
                            InspectedInfo.dResultDiameter = Math.Round(InspectedInfo.dResultDiameter, inspectParam.nDecimalPlaces);
                            InspectedInfo.dResultArea = Math.Round(InspectedInfo.dResultArea, inspectParam.nDecimalPlaces);
                            InspectedInfo.dResultCircumference = Math.Round(InspectedInfo.dResultCircumference, inspectParam.nDecimalPlaces);
                        }
                        else
                        {
                            //还没想好
                            InspectedInfo.dResultRowCenter = 0;
                            InspectedInfo.dResultColCenter = 0;
                            InspectedInfo.dResultRadius = 0;

                            InspectedInfo.dResultDiameter = 0;
                            InspectedInfo.dResultArea = 0;
                            InspectedInfo.dResultCircumference = 0;
                        }

                        JudgeResult(ref InspectedInfo);

                        foreach (var itemOutput in inspectParam.MeasureOutputParam)
                        {
                            CircleMeasureOutputParam rectParam = new CircleMeasureOutputParam();
                            rectParam.pixelValue = pixelValue;
                            switch (itemOutput.DataType)
                            {
                                case CircleResultDataType.半径:
                                    if (itemOutput.IsOutput == true)
                                    {
                                        rectParam.DataType = itemOutput.DataType;
                                        rectParam.StrOutName = itemOutput.StrOutName;
                                        rectParam.DataValue = InspectedInfo.dResultRadius;
                                        rectParam.JudgeResult = InspectedInfo.RadiusAnalyResult;
                                        rectParam.IsOutput = itemOutput.IsOutput;
                                        rectParam.DataUpperLimit = judgeParam.RadiusJudgeMax;
                                        rectParam.DataLowerLimt = judgeParam.RadiusJudgeMin;
                                        rectParam.StandardValue = itemOutput.StandardValue;
                                        InspectedInfo.list_OutputData.Add(rectParam);
                                    }
                                    break;
                                case CircleResultDataType.直径:
                                    if (itemOutput.IsOutput == true)
                                    {
                                        rectParam.DataType = itemOutput.DataType;
                                        rectParam.StrOutName = itemOutput.StrOutName;
                                        rectParam.DataValue = InspectedInfo.dResultDiameter;
                                        rectParam.JudgeResult = InspectedInfo.DiameterAnalyResult;
                                        rectParam.IsOutput = itemOutput.IsOutput;
                                        rectParam.DataUpperLimit = judgeParam.DiameterJudgeMax;
                                        rectParam.DataLowerLimt = judgeParam.DiameterJudgeMin;
                                        rectParam.StandardValue = itemOutput.StandardValue;
                                        InspectedInfo.list_OutputData.Add(rectParam);
                                    }
                                    break;
                                case CircleResultDataType.周长:
                                    if (itemOutput.IsOutput == true)
                                    {
                                        rectParam.DataType = itemOutput.DataType;
                                        rectParam.StrOutName = itemOutput.StrOutName;
                                        rectParam.DataValue = InspectedInfo.dResultCircumference;
                                        rectParam.JudgeResult = InspectedInfo.CircumferenceAnalyResult;
                                        rectParam.IsOutput = itemOutput.IsOutput;
                                        rectParam.DataUpperLimit = judgeParam.CircumferenceJudgeMax;
                                        rectParam.DataLowerLimt = judgeParam.CircumferenceJudgeMin;
                                        rectParam.StandardValue = itemOutput.StandardValue;
                                        InspectedInfo.list_OutputData.Add(rectParam);
                                    }
                                    break;
                                case CircleResultDataType.面积:
                                    if (itemOutput.IsOutput == true)
                                    {
                                        rectParam.DataType = itemOutput.DataType;
                                        rectParam.StrOutName = itemOutput.StrOutName;
                                        rectParam.DataValue = InspectedInfo.dResultArea;
                                        rectParam.JudgeResult = InspectedInfo.AreaAnalyResult;
                                        rectParam.IsOutput = itemOutput.IsOutput;
                                        rectParam.DataUpperLimit = judgeParam.AreaJudgeMax;
                                        rectParam.DataLowerLimt = judgeParam.AreaJudgeMin;
                                        rectParam.StandardValue = itemOutput.StandardValue;
                                        InspectedInfo.list_OutputData.Add(rectParam);
                                    }
                                    break;
                                default:
                                    break;
                            }
                        }
                        inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);

                        //检测晶粒信息
                        inspectResult.CryInspectMes[CryIndex] = Crymes;
                    }
                }
                if (ho_Contours != null)
                    ho_Contours.Dispose();
                if (ho_UnionContors != null)
                    ho_UnionContors.Dispose();

            }
            catch (Exception ex)
            {
                ho_Contours.Dispose();
                ho_UnionContors.Dispose();

                if (logNet != null)
                {
                    logNet.WriteError(InspectAbnormal.矩形检测异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                    logNet.WriteException(ex);
                }
            }
        }

        private void GenCrossRegion(HTuple centerRow, HTuple centerCol, out HObject crossRegion)
        {
            crossRegion = new HObject();
            HObject crossXLD = new HObject();
            HObject itemCrossRegion = new HObject();
            HTuple Rows = new HTuple(), Cols = new HTuple();

            HOperatorSet.GenEmptyObj(out crossXLD);
            HOperatorSet.GenEmptyObj(out crossRegion);
            HOperatorSet.GenEmptyObj(out itemCrossRegion);

            for (int i = 0; i < centerRow.Length; i++)
            {
                crossXLD.Dispose();
                HOperatorSet.GenCrossContourXld(out crossXLD, centerRow[i], centerCol[i], 5, 0.785398);
                Rows.Dispose(); Cols.Dispose();
                HOperatorSet.GetContourXld(crossXLD, out Rows, out Cols);
                itemCrossRegion.Dispose();
                HOperatorSet.GenRegionPolygon(out itemCrossRegion, Rows, Cols);
                HObject tran;
                HOperatorSet.Union2(crossRegion, itemCrossRegion, out tran);
                crossRegion.Dispose();
                crossRegion = tran;
            }


            Rows.Dispose();
            Cols.Dispose();
            crossXLD.Dispose();
            itemCrossRegion.Dispose();
        }




        private bool GetCircularRa(HObject ho_ImageReduced, RegionParam regionParam, HTuple hv_RowCenter, HTuple hv_ColCenter, HTuple hv_Radius,
            ref CryInspectMes inspectCryMes, out double dResultRowCenter, out double dResultColCenter, out double dResultRadius, out HObject ho_Contour, out string sMsg)
        {
            sMsg = "";
            HObject ho_Contours = null;
            HObject CircleCountorXLD;
            HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Parameter = new HTuple(), hv_ParameterLen;
            HObject hoCross = null;
            HObject ho_reduceImg, ho_reduceRegionTh, ho_reduceRegionFillUp, ho_reduceRegionFillUpDilation;
            HOperatorSet.GenEmptyObj(out ho_Contour);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out hoCross);
            HOperatorSet.GenEmptyObj(out CircleCountorXLD);
            HTuple FitCircleRow = new HTuple(), FitCircleCol = new HTuple(), FitCircleRa = new HTuple(), FitCircleStartPhi = new HTuple(), FitCircleEndPhi = new HTuple(), FitCirclePointOrder = new HTuple();

            HTuple hv_MetrologyCirIndicese;
            HTuple hv_rowCente, hv_colCenter, hv_radius;

            DefectRegion processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.圆形检测);

            if (inspectParam.isOpenKernal)
            {
                HOperatorSet.Emphasize(ho_ImageReduced, out ho_ImageReduced, inspectParam.kernal, inspectParam.kernal, 1);
            }

            if (inspectParam.isOpenOverPaintIN && inspectParam.emImgChanl != CircularMeasureInspectParam.ImgChanl.原)
            {
                HOperatorSet.Threshold(ho_ImageReduced, out ho_reduceRegionTh, inspectParam.ExtractThMinIN, inspectParam.ExtractThMaxIN);
                HOperatorSet.ClosingCircle(ho_reduceRegionTh, out ho_reduceRegionTh, inspectParam.OverPaintClosingKernalIN);
                HOperatorSet.FillUp(ho_reduceRegionTh, out ho_reduceRegionFillUp);
                if (inspectParam.isOpenOverPaintDilationIN)
                {
                    HOperatorSet.DilationCircle(ho_reduceRegionFillUp, out ho_reduceRegionFillUpDilation, inspectParam.OverPaintDilationKernalIN);
                    HOperatorSet.OverpaintRegion(ho_ImageReduced, ho_reduceRegionFillUpDilation, inspectParam.OverPaintThIN, "fill");
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("喷涂膨胀区域", PreRegionName.测量区域, ho_reduceRegionFillUpDilation.Clone()));
                }
                else
                {
                    HOperatorSet.OverpaintRegion(ho_ImageReduced, ho_reduceRegionFillUp, inspectParam.OverPaintThIN, "fill");
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("喷涂区域", PreRegionName.测量区域, ho_reduceRegionFillUp.Clone()));
                }

            }
            try
            {
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                HOperatorSet.AddMetrologyObjectGeneric(hv_MetrologyHandle, "circle", ((hv_RowCenter.TupleConcat(
                    hv_ColCenter))).TupleConcat(hv_Radius),
                    inspectParam.MeasureLen1, inspectParam.MeasureLen2, inspectParam.MeasureSigma, inspectParam.MeasureThreshold,
                     new HTuple(), new HTuple(),
                    out hv_Index);
                string transition = "all";
                string select = "all";
                switch (inspectParam.MeasureTransition)
                {
                    case measureCir_transition.所有:
                        transition = CirTypeMeasureTransition.all.ToString();
                        break;
                    case measureCir_transition.亮到暗:
                        transition = CirTypeMeasureTransition.negative.ToString();
                        break;
                    case measureCir_transition.暗到亮:
                        transition = CirTypeMeasureTransition.positive.ToString();
                        break;
                    default:
                        transition = CirTypeMeasureTransition.uniform.ToString();
                        break;
                }
                switch (inspectParam.MeasureSelect)
                {
                    case measureCir_select.所有:
                        select = CirTypeMeasureSelect.all.ToString();
                        break;
                    case measureCir_select.第一个:
                        select = CirTypeMeasureSelect.first.ToString();
                        break;
                    case measureCir_select.最后一个:
                        select = CirTypeMeasureSelect.last.ToString();
                        break;
                    default:
                        select = CirTypeMeasureSelect.all.ToString();
                        break;
                }
                HOperatorSet.SmallestCircle(inspectCryMes.AffineRegion.Clone(), out hv_rowCente, out hv_colCenter, out hv_radius);


                HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, hv_rowCente, hv_colCenter, hv_radius, inspectParam.MeasureLen1, inspectParam.MeasureLen2, inspectParam.MeasureSigma, inspectParam.MeasureThreshold,
                                new HTuple(), new HTuple(), out hv_MetrologyCirIndicese);


                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition", transition);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select", select);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score", inspectParam.MeasureMinScore);

                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "num_measures", inspectParam.calipersNum);


                HOperatorSet.ApplyMetrologyModel(ho_ImageReduced, hv_MetrologyHandle);

                //获取当前的结果轮廓
                ho_Contour.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_Contour, hv_MetrologyHandle,
                    hv_Index, "all", 1.5);


                if (false)
                {//待测试拟合方法sunDH
                    HOperatorSet.FitCircleContourXld(ho_Contours, "algebraic", -1, 0, 0, 3, 2, out FitCircleRow, out FitCircleCol, out FitCircleRa, out FitCircleStartPhi, out FitCircleEndPhi, out FitCirclePointOrder);
                    CircleCountorXLD.Dispose();
                    HOperatorSet.GenCircleContourXld(out CircleCountorXLD, FitCircleRow, FitCircleCol, FitCircleRa, FitCircleStartPhi, FitCircleEndPhi, FitCirclePointOrder, 1);
                }

                //获取测量轮廓
                HOperatorSet.GetMetrologyObjectMeasures(out ho_Contours, hv_MetrologyHandle,//ho_Contours\CircleCountorXLD
                    hv_Index, "all", out hv_Row, out hv_Column);

                if (hv_Row.Length > 0)
                {
                    hoCross.Dispose();
                    HOperatorSet.GenCrossContourXld(out hoCross, hv_Row, hv_Column, 6, 3.14 / 8);
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("测量点", PreRegionName.中间过程区域, hoCross.Clone()));
                }


                //添加检测区域到显示变量中
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("查找区域", PreRegionName.查找区域, inspectCryMes.AffineRegion.Clone()));
                //添加测量区域到显示变量中传出来
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("测量区域", PreRegionName.测量区域, ho_Contours.Clone()));



                //获取当前的测量结果，测量结果包含::[Row,Col, Radius]
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type",
                    "all_param", out hv_Parameter);

                //清除句柄
                HOperatorSet.ClearMetrologyObject(hv_MetrologyHandle, hv_Index);
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);

                //添加到结果上
                //inspectCryMes.cryInspectedInfos.Add (processRegion);
                //添加到过程变量中
                inspectCryMes.list_CryDefectRegion.Add(processRegion);

                HOperatorSet.TupleLength(hv_Parameter, out hv_ParameterLen);

                if (hv_ParameterLen >= 3)
                {
                    dResultRowCenter = hv_Parameter[0].D;
                    dResultColCenter = hv_Parameter[1].D;
                    dResultRadius = hv_Parameter[2].D;
                    //添加结果区域到显示变量中传出来
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果", PreRegionName.结果区域, ho_Contour.Clone()));
                }
                else
                {
                    dResultRowCenter = -1;
                    dResultColCenter = -1;
                    dResultRadius = -1;

                    ho_Contours.Dispose();
                    hoCross.Dispose();

                    sMsg = "圆形量测未得到完整的检测结果，或需调整检测参数";
                    return false;
                }


                //ho_Contour.Dispose();
                hoCross.Dispose();
                ho_Contours.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                dResultRowCenter = -1;
                dResultColCenter = -1;
                dResultRadius = -1;

                ho_Contours.Dispose();
                sMsg = ex.ToString();
                return false;
            }

        }




        private bool JudgeResult(ref CircularMeasureInspectedInfo InspectedInfo)
        {
            //长卡控
            if (judgeParam.isRadiusJudge == true)
            {
                if (InspectedInfo.dResultRadius >= judgeParam.radiusJudgeMin && InspectedInfo.dResultRadius <= judgeParam.radiusJudgeMax)
                {
                    InspectedInfo.RadiusAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.RadiusAnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.RadiusAnalyResult = JudgeResultType.None;
            }
            //短卡控
            if (judgeParam.isDiameterJudge == true)
            {
                if (InspectedInfo.dResultDiameter >= judgeParam.diameterJudgeMin && InspectedInfo.dResultDiameter <= judgeParam.diameterJudgeMax)
                {
                    InspectedInfo.DiameterAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.DiameterAnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.DiameterAnalyResult = JudgeResultType.None;
            }
            //周长卡控
            if (judgeParam.isCircumferenceJudge == true)
            {
                if (InspectedInfo.dResultCircumference >= judgeParam.circumferenceJudgeMin && InspectedInfo.dResultCircumference <= judgeParam.circumferenceJudgeMax)
                {
                    InspectedInfo.CircumferenceAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.CircumferenceAnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.CircumferenceAnalyResult = JudgeResultType.None;
            }
            //面积卡控
            if (judgeParam.isAreaJudge == true)
            {
                if (InspectedInfo.dResultArea >= judgeParam.AreaJudgeMin && InspectedInfo.dResultArea <= judgeParam.areaJudgeMax)
                {
                    InspectedInfo.AreaAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.AreaAnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.AreaAnalyResult = JudgeResultType.None;
            }
            return true;
        }

    }

    public class CircularMeasureBaseParam : BaseParam
    {

    }

    public class CircularMeasureInspectParam : InspectParam
    {

        public enum ImgChanl
        {
            原,
            灰,
            红,
            绿,
            蓝,
        }
        private int nMeasureLen1 = 30;                                                  //测量矩形框长度
        private int nMeasureLen2 = 5;                                                   //测量矩形框宽度
        private double dMeasureSigma = 1;                                               //测量sigma
        private int nMeasureThreshold = 20;                                             //测量阈值
        private measureCir_select measureSelect = measureCir_select.所有;          //选择使用边缘
        private measureCir_transition measureTransition = measureCir_transition.所有;//极性
        private double dMeasureMinScore = 0.7;                                          //拟合分值
        private bool isOpenInsp = true;
        private int DecimalPlaces = 3;
        private double Compensation = 1.0;
        private ImgChanl imgChanl = ImgChanl.原;
        private int nCalipersNum = 16;//卡尺数量
        private bool bisOpenKernal = true;
        private int nkernal = 11;


        //喷涂参数
        private bool bisOpenOverPaintIN = false;
        private int nExtractThMinIN = 180;
        private int nExtractThMaxIN = 255;
        private int nOverPaintThIN = 0;
        private int nOverPaintClosingKernalIN = 7;

        private bool bisOpenOverPaintDilationIN = false;
        private int nOverPaintDilationKernalIN = 7;



        //方法参数，是否开启
        [CategoryAttribute("公共参数信息"), DisplayName("是否开启检测")]
        public bool bisOpenInsp
        {
            get { return isOpenInsp; }
            set { isOpenInsp = value; }
        }
        [CategoryAttribute("公共参数信息"), DisplayName("图像通道")]
        public ImgChanl emImgChanl
        {
            get { return imgChanl; }
            set { imgChanl = value; }
        }
        [CategoryAttribute("公共参数信息"), DisplayName("结果小数后保留位数")]
        public int nDecimalPlaces
        {
            get { return DecimalPlaces; }
            set { DecimalPlaces = value; }
        }
        [CategoryAttribute("公共参数信息"), DisplayName("补偿值百分比")]
        public double dCompensation
        {
            get { return Compensation; }
            set { Compensation = value; }
        }
       




        [Category("圆测量方法参数"), DisplayName("测量框长度")]
        public int MeasureLen1
        {
            get { return nMeasureLen1; }
            set { if (value >= 1 && value <= 511) nMeasureLen1 = value; }
        }

        [Category("圆测量方法参数"), DisplayName("测量框宽度")]
        public int MeasureLen2
        {
            get { return nMeasureLen2; }
            set { if (value >= 1 && value <= 511) nMeasureLen2 = value; }
        }
        [Category("圆测量方法参数"), DisplayName("测量Sigma")]
        public double MeasureSigma
        {
            get { return dMeasureSigma; }
            set { if (value >= 0.4 && value <= 100) dMeasureSigma = value; }
        }
        [Category("圆测量方法参数"), DisplayName("测量灰阶")]
        public int MeasureThreshold
        {
            get { return nMeasureThreshold; }
            set { if (value >= 1 && value <= 255) nMeasureThreshold = value; }
        }
        [Category("圆测量方法参数"), DisplayName("边缘选择")]
        public measureCir_select MeasureSelect
        {
            get { return measureSelect; }
            set { measureSelect = value; }
        }
        [Category("圆测量方法参数"), DisplayName("极性")]
        public measureCir_transition MeasureTransition
        {
            get { return measureTransition; }
            set { measureTransition = value; }
        }
        [Category("圆测量方法参数"), DisplayName("拟合最小分值")]
        public double MeasureMinScore
        {
            get { return dMeasureMinScore; }
            set { if (value > 0 || value < 1) dMeasureMinScore = value; }
        }
        [Category("公共滤波参数信息"), DisplayName("是否开启滤波")]
        public bool isOpenKernal
        {
            get { return bisOpenKernal; }
            set { bisOpenKernal = value ; }
        }

        [Category("公共滤波参数信息"), DisplayName("滤波强度值")]
        public int kernal
        {
            get { return nkernal; }
            set { if (value >= 2) nkernal = value; }
        }

        [Category("测量输出项"), DisplayName("配置输出项")]
        public List<CircleMeasureOutputParam> MeasureOutputParam { get; set; } = new List<CircleMeasureOutputParam>();


        [Category("圆测量方法参数"), DisplayName("卡尺数量")]
        public int calipersNum
        {
            get { return nCalipersNum; }
            set { nCalipersNum = value; }
        }




        [Category("喷涂过滤方法参数"), DisplayName("是否开启喷涂过滤")]
        public bool isOpenOverPaintIN
        {
            get { return bisOpenOverPaintIN; }
            set { bisOpenOverPaintIN = value; }
        }
        [Category("喷涂过滤方法参数"), DisplayName("喷涂区域灰度范围最小值")]
        public int ExtractThMinIN
        {
            get { return nExtractThMinIN; }
            set { if (value >= 0 && value <= 255) nExtractThMinIN = value; }
        }
        [Category("喷涂过滤方法参数"), DisplayName("喷涂区域灰度范围最大值")]
        public int ExtractThMaxIN
        {
            get { return nExtractThMaxIN; }
            set { if (value >= 0 && value <= 255) nExtractThMaxIN = value; }
        }
        [Category("喷涂过滤方法参数"), DisplayName("喷涂灰度值")]
        public int OverPaintThIN
        {
            get { return nOverPaintThIN; }
            set { nOverPaintThIN = value; }
        }
        [Category("喷涂过滤方法参数"), DisplayName("喷涂区域闭运算强度值")]
        public int OverPaintClosingKernalIN
        {
            get { return nOverPaintClosingKernalIN; }
            set { if (value > 2) nOverPaintClosingKernalIN = value; }
        }


        [Category("喷涂过滤方法后膨胀参数"), DisplayName("是否开启喷涂过滤后膨胀")]
        public bool isOpenOverPaintDilationIN
        {
            get { return bisOpenOverPaintDilationIN; }
            set { bisOpenOverPaintDilationIN = value; }
        }
        [Category("喷涂过滤方法后膨胀参数"), DisplayName("膨胀强度值")]
        public int OverPaintDilationKernalIN
        {
            get { return nOverPaintDilationKernalIN; }
            set { if (value > 2) nOverPaintDilationKernalIN = value; }
        }




    }

    public class CircularMeasureJudgeParam : JudgeParam
    {
        //public int JudgeMode { get; set; }
        public bool isRadiusJudge = false;
        public double radiusJudgeMin = 0;
        public double radiusJudgeMax = 1;
        public bool isDiameterJudge = false;
        public double diameterJudgeMin = 0;
        public double diameterJudgeMax = 1;
        public bool isCircumferenceJudge = false;
        public double circumferenceJudgeMin = 0;
        public double circumferenceJudgeMax = 1;
        public bool isAreaJudge = false;
        public double areaJudgeMin = 0;
        public double areaJudgeMax = 1;
        [Category("圆半径卡控参数"), DisplayName("是否卡控")]
        public bool IsRadiusJudge
        {
            get { return isRadiusJudge; }
            set { isRadiusJudge = value; }
        }
        [Category("圆半径卡控参数"), DisplayName("最小值")]
        public double RadiusJudgeMin
        {
            get { return radiusJudgeMin; }
            set { radiusJudgeMin = value; }
        }
        [Category("圆半径卡控参数"), DisplayName("最大值")]
        public double RadiusJudgeMax
        {
            get { return radiusJudgeMax; }
            set { radiusJudgeMax = value; }
        }
        [Category("圆直径卡控参数"), DisplayName("是否卡控")]
        public bool IsDiameterJudge
        {
            get { return isDiameterJudge; }
            set { isDiameterJudge = value; }
        }
        [Category("圆直径卡控参数"), DisplayName("最小值")]
        public double DiameterJudgeMin
        {
            get { return diameterJudgeMin; }
            set { diameterJudgeMin = value; }
        }
        [Category("圆直径卡控参数"), DisplayName("最大值")]
        public double DiameterJudgeMax
        {
            get { return diameterJudgeMax; }
            set { diameterJudgeMax = value; }
        }
        [Category("圆周长卡控参数"), DisplayName("是否卡控")]
        public bool IsCircumferenceJudge
        {
            get { return isCircumferenceJudge; }
            set { isCircumferenceJudge = value; }
        }
        [Category("圆周长卡控参数"), DisplayName("最小值")]
        public double CircumferenceJudgeMin
        {
            get { return circumferenceJudgeMin; }
            set { circumferenceJudgeMin = value; }
        }
        [Category("圆周长卡控参数"), DisplayName("最大值")]
        public double CircumferenceJudgeMax
        {
            get { return circumferenceJudgeMax; }
            set { circumferenceJudgeMax = value; }
        }
        [Category("圆面积卡控参数"), DisplayName("是否卡控")]
        public bool IsAreaJudge
        {
            get { return isAreaJudge; }
            set { isAreaJudge = value; }
        }
        [Category("圆面积卡控参数"), DisplayName("最小值")]
        public double AreaJudgeMin
        {
            get { return areaJudgeMin; }
            set { areaJudgeMin = value; }
        }
        [Category("圆面积卡控参数"), DisplayName("最大值")]
        public double AreaJudgeMax
        {
            get { return areaJudgeMax; }
            set { areaJudgeMax = value; }
        }




        //测量圆坐标
        public double MeasureCircleRow = 0;
        public double MeasureCircleCol = 0;
        public double MeasureCircleRadius = 0;
        public string Name = "名称";


        public enum ImageType
        {
            原图 = 0,
            红 = 1,
            绿 = 2,
            蓝 = 3,
            黑白 = 4,
        }
        public enum Transition
        {
            all,
            positive,
            negative
        }
        public enum PointSelect
        {
            all,
            first,
            last,
        }
        public enum FitCircleMeth
        {
            algebraic,
            ahuber,
            atukey,
            geometric,
            geohuber,
            geotukey,
        }

        //[CategoryAttribute("拟合圆参数"), DisplayName("拟合方法")]
        //public FitCircleMeth fitCircleMeth { get; set; } = FitCircleMeth.geotukey;
        //[CategoryAttribute("拟合圆参数"), DisplayName("拟合点索引")]
        //public int PointSelectIndex { get; set; } = 1;
        //[CategoryAttribute("拟合圆参数"), DisplayName("忽略数目")]
        //public int IgnorePoint { get; set; } = 4;



        //[CategoryAttribute("测量参数"), DisplayName("边缘平滑")]
        //public double Sigma { get; set; } = 0.4;
        //[CategoryAttribute("测量参数"), DisplayName("差异幅度")]
        //public double ThresholdValue { get; set; } = 10;
        //[CategoryAttribute("测量参数"), DisplayName("提取极性")]
        //public Transition transition { get; set; } = Transition.all;
        //[CategoryAttribute("测量参数"), DisplayName("提取点")]
        //public PointSelect pointSelect { get; set; } = PointSelect.all;
        //[CategoryAttribute("位置参数"), DisplayName("长度1")]
        //public int Length1 { get; set; } = 10;
        //[CategoryAttribute("位置参数"), DisplayName("长度2")]
        //public int Length2 { get; set; } = 4;
        //[CategoryAttribute("位置参数"), DisplayName("测量方向")]
        //public string Direct { get; set; } = "outer";
        //[CategoryAttribute("不检区参数"), DisplayName("测量通道")]
        //public ImageType imageType { get; set; } = ImageType.黑白;

        //[CategoryAttribute("不检区参数"), DisplayName("1-1:开启不检区")]
        //public bool UseMask { get; set; } = false;

        //[CategoryAttribute("不检区参数"), DisplayName("1-5:提取Min")]
        //public int ThresMin { get; set; } = 10;
        //[CategoryAttribute("不检区参数"), DisplayName("1-6:提取Max")]
        //public int ThresMax { get; set; } = 255;
        //[CategoryAttribute("不检区参数"), DisplayName("1-7:区域放大尺寸")]
        //public int DilaSize { get; set; } = 5;
        //[CategoryAttribute("不检区参数"), DisplayName("1-2:取最大面积")]
        //public bool UseMaxRegion { get; set; } = true;
        //[CategoryAttribute("不检区参数"), DisplayName("1-3:是否填充")]
        //public bool FillUpRegion { get; set; } = false;
        //[CategoryAttribute("不检区参数"), DisplayName("1-4:转内接圆")]
        //public bool CircleTran { get; set; } = false;
        //[CategoryAttribute("不检区参数"), DisplayName("2-1:开启灰度填充")]
        //public bool PaintGray { get; set; } = false;
        //[CategoryAttribute("不检区参数"), DisplayName("2-2:填充灰度值")]
        //public int PaintGrayValue { get; set; } = 150;


        //public List<MeasureItem> measureItems = new List<MeasureItem>();
        //[XmlIgnore]
        //public HObject MeasureArea = new HObject();

        //public class MeasureItem
        //{
        //    public MeasureItem() { }
        //    public MeasureItem(string name, double centerRow, double centerCol, double phi)
        //    {
        //        this.LocaCenterRow = centerRow;
        //        this.LocaCenterColumn = centerCol;
        //        this.Phi = phi;
        //        this.Name = name;
        //    }
        //    [CategoryAttribute("测量矩形"), DisplayName("中心点行")]
        //    public string Name { get; set; } = "";
        //    [CategoryAttribute("测量矩形"), DisplayName("中心点行")]
        //    public double LocaCenterRow { get; set; } = 200;
        //    [CategoryAttribute("测量矩形"), DisplayName("中心点列")]
        //    public double LocaCenterColumn { get; set; } = 200;
        //    [CategoryAttribute("测量矩形"), DisplayName("弧度")]
        //    public double Phi { get; set; } = 3;


        //    [XmlIgnore]
        //    public HObject MeasureRectangle = new HObject();

        //}

    }

    //量测方法输出参数配置
    public class CircleMeasureOutputParam : MeasureOutputParam
    {
        public CircleMeasureOutputParam() { }
        public CircleMeasureOutputParam(bool isoutput, CircleResultDataType type, string outNmae)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
        }
        public CircleMeasureOutputParam(bool isoutput, CircleResultDataType type, string outNmae, double data, JudgeResultType judgeResult)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
            DataValue = data;
            JudgeResult = judgeResult;
        }
        [Category("测量输出项"), DisplayName("是否输出")]
        public bool IsOutput { get; set; } = true;
        [Category("测量输出项"), DisplayName("输出项类型")]
        public CircleResultDataType DataType { get; set; } = CircleResultDataType.半径;
        [Category("测量输出项"), DisplayName("输出项名称")]
        public string StrOutName { get; set; } = "圆半径";
        [Category("测量输出项"), DisplayName("标准值")]
        public double StandardValue { get; set; } = 0;
        [Browsable(false)]
        public double DataValue = 0;//数据
        [Browsable(false)]
        public JudgeResultType JudgeResult = JudgeResultType.None;
    }


    public class CircularMeasureInspectedInfo : CryInspectedInfo
    {
        public CircularMeasureInspectedInfo(string regionName, string methName, InspectMethType inspectMethType) : base(regionName, methName, inspectMethType)
        {
            ;
        }
        /// <summary>
        /// 区域颜色
        /// </summary>
        public Color RegionColor;

        public double dResultRowCenter = -1;
        public double dResultColCenter = -1;
        public double dResultRadius = -1;
        public double dResultDiameter = -1;
        public double dResultArea = -1;
        public double dResultCircumference = -1;


        //圆的输出项
        public List<CircleMeasureOutputParam> list_OutputData = new List<CircleMeasureOutputParam>();

        //判断结果
        public JudgeResultType RadiusAnalyResult = JudgeResultType.None;
        public JudgeResultType DiameterAnalyResult = JudgeResultType.None;
        public JudgeResultType CircumferenceAnalyResult = JudgeResultType.None;
        public JudgeResultType AreaAnalyResult = JudgeResultType.None;
        public HObject PreprocessedImage = null;
    }
    //结果的枚举类型
    public enum CircleResultDataType
    {
        半径,
        直径,
        周长,
        面积,
    }
    public enum CirTypeMeasureSelect
    {
        first,
        last,
        all,
    }
    public enum CirTypeMeasureTransition
    {
        all,
        negative,
        positive,
        uniform,
    }
    public enum measureCir_transition
    {
        所有,
        暗到亮,
        亮到暗,
    }
    public enum measureCir_select
    {
        所有,
        第一个,
        最后一个,
    }
}


