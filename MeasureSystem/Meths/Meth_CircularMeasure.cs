using HalconDotNet;
using InspectionSystem.MatchMeths;
using MeasureSystem.Enums;
using MeasureSystem.Meths;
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

namespace MeasureSystem.Meths
{

    public class Meth_CircularMeasure : IMeasureMeth, IUnionMeasureAnalyzeJudge
    {
        public Meth_CircularMeasure(string regionDir, string methName)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + MeasureMethType.圆形检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + MeasureMethType.圆形检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + MeasureMethType.圆形检测 + "_" + methName + "\\" + "BaseParam.xml";
                //MethorParamFilePath = regionDir + "\\" + InspectMethType.矩形检测 + "_" + methName;
                baseParam.MethType = MeasureMethType.圆形检测;
                baseParam.MethName = methName;
                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;


                if (InitParam())
                {
                    baseParam.MethType = MeasureMethType.圆形检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = MeasureMethType.圆形检测;
                    baseParam.MethName = methName;
                }
                CheckParam();
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.量测方法初始化异常;

                Log.Error("方法:" + MeasureMethType.圆形检测.ToString() + "_" + methName + "初始化失败");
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

        //public string MethorParamFilePath;

        public CircularMeasureBaseParam baseParam = new CircularMeasureBaseParam();
        public CircularMeasureInspectParam inspectParam = new CircularMeasureInspectParam();
        public CircularMeasureJudgeParam judgeParam = new CircularMeasureJudgeParam();


        public InitStatus initStatus;


        #region 接口方法


        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + MeasureMethType.圆形检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + MeasureMethType.圆形检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + MeasureMethType.圆形检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";

                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + MeasureMethType.圆形检测 + "_" + baseParam.MethName + "更新路径异常");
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
                XmlSerializer xsInspect = new XmlSerializer(typeof(CircularMeasureInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CircularMeasureBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CircularMeasureJudgeParam));

                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as CircularMeasureInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as CircularMeasureJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as CircularMeasureBaseParam;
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

