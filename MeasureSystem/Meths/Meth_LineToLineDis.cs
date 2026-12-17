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
using System.Xml.Serialization;
using CommonDatas = MeasureSystem.Models.CommonDatas;
using InitStatus = MeasureSystem.Enums.InitStatus;
using RunMode = MeasureSystem.Enums.RunMode;
namespace MeasureSystem.Meths
{

    public class Meth_LineToLineDis : IMeasureMeth, IUnionMeasureAnalyzeJudge
    {
        public Meth_LineToLineDis(string regionDir, string methName)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + MeasureMethType.线宽检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + MeasureMethType.线宽检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + MeasureMethType.线宽检测 + "_" + methName + "\\" + "BaseParam.xml";

                baseParam.MethType = MeasureMethType.线宽检测;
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
                    //baseParam.MethType = InspectMethType.线宽检测;
                    //baseParam.MethName = methName;
                    //initStatus = InitStatus.检测方法初始化异常;
                }
                CheckParam();
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.量测方法初始化异常;
                Log.Error("方法:" + MeasureMethType.线宽检测.ToString() + "_" + methName + "初始化失败");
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

        public LineToLineDisBaseParam baseParam = new LineToLineDisBaseParam();
        public LineToLineDisInspectParam inspectParam = new LineToLineDisInspectParam();
        public LineToLineDisJudgeParam judgeParam = new LineToLineDisJudgeParam();

        public InitStatus initStatus;

