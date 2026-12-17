using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using HalconDotNet;
using InspectionSystem.MatchMeths;

namespace InspectionSystem.InspectMeths
{
    public class Meth_VarThreshold :Re_VarThreshold, ICOTInspectMeth
    {
        #region 构造
        public Meth_VarThreshold(string regionDir, string methName,LogNetD.ILogNet logNet=null):base(regionDir,methName, InspectMethType.线状区域瑕疵检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.线状区域瑕疵检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.线状区域瑕疵检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.线状区域瑕疵检测 + "_" + methName + "\\" + "BaseParam.xml";
                if (logNet!=null)
                {
                    this.logNet = logNet;
                }
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.线状区域瑕疵检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.线状区域瑕疵检测;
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
                        logNet.WriteError("方法:" + InspectMethType.线状区域瑕疵检测.ToString() + "_" + methName + "初始化失败");
                        logNet.WriteException(ex);
                    }
                }
            }
        }
        #endregion

        #region 变量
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
        /// 基础参数
        /// </summary>
        public VarThresholdBaseParam baseParam = new VarThresholdBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public VarThresholdInspectParam inspectParam = new VarThresholdInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public VarThresholdJudgeParam judgeParam = new VarThresholdJudgeParam();

        /// <summary>
        /// 日志对象
        /// </summary>
        public LogNetD.ILogNet logNet; 

        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;


        #endregion

        #region 检测变量定义
        #endregion

        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_VarThreshold)
            {
                Meth_VarThreshold Meth = meth as Meth_VarThreshold;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_VarThreshold)
            {
                Meth_VarThreshold Meth = meth as Meth_VarThreshold;
                judgeParam = Meth.judgeParam;
            }
        }
        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.线状区域瑕疵检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.线状区域瑕疵检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.线状区域瑕疵检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError("方法:" + InspectMethType.线状区域瑕疵检测 + "_" + baseParam.MethName + "更新路径异常");
                    logNet.WriteException(ex);
                }
                return false;
            }
        }

        public InitStatus GetInitStatus()
        {
            return initStatus;
        }

  
        public bool StartColorInspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        {
            Inspect(imgs, matchResult, regionParam, ref inspectResult,ref cryInspectMes, ref commonDatas, runMode);
            return true;
        }

        public override bool InitParam()
        {
            try
            {
              
                if (!base.InitParam())
                {
                    initStatus = InitStatus.方法检测参数文件不存在;
                    return false;
                } 

                XmlSerializer xsInspect = new XmlSerializer(typeof(VarThresholdInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(VarThresholdBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(VarThresholdJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as VarThresholdInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as VarThresholdJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as VarThresholdBaseParam;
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


        public bool SaveParam(InspectParam inspectParam = null, JudgeParam judgeParam = null, BaseParam baseParam = null)
        {
            try
            {
                base.SaveParam();
                if (inspectParam != null)
                {
                    if (inspectParam is VarThresholdInspectParam)
                    {
                        this.inspectParam = inspectParam as VarThresholdInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is VarThresholdJudgeParam)
                    {
                        this.judgeParam = judgeParam as VarThresholdJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is VarThresholdBaseParam)
                    {
                        this.baseParam = baseParam as VarThresholdBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(VarThresholdInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(VarThresholdJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(VarThresholdBaseParam));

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

        public bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes, out string classFlag)
        {
            analyzeMes = "";
            workMes = "";
            classFlag = judgeParam.ClassFlag;
            try
            {
                switch ((ThresholdAnalyzeType)judgeParam.AnalyzeType)
                {
                    case ThresholdAnalyzeType.瑕疵滤除大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectFilterSizeMin, judgeParam.DefectFilterSizeMax);
                        break;
                    case ThresholdAnalyzeType.长度滤除大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectStandLengthMin, judgeParam.DefectStandLengthMax);
                        break;
                    case ThresholdAnalyzeType.瑕疵大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectMinSize, judgeParam.DefectMaxSize);
                        break;
                    case ThresholdAnalyzeType.瑕疵比例大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectRatioMin, judgeParam.DefectRatioMax);
                        break;
                    case ThresholdAnalyzeType.瑕疵数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectNumMin, judgeParam.DefectNumMax);
                        break;
                    case ThresholdAnalyzeType.瑕疵长度异常数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectLengthNumMin, judgeParam.DefectLengthNumMax);
                        break;
                    case ThresholdAnalyzeType.瑕疵长度严重异常:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectSeriousLengthMin, judgeParam.DefectSeriousLengthMax);
                        break;
                    case ThresholdAnalyzeType.瑕疵最小圆度范围:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectCircularityMin, judgeParam.DefectCircularityMax);
                        break;
                    case ThresholdAnalyzeType.瑕疵最多空洞数范围:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectHoleNumMin, judgeParam.DefectHoleNumMax);
                        break;
                    case ThresholdAnalyzeType.瑕疵密集占比范围:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectSkeRationMin, judgeParam.DefectSkeRationMax);
                        break;
                    //case ThresholdAnalyzeType.瑕疵外接矩形长:
                    //    analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.RectangleWMin, judgeParam.RectangleWMax);
                    //    break;
                    //case ThresholdAnalyzeType.瑕疵外接矩形宽:
                    //    analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.RectangleHMin, judgeParam.RectangleHMax);
                    //    break;
                    default:
                        analyzeMes += "未定义数据类型";
                        break;
                }
                return true;
            }
            catch (Exception ex)
            {
                workMes += ex.Message;
                return false;
            }
        }

        public void DisposeData()
        {
           
        }
        #endregion

        private void Inspect(List<HObject> imgs, MatchMeths.MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        {
            ///// <summary>
            ///// 检测参数
            ///// </summary>
            VarThresholdCryInspectedInfo cryInspectedInfo;
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject emptyRegion;
                HObject finalThresRegion;
                HObject tranRegion;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out finalThresRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);

                HTuple isEqual = new HTuple();

                List<CProcessImageData> preImgs = new List<CProcessImageData>();
                HObject AllAffineRegion;
                HOperatorSet.GenEmptyRegion(out AllAffineRegion);
                #endregion
                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    HObject unionRegion_T1;
                    HOperatorSet.Union2(AllAffineRegion, cryInspectMes[i].AffineRegion, out unionRegion_T1);
                    AllAffineRegion.Dispose();
                    AllAffineRegion = unionRegion_T1;
                }
                bool bret = ImgPreProcess(imgs, AllAffineRegion, out preImgs);
                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    try
                    {
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                        DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
                        finalThresRegion.Dispose();
                     
                        if (inspectParam.ZoomRegion && inspectParam.ZoomSize != 0)
                        {
                            if (inspectParam.ZoomSize > 0)
                            {
                                tranRegion.Dispose();
                                HOperatorSet.DilationRectangle1(cryInspectMes[i].AffineRegion, out tranRegion, inspectParam.ZoomSize * 2 + 1, inspectParam.ZoomSize * 2 + 1);
                            }
                            else if (inspectParam.ZoomSize < 0)
                            {
                                int a = Math.Abs(inspectParam.ZoomSize);
                                tranRegion.Dispose();
                                HOperatorSet.ErosionRectangle1(cryInspectMes[i].AffineRegion, out tranRegion, a * 2 + 1, a * 2 + 1);
                            }
                            Thresholding(imgs, preImgs, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);                                                
                        }
                        else
                        {
                            Thresholding(imgs, preImgs, cryInspectMes[i].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
                        }
                   
                        if (runMode == RunMode.单颗模式)
                        {
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                defectInfo_Thres.AddDefectRegion(finalThresRegion);
                                defectMethInfo.defectInfos.Add(defectInfo_Thres);
                            }
                            else
                            {
                                defectMethInfo.defectInfos.Add(defectInfo_Thres);
                            }
                        }
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            if (runMode != RunMode.自动模式)
                            {
                                HOperatorSet.Union2(inspectResult.AllInspectRegion, finalThresRegion, out inspectResult.AllInspectRegion);
                            }
                            //正常的晶粒流程
                            cryInspectedInfo = new VarThresholdCryInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                        
                            CalJudgeMes(finalThresRegion, i, regionParam, ref inspectResult, ref cryInspectMes, ref cryInspectedInfo, runMode, defectMethInfo);
                            if (runMode == RunMode.单颗模式)
                            {
                                DefectRegion defectRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                                if (defectRegion != null)
                                {
                                    defectRegion.methInspectInfos.Add(defectMethInfo);
                                }
                            }
                        }
                        else
                        {
                            cryInspectedInfo = new VarThresholdCryInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                       
                            cryInspectedInfo.DefectAreaRation = 0;
                            cryInspectedInfo.DefectMaxArea = 0;
                            cryInspectedInfo.DefectNum = 0;
                            cryInspectedInfo.DefectLengthErrorSerious = 0;
                            cryInspectedInfo.DefectLengthErrorNum = 0;
                            if (runMode == RunMode.单颗模式)
                            {
                                DefectRegion defectRegion = inspectResult.CryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                                if (defectRegion != null)
                                {
                                    defectRegion.methInspectInfos.Add(defectMethInfo);
                                }
                            }
                            cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
                        }
                        JudgeStatus(i, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);
                    }
                    catch (Exception ex)
                    {
                        cryInspectMes[i].Result = false;
                        cryInspectMes[i].Bin = 999;
                        cryInspectMes[i].CryNGLoca = CryNG.检测过程异常.ToString();
                        cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                           commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                           CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                           999,
                           regionParam.RegionColor.ToArgb(),
                           commonDatas.CurrentResultDataType));

                        cryInspectMes[i].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + "gain值运行异常_" + ex.ToString();
                        cryInspectMes[i].NGRegionColor = regionParam.RegionColor.ToArgb();

                        if (logNet != null)
                        {
                            logNet.WriteError(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                            logNet.WriteException(ex);
                        }
                    }
                }
                #region 变量释放
                emptyRegion.Dispose();
                finalThresRegion.Dispose();
                tranRegion.Dispose();

                isEqual.Dispose();
                if (AllAffineRegion != null) AllAffineRegion.Dispose();
                foreach(var item in preImgs)
                {
                    item.DisposeData();
                }
                #endregion
            }
           
        }


        /// <summary>
        /// 判断检测结果
        /// </summary>
        /// <param name="defectRegion"></param>
        /// <param name="CryIndex"></param>
        /// <param name="regionIndex"></param>
        /// <param name="inspectResult"></param>
        /// <returns></returns>
        private void JudgeStatus(int CryIndex, RegionParam regionParam, ref InspectResult inspectResult,ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas,ref VarThresholdCryInspectedInfo cryInspectedInfo)
        {
            int regionIndex = regionParam.RegionIndex;
            // 判断大小
            //第三位 判断大小
            if ((judgeParam.JudgeMode & 0x04) != 0)
            {
                if (cryInspectedInfo.DefectMaxArea > judgeParam.DefectMaxSize)
                {
                    //判为NG
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵过大.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                    goto JudegeStatusEnd;

                }
                if (cryInspectedInfo.DefectMaxArea < judgeParam.DefectMinSize)
                {
                    //判为NG
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵过小.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵过小.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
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
                   cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵比例过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵比例过大.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                    goto JudegeStatusEnd;
                }
                if (cryInspectedInfo.DefectAreaRation < judgeParam.DefectRatioMin)
                {
                    //判为NG
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                      commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                      CryNG.瑕疵比例过小.ToString(),
                      baseParam.MethNGBin,
                      regionParam.RegionColor.ToArgb(),
                      commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵比例过小.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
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
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                      commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                      CryNG.瑕疵数目过多.ToString(),
                      baseParam.MethNGBin,
                      regionParam.RegionColor.ToArgb(),
                      commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵数目过多.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                    goto JudegeStatusEnd;
                }
                if (cryInspectedInfo.DefectNum < judgeParam.DefectNumMin)
                {
                    //判为NG
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                         CryNG.瑕疵数目过少.ToString(),
                         baseParam.MethNGBin,
                         regionParam.RegionColor.ToArgb(),
                         commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵数目过少.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                    goto JudegeStatusEnd;
                }
            }

            //判断比例
            //第六位 判断长度个数
            if ((judgeParam.JudgeMode & 0x20) != 0)
            {
                if (cryInspectedInfo.DefectLengthErrorNum > judgeParam.DefectLengthNumMax)
                {
                    //判为NG
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                         CryNG.瑕疵长度异常数目过多.ToString(),
                         baseParam.MethNGBin,
                         regionParam.RegionColor.ToArgb(),
                         commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵长度异常数目过多.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                    goto JudegeStatusEnd;
                }
                if (cryInspectedInfo.DefectLengthErrorNum < judgeParam.DefectLengthNumMin)
                {
                    //判为NG
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                         CryNG.瑕疵长度异常数目过少.ToString(),
                         baseParam.MethNGBin,
                         regionParam.RegionColor.ToArgb(),
                         commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵长度异常数目过少.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                    goto JudegeStatusEnd;
                }
            }
        
            //第七位 判断最长度NG
            if ((judgeParam.JudgeMode & 0x40) != 0)
            {
                if (cryInspectedInfo.DefectLengthErrorSerious > judgeParam.DefectSeriousLengthMax)
                {
                    //判为NG
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                         CryNG.瑕疵长度异常严重.ToString(),
                         baseParam.MethNGBin,
                         regionParam.RegionColor.ToArgb(),
                         commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵长度异常严重.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                    goto JudegeStatusEnd;
                }
                if (cryInspectedInfo.DefectLengthErrorSerious < judgeParam.DefectSeriousLengthMin)
                {
                    //判为NG
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                      commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                      CryNG.瑕疵长度异常严重.ToString(),
                      baseParam.MethNGBin,
                      regionParam.RegionColor.ToArgb(),
                      commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵长度异常严重.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                    goto JudegeStatusEnd;
                }
            }
            //判断圆度
            if ((judgeParam.JudgeMode & 0x80) != 0)
            {
                if (cryInspectedInfo.DefectMinCircularity > judgeParam.DefectCircularityMax)
                {
                    //判为NG
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                       commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                       CryNG.瑕疵最小圆度值过大.ToString(),
                       baseParam.MethNGBin,
                       regionParam.RegionColor.ToArgb(),
                       commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵最小圆度值过大.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                    goto JudegeStatusEnd;
                }
                if (cryInspectedInfo.DefectMinCircularity < judgeParam.DefectCircularityMin)
                {
                    //判为NG
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                         CryNG.瑕疵最小圆度值过小.ToString(),
                         baseParam.MethNGBin,
                         regionParam.RegionColor.ToArgb(),
                         commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵最小圆度值过小.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                    goto JudegeStatusEnd;
                }
            }
            if ((judgeParam.JudgeMode & 0x100) != 0)
            {
                if (cryInspectedInfo.DefectMaxHoleNum > judgeParam.DefectHoleNumMax)
                {
                    //判为NG
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                          commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                          CryNG.瑕疵空洞数过多.ToString(),
                          baseParam.MethNGBin,
                          regionParam.RegionColor.ToArgb(),
                          commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵空洞数过多.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                    goto JudegeStatusEnd;
                }
                if (cryInspectedInfo.DefectMaxHoleNum < judgeParam.DefectHoleNumMin)
                {
                    //判为NG
                    cryInspectMes[CryIndex].Result = false;
                    cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                          commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                          CryNG.瑕疵空洞数过少.ToString(),
                          baseParam.MethNGBin,
                          regionParam.RegionColor.ToArgb(),
                          commonDatas.CurrentResultDataType));

                    cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵空洞数过少.ToString();
                    cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                    cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                    goto JudegeStatusEnd;
                }
            }
            if ((judgeParam.JudgeMode & 0x200) != 0)
            {
                if (cryInspectedInfo.DefectMaxSkeleRation == -1)//默认OK不进行判断
                {

                }
                else
                {
                    if (cryInspectedInfo.DefectMaxSkeleRation > judgeParam.DefectSkeRationMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].Result = false;
                        cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                         CryNG.瑕疵密集占比值过多.ToString(),
                         baseParam.MethNGBin,
                         regionParam.RegionColor.ToArgb(),
                         commonDatas.CurrentResultDataType));

                        cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵密集占比值过多.ToString();
                        cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                        cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectMaxSkeleRation < judgeParam.DefectSkeRationMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].Result = false;
                        cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                         CryNG.瑕疵密集占比值过少.ToString(),
                         baseParam.MethNGBin,
                         regionParam.RegionColor.ToArgb(),
                         commonDatas.CurrentResultDataType));

                        cryInspectMes[CryIndex].CryNGReason = CryNG.瑕疵密集占比值过少.ToString();
                        cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
                        cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
                        goto JudegeStatusEnd;
                    }
                }
            }
            JudegeStatusEnd:;

        }

        /// <summary>
        /// 计算用来判断的数据
        /// </summary>
        /// <returns></returns>
        private InspectRunStatus CalJudgeMes(HObject defectRegion, int CryIndex, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref VarThresholdCryInspectedInfo cryInspectedInfo, RunMode runMode,DefectMethInfo defectMethInfo)
        {
            HObject defectJudgeRegion;
            HObject tranRegion;

            HOperatorSet.GenEmptyObj(out defectJudgeRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);

            HTuple regionNum = new HTuple(), JudegeNum=new HTuple();
            HTuple hv_Area=new HTuple(), hv_MaxArea=new HTuple(), hv_SumArea=new HTuple(), hv_AreaRation=new HTuple();
            HTuple hv_ScratchWidth = new HTuple(), hv_ScratchHeight = new HTuple(), hv_MaxScratchLength = new HTuple(), ScratchLengths = new HTuple();
            HTuple width = new HTuple(), height = new HTuple();
            HTuple scratchNum = new HTuple(), judgeTuple = new HTuple(), greaterIndex = new HTuple();

            HTuple hv_circularity = new HTuple(), hv_minCircularity = new HTuple();
            HTuple hv_holeNum = new HTuple(), hv_maxHoleNum = new HTuple();

            tranRegion.Dispose();
            HOperatorSet.Connection(defectRegion, out tranRegion);
            int regionIndex = regionParam.RegionIndex;
           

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
                DefectRegion defectRegionData = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                if (defectRegionData != null)
                {
                    defectRegionData.defectRegionInfos.Add(new DefectInfo(baseParam.MethName + "_滤除", defectJudgeRegion.Clone()));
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

                if ((judgeParam.JudgeMode & 0x200) != 0)//开启区域骨骼面积比例
                {
                    HObject skele;
                    HTuple skeleArea;
                    HTuple maxRatio;
                    HTuple skeRatio;
                    HOperatorSet.Skeleton(defectJudgeRegion, out skele);
                    HOperatorSet.RegionFeatures(skele, "area", out skeleArea);
                    HOperatorSet.TupleDiv(skeleArea, hv_Area, out skeRatio);
                    HOperatorSet.TupleMax(skeRatio, out maxRatio);

                    if (runMode == RunMode.单颗模式)
                    {
                        defectMethInfo.defectInfos.Add(new DefectInfo(baseParam.MethName + "_滤除", defectJudgeRegion.Clone()));
                    }

                    cryInspectedInfo.DefectMaxSkeleRation = maxRatio.D;
                    skele.Dispose();
                    skeleArea.Dispose();
                    skeRatio.Dispose();
                    maxRatio.Dispose();
                }

                hv_MaxArea.Dispose();
                HOperatorSet.TupleMax(hv_Area, out hv_MaxArea);
                hv_circularity.Dispose();
                HOperatorSet.RegionFeatures(defectJudgeRegion, "circularity", out hv_circularity);

                hv_minCircularity.Dispose();
                HOperatorSet.TupleMin(hv_circularity, out hv_minCircularity);
                if (runMode == RunMode.单颗模式)
                {
                    for (int i = 0; i < hv_circularity.Length; i++)
                    {
                        if (hv_circularity[i]== hv_minCircularity.D)
                        {
                            HObject tran;
                            HOperatorSet.SelectObj(defectJudgeRegion, out tran, i + 1);

                            defectMethInfo.defectInfos.Add(new DefectInfo(baseParam.MethName + "_最小圆度瑕疵", tran.Clone()));

                            tran.Dispose();
                            break;
                        }
                    }
                  
                }

                hv_holeNum.Dispose();
                HOperatorSet.RegionFeatures(defectJudgeRegion, "holes_num", out hv_holeNum);
                hv_maxHoleNum.Dispose();
                HOperatorSet.TupleMax(hv_holeNum, out hv_maxHoleNum);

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
                //缺陷的划伤相关信息

                hv_ScratchWidth.Dispose();
                HOperatorSet.RegionFeatures(defectJudgeRegion, "width", out hv_ScratchWidth);
                hv_ScratchHeight.Dispose();
                HOperatorSet.RegionFeatures(defectJudgeRegion, "height", out hv_ScratchHeight);
                width.Dispose();
                HOperatorSet.TupleMult(hv_ScratchWidth, hv_ScratchWidth, out width);
                height.Dispose();
                HOperatorSet.TupleMult(hv_ScratchHeight, hv_ScratchHeight, out height);
                ScratchLengths.Dispose();
                HOperatorSet.TupleAdd(width, height, out ScratchLengths);
                HTuple ScratchLengthsTemp;
                HOperatorSet.TupleSqrt(ScratchLengths, out ScratchLengthsTemp);
                ScratchLengths.Dispose();
                ScratchLengths = ScratchLengthsTemp;
                scratchNum.Dispose();
                HOperatorSet.TupleLength(ScratchLengths, out scratchNum);
                if (scratchNum>0)
                {
                    //第二位，长度滤除
                    if ((judgeParam.JudgeMode & 0x02) != 0)
                    {
                        judgeTuple.Dispose();
                        HOperatorSet.TupleGenConst(scratchNum, judgeParam.DefectStandLengthMin, out judgeTuple);
                        greaterIndex.Dispose();
                        HOperatorSet.TupleGreaterElem(ScratchLengths, judgeTuple, out greaterIndex);
                        HTuple ScratchLengthsTemp2;
                        HOperatorSet.TupleSelectMask(ScratchLengths, greaterIndex, out ScratchLengthsTemp2);
                        ScratchLengths.Dispose();
                        ScratchLengths = ScratchLengthsTemp2;
                        scratchNum.Dispose();
                        HOperatorSet.TupleLength(ScratchLengths, out scratchNum);
                        if (scratchNum > 0)
                        {
                            judgeTuple.Dispose();
                            HOperatorSet.TupleGenConst(scratchNum, judgeParam.DefectStandLengthMax, out judgeTuple);
                            greaterIndex.Dispose();
                            HOperatorSet.TupleLessElem(ScratchLengths, judgeTuple, out greaterIndex);
                            HTuple ScratchLengthsTemp3;
                            HOperatorSet.TupleSelectMask(ScratchLengths, greaterIndex, out ScratchLengthsTemp3);
                            ScratchLengths.Dispose();
                            ScratchLengths = ScratchLengthsTemp3;
                            scratchNum.Dispose();
                            HOperatorSet.TupleLength(ScratchLengths, out scratchNum);
                        }
                        else
                        {
                            scratchNum = 0;
                        }
                    }
                    if (scratchNum == 0)
                    {
                        hv_MaxScratchLength = 0;
                    }
                    else
                    {
                        hv_MaxScratchLength.Dispose();
                        HOperatorSet.TupleMax(ScratchLengths, out hv_MaxScratchLength);
                    }
                }
                else
                {
                    hv_MaxScratchLength = 0;
                }

                cryInspectedInfo.DefectAreaRation = hv_AreaRation.D;
                cryInspectedInfo.DefectMaxArea = hv_MaxArea.D;
                cryInspectedInfo.DefectNum = JudegeNum;
                cryInspectedInfo.DefectLengthErrorSerious = hv_MaxScratchLength.D;
                cryInspectedInfo.DefectLengthErrorNum = scratchNum;
                cryInspectedInfo.DefectMinCircularity = hv_minCircularity.D;
                cryInspectedInfo.DefectMaxHoleNum = hv_maxHoleNum.D;
                cryInspectMes[CryIndex].cryInspectedInfos.Add(cryInspectedInfo);
            }
            else
            {
                cryInspectMes[CryIndex].cryInspectedInfos.Add(cryInspectedInfo);
            }

            defectJudgeRegion.Dispose();
            tranRegion.Dispose();



            regionNum.Dispose();
            JudegeNum.Dispose();
            hv_Area.Dispose();
            hv_MaxArea.Dispose();
            hv_SumArea.Dispose();
            hv_circularity.Dispose();
            hv_minCircularity.Dispose();
            hv_holeNum.Dispose();
            hv_maxHoleNum.Dispose();
            hv_AreaRation.Dispose();
            hv_ScratchWidth.Dispose();
            hv_ScratchHeight.Dispose();
            hv_MaxScratchLength.Dispose();
            ScratchLengths.Dispose();
            width.Dispose();
            height.Dispose();
            scratchNum.Dispose();
            judgeTuple.Dispose();
            greaterIndex.Dispose();


            return InspectRunStatus.检测正常;
        }

        public void StartDieInspect(HObject region, RegionParam regionParam, MatchResult matchResult, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            ///// <summary>
            ///// 检测参数
            ///// </summary>
            VarThresholdCryInspectedInfo cryInspectedInfo;
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject emptyRegion;
                HObject finalThresRegion;
                HObject tranRegion;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out finalThresRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);

                HTuple isEqual = new HTuple();
                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;
                List<HObject> inspectImg;
                List<CProcessImageData> preImgs = new List<CProcessImageData>();
                HObject AllAffineRegion;
                HOperatorSet.GenEmptyRegion(out AllAffineRegion);
                #endregion
                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    HObject unionRegion_T1;
                    HOperatorSet.Union2(AllAffineRegion, region, out unionRegion_T1);
                    AllAffineRegion.Dispose();
                    AllAffineRegion = unionRegion_T1;
                }
                if (useTranImg)
                {
                    inspectImg = cryInspectMes[CryIndex].TranCryImages;
                }
                else
                {
                    inspectImg = cryInspectMes[CryIndex].CryImages[inspectItemIndex].CryImages;
                }
                bool bret = ImgPreProcess(imgs, AllAffineRegion, out preImgs);
                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    try
                    {
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                        DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
                        finalThresRegion.Dispose();

                        if (inspectParam.ZoomRegion && inspectParam.ZoomSize != 0)
                        {
                            if (inspectParam.ZoomSize > 0)
                            {
                                tranRegion.Dispose();
                                HOperatorSet.DilationRectangle1(cryInspectMes[i].AffineRegion, out tranRegion, inspectParam.ZoomSize * 2 + 1, inspectParam.ZoomSize * 2 + 1);
                            }
                            else if (inspectParam.ZoomSize < 0)
                            {
                                int a = Math.Abs(inspectParam.ZoomSize);
                                tranRegion.Dispose();
                                HOperatorSet.ErosionRectangle1(cryInspectMes[i].AffineRegion, out tranRegion, a * 2 + 1, a * 2 + 1);
                            }
                            Thresholding(imgs, preImgs, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
                        }
                        else
                        {
                            Thresholding(imgs, preImgs, cryInspectMes[i].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
                        }

                        if (runMode == RunMode.单颗模式)
                        {
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                defectInfo_Thres.AddDefectRegion(finalThresRegion);
                                defectMethInfo.defectInfos.Add(defectInfo_Thres);
                            }
                            else
                            {
                                defectMethInfo.defectInfos.Add(defectInfo_Thres);
                            }
                        }
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            if (runMode != RunMode.自动模式)
                            {
                                HOperatorSet.Union2(inspectResult.AllInspectRegion, finalThresRegion, out inspectResult.AllInspectRegion);
                            }
                            //正常的晶粒流程
                            cryInspectedInfo = new VarThresholdCryInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);

                            CalJudgeMes(finalThresRegion, i, regionParam, ref inspectResult, ref cryInspectMes, ref cryInspectedInfo, runMode, defectMethInfo);
                            if (runMode == RunMode.单颗模式)
                            {
                                DefectRegion defectRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                                if (defectRegion != null)
                                {
                                    defectRegion.methInspectInfos.Add(defectMethInfo);
                                }
                            }
                        }
                        else
                        {
                            cryInspectedInfo = new VarThresholdCryInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);

                            cryInspectedInfo.DefectAreaRation = 0;
                            cryInspectedInfo.DefectMaxArea = 0;
                            cryInspectedInfo.DefectNum = 0;
                            cryInspectedInfo.DefectLengthErrorSerious = 0;
                            cryInspectedInfo.DefectLengthErrorNum = 0;
                            if (runMode == RunMode.单颗模式)
                            {
                                DefectRegion defectRegion = inspectResult.CryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                                if (defectRegion != null)
                                {
                                    defectRegion.methInspectInfos.Add(defectMethInfo);
                                }
                            }
                            cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
                        }
                        JudgeStatus(i, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);
                    }
                    catch (Exception ex)
                    {
                        cryInspectMes[i].Result = false;
                        cryInspectMes[i].Bin = 999;
                        cryInspectMes[i].CryNGLoca = CryNG.检测过程异常.ToString();
                        cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                           commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                           CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                           999,
                           regionParam.RegionColor.ToArgb(),
                           commonDatas.CurrentResultDataType));

                        cryInspectMes[i].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + "gain值运行异常_" + ex.ToString();
                        cryInspectMes[i].NGRegionColor = regionParam.RegionColor.ToArgb();

                        if (logNet != null)
                        {
                            logNet.WriteError(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                            logNet.WriteException(ex);
                        }
                    }
                }
                #region 变量释放
                emptyRegion.Dispose();
                finalThresRegion.Dispose();
                tranRegion.Dispose();

                isEqual.Dispose();
                if (AllAffineRegion != null) AllAffineRegion.Dispose();
                foreach (var item in preImgs)
                {
                    item.DisposeData();
                }
                #endregion
            }
        }

     
    }

    public class VarThresholdBaseParam : BaseParam
    {
   
    }
    public class VarThresholdInspectParam : InspectParam
    {
        public int FuctionMode { get; set; }

        public bool ZoomRegion { get; set; } = false;

        public int ZoomSize { get; set; } = -1;
        public bool UseCompareReust { get; set; } = false;
        public bool UseGlobalAverageGray { get; set; } = false;
    }
  
    public class VarThresholdJudgeParam : JudgeParam
    {
        /// <summary>
        /// 判断开启
        /// </summary>
        public int JudgeMode { get; set; }


        /// <summary>
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterSizeMin { get; set; } = 9;

        /// <summary>
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterSizeMax { get; set; } = 9999999999;

        /// <summary>
        /// 瑕疵最小面积
        /// </summary>
        public double DefectMinSize { get; set; } = 0;

        /// <summary>
        /// 瑕疵最大面积
        /// </summary>
        public double DefectMaxSize { get; set; } = 200;

        /// <summary>
        /// 瑕疵最大比例
        /// </summary>
        public double DefectRatioMax { get; set; } = 10;

        /// <summary>
        /// 瑕疵最小比例
        /// </summary>
        public double DefectRatioMin { get; set; } = 0;

        /// <summary>
        /// 瑕疵最少数目
        /// </summary>
        public double DefectNumMin { get; set; } = 0;

        /// <summary>
        /// 瑕疵最多数目
        /// </summary>
        public double DefectNumMax { get; set; } = 5;

        /// <summary>
        /// 瑕疵最小圆度范围Min
        /// </summary>
        public double DefectCircularityMin { get; set; } = 0.1;

        /// <summary>
        /// 瑕疵最小圆度范围Max
        /// </summary>
        public double DefectCircularityMax { get; set; } = 1;
        /// <summary>
        /// 瑕疵最多空洞数范围Min
        /// </summary>
        public double DefectHoleNumMin { get; set; } = 0.1;

        /// <summary>
        /// 瑕疵最多空洞数范围Max
        /// </summary>
        public double DefectHoleNumMax { get; set; } = 1;

        /// <summary>
        /// 瑕疵最多空洞数范围Min
        /// </summary>
        public double DefectSkeRationMin { get; set; } = 0.1;

        /// <summary>
        /// 瑕疵最多空洞数范围Max
        /// </summary>
        public double DefectSkeRationMax { get; set; } = 1;

        /// <summary>
        /// 瑕疵严重长度
        /// </summary>
        public double DefectSeriousLengthMax { get; set; } = 50;

        /// <summary>
        /// 瑕疵严重长度
        /// </summary>
        public double DefectSeriousLengthMin { get; set; } = 0;

        /// <summary>
        /// 瑕疵长度NG数目最少
        /// </summary>
        public double DefectLengthNumMin { get; set; } = 0;

        /// <summary>
        /// 瑕疵长度NG数目最多
        /// </summary>
        public double DefectLengthNumMax { get; set; } = 5;


        /// <summary>
        /// 瑕疵标准长度
        /// </summary>
        public double DefectStandLengthMin { get; set; }
        /// <summary>
        /// 瑕疵标准长度
        /// </summary>
        public double DefectStandLengthMax { get; set; }
        /// <summary>
        /// 该区域的标准大小
        /// </summary>
        public double StandardAreaSize { get; set; }
    }

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class VarThresholdCryInspectedInfo : CryInspectedInfo
    {
        public VarThresholdCryInspectedInfo(string dieTypeName, string dieName, string regionName, string methName, InspectMethType inspectMethType, Color color) : base(dieTypeName, dieName, regionName, methName, inspectMethType, color)
        {

        }



        /// <summary>
        /// 瑕疵严重异常长度
        /// </summary>
        [DisplayName("严重异常长度")]
        public double DefectLengthErrorSerious { get; set; } = 0;

        /// <summary>
        /// 瑕疵长度异常数目
        /// </summary>
        [DisplayName("长度异常数目")]
        public double DefectLengthErrorNum { get; set; } = 0;

        /// <summary>
        /// 最大瑕疵面积
        /// </summary>
        [DisplayName("最大瑕疵面积")]
        public double DefectMaxArea { get; set; } = 0;

        /// <summary>
        /// 瑕疵数量
        /// </summary>
        [DisplayName("瑕疵数量")]
        public int DefectNum { get; set; } = 0;

        /// <summary>
        /// 瑕疵面积占该区域的比例
        /// </summary>
        [DisplayName("瑕疵比例")]
        public double DefectAreaRation { get; set; } = 0;

        /// <summary>
        /// 最小圆度
        /// </summary>
        [DisplayName("瑕疵最小圆度")]
        public double DefectMinCircularity { get; set; } = 0;
        /// <summary>
        /// 最多空洞数
        /// </summary>
        [DisplayName("瑕疵最多空洞数")]
        public double DefectMaxHoleNum { get; set; } = 0;
        /// <summary>
        /// 骨骼线面积占比
        /// </summary>
        [DisplayName("骨骼线比例")]
        public double DefectMaxSkeleRation { get; set; } = -1;
    }

}
