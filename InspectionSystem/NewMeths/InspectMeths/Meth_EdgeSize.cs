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
    public class Meth_EdgeSize : Re_Threshold, ICOTInspectMeth,IUnionAnalyzeJudge
    {
        #region 构造
        public Meth_EdgeSize(string regionDir, string methName) : base(regionDir, methName, InspectMethType.大小边检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.大小边检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.大小边检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.大小边检测 + "_" + methName + "\\" + "BaseParam.xml";
                ClipRegionFilePath = regionDir + "\\" + InspectMethType.大小边检测 + "_" + methName + "\\" + "ClipRegion.hobj";
                MethFileDir = regionDir + "\\" + InspectMethType.大小边检测 + "_" + methName + "\\";
          
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.大小边检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.大小边检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.大小边检测.ToString() + "_" + methName + "初始化失败");
                Log.Exception(ex);

            }
        }
        #endregion

        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_EdgeSize)
            {
                Meth_EdgeSize Meth = meth as Meth_EdgeSize;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_EdgeSize)
            {
                Meth_EdgeSize Meth = meth as Meth_EdgeSize;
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
                switch ((MethEdgeSizeAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethEdgeSizeAnalyzeType.边缘距离比例:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.EdgeDistRatoiSizeMin, judgeParam.EdgeDistRatoiSizeMax);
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
            inspectParam.ClipRegion.Dispose();
            foreach (var item in inspectParam.EdgeSizeInspectItems)
            {
                item.InspectRegion1.Dispose();
                item.InspectRegion2.Dispose();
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(EdgeSizeInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(EdgeSizeBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(EdgeSizeJudgeParam ));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as EdgeSizeInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as EdgeSizeJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as EdgeSizeBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                inspectParam.ClipRegion.Dispose();
                HOperatorSet.GenEmptyObj(out inspectParam.ClipRegion);
                if (File.Exists(ClipRegionFilePath))
                {
                    inspectParam.ClipRegion.Dispose();
                    HOperatorSet.ReadRegion(out inspectParam.ClipRegion, ClipRegionFilePath);
                }
             
                foreach (var item in inspectParam.EdgeSizeInspectItems)
                {
                    if (File.Exists(MethFileDir+"\\"+item.Name+"\\InspectRegion1.hobj"))
                    {
                        item.InspectRegion1.Dispose();
                        HOperatorSet.ReadRegion(out item.InspectRegion1, MethFileDir + "\\" + item.Name + "\\InspectRegion1.hobj");
                    }
                    if (File.Exists(MethFileDir + "\\" + item.Name + "\\InspectRegion2.hobj"))
                    {
                        item.InspectRegion2.Dispose();
                        HOperatorSet.ReadRegion(out item.InspectRegion2, MethFileDir + "\\" + item.Name + "\\InspectRegion2.hobj");
                    }
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethEdgeSizeAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethEdgeSizeAnalyzeType));
                    if (judgeParam.AnalyzeItems.Count == 0)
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
                    }
                    else
                    {
                        for (int i = 0; i < judgeItems.Count(); i++)
                        {
                            if (judgeParam.AnalyzeItems.FirstOrDefault(s => s.AnalyzeName == judgeItems[i]) == null)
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
                initStatus = InitStatus.检测方法初始化异常;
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
                    if (inspectParam is EdgeSizeInspectParam)
                    {
                        this.inspectParam = inspectParam as EdgeSizeInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is EdgeSizeJudgeParam)
                    {
                        this.judgeParam = judgeParam as EdgeSizeJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is EdgeSizeBaseParam)
                    {
                        this.baseParam = baseParam as EdgeSizeBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(EdgeSizeInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(EdgeSizeJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(EdgeSizeBaseParam));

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
                HOperatorSet.WriteRegion(this.inspectParam.ClipRegion, ClipRegionFilePath);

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
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.大小边检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.大小边检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.大小边检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ClipRegionFilePath = newRegionPath + "\\" + InspectMethType.大小边检测 + "_" + baseParam.MethName + "\\" + "ClipRegion.hobj";
                MethFileDir = newRegionPath + "\\" + InspectMethType.大小边检测 + "_" + baseParam.MethName + "\\";
                ThresParamFilePath = newRegionPath + "\\" + InspectMethType.大小边检测 + "_" + baseParam.MethName + "\\" + "ThresholdParam.xml";
                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + InspectMethType.大小边检测 + "_" + baseParam.MethName + "更新路径异常");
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
        /// 分割Region文件路径
        /// </summary>
        public string ClipRegionFilePath;
        /// <summary>
        /// 分割Region文件路径
        /// </summary>
        public string MethFileDir;
        /// <summary>
        /// 基础参数
        /// </summary>
        public EdgeSizeBaseParam baseParam = new EdgeSizeBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public EdgeSizeInspectParam inspectParam = new EdgeSizeInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public EdgeSizeJudgeParam judgeParam = new EdgeSizeJudgeParam();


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
        //        EdgeSizeCryInspectedInfo cryInspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject inspectRegion;
        //        HObject emptyRegion;
        //        HObject locaRegionArea;
        //        HObject finalThresRegion;
        //        HObject clipReigonAffine;
        //        HObject tranRegion;

        //        HObject inspectRegion1;
        //        HObject inspectRegion2;


        //        HOperatorSet.GenEmptyRegion(out emptyRegion);
        //        HOperatorSet.GenEmptyRegion(out locaRegionArea);
        //        HOperatorSet.GenEmptyObj(out inspectRegion);
        //        HOperatorSet.GenEmptyObj(out finalThresRegion);
        //        HOperatorSet.GenEmptyObj(out clipReigonAffine);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out inspectRegion1);
        //        HOperatorSet.GenEmptyObj(out inspectRegion2);

        //        HTuple isEqual = new HTuple();
            
        //        HTuple area1 = new HTuple(), row1 = new HTuple(), col1 = new HTuple();
        //        HTuple distanceMin = new HTuple(), distanceMax = new HTuple();
        //        #endregion

        //        for (int i = 0; i < cryInspectMes.Count; i++)
        //        {
        //            try
        //            {
        //                cryInspectedInfo = new EdgeSizeCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

        //                clipReigonAffine.Dispose();
        //                //仿射变换切割区
        //                HOperatorSet.AffineTransRegion(inspectParam.ClipRegion, out clipReigonAffine, cryInspectMes[i].Homat2D, "nearest_neighbor");
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("剔除区域", clipReigonAffine.Clone()));
        //                }
        //                double dist1 = 0;
        //                double dist2 = 0;
        //                foreach (EdgeSizeInspectItem item in inspectParam.EdgeSizeInspectItems)
        //                {
        //                    inspectRegion.Dispose();
        //                    //仿射变换切割区
        //                    HOperatorSet.AffineTransRegion(item.InspectRegion1, out inspectRegion, cryInspectMes[i].Homat2D, "nearest_neighbor");
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "区域1", inspectRegion.Clone()));
        //                    }
        //                    DefectInfo defectInfo_RegionLoca = new DefectInfo(item.Name + " 区域1提取结果");
        //                    locaRegionArea.Dispose();
        //                    Thresholding(imgs, inspectRegion, defectInfo_RegionLoca, runMode, regionParam.RegionName, out locaRegionArea);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        isEqual.Dispose();
        //                        HOperatorSet.TestEqualRegion(locaRegionArea, emptyRegion, out isEqual);
        //                        if (isEqual.Length > 0 && isEqual != 1)
        //                        {
        //                            defectInfo_RegionLoca.AddDefectRegion(locaRegionArea);
        //                            defectMethInfo.defectInfos.Add(defectInfo_RegionLoca);
        //                        }
        //                        else
        //                        {
        //                            defectMethInfo.defectInfos.Add(defectInfo_RegionLoca);
        //                        }
        //                    }
        //                    finalThresRegion.Dispose();
        //                    HOperatorSet.Connection(locaRegionArea, out finalThresRegion);
        //                    tranRegion.Dispose();
        //                    HOperatorSet.SelectShape(finalThresRegion, out tranRegion, "area", "and", inspectParam.FilterSize, 9999999999);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "区域1过滤", tranRegion.Clone()));
        //                    }
        //                    area1.Dispose();row1.Dispose();col1.Dispose();
        //                    HOperatorSet.AreaCenter(tranRegion, out area1, out row1, out col1);
        //                    distanceMin.Dispose();distanceMax.Dispose();
        //                    HOperatorSet.DistancePr(clipReigonAffine, row1, col1, out distanceMin, out distanceMax);
        //                    if (distanceMin.Length > 0)
        //                    {
        //                        dist1 = distanceMin.TupleMedian();
        //                    }
        //                    else
        //                    {
        //                        dist1 = 0;
        //                    }

        //                    inspectRegion.Dispose();
        //                    //仿射变换切割区
        //                    HOperatorSet.AffineTransRegion(item.InspectRegion2, out inspectRegion, cryInspectMes[i].Homat2D, "nearest_neighbor");
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "区域2", inspectRegion.Clone()));
        //                    }
        //                    DefectInfo defectInfo_RegionLoca1 = new DefectInfo(item.Name + " 区域2提取结果");
        //                    locaRegionArea.Dispose();
        //                    Thresholding(imgs, inspectRegion, defectInfo_RegionLoca1, runMode, regionParam.RegionName, out locaRegionArea);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        isEqual.Dispose();
        //                        HOperatorSet.TestEqualRegion(locaRegionArea, emptyRegion, out isEqual);
        //                        if (isEqual.Length > 0 && isEqual != 1)
        //                        {
        //                            defectInfo_RegionLoca1.AddDefectRegion(locaRegionArea);
        //                            defectMethInfo.defectInfos.Add(defectInfo_RegionLoca1);
        //                        }
        //                        else
        //                        {
        //                            defectMethInfo.defectInfos.Add(defectInfo_RegionLoca1);
        //                        }
        //                    }
        //                    finalThresRegion.Dispose();
        //                    HOperatorSet.Connection(locaRegionArea, out finalThresRegion);
        //                    tranRegion.Dispose();
        //                    HOperatorSet.SelectShape(finalThresRegion, out tranRegion, "area", "and", inspectParam.FilterSize, 9999999999);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "区域2过滤", tranRegion.Clone()));
        //                    }
        //                    area1.Dispose(); row1.Dispose(); col1.Dispose();
        //                    HOperatorSet.AreaCenter(tranRegion, out area1, out row1, out col1);
        //                    distanceMin.Dispose(); distanceMax.Dispose();
        //                    HOperatorSet.DistancePr(clipReigonAffine, row1, col1, out distanceMin, out distanceMax);
        //                    if (distanceMin.Length > 0)
        //                    {
        //                        dist2 = distanceMin.TupleMedian();
        //                    }
        //                    else
        //                    {
        //                        dist2 = 0;
        //                    }

        //                    if (dist1 > dist2 && dist2 > 0)
        //                    {
        //                        cryInspectedInfo.EdgeItemRation.Add(dist1 / dist2);
        //                    }
        //                    else if (dist2>dist1&&dist1>0)
        //                    {
        //                        cryInspectedInfo.EdgeItemRation.Add(dist2/ dist1);
        //                    }
        //                    else
        //                    {
        //                        cryInspectedInfo.EdgeItemRation.Add(-1);
        //                    }
        //                }
                       

        //                #region 判断

        //                // 判断大小
        //                //第一位 判断宽度边缘比例
        //                if ((judgeParam.JudgeMode & 0x01) != 0)
        //                {
        //                    int index = 1;
        //                    foreach (double item in cryInspectedInfo.EdgeItemRation)
        //                    {
        //                        if (item==-1)
        //                        {
        //                            goto JudegeStatusEnd;
        //                        }
        //                        if (judgeParam.JudgeDefectArea)
        //                        {
        //                            if (item < judgeParam.EdgeDistRatoiSizeMax && item > judgeParam.EdgeDistRatoiSizeMin)
        //                            {
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                  "第" + index + "项" + CryNG.边缘距离比例在设定范围内.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                goto JudegeStatusEnd;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (item > judgeParam.EdgeDistRatoiSizeMax)
        //                            {
        //                                //判为NG
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                "第" + index + "项" + CryNG.边缘距离比例过大.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));


        //                                goto JudegeStatusEnd;

        //                            }
        //                            if (item < judgeParam.EdgeDistRatoiSizeMin)
        //                            {
        //                                //判为NG
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                "第" + index + "项" + CryNG.边缘距离比例过小.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                goto JudegeStatusEnd;
        //                            }
        //                        }
                            
        //                        index++;
        //                    }
                           
        //                }

        //            JudegeStatusEnd:;
        //                cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
        //                #endregion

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
        //                cryInspectMes[i].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
        //                "999",
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType));

        //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                Log.Exception(ex);

        //            }
        //        }

        //        #region 变量释放
        //        emptyRegion.Dispose();
        //        locaRegionArea.Dispose();
        //        finalThresRegion.Dispose();
        //        clipReigonAffine.Dispose();
        //        tranRegion.Dispose();

        //        isEqual.Dispose();
        //        area1.Dispose();
        //        row1.Dispose();
        //        col1.Dispose();
        //        distanceMin.Dispose();
        //        distanceMax.Dispose();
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
                EdgeSizeCryInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

              
                HObject emptyRegion;
                HObject locaRegionArea;
                HObject finalThresRegion;
                HObject tranRegion;

                HObject inspectRegion1;
                HObject inspectRegion2;


                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyRegion(out locaRegionArea);
                HOperatorSet.GenEmptyObj(out finalThresRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out inspectRegion1);
                HOperatorSet.GenEmptyObj(out inspectRegion2);

                HTuple isEqual = new HTuple();

                HTuple area1 = new HTuple(), row1 = new HTuple(), col1 = new HTuple();
                HTuple distanceMin = new HTuple(), distanceMax = new HTuple();
                #endregion
                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;
                string ErrorLocal = commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName;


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

                        cryInspectedInfo = new EdgeSizeCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                      
                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("剔除区域", inspectParam.ClipRegion));
                        }
                        double dist1 = 0;
                        double dist2 = 0;
                        foreach (EdgeSizeInspectItem item in inspectParam.EdgeSizeInspectItems)
                        {
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "区域1", item.InspectRegion1.Clone()));
                            }
                            DefectInfo defectInfo_RegionLoca = new DefectInfo(item.Name + " 区域1提取结果");
                            locaRegionArea.Dispose();
                            Thresholding(inspectImg, item.InspectRegion1, defectInfo_RegionLoca, runMode, regionParam.RegionName, out locaRegionArea);
                            if (runMode == RunMode.单颗模式)
                            {
                                isEqual.Dispose();
                                HOperatorSet.TestEqualRegion(locaRegionArea, emptyRegion, out isEqual);
                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    defectInfo_RegionLoca.AddDefectRegion(locaRegionArea);
                                    defectMethInfo.defectInfos.Add(defectInfo_RegionLoca);
                                }
                                else
                                {
                                    defectMethInfo.defectInfos.Add(defectInfo_RegionLoca);
                                }
                            }
                            finalThresRegion.Dispose();
                            HOperatorSet.Connection(locaRegionArea, out finalThresRegion);
                            tranRegion.Dispose();
                            HOperatorSet.SelectShape(finalThresRegion, out tranRegion, "area", "and", inspectParam.FilterSize, 9999999999);
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "区域1过滤", tranRegion.Clone()));
                            }
                            area1.Dispose(); row1.Dispose(); col1.Dispose();
                            HOperatorSet.AreaCenter(tranRegion, out area1, out row1, out col1);
                            distanceMin.Dispose(); distanceMax.Dispose();
                            HOperatorSet.DistancePr(inspectParam.ClipRegion, row1, col1, out distanceMin, out distanceMax);
                            if (distanceMin.Length > 0)
                            {
                                dist1 = distanceMin.TupleMedian();
                            }
                            else
                            {
                                dist1 = 0;
                            }

                      
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "区域2", item.InspectRegion2.Clone()));
                            }
                            DefectInfo defectInfo_RegionLoca1 = new DefectInfo(item.Name + " 区域2提取结果");
                            locaRegionArea.Dispose();
                            Thresholding(inspectImg, item.InspectRegion2, defectInfo_RegionLoca1, runMode, regionParam.RegionName, out locaRegionArea);
                            if (runMode == RunMode.单颗模式)
                            {
                                isEqual.Dispose();
                                HOperatorSet.TestEqualRegion(locaRegionArea, emptyRegion, out isEqual);
                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    defectInfo_RegionLoca1.AddDefectRegion(locaRegionArea);
                                    defectMethInfo.defectInfos.Add(defectInfo_RegionLoca1);
                                }
                                else
                                {
                                    defectMethInfo.defectInfos.Add(defectInfo_RegionLoca1);
                                }
                            }
                            finalThresRegion.Dispose();
                            HOperatorSet.Connection(locaRegionArea, out finalThresRegion);
                            tranRegion.Dispose();
                            HOperatorSet.SelectShape(finalThresRegion, out tranRegion, "area", "and", inspectParam.FilterSize, 9999999999);
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "区域2过滤", tranRegion.Clone()));
                            }
                            area1.Dispose(); row1.Dispose(); col1.Dispose();
                            HOperatorSet.AreaCenter(tranRegion, out area1, out row1, out col1);
                            distanceMin.Dispose(); distanceMax.Dispose();
                            HOperatorSet.DistancePr(inspectParam.ClipRegion, row1, col1, out distanceMin, out distanceMax);
                            if (distanceMin.Length > 0)
                            {
                                dist2 = distanceMin.TupleMedian();
                            }
                            else
                            {
                                dist2 = 0;
                            }

                            if (dist1 > dist2 && dist2 > 0)
                            {
                                cryInspectedInfo.EdgeItemRation.Add(dist1 / dist2);
                            }
                            else if (dist2 > dist1 && dist1 > 0)
                            {
                                cryInspectedInfo.EdgeItemRation.Add(dist2 / dist1);
                            }
                            else
                            {
                                cryInspectedInfo.EdgeItemRation.Add(-1);
                            }
                        }

                        JudgeAnalyzeCol(ErrorLocal, regionParam, cryInspectMes[i], commonDatas, cryInspectedInfo, out bool isMethNG);
                        #region 判断

                        //    // 判断大小
                        //    //第一位 判断宽度边缘比例
                        //    if ((judgeParam.JudgeMode & 0x01) != 0)
                        //    {
                        //        int index = 1;
                        //        foreach (double item in cryInspectedInfo.EdgeItemRation)
                        //        {
                        //            if (item == -1)
                        //            {
                        //                goto JudegeStatusEnd;
                        //            }
                        //            if (judgeParam.JudgeDefectArea)
                        //            {
                        //                if (item < judgeParam.EdgeDistRatoiSizeMax && item > judgeParam.EdgeDistRatoiSizeMin)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                      "第" + index + "项" + CryNG.边缘距离比例在设定范围内.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    goto JudegeStatusEnd;
                        //                }
                        //            }
                        //            else
                        //            {
                        //                if (item > judgeParam.EdgeDistRatoiSizeMax)
                        //                {
                        //                    //判为NG
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "第" + index + "项" + CryNG.边缘距离比例过大.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));


                        //                    goto JudegeStatusEnd;

                        //                }
                        //                if (item < judgeParam.EdgeDistRatoiSizeMin)
                        //                {
                        //                    //判为NG
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "第" + index + "项" + CryNG.边缘距离比例过小.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    goto JudegeStatusEnd;
                        //                }
                        //            }

                        //            index++;
                        //        }

                        //    }

                        //JudegeStatusEnd:;

                        #endregion
                        cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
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
                        cryInspectMes[i].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        999,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);

                    }
                }

                #region 变量释放
                emptyRegion.Dispose();
                locaRegionArea.Dispose();
                finalThresRegion.Dispose();
                tranRegion.Dispose();

                isEqual.Dispose();
                area1.Dispose();
                row1.Dispose();
                col1.Dispose();
                distanceMin.Dispose();
                distanceMax.Dispose();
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

        public void JudgeAnalyzeCol(string errorLocal, RegionParam regionParam, CryInspectMes cryInspectMes, CommonDatas commonDatas, CryInspectedInfo cryInspectedInfo, out bool isMethNG)
        {
            isMethNG = false;
            if (cryInspectedInfo is EdgeSizeCryInspectedInfo)
            {
                EdgeSizeCryInspectedInfo info = cryInspectedInfo as EdgeSizeCryInspectedInfo;
                List<double> judgeValue = new List<double>();
                foreach (AnalyzeItem item in judgeParam.AnalyzeItems)
                {
                    if (item.Enable)
                    {
                        judgeValue = GetJudgeValue(item.AnalyzeIndex, info);
                        foreach (double value in judgeValue)
                        {
                            if (!item.JudgeItemReuslt(value, (JudgeAndOrType)judgeParam.mJudgeAndOrType))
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
                        foreach (double value in judgeValue)
                        {
                            if (item.JudgeItemReuslt(value, (JudgeAndOrType)judgeParam.mJudgeAndOrType))
                            {
                                isUnionOK = true;
                                break;
                            }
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

        List<double> GetJudgeValue(int methTypeIndex, EdgeSizeCryInspectedInfo cryInspectedInfo)
        {
            switch ((MethEdgeSizeAnalyzeType)methTypeIndex)
            {
                case MethEdgeSizeAnalyzeType.边缘距离比例:
                    {
                        return cryInspectedInfo.EdgeItemRation;
                    }
                default:
                    return new List<double>();
            }
        }
    }
    public class EdgeSizeBaseParam : BaseParam
    {

    }
    public class EdgeSizeInspectParam : InspectParam
    {
        public enum MethType
        {
            距离判定
            
        }

        [CategoryAttribute("参数"), DisplayName("检测区域缩放")]
        public int ZoomSize { get; set; } = 0;

        [CategoryAttribute("参数"), DisplayName("瑕疵过滤大小")]
        public int FilterSize { get; set; } = 3;


        /// <summary>
        /// 大小边对比对象
        /// </summary>
        public List<EdgeSizeInspectItem> EdgeSizeInspectItems = new List<EdgeSizeInspectItem>();
      
     

        /// <summary>
        /// 分割区域
        /// </summary>
        [XmlIgnore]
        public HObject ClipRegion = new HObject();
     
    }
    public class EdgeSizeInspectItem
    {
        public EdgeSizeInspectItem() { }
        public EdgeSizeInspectItem(string name, Color color,string regionFileDir)
        {
            this.Name = name;
            this.ItemColor = color;
            this.RegionFileDir = regionFileDir;
            InspectRegion1.Dispose();
            HOperatorSet.GenEmptyObj(out InspectRegion1);
            InspectRegion2.Dispose();
            HOperatorSet.GenEmptyObj(out InspectRegion2);
        }
        /// <summary>
        /// 检测区域1
        /// </summary>
        [XmlIgnore]
        public HObject InspectRegion1 = new HObject();
        /// <summary>
        /// 检测区域1
        /// </summary>
        [XmlIgnore]
        public HObject InspectRegion2 = new HObject();

        [CategoryAttribute("子项参数"), DisplayName("名称")]
        public string Name { get; set; }
        /// <summary>
        /// 该检测区域的颜色
        /// </summary>
        [XmlIgnore]
        [CategoryAttribute("子项参数"), DisplayName("颜色")]
        public Color ItemColor
        {
            get { return Color.FromArgb(_RegionColor); }
            set { _RegionColor = value.ToArgb(); }
        }

        [XmlElement("RegionColor")]
        public int _RegionColor;

        public int RegionNum { get; set; } = 0;

        public string RegionFileDir { get; set; } = "C:\\";
    }



    public class EdgeSizeJudgeParam : JudgeParam
    {
        /// <summary>
        /// 判断开启
        /// </summary>
        public int JudgeMode { get; set; }


        /// <summary>
        /// 瑕疵最小面积
        /// </summary>
        public double DefectMinSize { get; set; } = 0;

        /// <summary>
        /// 宽最大边缘比例
        /// </summary>
        public double EdgeDistRatoiSizeMax { get; set; } = 2;
        /// <summary>
        ///宽最小边缘比例
        /// </summary>
        public double EdgeDistRatoiSizeMin { get; set; } = 0.5;

        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();
    }

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class EdgeSizeCryInspectedInfo : CryInspectedInfo
    {
        public EdgeSizeCryInspectedInfo(string dieTypeName,string dieName, string regionName, string methsName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methsName, inspectMethType,color)
        {

        }
        [System.ComponentModel.DisplayName("子项边缘比")]
        public List<double> EdgeItemRation { get; set; } = new List<double>();

        /// <summary>
        /// 水平方向边缘比例
        /// </summary>
        [System.ComponentModel.DisplayName("水平方向边缘比例")]
        public double EdgeWidthRatio { get; set; } = 0.00;
        /// <summary>
        /// 竖直方向边缘比例
        /// </summary>
        [System.ComponentModel.DisplayName("竖直方向边缘比例")]
        public double EdgeHeightRatio { get; set; } = 0.00;

    }
    public enum MethEdgeSizeAnalyzeType
    {
        边缘距离比例,
    }
}
