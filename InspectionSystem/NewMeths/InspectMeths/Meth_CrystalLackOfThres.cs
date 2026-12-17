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
    class Meth_CrystalLackOfThres :Re_Threshold,ICOTInspectMeth,IGetCompareResult,IUnionAnalyzeJudge
    {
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
        public CryStalLackOfThresBaseParam baseParam = new CryStalLackOfThresBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public CryStalLackOfThresInspectParam inspectParam = new CryStalLackOfThresInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public CryStalLackOfThresJudgeParam judgeParam = new CryStalLackOfThresJudgeParam();


     

        public InitStatus initStatus;

        public Meth_CrystalLackOfThres(string regionDir, string methName) : base(regionDir, methName, InspectMethType.阈值磊缺检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.阈值磊缺检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.阈值磊缺检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.阈值磊缺检测 + "_" + methName + "\\" + "BaseParam.xml";
              
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.阈值磊缺检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.阈值磊缺检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.阈值磊缺检测.ToString() + "_" + methName + "初始化失败");
                Log.Exception(ex);

            }

        }


        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_CrystalLackOfThres)
            {
                Meth_CrystalLackOfThres Meth = meth as Meth_CrystalLackOfThres;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_CrystalLackOfThres)
            {
                Meth_CrystalLackOfThres Meth = meth as Meth_CrystalLackOfThres;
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
                switch ((MethCrystalLackOfAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethCrystalLackOfAnalyzeType.磊缺大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.CrystalLackOfAreaMin, judgeParam.CrystalLackOfAreaMax);
                        break;
                    case MethCrystalLackOfAnalyzeType.磊缺数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.CrystalLackOfNumMin, judgeParam.CrystalLackOfNumMax);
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
                if (!base.InitParam())
                {
                    initStatus = InitStatus.方法检测参数文件不存在;
                    return false;
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(CryStalLackOfThresInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CryStalLackOfThresBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CryStalLackOfThresJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as CryStalLackOfThresInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as CryStalLackOfThresJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as CryStalLackOfThresBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethCrystalLackOfAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethCrystalLackOfAnalyzeType));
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
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法参数初始化异常");
                Log.Exception(ex);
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
                    if (inspectParam is BreakLineInspectParam)
                    {
                        this.inspectParam = inspectParam as CryStalLackOfThresInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is BreakLineJudgeParam)
                    {
                        this.judgeParam = judgeParam as CryStalLackOfThresJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is BreakLineBaseParam)
                    {
                        this.baseParam = baseParam as CryStalLackOfThresBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(CryStalLackOfThresInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CryStalLackOfThresJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CryStalLackOfThresBaseParam));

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
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.阈值磊缺检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.阈值磊缺检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.阈值磊缺检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ThresParamFilePath = newRegionPath + "\\" + InspectMethType.阈值磊缺检测 + "_" + baseParam.MethName + "\\" + "ThresholdParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法:" + InspectMethType.阈值磊缺检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);
                return false;
            }
        }

        public void DisposeData()
        {
           
        }
        #endregion
        #region old
        //public bool StartColorInspect(List<HObject> img, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    Inspect(img, matchResult, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
        //    return true;
        //}
        //public void Inspect(List<HObject> img, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    //有没有开启检测
        //    if ((inspectParam.FutionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        DateTime dateTime1 = DateTime.Now;
        //        CryLackOfThresInspectedInfo InspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject emptyRegion;
        //        HObject thresRegion;
        //        HObject tranRegion;
        //        HObject ContourXLD;
        //        HObject SelectContourXLD;
        //        HObject FitCirCleContourXLD;
        //        HObject FirstSelectRegion;

        //        HOperatorSet.GenEmptyRegion(out emptyRegion);
        //        HOperatorSet.GenEmptyObj(out thresRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out ContourXLD);
        //        HOperatorSet.GenEmptyObj(out SelectContourXLD);
        //        HOperatorSet.GenEmptyObj(out FitCirCleContourXLD);
        //        HOperatorSet.GenEmptyObj(out FirstSelectRegion);

        //        HTuple isEqual = new HTuple(), mean = new HTuple(), devia = new HTuple(), num = new HTuple(), areas = new HTuple(), maxArea = new HTuple();
        //        HTuple fitRow = new HTuple(), fitCol = new HTuple(), fitRa = new HTuple(), fitPhi = new HTuple(), fitStartPhi = new HTuple(), fitEndPhi = new HTuple(), fitPointOrder = new HTuple();
        //        HTuple fitCircleRa = new HTuple(), fitCircleRb = new HTuple(), fitCirclePhi = new HTuple();

        //        #endregion

        //        for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
        //        {
        //            try
        //            {
        //                InspectedInfo = new CryLackOfThresInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                InspectedInfo.RegionColor = regionParam.RegionColor;

        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

        //                DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
        //                thresRegion.Dispose();
        //                //Thresholding(img,cryInspectMes[CryIndex].InspectRegionImg,cryInspectMes[CryIndex].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out thresRegion);
        //                Thresholding(img, cryInspectMes[CryIndex].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out thresRegion);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(thresRegion, emptyRegion, out isEqual);
        //                    if (isEqual.Length > 0 && isEqual != 1)
        //                    {
        //                        defectInfo_Thres.AddDefectRegion(thresRegion);
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                    else
        //                    {
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                }

        //                tranRegion.Dispose();
        //                HOperatorSet.Connection(thresRegion, out tranRegion);
        //                thresRegion.Dispose();
        //                HOperatorSet.SelectShape(tranRegion, out thresRegion,
        //                      (new HTuple("area")).TupleConcat("anisometry"), "and",
        //                      (new HTuple(inspectParam.FilterSizeMin)).TupleConcat(inspectParam.AnisometryMin),
        //                      (new HTuple(inspectParam.FilterSizeMax)).TupleConcat(inspectParam.AnisometryMax));

        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("筛选提取区域", thresRegion.Clone()));
        //                }
        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(thresRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    FirstSelectRegion.Dispose();
        //                    //进行磊缺第一步的预判断
        //                    HOperatorSet.SelectShape(thresRegion, out FirstSelectRegion,
        //                        (new HTuple("bulkiness")).TupleConcat("compactness").TupleConcat("area"), "and",
        //                        (new HTuple(inspectParam.First_BulkinessMin)).TupleConcat(inspectParam.First_CompactnessMin).TupleConcat(inspectParam.First_AreaMin),
        //                        (new HTuple(inspectParam.First_BulkinessMax)).TupleConcat(inspectParam.First_CompactnessMax).TupleConcat(inspectParam.First_AreaMax));
        //                    //判断有无磊缺选出
        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(FirstSelectRegion, emptyRegion, out isEqual);
        //                    if (isEqual.Length > 0 && isEqual != 1)
        //                    {
        //                        num.Dispose();
        //                        HOperatorSet.CountObj(FirstSelectRegion, out num);
        //                        InspectedInfo.LackOfNum += num;
        //                        areas.Dispose();
        //                        HOperatorSet.RegionFeatures(FirstSelectRegion, "area", out areas);
        //                        maxArea.Dispose();
        //                        HOperatorSet.TupleMax(areas, out maxArea);
        //                        InspectedInfo.LackOfArea = maxArea;

        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("初判磊缺区域", FirstSelectRegion.Clone()));
        //                        }
        //                        if (runMode != RunMode.自动模式)
        //                        {
        //                            HOperatorSet.Union2(inspectResult.AllInspectRegion, FirstSelectRegion, out inspectResult.AllInspectRegion);
        //                        }
        //                    }
        //                    tranRegion.Dispose();
        //                    HOperatorSet.Difference(thresRegion, FirstSelectRegion, out tranRegion);
        //                    thresRegion.Dispose();
        //                    HOperatorSet.Skeleton(tranRegion, out thresRegion);
        //                    ContourXLD.Dispose();
        //                    HOperatorSet.GenContoursSkeletonXld(thresRegion, out ContourXLD, inspectParam.SkeletonLength, "filter");
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("_骨骼线区域", ContourXLD.Clone()));
        //                    }
        //                    tranRegion.Dispose();
        //                    HOperatorSet.UnionAdjacentContoursXld(ContourXLD, out tranRegion, inspectParam.UnionMaxDistAbs, inspectParam.UnionMaxDistRel, "attr_keep");
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("_联合线区域", ContourXLD.Clone()));
        //                    }
        //                    ContourXLD.Dispose();
        //                    HOperatorSet.SelectShapeXld(tranRegion, out ContourXLD, (new HTuple("contlength")).TupleConcat("convexity").TupleConcat("circularity"), "and",
        //                        (new HTuple(inspectParam.FilterLineLengthMin)).TupleConcat(inspectParam.FilterLineConvexityMin).TupleConcat(inspectParam.FilterLineCircularityMin),
        //                        (new HTuple(inspectParam.FilterLineLengthMax)).TupleConcat(inspectParam.FilterLineConvexityMax).TupleConcat(inspectParam.FilterLineCircularityMax));
        //                    num.Dispose();
        //                    HOperatorSet.CountObj(ContourXLD, out num);
        //                    if (num > 0)
        //                    {
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("_线筛选区域", ContourXLD.Clone()));
        //                        }
        //                        for (int i = 0; i < num; i++)
        //                        {
        //                            SelectContourXLD.Dispose();
        //                            HOperatorSet.SelectObj(ContourXLD, out SelectContourXLD, i + 1);

        //                            fitRow.Dispose(); fitCol.Dispose(); fitRa.Dispose(); fitStartPhi.Dispose(); fitEndPhi.Dispose(); fitPointOrder.Dispose();
        //                            HOperatorSet.FitCircleContourXld(SelectContourXLD, "algebraic", -1, 0, 0, 3, 2, out fitRow, out fitCol, out fitRa, out fitStartPhi, out fitEndPhi, out fitPointOrder);
        //                            FitCirCleContourXLD.Dispose();
        //                            HOperatorSet.GenCircleContourXld(out FitCirCleContourXLD, fitRow, fitCol, fitRa, 0, 6.28318, "positive", 1);
        //                            fitCircleRa.Dispose(); fitCircleRb.Dispose(); fitCirclePhi.Dispose();
        //                            HOperatorSet.EllipticAxisXld(FitCirCleContourXLD, out fitCircleRa, out fitCircleRb, out fitCirclePhi);

        //                            if (inspectParam.CrySizeMin < fitCircleRa && fitCircleRa < inspectParam.CrySizeMax)
        //                            {
        //                                InspectedInfo.LackOfNum++;
        //                                if (runMode != RunMode.自动模式)
        //                                {
        //                                    if (runMode == RunMode.单颗模式)
        //                                    {
        //                                        defectMethInfo.defectInfos.Add(new DefectInfo("_拟合圆" + i + "区域", FitCirCleContourXLD.Clone()));
        //                                    }
        //                                    HObject reg1 = new HObject();
        //                                    reg1.GenEmptyObj();
        //                                    HObject regPloy = new HObject();
        //                                    regPloy.GenEmptyObj();
        //                                    HTuple row, col, len, phi;
        //                                    HOperatorSet.GenPolygonsXld(FitCirCleContourXLD, out regPloy, "ramer", 2);
        //                                    HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
        //                                    HOperatorSet.GenRegionPolygon(out reg1, row, col);
        //                                    HOperatorSet.Union2(inspectResult.AllInspectRegion, reg1, out inspectResult.AllInspectRegion);
        //                                }
        //                                if (fitRa > InspectedInfo.LackOfArea)
        //                                {
        //                                    InspectedInfo.LackOfArea = fitRa;
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    InspectedInfo.LackOfNum = 0;
        //                    InspectedInfo.LackOfArea = 0;
        //                }

        //                cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                    if (defectRegion != null)
        //                    {
        //                        defectRegion.methInspectInfos.Add(defectMethInfo);
        //                    }
        //                }
        //                #region 瑕疵判断

        //                #region 判断状态
        //                //判断面积
        //                if ((judgeParam.JudgeMode & 0x01) != 0)
        //                {
        //                    if (judgeParam.JudgeDefectArea)
        //                    {
        //                        if (InspectedInfo.LackOfArea < judgeParam.CrystalLackOfAreaMax && InspectedInfo.LackOfArea > judgeParam.CrystalLackOfAreaMin)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.磊缺面积在设定范围内.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (InspectedInfo.LackOfArea > judgeParam.CrystalLackOfAreaMax)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.磊缺面积过大.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));

        //                        }
        //                        else if (InspectedInfo.LackOfArea < judgeParam.CrystalLackOfAreaMin)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.磊缺面积过小.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                        }
        //                    }
                      

        //                }

        //                if ((judgeParam.JudgeMode & 0x02) != 0)
        //                {
        //                    if (judgeParam.JudgeDefectArea)
        //                    {
        //                        if (InspectedInfo.LackOfNum < judgeParam.CrystalLackOfNumMax && InspectedInfo.LackOfNum > judgeParam.CrystalLackOfNumMin)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.磊缺数量在设定范围内.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (InspectedInfo.LackOfNum > judgeParam.CrystalLackOfNumMax)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.磊缺数量过多.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));

        //                        }
        //                        else if (InspectedInfo.LackOfNum < judgeParam.CrystalLackOfNumMin)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.磊缺数量过少.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                        }
        //                    }
                       
        //                }
        //            #endregion
        //            JudegeStatusEnd:;
        //                #endregion
        //            }
        //            catch (Exception ex)
        //            {
        //                cryInspectMes[CryIndex].Result = false;
        //                cryInspectMes[CryIndex].CryNGLoca = CryNG.检测过程异常.ToString();
        //                cryInspectMes[CryIndex].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString();
        //                cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
        //                cryInspectMes[CryIndex].Bin = "999";

        //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                Log.Exception(ex);

        //            }
        //        }
        //        #region 变量释放
        //        emptyRegion.Dispose();
        //        thresRegion.Dispose();
        //        tranRegion.Dispose();
        //        ContourXLD.Dispose();
        //        SelectContourXLD.Dispose();
        //        FitCirCleContourXLD.Dispose();
        //        FirstSelectRegion.Dispose();


        //        isEqual.Dispose();
        //        mean.Dispose();
        //        devia.Dispose();
        //        num.Dispose();
        //        areas.Dispose();
        //        maxArea.Dispose();
        //        fitRow.Dispose();
        //        fitCol.Dispose();
        //        fitRa.Dispose();
        //        fitPhi.Dispose();
        //        fitStartPhi.Dispose();
        //        fitEndPhi.Dispose();
        //        fitPointOrder.Dispose();
        //        fitCircleRa.Dispose();
        //        fitCircleRb.Dispose();
        //        fitCirclePhi.Dispose();
        //        #endregion
        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //    }
      
        //}
        #endregion
        public void StartDieInspect(List<HObject> globalImgs,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            //有没有开启检测
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                CryLackOfThresInspectedInfo InspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject emptyRegion;
                HObject thresRegion;
                HObject tranRegion;
                HObject tranRegion1;
                HObject tranRegion2;
                HObject ContourXLD;
                HObject SelectContourXLD;
                HObject FitCirCleContourXLD;
                HObject FirstSelectRegion;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out thresRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out tranRegion1);
                HOperatorSet.GenEmptyObj(out tranRegion2);
                HOperatorSet.GenEmptyObj(out ContourXLD);
                HOperatorSet.GenEmptyObj(out SelectContourXLD);
                HOperatorSet.GenEmptyObj(out FitCirCleContourXLD);
                HOperatorSet.GenEmptyObj(out FirstSelectRegion);

                HTuple isEqual = new HTuple(), mean = new HTuple(), devia = new HTuple(), num = new HTuple(), areas = new HTuple(), maxArea = new HTuple();
                HTuple fitRow = new HTuple(), fitCol = new HTuple(), fitRa = new HTuple(), fitPhi = new HTuple(), fitStartPhi = new HTuple(), fitEndPhi = new HTuple(), fitPointOrder = new HTuple();
                HTuple fitCircleRa = new HTuple(), fitCircleRb = new HTuple(), fitCirclePhi = new HTuple();
                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;
                string ErrorLocal = commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                List<HObject> inspectImg;
                #endregion

                for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
                {
                    try
                    {
                        if (useTranImg)
                        {
                            inspectImg = cryInspectMes[CryIndex].TranCryImages;
                        }
                        else
                        {
                            inspectImg = cryInspectMes[CryIndex].CryImages[inspectItemIndex].CryImages;
                        }
                        InspectedInfo = new CryLackOfThresInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                        

                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                        DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
                        thresRegion.Dispose();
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
                                if (!GetCompareRegion(tranRegion, out thresRegion, out mes, CryIndex, commonDatas, defectMethInfo, runMode))
                                {
                                    cryInspectMes[CryIndex].AddNGMes(commonDatas,
                                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                    CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_获取差异区域失败" + mes,
                                    999,
                                    regionParam.RegionColor.ToArgb(),
                                    commonDatas.CurrentResultDataType);
                                }

                            }
                            else
                            {
                                Thresholding(inspectImg, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out thresRegion);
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
                                if (!GetCompareRegion(region, out thresRegion, out mes, CryIndex, commonDatas, defectMethInfo, runMode))
                                {
                                    cryInspectMes[CryIndex].AddNGMes(commonDatas,
                                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                    CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_获取差异区域失败" + mes,
                                    999,
                                    regionParam.RegionColor.ToArgb(),
                                    commonDatas.CurrentResultDataType);
                                }
                            }
                            else
                            {
                                Thresholding(inspectImg, region, defectInfo_Thres, runMode, regionParam.RegionName, out thresRegion);
                            }
                        }


                        if (runMode == RunMode.单颗模式)
                        {
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(thresRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                defectInfo_Thres.AddDefectRegion(thresRegion);
                                defectMethInfo.defectInfos.Add(defectInfo_Thres);
                            }
                            else
                            {
                                defectMethInfo.defectInfos.Add(defectInfo_Thres);
                            }
                        }

                        tranRegion.Dispose();
                        HOperatorSet.Connection(thresRegion, out tranRegion);


                        if (inspectParam.UnionDefect)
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



                        thresRegion.Dispose();
                        HOperatorSet.SelectShape(tranRegion, out thresRegion,
                              (new HTuple("area")).TupleConcat("anisometry").TupleConcat("outer_radius"), "and",
                              (new HTuple(inspectParam.FilterSizeMin)).TupleConcat(inspectParam.AnisometryMin).TupleConcat(inspectParam.First_OuterRadiusMin),
                              (new HTuple(inspectParam.FilterSizeMax)).TupleConcat(inspectParam.AnisometryMax).TupleConcat(inspectParam.First_OuterRadiusMax));

                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("筛选提取区域", thresRegion.Clone()));
                        }
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(thresRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            FirstSelectRegion.Dispose();
                            //进行磊缺第一步的预判断
                            HOperatorSet.SelectShape(thresRegion, out FirstSelectRegion,
                                (new HTuple("bulkiness")).TupleConcat("compactness").TupleConcat("area"), "and",
                                (new HTuple(inspectParam.First_BulkinessMin)).TupleConcat(inspectParam.First_CompactnessMin).TupleConcat(inspectParam.First_AreaMin),
                                (new HTuple(inspectParam.First_BulkinessMax)).TupleConcat(inspectParam.First_CompactnessMax).TupleConcat(inspectParam.First_AreaMax));
                            //判断有无磊缺选出
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(FirstSelectRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                num.Dispose();
                                HOperatorSet.CountObj(FirstSelectRegion, out num);
                                InspectedInfo.LackOfNum += num;
                                areas.Dispose();
                                HOperatorSet.RegionFeatures(FirstSelectRegion, "area", out areas);
                                maxArea.Dispose();
                                HOperatorSet.TupleMax(areas, out maxArea);
                                InspectedInfo.LackOfArea = maxArea;

                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("初判磊缺区域", FirstSelectRegion.Clone()));
                                }
                                if (runMode != RunMode.自动模式)
                                {
                                    HObject tran;
                                    HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, FirstSelectRegion, out tran);
                                    cryInspectMes[CryIndex].CryDefectArea.Dispose();
                                    cryInspectMes[CryIndex].CryDefectArea = tran;
                                  
                                }
                            }
                            tranRegion.Dispose();
                            HOperatorSet.Difference(thresRegion, FirstSelectRegion, out tranRegion);
                            thresRegion.Dispose();
                            HOperatorSet.Skeleton(tranRegion, out thresRegion);
                            ContourXLD.Dispose();
                            HOperatorSet.GenContoursSkeletonXld(thresRegion, out ContourXLD, inspectParam.SkeletonLength, "filter");
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("_骨骼线区域", ContourXLD.Clone()));
                            }
                            tranRegion.Dispose();
                            HOperatorSet.UnionAdjacentContoursXld(ContourXLD, out tranRegion, inspectParam.UnionMaxDistAbs, inspectParam.UnionMaxDistRel, "attr_keep");
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("_联合线区域", ContourXLD.Clone()));
                            }
                            ContourXLD.Dispose();
                            HOperatorSet.SelectShapeXld(tranRegion, out ContourXLD, (new HTuple("contlength")).TupleConcat("convexity").TupleConcat("circularity"), "and",
                                (new HTuple(inspectParam.FilterLineLengthMin)).TupleConcat(inspectParam.FilterLineConvexityMin).TupleConcat(inspectParam.FilterLineCircularityMin),
                                (new HTuple(inspectParam.FilterLineLengthMax)).TupleConcat(inspectParam.FilterLineConvexityMax).TupleConcat(inspectParam.FilterLineCircularityMax));
                            num.Dispose();
                            HOperatorSet.CountObj(ContourXLD, out num);
                            if (num > 0)
                            {
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("_线筛选区域", ContourXLD.Clone()));
                                }
                                for (int i = 0; i < num; i++)
                                {
                                    SelectContourXLD.Dispose();
                                    HOperatorSet.SelectObj(ContourXLD, out SelectContourXLD, i + 1);

                                    fitRow.Dispose(); fitCol.Dispose(); fitRa.Dispose(); fitStartPhi.Dispose(); fitEndPhi.Dispose(); fitPointOrder.Dispose();
                                    HOperatorSet.FitCircleContourXld(SelectContourXLD, "algebraic", -1, 0, 0, 3, 2, out fitRow, out fitCol, out fitRa, out fitStartPhi, out fitEndPhi, out fitPointOrder);
                                    FitCirCleContourXLD.Dispose();
                                    HOperatorSet.GenCircleContourXld(out FitCirCleContourXLD, fitRow, fitCol, fitRa, 0, 6.28318, "positive", 1);
                                    fitCircleRa.Dispose(); fitCircleRb.Dispose(); fitCirclePhi.Dispose();
                                    HOperatorSet.EllipticAxisXld(FitCirCleContourXLD, out fitCircleRa, out fitCircleRb, out fitCirclePhi);

                                    if (inspectParam.CrySizeMin < fitCircleRa && fitCircleRa < inspectParam.CrySizeMax)
                                    {
                                        InspectedInfo.LackOfNum++;
                                        if (runMode != RunMode.自动模式)
                                        {
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                defectMethInfo.defectInfos.Add(new DefectInfo("_拟合圆" + i + "区域", FitCirCleContourXLD.Clone()));
                                            }
                                            HObject reg1 = new HObject();
                                            reg1.GenEmptyObj();
                                            HObject regPloy = new HObject();
                                            regPloy.GenEmptyObj();
                                            HTuple row, col, len, phi;
                                            HOperatorSet.GenPolygonsXld(FitCirCleContourXLD, out regPloy, "ramer", 2);
                                            HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
                                            HOperatorSet.GenRegionPolygon(out reg1, row, col);

                                            HObject tran;
                                            HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, reg1, out tran);
                                            cryInspectMes[CryIndex].CryDefectArea.Dispose();
                                            cryInspectMes[CryIndex].CryDefectArea = tran;

                                          
                                        }
                                        if (fitRa > InspectedInfo.LackOfArea)
                                        {
                                            InspectedInfo.LackOfArea = fitRa;
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            InspectedInfo.LackOfNum = 0;
                            InspectedInfo.LackOfArea = 0;
                        }

                        cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
                        if (runMode == RunMode.单颗模式)
                        {
                            string dieTypeName = commonDatas.CurrentInspectDieTypeName;
                            string dieName = commonDatas.CurrentInspectDieName;
                            DefectDieTypeInfo dieType = cryInspectMes[CryIndex].defectDieTypeInfos.Find(s => s.Name.Equals(dieTypeName));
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
                        JudgeAnalyzeCol(ErrorLocal, regionParam, cryInspectMes[CryIndex], commonDatas, InspectedInfo, out bool isMethError);


                        #region 瑕疵判断

                    //    #region 判断状态
                    //    //判断面积
                    //    if ((judgeParam.JudgeMode & 0x01) != 0)
                    //    {
                    //        if (judgeParam.JudgeDefectArea)
                    //        {
                    //            if (InspectedInfo.LackOfArea < judgeParam.CrystalLackOfAreaMax && InspectedInfo.LackOfArea > judgeParam.CrystalLackOfAreaMin)
                    //            {
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.磊缺面积在设定范围内.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);
                    //                goto JudegeStatusEnd;
                    //            }
                    //        }
                    //        else
                    //        {
                    //            if (InspectedInfo.LackOfArea > judgeParam.CrystalLackOfAreaMax)
                    //            {
                    //                //判为NG
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.磊缺面积过大.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);

                    //            }
                    //            else if (InspectedInfo.LackOfArea < judgeParam.CrystalLackOfAreaMin)
                    //            {
                    //                //判为NG
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.磊缺面积过小.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);
                    //            }
                    //        }


                    //    }

                    //    if ((judgeParam.JudgeMode & 0x02) != 0)
                    //    {
                    //        if (judgeParam.JudgeDefectArea)
                    //        {
                    //            if (InspectedInfo.LackOfNum < judgeParam.CrystalLackOfNumMax && InspectedInfo.LackOfNum > judgeParam.CrystalLackOfNumMin)
                    //            {
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.磊缺数量在设定范围内.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);
                    //                goto JudegeStatusEnd;
                    //            }
                    //        }
                    //        else
                    //        {
                    //            if (InspectedInfo.LackOfNum > judgeParam.CrystalLackOfNumMax)
                    //            {
                    //                //判为NG
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.磊缺数量过多.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);

                    //            }
                    //            else if (InspectedInfo.LackOfNum < judgeParam.CrystalLackOfNumMin)
                    //            {
                    //                //判为NG
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.磊缺数量过少.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);
                    //            }
                    //        }

                    //    }
                    //#endregion
                    //JudegeStatusEnd:;
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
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
                thresRegion.Dispose();
                tranRegion.Dispose();
                ContourXLD.Dispose();
                SelectContourXLD.Dispose();
                FitCirCleContourXLD.Dispose();
                FirstSelectRegion.Dispose();


                isEqual.Dispose();
                mean.Dispose();
                devia.Dispose();
                num.Dispose();
                areas.Dispose();
                maxArea.Dispose();
                fitRow.Dispose();
                fitCol.Dispose();
                fitRa.Dispose();
                fitPhi.Dispose();
                fitStartPhi.Dispose();
                fitEndPhi.Dispose();
                fitPointOrder.Dispose();
                fitCircleRa.Dispose();
                fitCircleRb.Dispose();
                fitCirclePhi.Dispose();
                #endregion
                inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
            }
        }


        #region compare接口
        public bool GetCompareRegion(HObject area, out HObject compareRegion, out string mes, int cryIndex, CommonDatas commonDatas, DefectMethInfo methInfo, RunMode runMode)
        {

            HOperatorSet.GenEmptyObj(out compareRegion);
            string curinspect = commonDatas.CurrentInspectItemName;

            mes = "";
            try
            {
                InspectItemCommonData itemCommon = commonDatas.cryCommonDatas[cryIndex].inspectItemCommonDatas.Find(s => s.InspectItemName.Equals(curinspect));
                if (itemCommon != null)
                {

                    VaritionItemResult result = itemCommon.varitionItemResults.Find(s => s.Name == inspectParam.UseVaritionItemName);
                    if (result != null)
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
        public BindingList<AnalyzeItem> GetUnionAnalyzeItem()
        {
            return judgeParam.unionAnalyzeItems;
        }

        public BindingList<AnalyzeItem> GetAnalyzeItem()
        {
            return judgeParam.AnalyzeItems;
        }

        public void JudgeAnalyzeCol(string errorLocal, RegionParam regionParam, CryInspectMes cryInspectMes, CommonDatas commonDatas, CryInspectedInfo cryInspectedInfo, out bool isMethError)
        {
            isMethError = false;
            if (cryInspectedInfo is CryLackOfThresInspectedInfo)
            {
                CryLackOfThresInspectedInfo info = cryInspectedInfo as CryLackOfThresInspectedInfo;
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
                            isMethError = true;
                            break;
                        }
                    }
                }
                bool isUnionOK = false;
                if (judgeParam.unionAnalyzeItems.Where(s => s.Enable).Count() == 0)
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
                    isMethError = true;
                }
            }
        }
        double GetJudgeValue(int methTypeIndex, CryLackOfThresInspectedInfo cryInspectedInfo)
        {
            switch ((MethCrystalLackOfAnalyzeType)methTypeIndex)
            {
                case MethCrystalLackOfAnalyzeType.磊缺大小:
                    {
                        return cryInspectedInfo.LackOfArea;
                    }
                case MethCrystalLackOfAnalyzeType.磊缺数目:
                    {
                        return cryInspectedInfo.LackOfNum;
                    }
                default:
                    return 0;
            }
        }

        void ChangeOldJudgeParamToNew()
        {
            foreach (var item in judgeParam.AnalyzeItems)
            {
                if (item.AnalyzeName == MethCrystalLackOfAnalyzeType.磊缺大小.ToString())
                {
                    item.JudgeMin = judgeParam.CrystalLackOfAreaMin;
                    item.JudgeMax = judgeParam.CrystalLackOfAreaMax;
                    if ((judgeParam.JudgeMode & 0x01) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethCrystalLackOfAnalyzeType.磊缺数目.ToString())
                {
                    item.JudgeMin = judgeParam.CrystalLackOfNumMin;
                    item.JudgeMax = judgeParam.CrystalLackOfNumMax;
                    if ((judgeParam.JudgeMode & 0x02) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
            }
        }

    }
    public class CryStalLackOfThresBaseParam : BaseParam
    {

    }
    public class CryStalLackOfThresInspectParam : InspectParam
    {

        public bool ZoomRegion { get; set; } = false;

        public int ZoomSize { get; set; } = -1;
        public bool UseCompareReust { get; set; } = false;

        public bool UnionDefect { get; set; } = false;

        public int UnionArea { get; set; } = 1;

        public string UseVaritionItemName { get; set; } = "Null";




        public double thresValueDiff = 1;
        
        public double FilterSizeMin = 10;
        public double FilterSizeMax = 9999999;

        public double AnisometryMin = 1;
        public double AnisometryMax = 3;


        public double First_BulkinessMin = 2;
        public double First_BulkinessMax = 10;

        public double First_AreaMin = 100;
        public double First_AreaMax = 9999999;

        public double First_CompactnessMin = 0;
        public double First_CompactnessMax = 10;

        public double First_OuterRadiusMin = 20;
        public double First_OuterRadiusMax = 50;


        public double SkeletonLength = 1;
        public double UnionMaxDistAbs = 10;
        public double UnionMaxDistRel = 1;

        
        public double FilterLineLengthMin = 7;
        public double FilterLineLengthMax = 9999999;
        public double FilterLineConvexityMin = 0.3;
        public double FilterLineConvexityMax = 1;
        public double FilterLineCircularityMin = 0.3;
        public double FilterLineCircularityMax = 1;


        public double CrySizeMin = 5;
        public double CrySizeMax = 20;

     

    }
    public class CryStalLackOfThresJudgeParam : JudgeParam
    {
        public int JudgeMode;

        public double CrystalLackOfAreaMax = 18;

        public double CrystalLackOfAreaMin = 5;

        public double CrystalLackOfNumMax = 1;

        public double CrystalLackOfNumMin = 0;

        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();

    }

    public class CryLackOfThresInspectedInfo : CryInspectedInfo
    {
        public CryLackOfThresInspectedInfo(string dieTypeName,string dieName, string regionName, string methName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methName, inspectMethType,color)
        {
           
        }

        /// <summary>
        /// 磊缺数量，(各个区域)
        /// </summary>
        [System.ComponentModel.DisplayName("磊缺数量")]
        public int LackOfNum { get; set; } = 0;
        /// <summary>
        /// 暗磊缺面积，(各个区域)
        /// </summary>
        [System.ComponentModel.DisplayName("磊缺面积")]
        public double LackOfArea { get; set; } = 0;
    }

    public enum MethCrystalLackOfAnalyzeType
    {
        磊缺大小,
        磊缺数目
    }
}
