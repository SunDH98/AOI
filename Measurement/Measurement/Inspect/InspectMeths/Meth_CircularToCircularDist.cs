using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using InspectionSystem.MatchMeths;

namespace Measurement
{
    class Meth_CircularToCircularDist : CowInspectMethInterface
    {
        public Meth_CircularToCircularDist(string regionDir, string methName, LogNetD.ILogNet logNet = null)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.圆心距检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.圆心距检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.圆心距检测 + "_" + methName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = regionDir + "\\" + InspectMethType.线宽检测 + "_" + methName;
                baseParam.MethType = InspectMethType.圆心距检测;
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
                    logNet.WriteError("方法:" + InspectMethType.圆心距检测.ToString() + "_" + methName + "初始化失败");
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

        public CircularToCircularDisBaseParam baseParam = new CircularToCircularDisBaseParam();
        public CircularToCircularDisInspectParam inspectParam = new CircularToCircularDisInspectParam();
        public CircularToCircularDisJudgeParam judgeParam = new CircularToCircularDisJudgeParam();

        public LogNetD.ILogNet logNet;

        public InitStatus initStatus;

        //量测系统参数,从检测台类获取
        [XmlIgnore]
        InspectSystemParam inspectSystemParam = new InspectSystemParam();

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

        CircularToCircularDisInspectedInfo InspectedInfo;
        #endregion
        #region 接口方法
        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.圆心距检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.圆心距检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.圆心距检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";

                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("方法:" + InspectMethType.圆心距检测 + "_" + baseParam.MethName + "更新路径异常");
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
                inspectParam.MeasureOutputParam = new List<CircularToCircularMeasureOutputParam> { new CircularToCircularMeasureOutputParam(true, CircularToCircularResultDataType.圆心距, "圆心距"),
                    new CircularToCircularMeasureOutputParam(false, CircularToCircularResultDataType.圆1半径, "圆1半径"),
                    new CircularToCircularMeasureOutputParam(false, CircularToCircularResultDataType.圆2半径, "圆2半径"),
                    };
                XmlSerializer xsInspect = new XmlSerializer(typeof(CircularToCircularDisInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CircularToCircularDisBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CircularToCircularDisJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    // Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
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

            //dispImgRed.Dispose(); dispImgGreen.Dispose(); dispImgBlue.Dispose(); dispImgGray.Dispose();
            halconWindowHelper.RgbToGray(ho_oriImg, out dispImgRed, out dispImgGreen, out dispImgBlue, out dispImgGray);

            switch (inspectParam.emImgChanl)
            {
                case CircularToCircularDisInspectParam.ImgChanl.原:
                    ho_dstImg = ho_oriImg.Clone();
                    break;
                case CircularToCircularDisInspectParam.ImgChanl.灰:
                    ho_dstImg = dispImgGray.Clone();
                    break;
                case CircularToCircularDisInspectParam.ImgChanl.红:
                    ho_dstImg = dispImgRed.Clone();
                    break;
                case CircularToCircularDisInspectParam.ImgChanl.绿:
                    ho_dstImg = dispImgGreen.Clone();
                    break;
                case CircularToCircularDisInspectParam.ImgChanl.蓝:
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
            HObject ho_dstImg;
            double dResultRowCenter = -1;
            double dResultColCenter = -1;
            double dResultRadius = -1;
            string sMsg = "";

            HOperatorSet.GenEmptyObj(out ho_UnionContors);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out ho_dstImg);

            try
            {
                if (inspectParam.isOpenInsp)
                {
                    double pixelValue = inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.dCompensation;
                    for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                    {
                        CryInspectMes Crymes = inspectResult.CryInspectMes[CryIndex];

                        InspectedInfo = new CircularToCircularDisInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        InspectedInfo.RegionColor = regionParam.RegionColor;
                        InspectedInfo.InspectMethType = baseParam.MethType;
                        InspectedInfo.MethsName = baseParam.MethName;
                        InspectedInfo.RegionName = regionParam.RegionName;


                        HObject measureRegion = Crymes.AffineRegion;
                        //HTuple Hom2d = Crymes.Homat2D;//

                        HTuple row, col, radius;
                        HOperatorSet.SmallestCircle(measureRegion, out row, out col, out radius);
                        DefectRegion MainCirCleDefectRegion;
                        #region 预处理
                        ChoiceImgChanl(img, out ho_dstImg);
                        HOperatorSet.ReduceDomain(ho_dstImg, inspectResult.CryInspectMes[CryIndex].CryImg, out ho_dstImg); 
                        if (runMode == RunMode.预处理图像显示)
                        {
                            InspectedInfo.PreprocessedImage = ho_dstImg.Clone();
                            inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                            return;
                        }
                        #endregion
                        bool bret = GetCircularRa(ho_dstImg, regionParam, row, col, radius,
                            inspectParam.MeasureLen1, inspectParam.MeasureLen2, inspectParam.MeasureSigma, inspectParam.MeasureThreshold,
                            inspectParam.MeasureTransition, inspectParam.MeasureSelect, inspectParam.MeasureMinScore,
                            ref Crymes, out dResultRowCenter, out dResultColCenter, out dResultRadius, out ho_Contours, out MainCirCleDefectRegion, out sMsg);                     
                            //要使用映射后的区域进行检测                       
                        if (inspectParam.bisOpenInspectRegions)
                        {
                            if (inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins.Count > 0)
                            {
                                for (int i = 0; i < inspectParam.CircularToCircularMeasureRegionInspects.Count; i++)
                                {
                                    CryInspectMesRegioin cryInspectMesRegioin1 = inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins.Find(s => s.RegionName == inspectParam.CircularToCircularMeasureRegionInspects[i].inspectName);
                                    if (cryInspectMesRegioin1 == null || (cryInspectMesRegioin1.RegionName == ""))
                                    {
                                        if (logNet != null)
                                        {
                                            logNet.WriteError(InspectAbnormal.线宽检测异常.ToString() + ":" + "当前多区域检测有区域名称不存在" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                                        }
              
                                        InspectedInfo.dCir1_RadiusDisc = 0;
                                        InspectedInfo.dCir2_RadiusDisc =0 ;
                                        InspectedInfo.dCirCenterDisc = 0;
                                        InspectedInfo.dCirToCirDistMin = 0;
                                        //计算两圆的距离，
                                        JudgeResult(ref InspectedInfo);
                                        foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                        {
                                            CircularToCircularMeasureOutputParam rectParam = new CircularToCircularMeasureOutputParam();
                                            switch (itemOutput.DataType)
                                            {
                                                case CircularToCircularResultDataType.圆1半径:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dCir1_RadiusDisc;
                                                        rectParam.JudgeResult = InspectedInfo.Cir1_RadiusAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.RadiusJudgeMax;
                                                        rectParam.DataLowerLimt = judgeParam.RadiusJudgeMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case CircularToCircularResultDataType.圆2半径:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dCir2_RadiusDisc;
                                                        rectParam.JudgeResult = InspectedInfo.Cir2_RadiusAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.Cir2_RadiusJudgeMax;
                                                        rectParam.DataLowerLimt = judgeParam.Cir2_RadiusJudgeMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case CircularToCircularResultDataType.圆心距:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dCirCenterDisc;
                                                        rectParam.JudgeResult = InspectedInfo.CirCenterAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.CirCenterDistMax;
                                                        rectParam.DataLowerLimt = judgeParam.CirCenterDistMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case CircularToCircularResultDataType.两圆最小距离:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dCirToCirDistMin;
                                                        rectParam.JudgeResult = InspectedInfo.CirToCirDistMinAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.CirToCirDistMinJudgeMax;
                                                        rectParam.DataLowerLimt = judgeParam.CirToCirDistMinJudgeMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                            }
                                        }
                                        inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
                                        return;
                                    }
                                    HObject RegionContours;
                                    double RegionRowCenter = 0, RegionColCenter = 0, RegionRadius = 0;
                                    HOperatorSet.SmallestCircle(cryInspectMesRegioin1.AffineRegion, out row, out col, out radius);
                                    if (ho_Contours != null)
                                        ho_Contours.Dispose();

                                    #region 预处理
                                    ChoiceImgChanl(img, out ho_dstImg);
                                    if (runMode == RunMode.预处理图像显示)
                                    {
                                        InspectedInfo.PreprocessedImage = ho_dstImg.Clone();
                                        inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Clear();
                                        inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                                        return;
                                    }
                                    #endregion
                                    bool region1Ret =  GetCircularRa(ho_dstImg, regionParam, cryInspectMesRegioin1, ref MainCirCleDefectRegion, row, col, radius,
                                        inspectParam.CircularToCircularMeasureRegionInspects[i].Cir2_MeasureLen1, inspectParam.CircularToCircularMeasureRegionInspects[i].Cir2_MeasureLen2,
                                        inspectParam.CircularToCircularMeasureRegionInspects[i].Cir2_MeasureSigma, inspectParam.CircularToCircularMeasureRegionInspects[i].Cir2_MeasureThreshold,
                                        inspectParam.CircularToCircularMeasureRegionInspects[i].Cir2_MeasureTransition, inspectParam.CircularToCircularMeasureRegionInspects[i].Cir2_MeasureSelect,
                                        inspectParam.CircularToCircularMeasureRegionInspects[i].Cir2_MeasureMinScore,
                                        ref Crymes, out RegionRowCenter, out RegionColCenter, out RegionRadius, out ho_Contours, ref sMsg);
                                    double Radius1Dist = 0;
                                    double Radius2Dist = 0;
                                    double CirToCirDistMin = 0;
                                    //计算结果
                                    if (bret == true && region1Ret == true)
                                    {
                                        //double PI = 3.1415926535897932384626433832795;
                                        Radius1Dist = dResultRadius * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.dCompensation;
                                        Radius2Dist = RegionRadius * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.dCompensation;
                                        double CirDist = Math.Sqrt((RegionRowCenter - dResultRowCenter) * (RegionRowCenter - dResultRowCenter) + (RegionColCenter - dResultColCenter) * (RegionColCenter - dResultColCenter));
                                        double ResultCirDist = CirDist * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.dCompensation;
                                        //先判断圆心是否包含
                                        double cirTocirDistMin = 0;
                                        if (CirDist > dResultRadius + RegionRadius)
                                        {
                                            //不包含并且不相交
                                            cirTocirDistMin = CirDist - (dResultRadius + RegionRadius);
                                        }
                                        else
                                        {
                                            //包含或者相交
                                            cirTocirDistMin = (dResultRadius - RegionRadius) - CirDist;
                                            if (cirTocirDistMin < 0)
                                                cirTocirDistMin = 0;
                                        }
                                        CirToCirDistMin = cirTocirDistMin * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.dCompensation;
                                        InspectedInfo.dCir1_RadiusDisc = Radius1Dist;
                                        InspectedInfo.dCir2_RadiusDisc = Radius2Dist;
                                        InspectedInfo.dCirCenterDisc = ResultCirDist;
                                        InspectedInfo.dCirToCirDistMin = CirToCirDistMin;
                                        //计算两圆的距离，
                                        JudgeResult(ref InspectedInfo);
                                        foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                        {
                                            CircularToCircularMeasureOutputParam rectParam = new CircularToCircularMeasureOutputParam();
                                            rectParam.pixelValue = pixelValue;
                                            switch (itemOutput.DataType)
                                            {
                                                case CircularToCircularResultDataType.圆1半径:                                                    
                                                    if(itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dCir1_RadiusDisc;
                                                        rectParam.JudgeResult = InspectedInfo.Cir1_RadiusAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.RadiusJudgeMax;
                                                        rectParam.DataLowerLimt = judgeParam.RadiusJudgeMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }                                                    
                                                    break;
                                                case CircularToCircularResultDataType.圆2半径:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dCir2_RadiusDisc;
                                                        rectParam.JudgeResult = InspectedInfo.Cir2_RadiusAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.Cir2_RadiusJudgeMax;
                                                        rectParam.DataLowerLimt = judgeParam.Cir2_RadiusJudgeMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case CircularToCircularResultDataType.圆心距:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dCirCenterDisc;
                                                        rectParam.JudgeResult = InspectedInfo.CirCenterAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.CirCenterDistMax;
                                                        rectParam.DataLowerLimt = judgeParam.CirCenterDistMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case CircularToCircularResultDataType.两圆最小距离:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dCirToCirDistMin;
                                                        rectParam.JudgeResult = InspectedInfo.CirToCirDistMinAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.CirToCirDistMinJudgeMax;
                                                        rectParam.DataLowerLimt = judgeParam.CirToCirDistMinJudgeMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                            }
                                        }
                                        inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
                                    }
                                    else
                                    {
                                        //double PI = 3.1415926535897932384626433832795;
                                        radius = dResultRadius * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.dCompensation;
                                        RegionRadius = RegionRadius * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.dCompensation;
                                        double CirDist = Math.Sqrt((RegionRowCenter - dResultRowCenter) * (RegionRowCenter - dResultRowCenter) + (RegionColCenter - dResultColCenter) * (RegionColCenter - dResultColCenter));
                                        double ResultCirDist = CirDist * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.dCompensation;
                                        //先判断圆心是否包含
                                        double cirTocirDistMin = 0;
                                        if (CirDist > dResultRadius + RegionRadius)
                                        {
                                            //不包含并且不相交
                                            cirTocirDistMin = CirDist - (dResultRadius + RegionRadius);
                                        }
                                        else
                                        {
                                            //包含或者相交
                                            cirTocirDistMin = (dResultRadius - RegionRadius) - CirDist;
                                            if (cirTocirDistMin < 0)
                                                cirTocirDistMin = 0;
                                        }

                                        InspectedInfo.dCir1_RadiusDisc = radius;
                                        InspectedInfo.dCir2_RadiusDisc = RegionRadius;
                                        InspectedInfo.dCirCenterDisc = ResultCirDist;
                                        InspectedInfo.dCirToCirDistMin = cirTocirDistMin;
                                        //计算两圆的距离，
                                        JudgeResult(ref InspectedInfo);
                                        foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                        {
                                            CircularToCircularMeasureOutputParam rectParam = new CircularToCircularMeasureOutputParam();
                                            rectParam.pixelValue = pixelValue;
                                            switch (itemOutput.DataType)
                                            {
                                                case CircularToCircularResultDataType.圆1半径:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dCir1_RadiusDisc;
                                                        rectParam.JudgeResult = InspectedInfo.Cir1_RadiusAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.RadiusJudgeMax;
                                                        rectParam.DataLowerLimt = judgeParam.RadiusJudgeMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case CircularToCircularResultDataType.圆2半径:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dCir2_RadiusDisc;
                                                        rectParam.JudgeResult = InspectedInfo.Cir2_RadiusAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.Cir2_RadiusJudgeMax;
                                                        rectParam.DataLowerLimt = judgeParam.Cir2_RadiusJudgeMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case CircularToCircularResultDataType.圆心距:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dCirCenterDisc;
                                                        rectParam.JudgeResult = InspectedInfo.CirCenterAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.CirCenterDistMax;
                                                        rectParam.DataLowerLimt = judgeParam.CirCenterDistMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                                case CircularToCircularResultDataType.两圆最小距离:
                                                    if (itemOutput.IsOutput == true)
                                                    {
                                                        rectParam.DataType = itemOutput.DataType;
                                                        rectParam.StrOutName = itemOutput.StrOutName;
                                                        rectParam.DataValue = InspectedInfo.dCirToCirDistMin;
                                                        rectParam.JudgeResult = InspectedInfo.CirToCirDistMinAnalyResult;
                                                        rectParam.IsOutput = itemOutput.IsOutput;
                                                        rectParam.DataUpperLimit = judgeParam.CirToCirDistMinJudgeMax;
                                                        rectParam.DataLowerLimt = judgeParam.CirToCirDistMinJudgeMin;
                                                        rectParam.StandardValue = itemOutput.StandardValue;
                                                        InspectedInfo.list_OutputData.Add(rectParam);
                                                    }
                                                    break;
                                            }
                                        }
                                        inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
                                    }
                                    inspectResult.CryInspectMes[CryIndex].list_CryDefectRegion.Add(MainCirCleDefectRegion);
                                    if (ho_Contours != null)
                                        ho_Contours.Dispose();
                                }
                            }
                        }
                        else
                        {
                            //没有开启就设定默认值为0
                            //double PI = 3.1415926535897932384626433832795;
                            radius = 0;
                            double RegionRadius = 0;
                            double CirDist = 0;
                            double ResultCirDist = 0;
                            //先判断圆心是否包含
                            double cirTocirDistMin = 0;
                            if (CirDist > dResultRadius + RegionRadius)
                            {
                                //不包含并且不相交
                                cirTocirDistMin = CirDist - (dResultRadius + RegionRadius);
                            }
                            else
                            {
                                //包含或者相交
                                cirTocirDistMin = (dResultRadius - RegionRadius) - CirDist;
                                if (cirTocirDistMin < 0)
                                    cirTocirDistMin = 0;
                            }

                            InspectedInfo.dCir1_RadiusDisc = radius;
                            InspectedInfo.dCir2_RadiusDisc = RegionRadius;
                            InspectedInfo.dCirCenterDisc = ResultCirDist;
                            InspectedInfo.dCirToCirDistMin = cirTocirDistMin;
                            //计算两圆的距离，
                            JudgeResult(ref InspectedInfo);
                            foreach (var itemOutput in inspectParam.MeasureOutputParam)
                            {
                                CircularToCircularMeasureOutputParam rectParam = new CircularToCircularMeasureOutputParam();
                                switch (itemOutput.DataType)
                                {
                                    case CircularToCircularResultDataType.圆1半径:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dCir1_RadiusDisc;
                                            rectParam.JudgeResult = InspectedInfo.Cir1_RadiusAnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            rectParam.DataUpperLimit = judgeParam.RadiusJudgeMax;
                                            rectParam.DataLowerLimt = judgeParam.RadiusJudgeMin;
                                            rectParam.StandardValue = itemOutput.StandardValue;
                                            InspectedInfo.list_OutputData.Add(rectParam);
                                        }
                                        break;
                                    case CircularToCircularResultDataType.圆2半径:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dCir2_RadiusDisc;
                                            rectParam.JudgeResult = InspectedInfo.Cir2_RadiusAnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            rectParam.DataUpperLimit = judgeParam.Cir2_RadiusJudgeMax;
                                            rectParam.DataLowerLimt = judgeParam.Cir2_RadiusJudgeMin;
                                            rectParam.StandardValue = itemOutput.StandardValue;
                                            InspectedInfo.list_OutputData.Add(rectParam);
                                        }
                                        break;
                                    case CircularToCircularResultDataType.圆心距:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dCirCenterDisc;
                                            rectParam.JudgeResult = InspectedInfo.CirCenterAnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            rectParam.DataUpperLimit = judgeParam.CirCenterDistMax;
                                            rectParam.DataLowerLimt = judgeParam.CirCenterDistMin;
                                            rectParam.StandardValue = itemOutput.StandardValue;
                                            InspectedInfo.list_OutputData.Add(rectParam);
                                        }
                                        break;
                                    case CircularToCircularResultDataType.两圆最小距离:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dCirToCirDistMin;
                                            rectParam.JudgeResult = InspectedInfo.CirToCirDistMinAnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            rectParam.DataUpperLimit = judgeParam.CirToCirDistMinJudgeMax;
                                            rectParam.DataLowerLimt = judgeParam.CirToCirDistMinJudgeMin;
                                            rectParam.StandardValue = itemOutput.StandardValue;
                                            InspectedInfo.list_OutputData.Add(rectParam);
                                        }
                                        break;
                                }
                            }
                            inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
                        }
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
                    logNet.WriteError(InspectAbnormal.圆心距检测异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                    logNet.WriteException(ex);
                }
            }
        }

