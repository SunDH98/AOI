using HalconDotNet;
using InspectionSystem.MatchMeths;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace InspectionSystem.InspectMeths
{
    public class Meth_CircleRing : Re_Threshold, ICOTInspectMeth
    {
        #region 接口变量
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_CircleRing)
            {
                Meth_CircleRing Meth = meth as Meth_CircleRing;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_CircleRing)
            {
                Meth_CircleRing Meth = meth as Meth_CircleRing;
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
                switch ((CircleRingAnalyzeType)judgeParam.AnalyzeType)
                {
                    case CircleRingAnalyzeType.环大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.CircleRingSizeMin, judgeParam.CircleRingSizeMax);
                        break;
                    case CircleRingAnalyzeType.环断开数:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.LineBreakPointNumMin, judgeParam.LineBreakPointNumMax);
                        break;
                    case CircleRingAnalyzeType.环长度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.LineLengthMin, judgeParam.LineLengthMax);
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


        public override bool InitParam()
        {
            try
            {

                if (!base.InitParam())
                {
                    initStatus = InitStatus.方法检测参数文件不存在;
                    return false;
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(CircleRingInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CircleRingBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CircleRingJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as CircleRingInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as CircleRingJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as CircleRingBaseParam;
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
        public void DisposeData()
        {
            return;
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
                    if (inspectParam is CircleRingInspectParam)
                    {
                        this.inspectParam = inspectParam as CircleRingInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is CircleRingJudgeParam)
                    {
                        this.judgeParam = judgeParam as CircleRingJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is CircleRingBaseParam)
                    {
                        this.baseParam = baseParam as CircleRingBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(CircleRingInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CircleRingJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CircleRingBaseParam));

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
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.环检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.环检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.环检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ThresParamFilePath = newRegionPath + "\\" + InspectMethType.环检测 + "_" + baseParam.MethName + "\\" + "ThresholdParam.xml";
                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + InspectMethType.环检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);

                return false;
            }
        }
        #endregion
        #region 构造函数
        public Meth_CircleRing(string regionDir, string methName) : base(regionDir, methName, InspectMethType.环检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.环检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.环检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.环检测 + "_" + methName + "\\" + "BaseParam.xml";
               
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.环检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.环检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.环检测.ToString() + "_" + methName + "初始化失败");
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
        public CircleRingBaseParam baseParam = new CircleRingBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public CircleRingInspectParam inspectParam = new CircleRingInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public CircleRingJudgeParam judgeParam = new CircleRingJudgeParam();

      
        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;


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
        //        CircleRingCryInspectedInfo cryInspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject emptyRegion;
        //        HObject tranRegion;
        //        HObject finalThresRegion;
        //        HObject filterRegion;
        //        HObject maxRegion;
        //        HObject circleRegion;
        //        HObject countourXLD;
        //        HObject filterCountourXLD;
        //        HObject oriRegion;
        //        HObject overlapRegion;

        //        HOperatorSet.GenEmptyRegion(out emptyRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out finalThresRegion);
        //        HOperatorSet.GenEmptyObj(out filterRegion);
        //        HOperatorSet.GenEmptyObj(out maxRegion);
        //        HOperatorSet.GenEmptyObj(out circleRegion);
        //        HOperatorSet.GenEmptyObj(out countourXLD);
        //        HOperatorSet.GenEmptyObj(out filterCountourXLD);
        //        HOperatorSet.GenEmptyObj(out oriRegion);
        //        HOperatorSet.GenEmptyObj(out overlapRegion);

        //        HTuple isEqual = new HTuple();
        //        HTuple Row = new HTuple(), Col = new HTuple(), Radius = new HTuple();
        //        HTuple num = new HTuple(), isClosed = new HTuple(), hv_SkeletonContLength = new HTuple(), hv_SkeletonContLengthSum = new HTuple();
        //        double LineRation;
        //        double breakNum;
        //        #endregion

        //        for (int i = 0; i < cryInspectMes.Count; i++)
        //        {
        //            try
        //            {
        //                cryInspectedInfo = new CircleRingCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName,regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

        //                //检测区域是否放大；
        //                if (inspectParam.dilaArea!=0)
        //                {
        //                    tranRegion.Dispose();
        //                    HOperatorSet.DilationRectangle1(cryInspectMes[i].AffineRegion, out tranRegion, inspectParam.dilaArea * 2 + 1, inspectParam.dilaArea * 2 + 1);
        //                }
        //                else
        //                {
        //                    tranRegion.Dispose();
        //                    tranRegion = cryInspectMes[i].AffineRegion.Clone();
        //                }
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", tranRegion.Clone()));
        //                }
        //                DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
        //                finalThresRegion.Dispose();
        //                //Thresholding(imgs, cryInspectMes[i].InspectRegionImg, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
        //                Thresholding(imgs, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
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
        //                if (isEqual.Length == 0 || isEqual == 1)
        //                {
        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                    CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_没有检测区域",
        //                    baseParam.MethNGBin,
        //                    regionParam.RegionColor.ToArgb(),
        //                    commonDatas.CurrentResultDataType));
        //                }
        //                else
        //                {
        //                    tranRegion.Dispose();
        //                    HOperatorSet.Connection(finalThresRegion, out tranRegion);
        //                    filterRegion.Dispose(); 
        //                    HOperatorSet.SelectShape(tranRegion, out filterRegion, (new HTuple("row")).TupleConcat("column"), "and",
        //                    (new HTuple(cryInspectMes[i].MatchRow - inspectParam.CircleRingLocaDiff)).TupleConcat(cryInspectMes[i].MatchColumn - inspectParam.CircleRingLocaDiff),
        //                    (new HTuple(cryInspectMes[i].MatchRow + inspectParam.CircleRingLocaDiff)).TupleConcat(cryInspectMes[i].MatchColumn + inspectParam.CircleRingLocaDiff));
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("环区域", filterRegion.Clone()));
        //                    }
        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(filterRegion, emptyRegion, out isEqual);
        //                    if (isEqual.Length == 0 || isEqual == 1)
        //                    {
        //                        cryInspectedInfo.CircleRadius = -1;//代表不存在环
        //                        breakNum = 0;
        //                        LineRation = 0;
        //                    }
        //                    else
        //                    {
        //                        oriRegion.Dispose();
        //                        HOperatorSet.Union1(filterRegion, out oriRegion);
        //                        filterRegion.Dispose();
        //                        HOperatorSet.ShapeTrans(oriRegion, out filterRegion, "convex");
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("覆盖范围", filterRegion.Clone()));
        //                        }
        //                        maxRegion.Dispose();
        //                        HOperatorSet.ErosionRectangle1(filterRegion, out maxRegion, 5, 5);
        //                        overlapRegion.Dispose();
        //                        HOperatorSet.Difference(filterRegion, maxRegion, out overlapRegion);
        //                        filterRegion.Dispose();
        //                        HOperatorSet.Intersection(oriRegion, overlapRegion, out filterRegion);
        //                        Row.Dispose();Col.Dispose();Radius.Dispose();
        //                        HOperatorSet.SmallestCircle(filterRegion, out Row, out Col, out Radius);
        //                        cryInspectedInfo.CircleRadius = Radius.D;
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("最佳环区", filterRegion.Clone()));
        //                        }
        //                        circleRegion.Dispose();
        //                        HOperatorSet.Skeleton(filterRegion, out circleRegion);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("结构细线", circleRegion.Clone()));
        //                        }
        //                        countourXLD.Dispose();
        //                        HOperatorSet.GenContoursSkeletonXld(circleRegion, out countourXLD, 1, "filter");
        //                        filterCountourXLD.Dispose();
        //                        HOperatorSet.SelectShapeXld(countourXLD, out filterCountourXLD, "contlength", "and", 5, 9999999999);
        //                        countourXLD.Dispose();
        //                        HOperatorSet.UnionAdjacentContoursXld(filterCountourXLD, out countourXLD, 1, 1, "attr_keep");
        //                        num.Dispose();
        //                        HOperatorSet.CountObj(countourXLD, out num);
        //                        breakNum = num.I;

        //                        double regionNum;
        //                        //使用了区域分割之后区域的大小会改变
        //                        if (regionParam.IsUseClipRegion)
        //                        {
        //                            regionNum = regionParam.clipRegionShapeParams[i].RegionNum;
        //                        }
        //                        else
        //                        {
        //                            regionNum = regionParam.RegionNum;

        //                        }
        //                        if (inspectParam.ClosedContour)
        //                        {
        //                            isClosed.Dispose();
        //                            HOperatorSet.TestClosedXld(countourXLD, out isClosed);
        //                            for (int a = 0; a < isClosed.Length; a++)
        //                            {
        //                                if (a > regionNum)
        //                                {
        //                                    break;
        //                                }
        //                                if (isClosed[a] == 0)
        //                                {
        //                                    breakNum++;
        //                                }
        //                            }
        //                        }
        //                        breakNum = breakNum - regionNum;

        //                        if (num.I > 0)
        //                        {
        //                            hv_SkeletonContLength.Dispose();
        //                            HOperatorSet.LengthXld(countourXLD, out hv_SkeletonContLength);
        //                            hv_SkeletonContLengthSum.Dispose();
        //                            HOperatorSet.TupleSum(hv_SkeletonContLength, out hv_SkeletonContLengthSum);
        //                            //可能有两个
        //                            if (regionParam.IsUseClipRegion)
        //                            {
        //                                LineRation = hv_SkeletonContLengthSum.D / regionParam.clipRegionShapeParams[i].RegionSkeletonLength;
        //                            }
        //                            else
        //                            {
        //                                LineRation = hv_SkeletonContLengthSum.D / regionParam.RegionSkeletonLength;
        //                            }

        //                            LineRation = LineRation * 100;
        //                        }
        //                        else
        //                        {
        //                            breakNum = 0;
        //                            LineRation = 0;
        //                        }

        //                    }
        //                    //检测添加信息
        //                    cryInspectedInfo.BreakLineNum = breakNum;
        //                    cryInspectedInfo.BreakLineLengthRation = LineRation;

        //                    #region 判断
        //                    if ((judgeParam.JudgeMode & 0x01) != 0)
        //                    {
        //                        if (cryInspectedInfo.CircleRadius == -1)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.环不存在.ToString() + ":" + baseParam.MethName + "_没有检测区域",
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));

        //                            goto JudegeStatusEnd;
        //                        }
        //                        if (judgeParam.JudgeDefectArea)
        //                        {
        //                            if (cryInspectedInfo.CircleRadius < judgeParam.CircleRingSizeMax && cryInspectedInfo.CircleRadius > judgeParam.CircleRingSizeMin)
        //                            {
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.环半径在设定范围内.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                goto JudegeStatusEnd;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (cryInspectedInfo.CircleRadius > judgeParam.CircleRingSizeMax)
        //                            {
        //                                //判为NG
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.环半径过大.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                goto JudegeStatusEnd;

        //                            }
        //                            if (cryInspectedInfo.CircleRadius < judgeParam.CircleRingSizeMin)
        //                            {
        //                                //判为NG
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.环半径过小.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                goto JudegeStatusEnd;
        //                            }
        //                        }
                            
        //                    }
        //                    //长度判断
        //                    if ((judgeParam.JudgeMode & 0x02) != 0)
        //                    {
        //                        if (judgeParam.JudgeDefectArea)
        //                        {
        //                            if (cryInspectedInfo.BreakLineLengthRation < judgeParam.LineLengthMax && cryInspectedInfo.BreakLineLengthRation > judgeParam.LineLengthMin)
        //                            {
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.环长度在设定范围内.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                goto JudegeStatusEnd;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (cryInspectedInfo.BreakLineLengthRation > judgeParam.LineLengthMax)
        //                            {
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.环长度过大.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                if (runMode != RunMode.自动模式)
        //                                {
        //                                    HOperatorSet.Union2(inspectResult.AllInspectRegion, circleRegion, out inspectResult.AllInspectRegion);
        //                                }


        //                                //判为NG
        //                            }
        //                            else if (cryInspectedInfo.BreakLineLengthRation < judgeParam.LineLengthMin)
        //                            {
        //                                //判为NG
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.环长度过小.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                if (runMode != RunMode.自动模式)
        //                                {
        //                                    HOperatorSet.Union2(inspectResult.AllInspectRegion, circleRegion, out inspectResult.AllInspectRegion);
        //                                }
        //                            }
        //                        }
                             
        //                    }
        //                    //断开数判断
        //                    if ((judgeParam.JudgeMode & 0x04) != 0)
        //                    {
        //                        if (judgeParam.JudgeDefectArea)
        //                        {
        //                            if (cryInspectedInfo.BreakLineNum < judgeParam.LineBreakPointNumMax && cryInspectedInfo.BreakLineNum > judgeParam.LineBreakPointNumMin)
        //                            {
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.环断开数目在设定范围内.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                goto JudegeStatusEnd;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (cryInspectedInfo.BreakLineNum > judgeParam.LineBreakPointNumMax)
        //                            {
        //                                //判为NG
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.环断开数目过多.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                if (runMode != RunMode.自动模式)
        //                                {
        //                                    HOperatorSet.Union2(inspectResult.AllInspectRegion, circleRegion, out inspectResult.AllInspectRegion);
        //                                }


        //                            }
        //                            else if (cryInspectedInfo.BreakLineNum < judgeParam.LineBreakPointNumMin)
        //                            {
        //                                //判为NG
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.环断开数目过少.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                if (runMode != RunMode.自动模式)
        //                                {
        //                                    HOperatorSet.Union2(inspectResult.AllInspectRegion, circleRegion, out inspectResult.AllInspectRegion);
        //                                }

        //                            }
        //                        }

                              
        //                    }
        //                JudegeStatusEnd:;
        //                    cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
        //                    #endregion
        //                }

        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    DefectRegion defectRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                    if (defectRegion != null)
        //                    {
        //                        defectRegion.methInspectInfos.Add(defectMethInfo);
        //                    }
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + "gain值运行异常_" + ex.ToString(),
        //                "999",
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType));

        //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                Log.Exception(ex);

        //            }
        //        }


        //        #region 变量释放
        //        emptyRegion.Dispose();
        //        tranRegion.Dispose();
        //        finalThresRegion.Dispose();
        //        filterRegion.Dispose();
        //        maxRegion.Dispose();
        //        circleRegion.Dispose();
        //        countourXLD.Dispose();
        //        filterCountourXLD.Dispose();
        //        oriRegion.Dispose();
        //        overlapRegion.Dispose();

        //        isEqual.Dispose();
        //        Row.Dispose();
        //        Col.Dispose();
        //        Radius.Dispose();
        //        num.Dispose();
        //        isClosed.Dispose();
        //        hv_SkeletonContLength.Dispose();
        //        hv_SkeletonContLengthSum.Dispose();
        //        #endregion
        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));

        //    }
          
        //}
        #endregion
        public void StartDieInspect(List<HObject> globalImgs,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                ///// <summary>
                ///// 检测参数
                ///// </summary>
                CircleRingCryInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject emptyRegion;
                HObject tranRegion;
                HObject finalThresRegion;
                HObject filterRegion;
                HObject maxRegion;
                HObject circleRegion;
                HObject countourXLD;
                HObject filterCountourXLD;
                HObject oriRegion;
                HObject overlapRegion;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out finalThresRegion);
                HOperatorSet.GenEmptyObj(out filterRegion);
                HOperatorSet.GenEmptyObj(out maxRegion);
                HOperatorSet.GenEmptyObj(out circleRegion);
                HOperatorSet.GenEmptyObj(out countourXLD);
                HOperatorSet.GenEmptyObj(out filterCountourXLD);
                HOperatorSet.GenEmptyObj(out oriRegion);
                HOperatorSet.GenEmptyObj(out overlapRegion);

                HTuple isEqual = new HTuple();
                HTuple Row = new HTuple(), Col = new HTuple(), Radius = new HTuple();
                HTuple num = new HTuple(), isClosed = new HTuple(), hv_SkeletonContLength = new HTuple(), hv_SkeletonContLengthSum = new HTuple();
                double LineRation;
                double breakNum;

                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;
                List<HObject> inspectImg;
                #endregion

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
                        cryInspectedInfo = new CircleRingCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
      
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                        //检测区域是否放大；
                        if (inspectParam.dilaArea != 0)
                        {
                            tranRegion.Dispose();
                            HOperatorSet.DilationRectangle1(region, out tranRegion, inspectParam.dilaArea * 2 + 1, inspectParam.dilaArea * 2 + 1);
                        }
                        else
                        {
                            tranRegion.Dispose();
                            tranRegion =region.Clone();
                        }
                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", tranRegion.Clone()));
                        }
                        DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
                        finalThresRegion.Dispose();
                     
                        Thresholding(inspectImg, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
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
                        if (isEqual.Length == 0 || isEqual == 1)
                        {
                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                            CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_没有检测区域",
                            baseParam.MethNGBin,
                            regionParam.RegionColor.ToArgb(),
                            commonDatas.CurrentResultDataType));
                        }
                        else
                        {
                            tranRegion.Dispose();
                            HOperatorSet.Connection(finalThresRegion, out tranRegion);
                            filterRegion.Dispose();
                            HOperatorSet.SelectShape(tranRegion, out filterRegion, (new HTuple("row")).TupleConcat("column"), "and",
                            (new HTuple(cryInspectMes[i].MatchRow - inspectParam.CircleRingLocaDiff)).TupleConcat(cryInspectMes[i].MatchColumn - inspectParam.CircleRingLocaDiff),
                            (new HTuple(cryInspectMes[i].MatchRow + inspectParam.CircleRingLocaDiff)).TupleConcat(cryInspectMes[i].MatchColumn + inspectParam.CircleRingLocaDiff));
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("环区域", filterRegion.Clone()));
                            }
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(filterRegion, emptyRegion, out isEqual);
                            if (isEqual.Length == 0 || isEqual == 1)
                            {
                                cryInspectedInfo.CircleRadius = -1;//代表不存在环
                                breakNum = 0;
                                LineRation = 0;
                            }
                            else
                            {
                                oriRegion.Dispose();
                                HOperatorSet.Union1(filterRegion, out oriRegion);
                                filterRegion.Dispose();
                                HOperatorSet.ShapeTrans(oriRegion, out filterRegion, "convex");
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("覆盖范围", filterRegion.Clone()));
                                }
                                maxRegion.Dispose();
                                HOperatorSet.ErosionRectangle1(filterRegion, out maxRegion, 5, 5);
                                overlapRegion.Dispose();
                                HOperatorSet.Difference(filterRegion, maxRegion, out overlapRegion);
                                filterRegion.Dispose();
                                HOperatorSet.Intersection(oriRegion, overlapRegion, out filterRegion);
                                Row.Dispose(); Col.Dispose(); Radius.Dispose();
                                HOperatorSet.SmallestCircle(filterRegion, out Row, out Col, out Radius);
                                cryInspectedInfo.CircleRadius = Radius.D;
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("最佳环区", filterRegion.Clone()));
                                }
                                circleRegion.Dispose();
                                HOperatorSet.Skeleton(filterRegion, out circleRegion);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("结构细线", circleRegion.Clone()));
                                }
                                countourXLD.Dispose();
                                HOperatorSet.GenContoursSkeletonXld(circleRegion, out countourXLD, 1, "filter");
                                filterCountourXLD.Dispose();
                                HOperatorSet.SelectShapeXld(countourXLD, out filterCountourXLD, "contlength", "and", 5, 9999999999);
                                countourXLD.Dispose();
                                HOperatorSet.UnionAdjacentContoursXld(filterCountourXLD, out countourXLD, 1, 1, "attr_keep");
                                num.Dispose();
                                HOperatorSet.CountObj(countourXLD, out num);
                                breakNum = num.I;

                                double regionNum;
                                //使用了区域分割之后区域的大小会改变
                                if (regionParam.IsUseClipRegion)
                                {
                                    regionNum = regionParam.clipRegionShapeParams[i].RegionNum;
                                }
                                else
                                {
                                    regionNum = regionParam.RegionNum;

                                }
                                if (inspectParam.ClosedContour)
                                {
                                    isClosed.Dispose();
                                    HOperatorSet.TestClosedXld(countourXLD, out isClosed);
                                    for (int a = 0; a < isClosed.Length; a++)
                                    {
                                        if (a > regionNum)
                                        {
                                            break;
                                        }
                                        if (isClosed[a] == 0)
                                        {
                                            breakNum++;
                                        }
                                    }
                                }
                                breakNum = breakNum - regionNum;

                                if (num.I > 0)
                                {
                                    hv_SkeletonContLength.Dispose();
                                    HOperatorSet.LengthXld(countourXLD, out hv_SkeletonContLength);
                                    hv_SkeletonContLengthSum.Dispose();
                                    HOperatorSet.TupleSum(hv_SkeletonContLength, out hv_SkeletonContLengthSum);
                                    //可能有两个
                                    if (regionParam.IsUseClipRegion)
                                    {
                                        LineRation = hv_SkeletonContLengthSum.D / regionParam.clipRegionShapeParams[i].RegionSkeletonLength;
                                    }
                                    else
                                    {
                                        LineRation = hv_SkeletonContLengthSum.D / regionParam.RegionSkeletonLength;
                                    }

                                    LineRation = LineRation * 100;
                                }
                                else
                                {
                                    breakNum = 0;
                                    LineRation = 0;
                                }

                            }
                            //检测添加信息
                            cryInspectedInfo.BreakLineNum = breakNum;
                            cryInspectedInfo.BreakLineLengthRation = LineRation;

                            #region 判断
                            if ((judgeParam.JudgeMode & 0x01) != 0)
                            {
                                if (cryInspectedInfo.CircleRadius == -1)
                                {
                                    //判为NG
                                    cryInspectMes[i].AddNGMes(commonDatas,
                                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                    CryNG.环不存在.ToString() + ":" + baseParam.MethName + "_没有检测区域",
                                    baseParam.MethNGBin,
                                    regionParam.RegionColor.ToArgb(),
                                    commonDatas.CurrentResultDataType);

                                    goto JudegeStatusEnd;
                                }
                                if (judgeParam.JudgeDefectArea)
                                {
                                    if (cryInspectedInfo.CircleRadius < judgeParam.CircleRingSizeMax && cryInspectedInfo.CircleRadius > judgeParam.CircleRingSizeMin)
                                    {
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        CryNG.环半径在设定范围内.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        goto JudegeStatusEnd;
                                    }
                                }
                                else
                                {
                                    if (cryInspectedInfo.CircleRadius > judgeParam.CircleRingSizeMax)
                                    {
                                        //判为NG
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        CryNG.环半径过大.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        goto JudegeStatusEnd;

                                    }
                                    if (cryInspectedInfo.CircleRadius < judgeParam.CircleRingSizeMin)
                                    {
                                        //判为NG
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        CryNG.环半径过小.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        goto JudegeStatusEnd;
                                    }
                                }

                            }
                            //长度判断
                            if ((judgeParam.JudgeMode & 0x02) != 0)
                            {
                                if (judgeParam.JudgeDefectArea)
                                {
                                    if (cryInspectedInfo.BreakLineLengthRation < judgeParam.LineLengthMax && cryInspectedInfo.BreakLineLengthRation > judgeParam.LineLengthMin)
                                    {
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        CryNG.环长度在设定范围内.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        goto JudegeStatusEnd;
                                    }
                                }
                                else
                                {
                                    if (cryInspectedInfo.BreakLineLengthRation > judgeParam.LineLengthMax)
                                    {
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        CryNG.环长度过大.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        if (runMode != RunMode.自动模式)
                                        {
                                            HObject tran;
                                            HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, circleRegion, out tran);
                                            cryInspectMes[i].CryDefectArea.Dispose();
                                            cryInspectMes[i].CryDefectArea = tran;

                                        }


                                        //判为NG
                                    }
                                    else if (cryInspectedInfo.BreakLineLengthRation < judgeParam.LineLengthMin)
                                    {
                                        //判为NG
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        CryNG.环长度过小.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        if (runMode != RunMode.自动模式)
                                        {
                                            HObject tran;
                                            HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, circleRegion, out tran);
                                            cryInspectMes[i].CryDefectArea.Dispose();
                                            cryInspectMes[i].CryDefectArea = tran;
                                        }
                                    }
                                }

                            }
                            //断开数判断
                            if ((judgeParam.JudgeMode & 0x04) != 0)
                            {
                                if (judgeParam.JudgeDefectArea)
                                {
                                    if (cryInspectedInfo.BreakLineNum < judgeParam.LineBreakPointNumMax && cryInspectedInfo.BreakLineNum > judgeParam.LineBreakPointNumMin)
                                    {
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        CryNG.环断开数目在设定范围内.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        goto JudegeStatusEnd;
                                    }
                                }
                                else
                                {
                                    if (cryInspectedInfo.BreakLineNum > judgeParam.LineBreakPointNumMax)
                                    {
                                        //判为NG
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        CryNG.环断开数目过多.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        if (runMode != RunMode.自动模式)
                                        {
                                            HObject tran;
                                            HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, circleRegion, out tran);
                                            cryInspectMes[i].CryDefectArea.Dispose();
                                            cryInspectMes[i].CryDefectArea = tran;
                                        }


                                    }
                                    else if (cryInspectedInfo.BreakLineNum < judgeParam.LineBreakPointNumMin)
                                    {
                                        //判为NG
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        CryNG.环断开数目过少.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        if (runMode != RunMode.自动模式)
                                        {
                                            HObject tran;
                                            HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, circleRegion, out tran);
                                            cryInspectMes[i].CryDefectArea.Dispose();
                                            cryInspectMes[i].CryDefectArea = tran;

                                         
                                        }

                                    }
                                }


                            }
                        JudegeStatusEnd:;
                            cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
                            #endregion
                        }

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
                    }
                    catch (Exception ex)
                    {
                        cryInspectMes[i].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + "gain值运行异常_" + ex.ToString(),
                        999,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);

                    }
                }


                #region 变量释放
                emptyRegion.Dispose();
                tranRegion.Dispose();
                finalThresRegion.Dispose();
                filterRegion.Dispose();
                maxRegion.Dispose();
                circleRegion.Dispose();
                countourXLD.Dispose();
                filterCountourXLD.Dispose();
                oriRegion.Dispose();
                overlapRegion.Dispose();

                isEqual.Dispose();
                Row.Dispose();
                Col.Dispose();
                Radius.Dispose();
                num.Dispose();
                isClosed.Dispose();
                hv_SkeletonContLength.Dispose();
                hv_SkeletonContLengthSum.Dispose();
                #endregion
                inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));

            }
        }
    }

    public class CircleRingBaseParam : BaseParam
    {

    }
    public class CircleRingInspectParam : InspectParam
    {
       

        /// <summary>
        /// 是否是闭环
        /// </summary>
        public bool ClosedContour { get; set; } = true;
        /// <summary>
        /// 检测扩大范围
        /// </summary>
        public int dilaArea { get; set; } = 0;
        /// <summary>
        /// 检测扩大范围
        /// </summary>
        public int CircleRingLocaDiff { get; set; } = 0;
        /// <summary>
        /// 瑕疵提取Min
        /// </summary>
        public int filterSizeMin { get; set; } = 0;
        /// <summary>
        /// 瑕疵提取Max
        /// </summary>
        public int filterSizeMax { get; set; } = 0;
    }

    public class CircleRingJudgeParam : JudgeParam
    {
        /// <summary>
        /// 判断开启
        /// </summary>
        public int JudgeMode { get; set; }


        /// <summary>
        /// 圆环最小
        /// </summary>
        public double CircleRingSizeMin { get; set; } = 9;

        /// <summary>
        /// 圆环最大
        /// </summary>
        public double CircleRingSizeMax { get; set; } = 30;
        /// <summary>
        /// 圆环最小长度
        /// </summary>
        public double LineLengthMin { get; set; } = 9;

        /// <summary>
        /// 圆环最大长度
        /// </summary>
        public double LineLengthMax { get; set; } = 30;
        /// <summary>
        /// 最少断开数目
        /// </summary>
        public double LineBreakPointNumMin { get; set; } = 0;

        /// <summary>
        /// 最多断开数目
        /// </summary>
        public double LineBreakPointNumMax { get; set; } = 1;
        

    }

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class CircleRingCryInspectedInfo : CryInspectedInfo
    {
        public CircleRingCryInspectedInfo(string dieTypeName,string dieName, string regionName, string methsName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methsName, inspectMethType,color)
        {

        }

        /// <summary>
        /// 圆环大小
        /// </summary>
        [System.ComponentModel.DisplayName("圆环大小")]
        public double CircleRadius { get; set; } = 0;

        /// <summary>
        /// 圆环圆度
        /// </summary>
        [System.ComponentModel.DisplayName("圆环圆度")]
        public double CircleCircularity { get; set; } = 0;

        /// <summary>
        /// 断开数目
        /// </summary>
        [System.ComponentModel.DisplayName("断开数目")]
        public double BreakLineNum { get; set; } = 0;
        /// <summary>
        /// 圆环长度
        /// </summary>
        [System.ComponentModel.DisplayName("圆环长度")]
        public double BreakLineLengthRation { get; set; } = 0;
     
    }
}
