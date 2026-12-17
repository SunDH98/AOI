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

    public class Meth_LineToLineDis : CowInspectMethInterface
    {
        public Meth_LineToLineDis(string regionDir, string methName, LogNetD.ILogNet logNet = null)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.线宽检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.线宽检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.线宽检测 + "_" + methName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = regionDir + "\\" + InspectMethType.线宽检测 + "_" + methName;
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
                    logNet.WriteError("方法:" + InspectMethType.线宽检测.ToString() + "_" + methName + "初始化失败");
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

        public LineToLineDisBaseParam baseParam = new LineToLineDisBaseParam();
        public LineToLineDisInspectParam inspectParam = new LineToLineDisInspectParam();
        public LineToLineDisJudgeParam judgeParam = new LineToLineDisJudgeParam();

        public LogNetD.ILogNet logNet;

        public InitStatus initStatus;

        //量测系统参数,从检测台类获取
        [XmlIgnore]
        InspectSystemParam inspectSystemParam = new InspectSystemParam();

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

        LineToLineDisInspectedInfo InspectedInfo;
        #endregion

        #region 接口方法


        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.线宽检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.线宽检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.线宽检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";

                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("方法:" + InspectMethType.线宽检测 + "_" + baseParam.MethName + "更新路径异常");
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

                inspectParam.MeasureOutputParam = new List<LineToLineMeasureOutputParam> {
                    new LineToLineMeasureOutputParam(true, LineToLineResultDataType.上宽, "上宽"),
                    new LineToLineMeasureOutputParam(true, LineToLineResultDataType.下宽, "下宽"),
                    new LineToLineMeasureOutputParam(true, LineToLineResultDataType.中宽, "中宽"),};

                XmlSerializer xsInspect = new XmlSerializer(typeof(LineToLineDisInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(LineToLineDisBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(LineToLineDisJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    //Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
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
            inspectSystemParam = sys;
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
        /// 选择检测的时候的图像通道
        /// </summary>
        /// <param name = "ho_oriImg" ></ param >
        /// < param name="ho_dstImg"></param>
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

            //dispImgRed.Dispose(); dispImgGreen.Dispose(); dispImgBlue.Dispose(); dispImgGray.Dispose();
           
                halconWindowHelper.RgbToGray(ho_oriImg, out dispImgRed, out dispImgGreen, out dispImgBlue, out dispImgGray);

                switch (inspectParam.emImgChanl)
                {
                    case LineToLineDisInspectParam.ImgChanl.原:
                        ho_dstImg = ho_oriImg.Clone();
                        break;
                    case LineToLineDisInspectParam.ImgChanl.灰:
                        ho_dstImg = dispImgGray.Clone();
                        break;
                    case LineToLineDisInspectParam.ImgChanl.红:
                        ho_dstImg = dispImgRed.Clone();
                        break;
                    case LineToLineDisInspectParam.ImgChanl.绿:
                        ho_dstImg = dispImgGreen.Clone();
                        break;
                    case LineToLineDisInspectParam.ImgChanl.蓝:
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
            double dMinDisc = -1;
            double dMaxDisc = -1;
            string sMsg = "";
            HObject ho_dstImg, ho_reduceRegionTh;
           
            HOperatorSet.GenEmptyObj(out ho_UnionContors);
            HOperatorSet.GenEmptyObj(out ho_dstImg);
            HOperatorSet.GenEmptyObj(out ho_reduceRegionTh);
            try
            {
                if (inspectParam.bisOpenInsp)
                {
                    double pixelValue = inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.dCompensation;
                    if (inspectParam.dCompensation == 0)
                    {
                        inspectParam.dCompensation = 1;
                    }
                    for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                    {
                        CryInspectMes mes = inspectResult.CryInspectMes[CryIndex];

                        InspectedInfo = new LineToLineDisInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        InspectedInfo.RegionColor = regionParam.RegionColor;
                        InspectedInfo.InspectMethType = baseParam.MethType;
                        InspectedInfo.MethsName = baseParam.MethName;
                        InspectedInfo.RegionName = regionParam.RegionName;
                        if (inspectParam.bisOpenInspectRegions)
                        {
                            if (inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins.Count > 0)
                            {
                                for (int i = 0; i < inspectParam.lineToLineMeasureRegionInspects.Count; i++)
                                {

                                    CryInspectMesRegioin cryInspectMesRegioin1 = inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins.Find(s => s.RegionName == inspectParam.lineToLineMeasureRegionInspects[i].inspectName_First);
                                    CryInspectMesRegioin cryInspectMesRegioin2 = inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins.Find(s => s.RegionName == inspectParam.lineToLineMeasureRegionInspects[i].inspectName_Second);
                                    if ((cryInspectMesRegioin1.RegionName == "") || (cryInspectMesRegioin2.RegionName == ""))
                                    {
                                        if (logNet != null)
                                        {
                                            logNet.WriteError(InspectAbnormal.线宽检测异常.ToString() + ":" + "当前多区域检测有区域名称不存在" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);

                                        }
                                        double minDisc = 0;
                                        double maxDisc = 0;

                                        InspectedInfo.dMinDisc = minDisc * inspectParam.dCompensation;//结果距离
                                        InspectedInfo.dMaxDisc = maxDisc * inspectParam.dCompensation;//结果距离
                                        InspectedInfo.dMidDisc = (minDisc + maxDisc) / 2 * inspectParam.dCompensation;

                                        InspectedInfo.dMinDisc = Math.Round(InspectedInfo.dMinDisc, inspectParam.nDecimalPlaces);
                                        InspectedInfo.dMaxDisc = Math.Round(InspectedInfo.dMaxDisc, inspectParam.nDecimalPlaces);
                                        InspectedInfo.dMidDisc = Math.Round(InspectedInfo.dMidDisc, inspectParam.nDecimalPlaces);
                                        DataChange(ref InspectedInfo);
                                        JudgeResult(ref InspectedInfo);
                                        foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                        {
                                            LineToLineMeasureOutputParam rectParam = new LineToLineMeasureOutputParam();
                                            rectParam.pixelValue = pixelValue;
                                            rectParam.DataUpperLimit = judgeParam.DistJudgeMax;
                                            rectParam.DataLowerLimt = judgeParam.DistJudgeMin;
                                            switch (itemOutput.DataType)
                                            {
                                                case LineToLineResultDataType.上宽:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dMinDisc;
                                                        rectParam.JudgeResult = InspectedInfo.strMaxAnalyResult;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case LineToLineResultDataType.下宽:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dMaxDisc;
                                                        rectParam.JudgeResult = InspectedInfo.strMinAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case LineToLineResultDataType.中宽:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dMidDisc;
                                                        rectParam.JudgeResult = InspectedInfo.strMidAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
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
                                    ho_dstImg = img.Clone();
                                    #region 预处理
                                    if (inspectParam.isOpenKernal)
                                    {
                                        HOperatorSet.Emphasize(ho_dstImg, out ho_dstImg, inspectParam.kernal, inspectParam.kernal, inspectParam.Factor);
                                    }
                                    ChoiceImgChanl(ho_dstImg, out ho_dstImg);
                                    if (inspectParam.isOpenOverPaint && inspectParam.emImgChanl != LineToLineDisInspectParam.ImgChanl.原)
                                    {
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
                                    //HOperatorSet.WriteImage(ho_dstImg, "bmp", 0, "E:\\大族\\COW\\量测\\0000");
                                    //输入的图片是reduce后的图片
                                    if (ExtractLineToLineDis(ho_dstImg, cryInspectMesRegioin1.AffineRegion, cryInspectMesRegioin2.AffineRegion, inspectParam.lineToLineMeasureRegionInspects[i], regionParam, ref mes, out dMinDisc, out dMaxDisc, out ho_Contours, out sMsg))
                                    {
                                        //double minDisc = dMinDisc * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.MeasureResultScale;
                                        //double maxDisc = dMaxDisc * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.MeasureResultScale;
                                        double minDisc = dMinDisc * inspectSystemParam.CamerePixRatio  * inspectSystemParam.MeasureSystemScale;
                                        double maxDisc = dMaxDisc * inspectSystemParam.CamerePixRatio  * inspectSystemParam.MeasureSystemScale;

                                        InspectedInfo.dMinDisc = minDisc * inspectParam.dCompensation;//结果距离
                                        InspectedInfo.dMaxDisc = maxDisc * inspectParam.dCompensation;//结果距离
                                        InspectedInfo.dMidDisc = (minDisc + maxDisc) / 2 * inspectParam.dCompensation;

                                        InspectedInfo.dMinDisc = Math.Round(InspectedInfo.dMinDisc, inspectParam.nDecimalPlaces);
                                        InspectedInfo.dMaxDisc = Math.Round(InspectedInfo.dMaxDisc, inspectParam.nDecimalPlaces);
                                        InspectedInfo.dMidDisc = Math.Round(InspectedInfo.dMidDisc, inspectParam.nDecimalPlaces);

                                        DataChange(ref InspectedInfo);
                                        JudgeResult(ref InspectedInfo);
                                        foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                        {
                                            LineToLineMeasureOutputParam rectParam = new LineToLineMeasureOutputParam();
                                            rectParam.DataUpperLimit = judgeParam.DistJudgeMax;
                                            rectParam.DataLowerLimt = judgeParam.DistJudgeMin;
                                            switch (itemOutput.DataType)
                                            {
                                                case LineToLineResultDataType.上宽:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dMinDisc;
                                                        rectParam.JudgeResult = InspectedInfo.strMaxAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case LineToLineResultDataType.下宽:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dMaxDisc;
                                                        rectParam.JudgeResult = InspectedInfo.strMinAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case LineToLineResultDataType.中宽:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dMidDisc;
                                                        rectParam.JudgeResult = InspectedInfo.strMidAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                default:
                                                    break;
                                            }
                                        }
                                        inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                                    }
                                    else
                                    {
                                        double minDisc = 0;
                                        double maxDisc = 0;

                                        InspectedInfo.dMinDisc = minDisc * inspectParam.dCompensation;//结果距离
                                        InspectedInfo.dMaxDisc = maxDisc * inspectParam.dCompensation;//结果距离
                                        InspectedInfo.dMidDisc = (minDisc + maxDisc) / 2 * inspectParam.dCompensation;

                                        InspectedInfo.dMinDisc = Math.Round(InspectedInfo.dMinDisc, inspectParam.nDecimalPlaces);
                                        InspectedInfo.dMaxDisc = Math.Round(InspectedInfo.dMaxDisc, inspectParam.nDecimalPlaces);
                                        InspectedInfo.dMidDisc = Math.Round(InspectedInfo.dMidDisc, inspectParam.nDecimalPlaces);

                                        DataChange(ref InspectedInfo);
                                        JudgeResult(ref InspectedInfo);
                                        foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                        {
                                            LineToLineMeasureOutputParam rectParam = new LineToLineMeasureOutputParam();
                                            rectParam.pixelValue = pixelValue;
                                            rectParam.DataUpperLimit = judgeParam.DistJudgeMax;
                                            rectParam.DataLowerLimt = judgeParam.DistJudgeMin;
                                            switch (itemOutput.DataType)
                                            {
                                                case LineToLineResultDataType.上宽:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dMinDisc;
                                                        rectParam.JudgeResult = InspectedInfo.strMaxAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case LineToLineResultDataType.下宽:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dMaxDisc;
                                                        rectParam.JudgeResult = InspectedInfo.strMinAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case LineToLineResultDataType.中宽:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dMidDisc;
                                                        rectParam.JudgeResult = InspectedInfo.strMidAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                default:
                                                    break;
                                            }
                                        }
                                        inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                
                                    }
                                    //检测晶粒信息
                                    inspectResult.CryInspectMes[CryIndex] = mes;

                                }
                            }
                        }
                        else
                        {
                            //要使用映射后的区域进行检测                       

                            HObject measureRegion = mes.AffineRegion;
                            HTuple row, col, phi, Len1, Len2;
                            HOperatorSet.SmallestRectangle2(measureRegion, out row, out col, out phi, out Len1, out Len2);

                            #region 预处理
                            ho_dstImg = img.Clone();
                            if (inspectParam.isOpenKernal)
                            {
                                HOperatorSet.Emphasize(ho_dstImg, out ho_dstImg, inspectParam.kernal, inspectParam.kernal, inspectParam.Factor);
                            }
                            ChoiceImgChanl(ho_dstImg, out ho_dstImg);
                            
                            if (inspectParam.isOpenOverPaint && inspectParam.emImgChanl != LineToLineDisInspectParam.ImgChanl.原)
                            {
                                HOperatorSet.Threshold(ho_dstImg, out ho_reduceRegionTh, inspectParam.ExtractThMin, inspectParam.ExtractThMax);
                                HOperatorSet.OverpaintRegion(ho_dstImg, ho_reduceRegionTh, inspectParam.OverPaintTh, "fill");
                            }
                            if (runMode == RunMode.预处理图像显示)
                            {
                                InspectedInfo.PreprocessedImage = ho_dstImg.Clone();
                                inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                                return;
                            }
                            HOperatorSet.ReduceDomain(ho_dstImg, inspectResult.CryInspectMes[CryIndex].CryImg, out ho_dstImg);
                           
                            #endregion
  

                                //输入的图片是reduce后的图片
                            if (LineToLineDis(ho_dstImg, regionParam, ref mes, out dMinDisc, out dMaxDisc, out ho_Contours, out sMsg))
                            {
                                //double minDisc = dMinDisc * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.MeasureResultScale;
                                //double maxDisc = dMaxDisc * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.MeasureResultScale;
                                double minDisc = dMinDisc * inspectSystemParam.CamerePixRatio  * inspectSystemParam.MeasureSystemScale;
                                double maxDisc = dMaxDisc * inspectSystemParam.CamerePixRatio  * inspectSystemParam.MeasureSystemScale;

                                InspectedInfo.dMinDisc = minDisc * inspectParam.dCompensation;//结果距离
                                InspectedInfo.dMaxDisc = maxDisc * inspectParam.dCompensation;//结果距离
                                InspectedInfo.dMidDisc = (minDisc + maxDisc) / 2 * inspectParam.dCompensation;

                                InspectedInfo.dMinDisc = Math.Round(InspectedInfo.dMinDisc, inspectParam.nDecimalPlaces);
                                InspectedInfo.dMaxDisc = Math.Round(InspectedInfo.dMaxDisc, inspectParam.nDecimalPlaces);
                                InspectedInfo.dMidDisc = Math.Round(InspectedInfo.dMidDisc, inspectParam.nDecimalPlaces);
                                DataChange(ref InspectedInfo);
                                JudgeResult(ref InspectedInfo);
                                foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                {
                                    LineToLineMeasureOutputParam rectParam = new LineToLineMeasureOutputParam();
                                    rectParam.DataUpperLimit = judgeParam.DistJudgeMax;
                                    rectParam.DataLowerLimt = judgeParam.DistJudgeMin;
                                    switch (itemOutput.DataType)
                                    {
                                        case LineToLineResultDataType.上宽:
                                            if (itemOutput.IsOutput == true)
                                            {
                                                rectParam.DataType = itemOutput.DataType;
                                                rectParam.StrOutName = itemOutput.StrOutName;
                                                rectParam.DataValue = InspectedInfo.dMinDisc;
                                                rectParam.JudgeResult = InspectedInfo.strMaxAnalyResult;
                                                rectParam.IsOutput = itemOutput.IsOutput;
                                                rectParam.StandardValue = itemOutput.StandardValue;
                                                InspectedInfo.list_OutputData.Add(rectParam);
                                            }
                                            break;
                                        case LineToLineResultDataType.下宽:
                                            if (itemOutput.IsOutput == true)
                                            {
                                                rectParam.DataType = itemOutput.DataType;
                                                rectParam.StrOutName = itemOutput.StrOutName;
                                                rectParam.DataValue = InspectedInfo.dMaxDisc;
                                                rectParam.JudgeResult = InspectedInfo.strMinAnalyResult;
                                                rectParam.IsOutput = itemOutput.IsOutput;
                                                rectParam.StandardValue = itemOutput.StandardValue;
                                                InspectedInfo.list_OutputData.Add(rectParam);
                                            }
                                            break;
                                        case LineToLineResultDataType.中宽:
                                            if (itemOutput.IsOutput == true)
                                            {
                                                rectParam.DataType = itemOutput.DataType;
                                                rectParam.StrOutName = itemOutput.StrOutName;
                                                rectParam.DataValue = InspectedInfo.dMidDisc;
                                                rectParam.JudgeResult = InspectedInfo.strMidAnalyResult;
                                                rectParam.IsOutput = itemOutput.IsOutput;
                                                rectParam.StandardValue = itemOutput.StandardValue;
                                                InspectedInfo.list_OutputData.Add(rectParam);
                                            }
                                            break;
                                        default:
                                            break;
                                    }
                                }
                                inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                            }
                            else
                            {
                                double minDisc = 0;
                                double maxDisc = 0;

                                InspectedInfo.dMinDisc = minDisc * inspectParam.dCompensation;//结果距离
                                InspectedInfo.dMaxDisc = maxDisc * inspectParam.dCompensation;//结果距离
                                InspectedInfo.dMidDisc = (minDisc + maxDisc) / 2 * inspectParam.dCompensation;

                                InspectedInfo.dMinDisc = Math.Round(InspectedInfo.dMinDisc, inspectParam.nDecimalPlaces);
                                InspectedInfo.dMaxDisc = Math.Round(InspectedInfo.dMaxDisc, inspectParam.nDecimalPlaces);
                                InspectedInfo.dMidDisc = Math.Round(InspectedInfo.dMidDisc, inspectParam.nDecimalPlaces);
                                DataChange(ref InspectedInfo);
                                JudgeResult(ref InspectedInfo);
                                foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                {
                                    LineToLineMeasureOutputParam rectParam = new LineToLineMeasureOutputParam();
                                    rectParam.DataUpperLimit = judgeParam.DistJudgeMax;
                                    rectParam.DataLowerLimt = judgeParam.DistJudgeMin;
                                    switch (itemOutput.DataType)
                                    {
                                        case LineToLineResultDataType.上宽:
                                            if (itemOutput.IsOutput == true)
                                            {
                                                rectParam.DataType = itemOutput.DataType;
                                                rectParam.StrOutName = itemOutput.StrOutName;
                                                rectParam.DataValue = InspectedInfo.dMinDisc;
                                                rectParam.JudgeResult = InspectedInfo.strMaxAnalyResult;
                                                rectParam.IsOutput = itemOutput.IsOutput;
                                                rectParam.StandardValue = itemOutput.StandardValue;
                                                InspectedInfo.list_OutputData.Add(rectParam);
                                            }
                                            break;
                                        case LineToLineResultDataType.下宽:
                                            if (itemOutput.IsOutput == true)
                                            {
                                                rectParam.DataType = itemOutput.DataType;
                                                rectParam.StrOutName = itemOutput.StrOutName;
                                                rectParam.DataValue = InspectedInfo.dMaxDisc;
                                                rectParam.JudgeResult = InspectedInfo.strMinAnalyResult;
                                                rectParam.IsOutput = itemOutput.IsOutput;
                                                rectParam.StandardValue = itemOutput.StandardValue;
                                                InspectedInfo.list_OutputData.Add(rectParam);
                                            }
                                            break;
                                        case LineToLineResultDataType.中宽:
                                            if (itemOutput.IsOutput == true)
                                            {
                                                rectParam.DataType = itemOutput.DataType;
                                                rectParam.StrOutName = itemOutput.StrOutName;
                                                rectParam.DataValue = InspectedInfo.dMidDisc;
                                                rectParam.JudgeResult = InspectedInfo.strMidAnalyResult;
                                                rectParam.IsOutput = itemOutput.IsOutput;
                                                rectParam.StandardValue = itemOutput.StandardValue;
                                                InspectedInfo.list_OutputData.Add(rectParam);
                                            }
                                            break;
                                        default:
                                            break;
                                    }
                                }
                                inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息

                            }
                            //检测晶粒信息
                            inspectResult.CryInspectMes[CryIndex] = mes;
                        }

                    }
                }

                ho_UnionContors.Dispose();
                ho_dstImg.Dispose();
                ho_reduceRegionTh.Dispose();

            }
            catch (Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError(InspectAbnormal.线宽检测异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                    logNet.WriteException(ex);
                }
                ho_UnionContors.Dispose();
                ho_dstImg.Dispose();
                ho_reduceRegionTh.Dispose();
            }
        }

        private bool ExtractSegment(HObject ho_Image, HObject ho_Region, LineToLineMeasureRegionInspect lineToLineMeasureRegionInspect, int INDEX, RegionParam regionParam, out HObject ho_Contours, out HTuple hv_lineParameter, out string sMsg)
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
            hv_colEnd = hv_col + hv_Len1 * hv_cos;

            string strTran = "all";
            string strSelect = "all";

            try
            {
                if (INDEX == 1)
                {
                    HOperatorSet.CreateMetrologyModel(out hv_metrologyHandle);
                    //HOperatorSet.AddMetrologyObjectLineMeasure(hv_metrologyHandle, hv_rowBegin, hv_colBegin, hv_rowEnd, hv_colEnd, hv_Len1, hv_Len2, hv_sigama, hv_threshold, new HTuple(),new HTuple(), out hv_index);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_metrologyHandle, hv_rowBegin, hv_colBegin, hv_rowEnd, hv_colEnd, hv_Len2, hv_Len2 / 2, hv_sigama, hv_threshold, new HTuple(), new HTuple(), out hv_index);
                    switch (lineToLineMeasureRegionInspect.measure_transition_First)
                    {
                        case measure_transition.所有:
                            strTran = TypeMeasureTransition.all.ToString();
                            break;
                        case measure_transition.亮到暗:
                            strTran = TypeMeasureTransition.negative.ToString();
                            break;
                        case measure_transition.暗到亮:
                            strTran = TypeMeasureTransition.positive.ToString();
                            break;
                        default:
                            strTran = TypeMeasureTransition.uniform.ToString();
                            break;
                    }
                    switch (lineToLineMeasureRegionInspect.measure_select_First)
                    {
                        case measure_select.所有:
                            strSelect = TypeMeasureSelect.all.ToString();
                            break;
                        case measure_select.第一个:
                            strSelect = TypeMeasureSelect.first.ToString();
                            break;
                        case measure_select.最后一个:
                            strSelect = TypeMeasureSelect.last.ToString();
                            break;
                        default:
                            strSelect = TypeMeasureSelect.all.ToString();
                            break;
                    }
                    //switch (lineToLineMeasureRegionInspect.measure_transition_First)
                    //{
                    //    case measure_transition.亮到暗:
                    //        HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", "negative");
                    //        break;
                    //    case measure_transition.暗到亮:
                    //        HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", "positive");
                    //        break;

                    //    default:
                    //        HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", "all");
                    //        break;
                    //}
                    HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", strTran);
                    HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_select", strSelect);


                    HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_threshold", lineToLineMeasureRegionInspect.threshold1);

                    HOperatorSet.ApplyMetrologyModel(ho_Image, hv_metrologyHandle);
                    HOperatorSet.GetMetrologyObjectResult(hv_metrologyHandle, "all", "all", "result_type", "all_param", out hv_lineParameter);
                    HOperatorSet.GetMetrologyObjectResultContour(out ho_Contours, hv_metrologyHandle, "all", "all", 1);
                }
                else
                {
                    HOperatorSet.CreateMetrologyModel(out hv_metrologyHandle);
                    //HOperatorSet.AddMetrologyObjectLineMeasure(hv_metrologyHandle, hv_rowBegin, hv_colBegin, hv_rowEnd, hv_colEnd, hv_Len1, hv_Len2, hv_sigama, hv_threshold, new HTuple(),new HTuple(), out hv_index);
                    HOperatorSet.AddMetrologyObjectLineMeasure(hv_metrologyHandle, hv_rowBegin, hv_colBegin, hv_rowEnd, hv_colEnd, hv_Len2, hv_Len2 / 2, hv_sigama, hv_threshold, new HTuple(), new HTuple(), out hv_index);

                    switch (lineToLineMeasureRegionInspect.measure_transition_Second)
                    {
                        case measure_transition.所有:
                            strTran = TypeMeasureTransition.all.ToString();
                            break;
                        case measure_transition.亮到暗:
                            strTran = TypeMeasureTransition.negative.ToString();
                            break;
                        case measure_transition.暗到亮:
                            strTran = TypeMeasureTransition.positive.ToString();
                            break;
                        default:
                            strTran = TypeMeasureTransition.uniform.ToString();
                            break;
                    }
                    switch (lineToLineMeasureRegionInspect.measure_select_Second)
                    {
                        case measure_select.所有:
                            strSelect = TypeMeasureSelect.all.ToString();
                            break;
                        case measure_select.第一个:
                            strSelect = TypeMeasureSelect.first.ToString();
                            break;
                        case measure_select.最后一个:
                            strSelect = TypeMeasureSelect.last.ToString();
                            break;
                        default:
                            strSelect = TypeMeasureSelect.all.ToString();
                            break;
                    }
                    //switch (lineToLineMeasureRegionInspect.measure_transition_Second)
                    //{
                    //    case measure_transition.亮到暗:
                    //        HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", "negative");
                    //        break;
                    //    case measure_transition.暗到亮:
                    //        HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", "positive");
                    //        break;

                    //    default:
                    //        HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", "all");
                    //        break;
                    //}
                    HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_transition", strTran);
                    HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_select", strSelect);


                    HOperatorSet.SetMetrologyObjectParam(hv_metrologyHandle, "all", "measure_threshold", lineToLineMeasureRegionInspect.threshold2);

                    HOperatorSet.ApplyMetrologyModel(ho_Image, hv_metrologyHandle);
                    HOperatorSet.GetMetrologyObjectResult(hv_metrologyHandle, "all", "all", "result_type", "all_param", out hv_lineParameter);
                    HOperatorSet.GetMetrologyObjectResultContour(out ho_Contours, hv_metrologyHandle, "all", "all", 1);

                    HOperatorSet.ClearMetrologyModel(hv_metrologyHandle);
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
            return true;
        }

        private bool ExtractLineToLineDis(HObject ho_Image, HObject ho_Region1, HObject ho_Region2, LineToLineMeasureRegionInspect lineToLineMeasureRegionInspect, RegionParam regionParam, ref CryInspectMes inspectCryMes, out double dMinDisc, out double dMaxDisc, out HObject ho_Contours, out string sMsg)
        {
            sMsg = "";
            string sMsg1 = "";
            string sMsg2 = "";
            dMinDisc = -1;
            dMaxDisc = -1;

            bool ExtractLine1 = false, ExtractLine2 = false;
            HObject ho_Contours1, ho_Contours2;


            HTuple hv_lineParameter1, hv_lineParameter2;
            HTuple hv_DistanceMin, hv_DistanceMax;

            HOperatorSet.GenEmptyObj(out ho_Contours);

            try
            {
                DefectRegion processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.线宽检测);
                //显示提取边缘信息
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("第一区域", PreRegionName.查找区域, ho_Region1.Clone()));
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("第二区域", PreRegionName.查找区域, ho_Region2.Clone()));

                //hv_lineParameter[ 'row_begin' , 'column_begin' , 'row_end' , 'column_end' ] 
                if (ExtractSegment(ho_Image, ho_Region1, lineToLineMeasureRegionInspect, 1, regionParam, out ho_Contours1, out hv_lineParameter1, out sMsg1))
                {
                    ExtractLine1 = true;
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("第一区边缘", PreRegionName.中间过程区域, ho_Contours1.Clone()));
                }
                if (ExtractSegment(ho_Image, ho_Region2, lineToLineMeasureRegionInspect, 2, regionParam, out ho_Contours2, out hv_lineParameter2, out sMsg2))
                {
                    ExtractLine2 = true;
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("第二区边缘", PreRegionName.中间过程区域, ho_Contours2.Clone()));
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
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域", PreRegionName.结果区域, ho_Contours.Clone()));
                    //HOperatorSet.WriteImage(ho_Contours,"bmp",0, "C:\\Users\\xujh131042\\Desktop\\info\\1");
                }
                else if (ExtractLine1)
                {
                    //processRegion.defectRegionInfos.Add(new DefectRegionInfo("边缘提取", PreRegionName.中间过程区域, ho_Contours1.Clone()));
                    //显示合并排序后的边缘信息
                    //processRegion.defectRegionInfos.Add(new DefectRegionInfo("Edges合并排序", PreRegionName.中间过程区域, ho_Contours1.Clone()));
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域", PreRegionName.结果区域, ho_Contours1.Clone()));
                    ho_Contours = ho_Contours1.Clone();
                    sMsg = "线宽量测未得到完整的检测结果，或需调整检测参数";
                }
                else if (ExtractLine2)
                {
                    //processRegion.defectRegionInfos.Add(new DefectRegionInfo("边缘提取", PreRegionName.中间过程区域, ho_Contours2.Clone()));
                    //显示合并排序后的边缘信息
                    //processRegion.defectRegionInfos.Add(new DefectRegionInfo("Edges合并排序", PreRegionName.中间过程区域, ho_Contours2.Clone()));
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域", PreRegionName.结果区域, ho_Contours2.Clone()));

                    ho_Contours = ho_Contours2.Clone();
                    sMsg = "线宽量测未得到完整的检测结果，或需调整检测参数";
                }

                //添加到结果中
                inspectCryMes.list_CryDefectRegion.Add(processRegion);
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
        private bool LineToLineDis(HObject ho_ImageReduced, RegionParam regionParam, ref CryInspectMes inspectCryMes, out double dMinDisc, out double dMaxDisc, out HObject ho_Contours, out string sMsg)
        {
            sMsg = "";

            HObject ho_Edges = null, ho_ContoursSplit = null;
            HObject ho_SelectedContours = null, ho_UnionContours = null;
            HObject ho_SelectObjFirst = null, ho_SelectObjSecond = null;
            HObject ho_SortedContours = null;
            HObject ho_Line1 = null, ho_Line2 = null;

            HTuple hv_ContoursNum = new HTuple();
            HTuple hv_RowBegin1 = new HTuple(), hv_ColBegin1 = new HTuple();
            HTuple hv_RowEnd1 = new HTuple(), hv_ColEnd1 = new HTuple();
            HTuple hv_Nr1 = new HTuple(), hv_Nc1 = new HTuple(), hv_Dist1 = new HTuple();
            HTuple hv_Nr2 = new HTuple(), hv_Nc2 = new HTuple(), hv_Dist2 = new HTuple();
            HTuple hv_RowBegin2 = new HTuple(), hv_ColBegin2 = new HTuple();
            HTuple hv_RowEnd2 = new HTuple(), hv_ColEnd2 = new HTuple();
            HTuple hv_DistanceMin = new HTuple(), hv_DistanceMax = new HTuple();

            HOperatorSet.GenEmptyObj(out ho_Edges);
            HOperatorSet.GenEmptyObj(out ho_ContoursSplit);
            HOperatorSet.GenEmptyObj(out ho_SelectedContours);
            HOperatorSet.GenEmptyObj(out ho_UnionContours);
            HOperatorSet.GenEmptyObj(out ho_SortedContours);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out ho_SelectObjFirst);
            HOperatorSet.GenEmptyObj(out ho_SelectObjSecond);
            HOperatorSet.GenEmptyObj(out ho_Line1);
            HOperatorSet.GenEmptyObj(out ho_Line2);
            try
            {
                DefectRegion processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.线宽检测);

                HTuple hwindows;
                //HOperatorSet.OpenWindow (0, 0, 1024, 1024, 0, "visible", "测试", out hwindows);
                HOperatorSet.EdgesSubPix(ho_ImageReduced, out ho_Edges, "canny", inspectParam.Sigma, inspectParam.LowThreshold, inspectParam.HighThreshold);
                //HOperatorSet.DispImage (ho_ImageReduced, hwindows);
                //HOperatorSet.DispObj (ho_Edges, hwindows);

                ho_ContoursSplit.Dispose();
                HOperatorSet.SegmentContoursXld(ho_Edges, out ho_ContoursSplit, "lines", 5, 4, 2);
                HOperatorSet.SelectContoursXld(ho_ContoursSplit, out ho_SelectedContours, "contour_length", inspectParam.MinLineLen, 9999, -0.5, 0.5);

                HOperatorSet.UnionCollinearContoursXld(ho_SelectedContours, out ho_UnionContours, inspectParam.MaxDistAbs, 1, 2, 0.1, "attr_keep");
                HOperatorSet.SortContoursXld(ho_UnionContours, out ho_SortedContours, "upper_left", "true", inspectParam.SortEdgesMode.ToString());

                //显示提取边缘信息
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("查找区域", PreRegionName.查找区域, inspectCryMes.AffineRegion.Clone()));
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("边缘提取", PreRegionName.中间过程区域, ho_Edges.Clone()));
                //显示合并排序后的边缘信息
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("Edges合并排序", PreRegionName.中间过程区域, ho_SortedContours.Clone()));


                HOperatorSet.CountObj(ho_SortedContours, out hv_ContoursNum);
                if (hv_ContoursNum >= inspectParam.SecondEdgesIndex &&((hv_ContoursNum - inspectParam.FirstEdgesIndex+1) > 0))
                {
                    if(inspectParam.emChoseEdgestMode == LineToLineDisInspectParam.EdgeschosetMode.从小到大 )
                    {
                        HOperatorSet.SelectObj(ho_SortedContours, out ho_SelectObjFirst, inspectParam.FirstEdgesIndex);
                        HOperatorSet.SelectObj(ho_SortedContours, out ho_SelectObjSecond, inspectParam.SecondEdgesIndex);
                    }
                    else
                    {
                        HOperatorSet.SelectObj(ho_SortedContours, out ho_SelectObjFirst, hv_ContoursNum - inspectParam.FirstEdgesIndex+1);
                        HOperatorSet.SelectObj(ho_SortedContours, out ho_SelectObjSecond, hv_ContoursNum - inspectParam.SecondEdgesIndex+1);
                    }
                    

                    //显示合并排序后的边缘信息
                    //processRegion.list_RegionInfo.Add (new MeasureProcessResultRegionInfo ("Edges_1", ho_SelectObjFirst.Clone()));
                    //显示合并排序后的边缘信息
                    //processRegion.list_RegionInfo.Add (new MeasureProcessResultRegionInfo ("Edges_2", ho_SelectObjSecond.Clone()));

                    HOperatorSet.FitLineContourXld(ho_SelectObjFirst, "tukey", -1, 0, 5, 2, out hv_RowBegin1, out hv_ColBegin1,
                        out hv_RowEnd1, out hv_ColEnd1, out hv_Nr1, out hv_Nc1, out hv_Dist1);
                    HOperatorSet.FitLineContourXld(ho_SelectObjSecond, "tukey", -1, 0, 5, 2, out hv_RowBegin2, out hv_ColBegin2,
                        out hv_RowEnd2, out hv_ColEnd2, out hv_Nr2, out hv_Nc2, out hv_Dist2);
                    ho_Line1.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_Line1, hv_RowBegin1.TupleConcat(hv_RowEnd1), hv_ColBegin1.TupleConcat(hv_ColEnd1));
                    HOperatorSet.GenContourPolygonXld(out ho_Line2, hv_RowBegin2.TupleConcat(hv_RowEnd2), hv_ColBegin2.TupleConcat(hv_ColEnd2));
                    //HOperatorSet.Union2(ho_SelectObjFirst, ho_SelectObjSecond, out  ho_Contours);
                    ho_Contours = ho_Line1.ConcatObj(ho_Line2.Clone()).Clone();

                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域", PreRegionName.结果区域, ho_Contours.Clone()));


                    HOperatorSet.DistancePl(hv_RowBegin1, hv_ColBegin1, hv_RowBegin2, hv_ColBegin2, hv_RowEnd2, hv_ColEnd2, out hv_DistanceMin);
                    HOperatorSet.DistancePl(hv_RowEnd1, hv_ColEnd1, hv_RowBegin2, hv_ColBegin2, hv_RowEnd2, hv_ColEnd2, out hv_DistanceMax);
                    HTuple temp = 0;
                    if (hv_DistanceMin > hv_DistanceMax)
                    {
                        temp = hv_DistanceMin.Clone();
                        hv_DistanceMin = hv_DistanceMax.Clone();
                        hv_DistanceMax = temp.Clone();
                    }
                    //HOperatorSet.DistanceSs (hv_RowBegin1, hv_ColBegin1,
                    //     hv_RowEnd1, hv_ColEnd1, hv_RowBegin2, hv_ColBegin2,
                    //     hv_RowEnd2, hv_ColEnd2, out hv_DistanceMin, out hv_DistanceMax);
                    dMinDisc = hv_DistanceMin.D;
                    dMaxDisc = hv_DistanceMax.D;

                }
                else
                {
                    dMinDisc = -1;
                    dMaxDisc = -1;
                    sMsg = "线宽量测未得到完整的检测结果，或需调整检测参数";
                    ho_Edges.Dispose();
                    ho_ContoursSplit.Dispose();
                    ho_SelectedContours.Dispose();
                    ho_UnionContours.Dispose();

                    ho_SortedContours.Dispose();
                    ho_SelectObjFirst.Dispose();
                    ho_SelectObjSecond.Dispose();

                    ho_Line1.Dispose();
                    ho_Line2.Dispose();

                    //添加到显示结果中
                    inspectCryMes.list_CryDefectRegion.Add(processRegion);
                    return false;
                }

                ho_Edges.Dispose();
                ho_ContoursSplit.Dispose();
                ho_SelectedContours.Dispose();
                ho_UnionContours.Dispose();

                ho_SortedContours.Dispose();
                ho_SelectObjFirst.Dispose();
                ho_SelectObjSecond.Dispose();

                ho_Line1.Dispose();
                ho_Line2.Dispose();

                //添加到结果中
                inspectCryMes.list_CryDefectRegion.Add(processRegion);
                return true;

            }
            catch (Exception ex)
            {
                dMinDisc = -1;
                dMaxDisc = -1;
                ho_Edges.Dispose();
                ho_ContoursSplit.Dispose();
                ho_SelectedContours.Dispose();
                ho_UnionContours.Dispose();
                ho_SortedContours.Dispose();
                sMsg = ex.ToString();
                return false;

            }
        }

        private bool LineToLineDis(HObject ho_ImageReduced, out double dMinDisc, out double dMaxDisc, out HObject ho_Contours, out string sMsg)
        {
            sMsg = "";

            HObject ho_Edges = null, ho_ContoursSplit = null;
            HObject ho_SelectedContours = null, ho_UnionContours = null;
            HObject ho_SelectObjFirst = null, ho_SelectObjSecond = null;
            HObject ho_SortedContours = null;

            HTuple hv_ContoursNum = new HTuple();
            HTuple hv_RowBegin1 = new HTuple(), hv_ColBegin1 = new HTuple();
            HTuple hv_RowEnd1 = new HTuple(), hv_ColEnd1 = new HTuple();
            HTuple hv_Nr1 = new HTuple(), hv_Nc1 = new HTuple(), hv_Dist1 = new HTuple();
            HTuple hv_Nr2 = new HTuple(), hv_Nc2 = new HTuple(), hv_Dist2 = new HTuple();
            HTuple hv_RowBegin2 = new HTuple(), hv_ColBegin2 = new HTuple();
            HTuple hv_RowEnd2 = new HTuple(), hv_ColEnd2 = new HTuple();
            HTuple hv_DistanceMin = new HTuple(), hv_DistanceMax = new HTuple();

            HOperatorSet.GenEmptyObj(out ho_Edges);
            HOperatorSet.GenEmptyObj(out ho_ContoursSplit);
            HOperatorSet.GenEmptyObj(out ho_SelectedContours);
            HOperatorSet.GenEmptyObj(out ho_UnionContours);
            HOperatorSet.GenEmptyObj(out ho_SortedContours);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out ho_SelectObjFirst);
            HOperatorSet.GenEmptyObj(out ho_SelectObjSecond);
            try
            {
                HOperatorSet.EdgesSubPix(ho_ImageReduced, out ho_Edges, "canny", 1, inspectParam.LowThreshold, inspectParam.HighThreshold);


                ho_ContoursSplit.Dispose();
                HOperatorSet.SegmentContoursXld(ho_Edges, out ho_ContoursSplit, "lines", 5, 4, 2);
                HOperatorSet.SelectContoursXld(ho_ContoursSplit, out ho_SelectedContours, "contour_length", inspectParam.MinLineLen, 9999, -0.5, 0.5);
                HOperatorSet.UnionCollinearContoursXld(ho_SelectedContours, out ho_UnionContours, inspectParam.MaxDistAbs, 1, 2, 0.1, "attr_keep");
                HOperatorSet.SortContoursXld(ho_UnionContours, out ho_SortedContours, "upper_left", "true", "row");
                HOperatorSet.CountObj(ho_SortedContours, out hv_ContoursNum);
                if (hv_ContoursNum == 2)
                {
                    HOperatorSet.SelectObj(ho_SortedContours, out ho_SelectObjFirst, 1);
                    HOperatorSet.SelectObj(ho_SortedContours, out ho_SelectObjSecond, 2);
                    HOperatorSet.FitLineContourXld(ho_SelectObjFirst, "tukey", -1, 0, 5, 2, out hv_RowBegin1, out hv_ColBegin1,
                        out hv_RowEnd1, out hv_ColEnd1, out hv_Nr1, out hv_Nc1, out hv_Dist1);
                    HOperatorSet.FitLineContourXld(ho_SelectObjSecond, "tukey", -1, 0, 5, 2, out hv_RowBegin2, out hv_ColBegin2,
                        out hv_RowEnd2, out hv_ColEnd2, out hv_Nr2, out hv_Nc2, out hv_Dist2);

                    //HOperatorSet.Union2(ho_SelectObjFirst, ho_SelectObjSecond, out  ho_Contours);
                    ho_Contours = ho_SortedContours.Clone();
                    HOperatorSet.DistanceSs(hv_RowBegin1, hv_ColBegin1,
                         hv_RowEnd1, hv_ColEnd1, hv_RowBegin2, hv_ColBegin2,
                         hv_RowEnd2, hv_ColEnd2, out hv_DistanceMin, out hv_DistanceMax);
                    dMinDisc = hv_DistanceMin.D;
                    dMaxDisc = hv_DistanceMax.D;


                }
                else
                {
                    dMinDisc = -1;
                    dMaxDisc = -1;
                    sMsg = "线宽量测未得到完整的检测结果，或需调整检测参数";
                    ho_Edges.Dispose();
                    ho_ContoursSplit.Dispose();
                    ho_SelectedContours.Dispose();
                    ho_UnionContours.Dispose();
                    ho_SortedContours.Dispose();
                    ho_SelectObjFirst.Dispose();
                    ho_SelectObjSecond.Dispose();
                    return false;
                }

                ho_Edges.Dispose();
                ho_ContoursSplit.Dispose();
                ho_SelectedContours.Dispose();
                ho_UnionContours.Dispose();
                ho_SortedContours.Dispose();
                ho_SelectObjFirst.Dispose();
                ho_SelectObjSecond.Dispose();
                return true;

            }
            catch (Exception ex)
            {
                dMinDisc = -1;
                dMaxDisc = -1;
                ho_Edges.Dispose();
                ho_ContoursSplit.Dispose();
                ho_SelectedContours.Dispose();
                ho_UnionContours.Dispose();
                ho_SortedContours.Dispose();
                sMsg = ex.ToString();
                return false;

            }


        }
       private void DataChange(ref LineToLineDisInspectedInfo InspectedInfo)
        {
            if (InspectedInfo.dMinDisc < 0)
                InspectedInfo.dMinDisc = 0;

            if (InspectedInfo.dMaxDisc < 0)
                InspectedInfo.dMaxDisc = 0;

            if (InspectedInfo.dMidDisc < 0)
                InspectedInfo.dMidDisc = 0;
        }
        private bool JudgeResult(ref LineToLineDisInspectedInfo InspectedInfo)
        {
            //长卡控
            if (judgeParam.isDistJudge == true)
            {
                if (InspectedInfo.dMinDisc >= judgeParam.distJudgeMin && InspectedInfo.dMinDisc <= judgeParam.distJudgeMax)
                {
                    InspectedInfo.strMinAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strMinAnalyResult = JudgeResultType.NG;
                }
                if (InspectedInfo.dMaxDisc >= judgeParam.distJudgeMin && InspectedInfo.dMaxDisc <= judgeParam.distJudgeMax)
                {
                    InspectedInfo.strMaxAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strMaxAnalyResult = JudgeResultType.NG;
                }
                if (InspectedInfo.dMidDisc >= judgeParam.distJudgeMin && InspectedInfo.dMidDisc <= judgeParam.distJudgeMax)
                {
                    InspectedInfo.strMidAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strMidAnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.strMinAnalyResult = JudgeResultType.None;
                InspectedInfo.strMaxAnalyResult = JudgeResultType.None;
                InspectedInfo.strMidAnalyResult = JudgeResultType.None;
            }

            return true;
        }
    }

    public class LineToLineDisBaseParam : BaseParam
    {

    }

    public class LineToLineDisInspectParam : InspectParam
    {
        //边缘排序方式
        public enum EdgesSortMode
        {
            row,
            column,
        }
        public enum EdgeschosetMode
        {
            从小到大,
            从大到小,
        }
        public enum ImgChanl
        {
            原,
            灰,
            红,
            绿,
            蓝,
        }
        public int FuctionMode = 0;

        public double Min = 0;

        public double Max = 255;

        public double StandardLineLength = 100;

        private  bool isOpenInsp = true;
        public bool isOpenInspectRegions = false;
        public double LowThreshold = 20;
        public double HighThreshold = 60;
        public double Sigma = 1.5;
        public double MinLineLen = 37;
        public double MaxDistAbs = 12;
        public int FirstEdgesIndex = 1;
        public int SecondEdgesIndex = 2;
        public EdgesSortMode SortEdgesMode = EdgesSortMode.row;
        private EdgeschosetMode ChoseEdgestMode = EdgeschosetMode.从小到大;
        private ImgChanl imgChanl = ImgChanl.灰;
        private  double Compensation = 1.0;
        private int DecimalPlaces = 3;

        private bool bisOpenKernal = false;
        private int nkernal = 11;
        private double dFactor = 3;

        private bool bisOpenOverPaint = false;
        private int nExtractThMin = 20;
        private int nExtractThMax = 255;
        private int nOverPaintTh = 0;

        [CategoryAttribute("公共参数信息"), DisplayName("是否开启检测")]
        public bool bisOpenInsp
        {
            get { return isOpenInsp; }
            set { isOpenInsp = value; }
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
     

        [Category("公共增强滤波参数信息"), DisplayName("是否开启滤波")]
        public bool isOpenKernal
        {
            get { return bisOpenKernal; }
            set { bisOpenKernal = value; }
        }

        [Category("公共增强滤波参数信息"), DisplayName("滤波强度值")]
        public int kernal
        {
            get { return nkernal; }
            set { if (value >= 2) nkernal = value; }
        }

        [Category("公共增强滤波参数信息"), DisplayName("滤波因子")]
        public double Factor
        {
            get { return dFactor; }
            set { if (value > 0) dFactor = value; }
        }

        [Category("公共喷涂过滤方法参数"), DisplayName("是否开启喷涂过滤")]
        public bool isOpenOverPaint
        {
            get { return bisOpenOverPaint; }
            set { bisOpenOverPaint = value; }
        }
        [Category("公共喷涂过滤方法参数"), DisplayName("喷涂区域灰度范围最小值")]
        public int ExtractThMin
        {
            get { return nExtractThMin; }
            set { if (value >= 0 && value <= 255) nExtractThMin = value; }
        }
        [Category("公共喷涂过滤方法参数"), DisplayName("喷涂区域灰度范围最大值")]
        public int ExtractThMax
        {
            get { return nExtractThMax; }
            set { if (value >= 0 && value <= 255) nExtractThMax = value; }
        }
        [Category("公共喷涂过滤方法参数"), DisplayName("喷涂灰度值")]
        public int OverPaintTh
        {
            get { return nOverPaintTh; }
            set { nOverPaintTh = value; }
        }

        [CategoryAttribute("方法参数信息"), DisplayName("提取边缘灰度平滑Sigma")]
        public double dSigma
        {
            get { return Sigma; }
            set { Sigma = value; }
        }
        [CategoryAttribute("方法参数信息"), DisplayName("提取边缘灰度差最小值")]
        public double dLowThreshold
        {
            get { return LowThreshold; }
            set { LowThreshold = value; }
        }

        [CategoryAttribute("方法参数信息"), DisplayName("提取边缘灰度差最大值")]
        public double dHighThreshold
        {
            get { return HighThreshold; }
            set { HighThreshold = value; }
        }

        [CategoryAttribute("方法参数信息"), DisplayName("筛选直线最小长度")]
        public double dMinLineLen
        {
            get { return MinLineLen; }
            set { MinLineLen = value; }
        }

        [CategoryAttribute("方法参数信息"), DisplayName("第一条边索引")]
        public int nFirstIndex
        {
            get { return FirstEdgesIndex; }
            set { if (value > 0) FirstEdgesIndex = value; }
        }

        [CategoryAttribute("方法参数信息"), DisplayName("第二条边索引")]
        public int nSecondIndex
        {
            get { return SecondEdgesIndex; }
            set { if (value > 1) SecondEdgesIndex = value; }
        }
        [CategoryAttribute("方法参数信息"), DisplayName("边缘索引排序方式")]
        public EdgeschosetMode emChoseEdgestMode
        {
            get { return ChoseEdgestMode; }
            set { ChoseEdgestMode = value; }
        }
        [CategoryAttribute("方法参数信息"), DisplayName("边缘排序方式")]
        public EdgesSortMode emSortMode
        {
            get { return SortEdgesMode; }
            set { SortEdgesMode = value; }
        }


        [CategoryAttribute("方法参数信息"), DisplayName("边缘合并距离")]
        public double dMaxDist
        {
            get { return MaxDistAbs; }
            set { MaxDistAbs = value; }
        }
        [Category("测量输出项"), DisplayName("配置输出项")]
        public List<LineToLineMeasureOutputParam> MeasureOutputParam { get; set; } = new List<LineToLineMeasureOutputParam>();
        [Category("多区域关联检测"), DisplayName("是否开启多区域检测")]
        public bool bisOpenInspectRegions
        {
            get { return isOpenInspectRegions; }
            set { isOpenInspectRegions = value; }
        }
        [CategoryAttribute("公共参数信息"), DisplayName("图像通道")]
        public ImgChanl emImgChanl
        {
            get { return imgChanl; }
            set { imgChanl = value; }
        }

        [Category("多区域关联检测"), DisplayName("区域检测")]
        public List<LineToLineMeasureRegionInspect> lineToLineMeasureRegionInspects { get; set; } = new List<LineToLineMeasureRegionInspect>
            ();


    }

    public class LineToLineDisJudgeParam : JudgeParam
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
    }
    public enum measure_transition
    {
        所有,
        暗到亮,
        亮到暗,
    }
    public enum measure_select
    {
        //all,
        //first,
        //last,
        所有,
        第一个,
        最后一个,
    }

    public class LineToLineMeasureRegionInspect
    {
        public LineToLineMeasureRegionInspect()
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
    public class LineToLineMeasureOutputParam: MeasureOutputParam
    {
        public LineToLineMeasureOutputParam() { }
        public LineToLineMeasureOutputParam(bool isoutput, LineToLineResultDataType type, string outNmae)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
        }
        public LineToLineMeasureOutputParam(bool isoutput, LineToLineResultDataType type, string outNmae, double data, JudgeResultType judgeResult)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
            DataValue = data;
            JudgeResult = judgeResult;
        }
        [Category("线宽测量输出项"), DisplayName("是否输出")]
        public bool IsOutput { get; set; } = true;
        [Category("线宽测量输出项"), DisplayName("输出项类型")]
        public LineToLineResultDataType DataType { get; set; } = LineToLineResultDataType.上宽;
        [Category("线宽测量输出项"), DisplayName("输出项名称")]
        public string StrOutName { get; set; } = "上宽";
        [Category("线宽测量输出项"), DisplayName("标准值")]
        public double StandardValue { get; set; } = 0;
        [Browsable(false)]
        public double DataValue = 0;//数据
        [Browsable(false)]
        public JudgeResultType JudgeResult = JudgeResultType.None;
        //[Browsable(false)]
        //public double DataUpperLimit = 1;
        //[Browsable(false)]
        //public double DataLowerLimt = 0;
    }
    public class LineToLineDisInspectedInfo : CryInspectedInfo
    {
        public LineToLineDisInspectedInfo(string regionName, string methName, InspectMethType inspectMethType) : base(regionName, methName, inspectMethType)
        {
            ;
        }
        /// <summary>
        /// 区域颜色
        /// </summary>
        public Color RegionColor;

        public double dMinDisc = -1;
        public double dMaxDisc = -1;
        public double dMidDisc = -1;
        //public double dMinWorldDist = -1;
        //public double dMaxWorldDist = -1;
        //检测的输出项
        public List<LineToLineMeasureOutputParam> list_OutputData = new List<LineToLineMeasureOutputParam>();
        //判断结果
        public JudgeResultType strMinAnalyResult = JudgeResultType.None;
        public JudgeResultType strMaxAnalyResult = JudgeResultType.None;
        public JudgeResultType strMidAnalyResult = JudgeResultType.None;
        public HObject PreprocessedImage = null;
    }
    //结果的枚举类型
    public enum LineToLineResultDataType
    {
        上宽,
        中宽,
        下宽,
    }
}