        private bool GetCircularRa(HObject ho_ImageReduced, RegionParam regionParam, HTuple hv_RowCenter, HTuple hv_ColCenter, HTuple hv_Radius,
            int Len1, int Len2, double Sigma, int Threshold, measure_transition trans, measure_select select, double minScore,
            ref CryInspectMes inspectCryMes, out double dResultRowCenter, out double dResultColCenter, out double dResultRadius, out HObject ho_Contour,
            out DefectRegion processRegion, out string sMsg)
        {
            sMsg = "";
            HObject ho_Contours = null;

            HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Parameter = new HTuple(), hv_ParameterLen;
            HObject hoCross = null;
            HOperatorSet.GenEmptyObj(out ho_Contour);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out hoCross);
            processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.圆心距检测);
            try
            {              
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                HOperatorSet.AddMetrologyObjectGeneric(hv_MetrologyHandle, "circle", ((hv_RowCenter.TupleConcat(
                    hv_ColCenter))).TupleConcat(hv_Radius),
                    Len1, Len2, Sigma, Threshold,
                     new HTuple(), new HTuple(),
                    out hv_Index);
                string strTran = "all";
                string strSelect = "all";
                switch(trans)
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
                switch(select)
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
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition", strTran);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select", strSelect);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score", minScore);
                HOperatorSet.ApplyMetrologyModel(ho_ImageReduced, hv_MetrologyHandle);

