using HalconDotNet;
using Inspection_COW.MatchMeths;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Inspection_COW.InspectMeths
{
    public class Meth_DeepThreshold : Re_Threshold, ICOTInspectMeth
    {
        public Meth_DeepThreshold(string regionDir, string methName, LogNetD.ILogNet logNet = null) : base(regionDir, methName, InspectMethType.深度阈值检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.深度阈值检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.深度阈值检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.深度阈值检测 + "_" + methName + "\\" + "BaseParam.xml";
                if (logNet != null)
                {
                    this.logNet = logNet;
                }
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.深度阈值检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.深度阈值检测;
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
                        logNet.WriteError("方法:" + InspectMethType.深度阈值检测.ToString() + "_" + methName + "初始化失败");
                        logNet.WriteException(ex);
                    }
                }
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

        public DeepThresholdBaseParam baseParam = new DeepThresholdBaseParam();
        public DeepThresholdInspectParam inspectParam = new DeepThresholdInspectParam();
        public DeepThresholdJudgeParam judgeParam = new DeepThresholdJudgeParam();

        public LogNetD.ILogNet logNet;

        public InitStatus initStatus;
        #region 接口方法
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

        public JudgeParam GetJudgeParam()
        {
            return judgeParam;
        }
        public override bool InitParam()
        {
            try
            {
                //HOperatorSet.GenEmptyObj(out thresSingleGainRegion);
                //HOperatorSet.GenEmptyObj(out thresSingleRegion);
                //HOperatorSet.GenEmptyObj(out aimRegion);
                //HOperatorSet.GenEmptyObj(out emptyRegion);
                if (!base.InitParam())
                {
                    initStatus = InitStatus.方法检测参数文件不存在;
                    return false;
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(DeepThresholdInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(DeepThresholdBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(DeepThresholdJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as DeepThresholdInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as DeepThresholdJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as DeepThresholdBaseParam;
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
                base.SaveParam();

                if (inspectParam != null)
                {
                    if (inspectParam is DeepThresholdInspectParam)
                    {
                        this.inspectParam = inspectParam as DeepThresholdInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is DeepThresholdJudgeParam)
                    {
                        this.judgeParam = judgeParam as DeepThresholdJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is DeepThresholdBaseParam)
                    {
                        this.baseParam = baseParam as DeepThresholdBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(DeepThresholdInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(DeepThresholdJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(DeepThresholdBaseParam));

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

      
        public bool StartColorInspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {
            Inspect(imgs, regionParam, ref inspectResult, ref commonDatas, runMode);
            return true;
        }

        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.深度阈值检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.深度阈值检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.深度阈值检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("方法:" + InspectMethType.深度阈值检测 + "_" + baseParam.MethName + "更新路径异常");
                    logNet.WriteException(ex);
                }
                return false;
            }

        }
        #endregion
   
        private void Inspect(List<HObject> imgs, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {
            DeepThresholdInspectedInfo InspectedInfo;
            //是否开启深度二值检测
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                HObject emptyRegion;
                HObject partitionRegion;
                HObject selectRegion;
                HObject aimRegion;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out partitionRegion);
                HOperatorSet.GenEmptyObj(out selectRegion);
                HOperatorSet.GenEmptyObj(out aimRegion);

                HTuple isEqual = new HTuple(), num = new HTuple();
                HTuple allMean = new HTuple(), allDevia = new HTuple();
                HTuple mean = new HTuple(), devia = new HTuple();
                #endregion

                //根据单颗进行提取，并进行Gain值提取
                for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                {
                    try
                    {
                        //测试模式下不管OK  或者NG都要进行检测
                        InspectedInfo = new DeepThresholdInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        InspectedInfo.RegionColor = regionParam.RegionColor;

                        if (inspectResult.CryInspectMes[CryIndex].Result == false)
                        {
                            if (runMode == RunMode.自动模式)
                            {
                                continue;
                            }
                            else
                            {
                                goto Inspect;
                            }

                        }
                    Inspect:
                        aimRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out aimRegion);
                        //有无开启直接阈值
                        if ((inspectParam.FuctionMode & 0x02) != 0)
                        {
                            aimRegion.Dispose();
                            HOperatorSet.Threshold(inspectResult.CryInspectMes[CryIndex].CryImg, out aimRegion, inspectParam.TMin, inspectParam.TMax);
                        }
                        allMean.Dispose(); allDevia.Dispose();
                        HOperatorSet.Intensity(inspectResult.CryInspectMes[CryIndex].AffineRegion, inspectResult.CryInspectMes[CryIndex].CryImg, out allMean, out allDevia);

                        partitionRegion.Dispose();
                        HOperatorSet.PartitionRectangle(inspectResult.CryInspectMes[CryIndex].AffineRegion, out partitionRegion, inspectParam.ClipWidth, inspectParam.ClipHeight);
                        num.Dispose();
                        HOperatorSet.CountObj(partitionRegion, out num);
                        for (int i = 0; i < num; i++)
                        {
                            selectRegion.Dispose();
                            HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(selectRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                mean.Dispose(); devia.Dispose();
                                HOperatorSet.Intensity(selectRegion, inspectResult.CryInspectMes[CryIndex].CryImg, out mean, out devia);
                                int min = 0, max = 255;
                                if (inspectParam.Polarity == PolarityType.亮)
                                {
                                    min = mean + mean * inspectParam.GainRatio;
                                    if (min > 255)
                                    {
                                        min = 255;
                                    }
                                    else if (min < 0)
                                    {
                                        min = 0;
                                    }

                                }
                                else
                                {
                                    max = mean + mean * inspectParam.GainRatio;
                                    if (max > 255)
                                    {
                                        max = 255;
                                    }
                                    else if (max < 0)
                                    {
                                        max = 0;
                                    }

                                }
                                HObject imgObj;
                                HOperatorSet.ReduceDomain(inspectResult.CryInspectMes[CryIndex].CryImg, selectRegion, out imgObj);
                                HObject region;
                                Thresholding(imgObj, selectRegion, inspectResult.CryInspectMes[CryIndex], runMode, regionParam.RegionName, out region);
                                HObject trans;
                                HOperatorSet.Union2(aimRegion, region, out trans);
                                aimRegion.Dispose();
                                aimRegion = trans;

                                region.Dispose();
                                imgObj.Dispose();
                            }

                        }
                        CalJudgeMes(aimRegion, CryIndex, regionParam, ref inspectResult, ref InspectedInfo, runMode);
                        inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
                        JudgeStatus(CryIndex, regionParam, ref inspectResult, ref commonDatas, ref InspectedInfo);


                    }

                    catch (Exception ex)
                    {
                        inspectResult.CryInspectMes[CryIndex].Result = false;
                        inspectResult.CryInspectMes[CryIndex].CryNGLoca = CryNG.检测过程异常.ToString();
                        inspectResult.CryInspectMes[CryIndex].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString();
                        inspectResult.CryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        inspectResult.CryInspectMes[CryIndex].Bin = 999;

                        if (logNet != null)
                        {
                            logNet.WriteError(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                            logNet.WriteException(ex);
                        }
                    }
                }

                #region 变量释放

                aimRegion.Dispose();
                partitionRegion.Dispose();
                emptyRegion.Dispose();
                selectRegion.Dispose();

                allMean.Dispose();
                allDevia.Dispose();
                num.Dispose();
                mean.Dispose();
                devia.Dispose();
                isEqual.Dispose();
                #endregion

            }
            else
            {
                if (runMode != RunMode.自动模式)
                {
                    //方法就算没有开启，也需要加入信息用于判断
                    InspectedInfo = new DeepThresholdInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                    InspectedInfo.RegionColor = regionParam.RegionColor;
                    for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
                    {
                        inspectResult.CryInspectMes[i].cryInspectedInfos.Add(InspectedInfo);
                    }
                }
            }

        }

        /// <summary>
        /// 计算用来判断的数据
        /// </summary>
        /// <returns></returns>
        private InspectRunStatus CalJudgeMes(HObject defectRegion, int CryIndex, RegionParam regionParam, ref InspectResult inspectResult, ref DeepThresholdInspectedInfo cryInspectedInfo, RunMode runMode)
        {
            HObject defectJudgeRegion;
            HObject tranRegion;

            HOperatorSet.GenEmptyObj(out defectJudgeRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);

            HTuple regionNum = new HTuple(), JudegeNum = new HTuple();
            HTuple hv_Area = new HTuple(), hv_MaxArea = new HTuple(), hv_SumArea = new HTuple(), hv_AreaRation = new HTuple();


            tranRegion.Dispose();
            HOperatorSet.Connection(defectRegion, out tranRegion);

            defectJudgeRegion.Dispose();
            if ((judgeParam.JudgeMode & 0x01) != 0)
            {
                HOperatorSet.SelectShape(tranRegion, out defectJudgeRegion, "area", "and", judgeParam.DefectFilterSizeMin, judgeParam.DefectFilterSizeMax);
            }
            else
            {
                defectJudgeRegion = tranRegion;
            }
            if (runMode == RunMode.单颗模式)
            {
                DefectRegion defectRegionData = inspectResult.CryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                if (defectRegionData != null)
                {
                    defectRegionData.defectRegionInfos.Add(new DefectRegionInfo(baseParam.MethName + "_滤除", defectJudgeRegion.Clone()));
                }
            }
            regionNum.Dispose();
            HOperatorSet.CountObj(defectJudgeRegion, out regionNum);
            if (regionNum > 0)
            {
                JudegeNum.Dispose();
                HOperatorSet.CountObj(defectJudgeRegion, out JudegeNum);
                hv_Area.Dispose();
                HOperatorSet.RegionFeatures(defectJudgeRegion, "area", out hv_Area);
                hv_MaxArea.Dispose();
                HOperatorSet.TupleMax(hv_Area, out hv_MaxArea);
                hv_SumArea.Dispose();
                HOperatorSet.TupleSum(hv_Area, out hv_SumArea);
                if (regionParam.IsUseClipRegion)
                {
                    //如果使用了切割区域，该区域的 标准大小就已经变了，需要重新计算
                    hv_AreaRation.Dispose();
                    HOperatorSet.TupleDiv(hv_SumArea, regionParam.clipRegionShapeParams[CryIndex].RegionStandArea, out hv_AreaRation);
                }
                else
                {
                    hv_AreaRation.Dispose();
                    HOperatorSet.TupleDiv(hv_SumArea, regionParam.RegionStandArea, out hv_AreaRation);
                }

                hv_AreaRation = hv_AreaRation * 100;


                cryInspectedInfo.DefectAreaRation = hv_AreaRation.D;
                cryInspectedInfo.DefectMaxArea = hv_MaxArea.D;
                cryInspectedInfo.DefectNum = JudegeNum;

                inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(cryInspectedInfo);
            }
            else
            {
                inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(cryInspectedInfo);
            }

            defectJudgeRegion.Dispose();
            tranRegion.Dispose();


            regionNum.Dispose();
            JudegeNum.Dispose();
            hv_Area.Dispose();
            hv_MaxArea.Dispose();
            hv_SumArea.Dispose();
            hv_AreaRation.Dispose();

            return InspectRunStatus.检测正常;
        }

        /// <summary>
        /// 判断检测结果
        /// </summary>
        /// <param name="defectRegion"></param>
        /// <param name="CryIndex"></param>
        /// <param name="regionIndex"></param>
        /// <param name="inspectResult"></param>
        /// <returns></returns>
        private void JudgeStatus(int CryIndex, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, ref DeepThresholdInspectedInfo cryInspectedInfo)
        {

            if (inspectResult.CryInspectMes[CryIndex].Result == false)
            {

            }
            else
            {
                int regionIndex = regionParam.RegionIndex;
                // 判断大小
                //第三位 判断大小
                if ((judgeParam.JudgeMode & 0x04) != 0)
                {
                    if (cryInspectedInfo.DefectMaxArea > judgeParam.DefectMaxSize)
                    {
                        //判为NG
                        inspectResult.CryInspectMes[CryIndex].Result = false;
                        inspectResult.CryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        inspectResult.CryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵过大.ToString();
                        inspectResult.CryInspectMes[CryIndex].Bin = regionParam.NGBin;
                        inspectResult.CryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;

                    }
                    if (cryInspectedInfo.DefectMaxArea < judgeParam.DefectMinSize)
                    {
                        //判为NG
                        inspectResult.CryInspectMes[CryIndex].Result = false;
                        inspectResult.CryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        inspectResult.CryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵过小.ToString();
                        inspectResult.CryInspectMes[CryIndex].Bin = regionParam.NGBin;
                        inspectResult.CryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                }

                //判断比例
                //第四位 判断比例
                if ((judgeParam.JudgeMode & 0x08) != 0)
                {
                    if (cryInspectedInfo.DefectAreaRation > judgeParam.DefectRatioMax)
                    {
                        //判为NG
                        inspectResult.CryInspectMes[CryIndex].Result = false;
                        inspectResult.CryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        inspectResult.CryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵比例过大.ToString();
                        inspectResult.CryInspectMes[CryIndex].Bin = regionParam.NGBin;
                        inspectResult.CryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectAreaRation < judgeParam.DefectRatioMin)
                    {
                        //判为NG
                        inspectResult.CryInspectMes[CryIndex].Result = false;
                        inspectResult.CryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        inspectResult.CryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵比例过小.ToString();
                        inspectResult.CryInspectMes[CryIndex].Bin = regionParam.NGBin;
                        inspectResult.CryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                }

                //判断比例
                //第五位 判断个数
                if ((judgeParam.JudgeMode & 0x10) != 0)
                {
                    if (cryInspectedInfo.DefectNum > judgeParam.DefectNumMax)
                    {
                        //判为NG
                        inspectResult.CryInspectMes[CryIndex].Result = false;
                        inspectResult.CryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        inspectResult.CryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵数目过多.ToString();
                        inspectResult.CryInspectMes[CryIndex].Bin = regionParam.NGBin;
                        inspectResult.CryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectNum < judgeParam.DefectNumMin)
                    {
                        //判为NG
                        inspectResult.CryInspectMes[CryIndex].Result = false;
                        inspectResult.CryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                        inspectResult.CryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵数目过少.ToString();
                        inspectResult.CryInspectMes[CryIndex].Bin = regionParam.NGBin;
                        inspectResult.CryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                }
             
            }


        JudegeStatusEnd:;

        }

     
    }

    public class DeepThresholdBaseParam : BaseParam
    {

    }

    public class DeepThresholdInspectParam : InspectParam
    {
        public int FuctionMode = 0;

        public int ClipWidth { get; set; }
        public int ClipHeight { get; set; }

        public int TMin { get; set; }

        public int TMax { get; set; }

        public int mPolarityType = 1;
        [XmlIgnore]
        public PolarityType Polarity
        {
            get { return (PolarityType)mPolarityType; }
            set { mPolarityType = (int)value; }
        }

        public double GainRatio { get; set; }
    }

    public class DeepThresholdJudgeParam : JudgeParam
    {
        /// <summary>
        /// 判断开启
        /// </summary>
        public int JudgeMode { get; set; }


        /// <summary>
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterSizeMin { get; set; }

        /// <summary>
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterSizeMax { get; set; }

        /// <summary>
        /// 瑕疵最小面积
        /// </summary>
        public double DefectMinSize { get; set; }

        /// <summary>
        /// 瑕疵最大面积
        /// </summary>
        public double DefectMaxSize { get; set; }

        /// <summary>
        /// 瑕疵最大比例
        /// </summary>
        public double DefectRatioMax { get; set; }

        /// <summary>
        /// 瑕疵最小比例
        /// </summary>
        public double DefectRatioMin { get; set; }

        /// <summary>
        /// 瑕疵最少数目
        /// </summary>
        public double DefectNumMin { get; set; }

        /// <summary>
        /// 瑕疵最多数目
        /// </summary>
        public double DefectNumMax { get; set; }

    }

    public class DeepThresholdInspectedInfo : CryInspectedInfo
    {
        public DeepThresholdInspectedInfo(string regionName, string methName, InspectMethType inspectMethType) : base(regionName, methName, inspectMethType)
        {
        
        }
        /// <summary>
        /// 区域颜色
        /// </summary>
        public Color RegionColor;


        /// <summary>
        /// 最大瑕疵面积
        /// </summary>
        public double DefectMaxArea = 0;

        /// <summary>
        /// 瑕疵数量
        /// </summary>
        public int DefectNum = 0;

        /// <summary>
        /// 瑕疵面积占该区域的比例
        /// </summary>
        public double DefectAreaRation = 0;


    }
}
