using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
namespace Measurement
{

    public class Meth_RectangleMeasure : CowInspectMethInterface
    {
        public Meth_RectangleMeasure(string regionDir, string methName, LogNetD.ILogNet logNet = null)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.矩形检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.矩形检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.矩形检测 + "_" + methName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = regionDir + "\\" + InspectMethType.矩形检测 + "_" + methName;
                baseParam.MethType = InspectMethType.线宽检测;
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
                    baseParam.MethType = InspectMethType.矩形检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.矩形检测;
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
                        logNet.WriteError("方法:" + InspectMethType.矩形检测.ToString() + "_" + methName + "初始化失败");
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

        public RectangleMeasureBaseParam baseParam = new RectangleMeasureBaseParam();
        public RectangleMeasureInspectParam inspectParam = new RectangleMeasureInspectParam();
        public RectangleMeasureJudgeParam judgeParam = new RectangleMeasureJudgeParam();

        public LogNetD.ILogNet logNet;

        public InitStatus initStatus;

        //量测系统参数,由检测台类获取
        [XmlIgnore]
        InspectSystemParam inspectSystemParam = new InspectSystemParam ();


        #region 过渡变量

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

        RectangleMeasureInspectedInfo InspectedInfo;
        #endregion

        #region 接口方法


        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.矩形检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.矩形检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.矩形检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = newRegionPath + "\\" + InspectMethType.矩形检测 + "_" + baseParam.MethName;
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
                inspectParam.MeasureOutputParam = new List<RectangleMeasureOutputParam> {
                    new RectangleMeasureOutputParam(true, RectResultDataType.长边, "长边"),
                    new RectangleMeasureOutputParam(true, RectResultDataType.短边, "短边"),
                    new RectangleMeasureOutputParam(true, RectResultDataType.周长, "周长"),
                    new RectangleMeasureOutputParam(true, RectResultDataType.面积, "面积")};

