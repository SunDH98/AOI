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

     public class Meth_Line : CowInspectMethInterface
        {
            public Meth_Line(string regionDir, string methName, LogNetD.ILogNet logNet = null)
            {
                try
                {
                    InspectParamFilePath = regionDir + "\\" + InspectMethType.线比例检测 + "_" + methName + "\\" + "InspectParam.xml";
                    JudgeParamFilePath = regionDir + "\\" + InspectMethType.线比例检测 + "_" + methName + "\\" + "JudgeParam.xml";
                    BaseParamFilePath = regionDir + "\\" + InspectMethType.线比例检测 + "_" + methName + "\\" + "BaseParam.xml";
                    //MethorParamFilePath = regionDir + "\\" + InspectMethType.线宽检测 + "_" + methName;
                    baseParam.MethType = InspectMethType.线比例检测;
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
                        //baseParam.MethType = InspectMethType.线宽检测;
                        //baseParam.MethName = methName;
                        //initStatus = InitStatus.检测方法初始化异常;
                    }
                }
                catch (Exception ex)
                {
                    initStatus = InitStatus.检测方法初始化异常;
                   
                    if (this.logNet != null)
                    {
                        logNet.WriteError("方法:" + InspectMethType.线比例检测.ToString() + "_" + methName + "初始化失败");
                        logNet.WriteException(ex);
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
            /// <summary>
            /// 方法参数保存目录
            /// </summary>
            //private string MethorParamFilePath;

            public LineDisBaseParam baseParam = new LineDisBaseParam();
            public LineDisInspectParam inspectParam = new LineDisInspectParam();
            public LineDisJudgeParam judgeParam = new LineDisJudgeParam();

            public LogNetD.ILogNet logNet;

            public InitStatus initStatus;

            //量测系统参数,从检测台类获取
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


            double LineRatio;
            double breakNum;

            LineDistInspectedInfo InspectedInfo;
            #endregion

            #region 接口方法


            public bool UpdateInspectMethPath(string newRegionPath)
            {
                try
                {
                    InspectParamFilePath = newRegionPath + "\\" + InspectMethType.线比例检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                    JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.线比例检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                    BaseParamFilePath = newRegionPath + "\\" + InspectMethType.线比例检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                
                    baseParam.MethBaseParamPath = BaseParamFilePath;
                    baseParam.MethInspectParamPath = InspectParamFilePath;
                    baseParam.MethJudgeParamPath = JudgeParamFilePath;

                    return true;
                }
                catch (Exception ex)
                {
                    if (this.logNet != null)
                    {
                        logNet.WriteError("方法:" + InspectMethType.线比例检测 + "_" + baseParam.MethName + "更新路径异常");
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

                inspectParam.MeasureOutputParam = new List<LineDistMeasureOutputParam> {
                    new LineDistMeasureOutputParam(false, LineResultDataType.线1宽, "线1宽"),
                    new LineDistMeasureOutputParam(false, LineResultDataType.线2宽, "线2宽"),
                    new LineDistMeasureOutputParam(true, LineResultDataType.线比例, "线比例"),};

                    XmlSerializer xsInspect = new XmlSerializer(typeof(LineDisInspectParam));
                    XmlSerializer xsBase = new XmlSerializer(typeof(LineDisBaseParam));
                    XmlSerializer xsJudge = new XmlSerializer(typeof(LineDisJudgeParam));
                    if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                    {
                        //Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                    }
                    if (File.Exists(InspectParamFilePath))
                    {
                        using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                        {
                            inspectParam = xsInspect.Deserialize(stream) as LineDisInspectParam;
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
                            judgeParam = xsJudge.Deserialize(stream) as LineDisJudgeParam;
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
                            baseParam = xsBase.Deserialize(stream) as LineDisBaseParam;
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
                        if (inspectParam is LineDisInspectParam)
                        {
                            this.inspectParam = inspectParam as LineDisInspectParam;
                        }
                    }
                    if (judgeParam != null)
                    {
                        if (judgeParam is LineDisJudgeParam)
                        {
                            this.judgeParam = judgeParam as LineDisJudgeParam;
                        }
                    }
                    if (baseParam != null)
                    {
                        if (baseParam is LineDisBaseParam)
                        {
                            this.baseParam = baseParam as LineDisBaseParam;
                        }
                    }

                    XmlSerializer xsInspect = new XmlSerializer(typeof(LineDisInspectParam));
                    XmlSerializer xsJudge = new XmlSerializer(typeof(LineDisJudgeParam));
                    XmlSerializer xsBase = new XmlSerializer(typeof(LineDisBaseParam));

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
        /// 运行
        /// </summary>
        /// <param name="img"></param>
        /// <param name="regionParam"></param>
        /// <param name="inspectResult"></param>
        /// <param name="runMode"></param>
        private void Inspect(HObject img, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {
            HObject ho_Contours1 = null, ho_Contours2 = null, ho_UnionContors = null;
            double dMinDisc1 = -1;
            double dMaxDisc1 = -1;
            double dMinDisc2 = -1;
            double dMaxDisc2 = -1;
            string sMsg = "";
            HOperatorSet.GenEmptyObj(out ho_UnionContors);
            try
            {
                if (inspectParam.isOpenInsp)
                {
                    double pixelValue = inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale;

                    for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                    {
                        CryInspectMes mes = inspectResult.CryInspectMes[CryIndex];

                        InspectedInfo = new LineDistInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        InspectedInfo.RegionColor = regionParam.RegionColor;
                        InspectedInfo.InspectMethType = baseParam.MethType;
                        InspectedInfo.MethsName = baseParam.MethName;
                        InspectedInfo.RegionName = regionParam.RegionName;
                        if (inspectParam.bisOpenInspectRegions)
                        {
                            DefectRegion processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.线比例检测);
                            if (inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins.Count > 0)
                            {
                                if (inspectParam.lineMeasureRegionInspects.Count > 1)
                                {
                                    CryInspectMesRegioin cryInspectMesRegioin1 = inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins.Find(s => s.RegionName == inspectParam.lineMeasureRegionInspects[0].inspectName_First);
                                    CryInspectMesRegioin cryInspectMesRegioin2 = inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins.Find(s => s.RegionName == inspectParam.lineMeasureRegionInspects[0].inspectName_Second);
                                    CryInspectMesRegioin cryInspectMesRegioin3 = inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins.Find(s => s.RegionName == inspectParam.lineMeasureRegionInspects[1].inspectName_First);
                                    CryInspectMesRegioin cryInspectMesRegioin4 = inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins.Find(s => s.RegionName == inspectParam.lineMeasureRegionInspects[1].inspectName_Second);

                                    if (cryInspectMesRegioin1 == null | cryInspectMesRegioin2 == null || cryInspectMesRegioin3 == null || cryInspectMesRegioin1 == null || (cryInspectMesRegioin1.RegionName == "") || (cryInspectMesRegioin2.RegionName == "") || (cryInspectMesRegioin3.RegionName == "") || (cryInspectMesRegioin4.RegionName == ""))
                                    {
                                        if (logNet != null)
                                        {
                                            logNet.WriteError(InspectAbnormal.线比例检测异常.ToString() + ":" + "当前多区域检测有区域名称不存在" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                                        }
                                        InspectedInfo.dLine1Disc = 0;
                                        InspectedInfo.dLine2Disc = 0;
                                        InspectedInfo.dLineRatioDisc = 0;
                                        JudgeResult(ref InspectedInfo);
                                        foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                        {
                                            LineDistMeasureOutputParam rectParam = new LineDistMeasureOutputParam();
                                            rectParam.pixelValue = pixelValue;
                                            switch (itemOutput.DataType)
                                            {
                                                case LineResultDataType.线1宽:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dLine1Disc;
                                                        rectParam.JudgeResult = InspectedInfo.strLine1AnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.Line1DistJudgeMax;
                                                        rectParam.DataLowerLimt = judgeParam.Line1DistJudgeMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case LineResultDataType.线2宽:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dLine2Disc;
                                                        rectParam.JudgeResult = InspectedInfo.strLine2AnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.Line2DistJudgeMax;
                                                        rectParam.DataLowerLimt = judgeParam.Line2DistJudgeMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case LineResultDataType.线比例:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dLineRatioDisc;
                                                        rectParam.JudgeResult = InspectedInfo.strLindRatioAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.LineRatioJudgeMax;
                                                        rectParam.DataLowerLimt = judgeParam.LineRatioJudgeMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                default:
                                                    break;
                                            }
                                        }
                                        inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                                        return;
                                    }
                                    bool bret1 = ExtractLineToLineDis(img, cryInspectMesRegioin1.AffineRegion, cryInspectMesRegioin2.AffineRegion, inspectParam.lineMeasureRegionInspects[0], regionParam, 0, ref mes, ref processRegion, out dMinDisc1, out dMaxDisc1, out ho_Contours1, out sMsg);
                                    bool bret2 = ExtractLineToLineDis(img, cryInspectMesRegioin3.AffineRegion, cryInspectMesRegioin4.AffineRegion, inspectParam.lineMeasureRegionInspects[1], regionParam, 1, ref mes, ref processRegion, out dMinDisc2, out dMaxDisc2, out ho_Contours2, out sMsg);
                                    if (bret1 == true && bret2 == true)
                                    {
                                        double Line1Disc = (dMinDisc1 + dMaxDisc1) / 2 * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale;
                                        double Line2Disc = (dMinDisc2 + dMaxDisc2) / 2 * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale;
                                        double LineRatio = 0;
                                        if (Line2Disc != 0)
                                        {
                                            LineRatio = Line1Disc / Line2Disc;
                                        }
                                        InspectedInfo.dLine1Disc = Line1Disc;
                                        InspectedInfo.dLine2Disc = Line2Disc;
                                        InspectedInfo.dLineRatioDisc = LineRatio;
                                    }
                                    else if (bret1 == true)
                                    {
                                        double Line1Disc = (dMinDisc1 + dMaxDisc1) / 2 * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale;
                                        InspectedInfo.dLine1Disc = Line1Disc;
                                        InspectedInfo.dLine2Disc = 0;
                                        InspectedInfo.dLineRatioDisc = 0;
                                    }
                                    else if (bret2 == true)
                                    {
                                        double Line2Disc = (dMinDisc2 + dMaxDisc2) / 2 * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale;
                                        InspectedInfo.dLine1Disc = 0;
                                        InspectedInfo.dLine2Disc = Line2Disc;
                                        InspectedInfo.dLineRatioDisc = 0;
                                    }
                                    else
                                    {
                                        InspectedInfo.dLine1Disc = 0;
                                        InspectedInfo.dLine2Disc = 0;
                                        InspectedInfo.dLineRatioDisc = 0;
                                    }
                                    mes.list_CryDefectRegion.Add(processRegion);
                                    JudgeResult(ref InspectedInfo);
                                    foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                    {
                                        LineDistMeasureOutputParam rectParam = new LineDistMeasureOutputParam();
                                        rectParam.pixelValue = pixelValue;
                                        switch (itemOutput.DataType)
                                        {
                                            case LineResultDataType.线1宽:
                                                if (itemOutput.IsOutput == true)
                                                {
                                                    rectParam.DataType = itemOutput.DataType;
                                                    rectParam.StrOutName = itemOutput.StrOutName;
                                                    rectParam.DataValue = InspectedInfo.dLine1Disc;
                                                    rectParam.JudgeResult = InspectedInfo.strLine1AnalyResult;
                                                    rectParam.IsOutput = itemOutput.IsOutput;
                                                    rectParam.DataUpperLimit = judgeParam.Line1DistJudgeMax;
                                                    rectParam.DataLowerLimt = judgeParam.Line1DistJudgeMin;
                                                    rectParam.StandardValue = itemOutput.StandardValue;
                                                    InspectedInfo.list_OutputData.Add(rectParam);
                                                }
                                                break;
                                            case LineResultDataType.线2宽:
                                                if (itemOutput.IsOutput == true)
                                                {
                                                    rectParam.DataType = itemOutput.DataType;
                                                    rectParam.StrOutName = itemOutput.StrOutName;
                                                    rectParam.DataValue = InspectedInfo.dLine2Disc;
                                                    rectParam.JudgeResult = InspectedInfo.strLine2AnalyResult;
                                                    rectParam.IsOutput = itemOutput.IsOutput;
                                                    rectParam.DataUpperLimit = judgeParam.Line2DistJudgeMax;
                                                    rectParam.DataLowerLimt = judgeParam.Line2DistJudgeMin;
                                                    rectParam.StandardValue = itemOutput.StandardValue;
                                                    InspectedInfo.list_OutputData.Add(rectParam);
                                                }
                                                break;
                                            case LineResultDataType.线比例:
                                                if (itemOutput.IsOutput == true)
                                                {
                                                    rectParam.DataType = itemOutput.DataType;
                                                    rectParam.StrOutName = itemOutput.StrOutName;
                                                    rectParam.DataValue = InspectedInfo.dLineRatioDisc;
                                                    rectParam.JudgeResult = InspectedInfo.strLindRatioAnalyResult;
                                                    rectParam.IsOutput = itemOutput.IsOutput;
                                                    rectParam.DataUpperLimit = judgeParam.LineRatioJudgeMax;
                                                    rectParam.DataLowerLimt = judgeParam.LineRatioJudgeMin;
                                                    rectParam.StandardValue = itemOutput.StandardValue;
                                                    InspectedInfo.list_OutputData.Add(rectParam);
                                                }
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                    inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                                    if (ho_Contours1 != null)
                                        ho_Contours1.Dispose();
                                    if (ho_Contours2 != null)
                                        ho_Contours2.Dispose();
                                }
                                else
                                {
                                    InspectedInfo.dLine1Disc = 0;
                                    InspectedInfo.dLine2Disc = 0;
                                    InspectedInfo.dLineRatioDisc = 0;
                                    JudgeResult(ref InspectedInfo);
                                    foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                    {
                                        LineDistMeasureOutputParam rectParam = new LineDistMeasureOutputParam();
                                        switch (itemOutput.DataType)
                                        {
                                            case LineResultDataType.线1宽:
                                                if (itemOutput.IsOutput == true)
                                                {
                                                    rectParam.DataType = itemOutput.DataType;
                                                    rectParam.StrOutName = itemOutput.StrOutName;
                                                    rectParam.DataValue = InspectedInfo.dLine1Disc;
                                                    rectParam.JudgeResult = InspectedInfo.strLine1AnalyResult;
                                                    rectParam.IsOutput = itemOutput.IsOutput;
                                                    rectParam.DataUpperLimit = judgeParam.Line1DistJudgeMax;
                                                    rectParam.DataLowerLimt = judgeParam.Line1DistJudgeMin;
                                                    rectParam.StandardValue = itemOutput.StandardValue;
                                                    InspectedInfo.list_OutputData.Add(rectParam);
                                                }
                                                break;
                                            case LineResultDataType.线2宽:
                                                if (itemOutput.IsOutput == true)
                                                {
                                                    rectParam.DataType = itemOutput.DataType;
                                                    rectParam.StrOutName = itemOutput.StrOutName;
                                                    rectParam.DataValue = InspectedInfo.dLine2Disc;
                                                    rectParam.JudgeResult = InspectedInfo.strLine2AnalyResult;
                                                    rectParam.IsOutput = itemOutput.IsOutput;
                                                    rectParam.DataUpperLimit = judgeParam.Line2DistJudgeMax;
                                                    rectParam.DataLowerLimt = judgeParam.Line2DistJudgeMin;
                                                    rectParam.StandardValue = itemOutput.StandardValue;
                                                    InspectedInfo.list_OutputData.Add(rectParam);
                                                }
                                                break;
                                            case LineResultDataType.线比例:
                                                if (itemOutput.IsOutput == true)
                                                {
                                                    rectParam.DataType = itemOutput.DataType;
                                                    rectParam.StrOutName = itemOutput.StrOutName;
                                                    rectParam.DataValue = InspectedInfo.dLineRatioDisc;
                                                    rectParam.JudgeResult = InspectedInfo.strLindRatioAnalyResult;
                                                    rectParam.IsOutput = itemOutput.IsOutput;
                                                    rectParam.DataUpperLimit = judgeParam.LineRatioJudgeMax;
                                                    rectParam.DataLowerLimt = judgeParam.LineRatioJudgeMin;
                                                    rectParam.StandardValue = itemOutput.StandardValue;
                                                    InspectedInfo.list_OutputData.Add(rectParam);
                                                }
                                                break;
                                            default:
                                                break;
                                        }
                                    }
                                    inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                                    if (logNet != null)
                                    {
                                        logNet.WriteError(InspectAbnormal.线比例检测异常.ToString() + ":" + "当前多区域检测有区域不足,数量为::" + inspectParam.lineMeasureRegionInspects.Count + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError(InspectAbnormal.线比例检测异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                    logNet.WriteException(ex);
                }
            }
        }

        private bool ExtractSegment(HObject ho_Image, HObject ho_Region, LineMeasureRegionInspect lineMeasureRegionInspect,int INDEX,RegionParam regionParam, out HObject ho_Contours,out HTuple  hv_lineParameter, out string sMsg)
        {
            sMsg = "";
            HOperatorSet.GenEmptyObj(out ho_Contours);


            HTuple hv_metrologyHandle, hv_index;
            HTuple hv_row, hv_col, hv_phi, hv_Len1, hv_Len2;
            HTuple hv_cos, hv_sin;
            HTuple hv_rowBegin, hv_rowEnd, hv_colBegin, hv_colEnd;
            HTuple hv_sigama = 1, hv_threshold = 5;
            hv_lineParameter = new HTuple();

            HOperatorSet.SmallestRectangle2(ho_Region, out hv_row, out hv_col, out hv_phi, out hv_Len1, out hv_Len2);
            HOperatorSet.TupleCos(hv_phi, out hv_cos);
            HOperatorSet.TupleSin(hv_phi, out hv_sin);
            hv_rowBegin = hv_row + hv_Len1 * hv_sin;
            hv_rowEnd = hv_row - hv_Len1 * hv_sin;
            hv_colBegin = hv_col - hv_Len1 * hv_cos;
            hv_colEnd  = hv_col + hv_Len1 * hv_cos;

            
            
            try
            {
                if(INDEX == 1)
                {
                    HOperatorSet.CreateMetrologyModel(out hv_metrologyHandle);
                    //HOperatorSet.AddMetrologyObjectLineMeasure(hv_metrologyHandle, hv_rowBegin, hv_colBegin, hv_rowEnd, hv_colEnd, hv_Len1, hv_Len2, hv_sigama, hv_threshold, new HTuple(),new HTuple(), out hv_index);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_metrologyHandle, hv_rowBegin, hv_colBegin, hv_rowEnd, hv_colEnd, hv_Len2, hv_Len2 / 2, hv_sigama, hv_threshold, new HTuple(), new HTuple(), out hv_index);
                    switch (lineMeasureRegionInspect.measure_transition_First)
                    {
                        case measure_transition.亮到暗:
                            HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition","negative");
                            break;
                        case measure_transition.暗到亮:
                            HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", "positive");
                            break;

                        default:
                            HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", "all");
                            break;
                    }
                    string select = "all";
                    switch (lineMeasureRegionInspect.measure_select_First)
                    {
                        case measure_select.所有:
                            select = "all";
                            break;
                        case measure_select.第一个:
                            select = "first";
                            break;
                        case measure_select.最后一个:
                            select = "last";
                            break;
                    }
                    HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_select", select);
                          
                    HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_threshold", lineMeasureRegionInspect.threshold1);
                    
                    HOperatorSet.ApplyMetrologyModel(ho_Image, hv_metrologyHandle);
                    HOperatorSet.GetMetrologyObjectResult(hv_metrologyHandle, "all", "all", "result_type", "all_param", out hv_lineParameter);
                    HOperatorSet.GetMetrologyObjectResultContour(out ho_Contours, hv_metrologyHandle, "all", "all", 1);
                }
                else
                {
                    HOperatorSet.CreateMetrologyModel(out hv_metrologyHandle);
                    //HOperatorSet.AddMetrologyObjectLineMeasure(hv_metrologyHandle, hv_rowBegin, hv_colBegin, hv_rowEnd, hv_colEnd, hv_Len1, hv_Len2, hv_sigama, hv_threshold, new HTuple(),new HTuple(), out hv_index);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_metrologyHandle, hv_rowBegin, hv_colBegin, hv_rowEnd, hv_colEnd, hv_Len2, hv_Len2/2, hv_sigama, hv_threshold, new HTuple(), new HTuple(), out hv_index);
                    switch (lineMeasureRegionInspect.measure_transition_Second)
                    {
                        case measure_transition.亮到暗:
                            HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", "negative");
                            break;
                        case measure_transition.暗到亮:
                            HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", "positive");
                            break;

                        default:
                            HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", "all");
                            break;
                    }

                    string select = "all";
                    switch(lineMeasureRegionInspect.measure_select_Second)
                    {
                        case measure_select.所有:
                            select = "all";
                            break;
                        case measure_select.第一个:
                            select = "first";
                            break;
                        case measure_select.最后一个:
                            select = "last";
                            break;
                    }
                    HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_select", select);
                    HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_threshold", lineMeasureRegionInspect.threshold2);

                    HOperatorSet.ApplyMetrologyModel(ho_Image, hv_metrologyHandle);
                    HOperatorSet.GetMetrologyObjectResult(hv_metrologyHandle, "all", "all", "result_type", "all_param", out hv_lineParameter);
                    HOperatorSet.GetMetrologyObjectResultContour(out ho_Contours, hv_metrologyHandle, "all", "all", 1);

                    HOperatorSet.ClearMetrologyModel(hv_metrologyHandle);
                }
                
                if(hv_lineParameter.Length<4)
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
              
                sMsg = ex.ToString();
                return false;

            }
            return true;
        }

        private bool ExtractLineToLineDis(HObject ho_Image, HObject ho_Region1, HObject ho_Region2, LineMeasureRegionInspect lineMeasureRegionInspect, RegionParam regionParam, int index, ref CryInspectMes inspectCryMes, ref DefectRegion processRegion , out double dMinDisc, out double dMaxDisc, out HObject ho_Contours, out string sMsg)
        {
            sMsg = "";
            string sMsg1 = "";
            string sMsg2 = "";
            dMinDisc = -1;
            dMaxDisc = -1;

            bool ExtractLine1 = false, ExtractLine2 = false ;
            HObject ho_Contours1, ho_Contours2;


            HTuple hv_lineParameter1, hv_lineParameter2;
            HTuple hv_DistanceMin, hv_DistanceMax;

            HOperatorSet.GenEmptyObj(out ho_Contours);

            try
            {
                if(processRegion == null)
                    processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.线比例检测);
                //显示提取边缘信息
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("查找区域_" + index, PreRegionName.查找区域, inspectCryMes.AffineRegion.Clone()));


                //hv_lineParameter[ 'row_begin' , 'column_begin' , 'row_end' , 'column_end' ] 
                if (ExtractSegment(ho_Image, ho_Region1, lineMeasureRegionInspect,1, regionParam, out ho_Contours1, out hv_lineParameter1, out sMsg1))
                {
                    ExtractLine1 = true;
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("第一区边缘_" + index, PreRegionName.中间过程区域, ho_Contours1.Clone()));
                }
                if (ExtractSegment(ho_Image, ho_Region2, lineMeasureRegionInspect,2 ,regionParam, out ho_Contours2, out hv_lineParameter2, out sMsg2))
                {
                    ExtractLine2 = true;
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("第二区边缘_" + index, PreRegionName.中间过程区域, ho_Contours2.Clone()));
                }
                if (ExtractLine1 && ExtractLine2)
                {
                    HOperatorSet.DistancePl(hv_lineParameter1[0], hv_lineParameter1[1], hv_lineParameter2[0], hv_lineParameter2[1], hv_lineParameter2[2], hv_lineParameter2[3], out hv_DistanceMin);
                    HOperatorSet.DistancePl(hv_lineParameter1[2], hv_lineParameter1[3], hv_lineParameter2[0], hv_lineParameter2[1], hv_lineParameter2[2], hv_lineParameter2[3], out hv_DistanceMax);
                    HTuple temp = 0;
                    if (hv_DistanceMin > hv_DistanceMax)
                    {
                        temp = hv_DistanceMin.Clone();
                        hv_DistanceMin = hv_DistanceMax.Clone();
                        hv_DistanceMax = temp.Clone();
                    }

                    dMinDisc = hv_DistanceMin.D;
                    dMaxDisc = hv_DistanceMax.D;

                    ho_Contours = ho_Contours1.ConcatObj(ho_Contours2);
                    //processRegion.defectRegionInfos.Add(new DefectRegionInfo("边缘提取", PreRegionName.中间过程区域, ho_Contours.Clone()));
                    //显示合并排序后的边缘信息
                    //processRegion.defectRegionInfos.Add(new DefectRegionInfo("Edges合并排序", PreRegionName.中间过程区域, ho_Contours.Clone()));
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域_" + index, PreRegionName.结果区域, ho_Contours.Clone()));
                    //HOperatorSet.WriteImage(ho_Contours,"bmp",0, "C:\\Users\\xujh131042\\Desktop\\info\\1");
                }
                else if (ExtractLine1)
                {
                    //processRegion.defectRegionInfos.Add(new DefectRegionInfo("边缘提取", PreRegionName.中间过程区域, ho_Contours1.Clone()));
                    //显示合并排序后的边缘信息
                    //processRegion.defectRegionInfos.Add(new DefectRegionInfo("Edges合并排序", PreRegionName.中间过程区域, ho_Contours1.Clone()));
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域", PreRegionName.结果区域, ho_Contours1.Clone()));
                    ho_Contours = ho_Contours1.Clone ();
                    sMsg = "线宽量测未得到完整的检测结果，或需调整检测参数";
                }
                else if (ExtractLine2)
                {
                    //processRegion.defectRegionInfos.Add(new DefectRegionInfo("边缘提取", PreRegionName.中间过程区域, ho_Contours2.Clone()));
                    //显示合并排序后的边缘信息
                    //processRegion.defectRegionInfos.Add(new DefectRegionInfo("Edges合并排序", PreRegionName.中间过程区域, ho_Contours2.Clone()));
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域", PreRegionName.结果区域, ho_Contours2.Clone()));

                    ho_Contours = ho_Contours2.Clone ();
                    sMsg = "线宽量测未得到完整的检测结果，或需调整检测参数";
                }

                //添加到结果中
               // inspectCryMes.list_CryDefectRegion.Add(processRegion);
            }
            catch (Exception ex)
            {
                dMinDisc = -1;
                dMaxDisc = -1;
                //添加到结果中
                
                sMsg = ex.ToString();
                return false;

            }


            return true;

        }
        //把结果传入，用于记录检测的中间信息，和NG信息
        private bool JudgeResult(ref LineDistInspectedInfo InspectedInfo)
        {
            
            if (judgeParam.IsLine1DistJudge == true)
            {
                if (InspectedInfo.dLine1Disc >= judgeParam.Line1DistJudgeMin && InspectedInfo.dLine1Disc <= judgeParam.Line1DistJudgeMax)
                {
                    InspectedInfo.strLine1AnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strLine1AnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.strLine1AnalyResult = JudgeResultType.None;
            }
            if(judgeParam.IsLine2DistJudge == true)
            {
                if (InspectedInfo.dLine2Disc >= judgeParam.Line2DistJudgeMin && InspectedInfo.dLine2Disc <= judgeParam.Line2DistJudgeMax)
                {
                    InspectedInfo.strLine2AnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strLine2AnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.strLine2AnalyResult = JudgeResultType.None;
            }
            if (judgeParam.IsLineRatioJudge == true)
            {
                if (InspectedInfo.dLineRatioDisc >= judgeParam.LineRatioJudgeMin && InspectedInfo.dLineRatioDisc <= judgeParam.LineRatioJudgeMax)
                {
                    InspectedInfo.strLindRatioAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strLindRatioAnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.strLindRatioAnalyResult = JudgeResultType.None;
            }
            return true;
        }
    }
    
    public class LineDisBaseParam : BaseParam
    {

    }

    public class LineDisInspectParam : InspectParam
    {
        //边缘排序方式
        public int FuctionMode = 0;

        public bool isOpenInsp = true;
        public bool isOpenInspectRegions = true;

        public double Compensation = 1.0;
          
        [CategoryAttribute("方法参数信息"), DisplayName("是否开启检测")]
        public bool bisOpenInsp
        {
            get { return isOpenInsp; }
            set { isOpenInsp = value; }
        }

        [CategoryAttribute("方法参数信息"), DisplayName("补偿值百分比")]
        public double dCompensation
        {
            get { return Compensation; }
            set { Compensation = value; }
        }
                                    
        [Category ("测量输出项"), DisplayName ("配置输出项")]
        public List<LineDistMeasureOutputParam> MeasureOutputParam { get; set; } = new List<LineDistMeasureOutputParam> ();
        [Category("多区域关联检测"), DisplayName("是否开启多区域检测")]
        public bool  bisOpenInspectRegions
        {
            get { return isOpenInspectRegions; }
            set { isOpenInspectRegions = value; }
        }
        [Category("多区域关联检测"), DisplayName("区域检测")] 
        public List<LineMeasureRegionInspect> lineMeasureRegionInspects { get; set; } = new List<LineMeasureRegionInspect>();


    }

    public class LineDisJudgeParam : JudgeParam
    {
        //public int JudgeMode { get; set; }
        public bool isLine1DistJudge = false;
        public double line1DistJudgeMin = 0;
        public double line1DistJudgeMax = 1;
        public bool isLine2DistJudge = false;
        public double line2DistJudgeMin = 0;
        public double line2DistJudgeMax = 1;
        public bool isLineRatioJudge = false;
        public double lineRatioJudgeMin = 0;
        public double lineRatioJudgeMax = 1;

        [Category ("线宽1卡控参数"), DisplayName ("是否卡控")]
        public bool IsLine1DistJudge
        {
            get { return isLine1DistJudge; }
            set { isLine1DistJudge = value; }
        }
        [Category ("线宽1卡控参数"), DisplayName ("最小值")]
        public double Line1DistJudgeMin
        {
            get { return line1DistJudgeMin; }
            set { line1DistJudgeMin = value; }
        }
        [Category ("线宽1卡控参数"), DisplayName ("最大值")]
        public double Line1DistJudgeMax
        {
            get { return line1DistJudgeMax; }
            set { line1DistJudgeMax = value; }
        }
        [Category("线宽2卡控参数"), DisplayName("是否卡控")]
        public bool IsLine2DistJudge
        {
            get { return isLine2DistJudge; }
            set { isLine2DistJudge = value; }
        }
        [Category("线宽2卡控参数"), DisplayName("最小值")]
        public double Line2DistJudgeMin
        {
            get { return line2DistJudgeMin; }
            set { line2DistJudgeMin = value; }
        }
        [Category("线宽2卡控参数"), DisplayName("最大值")]
        public double Line2DistJudgeMax
        {
            get { return line2DistJudgeMax; }
            set { line2DistJudgeMax = value; }
        }
        [Category("线比例卡控参数"), DisplayName("是否卡控")]
        public bool IsLineRatioJudge
        {
            get { return isLineRatioJudge; }
            set { isLineRatioJudge = value; }
        }
        [Category("线比例卡控参数"), DisplayName("最小值")]
        public double LineRatioJudgeMin
        {
            get { return lineRatioJudgeMin; }
            set { lineRatioJudgeMin = value; }
        }
        [Category("线比例卡控参数"), DisplayName("最大值")]
        public double LineRatioJudgeMax
        {
            get { return lineRatioJudgeMax; }
            set { lineRatioJudgeMax = value; }
        }
    }


    public class LineMeasureRegionInspect
    {
        public LineMeasureRegionInspect()
        {

        }
        [Category("测量区域"), DisplayName("测量区域名称1")]
        public string inspectName_First { get; set; } = "";
        [Category("测量区域"), DisplayName("测量区域边缘阈值1")]
        public int threshold1 { get; set; } = 15;
        [Category("测量区域"), DisplayName("测量区域提取边缘方式1")]
        public measure_transition measure_transition_First { get; set; } = measure_transition.所有;
        [Category("测量区域"), DisplayName("测量区域选择边缘方式1")]
        public measure_select measure_select_First { get; set; } = measure_select.所有;

        [Category("测量区域"), DisplayName("测量区域名称2")]
        public string inspectName_Second { get; set; } = "";
        [Category("测量区域"), DisplayName("测量区域边缘阈值2")]
        public int threshold2 { get; set; } = 30;
        [Category("测量区域"), DisplayName("测量区域提取边缘方式2")]
        public measure_transition measure_transition_Second { get; set; } = measure_transition.所有;
        [Category("测量区域"), DisplayName("测量区域选择边缘方式2")]
        public measure_select measure_select_Second { get; set; } = measure_select.所有;
    }
    //量测方法输出参数配置
    public class LineDistMeasureOutputParam:MeasureOutputParam
    {
        public LineDistMeasureOutputParam() { }
        public LineDistMeasureOutputParam(bool isoutput, LineResultDataType type, string outNmae)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
        }
        public LineDistMeasureOutputParam(bool isoutput, LineResultDataType type, string outNmae, double data, JudgeResultType judgeResult)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
            DataValue = data;
            JudgeResult = judgeResult;
        }
        [Category ("线宽测量输出项"), DisplayName ("是否输出")]
        public bool IsOutput { get; set; } = true;
        [Category ("线宽测量输出项"), DisplayName ("输出项类型")]
        public LineResultDataType DataType { get; set; } = LineResultDataType.线比例;
        [Category ("线宽测量输出项"), DisplayName ("输出项名称")]
        public string StrOutName { get; set; } = "线比例";
        [Category("线宽测量输出项"), DisplayName("标准值")]
        public double StandardValue { get; set; } = 0;
        [Browsable (false)]
        public double DataValue = 0;//数据
        [Browsable (false)]
        public JudgeResultType JudgeResult = JudgeResultType.None;
    }
    public class LineDistInspectedInfo : CryInspectedInfo
    {
        public LineDistInspectedInfo(string regionName, string methName, InspectMethType inspectMethType) : base(regionName, methName, inspectMethType)
        {
            ;
        }      
        /// <summary>
        /// 区域颜色
        /// </summary>
        public Color RegionColor;

        public double dLine1Disc = -1;
        public double dLine2Disc = -1;
        public double dLineRatioDisc = -1;
        //public double dMinWorldDist = -1;
        //public double dMaxWorldDist = -1;
        //检测的输出项
        public List<LineDistMeasureOutputParam> list_OutputData = new List<LineDistMeasureOutputParam> ();
        //判断结果
        public JudgeResultType strLine1AnalyResult = JudgeResultType.None;
        public JudgeResultType strLine2AnalyResult = JudgeResultType.None;
        public JudgeResultType strLindRatioAnalyResult = JudgeResultType.None;
        public HObject PreprocessedImage = null;

    }
    //结果的枚举类型
    public enum LineResultDataType
    {
        线1宽,
        线2宽,
        线比例,
    }
}
