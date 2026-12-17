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

    public class Meth_Cir_One_Dimensional : CowInspectMethInterface
    {
        public Meth_Cir_One_Dimensional(string regionDir, string methName, LogNetD.ILogNet logNet = null)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.一维多圆测量 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.一维多圆测量 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.一维多圆测量 + "_" + methName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = regionDir + "\\" + InspectMethType.一维多圆测量 + "_" + methName;
                baseParam.MethType = InspectMethType.一维多圆测量;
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

        public Cir_One_DimensionalBaseParam baseParam = new Cir_One_DimensionalBaseParam();
        public Cir_One_DimensionalInspectParam inspectParam = new Cir_One_DimensionalInspectParam();
        public Cir_One_DimensionalJudgeParam judgeParam = new Cir_One_DimensionalJudgeParam();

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

        Cir_One_DimensionalInspectedInfo InspectedInfo;
        #endregion

        #region 接口方法


        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.一维多圆测量 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.一维多圆测量 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.一维多圆测量 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";

                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("方法:" + InspectMethType.一维多圆测量 + "_" + baseParam.MethName + "更新路径异常");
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

                inspectParam.MeasureOutputParam = new List<Cir_One_DimensionalMeasureOutputParam> {
                    new Cir_One_DimensionalMeasureOutputParam(true, Cir_One_DimensionalResultDataType.线宽, "线宽"),
                    };

                XmlSerializer xsInspect = new XmlSerializer(typeof(Cir_One_DimensionalInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(Cir_One_DimensionalBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(Cir_One_DimensionalJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    //Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as Cir_One_DimensionalInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as Cir_One_DimensionalJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as Cir_One_DimensionalBaseParam;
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
                    if (inspectParam is Cir_One_DimensionalInspectParam)
                    {
                        this.inspectParam = inspectParam as Cir_One_DimensionalInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is Cir_One_DimensionalJudgeParam)
                    {
                        this.judgeParam = judgeParam as Cir_One_DimensionalJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is Cir_One_DimensionalBaseParam)
                    {
                        this.baseParam = baseParam as Cir_One_DimensionalBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(Cir_One_DimensionalInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(Cir_One_DimensionalJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(Cir_One_DimensionalBaseParam));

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
                case Cir_One_DimensionalInspectParam.ImgChanl.原:
                    ho_dstImg = ho_oriImg.Clone();
                    break;
                case Cir_One_DimensionalInspectParam.ImgChanl.灰:
                    ho_dstImg = dispImgGray.Clone();
                    break;
                case Cir_One_DimensionalInspectParam.ImgChanl.红:
                    ho_dstImg = dispImgRed.Clone();
                    break;
                case Cir_One_DimensionalInspectParam.ImgChanl.绿:
                    ho_dstImg = dispImgGreen.Clone();
                    break;
                case Cir_One_DimensionalInspectParam.ImgChanl.蓝:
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
            double dDisc = -1;

            string sMsg = "";
            HOperatorSet.GenEmptyObj(out ho_UnionContors);
            HOperatorSet.GenEmptyObj(out ho_dstImg);
            try
            {
                if (inspectParam.bisOpenInsp)
                {
                    double pixelValue = inspectSystemParam.CamerePixRatio * inspectParam.MeasureResultScale * inspectParam.dCompensation;
                    for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                    {
                        CryInspectMes mes = inspectResult.CryInspectMes[CryIndex];

                        InspectedInfo = new Cir_One_DimensionalInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        InspectedInfo.RegionColor = regionParam.RegionColor;
                        InspectedInfo.InspectMethType = baseParam.MethType;
                        InspectedInfo.MethsName = baseParam.MethName;
                        InspectedInfo.RegionName = regionParam.RegionName;

                            //要使用映射后的区域进行检测                       

                        HObject measureRegion = mes.AffineRegion;
                        HTuple row, col, phi, Len1, Len2;
                        HOperatorSet.SmallestRectangle2(measureRegion, out row, out col, out phi, out Len1, out Len2);
                        #region 预处理
                        ChoiceImgChanl(img, out ho_dstImg);
                        if (runMode == RunMode.预处理图像显示)
                        {
                            InspectedInfo.PreprocessedImage = ho_dstImg.Clone();
                            inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                            return;
                        }
                        #endregion

                        //输入的图片是reduce后的图片
                        if (Cir_One_Dimensional(ho_dstImg, regionParam, ref mes,out dDisc, out sMsg))
                        {
                            //dDisc = dDisc * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale* inspectParam.MeasureResultScale;
                            dDisc = dDisc * inspectSystemParam.CamerePixRatio  * inspectParam.MeasureResultScale;
                           
                            InspectedInfo.dDisc = dDisc * inspectParam.dCompensation;//结果距离
                            InspectedInfo.dDisc = Math.Round(InspectedInfo.dDisc, inspectParam.nDecimalPlaces);
                            JudgeResult(ref InspectedInfo);
                            foreach (var itemOutput in inspectParam.MeasureOutputParam)
                            {
                                Cir_One_DimensionalMeasureOutputParam rectParam = new Cir_One_DimensionalMeasureOutputParam();
                                switch (itemOutput.DataType)
                                {
                                    case Cir_One_DimensionalResultDataType.线宽:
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

                                    default:
                                        break;
                                }
                            }


                            inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息

                            
                        }
                        else
                        {
                            InspectedInfo.dDisc = 0;
                            JudgeResult(ref InspectedInfo);
                            foreach (var itemOutput in inspectParam.MeasureOutputParam)
                            {
                                Cir_One_DimensionalMeasureOutputParam rectParam = new Cir_One_DimensionalMeasureOutputParam();
                                switch (itemOutput.DataType)
                                {
                                    case Cir_One_DimensionalResultDataType.线宽:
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
            catch (Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError(InspectAbnormal.一维多圆测量异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                    logNet.WriteException(ex);
                }
            }
        }


        /// <summary>
        /// 针对芜湖光罩偏只提取多圆中的一个内圆
        /// </summary>
        /// <param name="ho_Image"></param>
        /// <param name="regionParam"></param>
        /// <param name="inspectCryMes"></param>
        /// <param name="ho_Contours"></param>
        /// <param name="dDistance"></param>
        /// <param name="sMsg"></param>
        /// <returns></returns>
        private bool Cir_One_DimensionalIN(HObject ho_Image, RegionParam regionParam, ref CryInspectMes inspectCryMes,ref DefectRegion processRegion, out HObject ho_Contour, out string sMsg)
        {
            sMsg = "";
            HObject ho_Contours;
            HObject ho_reduceImg, ho_reduceRegionTh, ho_reduceRegionFillUp, ho_reduceRegionFillUpDilation;
           
            HOperatorSet.GenEmptyObj(out ho_Contour);
            HOperatorSet.GenEmptyObj(out ho_Contours);

            HTuple hv_Row, hv_Column;
            HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple();
            HTuple hv_MetrologyCirIndicese;
            HTuple hv_rowCente, hv_colCenter, hv_radius;
            HTuple hv_imgWidth, hv_imgHeight;
            HTuple hv_CircleParameter;

            HOperatorSet.GetImageSize(ho_Image, out hv_imgWidth, out hv_imgHeight);
            HOperatorSet.SmallestCircle(inspectCryMes.AffineRegion.Clone(), out hv_rowCente, out hv_colCenter, out hv_radius);
            HOperatorSet.ReduceDomain(ho_Image, inspectCryMes.AffineRegion, out ho_reduceImg);
            HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
            HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_imgWidth, hv_imgHeight);


           
            try
            {
                if(inspectParam.isOpenOverPaintIN&& inspectParam.emImgChanl!= Cir_One_DimensionalInspectParam.ImgChanl.原)
                {
                    HOperatorSet.Threshold(ho_reduceImg, out ho_reduceRegionTh, inspectParam.ExtractThMinIN, inspectParam.ExtractThMaxIN);
                    HOperatorSet.ClosingCircle(ho_reduceRegionTh, out ho_reduceRegionTh, inspectParam.OverPaintClosingKernalIN);
                    HOperatorSet.FillUp(ho_reduceRegionTh, out ho_reduceRegionFillUp);
                    if(inspectParam.isOpenOverPaintDilationIN)
                    {
                        HOperatorSet.DilationCircle(ho_reduceRegionFillUp, out ho_reduceRegionFillUpDilation, inspectParam.OverPaintDilationKernalIN);
                        HOperatorSet.OverpaintRegion(ho_Image, ho_reduceRegionFillUpDilation, inspectParam.OverPaintThIN,"fill");
                        processRegion.defectRegionInfos.Add(new DefectRegionInfo("内圆喷涂膨胀区域", PreRegionName.测量区域, ho_reduceRegionFillUpDilation.Clone()));
                    }
                    else
                    {
                        HOperatorSet.OverpaintRegion(ho_Image, ho_reduceRegionFillUp, inspectParam.OverPaintThIN, "fill");
                        processRegion.defectRegionInfos.Add(new DefectRegionInfo("内圆喷涂区域", PreRegionName.测量区域, ho_reduceRegionFillUp.Clone()));
                    }

                }
                
                HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, hv_rowCente, hv_colCenter, hv_radius, inspectParam.MeasureLen1, inspectParam.MeasureLen2, inspectParam.MeasureSigma, inspectParam.MeasureThreshold,
                                new HTuple(), new HTuple(), out hv_MetrologyCirIndicese);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "num_instances", inspectParam.MeasureCirNumMax);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "measure_transition", inspectParam.MeasureTransition.ToString());
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "num_measures", inspectParam.calipersNum);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "min_score", inspectParam.MeasureMinScore);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "distance_threshold", inspectParam.FittingPointDiscIn);
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                HOperatorSet.GetMetrologyObjectMeasures(out ho_Contour, hv_MetrologyHandle,
                    hv_MetrologyCirIndicese, "all", out hv_Row, out hv_Column);

                HObject pointXld;
                HOperatorSet.GenCrossContourXld(out pointXld, hv_Row, hv_Column, 3, 90);

                processRegion.defectRegionInfos.Add(new DefectRegionInfo("内圆测量点", PreRegionName.测量区域, pointXld.Clone()));
                pointXld.Dispose();
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("内圆测量区域", PreRegionName.测量区域, ho_Contour.Clone()));

                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_MetrologyCirIndicese, "all", "result_type", "radius", out hv_CircleParameter);



                HOperatorSet.GetMetrologyObjectResultContour(out ho_Contours, hv_MetrologyHandle, "all", "all", 1.5);

                processRegion.defectRegionInfos.Add(new DefectRegionInfo("内圆所有提取区域", PreRegionName.结果区域, ho_Contours.Clone()));

                HOperatorSet.TupleSortIndex(hv_CircleParameter, out hv_Index);

                    if (hv_Index.Length + 1 > inspectParam.ExtractIndex1)
                    {
                        HOperatorSet.SelectObj(ho_Contours, out ho_Contour, hv_Index[inspectParam.ExtractIndex1 - 1] + 1);
                        processRegion.defectRegionInfos.Add(new DefectRegionInfo("内圆结果提取区域", PreRegionName.结果区域, ho_Contour.Clone()));

                    }
                    else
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


        /// <summary>
        /// 针对芜湖光罩偏只提取多圆中的一个外圆
        /// </summary>
        /// <param name="ho_Image"></param>
        /// <param name="regionParam"></param>
        /// <param name="inspectCryMes"></param>
        /// <param name="ho_Contours"></param>
        /// <param name="dDistance"></param>
        /// <param name="sMsg"></param>
        /// <returns></returns>
        private bool Cir_One_DimensionalOUT(HObject ho_Image, RegionParam regionParam, ref CryInspectMes inspectCryMes, ref DefectRegion processRegion, out HObject ho_Contour, out string sMsg)
        {
            sMsg = "";
            HObject ho_reduceImg, ho_reduceRegionTh, ho_reduceRegionFillUp, ho_reduceRegionFillUpDilation;
            HOperatorSet.GenEmptyObj(out ho_Contour);

            HTuple hv_Row, hv_Column;
            HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple();
            HTuple hv_MetrologyCirIndicese;
            HTuple hv_rowCente, hv_colCenter, hv_radius;
            HTuple hv_imgWidth, hv_imgHeight;
            HTuple hv_CircleParameter;

            HOperatorSet.GetImageSize(ho_Image, out hv_imgWidth, out hv_imgHeight);
            HOperatorSet.SmallestCircle(inspectCryMes.AffineRegion.Clone(), out hv_rowCente, out hv_colCenter, out hv_radius);
            HOperatorSet.ReduceDomain(ho_Image, inspectCryMes.AffineRegion, out ho_reduceImg);
            HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
            HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_imgWidth, hv_imgHeight);



            try
            {
                if (inspectParam.isOpenOverPaintOUT && inspectParam.emImgChanl != Cir_One_DimensionalInspectParam.ImgChanl.原)
                {
                    HOperatorSet.Threshold(ho_reduceImg, out ho_reduceRegionTh, inspectParam.ExtractThMinOUT, inspectParam.ExtractThMaxOUT);
                    HOperatorSet.ClosingCircle(ho_reduceRegionTh, out ho_reduceRegionTh, inspectParam.OverPaintClosingKernalOUT);
                    HOperatorSet.FillUp(ho_reduceRegionTh, out ho_reduceRegionFillUp);
                    if (inspectParam.isOpenOverPaintDilationOUT)
                    {
                        HOperatorSet.DilationCircle(ho_reduceRegionFillUp, out ho_reduceRegionFillUpDilation, inspectParam.OverPaintDilationKernalOUT);
                        HOperatorSet.OverpaintRegion(ho_Image, ho_reduceRegionFillUpDilation, inspectParam.OverPaintThOUT, "fill");
                        processRegion.defectRegionInfos.Add(new DefectRegionInfo("外圆喷涂膨胀区域", PreRegionName.测量区域, ho_reduceRegionFillUpDilation.Clone()));
                    }
                    else
                    {
                        HOperatorSet.OverpaintRegion(ho_Image, ho_reduceRegionFillUp, inspectParam.OverPaintThOUT, "fill");
                        processRegion.defectRegionInfos.Add(new DefectRegionInfo("外圆喷涂区域", PreRegionName.测量区域, ho_reduceRegionFillUp.Clone()));
                    }

                }

                //显示提取边缘信息
                //processRegion.defectRegionInfos.Add(new DefectRegionInfo("外圆查找区域", PreRegionName.查找区域, inspectCryMes.AffineRegion.Clone()));

                HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, hv_rowCente, hv_colCenter, hv_radius, inspectParam.MeasureLen1Out, inspectParam.MeasureLen2Out, inspectParam.MeasureSigmaOut, inspectParam.MeasureThresholdOut,
                                new HTuple(), new HTuple(), out hv_MetrologyCirIndicese);

                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "measure_transition", inspectParam.MeasureTransitionOut.ToString());
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "num_measures", inspectParam.calipersNumOut);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "measure_select", inspectParam.MeasureSelectOut.ToString());
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "min_score", inspectParam.MeasureMinScoreOut);
                HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "distance_threshold", inspectParam.FittingPointDiscOut);
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                HOperatorSet.GetMetrologyObjectMeasures(out ho_Contour, hv_MetrologyHandle,
                    hv_MetrologyCirIndicese, "all", out hv_Row, out hv_Column);

                HObject pointXld;
                HOperatorSet.GenCrossContourXld(out pointXld, hv_Row, hv_Column, 3, 90);

                processRegion.defectRegionInfos.Add(new DefectRegionInfo("外圆测量点", PreRegionName.测量区域, pointXld.Clone()));
                pointXld.Dispose();
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("外圆测量区域", PreRegionName.测量区域, ho_Contour.Clone()));

                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_MetrologyCirIndicese, "all", "result_type", "radius", out hv_CircleParameter);

                if (hv_CircleParameter.Length > 0)
                {
                    HOperatorSet.GetMetrologyObjectResultContour(out ho_Contour, hv_MetrologyHandle, "all", "all", 1.5);

                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("外圆结果提取区域", PreRegionName.结果区域, ho_Contour.Clone()));
                }
                else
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


        /// <summary>
        /// 芜湖光罩偏检测
        /// </summary>
        /// <param name="ho_Image"></param>
        /// <param name="regionParam"></param>
        /// <param name="inspectCryMes"></param>
        /// <param name="ho_Contours"></param>
        /// <param name="dDistance"></param>
        /// <param name="sMsg"></param>
        /// <returns></returns>
        private bool Cir_One_Dimensional(HObject ho_Image, RegionParam regionParam, ref CryInspectMes inspectCryMes, out double dDistance, out string sMsg)
        {
            sMsg = "";
            dDistance = 0;
            HObject ho_Contours1, ho_Contours2;
            HObject ho_RegionLine; 
            HOperatorSet.GenEmptyObj(out ho_Contours1);
            HOperatorSet.GenEmptyObj(out ho_Contours2);
            HOperatorSet.GenEmptyObj(out ho_RegionLine);

            HTuple hv_Distance;
            HTuple hv_row1, hv_row2, hv_col1, hv_col2;


            if (inspectParam.isOpenKernal)
            {
                HOperatorSet.Emphasize(ho_Image, out ho_Image, inspectParam.kernal, inspectParam.kernal, 1);
            }
            

            

            DefectRegion processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.一维多圆测量);
            try
            {

                //显示提取边缘信息
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("查找区域", PreRegionName.查找区域, inspectCryMes.AffineRegion.Clone()));

                bool resultFlag1 = false;
                bool resultFlag2 = false ;
                resultFlag1 = Cir_One_DimensionalIN(ho_Image.Clone(), regionParam, ref inspectCryMes, ref processRegion, out ho_Contours1, out sMsg);
                resultFlag2 = Cir_One_DimensionalOUT(ho_Image.Clone(), regionParam, ref inspectCryMes, ref processRegion, out ho_Contours2, out sMsg);

                if(resultFlag1&& resultFlag2)
                {
                    HOperatorSet.DistanceCcMinPoints(ho_Contours1, ho_Contours2, "fast_point_to_segment", out hv_Distance, out hv_row1, out hv_col1, out hv_row2, out hv_col2);

                    if ((hv_Distance.D - 0.000001) < 0)
                    {
                        dDistance = 0;
                        HOperatorSet.ConcatObj(ho_Contours1, ho_Contours2, out ho_Contours1);
                        HOperatorSet.ConcatObj(ho_Contours1, ho_RegionLine, out ho_Contours1);
                        processRegion.defectRegionInfos.Add(new DefectRegionInfo("最终结果区域", PreRegionName.结果区域, ho_Contours1.Clone()));
                    }
                    else
                    {
                        HOperatorSet.GenRegionLine(out ho_RegionLine, hv_row1, hv_col1, hv_row2, hv_col2);
                        HOperatorSet.ConcatObj(ho_Contours1, ho_Contours2, out ho_Contours1);
                        HOperatorSet.ConcatObj(ho_Contours1, ho_RegionLine, out ho_Contours1);
                        HOperatorSet.DistancePp(hv_row1, hv_col1, hv_row2, hv_col2, out hv_Distance);
                        dDistance = hv_Distance.D;
                        processRegion.defectRegionInfos.Add(new DefectRegionInfo("最终结果区域", PreRegionName.结果区域, ho_Contours1.Clone()));
                    }
                    
                }
                else
                {
                    dDistance = -1;
                }



                //添加到结果中
                inspectCryMes.list_CryDefectRegion.Add(processRegion);
            }
            catch (Exception ex)
            {
                inspectCryMes.list_CryDefectRegion.Add(processRegion);
                dDistance = -1;
                sMsg = ex.ToString();
                return false;

            }
            return true;
        }

        /// <summary>
        /// 多圆提取
        /// </summary>
        /// <param name="ho_Image"></param>
        /// <param name="regionParam"></param>
        /// <param name="inspectCryMes"></param>
        /// <param name="ho_Contours"></param>
        /// <param name="dDistance"></param>
        /// <param name="sMsg"></param>
        /// <returns></returns>
        //private bool Cir_One_Dimensional(HObject ho_Image, RegionParam regionParam, ref CryInspectMes inspectCryMes, out HObject ho_Contours, out double dDistance, out string sMsg)
        //{
        //    sMsg = "";
        //    HObject ho_Contours1, ho_Contours2;
        //    HObject ho_RegionLine;
        //    HOperatorSet.GenEmptyObj(out ho_Contours);
        //    HOperatorSet.GenEmptyObj(out ho_Contours1);
        //    HOperatorSet.GenEmptyObj(out ho_Contours2);
        //    HOperatorSet.GenEmptyObj(out ho_RegionLine);


        //    if(inspectParam.isOpenKernal)
        //    {
        //        HOperatorSet.Emphasize(ho_Image, out ho_Image, inspectParam.kernal, inspectParam.kernal, 1);
        //    }
            

        //    dDistance = 0;


        //    HTuple hv_Row, hv_Column;
        //    HTuple hv_MetrologyHandle = new HTuple(), hv_Index = new HTuple(), hv_IndexSelect = new HTuple ();
        //    HTuple hv_MetrologyCirIndicese;
        //    HTuple hv_rowCente, hv_colCenter, hv_radius;
        //    HTuple hv_imgWidth, hv_imgHeight;
        //    HTuple hv_CircleParameter, hv_CircleParameterSelect = new HTuple();
        //    HTuple hv_Distance;
        //    HTuple hv_row1, hv_row2, hv_col1, hv_col2;
        //    HOperatorSet.GetImageSize(ho_Image, out hv_imgWidth, out hv_imgHeight);
        //    HOperatorSet.SmallestCircle(inspectCryMes.AffineRegion.Clone(), out hv_rowCente, out hv_colCenter, out hv_radius);

        //    HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
        //    HOperatorSet.SetMetrologyModelImageSize(hv_MetrologyHandle, hv_imgWidth, hv_imgHeight);


        //    DefectRegion processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.一维多圆测量);
        //    try
        //    {
               
        //        //显示提取边缘信息
        //        processRegion.defectRegionInfos.Add(new DefectRegionInfo("查找区域", PreRegionName.查找区域, inspectCryMes.AffineRegion.Clone()));

        //        HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, hv_rowCente, hv_colCenter, hv_radius, inspectParam.MeasureLen1, inspectParam.MeasureLen2, inspectParam.MeasureSigma, inspectParam.MeasureThreshold,
        //                        new HTuple(), new HTuple(), out hv_MetrologyCirIndicese);
        //        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "num_instances", inspectParam.MeasureCirNumMax);
        //        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "measure_transition", "all");
        //        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "min_score", inspectParam.MeasureMinScore);
        //        HOperatorSet.SetMetrologyObjectParam(hv_MetrologyHandle, hv_MetrologyCirIndicese, "distance_threshold", 5);
        //        HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

        //        HOperatorSet.GetMetrologyObjectMeasures(out ho_Contours, hv_MetrologyHandle,
        //            hv_MetrologyCirIndicese, "all", out hv_Row, out hv_Column);

        //        HObject pointXld;
        //        HOperatorSet.GenCrossContourXld(out pointXld ,hv_Row, hv_Column, 3, 90);

        //        processRegion.defectRegionInfos.Add(new DefectRegionInfo("测量点", PreRegionName.测量区域, pointXld.Clone()));
        //        pointXld.Dispose();
        //        processRegion.defectRegionInfos.Add(new DefectRegionInfo("测量区域", PreRegionName.测量区域, ho_Contours.Clone()));

        //        HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, hv_MetrologyCirIndicese, "all", "result_type", "radius", out hv_CircleParameter);

                

        //        HOperatorSet.GetMetrologyObjectResultContour(out ho_Contours, hv_MetrologyHandle, "all", "all", 1.5);


        //        if (hv_CircleParameter.Length >= inspectParam.MeasureCirNum)
        //        {
        //            HOperatorSet.TupleSortIndex(hv_CircleParameter, out hv_Index);

        //            if ((hv_Index.Length + 1 > inspectParam.ExtractIndex1) && (hv_Index.Length + 1 > inspectParam.ExtractIndex2))
        //            {
        //                HOperatorSet.SelectObj(ho_Contours, out ho_Contours1, hv_Index[inspectParam.ExtractIndex1 - 1] + 1);
        //                HOperatorSet.SelectObj(ho_Contours, out ho_Contours2, hv_Index[inspectParam.ExtractIndex2 - 1] + 1);

        //                HOperatorSet.DistanceCcMinPoints(ho_Contours1, ho_Contours2, "fast_point_to_segment", out hv_Distance, out hv_row1, out hv_col1, out hv_row2, out hv_col2);
        //                if((hv_Distance.D - 0.000001) < 0)
        //                {
        //                    dDistance = 0;
        //                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域", PreRegionName.结果区域, ho_Contours.Clone()));
        //                }
        //                else
        //                {
        //                    HOperatorSet.GenRegionLine(out ho_RegionLine, hv_row1, hv_col1, hv_row2, hv_col2);
        //                    HOperatorSet.ConcatObj(ho_Contours, ho_RegionLine, out ho_Contours);
        //                    HOperatorSet.DistancePp(hv_row1, hv_col1, hv_row2, hv_col2, out hv_Distance);
        //                    dDistance = hv_Distance.D;
        //                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域", PreRegionName.结果区域, ho_Contours.Clone()));
        //                }

                       
        //            }
        //            else
        //            {
        //                dDistance = 0;
        //            }
        //        }
        //        else
        //        {
        //            dDistance = 0;
        //            //return false;
        //        }
        //        //添加到结果中
        //        inspectCryMes.list_CryDefectRegion.Add(processRegion);
        //    }
        //    catch (Exception ex)
        //    {
        //        inspectCryMes.list_CryDefectRegion.Add(processRegion);
        //        sMsg = ex.ToString();
        //        return false;

        //    }
        //    return true;
        //}


        private bool JudgeResult(ref Cir_One_DimensionalInspectedInfo InspectedInfo)
        {
            //长卡控
            if (judgeParam.isDistJudge == true)
            {
                if (InspectedInfo.dDisc >= judgeParam.distJudgeMin && InspectedInfo.dDisc <= judgeParam.distJudgeMax)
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

            return true;
        }
    }

    public class Cir_One_DimensionalBaseParam : BaseParam
    {

    }

    public class Cir_One_DimensionalInspectParam : InspectParam
    {
        //边缘排序方式
        public enum EdgesSortMode
        {
            row,
            column,
        }
        public enum Interpolation
        {
            nearest_neighbor,
            bicubic,
            bilinear,
        }
        public enum ImgChanl
        {
            原,
            灰,
            红,
            绿,
            蓝,
        }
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
        public int FuctionMode = 0;
        private bool isOpenInsp = true;
        private double Compensation = 1.0;
        private int DecimalPlaces = 3;
        private bool bisOpenKernal = true;
        private int nkernal = 11;
        private ImgChanl imgChanl = ImgChanl.灰;



        //内圆部分参数
        public double Sigma = 1.5;
        public EdgesSortMode SortEdgesMode = EdgesSortMode.row;
        public Interpolation interpolation = Interpolation.nearest_neighbor;
        
        private emTypeMeasureTransition measureTransition = emTypeMeasureTransition.negative;//极性

        private int nMeasureLen1 = 70;                                                  //测量矩形框长度
        private int nMeasureLen2 = 10;                                                   //测量矩形框宽度
        private int nMeasureThreshold = 5;                                             //测量阈值
        private double dMeasureSigma = 1;                                               //测量sigma
        private int nMeasureCirNum = 1;
        private int nMeasureCirNumMax = 4;
        private double dMeasureMinScore = 0.5;                                          //拟合分值
        private int nExtractIndex1 = 1;
        private int nExtractIndex2 = 2;
        private int nCalipersNum = 16;                                                  //卡尺数量
        private int nFittingPointDiscIn = 5;
        //内圆喷涂参数
        private bool bisOpenOverPaintIN = false;
        private int nExtractThMinIN = 180;
        private int nExtractThMaxIN = 255;
        private int nOverPaintThIN = 0;
        private int nOverPaintClosingKernalIN = 7;

        private bool bisOpenOverPaintDilationIN = false;
        private int nOverPaintDilationKernalIN = 7;




        //外圆部分参数
        private emTypleMeasureSelect measureSelectOut = emTypleMeasureSelect.first;          //选择使用边缘
        private emTypeMeasureTransition measureTransitionOut = emTypeMeasureTransition.negative;//极性
        private int nMeasureLen1Out = 20;                                                  //测量矩形框长度
        private int nMeasureLen2Out = 10;                                                   //测量矩形框宽度
        private int nMeasureThresholdOut = 9;                                             //测量阈值
        private double dMeasureSigmaOut = 1.5;                                               //测量sigma
        private double dMeasureMinScoreOut = 0.7;                                          //拟合分值
        private int nCalipersNumOut = 16;                                                  //卡尺数量
        private int nFittingPointDiscOut = 2;


        //外圆喷涂参数
        private bool bisOpenOverPaintOUT = false;
        private int nExtractThMinOUT = 180;
        private int nExtractThMaxOUT = 255;
        private int nOverPaintThOUT = 0;
        private int nOverPaintClosingKernalOUT = 7;

        private bool bisOpenOverPaintDilationOUT = false;
        private int nOverPaintDilationKernalOUT = 7;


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
        [System.ComponentModel.CategoryAttribute("公共参数信息"), System.ComponentModel.DisplayName("系统结果参数倍率")]
        public double MeasureResultScale { get; set; } = 1000;
        [CategoryAttribute("公共参数信息"), DisplayName("图像通道")]
        public ImgChanl emImgChanl
        {
            get { return imgChanl; }
            set { imgChanl = value; }
        }
        [Category("公共滤波参数信息"), DisplayName("是否开启滤波")]
        public bool isOpenKernal
        {
            get { return bisOpenKernal; }
            set { bisOpenKernal = value; }
        }

        [Category("公共滤波参数信息"), DisplayName("滤波强度值")]
        public int kernal
        {
            get { return nkernal; }
            set { if (value >= 2) nkernal = value; }
        }


        [Category("内圆喷涂过滤方法参数"), DisplayName("是否开启喷涂过滤")]
        public bool isOpenOverPaintIN
        {
            get { return bisOpenOverPaintIN; }
            set { bisOpenOverPaintIN = value; }
        }
        [Category("内圆喷涂过滤方法参数"), DisplayName("喷涂区域灰度范围最小值")]
        public int ExtractThMinIN
        {
            get { return nExtractThMinIN; }
            set { if(value>=0&&value<=255) nExtractThMinIN = value; }
        }
        [Category("内圆喷涂过滤方法参数"), DisplayName("喷涂区域灰度范围最大值")]
        public int ExtractThMaxIN
        {
            get { return nExtractThMaxIN; }
            set { if (value >= 0 && value <= 255) nExtractThMaxIN = value; }
        }
        [Category("内圆喷涂过滤方法参数"), DisplayName("喷涂灰度值")]
        public int OverPaintThIN
        {
            get { return nOverPaintThIN; }
            set { nOverPaintThIN = value; }
        }
        [Category("内圆喷涂过滤方法参数"), DisplayName("喷涂区域闭运算强度值")]
        public int OverPaintClosingKernalIN
        {
            get { return nOverPaintClosingKernalIN; }
            set { if(value>2) nOverPaintClosingKernalIN = value; }
        }


        [Category("内圆喷涂过滤方法后膨胀参数"), DisplayName("是否开启喷涂过滤后膨胀")]
        public bool isOpenOverPaintDilationIN
        {
            get { return bisOpenOverPaintDilationIN; }
            set { bisOpenOverPaintDilationIN = value; }
        }
        [Category("内圆喷涂过滤方法后膨胀参数"), DisplayName("膨胀强度值")]
        public int OverPaintDilationKernalIN
        {
            get { return nOverPaintDilationKernalIN; }
            set { if(value>2) nOverPaintDilationKernalIN = value; }
        }


        ////内圆部分参数

        //[Category("内圆测量方法参数"), DisplayName("测量圆拟合个数")]
        //public int MeasureCirNum
        //{
        //    get { return nMeasureCirNum; }
        //    set { if (value >= 2)
        //        {
        //            nMeasureCirNum = value;
        //        }
        //        else
        //        {
        //            nMeasureCirNum = 2;
        //        }
        //         }
        //}
        [Category("内圆测量方法参数"), DisplayName("最大提取圆个数")]
        public int MeasureCirNumMax
        {
            get { return nMeasureCirNumMax; }
            set { if (value >= 1)
                {
                    nMeasureCirNumMax = value;
                }
                else {
                    nMeasureCirNumMax = 1;
                }


                     }
        }

        [Category("内圆测量方法参数"), DisplayName("测量框长度")]
        public int MeasureLen1
        {
            get { return nMeasureLen1; }
            set { if (value >= 1 && value <= 511) nMeasureLen1 = value; }
        }
        [Category("内圆测量方法参数"), DisplayName("测量框宽度")]
        public int MeasureLen2
        {
            get { return nMeasureLen2; }
            set { if (value >= 1 && value <= 511) nMeasureLen2 = value; }
        }

       
        [Category("内圆测量方法参数"), DisplayName("测量Sigma")]
        public double MeasureSigma
        {
            get { return dMeasureSigma; }
            set { if (value >= 0.4 && value <= 100) dMeasureSigma = value; }
        }
        [Category("内圆测量方法参数"), DisplayName("测量灰阶")]
        public int MeasureThreshold
        {
            get { return nMeasureThreshold; }
            set { if (value >= 1 && value <= 255) nMeasureThreshold = value; }
        }
        [Category("内圆测量方法参数"), DisplayName("拟合最小分值")]
        public double MeasureMinScore
        {
            get { return dMeasureMinScore; }
            set { if (value > 0 || value < 1) dMeasureMinScore = value; }
        }
        [Category("内圆测量方法参数"), DisplayName("拟合点距离范围")]
        public int FittingPointDiscIn
        {
            get { return nFittingPointDiscIn; }
            set { if (value >= 1 && value <= 255) nFittingPointDiscIn = value; }
        }
        [Category("内圆测量方法参数"), DisplayName("提取第一个圆顺序")]
        public int ExtractIndex1
        {
            get { return nExtractIndex1; }
            set { if (value > 0) nExtractIndex1 = value; }
        }
        //[Category("内圆测量方法参数"), DisplayName("提取第二个圆顺序")]
        //public int ExtractIndex2
        //{
        //    get { return nExtractIndex2; }
        //    set { if (value > 0) nExtractIndex2 = value; }
        //}
        [Category("内圆测量方法参数"), DisplayName("极性")]
        public emTypeMeasureTransition MeasureTransition
        {
            get { return measureTransition; }
            set { measureTransition = value; }
        }
        [Category("内圆测量方法参数"), DisplayName("卡尺数量")]
        public  int calipersNum
        {
            get { return nCalipersNum; }
            set { nCalipersNum = value; }
        }




        //外圆部分参数

        [Category("外圆测量方法参数"), DisplayName("边缘选择")]
        public emTypleMeasureSelect MeasureSelectOut
        {
            get { return measureSelectOut; }
            set { measureSelectOut = value; }
        }

        [Category("外圆测量方法参数"), DisplayName("极性")]
        public emTypeMeasureTransition MeasureTransitionOut
        {
            get { return measureTransitionOut; }
            set { measureTransitionOut = value; }
        }

        [Category("外圆测量方法参数"), DisplayName("测量框长度")]
        public int MeasureLen1Out
        {
            get { return nMeasureLen1Out; }
            set { if (value >= 1 && value <= 511) nMeasureLen1Out = value; }
        }
        [Category("外圆测量方法参数"), DisplayName("测量框宽度")]
        public int MeasureLen2Out
        {
            get { return nMeasureLen2Out; }
            set { if (value >= 1 && value <= 511) nMeasureLen2Out = value; }
        }


        [Category("外圆测量方法参数"), DisplayName("测量Sigma")]
        public double MeasureSigmaOut
        {
            get { return dMeasureSigmaOut; }
            set { if (value >= 0.4 && value <= 100) dMeasureSigmaOut = value; }
        }
        [Category("外圆测量方法参数"), DisplayName("测量灰阶")]
        public int MeasureThresholdOut
        {
            get { return nMeasureThresholdOut; }
            set { if (value >= 1 && value <= 255) nMeasureThresholdOut = value; }
        }
        [Category("外圆测量方法参数"), DisplayName("拟合点距离范围")]
        public int FittingPointDiscOut
        {
            get { return nFittingPointDiscOut; }
            set { if (value >= 1 && value <= 255) nFittingPointDiscOut = value; }
        }
        [Category("外圆测量方法参数"), DisplayName("拟合最小分值")]
        public double MeasureMinScoreOut
        {
            get { return dMeasureMinScoreOut; }
            set { if (value > 0 || value < 1) dMeasureMinScoreOut = value; }
        }
        [Category("外圆测量方法参数"), DisplayName("卡尺数量")]
        public int calipersNumOut
        {
            get { return nCalipersNumOut; }
            set { nCalipersNumOut = value; }
        }


        [Category("外圆喷涂过滤方法参数"), DisplayName("是否开启喷涂过滤")]
        public bool isOpenOverPaintOUT
        {
            get { return bisOpenOverPaintOUT; }
            set { bisOpenOverPaintOUT = value; }
        }
        [Category("外圆喷涂过滤方法参数"), DisplayName("喷涂区域灰度范围最小值")]
        public int ExtractThMinOUT
        {
            get { return nExtractThMinOUT; }
            set { if (value >= 0 && value <= 255) nExtractThMinOUT = value; }
        }
        [Category("外圆喷涂过滤方法参数"), DisplayName("喷涂区域灰度范围最大值")]
        public int ExtractThMaxOUT
        {
            get { return nExtractThMaxOUT; }
            set { if (value >= 0 && value <= 255) nExtractThMaxOUT = value; }
        }
        [Category("外圆喷涂过滤方法参数"), DisplayName("喷涂灰度值")]
        public int OverPaintThOUT
        {
            get { return nOverPaintThOUT; }
            set { nOverPaintThOUT = value; }
        }
        [Category("外圆喷涂过滤方法参数"), DisplayName("喷涂区域闭运算强度值")]
        public int OverPaintClosingKernalOUT
        {
            get { return nOverPaintClosingKernalOUT; }
            set { if (value > 2) nOverPaintClosingKernalOUT = value; }
        }


        [Category("外圆喷涂过滤方法后膨胀参数"), DisplayName("是否开启喷涂过滤后膨胀")]
        public bool isOpenOverPaintDilationOUT
        {
            get { return bisOpenOverPaintDilationOUT; }
            set { bisOpenOverPaintDilationOUT = value; }
        }
        [Category("外圆喷涂过滤方法后膨胀参数"), DisplayName("膨胀强度值")]
        public int OverPaintDilationKernalOUT
        {
            get { return nOverPaintDilationKernalOUT; }
            set { if (value > 2) nOverPaintDilationKernalOUT = value; }
        }



        [Category("测量输出项"), DisplayName("配置输出项")]
        public List<Cir_One_DimensionalMeasureOutputParam> MeasureOutputParam { get; set; } = new List<Cir_One_DimensionalMeasureOutputParam>();


    }

    public class Cir_One_DimensionalJudgeParam : JudgeParam
    {
        //public int JudgeMode { get; set; }
        public bool isDistJudge = false;
        public double distJudgeMin = 0;
        public double distJudgeMax = 1;
        [Category("圆距卡控参数"), DisplayName("是否卡控")]
        public bool IsDistJudge
        {
            get { return isDistJudge; }
            set { isDistJudge = value; }
        }
        [Category("圆距卡控参数"), DisplayName("最小值")]
        public double DistJudgeMin
        {
            get { return distJudgeMin; }
            set { distJudgeMin = value; }
        }
        [Category("圆距卡控参数"), DisplayName("最大值")]
        public double DistJudgeMax
        {
            get { return distJudgeMax; }
            set { distJudgeMax = value; }
        }
    }
 
    //量测方法输出参数配置
    public class Cir_One_DimensionalMeasureOutputParam:MeasureOutputParam
    {
        public Cir_One_DimensionalMeasureOutputParam() { }
        public Cir_One_DimensionalMeasureOutputParam(bool isoutput, Cir_One_DimensionalResultDataType type, string outNmae)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
        }
        public Cir_One_DimensionalMeasureOutputParam(bool isoutput, Cir_One_DimensionalResultDataType type, string outNmae, double data, JudgeResultType judgeResult)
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
        public Cir_One_DimensionalResultDataType DataType { get; set; } = Cir_One_DimensionalResultDataType.线宽;
        [Category("一维多圆测量输出项"), DisplayName("输出项名称")]
        public string StrOutName { get; set; } = "线宽";
        [Category("一维多圆测量输出项"), DisplayName("标准值")]
        public double StandardValue { get; set; } = 0;
        [Browsable(false)]
        public double DataValue = 0;//数据
        [Browsable(false)]
        public JudgeResultType JudgeResult = JudgeResultType.None;
    }
    public class Cir_One_DimensionalInspectedInfo : CryInspectedInfo
    {
        public Cir_One_DimensionalInspectedInfo(string regionName, string methName, InspectMethType inspectMethType) : base(regionName, methName, inspectMethType)
        {
            ;
        }
        /// <summary>
        /// 区域颜色
        /// </summary>
        public Color RegionColor;

        public double dDisc = -1;

        //public double dMinWorldDist = -1;
        //public double dMaxWorldDist = -1;
        //检测的输出项
        public List<Cir_One_DimensionalMeasureOutputParam> list_OutputData = new List<Cir_One_DimensionalMeasureOutputParam>();
        //判断结果
        public JudgeResultType strDiscAnalyResult = JudgeResultType.None;
        public HObject PreprocessedImage = null;

    }
    //结果的枚举类型
    public enum Cir_One_DimensionalResultDataType
    {
        线宽,

    }
}





namespace Measurement.Inspect.InspectMeths
{
    class Meth_Cir_One_Dimensional
    {
    }
}