                return false;
            }

        }

        public bool SaveParam(InspectParam inspectParam = null, InspectionSystem.InspectMeths.JudgeParam judgeParam = null, BaseParam baseParam = null)
        {
            try
            {
                if (inspectParam != null)
                {
                    if (inspectParam is CircularMeasureInspectParam)
                    {
                        this.inspectParam = inspectParam as CircularMeasureInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is CircularMeasureJudgeParam)
                    {
                        this.judgeParam = judgeParam as CircularMeasureJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is CircularMeasureBaseParam)
                    {
                        this.baseParam = baseParam as CircularMeasureBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(CircularMeasureInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CircularMeasureJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CircularMeasureBaseParam));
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
            double dResultRowCenter = -1;
            double dResultColCenter = -1;
            double dResultRadius = -1;

            HObject dealImage = new HObject();
            HObject resultCountor = new HObject();
            HObject measurelocalCountor = new HObject();
            HObject Corss = new HObject();
            HObject tranRegion = new HObject();
            HObject tranRegion1 = new HObject();

            HOperatorSet.GenEmptyObj(out dealImage);
            HOperatorSet.GenEmptyObj(out resultCountor);
            HOperatorSet.GenEmptyObj(out measurelocalCountor);
            HOperatorSet.GenEmptyObj(out Corss);
            HOperatorSet.GenEmptyObj(out tranRegion);
            HOperatorSet.GenEmptyObj(out tranRegion1);

            HTuple affRow = new HTuple();
            HTuple affCol = new HTuple();
            HTuple measureHandle = new HTuple();
            HTuple Index = new HTuple();
            HTuple measurePointRow = new HTuple();
            HTuple measurePointCol = new HTuple();
            HTuple ResultParam = new HTuple();
            HTuple ResultParamLength = new HTuple();
            HTuple imgWidth = new HTuple();
            HTuple imgHeight = new HTuple();

            try
            {
                if (inspectParam.bisOpenInsp)
                {
                    #region 变量定义

                    imgWidth.Dispose(); imgHeight.Dispose();
                    HOperatorSet.GetImageSize(imgs[(int)inspectParam.emImgChanl], out imgWidth, out imgHeight);
                    double pixelValue = commonDatas.CamerePixRatio * commonDatas.MeasureSystemScale * inspectParam.dCompensation;
                    #endregion

            
                    for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                    {
                        CryResultMes Crymes = inspectResult.CryInspectMes[CryIndex];

                        CircularMeasureInspectedInfo InspectedInfo = new CircularMeasureInspectedInfo(baseParam.MethName, baseParam.MethType);
                        InspectedInfo.MethDefect = new DefectMes(baseParam.MethName, MeasureMethType.圆形检测);
                        //要使用映射后的区域进行检测
                        //
                        dealImage.Dispose();
                        dealImage = imgs[(int)inspectParam.emImgChanl].Clone();

                        if (inspectParam.isOpenKernal)
                        {
                            HObject tran;
                            HOperatorSet.Emphasize(dealImage, out tran, inspectParam.kernal, inspectParam.kernal, 1);
                            dealImage.Dispose();
                            dealImage = tran;
                        }

                        if (inspectParam.isOpenOverPaintIN && inspectParam.emImgChanl != ImageType.原图)
                        {
                            tranRegion.Dispose();
                            HOperatorSet.Threshold(dealImage, out tranRegion, inspectParam.ExtractThMinIN, inspectParam.ExtractThMaxIN);
                            tranRegion1.Dispose();
                            HOperatorSet.ClosingCircle(tranRegion, out tranRegion1, inspectParam.OverPaintClosingKernalIN);
                            tranRegion.Dispose();
                            HOperatorSet.FillUp(tranRegion1, out tranRegion);
                            if (inspectParam.isOpenOverPaintDilationIN)
                            {
                                tranRegion1.Dispose();
                                HOperatorSet.DilationCircle(tranRegion, out tranRegion1, inspectParam.OverPaintDilationKernalIN);
                                HOperatorSet.OverpaintRegion(dealImage, tranRegion1, inspectParam.OverPaintThIN, "fill");
                                InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo("喷涂膨胀区域", ProcessRegionMes.测量区域, tranRegion1.Clone()));
                            }
                            else
                            {
                                HOperatorSet.OverpaintRegion(dealImage, tranRegion, inspectParam.OverPaintThIN, "fill");
                                InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo("喷涂区域", ProcessRegionMes.测量区域, tranRegion.Clone()));
                            }
                        }
                        affRow.Dispose(); affCol.Dispose();
                        HOperatorSet.AffineTransPixel(Crymes.Homat2D, inspectParam.measureModel.CenterRow, inspectParam.measureModel.CenterCol, out affRow, out affCol);

                        measureHandle.Dispose();
                        HOperatorSet.CreateMetrologyModel(out measureHandle);
                     

                        HOperatorSet.AddMetrologyObjectCircleMeasure(measureHandle,
                                                                     affRow,
                                                                     affCol,
                                                                     inspectParam.measureModel.Radius,
                                                                     inspectParam.measureModel.MeasureLength1,
                                                                     inspectParam.measureModel.MeasureLength2,
                                                                     inspectParam.measureModel.MeasureSigma,
                                                                     inspectParam.measureModel.MeasureThreshold,
                                                                     new HTuple(),
                                                                     new HTuple(),
                                                                     out Index);

                        string transition = EnumExtensions.GetDescription(inspectParam.measureModel.MeasureTransition);
                        string select = EnumExtensions.GetDescription(inspectParam.measureModel.MeasureSelect);
                        HOperatorSet.SetMetrologyObjectParam(measureHandle, Index, "measure_transition", transition);
                        HOperatorSet.SetMetrologyObjectParam(measureHandle, Index, "measure_select", select);
                        HOperatorSet.SetMetrologyObjectParam(measureHandle, Index, "min_score", inspectParam.measureModel.MeasureMinScore);
                        HOperatorSet.SetMetrologyObjectParam(measureHandle, Index, "num_measures", inspectParam.measureModel.calipersNum);

                        HOperatorSet.ApplyMetrologyModel(dealImage, measureHandle);

                        //获取当前的结果轮廓
                        resultCountor.Dispose();
                        HOperatorSet.GetMetrologyObjectResultContour(out resultCountor, measureHandle, Index, "all", 1.5);

                        
                        if (runMode ==RunMode.手动模式)
                        {
                            measurelocalCountor.Dispose(); measurePointRow.Dispose(); measurePointCol.Dispose();
                            HOperatorSet.GetMetrologyObjectMeasures(out measurelocalCountor, measureHandle, Index, "all", out measurePointRow, out measurePointCol);
                            //添加测量区域到显示变量中传出来
                            InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo("测量区域", ProcessRegionMes.测量区域, measurelocalCountor.Clone()));
                            Corss.Dispose();
                            HOperatorSet.GenCrossContourXld(out Corss, measurePointRow, measurePointCol, 6, 3.14 / 8);
                            InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo("测量点", ProcessRegionMes.中间过程区域, Corss.Clone()));
                        }
                        

                        //获取当前的测量结果，测量结果包含::[Row,Col, Radius]
                        ResultParam.Dispose();
                        HOperatorSet.GetMetrologyObjectResult(measureHandle, Index, "all", "result_type", "all_param", out ResultParam);

                        //清除句柄
                        HOperatorSet.ClearMetrologyObject(measureHandle, Index);
                        HOperatorSet.ClearMetrologyModel(measureHandle);


                        ResultParamLength.Dispose();
                        HOperatorSet.TupleLength(ResultParam, out ResultParamLength);

                        if (ResultParam >= 3)
                        {
                            dResultRowCenter = ResultParam[0].D;
                            dResultColCenter = ResultParam[1].D;
                            dResultRadius = ResultParam[2].D;
                            //添加结果区域到显示变量中传出来
                            InspectedInfo.MethDefect.defectRegionInfos.Add(new DefectRegionInfo("结果", ProcessRegionMes.结果区域, resultCountor.Clone()));

                            InspectedInfo.dResultRadius = dResultRadius * pixelValue;
                            InspectedInfo.dResultDiameter = InspectedInfo.dResultRadius * 2;
                            InspectedInfo.dResultArea = Math.PI * InspectedInfo.dResultRadius * InspectedInfo.dResultRadius;
                            InspectedInfo.dResultCircumference = Math.PI * InspectedInfo.dResultRadius * 2;

                            InspectedInfo.dResultRadius = Math.Round(InspectedInfo.dResultRadius, inspectParam.nDecimalPlaces);
                            InspectedInfo.dResultDiameter = Math.Round(InspectedInfo.dResultDiameter, inspectParam.nDecimalPlaces);
                            InspectedInfo.dResultArea = Math.Round(InspectedInfo.dResultArea, inspectParam.nDecimalPlaces);
                            InspectedInfo.dResultCircumference = Math.Round(InspectedInfo.dResultCircumference, inspectParam.nDecimalPlaces);

                        }
                        else
                        {
                            InspectedInfo.dResultDiameter = -99999;
                            InspectedInfo.dResultCircumference = -99999;
                            InspectedInfo.dResultRadius = -99999;
                            InspectedInfo.dResultArea = -9999;

                        }
                        JudgeAnalyzeCol(Crymes, commonDatas, InspectedInfo);
                    
                        Crymes.cryInspectedInfos.Add(InspectedInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("圆形检测异常:" + commonDatas.CurrentInspectItemName + "&" + baseParam.MethName);
                Log.Exception(ex);

            }
            finally
            {
                dealImage.Dispose();
                resultCountor.Dispose();
                measurelocalCountor.Dispose();
                Corss.Dispose();
                tranRegion.Dispose();
                tranRegion1.Dispose();
                affRow.Dispose();
                affCol.Dispose();
                measureHandle.Dispose();
                Index.Dispose();
                measurePointRow.Dispose();
                measurePointCol.Dispose();
                ResultParam.Dispose();
                ResultParamLength.Dispose();
                imgWidth.Dispose();
                imgHeight.Dispose();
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
            if (cryInspectedInfo is CircularMeasureInspectedInfo)
            {
                CircularMeasureInspectedInfo info = cryInspectedInfo as CircularMeasureInspectedInfo;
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
        double GetJudgeValue(int methTypeIndex, CircularMeasureInspectedInfo cryInspectedInfo)
        {
            switch ((MethCircleMeasureAnalyzeType)methTypeIndex)
            {
                case MethCircleMeasureAnalyzeType.半径:
                    return cryInspectedInfo.dResultRadius;
                case MethCircleMeasureAnalyzeType.直径:
                    return cryInspectedInfo.dResultDiameter;
                case MethCircleMeasureAnalyzeType.周长:
                    return cryInspectedInfo.dResultCircumference;
                case MethCircleMeasureAnalyzeType.面积:
                    return cryInspectedInfo.dResultArea;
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
            MethViews.FormCircularMeasure From = new FormCircularMeasure(matchItem, this);
            From.Dock = System.Windows.Forms.DockStyle.Fill;
            From.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            From.TopLevel = false;
            From.Show();
            return From;
        }

        public void CheckParam()
        {
            //正常情况下除了第一次
            if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethCircleMeasureAnalyzeType)).Length)
            {
                string[] judgeItems = Enum.GetNames(typeof(MethCircleMeasureAnalyzeType));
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

            inspectParam.measureModel.Name = inspectParam.measureModel.Name ?? "圆";
        }
    }

    public class CircularMeasureBaseParam : BaseParam
    {

    }

    public class CircularMeasureInspectParam : InspectParam
    {
        private bool bisOpenKernal = true;
        private int nkernal = 11;

        //喷涂参数
        private bool bisOpenOverPaintIN = false;
        private int nExtractThMinIN = 180;
        private int nExtractThMaxIN = 255;
        private int nOverPaintThIN = 0;
        private int nOverPaintClosingKernalIN = 7;

        private bool bisOpenOverPaintDilationIN = false;
        private int nOverPaintDilationKernalIN = 7;


        public bool bisOpenInsp  = false;

        [CategoryAttribute("公共参数信息"), DisplayName("图像通道")]
        public ImageType emImgChanl { get; set; } = ImageType.原图;

        [CategoryAttribute("公共参数信息"), DisplayName("结果小数后保留位数")]
        public int nDecimalPlaces { get; set; } = 3;

        [CategoryAttribute("公共参数信息"), DisplayName("补偿值百分比")]
        public double dCompensation { get; set; } = 1;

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

        [Category("喷涂过滤方法参数"), DisplayName("是否开启喷涂过滤")]
        public bool isOpenOverPaintIN
        {
            get { return bisOpenOverPaintIN; }
            set { bisOpenOverPaintIN = value; }
        }
        [Category("喷涂过滤方法参数"), DisplayName("喷涂区域灰度范围最小值")]
        public int ExtractThMinIN
        {
            get { return nExtractThMinIN; }
            set { if (value >= 0 && value <= 255) nExtractThMinIN = value; }
        }
        [Category("喷涂过滤方法参数"), DisplayName("喷涂区域灰度范围最大值")]
        public int ExtractThMaxIN
        {
            get { return nExtractThMaxIN; }
            set { if (value >= 0 && value <= 255) nExtractThMaxIN = value; }
        }
        [Category("喷涂过滤方法参数"), DisplayName("喷涂灰度值")]
        public int OverPaintThIN
        {
            get { return nOverPaintThIN; }
            set { nOverPaintThIN = value; }
        }
        [Category("喷涂过滤方法参数"), DisplayName("喷涂区域闭运算强度值")]
        public int OverPaintClosingKernalIN
        {
            get { return nOverPaintClosingKernalIN; }
            set { if (value > 2) nOverPaintClosingKernalIN = value; }
        }


        [Category("喷涂过滤方法后膨胀参数"), DisplayName("是否开启喷涂过滤后膨胀")]
        public bool isOpenOverPaintDilationIN
        {
            get { return bisOpenOverPaintDilationIN; }
            set { bisOpenOverPaintDilationIN = value; }
        }
        [Category("喷涂过滤方法后膨胀参数"), DisplayName("膨胀强度值")]
        public int OverPaintDilationKernalIN
        {
            get { return nOverPaintDilationKernalIN; }
            set { if (value > 2) nOverPaintDilationKernalIN = value; }
        }

        public CircleMeasureModel measureModel = new CircleMeasureModel();

    }

    public class CircularMeasureJudgeParam : InspectionSystem.InspectMeths.JudgeParam
    {
        public BindingList<MeasureAnalyzeItem> AnalyzeItems = new BindingList<MeasureAnalyzeItem>();

        public BindingList<MeasureAnalyzeItem> unionAnalyzeItems = new BindingList<MeasureAnalyzeItem>();
    }




    public class CircularMeasureInspectedInfo : CryResultInfo.CryResultInfo
    {
        public CircularMeasureInspectedInfo(string methName, MeasureMethType inspectMethType) : base(methName, inspectMethType)
        {
            ;
        }
        [DisplayName("半径")]
        public double dResultRadius { get; set; } = -1;
        [DisplayName("直径")]
        public double dResultDiameter { get; set; } = -1;
        [DisplayName("面积")]
        public double dResultArea { get; set; } = -1;
        [DisplayName("周长")]
        public double dResultCircumference { get; set; } = -1;


        public HObject PreprocessedImage = null;
    }

    public enum MethCircleMeasureAnalyzeType
    {
        半径,
        直径,
        周长,
        面积,
    }

}


