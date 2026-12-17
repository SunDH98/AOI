using HalconDotNet;
using InspectionSystem.MatchMeths;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace InspectionSystem.InspectMeths
{
    public class Meth_LineThreshold : Re_Threshold, ICOTInspectMeth
    {
        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_LineThreshold)
            {
                Meth_LineThreshold Meth = meth as Meth_LineThreshold;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_LineThreshold)
            {
                Meth_LineThreshold Meth = meth as Meth_LineThreshold;
                judgeParam = Meth.judgeParam;
            }
        }

        public bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes,out string classFlag)
        {
            analyzeMes = "";
            workMes = "";
            classFlag = judgeParam.ClassFlag;
            try
            {
                switch ((LineThresholdAnalyzeType)judgeParam.AnalyzeType)
                {
                    case LineThresholdAnalyzeType.瑕疵滤除大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectFilterSizeMin, judgeParam.DefectFilterSizeMax);
                        break;
                    case LineThresholdAnalyzeType.长度滤除大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectStandLengthMin, judgeParam.DefectStandLengthMax);
                        break;
                    case LineThresholdAnalyzeType.瑕疵大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectMinSize, judgeParam.DefectMaxSize);
                        break;
                    case LineThresholdAnalyzeType.瑕疵比例大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectRatioMin, judgeParam.DefectRatioMax);
                        break;
                    case LineThresholdAnalyzeType.瑕疵数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectNumMin, judgeParam.DefectNumMax);
                        break;
                    case LineThresholdAnalyzeType.瑕疵长度异常数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectLengthNumMin, judgeParam.DefectLengthNumMax);
                        break;
                    case LineThresholdAnalyzeType.瑕疵长度严重异常:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectSeriousLengthMin, judgeParam.DefectSeriousLengthMax);
                        break;
                    case LineThresholdAnalyzeType.瑕疵最小圆度范围:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectCircularityMin, judgeParam.DefectCircularityMax);
                        break;
                    case LineThresholdAnalyzeType.瑕疵最多空洞数范围:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectHoleNumMin, judgeParam.DefectHoleNumMax);
                        break;
                    case LineThresholdAnalyzeType.瑕疵密集占比范围:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectSkeRationMin, judgeParam.DefectSkeRationMax);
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

        public bool SaveParam(InspectParam inspectParam = null, JudgeParam judgeParam = null, BaseParam baseParam = null)
        {
            try
            {
                base.SaveParam();
                if (inspectParam != null)
                {
                    if (inspectParam is LineThresholdInspectParam)
                    {
                        this.inspectParam = inspectParam as LineThresholdInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is LineThresholdJudgeParam)
                    {
                        this.judgeParam = judgeParam as LineThresholdJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is LineThresholdBaseParam)
                    {
                        this.baseParam = baseParam as LineThresholdBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(LineThresholdInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(LineThresholdJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(LineThresholdBaseParam));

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

       
     
        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.线状区域检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.线状区域检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.线状区域检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ThresParamFilePath = newRegionPath + "\\" + InspectMethType.线状区域检测 + "_" + baseParam.MethName + "\\" + "ThresholdParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法:" + InspectMethType.线状区域检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);
                return false;
            }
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(LineThresholdInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(LineThresholdBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(LineThresholdJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as LineThresholdInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as LineThresholdJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as LineThresholdBaseParam;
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
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法参数初始化异常");
                Log.Exception(ex);

                return false;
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
        public LineThresholdBaseParam baseParam = new LineThresholdBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public LineThresholdInspectParam inspectParam = new LineThresholdInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public LineThresholdJudgeParam judgeParam = new LineThresholdJudgeParam();


        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;


        #endregion
        #region 构造函数
        public Meth_LineThreshold(string regionDir, string methName) : base(regionDir, methName, InspectMethType.线状区域检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.线状区域检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.线状区域检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.线状区域检测 + "_" + methName + "\\" + "BaseParam.xml";
              
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.线状区域检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.线状区域检测;
                    baseParam.MethName = methName;

                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.线状区域检测.ToString() + "_" + methName + "初始化失败");
                Log.Exception(ex);

            }
        }
        #endregion

        #region old
        //public bool StartColorInspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    Inspect(imgs, matchResult, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
        //    return true;
        //}

        //private void Inspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
  
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        DateTime dateTime1 = DateTime.Now;
        //        ///// <summary>
        //        ///// 检测参数
        //        ///// </summary>
        //        LineThresholdCryInspectedInfo cryInspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;


        //        HObject emptyObj;
        //        HObject defectRegion;
        //        HObject aimRegion;
        //        HObject subAimRegion;
        //        HObject itemRegion;
        //        HObject tranRegion;
        //        HObject tranRegion2;
        //        HObject tranRegion3;
        //        HObject tranRegion4;
        //        HObject tranRegion5;
        //        HObject sameRegion;
        //        HObject emptyRegion;

        //        HOperatorSet.GenEmptyRegion(out emptyRegion);
        //        HOperatorSet.GenEmptyObj(out emptyObj);
        //        HOperatorSet.GenEmptyObj(out defectRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out aimRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion2);
        //        HOperatorSet.GenEmptyObj(out itemRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion3);
        //        HOperatorSet.GenEmptyObj(out tranRegion4);
        //        HOperatorSet.GenEmptyObj(out tranRegion5);
        //        HOperatorSet.GenEmptyObj(out sameRegion);
        //        HOperatorSet.GenEmptyObj(out subAimRegion);


        //        HTuple isEqual = new HTuple();
        //        HTuple isEqual1 = new HTuple();
        //        HTuple regionNum = new HTuple();
        //        HTuple itemArea = new HTuple();
        //        HTuple aimArea = new HTuple();
        //        HTuple aimRegionNum = new HTuple();
        //        HTuple minDistance = new HTuple();
        //        HTuple maxDistance = new HTuple();
        //        HTuple closeRegionIndex = new HTuple();
        //        double minD = 99999999;
        //        #endregion

        //        for (int i = 0; i < cryInspectMes.Count; i++)
        //        {
        //            try
        //            {
        //                cryInspectedInfo = new LineThresholdCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

        //                DefectInfo defectInfo_DefectThres = new DefectInfo("瑕疵提取结果");
        //                //找定位
        //                defectRegion.Dispose();
        //                Thresholding(imgs, cryInspectMes[i].InspectRegionImg, cryInspectMes[i].AffineRegion, defectInfo_DefectThres, runMode, regionParam.RegionName, thresholdParams, out defectRegion);

        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualObj(defectRegion, emptyObj, out isEqual);
        //                    if (isEqual.Length > 0 && isEqual != 1)
        //                    {
        //                        defectInfo_DefectThres.AddDefectRegion(defectRegion);
        //                        defectMethInfo.defectInfos.Add(defectInfo_DefectThres);
        //                    }
        //                    else
        //                    {
        //                        defectMethInfo.defectInfos.Add(defectInfo_DefectThres);
        //                    }
        //                }
        //                tranRegion.Dispose();
        //                HOperatorSet.Connection(defectRegion, out tranRegion2);
        //                tranRegion.Dispose();
        //                HOperatorSet.SelectShape(tranRegion2, out tranRegion, "area", "and", inspectParam.DefectSizeMin, 99999999999999);
        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualObj(tranRegion, emptyObj, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    defectRegion.Dispose();
        //                    defectRegion.GenEmptyObj();
        //                    DefectInfo defectInfo_afterJudge = new DefectInfo("复判后瑕疵");
        //                    regionNum.Dispose();
        //                    HOperatorSet.CountObj(tranRegion, out regionNum);
        //                    for (int a = 0; a < regionNum; a++)
        //                    {
        //                        DefectInfo defectInfo_AimArea = new DefectInfo("提取检测区域:" + a);
        //                        itemRegion.Dispose();
        //                        HOperatorSet.SelectObj(tranRegion, out itemRegion, a + 1);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectInfo_AimArea.subDefectInfos.Add(new DefectInfo("判断瑕疵", itemRegion.Clone()));
        //                        }
        //                        tranRegion2.Dispose();
        //                        HOperatorSet.DilationCircle(itemRegion, out tranRegion2, inspectParam.JudgeAreaDila + 0.5);

                           
        //                        //找定位
        //                        aimRegion.Dispose();
        //                        cryInspectMes[i].InspectRegionImg.DispData();
        //                        Thresholding(imgs, cryInspectMes[i].InspectRegionImg, tranRegion2, defectInfo_DefectThres, runMode, regionParam.RegionName, inspectParam.thresholdParams, out aimRegion);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectInfo_AimArea.subDefectInfos.Add(new DefectInfo("检测提取区", aimRegion.Clone()));
        //                        }
                            
        //                        tranRegion5.Dispose();
        //                        HOperatorSet.Connection(aimRegion, out tranRegion5);
        //                        tranRegion2.Dispose();
        //                        HOperatorSet.SelectShape(tranRegion5, out tranRegion2, "area", "and", 1, 9999999999);
        //                        aimRegionNum.Dispose();
        //                        HOperatorSet.CountObj(tranRegion2, out aimRegionNum);
        //                        minD = 0;
        //                        for (int c = 0; c < aimRegionNum; c++)
        //                        {
        //                            tranRegion5.Dispose();
        //                            HOperatorSet.SelectObj(tranRegion2, out tranRegion5, c + 1);
        //                            minDistance.Dispose();maxDistance.Dispose();
        //                            HOperatorSet.DistancePr(tranRegion5, cryInspectMes[i].MatchRow, cryInspectMes[i].MatchColumn, out minDistance, out maxDistance);
                                  
        //                            if (minD < maxDistance)
        //                            {
        //                                closeRegionIndex = c + 1;
        //                                minD = maxDistance;
        //                            }
        //                        }
        //                        tranRegion3.Dispose();
        //                        HOperatorSet.SelectObj(tranRegion2, out tranRegion3, closeRegionIndex);
        //                        if (runMode == RunMode.单颗模式)
        //                        { 
        //                            defectInfo_AimArea.subDefectInfos.Add(new DefectInfo("最适提取判断区", tranRegion3.Clone()));
        //                        }
        //                        isEqual.Dispose();
        //                        HOperatorSet.TestEqualObj(tranRegion3, emptyObj, out isEqual);
        //                        if (isEqual.Length > 0 && isEqual != 1)
        //                        {
        //                            tranRegion2.Dispose();
        //                            HOperatorSet.ClosingCircle(tranRegion3, out tranRegion2, 1.5);

        //                            aimRegion.Dispose();
        //                            HOperatorSet.SelectShapeProto(tranRegion2, itemRegion, out aimRegion, "fits", 0, 1);
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectInfo_AimArea.subDefectInfos.Add(new DefectInfo("最适提取区", aimRegion.Clone()));
        //                            }
        //                            tranRegion5.Dispose();
        //                            HOperatorSet.ShapeTrans(aimRegion, out tranRegion5, "convex");
                                 
        //                            isEqual.Dispose();
        //                            HOperatorSet.TestEqualObj(tranRegion5, emptyObj, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual == 1)
        //                            {
        //                                HObject tran;
        //                                HOperatorSet.Union2(defectRegion, itemRegion, out tran);
        //                                defectRegion.Dispose();
        //                                defectRegion = tran;
        //                            }
        //                            else
        //                            {
        //                                tranRegion4.Dispose();
        //                                cryInspectMes[i].InspectRegionImg.DispData();
        //                                Thresholding(imgs, cryInspectMes[i].InspectRegionImg, tranRegion5, defectInfo_DefectThres, runMode, regionParam.RegionName, thresholdParams, out tranRegion4);
        //                                if (runMode == RunMode.单颗模式)
        //                                {
        //                                    defectInfo_AimArea.subDefectInfos.Add(new DefectInfo("瑕疵重提取", tranRegion4.Clone()));
        //                                }

        //                                HObject tran;
        //                                HOperatorSet.Union2(defectRegion, tranRegion4, out tran);
        //                                defectRegion.Dispose();
        //                                defectRegion = tran;
        //                            }
        //                        }

        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(defectInfo_AimArea);
        //                        }
                               
        //                    }

        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectInfo_afterJudge.AddDefectRegion(defectRegion.Clone());
        //                        defectMethInfo.defectInfos.Add(defectInfo_afterJudge);
        //                    }
        //                }

        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualObj(defectRegion, emptyObj, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    if (runMode != RunMode.自动模式)
        //                    {
        //                        HOperatorSet.Union2(inspectResult.AllInspectRegion, defectRegion, out inspectResult.AllInspectRegion);
        //                    }
        //                    //正常的晶粒流程

        //                    CalJudgeMes(defectRegion, i, regionParam, ref cryInspectMes, ref cryInspectedInfo, runMode, defectMethInfo);

        //                }
        //                else
        //                {
        //                    cryInspectedInfo = new LineThresholdCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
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
        //                    DefectRegion deRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                    if (deRegion != null)
        //                    {
        //                        deRegion.methInspectInfos.Add(defectMethInfo);
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                 cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                 commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                 cryInspectMes[i].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
        //                 "999",
        //                 regionParam.RegionColor.ToArgb(),
        //                 commonDatas.CurrentResultDataType));

        //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                Log.Exception(ex);

        //            }
        //        }


        //        #region 变量释放
        //        emptyObj.Dispose();
        //        defectRegion.Dispose();
        //        aimRegion.Dispose();
        //        itemRegion.Dispose();
        //        tranRegion.Dispose();
        //        tranRegion2.Dispose();
        //        sameRegion.Dispose();
        //        tranRegion3.Dispose();
        //        tranRegion4.Dispose();
        //        tranRegion5.Dispose();
        //        subAimRegion.Dispose();

        //        isEqual.Dispose();
        //        regionNum.Dispose();
        //        itemArea.Dispose();
        //        aimArea.Dispose();
        //        aimRegionNum.Dispose();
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
        private void JudgeStatus(int CryIndex, RegionParam regionParam, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, ref LineThresholdCryInspectedInfo cryInspectedInfo)
        {
            int regionIndex = regionParam.RegionIndex;
            // 判断大小
            //第三位 判断大小
            if ((judgeParam.JudgeMode & 0x04) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectMaxArea < judgeParam.DefectMaxSize && cryInspectedInfo.DefectMaxArea > judgeParam.DefectMinSize)
                    {
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵大小在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectMaxArea > judgeParam.DefectMaxSize)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;

                    }
                    if (cryInspectedInfo.DefectMaxArea < judgeParam.DefectMinSize)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵过小.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
            }

            //判断比例
            //第四位 判断比例
            if ((judgeParam.JudgeMode & 0x08) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectAreaRation < judgeParam.DefectRatioMax && cryInspectedInfo.DefectAreaRation > judgeParam.DefectRatioMin)
                    {
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵比例在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectAreaRation > judgeParam.DefectRatioMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵比例过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectAreaRation < judgeParam.DefectRatioMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵比例过小.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
               
            }

            //判断比例
            //第五位 判断个数
            if ((judgeParam.JudgeMode & 0x10) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectAreaRation < judgeParam.DefectRatioMax && cryInspectedInfo.DefectAreaRation > judgeParam.DefectRatioMin)
                    {
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵数目在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectNum > judgeParam.DefectNumMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵数目过多.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectNum < judgeParam.DefectNumMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵数目过少.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
             
            }

            //判断比例
            //第六位 判断长度个数
            if ((judgeParam.JudgeMode & 0x20) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectLengthErrorNum < judgeParam.DefectLengthNumMax && cryInspectedInfo.DefectLengthErrorNum > judgeParam.DefectLengthNumMin)
                    {
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵长度异常数目在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectLengthErrorNum > judgeParam.DefectLengthNumMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵长度异常数目过多.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectLengthErrorNum < judgeParam.DefectLengthNumMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵长度异常数目过少.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
           
            }

            //第七位 判断最长度NG
            if ((judgeParam.JudgeMode & 0x40) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectLengthErrorSerious < judgeParam.DefectSeriousLengthMax && cryInspectedInfo.DefectLengthErrorSerious > judgeParam.DefectSeriousLengthMin)
                    {
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵长度异常严重在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectLengthErrorSerious > judgeParam.DefectSeriousLengthMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵长度异常严重.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectLengthErrorSerious < judgeParam.DefectSeriousLengthMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵长度异常严重.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
           
            }
            //判断圆度
            if ((judgeParam.JudgeMode & 0x80) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectMinCircularity < judgeParam.DefectCircularityMax && cryInspectedInfo.DefectMinCircularity > judgeParam.DefectCircularityMin)
                    {
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵圆度值在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectMinCircularity > judgeParam.DefectCircularityMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵最小圆度值过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectMinCircularity < judgeParam.DefectCircularityMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵最小圆度值过小.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }

                }

            }
            if ((judgeParam.JudgeMode & 0x100) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectMaxHoleNum < judgeParam.DefectHoleNumMax && cryInspectedInfo.DefectMaxHoleNum > judgeParam.DefectHoleNumMin)
                    {
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵空洞数在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectMaxHoleNum > judgeParam.DefectHoleNumMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵空洞数过多.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectMaxHoleNum < judgeParam.DefectHoleNumMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵空洞数过少.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }

                }

              
            }
            if ((judgeParam.JudgeMode & 0x200) != 0)
            {
                if (cryInspectedInfo.DefectMaxSkeleRation == -1)//默认OK不进行判断
                {

                }
                else
                {
                    if (judgeParam.JudgeDefectArea)
                    {
                        if (cryInspectedInfo.DefectMaxSkeleRation < judgeParam.DefectSkeRationMax && cryInspectedInfo.DefectMaxSkeleRation > judgeParam.DefectSkeRationMin)
                        {
                            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                            CryNG.瑕疵密集度在设定范围内.ToString(),
                            baseParam.MethNGBin,
                            regionParam.RegionColor.ToArgb(),
                            commonDatas.CurrentResultDataType);
                            goto JudegeStatusEnd;
                        }
                    }
                    else
                    {
                        if (cryInspectedInfo.DefectMaxSkeleRation > judgeParam.DefectSkeRationMax)
                        {
                            //判为NG
                            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                            CryNG.瑕疵密集占比值过多.ToString(),
                            baseParam.MethNGBin,
                            regionParam.RegionColor.ToArgb(),
                            commonDatas.CurrentResultDataType);
                            goto JudegeStatusEnd;
                        }
                        if (cryInspectedInfo.DefectMaxSkeleRation < judgeParam.DefectSkeRationMin)
                        {
                            //判为NG
                            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                            CryNG.瑕疵密集占比值过少.ToString(),
                            baseParam.MethNGBin,
                            regionParam.RegionColor.ToArgb(),
                            commonDatas.CurrentResultDataType);
                            goto JudegeStatusEnd;
                        }
                    }
                   
                }

            }
        JudegeStatusEnd:;
        }

        /// <summary>
        /// 计算用来判断的数据
        /// </summary>
        /// <returns></returns>
        private InspectRunStatus CalJudgeMes(HObject defectRegion, int CryIndex, RegionParam regionParam, ref List<CryInspectMes> cryInspectMes, ref LineThresholdCryInspectedInfo cryInspectedInfo, RunMode runMode, DefectMethInfo defectMethInfo)
        {
            HObject defectJudgeRegion;
            HObject tranRegion;

            HOperatorSet.GenEmptyObj(out defectJudgeRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);

            HTuple regionNum = new HTuple(), JudegeNum = new HTuple();
            HTuple hv_Area = new HTuple(), hv_MaxArea = new HTuple(), hv_SumArea = new HTuple(), hv_AreaRation = new HTuple();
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
                defectMethInfo.defectInfos.Add(new DefectInfo(baseParam.MethName + "_滤除", defectJudgeRegion.Clone()));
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
                if (scratchNum > 0)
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

 

        public void StartDieInspect(List<HObject> globalImgs,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {

            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                ///// <summary>
                ///// 检测参数
                ///// </summary>
                LineThresholdCryInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;


                HObject emptyObj;
                HObject defectRegion;
                HObject aimRegion;
                HObject subAimRegion;
                HObject itemRegion;
                HObject tranRegion;
                HObject tranRegion2;
                HObject tranRegion3;
                HObject tranRegion4;
                HObject tranRegion5;
                HObject sameRegion;
                HObject emptyRegion;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out emptyObj);
                HOperatorSet.GenEmptyObj(out defectRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out aimRegion);
                HOperatorSet.GenEmptyObj(out tranRegion2);
                HOperatorSet.GenEmptyObj(out itemRegion);
                HOperatorSet.GenEmptyObj(out tranRegion3);
                HOperatorSet.GenEmptyObj(out tranRegion4);
                HOperatorSet.GenEmptyObj(out tranRegion5);
                HOperatorSet.GenEmptyObj(out sameRegion);
                HOperatorSet.GenEmptyObj(out subAimRegion);


                HTuple isEqual = new HTuple();
                HTuple isEqual1 = new HTuple();
                HTuple regionNum = new HTuple();
                HTuple itemArea = new HTuple();
                HTuple aimArea = new HTuple();
                HTuple aimRegionNum = new HTuple();
                HTuple minDistance = new HTuple();
                HTuple maxDistance = new HTuple();
                HTuple closeRegionIndex = new HTuple();
                double minD = 99999999;
                #endregion
                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;


                List<HObject> inspectImg;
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
                        cryInspectedInfo = new LineThresholdCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
   
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                        DefectInfo defectInfo_DefectThres = new DefectInfo("瑕疵提取结果");
                        //找定位
                        defectRegion.Dispose();
                        Thresholding(inspectImg, cryInspectMes[i].InspectRegionImg, region, defectInfo_DefectThres, runMode, regionParam.RegionName, thresholdParams, out defectRegion);

                        if (runMode == RunMode.单颗模式)
                        {
                            isEqual.Dispose();
                            HOperatorSet.TestEqualObj(defectRegion, emptyObj, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                defectInfo_DefectThres.AddDefectRegion(defectRegion);
                                defectMethInfo.defectInfos.Add(defectInfo_DefectThres);
                            }
                            else
                            {
                                defectMethInfo.defectInfos.Add(defectInfo_DefectThres);
                            }
                        }
                        tranRegion.Dispose();
                        HOperatorSet.Connection(defectRegion, out tranRegion2);
                        tranRegion.Dispose();
                        HOperatorSet.SelectShape(tranRegion2, out tranRegion, "area", "and", inspectParam.DefectSizeMin, 99999999999999);
                        isEqual.Dispose();
                        HOperatorSet.TestEqualObj(tranRegion, emptyObj, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            defectRegion.Dispose();
                            defectRegion.GenEmptyObj();
                            DefectInfo defectInfo_afterJudge = new DefectInfo("复判后瑕疵");
                            regionNum.Dispose();
                            HOperatorSet.CountObj(tranRegion, out regionNum);
                            for (int a = 0; a < regionNum; a++)
                            {
                                DefectInfo defectInfo_AimArea = new DefectInfo("提取检测区域:" + a);
                                itemRegion.Dispose();
                                HOperatorSet.SelectObj(tranRegion, out itemRegion, a + 1);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectInfo_AimArea.subDefectInfos.Add(new DefectInfo("判断瑕疵", itemRegion.Clone()));
                                }
                                tranRegion2.Dispose();
                                HOperatorSet.DilationCircle(itemRegion, out tranRegion2, inspectParam.JudgeAreaDila + 0.5);


                                //找定位
                                aimRegion.Dispose();
                                cryInspectMes[i].InspectRegionImg.DispData();
                                Thresholding(inspectImg, cryInspectMes[i].InspectRegionImg, tranRegion2, defectInfo_DefectThres, runMode, regionParam.RegionName, inspectParam.thresholdParams, out aimRegion);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectInfo_AimArea.subDefectInfos.Add(new DefectInfo("检测提取区", aimRegion.Clone()));
                                }

                                tranRegion5.Dispose();
                                HOperatorSet.Connection(aimRegion, out tranRegion5);
                                tranRegion2.Dispose();
                                HOperatorSet.SelectShape(tranRegion5, out tranRegion2, "area", "and", 1, 9999999999);
                                aimRegionNum.Dispose();
                                HOperatorSet.CountObj(tranRegion2, out aimRegionNum);
                                minD = 0;
                                for (int c = 0; c < aimRegionNum; c++)
                                {
                                    tranRegion5.Dispose();
                                    HOperatorSet.SelectObj(tranRegion2, out tranRegion5, c + 1);
                                    minDistance.Dispose(); maxDistance.Dispose();
                                    HOperatorSet.DistancePr(tranRegion5, cryInspectMes[i].MatchRow, cryInspectMes[i].MatchColumn, out minDistance, out maxDistance);

                                    if (minD < maxDistance)
                                    {
                                        closeRegionIndex = c + 1;
                                        minD = maxDistance;
                                    }
                                }
                                tranRegion3.Dispose();
                                HOperatorSet.SelectObj(tranRegion2, out tranRegion3, closeRegionIndex);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectInfo_AimArea.subDefectInfos.Add(new DefectInfo("最适提取判断区", tranRegion3.Clone()));
                                }
                                isEqual.Dispose();
                                HOperatorSet.TestEqualObj(tranRegion3, emptyObj, out isEqual);
                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    tranRegion2.Dispose();
                                    HOperatorSet.ClosingCircle(tranRegion3, out tranRegion2, 1.5);

                                    aimRegion.Dispose();
                                    HOperatorSet.SelectShapeProto(tranRegion2, itemRegion, out aimRegion, "fits", 0, 1);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectInfo_AimArea.subDefectInfos.Add(new DefectInfo("最适提取区", aimRegion.Clone()));
                                    }
                                    tranRegion5.Dispose();
                                    HOperatorSet.ShapeTrans(aimRegion, out tranRegion5, "convex");

                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualObj(tranRegion5, emptyObj, out isEqual);
                                    if (isEqual.Length > 0 && isEqual == 1)
                                    {
                                        HObject tran;
                                        HOperatorSet.Union2(defectRegion, itemRegion, out tran);
                                        defectRegion.Dispose();
                                        defectRegion = tran;
                                    }
                                    else
                                    {
                                        tranRegion4.Dispose();
                                        cryInspectMes[i].InspectRegionImg.DispData();
                                        Thresholding(inspectImg, cryInspectMes[i].InspectRegionImg, tranRegion5, defectInfo_DefectThres, runMode, regionParam.RegionName, thresholdParams, out tranRegion4);
                                        if (runMode == RunMode.单颗模式)
                                        {
                                            defectInfo_AimArea.subDefectInfos.Add(new DefectInfo("瑕疵重提取", tranRegion4.Clone()));
                                        }

                                        HObject tran;
                                        HOperatorSet.Union2(defectRegion, tranRegion4, out tran);
                                        defectRegion.Dispose();
                                        defectRegion = tran;
                                    }
                                }

                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(defectInfo_AimArea);
                                }

                            }

                            if (runMode == RunMode.单颗模式)
                            {
                                defectInfo_afterJudge.AddDefectRegion(defectRegion.Clone());
                                defectMethInfo.defectInfos.Add(defectInfo_afterJudge);
                            }
                        }

                        isEqual.Dispose();
                        HOperatorSet.TestEqualObj(defectRegion, emptyObj, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            if (runMode != RunMode.自动模式)
                            {
                                HObject tran;
                                HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, defectRegion, out tran);
                                cryInspectMes[i].CryDefectArea.Dispose();
                                cryInspectMes[i].CryDefectArea = tran;
                              
                            }
                            //正常的晶粒流程

                            CalJudgeMes(defectRegion, i, regionParam, ref cryInspectMes, ref cryInspectedInfo, runMode, defectMethInfo);

                        }
                        else
                        {
                            cryInspectedInfo = new LineThresholdCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                            cryInspectedInfo.RegionColor = regionParam.RegionColor;
                            cryInspectedInfo.DefectAreaRation = 0;
                            cryInspectedInfo.DefectMaxArea = 0;
                            cryInspectedInfo.DefectNum = 0;
                            cryInspectedInfo.DefectLengthErrorSerious = 0;
                            cryInspectedInfo.DefectLengthErrorNum = 0;
                            cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
                        }
                        JudgeStatus(i, regionParam, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);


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
                                    DefectRegion defectRegion11 = die.RegionInspectInfos.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                                    if (defectRegion11 != null)
                                    {
                                        defectRegion11.methInspectInfos.Add(defectMethInfo);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        cryInspectMes[i].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        999,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);

                    }
                }


                #region 变量释放
                emptyObj.Dispose();
                defectRegion.Dispose();
                aimRegion.Dispose();
                itemRegion.Dispose();
                tranRegion.Dispose();
                tranRegion2.Dispose();
                sameRegion.Dispose();
                tranRegion3.Dispose();
                tranRegion4.Dispose();
                tranRegion5.Dispose();
                subAimRegion.Dispose();

                isEqual.Dispose();
                regionNum.Dispose();
                itemArea.Dispose();
                aimArea.Dispose();
                aimRegionNum.Dispose();
                #endregion

                inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
            }
        }
    }

    public class LineThresholdBaseParam : BaseParam
    {

    }
    public class LineThresholdInspectParam : InspectParam
    {
      
        int judgeAreaDila = 1;


        /// <summary>
        /// 线瑕疵区域
        /// </summary>
        public List<ThresholdParam> thresholdParams = new List<ThresholdParam>();

        [CategoryAttribute("1.瑕疵复判参数"), DisplayName("最小面积")]
        public int DefectSizeMin { get; set; } = 2;
        [CategoryAttribute("1.瑕疵复判参数"), DisplayName("复判范围")]
        public int JudgeAreaDila
        {
            get { return judgeAreaDila; }
            set
            {
                if (value>1)
                {
                    judgeAreaDila = value;
                }
                else
                {
                    judgeAreaDila = 1;
                }
            }
        }
      
    }

    public class LineThresholdJudgeParam : JudgeParam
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
        public double DefectNumMin { get; set; } = 5;

        /// <summary>
        /// 瑕疵最多数目
        /// </summary>
        public double DefectNumMax { get; set; } = 0;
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
        public double DefectSeriousLengthMax { get; set; }

        /// <summary>
        /// 瑕疵严重长度
        /// </summary>
        public double DefectSeriousLengthMin { get; set; }

        /// <summary>
        /// 瑕疵长度NG数目最少
        /// </summary>
        public double DefectLengthNumMin { get; set; }

        /// <summary>
        /// 瑕疵长度NG数目最多
        /// </summary>
        public double DefectLengthNumMax { get; set; }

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

        /// <summary>
        /// 二次区域比例
        /// </summary>
        public double RegionLocaRationMin { get; set; }
        /// <summary>
        /// 瑕疵标准长度
        /// </summary>
        public double RegionLocaRationMax { get; set; }
    }

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class LineThresholdCryInspectedInfo : CryInspectedInfo
    {
        public LineThresholdCryInspectedInfo(string dieTypeName,string dieName, string regionName, string methsName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methsName, inspectMethType,color)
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
        /// 瑕疵长度异常数目
        /// </summary>
        [System.ComponentModel.DisplayName("长度异常数目")]
        public double DefectLengthErrorNum { get; set; } = 0;
        /// <summary>
        /// 瑕疵严重异常长度
        /// </summary>
        [System.ComponentModel.DisplayName("长度严重异常数值")]
        public double DefectLengthErrorSerious { get; set; } = 0;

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
        /// <summary>
        /// 骨骼线面积占比
        /// </summary>
        public double DefectMaxSkeleRation = -1;
    }
}
