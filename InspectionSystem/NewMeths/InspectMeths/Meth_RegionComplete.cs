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

    public class Meth_RegionComplete :Re_Threshold, ICOTInspectMeth,IUnionAnalyzeJudge
    {
        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_RegionComplete)
            {
                Meth_RegionComplete Meth = meth as Meth_RegionComplete;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_RegionComplete)
            {
                Meth_RegionComplete Meth = meth as Meth_RegionComplete;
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
                switch ((MethRegionCompleteAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethRegionCompleteAnalyzeType.区域数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.AreaNumMin, judgeParam.AreaNumMax);
                        break;
                    case MethRegionCompleteAnalyzeType.区域面积:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.AreaMin, judgeParam.AreaMax);
                        break;
                    case MethRegionCompleteAnalyzeType.区域面积比例:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.AreaRationMin, judgeParam.AreaRationMax);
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
        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.完整性检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.完整性检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.完整性检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ThresParamFilePath = newRegionPath + "\\" + InspectMethType.完整性检测 + "_" + baseParam.MethName + "\\" + "ThresholdParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法:" + InspectMethType.完整性检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);

                return false;
            }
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

        public BaseParam GetBaseParam()
        {
            return baseParam;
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(RegionCompleteInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(RegionCompleteBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(RegionCompleteJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as RegionCompleteInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as RegionCompleteJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as RegionCompleteBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethRegionCompleteAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethRegionCompleteAnalyzeType));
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
                    if (inspectParam is RegionCompleteInspectParam)
                    {
                        this.inspectParam = inspectParam as RegionCompleteInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is RegionCompleteJudgeParam)
                    {
                        this.judgeParam = judgeParam as RegionCompleteJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is RegionCompleteBaseParam)
                    {
                        this.baseParam = baseParam as RegionCompleteBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(RegionCompleteInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(RegionCompleteJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(RegionCompleteBaseParam));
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

      
      
        public void DisposeData()
        {
            return;
        }
        #endregion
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

        public InitStatus initStatus;

        public RegionCompleteBaseParam baseParam = new RegionCompleteBaseParam();
        public RegionCompleteInspectParam inspectParam = new RegionCompleteInspectParam();
        public RegionCompleteJudgeParam judgeParam = new RegionCompleteJudgeParam();

    


        public Meth_RegionComplete(string regionDir, string methName):base(regionDir,methName, InspectMethType.完整性检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.完整性检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.完整性检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.完整性检测 + "_" + methName + "\\" + "BaseParam.xml";
             
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.完整性检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.完整性检测;
                    baseParam.MethName = methName;
                }
            }
            catch(Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.完整性检测.ToString() + "_" + methName + "初始化失败");
                Log.Exception(ex);
            }

        }
        #region old
        //public bool StartColorInspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    Inspect(imgs, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
        //    return true;
        //}
        ///// <summary>
        ///// 运行
        ///// </summary>
        ///// <param name="img"></param>
        ///// <param name="regionParam"></param>
        ///// <param name="inspectResult"></param>
        ///// <param name="runMode"></param>
        //private void Inspect(List<HObject> imgs, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
         
        //    //有没有开启检测
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        DateTime dateTime1 = DateTime.Now;
        //        RegionCompleteInspectedInfo InspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject thresSingleRegion;
        //        HObject tranRegion;
        //        HObject selectRegion;
        //        HObject shapeTranRegion;
        //        HObject maxRegion;
        //        HObject emptyRegion;

        //        HOperatorSet.GenEmptyObj(out thresSingleRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out selectRegion);
        //        HOperatorSet.GenEmptyObj(out shapeTranRegion);
        //        HOperatorSet.GenEmptyObj(out maxRegion);
        //        HOperatorSet.GenEmptyRegion(out emptyRegion);


        //        HTuple isEqual = new HTuple();
        //        HTuple regionNum = new HTuple();

        //        HTuple maxArea = new HTuple();
        //        HTuple maxAreaRation = new HTuple();
        //        #endregion

        //        //根据单颗进行提取，并进行Gain值提取
        //        for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
        //        {
        //            try
        //            {
        //                //测试模式下不管OK  或者NG都要进行检测
        //                InspectedInfo = new RegionCompleteInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                InspectedInfo.RegionColor = regionParam.RegionColor;
                     
        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
        //                DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
        //                if (inspectParam.ZoomRegion && inspectParam.ZoomSize != 0)
        //                {
        //                    if (inspectParam.ZoomSize > 0)
        //                    {
        //                        tranRegion.Dispose();
        //                        HOperatorSet.DilationRectangle1(cryInspectMes[CryIndex].AffineRegion, out tranRegion, inspectParam.ZoomSize * 2 + 1, inspectParam.ZoomSize * 2 + 1);
        //                    }
        //                    else if (inspectParam.ZoomSize < 0)
        //                    {
        //                        int a = Math.Abs(inspectParam.ZoomSize);
        //                        tranRegion.Dispose();
        //                        HOperatorSet.ErosionRectangle1(cryInspectMes[CryIndex].AffineRegion, out tranRegion, a * 2 + 1, a * 2 + 1);
        //                    }
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", tranRegion.Clone()));
        //                    }
        //                    Thresholding(imgs, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out thresSingleRegion);
        //                }
        //                else
        //                {
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", cryInspectMes[CryIndex].AffineRegion.Clone()));
        //                    }
        //                    thresSingleRegion.Dispose();
        //                    //Thresholding(imgs, cryInspectMes[CryIndex].InspectRegionImg, cryInspectMes[CryIndex].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out thresSingleRegion);
        //                    Thresholding(imgs, cryInspectMes[CryIndex].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out thresSingleRegion);
        //                }

                      

        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(thresSingleRegion, emptyRegion, out isEqual);
        //                    if (isEqual.Length > 0 && isEqual != 1)
        //                    {
        //                        defectInfo_Thres.AddDefectRegion(thresSingleRegion);
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                    else
        //                    {
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                }
                       
        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(thresSingleRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    //判断是不是整圆，整圆则没有刮伤整个晶粒
        //                    tranRegion.Dispose();
        //                    HOperatorSet.FillUp(thresSingleRegion, out tranRegion);
        //                    thresSingleRegion.Dispose();
        //                    HOperatorSet.Connection(tranRegion, out thresSingleRegion);
        //                    //滤除小区域
        //                    selectRegion.Dispose();
        //                    HOperatorSet.SelectShape(thresSingleRegion, out selectRegion, "area", "and", inspectParam.FilterSizeMin, inspectParam.FilterSizeMax);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("滤除区域", thresSingleRegion.Clone()));
        //                    }
        //                    regionNum.Dispose();
        //                    HOperatorSet.CountObj(selectRegion, out regionNum);

        //                    //大于0等于刮伤了整个
        //                    if (regionNum > 0)
        //                    {
        //                        shapeTranRegion.Dispose();
        //                        HOperatorSet.ShapeTrans(selectRegion, out shapeTranRegion, "convex");
                              
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("形状转换区域", thresSingleRegion.Clone()));
        //                        }
                              
        //                        regionNum.Dispose();
        //                        HOperatorSet.CountObj(shapeTranRegion, out regionNum);
        //                        maxRegion.Dispose();
        //                        HOperatorSet.SelectShapeStd(shapeTranRegion, out maxRegion, "max_area", 70);
                              
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("面积最大区域", maxRegion.Clone()));
        //                        }
        //                        maxArea.Dispose();
        //                        HOperatorSet.RegionFeatures(maxRegion, "area", out maxArea);
        //                        maxAreaRation.Dispose();
        //                        maxAreaRation = (maxArea / regionParam.RegionStandArea) * 100;
        //                        InspectedInfo.RegionCompleteAreaNum = regionNum;
        //                        InspectedInfo.RegionCompleteMaxRegionArea = maxArea;
        //                        InspectedInfo.RegionCompleteMaxRegionRation = maxAreaRation;
        //                        cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
        //                    }
        //                    else
        //                    {
        //                        InspectedInfo.RegionCompleteAreaNum = 0;
        //                        InspectedInfo.RegionCompleteMaxRegionArea = 0;
        //                        InspectedInfo.RegionCompleteMaxRegionRation = 0;
        //                        cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
        //                    }
        //                }
        //                else
        //                {
        //                    InspectedInfo.RegionCompleteAreaNum = 0;
        //                    InspectedInfo.RegionCompleteMaxRegionArea = 0;
        //                    InspectedInfo.RegionCompleteMaxRegionRation = 0;
        //                    cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
        //                }
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                    if (defectRegion != null)
        //                    {
        //                        defectRegion.methInspectInfos.Add(defectMethInfo);
        //                    }
        //                }

        //                #region 瑕疵判断
        //                //数目判断
        //                if ((judgeParam.JudgeMode & 0x01) != 0)
        //                {
        //                    if (judgeParam.JudgeDefectArea)
        //                    {
        //                        if (InspectedInfo.RegionCompleteAreaNum < judgeParam.AreaNumMax && InspectedInfo.RegionCompleteAreaNum > judgeParam.AreaNumMin)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.完整性检测数目在设定范围内.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            break;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (InspectedInfo.RegionCompleteAreaNum >= judgeParam.AreaNumMax)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.完整性检测数目过多.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));

        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, maxRegion, out inspectResult.AllInspectRegion);
        //                            }


        //                            //判为NG
        //                        }
        //                        else if (InspectedInfo.RegionCompleteAreaNum < judgeParam.AreaNumMin)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.完整性检测数目过少.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, maxRegion, out inspectResult.AllInspectRegion);
        //                            }


        //                        }
        //                    }
                        
        //                }
        //                //面积大小
        //                if ((judgeParam.JudgeMode & 0x02) != 0)
        //                {
        //                    if (judgeParam.JudgeDefectArea)
        //                    {
        //                        if (InspectedInfo.RegionCompleteMaxRegionArea < judgeParam.AreaMax && InspectedInfo.RegionCompleteMaxRegionArea > judgeParam.AreaMin)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.完整性检测面积在设定范围内.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            break;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (InspectedInfo.RegionCompleteMaxRegionArea >= judgeParam.AreaMax)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.完整性检测面积过多.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, maxRegion, out inspectResult.AllInspectRegion);
        //                            }


        //                        }
        //                        else if (InspectedInfo.RegionCompleteMaxRegionArea < judgeParam.AreaMin)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.完整性检测面积过少.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, maxRegion, out inspectResult.AllInspectRegion);
        //                            }
        //                        }
        //                    }
        //                }
        //                //面积比例
        //                if ((judgeParam.JudgeMode & 0x04) != 0)
        //                {
        //                    if (judgeParam.JudgeDefectArea)
        //                    {
        //                        if (InspectedInfo.RegionCompleteMaxRegionArea < judgeParam.AreaMax && InspectedInfo.RegionCompleteMaxRegionArea > judgeParam.AreaMin)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.完整性检测面积比例在设定范围内.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            break;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (InspectedInfo.RegionCompleteMaxRegionRation >= judgeParam.AreaRationMax)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.完整性检测面积比例过多.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, maxRegion, out inspectResult.AllInspectRegion);
        //                            }


        //                        }
        //                        else if (InspectedInfo.RegionCompleteMaxRegionRation < judgeParam.AreaRationMin)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.完整性检测面积比例过少.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, maxRegion, out inspectResult.AllInspectRegion);
        //                            }

        //                        }
        //                    }
                        
        //                }

        //                #endregion

        //            }
        //            catch (Exception ex)
        //            {
        //                cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
        //                "999",
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType));
        //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                Log.Exception(ex);
        //            }
        //        }
        //        #region 变量释放
        //        thresSingleRegion.Dispose();
        //        tranRegion.Dispose();
        //        selectRegion.Dispose();
        //        shapeTranRegion.Dispose();
        //        maxRegion.Dispose();
        //        emptyRegion.Dispose();

        //        isEqual.Dispose();
        //        regionNum.Dispose();
        //        maxArea.Dispose();
        //        maxAreaRation.Dispose();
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
                RegionCompleteInspectedInfo InspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject thresSingleRegion;
                HObject tranRegion;
                HObject selectRegion;
                HObject shapeTranRegion;
                HObject maxRegion;
                HObject emptyRegion;

                HOperatorSet.GenEmptyObj(out thresSingleRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out selectRegion);
                HOperatorSet.GenEmptyObj(out shapeTranRegion);
                HOperatorSet.GenEmptyObj(out maxRegion);
                HOperatorSet.GenEmptyRegion(out emptyRegion);


                HTuple isEqual = new HTuple();
                HTuple regionNum = new HTuple();

                HTuple maxArea = new HTuple();
                HTuple maxAreaRation = new HTuple();
                #endregion
                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;
                string ErrorLocal = commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                List<HObject> inspectImg;
                //根据单颗进行提取，并进行Gain值提取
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
                        //测试模式下不管OK  或者NG都要进行检测
                        InspectedInfo = new RegionCompleteInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
          

                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                        DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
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
                            Thresholding(inspectImg, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out thresSingleRegion);
                        }
                        else
                        {
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", region.Clone()));
                            }
                            thresSingleRegion.Dispose();
                            
                            Thresholding(inspectImg, region, defectInfo_Thres, runMode, regionParam.RegionName, out thresSingleRegion);
                        }



                        if (runMode == RunMode.单颗模式)
                        {
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(thresSingleRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                defectInfo_Thres.AddDefectRegion(thresSingleRegion);
                                defectMethInfo.defectInfos.Add(defectInfo_Thres);
                            }
                            else
                            {
                                defectMethInfo.defectInfos.Add(defectInfo_Thres);
                            }
                        }

                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(thresSingleRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            //判断是不是整圆，整圆则没有刮伤整个晶粒
                            tranRegion.Dispose();
                            HOperatorSet.FillUp(thresSingleRegion, out tranRegion);
                            thresSingleRegion.Dispose();
                            HOperatorSet.Connection(tranRegion, out thresSingleRegion);
                            //滤除小区域
                            selectRegion.Dispose();
                            HOperatorSet.SelectShape(thresSingleRegion, out selectRegion, "area", "and", inspectParam.FilterSizeMin, inspectParam.FilterSizeMax);
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("滤除区域", thresSingleRegion.Clone()));
                            }
                            regionNum.Dispose();
                            HOperatorSet.CountObj(selectRegion, out regionNum);

                            //大于0等于刮伤了整个
                            if (regionNum > 0)
                            {
                                shapeTranRegion.Dispose();
                                HOperatorSet.ShapeTrans(selectRegion, out shapeTranRegion, "convex");

                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("形状转换区域", thresSingleRegion.Clone()));
                                }

                                regionNum.Dispose();
                                HOperatorSet.CountObj(shapeTranRegion, out regionNum);
                                maxRegion.Dispose();
                                HOperatorSet.SelectShapeStd(shapeTranRegion, out maxRegion, "max_area", 70);

                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("面积最大区域", maxRegion.Clone()));
                                }
                                maxArea.Dispose();
                                HOperatorSet.RegionFeatures(maxRegion, "area", out maxArea);
                                maxAreaRation.Dispose();
                                maxAreaRation = (maxArea / regionParam.RegionStandArea) * 100;
                                InspectedInfo.RegionCompleteAreaNum = regionNum;
                                InspectedInfo.RegionCompleteMaxRegionArea = maxArea;
                                InspectedInfo.RegionCompleteMaxRegionRation = maxAreaRation;
                                cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
                            }
                            else
                            {
                                InspectedInfo.RegionCompleteAreaNum = 0;
                                InspectedInfo.RegionCompleteMaxRegionArea = 0;
                                InspectedInfo.RegionCompleteMaxRegionRation = 0;
                                cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
                            }
                        }
                        else
                        {
                            InspectedInfo.RegionCompleteAreaNum = 0;
                            InspectedInfo.RegionCompleteMaxRegionArea = 0;
                            InspectedInfo.RegionCompleteMaxRegionRation = 0;
                            cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
                        }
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
                        if (isMethError)
                        {
                            if (runMode != RunMode.自动模式)
                            {
                                HObject tran;
                                HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, maxRegion, out tran);
                                cryInspectMes[CryIndex].CryDefectArea.Dispose();
                                cryInspectMes[CryIndex].CryDefectArea = tran;
                            }
                        }
                        #region 瑕疵判断
                        ////数目判断
                        //if ((judgeParam.JudgeMode & 0x01) != 0)
                        //{
                        //    if (judgeParam.JudgeDefectArea)
                        //    {
                        //        if (InspectedInfo.RegionCompleteAreaNum < judgeParam.AreaNumMax && InspectedInfo.RegionCompleteAreaNum > judgeParam.AreaNumMin)
                        //        {
                        //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.完整性检测数目在设定范围内.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //            break;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (InspectedInfo.RegionCompleteAreaNum >= judgeParam.AreaNumMax)
                        //        {
                        //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.完整性检测数目过多.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);

                        //            if (runMode != RunMode.自动模式)
                        //            {
                        //                HObject tran;
                        //                HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, maxRegion, out tran);
                        //                cryInspectMes[CryIndex].CryDefectArea.Dispose();
                        //                cryInspectMes[CryIndex].CryDefectArea = tran;

                                      
                        //            }


                        //            //判为NG
                        //        }
                        //        else if (InspectedInfo.RegionCompleteAreaNum < judgeParam.AreaNumMin)
                        //        {
                        //            //判为NG
                        //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.完整性检测数目过少.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //            if (runMode != RunMode.自动模式)
                        //            {
                        //                HObject tran;
                        //                HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, maxRegion, out tran);
                        //                cryInspectMes[CryIndex].CryDefectArea.Dispose();
                        //                cryInspectMes[CryIndex].CryDefectArea = tran;
                        //            }


                        //        }
                        //    }

                        //}
                        ////面积大小
                        //if ((judgeParam.JudgeMode & 0x02) != 0)
                        //{
                        //    if (judgeParam.JudgeDefectArea)
                        //    {
                        //        if (InspectedInfo.RegionCompleteMaxRegionArea < judgeParam.AreaMax && InspectedInfo.RegionCompleteMaxRegionArea > judgeParam.AreaMin)
                        //        {
                        //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.完整性检测面积在设定范围内.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //            break;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (InspectedInfo.RegionCompleteMaxRegionArea >= judgeParam.AreaMax)
                        //        {
                        //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.完整性检测面积过多.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //            if (runMode != RunMode.自动模式)
                        //            {
                        //                HObject tran;
                        //                HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, maxRegion, out tran);
                        //                cryInspectMes[CryIndex].CryDefectArea.Dispose();
                        //                cryInspectMes[CryIndex].CryDefectArea = tran;
                        //            }


                        //        }
                        //        else if (InspectedInfo.RegionCompleteMaxRegionArea < judgeParam.AreaMin)
                        //        {
                        //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.完整性检测面积过少.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //            if (runMode != RunMode.自动模式)
                        //            {
                        //                HObject tran;
                        //                HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, maxRegion, out tran);
                        //                cryInspectMes[CryIndex].CryDefectArea.Dispose();
                        //                cryInspectMes[CryIndex].CryDefectArea = tran;
                        //            }
                        //        }
                        //    }
                        //}
                        ////面积比例
                        //if ((judgeParam.JudgeMode & 0x04) != 0)
                        //{
                        //    if (judgeParam.JudgeDefectArea)
                        //    {
                        //        if (InspectedInfo.RegionCompleteMaxRegionArea < judgeParam.AreaMax && InspectedInfo.RegionCompleteMaxRegionArea > judgeParam.AreaMin)
                        //        {
                        //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.完整性检测面积比例在设定范围内.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //            break;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (InspectedInfo.RegionCompleteMaxRegionRation >= judgeParam.AreaRationMax)
                        //        {
                        //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.完整性检测面积比例过多.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //            if (runMode != RunMode.自动模式)
                        //            {
                        //                HObject tran;
                        //                HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, maxRegion, out tran);
                        //                cryInspectMes[CryIndex].CryDefectArea.Dispose();
                        //                cryInspectMes[CryIndex].CryDefectArea = tran;
                        //            }


                        //        }
                        //        else if (InspectedInfo.RegionCompleteMaxRegionRation < judgeParam.AreaRationMin)
                        //        {
                        //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.完整性检测面积比例过少.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //            if (runMode != RunMode.自动模式)
                        //            {
                        //                HObject tran;
                        //                HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, maxRegion, out tran);
                        //                cryInspectMes[CryIndex].CryDefectArea.Dispose();
                        //                cryInspectMes[CryIndex].CryDefectArea = tran;
                        //            }

                        //        }
                        //    }

                        //}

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
                thresSingleRegion.Dispose();
                tranRegion.Dispose();
                selectRegion.Dispose();
                shapeTranRegion.Dispose();
                maxRegion.Dispose();
                emptyRegion.Dispose();

                isEqual.Dispose();
                regionNum.Dispose();
                maxArea.Dispose();
                maxAreaRation.Dispose();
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

        public void JudgeAnalyzeCol(string errorLocal, RegionParam regionParam, CryInspectMes cryInspectMes, CommonDatas commonDatas, CryInspectedInfo cryInspectedInfo, out bool isMethError)
        {
            isMethError = false;
            if (cryInspectedInfo is RegionCompleteInspectedInfo)
            {
                RegionCompleteInspectedInfo info = cryInspectedInfo as RegionCompleteInspectedInfo;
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
        double GetJudgeValue(int methTypeIndex, RegionCompleteInspectedInfo cryInspectedInfo)
        {

            switch ((MethRegionCompleteAnalyzeType)methTypeIndex)
            {
                case MethRegionCompleteAnalyzeType.区域数目:
                    {
                        return cryInspectedInfo.RegionCompleteAreaNum;
                    }
                case MethRegionCompleteAnalyzeType.区域面积:
                    {
                        return cryInspectedInfo.RegionCompleteMaxRegionArea;
                    }
                case MethRegionCompleteAnalyzeType.区域面积比例:
                    {
                        return cryInspectedInfo.RegionCompleteMaxRegionRation;
                    }
                default:
                    return 0;
            }
        }

        void ChangeOldJudgeParamToNew()
        {
            foreach (var item in judgeParam.AnalyzeItems)
            {
                if (item.AnalyzeName == MethRegionCompleteAnalyzeType.区域数目.ToString())
                {
                    item.JudgeMin = judgeParam.AreaNumMin;
                    item.JudgeMax = judgeParam.AreaNumMax;
                    if ((judgeParam.JudgeMode & 0x01) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethRegionCompleteAnalyzeType.区域面积.ToString())
                {
                    item.JudgeMin = judgeParam.AreaMin;
                    item.JudgeMax = judgeParam.AreaMax;
                    if ((judgeParam.JudgeMode & 0x02) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethRegionCompleteAnalyzeType.区域面积比例.ToString())
                {
                    item.JudgeMin = judgeParam.AreaRationMin;
                    item.JudgeMax = judgeParam.AreaRationMax;
                    if ((judgeParam.JudgeMode & 0x04) != 0)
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
    public class RegionCompleteBaseParam : BaseParam
    {

    }

    public class RegionCompleteInspectParam : InspectParam
    {
       

        public double FilterSizeMin = 10;

        public double FilterSizeMax = 99999;

        public bool ZoomRegion { get; set; } = false;

        public int ZoomSize { get; set; } = -1;


    }

    public class RegionCompleteJudgeParam : JudgeParam
    {
        public int JudgeMode { get; set; }

        public double AreaMax = 99;

        public double AreaMin = 99;

        public double AreaRationMax = 5;

        public double AreaRationMin = 0;

        public double AreaNumMax = 5;

        public double AreaNumMin = 0;

        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();

    }

    public class RegionCompleteInspectedInfo : CryInspectedInfo
    {
        public RegionCompleteInspectedInfo(string dieTypeName,string dieName,string regionName, string methName,InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methName, inspectMethType,color)
        {
            
        }


        /// <summary>
        /// 最大区域占原来区域的比值
        /// </summary>
        [System.ComponentModel.DisplayName("最大瑕疵面积占比")]
        public double RegionCompleteMaxRegionRation { get; set; } = 0;

        /// <summary>
        /// 最大区域的面积
        /// </summary>
        [System.ComponentModel.DisplayName("最大瑕疵面积")]
        public double RegionCompleteMaxRegionArea { get; set; } = 0;

        /// <summary>
        /// 数目
        /// </summary>
        [System.ComponentModel.DisplayName("数目")]
        public double RegionCompleteAreaNum { get; set; } = 0;


    }
    public enum MethRegionCompleteAnalyzeType
    {
        区域数目,
        区域面积,
        区域面积比例,
    }
}
