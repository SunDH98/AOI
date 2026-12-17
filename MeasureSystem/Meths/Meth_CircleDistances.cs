using HalconDotNet;
using InspectionSystem.MatchMeths;
using MeasureSystem.Enums;
using MeasureSystem.MethViews;
using MeasureSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using CommonDatas = MeasureSystem.Models.CommonDatas;
using InitStatus = MeasureSystem.Enums.InitStatus;
using RunMode = MeasureSystem.Enums.RunMode;

namespace MeasureSystem.Meths
{
    public class Meth_CircleDistances : IMeasureMeth,IUnionMeasureAnalyzeJudge
    {
        public Meth_CircleDistances(string regionDir, string methName)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + MeasureMethType.多拟合圆检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + MeasureMethType.多拟合圆检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + MeasureMethType.多拟合圆检测 + "_" + methName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = regionDir + "\\" + InspectMethType.一维多圆测量 + "_" + methName;
                baseParam.MethType = MeasureMethType.多拟合圆检测;
                baseParam.MethName = methName;
                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;
             
                if (InitParam())
                {
                    initStatus = InitStatus.初始化完成;
                }
                CheckParam();
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.量测方法初始化异常;
                Log.Error("方法:" + MeasureMethType.多拟合圆检测.ToString() + "_" + methName + "初始化失败" + ex.Message);
            }

        }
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

      
        public InitStatus initStatus;


        #region 接口方法
        public void CheckParam()
        {
            //正常情况下除了第一次
            if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethCircleDistancesAnalyzeType)).Length)
            {
                string[] judgeItems = Enum.GetNames(typeof(MethCircleDistancesAnalyzeType));
                if (judgeParam.AnalyzeItems.Count == 0)
                {
                    for (int i = 0; i < judgeItems.Length; i++)
                    {
                        MeasureAnalyzeItem analyzeItem = judgeParam.AnalyzeItems.FirstOrDefault(s => s.AnalyzeName == judgeItems[i]);
                        if (analyzeItem == null)
                        {
                            judgeParam.AnalyzeItems.Add(new MeasureAnalyzeItem(judgeItems[i], i));
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < judgeItems.Count(); i++)
                    {
                        if (judgeParam.AnalyzeItems.FirstOrDefault(s => s.AnalyzeName == judgeItems[i]) == null)
                        {
                            judgeParam.AnalyzeItems.Add(new MeasureAnalyzeItem(judgeItems[i], i));
                            continue;
                        }
                    }
                }

            }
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

        public InspectionSystem.InspectMeths.JudgeParam GetJudgeParam()
        {
            return judgeParam;
        }

        public bool InitParam()
        {
            try
            {
                XmlSerializer xsInspect = new XmlSerializer(typeof(Meth_CircleDistancesInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(Meth_CircleDistancesBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(Meth_CircleDistancesJudgeParam));
               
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
                Log.Error(MeasureMethType.多拟合圆检测.ToString() + "方法参数初始化异常" + ex.Message);
                initStatus = Enums.InitStatus.量测方法初始化异常;
                return false;
            }
        }

        public bool SaveParam(InspectParam inspectParam = null, InspectionSystem.InspectMeths.JudgeParam judgeParam = null, BaseParam baseParam = null)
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
                Log.Error(MeasureMethType.多拟合圆检测.ToString() +"方法参数保存异常"+ex.Message);
                return false;
            }
        }


        public bool StartInspect(List<HObject> img,  MeasureResult inspectResult, CommonDatas commonDatas, RunMode runMode)
        {
            Inspect(img, inspectResult, ref commonDatas, runMode);
            return true;
        }

        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + MeasureMethType.多拟合圆检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + MeasureMethType.多拟合圆检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + MeasureMethType.多拟合圆检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";

                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + MeasureMethType.多拟合圆检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);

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

        private void Inspect(List<HObject> imgs,  MeasureResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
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


                List<HObject> FitCircleCountor = new List<HObject>();

                imgWidth.Dispose(); imgHeight.Dispose();
                HOperatorSet.GetImageSize(imgs[0], out imgWidth, out imgHeight);

           

                double Circlesdistance = 99;

                double pixelValue = commonDatas.CamerePixRatio * commonDatas.MeasureSystemScale * inspectParam.dCompensation;
                #endregion
                for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                {
                    try
                    {
                        CryResultMes mes = inspectResult.CryInspectMes[CryIndex];
                        InspectedInfo = new Meth_CircleDistancesInspectedInfo(baseParam.MethName, baseParam.MethType);
                        InspectedInfo.MethDefect = new DefectMes(baseParam.MethName, MeasureMethType.多拟合圆检测);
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
                                HOperatorSet.ScaleImage(imgs[(int)item.imageType], out InspectImage, 2, item.ScaleAdd);
                                InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "预处理图像", ProcessRegionMes.中间过程区域, InspectImage.Clone()));
                            }
                            else
                            {
                                InspectImage.Clone();
                                InspectImage = imgs[(int)item.imageType].Clone();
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
                                InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "拟合位置", ProcessRegionMes.中间过程区域, circleTran.Clone()));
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
                                InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "剔除区域", ProcessRegionMes.中间过程区域, MaskRegion.Clone()));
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
                                        HOperatorSet.PaintRegion(MaskRegion, InspectImage, out paintImg, item.PaintGrayValue, "fill");
                                        string tran = Enums.EnumExtensions.GetDescription(item.transition);
                                        string pointSelect= Enums.EnumExtensions.GetDescription(item.pointSelect);
                                        HOperatorSet.MeasurePos(paintImg, MeasureHandle, item.Sigma, item.ThresholdValue, tran, pointSelect, out RowEdge, out ColEdge, out Amplitude, out distance);
                                        paintImg.Dispose();
                                    }
                                    else
                                    {
                                        string tran = Enums.EnumExtensions.GetDescription(item.transition);
                                        string pointSelect = Enums.EnumExtensions.GetDescription(item.pointSelect);
                                        HOperatorSet.MeasurePos(InspectImage, MeasureHandle, item.Sigma, item.ThresholdValue, tran, pointSelect, out RowEdge, out ColEdge, out Amplitude, out distance);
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

                            InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "测量位置", ProcessRegionMes.中间过程区域, MeasureRec.Clone()));

                            InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_测量点", ProcessRegionMes.中间过程区域, MeasureLinePoint.Clone()));
                            FitCircleData circleData = new FitCircleData();
                            if (selectRow.Length > 3)
                            {
                                pointCountorXlD.Dispose();
                                HOperatorSet.GenContourPolygonXld(out pointCountorXlD, selectRow.TupleConcat(selectRow.TupleSelect(0)), selectCol.TupleConcat(selectCol.TupleSelect(0)));

                                InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_点初圆", ProcessRegionMes.中间过程区域, pointCountorXlD.Clone()));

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
                                    InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_重塑圆范围", ProcessRegionMes.中间过程区域, tran2.Clone()));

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
                                    InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_重塑后测量点", ProcessRegionMes.中间过程区域, reShapePoint.Clone()));

                                    pointCountorXlD.Dispose();
                                    HOperatorSet.GenContourPolygonXld(out pointCountorXlD, selectRow.TupleConcat(selectRow.TupleSelect(0)), selectCol.TupleConcat(selectCol.TupleSelect(0)));

                                    InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_重塑后点初圆", ProcessRegionMes.中间过程区域, pointCountorXlD.Clone()));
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
                                    InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_拟合圆", ProcessRegionMes.中间过程区域, CircleCountorXLD.Clone()));

                                    HObject tran;
                                    HOperatorSet.ConcatObj(regionInfo.DefectRegion, CircleCountorXLD, out tran);
                                    regionInfo.DefectRegion.Dispose();
                                    regionInfo.DefectRegion = tran;

                                    HTuple ra, rb, phi;
                                    double radius = -1;

                                    HOperatorSet.EllipticAxisXld(CircleCountorXLD, out ra, out rb, out phi);
                                    radius = ra*pixelValue;

                                    circleData.CircleRadius = radius;
                                    circleData.CircleDiameter = circleData.CircleRadius * 2;
                                    circleData.CirclePerimeter = Math.PI * circleData.CircleRadius * 2;
                                    circleData.CircleArea = Math.PI * circleData.CircleRadius * circleData.CircleRadius;

                                    circleData.CircleRadius = Math.Round(circleData.CircleRadius, inspectParam.nDecimalPlaces);
                                    circleData.CircleDiameter = Math.Round(circleData.CircleDiameter, inspectParam.nDecimalPlaces);
                                    circleData.CircleArea = Math.Round(circleData.CircleArea, inspectParam.nDecimalPlaces);
                                    circleData.CirclePerimeter = Math.Round(circleData.CirclePerimeter, inspectParam.nDecimalPlaces);
                                    ra.Dispose();
                                    rb.Dispose();
                                    phi.Dispose();

                                }
                                catch (Exception ex)
                                {
                                    InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "_拟合圆环失败", ProcessRegionMes.查找区域, CircleCountorXLD.Clone()));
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
                                    HTuple dist;
                                    HOperatorSet.DistancePp(circleDifRow1, circleDifCol1, circleDifRow2, circleDifCol2, out dist);
                                    Circlesdistance = dist.D;
                                }
                            }
                        }
                        else
                        {
                            Circlesdistance = 0;
                        }
                        regionInfo.ObjName = ProcessRegionMes.结果区域;
                        InspectedInfo.MethDefect.defectRegionInfos.Add(regionInfo);
                       
                        InspectedInfo.dDisc = Circlesdistance * pixelValue;//结果距离
                        InspectedInfo.dDisc = Math.Round(InspectedInfo.dDisc, inspectParam.nDecimalPlaces);
                        InspectedInfo.circleDatas = fitCircleDatas;

                        JudgeAnalyzeCol(mes, commonDatas, InspectedInfo);

                        mes.cryInspectedInfos.Add(InspectedInfo);
                        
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
              
                foreach (HObject item in FitCircleCountor)
                {
                    item.Dispose();
                }
                FitCircleCountor.Clear();
                #endregion
            }

        }
     
        public void JudgeAnalyzeCol(CryResultMes cryInspectMes,CommonDatas commonDatas, CryResultInfo.CryResultInfo cryInspectedInfo)
        {
            double pixelValue = commonDatas.CamerePixRatio * commonDatas.MeasureSystemScale * inspectParam.dCompensation;
            if (cryInspectedInfo is Meth_CircleDistancesInspectedInfo)
            {
                Meth_CircleDistancesInspectedInfo info = cryInspectedInfo as Meth_CircleDistancesInspectedInfo;
                object judgeValue = 0;
                bool haveNG = false;
                foreach (MeasureAnalyzeItem item in judgeParam.AnalyzeItems)
                {
                    haveNG = false;
                    judgeValue = GetJudgeValue(item.AnalyzeIndex, info);
                    JudgeResultType judgeResultType = JudgeResultType.None;
                    if (judgeValue is List<double>)
                    {
                        List<double> da = judgeValue as List<double>;

                        foreach (double dt in da)
                        {
                            if (item.StandardJudgeEnable)
                            {
                                if (!item.JudgeStandItemReuslt(dt))
                                {
                                    judgeResultType = JudgeResultType.NG;
                                    haveNG = true;
                                }
                                else
                                {
                                    judgeResultType = JudgeResultType.OK;
                                }
                            }
                            else
                            {
                                if (item.Enable)
                                {
                                    if (!item.JudgeItemReuslt(dt, (InspectionSystem.JudgeAndOrType)judgeParam.mJudgeAndOrType))
                                    {
                                        judgeResultType = JudgeResultType.NG;
                                        haveNG = true;
                                    }
                                    else
                                    {
                                        judgeResultType = JudgeResultType.OK;
                                    }
                                }
                                else
                                {
                                    judgeResultType = JudgeResultType.None;
                                }
                            }

                            if (item.IsOutMes)
                            {
                                MeasureOutputMes measureOutputParam = new MeasureOutputMes(baseParam.MethName, pixelValue, judgeResultType, dt, item);
                                info.list_OutputData.Add(measureOutputParam);
                            }
                        }
                    }
                    else
                    {

                        if (item.StandardJudgeEnable)
                        {
                            if (!item.JudgeStandItemReuslt((double)judgeValue))
                            {
                                judgeResultType = JudgeResultType.NG;
                                haveNG = true;
                            }
                            else
                            {
                                judgeResultType = JudgeResultType.OK;
                            }
                        }
                        else
                        {
                            if (item.Enable)
                            {
                                if (!item.JudgeItemReuslt((double)judgeValue, (InspectionSystem.JudgeAndOrType)judgeParam.mJudgeAndOrType))
                                {
                                    judgeResultType = JudgeResultType.NG;
                                    haveNG = true;

                                }
                                else
                                {
                                    judgeResultType = JudgeResultType.OK;
                                }
                            }
                            else
                            {
                                judgeResultType = JudgeResultType.None;
                            }
                        }
                       
                        if (item.IsOutMes)
                        {
                            MeasureOutputMes measureOutputParam = new MeasureOutputMes(baseParam.MethName, pixelValue, judgeResultType, (double)judgeValue, item);
                            info.list_OutputData.Add(measureOutputParam);
                        }
                    }

                    if (item.StandardJudgeEnable)
                    {
                        if (haveNG)
                        {
                            info.JudgeMesItem[item.AnalyzeName] = JudgeResultType.NG;
                        }
                        else
                        {
                            info.JudgeMesItem[item.AnalyzeName] = JudgeResultType.OK;
                        }
                    }
                    else
                    {
                        if (item.Enable)
                        {
                            if (haveNG)
                            {
                                info.JudgeMesItem[item.AnalyzeName] = JudgeResultType.NG;
                            }
                            else
                            {
                                info.JudgeMesItem[item.AnalyzeName] = JudgeResultType.OK;
                            }
                        }
                        else
                        {
                            info.JudgeMesItem[item.AnalyzeName] = JudgeResultType.None;
                        }
                    }

                }
            }
        }

        object GetJudgeValue(int methTypeIndex, Meth_CircleDistancesInspectedInfo cryInspectedInfo)
        {
            switch ((MethCircleDistancesAnalyzeType)methTypeIndex)
            {
                case MethCircleDistancesAnalyzeType.圆间距:
                    return cryInspectedInfo.dDisc;
                case MethCircleDistancesAnalyzeType.半径:
                    {
                        List<double> ra = new List<double>();
                        foreach (var item in cryInspectedInfo.circleDatas)
                        {
                            ra.Add(item.CircleRadius);
                        }
                        return ra;
                    }
                case MethCircleDistancesAnalyzeType.直径:
                    {
                        List<double> ra = new List<double>();
                        foreach (var item in cryInspectedInfo.circleDatas)
                        {
                            ra.Add(item.CircleDiameter);
                        }
                        return ra;
                    }
                case MethCircleDistancesAnalyzeType.周长:
                    {
                        List<double> ra = new List<double>();
                        foreach (var item in cryInspectedInfo.circleDatas)
                        {
                            ra.Add(item.CirclePerimeter);
                        }
                        return ra;
                    }
                case MethCircleDistancesAnalyzeType.面积:
                    {
                        List<double> ra = new List<double>();
                        foreach (var item in cryInspectedInfo.circleDatas)
                        {
                            ra.Add(item.CircleArea);
                        }
                        return ra;
                    }
                default:
                    return 0;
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

        public override string ToString()
        {
            return baseParam.MethName + "||" + baseParam.MethType;
        }

        public IMethForm GetMethForm(MatchItem matchItem)
        {
            MethViews.FormFitCircleMethParam formFitCircleMethParam = new FormFitCircleMethParam(matchItem, this);
            formFitCircleMethParam.Dock = System.Windows.Forms.DockStyle.Fill;
            formFitCircleMethParam.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            formFitCircleMethParam.TopLevel = false;
            formFitCircleMethParam.Show();
            return formFitCircleMethParam;
        }

        public BindingList<MeasureAnalyzeItem> GetUnionAnalyzeItem()
        {
            return judgeParam.unionAnalyzeItems;
        }

        public BindingList<MeasureAnalyzeItem> GetAnalyzeItem()
        {
            return judgeParam.AnalyzeItems;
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
      
    }

    public class Meth_CircleDistancesJudgeParam : InspectionSystem.InspectMeths.JudgeParam
    {
        public BindingList<MeasureAnalyzeItem> AnalyzeItems = new BindingList<MeasureAnalyzeItem>();

        public BindingList<MeasureAnalyzeItem> unionAnalyzeItems = new BindingList<MeasureAnalyzeItem>();
    }

   
 
    public class Meth_CircleDistancesInspectedInfo : CryResultInfo.CryResultInfo
    {
        public Meth_CircleDistancesInspectedInfo( string methName, MeasureMethType inspectMethType) : base( methName, inspectMethType)
        {
            ;
        }
        [DisplayName("圆间距")]
        public double dDisc { get; set; } = -1;

        public List<FitCircleData> circleDatas = new List<FitCircleData>();

     
 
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
        public ImageType imageType { get; set; } = ImageType.原图;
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
        public Transition transition { get; set; } = Transition.所有;
        [CategoryAttribute("测量参数"), DisplayName("提取点")]
        public PointSelect pointSelect { get; set; } = PointSelect.所有;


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
        [DisplayName("圆半径")]
        public double CircleRadius { get; set; } = -1;
        [DisplayName("圆直径")]
        public double CircleDiameter { get; set; } = -1;
        [DisplayName("圆面积")]
        public double CircleArea { get; set; } = -1;
        [DisplayName("圆周长")]
        public double CirclePerimeter { get; set; } = -1;
    }
    public enum MethCircleDistancesAnalyzeType
    {
        圆间距,
        半径,
        直径,
        周长,
        面积
    }
}
