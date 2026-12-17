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
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace MeasureSystem.Meths
{
    public class Meth_PositionOffset : IMeasureMeth,IUnionMeasureAnalyzeJudge
    {
        public Meth_PositionOffset(string regionDir, string methName)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + MeasureMethType.位置偏移检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + MeasureMethType.位置偏移检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + MeasureMethType.位置偏移检测 + "_" + methName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = regionDir + "\\" + InspectMethType.一维多圆测量 + "_" + methName;
                baseParam.MethType = MeasureMethType.位置偏移检测;
                baseParam.MethName = methName;
                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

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
                CheckParam();
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.量测方法初始化异常;
                Log.Error("方法:" + MeasureMethType.位置偏移检测.ToString() + "_" + methName + "初始化失败");
                Log.Exception(ex);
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

        public Meth_PositionOffsetBaseParam baseParam = new Meth_PositionOffsetBaseParam();
        public Meth_PositionOffsetInspectParam inspectParam = new Meth_PositionOffsetInspectParam();
        public Meth_PositionOffsetJudgeParam judgeParam = new Meth_PositionOffsetJudgeParam();


        public InitStatus initStatus;
       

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

        public InspectionSystem.InspectMeths.JudgeParam GetJudgeParam()
        {
            return judgeParam;
        }

        public bool InitParam()
        {
            try
            {

                XmlSerializer xsInspect = new XmlSerializer(typeof(Meth_PositionOffsetInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(Meth_PositionOffsetBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(Meth_PositionOffsetJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    //Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as Meth_PositionOffsetInspectParam;
                        stream.Close();
                    }
                    foreach (var item in inspectParam._JudgeItems)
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
                        judgeParam = xsJudge.Deserialize(stream) as Meth_PositionOffsetJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as Meth_PositionOffsetBaseParam;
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

                Log.Error("方法参数初始化异常");
                Log.Exception(ex);
                initStatus = InitStatus.量测方法初始化异常;

                return false;
            }
        }

        public bool SaveParam(InspectParam inspectParam = null, InspectionSystem.InspectMeths.JudgeParam judgeParam = null, BaseParam baseParam = null)
        {
            try
            {
                if (inspectParam != null)
                {
                    if (inspectParam is Meth_PositionOffsetInspectParam)
                    {
                        this.inspectParam = inspectParam as Meth_PositionOffsetInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is Meth_PositionOffsetJudgeParam)
                    {
                        this.judgeParam = judgeParam as Meth_PositionOffsetJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is Meth_PositionOffsetBaseParam)
                    {
                        this.baseParam = baseParam as Meth_PositionOffsetBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(Meth_PositionOffsetInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(Meth_PositionOffsetJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(Meth_PositionOffsetBaseParam));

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

                Log.Error("方法参数保存异常");
                Log.Exception(ex);

                return false;
            }
        }


        public bool StartInspect(List<HObject> imgs, MeasureResult inspectResult, CommonDatas commonDatas, RunMode runMode)
        {
            Inspect(imgs, inspectResult, commonDatas, runMode);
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
                foreach (var item in inspectParam._JudgeItems)
                {
                    item.DisposeData();
                }
            }
            catch (Exception ex)
            {
            }
        }
        #endregion

        private void Inspect(List<HObject> imgs, MeasureResult inspectResult, CommonDatas commonDatas, RunMode runMode)
        {

            if (inspectParam.bisOpenInsp)
            {
                #region 变量定义
                Meth_PositionOffsetInspectedInfo InspectedInfo;

                HObject emptyRegion;
                HObject measureItemAfRegion;

                HObject MeasureLinePoint;
                HObject MeasureLineRegion;
                HObject MeasureRec;
                HObject InspectImage;

                HObject FitLine1;
                HObject FitLine2;
                HObject reShapePoint;
                HObject skeleton;
                HObject ResultArea;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out measureItemAfRegion);
                HOperatorSet.GenEmptyObj(out MeasureLinePoint);
                HOperatorSet.GenEmptyObj(out MeasureLineRegion);
                HOperatorSet.GenEmptyObj(out MeasureRec);
                HOperatorSet.GenEmptyObj(out InspectImage);
                HOperatorSet.GenEmptyObj(out FitLine1);
                HOperatorSet.GenEmptyObj(out FitLine2);
                HOperatorSet.GenEmptyObj(out reShapePoint);
                HOperatorSet.GenEmptyObj(out skeleton);
                HOperatorSet.GenEmptyObj(out ResultArea);

                HTuple imgWidth = new HTuple();
                HTuple imgHeight = new HTuple();
                HTuple MeasureHandle = new HTuple();
                HTuple measureItemRow = new HTuple(), measureItemCol = new HTuple(), measureItemPhi = new HTuple(), measureItemArea = new HTuple();

                HTuple RowEdge = new HTuple(), ColEdge = new HTuple(), Amplitude = new HTuple(), distance = new HTuple();
                HTuple FitLineRow1 = new HTuple(), FitLineRow2 = new HTuple(), FitLineCol1 = new HTuple(), FitLineCol2 = new HTuple(), fitNc = new HTuple(), fitNr = new HTuple(), fitDistance = new HTuple();

                HTuple distPointRow1 = new HTuple(), distPointCol1 = new HTuple(), distPointRow2 = new HTuple(), distPointCol2 = new HTuple();

                HTuple isEqual = new HTuple();
                HTuple selectRow = new HTuple(), selectCol = new HTuple();


                imgWidth.Dispose(); imgHeight.Dispose();
                HOperatorSet.GetImageSize(imgs[0], out imgWidth, out imgHeight);



                double pixelValue = commonDatas.CamerePixRatio * commonDatas.MeasureSystemScale * inspectParam.dCompensation;
                #endregion
                for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                {
                    try
                    {
                        CryResultMes mes = inspectResult.CryInspectMes[CryIndex];

                        InspectedInfo = new Meth_PositionOffsetInspectedInfo(baseParam.MethName, baseParam.MethType);
                        InspectedInfo.MethDefect= new DefectMes(baseParam.MethName, MeasureMethType.位置偏移检测);
                        MeasureLinePoint.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLinePoint);
                        MeasureLineRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLineRegion);

                        DefectRegionInfo regionInfo = new DefectRegionInfo();
                        List<PositionOffsetResult> positionOffsetResults = new List<PositionOffsetResult>();
                        foreach (PositionOffsetJudgeItem item in inspectParam._JudgeItems)
                        {
                            PositionOffsetResult positionOffsetResult = new PositionOffsetResult();

                            MeasureLinePoint.Dispose();
                            MeasureLinePoint.GenEmptyObj();
                            if (item.UseScale)
                            {
                                InspectImage.Dispose();
                                HOperatorSet.ScaleImage(imgs[(int)item.imageType], out InspectImage, 2, item.ScaleAdd);
                                InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "预处理图像", ProcessRegionMes.中间过程区域, InspectImage.Clone()));
                            }
                            else
                            {
                                InspectImage.Dispose();
                                InspectImage = imgs[(int)item.imageType].Clone();
                            }

                            #region 对象1
                            selectRow.Dispose(); selectCol.Dispose();
                            selectRow = new HTuple(); selectCol = new HTuple();
                            FitLine1.Dispose(); FitLine2.Dispose();
                            HOperatorSet.GenEmptyObj(out FitLine1);
                            HOperatorSet.GenEmptyObj(out FitLine2);

                            #region 一号线
                            #region 获取过渡点
                            foreach (PositionOffsetFitlineItem.MeasureItem measureItem in item._PositionOffsetFitlineItem1.measureItems_one)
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

                                    double angle = inspectResult.CryInspectMes[CryIndex].MatchPhi + measureItem.Phi;
                               
                                    MeasureHandle.Dispose();
                                    HOperatorSet.GenMeasureRectangle2(measureItemRow, measureItemCol, angle, item.Length1, item.Length2, imgWidth, imgHeight, "nearest_neighbor", out MeasureHandle);
                                    RowEdge.Dispose(); ColEdge.Dispose(); Amplitude.Dispose(); distance.Dispose();

                                    HOperatorSet.MeasurePos(InspectImage, MeasureHandle, item._PositionOffsetFitlineItem1.Sigma, item._PositionOffsetFitlineItem1.ThresholdValue, item._PositionOffsetFitlineItem1.transition.ToString(), item._PositionOffsetFitlineItem1.pointSelect.ToString(), out RowEdge, out ColEdge, out Amplitude, out distance);


                                    if (RowEdge.Length > 0)
                                    {
                                        HTuple tran;
                                        HOperatorSet.TupleConcat(selectRow, RowEdge[0], out tran);
                                        selectRow.Dispose();
                                        selectRow = tran;

                                        HTuple tran1;
                                        HOperatorSet.TupleConcat(selectCol, ColEdge[0], out tran1);
                                        selectCol.Dispose();
                                        selectCol = tran1;
                                    }
                                   

                                }
                                catch (Exception ex)
                                {

                                }


                            }
                            #endregion
                            #region 拟合线
                            reShapePoint.Dispose();
                            GenCrossRegion(selectRow, selectCol, out reShapePoint);
                            InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "线宽1_1号线测量点", ProcessRegionMes.中间过程区域, reShapePoint.Clone()));

                            if (selectRow.Length > 3)
                            {
                                MeasureLineRegion.Dispose();
                                HOperatorSet.GenContourPolygonXld(out MeasureLineRegion, selectRow, selectCol);
                                FitLineCol1.Dispose(); FitLineCol2.Dispose(); FitLineRow1.Dispose(); FitLineRow2.Dispose(); fitNc.Dispose(); fitNr.Dispose(); fitDistance.Dispose();
                                HOperatorSet.FitLineContourXld(MeasureLineRegion, item.fitlineAlgorithm.ToString(), -1, item.IgnorePoint, 5, 2, out FitLineRow1, out FitLineCol1, out FitLineRow2, out FitLineCol2, out fitNc, out fitNr, out fitDistance);
                                FitLine1.Dispose();
                                HOperatorSet.GenContourPolygonXld(out FitLine1, new HTuple(FitLineRow1.TupleConcat(FitLineRow2)), new HTuple(FitLineCol1.TupleConcat(FitLineCol2)));
                                InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "线宽1_1号线拟合线", ProcessRegionMes.中间过程区域, FitLine1.Clone()));

                            }


                            #endregion
                            #endregion
                            #region 二号线
                            selectRow.Dispose(); selectCol.Dispose();
                            selectRow = new HTuple(); selectCol = new HTuple();
                            #region 获取过渡点
                            foreach (PositionOffsetFitlineItem.MeasureItem measureItem in item._PositionOffsetFitlineItem1.measureItems_two)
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
                                    double angle = inspectResult.CryInspectMes[CryIndex].MatchPhi + measureItem.Phi;
                                    MeasureHandle.Dispose();
                                    HOperatorSet.GenMeasureRectangle2(measureItemRow, measureItemCol, angle, item.Length1, item.Length2, imgWidth, imgHeight, "nearest_neighbor", out MeasureHandle);
                                    RowEdge.Dispose(); ColEdge.Dispose(); Amplitude.Dispose(); distance.Dispose();

                                    HOperatorSet.MeasurePos(InspectImage, MeasureHandle, item._PositionOffsetFitlineItem1.Sigma, item._PositionOffsetFitlineItem1.ThresholdValue, item._PositionOffsetFitlineItem1.transition.ToString(), item._PositionOffsetFitlineItem1.pointSelect.ToString(), out RowEdge, out ColEdge, out Amplitude, out distance);


                                    if (RowEdge.Length > 0)
                                    {
                                        HTuple tran;
                                        HOperatorSet.TupleConcat(selectRow, RowEdge[0], out tran);
                                        selectRow.Dispose();
                                        selectRow = tran;

                                        HTuple tran1;
                                        HOperatorSet.TupleConcat(selectCol, ColEdge[0], out tran1);
                                        selectCol.Dispose();
                                        selectCol = tran1;
                                    }

                                }
                                catch (Exception ex)
                                {

                                }


                            }
                            #endregion
                            #region 拟合线
                            reShapePoint.Dispose();
                            GenCrossRegion(selectRow, selectCol, out reShapePoint);
                            InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "线宽1_2号线测量点", ProcessRegionMes.中间过程区域, reShapePoint.Clone()));
                            MeasureLineRegion.Dispose();

                            if (selectRow.Length > 3)
                            {
                                HOperatorSet.GenContourPolygonXld(out MeasureLineRegion, selectRow, selectCol);
                                FitLineCol1.Dispose(); FitLineCol2.Dispose(); FitLineRow1.Dispose(); FitLineRow2.Dispose(); fitNc.Dispose(); fitNr.Dispose(); fitDistance.Dispose();
                                HOperatorSet.FitLineContourXld(MeasureLineRegion, item.fitlineAlgorithm.ToString(), -1, item.IgnorePoint, 5, 2, out FitLineRow1, out FitLineCol1, out FitLineRow2, out FitLineCol2, out fitNc, out fitNr, out fitDistance);
                                FitLine2.Dispose();
                                HOperatorSet.GenContourPolygonXld(out FitLine2, new HTuple(FitLineRow1.TupleConcat(FitLineRow2)), new HTuple(FitLineCol1.TupleConcat(FitLineCol2)));
                                InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "线宽1_2号线拟合线", ProcessRegionMes.中间过程区域, FitLine2.Clone()));
                            }

                            #endregion
                            #endregion


                            #region 计算距离
                            distance.Dispose(); distPointRow1.Dispose(); distPointCol1.Dispose(); distPointRow2.Dispose(); distPointCol2.Dispose();
                            HOperatorSet.DistanceCcMinPoints(FitLine1, FitLine2, "fast_point_to_segment", out distance, out distPointRow1, out distPointCol1, out distPointRow2, out distPointCol2);
                            if (distance.Length > 0)
                            {
                                positionOffsetResult.lineWidthValue_one.distanceMin = distance.D;
                                MeasureLineRegion.Dispose();
                                HOperatorSet.GenRegionLine(out MeasureLineRegion, distPointRow1, distPointCol1, distPointRow2, distPointCol2);
                                skeleton.Dispose();
                                HOperatorSet.Skeleton(MeasureLineRegion, out skeleton);
                                MeasureLineRegion.Dispose();
                                HOperatorSet.GenContoursSkeletonXld(skeleton, out MeasureLineRegion, 1, "filter");
                                HObject tran11;
                                HOperatorSet.ConcatObj(ResultArea, MeasureLineRegion, out tran11);
                                ResultArea.Dispose();
                                ResultArea = tran11;
                            }
                            else
                            {
                                positionOffsetResult.lineWidthValue_one.distanceMin = -9999;
                            }

                            #endregion

                            #endregion
                            #region 对象2

                            selectRow.Dispose(); selectCol.Dispose(); ;
                            selectRow = new HTuple(); selectCol = new HTuple();
                            FitLine1.Dispose(); FitLine2.Dispose();
                            HOperatorSet.GenEmptyObj(out FitLine1);
                            HOperatorSet.GenEmptyObj(out FitLine2);
                            #region 一号线
                            #region 获取过渡点
                            foreach (PositionOffsetFitlineItem.MeasureItem measureItem in item._PositionOffsetFitlineItem2.measureItems_one)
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

                                    HOperatorSet.MeasurePos(InspectImage, MeasureHandle, item._PositionOffsetFitlineItem2.Sigma, item._PositionOffsetFitlineItem2.ThresholdValue, item._PositionOffsetFitlineItem2.transition.ToString(), item._PositionOffsetFitlineItem2.pointSelect.ToString(), out RowEdge, out ColEdge, out Amplitude, out distance);


                                    if (RowEdge.Length > 0)
                                    {
                                        HTuple tran;
                                        HOperatorSet.TupleConcat(selectRow, RowEdge[0], out tran);
                                        selectRow.Dispose();
                                        selectRow = tran;

                                        HTuple tran1;
                                        HOperatorSet.TupleConcat(selectCol, ColEdge[0], out tran1);
                                        selectCol.Dispose();
                                        selectCol = tran1;
                                    }

                                }
                                catch (Exception ex)
                                {

                                }


                            }
                            #endregion
                            #region 拟合线
                            reShapePoint.Dispose();
                            GenCrossRegion(selectRow, selectCol, out reShapePoint);
                            InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "线宽2_1号线测量点", ProcessRegionMes.中间过程区域, reShapePoint.Clone()));

                            if (selectRow.Length > 3)
                            {
                                MeasureLineRegion.Dispose();
                                HOperatorSet.GenContourPolygonXld(out MeasureLineRegion, selectRow, selectCol);
                                FitLineCol1.Dispose(); FitLineCol2.Dispose(); FitLineRow1.Dispose(); FitLineRow2.Dispose(); fitNc.Dispose(); fitNr.Dispose(); fitDistance.Dispose();
                                HOperatorSet.FitLineContourXld(MeasureLineRegion, item.fitlineAlgorithm.ToString(), -1, item.IgnorePoint, 5, 2, out FitLineRow1, out FitLineCol1, out FitLineRow2, out FitLineCol2, out fitNc, out fitNr, out fitDistance);
                                FitLine1.Dispose();
                                HOperatorSet.GenContourPolygonXld(out FitLine1, new HTuple(FitLineRow1.TupleConcat(FitLineRow2)), new HTuple(FitLineCol1.TupleConcat(FitLineCol2)));
                                InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "线宽2_1号线拟合线", ProcessRegionMes.中间过程区域, FitLine1.Clone()));
                            }

                            #endregion
                            #endregion
                            #region 二号线
                            selectRow.Dispose(); selectCol.Dispose();
                            selectRow = new HTuple(); selectCol = new HTuple();
                            #region 获取过渡点
                            foreach (PositionOffsetFitlineItem.MeasureItem measureItem in item._PositionOffsetFitlineItem2.measureItems_two)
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

                                    HOperatorSet.MeasurePos(InspectImage, MeasureHandle, item._PositionOffsetFitlineItem2.Sigma, item._PositionOffsetFitlineItem2.ThresholdValue, item._PositionOffsetFitlineItem2.transition.ToString(), item._PositionOffsetFitlineItem2.pointSelect.ToString(), out RowEdge, out ColEdge, out Amplitude, out distance);


                                    if (RowEdge.Length > 0)
                                    {
                                        HTuple tran;
                                        HOperatorSet.TupleConcat(selectRow, RowEdge[0], out tran);
                                        selectRow.Dispose();
                                        selectRow = tran;

                                        HTuple tran1;
                                        HOperatorSet.TupleConcat(selectCol, ColEdge[0], out tran1);
                                        selectCol.Dispose();
                                        selectCol = tran1;
                                    }

                                }
                                catch (Exception ex)
                                {

                                }


                            }
                            #endregion
                            #region 拟合线
                            reShapePoint.Dispose();
                            GenCrossRegion(selectRow, selectCol, out reShapePoint);
                            InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "线宽2_2号线测量点", ProcessRegionMes.中间过程区域, reShapePoint.Clone()));

                            if (selectRow.Length > 3)
                            {
                                MeasureLineRegion.Dispose();
                                HOperatorSet.GenContourPolygonXld(out MeasureLineRegion, selectRow, selectCol);
                                FitLineCol1.Dispose(); FitLineCol2.Dispose(); FitLineRow1.Dispose(); FitLineRow2.Dispose(); fitNc.Dispose(); fitNr.Dispose(); fitDistance.Dispose();
                                HOperatorSet.FitLineContourXld(MeasureLineRegion, item.fitlineAlgorithm.ToString(), -1, item.IgnorePoint, 5, 2, out FitLineRow1, out FitLineCol1, out FitLineRow2, out FitLineCol2, out fitNc, out fitNr, out fitDistance);
                                FitLine2.Dispose();
                                HOperatorSet.GenContourPolygonXld(out FitLine2, new HTuple(FitLineRow1.TupleConcat(FitLineRow2)), new HTuple(FitLineCol1.TupleConcat(FitLineCol2)));
                                InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(item.Name + "线宽2_2号线拟合线", ProcessRegionMes.中间过程区域, FitLine2.Clone()));
                            }

                            #endregion
                            #endregion


                            #region 计算距离
                            distance.Dispose(); distPointRow1.Dispose(); distPointCol1.Dispose(); distPointRow2.Dispose(); distPointCol2.Dispose();
                            HOperatorSet.DistanceCcMinPoints(FitLine1, FitLine2, "fast_point_to_segment", out distance, out distPointRow1, out distPointCol1, out distPointRow2, out distPointCol2);
                            if (distance.Length > 0)
                            {
                                positionOffsetResult.lineWidthValue_two.distanceMin = distance.D;
                                MeasureLineRegion.Dispose();
                                HOperatorSet.GenRegionLine(out MeasureLineRegion, distPointRow1, distPointCol1, distPointRow2, distPointCol2);
                                skeleton.Dispose();
                                HOperatorSet.Skeleton(MeasureLineRegion, out skeleton);
                                MeasureLineRegion.Dispose();
                                HOperatorSet.GenContoursSkeletonXld(skeleton, out MeasureLineRegion, 1, "filter");

                                HObject tran12;
                                HOperatorSet.ConcatObj(ResultArea, MeasureLineRegion, out tran12);
                                ResultArea.Dispose();
                                ResultArea = tran12;
                            }
                            else
                            {
                                positionOffsetResult.lineWidthValue_two.distanceMin = -9999;

                            }
                            #endregion

                            #endregion


                            positionOffsetResult.SetValueUnit(pixelValue);
                            positionOffsetResults.Add(positionOffsetResult);

                            InspectedInfo.PositionOffsetValue.Add(positionOffsetResult.GetPositionOffSetValue());//结果距离
                            InspectedInfo.LineWidthValues.AddRange(positionOffsetResult.GetLineWidthMin());
                            InspectedInfo.positionOffsetResults = positionOffsetResults;
                        }
                        InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo("所有线宽结果", ProcessRegionMes.结果区域, ResultArea.Clone()));
                        InspectedInfo.positionOffsetResults = positionOffsetResults;
                        JudgeAnalyzeCol(mes, commonDatas, InspectedInfo);

                    
                        inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                    }
                    catch (Exception ex)
                    {

                    }

                }

                #region 变量释放
                emptyRegion.Dispose();
                measureItemAfRegion.Dispose();
                MeasureLineRegion.Dispose();
                MeasureLinePoint.Dispose();
                MeasureRec.Dispose();
                FitLine1.Dispose();
                FitLine2.Dispose();
                skeleton.Dispose();

                imgWidth.Dispose();
                imgHeight.Dispose();
                MeasureHandle.Dispose();
                measureItemRow.Dispose();
                measureItemCol.Dispose();
                measureItemPhi.Dispose();
                measureItemArea.Dispose();

                RowEdge.Dispose();
                ColEdge.Dispose();
                Amplitude.Dispose();
                distance.Dispose();
                ResultArea.Dispose();
                reShapePoint.Dispose();
                FitLineRow1.Dispose();
                FitLineRow2.Dispose();
                FitLineCol1.Dispose();
                FitLineCol2.Dispose();
                fitNc.Dispose();
                fitNr.Dispose();
                fitDistance.Dispose();

                distPointRow1.Dispose();
                distPointCol1.Dispose();
                distPointRow2.Dispose();
                distPointCol2.Dispose();
                selectRow.Dispose();
                selectCol.Dispose();

                isEqual.Dispose();

                #endregion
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

        public BindingList<MeasureAnalyzeItem> GetUnionAnalyzeItem()
        {
            return judgeParam.unionAnalyzeItems;
        }

        public BindingList<MeasureAnalyzeItem> GetAnalyzeItem()
        {
            return judgeParam.AnalyzeItems;
        }

        public void JudgeAnalyzeCol(CryResultMes cryInspectMes, CommonDatas commonDatas, CryResultInfo.CryResultInfo cryInspectedInfo)
        {
            if (cryInspectedInfo is Meth_PositionOffsetInspectedInfo)
            {
                double pixelValue = commonDatas.CamerePixRatio * commonDatas.MeasureSystemScale * inspectParam.dCompensation;
                Meth_PositionOffsetInspectedInfo info = cryInspectedInfo as Meth_PositionOffsetInspectedInfo;
                List<double> judgeValue = new List<double>();
                bool haveNG = false;
                JudgeResultType judgeResultType = JudgeResultType.None;
                foreach (MeasureAnalyzeItem item in judgeParam.AnalyzeItems)
                {
                    haveNG = false;
                    judgeValue = GetJudgeValue(item.AnalyzeIndex, info);
                    foreach (double dt in judgeValue)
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

        List<double> GetJudgeValue(int methTypeIndex, Meth_PositionOffsetInspectedInfo cryInspectedInfo)
        {
            switch ((MethPositionOffsetAnalyzeType)methTypeIndex)
            {
                case MethPositionOffsetAnalyzeType.线宽:
                    return cryInspectedInfo.LineWidthValues;
                case MethPositionOffsetAnalyzeType.线宽差值:
                    return cryInspectedInfo.PositionOffsetValue;
                default:
                    return new List<double>();
            }
        }
        public override string ToString()
        {
            return baseParam.MethName + "||" + baseParam.MethType;
        }

        public IMethForm GetMethForm(MatchItem matchItem)
        {
            MethViews.FormPositionOffsetSet From = new FormPositionOffsetSet(matchItem, this);
            From.Dock = System.Windows.Forms.DockStyle.Fill;
            From.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            From.TopLevel = false;
            From.Show();
            return From;
        }

        public void CheckParam()
        {
            //正常情况下除了第一次
            if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethPositionOffsetAnalyzeType)).Length)
            {
                string[] judgeItems = Enum.GetNames(typeof(MethPositionOffsetAnalyzeType));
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
    }

    public class Meth_PositionOffsetBaseParam : BaseParam
    {

    }
    public class Meth_PositionOffsetInspectParam : InspectParam
    {
        /// <summary>
        /// 是否开启检测
        /// </summary>
        public bool bisOpenInsp = false;

        [CategoryAttribute("公共参数信息"), DisplayName("补偿值百分比")]
        public double dCompensation { get; set; } = 1;
        [CategoryAttribute("公共参数信息"), DisplayName("结果小数后保留位数")]
        public int nDecimalPlaces { get; set; } = 3;

        public List<PositionOffsetJudgeItem> _JudgeItems = new List<PositionOffsetJudgeItem>();

    }

    public class Meth_PositionOffsetJudgeParam : InspectionSystem.InspectMeths.JudgeParam
    {
        public BindingList<MeasureAnalyzeItem> AnalyzeItems = new BindingList<MeasureAnalyzeItem>();

        public BindingList<MeasureAnalyzeItem> unionAnalyzeItems = new BindingList<MeasureAnalyzeItem>();

        [Category("线宽卡控参数"), DisplayName("是否卡控")]
        public bool IsLineWidthJudge { get; set; } = false;

        [Category("线宽卡控参数"), DisplayName("最小值")]
        public double LineWidthJudgeMin { get; set; } = 0.1;

        [Category("线宽卡控参数"), DisplayName("最大值")]
        public double LineWidthJudgeMax { get; set; } = 4;


        [Category("线宽差值卡控参数"), DisplayName("是否卡控")]
        public bool IsLineWidthDiffJudge { get; set; } = false;

        [Category("线宽差值卡控参数"), DisplayName("最小值")]
        public double LineWidthDiffJudgeMin { get; set; } = 0.1;

        [Category("线宽差值卡控参数"), DisplayName("最大值")]
        public double LineWidthDiffJudgeMax { get; set; } = 4;

    }
 

    //结果的枚举类型

    public class Meth_PositionOffsetInspectedInfo : CryResultInfo.CryResultInfo
    {
        public Meth_PositionOffsetInspectedInfo(string methName, MeasureMethType inspectMethType) : base(methName, inspectMethType)
        {
            ;
        }
        public List<double> PositionOffsetValue = new List<double>();
        public List<double> LineWidthValues = new List<double>();

        public List<PositionOffsetResult> positionOffsetResults = new List<PositionOffsetResult>();

      

        public HObject PreprocessedImage = null;
    }

    public class PositionOffsetJudgeItem
    {
    
        public PositionOffsetJudgeItem() { }


        public PositionOffsetJudgeItem(string name, Color color)
        {
            Name = name;
            ItemColor = color;
        }
        [CategoryAttribute("子项参数"), DisplayName("名称")]
        public string Name { get; set; }
        [CategoryAttribute("子项参数"), DisplayName("复制图像")]
        public bool CopyImg { get; set; } = true;
        [CategoryAttribute("子项参数"), DisplayName("测量通道")]
        public ImageType imageType { get; set; } = ImageType.黑白;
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
        [CategoryAttribute("位置参数"), DisplayName("卡尺数目")]
        public int CailberNum { get; set; } = 20;
        [CategoryAttribute("位置参数"), DisplayName("长度1")]
        public int Length1 { get; set; } = 10;
        [CategoryAttribute("位置参数"), DisplayName("长度2")]
        public int Length2 { get; set; } = 4;


        [CategoryAttribute("拟合圆参数"), DisplayName("拟合方法")]
        public FitlineAlgorithm fitlineAlgorithm { get; set; } = FitlineAlgorithm.tukey;

        [CategoryAttribute("拟合圆参数"), DisplayName("忽略数目")]
        public int IgnorePoint { get; set; } = 4;

        [CategoryAttribute("预处理参数"), DisplayName("启用")]
        public bool UseScale { get; set; } = false;
        [CategoryAttribute("预处理参数"), DisplayName("系数")]
        public int ScaleAdd { get; set; } = -50;


        public PositionOffsetFitlineItem _PositionOffsetFitlineItem1 = new PositionOffsetFitlineItem();

        public PositionOffsetFitlineItem _PositionOffsetFitlineItem2 = new PositionOffsetFitlineItem();

        public HObject GetFitLineArea()
        {
            HObject Area;
            HObject area1;
            _PositionOffsetFitlineItem1.GetMeasureCircleArea(out area1, Length1, Length2);
            HObject area2;
            _PositionOffsetFitlineItem2.GetMeasureCircleArea(out area2, Length1, Length2);

            HOperatorSet.Union2(area1, area2, out Area);
            area1.Dispose();
            area2.Dispose();
            return Area;
        }
        public void ShowDirect(HTuple halconWindow, int size)
        {
            _PositionOffsetFitlineItem1.ShowDirect(halconWindow, size);
            _PositionOffsetFitlineItem2.ShowDirect(halconWindow, size);
            return;
        }
        public void GenMeasureArea()
        {
            _PositionOffsetFitlineItem1.GenMeasureArea(Length1, Length2);
            _PositionOffsetFitlineItem2.GenMeasureArea(Length1, Length2);
        }

        public void DisposeData()
        {
            _PositionOffsetFitlineItem1.DisposeData();
            _PositionOffsetFitlineItem2.DisposeData();
        }
    }

    public class PositionOffsetFitlineItem
    {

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
        public PositionOffsetFitlineItem() { }
        public PositionOffsetFitlineItem(string name)
        {
            this.Name = name;
        }

        [CategoryAttribute("子项参数"), DisplayName("名称")]
        public string Name { get; set; }


        [CategoryAttribute("测量参数"), DisplayName("边缘平滑")]
        public double Sigma { get; set; } = 0.4;
        [CategoryAttribute("测量参数"), DisplayName("差异幅度")]
        public double ThresholdValue { get; set; } = 10;
        [CategoryAttribute("测量参数"), DisplayName("提取极性")]
        public Transition transition { get; set; } = Transition.all;
        [CategoryAttribute("测量参数"), DisplayName("提取点")]
        public PointSelect pointSelect { get; set; } = PointSelect.all;



        public double rectangleRow1_one = 0;
        public double rectangleColumn1_one = 0;
        public double rectangleRow2_one = 0;
        public double rectangleColumn2_one = 0;

        public double rectangleRow1_two = 0;
        public double rectangleColumn1_two = 0;
        public double rectangleRow2_two = 0;
        public double rectangleColumn2_two = 0;

        public void GenMeasureArea(int leng1, int leng2)
        {
            MeasureArea_one.Dispose();
            MeasureArea_one.GenEmptyObj();
            foreach (var item in measureItems_one)
            {
                item.MeasureRectangle.Dispose();
                HOperatorSet.GenRectangle2(out item.MeasureRectangle, item.LocaCenterRow, item.LocaCenterColumn, item.Phi, leng1, leng2);
                HObject tran1;
                HOperatorSet.Union2(MeasureArea_one, item.MeasureRectangle, out tran1);
                MeasureArea_one.Dispose();
                MeasureArea_one = tran1;
            }
            MeasureArea_two.Dispose();
            MeasureArea_two.GenEmptyObj();
            foreach (var item in measureItems_two)
            {
                item.MeasureRectangle.Dispose();
                HOperatorSet.GenRectangle2(out item.MeasureRectangle, item.LocaCenterRow, item.LocaCenterColumn, item.Phi, leng1, leng2);
                HObject tran1;
                HOperatorSet.Union2(MeasureArea_one, item.MeasureRectangle, out tran1);
                MeasureArea_one.Dispose();
                MeasureArea_one = tran1;
            }
        }
        public void GetMeasureCircleArea(out HObject measureRegion, int leng1, int leng2)
        {
            measureRegion = new HObject();
            measureRegion.GenEmptyObj();

            HObject MeasureRegion;
            HOperatorSet.GenRegionLine(out MeasureRegion, rectangleRow1_one, rectangleColumn1_one, rectangleRow2_one, rectangleColumn2_one);
            HObject tran;
            HOperatorSet.Union2(measureRegion, MeasureRegion, out tran);
            MeasureRegion.Dispose();
            HOperatorSet.GenRegionLine(out MeasureRegion, rectangleRow1_two, rectangleColumn1_two, rectangleRow2_two, rectangleColumn2_two);
            measureRegion.Dispose();
            HOperatorSet.Union2(tran, MeasureRegion, out measureRegion);

            foreach (var item in measureItems_one)
            {
                item.MeasureRectangle.Dispose();
                HOperatorSet.GenRectangle2(out item.MeasureRectangle, item.LocaCenterRow, item.LocaCenterColumn, item.Phi, leng1, leng2);
                HObject tran1;
                HOperatorSet.Union2(measureRegion, item.MeasureRectangle, out tran1);
                measureRegion.Dispose();
                measureRegion = tran1;
            }
            foreach (var item in measureItems_two)
            {
                item.MeasureRectangle.Dispose();
                HOperatorSet.GenRectangle2(out item.MeasureRectangle, item.LocaCenterRow, item.LocaCenterColumn, item.Phi, leng1, leng2);
                HObject tran1;
                HOperatorSet.Union2(measureRegion, item.MeasureRectangle, out tran1);
                measureRegion.Dispose();
                measureRegion = tran1;
            }
            MeasureRegion.Dispose();
            tran.Dispose();
        }
        public void ShowDirect(HTuple halconWindow, int size)
        {
            foreach (var item in measureItems_one)
            {
                double row2 = item.LocaCenterRow -size * Math.Sin(item.Phi);
                double col2 = item.LocaCenterColumn + size * Math.Cos(item.Phi);

                HOperatorSet.DispArrow(halconWindow,   item.LocaCenterRow, item.LocaCenterColumn, row2, col2, 2);
            }

            foreach (var item in measureItems_two)
            {
                double row2 = item.LocaCenterRow - size * Math.Sin(item.Phi);
                double col2 = item.LocaCenterColumn + size * Math.Cos(item.Phi);

                HOperatorSet.DispArrow(halconWindow, item.LocaCenterRow, item.LocaCenterColumn, row2, col2, 2);
            }
        }

        public void DisposeData()
        {
            if (MeasureArea_one != null)
                MeasureArea_one.Dispose();
            foreach (var measureItem in measureItems_one)
            {
                if (measureItem.MeasureRectangle != null)
                    measureItem.MeasureRectangle.Dispose();
            }

            if (MeasureArea_two != null)
                MeasureArea_two.Dispose();
            foreach (var measureItem in measureItems_two)
            {
                if (measureItem.MeasureRectangle != null)
                    measureItem.MeasureRectangle.Dispose();
            }
        }

        public List<MeasureItem> measureItems_one = new List<MeasureItem>();
        [XmlIgnore]
        public HObject MeasureArea_one = new HObject();

        public List<MeasureItem> measureItems_two = new List<MeasureItem>();
        [XmlIgnore]
        public HObject MeasureArea_two = new HObject();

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

    public class PositionOffsetResult
    {

        public LineWidthValue lineWidthValue_one = new LineWidthValue();

        public LineWidthValue lineWidthValue_two = new LineWidthValue();


        public void SetValueUnit(double unitScale)
        {
            lineWidthValue_one.distanceMin = lineWidthValue_one.distanceMin * unitScale;

            lineWidthValue_two.distanceMin = lineWidthValue_two.distanceMin * unitScale;
        }

        public double GetPositionOffSetValue()
        {
            double value = 0;
            if (lineWidthValue_one.distanceMin < 0 || lineWidthValue_two.distanceMin < 0)
            {
                return -9999;
            }
            value = Math.Abs(lineWidthValue_one.distanceMin - lineWidthValue_two.distanceMin) / 2;//现场会测量两边，所以除2

            return value;
        }


        public List<double> GetLineWidthMin()
        {
            List<double> min = new List<double>();
            min.Add(lineWidthValue_one.distanceMin);
            min.Add(lineWidthValue_two.distanceMin);
            return min;
        }
        public class LineWidthValue
        {
            public double distanceMin { get; set; } = 0;

        }

    }

    public enum MethPositionOffsetAnalyzeType
    {
        线宽,
        线宽差值,
    }
}
