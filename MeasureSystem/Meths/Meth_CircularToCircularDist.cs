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
using System.Xml.Serialization;


namespace MeasureSystem.Meths
{
    class Meth_CircularToCircularDist : IMeasureMeth, IUnionMeasureAnalyzeJudge
    {
        public Meth_CircularToCircularDist(string regionDir, string methName)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + MeasureMethType.圆心距检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + MeasureMethType.圆心距检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + MeasureMethType.圆心距检测 + "_" + methName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = regionDir + "\\" + InspectMethType.线宽检测 + "_" + methName;
                baseParam.MethType = MeasureMethType.圆心距检测;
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

                }
                CheckParam();
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.量测方法初始化异常;


                Log.Error("方法:" + MeasureMethType.圆心距检测.ToString() + "_" + methName + "初始化失败");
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

        public CircularToCircularDisBaseParam baseParam = new CircularToCircularDisBaseParam();
        public CircularToCircularDisInspectParam inspectParam = new CircularToCircularDisInspectParam();
        public CircularToCircularDisJudgeParam judgeParam = new CircularToCircularDisJudgeParam();



        public InitStatus initStatus;

        #region 接口方法
        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + MeasureMethType.圆心距检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + MeasureMethType.圆心距检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + MeasureMethType.圆心距检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";

                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + MeasureMethType.圆心距检测 + "_" + baseParam.MethName + "更新路径异常");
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(CircularToCircularDisInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CircularToCircularDisBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CircularToCircularDisJudgeParam));

                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as CircularToCircularDisInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as CircularToCircularDisJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as CircularToCircularDisBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethCircularToCircularAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethCircularToCircularAnalyzeType));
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

                inspectParam._CircleMeasureModel1.Name = inspectParam._CircleMeasureModel1.Name ?? "圆1";
                inspectParam._CircleMeasureModel1.Name = inspectParam._CircleMeasureModel2.Name ?? "圆2";
                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法参数初始化异常");
                Log.Exception(ex);

                return false;
            }

        }

        public bool SaveParam(InspectParam inspectParam = null, InspectionSystem.InspectMeths.JudgeParam judgeParam = null, BaseParam baseParam = null)
        {
            try
            {
                if (inspectParam != null)
                {
                    if (inspectParam is CircularToCircularDisInspectParam)
                    {
                        this.inspectParam = inspectParam as CircularToCircularDisInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is CircularToCircularDisJudgeParam)
                    {
                        this.judgeParam = judgeParam as CircularToCircularDisJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is CircularToCircularDisBaseParam)
                    {
                        this.baseParam = baseParam as CircularToCircularDisBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(CircularToCircularDisInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CircularToCircularDisJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CircularToCircularDisBaseParam));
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

        public bool StartInspect(List<HObject> img, MeasureResult inspectResult, CommonDatas commonDatas, RunMode runMode)
        {

            Inspect(img, inspectResult, commonDatas, runMode);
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
        private void Inspect(List<HObject> imgs, MeasureResult inspectResult, CommonDatas commonDatas, RunMode runMode)
        {
            HObject ho_Contours = null, ho_UnionContors = null;
            HObject ho_dstImg;
            HObject measureContour;
            HObject resultContour1;
            HObject resultContour2;
            HObject cross;

            double dResultRowCenter = -1;
            double dResultColCenter = -1;
            double dResultRadius = -1;
            string sMsg = "";

            HOperatorSet.GenEmptyObj(out ho_UnionContors);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out resultContour1);
            HOperatorSet.GenEmptyObj(out resultContour2);
            HOperatorSet.GenEmptyObj(out ho_dstImg);
            HOperatorSet.GenEmptyObj(out measureContour);
            HOperatorSet.GenEmptyObj(out cross);

            HTuple hv_MetrologyHandle = new HTuple();
            HTuple measureItemIndex = new HTuple();
            HTuple measureModelRow = new HTuple();
            HTuple measureModelCol = new HTuple();
            HTuple measureModelRadius = new HTuple();
            HTuple measurePointRow = new HTuple();
            HTuple measurePointCol = new HTuple();
            HTuple affRow = new HTuple();
            HTuple affCol = new HTuple();
            HTuple distanceMin = new HTuple();
            HTuple row1 = new HTuple();
            HTuple col1 = new HTuple();
            HTuple row2 = new HTuple();
            HTuple col2 = new HTuple();
            try
            {
                if (inspectParam.isOpenInsp)
                {
                    double pixelValue = commonDatas.CamerePixRatio * commonDatas.MeasureSystemScale * inspectParam.dCompensation;
                    for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                    {
                        CryResultMes Crymes = inspectResult.CryInspectMes[CryIndex];

                        CircularToCircularDisInspectedInfo InspectedInfo = new CircularToCircularDisInspectedInfo(baseParam.MethName, baseParam.MethType);
                        InspectedInfo.MethDefect = new DefectMes(baseParam.MethName, MeasureMethType.圆心距检测);

                    
                        measureModelRow.Dispose();
                        measureModelCol.Dispose();
                        measureModelRadius.Dispose();

                        affRow.Dispose(); affCol.Dispose();
                        HOperatorSet.AffineTransPixel(Crymes.Homat2D, inspectParam._CircleMeasureModel1.CenterRow, inspectParam._CircleMeasureModel1.CenterCol, out affRow, out affCol);

                        resultContour1.Dispose();
                        if (GetCircularRa(runMode, imgs[(int)inspectParam.emImgChanl], affRow, affCol, inspectParam._CircleMeasureModel1, InspectedInfo.MethDefect, out double ResultRow1, out double ResultCol1, out double radius1, out resultContour1, out string mes))
                        {
                            affRow.Dispose(); affCol.Dispose();
                            HOperatorSet.AffineTransPoint2d(Crymes.Homat2D, inspectParam._CircleMeasureModel2.CenterRow, inspectParam._CircleMeasureModel2.CenterCol, out affRow, out affCol);
                            resultContour2.Dispose();
                            if (GetCircularRa(runMode, imgs[(int)inspectParam.emImgChanl], affRow, affCol, inspectParam._CircleMeasureModel2, InspectedInfo.MethDefect, out double ResultRow2, out double ResultCol2, out double radius2, out resultContour2, out string mes2))
                            {
                                InspectedInfo.dCir1_RadiusDisc = radius1 * pixelValue;
                                InspectedInfo.dCir2_RadiusDisc = radius2 * pixelValue;
                                double CirDist = Math.Sqrt((ResultRow1 - ResultRow2) * (ResultRow1 - ResultRow2) + (ResultCol1 - ResultCol2) * (ResultCol1 - ResultCol2));
                                InspectedInfo.dCirCenterDisc = CirDist * pixelValue;
                                distanceMin.Dispose(); row1.Dispose(); col1.Dispose(); col2.Dispose(); row2.Dispose();
                                HOperatorSet.DistanceCcMinPoints(resultContour1, resultContour2, "point_to_segment", out distanceMin, out row1, out col1, out row2, out col2);
                                InspectedInfo.dCirToCirDistMin = distanceMin * pixelValue;

                                if (runMode == RunMode.手动模式)
                                {
                                    HObject line;
                                    HOperatorSet.GenRegionLine(out line, row1, col1, row2, col2);
                                    InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo("结果区域", ProcessRegionMes.结果区域, line.Clone()));
                                    line.Dispose();
                                }

                                InspectedInfo.dCir1_RadiusDisc = Math.Round(InspectedInfo.dCir1_RadiusDisc, inspectParam.nDecimalPlaces);
                                InspectedInfo.dCir2_RadiusDisc = Math.Round(InspectedInfo.dCir2_RadiusDisc, inspectParam.nDecimalPlaces);
                                InspectedInfo.dCirCenterDisc = Math.Round(InspectedInfo.dCirCenterDisc, inspectParam.nDecimalPlaces);
                                InspectedInfo.dCirToCirDistMin = Math.Round(InspectedInfo.dCirToCirDistMin, inspectParam.nDecimalPlaces);
                            }
                            else
                            {
                                InspectedInfo.dCir1_RadiusDisc = -9999;
                                InspectedInfo.dCir2_RadiusDisc = -9999;
                                InspectedInfo.dCirCenterDisc = -9999;
                                InspectedInfo.dCirToCirDistMin = -9999;
                            }
                        }
                        else
                        {
                            InspectedInfo.dCir1_RadiusDisc = -9999;
                            InspectedInfo.dCir2_RadiusDisc = -9999;
                            InspectedInfo.dCirCenterDisc = -9999;
                            InspectedInfo.dCirToCirDistMin = -9999;
                        }


                        JudgeAnalyzeCol(Crymes, commonDatas, InspectedInfo);
                      
                        Crymes.cryInspectedInfos.Add(InspectedInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                ho_Contours.Dispose();
                ho_UnionContors.Dispose();


                Log.Error("圆心距检测异常:" + commonDatas.CurrentInspectItemName + "&" + baseParam.MethName);
                Log.Exception(ex);

            }
            finally
            {
                ho_Contours.Dispose();
                ho_UnionContors.Dispose();
                ho_dstImg.Dispose();
                measureContour.Dispose();
                resultContour1.Dispose();
                resultContour2.Dispose();
                cross.Dispose();

                hv_MetrologyHandle.Dispose();
                measureItemIndex.Dispose();
                measureModelRow.Dispose();
                measureModelCol.Dispose();
                measureModelRadius.Dispose();
                measurePointRow.Dispose();
                measurePointCol.Dispose();
                affRow.Dispose();
                affCol.Dispose();
                distanceMin.Dispose();
                row1.Dispose();
                col1.Dispose();
                row2.Dispose();
                col2.Dispose();
            }
        }

        private bool GetCircularRa(RunMode runMode, HObject ho_ImageReduced, HTuple hv_RowCenter, HTuple hv_ColCenter, CircleMeasureModel circleMeasureModel,
             DefectMes processRegion, out double dResultRowCenter, out double dResultColCenter, out double dResultRadius, out HObject ho_ResultContour, out string sMsg)
        {
            sMsg = "";


            HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Parameter = new HTuple(), hv_ParameterLen = new HTuple();

            HObject hoCross = null;
            HObject ho_Contours = null;

            HOperatorSet.GenEmptyObj(out ho_ResultContour);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out hoCross);
            dResultColCenter = -9999;
            dResultRowCenter = -9999;
            dResultRadius = -9999;

            try
            {
                hv_MetrologyHandle.Dispose();
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                hv_Index.Dispose();
                HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle,
                                                             hv_RowCenter,
                                                             hv_ColCenter,
                                                             circleMeasureModel.Radius,
                                                             circleMeasureModel.MeasureLength1,
                                                             circleMeasureModel.MeasureLength2,
                                                             circleMeasureModel.MeasureSigma,
                                                             circleMeasureModel.MeasureThreshold,
                                                             null, null, out hv_Index);

                string strTran = Enums.EnumExtensions.GetDescription(circleMeasureModel.MeasureTransition);
                string strSelect = Enums.EnumExtensions.GetDescription(circleMeasureModel.MeasureSelect);

                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition", strTran);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select", strSelect);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score", circleMeasureModel.MeasureMinScore);
                HOperatorSet.ApplyMetrologyModel(ho_ImageReduced, hv_MetrologyHandle);

                if (runMode == RunMode.手动模式)
                {     //获取测量区域以及测量点
                    ho_Contours.Dispose(); hv_Row.Dispose(); hv_Column.Dispose();
                    HOperatorSet.GetMetrologyObjectMeasures(out ho_Contours, hv_MetrologyHandle, hv_Index, "all", out hv_Row, out hv_Column);
                    hoCross.Dispose();
                    HOperatorSet.GenCrossContourXld(out hoCross, hv_Row, hv_Column, 6, 3.14 / 8);
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo(circleMeasureModel.Name + "测量点", ProcessRegionMes.中间过程区域, hoCross.Clone()));

                    //添加测量区域到显示变量中传出来
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo(circleMeasureModel.Name + "测量区域", ProcessRegionMes.测量区域, ho_Contours.Clone()));


                }
                if (hv_Row.Length > 0)
                {

                    //获取当前的结果轮廓
                    ho_ResultContour.Dispose();
                    HOperatorSet.GetMetrologyObjectResultContour(out ho_ResultContour, hv_MetrologyHandle, hv_Index, "all", 1.5);


                    hv_Parameter.Dispose();
                    //获取当前的测量结果，测量结果包含::[Row,Col, Radius]
                    HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type", "all_param", out hv_Parameter);

                    //清除句柄
                    HOperatorSet.ClearMetrologyObject(hv_MetrologyHandle, hv_Index);
                    HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                    hv_ParameterLen.Dispose();
                    HOperatorSet.TupleLength(hv_Parameter, out hv_ParameterLen);

                    if (hv_ParameterLen >= 3)
                    {
                        dResultRowCenter = hv_Parameter[0].D;
                        dResultColCenter = hv_Parameter[1].D;
                        dResultRadius = hv_Parameter[2].D;
                        //添加结果区域到显示变量中传出来
                        processRegion.defectRegionInfos.Add(new DefectRegionInfo(circleMeasureModel.Name + "结果", ProcessRegionMes.中间过程区域, ho_ResultContour.Clone()));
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
            if (cryInspectedInfo is CircularToCircularDisInspectedInfo)
            {
                CircularToCircularDisInspectedInfo info = cryInspectedInfo as CircularToCircularDisInspectedInfo;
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
        double GetJudgeValue(int methTypeIndex, CircularToCircularDisInspectedInfo cryInspectedInfo)
        {
            switch ((MethCircularToCircularAnalyzeType)methTypeIndex)
            {
                case MethCircularToCircularAnalyzeType.圆心距:
                    return cryInspectedInfo.dCirCenterDisc;
                case MethCircularToCircularAnalyzeType.圆1半径:
                    return cryInspectedInfo.dCir1_RadiusDisc;
                case MethCircularToCircularAnalyzeType.圆2半径:
                    return cryInspectedInfo.dCir2_RadiusDisc;
                case MethCircularToCircularAnalyzeType.两圆最小距离:
                    return cryInspectedInfo.dCirToCirDistMin;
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
            MethViews.FormCircleToCircle From = new FormCircleToCircle(matchItem, this);
            From.Dock = System.Windows.Forms.DockStyle.Fill;
            From.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            From.TopLevel = false;
            From.Show();
            return From;
        }

        public void CheckParam()
        {
            //正常情况下除了第一次
            if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethCircularToCircularAnalyzeType)).Length)
            {
                string[] judgeItems = Enum.GetNames(typeof(MethCircularToCircularAnalyzeType));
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
            inspectParam._CircleMeasureModel1.Name = inspectParam._CircleMeasureModel1.Name ?? "圆1";
            inspectParam._CircleMeasureModel2.Name = inspectParam._CircleMeasureModel2.Name ?? "圆2";
        }

    }
    public class CircularToCircularDisBaseParam : BaseParam
    {

    }

    public class CircularToCircularDisInspectParam : InspectParam
    {
        //方法参数，是否开启
        [Category("公共参数信息"), DisplayName("是否开启检测")]
        public bool isOpenInsp { get; set; } = true;

        [CategoryAttribute("公共参数信息"), DisplayName("图像通道")]
        public ImageType emImgChanl { get; set; } = ImageType.原图;

        [CategoryAttribute("公共参数信息"), DisplayName("结果小数后保留位数")]
        public int nDecimalPlaces { get; set; } = 3;

        [CategoryAttribute("公共参数信息"), DisplayName("补偿值百分比")]
        public double dCompensation { get; set; } = 1;


        public CircleMeasureModel _CircleMeasureModel1 = new CircleMeasureModel();
        public CircleMeasureModel _CircleMeasureModel2 = new CircleMeasureModel();


    }

    public class CircularToCircularDisJudgeParam : InspectionSystem.InspectMeths.JudgeParam
    {
        public BindingList<MeasureAnalyzeItem> AnalyzeItems = new BindingList<MeasureAnalyzeItem>();

        public BindingList<MeasureAnalyzeItem> unionAnalyzeItems = new BindingList<MeasureAnalyzeItem>();
    }


    public class CircularToCircularDisInspectedInfo : CryResultInfo.CryResultInfo
    {
        public CircularToCircularDisInspectedInfo(string methName, MeasureMethType inspectMethType) : base(methName, inspectMethType)
        {
            ;
        }

        [DisplayName("圆心距")]
        public double dCirCenterDisc { get; set; } = -1;
        [DisplayName("圆1半径")]
        public double dCir1_RadiusDisc { get; set; } = -1;
        [DisplayName("圆2半径")]
        public double dCir2_RadiusDisc { get; set; } = -1;
        [DisplayName("两圆最小距离")]
        public double dCirToCirDistMin { get; set; } = -1;



        public HObject PreprocessedImage = null;

    }

    public enum MethCircularToCircularAnalyzeType
    {
        圆心距,
        圆1半径,
        圆2半径,
        两圆最小距离,
        //两圆最大距离,
    }
}