        #region 接口方法


        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + MeasureMethType.线宽检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + MeasureMethType.线宽检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + MeasureMethType.线宽检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";

                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法:" + MeasureMethType.线宽检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(LineToLineDisInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(LineToLineDisBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(LineToLineDisJudgeParam));

                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as LineToLineDisInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as LineToLineDisJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as LineToLineDisBaseParam;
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
                    if (inspectParam is LineToLineDisInspectParam)
                    {
                        this.inspectParam = inspectParam as LineToLineDisInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is LineToLineDisJudgeParam)
                    {
                        this.judgeParam = judgeParam as LineToLineDisJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is LineToLineDisBaseParam)
                    {
                        this.baseParam = baseParam as LineToLineDisBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(LineToLineDisInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(LineToLineDisJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(LineToLineDisBaseParam));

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


        public InspectParam GetInspectParam()
        {
            return inspectParam;
        }

        public InspectionSystem.InspectMeths.JudgeParam GetJudgeParam()
        {
            return judgeParam;
        }

        public BaseParam GetBaseParam()
        {
            return baseParam;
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

        }
        #endregion




        /// <summary>
        /// 运行
        /// </summary>
        /// <param name="img"></param>
        /// <param name="regionParam"></param>
        /// <param name="inspectResult"></param>
        /// <param name="runMode"></param>
        private void Inspect(List<HObject> img, MeasureResult inspectResult, CommonDatas commonDatas, RunMode runMode)
        {
            HObject ho_Contours, ho_Contours2, ho_UnionContors;
            HObject affineInspectRegion;
            HObject ho_dstImg, ho_reduceRegionTh;
            HObject tran;
            double dMinDisc = -1;
            double dMaxDisc = -1;
            string sMsg = "";
            HOperatorSet.GenEmptyObj(out tran);
            HOperatorSet.GenEmptyObj(out affineInspectRegion);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out ho_Contours2);
            HOperatorSet.GenEmptyObj(out ho_UnionContors);
            HOperatorSet.GenEmptyObj(out ho_dstImg);
            HOperatorSet.GenEmptyObj(out ho_reduceRegionTh);

            HTuple deg = new HTuple();
            HTuple line1Result = new HTuple();
            HTuple line2Result = new HTuple();
            HTuple measureItemRow1 = new HTuple(), measureItemCol1 = new HTuple(), measureItemRow2 = new HTuple(), measureItemCol2 = new HTuple();
            HTuple c1Row1 = new HTuple(), c1Col1 = new HTuple(), c1Row2 = new HTuple(), c1Col2 = new HTuple(),c1Leng=new HTuple(),cphi=new HTuple();
            HTuple distanceMin1 = new HTuple(),distanceMin2=new HTuple();
            HTuple distanceMax1 = new HTuple(),distanceMax2=new HTuple();
            double min = 0;
            double max = 0;
            try
            {
                if (inspectParam.bisOpenInsp)
                {
                    double pixelValue = commonDatas.CamerePixRatio * commonDatas.MeasureSystemScale * inspectParam.dCompensation;

                    for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                    {
                        CryResultMes mes = inspectResult.CryInspectMes[CryIndex];

                        LineToLineDisInspectedInfo InspectedInfo = new LineToLineDisInspectedInfo(baseParam.MethName, baseParam.MethType);
                        InspectedInfo.MethDefect = new DefectMes(baseParam.MethName, MeasureMethType.线宽检测);
                        ho_dstImg = img[(int)inspectParam.imageType].Clone();
                        #region 预处理

                        if (inspectParam.isOpenKernal)
                        {
                            tran.Dispose();
                            HOperatorSet.Emphasize(ho_dstImg, out tran, inspectParam.kernal, inspectParam.kernal, inspectParam.Factor);
                            ho_dstImg.Dispose();
                            ho_dstImg = tran;
                        }

                        if (inspectParam.isOpenOverPaint && inspectParam.imageType != ImageType.原图)
                        {
                            ho_reduceRegionTh.Dispose();
                            HOperatorSet.Threshold(ho_dstImg, out ho_reduceRegionTh, inspectParam.ExtractThMin, inspectParam.ExtractThMax);
                            HOperatorSet.OverpaintRegion(ho_dstImg, ho_reduceRegionTh, inspectParam.OverPaintTh, "fill");
                        }
                        if (runMode == RunMode.预处理图像显示)
                        {
                            InspectedInfo.PreprocessedImage = ho_dstImg.Clone();
                            inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                            return;
                        }
                        #endregion
                        measureItemRow1.Dispose(); measureItemCol1.Dispose();
                        HOperatorSet.AffineTransPixel(mes.Homat2D, inspectParam._MeasureItem1.LineBeginRow, inspectParam._MeasureItem1.LineBeginCol, out measureItemRow1, out measureItemCol1);
                        measureItemRow2.Dispose(); measureItemCol2.Dispose();
                        HOperatorSet.AffineTransPixel(mes.Homat2D, inspectParam._MeasureItem1.LineEndRow, inspectParam._MeasureItem1.LineEndCol, out measureItemRow2, out measureItemCol2);

                        ho_Contours.Dispose(); line1Result.Dispose();
                        if (ExtractSegment(InspectedInfo.MethDefect, runMode, ho_dstImg, inspectParam._MeasureItem1, measureItemRow1, measureItemCol1, measureItemRow2, measureItemCol2, out ho_Contours, out line1Result, out string mes1))
                        {
                            if (runMode == RunMode.手动模式)
                            {
                                InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(inspectParam._MeasureItem1.Name + "结果", ProcessRegionMes.中间过程区域, ho_Contours.Clone()));
                            }

                            measureItemRow1.Dispose(); measureItemCol1.Dispose();
                            HOperatorSet.AffineTransPixel(mes.Homat2D, inspectParam._MeasureItem2.LineBeginRow, inspectParam._MeasureItem2.LineBeginCol, out measureItemRow1, out measureItemCol1);
                            measureItemRow2.Dispose(); measureItemCol2.Dispose();
                            HOperatorSet.AffineTransPixel(mes.Homat2D, inspectParam._MeasureItem2.LineEndRow, inspectParam._MeasureItem2.LineEndCol, out measureItemRow2, out measureItemCol2);

                            ho_Contours2.Dispose(); line2Result.Dispose();
                            if (ExtractSegment(InspectedInfo.MethDefect, runMode, ho_dstImg, inspectParam._MeasureItem2, measureItemRow1, measureItemCol1, measureItemRow2, measureItemCol2, out ho_Contours2, out line2Result, out string mes2))
                            {
                                if (runMode == RunMode.手动模式)
                                {
                                    InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo(inspectParam._MeasureItem2.Name + "结果", ProcessRegionMes.中间过程区域, ho_Contours2.Clone()));
                                }

                                distanceMin1.Dispose(); distanceMax1.Dispose();
                                HOperatorSet.DistancePc(ho_Contours2, line1Result[0], line1Result[1], out distanceMin1,out distanceMax1);
                                distanceMin2.Dispose(); distanceMax2.Dispose();
                                HOperatorSet.DistancePc(ho_Contours2, line1Result[2], line1Result[3], out distanceMin2,out distanceMax2);

                                if (distanceMin1>distanceMin2)
                                {
                                    max = distanceMin1;
                                    min = distanceMin2;
                                }
                                else
                                {
                                    max = distanceMin2;
                                    min = distanceMin1;
                                }

                                if (runMode == RunMode.手动模式)
                                {
                                    ho_UnionContors.Dispose();
                                    HOperatorSet.ConcatObj(ho_Contours, ho_Contours2, out ho_UnionContors);
                                    HTuple row1, col1, row2, col2;
                                    HOperatorSet.DistanceCcMinPoints(ho_Contours, ho_Contours2, "point_to_segment", out distanceMin1, out row1, out col1, out row2, out col2);
                                    HObject line;
                                    HOperatorSet.GenRegionLine(out line, row1, col1, row2, col2);

                                    InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo("结果区域", ProcessRegionMes.结果区域, line.Clone()));
                                    row1.Dispose();
                                    col1.Dispose();
                                    row2.Dispose();
                                    col2.Dispose();
                                    line.Dispose();
                                }


                                InspectedInfo.dMinDisc = min * pixelValue;//结果距离
                                InspectedInfo.dMaxDisc = max * pixelValue;//结果距离
                                InspectedInfo.dMidDisc = (min + max) / 2 * pixelValue;

                                InspectedInfo.dMinDisc = Math.Round(InspectedInfo.dMinDisc, inspectParam.nDecimalPlaces);
                                InspectedInfo.dMaxDisc = Math.Round(InspectedInfo.dMaxDisc, inspectParam.nDecimalPlaces);
                                InspectedInfo.dMidDisc = Math.Round(InspectedInfo.dMidDisc, inspectParam.nDecimalPlaces);

                            }
                            else
                            {
                                InspectedInfo.dMinDisc = -9999;
                                InspectedInfo.dMaxDisc = -9999;
                                InspectedInfo.dMidDisc = -9999;
                            }
                        }
                        else
                        {
                            InspectedInfo.dMinDisc = -9999;
                            InspectedInfo.dMaxDisc = -9999;
                            InspectedInfo.dMidDisc = -9999;
                        }

                        JudgeAnalyzeCol(mes, commonDatas, InspectedInfo);
                
                        mes.cryInspectedInfos.Add(InspectedInfo);
                        //检测晶粒信息
                        inspectResult.CryInspectMes[CryIndex] = mes;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("线宽检测异常:" + commonDatas.CurrentInspectItemName + "&" + baseParam.MethName);
                Log.Exception(ex);
            }
            finally
            {
                ho_Contours.Dispose();
                ho_Contours2.Dispose();
                ho_UnionContors.Dispose();
                affineInspectRegion.Dispose();
                ho_dstImg.Dispose();
                ho_reduceRegionTh.Dispose();
                tran.Dispose();


                deg.Dispose();
                line1Result.Dispose();
                line2Result.Dispose();
                distanceMin1.Dispose();
                distanceMax1.Dispose();
                distanceMin2.Dispose();
                distanceMax2.Dispose();
                measureItemRow1.Dispose();
                measureItemCol1.Dispose();
                measureItemRow2.Dispose();
                measureItemCol2.Dispose();
                c1Row1.Dispose();
                c1Col1.Dispose();
                c1Row2.Dispose();
                c1Col2.Dispose();
                c1Leng.Dispose();
                cphi.Dispose();
            }
        }