                //获取当前的结果轮廓
                ho_Contour.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_Contour, hv_MetrologyHandle,
                    hv_Index, "all", 1.5);

                //获取测量轮廓
                ho_Contours.Dispose();
                HOperatorSet.GetMetrologyObjectMeasures(out ho_Contours, hv_MetrologyHandle,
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
               // inspectCryMes.list_CryDefectRegion.Add(processRegion);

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

        private bool GetCircularRa(HObject ho_ImageReduced, RegionParam regionParam, CryInspectMesRegioin cryInspectMesRegioin, ref DefectRegion processRegion, HTuple hv_RowCenter, HTuple hv_ColCenter, HTuple hv_Radius,
            int Len1, int Len2, double Sigma, int Threshold, measure_transition trans, measure_select select, double minScore,
            ref CryInspectMes inspectCryMes, out double dResultRowCenter, out double dResultColCenter, out double dResultRadius, out HObject ho_Contour,
            ref string sMsg)
        {
            HObject ho_Contours = null;

            HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
            HTuple hv_Parameter = new HTuple(), hv_ParameterLen;
            HObject hoCross = null;
            HOperatorSet.GenEmptyObj(out ho_Contour);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            HOperatorSet.GenEmptyObj(out hoCross);
            string RegionName = "子区域";
            if(processRegion == null)
                processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.圆心距检测);
            if (cryInspectMesRegioin != null)
                RegionName = cryInspectMesRegioin.RegionName;
            try
            {
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                HOperatorSet.AddMetrologyObjectGeneric(hv_MetrologyHandle, "circle", ((hv_RowCenter.TupleConcat(
                    hv_ColCenter))).TupleConcat(hv_Radius),
                    Len1, Len2, Sigma, Threshold,
                     new HTuple(), new HTuple(),
                    out hv_Index);
                string strTran = "all";
                string strSelect = "all";
                switch (trans)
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
                switch (select)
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
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_transition", strTran);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "measure_select", strSelect);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_Index, "min_score", minScore);
                HOperatorSet.ApplyMetrologyModel(ho_ImageReduced, hv_MetrologyHandle);

                //获取当前的结果轮廓
                ho_Contour.Dispose();
                HOperatorSet.GetMetrologyObjectResultContour(out ho_Contour, hv_MetrologyHandle,
                    hv_Index, "all", 1.5);

                //获取测量轮廓
                ho_Contours.Dispose();
                HOperatorSet.GetMetrologyObjectMeasures(out ho_Contours, hv_MetrologyHandle,
                    hv_Index, "all", out hv_Row, out hv_Column);

                if (hv_Row.Length > 0)
                {
                    hoCross.Dispose();
                    HOperatorSet.GenCrossContourXld(out hoCross, hv_Row, hv_Column, 6, 3.14 / 8);
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo(RegionName+"_测量点", PreRegionName.中间过程区域, hoCross.Clone()));
                }

                //添加检测区域到显示变量中
                processRegion.defectRegionInfos.Add(new DefectRegionInfo(RegionName + "_查找区域", PreRegionName.查找区域, cryInspectMesRegioin.AffineRegion.Clone()));
                //添加测量区域到显示变量中传出来
                processRegion.defectRegionInfos.Add(new DefectRegionInfo(RegionName + "_测量区域", PreRegionName.测量区域, ho_Contours.Clone()));



                //获取当前的测量结果，测量结果包含::[Row,Col, Radius]
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_Index, "all", "result_type",
                    "all_param", out hv_Parameter);

                //清除句柄
                HOperatorSet.ClearMetrologyObject(hv_MetrologyHandle, hv_Index);
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);

                //添加到结果上
                //inspectCryMes.cryInspectedInfos.Add (processRegion);
                //添加到过程变量中
                // inspectCryMes.list_CryDefectRegion.Add(processRegion);

                HOperatorSet.TupleLength(hv_Parameter, out hv_ParameterLen);

                if (hv_ParameterLen >= 3)
                {
                    dResultRowCenter = hv_Parameter[0].D;
                    dResultColCenter = hv_Parameter[1].D;
                    dResultRadius = hv_Parameter[2].D;
                    //添加结果区域到显示变量中传出来
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo(RegionName + "_结果", PreRegionName.结果区域, ho_Contour.Clone()));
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
        private bool JudgeResult(ref CircularToCircularDisInspectedInfo InspectedInfo)
        {
            //长卡控
            if (judgeParam.isRadiusJudge == true)
            {
                if (InspectedInfo.dCir1_RadiusDisc >= judgeParam.radiusJudgeMin && InspectedInfo.dCir1_RadiusDisc <= judgeParam.radiusJudgeMax)
                {
                    InspectedInfo.Cir1_RadiusAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.Cir1_RadiusAnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.Cir1_RadiusAnalyResult = JudgeResultType.None;
            }
            //短卡控
            if (judgeParam.isCir2_RadiusJudge == true)
            {
                if (InspectedInfo.dCir2_RadiusDisc >= judgeParam.Cir2_radiusJudgeMin && InspectedInfo.dCir2_RadiusDisc <= judgeParam.Cir2_radiusJudgeMax)
                {
                    InspectedInfo.Cir2_RadiusAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.Cir2_RadiusAnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.Cir2_RadiusAnalyResult = JudgeResultType.None;
            }
            //
            if (judgeParam.isCirDistJudge == true)
            {
                if (InspectedInfo.dCirCenterDisc >= judgeParam.cirCenterDistMin && InspectedInfo.dCirCenterDisc <= judgeParam.cirCenterDistMax)
                {
                    InspectedInfo.CirCenterAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.CirCenterAnalyResult = JudgeResultType.NG;
                }
            }
            if(judgeParam.isCirToCirDistMinJudge == true)
            {
                if(InspectedInfo.dCirToCirDistMin >= judgeParam.cirToCirDistMinJudgeMin && InspectedInfo.dCirToCirDistMin <= judgeParam.cirToCirDistMinJudgeMax)
                {
                    InspectedInfo.CirToCirDistMinAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.CirToCirDistMinAnalyResult = JudgeResultType.NG;
                }
            }
            return true;
        }
        
    }
    public class CircularToCircularDisBaseParam : BaseParam
    {

    }

    public class CircularToCircularDisInspectParam : InspectParam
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
        private measure_select measureSelect = measure_select.所有;                      //选择使用边缘
        private measure_transition measureTransition = measure_transition.所有;         //极性
        private double dMeasureMinScore = 0.7;                                          //拟合分值
        private int DecimalPlaces = 3;

        public double Compensation = 1.0;

        public bool isOpenInspectRegions = true;
        private ImgChanl imgChanl = ImgChanl.原;
        //方法参数，是否开启
        [Category("圆测量方法参数"), DisplayName("是否开启检测")]
        public bool isOpenInsp { get; set; } = true;
        [Category("多区域关联检测"), DisplayName("是否开启多区域检测")]
        public bool bisOpenInspectRegions
        {
            get { return isOpenInspectRegions; }
            set { isOpenInspectRegions = value; }
        }
        [Category("多区域关联检测"), DisplayName("区域检测")]
        public List<CircularToCircularMeasureRegionInspect> CircularToCircularMeasureRegionInspects { get; set; } = new List<CircularToCircularMeasureRegionInspect>();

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
     

        [Category("圆1测量方法参数"), DisplayName("测量框长度")]
        public int MeasureLen1
        {
            get { return nMeasureLen1; }
            set { if (value >= 1 && value <= 511) nMeasureLen1 = value; }
        }

        [Category("圆1测量方法参数"), DisplayName("测量框宽度")]
        public int MeasureLen2
        {
            get { return nMeasureLen2; }
            set { if (value >= 1 && value <= 511) nMeasureLen2 = value; }
        }
        [Category("圆1测量方法参数"), DisplayName("测量Sigma")]
        public double MeasureSigma
        {
            get { return dMeasureSigma; }
            set { if (value >= 0.4 && value <= 100) dMeasureSigma = value; }
        }
        [Category("圆1测量方法参数"), DisplayName("测量灰阶")]
        public int MeasureThreshold
        {
            get { return nMeasureThreshold; }
            set { if (value >= 1 && value <= 255) nMeasureThreshold = value; }
        }
        [Category("圆1测量方法参数"), DisplayName("边缘选择")]
        public measure_select MeasureSelect
        {
            get { return measureSelect; }
            set { measureSelect = value; }
        }
        [Category("圆1测量方法参数"), DisplayName("极性")]
        public measure_transition MeasureTransition
        {
            get { return measureTransition; }
            set { measureTransition = value; }
        }
        [Category("圆1测量方法参数"), DisplayName("拟合最小分值")]
        public double MeasureMinScore
        {
            get { return dMeasureMinScore; }
            set { if (value > 0 || value < 1) dMeasureMinScore = value; }
        }

        [Category("测量输出项"), DisplayName("配置输出项")]
        public List<CircularToCircularMeasureOutputParam> MeasureOutputParam { get; set; } = new List<CircularToCircularMeasureOutputParam>();
    }

    public class CircularToCircularDisJudgeParam : JudgeParam
    {
        public bool isCirDistJudge = false;
        public double cirCenterDistMin = 0;
        public double cirCenterDistMax = 1;
        public bool isRadiusJudge = false;
        public double radiusJudgeMin = 0;
        public double radiusJudgeMax = 1;
        public bool isCir2_RadiusJudge = false;
        public double Cir2_radiusJudgeMin = 0;
        public double Cir2_radiusJudgeMax = 1;
        public bool isCirToCirDistMinJudge = false;
        public double cirToCirDistMinJudgeMin = 0;
        public double cirToCirDistMinJudgeMax = 1;
        //public bool isCirToCirDistMaxJudge = false;
        //public double cirToCirDistMaxJudgeMin = 0;
        //public double cirToCirDistMaxJudgeMax = 1;
        //public double diameterJudgeMin = 0;
        //public double diameterJudgeMax = 1;
        //public bool isCircumferenceJudge = false;
        //public double circumferenceJudgeMin = 0;
        //public double circumferenceJudgeMax = 1;
        //public bool isAreaJudge = false;
        //public double areaJudgeMin = 0;
        //public double areaJudgeMax = 1;
        [Category("圆心距卡控参数"), DisplayName("是否卡控")]
        public bool IsCirDistJudge
        {
            get { return isCirDistJudge; }
            set { isCirDistJudge = value; }
        }
        [Category("圆心距卡控参数"), DisplayName("最小值")]
        public double CirCenterDistMin
        {
            get { return cirCenterDistMin; }
            set { cirCenterDistMin = value; }
        }
        [Category("圆心距卡控参数"), DisplayName("最大值")]
        public double CirCenterDistMax
        {
            get { return cirCenterDistMax; }
            set { cirCenterDistMax = value; }
        }

        [Category("圆1半径卡控参数"), DisplayName("是否卡控")]
        public bool IsRadiusJudge
        {
            get { return isRadiusJudge; }
            set { isRadiusJudge = value; }
        }
        [Category("圆1半径卡控参数"), DisplayName("最小值")]
        public double RadiusJudgeMin
        {
            get { return radiusJudgeMin; }
            set { radiusJudgeMin = value; }
        }
        [Category("圆1半径卡控参数"), DisplayName("最大值")]
        public double RadiusJudgeMax
        {
            get { return radiusJudgeMax; }
            set { radiusJudgeMax = value; }
        }
        [Category("圆2半径卡控参数"), DisplayName("是否卡控")]
        public bool IsCir2_RadiusJudge
        {
            get { return isCir2_RadiusJudge; }
            set { isCir2_RadiusJudge = value; }
        }
        [Category("圆2半径卡控参数"), DisplayName("最小值")]
        public double Cir2_RadiusJudgeMin
        {
            get { return Cir2_radiusJudgeMin; }
            set { Cir2_radiusJudgeMin = value; }
        }
        [Category("圆2半径卡控参数"), DisplayName("最大值")]
        public double Cir2_RadiusJudgeMax
        {
            get { return Cir2_radiusJudgeMax; }
            set { Cir2_radiusJudgeMax = value; }
        }
        [Category("圆最小距离卡控参数"), DisplayName("是否卡控")]
        public bool IsCirToCirDistMinJudge
        {
            get { return isCirToCirDistMinJudge; }
            set { isCirToCirDistMinJudge = value; }
        }
        [Category("圆最小距离卡控参数"), DisplayName("最小值")]
        public double CirToCirDistMinJudgeMin
        {
            get { return cirToCirDistMinJudgeMin; }
            set { cirToCirDistMinJudgeMin = value; }
        }
        [Category("圆最小距离卡控参数"), DisplayName("最大值")]
        public double CirToCirDistMinJudgeMax
        {
            get { return cirToCirDistMinJudgeMax; }
            set { cirToCirDistMinJudgeMax = value; }
        }
    }
    //public enum measure_transition
    //{
    //    所有,
    //    暗到亮,
    //    亮到暗,
    //}
    //public enum measure_select
    //{
    //    所有,
    //    第一个,
    //    最后一个,
    //}
    public enum TypeMeasureSelect
    {
        first,
        last,
        all,
    }
    public enum TypeMeasureTransition
    {
        all,
        negative,
        positive,
        uniform,
    }

    //量测方法输出参数配置
    public class CircularToCircularMeasureOutputParam:MeasureOutputParam
    {
        public CircularToCircularMeasureOutputParam() { }
        public CircularToCircularMeasureOutputParam(bool isoutput, CircularToCircularResultDataType type, string outNmae)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
        }
        public CircularToCircularMeasureOutputParam(bool isoutput, CircularToCircularResultDataType type, string outNmae, double data, JudgeResultType judgeResult)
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
        public CircularToCircularResultDataType DataType { get; set; } = CircularToCircularResultDataType.圆心距;
        [Category("测量输出项"), DisplayName("输出项名称")]
        public string StrOutName { get; set; } = "圆心距";
        [Category("测量输出项"), DisplayName("标准值")]
        public double StandardValue { get; set; } = 0;
        [Browsable(false)]
        public double DataValue = 0;//数据
        [Browsable(false)]
        public JudgeResultType JudgeResult = JudgeResultType.None;
    }
    public class CircularToCircularDisInspectedInfo : CryInspectedInfo
    {
        public CircularToCircularDisInspectedInfo(string regionName, string methName, InspectMethType inspectMethType) : base(regionName, methName, inspectMethType)
        {
            ;
        }
        /// <summary>
        /// 区域颜色
        /// </summary>
        public Color RegionColor;

        public double dCirCenterDisc = -1;
        public double dCir1_RadiusDisc = -1;
        public double dCir2_RadiusDisc = -1;
        public double dCirToCirDistMin = -1;
        //public double dCirToCirDistMax = -1;
        //public double dMinWorldDist = -1;
        //public double dMaxWorldDist = -1;
        //检测的输出项
        public List<CircularToCircularMeasureOutputParam> list_OutputData = new List<CircularToCircularMeasureOutputParam>();
        //判断结果
        public JudgeResultType CirCenterAnalyResult =   JudgeResultType.None;
        public JudgeResultType Cir1_RadiusAnalyResult = JudgeResultType.None;
        public JudgeResultType Cir2_RadiusAnalyResult = JudgeResultType.None;
        public JudgeResultType CirToCirDistMinAnalyResult = JudgeResultType.None;
        //public JudgeResultType CirToCirDistMaxAnalyResult = JudgeResultType.None;
        public HObject PreprocessedImage = null;

    }
    public class CircularToCircularMeasureRegionInspect
    {
        public CircularToCircularMeasureRegionInspect()
        {

        }

        private int nCir2_MeasureLen1 = 30;                                                  //测量矩形框长度
        private int nCir2_MeasureLen2 = 5;                                                   //测量矩形框宽度
        private double dCir2_MeasureSigma = 1;                                               //测量sigma
        private int nCir2_MeasureThreshold = 20;                                             //测量阈值
        private measure_select Cir2_measureSelect = measure_select.所有;                      //选择使用边缘
        private measure_transition Cir2_measureTransition = measure_transition.所有;         //极性
        private double dCir2_MeasureMinScore = 0.7;                                          //拟合分值

        [Category("测量区域"), DisplayName("测量区域名称1")]
        public string inspectName { get; set; } = "";
        [Category("圆2测量方法参数"), DisplayName("测量框长度")]
        public int Cir2_MeasureLen1
        {
            get { return nCir2_MeasureLen1; }
            set { if (value >= 1 && value <= 511) nCir2_MeasureLen1 = value; }
        }

        [Category("圆2测量方法参数"), DisplayName("测量框宽度")]
        public int Cir2_MeasureLen2
        {
            get { return nCir2_MeasureLen2; }
            set { if (value >= 1 && value <= 511) nCir2_MeasureLen2 = value; }
        }
        [Category("圆2测量方法参数"), DisplayName("测量Sigma")]
        public double Cir2_MeasureSigma
        {
            get { return dCir2_MeasureSigma; }
            set { if (value >= 0.4 && value <= 100) dCir2_MeasureSigma = value; }
        }
        [Category("圆2测量方法参数"), DisplayName("测量灰阶")]
        public int Cir2_MeasureThreshold
        {
            get { return nCir2_MeasureThreshold; }
            set { if (value >= 1 && value <= 255) nCir2_MeasureThreshold = value; }
        }
        [Category("圆2测量方法参数"), DisplayName("边缘选择")]
        public measure_select Cir2_MeasureSelect
        {
            get { return Cir2_measureSelect; }
            set { Cir2_measureSelect = value; }
        }
        [Category("圆2测量方法参数"), DisplayName("极性")]
        public measure_transition Cir2_MeasureTransition
        {
            get { return Cir2_measureTransition; }
            set { Cir2_measureTransition = value; }
        }
        [Category("圆2测量方法参数"), DisplayName("拟合最小分值")]
        public double Cir2_MeasureMinScore
        {
            get { return dCir2_MeasureMinScore; }
            set { if (value > 0 || value < 1) dCir2_MeasureMinScore = value; }
        }
    }
    //结果的枚举类型
    public enum CircularToCircularResultDataType
    {
        圆心距,
        圆1半径,
        圆2半径,
        两圆最小距离,
        //两圆最大距离,
    }  
}
