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
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace MeasureSystem.Meths
{
    public class Meth_FitLineWidth : IMeasureMeth, IUnionMeasureAnalyzeJudge
    {
        public Meth_FitLineWidth(string regionDir, string methName)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + MeasureMethType.拟合线宽检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + MeasureMethType.拟合线宽检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + MeasureMethType.拟合线宽检测 + "_" + methName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = regionDir + "\\" + InspectMethType.一维多圆测量 + "_" + methName;
                baseParam.MethType = MeasureMethType.拟合线宽检测;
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


                Log.Error("方法:" + MeasureMethType.拟合线宽检测.ToString() + "_" + methName + "初始化失败");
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

        public Meth_FitLineWidthBaseParam baseParam = new Meth_FitLineWidthBaseParam();
        public Meth_FitLineWidthInspectParam inspectParam = new Meth_FitLineWidthInspectParam();
        public Meth_FitLineWidthJudgeParam judgeParam = new Meth_FitLineWidthJudgeParam();


        public InitStatus initStatus;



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
            inspectParam._FitLineWidth1.DisposeData();
            inspectParam._FitLineWidth2.DisposeData();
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(Meth_FitLineWidthInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(Meth_FitLineWidthBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(Meth_FitLineWidthJudgeParam));

                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as Meth_FitLineWidthInspectParam;
                        stream.Close();
                    }
                    inspectParam._FitLineWidth1.GenMeasureArea(inspectParam._FitLineWidth1.Length1, inspectParam._FitLineWidth1.Length2);
                    inspectParam._FitLineWidth2.GenMeasureArea(inspectParam._FitLineWidth2.Length1, inspectParam._FitLineWidth2.Length2);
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
                        judgeParam = xsJudge.Deserialize(stream) as Meth_FitLineWidthJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as Meth_FitLineWidthBaseParam;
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
                    if (inspectParam is Meth_FitLineWidthInspectParam)
                    {
                        this.inspectParam = inspectParam as Meth_FitLineWidthInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is Meth_FitLineWidthJudgeParam)
                    {
                        this.judgeParam = judgeParam as Meth_FitLineWidthJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is Meth_FitLineWidthBaseParam)
                    {
                        this.baseParam = baseParam as Meth_FitLineWidthBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(Meth_FitLineWidthInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(Meth_FitLineWidthJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(Meth_FitLineWidthBaseParam));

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
                InspectParamFilePath = newRegionPath + "\\" + MeasureMethType.拟合线宽检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + MeasureMethType.拟合线宽检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + MeasureMethType.拟合线宽检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";

                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + MeasureMethType.拟合线宽检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);

                return false;
            }
        }


        private void Inspect(List<HObject> imgs, MeasureResult inspectResult, CommonDatas commonDatas, RunMode runMode)
        {

            if (inspectParam.bisOpenInsp)
            {
                #region 变量定义
                Meth_FitLineWidthInspectedInfo InspectedInfo;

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


                DefectMes processRegion = new DefectMes(baseParam.MethName, MeasureMethType.拟合线宽检测);

                double lineWidth = 0;
                double pixelValue = commonDatas.CamerePixRatio * commonDatas.MeasureSystemScale * inspectParam.dCompensation;
                #endregion
                for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                {
                    try
                    {
                        CryResultMes mes = inspectResult.CryInspectMes[CryIndex];

                        InspectedInfo = new Meth_FitLineWidthInspectedInfo(baseParam.MethName, baseParam.MethType);

                        MeasureLinePoint.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLinePoint);
                        MeasureLineRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLineRegion);

                        MeasureLinePoint.Dispose();
                        MeasureLinePoint.GenEmptyObj();


                        #region 对象1
                        selectRow.Dispose(); selectCol.Dispose();
                        selectRow = new HTuple(); selectCol = new HTuple();
                        FitLine1.Dispose(); FitLine2.Dispose();
                        HOperatorSet.GenEmptyObj(out FitLine1);
                        HOperatorSet.GenEmptyObj(out FitLine2);

                        #region 一号线
                        #region 获取过渡点
                        foreach (Meth_FitLineWidthFitlineItem.MeasureItem measureItem in inspectParam._FitLineWidth1.measureItems)
                        {
                            try
                            {
                                measureItemAfRegion.Dispose();
                                HOperatorSet.AffineTransRegion(measureItem.MeasureRectangle, out measureItemAfRegion, mes.Homat2D, "nearest_neighbor");

                                HObject tranrec;
                                HOperatorSet.Union2(MeasureRec, measureItemAfRegion, out tranrec);
                                MeasureRec.Dispose();
                                MeasureRec = tranrec;

                                measureItemArea.Dispose(); measureItemRow.Dispose(); measureItemCol.Dispose();
                                HOperatorSet.AreaCenter(measureItemAfRegion, out measureItemArea, out measureItemRow, out measureItemCol);
                                measureItemPhi.Dispose();
                                HOperatorSet.RegionFeatures(measureItemAfRegion, "phi", out measureItemPhi);
                                MeasureHandle.Dispose();
                                HOperatorSet.GenMeasureRectangle2(measureItemRow, measureItemCol, measureItem.Phi, inspectParam._FitLineWidth1.Length1, inspectParam._FitLineWidth1.Length2, imgWidth, imgHeight, "nearest_neighbor", out MeasureHandle);
                                RowEdge.Dispose(); ColEdge.Dispose(); Amplitude.Dispose(); distance.Dispose();

                                string Train = Enums.EnumExtensions.GetDescription(inspectParam._FitLineWidth1.transition);
                                string pointSelect = Enums.EnumExtensions.GetDescription(inspectParam._FitLineWidth1.pointSelect);
                                HOperatorSet.MeasurePos(imgs[(int)inspectParam._FitLineWidth1.imageType], MeasureHandle, inspectParam._FitLineWidth1.Sigma, inspectParam._FitLineWidth1.ThresholdValue, Train, pointSelect, out RowEdge, out ColEdge, out Amplitude, out distance);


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
                        processRegion.defectRegionInfos.Add(new DefectRegionInfo("线宽1_1号线测量点", ProcessRegionMes.中间过程区域, reShapePoint.Clone()));

                        if (selectRow.Length > 0)
                        {
                            MeasureLineRegion.Dispose();
                            HOperatorSet.GenContourPolygonXld(out MeasureLineRegion, selectRow, selectCol);
                            FitLineCol1.Dispose(); FitLineCol2.Dispose(); FitLineRow1.Dispose(); FitLineRow2.Dispose(); fitNc.Dispose(); fitNr.Dispose(); fitDistance.Dispose();
                            HOperatorSet.FitLineContourXld(MeasureLineRegion, inspectParam._FitLineWidth1.fitlineAlgorithm.ToString(), -1, inspectParam._FitLineWidth1.IgnorePoint, 5, 2, out FitLineRow1, out FitLineCol1, out FitLineRow2, out FitLineCol2, out fitNc, out fitNr, out fitDistance);
                            FitLine1.Dispose();
                            HOperatorSet.GenContourPolygonXld(out FitLine1, new HTuple(FitLineRow1.TupleConcat(FitLineRow2)), new HTuple(FitLineCol1.TupleConcat(FitLineCol2)));
                            processRegion.defectRegionInfos.Add(new DefectRegionInfo("线宽1号线拟合线", ProcessRegionMes.中间过程区域, FitLine1.Clone()));

                        }


                        #endregion
                        #endregion
                        #region 二号线
                        selectRow.Dispose(); selectCol.Dispose();
                        selectRow = new HTuple(); selectCol = new HTuple();
                        #region 获取过渡点
                        foreach (Meth_FitLineWidthFitlineItem.MeasureItem measureItem in inspectParam._FitLineWidth2.measureItems)
                        {
                            try
                            {
                                measureItemAfRegion.Dispose();
                                HOperatorSet.AffineTransRegion(measureItem.MeasureRectangle, out measureItemAfRegion, mes.Homat2D, "nearest_neighbor");

                                HObject tranrec;
                                HOperatorSet.Union2(MeasureRec, measureItemAfRegion, out tranrec);
                                MeasureRec.Dispose();
                                MeasureRec = tranrec;

                                measureItemArea.Dispose(); measureItemRow.Dispose(); measureItemCol.Dispose();
                                HOperatorSet.AreaCenter(measureItemAfRegion, out measureItemArea, out measureItemRow, out measureItemCol);
                                measureItemPhi.Dispose();
                                HOperatorSet.RegionFeatures(measureItemAfRegion, "phi", out measureItemPhi);
                                MeasureHandle.Dispose();
                                HOperatorSet.GenMeasureRectangle2(measureItemRow, measureItemCol, measureItem.Phi, inspectParam._FitLineWidth2.Length1, inspectParam._FitLineWidth2.Length2, imgWidth, imgHeight, "nearest_neighbor", out MeasureHandle);
                                RowEdge.Dispose(); ColEdge.Dispose(); Amplitude.Dispose(); distance.Dispose();
                                string Train = Enums.EnumExtensions.GetDescription(inspectParam._FitLineWidth2.transition);
                                string pointSelect = Enums.EnumExtensions.GetDescription(inspectParam._FitLineWidth2.pointSelect);
                                HOperatorSet.MeasurePos(imgs[(int)inspectParam._FitLineWidth2.imageType], MeasureHandle, inspectParam._FitLineWidth2.Sigma, inspectParam._FitLineWidth2.ThresholdValue, Train, pointSelect, out RowEdge, out ColEdge, out Amplitude, out distance);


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
                        processRegion.defectRegionInfos.Add(new DefectRegionInfo("线宽2号线测量点", ProcessRegionMes.中间过程区域, reShapePoint.Clone()));
                        MeasureLineRegion.Dispose();

                        if (selectRow.Length > 0)
                        {
                            HOperatorSet.GenContourPolygonXld(out MeasureLineRegion, selectRow, selectCol);
                            FitLineCol1.Dispose(); FitLineCol2.Dispose(); FitLineRow1.Dispose(); FitLineRow2.Dispose(); fitNc.Dispose(); fitNr.Dispose(); fitDistance.Dispose();
                            HOperatorSet.FitLineContourXld(MeasureLineRegion, inspectParam._FitLineWidth2.fitlineAlgorithm.ToString(), -1, inspectParam._FitLineWidth2.IgnorePoint, 5, 2, out FitLineRow1, out FitLineCol1, out FitLineRow2, out FitLineCol2, out fitNc, out fitNr, out fitDistance);
                            FitLine2.Dispose();
                            HOperatorSet.GenContourPolygonXld(out FitLine2, new HTuple(FitLineRow1.TupleConcat(FitLineRow2)), new HTuple(FitLineCol1.TupleConcat(FitLineCol2)));
                            processRegion.defectRegionInfos.Add(new DefectRegionInfo("线宽2号线拟合线", ProcessRegionMes.中间过程区域, FitLine2.Clone()));
                        }

                        #endregion
                        #endregion


                        #region 计算距离
                        distance.Dispose(); distPointRow1.Dispose(); distPointCol1.Dispose(); distPointRow2.Dispose(); distPointCol2.Dispose();
                        HOperatorSet.DistanceCcMinPoints(FitLine1, FitLine2, "fast_point_to_segment", out distance, out distPointRow1, out distPointCol1, out distPointRow2, out distPointCol2);
                        if (distance.Length > 0)
                        {
                            lineWidth = distance.D;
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
                            lineWidth = -9999;
                        }

                        #endregion

                        #endregion
                        InspectedInfo.LineWidthValue = lineWidth * pixelValue;

                        processRegion.defectRegionInfos.Add(new DefectRegionInfo("所有线宽结果", ProcessRegionMes.结果区域, ResultArea.Clone()));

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
        //private bool JudgeResult(Meth_FitLineWidthInspectedInfo InspectedInfo)
        //{
        //    //长卡控
        //    if (judgeParam.IsLineWidthJudge == true)
        //    {
        //        InspectedInfo.LineWidthAnalyResult = JudgeResultType.OK;

        //        if (InspectedInfo.LineWidthValue > judgeParam.LineWidthJudgeMax || InspectedInfo.LineWidthValue < judgeParam.LineWidthJudgeMin)
        //        {
        //            InspectedInfo.LineWidthAnalyResult = JudgeResultType.NG;

        //        }
        //    }
        //    else
        //    {
        //        InspectedInfo.LineWidthAnalyResult = JudgeResultType.None;

        //    }

        //    return true;
        //}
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
            double pixelValue = commonDatas.CamerePixRatio * commonDatas.MeasureSystemScale * inspectParam.dCompensation;
            if (cryInspectedInfo is Meth_FitLineWidthInspectedInfo)
            {
                Meth_FitLineWidthInspectedInfo info = cryInspectedInfo as Meth_FitLineWidthInspectedInfo;
                double judgeValue = 0;
                JudgeResultType judgeResultType = JudgeResultType.None;
                foreach (MeasureAnalyzeItem item in judgeParam.AnalyzeItems)
                {
                    judgeValue = GetJudgeValue(item.AnalyzeIndex, info);
                    if (item.StandardJudgeEnable)
                    {
                        if (!item.JudgeStandItemReuslt(judgeValue))
                        {
                            judgeResultType = JudgeResultType.NG;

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
                            if (!item.JudgeItemReuslt(judgeValue, (InspectionSystem.JudgeAndOrType)judgeParam.mJudgeAndOrType))
                            {
                                judgeResultType = JudgeResultType.NG;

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
                        MeasureOutputMes measureOutputParam = new MeasureOutputMes(baseParam.MethName, pixelValue, judgeResultType, judgeValue, item);
                        info.list_OutputData.Add(measureOutputParam);
                    }
                    info.JudgeMesItem[item.AnalyzeName] = judgeResultType;

                }
            }
        }
        double GetJudgeValue(int methTypeIndex, Meth_FitLineWidthInspectedInfo cryInspectedInfo)
        {
            switch ((MethFitLineWidthAnalyzeType)methTypeIndex)
            {
                case MethFitLineWidthAnalyzeType.线宽:
                    return cryInspectedInfo.LineWidthValue;
                default:
                    return 0;
            }
        }
        public override string ToString()
        {
            return baseParam.MethName + "||" + baseParam.MethType;
        }

        public IMethForm GetMethForm(MatchItem matchItem)
        {
            MethViews.FormFitLineWidthParam From = new FormFitLineWidthParam(matchItem, this);
            From.Dock = System.Windows.Forms.DockStyle.Fill;
            From.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            From.TopLevel = false;
            From.Show();
            return From;
        }

        public void CheckParam()
        {
            //正常情况下除了第一次
            if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethFitLineWidthAnalyzeType)).Length)
            {
                string[] judgeItems = Enum.GetNames(typeof(MethFitLineWidthAnalyzeType));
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

    public class Meth_FitLineWidthBaseParam : BaseParam
    {

    }
    public class Meth_FitLineWidthInspectParam : InspectParam
    {
        /// <summary>
        /// 是否开启检测
        /// </summary>
        public bool bisOpenInsp = false;

        [CategoryAttribute("公共参数信息"), DisplayName("补偿值百分比")]
        public double dCompensation { get; set; } = 1;
        [CategoryAttribute("公共参数信息"), DisplayName("结果小数后保留位数")]
        public int nDecimalPlaces { get; set; } = 3;

        public Meth_FitLineWidthFitlineItem _FitLineWidth1 = new Meth_FitLineWidthFitlineItem();
        public Meth_FitLineWidthFitlineItem _FitLineWidth2 = new Meth_FitLineWidthFitlineItem();
    }

    public class Meth_FitLineWidthJudgeParam : InspectionSystem.InspectMeths.JudgeParam
    {
        public BindingList<MeasureAnalyzeItem> AnalyzeItems = new BindingList<MeasureAnalyzeItem>();

        public BindingList<MeasureAnalyzeItem> unionAnalyzeItems = new BindingList<MeasureAnalyzeItem>();
    }
    public class Meth_FitLineWidthFitlineItem
    {
        public Meth_FitLineWidthFitlineItem() { }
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

        [CategoryAttribute("测量参数"), DisplayName("边缘平滑")]
        public double Sigma { get; set; } = 0.4;
        [CategoryAttribute("测量参数"), DisplayName("差异幅度")]
        public double ThresholdValue { get; set; } = 10;
        [CategoryAttribute("测量参数"), DisplayName("提取极性")]
        public Transition transition { get; set; } = Transition.所有;
        [CategoryAttribute("测量参数"), DisplayName("提取点")]
        public PointSelect pointSelect { get; set; } = PointSelect.所有;

        [CategoryAttribute("拟合参数"), DisplayName("拟合方法")]
        public FitlineAlgorithm fitlineAlgorithm { get; set; } = FitlineAlgorithm.tukey;

        [CategoryAttribute("拟合参数"), DisplayName("忽略数目")]
        public int IgnorePoint { get; set; } = 4;


        public double rectangleRow1 = 0;
        public double rectangleColumn1 = 0;
        public double rectangleRow2 = 0;
        public double rectangleColumn2 = 0;



        public void GenMeasureArea(int leng1, int leng2)
        {
            MeasureArea_one.Dispose();
            MeasureArea_one.GenEmptyObj();
            foreach (var item in measureItems)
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
            HOperatorSet.GenRegionLine(out MeasureRegion, rectangleRow1, rectangleColumn1, rectangleRow2, rectangleColumn2);
            HObject tran;
            HOperatorSet.Union2(measureRegion, MeasureRegion, out tran);
            MeasureRegion.Dispose();

            foreach (var item in measureItems)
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
            foreach (var item in measureItems)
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
            foreach (var measureItem in measureItems)
            {
                if (measureItem.MeasureRectangle != null)
                    measureItem.MeasureRectangle.Dispose();
            }


        }

        public List<MeasureItem> measureItems = new List<MeasureItem>();
        [XmlIgnore]
        public HObject MeasureArea_one = new HObject();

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

    public class Meth_FitLineWidthInspectedInfo : CryResultInfo.CryResultInfo
    {
        public Meth_FitLineWidthInspectedInfo(string methName, MeasureMethType inspectMethType) : base(methName, inspectMethType)
        {
            ;
        }
        [DisplayName("线宽")]
        public double LineWidthValue { get; set; } = 0;

        public List<PositionOffsetResult> positionOffsetResults = new List<PositionOffsetResult>();




        public HObject PreprocessedImage = null;


    }

    public enum MethFitLineWidthAnalyzeType
    {
        线宽,
    }
}