                XmlSerializer xsInspect = new XmlSerializer(typeof(RectangleMeasureInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(RectangleMeasureBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(RectangleMeasureJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as RectangleMeasureInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as RectangleMeasureJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as RectangleMeasureBaseParam;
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
                    if (inspectParam is RectangleMeasureInspectParam)
                    {
                        this.inspectParam = inspectParam as RectangleMeasureInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is RectangleMeasureJudgeParam)
                    {
                        this.judgeParam = judgeParam as RectangleMeasureJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is RectangleMeasureBaseParam)
                    {
                        this.baseParam = baseParam as RectangleMeasureBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(RectangleMeasureInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(RectangleMeasureJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(RectangleMeasureBaseParam));
                if (!Directory.Exists (InspectParamFilePath.Substring (0, InspectParamFilePath.LastIndexOf ("\\"))))
                {
                    Directory.CreateDirectory (InspectParamFilePath.Substring (0, InspectParamFilePath.LastIndexOf ("\\")));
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


        public bool StartInspect(HObject img, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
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
            inspectSystemParam = sys;
        }
        public bool DeleteParamFile()
        {
            try
            {
                string filePath = InspectParamFilePath.Substring (0, InspectParamFilePath.LastIndexOf ("\\"));
                if (Directory.Exists (filePath))
                {
                    Directory.Delete (filePath, true);
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        #endregion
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
            double dResultPhi = -1;
            double dResultLen1 = -1;
            double dResultLen2 = -1;
            string sMsg = "";

            HOperatorSet.GenEmptyObj(out ho_UnionContors);

            try
            {
                if (inspectParam.isOpenInsp)
                {
                    for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                    {
                        InspectedInfo = new RectangleMeasureInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        InspectedInfo.RegionColor = regionParam.RegionColor;
                        InspectedInfo.RegionColor = regionParam.RegionColor;
                        InspectedInfo.InspectMethType = baseParam.MethType;
                        InspectedInfo.MethsName = baseParam.MethName;
                        InspectedInfo.RegionName = regionParam.RegionName;

                        CryInspectMes Crymes = inspectResult.CryInspectMes[CryIndex];

                        //要使用映射后的区域进行检测                                               
                        HObject measureRegion = Crymes.AffineRegion;
                        HTuple row, col, phi, Len1, Len2;
                        HOperatorSet.SmallestRectangle2 (measureRegion, out row, out col, out phi, out Len1, out Len2);
                        
                        //HOperatorSet.SetSystem ("clip_region", "false");
                        if (RectMeasure(inspectResult.CryInspectMes[CryIndex].CryImg, regionParam, row, col, phi, Len1, Len2,  ref Crymes, out dResultRowCenter,
                            out dResultColCenter, out dResultPhi, out dResultLen1, out dResultLen2,out ho_Contours, out sMsg))
                        {
                            double dLen1 = dResultLen1 * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale;
                            double dLen2 = dResultLen2 * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale;

                            InspectedInfo.dResultRowCenter = dResultRowCenter;
                            InspectedInfo.dResultColCenter = dResultColCenter;
                            InspectedInfo.dResultPhi = dResultPhi;
                            InspectedInfo.dResultLen1 = dLen1 * 2 * inspectParam.Compensation;
                            InspectedInfo.dResultLen2 = dLen2 * 2 * inspectParam.Compensation;

                            InspectedInfo.dResultCircumference = InspectedInfo.dResultLen1 * 2 * 2 + InspectedInfo.dResultLen2 * 2 * 2;
                            InspectedInfo.dResultArea = InspectedInfo.dResultLen1 * 2 * InspectedInfo.dResultLen2 * 2;

                            JudgeResult (ref InspectedInfo);
                            foreach (var itemOutput in inspectParam.MeasureOutputParam)
                            {
                                RectangleMeasureOutputParam rectParam = new RectangleMeasureOutputParam ();
                                switch (itemOutput.DataType)
                                {
                                    case RectResultDataType.长边:
                                        if(itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dResultLen1 * 2;
                                            rectParam.JudgeResult = InspectedInfo.strLen1AnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add (rectParam);
                                        }                                        
                                        break;
                                    case RectResultDataType.短边:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dResultLen1 * 2;
                                            rectParam.JudgeResult = InspectedInfo.strLen2AnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add (rectParam);
                                        }
                                        break;
                                    case RectResultDataType.周长:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dResultLen1 * 2 * 2 + InspectedInfo.dResultLen2 * 2 * 2;
                                            rectParam.JudgeResult = InspectedInfo.strCircumferenceResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add (rectParam);
                                        }
                                        break;
                                    case RectResultDataType.面积:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dResultLen1 * 2 * InspectedInfo.dResultLen2 * 2;
                                            rectParam.JudgeResult = InspectedInfo.strAreaResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add (rectParam);
                                        }
                                        break;
                                    default:
                                        break;
                                }
                            }

                            inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
                            if (!halconWindowHelper.Test_HObject_Empty(ref ho_Contours))
                            {
                                if (CryIndex == 0)
                                {
                                    //inspectResult.AllInspectRegion = ho_Contours;
                                }
                                else
                                {
                                   // HOperatorSet.Union2(inspectResult.AllInspectRegion, ho_Contours, out inspectResult.AllInspectRegion);
                                }
                            }
                        }
                        else
                        {
                            double dLen1 = 0;
                            double dLen2 = 0;

                            InspectedInfo.dResultRowCenter = 0;
                            InspectedInfo.dResultColCenter = 0;
                            InspectedInfo.dResultPhi = 0;
                            InspectedInfo.dResultLen1 = dLen1 * 2 * inspectParam.Compensation;
                            InspectedInfo.dResultLen2 = dLen2 * 2 * inspectParam.Compensation;

                            InspectedInfo.dResultCircumference = InspectedInfo.dResultLen1 * 2 * 2 + InspectedInfo.dResultLen2 * 2 * 2;
                            InspectedInfo.dResultArea = InspectedInfo.dResultLen1 * 2 * InspectedInfo.dResultLen2 * 2;

                            JudgeResult(ref InspectedInfo);
                            foreach (var itemOutput in inspectParam.MeasureOutputParam)
                            {
                                RectangleMeasureOutputParam rectParam = new RectangleMeasureOutputParam();
                                switch (itemOutput.DataType)
                                {
                                    case RectResultDataType.长边:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dResultLen1 * 2;
                                            rectParam.JudgeResult = InspectedInfo.strLen1AnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add(rectParam);
                                        }
                                        break;
                                    case RectResultDataType.短边:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dResultLen1 * 2;
                                            rectParam.JudgeResult = InspectedInfo.strLen2AnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add(rectParam);
                                        }
                                        break;
                                    case RectResultDataType.周长:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dResultCircumference;
                                            rectParam.JudgeResult = InspectedInfo.strCircumferenceResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add(rectParam);
                                        }
                                        break;
                                    case RectResultDataType.面积:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dResultArea;
                                            rectParam.JudgeResult = InspectedInfo.strAreaResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add(rectParam);
                                        }
                                        break;
                                    default:
                                        break;
                                }
                            }

                            inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
                            if (!halconWindowHelper.Test_HObject_Empty(ref ho_Contours))
                            {
                                if (CryIndex == 0)
                                {
                                    //inspectResult.AllInspectRegion = ho_Contours;
                                }
                                else
                                {
                                    // HOperatorSet.Union2(inspectResult.AllInspectRegion, ho_Contours, out inspectResult.AllInspectRegion);
                                }
                            }
                        }
                        //检测晶粒信息
                        inspectResult.CryInspectMes[CryIndex] = Crymes;
                    }
                }
                ho_Contours.Dispose();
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

        private bool RectMeasure(HObject ho_ImageReduced, RegionParam regionParam, HTuple hv_RowCenter, HTuple hv_ColCenter,
            HTuple hv_Phi,HTuple hv_Len1, HTuple hv_Len2, ref CryInspectMes inspectCryMes, out double dResultRowCenter, out double dResultColCenter,
            out double dResultPhi,out double dResultLen1,out double dResultLen2,out HObject ho_Contour, out string sMsg)
        {
            sMsg = "";
            HObject ho_MeasureContours = null, ho_ResultContour = null;

            HTuple hv_MetrologyHandle = new HTuple(),hv_ParameterLen = new HTuple ();
            HTuple hv_Index = new HTuple (),hv_Parameter = new HTuple();
            HTuple  hv_Row = new HTuple (), hv_Column = new HTuple ();
            HObject hoCross = null;

            HOperatorSet.GenEmptyObj(out ho_Contour);
            HOperatorSet.GenEmptyObj(out ho_MeasureContours);
            HOperatorSet.GenEmptyObj (out ho_ResultContour);
            HOperatorSet.GenEmptyObj (out hoCross);
            try
            {
                DefectRegion processRegion = new DefectRegion (regionParam.RegionName, baseParam.MethName, InspectMethType.矩形检测);

                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);

                HOperatorSet.AddMetrologyObjectRectangle2Measure(hv_MetrologyHandle, hv_RowCenter,
                    hv_ColCenter, hv_Phi, hv_Len1, hv_Len2,
                    inspectParam.MeasureLen1, inspectParam.MeasureLen2, inspectParam.MeasureSigma, inspectParam.MeasureThreshold,
                    new HTuple(), new HTuple(), out hv_Index);
                HOperatorSet.SetMetrologyObjectParam (hv_MetrologyHandle, hv_Index, "measure_transition", inspectParam.MeasureTransition.ToString ());
                HOperatorSet.SetMetrologyObjectParam (hv_MetrologyHandle, hv_Index, "measure_select", inspectParam.MeasureSelect.ToString ());
                HOperatorSet.SetMetrologyObjectParam (hv_MetrologyHandle, hv_Index, "min_score", inspectParam.MeasureMinScore);

                HOperatorSet.ApplyMetrologyModel(ho_ImageReduced, hv_MetrologyHandle);

                //获取测量结果轮廓
                ho_ResultContour.Dispose ();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_ResultContour, hv_MetrologyHandle,
                    hv_Index, "all", 1.5);
                ho_Contour = ho_ResultContour.Clone ();//把结果轮廓拷贝到输出变量中

                //获取测量轮廓
                ho_MeasureContours.Dispose ();
                HOperatorSet.GetMetrologyObjectMeasures(out ho_MeasureContours, hv_MetrologyHandle,
                    hv_Index, "all", out hv_Row, out hv_Column);
               
                if (hv_Row.Length > 0)
                {
                    hoCross.Dispose ();
                    HOperatorSet.GenCrossContourXld (out hoCross, hv_Row, hv_Column, 6, 3.14 / 8);
                    processRegion.defectRegionInfos.Add (new DefectRegionInfo ("测量点", PreRegionName.中间过程区域, hoCross.Clone ()));
                }
                //添加检测区域到显示变量中
                processRegion.defectRegionInfos.Add (new DefectRegionInfo ("查找区域", PreRegionName.查找区域, inspectCryMes.AffineRegion.Clone ()));
                //添加结果区域到显示变量中传出来
                processRegion.defectRegionInfos.Add (new DefectRegionInfo ("结果区域", PreRegionName.结果区域, ho_Contour.Clone ()));
                //添加测量区域到显示变量中传出来
                processRegion.defectRegionInfos.Add (new DefectRegionInfo ("测量区域", PreRegionName.测量区域, ho_MeasureContours.Clone ()));

                inspectCryMes.list_CryDefectRegion.Add (processRegion);

                HOperatorSet.GetMetrologyObjectResult (hv_MetrologyHandle, hv_Index, "all",
                "result_type", "all_param", out hv_Parameter);
                HOperatorSet.ClearMetrologyObject (hv_MetrologyHandle, hv_Index);
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);

                HOperatorSet.TupleLength(hv_Parameter, out hv_ParameterLen);
                if (hv_ParameterLen >= 5)
                {
                    dResultRowCenter = hv_Parameter[0].D;
                    dResultColCenter = hv_Parameter[1].D;
                    dResultPhi = hv_Parameter[2].D;
                    dResultLen1 = hv_Parameter[3].D;
                    dResultLen2 = hv_Parameter[4].D;

                }
                else
                {
                    dResultRowCenter = -1;
                    dResultColCenter = -1;
                    dResultPhi = -1;
                    dResultLen1 = -1;
                    dResultLen2 = -1;
                    //ho_Contour.Dispose();
                    hoCross.Dispose ();
                    ho_MeasureContours.Dispose();
                    ho_ResultContour.Dispose ();
                    sMsg = "矩形量测未得到完整的检测结果，或需调整检测参数";
                    return false;
                }

                //ho_Contour.Dispose();
                hoCross.Dispose ();
                ho_MeasureContours.Dispose();
                return true;
            }
            catch(Exception ex)
            {
                dResultRowCenter = -1;
                dResultColCenter = -1;
                dResultPhi = -1;
                dResultLen1 = -1;
                dResultLen2 = -1;
                sMsg = ex.ToString();
                return false;
            }

        }

        private bool JudgeResult(ref RectangleMeasureInspectedInfo InspectedInfo)
        {
            //长卡控
            if (judgeParam.isLen1Judge == true)
            {
                if (InspectedInfo.dResultLen1 >= judgeParam.len1JudgeMin && InspectedInfo.dResultLen1 <= judgeParam.len1JudgeMax)
                {
                    InspectedInfo.strLen1AnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strLen1AnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.strLen1AnalyResult = JudgeResultType.None;
            }
            //短卡控
            if (judgeParam.isLen2Judge == true)
            {
                if (InspectedInfo.dResultLen2 >= judgeParam.len2JudgeMin && InspectedInfo.dResultLen2 <= judgeParam.len2JudgeMax)
                {
                    InspectedInfo.strLen2AnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strLen2AnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.strLen2AnalyResult = JudgeResultType.None;
            }
            //周长卡控
            if (judgeParam.isCircumferenceJudge == true)
            {
                if (InspectedInfo.dResultCircumference >= judgeParam.circumferenceJudgeMin && InspectedInfo.dResultCircumference <= judgeParam.circumferenceJudgeMax)
                {
                    InspectedInfo.strCircumferenceResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strCircumferenceResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.strCircumferenceResult = JudgeResultType.None;
            }
            //面积卡控
            if (judgeParam.isAreaJudge == true)
            {
                if (InspectedInfo.dResultArea >= judgeParam.AreaJudgeMin && InspectedInfo.dResultArea <= judgeParam.areaJudgeMax)
                {
                    InspectedInfo.strAreaResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strAreaResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.strAreaResult = JudgeResultType.None;
            }
            return true;
        }
    }

    public class RectangleMeasureBaseParam : BaseParam
    {

    }

    public class RectangleMeasureInspectParam : InspectParam
    {
        public enum emTypleMeasureSelect
        {
            first,
            last,
            all,
        }
        public enum emTypeMeasureTransition
        {
            all,
            negative,
            positive,
            uniform,
        }
        private int nMeasureLen1 = 30;                                                  //测量矩形框长度
        private int nMeasureLen2 = 5;                                                   //测量矩形框宽度
        private double dMeasureSigma = 1;                                               //测量sigma
        private int nMeasureThreshold = 20;                                             //测量阈值
        private emTypleMeasureSelect measureSelect = emTypleMeasureSelect.all;          //选择使用边缘
        private emTypeMeasureTransition measureTransition = emTypeMeasureTransition.all;//极性
        private double dMeasureMinScore = 0.7;                                          //拟合分值


        public double Compensation = 0;
        
        //方法参数，是否开启
        [Category ("测量方法参数"), DisplayName ("是否开启检测")]
        public bool isOpenInsp { get; set; } = true;

        [CategoryAttribute("方法参数信息"), DisplayName("补偿值")]
        public double dCompensation
        {
            get { return Compensation; }
            set { Compensation = value; }
        }

        [Category ("测量方法参数"), DisplayName ("测量框长度")]
        public int MeasureLen1
        {
            get { return nMeasureLen1; }
            set { if (value >= 1 && value <= 511) nMeasureLen1 = value; }
        }

        [Category ("测量方法参数"), DisplayName ("测量框宽度")]
        public int MeasureLen2
        {
            get { return nMeasureLen2; }
            set { if (value >= 1 && value <= 511) nMeasureLen2 = value; }
        }
        [Category ("测量方法参数"), DisplayName ("测量Sigma")]
        public double MeasureSigma
        {
            get { return dMeasureSigma; }
            set { if (value >= 0.4 && value <= 100) dMeasureSigma = value; }
        }
        [Category ("测量方法参数"), DisplayName ("测量灰阶")]
        public int MeasureThreshold
        {
            get { return nMeasureThreshold; }
            set { if (value >= 1 && value <= 255) nMeasureThreshold = value; }
        }
        [Category ("测量方法参数"), DisplayName ("边缘选择")]
        public emTypleMeasureSelect MeasureSelect
        {
            get { return measureSelect; }
            set { measureSelect = value; }
        }
        [Category ("测量方法参数"), DisplayName ("极性")]
        public emTypeMeasureTransition MeasureTransition
        {
            get { return measureTransition; }
            set { measureTransition = value; }
        }
        [Category ("测量方法参数"), DisplayName ("拟合最小分值")]
        public double MeasureMinScore
        {
            get { return dMeasureMinScore; }
            set { if (value > 0 || value < 1) dMeasureMinScore = value; }
        }
        //public int FuctionMode = 0;
        //public double Min = 0;

        //public double Max = 255;

        //public double StandardLineLength = 100;

        //public bool isOpenInsp = true;

        [Category ("矩形测量输出项"), DisplayName ("配置输出项")]
        public List<RectangleMeasureOutputParam> MeasureOutputParam { get; set; } = new List<RectangleMeasureOutputParam> ();
    }

    public class RectangleMeasureJudgeParam : JudgeParam
    {
        //public int JudgeMode { get; set; }
        public bool isLen1Judge = false;
        public double len1JudgeMin = 0;
        public double len1JudgeMax = 1;
        public bool isLen2Judge = false;
        public double len2JudgeMin = 0;
        public double len2JudgeMax = 1;
        public bool isCircumferenceJudge = false;
        public double circumferenceJudgeMin = 0;
        public double circumferenceJudgeMax = 1;
        public bool isAreaJudge = false;
        public double areaJudgeMin = 0;
        public double areaJudgeMax = 1;
        [Category ("长边卡控参数"), DisplayName ("是否卡控")]
        public bool IsRadiusJudge
        {
            get { return isLen1Judge; }
            set { isLen1Judge = value; }
        }
        [Category ("长边卡控参数"), DisplayName ("最小值")]
        public double Len1JudgeMin
        {
            get { return len1JudgeMin; }
            set { len1JudgeMin = value; }
        }
        [Category ("长边卡控参数"), DisplayName ("最大值")]
        public double Len1JudgeMax
        {
            get { return len1JudgeMax; }
            set { len1JudgeMax = value; }
        }
        [Category ("短边卡控参数"), DisplayName ("是否卡控")]
        public bool IsLen2Judge
        {
            get { return isLen2Judge; }
            set { isLen2Judge = value; }
        }
        [Category ("短边卡控参数"), DisplayName ("最小值")]
        public double Len2JudgeMin
        {
            get { return len2JudgeMin; }
            set { len2JudgeMin = value; }
        }
        [Category ("短边卡控参数"), DisplayName ("最大值")]
        public double Len2JudgeMax
        {
            get { return len2JudgeMax; }
            set {  len2JudgeMax = value; }
        }
        [Category ("周长卡控参数"), DisplayName ("是否卡控")]
        public bool IsCircumferenceJudge
        {
            get { return isCircumferenceJudge; }
            set { isCircumferenceJudge = value; }
        }
        [Category ("周长卡控参数"), DisplayName ("最小值")]
        public double CircumferenceJudgeMin
        {
            get { return circumferenceJudgeMin; }
            set { circumferenceJudgeMin = value; }
        }
        [Category ("周长卡控参数"), DisplayName ("最大值")]
        public double CircumferenceJudgeMax
        {
            get { return circumferenceJudgeMax; }
            set { circumferenceJudgeMax = value; }
        }
        [Category ("面积卡控参数"), DisplayName ("是否卡控")]
        public bool IsAreaJudge
        {
            get { return isAreaJudge; }
            set { isAreaJudge = value; }
        }
        [Category ("面积卡控参数"), DisplayName ("最小值")]
        public double AreaJudgeMin
        {
            get { return areaJudgeMin; }
            set { areaJudgeMin = value; }
        }
        [Category ("面积卡控参数"), DisplayName ("最大值")]
        public double AreaJudgeMax
        {
            get { return areaJudgeMax; }
            set { areaJudgeMax = value; }
        }
    }
    //量测方法输出参数配置
    public class RectangleMeasureOutputParam
    {
        public RectangleMeasureOutputParam() { }
        public RectangleMeasureOutputParam(bool isoutput,  RectResultDataType type, string outNmae)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
        }
        public RectangleMeasureOutputParam(bool isoutput, RectResultDataType type, string outNmae, double data, JudgeResultType judgeResult)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
            DataValue = data;
            JudgeResult= judgeResult;
        }
        [Category ("测量输出项"), DisplayName ("是否输出")]
        public bool IsOutput { get; set; } = true;
        [Category ("测量输出项"), DisplayName ("输出项类型")]
        public RectResultDataType DataType { get; set; } = RectResultDataType.面积;
        [Category ("测量输出项"), DisplayName ("输出项名称")]
        public string StrOutName { get; set; } = "面积";
        [Browsable (false)]
        public double DataValue = 0 ;//数据
        [Browsable (false)]
        public JudgeResultType JudgeResult = JudgeResultType.None;
    }

    public class RectangleMeasureInspectedInfo : CryInspectedInfo
    {
        public RectangleMeasureInspectedInfo(string regionName, string methName, InspectMethType inspectMethType) : base(regionName, methName, inspectMethType)
        {
            ;
        }
        /// <summary>
        /// 区域颜色
        /// </summary>
        public Color RegionColor;

        public double dResultRowCenter = -1;
        public double dResultColCenter = -1;
        public double dResultPhi = -1;
        public double dResultLen1 = -1;//长边长
        public double dResultLen2 = -1;//短边长
        public double dResultCircumference = -1;//周长
        public double dResultArea = -1;//面积

        ////
        //public double dLen1WorldDist = -1;
        //public double dLen2WorldDist = -1;
        //public double dCircumferenceWorld = -1;
        //public double dAreaWorld = -1;
        //矩形的输出项
        public List<RectangleMeasureOutputParam> list_OutputData = new List<RectangleMeasureOutputParam>();

        //判断结果
        public JudgeResultType strLen1AnalyResult = JudgeResultType.None;
        public JudgeResultType strLen2AnalyResult = JudgeResultType.None;
        public JudgeResultType strCircumferenceResult = JudgeResultType.None;
        public JudgeResultType strAreaResult = JudgeResultType.None;    
    }
    public enum RectResultDataType
    {
        //矩形角度,
        长边,
        短边,
        周长,
        面积,
        //矩形图像长边,
        //矩形图像短边,
        //矩形图像周长,
        //矩形图像面积,
    }
}

