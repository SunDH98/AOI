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

    public class Meth_Line_One_Dimensional : CowInspectMethInterface
    {
        public Meth_Line_One_Dimensional(string regionDir, string methName, LogNetD.ILogNet logNet = null)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.一维线宽检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.一维线宽检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.一维线宽检测 + "_" + methName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = regionDir + "\\" + InspectMethType.一维线宽检测 + "_" + methName;
                baseParam.MethType = InspectMethType.一维线宽检测;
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
                    //baseParam.MethType = InspectMethType.一维线宽检测;
                    //baseParam.MethName = methName;
                    //initStatus = InitStatus.检测方法初始化异常;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                if (this.logNet != null)
                {
                    logNet.WriteError("方法:" + InspectMethType.一维线宽检测.ToString() + "_" + methName + "初始化失败");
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

        public Line_One_DimensionalBaseParam baseParam = new Line_One_DimensionalBaseParam();
        public Line_One_DimensionalInspectParam inspectParam = new Line_One_DimensionalInspectParam();
        public Line_One_DimensionalJudgeParam judgeParam = new Line_One_DimensionalJudgeParam();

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

        Line_One_DimensionalInspectedInfo InspectedInfo;
        #endregion

        #region 接口方法


        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.一维线宽检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.一维线宽检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.一维线宽检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";

                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("方法:" + InspectMethType.一维线宽检测 + "_" + baseParam.MethName + "更新路径异常");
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

                inspectParam.MeasureOutputParam = new List<Line_One_DimensionalMeasureOutputParam> {
                    new Line_One_DimensionalMeasureOutputParam(true, Line_One_DimensionalResultDataType.线宽, "线宽"),
                    };

                XmlSerializer xsInspect = new XmlSerializer(typeof(Line_One_DimensionalInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(Line_One_DimensionalBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(Line_One_DimensionalJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    //Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as Line_One_DimensionalInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as Line_One_DimensionalJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as Line_One_DimensionalBaseParam;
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
                    if (inspectParam is Line_One_DimensionalInspectParam)
                    {
                        this.inspectParam = inspectParam as Line_One_DimensionalInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is Line_One_DimensionalJudgeParam)
                    {
                        this.judgeParam = judgeParam as Line_One_DimensionalJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is Line_One_DimensionalBaseParam)
                    {
                        this.baseParam = baseParam as Line_One_DimensionalBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(Line_One_DimensionalInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(Line_One_DimensionalJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(Line_One_DimensionalBaseParam));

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
        public void ChoiceImgChanl(HObject ho_oriImg,out HObject ho_dstImg)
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

            switch(inspectParam.emImgChanl)
            {
                case Line_One_DimensionalInspectParam.ImgChanl.原:
                    ho_dstImg = ho_oriImg.Clone();
                    break;
                case Line_One_DimensionalInspectParam.ImgChanl.灰:
                    ho_dstImg = dispImgGray.Clone();
                    break;
                case Line_One_DimensionalInspectParam.ImgChanl.红:
                    ho_dstImg = dispImgRed.Clone();
                    break;
                case Line_One_DimensionalInspectParam.ImgChanl.绿:
                    ho_dstImg = dispImgGreen.Clone();
                    break;
                case Line_One_DimensionalInspectParam.ImgChanl.蓝:
                    ho_dstImg = dispImgBlue.Clone();
                    break;

                default:
                    ho_dstImg = ho_oriImg.Clone();
                    break;
            }
            dispImgRed.Dispose(); dispImgGreen.Dispose(); dispImgBlue.Dispose(); dispImgGray.Dispose();
        }


        public void SelectResultType(ref List<double> list_dResultDiscs, out double dResultDiscs)
        {
            dResultDiscs = -1;
            HTuple hv_dResultDiscs = new HTuple();
            HTuple hv_dResultDiscTemp = new HTuple();


            if(inspectParam.ResultValueType == Line_One_DimensionalInspectParam.emResultValueType.差值)
            {
                if(list_dResultDiscs.Count>=2)
                {
                    dResultDiscs = Math.Abs(list_dResultDiscs[0] - list_dResultDiscs[1]);
                    
                }
                return;
            }

            for (int i = 0;i< list_dResultDiscs.Count;i++)
            {
                if (i == 0)
                    hv_dResultDiscs = list_dResultDiscs[i];
                else
                {
                    hv_dResultDiscTemp = list_dResultDiscs[i];
                    HOperatorSet.TupleConcat(hv_dResultDiscs, hv_dResultDiscTemp, out hv_dResultDiscs);
                }
       
            }
           switch(inspectParam.ResultValueType)
            {
                case Line_One_DimensionalInspectParam.emResultValueType.最大值:
                    dResultDiscs = hv_dResultDiscs.TupleMax().D;
                    break;
                case Line_One_DimensionalInspectParam.emResultValueType.最小值:
                    dResultDiscs = hv_dResultDiscs.TupleMin().D;
                    break;
                case Line_One_DimensionalInspectParam.emResultValueType.中值:
                    dResultDiscs = hv_dResultDiscs.TupleMedian().D;
                    break;
                case Line_One_DimensionalInspectParam.emResultValueType.均值:
                    dResultDiscs = hv_dResultDiscs.TupleMean().D;
                    break;

                default:
                    break;
            }

        }

        private void SuperEnhanced(HObject ho_img, out HObject ho_dstImg)
        {
            HObject imgRed, imgGreen, imgBlue;
            HObject region, region2, Highpass, Emphasize1, Emphasize2, closingRegion;
            HOperatorSet.GenEmptyObj(out ho_dstImg);

            HOperatorSet.GenEmptyObj(out imgRed);
            HOperatorSet.GenEmptyObj(out imgGreen);
            HOperatorSet.GenEmptyObj(out imgBlue);



            HOperatorSet.HighpassImage(ho_img, out Highpass, inspectParam.highpasskernal, inspectParam.highpasskernal);

            HOperatorSet.Emphasize(Highpass, out Emphasize1, 200, 200, 3);



            HOperatorSet.Decompose3(Emphasize1, out imgRed, out imgGreen, out imgBlue);
            HOperatorSet.Emphasize(imgRed, out Emphasize2, 400, 400, 2);
            HOperatorSet.Threshold(Emphasize2, out region, 220, 255);
            //HOperatorSet.ClosingCircle(region, out region2, 3);
            HOperatorSet.OverpaintRegion(imgRed, region, 255, "fill");
            HOperatorSet.Threshold(imgRed, out region2, 0, 254);
            HOperatorSet.ClosingCircle(region2, out closingRegion, 2.5);
            HOperatorSet.OverpaintRegion(imgRed, closingRegion, 0, "fill");
            ho_dstImg = imgRed.Clone();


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

            HObject ho_dstImg, ho_SuperEnhancedImg;

            double dDisc = -1;
            string sMsg = "";

            HOperatorSet.GenEmptyObj(out ho_dstImg);
            HOperatorSet.GenEmptyObj(out ho_SuperEnhancedImg);

            try
            {
                ho_dstImg = img.Clone();

                if (inspectParam.bisOpenInsp)
                {
                    double pixelValue = inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.dCompensation;
                    for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                    {
                        CryInspectMes mes = inspectResult.CryInspectMes[CryIndex];

                        InspectedInfo = new Line_One_DimensionalInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        InspectedInfo.RegionColor = regionParam.RegionColor;
                        InspectedInfo.InspectMethType = baseParam.MethType;
                        InspectedInfo.MethsName = baseParam.MethName;
                        InspectedInfo.RegionName = regionParam.RegionName;

                        if (inspectParam.bisOpenInspectRegions)
                        {
                           
                            if (inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins.Count > 0)
                            {
                                List<double> list_dResultDiscs = new List<double>();

                                #region 预处理
                                ho_dstImg = img.Clone();
                                if (inspectParam.isOpenhighpass)
                                {
                                    HOperatorSet.HighpassImage(ho_dstImg, out ho_dstImg, inspectParam.highpasskernal, inspectParam.highpasskernal);
                                }

                                if (inspectParam.isOpenKernal)
                                {
                                    HOperatorSet.Emphasize(ho_dstImg, out ho_dstImg, inspectParam.kernal, inspectParam.kernal, inspectParam.Factor);
                                }

                                ChoiceImgChanl(ho_dstImg, out ho_dstImg);
                                if (runMode == RunMode.预处理图像显示)
                                {
                                    InspectedInfo.PreprocessedImage = ho_dstImg.Clone();
                                    inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                                    return;
                                }
                                #endregion
                                for (int i = 0; i < inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins.Count; i++)
                                {

                                    Line_One_Dimensionals(ho_dstImg, regionParam, inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins[i].AffineRegion ,inspectResult.CryInspectMes[CryIndex].cryInspectMesRegioins[i].RegionName, ref mes, ref list_dResultDiscs, out  sMsg);
                                    if (list_dResultDiscs.Count > i)
                                    {
                                        if (list_dResultDiscs[i] * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale < inspectParam.LengthTrigger)
                                        {
                                            SuperEnhanced(img, out ho_SuperEnhancedImg);
                                            Line_One_Dimensional(ho_SuperEnhancedImg, regionParam, ref mes, out dDisc, out sMsg);
                                            list_dResultDiscs[i] = dDisc;
                                        }
                                    }
                                }
                                if(list_dResultDiscs.Count>0)
                                {
                                    SelectResultType(ref list_dResultDiscs, out dDisc);
                                    //dDisc = dDisc * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.MeasureResultScale;
                                    dDisc = dDisc * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale;
                                    InspectedInfo.dDisc = dDisc * inspectParam.dCompensation;//结果距离
                                    InspectedInfo.dDisc = Math.Round(InspectedInfo.dDisc, inspectParam.nDecimalPlaces);                                   
                                }
                                else
                                {
                                    InspectedInfo.dDisc = 0;
                                    InspectedInfo.dDisc = Math.Round(InspectedInfo.dDisc, inspectParam.nDecimalPlaces);
                                }
                                JudgeResult(ref InspectedInfo);
                                foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                {
                                    Line_One_DimensionalMeasureOutputParam rectParam = new Line_One_DimensionalMeasureOutputParam();
                                    rectParam.pixelValue = pixelValue;
                                    switch (itemOutput.DataType)
                                    {
                                        case Line_One_DimensionalResultDataType.线宽:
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
                                                InspectedInfo.list_OutputData.Add(rectParam);
                                            }
                                            break;

                                        default:
                                            break;
                                    }
                                }
                                inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                                //检测晶粒信息
                                inspectResult.CryInspectMes[CryIndex] = mes;
                            }


                        }
                        else
                        {
                            #region 预处理
                            if (inspectParam.isOpenhighpass)
                            {
                                HOperatorSet.HighpassImage(ho_dstImg, out ho_dstImg, inspectParam.highpasskernal, inspectParam.highpasskernal);
                            }
                            
                            if (inspectParam.isOpenKernal)
                            {
                                HOperatorSet.Emphasize(ho_dstImg, out ho_dstImg, inspectParam.kernal, inspectParam.kernal, inspectParam.Factor);
                            }
                            
                            ChoiceImgChanl(ho_dstImg, out ho_dstImg);
                            if (runMode == RunMode.预处理图像显示)
                            {
                                InspectedInfo.PreprocessedImage = ho_dstImg.Clone();
                                inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                                return;
                            }
                            #endregion

                            //HObject region;

                            //HOperatorSet.Threshold(ho_dstImg, out region, 1, 255);

                            //HOperatorSet.OverpaintRegion(ho_dstImg, region, 255, "fill");


                            //输入的图片是reduce后的图片
                            if (Line_One_Dimensional(ho_dstImg, regionParam, ref mes, out dDisc, out sMsg))
                            {
                                if (dDisc * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale < inspectParam.LengthTrigger)
                                {
                                    SuperEnhanced(img, out ho_SuperEnhancedImg);
                                    Line_One_Dimensional(ho_SuperEnhancedImg, regionParam, ref mes, out dDisc, out sMsg);

                                }
                                //dDisc = dDisc * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale * inspectParam.MeasureResultScale;
                                dDisc = dDisc * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale;


                                InspectedInfo.dDisc = dDisc * inspectParam.dCompensation;//结果距离

                                InspectedInfo.dDisc = Math.Round(InspectedInfo.dDisc, inspectParam.nDecimalPlaces);
                                JudgeResult(ref InspectedInfo);
                                foreach (var itemOutput in inspectParam.MeasureOutputParam)
                                {
                                    Line_One_DimensionalMeasureOutputParam rectParam = new Line_One_DimensionalMeasureOutputParam();
                                    rectParam.pixelValue = pixelValue;
                                    switch (itemOutput.DataType)
                                    {
                                        case Line_One_DimensionalResultDataType.线宽:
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
                                    Line_One_DimensionalMeasureOutputParam rectParam = new Line_One_DimensionalMeasureOutputParam();
                                    switch (itemOutput.DataType)
                                    {
                                        case Line_One_DimensionalResultDataType.线宽:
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
                
                ho_dstImg.Dispose();
            }
            catch (Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError(InspectAbnormal.一维线宽检测异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                    logNet.WriteException(ex);
                    ho_dstImg.Dispose();
                }
            }
        }



        private bool Line_One_Dimensionals(HObject ho_Image, RegionParam regionParam, HObject ho_inspectRegion, string regionName, ref CryInspectMes inspectCryMes,ref List<double> dDistances, out string sMsg)
        {
            sMsg = "";
            HObject ho_Contours = null;
            HOperatorSet.GenEmptyObj(out ho_Contours);
            double dDistance = 0;
            HTuple hv_measureHandle;
            HTuple hv_row, hv_col, hv_phi, hv_Len1, hv_Len2;
            HTuple hv_imgWidth, hv_imgHeight;
            HTuple hv_rowEdge, hv_colEdge, hv_rowEdgeMask, hv_colEdgeMask;
            HTuple hv_amplitude, hv_absamplitude, hv_absamplitudeConst, hv_absamplitudeGreater, hv_absamplitudeMask, hv_distanceAll, hv_distanceAllSelect = null;
            HTuple hv_sum = 0, hv_Index;
            HOperatorSet.GetImageSize(ho_Image, out hv_imgWidth, out hv_imgHeight);
            HOperatorSet.SmallestRectangle2(ho_inspectRegion.Clone(), out hv_row, out hv_col, out hv_phi, out hv_Len1, out hv_Len2);

            try
            {
                DefectRegion processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.一维线宽检测);
                //显示提取边缘信息
                processRegion.defectRegionInfos.Add(new DefectRegionInfo(regionName + "查找区域", PreRegionName.查找区域, ho_inspectRegion.Clone()));
                HOperatorSet.GenMeasureRectangle2(hv_row, hv_col, hv_phi, hv_Len1, hv_Len2, hv_imgWidth, hv_imgHeight, inspectParam.emInterpolation.ToString
                    (), out hv_measureHandle);
                string strTran = "all";
                string strSelect = "all";

                switch (inspectParam.MeasureTransition)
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
                switch (inspectParam.MeasureSelect)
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
                HOperatorSet.MeasurePos(ho_Image, hv_measureHandle, inspectParam.dSigma, inspectParam.MeasureThreshold, strTran, strSelect, out hv_rowEdge, out hv_colEdge, out hv_amplitude, out hv_distanceAll);


                HOperatorSet.GenRegionPoints(out ho_Contours, hv_rowEdge, hv_colEdge);
                //processRegion.defectRegionInfos.Add(new DefectRegionInfo("过滤前测量区域", PreRegionName.中间过程区域, ho_Contours.Clone()));
                HOperatorSet.TupleAbs(hv_amplitude, out hv_absamplitude);

                HOperatorSet.TupleGenConst(hv_absamplitude.Length, inspectParam.nextThreshold, out hv_absamplitudeConst);
                HOperatorSet.TupleGreaterElem(hv_absamplitude, hv_absamplitudeConst, out hv_absamplitudeGreater);

                HOperatorSet.TupleSelectMask(hv_absamplitude, hv_absamplitudeGreater, out hv_absamplitudeMask);
                HOperatorSet.TupleSelectMask(hv_rowEdge, hv_absamplitudeGreater, out hv_rowEdgeMask);
                HOperatorSet.TupleSelectMask(hv_colEdge, hv_absamplitudeGreater, out hv_colEdgeMask);
                #region old
                //for (int i = 0; i < hv_absamplitudeGreater.Length; i++)
                //{


                //    if (i - 1 < 0)
                //    {
                //        continue;
                //    }

                //    if (hv_absamplitudeGreater[i] == 0)
                //    {
                //        if (hv_absamplitudeGreater[i - 1] != 0)
                //        {

                //            HTuple temp = hv_distanceAll[i - 1];
                //            if (i + 1 < hv_absamplitudeGreater.Length)
                //            {

                //                do
                //                {
                //                    i++;
                //                    temp += hv_distanceAll[i - 1];


                //                }
                //                while ((i) < hv_distanceAll.Length && hv_absamplitudeGreater[i] == 0);

                //                if (hv_distanceAllSelect.Length == 0)
                //                {
                //                    hv_distanceAllSelect = temp;
                //                }
                //                else
                //                {
                //                    if (i != hv_distanceAll.Length)
                //                        hv_distanceAllSelect.TupleConcat(temp);
                //                }

                //            }
                //        }
                //        else
                //        {
                //            continue;
                //        }


                //    }
                //    else
                //    {
                //        if (hv_distanceAllSelect == null)
                //        {
                //            if (hv_absamplitudeGreater[i - 1] != 0)
                //                hv_distanceAllSelect = hv_distanceAll[i - 1];
                //        }
                //        else
                //        {
                //            if (hv_absamplitudeGreater[i - 1] != 0)
                //            {
                //                HOperatorSet.TupleConcat(hv_distanceAllSelect, hv_distanceAll[i - 1], out hv_distanceAllSelect);
                //            }


                //        }
                //    }


                //}
                #endregion
                int startIndex = 0;
                int endIndex = 0;
                bool isStart = false;
                if (hv_distanceAllSelect == null)
                    hv_distanceAllSelect = new HTuple();
                for(int i = 0; i < hv_absamplitudeGreater.Length; i++)
                {
                    if(hv_absamplitudeGreater[i] ==1)
                    {
                        if(isStart != true)
                        {
                            isStart = true;
                            startIndex = i;
                        }
                        else
                        {
                            endIndex = i;
                            for(int j = startIndex; j < endIndex; j++)
                            {
                                HTuple dist = hv_distanceAll[j];
                                HOperatorSet.TupleConcat(hv_distanceAllSelect, dist, out hv_distanceAllSelect);
                            }
                            startIndex = i;
                        }
                    }
                }

                if (hv_rowEdgeMask.Length > 1)
                {

                    HOperatorSet.GenRegionPoints(out ho_Contours, hv_rowEdgeMask, hv_colEdgeMask);
                    //processRegion.defectRegionInfos.Add(new DefectRegionInfo("测量区域", PreRegionName.测量区域, ho_Contours.Clone()));

                    if (inspectParam.emSortMode == Line_One_DimensionalInspectParam.EdgesSortMode.row)
                    {
                        HOperatorSet.TupleSortIndex(hv_rowEdgeMask, out hv_Index);
                    }
                    else
                    {
                        HOperatorSet.TupleSortIndex(hv_colEdgeMask, out hv_Index);
                    }


                    if (hv_distanceAllSelect.Length > 0)
                    {
                        if (inspectParam.bisOpenChoiceLine)
                        {
                            if (hv_rowEdgeMask.Length >= inspectParam.nStartPoint && hv_rowEdgeMask.Length >= inspectParam.nEndPoint)
                            {
                                if (inspectParam.njudegeChoiceLine != 0 && inspectParam.njudegeChoiceLine == hv_rowEdgeMask.Length)
                                {
                                    HOperatorSet.GenRegionLine(out ho_Contours, hv_rowEdgeMask[hv_Index[inspectParam.nStartPoint - 1].I].D, hv_colEdgeMask[hv_Index[inspectParam.nStartPoint - 1].I].D, hv_rowEdgeMask[hv_Index[inspectParam.nEndPoint - 1].I].D, hv_colEdgeMask[hv_Index[inspectParam.nEndPoint - 1].I].D);
                                    processRegion.defectRegionInfos.Add(new DefectRegionInfo(regionName + "结果区域", PreRegionName.结果区域, ho_Contours.Clone()));

                                    for (int i = 0; i < hv_distanceAllSelect.Length; i++)
                                    {
                                        if (i >= (inspectParam.nStartPoint - 1) && i < (inspectParam.nEndPoint - 1))
                                        {
                                            HOperatorSet.TupleAdd(hv_sum, hv_distanceAllSelect[i], out hv_sum);
                                        }
                                    }

                                    ;
                                }
                                else if (inspectParam.njudegeChoiceLine != 0)
                                {
                                    HOperatorSet.GenRegionLine(out ho_Contours, hv_rowEdgeMask[hv_Index[0].I].D, hv_colEdgeMask[hv_Index[0].I].D, hv_rowEdgeMask[hv_Index[hv_Index.Length - 1].I].D, hv_colEdgeMask[hv_Index[hv_Index.Length - 1].I].D);
                                    processRegion.defectRegionInfos.Add(new DefectRegionInfo(regionName + "结果区域", PreRegionName.结果区域, ho_Contours.Clone()));
                                    HOperatorSet.TupleSum(hv_distanceAllSelect, out hv_sum);

                                    ;
                                }
                                else
                                {
                                    HOperatorSet.GenRegionLine(out ho_Contours, hv_rowEdgeMask[hv_Index[inspectParam.nStartPoint - 1].I].D, hv_colEdgeMask[hv_Index[inspectParam.nStartPoint - 1].I].D, hv_rowEdgeMask[hv_Index[inspectParam.nEndPoint - 1].I].D, hv_colEdgeMask[hv_Index[inspectParam.nEndPoint - 1].I].D);
                                    processRegion.defectRegionInfos.Add(new DefectRegionInfo(regionName + "结果区域", PreRegionName.结果区域, ho_Contours.Clone()));

                                    for (int i = 0; i < hv_distanceAllSelect.Length; i++)
                                    {
                                        if (i >= (inspectParam.nStartPoint - 1) && i < (inspectParam.nEndPoint - 1))
                                        {
                                            HOperatorSet.TupleAdd(hv_sum, hv_distanceAllSelect[i], out hv_sum);
                                        }
                                    }
                                    ;
                                }
                            }

                            dDistance = hv_sum.D;
                            dDistances.Add(dDistance);
                        }
                        else
                        {
                            HOperatorSet.GenRegionLine(out ho_Contours, hv_rowEdgeMask[hv_Index[0].I].D, hv_colEdgeMask[hv_Index[0].I].D, hv_rowEdgeMask[hv_Index[hv_Index.Length - 1].I].D, hv_colEdgeMask[hv_Index[hv_Index.Length - 1].I].D);
                            processRegion.defectRegionInfos.Add(new DefectRegionInfo(regionName+"结果区域", PreRegionName.结果区域, ho_Contours.Clone()));

                            HOperatorSet.TupleSum(hv_distanceAllSelect, out hv_sum);
                            dDistance = hv_sum.D;
                            dDistances.Add(dDistance);
                        }
                    }







                }
                else
                {
                    dDistance = 0;
                }

                //添加到结果中
                inspectCryMes.list_CryDefectRegion.Add(processRegion);
                ho_Contours.Dispose();
            }
            catch (Exception ex)
            {

                sMsg = ex.ToString();
                ho_Contours.Dispose();
                return false;

            }
            return true;
        }


        private bool Line_One_Dimensional(HObject ho_Image, RegionParam regionParam, ref CryInspectMes inspectCryMes, out double dDistance, out string sMsg)
        {
            sMsg = "";
            HObject ho_Contours = null;
            HOperatorSet.GenEmptyObj(out ho_Contours);
            dDistance = 0;
            HTuple hv_measureHandle;
            HTuple hv_row, hv_col, hv_phi, hv_Len1, hv_Len2;
            HTuple hv_imgWidth, hv_imgHeight;
            HTuple hv_rowEdge, hv_colEdge, hv_rowEdgeMask, hv_colEdgeMask;
            HTuple hv_amplitude, hv_absamplitude, hv_absamplitudeConst, hv_absamplitudeGreater, hv_absamplitudeMask, hv_distanceAll, hv_distanceAllSelect = null;
            HTuple hv_sum = 0,hv_Index;
            HOperatorSet.GetImageSize(ho_Image, out hv_imgWidth, out hv_imgHeight);
            HOperatorSet.SmallestRectangle2(inspectCryMes.AffineRegion.Clone (), out hv_row, out hv_col, out hv_phi, out hv_Len1, out hv_Len2);

            try
            {
                DefectRegion processRegion = new DefectRegion(regionParam.RegionName, baseParam.MethName, InspectMethType.一维线宽检测);
                //显示提取边缘信息
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("查找区域", PreRegionName.查找区域, inspectCryMes.AffineRegion.Clone()));
                HOperatorSet.GenMeasureRectangle2(hv_row, hv_col, hv_phi, hv_Len1, hv_Len2, hv_imgWidth, hv_imgHeight, inspectParam.emInterpolation.ToString
                    (), out hv_measureHandle);
                string strTran = "all";
                string strSelect = "all";

                switch (inspectParam.MeasureTransition)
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
                switch (inspectParam.MeasureSelect)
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
                HOperatorSet.MeasurePos(ho_Image, hv_measureHandle, inspectParam.dSigma, inspectParam.MeasureThreshold, strTran, strSelect, out hv_rowEdge, out hv_colEdge, out hv_amplitude, out hv_distanceAll);

                


                HOperatorSet.GenRegionPoints(out ho_Contours, hv_rowEdge, hv_colEdge);
                processRegion.defectRegionInfos.Add(new DefectRegionInfo("过滤前测量区域", PreRegionName.中间过程区域, ho_Contours.Clone()));
                HOperatorSet.TupleAbs(hv_amplitude, out hv_absamplitude);

                HOperatorSet.TupleGenConst(hv_absamplitude.Length, inspectParam.nextThreshold, out hv_absamplitudeConst);
                HOperatorSet.TupleGreaterElem(hv_absamplitude, hv_absamplitudeConst, out hv_absamplitudeGreater);

                HOperatorSet.TupleSelectMask(hv_absamplitude, hv_absamplitudeGreater, out hv_absamplitudeMask);
                HOperatorSet.TupleSelectMask(hv_rowEdge, hv_absamplitudeGreater, out hv_rowEdgeMask);
                HOperatorSet.TupleSelectMask(hv_colEdge, hv_absamplitudeGreater, out hv_colEdgeMask);

                for (int i = 0; i < hv_absamplitudeGreater.Length; i++)
                {


                    if (i - 1 < 0)
                    {
                        continue;
                    }

                    if (hv_absamplitudeGreater[i] == 0)
                    {
                        if (hv_absamplitudeGreater[i - 1] != 0)
                        {

                            HTuple temp = hv_distanceAll[i - 1];
                            if (i + 1 < hv_absamplitudeGreater.Length)
                            {

                                do
                                {
                                    i++;
                                    temp += hv_distanceAll[i - 1];


                                }
                                while ((i) < hv_distanceAll.Length && hv_absamplitudeGreater[i] == 0);

                                if (hv_distanceAllSelect.Length == 0)
                                {
                                    hv_distanceAllSelect = temp;
                                }
                                else
                                {
                                    if (i != hv_distanceAll.Length)
                                        hv_distanceAllSelect.TupleConcat(temp);
                                }

                            }
                        }
                        else
                        {
                            continue;
                        }


                    }
                    else
                    {
                        if (hv_distanceAllSelect == null)
                        {
                            if (hv_absamplitudeGreater[i - 1] != 0)
                                hv_distanceAllSelect = hv_distanceAll[i - 1];
                        }
                        else
                        {
                            if (hv_absamplitudeGreater[i - 1] != 0)
                            {
                                HOperatorSet.TupleConcat(hv_distanceAllSelect, hv_distanceAll[i - 1], out hv_distanceAllSelect);
                            }


                        }
                    }


                }

                if (hv_rowEdgeMask.Length >1)
                {

                    HOperatorSet.GenRegionPoints(out ho_Contours, hv_rowEdgeMask, hv_colEdgeMask);
                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("测量区域", PreRegionName.测量区域, ho_Contours.Clone()));

                    if (inspectParam.emSortMode == Line_One_DimensionalInspectParam.EdgesSortMode.row)
                    {
                        HOperatorSet.TupleSortIndex(hv_rowEdgeMask, out hv_Index);
                    }
                    else
                    {
                        HOperatorSet.TupleSortIndex(hv_colEdgeMask, out hv_Index);
                    }


                    if(hv_distanceAllSelect.Length > 0)
                    {
                        if (inspectParam.bisOpenChoiceLine)
                        {
                            if (hv_rowEdgeMask.Length >= inspectParam.nStartPoint && hv_rowEdgeMask.Length >= inspectParam.nEndPoint)
                            {
                                if (inspectParam.njudegeChoiceLine != 0 && inspectParam.njudegeChoiceLine == hv_rowEdgeMask.Length)
                                {
                                    HOperatorSet.GenRegionLine(out ho_Contours, hv_rowEdgeMask[hv_Index[inspectParam.nStartPoint - 1].I].D, hv_colEdgeMask[hv_Index[inspectParam.nStartPoint - 1].I].D, hv_rowEdgeMask[hv_Index[inspectParam.nEndPoint - 1].I].D, hv_colEdgeMask[hv_Index[inspectParam.nEndPoint - 1].I].D);
                                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域", PreRegionName.结果区域, ho_Contours.Clone()));

                                    for (int i = 0; i < hv_distanceAllSelect.Length; i++)
                                    {
                                        if (i >= (inspectParam.nStartPoint - 1) && i < (inspectParam.nEndPoint - 1))
                                        {
                                            HOperatorSet.TupleAdd(hv_sum, hv_distanceAllSelect[i], out hv_sum);
                                        }
                                    }

                                    ;
                                }
                                else if (inspectParam.njudegeChoiceLine != 0)
                                {
                                    HOperatorSet.GenRegionLine(out ho_Contours, hv_rowEdgeMask[hv_Index[0].I].D, hv_colEdgeMask[hv_Index[0].I].D, hv_rowEdgeMask[hv_Index[hv_Index.Length - 1].I].D, hv_colEdgeMask[hv_Index[hv_Index.Length - 1].I].D);
                                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域", PreRegionName.结果区域, ho_Contours.Clone()));
                                    HOperatorSet.TupleSum(hv_distanceAllSelect, out hv_sum);

                                    ;
                                }
                                else
                                {
                                    HOperatorSet.GenRegionLine(out ho_Contours, hv_rowEdgeMask[hv_Index[inspectParam.nStartPoint - 1].I].D, hv_colEdgeMask[hv_Index[inspectParam.nStartPoint - 1].I].D, hv_rowEdgeMask[hv_Index[inspectParam.nEndPoint - 1].I].D, hv_colEdgeMask[hv_Index[inspectParam.nEndPoint - 1].I].D);
                                    processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域", PreRegionName.结果区域, ho_Contours.Clone()));

                                    for (int i = 0; i < hv_distanceAllSelect.Length; i++)
                                    {
                                        if (i >= (inspectParam.nStartPoint - 1) && i < (inspectParam.nEndPoint - 1))
                                        {
                                            HOperatorSet.TupleAdd(hv_sum, hv_distanceAllSelect[i], out hv_sum);
                                        }
                                    }
                                    ;
                                }
                            }

                            dDistance = hv_sum.D;
                        }
                        else
                        {
                            HOperatorSet.GenRegionLine(out ho_Contours, hv_rowEdgeMask[hv_Index[0].I].D, hv_colEdgeMask[hv_Index[0].I].D, hv_rowEdgeMask[hv_Index[hv_Index.Length - 1].I].D, hv_colEdgeMask[hv_Index[hv_Index.Length - 1].I].D);
                            processRegion.defectRegionInfos.Add(new DefectRegionInfo("结果区域", PreRegionName.结果区域, ho_Contours.Clone()));

                            HOperatorSet.TupleSum(hv_distanceAllSelect, out hv_sum);
                            dDistance = hv_sum.D;
                        }
                    }
                    



                    

                    
                }
                else
                {
                    dDistance = 0;
                }

                //添加到结果中
                inspectCryMes.list_CryDefectRegion.Add(processRegion);
                ho_Contours.Dispose();
            }
            catch (Exception ex)
            {

                sMsg = ex.ToString();
                ho_Contours.Dispose();
                return false;

            }
            return true;
        }

     
        private bool JudgeResult(ref Line_One_DimensionalInspectedInfo InspectedInfo)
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

    public class Line_One_DimensionalBaseParam : BaseParam
    {

    }

    public class Line_One_DimensionalInspectParam : InspectParam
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
        public enum emResultValueType
        {   差值,
            均值,
            中值,
            最大值,
            最小值,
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



        private  bool isOpenInsp = true;
        private double Compensation = 1.0;
        private int DecimalPlaces = 3;

        private bool isOpenInspectRegions = false;

        private bool isOpenChoiceLine = false;
        public double Sigma = 1.5;
        private int nMeasureThreshold = 10;
        private int extThreshold = 10;
        private int StartPoint = 1;
        private int EndPoint = 2;
        private int judegeChoiceLine = 0;

        public EdgesSortMode SortEdgesMode = EdgesSortMode.row;
        public Interpolation interpolation = Interpolation.nearest_neighbor;
        private measure_select measureSelect = measure_select.所有;          //选择使用边缘
        private measure_transition measureTransition = measure_transition.所有;//极性
        private ImgChanl imgChanl = ImgChanl.灰;
        private emResultValueType resultValueType = emResultValueType.最大值;



        private bool bisOpenAutoInspect = false;

        private bool bisOpenhighpass = false;
        private int nhighpasskernal = 19;

        private bool bisOpenKernal = false;
        private int nkernal = 11;
        private double dFactor = 3;

        private double dLengthTrigger = 0;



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
     

        //[Category("公共自动强化检测参数信息"), DisplayName("是否开启自动强化检测")]
        //public bool isOpenAutoInspect
        //{
        //    get { return bisOpenAutoInspect; }
        //    set { bisOpenAutoInspect = value; }
        //}
        [Category("公共高通滤波参数信息"), DisplayName("是否开启滤波")]
        public bool isOpenhighpass
        {
            get { return bisOpenhighpass; }
            set { bisOpenhighpass = value; }
        }

        [Category("公共高通滤波参数信息"), DisplayName("滤波强度值")]
        public int highpasskernal
        {
            get { return nhighpasskernal; }
            set { if (value >= 2) nhighpasskernal = value; }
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
        [Category("最小显影特殊检测参数"), DisplayName("当线宽小于当前值触发")]
        public double LengthTrigger
        {
            get { return dLengthTrigger; }
            set { if (value >= 0) dLengthTrigger = value; }
        }
        [Category("多区域关联检测"), DisplayName("是否开启多区域检测")]
        public bool bisOpenInspectRegions
        {
            get { return isOpenInspectRegions; }
            set { isOpenInspectRegions = value; }
        }
        [Category("多区域关联检测"), DisplayName("多区域输出结果类型")]
        public emResultValueType ResultValueType
        {
            get { return resultValueType; }
            set { resultValueType = value; }
        }

        [CategoryAttribute("一维测量方法参数信息"), DisplayName("提取边缘灰度平滑Sigma")]
        public double dSigma
        {
            get { return Sigma; }
            set { Sigma = value; }
        }
        [Category("一维测量方法参数信息"), DisplayName("测量灰阶")]
        public int MeasureThreshold
        {
            get { return nMeasureThreshold; }
            set { if (value >= 1 && value <= 255) nMeasureThreshold = value; }
        }
        [Category("一维测量方法参数信息"), DisplayName("灰阶差过滤")]
        public int nextThreshold
        {
            get { return extThreshold; }
            set { if (value >= 0 && value <= 254) extThreshold = value; }
        }

        [Category("一维测量方法参数"), DisplayName("边缘选择")]
        public measure_select MeasureSelect
        {
            get { return measureSelect; }
            set { measureSelect = value; }
        }
        [Category("一维测量方法参数"), DisplayName("极性")]
        public measure_transition MeasureTransition
        {
            get { return measureTransition; }
            set { measureTransition = value; }
        }


        [CategoryAttribute("一维测量方法参数信息"), DisplayName("边缘排序方式")]
        public EdgesSortMode emSortMode
        {
            get { return SortEdgesMode; }
            set { SortEdgesMode = value; }
        }

        [CategoryAttribute("一维测量方法参数信息"), DisplayName("插值类型")]
        public Interpolation emInterpolation
        {
            get { return interpolation; }
            set { interpolation = value; }
        }
        [CategoryAttribute("一维测量方法参数信息"), DisplayName("图像通道")]
        public ImgChanl emImgChanl
        {
            get { return imgChanl; }
            set { imgChanl = value; }
        }
        [CategoryAttribute("选取线段参数信息"), DisplayName("是否开启线段选取")]
        public bool bisOpenChoiceLine
        {
            get { return isOpenChoiceLine; }
            set { isOpenChoiceLine = value; }
        }

        [CategoryAttribute("选取线段参数信息"), DisplayName("点数为某值时触发选取(0为不开启)")]
        public int njudegeChoiceLine
        {
            get { return judegeChoiceLine; }
            set { judegeChoiceLine = value; }
        }

        [CategoryAttribute("选取线段参数信息"), DisplayName("选取线段起始点")]
        public int nStartPoint
        {
            get { return StartPoint; }
            set {
                if(value > 0)
                StartPoint = value; }
        }

        [CategoryAttribute("选取线段参数信息"), DisplayName("选取线段终点")]
        public int nEndPoint
        {
            get { return EndPoint; }
            set {if(value>0)
                EndPoint = value; }
        }


        [Category("测量输出项"), DisplayName("配置输出项")]
        public List<Line_One_DimensionalMeasureOutputParam> MeasureOutputParam { get; set; } = new List<Line_One_DimensionalMeasureOutputParam>();


    }

    public class Line_One_DimensionalJudgeParam : JudgeParam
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
    public enum Line_One_DimensionalMeasure_transition
    {
        所有,
        暗到亮,
        亮到暗,
    }
    public enum Line_One_DimensionalMeasure_select
    {
        all,
        first,
        last,
    }

    public class Line_One_DimensionalMeasureRegionInspect
    {
        public Line_One_DimensionalMeasureRegionInspect()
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
    public class Line_One_DimensionalMeasureOutputParam:MeasureOutputParam
    {
        public Line_One_DimensionalMeasureOutputParam() { }
        public Line_One_DimensionalMeasureOutputParam(bool isoutput, Line_One_DimensionalResultDataType type, string outNmae)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
        }
        public Line_One_DimensionalMeasureOutputParam(bool isoutput, Line_One_DimensionalResultDataType type, string outNmae, double data, JudgeResultType judgeResult)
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
        public Line_One_DimensionalResultDataType DataType { get; set; } = Line_One_DimensionalResultDataType.线宽;
        [Category("线宽测量输出项"), DisplayName("输出项名称")]
        public string StrOutName { get; set; } = "线宽";
        [Category("线宽测量输出项"), DisplayName("标准值")]
        public double StandardValue { get; set; } = 0;
        [Browsable(false)]
        public double DataValue = 0;//数据
        [Browsable(false)]
        public JudgeResultType JudgeResult = JudgeResultType.None;
    }
    public class Line_One_DimensionalInspectedInfo : CryInspectedInfo
    {
        public Line_One_DimensionalInspectedInfo(string regionName, string methName, InspectMethType inspectMethType) : base(regionName, methName, inspectMethType)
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
        public List<Line_One_DimensionalMeasureOutputParam> list_OutputData = new List<Line_One_DimensionalMeasureOutputParam>();
        //判断结果
        public JudgeResultType strDiscAnalyResult = JudgeResultType.None;
        public HObject PreprocessedImage = null;

    }
    //结果的枚举类型
    public enum Line_One_DimensionalResultDataType
    {
        线宽,
        
    }
}