        private bool ExtractSegment(DefectMes defectMes, RunMode runMode, HObject ho_Image, LineMeasureModel MeasureModel, double rowStart, double colStart, double rowEnd, double colEnd, out HObject ho_Contours, out HTuple hv_lineParameter, out string sMsg)
        {
            sMsg = "";
            HOperatorSet.GenEmptyObj(out ho_Contours);


            HTuple hv_metrologyHandle = new HTuple();
            HTuple hv_index = new HTuple();
            hv_lineParameter = new HTuple();

            string strTran = "all";
            string strSelect = "all";

            try
            {
                hv_metrologyHandle.Dispose();
                HOperatorSet.CreateMetrologyModel(out hv_metrologyHandle);

                hv_index.Dispose();
                HOperatorSet.AddMetrologyObjectLineMeasure(hv_metrologyHandle, rowStart, colStart, rowEnd, colEnd, MeasureModel.MeasureLength1, MeasureModel.MeasureLength2, MeasureModel.MeasureSigma, MeasureModel.MeasureThreshold, null, null, out hv_index);

                strTran = EnumExtensions.GetDescription(MeasureModel.MeasureTransition);
                strSelect = EnumExtensions.GetDescription(MeasureModel.MeasureSelect);
                HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, hv_index, "measure_transition", strTran);
                HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, hv_index, "measure_select", strSelect);
                HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, hv_index, "num_measures", MeasureModel.calipersNum);
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_metrologyHandle);
                hv_lineParameter.Dispose();
                HOperatorSet.GetMetrologyObjectResult(hv_metrologyHandle, hv_index, "all", "result_type", "all_param", out hv_lineParameter);
                ho_Contours.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_Contours, hv_metrologyHandle, "all", "all", 1);
                if (runMode == RunMode.手动模式)
                {
                    HObject measureRegion;
                    HTuple measurePointRow;
                    HTuple measurePointCol;
                    HOperatorSet.GetMetrologyObjectMeasures(out measureRegion, hv_metrologyHandle, hv_index, strTran, out measurePointRow, out measurePointCol);
                    HObject measurePoint;
                    MeasurePlat.GenCrossRegion(measurePointRow, measurePointCol, out measurePoint);

                    defectMes.defectRegionInfos.Add(new DefectRegionInfo(MeasureModel.Name + "测量位置:", ProcessRegionMes.测量区域, measureRegion.Clone()));
                    defectMes.defectRegionInfos.Add(new DefectRegionInfo(MeasureModel.Name + "测量点:", ProcessRegionMes.中间过程区域, measurePoint.Clone()));
                    measureRegion.Dispose();
                    measurePointRow.Dispose();
                    measurePointCol.Dispose();
                    measurePoint.Dispose();
                }

                if (hv_lineParameter.Length < 4)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {

                sMsg = ex.ToString();
                return false;

            }
            finally
            {
                HOperatorSet.ClearMetrologyObject(hv_metrologyHandle, "all");
                hv_metrologyHandle.Dispose();
                hv_index.Dispose();

            }
            return true;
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
            if (cryInspectedInfo is LineToLineDisInspectedInfo)
            {
                LineToLineDisInspectedInfo info = cryInspectedInfo as LineToLineDisInspectedInfo;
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
        double GetJudgeValue(int methTypeIndex, LineToLineDisInspectedInfo cryInspectedInfo)
        {
            switch ((MethLineToLineDisAnalyzeType)methTypeIndex)
            {
                case MethLineToLineDisAnalyzeType.中宽:
                    return cryInspectedInfo.dMidDisc;
                case MethLineToLineDisAnalyzeType.下宽:
                    return cryInspectedInfo.dMinDisc;
                case MethLineToLineDisAnalyzeType.上宽:
                    return cryInspectedInfo.dMaxDisc;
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
            MethViews.FormLineToLineDist From = new FormLineToLineDist(matchItem, this);
            From.Dock = System.Windows.Forms.DockStyle.Fill;
            From.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            From.TopLevel = false;
            From.Show();
            return From;
        }

        public void CheckParam()
        {
            //正常情况下除了第一次
            if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethLineToLineDisAnalyzeType)).Length)
            {
                string[] judgeItems = Enum.GetNames(typeof(MethLineToLineDisAnalyzeType));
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
            inspectParam._MeasureItem1.Name = inspectParam._MeasureItem1.Name ?? "线宽1";
            inspectParam._MeasureItem2.Name = inspectParam._MeasureItem2.Name ?? "线宽2";

        }
    }

    public class LineToLineDisBaseParam : BaseParam
    {

    }

    public class LineToLineDisInspectParam : InspectParam
    {

        public bool bisOpenInsp = false;


        [CategoryAttribute("公共参数信息"), DisplayName("结果小数后保留位数")]
        public int nDecimalPlaces { get; set; } = 3;

        [CategoryAttribute("公共参数信息"), DisplayName("补偿值百分比")]
        public double dCompensation { get; set; } = 1;

        [CategoryAttribute("公共参数信息"), DisplayName("图像通道")]
        public ImageType imageType { get; set; } = ImageType.黑白;


        [Category("公共增强滤波参数信息"), DisplayName("是否开启滤波")]
        public bool isOpenKernal { get; set; } = false;

        private int nkernal = 11;
        [Category("公共增强滤波参数信息"), DisplayName("滤波强度值")]
        public int kernal
        {
            get { return nkernal; }
            set { if (value >= 2) nkernal = value; }
        }
        private double dFactor = 3;
        [Category("公共增强滤波参数信息"), DisplayName("滤波因子")]
        public double Factor
        {
            get { return dFactor; }
            set { if (value > 0) dFactor = value; }
        }

        [Category("公共喷涂过滤方法参数"), DisplayName("是否开启喷涂过滤")]
        public bool isOpenOverPaint { get; set; } = false;
        private int nExtractThMin = 20;
        [Category("公共喷涂过滤方法参数"), DisplayName("喷涂区域灰度范围最小值")]
        public int ExtractThMin
        {
            get { return nExtractThMin; }
            set { if (value >= 0 && value <= 255) nExtractThMin = value; }
        }
        private int nExtractThMax = 255;
        [Category("公共喷涂过滤方法参数"), DisplayName("喷涂区域灰度范围最大值")]
        public int ExtractThMax
        {
            get { return nExtractThMax; }
            set { if (value >= 0 && value <= 255) nExtractThMax = value; }
        }

        [Category("公共喷涂过滤方法参数"), DisplayName("喷涂灰度值")]
        public int OverPaintTh { get; set; } = 0;

        public LineMeasureModel _MeasureItem1 = new LineMeasureModel();

        public LineMeasureModel _MeasureItem2 = new LineMeasureModel();



    }

    public class LineToLineDisJudgeParam : InspectionSystem.InspectMeths.JudgeParam
    {
        //public int JudgeMode { get; set; }
        public bool isDistJudge = false;
        public double distJudgeMin = 0;
        public double distJudgeMax = 1;
        [Category("线宽卡控参数"), DisplayName("是否卡控")]
        public bool IsDistJudge
        {
            get { return isDistJudge; }
            set { isDistJudge = value; }
        }
        [Category("线宽卡控参数"), DisplayName("最小值")]
        public double DistJudgeMin
        {
            get { return distJudgeMin; }
            set { distJudgeMin = value; }
        }
        [Category("线宽卡控参数"), DisplayName("最大值")]
        public double DistJudgeMax
        {
            get { return distJudgeMax; }
            set { distJudgeMax = value; }
        }
        public BindingList<MeasureAnalyzeItem> AnalyzeItems = new BindingList<MeasureAnalyzeItem>();

        public BindingList<MeasureAnalyzeItem> unionAnalyzeItems = new BindingList<MeasureAnalyzeItem>();
    }

    public class LineToLineDisInspectedInfo : CryResultInfo.CryResultInfo
    {
        public LineToLineDisInspectedInfo(string methName, MeasureMethType inspectMethType) : base(methName, inspectMethType)
        {
            ;
        }

        [DisplayName("下宽")]
        public double dMinDisc { get; set; } = -1;
        [DisplayName("上宽")]
        public double dMaxDisc { get; set; } = -1;
        [DisplayName("中宽")]
        public double dMidDisc { get; set; } = -1;



        public HObject PreprocessedImage = null;
    }


    public enum MethLineToLineDisAnalyzeType
    {
        上宽,
        中宽,
        下宽,
    }
}
