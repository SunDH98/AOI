using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using HalconDotNet;
using InspectionSystem.MatchMeths;

namespace Measurement
{
    public class Meth_CircleDistances : CowInspectMethInterface
    {
        public Meth_CircleDistances(string regionDir, string methName, LogNetD.ILogNet logNet = null)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.多拟合圆检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.多拟合圆检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.多拟合圆检测 + "_" + methName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = regionDir + "\\" + InspectMethType.一维多圆测量 + "_" + methName;
                baseParam.MethType = InspectMethType.多拟合圆检测;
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
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    //baseParam.MethType = InspectMethType.一维多圆测量;
                    //baseParam.MethName = methName;
                    //initStatus = InitStatus.检测方法初始化异常;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                if (this.logNet != null)
                {
                    logNet.WriteError("方法:" + InspectMethType.一维多圆测量.ToString() + "_" + methName + "初始化失败");
                    logNet.WriteException(ex);
                }
            }

        }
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
        /// <summary>
        /// 方法参数保存目录
        /// </summary>
        //private string MethorParamFilePath;

        public Meth_CircleDistancesBaseParam baseParam = new Meth_CircleDistancesBaseParam();
        public Meth_CircleDistancesInspectParam inspectParam = new Meth_CircleDistancesInspectParam();
        public Meth_CircleDistancesJudgeParam judgeParam = new Meth_CircleDistancesJudgeParam();

        public LogNetD.ILogNet logNet;

        public InitStatus initStatus;
        //量测系统参数,从检测台类获取
        [XmlIgnore]
        InspectSystemParam inspectSystemParam = new InspectSystemParam();

        #region 接口方法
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

        public BaseParam GetBaseParam()
        {
            return baseParam;
        }

        public InitStatus GetInitStatus()
        {
            return initStatus;
        }

        public InspectParam GetInspectParam()
        {
            return inspectParam;
        }

        public JudgeParam GetJudgeParam()
        {
            return judgeParam;
        }

        public bool InitParam()
        {
            try
            {
                inspectParam.MeasureOutputParam = new List<Meth_CircleDistancesMeasureOutputParam> {
                    new Meth_CircleDistancesMeasureOutputParam(true, Meth_CircleDistancesResultDataType.圆间距, "圆间距"),
                    };

                XmlSerializer xsInspect = new XmlSerializer(typeof(Meth_CircleDistancesInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(Meth_CircleDistancesBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(Meth_CircleDistancesJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    //Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as Meth_CircleDistancesInspectParam;
                        stream.Close();
                    }
                    foreach (var item in inspectParam.fitPointItems)
                    {
                        item.GenMeasureArea();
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
                        judgeParam = xsJudge.Deserialize(stream) as Meth_CircleDistancesJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as Meth_CircleDistancesBaseParam;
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
                    initStatus = InitStatus.检测方法初始化异常;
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
                    if (inspectParam is Meth_CircleDistancesInspectParam)
                    {
                        this.inspectParam = inspectParam as Meth_CircleDistancesInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is Meth_CircleDistancesJudgeParam)
                    {
                        this.judgeParam = judgeParam as Meth_CircleDistancesJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is Meth_CircleDistancesBaseParam)
                    {
                        this.baseParam = baseParam as Meth_CircleDistancesBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(Meth_CircleDistancesInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(Meth_CircleDistancesJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(Meth_CircleDistancesBaseParam));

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

        public void SetSysParam(InspectSystemParam sys)
        {
            inspectSystemParam = sys;
        }

        public bool StartInspect(HObject img, MatchResultCol matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {
            Inspect(img, regionParam, ref inspectResult, ref commonDatas, runMode);
            return true;
        }

        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.多拟合圆检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.多拟合圆检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.多拟合圆检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";

                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("方法:" + InspectMethType.多拟合圆检测 + "_" + baseParam.MethName + "更新路径异常");
                    logNet.WriteException(ex);
                }
                return false;
            }

        }
        public void DisposeData()
        {
            try
            {
                foreach (var item in inspectParam.fitPointItems)
                {
                    if (item.MeasureArea != null)
                        item.MeasureArea.Dispose();
                    foreach (var measureItem in item.measureItems)
                    {
                        if (measureItem.MeasureRectangle != null)
                            measureItem.MeasureRectangle.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }
        #endregion

        private void Inspect(HObject img, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {
       
            if (inspectParam.bisOpenInsp)
            {
                #region 变量定义
                Meth_CircleDistancesInspectedInfo InspectedInfo;

                HObject emptyRegion;
                HObject measureItemAfRegion;

                HObject pointCountorXlD;
                HObject CircleCountorXLD;

                HObject MeasureLinePoint;
                HObject MeasureLineRemovePoint;
                HObject MeasureLineRegion;
                HObject MeasureRec;
                HObject MaskRegion;
                HObject InspectImage;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out measureItemAfRegion);
                HOperatorSet.GenEmptyObj(out MeasureLineRemovePoint);
                HOperatorSet.GenEmptyObj(out MeasureLinePoint);
                HOperatorSet.GenEmptyObj(out MeasureLineRegion);
                HOperatorSet.GenEmptyObj(out pointCountorXlD);
                HOperatorSet.GenEmptyObj(out CircleCountorXLD);
                HOperatorSet.GenEmptyObj(out MeasureRec);
                HOperatorSet.GenEmptyObj(out MaskRegion);
                HOperatorSet.GenEmptyObj(out InspectImage);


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

                DefectRegion processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.多拟合圆检测);

                double Circlesdistance = 99;

                double pixelValue = inspectSystemParam.CamerePixRatio * inspectParam.MeasureResultScale * inspectParam.dCompensation;
                #endregion
                for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                {
                    try
                    {
                        CryInspectMes mes = inspectResult.CryInspectMes[CryIndex];

                        InspectedInfo = new Meth_CircleDistancesInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        InspectedInfo.RegionColor = regionParam.RegionColor;
                        InspectedInfo.InspectMethType = baseParam.MethType;
                        InspectedInfo.MethsName = baseParam.MethName;
                        InspectedInfo.RegionName = regionParam.RegionName;

                        MeasureLinePoint.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLinePoint);
                        MeasureLineRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLineRegion);
                        MeasureLineRemovePoint.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLineRemovePoint);
                        measureDist.Dispose();
                        measureDist = new HTuple();

                        List<FitCircleData> fitCircleDatas = new List<FitCircleData>();
                        DefectRegionInfo regionInfo = new DefectRegionInfo();
                        foreach (FitPointItem item in inspectParam.fitPointItems)
                        {
                            #region 单个圆
                            HTuple selectRow = new HTuple(), selectCol = new HTuple();

                            MeasureLinePoint.Dispose();
                            MeasureLinePoint.GenEmptyObj();
                            MeasureRec.Dispose();
                            MeasureRec.GenEmptyObj();

                            if (item.UseScale)
                            {
                                InspectImage.Dispose();
                                HOperatorSet.ScaleImage(measureImg[(int)item.imageType], out InspectImage, 2, item.ScaleAdd);
                                processRegion.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "预处理图像", PreRegionName.中间过程区域, InspectImage.Clone()));
                            }
                            else
                            {
                                InspectImage.Clone();
                                InspectImage = measureImg[(int)item.imageType].Clone();
                            }

                            #region 生成剔除区域
                            if (item.UseMask)
                            {
                                HObject circle;
                                HObject circleTran;
                                HObject imgReduced;
                                HObject mask;
                                HOperatorSet.GenCircle(out circle, item.MeasureCircleRow, item.MeasureCircleCol, item.MeasureCircleRadius);
                                HOperatorSet.AffineTransRegion(circle, out circleTran, inspectResult.CryInspectMes[CryIndex].Homat2D, "nearest_neighbor");
                                processRegion.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "拟合位置", PreRegionName.中间过程区域, circleTran.Clone()));
                                HOperatorSet.ReduceDomain(InspectImage, circleTran, out imgReduced);
                                HOperatorSet.Threshold(imgReduced, out mask, item.ThresMin, item.ThresMax);
                                if (item.UseMaxRegion)
                                {
                                    circle.Dispose();
                                    HOperatorSet.Connection(mask, out circle);
                                    mask.Dispose();
                                    HOperatorSet.SelectShapeStd(circle, out mask, "max_area", 70);
                                }
                             
                                if (item.FillUpRegion)
                                {
                                    HObject tran;
                                    HOperatorSet.FillUp(mask, out tran);
                                    mask.Dispose();
                                    mask = tran;
                                }
                                if (item.CircleTran)
                                {
                                    HObject tran;
                                    HOperatorSet.ShapeTrans(mask, out tran, "inner_circle");
                                    mask.Dispose();
                                    mask = tran;
                                }
                                MaskRegion.Dispose();
                                if (item.DilaSize == 0)
                                {
                                    MaskRegion = mask;
                                }
                                else if (item.DilaSize>0)
                                {
                                    HOperatorSet.DilationCircle(mask, out MaskRegion, item.DilaSize);
                                    mask.Dispose();
                                }
                                else
                                {
                                    HOperatorSet.ErosionCircle(mask, out MaskRegion, Math.Abs(item.DilaSize));
                                    mask.Dispose();
                                }
                                circle.Dispose();
                                circleTran.Dispose();
                                imgReduced.Dispose();
                                processRegion.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "剔除区域", PreRegionName.中间过程区域, MaskRegion.Clone()));
                            }
                            #endregion

                            //测量单项的子项 
                            foreach (FitPointItem.MeasureItem measureItem in item.measureItems)
                            {
                                try
                                {
                                    measureItemAfRegion.Dispose();
                                    HOperatorSet.AffineTransRegion(measureItem.MeasureRectangle, out measureItemAfRegion, inspectResult.CryInspectMes[CryIndex].Homat2D, "nearest_neighbor");

                                    HObject tranrec;
                                    HOperatorSet.Union2(MeasureRec, measureItemAfRegion, out tranrec);
                                    MeasureRec.Dispose();
                                    MeasureRec = tranrec;

                                    measureItemArea.Dispose(); measureItemRow.Dispose(); measureItemCol.Dispose();
                                    HOperatorSet.AreaCenter(measureItemAfRegion, out measureItemArea, out measureItemRow, out measureItemCol);
                                    measureItemPhi.Dispose();
                                    HOperatorSet.RegionFeatures(measureItemAfRegion, "phi", out measureItemPhi);
                                    MeasureHandle.Dispose();
                                    HOperatorSet.GenMeasureRectangle2(measureItemRow, measureItemCol, measureItem.Phi, item.Length1, item.Length2, imgWidth, imgHeight, "nearest_neighbor", out MeasureHandle);
                                    RowEdge.Dispose(); ColEdge.Dispose(); Amplitude.Dispose(); distance.Dispose();
                                    if (item.PaintGray)
                                    {
                                        HObject paintImg;
                                        HOperatorSet.PaintRegion(MaskRegion,InspectImage, out paintImg, item.PaintGrayValue, "fill");
                                        HOperatorSet.MeasurePos(paintImg, MeasureHandle, item.Sigma, item.ThresholdValue, item.transition.ToString(), item.pointSelect.ToString(), out RowEdge, out ColEdge, out Amplitude, out distance);
                                        paintImg.Dispose();
                                    }
                                    else
                                    {
                                      
                                   
                                            HOperatorSet.MeasurePos(InspectImage, MeasureHandle, item.Sigma, item.ThresholdValue, item.transition.ToString(), item.pointSelect.ToString(), out RowEdge, out ColEdge, out Amplitude, out distance);
                                        
                  
                                    }

                                    #region 移除在剔除区域里面的测量点
                                    if (item.UseMask)
                                    {
                                        if (RowEdge.Length > 0)
                                        {
                                            HTuple index;
                                            for (int i = 0; i < RowEdge.Length; i++)
                                            {
                                                HOperatorSet.TestRegionPoint(MaskRegion, RowEdge[i], ColEdge[i], out index);
                                                if (index == 1)
                                                {
                                                    RowEdge = RowEdge.TupleRemove(i);
                                                    ColEdge = ColEdge.TupleRemove(i);
                                                    i--;
                                                }
                                            }
                                        }
                                    }
                                    #endregion
                                    HObject crossRegion;
                                    GenCrossRegion(RowEdge, ColEdge, out crossRegion);
                                    HObject tran3;
                                    HOperatorSet.Union2(crossRegion, MeasureLinePoint, out tran3);
                                    MeasureLinePoint.Dispose();
                                    MeasureLinePoint = tran3;
                                    crossRegion.Dispose();

                                    if (RowEdge.Length > item.PointSelectIndex)
                                    {
                                        HTuple tran;
                                        HOperatorSet.TupleConcat(selectRow, RowEdge[item.PointSelectIndex - 1], out tran);
                                        selectRow.Dispose();
                                        selectRow = tran;

                                        HTuple tran1;
                                        HOperatorSet.TupleConcat(selectCol, ColEdge[item.PointSelectIndex - 1], out tran1);
                                        selectCol.Dispose();
                                        selectCol = tran1;
                                    }
                                    else if (RowEdge.Length > 0)
                                    {
                                        HTuple tran;
                                        HOperatorSet.TupleConcat(selectRow, RowEdge[RowEdge.Length - 1], out tran);
                                        selectRow.Dispose();
                                        selectRow = tran;

                                        HTuple tran1;
                                        HOperatorSet.TupleConcat(selectCol, ColEdge[ColEdge.Length - 1], out tran1);
                                        selectCol.Dispose();
                                        selectCol = tran1;
                                    }
                                }
                                catch (Exception ex)
                                {

                                }
                            

                            }
                       
                            processRegion.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "测量位置", PreRegionName.中间过程区域, MeasureRec.Clone()));

                            processRegion.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_测量点", PreRegionName.中间过程区域, MeasureLinePoint.Clone()));
                            FitCircleData circleData = new FitCircleData();
                            if (selectRow.Length > 3)
                            {
                                pointCountorXlD.Dispose();
                                HOperatorSet.GenContourPolygonXld(out pointCountorXlD, selectRow.TupleConcat(selectRow.TupleSelect(0)), selectCol.TupleConcat(selectCol.TupleSelect(0)));

                                processRegion.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_点初圆", PreRegionName.中间过程区域, pointCountorXlD.Clone()));

                                if (item.UseReShape)
                                {
                                    HObject regionShape;
                                    HObject tran2;
                                    HOperatorSet.GenRegionContourXld(pointCountorXlD, out regionShape, "filled");
                                    HOperatorSet.ShapeTrans(regionShape, out tran2, "convex");
                                    regionShape.Dispose();
                                    HOperatorSet.ShapeTrans(tran2, out regionShape, "inner_circle");
                                    tran2.Dispose();
                                    HOperatorSet.DilationCircle(regionShape, out tran2, item.ShapeDila);
                                    processRegion.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_重塑圆范围", PreRegionName.中间过程区域, tran2.Clone()));

                                    HTuple index;
                                    for (int i = 0; i < selectRow.Length; i++)
                                    {
                                        HOperatorSet.TestRegionPoint(tran2, selectRow[i], selectCol[i], out index);
                                        if (index.Length > 0 && index == 0)
                                        {
                                            selectRow = selectRow.TupleRemove(i);
                                            selectCol = selectCol.TupleRemove(i);
                                            i--;
                                        }
                                    }

                                    HObject reShapePoint;
                                    GenCrossRegion(selectRow, selectCol, out reShapePoint);
                                    processRegion.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_重塑后测量点", PreRegionName.中间过程区域, reShapePoint.Clone()));

                                    pointCountorXlD.Dispose();
                                    HOperatorSet.GenContourPolygonXld(out pointCountorXlD, selectRow.TupleConcat(selectRow.TupleSelect(0)), selectCol.TupleConcat(selectCol.TupleSelect(0)));

                                    processRegion.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_重塑后点初圆", PreRegionName.中间过程区域, pointCountorXlD.Clone()));
                                }

                            
                                try
                                {
                                    FitCircleRow.Dispose(); FitCircleCol.Dispose(); FitCircleRa.Dispose(); FitCircleStartPhi.Dispose(); FitCircleEndPhi.Dispose(); FitCirclePointOrder.Dispose();
                                    int ignoreNum = 0;
                                    if (item.IgnorePoint > 0)
                                    {
                                        ignoreNum = selectRow.Length / item.IgnorePoint;
                                    }

                                    HOperatorSet.FitCircleContourXld(pointCountorXlD, item.fitCircleMeth.ToString(), -1, 0, ignoreNum, 3, 2, out FitCircleRow, out FitCircleCol, out FitCircleRa, out FitCircleStartPhi, out FitCircleEndPhi, out FitCirclePointOrder);


                                    CircleCountorXLD.Dispose();
                                    HOperatorSet.GenCircleContourXld(out CircleCountorXLD, FitCircleRow, FitCircleCol, FitCircleRa, FitCircleStartPhi, FitCircleEndPhi, FitCirclePointOrder, 1);
                                    FitCircleCountor.Add(CircleCountorXLD.Clone());
                                    processRegion.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_拟合圆", PreRegionName.中间过程区域, CircleCountorXLD.Clone()));

                                    HObject tran;
                                    HOperatorSet.ConcatObj(regionInfo.DefectRegion, CircleCountorXLD, out tran);
                                    regionInfo.DefectRegion.Dispose();
                                    regionInfo.DefectRegion = tran;

                                    HTuple ra, rb, phi;
                                    double radius = -1;

                                    HOperatorSet.EllipticAxisXld(CircleCountorXLD, out ra, out rb, out phi);
                                    radius = ra * inspectSystemParam.CamerePixRatio * inspectParam.MeasureResultScale;

                                    circleData.CircleRadius = radius * inspectParam.dCompensation;
                                    circleData.CircleDiameter = circleData.CircleRadius * 2;
                                    circleData.CirclePerimeter = Math.PI * circleData.CircleRadius * 2;
                                    circleData.CircleArea = Math.PI * circleData.CircleRadius * circleData.CircleRadius;

                                    circleData.CircleRadius = Math.Round(circleData.CircleRadius, inspectParam.nDecimalPlaces);
                                    circleData.CircleDiameter = Math.Round(circleData.CircleDiameter, inspectParam.nDecimalPlaces);
                                    circleData.CircleArea = Math.Round(circleData.CircleArea, inspectParam.nDecimalPlaces);
                                    circleData.CirclePerimeter = Math.Round(circleData.CirclePerimeter, inspectParam.nDecimalPlaces);


                                }
                                catch (Exception ex)
                                {
                                    processRegion.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_拟合圆环失败", PreRegionName.查找区域, CircleCountorXLD.Clone()));
                                }
                            }
                            fitCircleDatas.Add(circleData);
                            #endregion
                        }


                        if (FitCircleCountor.Count == inspectParam.fitPointItems.Count)
                        {
                            if (FitCircleCountor.Count > 1)
                            {
                                circleDis.Dispose(); circleDifRow1.Dispose(); circleDifRow2.Dispose(); circleDifCol1.Dispose(); circleDifCol2.Dispose();
                                HOperatorSet.DistanceCcMinPoints(FitCircleCountor[0], FitCircleCountor[1], "fast_point_to_segment", out circleDis, out circleDifRow1, out circleDifCol1, out circleDifRow2, out circleDifCol2);
                                HObject ho_Contours1;
                                if ((circleDis.D - 0.000001) < 0)
                                {
                                    Circlesdistance = 0;
                                    HOperatorSet.ConcatObj(FitCircleCountor[0], FitCircleCountor[1], out ho_Contours1);
                                    HObject tran;
                                    HOperatorSet.ConcatObj(regionInfo.DefectRegion, ho_Contours1, out tran);
                                    regionInfo.DefectRegion.Dispose();
                                    regionInfo.DefectRegion = tran;
                                    ho_Contours1.Dispose();
                                }
                                else
                                {
                                    //HObject ho_RegionLine;
                                    //HOperatorSet.GenRegionLine(out ho_RegionLine, circleDifRow1, circleDifCol1, circleDifRow2, circleDifCol2);
                                    //HOperatorSet.ConcatObj(FitCircleCountor[0], FitCircleCountor[1], out ho_Contours1);
                                    //HOperatorSet.ConcatObj(ho_Contours1, ho_RegionLine, out ho_Contours1);

                                    //HObject tran;
                                    //HOperatorSet.ConcatObj(regionInfo.DefectRegion, ho_Contours1, out tran);
                                    //regionInfo.DefectRegion.Dispose();
                                    //regionInfo.DefectRegion = tran;

                                    HTuple dist;
                                    HOperatorSet.DistancePp(circleDifRow1, circleDifCol1, circleDifRow2, circleDifCol2, out dist);
                                    Circlesdistance = dist.D;
                                }
                            }


                            HTuple ra, rb, phi;
                            double radius = -1;

                            HOperatorSet.EllipticAxisXld(FitCircleCountor[inspectParam.MainCircleIndex - 1], out ra, out rb, out phi);
                            radius = ra * inspectSystemParam.CamerePixRatio * inspectParam.MeasureResultScale;

                            InspectedInfo.CircleRadius = radius * inspectParam.dCompensation;
                            InspectedInfo.CircleDiameter = InspectedInfo.CircleRadius * 2;
                            InspectedInfo.CirclePerimeter = Math.PI * InspectedInfo.CircleRadius * 2;
                            InspectedInfo.CircleArea = Math.PI * InspectedInfo.CircleRadius * InspectedInfo.CircleRadius;

                            InspectedInfo.CircleRadius = Math.Round(InspectedInfo.CircleRadius, inspectParam.nDecimalPlaces);
                            InspectedInfo.CircleDiameter = Math.Round(InspectedInfo.CircleDiameter, inspectParam.nDecimalPlaces);
                            InspectedInfo.CircleArea = Math.Round(InspectedInfo.CircleArea, inspectParam.nDecimalPlaces);
                            InspectedInfo.CirclePerimeter = Math.Round(InspectedInfo.CirclePerimeter, inspectParam.nDecimalPlaces);
                        }
                        else
                        {
                            Circlesdistance = 0;
                        }
                        regionInfo.ObjName = PreRegionName.结果区域;
                        processRegion.defectRegionInfos.Add(regionInfo);
                        Circlesdistance = Circlesdistance * inspectSystemParam.CamerePixRatio * inspectParam.MeasureResultScale;

                        InspectedInfo.dDisc = Circlesdistance * inspectParam.dCompensation;//结果距离
                        InspectedInfo.dDisc = Math.Round(InspectedInfo.dDisc, inspectParam.nDecimalPlaces);
                        InspectedInfo.circleDatas = fitCircleDatas;
                        JudgeResult(ref InspectedInfo,fitCircleDatas);


                        foreach (var itemOutput in inspectParam.MeasureOutputParam)
                        {
                            Meth_CircleDistancesMeasureOutputParam rectParam = new Meth_CircleDistancesMeasureOutputParam();
                            switch (itemOutput.DataType)
                            {
                                case Meth_CircleDistancesResultDataType.圆间距:
                                    if (itemOutput.IsOutput == true)
                                    {
                                        rectParam.DataType = itemOutput.DataType;
                                        rectParam.StrOutName = itemOutput.StrOutName;
                                        rectParam.DataValue = InspectedInfo.dDisc;
                                        rectParam.JudgeResult = InspectedInfo.strDiscAnalyResult;
                                        rectParam.IsOutput = itemOutput.IsOutput;
                                        rectParam.DataUpperLimit = judgeParam.DistJudgeMax;
                                        rectParam.DataLowerLimt = judgeParam.DistJudgeMin;
                                        rectParam.StandardValue = itemOutput.StandardValue;
                                        rectParam.pixelValue = pixelValue; 
                                        InspectedInfo.list_OutputData.Add(rectParam);
                                    }
                                    break;
                                case Meth_CircleDistancesResultDataType.半径:
                                    if (itemOutput.IsOutput == true)
                                    {
                                        foreach (var item in fitCircleDatas)
                                        {
                                            Meth_CircleDistancesMeasureOutputParam rectParam1 = new Meth_CircleDistancesMeasureOutputParam();
                                            rectParam1.DataType = itemOutput.DataType;
                                            rectParam1.StrOutName = itemOutput.StrOutName;
                                            rectParam1.DataValue = item.CircleRadius;
                                            rectParam1.JudgeResult = InspectedInfo.strRadiusAnalyResult;
                                            rectParam1.IsOutput = itemOutput.IsOutput;
                                            rectParam1.DataUpperLimit = judgeParam.RadiusJudgeMax;
                                            rectParam1.DataLowerLimt = judgeParam.RadiusJudgeMin;
                                            rectParam1.StandardValue = itemOutput.StandardValue;
                                            rectParam.pixelValue = pixelValue;
                                            InspectedInfo.list_OutputData.Add(rectParam1);
                                        }
                                   
                                    }
                                    break;
                                case Meth_CircleDistancesResultDataType.直径:
                                    if (itemOutput.IsOutput == true)
                                    {
                                        foreach (var item in fitCircleDatas)
                                        {
                                            Meth_CircleDistancesMeasureOutputParam rectParam1 = new Meth_CircleDistancesMeasureOutputParam();
                                            rectParam1.DataType = itemOutput.DataType;
                                            rectParam1.StrOutName = itemOutput.StrOutName;
                                            rectParam1.DataValue = item.CircleDiameter;
                                            rectParam1.JudgeResult = InspectedInfo.strDiameterAnalyResult;
                                            rectParam1.IsOutput = itemOutput.IsOutput;
                                            rectParam1.DataUpperLimit = judgeParam.DiameterJudgeMax;
                                            rectParam1.DataLowerLimt = judgeParam.DiameterJudgeMin;
                                            rectParam1.StandardValue = itemOutput.StandardValue;
                                            rectParam.pixelValue = pixelValue;
                                            InspectedInfo.list_OutputData.Add(rectParam1);
                                        }
                                    }
                                    break;
                                case Meth_CircleDistancesResultDataType.周长:
                                    if (itemOutput.IsOutput == true)
                                    {
                                        foreach (var item in fitCircleDatas)
                                        {
                                            Meth_CircleDistancesMeasureOutputParam rectParam1 = new Meth_CircleDistancesMeasureOutputParam();
                                            rectParam1.DataType = itemOutput.DataType;
                                            rectParam1.StrOutName = itemOutput.StrOutName;
                                            rectParam1.DataValue = item.CirclePerimeter;
                                            rectParam1.JudgeResult = InspectedInfo.strPerimeterAnalyResult;
                                            rectParam1.IsOutput = itemOutput.IsOutput;
                                            rectParam1.DataUpperLimit = judgeParam.PeriMeterJudgeMax;
                                            rectParam1.DataLowerLimt = judgeParam.PeriMeterJudgeMin;
                                            rectParam1.StandardValue = itemOutput.StandardValue;
                                            rectParam.pixelValue = pixelValue;
                                            InspectedInfo.list_OutputData.Add(rectParam1);
                                        }
                                    }
                                    break;
                                case Meth_CircleDistancesResultDataType.面积:
                                    if (itemOutput.IsOutput == true)
                                    {
                                        foreach (var item in fitCircleDatas)
                                        {
                                            Meth_CircleDistancesMeasureOutputParam rectParam1 = new Meth_CircleDistancesMeasureOutputParam();
                                            rectParam1.DataType = itemOutput.DataType;
                                            rectParam1.StrOutName = itemOutput.StrOutName;
                                            rectParam1.DataValue = item.CircleArea;
                                            rectParam1.JudgeResult = InspectedInfo.strAreaAnalyResult;
                                            rectParam1.IsOutput = itemOutput.IsOutput;
                                            rectParam1.DataUpperLimit = judgeParam.AreaJudgeMax;
                                            rectParam1.DataLowerLimt = judgeParam.AreaJudgeMin;
                                            rectParam1.StandardValue = itemOutput.StandardValue;
                                            rectParam.pixelValue = pixelValue;
                                            InspectedInfo.list_OutputData.Add(rectParam1);
                                        }
                                    }
                                    break;
                                default:
                                    break;
                            }
                        }

                      

                        mes.list_CryDefectRegion.Add(processRegion);
                        inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                    }
                    catch (Exception ex)
                    {

                    }
                    #region 单循环使用变量释放
                    foreach (HObject item in FitCircleCountor)
                    {
                        item.Dispose();
                    }
                    FitCircleCountor.Clear();
                    #endregion



                }

                #region 变量释放
                emptyRegion.Dispose();
                measureItemAfRegion.Dispose();
                MeasureLineRegion.Dispose();
                MeasureLinePoint.Dispose();
                MeasureLineRemovePoint.Dispose();

                pointCountorXlD.Dispose();
                CircleCountorXLD.Dispose();
      
                MeasureRec.Dispose();
                MaskRegion.Dispose(); ;



                imgWidth.Dispose();
                imgHeight.Dispose();
                MeasureHandle.Dispose();

                measureItemRow.Dispose();
                measureItemCol.Dispose();
                measureItemPhi.Dispose();
                measureItemArea.Dispose();
                RowEdgeFirst.Dispose();
                ColEdgeFirst.Dispose();
                AmplitudeFirst.Dispose();
                RowEdgeSecond.Dispose();
                ColEdgeSecond.Dispose();
                AmplitudeSecond.Dispose();
                intraDistance.Dispose();
                interDistance.Dispose();

                RowEdge.Dispose();
                ColEdge.Dispose();
                Amplitude.Dispose();
                distance.Dispose();


                FitCircleRow.Dispose();
                FitCircleCol.Dispose();
                FitCircleRa.Dispose();
                FitCircleStartPhi.Dispose();
                FitCircleEndPhi.Dispose();
                FitCirclePointOrder.Dispose();

                circleDis.Dispose();
                circleDifRow1.Dispose();
                circleDifRow2.Dispose();
                circleDifCol1.Dispose();
                circleDifCol2.Dispose(); 

                measureDist.Dispose();

                isEqual.Dispose();

                foreach (HObject item in measureImg)
                {
                    item.Dispose();
                }
                measureImg.Clear();
                foreach (HObject item in FitCircleCountor)
                {
                    item.Dispose();
                }
                FitCircleCountor.Clear();
                #endregion
            }

        }
        private bool JudgeResult(ref Meth_CircleDistancesInspectedInfo InspectedInfo,List<FitCircleData> datas)
        {
            //长卡控
            if (judgeParam.IsDistJudge == true)
            {
                if (InspectedInfo.dDisc >= judgeParam.DistJudgeMin && InspectedInfo.dDisc <= judgeParam.DistJudgeMax)
                {
                    InspectedInfo.strDiscAnalyResult = JudgeResultType.OK;
                }

                else
                {
                    InspectedInfo.strDiscAnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.strDiscAnalyResult = JudgeResultType.None;

            }
            if (judgeParam.IsRadiusJudge == true)
            {
                foreach (FitCircleData item in datas)
                {
                    if (item.CircleRadius >= judgeParam.RadiusJudgeMin && item.CircleRadius <= judgeParam.RadiusJudgeMax)
                    {
                        InspectedInfo.strRadiusAnalyResult = JudgeResultType.OK;
                    }
                    else
                    {
                        InspectedInfo.strRadiusAnalyResult = JudgeResultType.NG;
                        break;
                    }
                }
            }
            else
            {
                InspectedInfo.strRadiusAnalyResult = JudgeResultType.None;

            }
            if (judgeParam.IsDiameterJudge == true)
            {
                foreach (FitCircleData item in datas)
                {
                    if (item.CircleDiameter >= judgeParam.DiameterJudgeMin && item.CircleDiameter <= judgeParam.DiameterJudgeMax)
                    {
                        InspectedInfo.strDiameterAnalyResult = JudgeResultType.OK;
                    }
                    else
                    {
                        InspectedInfo.strDiameterAnalyResult = JudgeResultType.NG;
                        break;
                    }
                }
            }
            else
            {
                InspectedInfo.strDiameterAnalyResult = JudgeResultType.None;

            }
            if (judgeParam.IsAreaJudge == true)
            {

                foreach (FitCircleData item in datas)
                {
                    if (item.CircleArea >= judgeParam.AreaJudgeMin && item.CircleArea <= judgeParam.AreaJudgeMax)
                    {
                        InspectedInfo.strDiameterAnalyResult = JudgeResultType.OK;
                    }
                    else
                    {
                        InspectedInfo.strDiameterAnalyResult = JudgeResultType.NG;
                        break;
                    }
                }
            }
            else
            {
                InspectedInfo.strAreaAnalyResult = JudgeResultType.None;

            }
            if (judgeParam.IsPeriMeterJudge == true)
            {
                foreach (FitCircleData item in datas)
                {
                    if (item.CirclePerimeter >= judgeParam.PeriMeterJudgeMin && item.CirclePerimeter <= judgeParam.PeriMeterJudgeMax)
                    {
                        InspectedInfo.strDiameterAnalyResult = JudgeResultType.OK;
                    }
                    else
                    {
                        InspectedInfo.strDiameterAnalyResult = JudgeResultType.NG;
                        break;
                    }
                }

           
            }
            else
            {
                InspectedInfo.strPerimeterAnalyResult = JudgeResultType.None;

            }
            return true;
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
    }

    public class Meth_CircleDistancesBaseParam : BaseParam
    {

    }
    public class Meth_CircleDistancesInspectParam : InspectParam
    {
        public enum JudgeType
        {
            圆大小,
            圆相切,
        }
        /// <summary>
        /// 是否开启检测
        /// </summary>
        public bool bisOpenInsp = false;

        [CategoryAttribute("公共参数信息"), DisplayName("系统结果参数倍率")]
        public double MeasureResultScale { get; set; } = 1000;
        [CategoryAttribute("公共参数信息"), DisplayName("补偿值百分比")]
        public double dCompensation { get; set; } = 1;
        [CategoryAttribute("公共参数信息"), DisplayName("结果小数后保留位数")]
        public int nDecimalPlaces { get; set; } = 3;
        [CategoryAttribute("公共参数信息"), DisplayName("主圆索引")]
        public int MainCircleIndex { get; set; } = 1;
        [CategoryAttribute("圆心距检测配置"), DisplayName("判断圆心距")]
        public bool JudgeCirclesDistance { get; set; } = true;

        [CategoryAttribute("圆心距检测配置"), DisplayName("圆1")]
        public int CircleDistanceIndex1 { get; set; } = 1;
        [CategoryAttribute("圆心距检测配置"), DisplayName("圆2")]
        public int CircleDistanceIndex2 { get; set; } = 2;

        public List<FitPointItem> fitPointItems = new List<FitPointItem>();

        [Category("测量输出项"), DisplayName("配置输出项")]
        public List<Meth_CircleDistancesMeasureOutputParam> MeasureOutputParam { get; set; } = new List<Meth_CircleDistancesMeasureOutputParam>();
    }

    public class Meth_CircleDistancesJudgeParam : JudgeParam
    {
        [Category("圆距卡控参数"), DisplayName("是否卡控")]
        public bool IsDistJudge { get; set; } = false;
      
        [Category("圆距卡控参数"), DisplayName("最小值")]
        public double DistJudgeMin { get; set; } = 0.1;
    
        [Category("圆距卡控参数"), DisplayName("最大值")]
        public double DistJudgeMax { get; set; } = 4;

        [Category("半径卡控参数"), DisplayName("是否卡控")]
        public bool IsRadiusJudge { get; set; } = false;

        [Category("半径卡控参数"), DisplayName("最小值")]
        public double RadiusJudgeMin { get; set; } = 0.1;

        [Category("半径卡控参数"), DisplayName("最大值")]
        public double RadiusJudgeMax { get; set; } = 4;

        [Category("直径卡控参数"), DisplayName("是否卡控")]
        public bool IsDiameterJudge { get; set; } = false;

        [Category("直径卡控参数"), DisplayName("最小值")]
        public double DiameterJudgeMin { get; set; } = 0.1;

        [Category("直径卡控参数"), DisplayName("最大值")]
        public double DiameterJudgeMax { get; set; } = 4;

        [Category("面积卡控参数"), DisplayName("是否卡控")]
        public bool IsAreaJudge { get; set; } = false;

        [Category("面积卡控参数"), DisplayName("最小值")]
        public double AreaJudgeMin { get; set; } = 0.1;

        [Category("面积卡控参数"), DisplayName("最大值")]
        public double AreaJudgeMax { get; set; } = 4;
        [Category("周长卡控参数"), DisplayName("是否卡控")]
        public bool IsPeriMeterJudge { get; set; } = false;

        [Category("周长卡控参数"), DisplayName("最小值")]
        public double PeriMeterJudgeMin { get; set; } = 0.1;

        [Category("周长卡控参数"), DisplayName("最大值")]
        public double PeriMeterJudgeMax { get; set; } = 4;
    }

    //量测方法输出参数配置
    public class Meth_CircleDistancesMeasureOutputParam:MeasureOutputParam
    {
        public Meth_CircleDistancesMeasureOutputParam() { }
        public Meth_CircleDistancesMeasureOutputParam(bool isoutput, Meth_CircleDistancesResultDataType type, string outNmae)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
        }
        public Meth_CircleDistancesMeasureOutputParam(bool isoutput, Meth_CircleDistancesResultDataType type, string outNmae, double data, JudgeResultType judgeResult)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
            DataValue = data;
            JudgeResult = judgeResult;
        }
        [Category("一维多圆测量输出项"), DisplayName("是否输出")]
        public bool IsOutput { get; set; } = true;
        [Category("一维多圆测量输出项"), DisplayName("输出项类型")]
        public Meth_CircleDistancesResultDataType DataType { get; set; } = Meth_CircleDistancesResultDataType.圆间距;
        [Category("一维多圆测量输出项"), DisplayName("输出项名称")]
        public string StrOutName { get; set; } = "线宽";
        [Category("一维多圆测量输出项"), DisplayName("标准值")]
        public double StandardValue { get; set; } = 0;
        [Browsable(false)]
        public double DataValue = 0;//数据
        [Browsable(false)]
        public JudgeResultType JudgeResult = JudgeResultType.None;
    }
    //结果的枚举类型
    public enum Meth_CircleDistancesResultDataType
    {
        圆间距,
        半径,
        直径,
        周长,
        面积
    }
    public class Meth_CircleDistancesInspectedInfo : CryInspectedInfo
    {
        public Meth_CircleDistancesInspectedInfo(string regionName, string methName, InspectMethType inspectMethType) : base(regionName, methName, inspectMethType)
        {
            ;
        }
        /// <summary>
        /// 区域颜色
        /// </summary>
        public Color RegionColor;

        public double dDisc = -1;
        public double CircleRadius = -1;
        public double CircleDiameter= -1;
        public double CircleArea = -1;
        public double CirclePerimeter = -1;

        public List<FitCircleData> circleDatas = new List<FitCircleData>();

        //检测的输出项
        public List<Meth_CircleDistancesMeasureOutputParam> list_OutputData = new List<Meth_CircleDistancesMeasureOutputParam>();
        //判断结果
        public JudgeResultType strDiscAnalyResult = JudgeResultType.None;
        public JudgeResultType strRadiusAnalyResult = JudgeResultType.None;
        public JudgeResultType strDiameterAnalyResult = JudgeResultType.None;
        public JudgeResultType strAreaAnalyResult = JudgeResultType.None;
        public JudgeResultType strPerimeterAnalyResult = JudgeResultType.None;
        public HObject PreprocessedImage = null;


    }

    public class FitPointItem
    {
        #region 枚举
    
        public enum FitCircleMeth
        {
            algebraic,
            ahuber,
            atukey,
            geometric,
            geohuber,
            geotukey,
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
        public enum ResultJudgeType
        {
            全测,
            取均值,
            取中值,
            取差异值,
            取最大值,
            取最小值,
        }
        public enum FitPointType
        {
            圆,
        }
        public enum ImageType
        {
            原图 = 0,
            红 = 1,
            绿 = 2,
            蓝 = 3,
            黑白 = 4,
        }
        #endregion
        #region 构造
        public FitPointItem() { }
        public FitPointItem(string name, Color color, FitPointType fitPointType)
        {
            this.Name = name;
            this.ItemColor = color;
            this.fitPointType = fitPointType;

        }
        #endregion
        #region 参数
        [CategoryAttribute("子项参数"), DisplayName("名称")]
        public string Name { get; set; }
        /// <summary>
        /// 该检测区域的颜色
        /// </summary>
        [XmlIgnore]
        [CategoryAttribute("子项参数"), DisplayName("颜色")]
        public Color ItemColor
        {
            get { return Color.FromArgb(_RegionColor); }
            set { _RegionColor = value.ToArgb(); }
        }

        [XmlElement("RegionColor")]
        public int _RegionColor;

        [CategoryAttribute("子项参数"), DisplayName("拟合方式")]
        public FitPointType fitPointType { get; set; } = FitPointType.圆;
        [CategoryAttribute("子项参数"), DisplayName("复制图像")]
        public bool CopyImg { get; set; } = true;
        [CategoryAttribute("子项参数"), DisplayName("测量通道")]
        public ImageType imageType { get; set; } = ImageType.黑白;
        [CategoryAttribute("位置参数"), DisplayName("卡尺数目")]
        public int CailberNum { get; set; } = 20;
        [CategoryAttribute("位置参数"), DisplayName("长度1")]
        public int Length1 { get; set; } = 10;
        [CategoryAttribute("位置参数"), DisplayName("长度2")]
        public int Length2 { get; set; } = 4;
        [CategoryAttribute("位置参数"), DisplayName("测量方向")]
        public string Direct { get; set; } = "outer";


        //测量圆坐标
        public double MeasureCircleRow = 0;
        public double MeasureCircleCol = 0;
        public double MeasureCircleRadius = 0;


        [CategoryAttribute("测量参数"), DisplayName("边缘平滑")]
        public double Sigma { get; set; } = 0.4;
        [CategoryAttribute("测量参数"), DisplayName("差异幅度")]
        public double ThresholdValue { get; set; } = 10;
        [CategoryAttribute("测量参数"), DisplayName("提取极性")]
        public Transition transition { get; set; } = Transition.all;
        [CategoryAttribute("测量参数"), DisplayName("提取点")]
        public PointSelect pointSelect { get; set; } = PointSelect.all;


        [CategoryAttribute("拟合圆参数"), DisplayName("拟合方法")]
        public FitCircleMeth fitCircleMeth { get; set; } = FitCircleMeth.geotukey;
        [CategoryAttribute("拟合圆参数"), DisplayName("拟合点索引")]
        public int PointSelectIndex { get; set; } = 1;
        [CategoryAttribute("拟合圆参数"), DisplayName("忽略数目")]
        public int IgnorePoint { get; set; } = 4;

        [CategoryAttribute("不检区参数"), DisplayName("1-1:开启不检区")]
        public bool UseMask { get; set; } = false;

        [CategoryAttribute("不检区参数"), DisplayName("1-5:提取Min")]
        public int ThresMin { get; set; } = 10;
        [CategoryAttribute("不检区参数"), DisplayName("1-6:提取Max")]
        public int ThresMax { get; set; } = 255;
        [CategoryAttribute("不检区参数"), DisplayName("1-7:区域放大尺寸")]
        public int DilaSize { get; set; } = 5;
        [CategoryAttribute("不检区参数"), DisplayName("1-2:取最大面积")]
        public bool UseMaxRegion { get; set; } = true;
        [CategoryAttribute("不检区参数"), DisplayName("1-3:是否填充")]
        public bool FillUpRegion { get; set; } = false;
        [CategoryAttribute("不检区参数"), DisplayName("1-4:转内接圆")]
        public bool CircleTran { get; set; } = false;
        [CategoryAttribute("不检区参数"), DisplayName("2-1:开启灰度填充")]
        public bool PaintGray { get; set; } = false;
        [CategoryAttribute("不检区参数"), DisplayName("2-2:填充灰度值")]
        public int PaintGrayValue { get; set; } = 150;

        [CategoryAttribute("圆塑性参数"), DisplayName("启用重塑性")]
        public bool UseReShape { get; set; } = false;
        [CategoryAttribute("圆塑性参数"), DisplayName("放大尺寸")]
        public int ShapeDila { get; set; } = 10;
        [CategoryAttribute("预处理参数"), DisplayName("启用")]
        public bool UseScale { get; set; } = false;
        [CategoryAttribute("预处理参数"), DisplayName("系数")]
        public int ScaleAdd { get; set; } = -50;



        public List<MeasureItem> measureItems = new List<MeasureItem>();
        [XmlIgnore]
        public HObject MeasureArea = new HObject();
        #endregion
        #region 方法
        public void GenMeasureArea()
        {
            MeasureArea.Dispose();
            MeasureArea.GenEmptyObj();
            foreach (var item in measureItems)
            {
                item.MeasureRectangle.Dispose();
                HOperatorSet.GenRectangle2(out item.MeasureRectangle, item.LocaCenterRow, item.LocaCenterColumn, item.Phi, Length1, Length2);
                HObject tran1;
                HOperatorSet.Union2(MeasureArea, item.MeasureRectangle, out tran1);
                MeasureArea.Dispose();
                MeasureArea = tran1;
            }

        }

        public void GetMeasureCircleArea(out HObject measureRegion)
        {
            measureRegion = new HObject();
            measureRegion.GenEmptyObj();

            HObject circleRegion;
            HOperatorSet.GenCircle(out circleRegion, MeasureCircleRow, MeasureCircleCol, MeasureCircleRadius);
            HObject tran;
            HOperatorSet.ErosionCircle(circleRegion, out tran, 2);
            measureRegion.Dispose();
            HOperatorSet.Difference(circleRegion, tran, out measureRegion);


            foreach (var item in measureItems)
            {
                item.MeasureRectangle.Dispose();
                HOperatorSet.GenRectangle2(out item.MeasureRectangle, item.LocaCenterRow, item.LocaCenterColumn, item.Phi, Length1, Length2);
                HObject tran1;
                HOperatorSet.Union2(measureRegion, item.MeasureRectangle, out tran1);
                measureRegion.Dispose();
                measureRegion = tran1;
            }

            tran.Dispose();
            circleRegion.Dispose();
        }
        public void ShowDirect(HTuple halconWindow)
        {
            foreach (var item in measureItems)
            {
                if (Direct == "inner")
                {
                    HOperatorSet.DispArrow(halconWindow, item.LocaCenterRow, item.LocaCenterColumn, MeasureCircleRow, MeasureCircleCol, 1);
                }
                else
                {
                    HOperatorSet.DispArrow(halconWindow, MeasureCircleRow, MeasureCircleCol, item.LocaCenterRow, item.LocaCenterColumn, 1);
                }
            }

        }
        #endregion
        public class MeasureItem
        {
            public MeasureItem() { }
            public MeasureItem(string name, double centerRow, double centerCol, double phi)
            {
                this.LocaCenterRow = centerRow;
                this.LocaCenterColumn = centerCol;
                this.Phi = phi;
                this.Name = name;
            }
            [CategoryAttribute("测量矩形"), DisplayName("中心点行")]
            public string Name { get; set; } = "";
            [CategoryAttribute("测量矩形"), DisplayName("中心点行")]
            public double LocaCenterRow { get; set; } = 200;
            [CategoryAttribute("测量矩形"), DisplayName("中心点列")]
            public double LocaCenterColumn { get; set; } = 200;
            [CategoryAttribute("测量矩形"), DisplayName("弧度")]
            public double Phi { get; set; } = 3;


            [XmlIgnore]
            public HObject MeasureRectangle = new HObject();

        }
    }

    public class FitCircleData
    {
        public double CircleRadius = -1;
        public double CircleDiameter = -1;
        public double CircleArea = -1;
        public double CirclePerimeter = -1;
    }

}
