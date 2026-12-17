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
    public class Meth_Measure : ICOTInspectMeth,IUnionAnalyzeJudge
    {
        #region 构造方法
        public Meth_Measure(string regionDir, string methName)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.测量检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.测量检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.测量检测 + "_" + methName + "\\" + "BaseParam.xml";
             
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.测量检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.测量检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.测量检测.ToString() + "_" + methName + "初始化失败");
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
        public MeasureBaseParam baseParam = new MeasureBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public MeasureInspectParam inspectParam = new MeasureInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public MeasureJudgeParam judgeParam = new MeasureJudgeParam();

        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;


        #endregion

        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_Measure)
            {
                Meth_Measure Meth = meth as Meth_Measure;
                inspectParam = Meth.inspectParam;
               
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_Measure)
            {
                Meth_Measure Meth = meth as Meth_Measure;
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
                switch ((MethMeasureAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethMeasureAnalyzeType.测量长度:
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
            foreach (var item in inspectParam.measureItems)
            {
                item.MeasureRectangle.Dispose();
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

        public bool InitParam()
        {
            try
            {

                XmlSerializer xsInspect = new XmlSerializer(typeof(MeasureInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(MeasureBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(MeasureJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as MeasureInspectParam;
                        stream.Close();
                    }

                    foreach (MeasureItem item in inspectParam.measureItems)
                    {
                        GenMeasureRec(item);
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
                        judgeParam = xsJudge.Deserialize(stream) as MeasureJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as MeasureBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethMeasureAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethMeasureAnalyzeType));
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
                    if (inspectParam is MeasureInspectParam)
                    {
                        this.inspectParam = inspectParam as MeasureInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is MeasureJudgeParam)
                    {
                        this.judgeParam = judgeParam as MeasureJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is MeasureBaseParam)
                    {
                        this.baseParam = baseParam as MeasureBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(MeasureInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(MeasureJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(MeasureBaseParam));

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

        public bool StartColorInspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        {
            Inspect(imgs, matchResult, regionParam, ref inspectResult, ref  cryInspectMes, ref commonDatas, runMode);
            return true;
        }

        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.测量检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.测量检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.测量检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法:" + InspectMethType.测量检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);
                return false;
            }
        }
        #endregion

        private void Inspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        {
          
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                ///// <summary>
                ///// 检测参数
                ///// </summary>
                MeasureCryInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject emptyRegion;
                HObject measureItemAfRegion;
                HObject ImgCopy;
                HObject MeasureLinePoint;
                HObject MeasureLineRemovePoint;
                HObject MeasureLineRegion;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out measureItemAfRegion);
                HOperatorSet.GenEmptyObj(out MeasureLineRemovePoint);
                HOperatorSet.GenEmptyObj(out MeasureLinePoint);
                HOperatorSet.GenEmptyObj(out MeasureLineRegion);
                HOperatorSet.GenEmptyObj(out ImgCopy);


                HTuple imgWidth = new HTuple();
                HTuple imgHeight = new HTuple();
                HTuple MeasureHandle = new HTuple();
                HTuple measureItemRow = new HTuple(), measureItemCol = new HTuple(), measureItemPhi = new HTuple(), measureItemArea = new HTuple();
                HTuple RowEdgeFirst = new HTuple(), ColEdgeFirst = new HTuple(), AmplitudeFirst = new HTuple();
                HTuple RowEdgeSecond = new HTuple(), ColEdgeSecond = new HTuple(), AmplitudeSecond = new HTuple();
                HTuple intraDistance = new HTuple(), interDistance = new HTuple();

                HTuple RowEdge = new HTuple(), ColEdge = new HTuple(), Amplitude = new HTuple(), distance = new HTuple();
                HTuple measureDist = new HTuple();
                HTuple isEqual = new HTuple();

                imgWidth.Dispose();imgHeight.Dispose();
                HOperatorSet.GetImageSize(imgs[(int)inspectParam.imageType], out imgWidth, out imgHeight);

                if (inspectParam.CopyImg)
                {
                    ImgCopy.Dispose();
                    HOperatorSet.CopyImage(imgs[(int)inspectParam.imageType], out ImgCopy);
                }
                else
                {
                    ImgCopy.Dispose();
                    ImgCopy = imgs[(int)inspectParam.imageType];
                }
                #endregion

                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    //NG的晶粒  在自动模式下直接跳过·不检测，测试模式下还是要检测
                    try
                    {
                        cryInspectedInfo = new MeasureCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                 
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                        MeasureLinePoint.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLinePoint);
                        MeasureLineRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLineRegion);
                        MeasureLineRemovePoint.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLineRemovePoint);
                        measureDist.Dispose();
                        measureDist = new HTuple();

                        foreach (MeasureItem item in inspectParam.measureItems)
                        {
                         
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("测量位置:" + item.Name, item.MeasureRectangle.Clone()));
                            }

                            measureItemArea.Dispose(); measureItemRow.Dispose(); measureItemCol.Dispose();
                            HOperatorSet.AreaCenter(item.MeasureRectangle, out measureItemArea, out measureItemRow, out measureItemCol);
                            double angle = cryInspectMes[i].MatchPhi + item.Phi;
                       
                            MeasureHandle.Dispose();
                            HOperatorSet.GenMeasureRectangle2(measureItemRow, measureItemCol, angle, item.Length1, item.Length2, imgWidth, imgHeight, "nearest_neighbor", out MeasureHandle);

                            switch (item.measureType)
                            {
                                case MeasureItem.MeasureType.边缘对:
                                    {
                                        RowEdgeFirst.Dispose(); RowEdgeSecond.Dispose(); ColEdgeFirst.Dispose(); ColEdgeSecond.Dispose(); AmplitudeFirst.Dispose(); AmplitudeSecond.Dispose(); intraDistance.Dispose(); interDistance.Dispose();
                                        HOperatorSet.MeasurePairs(ImgCopy, MeasureHandle, inspectParam.Sigma, inspectParam.ThresholdValue, inspectParam.transition.ToString(), inspectParam.pointSelect.ToString(),
                                            out RowEdgeFirst, out ColEdgeFirst, out AmplitudeFirst, out RowEdgeSecond, out ColEdgeSecond, out AmplitudeSecond, out intraDistance, out interDistance);

                                        if (runMode == RunMode.单颗模式)
                                        {
                                            HObject crossRegion1, crossRegion2;
                                            GenCrossRegion(RowEdgeFirst, ColEdgeFirst, out crossRegion1);
                                            GenCrossRegion(RowEdgeSecond, ColEdgeSecond, out crossRegion2);
                                            HObject crossRegion;
                                            HOperatorSet.Union2(crossRegion1, crossRegion2, out crossRegion);
                                            HObject tran;
                                            HOperatorSet.Union2(crossRegion, MeasureLinePoint, out tran);
                                            MeasureLinePoint.Dispose();
                                            MeasureLinePoint = tran;

                                            crossRegion1.Dispose();
                                            crossRegion2.Dispose();
                                            crossRegion.Dispose();
                                        }

                                        if (item.GetMaxDistancePair)
                                        {
                                            if (intraDistance.Length>0)
                                            {
                                                HTuple max;
                                                max = intraDistance.TupleMax();
                                                intraDistance.Dispose();
                                                intraDistance = max;
                                            }
                                        
                                        }

                                        if (intraDistance.Length > 0)
                                        {
                                            if (intraDistance.Length > 1 )
                                            {
                                                HTuple sum;
                                                HOperatorSet.TupleSum(intraDistance, out sum);
                                                HTuple tran;
                                                HOperatorSet.TupleConcat(measureDist, sum, out tran);
                                                measureDist.Dispose();
                                                measureDist = tran;
                                                cryInspectedInfo.MeasureDist.Add(sum);
                                                sum.Dispose();
                                            }
                                            else 
                                            {
                                                HTuple tran;
                                                HOperatorSet.TupleConcat(measureDist, intraDistance, out tran);
                                                measureDist.Dispose();
                                                measureDist = tran;
                                                cryInspectedInfo.MeasureDist.Add(intraDistance);
                                            }
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                for (int b = 0; b < intraDistance.Length; b++)
                                                {
                                                    HObject line;
                                                    HOperatorSet.GenRegionLine(out line, RowEdgeFirst[b], ColEdgeFirst[b], RowEdgeSecond[b], ColEdgeSecond[b]);
                                                    HObject tran;
                                                    HOperatorSet.Union2(line, MeasureLineRegion, out tran);
                                                    MeasureLineRegion.Dispose();
                                                    MeasureLineRegion = tran;
                                                    line.Dispose();
                                                }
                                            }
                                        }
                                        else
                                        {
                                            cryInspectedInfo.MeasureDist.Add(0);
                                            HTuple tran;
                                            HOperatorSet.TupleConcat(measureDist, 0, out tran);
                                            measureDist.Dispose();
                                            measureDist = tran;
                                        }
                                    }
                                    break;
                                case MeasureItem.MeasureType.边缘点:
                                    {
                                        RowEdge.Dispose(); ColEdge.Dispose(); Amplitude.Dispose(); distance.Dispose();
                                        HOperatorSet.MeasurePos(ImgCopy, MeasureHandle, inspectParam.Sigma, inspectParam.ThresholdValue, inspectParam.transition.ToString(), inspectParam.pointSelect.ToString(),
                                            out RowEdge, out ColEdge, out Amplitude, out distance);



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
                                        for (int a = 0; a < item.RemoveDistanceCount; a++)
                                        {
                                            if (distance.Length > 2)
                                            {
                                                HTuple distRemove;
                                                distRemove = distance.TupleRemove(0);
                                                distance.Dispose();
                                                distance = distRemove.TupleRemove(distRemove.Length - 1);
                                                distRemove.Dispose();
                                                if (RowEdge.Length > 2)
                                                {
                                                    HTuple rowRemove;
                                                    rowRemove = RowEdge.TupleRemove(0);
                                                    RowEdge.Dispose();
                                                    RowEdge = rowRemove.TupleRemove(rowRemove.Length - 1);
                                                    rowRemove.Dispose();
                                                }
                                                if (ColEdge.Length > 2)
                                                {
                                                    HTuple colRemove;
                                                    colRemove = ColEdge.TupleRemove(0);
                                                    ColEdge.Dispose();
                                                    ColEdge = colRemove.TupleRemove(colRemove.Length - 1);
                                                    colRemove.Dispose();
                                                }
                                                if (Amplitude.Length > 2)
                                                {
                                                    HTuple ampRemove;
                                                    ampRemove = Amplitude.TupleRemove(0);
                                                    Amplitude.Dispose();
                                                    Amplitude= ampRemove.TupleRemove(ampRemove.Length - 1);
                                                    ampRemove.Dispose();
                                                }
                                            }
                                            else
                                            {
                                                continue;
                                            }
                                          
                                        }

                                        if (runMode == RunMode.单颗模式)
                                        {
                                            HObject crossRegion;
                                            GenCrossRegion(RowEdge, ColEdge, out crossRegion);
                                            HObject tran;
                                            HOperatorSet.Union2(crossRegion, MeasureLineRemovePoint, out tran);
                                            MeasureLineRemovePoint.Dispose();
                                            MeasureLineRemovePoint = tran;
                                            crossRegion.Dispose();
                                        }


                                        if (distance.Length > 0)
                                        {
                                            if (distance.Length > 1)
                                            {
                                                HTuple sum;
                                                HOperatorSet.TupleSum(distance, out sum);
                                                HTuple tran;
                                                HOperatorSet.TupleConcat(measureDist, sum, out tran);
                                                measureDist.Dispose();
                                                measureDist = tran;
                                                cryInspectedInfo.MeasureDist.Add(sum);
                                                sum.Dispose();
                                            }
                                            else
                                            {
                                                HTuple tran;
                                                HOperatorSet.TupleConcat(measureDist, distance, out tran);
                                                measureDist.Dispose();
                                                measureDist = tran;
                                                cryInspectedInfo.MeasureDist.Add(distance);
                                            }
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                for (int b = 0; b < distance.Length; b++)
                                                {
                                                    HObject line;
                                                    HOperatorSet.GenRegionLine(out line, RowEdge[b], ColEdge[b], RowEdge[b + 1], ColEdge[b + 1]);
                                                    HObject tran;
                                                    HOperatorSet.Union2(line, MeasureLineRegion, out tran);
                                                    MeasureLineRegion.Dispose();
                                                    MeasureLineRegion = tran;
                                                    line.Dispose();
                                                }
                                            }
                                        }
                                        else
                                        {
                                            cryInspectedInfo.MeasureDist.Add(0);
                                            HTuple tran;
                                            HOperatorSet.TupleConcat(measureDist, 0, out tran);
                                            measureDist.Dispose();
                                            measureDist = tran;
                                        }

                                    }
                                    break;
                            }

                          
                        }
                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("测量点:", MeasureLinePoint.Clone()));
                            defectMethInfo.defectInfos.Add(new DefectInfo("测量移除点:", MeasureLineRemovePoint.Clone()));
                            defectMethInfo.defectInfos.Add(new DefectInfo("测量线:", MeasureLineRegion.Clone()));
                        }

                        double judgeLength = 0;

                        switch (inspectParam.resultJudgeType)
                        {
                            case MeasureInspectParam.ResultJudgeType.全测:
                                break;
                            case MeasureInspectParam.ResultJudgeType.取均值:
                                judgeLength = cryInspectedInfo.MeasureDist.Average();
                                cryInspectedInfo.MeasureDist.Insert(0, judgeLength);
                                break;
                            case MeasureInspectParam.ResultJudgeType.取中值:
                                judgeLength = measureDist.TupleMedian();
                                cryInspectedInfo.MeasureDist.Insert(0, judgeLength);
                                break;
                            case MeasureInspectParam.ResultJudgeType.取差异值:
                                double lengthMax = measureDist.TupleMax();
                                double lengthMin = measureDist.TupleMin();
                                judgeLength = lengthMax - lengthMin;
                                cryInspectedInfo.MeasureDist.Insert(0, judgeLength);
                                break;
                            case MeasureInspectParam.ResultJudgeType.取最大值:
                                judgeLength = measureDist.TupleMax();
                                cryInspectedInfo.MeasureDist.Insert(0, judgeLength);
                                break;
                            case MeasureInspectParam.ResultJudgeType.取最小值:
                                judgeLength = measureDist.TupleMin();
                                cryInspectedInfo.MeasureDist.Insert(0, judgeLength);
                                break;
                            default:
                                break;
                        }


                        switch (inspectParam.resultJudgeType)
                        {
                            case MeasureInspectParam.ResultJudgeType.全测:
                                #region 瑕疵判断
                                bool IsNG = false;
                                //测量长度判断
                                if ((judgeParam.JudgeMode & 0x01) != 0)
                                {
                                    for (int a = 0; a < cryInspectedInfo.MeasureDist.Count; a++)
                                    {  
                                        if(!inspectParam.DelZero)
                                        {
                                            if (judgeParam.JudgeDefectArea)
                                            {
                                                if (cryInspectedInfo.MeasureDist[a] < judgeParam.DistanceMax && cryInspectedInfo.MeasureDist[a] > judgeParam.DistanceMin)
                                                {
                                                    cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                                    "第" + a + "项" + CryNG.测量距离在设定范围内.ToString(),
                                                    baseParam.MethNGBin,
                                                    regionParam.RegionColor.ToArgb(),
                                                    commonDatas.CurrentResultDataType);
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                if (cryInspectedInfo.MeasureDist[a] >= judgeParam.DistanceMax)
                                                {
                                                    cryInspectMes[i].AddNGMes(commonDatas,
                                                     commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                                    "第" + a + "项" + CryNG.测量距离过长.ToString(),
                                                    baseParam.MethNGBin,
                                                    regionParam.RegionColor.ToArgb(),
                                                    commonDatas.CurrentResultDataType);
                                                    if (runMode != RunMode.自动模式)
                                                    {
                                                        HObject tran;
                                                        HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, MeasureLineRegion, out tran);
                                                        cryInspectMes[i].CryDefectArea.Dispose();
                                                        cryInspectMes[i].CryDefectArea = tran;
                                                      
                                                    }
                                                    IsNG = true;
                                                    break;
                                                }
                                                else if (cryInspectedInfo.MeasureDist[a] < judgeParam.DistanceMin)
                                                {
                                                    //判为NG
                                                    cryInspectMes[i].AddNGMes(commonDatas,
                                                     commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                                    "第" + a + "项" + CryNG.测量距离过短.ToString(),
                                                    baseParam.MethNGBin,
                                                    regionParam.RegionColor.ToArgb(),
                                                    commonDatas.CurrentResultDataType);
                                                    if (runMode != RunMode.自动模式)
                                                    {
                                                        HObject tran;
                                                        HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, MeasureLineRegion, out tran);
                                                        cryInspectMes[i].CryDefectArea.Dispose();
                                                        cryInspectMes[i].CryDefectArea = tran;
                                                    }
                                                    IsNG = true;
                                                    break;
                                                }
                                            }
                                           
                                        }
                                        else
                                        {
                                            if(cryInspectedInfo.MeasureDist[a] !=0)
                                            {
                                                if (judgeParam.JudgeDefectArea)
                                                {
                                                    if (cryInspectedInfo.MeasureDist[a] < judgeParam.DistanceMax && cryInspectedInfo.MeasureDist[a] > judgeParam.DistanceMin)
                                                    {
                                                        cryInspectMes[i].AddNGMes(commonDatas,
                                                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                                        "第" + a + "项" + CryNG.测量距离在设定范围内.ToString(),
                                                        baseParam.MethNGBin,
                                                        regionParam.RegionColor.ToArgb(),
                                                        commonDatas.CurrentResultDataType);
                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    if (cryInspectedInfo.MeasureDist[a] >= judgeParam.DistanceMax)
                                                    {
                                                        cryInspectMes[i].AddNGMes(commonDatas,
                                                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                                        "第" + a + "项" + CryNG.测量距离过长.ToString(),
                                                        baseParam.MethNGBin,
                                                        regionParam.RegionColor.ToArgb(),
                                                        commonDatas.CurrentResultDataType);
                                                        if (runMode != RunMode.自动模式)
                                                        {
                                                            HObject tran;
                                                            HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, MeasureLineRegion, out tran);
                                                            cryInspectMes[i].CryDefectArea.Dispose();
                                                            cryInspectMes[i].CryDefectArea = tran;
                                                        }
                                                        IsNG = true;
                                                        break;
                                                    }
                                                    else if (cryInspectedInfo.MeasureDist[a] < judgeParam.DistanceMin)
                                                    {
                                                        //判为NG
                                                        cryInspectMes[i].AddNGMes(commonDatas,
                                                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                                        "第" + a + "项" + CryNG.测量距离过短.ToString(),
                                                        baseParam.MethNGBin,
                                                        regionParam.RegionColor.ToArgb(),
                                                        commonDatas.CurrentResultDataType);
                                                        if (runMode != RunMode.自动模式)
                                                        {
                                                            HObject tran;
                                                            HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, MeasureLineRegion, out tran);
                                                            cryInspectMes[i].CryDefectArea.Dispose();
                                                            cryInspectMes[i].CryDefectArea = tran;
                                                        }
                                                        IsNG = true;
                                                        break;
                                                    }
                                                }
                                          
                                            }
                                      
                                        }
                                       
                                    }

                                }
                                if (IsNG)
                                {
                                    break;
                                }
                                #endregion
                                break;
                            case MeasureInspectParam.ResultJudgeType.取均值:
                                #region 瑕疵判断
                                if ((judgeParam.JudgeMode & 0x01) != 0)
                                {
                                    if (judgeParam.JudgeDefectArea)
                                    {
                                        if (judgeLength < judgeParam.DistanceMax && judgeLength > judgeParam.DistanceMin)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "平均值" + CryNG.测量距离在设定范围内.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (judgeLength >= judgeParam.DistanceMax)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "平均值" + CryNG.测量距离过长.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                        else if (judgeLength < judgeParam.DistanceMin)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "平均值" + CryNG.测量距离过短.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                    }
                                   
                                }
                                #endregion
                                break;
                            case MeasureInspectParam.ResultJudgeType.取中值:
                                #region 瑕疵判断
                                if ((judgeParam.JudgeMode & 0x01) != 0)
                                {
                                    if (judgeParam.JudgeDefectArea)
                                    {
                                        if (judgeLength < judgeParam.DistanceMax && judgeLength > judgeParam.DistanceMin)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "中值" + CryNG.测量距离在设定范围内.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (judgeLength >= judgeParam.DistanceMax)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "中值" + CryNG.测量距离过长.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                        else if (judgeLength < judgeParam.DistanceMin)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "中值" + CryNG.测量距离过短.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                    }
                                   
                                }
                                #endregion
                                break;
                            case MeasureInspectParam.ResultJudgeType.取差异值:
                                #region 瑕疵判断
                                if ((judgeParam.JudgeMode & 0x01) != 0)
                                {
                                    if (judgeParam.JudgeDefectArea)
                                    {
                                        if (judgeLength < judgeParam.DistanceMax && judgeLength > judgeParam.DistanceMin)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "差异值" + CryNG.测量距离在设定范围内.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (judgeLength >= judgeParam.DistanceMax)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "差异值" + CryNG.测量距离过长.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                        else if (judgeLength < judgeParam.DistanceMin)
                                        {
                                            //判为NG
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "差异值" + CryNG.测量距离过短.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                    }
                                
                                }
                                #endregion
                                break;
                            case MeasureInspectParam.ResultJudgeType.取最大值:
                                #region 瑕疵判断
                                if ((judgeParam.JudgeMode & 0x01) != 0)
                                {
                                    if (judgeParam.JudgeDefectArea)
                                    {
                                        if (judgeLength < judgeParam.DistanceMax && judgeLength > judgeParam.DistanceMin)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "最大值" + CryNG.测量距离在设定范围内.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (judgeLength >= judgeParam.DistanceMax)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "最大值" + CryNG.测量距离过长.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                        else if (judgeLength < judgeParam.DistanceMin)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "最大值" + CryNG.测量距离过短.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                    }
                                   
                                }
                                #endregion
                                break;
                            case MeasureInspectParam.ResultJudgeType.取最小值:
                                #region 瑕疵判断
                                if ((judgeParam.JudgeMode & 0x01) != 0)
                                {
                                    if (judgeParam.JudgeDefectArea)
                                    {
                                        if (judgeLength < judgeParam.DistanceMax && judgeLength > judgeParam.DistanceMin)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "最小值" + CryNG.测量距离在设定范围内.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (judgeLength >= judgeParam.DistanceMax)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "最小值" + CryNG.测量距离过长.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                        else if (judgeLength < judgeParam.DistanceMin)
                                        {
                                            cryInspectMes[i].AddNGMes(commonDatas,
                                             commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                            "最小值" + CryNG.测量距离过短.ToString(),
                                            baseParam.MethNGBin,
                                            regionParam.RegionColor.ToArgb(),
                                            commonDatas.CurrentResultDataType);
                                            break;
                                        }
                                    }
                                   
                                }
                                #endregion
                                break;
                            default:
                                break;
                        }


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
                    catch (Exception ex )
                    {
                        cryInspectMes[i].AddNGMes(commonDatas,
                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        cryInspectMes[i].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        999,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);
                    }
                }

                #region 变量释放
                emptyRegion.Dispose();
                measureItemAfRegion.Dispose();
                MeasureLineRegion.Dispose();
                MeasureLinePoint.Dispose();
                MeasureLineRemovePoint.Dispose();
                if (inspectParam.CopyImg)
                {
                    ImgCopy.Dispose();
                }
              

                imgWidth.Dispose();
                imgHeight.Dispose();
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

        private void GenCrossRegion(HTuple centerRow,HTuple centerCol,out  HObject crossRegion)
        {
            crossRegion = new HObject();
            HObject crossXLD = new HObject();
            HObject itemCrossRegion = new HObject();
            HTuple Rows=new HTuple(), Cols=new HTuple();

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

        private void GenMeasureRec(MeasureItem measureItem)
        {
            measureItem.MeasureRectangle.Dispose();
            HOperatorSet.GenRectangle2(out measureItem.MeasureRectangle, measureItem.LocaCenterRow, measureItem.LocaCenterColumn, measureItem.Phi, measureItem.Length1, measureItem.Length2);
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
                MeasureCryInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject emptyRegion;
                HObject measureItemAfRegion;
                HObject ImgCopy;
                HObject MeasureLinePoint;
                HObject MeasureLineRemovePoint;
                HObject MeasureLineRegion;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out measureItemAfRegion);
                HOperatorSet.GenEmptyObj(out MeasureLineRemovePoint);
                HOperatorSet.GenEmptyObj(out MeasureLinePoint);
                HOperatorSet.GenEmptyObj(out MeasureLineRegion);

          
                HTuple MeasureHandle = new HTuple();
                HTuple measureItemRow = new HTuple(), measureItemCol = new HTuple(), measureItemPhi = new HTuple(), measureItemArea = new HTuple();
                HTuple RowEdgeFirst = new HTuple(), ColEdgeFirst = new HTuple(), AmplitudeFirst = new HTuple();
                HTuple RowEdgeSecond = new HTuple(), ColEdgeSecond = new HTuple(), AmplitudeSecond = new HTuple();
                HTuple intraDistance = new HTuple(), interDistance = new HTuple();

                HTuple RowEdge = new HTuple(), ColEdge = new HTuple(), Amplitude = new HTuple(), distance = new HTuple();
                HTuple measureDist = new HTuple();
                HTuple isEqual = new HTuple();
                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;
                string ErrorLocal = commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                List<HObject> inspectImg;

                #endregion

                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    //NG的晶粒  在自动模式下直接跳过·不检测，测试模式下还是要检测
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
                        cryInspectedInfo = new MeasureCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
          
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                        MeasureLinePoint.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLinePoint);
                        MeasureLineRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLineRegion);
                        MeasureLineRemovePoint.Dispose();
                        HOperatorSet.GenEmptyObj(out MeasureLineRemovePoint);
                        measureDist.Dispose();
                        measureDist = new HTuple();

                        foreach (MeasureItem item in inspectParam.measureItems)
                        {
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("测量位置:" + item.Name, item.MeasureRectangle.Clone()));
                            }

                            MeasureHandle.Dispose();
                            HOperatorSet.GenMeasureRectangle2(item.LocaCenterRow, item.LocaCenterColumn, item.Phi, item.Length1, item.Length2, regionParam.ImgWidth, regionParam.ImgHeight, "nearest_neighbor", out MeasureHandle);

                            switch (item.measureType)
                            {
                                case MeasureItem.MeasureType.边缘对:
                                    {
                                        RowEdgeFirst.Dispose(); RowEdgeSecond.Dispose(); ColEdgeFirst.Dispose(); ColEdgeSecond.Dispose(); AmplitudeFirst.Dispose(); AmplitudeSecond.Dispose(); intraDistance.Dispose(); interDistance.Dispose();
                                        HOperatorSet.MeasurePairs(inspectImg[(int)inspectParam.imageType], MeasureHandle, inspectParam.Sigma, inspectParam.ThresholdValue, inspectParam.transition.ToString(), inspectParam.pointSelect.ToString(),
                                            out RowEdgeFirst, out ColEdgeFirst, out AmplitudeFirst, out RowEdgeSecond, out ColEdgeSecond, out AmplitudeSecond, out intraDistance, out interDistance);

                                        if (runMode == RunMode.单颗模式)
                                        {
                                            HObject crossRegion1, crossRegion2;
                                            GenCrossRegion(RowEdgeFirst, ColEdgeFirst, out crossRegion1);
                                            GenCrossRegion(RowEdgeSecond, ColEdgeSecond, out crossRegion2);
                                            HObject crossRegion;
                                            HOperatorSet.Union2(crossRegion1, crossRegion2, out crossRegion);
                                            HObject tran;
                                            HOperatorSet.Union2(crossRegion, MeasureLinePoint, out tran);
                                            MeasureLinePoint.Dispose();
                                            MeasureLinePoint = tran;

                                            crossRegion1.Dispose();
                                            crossRegion2.Dispose();
                                            crossRegion.Dispose();
                                        }

                                        if (item.GetMaxDistancePair)
                                        {
                                            if (intraDistance.Length > 0)
                                            {
                                                HTuple max;
                                                max = intraDistance.TupleMax();
                                                intraDistance.Dispose();
                                                intraDistance = max;
                                            }

                                        }

                                        if (intraDistance.Length > 0)
                                        {
                                            if (intraDistance.Length > 1)
                                            {
                                                HTuple sum;
                                                HOperatorSet.TupleSum(intraDistance, out sum);
                                                HTuple tran;
                                                HOperatorSet.TupleConcat(measureDist, sum, out tran);
                                                measureDist.Dispose();
                                                measureDist = tran;
                                                cryInspectedInfo.MeasureDist.Add(sum);
                                                sum.Dispose();
                                            }
                                            else
                                            {
                                                HTuple tran;
                                                HOperatorSet.TupleConcat(measureDist, intraDistance, out tran);
                                                measureDist.Dispose();
                                                measureDist = tran;
                                                cryInspectedInfo.MeasureDist.Add(intraDistance);
                                            }
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                for (int b = 0; b < intraDistance.Length; b++)
                                                {
                                                    HObject line;
                                                    HOperatorSet.GenRegionLine(out line, RowEdgeFirst[b], ColEdgeFirst[b], RowEdgeSecond[b], ColEdgeSecond[b]);
                                                    HObject tran;
                                                    HOperatorSet.Union2(line, MeasureLineRegion, out tran);
                                                    MeasureLineRegion.Dispose();
                                                    MeasureLineRegion = tran;
                                                    line.Dispose();
                                                }
                                            }
                                        }
                                        else
                                        {
                                            cryInspectedInfo.MeasureDist.Add(0);
                                            HTuple tran;
                                            HOperatorSet.TupleConcat(measureDist, 0, out tran);
                                            measureDist.Dispose();
                                            measureDist = tran;
                                        }
                                    }
                                    break;
                                case MeasureItem.MeasureType.边缘点:
                                    {
                                        RowEdge.Dispose(); ColEdge.Dispose(); Amplitude.Dispose(); distance.Dispose();
                                        HOperatorSet.MeasurePos(inspectImg[(int)inspectParam.imageType], MeasureHandle, inspectParam.Sigma, inspectParam.ThresholdValue, inspectParam.transition.ToString(), inspectParam.pointSelect.ToString(),
                                            out RowEdge, out ColEdge, out Amplitude, out distance);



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
                                        for (int a = 0; a < item.RemoveDistanceCount; a++)
                                        {
                                            if (distance.Length > 2)
                                            {
                                                HTuple distRemove;
                                                distRemove = distance.TupleRemove(0);
                                                distance.Dispose();
                                                distance = distRemove.TupleRemove(distRemove.Length - 1);
                                                distRemove.Dispose();
                                                if (RowEdge.Length > 2)
                                                {
                                                    HTuple rowRemove;
                                                    rowRemove = RowEdge.TupleRemove(0);
                                                    RowEdge.Dispose();
                                                    RowEdge = rowRemove.TupleRemove(rowRemove.Length - 1);
                                                    rowRemove.Dispose();
                                                }
                                                if (ColEdge.Length > 2)
                                                {
                                                    HTuple colRemove;
                                                    colRemove = ColEdge.TupleRemove(0);
                                                    ColEdge.Dispose();
                                                    ColEdge = colRemove.TupleRemove(colRemove.Length - 1);
                                                    colRemove.Dispose();
                                                }
                                                if (Amplitude.Length > 2)
                                                {
                                                    HTuple ampRemove;
                                                    ampRemove = Amplitude.TupleRemove(0);
                                                    Amplitude.Dispose();
                                                    Amplitude = ampRemove.TupleRemove(ampRemove.Length - 1);
                                                    ampRemove.Dispose();
                                                }
                                            }
                                            else
                                            {
                                                continue;
                                            }

                                        }

                                        if (runMode == RunMode.单颗模式)
                                        {
                                            HObject crossRegion;
                                            GenCrossRegion(RowEdge, ColEdge, out crossRegion);
                                            HObject tran;
                                            HOperatorSet.Union2(crossRegion, MeasureLineRemovePoint, out tran);
                                            MeasureLineRemovePoint.Dispose();
                                            MeasureLineRemovePoint = tran;
                                            crossRegion.Dispose();
                                        }


                                        if (distance.Length > 0)
                                        {
                                            if (distance.Length > 1)
                                            {
                                                HTuple sum;
                                                HOperatorSet.TupleSum(distance, out sum);
                                                HTuple tran;
                                                HOperatorSet.TupleConcat(measureDist, sum, out tran);
                                                measureDist.Dispose();
                                                measureDist = tran;
                                                cryInspectedInfo.MeasureDist.Add(sum);
                                                sum.Dispose();
                                            }
                                            else
                                            {
                                                HTuple tran;
                                                HOperatorSet.TupleConcat(measureDist, distance, out tran);
                                                measureDist.Dispose();
                                                measureDist = tran;
                                                cryInspectedInfo.MeasureDist.Add(distance);
                                            }
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                for (int b = 0; b < distance.Length; b++)
                                                {
                                                    HObject line;
                                                    HOperatorSet.GenRegionLine(out line, RowEdge[b], ColEdge[b], RowEdge[b + 1], ColEdge[b + 1]);
                                                    HObject tran;
                                                    HOperatorSet.Union2(line, MeasureLineRegion, out tran);
                                                    MeasureLineRegion.Dispose();
                                                    MeasureLineRegion = tran;
                                                    line.Dispose();
                                                }
                                            }
                                        }
                                        else
                                        {
                                            cryInspectedInfo.MeasureDist.Add(0);
                                            HTuple tran;
                                            HOperatorSet.TupleConcat(measureDist, 0, out tran);
                                            measureDist.Dispose();
                                            measureDist = tran;
                                        }

                                    }
                                    break;
                            }


                        }
                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("测量点:", MeasureLinePoint.Clone()));
                            defectMethInfo.defectInfos.Add(new DefectInfo("测量移除点:", MeasureLineRemovePoint.Clone()));
                            defectMethInfo.defectInfos.Add(new DefectInfo("测量线:", MeasureLineRegion.Clone()));
                        }

                        double judgeLength = 0;

                        switch (inspectParam.resultJudgeType)
                        {
                            case MeasureInspectParam.ResultJudgeType.全测:
                                break;
                            case MeasureInspectParam.ResultJudgeType.取均值:
                                judgeLength = cryInspectedInfo.MeasureDist.Average();
                             
                                cryInspectedInfo.MeasureDist.Insert(0, judgeLength);
                                break;
                            case MeasureInspectParam.ResultJudgeType.取中值:
                                judgeLength = measureDist.TupleMedian();
                                cryInspectedInfo.MeasureDist.Insert(0, judgeLength);
                                break;
                            case MeasureInspectParam.ResultJudgeType.取差异值:
                                double lengthMax = measureDist.TupleMax();
                                double lengthMin = measureDist.TupleMin();
                                judgeLength = lengthMax - lengthMin;
                                cryInspectedInfo.MeasureDist.Insert(0, judgeLength);
                                break;
                            case MeasureInspectParam.ResultJudgeType.取最大值:
                                judgeLength = measureDist.TupleMax();
                                cryInspectedInfo.MeasureDist.Insert(0, judgeLength);
                                break;
                            case MeasureInspectParam.ResultJudgeType.取最小值:
                                judgeLength = measureDist.TupleMin();
                                cryInspectedInfo.MeasureDist.Insert(0, judgeLength);
                                break;
                            default:
                                break;
                        }
                        cryInspectedInfo.SpecialJudgeValue = judgeLength;
                        JudgeAnalyzeCol(ErrorLocal, regionParam, cryInspectMes[i], commonDatas, cryInspectedInfo, out bool isMethError);

                        #region 判断
                        //switch (inspectParam.resultJudgeType)
                        //{
                        //    case MeasureInspectParam.ResultJudgeType.全测:
                        //        #region 瑕疵判断
                        //        bool IsNG = false;
                        //        //测量长度判断
                        //        if ((judgeParam.JudgeMode & 0x01) != 0)
                        //        {
                        //            for (int a = 0; a < cryInspectedInfo.MeasureDist.Count; a++)
                        //            {
                        //                if (!inspectParam.DelZero)
                        //                {
                        //                    if (judgeParam.JudgeDefectArea)
                        //                    {
                        //                        if (cryInspectedInfo.MeasureDist[a] < judgeParam.DistanceMax && cryInspectedInfo.MeasureDist[a] > judgeParam.DistanceMin)
                        //                        {
                        //                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                            "第" + a + "项" + CryNG.测量距离在设定范围内.ToString(),
                        //                            baseParam.MethNGBin,
                        //                            regionParam.RegionColor.ToArgb(),
                        //                            commonDatas.CurrentResultDataType));
                        //                            break;
                        //                        }
                        //                    }
                        //                    else
                        //                    {
                        //                        if (cryInspectedInfo.MeasureDist[a] >= judgeParam.DistanceMax)
                        //                        {
                        //                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                            "第" + a + "项" + CryNG.测量距离过长.ToString(),
                        //                            baseParam.MethNGBin,
                        //                            regionParam.RegionColor.ToArgb(),
                        //                            commonDatas.CurrentResultDataType));
                        //                            if (runMode != RunMode.自动模式)
                        //                            {

                        //                                HObject tran;
                        //                                HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, MeasureLineRegion, out tran);
                        //                                cryInspectMes[i].CryDefectArea.Dispose();
                        //                                cryInspectMes[i].CryDefectArea = tran;
                        //                            }
                        //                            IsNG = true;
                        //                            break;
                        //                        }
                        //                        else if (cryInspectedInfo.MeasureDist[a] < judgeParam.DistanceMin)
                        //                        {
                        //                            //判为NG
                        //                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                            "第" + a + "项" + CryNG.测量距离过短.ToString(),
                        //                            baseParam.MethNGBin,
                        //                            regionParam.RegionColor.ToArgb(),
                        //                            commonDatas.CurrentResultDataType));
                        //                            if (runMode != RunMode.自动模式)
                        //                            {

                        //                                HObject tran;
                        //                                HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, MeasureLineRegion, out tran);
                        //                                cryInspectMes[i].CryDefectArea.Dispose();
                        //                                cryInspectMes[i].CryDefectArea = tran;
                        //                            }
                        //                            IsNG = true;
                        //                            break;
                        //                        }
                        //                    }

                        //                }
                        //                else
                        //                {
                        //                    if (cryInspectedInfo.MeasureDist[a] != 0)
                        //                    {
                        //                        if (judgeParam.JudgeDefectArea)
                        //                        {
                        //                            if (cryInspectedInfo.MeasureDist[a] < judgeParam.DistanceMax && cryInspectedInfo.MeasureDist[a] > judgeParam.DistanceMin)
                        //                            {
                        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                                "第" + a + "项" + CryNG.测量距离在设定范围内.ToString(),
                        //                                baseParam.MethNGBin,
                        //                                regionParam.RegionColor.ToArgb(),
                        //                                commonDatas.CurrentResultDataType));
                        //                                break;
                        //                            }
                        //                        }
                        //                        else
                        //                        {
                        //                            if (cryInspectedInfo.MeasureDist[a] >= judgeParam.DistanceMax)
                        //                            {
                        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                                "第" + a + "项" + CryNG.测量距离过长.ToString(),
                        //                                baseParam.MethNGBin,
                        //                                regionParam.RegionColor.ToArgb(),
                        //                                commonDatas.CurrentResultDataType));
                        //                                if (runMode != RunMode.自动模式)
                        //                                {

                        //                                    HObject tran;
                        //                                    HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, MeasureLineRegion, out tran);
                        //                                    cryInspectMes[i].CryDefectArea.Dispose();
                        //                                    cryInspectMes[i].CryDefectArea = tran;
                        //                                }
                        //                                IsNG = true;
                        //                                break;
                        //                            }
                        //                            else if (cryInspectedInfo.MeasureDist[a] < judgeParam.DistanceMin)
                        //                            {
                        //                                //判为NG
                        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                                "第" + a + "项" + CryNG.测量距离过短.ToString(),
                        //                                baseParam.MethNGBin,
                        //                                regionParam.RegionColor.ToArgb(),
                        //                                commonDatas.CurrentResultDataType));
                        //                                if (runMode != RunMode.自动模式)
                        //                                {
                        //                                    HObject tran;
                        //                                    HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, MeasureLineRegion, out tran);
                        //                                    cryInspectMes[i].CryDefectArea.Dispose();
                        //                                    cryInspectMes[i].CryDefectArea = tran;
                        //                                }
                        //                                IsNG = true;
                        //                                break;
                        //                            }
                        //                        }

                        //                    }

                        //                }

                        //            }

                        //        }
                        //        if (IsNG)
                        //        {
                        //            break;
                        //        }
                        //        #endregion
                        //        break;
                        //    case MeasureInspectParam.ResultJudgeType.取均值:
                        //        #region 瑕疵判断
                        //        if ((judgeParam.JudgeMode & 0x01) != 0)
                        //        {
                        //            if (judgeParam.JudgeDefectArea)
                        //            {
                        //                if (judgeLength < judgeParam.DistanceMax && judgeLength > judgeParam.DistanceMin)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "平均值" + CryNG.测量距离在设定范围内.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //            }
                        //            else
                        //            {
                        //                if (judgeLength >= judgeParam.DistanceMax)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "平均值" + CryNG.测量距离过长.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //                else if (judgeLength < judgeParam.DistanceMin)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "平均值" + CryNG.测量距离过短.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //            }

                        //        }
                        //        #endregion
                        //        break;
                        //    case MeasureInspectParam.ResultJudgeType.取中值:
                        //        #region 瑕疵判断
                        //        if ((judgeParam.JudgeMode & 0x01) != 0)
                        //        {
                        //            if (judgeParam.JudgeDefectArea)
                        //            {
                        //                if (judgeLength < judgeParam.DistanceMax && judgeLength > judgeParam.DistanceMin)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "中值" + CryNG.测量距离在设定范围内.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //            }
                        //            else
                        //            {
                        //                if (judgeLength >= judgeParam.DistanceMax)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "中值" + CryNG.测量距离过长.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //                else if (judgeLength < judgeParam.DistanceMin)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "中值" + CryNG.测量距离过短.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //            }

                        //        }
                        //        #endregion
                        //        break;
                        //    case MeasureInspectParam.ResultJudgeType.取差异值:
                        //        #region 瑕疵判断
                        //        if ((judgeParam.JudgeMode & 0x01) != 0)
                        //        {
                        //            if (judgeParam.JudgeDefectArea)
                        //            {
                        //                if (judgeLength < judgeParam.DistanceMax && judgeLength > judgeParam.DistanceMin)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "差异值" + CryNG.测量距离在设定范围内.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //            }
                        //            else
                        //            {
                        //                if (judgeLength >= judgeParam.DistanceMax)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "差异值" + CryNG.测量距离过长.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //                else if (judgeLength < judgeParam.DistanceMin)
                        //                {
                        //                    //判为NG
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "差异值" + CryNG.测量距离过短.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //            }

                        //        }
                        //        #endregion
                        //        break;
                        //    case MeasureInspectParam.ResultJudgeType.取最大值:
                        //        #region 瑕疵判断
                        //        if ((judgeParam.JudgeMode & 0x01) != 0)
                        //        {
                        //            if (judgeParam.JudgeDefectArea)
                        //            {
                        //                if (judgeLength < judgeParam.DistanceMax && judgeLength > judgeParam.DistanceMin)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "最大值" + CryNG.测量距离在设定范围内.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //            }
                        //            else
                        //            {
                        //                if (judgeLength >= judgeParam.DistanceMax)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "最大值" + CryNG.测量距离过长.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //                else if (judgeLength < judgeParam.DistanceMin)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "最大值" + CryNG.测量距离过短.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //            }

                        //        }
                        //        #endregion
                        //        break;
                        //    case MeasureInspectParam.ResultJudgeType.取最小值:
                        //        #region 瑕疵判断
                        //        if ((judgeParam.JudgeMode & 0x01) != 0)
                        //        {
                        //            if (judgeParam.JudgeDefectArea)
                        //            {
                        //                if (judgeLength < judgeParam.DistanceMax && judgeLength > judgeParam.DistanceMin)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "最小值" + CryNG.测量距离在设定范围内.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //            }
                        //            else
                        //            {
                        //                if (judgeLength >= judgeParam.DistanceMax)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "最小值" + CryNG.测量距离过长.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //                else if (judgeLength < judgeParam.DistanceMin)
                        //                {
                        //                    cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                    "最小值" + CryNG.测量距离过短.ToString(),
                        //                    baseParam.MethNGBin,
                        //                    regionParam.RegionColor.ToArgb(),
                        //                    commonDatas.CurrentResultDataType));
                        //                    break;
                        //                }
                        //            }

                        //        }
                        //        #endregion
                        //        break;
                        //    default:
                        //        break;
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
                measureItemAfRegion.Dispose();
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
            bool isUnionOK = false;
            if (cryInspectedInfo is MeasureCryInspectedInfo)
            {
                MeasureCryInspectedInfo info = cryInspectedInfo as MeasureCryInspectedInfo;

                switch (inspectParam.resultJudgeType)
                {
                    case MeasureInspectParam.ResultJudgeType.全测:
                        {
                            List<double> judgeValue = new List<double>();
                            foreach (AnalyzeItem item in judgeParam.AnalyzeItems)
                            {
                                if (item.Enable)
                                {
                                    judgeValue = GetJudgeValue(item.AnalyzeIndex, info);
                                    for (int i = 0; i < judgeValue.Count; i++)
                                    {
                                        if (inspectParam.DelZero)
                                        {
                                            if (judgeValue[i]==0)
                                            {
                                                continue;
                                            }
                                        }

                                        if (!item.JudgeItemReuslt(judgeValue[i], (JudgeAndOrType)judgeParam.mJudgeAndOrType))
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

                            if (judgeParam.unionAnalyzeItems.Where(s => s.Enable).Count() == 0)
                            {
                                isUnionOK = true;
                            }
                            foreach (AnalyzeItem item in judgeParam.unionAnalyzeItems)
                            {
                                if (item.Enable)
                                {
                                    judgeValue = GetJudgeValue(item.AnalyzeIndex, info);
                                    for (int i = 0; i < judgeValue.Count; i++)
                                    {
                                        if (inspectParam.DelZero)
                                        {
                                            if (judgeValue[i] == 0)
                                            {
                                                continue;
                                            }
                                        }
                                        if (item.JudgeItemReuslt(judgeValue[i], (JudgeAndOrType)judgeParam.mJudgeAndOrType))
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
                            return;//全测结束了直接走
                        }
                    default:
                        break;
                }


                foreach (AnalyzeItem item in judgeParam.AnalyzeItems)
                {
                    if (item.Enable)
                    {
                        if (!item.JudgeItemReuslt(info.SpecialJudgeValue, (JudgeAndOrType)judgeParam.mJudgeAndOrType))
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
                isUnionOK = false;
                if (judgeParam.unionAnalyzeItems.Where(s => s.Enable).Count() == 0)
                {
                    isUnionOK = true;
                }
                foreach (AnalyzeItem item in judgeParam.unionAnalyzeItems)
                {
                    if (item.Enable)
                    {

                        if (item.JudgeItemReuslt(info.SpecialJudgeValue, (JudgeAndOrType)judgeParam.mJudgeAndOrType)) 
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
        List<double> GetJudgeValue(int methTypeIndex, MeasureCryInspectedInfo cryInspectedInfo)
        {

            switch ((MethMeasureAnalyzeType)methTypeIndex)
            {
                case MethMeasureAnalyzeType.测量长度:
                    {
                        return cryInspectedInfo.MeasureDist;
                    }
                default:
                    return new List<double>();
            }
        }

        void ChangeOldJudgeParamToNew()
        {
            foreach (var item in judgeParam.AnalyzeItems)
            {
                if (item.AnalyzeName == MethMeasureAnalyzeType.测量长度.ToString())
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
    public class MeasureBaseParam : BaseParam
    {

    }
    public class MeasureInspectParam : InspectParam
    {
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

        

        [CategoryAttribute("基础参数"), DisplayName("复制图像")]
        public bool CopyImg { get; set; } = true;
        [CategoryAttribute("基础参数"), DisplayName("判断方式")]
        public ResultJudgeType resultJudgeType { get; set; } = ResultJudgeType.全测;

        [CategoryAttribute("基础参数"), DisplayName("启用未测量到剔除不进行判断")]
        public bool DelZero { get; set; } = false;
        [CategoryAttribute("测量参数"), DisplayName("边缘平滑")]
        public double Sigma { get; set; } = 1;
        [CategoryAttribute("测量参数"), DisplayName("测量通道")]
        public ImageType imageType { get; set; } = ImageType.黑白;
        [CategoryAttribute("测量参数"), DisplayName("差异幅度")]
        public double ThresholdValue { get; set; } = 10;
        [CategoryAttribute("测量参数"), DisplayName("提取极性")]
        public Transition transition { get; set; } = Transition.all;
        [CategoryAttribute("测量参数"), DisplayName("提取点")]
        public PointSelect pointSelect { get; set; } = PointSelect.all;
        [CategoryAttribute("测量参数"), DisplayName("测量子项参数")]
        public List<MeasureItem> measureItems { get; set; } = new List<MeasureItem>();
        
    }
    public class MeasureItem
    {
        public enum MeasureType
        {
            边缘对,
            边缘点
        }

       
        public MeasureItem() { }
        public MeasureItem(string name,Color color)
        {
            this.Name = name;
            this.ItemColor = color;
        }
        [CategoryAttribute("子项参数"), DisplayName("名称")]
        public string Name { get; set; }
        [CategoryAttribute("子项参数"), DisplayName("测量方式")]
        public MeasureType measureType { get; set; } = MeasureType.边缘点;

        [CategoryAttribute("子项参数"), DisplayName("外圈距离剔除数")]
        public int RemoveDistanceCount { get; set; } = 0;
        [CategoryAttribute("边缘对参数"), DisplayName("取最大距离")]
        public bool GetMaxDistancePair { get; set; } = false;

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

        [CategoryAttribute("测量线"), DisplayName("起点行")]
        public double LineBeginRow { get; set; } = 100;
        [CategoryAttribute("测量线"), DisplayName("起点列")]
        public double LineBeginCol { get; set; } = 100;
        [CategoryAttribute("测量线"), DisplayName("线终点行")]
        public double LineEndRow { get; set; } = 400;
        [CategoryAttribute("测量线"), DisplayName("线终点列")]
        public double LineEndCol { get; set; } = 400;

        [CategoryAttribute("测量矩形"), DisplayName("中心点行")]
        public double LocaCenterRow { get; set; } = 200;
        [CategoryAttribute("测量矩形"), DisplayName("中心点列")]
        public double LocaCenterColumn { get; set; } = 200;
        [CategoryAttribute("测量矩形"), DisplayName("长度1")]
        public double Length1 { get; set; } = 100;
        [CategoryAttribute("测量矩形"), DisplayName("长度2")]
        public double Length2 { get; set; } = 100;
        [CategoryAttribute("测量矩形"), DisplayName("弧度")]
        public double Phi { get; set; } = 3;

  
        [XmlIgnore]
        public HObject MeasureRectangle = new HObject();

    }

    public class MeasureJudgeParam : JudgeParam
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

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class MeasureCryInspectedInfo : CryInspectedInfo
    {
        public MeasureCryInspectedInfo(string dieTypeName,string dieName, string regionName, string methsName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methsName, inspectMethType,color)
        {

        }

        [DisplayName("测量距离")]
        public List<double> MeasureDist { get; set; } = new List<double>();

        public double SpecialJudgeValue = 0;


    }
    public enum MethMeasureAnalyzeType
    {
        测量长度,
    }
}
