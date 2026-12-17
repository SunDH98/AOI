using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using HalconDotNet;
using InspectionSystem.MatchMeths;

namespace InspectionSystem.InspectMeths
{
    public class Meth_FitLC : ICOTInspectMeth,IUnionAnalyzeJudge
    {
        #region 构造方法
        public Meth_FitLC(string regionDir, string methName)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.拟合线圆环检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.拟合线圆环检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.拟合线圆环检测 + "_" + methName + "\\" + "BaseParam.xml";
             
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.拟合线圆环检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.拟合线圆环检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.拟合线圆环检测.ToString() + "_" + methName + "初始化失败");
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
        public FitLCBaseParam baseParam = new FitLCBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public FitLCInspectParam inspectParam = new FitLCInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public FitLCJudgeParam judgeParam = new FitLCJudgeParam();


        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;


        #endregion
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_FitLC)
            {
                Meth_FitLC Meth = meth as Meth_FitLC;
                inspectParam = Meth.inspectParam;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_FitLC)
            {
                Meth_FitLC Meth = meth as Meth_FitLC;
                judgeParam = Meth.judgeParam;
            }
        }

        #region 接口方法
        public bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes,out string classFlag)
        {
            analyzeMes = "";
            workMes = "";
            classFlag = judgeParam.ClassFlag;
            try
            {
                switch ((MethFitLCMeasureAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethFitLCMeasureAnalyzeType.长度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DistanceMin, judgeParam.DistanceMax);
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

        public bool InitParam()
        {
            try
            {

                XmlSerializer xsInspect = new XmlSerializer(typeof(FitLCInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(FitLCBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(FitLCJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as FitLCInspectParam;
                        stream.Close();
                    }
                    foreach (var item in inspectParam.fitPointItems)
                    {
                        item.GenMeasureArea();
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
                        judgeParam = xsJudge.Deserialize(stream) as FitLCJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as FitLCBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethFitLCMeasureAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethFitLCMeasureAnalyzeType));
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

                if (inspectParam != null)
                {
                    if (inspectParam is FitLCInspectParam)
                    {
                        this.inspectParam = inspectParam as FitLCInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is FitLCJudgeParam)
                    {
                        this.judgeParam = judgeParam as FitLCJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is FitLCBaseParam)
                    {
                        this.baseParam = baseParam as FitLCBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(FitLCInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(FitLCJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(FitLCBaseParam));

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
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.拟合线圆环检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.拟合线圆环检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.拟合线圆环检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法:" + InspectMethType.拟合线圆环检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);
                return false;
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
        //        FitLCCryInspectedInfo cryInspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject emptyRegion;
        //        HObject measureItemAfRegion;
        //        HObject ImgCopy;

        //        HObject pointCountorXlD;
        //        HObject CircleCountorXLD;

        //        HObject MeasureLinePoint;
        //        HObject MeasureLineRemovePoint;
        //        HObject MeasureLineRegion;

        //        HOperatorSet.GenEmptyRegion(out emptyRegion);
        //        HOperatorSet.GenEmptyObj(out measureItemAfRegion);
        //        HOperatorSet.GenEmptyObj(out MeasureLineRemovePoint);
        //        HOperatorSet.GenEmptyObj(out MeasureLinePoint);
        //        HOperatorSet.GenEmptyObj(out MeasureLineRegion);
        //        HOperatorSet.GenEmptyObj(out ImgCopy);
        //        HOperatorSet.GenEmptyObj(out pointCountorXlD);
        //        HOperatorSet.GenEmptyObj(out CircleCountorXLD);


        //        HTuple imgWidth = new HTuple();
        //        HTuple imgHeight = new HTuple();
        //        HTuple MeasureHandle = new HTuple();
        //        HTuple measureItemRow = new HTuple(), measureItemCol = new HTuple(), measureItemPhi = new HTuple(), measureItemArea = new HTuple();
        //        HTuple RowEdgeFirst = new HTuple(), ColEdgeFirst = new HTuple(), AmplitudeFirst = new HTuple();
        //        HTuple RowEdgeSecond = new HTuple(), ColEdgeSecond = new HTuple(), AmplitudeSecond = new HTuple();
        //        HTuple intraDistance = new HTuple(), interDistance = new HTuple();

        //        HTuple RowEdge = new HTuple(), ColEdge = new HTuple(), Amplitude = new HTuple(), distance = new HTuple();

        //        HTuple FitCircleRow = new HTuple(), FitCircleCol = new HTuple(), FitCircleRa = new HTuple(), FitCircleStartPhi = new HTuple(), FitCircleEndPhi = new HTuple(), FitCirclePointOrder = new HTuple();
        //        HTuple CircleRa = new HTuple(), CircleRb = new HTuple(), CirclePhi = new HTuple(), CircleRow = new HTuple(), CircleCol = new HTuple(), CircleArea = new HTuple(), CirclePointOrder = new HTuple();
        //        HTuple ppDistance = new HTuple();

        //        HTuple measureDist = new HTuple();

        //        HTuple isEqual = new HTuple();


        //        List<HObject> measureImg = new List<HObject>();

        //        imgWidth.Dispose(); imgHeight.Dispose();
        //        HOperatorSet.GetImageSize(imgs[(int)inspectParam.imageType], out imgWidth, out imgHeight);

        //        if (inspectParam.CopyImg)
        //        {
        //            ImgCopy.Dispose();
        //            HOperatorSet.CopyImage(imgs[(int)inspectParam.imageType], out ImgCopy);
        //        }
        //        else
        //        {
        //            ImgCopy.Dispose();
        //            ImgCopy = imgs[(int)inspectParam.imageType];
        //        }

        //        #endregion

        //        for (int i = 0; i < cryInspectMes.Count; i++)
        //        {
        //            try
        //            {
        //                cryInspectedInfo = new FitLCCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
        //                List<FitData> fitDatas = new List<FitData>();

        //                MeasureLinePoint.Dispose();
        //                HOperatorSet.GenEmptyObj(out MeasureLinePoint);
        //                MeasureLineRegion.Dispose();
        //                HOperatorSet.GenEmptyObj(out MeasureLineRegion);
        //                MeasureLineRemovePoint.Dispose();
        //                HOperatorSet.GenEmptyObj(out MeasureLineRemovePoint);
        //                measureDist.Dispose();
        //                measureDist = new HTuple();

        //                foreach (FitPointItem item in inspectParam.fitPointItems)
        //                {
        //                    FitData fitData = new FitData(item.ItemColor);
        //                    HTuple selectRow = new HTuple(), selectCol = new HTuple();
        //                    DefectInfo defectInfo_item = new DefectInfo(item.Name + "测量位置");
        //                    MeasureLinePoint.Dispose();
        //                    MeasureLinePoint.GenEmptyObj();
        //                    //测量单项的子项 
        //                    foreach (FitPointItem.MeasureItem measureItem in item.measureItems)
        //                    {
        //                        measureItemAfRegion.Dispose();
        //                        HOperatorSet.AffineTransRegion(measureItem.MeasureRectangle, out measureItemAfRegion, cryInspectMes[i].Homat2D, "nearest_neighbor");
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectInfo_item.subDefectInfos.Add(new DefectInfo("测量位置:" + measureItem.Name, measureItemAfRegion.Clone()));
        //                        }
        //                        measureItemArea.Dispose(); measureItemRow.Dispose(); measureItemCol.Dispose();
        //                        HOperatorSet.AreaCenter(measureItemAfRegion, out measureItemArea, out measureItemRow, out measureItemCol);
        //                        measureItemPhi.Dispose();
        //                        HOperatorSet.RegionFeatures(measureItemAfRegion, "phi", out measureItemPhi);
        //                        MeasureHandle.Dispose();
        //                        HOperatorSet.GenMeasureRectangle2(measureItemRow, measureItemCol, measureItem.Phi, item.Length1, item.Length2, imgWidth, imgHeight, "nearest_neighbor", out MeasureHandle);

        //                        RowEdge.Dispose(); ColEdge.Dispose(); Amplitude.Dispose(); distance.Dispose();
        //                        HOperatorSet.MeasurePos(ImgCopy, MeasureHandle, item.Sigma, item.ThresholdValue, item.transition.ToString(), item.pointSelect.ToString(), out RowEdge, out ColEdge, out Amplitude, out distance);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            HObject crossRegion;
        //                            GenCrossRegion(RowEdge, ColEdge, out crossRegion);
        //                            HObject tran;
        //                            HOperatorSet.Union2(crossRegion, MeasureLinePoint, out tran);
        //                            MeasureLinePoint.Dispose();
        //                            MeasureLinePoint = tran;
        //                            crossRegion.Dispose();
        //                        }
        //                        if (RowEdge.Length > item.PointSelectIndex)
        //                        {
        //                            HTuple tran;
        //                            HOperatorSet.TupleConcat(selectRow, RowEdge[item.PointSelectIndex - 1], out tran);
        //                            selectRow.Dispose();
        //                            selectRow = tran;

        //                            HTuple tran1;
        //                            HOperatorSet.TupleConcat(selectCol, ColEdge[item.PointSelectIndex - 1], out tran1);
        //                            selectCol.Dispose();
        //                            selectCol = tran1;
        //                        }
        //                        else if (RowEdge.Length > 0)
        //                        {
        //                            HTuple tran;
        //                            HOperatorSet.TupleConcat(selectRow, RowEdge[RowEdge.Length - 1], out tran);
        //                            selectRow.Dispose();
        //                            selectRow = tran;

        //                            HTuple tran1;
        //                            HOperatorSet.TupleConcat(selectCol, ColEdge[ColEdge.Length - 1], out tran1);
        //                            selectCol.Dispose();
        //                            selectCol = tran1;
        //                        }

        //                    }
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(defectInfo_item);
        //                        defectInfo_item.subDefectInfos.Add(new DefectInfo("测量点:" + item.Name, MeasureLinePoint.Clone()));
        //                    }

        //                    if (selectRow.Length > 3)
        //                    {

        //                        HTuple row = selectRow.TupleConcat(selectRow.TupleSelect(0));
        //                        HTuple col = selectCol.TupleConcat(selectCol.TupleSelect(0));

        //                        pointCountorXlD.Dispose();
        //                        HOperatorSet.GenContourPolygonXld(out pointCountorXlD, selectRow.TupleConcat(selectRow.TupleSelect(0)), selectCol.TupleConcat(selectCol.TupleSelect(0)));
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "_点初圆", pointCountorXlD.Clone()));
        //                        }
        //                        try
        //                        {
        //                            FitCircleRow.Dispose(); FitCircleCol.Dispose(); FitCircleRa.Dispose(); FitCircleStartPhi.Dispose(); FitCircleEndPhi.Dispose(); FitCirclePointOrder.Dispose();
        //                            HOperatorSet.FitCircleContourXld(pointCountorXlD, item.fitCircleMeth.ToString(), -1, 0, item.IgnorePoint, 3, 2, out FitCircleRow, out FitCircleCol, out FitCircleRa, out FitCircleStartPhi, out FitCircleEndPhi, out FitCirclePointOrder);

        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                CircleCountorXLD.Dispose();
        //                                HOperatorSet.GenCircleContourXld(out CircleCountorXLD, FitCircleRow, FitCircleCol, FitCircleRa, FitCircleStartPhi, FitCircleEndPhi, FitCirclePointOrder, 1);
        //                                defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "_拟合圆", CircleCountorXLD.Clone()));
        //                            }
        //                            fitData.SetData(FitCircleRa, FitCircleRow, FitCircleCol);
        //                        }
        //                        catch (Exception ex)
        //                        {
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "拟合圆环失败", emptyRegion.Clone()));
        //                            }
        //                            fitData.SetData(-1, 0, 0);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        fitData.SetData(-1, 0, 0);
        //                    }
        //                    fitDatas.Add(fitData);
        //                }

        //                switch (inspectParam.judgeType)
        //                {
        //                    case FitLCInspectParam.JudgeType.圆大小:
        //                        {
        //                            foreach (FitData item in fitDatas)
        //                            {
        //                                cryInspectedInfo.CircleRa.Add(item.Ra);
        //                            }
        //                        }
        //                        break;
        //                    case FitLCInspectParam.JudgeType.圆相切:
        //                        {
        //                            if (fitDatas.Count == 2)
        //                            {
        //                                ppDistance.Dispose();
        //                                HOperatorSet.DistancePp(fitDatas[0].CenterRow, fitDatas[0].CenterCol, fitDatas[1].CenterRow, fitDatas[1].CenterCol, out ppDistance);
        //                                double circleDiff = Math.Abs(fitDatas[0].Ra - fitDatas[1].Ra) - ppDistance;
        //                                cryInspectedInfo.CircleRa.Add(circleDiff);
        //                            }
        //                        }
        //                        break;
        //                    default:
        //                        break;
        //                }

        //                #region 判断结果
        //                if ((judgeParam.JudgeMode & 0x01) != 0)
        //                {
        //                    for (int a = 0; a < cryInspectedInfo.CircleRa.Count; a++)
        //                    {
        //                        if (judgeParam.JudgeDefectArea)
        //                        {
        //                            if (cryInspectedInfo.CircleRa[a] < judgeParam.DistanceMax && cryInspectedInfo.CircleRa[a] > judgeParam.DistanceMin)
        //                            {
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                "第" + a + "项" + CryNG.拟合距离在设定范围内,
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                break;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (cryInspectedInfo.CircleRa[a] >= judgeParam.DistanceMax)
        //                            {
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                "第" + a + "项" + CryNG.拟合距离过长,
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                break;
        //                            }
        //                            else if (cryInspectedInfo.CircleRa[a] < judgeParam.DistanceMin)
        //                            {
        //                                //判为NG
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                "第" + a + "项" + CryNG.拟合距离过短,
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                break;
        //                            }
        //                        }

        //                    }
        //                }
        //                #endregion

        //                cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);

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
        //        measureItemAfRegion.Dispose();
        //        MeasureLineRegion.Dispose();
        //        MeasureLinePoint.Dispose();
        //        MeasureLineRemovePoint.Dispose();
        //        if (inspectParam.CopyImg)
        //        {
        //            ImgCopy.Dispose();
        //        }


        //        imgWidth.Dispose();
        //        imgHeight.Dispose();
        //        MeasureHandle.Dispose();

        //        measureItemRow.Dispose();
        //        measureItemCol.Dispose();
        //        measureItemPhi.Dispose();
        //        measureItemArea.Dispose();
        //        RowEdgeFirst.Dispose();
        //        ColEdgeFirst.Dispose();
        //        AmplitudeFirst.Dispose();
        //        RowEdgeSecond.Dispose();
        //        ColEdgeSecond.Dispose();
        //        AmplitudeSecond.Dispose();
        //        intraDistance.Dispose();
        //        interDistance.Dispose();

        //        RowEdge.Dispose();
        //        ColEdge.Dispose();
        //        Amplitude.Dispose();
        //        distance.Dispose();

        //        measureDist.Dispose();

        //        isEqual.Dispose();
        //        #endregion
        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //    }

        //}


        #endregion

        private void GenCrossRegion(HTuple centerRow, HTuple centerCol, out HObject crossRegion)
        {
            crossRegion = new HObject();
            HObject crossXLD = new HObject();
            HObject itemCrossRegion = new HObject();
            HTuple Rows = new HTuple(), Cols = new HTuple();

            HOperatorSet.GenEmptyObj(out crossXLD);
            HOperatorSet.GenEmptyObj(out crossRegion);
            HOperatorSet.GenEmptyObj(out itemCrossRegion);

            for (int i = 0; i < centerRow.Length; i++)
            {
                crossXLD.Dispose();
                HOperatorSet.GenCrossContourXld(out crossXLD, centerRow[i], centerCol[i], 5, 0.785398);
                Rows.Dispose(); Cols.Dispose();
                HOperatorSet.GetContourXld(crossXLD, out Rows, out Cols);
                itemCrossRegion.Dispose();
                HOperatorSet.GenRegionPolygon(out itemCrossRegion, Rows, Cols);
                HObject tran;
                HOperatorSet.Union2(crossRegion, itemCrossRegion, out tran);
                crossRegion.Dispose();
                crossRegion = tran;
            }


            Rows.Dispose();
            Cols.Dispose();
            crossXLD.Dispose();
            itemCrossRegion.Dispose();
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
                FitLCCryInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject emptyRegion;
           

                HObject pointCountorXlD;
                HObject CircleCountorXLD;

                HObject MeasureLinePoint;
                HObject MeasureLineRemovePoint;
                HObject MeasureLineRegion;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out MeasureLineRemovePoint);
                HOperatorSet.GenEmptyObj(out MeasureLinePoint);
                HOperatorSet.GenEmptyObj(out MeasureLineRegion);
                HOperatorSet.GenEmptyObj(out pointCountorXlD);
                HOperatorSet.GenEmptyObj(out CircleCountorXLD);


          
                HTuple MeasureHandle = new HTuple();
                HTuple measureItemRow = new HTuple(), measureItemCol = new HTuple(), measureItemPhi = new HTuple(), measureItemArea = new HTuple();
                HTuple RowEdgeFirst = new HTuple(), ColEdgeFirst = new HTuple(), AmplitudeFirst = new HTuple();
                HTuple RowEdgeSecond = new HTuple(), ColEdgeSecond = new HTuple(), AmplitudeSecond = new HTuple();
                HTuple intraDistance = new HTuple(), interDistance = new HTuple();

                HTuple RowEdge = new HTuple(), ColEdge = new HTuple(), Amplitude = new HTuple(), distance = new HTuple();

                HTuple FitCircleRow = new HTuple(), FitCircleCol = new HTuple(), FitCircleRa = new HTuple(), FitCircleStartPhi = new HTuple(), FitCircleEndPhi = new HTuple(), FitCirclePointOrder = new HTuple();
                HTuple CircleRa = new HTuple(), CircleRb = new HTuple(), CirclePhi = new HTuple(), CircleRow = new HTuple(), CircleCol = new HTuple(), CircleArea = new HTuple(), CirclePointOrder = new HTuple();
                HTuple ppDistance = new HTuple();

                HTuple measureDist = new HTuple();

                HTuple isEqual = new HTuple();


                List<HObject> measureImg = new List<HObject>();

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
                        cryInspectedInfo = new FitLCCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                        List<FitData> fitDatas = new List<FitData>();

                        MeasureLinePoint.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLinePoint);
                        MeasureLineRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLineRegion);
                        MeasureLineRemovePoint.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLineRemovePoint);
                        measureDist.Dispose();
                        measureDist = new HTuple();

                        foreach (FitPointItem item in inspectParam.fitPointItems)
                        {
                            FitData fitData = new FitData(item.ItemColor);
                            HTuple selectRow = new HTuple(), selectCol = new HTuple();
                            DefectInfo defectInfo_item = new DefectInfo(item.Name + "测量位置");
                            MeasureLinePoint.Dispose();
                            MeasureLinePoint.GenEmptyObj();
                            //测量单项的子项 
                            foreach (FitPointItem.MeasureItem measureItem in item.measureItems)
                            {
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectInfo_item.subDefectInfos.Add(new DefectInfo("测量位置:" + measureItem.Name, measureItem.MeasureRectangle.Clone()));
                                }
                           
                                MeasureHandle.Dispose();
                                HOperatorSet.GenMeasureRectangle2(measureItem.LocaCenterRow, measureItem.LocaCenterColumn, measureItem.Phi, item.Length1, item.Length2, regionParam.ImgWidth, regionParam.ImgHeight, "nearest_neighbor", out MeasureHandle);

                                RowEdge.Dispose(); ColEdge.Dispose(); Amplitude.Dispose(); distance.Dispose();
                                HOperatorSet.MeasurePos(inspectImg[(int)inspectParam.imageType], MeasureHandle, item.Sigma, item.ThresholdValue, item.transition.ToString(), item.pointSelect.ToString(), out RowEdge, out ColEdge, out Amplitude, out distance);
                                if (runMode == RunMode.单颗模式)
                                {
                                    HObject crossRegion;
                                    GenCrossRegion(RowEdge, ColEdge, out crossRegion);
                                    HObject tran;
                                    HOperatorSet.Union2(crossRegion, MeasureLinePoint, out tran);
                                    MeasureLinePoint.Dispose();
                                    MeasureLinePoint = tran;
                                    crossRegion.Dispose();
                                }
                                if (RowEdge.Length > item.PointSelectIndex)
                                {
                                    HTuple tran;
                                    HOperatorSet.TupleConcat(selectRow, RowEdge[item.PointSelectIndex - 1], out tran);
                                    selectRow.Dispose();
                                    selectRow = tran;

                                    HTuple tran1;
                                    HOperatorSet.TupleConcat(selectCol, ColEdge[item.PointSelectIndex - 1], out tran1);
                                    selectCol.Dispose();
                                    selectCol = tran1;
                                }
                                else if (RowEdge.Length > 0)
                                {
                                    HTuple tran;
                                    HOperatorSet.TupleConcat(selectRow, RowEdge[RowEdge.Length - 1], out tran);
                                    selectRow.Dispose();
                                    selectRow = tran;

                                    HTuple tran1;
                                    HOperatorSet.TupleConcat(selectCol, ColEdge[ColEdge.Length - 1], out tran1);
                                    selectCol.Dispose();
                                    selectCol = tran1;
                                }

                            }
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(defectInfo_item);
                                defectInfo_item.subDefectInfos.Add(new DefectInfo("测量点:" + item.Name, MeasureLinePoint.Clone()));
                            }

                            if (selectRow.Length > 3)
                            {

                                HTuple row = selectRow.TupleConcat(selectRow.TupleSelect(0));
                                HTuple col = selectCol.TupleConcat(selectCol.TupleSelect(0));

                                pointCountorXlD.Dispose();
                                HOperatorSet.GenContourPolygonXld(out pointCountorXlD, selectRow.TupleConcat(selectRow.TupleSelect(0)), selectCol.TupleConcat(selectCol.TupleSelect(0)));
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "_点初圆", pointCountorXlD.Clone()));
                                }
                                try
                                {
                                    FitCircleRow.Dispose(); FitCircleCol.Dispose(); FitCircleRa.Dispose(); FitCircleStartPhi.Dispose(); FitCircleEndPhi.Dispose(); FitCirclePointOrder.Dispose();
                                    HOperatorSet.FitCircleContourXld(pointCountorXlD, item.fitCircleMeth.ToString(), -1, 0, item.IgnorePoint, 3, 2, out FitCircleRow, out FitCircleCol, out FitCircleRa, out FitCircleStartPhi, out FitCircleEndPhi, out FitCirclePointOrder);

                                    if (runMode == RunMode.单颗模式)
                                    {
                                        CircleCountorXLD.Dispose();
                                        HOperatorSet.GenCircleContourXld(out CircleCountorXLD, FitCircleRow, FitCircleCol, FitCircleRa, FitCircleStartPhi, FitCircleEndPhi, FitCirclePointOrder, 1);
                                        defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "_拟合圆", CircleCountorXLD.Clone()));
                                    }
                                    fitData.SetData(FitCircleRa, FitCircleRow, FitCircleCol);
                                }
                                catch (Exception ex)
                                {
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo(item.Name + "拟合圆环失败", emptyRegion.Clone()));
                                    }
                                    fitData.SetData(-1, 0, 0);
                                }
                            }
                            else
                            {
                                fitData.SetData(-1, 0, 0);
                            }
                            fitDatas.Add(fitData);
                        }

                        switch (inspectParam.judgeType)
                        {
                            case FitLCInspectParam.JudgeType.圆大小:
                                {
                                    foreach (FitData item in fitDatas)
                                    {
                                        cryInspectedInfo.CircleRa.Add(item.Ra);
                                    }
                                }
                                break;
                            case FitLCInspectParam.JudgeType.圆相切:
                                {
                                    if (fitDatas.Count == 2)
                                    {
                                        ppDistance.Dispose();
                                        HOperatorSet.DistancePp(fitDatas[0].CenterRow, fitDatas[0].CenterCol, fitDatas[1].CenterRow, fitDatas[1].CenterCol, out ppDistance);
                                        double circleDiff = Math.Abs(fitDatas[0].Ra - fitDatas[1].Ra) - ppDistance;
                                        cryInspectedInfo.CircleRa.Add(circleDiff);
                                    }
                                }
                                break;
                            default:
                                break;
                        }
                        JudgeAnalyzeCol(ErrorLocal, regionParam, cryInspectMes[i], commonDatas, cryInspectedInfo, out bool isMethError);

                        #region 判断结果
                        //if ((judgeParam.JudgeMode & 0x01) != 0)
                        //{
                        //    for (int a = 0; a < cryInspectedInfo.CircleRa.Count; a++)
                        //    {
                        //        if (judgeParam.JudgeDefectArea)
                        //        {
                        //            if (cryInspectedInfo.CircleRa[a] < judgeParam.DistanceMax && cryInspectedInfo.CircleRa[a] > judgeParam.DistanceMin)
                        //            {
                        //                cryInspectMes[i].AddNGMes(commonDatas,
                        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                "第" + a + "项" + CryNG.拟合距离在设定范围内,
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                break;
                        //            }
                        //        }
                        //        else
                        //        {
                        //            if (cryInspectedInfo.CircleRa[a] >= judgeParam.DistanceMax)
                        //            {
                        //                cryInspectMes[i].AddNGMes(commonDatas,
                        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                "第" + a + "项" + CryNG.拟合距离过长,
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                break;
                        //            }
                        //            else if (cryInspectedInfo.CircleRa[a] < judgeParam.DistanceMin)
                        //            {
                        //                //判为NG
                        //                cryInspectMes[i].AddNGMes(commonDatas,
                        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                "第" + a + "项" + CryNG.拟合距离过短,
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                break;
                        //            }
                        //        }

                        //    }
                        //}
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
                MeasureLineRegion.Dispose();
                MeasureLinePoint.Dispose();
                MeasureLineRemovePoint.Dispose();
                MeasureHandle.Dispose();

                measureItemRow.Dispose();
                measureItemCol.Dispose();
                measureItemPhi.Dispose();
                measureItemArea.Dispose();
                RowEdgeFirst.Dispose();
                ColEdgeFirst.Dispose();
                AmplitudeFirst.Dispose();
                RowEdgeSecond.Dispose();
                ColEdgeSecond.Dispose();
                AmplitudeSecond.Dispose();
                intraDistance.Dispose();
                interDistance.Dispose();

                RowEdge.Dispose();
                ColEdge.Dispose();
                Amplitude.Dispose();
                distance.Dispose();

                measureDist.Dispose();

                isEqual.Dispose();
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
            if (cryInspectedInfo is FitLCCryInspectedInfo)
            {
                FitLCCryInspectedInfo info = cryInspectedInfo as FitLCCryInspectedInfo;
                List<double> judgeValue = new List<double>(); ;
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
                                isMethError = true;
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
                    isMethError = true;
                }
            }
        }
        List<double> GetJudgeValue(int methTypeIndex, FitLCCryInspectedInfo cryInspectedInfo)
        {

            switch ((MethFitLCMeasureAnalyzeType)methTypeIndex)
            {
                case MethFitLCMeasureAnalyzeType.长度:
                    {
                        return cryInspectedInfo.CircleRa;
                    }
                default:
                    return new List<double>();
            }
        }

        void ChangeOldJudgeParamToNew()
        {
            foreach (var item in judgeParam.AnalyzeItems)
            {
                if (item.AnalyzeName == MethFitLCMeasureAnalyzeType.长度.ToString())
                {
                    item.JudgeMin = judgeParam.DistanceMin;
                    item.JudgeMax = judgeParam.DistanceMax;
                    if ((judgeParam.JudgeMode & 0x01) != 0)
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
    public class FitData
    {
        public FitData(Color color)
        {
            FitColor = color;
        }
        public Color FitColor;

        #region 圆数据
        public double Ra = 0;
        public double CenterRow = 0;
        public double CenterCol = 0;
        #endregion

        public void SetData(double ra,double centerRow,double centerCol)
        {
            this.Ra = ra;
            this.CenterRow = centerRow;
            this.CenterCol = centerCol;
        }
    }

    public class FitLCBaseParam : BaseParam
    {

    }
    public class FitLCInspectParam : InspectParam
    {
        public enum JudgeType
        {
            圆大小,
            圆相切,
        }
      

        [CategoryAttribute("基础参数"), DisplayName("复制图像")]
        public bool CopyImg { get; set; } = true;
        [CategoryAttribute("基础参数"), DisplayName("测量通道")]
        public ImageType imageType { get; set; } = ImageType.黑白;
        [CategoryAttribute("基础参数"), DisplayName("判断方式")]
        public JudgeType judgeType { get; set; } = JudgeType.圆大小;
     
        public List<FitPointItem> fitPointItems = new List<FitPointItem>();

    }
    public class FitLCJudgeParam : JudgeParam
    {
        /// <summary>
        /// 判断开启
        /// </summary>
        public int JudgeMode { get; set; }

        /// <summary>
        /// 距离Max
        /// </summary>
        public double DistanceMax { get; set; } = 50;

        /// <summary>
        /// 距离Min
        /// </summary>
        public double DistanceMin { get; set; } = 10;

        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();

    }



    public class FitPointItem
    {
        #region 枚举
        public enum FitCircleMeth
        {
            algebraic,
            ahuber,
            atukey,
            geometric,
            geohuber,
            geotukey,
        }
        public enum Transition
        {
            all,
            positive,
            negative
        }
        public enum PointSelect
        {
            all,
            first,
            last,
        }
        public enum ResultJudgeType
        {
            全测,
            取均值,
            取中值,
            取差异值,
            取最大值,
            取最小值,
        }
        public enum FitPointType
        {
            线,
            圆,
        }
   
        #endregion
        #region 构造
        public FitPointItem() { }
        public FitPointItem(string name, Color color,FitPointType fitPointType)
        {
            this.Name = name;
            this.ItemColor = color;
            this.fitPointType = fitPointType;
    
        }
        #endregion
        #region 参数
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

        [CategoryAttribute("子项参数"), DisplayName("拟合方式")]
        public FitPointType fitPointType { get; set; } = FitPointType.圆;
        [CategoryAttribute("子项参数"), DisplayName("复制图像")]
        public bool CopyImg { get; set; } = true;
        [CategoryAttribute("子项参数"), DisplayName("测量通道")]
        public ImageType imageType { get; set; } = ImageType.黑白;
        [CategoryAttribute("位置参数"), DisplayName("卡尺数目")]
        public int CailberNum { get; set; } = 8;
        [CategoryAttribute("位置参数"), DisplayName("长度1")]
        public int Length1 { get; set; } = 4;
        [CategoryAttribute("位置参数"), DisplayName("长度2")]
        public int Length2 { get; set; } = 4;
        [CategoryAttribute("位置参数"), DisplayName("测量方向")]
        public string Direct { get; set; } = "outer";


        //测量圆坐标
        public double MeasureCircleRow = 0;
        public double MeasureCircleCol = 0;
        public double MeasureCircleRadius = 0;


        [CategoryAttribute("测量参数"), DisplayName("边缘平滑")]
        public double Sigma { get; set; } = 0.4;
        [CategoryAttribute("测量参数"), DisplayName("差异幅度")]
        public double ThresholdValue { get; set; } = 10;
        [CategoryAttribute("测量参数"), DisplayName("提取极性")]
        public Transition transition { get; set; } = Transition.all;
        [CategoryAttribute("测量参数"), DisplayName("提取点")]
        public PointSelect pointSelect { get; set; } = PointSelect.all;


        [CategoryAttribute("拟合圆参数"), DisplayName("拟合方法")]
        public FitCircleMeth fitCircleMeth { get; set; } = FitCircleMeth.geotukey;
        [CategoryAttribute("拟合圆参数"), DisplayName("拟合点索引")]
        public int PointSelectIndex { get; set; } = 1;
        [CategoryAttribute("拟合圆参数"), DisplayName("忽略数目")]
        public int IgnorePoint { get; set; } = 1;


        public List<MeasureItem> measureItems = new List<MeasureItem>();
        [XmlIgnore]
        public HObject MeasureArea = new HObject();
        #endregion
        #region 方法
        public void GenMeasureArea()
        {
            MeasureArea.Dispose();
            MeasureArea.GenEmptyObj();
            foreach (var item in measureItems)
            {
                item.MeasureRectangle.Dispose();
                HOperatorSet.GenRectangle2(out item.MeasureRectangle, item.LocaCenterRow, item.LocaCenterColumn, item.Phi, Length1, Length2);
                HObject tran1;
                HOperatorSet.Union2(MeasureArea, item.MeasureRectangle, out tran1);
                MeasureArea.Dispose();
                MeasureArea = tran1;
            }
           
        }

        public void GetMeasureCircleArea(out HObject measureRegion)
        {
            measureRegion = new HObject();
            measureRegion.GenEmptyObj();

            HObject circleRegion;
            HOperatorSet.GenCircle(out circleRegion, MeasureCircleRow, MeasureCircleCol, MeasureCircleRadius);
            HObject tran;
            HOperatorSet.ErosionCircle(circleRegion, out tran, 2);
            measureRegion.Dispose();
            HOperatorSet.Difference(circleRegion, tran, out measureRegion);

        
            foreach (var item in measureItems)
            {
                item.MeasureRectangle.Dispose();
                HOperatorSet.GenRectangle2(out item.MeasureRectangle, item.LocaCenterRow, item.LocaCenterColumn, item.Phi, Length1, Length2);
                HObject tran1;
                HOperatorSet.Union2(measureRegion, item.MeasureRectangle, out tran1);
                measureRegion.Dispose();
                measureRegion = tran1;
            }
         
            tran.Dispose();
            circleRegion.Dispose();
        }
        public void ShowDirect(HTuple halconWindow)
        {
            foreach (var item in measureItems)
            {
                if (Direct == "inner")
                {
                    HOperatorSet.DispArrow(halconWindow, item.LocaCenterRow, item.LocaCenterColumn, MeasureCircleRow, MeasureCircleCol, 1);
                }
                else
                {
                    HOperatorSet.DispArrow(halconWindow, MeasureCircleRow, MeasureCircleCol, item.LocaCenterRow, item.LocaCenterColumn, 1);
                }
            }
      
        }
        #endregion
        public class MeasureItem
        {
            public MeasureItem() { }
            public MeasureItem(string name, double centerRow,double centerCol,double phi)
            {
                this.LocaCenterRow = centerRow;
                this.LocaCenterColumn = centerCol;
                this.Phi = phi;
                this.Name = name;
            }
            [CategoryAttribute("测量矩形"), DisplayName("中心点行")]
            public string Name { get; set; } = "";
            [CategoryAttribute("测量矩形"), DisplayName("中心点行")]
            public double LocaCenterRow { get; set; } = 200;
            [CategoryAttribute("测量矩形"), DisplayName("中心点列")]
            public double LocaCenterColumn { get; set; } = 200;
            [CategoryAttribute("测量矩形"), DisplayName("弧度")]
            public double Phi { get; set; } = 3;


            [XmlIgnore]
            public HObject MeasureRectangle = new HObject();

        }
    }

   
    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class FitLCCryInspectedInfo : CryInspectedInfo
    {
        public FitLCCryInspectedInfo(string dieTypeName, string dieName, string regionName, string methsName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName,regionName, methsName, inspectMethType,color)
        {

        }


        [System.ComponentModel.DisplayName("结果差异")]
        public List<double> CircleRa { get; set; } = new List<double>();


    }
    public enum MethFitLCMeasureAnalyzeType
    {
        长度,
    }
}

