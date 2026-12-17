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
    public class Meth_Threshold :Re_Threshold, ICOTInspectMeth,IGetCompareResult,IDefectRecord,IUnionAnalyzeJudge
    {
        #region 构造
        public Meth_Threshold(string regionDir, string methName):base(regionDir,methName, InspectMethType.阈值瑕疵检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.阈值瑕疵检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.阈值瑕疵检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.阈值瑕疵检测 + "_" + methName + "\\" + "BaseParam.xml";
            
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.阈值瑕疵检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.阈值瑕疵检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.阈值瑕疵检测.ToString() + "_" + methName + "初始化失败");
                Log.Exception(ex);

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
        public ThresholdBaseParam baseParam = new ThresholdBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public ThresholdInspectParam inspectParam = new ThresholdInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public ThresholdJudgeParam judgeParam = new ThresholdJudgeParam();

   
        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;


        #endregion

        #region 接口方法
        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.阈值瑕疵检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.阈值瑕疵检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.阈值瑕疵检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ThresParamFilePath= newRegionPath + "\\" + InspectMethType.阈值瑕疵检测 + "_" + baseParam.MethName + "\\" + "ThresholdParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法:" + InspectMethType.阈值瑕疵检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);
                return false;
            }
        }
        public InitStatus GetInitStatus()
        {
            return initStatus;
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(ThresholdInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(ThresholdBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(ThresholdJudgeParam));
             
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as ThresholdInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as ThresholdJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as ThresholdBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethThresholdAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethThresholdAnalyzeType));
                    if (judgeParam.AnalyzeItems.Count==0)
                    {
                        for (int i = 0; i < judgeItems.Length; i++)
                        {
                            AnalyzeItem analyzeItem = judgeParam.AnalyzeItems.FirstOrDefault(s => s.AnalyzeName == judgeItems[i]);
                            if (analyzeItem == null)
                            {
                                judgeParam.AnalyzeItems.Add(new AnalyzeItem(judgeItems[i], i));
                            }
                        }

                        Log.Debug("出现判断参数不一致，进行参数纠正");
                        ChangeOldJudgeParamToNew();

                    }
                    else
                    {
                        for (int i = 0; i < judgeItems.Count(); i++)
                        {
                            if (judgeParam.AnalyzeItems.FirstOrDefault(s=>s.AnalyzeName==judgeItems[i])==null)
                            {
                                judgeParam.AnalyzeItems.Add(new AnalyzeItem(judgeItems[i], i));
                                continue;
                            }
                        }
                    }
        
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

        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_Threshold)
            {
                Meth_Threshold Meth = meth as Meth_Threshold;
                inspectParam = PublicFuctionMeth.XmlSerializer<ThresholdInspectParam>.Load(InspectParamFilePath);
                thresholdParams = PublicFuctionMeth.XmlSerializer<List<ThresholdParam>>.Load(ThresParamFilePath);
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_Threshold)
            {
                Meth_Threshold Meth = meth as Meth_Threshold;
                judgeParam = Meth.judgeParam;
            }
        }
     
        public bool SaveParam(InspectParam inspectParam = null, JudgeParam judgeParam = null, BaseParam baseParam = null)
        {
            try
            {
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                base.SaveParam();
                if (inspectParam != null)
                {
                    if (inspectParam is ThresholdInspectParam)
                    {
                        this.inspectParam = inspectParam as ThresholdInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is ThresholdJudgeParam)
                    {
                        this.judgeParam = judgeParam as ThresholdJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is ThresholdBaseParam)
                    {
                        this.baseParam = baseParam as ThresholdBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(ThresholdInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(ThresholdJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(ThresholdBaseParam));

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
        public bool GetMethAnalyzeShowMes(out string analyzeMes,out string workMes,out string classFlag)
        {
            analyzeMes = "";
            workMes = "";
            classFlag = judgeParam.ClassFlag;
            try
            {
                switch ((MethThresholdAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethThresholdAnalyzeType.瑕疵大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectMinSize, judgeParam.DefectMaxSize);
                        break;
                    case MethThresholdAnalyzeType.瑕疵比例大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectRatioMin, judgeParam.DefectRatioMax);
                        break;
                    case MethThresholdAnalyzeType.瑕疵数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectNumMin, judgeParam.DefectNumMax);
                        break;
                    case MethThresholdAnalyzeType.瑕疵长度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.RectangleHMin, judgeParam.RectangleHMax);
                        break;
                    case MethThresholdAnalyzeType.瑕疵宽度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.RectangleWMin, judgeParam.RectangleWMax);
                        break;
                    case MethThresholdAnalyzeType.瑕疵长宽比:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectHWRationMin, judgeParam.DefectHWRationMax);
                        break;
                    case MethThresholdAnalyzeType.瑕疵最小圆度范围:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectCircularityMin, judgeParam.DefectCircularityMax);
                        break;
                    case MethThresholdAnalyzeType.瑕疵最多空洞数范围:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectHoleNumMin, judgeParam.DefectHoleNumMax);
                        break;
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

        #region compare接口
        public bool GetCompareRegion(HObject area, out HObject compareRegion,out string mes, int cryIndex, CommonDatas commonDatas,DefectMethInfo methInfo,RunMode runMode)
        {

            HOperatorSet.GenEmptyObj(out compareRegion);
            string curinspect = commonDatas.CurrentInspectItemName;
      
            mes = "";
            try
            {
                InspectItemCommonData itemCommon = commonDatas.cryCommonDatas[cryIndex].inspectItemCommonDatas.Find(s => s.InspectItemName.Equals(curinspect));
                if (itemCommon != null)
                {

                    VaritionItemResult result= itemCommon.varitionItemResults.Find(s => s.Name == inspectParam.UseVaritionItemName);
                    if (result!=null)
                    {
                        compareRegion.Dispose();
                        HOperatorSet.Intersection(area, result.ResultRegion, out compareRegion);

                        if (runMode == RunMode.单颗模式)
                        {
                            methInfo.defectInfos.Add(new DefectInfo("区域差异", compareRegion.Clone()));
                        }
                    }
                    else
                    {
                        mes += "未找到差异子项的结果:" + curinspect + "_" + inspectParam.UseVaritionItemName;
                        return false;
                    }

                    return true;
                }
                else
                {
                    mes += "未找到差异项的结果:" + curinspect;
                    return false;
                }
            }
            catch (Exception ex)
            {
                mes += "获取差异结果出现异常:" + ex.Message;
                return false;
            }
        
        }

        public bool GetCompareFuction()
        {
            return inspectParam.UseCompareReust;
        }

        #endregion

        #region old
        //private void Inspect(List<HObject> imgs, MatchMeths.MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        DateTime dateTime1 = DateTime.Now;
        //        ///// <summary>
        //        ///// 检测参数
        //        ///// </summary>
        //        ThresholdCryInspectedInfo cryInspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject emptyRegion;
        //        HObject finalThresRegion;
        //        HObject tranRegion;

        //        HOperatorSet.GenEmptyRegion(out emptyRegion);
        //        HOperatorSet.GenEmptyObj(out finalThresRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion);

        //        HTuple isEqual = new HTuple();
        //        #endregion

        //        List<ThresholdParam> param = thresholdParams.FindAll(s => s.UseGlobalAverageGray);
        //        if (param.Count > 0)
        //        {
        //            GlobalAverageGrayCal(imgs, cryInspectMes, param, runMode, regionParam.RegionName);
        //        }

        //        for (int i = 0; i < cryInspectMes.Count; i++)
        //        {
        //            try
        //            {
        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

        //                DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
        //                finalThresRegion.Dispose();
        //                if (inspectParam.ZoomRegion && inspectParam.ZoomSize != 0)
        //                {
        //                    if (inspectParam.ZoomSize > 0)
        //                    {
        //                        tranRegion.Dispose();
        //                        HOperatorSet.DilationRectangle1(cryInspectMes[i].AffineRegion, out tranRegion, inspectParam.ZoomSize * 2 + 1, inspectParam.ZoomSize * 2 + 1);
        //                    }
        //                    else if (inspectParam.ZoomSize < 0)
        //                    {
        //                        int a = Math.Abs(inspectParam.ZoomSize);
        //                        tranRegion.Dispose();
        //                        HOperatorSet.ErosionRectangle1(cryInspectMes[i].AffineRegion, out tranRegion, a * 2 + 1, a * 2 + 1);
        //                    }
        //                    if (inspectParam.UseCompareReust)
        //                    {
        //                        string mes;
        //                        if (!GetCompareRegion(tranRegion, out finalThresRegion, out cryInspectMes[i].VariaRowDif, out cryInspectMes[i].VariaColDif, out mes, i, commonDatas, defectMethInfo, runMode))
        //                        {
        //                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_获取差异区域失败" + mes,
        //                            "999",
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                        }

        //                    }
        //                    else
        //                    {
        //                        Thresholding(imgs, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
        //                    }
        //                }
        //                else
        //                {
        //                    if (inspectParam.UseCompareReust)
        //                    {
        //                        string mes;
        //                        if (!GetCompareRegion(cryInspectMes[i].AffineRegion, out finalThresRegion, out cryInspectMes[i].VariaRowDif, out cryInspectMes[i].VariaColDif, out mes, i, commonDatas, defectMethInfo, runMode))
        //                        {
        //                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_获取差异区域失败" + mes,
        //                            "999",
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                        }
        //                    }
        //                    else
        //                    {
        //                        Thresholding(imgs, cryInspectMes[i].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
        //                    }
        //                }


        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
        //                    if (isEqual.Length > 0 && isEqual != 1)
        //                    {
        //                        defectInfo_Thres.AddDefectRegion(finalThresRegion);
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                    else
        //                    {
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                }
        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    if (runMode != RunMode.自动模式)
        //                    {
        //                        HOperatorSet.Union2(inspectResult.AllInspectRegion, finalThresRegion, out inspectResult.AllInspectRegion);
        //                    }
        //                    //正常的晶粒流程
        //                    cryInspectedInfo = new ThresholdCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                    cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                    CalJudgeMes(finalThresRegion, i, regionParam, inspectResult, ref cryInspectMes, ref cryInspectedInfo, runMode, defectMethInfo, commonDatas);

        //                }
        //                else
        //                {
        //                    cryInspectedInfo = new ThresholdCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                    cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                    cryInspectedInfo.DefectAreaRation = 0;
        //                    cryInspectedInfo.DefectMaxArea = 0;
        //                    cryInspectedInfo.DefectNum = 0;
        //                    cryInspectedInfo.DefectLengthErrorSerious = 0;
        //                    cryInspectedInfo.DefectLengthErrorNum = 0;
        //                    cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
        //                }
        //                JudgeStatus(i, regionParam, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    DefectRegion defectRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                    if (defectRegion != null)
        //                    {
        //                        defectRegion.methInspectInfos.Add(defectMethInfo);
        //                    }
        //                }
        //                if (runMode == RunMode.自动模式)
        //                {
        //                    defectInfo_Thres.Dispose();
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
        //                "999",
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType));

        //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                Log.Exception(ex);
        //            }
        //        }
        //        #region 变量释放
        //        emptyRegion.Dispose();
        //        finalThresRegion.Dispose();
        //        tranRegion.Dispose();
        //        isEqual.Dispose();
        //        param.Clear();


        //        #endregion
        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //    }

        //}


        #endregion

        /// <summary>
        /// 判断检测结果
        /// </summary>
        /// <param name="defectRegion"></param>
        /// <param name="CryIndex"></param>
        /// <param name="regionIndex"></param>
        /// <param name="inspectResult"></param>
        /// <returns></returns>
        //private void JudgeStatus(int CryIndex, RegionParam regionParam, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, ref ThresholdCryInspectedInfo cryInspectedInfo)
        //{
        //    int regionIndex = regionParam.RegionIndex;
   
        //    //第三位 判断大小
        //    if ((judgeParam.JudgeMode & 0x04) != 0)
        //    {
        //        if (commonDatas.mAnalyzeUnit == InspectPlatConfig.AnalyzeUnit.um)
        //        {
        //            cryInspectedInfo.DefectMaxArea = cryInspectedInfo.DefectMaxArea * commonDatas.PixelSize * 1000;
        //        }
        //        if (judgeParam.JudgeDefectArea)
        //        {
        //            if (cryInspectedInfo.DefectMaxArea < judgeParam.DefectMaxSize && cryInspectedInfo.DefectMaxArea > judgeParam.DefectMinSize)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵大小在设定范围内.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }

        //        }
        //        else
        //        {
        //            if (cryInspectedInfo.DefectMaxArea > judgeParam.DefectMaxSize)
        //            {
        //                //判为NG
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵过大.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;

        //            }
        //            if (cryInspectedInfo.DefectMaxArea < judgeParam.DefectMinSize)
        //            {
        //                //判为NG
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵过小.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //        }

        //    }

        //    //判断比例
        //    //第四位 判断比例
        //    if ((judgeParam.JudgeMode & 0x08) != 0)
        //    {
        //        if (judgeParam.JudgeDefectArea)
        //        {
        //            if (cryInspectedInfo.DefectAreaRation < judgeParam.DefectRatioMax && cryInspectedInfo.DefectAreaRation > judgeParam.DefectRatioMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵比例在设定范围内.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }

        //        }
        //        else
        //        {
        //            if (cryInspectedInfo.DefectAreaRation > judgeParam.DefectRatioMax)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵比例过大.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //            if (cryInspectedInfo.DefectAreaRation < judgeParam.DefectRatioMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵比例过小.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //        }

        //    }

        //    //判断比例
        //    //第五位 判断个数
        //    if ((judgeParam.JudgeMode & 0x10) != 0)
        //    {
        //        if (judgeParam.JudgeDefectArea)
        //        {
        //            if (cryInspectedInfo.DefectNum < judgeParam.DefectNumMax && cryInspectedInfo.DefectNum > judgeParam.DefectNumMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵数目在设定范围内.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }

        //        }
        //        else
        //        {
        //            if (cryInspectedInfo.DefectNum > judgeParam.DefectNumMax)
        //            {
        //                //判为NG
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵数目过多.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //            if (cryInspectedInfo.DefectNum < judgeParam.DefectNumMin)
        //            {
        //                //判为NG
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵数目过少.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //        }

        //    }

        //    //判断比例
        //    //第六位 判断长度个数
        //    if ((judgeParam.JudgeMode & 0x20) != 0)
        //    {
        //        if (judgeParam.JudgeDefectArea)
        //        {
        //            if (cryInspectedInfo.DefectLengthErrorNum < judgeParam.DefectLengthNumMax && cryInspectedInfo.DefectLengthErrorNum > judgeParam.DefectLengthNumMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵长度异常数目在设定范围内.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }

        //        }
        //        else
        //        {
        //            if (cryInspectedInfo.DefectLengthErrorNum > judgeParam.DefectLengthNumMax)
        //            {
        //                //判为NG
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵长度异常数目过多.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //            if (cryInspectedInfo.DefectLengthErrorNum < judgeParam.DefectLengthNumMin)
        //            {
        //                //判为NG
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵长度异常数目过少.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //        }

        //    }

        //    //第七位 判断最长度NG
        //    if ((judgeParam.JudgeMode & 0x40) != 0)
        //    {
        //        if (judgeParam.JudgeDefectArea)
        //        {
        //            if (cryInspectedInfo.DefectLengthErrorSerious < judgeParam.DefectSeriousLengthMax && cryInspectedInfo.DefectLengthErrorSerious > judgeParam.DefectSeriousLengthMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵长度异常严重在设定范围内.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }

        //        }
        //        else
        //        {
        //            if (cryInspectedInfo.DefectLengthErrorSerious > judgeParam.DefectSeriousLengthMax)
        //            {
        //                //判为NG
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵长度异常严重.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //            if (cryInspectedInfo.DefectLengthErrorSerious < judgeParam.DefectSeriousLengthMin)
        //            {
        //                //判为NG
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵长度异常严重.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //        }

        //    }
        //    //判断圆度
        //    if ((judgeParam.JudgeMode & 0x80) != 0)
        //    {
        //        if (judgeParam.JudgeDefectArea)
        //        {
        //            if (cryInspectedInfo.DefectMinCircularity < judgeParam.DefectCircularityMax && cryInspectedInfo.DefectMinCircularity > judgeParam.DefectCircularityMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵圆度值在设定范围内.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }

        //        }
        //        else
        //        {
        //            if (cryInspectedInfo.DefectMinCircularity > judgeParam.DefectCircularityMax)
        //            {
        //                //判为NG
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵最小圆度值过大.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //            if (cryInspectedInfo.DefectMinCircularity < judgeParam.DefectCircularityMin)
        //            {
        //                //判为NG
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵最小圆度值过小.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //        }

        //    }
        //    if ((judgeParam.JudgeMode & 0x100) != 0)
        //    {
        //        if (judgeParam.JudgeDefectArea)
        //        {
        //            if (cryInspectedInfo.DefectMaxHoleNum < judgeParam.DefectHoleNumMax && cryInspectedInfo.DefectMaxHoleNum > judgeParam.DefectHoleNumMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵空洞数在设定范围内.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }

        //        }
        //        else
        //        {
        //            if (cryInspectedInfo.DefectMaxHoleNum > judgeParam.DefectHoleNumMax)
        //            {
        //                //判为NG
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵空洞数过多.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //            if (cryInspectedInfo.DefectMaxHoleNum < judgeParam.DefectHoleNumMin)
        //            {
        //                //判为NG
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.瑕疵空洞数过少.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //        }

        //    }
        //    if ((judgeParam.JudgeMode & 0x200) != 0)
        //    {
        //        if (cryInspectedInfo.DefectMaxSkeleRation == -1)//默认OK不进行判断
        //        {

        //        }
        //        else
        //        {
        //            if (judgeParam.JudgeDefectArea)
        //            {
        //                if (cryInspectedInfo.DefectMaxSkeleRation < judgeParam.DefectSkeRationMax && cryInspectedInfo.DefectMaxSkeleRation > judgeParam.DefectSkeRationMin)
        //                {
        //                    cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                    CryNG.瑕疵密集度在设定范围内.ToString(),
        //                    baseParam.MethNGBin,
        //                    regionParam.RegionColor.ToArgb(),
        //                    commonDatas.CurrentResultDataType);
        //                    goto JudegeStatusEnd;
        //                }

        //            }
        //            else
        //            {
        //                if (cryInspectedInfo.DefectMaxSkeleRation > judgeParam.DefectSkeRationMax)
        //                {
        //                    //判为NG
        //                    cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                    CryNG.瑕疵密集占比值过多.ToString(),
        //                    baseParam.MethNGBin,
        //                    regionParam.RegionColor.ToArgb(),
        //                    commonDatas.CurrentResultDataType);
        //                    goto JudegeStatusEnd;
        //                }
        //                if (cryInspectedInfo.DefectMaxSkeleRation < judgeParam.DefectSkeRationMin)
        //                {
        //                    //判为NG
        //                    cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                    CryNG.瑕疵密集占比值过少.ToString(),
        //                    baseParam.MethNGBin,
        //                    regionParam.RegionColor.ToArgb(),
        //                    commonDatas.CurrentResultDataType);
        //                    goto JudegeStatusEnd;
        //                }
        //            }

        //        }

        //    }
        //    if ((judgeParam.JudgeMode & 0x400) != 0)
        //    {
        //        if (judgeParam.JudgeDefectArea)
        //        {
        //            if (cryInspectedInfo.DefectWidth < judgeParam.RectangleWMax && cryInspectedInfo.DefectWidth > judgeParam.RectangleWMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.缺陷外接矩形长在设定范围内.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }

        //        }
        //        else
        //        {
        //            if (cryInspectedInfo.DefectWidth < judgeParam.RectangleWMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.缺陷外接矩形长过低.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //            if (cryInspectedInfo.DefectWidth > judgeParam.RectangleWMax)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.缺陷外接矩形长过高.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //        }

        //    }
        //    if ((judgeParam.JudgeMode & 0x800) != 0)
        //    {
        //        if (judgeParam.JudgeDefectArea)
        //        {
        //            if (cryInspectedInfo.DefectHeight < judgeParam.RectangleHMax && cryInspectedInfo.DefectHeight > judgeParam.RectangleHMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.缺陷外接矩形宽在设定范围内.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }

        //        }
        //        else
        //        {
        //            if (cryInspectedInfo.DefectHeight < judgeParam.RectangleHMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.缺陷外接矩形宽过低.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //            if (cryInspectedInfo.DefectHeight > judgeParam.RectangleHMax)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.缺陷外接矩形宽过高.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //        }

        //    }
        //    if ((judgeParam.JudgeMode & 0x2000) != 0)
        //    {
        //        if (judgeParam.JudgeDefectArea)
        //        {
        //            if (cryInspectedInfo.DefectHWRation < judgeParam.DefectHWRationMax && cryInspectedInfo.DefectHWRation > judgeParam.DefectHWRationMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.缺陷长宽比在设定范围内.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }

        //        }
        //        else
        //        {
        //            if (cryInspectedInfo.DefectHWRation < judgeParam.DefectHWRationMin)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.缺陷长宽比过低.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //            if (cryInspectedInfo.DefectHWRation > judgeParam.DefectHWRationMax)
        //            {
        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.缺陷长宽比过高.ToString(),
        //                baseParam.MethNGBin,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType);
        //                goto JudegeStatusEnd;
        //            }
        //        }

        //    }

        //JudegeStatusEnd:;

        //}

        /// <summary>
        /// 计算用来判断的数据
        /// </summary>
        /// <returns></returns>
        private InspectRunStatus CalJudgeMes(HObject defectRegion,HTuple filterType,HTuple filterMin,HTuple filterMax, int CryIndex, RegionParam regionParam,InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref ThresholdCryInspectedInfo cryInspectedInfo, RunMode runMode,DefectMethInfo defectMethInfo,CommonDatas commonDatas)
        {
            HObject defectJudgeRegion;
            HObject tranRegion;
            HObject tranRegion1;
            HObject tranRegion2;

            HOperatorSet.GenEmptyObj(out defectJudgeRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);
            HOperatorSet.GenEmptyObj(out tranRegion1);
            HOperatorSet.GenEmptyObj(out tranRegion2);

            HTuple regionNum = new HTuple();
            HTuple JudegeNum = new HTuple();
            HTuple hv_Area = new HTuple();
            HTuple hv_MaxArea = new HTuple();
            HTuple hv_SumArea = new HTuple();
            HTuple hv_AreaRation=new HTuple();
            HTuple hv_ScratchWidth = new HTuple();
            HTuple hv_ScratchHeight = new HTuple();
            HTuple hv_MaxScratchLength = new HTuple();
            HTuple ScratchLengths = new HTuple();
            HTuple width = new HTuple();
            HTuple height = new HTuple();
            HTuple scratchNum = new HTuple();
            HTuple judgeTuple = new HTuple();
            HTuple greaterIndex = new HTuple();
            HTuple hv_circularity = new HTuple();
            HTuple rectanglerity = new HTuple();
            HTuple contlength = new HTuple();
            HTuple hv_minCircularity = new HTuple();
            HTuple hv_holeNum = new HTuple();
            HTuple hv_maxHoleNum = new HTuple();
            HTuple tranTup = new HTuple();

            tranRegion.Dispose();
            HOperatorSet.Connection(defectRegion, out tranRegion);
            int regionIndex = regionParam.RegionIndex;

            try
            {
                if (inspectParam.UnionDefect)
                {
                    if (inspectParam.UnionArea > 0)
                    {
                        tranRegion1.Dispose();
                        HOperatorSet.DilationCircle(tranRegion, out tranRegion1, inspectParam.UnionArea + 0.5);
                        tranRegion2.Dispose();
                        HOperatorSet.Union1(tranRegion1, out tranRegion2);
                        tranRegion1.Dispose();
                        HOperatorSet.Connection(tranRegion2, out tranRegion1);
                        HObject tran;
                        HOperatorSet.Intersection(tranRegion1, tranRegion, out tran);
                        tranRegion.Dispose();
                        tranRegion = tran;
                    }
                    else if (inspectParam.UnionArea < 0)
                    {
                        tranRegion1.Dispose();
                        HOperatorSet.Union1(tranRegion, out tranRegion1);
                        tranRegion2.Dispose();
                        HOperatorSet.OpeningCircle(tranRegion1, out tranRegion2, Math.Abs(inspectParam.UnionArea) + 0.5);
                        tranRegion.Dispose();
                        HOperatorSet.Connection(tranRegion2, out tranRegion);
                    }

                }

                defectJudgeRegion.Dispose();
                if (filterType.Length>0)
                {
                    HOperatorSet.SelectShape(tranRegion, out defectJudgeRegion, filterType, "and", filterMin, filterMax);
                }
                else
                {
                    defectJudgeRegion = tranRegion;
                }

                if (runMode == RunMode.单颗模式)
                {
                    defectMethInfo.defectInfos.Add(new DefectInfo(baseParam.MethName + "_滤除", defectJudgeRegion.Clone()));
                }

                if (runMode != RunMode.自动模式)
                {
                    HObject tran;
                    HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, defectJudgeRegion, out tran);
                    cryInspectMes[CryIndex].CryDefectArea.Dispose();
                    cryInspectMes[CryIndex].CryDefectArea = tran;
                }

            
             

                regionNum.Dispose();
                HOperatorSet.CountObj(defectJudgeRegion, out regionNum);
                if (regionNum > 0)
                {
                    if (commonDatas.CryDefectRecord)
                    {
                        AnalyzeDefect(cryInspectMes[CryIndex], regionNum, defectJudgeRegion, commonDatas,inspectResult);
                    }

                    JudegeNum.Dispose();
                    HOperatorSet.CountObj(defectJudgeRegion, out JudegeNum);
                    hv_Area.Dispose();
                    HOperatorSet.RegionFeatures(defectJudgeRegion, "area", out hv_Area);
             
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
                            if (hv_circularity[i] == hv_minCircularity.D)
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

                   
                    contlength.Dispose();
                    HOperatorSet.RegionFeatures(defectJudgeRegion, "contlength", out contlength);
                    tranTup.Dispose();
                    HOperatorSet.TupleMax(contlength, out tranTup);
                    cryInspectedInfo.DefectMaxContlength = tranTup;

                    rectanglerity.Dispose();
                    HOperatorSet.RegionFeatures(defectJudgeRegion, "rectangularity", out rectanglerity);
                    tranTup.Dispose();
                    HOperatorSet.TupleMax(rectanglerity, out tranTup);
                    cryInspectedInfo.DefectMaxRectangularity = tranTup;


                    hv_SumArea.Dispose();
                    HOperatorSet.TupleSum(hv_Area, out hv_SumArea);
                    if (inspectParam.EnableGetClipRgion)
                    {
                        //如果使用了切割区域，该区域的 标准大小就已经变了，需要重新计算
                        hv_AreaRation.Dispose();
                        HOperatorSet.TupleDiv(hv_SumArea, regionParam.clipRegionShapeParams.RegionStandArea, out hv_AreaRation);
                    }
                    else
                    {
                        hv_AreaRation.Dispose();
                        HOperatorSet.TupleDiv(hv_SumArea, regionParam.RegionStandArea, out hv_AreaRation);
                    }

                    double AreaRation = hv_AreaRation * 100;

                    #region 获取瑕疵宽高
                
                    HTuple maxLen1 = new HTuple(), maxLen2 = new HTuple();HTuple maxRation = new HTuple();
                    HTuple row = new HTuple(), col = new HTuple(), phi = new HTuple(), len1 = new HTuple(), len2 = new HTuple(), Ration = new HTuple();
                 
                    row.Dispose(); col.Dispose(); phi.Dispose(); len1.Dispose(); len2.Dispose();
                    HOperatorSet.SmallestRectangle2(defectJudgeRegion, out row, out col, out phi, out len1, out len2);
               
                    maxLen1.Dispose();
                    HOperatorSet.TupleMax(len1, out maxLen1);
                    maxLen2.Dispose();
                    HOperatorSet.TupleMax(len2, out maxLen2);
                 
                    Ration.Dispose();
                    HOperatorSet.RegionFeatures(defectJudgeRegion, "anisometry", out Ration);
                    maxRation.Dispose();
                    HOperatorSet.TupleMax(Ration,out maxRation);



                    cryInspectedInfo.DefectHWRation = maxRation;
                    cryInspectedInfo.DefectWidth = maxLen1 * 2 + 1;
                    cryInspectedInfo.DefectHeight = maxLen2 * 2 + 1;

                    maxLen1.Dispose();
                    maxLen2.Dispose();
                 
                    row.Dispose();
                    col.Dispose();
                    phi.Dispose();
                    len1.Dispose();
                    len2.Dispose();
                    maxRation.Dispose();
                    Ration.Dispose();

                    #endregion

                    cryInspectedInfo.DefectAreaRation = AreaRation;
                    cryInspectedInfo.DefectMaxArea = hv_MaxArea.D;
                    cryInspectedInfo.DefectNum = JudegeNum;
                    cryInspectedInfo.DefectMinCircularity = hv_minCircularity.D;
                    cryInspectedInfo.DefectMaxHoleNum = hv_maxHoleNum.D;
                    cryInspectMes[CryIndex].cryInspectedInfos.Add(cryInspectedInfo);
                }
                else
                {
                    cryInspectMes[CryIndex].cryInspectedInfos.Add(cryInspectedInfo);
                }
            }
            catch (Exception ex)
            {
                cryInspectMes[CryIndex].Result = false;
                cryInspectMes[CryIndex].Bin = 999;
                cryInspectMes[CryIndex].CryNGLoca = CryNG.检测过程异常.ToString();
                cryInspectMes[CryIndex].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + "瑕疵数据计算异常_" + ex.ToString();
                cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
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

        public void AnalyzeDefect(CryInspectMes cryInspectMes,int regionNum,HObject defectJudgeRegion, CommonDatas commonDatas,InspectResult inspectResult)
        {
            HObject selectobj = new HObject();
            HObject selectobj1 = new HObject();
            HTuple defectArea = new HTuple(); 
            HTuple defectRow = new HTuple();
            HTuple defectColumn = new HTuple();
            HTuple defectWidth = new HTuple();
            HTuple defectHeigth = new HTuple();
            HTuple defectRatio = new HTuple();
            if (cryInspectMes.CryDefectRecord == null)
            {
                cryInspectMes.CryDefectRecord = new CryRecordData(cryInspectMes.MatchRow, cryInspectMes.MatchColumn, cryInspectMes.MatchPhi);
            }
            cryInspectMes.mCryInspectPoint.GetSelectMatchData().GetCryHomat2D(out HTuple hom2d);
            HOperatorSet.AffineTransRegion(defectJudgeRegion, out HObject defecRegions, hom2d, "nearest_neighbor");

            for (int i = 0; i < regionNum; i++)
            {
                selectobj.Dispose();
                HOperatorSet.SelectObj(defecRegions, out selectobj, i + 1);
                defectArea.Dispose(); defectRow.Dispose(); defectColumn.Dispose();
                HOperatorSet.AreaCenter(selectobj, out defectArea, out defectRow, out defectColumn);



                defectWidth.Dispose(); defectHeigth.Dispose(); defectRatio.Dispose();
                HOperatorSet.HeightWidthRatio(selectobj, out defectHeigth, out defectWidth, out defectRatio);

                CryDefectData defect = new CryDefectData(defectRow, defectColumn, commonDatas.CurrentInspectItemName);
                defect.SetDefectData(defectWidth, defectHeigth, defectArea, commonDatas.CurrentInspectItemIndex);
                selectobj1.Dispose();
                HOperatorSet.SelectObj(defectJudgeRegion, out selectobj1, i + 1);
                defectArea.Dispose(); defectRow.Dispose(); defectColumn.Dispose();
                HOperatorSet.AreaCenter(selectobj1, out defectArea, out defectRow, out defectColumn);
                defect.SetDefectCryPostion(defectRow, defectColumn);
                cryInspectMes.CryDefectRecord.DefectDatas.Add(defect);

            }
            hom2d.Dispose();
            defecRegions.Dispose();
            selectobj.Dispose();
            selectobj1.Dispose();
            defectArea.Dispose();
            defectRow.Dispose();
            defectColumn.Dispose();
            defectWidth.Dispose();
            defectHeigth.Dispose();
            defectRatio.Dispose();
        }
      

        public void StartDieInspect(List<HObject> globalImgs,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                string ErrorLocal = commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                ///// <summary>
                ///// 检测参数
                ///// </summary>
                ThresholdCryInspectedInfo cryInspectedInfo;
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


                HTuple filterType = new HTuple();
                HTuple filterMin = new HTuple();
                HTuple filterMax = new HTuple();

                #region 生成过滤条件
                if (inspectParam.EnableDefectFilterSize)
                {
                    HTuple tran1;
                    tran1 = filterType.TupleConcat("area");
                    filterType.Dispose();
                    filterType = tran1;

                    HTuple tran2;
                    tran2 = filterMin.TupleConcat(inspectParam.DefectFilterSizeMin);
                    filterMin.Dispose();
                    filterMin = tran2;
                    HTuple tran3;

                    tran3 = filterMax.TupleConcat(inspectParam.DefectFilterSizeMax);
                    filterMax.Dispose();
                    filterMax = tran3;
                }
                if (inspectParam.EnableDefectFilterRectangularity)
                {
                    HTuple tran1;
                    tran1 = filterType.TupleConcat("rectangularity");
                    filterType.Dispose();
                    filterType = tran1;

                    HTuple tran2;
                    tran2 = filterMin.TupleConcat(inspectParam.DefectFilterRectangularityMin);
                    filterMin.Dispose();
                    filterMin = tran2;
                    HTuple tran3;

                    tran3 = filterMax.TupleConcat(inspectParam.DefectFilterRectangularityMax);
                    filterMax.Dispose();
                    filterMax = tran3;
                }
                if (inspectParam.EnableDefectFilterHWRation)
                {
                    HTuple tran1;
                    tran1 = filterType.TupleConcat("anisometry");
                    filterType.Dispose();
                    filterType = tran1;

                    HTuple tran2;
                    tran2 = filterMin.TupleConcat(inspectParam.DefectFilterHWRationMin);
                    filterMin.Dispose();
                    filterMin = tran2;
                    HTuple tran3;

                    tran3 = filterMax.TupleConcat(inspectParam.DefectFilterHWRationMax);
                    filterMax.Dispose();
                    filterMax = tran3;
                }
                if (inspectParam.EnableDefectFilterHoleNum)
                {
                    HTuple tran1;
                    tran1 = filterType.TupleConcat("holes_num");
                    filterType.Dispose();
                    filterType = tran1;

                    HTuple tran2;
                    tran2 = filterMin.TupleConcat(inspectParam.DefectFilterHoleNumMin);
                    filterMin.Dispose();
                    filterMin = tran2;
                    HTuple tran3;

                    tran3 = filterMax.TupleConcat(inspectParam.DefectFilterHoleNumMax);
                    filterMax.Dispose();
                    filterMax = tran3;
                }
                if (inspectParam.EnableDefectFilterContlength)
                {
                    HTuple tran1;
                    tran1 = filterType.TupleConcat("contlength");
                    filterType.Dispose();
                    filterType = tran1;

                    HTuple tran2;
                    tran2 = filterMin.TupleConcat(inspectParam.DefectFilterContlengthMin);
                    filterMin.Dispose();
                    filterMin = tran2;
                    HTuple tran3;

                    tran3 = filterMax.TupleConcat(inspectParam.DefectFilterContlengthMax);
                    filterMax.Dispose();
                    filterMax = tran3;
                }
                if (inspectParam.EnableDefectFilterCircularity)
                {
                    HTuple tran1;
                    tran1 = filterType.TupleConcat("circularity");
                    filterType.Dispose();
                    filterType = tran1;

                    HTuple tran2;
                    tran2 = filterMin.TupleConcat(inspectParam.DefectFilterCircularityMin);
                    filterMin.Dispose();
                    filterMin = tran2;
                    HTuple tran3;

                    tran3 = filterMax.TupleConcat(inspectParam.DefectFilterCircularityMax);
                    filterMax.Dispose();
                    filterMax = tran3;
                }
                #endregion

                #endregion

                //List<ThresholdParam> param = thresholdParams.FindAll(s => s.UseGlobalAverageGray);
                //if (param.Count > 0)
                //{
                //    GlobalAverageGrayCal(region, cryInspectMes, param, runMode, regionParam.RegionName, inspectItemIndex);
                //}
                
           

                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    try
                    {
                        if (useTranImg)
                        {
                            inspectImg = cryInspectMes[i].TranCryImages;

                        }
                        else
                        {
                            inspectImg = cryInspectMes[i].CryImages[inspectItemIndex].CryImages;
                        }
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                        DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
                        if (inspectParam.EnableGetClipRgion)
                        {
                            #region 分割区检测
                            HObject inspectRegion;
                            if (GetClipRegion(commonDatas.cryCommonDatas[i], out inspectRegion, out regionParam.clipRegionShapeParams, out string mes))
                            {
                                finalThresRegion.Dispose();
                                if (inspectParam.ZoomRegion && inspectParam.ZoomSize != 0)
                                {
                                    if (inspectParam.ZoomSize > 0)
                                    {
                                        tranRegion.Dispose();
                                        HOperatorSet.DilationRectangle1(inspectRegion, out tranRegion, inspectParam.ZoomSize * 2 + 1, inspectParam.ZoomSize * 2 + 1);
                                    }
                                    else if (inspectParam.ZoomSize < 0)
                                    {
                                        int a = Math.Abs(inspectParam.ZoomSize);
                                        tranRegion.Dispose();
                                        HOperatorSet.ErosionRectangle1(inspectRegion, out tranRegion, a * 2 + 1, a * 2 + 1);
                                    }
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", tranRegion.Clone()));
                                    }
                                    if (inspectParam.UseCompareReust)
                                    {
                                        if (!GetCompareRegion(tranRegion, out finalThresRegion, out mes, i, commonDatas, defectMethInfo, runMode))
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_获取差异区域失败" + mes,
                                            999,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                        }

                                    }
                                    else
                                    {
                                        Thresholding(inspectImg, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
                                    }
                                }
                                else
                                {
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", inspectRegion.Clone()));
                                    }
                                    if (inspectParam.UseCompareReust)
                                    {
                                        if (!GetCompareRegion(inspectRegion, out finalThresRegion, out mes, i, commonDatas, defectMethInfo, runMode))
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_获取差异区域失败" + mes,
                                            999,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                        }
                                    }
                                    else
                                    {
                                        Thresholding(inspectImg, inspectRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
                                    }
                                }

                                inspectRegion.Dispose();

                            }
                            else
                            {
                                cryInspectMes[i].AddNGMes(commonDatas,
                                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                CryNG.检测过程异常.ToString() + ":获取提取区域失败_排查切割提取方法提取结果|"  + mes,
                                999,
                                regionParam.RegionColor.ToArgb(),
                                commonDatas.CurrentResultDataType);
                            }
                            #endregion
                        }
                        else
                        {
                            #region 常规检测
                            finalThresRegion.Dispose();
                            if (inspectParam.ZoomRegion && inspectParam.ZoomSize != 0)
                            {
                                if (inspectParam.ZoomSize > 0)
                                {
                                    tranRegion.Dispose();
                                    HOperatorSet.DilationRectangle1(region, out tranRegion, inspectParam.ZoomSize * 2 + 1, inspectParam.ZoomSize * 2 + 1);
                                }
                                else if (inspectParam.ZoomSize < 0)
                                {
                                    int a = Math.Abs(inspectParam.ZoomSize);
                                    tranRegion.Dispose();
                                    HOperatorSet.ErosionRectangle1(region, out tranRegion, a * 2 + 1, a * 2 + 1);
                                }
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", tranRegion.Clone()));
                                }
                                if (inspectParam.UseCompareReust)
                                {
                                    string mes;
                                    if (!GetCompareRegion(tranRegion, out finalThresRegion, out mes, i, commonDatas, defectMethInfo, runMode))
                                    {
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_获取差异区域失败" + mes,
                                        999,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                    }

                                }
                                else
                                {
                                    Thresholding(inspectImg, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
                                }
                            }
                            else
                            {
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", region.Clone()));
                                }
                                if (inspectParam.UseCompareReust)
                                {
                                    string mes;
                                    if (!GetCompareRegion(region, out finalThresRegion, out mes, i, commonDatas, defectMethInfo, runMode))
                                    {
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_获取差异区域失败" + mes,
                                        999,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                    }
                                }
                                else
                                {
                                    Thresholding(inspectImg, region, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
                                }
                            }
                            #endregion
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
                         
                            //正常的晶粒流程
                            cryInspectedInfo = new ThresholdCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);

                            CalJudgeMes(finalThresRegion, filterType, filterMin, filterMax, i, regionParam, inspectResult, ref cryInspectMes, ref cryInspectedInfo, runMode, defectMethInfo, commonDatas);

                        }
                        else
                        {
                            cryInspectedInfo = new ThresholdCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                            cryInspectedInfo.RegionColor = regionParam.RegionColor;
                            cryInspectedInfo.DefectAreaRation = 0;
                            cryInspectedInfo.DefectMaxArea = 0;
                            cryInspectedInfo.DefectNum = 0;
                         
                            cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
                        }
                        JudgeAnalyzeCol(ErrorLocal, regionParam, cryInspectMes[i], commonDatas, cryInspectedInfo,out bool isMethNG);
                        if (runMode == RunMode.单颗模式)
                        {
                            string dieTypeName = commonDatas.CurrentInspectDieTypeName;
                            string dieName = commonDatas.CurrentInspectDieName;
                            DefectDieTypeInfo dieType = cryInspectMes[i].defectDieTypeInfos.Find(s => s.Name.Equals(dieTypeName));
                            if (dieType != null)
                            {
                                DefectDieInfo die = dieType.DieInspectInfos.FirstOrDefault(s => s.Name.Equals(dieName));
                                if (die != null)
                                {
                                    DefectRegion defectRegion = die.RegionInspectInfos.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                                    if (defectRegion != null)
                                    {
                                        defectRegion.methInspectInfos.Add(defectMethInfo);
                                    }
                                }
                            }

                        }
                        if (runMode == RunMode.自动模式)
                        {
                            defectInfo_Thres.Dispose();
                        }
                    }
                    catch (Exception ex)
                    {
                        cryInspectMes[i].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        999,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);
                    }
                }
                #region 变量释放
                emptyRegion.Dispose();
                finalThresRegion.Dispose();
                tranRegion.Dispose();
                isEqual.Dispose();
                filterType.Dispose();
                filterMin.Dispose();
                filterMax.Dispose();
                //param.Clear();


                #endregion
                inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
            }
        }

        public BindingList<AnalyzeItem> GetUnionAnalyzeItem()
        {
            return judgeParam.unionAnalyzeItems;
        }

        public BindingList<AnalyzeItem> GetAnalyzeItem()
        {
            return judgeParam.AnalyzeItems;
        }



        public void JudgeAnalyzeCol(string errorLocal, RegionParam regionParam, CryInspectMes cryInspectMes, CommonDatas commonDatas, CryInspectedInfo cryInspectedInfo,out bool isMethNG)
        {
            isMethNG = false;
            if (cryInspectedInfo is ThresholdCryInspectedInfo)
            {
                ThresholdCryInspectedInfo info = cryInspectedInfo as ThresholdCryInspectedInfo;
                double judgeValue = 0;
                foreach (AnalyzeItem item in judgeParam.AnalyzeItems)
                {
                    if (item.Enable)
                    {
                        judgeValue = GetJudgeValue(item.AnalyzeIndex, info);
                        if (!item.JudgeItemReuslt(judgeValue, (JudgeAndOrType)judgeParam.mJudgeAndOrType))
                        {
                            cryInspectMes.AddNGMes(commonDatas,
                            errorLocal,
                            item.ErrorDescrible,
                            baseParam.MethNGBin,
                            regionParam.RegionColor.ToArgb(),
                            commonDatas.CurrentResultDataType);
                            isMethNG = true;
                            break;
                        }
                    }
                }
                bool isUnionOK = false;
                if (judgeParam.unionAnalyzeItems.Where(s=>s.Enable).Count()== 0)
                {
                    isUnionOK = true;
                }
          
                foreach (AnalyzeItem item in judgeParam.unionAnalyzeItems)
                {
                    if (item.Enable)
                    {
                        judgeValue = GetJudgeValue(item.AnalyzeIndex, info);
                        if (item.JudgeItemReuslt(judgeValue, (JudgeAndOrType)judgeParam.mJudgeAndOrType))
                        {
                            isUnionOK = true;
                          
                            break;
                        }
                    }
                }
                if (!isUnionOK)
                {
                    cryInspectMes.AddNGMes(commonDatas,
                          errorLocal,
                          "多判定条件NG",
                          baseParam.MethNGBin,
                          regionParam.RegionColor.ToArgb(),
                          commonDatas.CurrentResultDataType);
                    isMethNG = true;
                }
            }

        }

        double GetJudgeValue(int methTypeIndex, ThresholdCryInspectedInfo cryInspectedInfo)
        {
            switch ((MethThresholdAnalyzeType)methTypeIndex)
            {
                case MethThresholdAnalyzeType.瑕疵大小:
                    {
                        return cryInspectedInfo.DefectMaxArea;
                    }
                case MethThresholdAnalyzeType.瑕疵比例大小:
                    {
                        return cryInspectedInfo.DefectAreaRation;
                    }

                case MethThresholdAnalyzeType.瑕疵数目:
                    {
                        return cryInspectedInfo.DefectNum;
                    }

                case MethThresholdAnalyzeType.瑕疵长度:
                    {
                        return cryInspectedInfo.DefectWidth;
                    }
                case MethThresholdAnalyzeType.瑕疵宽度:
                    {
                        return cryInspectedInfo.DefectHeight;
                    }

                case MethThresholdAnalyzeType.瑕疵长宽比:
                    {
                        return cryInspectedInfo.DefectHWRation;
                    }

                case MethThresholdAnalyzeType.瑕疵最小圆度范围:
                    {
                        return cryInspectedInfo.DefectMinCircularity;
                    }

                case MethThresholdAnalyzeType.瑕疵最多空洞数范围:
                    {
                        return cryInspectedInfo.DefectMaxHoleNum;
                    }
                default:
                    return 0;

            }
        }

        void ChangeOldJudgeParamToNew()
        {
            //瑕疵大小,
            //瑕疵比例大小,
            //瑕疵数目,
            //瑕疵长度,
            //瑕疵宽度,
            //瑕疵长宽比,
            //瑕疵最小圆度范围,
            //瑕疵最多空洞数范围,
            //瑕疵密集占比范围,
            foreach (var item in judgeParam.AnalyzeItems)
            {
                if (item.AnalyzeName == "瑕疵大小")
                {
                    item.JudgeMin = judgeParam.DefectMinSize;
                    item.JudgeMax = judgeParam.DefectMaxSize;
                    if ((judgeParam.JudgeMode & 0x04) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == "瑕疵比例大小")
                {
                    item.JudgeMin = judgeParam.DefectRatioMin;
                    item.JudgeMax = judgeParam.DefectRatioMax;
                    if ((judgeParam.JudgeMode & 0x08) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == "瑕疵数目")
                {
                    item.JudgeMin = judgeParam.DefectNumMin;
                    item.JudgeMax = judgeParam.DefectNumMax;
                    if ((judgeParam.JudgeMode & 0x10) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == "瑕疵长度")
                {
                    item.JudgeMin = judgeParam.RectangleWMin;
                    item.JudgeMax = judgeParam.RectangleWMax;
                    if ((judgeParam.JudgeMode & 0x400) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == "瑕疵宽度")
                {
                    item.JudgeMin = judgeParam.RectangleHMin;
                    item.JudgeMax = judgeParam.RectangleHMax;
                    if ((judgeParam.JudgeMode & 0x800) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == "瑕疵最小圆度范围")
                {
                    item.JudgeMin = judgeParam.DefectCircularityMin;
                    item.JudgeMax = judgeParam.DefectCircularityMax;
                    if ((judgeParam.JudgeMode & 0x80) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == "瑕疵最多空洞数范围")
                {
                    item.JudgeMin = judgeParam.DefectHoleNumMin;
                    item.JudgeMax = judgeParam.DefectHoleNumMax;
                    if ((judgeParam.JudgeMode & 0x100) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == "瑕疵长宽比")
                {
                    item.JudgeMin = judgeParam.DefectHWRationMin;
                    item.JudgeMax = judgeParam.DefectHWRationMax;
                    if ((judgeParam.JudgeMode & 0x2000) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
            }
            if ((judgeParam.JudgeMode & 0x01) != 0)
            {
                inspectParam.EnableDefectFilterSize = true;
            }
            else
            {
                inspectParam.EnableDefectFilterSize = false;
            }

            inspectParam.DefectFilterSizeMin = judgeParam.DefectFilterSizeMin;
            inspectParam.DefectFilterSizeMax = judgeParam.DefectFilterSizeMax;
            if ((judgeParam.JudgeMode & 0x1000) != 0)
            {
                inspectParam.EnableDefectFilterHoleNum = true;
            }
            else
            {
                inspectParam.EnableDefectFilterHoleNum = false;
            }

            inspectParam.DefectFilterHoleNumMin = judgeParam.DefectFilterHoleNumMin;
            inspectParam.DefectFilterHoleNumMax = judgeParam.DefectFilterHoleNumMax;
        }

        public bool GetClipRegion(CryCommonData cryCommonData, out HObject region, out ClipRegionShapeParam clipRegionShapeParam,out string mes)
        {
            mes = "";
            //使用分割区域
            #region 使用分割区域
            clipRegionShapeParam = new ClipRegionShapeParam();

            HTuple clipRegionArea = new HTuple(), clipRegionLength = new HTuple(), clipRegionNum = new HTuple();

            HObject inspectRegion = new HObject();
            HObject transRegion2 = new HObject();
            HObject transRegion1 = new HObject();
            HObject emptyRegion = new HObject();
        
            HOperatorSet.GenEmptyObj(out inspectRegion);
            HOperatorSet.GenEmptyObj(out transRegion2);
            HOperatorSet.GenEmptyObj(out transRegion1);
            HOperatorSet.GenEmptyRegion(out emptyRegion);
            HOperatorSet.GenEmptyRegion(out region);
            HTuple isEqual = new HTuple();
            try
            {
                string[] clipmes = inspectParam.ClipRgionMes.Split('$');
                if (clipmes.Length == 5)
                {
                    InspectMethCommonData inspectMethCommonData = ((cryCommonData.inspectItemCommonDatas.Find(s => { return s.InspectItemName.Equals(clipmes[0]); })).
                                                                                  dieTypeCommonDatas.Find(s => { return s.Name.Equals(clipmes[1]); }).
                                                                                  inspectDieCommonDatas.Find(s => { return s.Name.Equals(clipmes[2]); }).
                                                                                  inspectRegionCommonDatas.Find(s => { return s.InspectRegionName.Equals(clipmes[3]); })).
                                                                                  inspectMethCommonDatas.Find(s => { return s.InspectMethName.Equals(clipmes[4]); });
                    if (inspectMethCommonData != null)
                    {
                        HOperatorSet.TestEqualRegion(inspectMethCommonData.ClipRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {

                            #region 提取区不为空
                            HObject tran;
                            HOperatorSet.Union2(region, inspectMethCommonData.ClipRegion, out tran);
                            region.Dispose();
                            region = tran;

                            clipRegionArea.Dispose();
                            HOperatorSet.RegionFeatures(inspectMethCommonData.ClipRegion, "area", out clipRegionArea);

                            transRegion1.Dispose();
                            HOperatorSet.Skeleton(inspectMethCommonData.ClipRegion, out transRegion1);
                            transRegion2.Dispose();
                            HOperatorSet.GenContoursSkeletonXld(transRegion1, out transRegion2,1,"filter");
                            clipRegionLength.Dispose();
                            HOperatorSet.LengthXld(transRegion2, out clipRegionLength);
                            HTuple clipRegionLengthTemp;
                            HOperatorSet.TupleSum(clipRegionLength, out clipRegionLengthTemp);
                            clipRegionLength.Dispose();
                            clipRegionLength = clipRegionLengthTemp;
                            transRegion2.Dispose();
                            HOperatorSet.Connection(transRegion1, out transRegion2);
                            clipRegionNum.Dispose();
                            HOperatorSet.CountObj(transRegion2, out clipRegionNum);
                            clipRegionShapeParam.RegionStandArea = clipRegionArea.D;
                            clipRegionShapeParam.RegionNum = clipRegionNum.D;
                            clipRegionShapeParam.RegionSkeletonLength = clipRegionLength.D;

                            #endregion
                        }
                        else
                        {
                            mes += "该晶粒提取检测区域为空，请排查对应方法" + inspectParam.ClipRgionMes;
                            return false;
                        }
                    }
                    else
                    {
                        mes += "该晶粒提取不到检测区域，请排查对应方法" + inspectParam.ClipRgionMes;
                        return false;

                    }
                    clipRegionArea.Dispose();
                    clipRegionLength.Dispose();
                    clipRegionNum.Dispose();

                    inspectRegion.Dispose();
                    transRegion2.Dispose();
                    transRegion1.Dispose();
                    emptyRegion.Dispose();

                }
                else
                {
                    mes += "设置区域获取信息不对长度不符合" + inspectParam.ClipRgionMes;
                    return false;

                }
            }
            catch (Exception ex)
            {

            }
            #endregion
            return true;
        }
    }

    public class ThresholdBaseParam : BaseParam
    {

    }
    public class ThresholdInspectParam : InspectParam
    {


        public bool ZoomRegion { get; set; } = false;

        public int ZoomSize { get; set; } = -1;
        public bool UseCompareReust { get; set; } = false;

        public bool UnionDefect { get; set; } = false;

        public int UnionArea { get; set; } = 1;

        public string UseVaritionItemName { get; set; } = "Null";


        public bool EnableGetClipRgion { get; set; }

        public string ClipRgionMes { get; set; }




        public bool EnableDefectFilterSize { get; set; } = false;
        public double DefectFilterSizeMin { get; set; } = 9;
        public double DefectFilterSizeMax { get; set; } = 9999999999;


        public bool EnableDefectFilterHoleNum { get; set; } = false;
        public double DefectFilterHoleNumMin { get; set; } = 2;
        public double DefectFilterHoleNumMax { get; set; } = 9;


        public bool EnableDefectFilterHWRation { get; set; } = false;
        public double DefectFilterHWRationMin { get; set; } = 2;
        public double DefectFilterHWRationMax { get; set; } = 9;

        public bool EnableDefectFilterContlength { get; set; } = false;
        public double DefectFilterContlengthMin { get; set; } = 2;
        public double DefectFilterContlengthMax { get; set; } = 9;

        public bool EnableDefectFilterCircularity { get; set; } = false;
        public double DefectFilterCircularityMin { get; set; } = 2;
        public double DefectFilterCircularityMax { get; set; } = 9;

        public bool EnableDefectFilterRectangularity { get; set; } = false;
        public double DefectFilterRectangularityMin { get; set; } = 2;
        public double DefectFilterRectangularityMax { get; set; } = 9;
    }
  
    public class ThresholdJudgeParam : JudgeParam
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
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterHoleNumMin { get; set; } = 2;

        /// <summary>
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterHoleNumMax { get; set; } = 9;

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
        /// 瑕疵最小面积
        /// </summary>
        public double DefectBetMinSize { get; set; } = 0;

        /// <summary>
        /// 瑕疵最大面积
        /// </summary>
        public double DefectBetMaxSize { get; set; } = 200;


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
  
        //提取瑕疵的外接矩形W
        public double RectangleWMax { get; set; } = 10;

        public double RectangleWMin { get; set; } = 0;

        //提取瑕疵的外接矩形H
        public double RectangleHMax { get; set; } = 10;

        public double RectangleHMin { get; set; } = 0;


        //提取瑕疵的外接矩形W
        public double DefectWidthMax { get; set; } = 10;

        public double DefectWidthMin { get; set; } = 0;

        //提取瑕疵的外接矩形H
        public double DefectHeightMax { get; set; } = 10;

        public double DefectHeightMin { get; set; } = 0;

        public double DefectHWRationMax { get; set; } = 10;

        public double DefectHWRationMin { get; set; } = 0;

        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();
    }

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class ThresholdCryInspectedInfo : CryInspectedInfo
    {
        public ThresholdCryInspectedInfo(string dieTypeName,string dieName, string regionName, string methsName,InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName,regionName, methsName, inspectMethType,color)
        {

        }

        /// <summary>
        /// 最大瑕疵面积
        /// </summary>
        [System.ComponentModel.DisplayName("最大瑕疵面积")]
        public double DefectMaxArea { get; set; } = 0;
        /// <summary>
        /// 瑕疵数量
        /// </summary>
        [System.ComponentModel.DisplayName("瑕疵数量")]
        public int DefectNum { get; set; } = 0;
        /// <summary>
        /// 瑕疵面积占该区域的比例
        /// </summary>
        [System.ComponentModel.DisplayName("瑕疵面积比例")]
        public double DefectAreaRation { get; set; } = 0;
        /// <summary>
        /// 最小圆度
        /// </summary>
        [System.ComponentModel.DisplayName("最小圆度")]
        public double DefectMinCircularity { get; set; } = 0;
        /// <summary>
        /// 最多空洞数
        /// </summary>
        [System.ComponentModel.DisplayName("最多空洞数")]
        public double DefectMaxHoleNum { get; set; } = 0;

        [System.ComponentModel.DisplayName("最大长度")]
        public double DefectWidth { get; set; } = 0;
        [System.ComponentModel.DisplayName("最大宽度")]
        public double DefectHeight { get; set; } = 0;
        [System.ComponentModel.DisplayName("最大几何长宽比")]
        public double DefectHWRation { get; set; } = 0;

        [System.ComponentModel.DisplayName("瑕疵最大周长")]
        public double DefectMaxContlength { get; set; } = 0;

        [System.ComponentModel.DisplayName("瑕疵最大矩形度")]
        public double DefectMaxRectangularity { get; set; } = 0;
    }

    public enum MethThresholdAnalyzeType
    {
        瑕疵大小,
        瑕疵比例大小,
        瑕疵数目,
        瑕疵长度,
        瑕疵宽度,
        瑕疵长宽比,
        瑕疵最小圆度范围,
        瑕疵最多空洞数范围,
        瑕疵最大周长,
        瑕疵最大矩形度,
    }

}
