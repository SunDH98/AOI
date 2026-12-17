using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using InspectionSystem.MatchMeths;
using System.Drawing;
using System.Xml.Serialization;
using System.IO;
using System.ComponentModel;
using System.Windows.Forms;

namespace InspectionSystem.InspectMeths
{
    public class Meth_MarginCheck : Re_Threshold, ICOTInspectMeth,IUnionAnalyzeJudge
    {
        #region 构造
        public Meth_MarginCheck(string regionDir, string methName):base(regionDir, methName, InspectMethType.边缘检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.边缘检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.边缘检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.边缘检测 + "_" + methName + "\\" + "BaseParam.xml";
                ClipRegionFilePath = regionDir + "\\" + InspectMethType.边缘检测 + "_" + methName + "\\" + "ClipRegion.hobj";
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.边缘检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.边缘检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;
                Log.Error("方法:" + InspectMethType.边缘检测.ToString() + "_" + methName + "初始化失败");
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
        /// 分割Region文件路径
        /// </summary>
        public string ClipRegionFilePath;
        /// <summary>
        /// 基础参数
        /// </summary>
        public MarginCheckBaseParam baseParam = new MarginCheckBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public MarginCheckInspectParam inspectParam = new MarginCheckInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public MarginCheckJudgeParam judgeParam = new MarginCheckJudgeParam();

   

        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;


        #endregion

        #region 接口方法

        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_MarginCheck)
            {
                Meth_MarginCheck Meth = meth as Meth_MarginCheck;
                inspectParam = Meth.inspectParam;
             
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_MarginCheck)
            {
                Meth_MarginCheck Meth = meth as Meth_MarginCheck;
                judgeParam = Meth.judgeParam;
            }
        }
        public void DisposeData()
        {
            inspectParam.IgnoreRegion.Dispose();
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

        public bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes, out string classFlag)
        {
            analyzeMes = "";
            workMes = "";
            classFlag = judgeParam.ClassFlag;
            try
            {
                switch ((MethMarginCheckAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethMarginCheckAnalyzeType.边缘转折点数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.RotatePointMin, judgeParam.RotatePointMax);
                        break;
                    case MethMarginCheckAnalyzeType.边缘波动区域数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.ErrorPointMin, judgeParam.ErrorPointMax);
                        break;
                    case MethMarginCheckAnalyzeType.边缘波动区域最大幅度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.MaxDistanceDifMin, judgeParam.MaxDistanceDifMax);
                        break;
                    case MethMarginCheckAnalyzeType.边缘波动区域最大长度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.ErrorAreaLenthMin, judgeParam.ErrorAreaLenthMax);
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(MarginCheckInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(MarginCheckBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(MarginCheckJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as MarginCheckInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as MarginCheckJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as MarginCheckBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                inspectParam.IgnoreRegion.Dispose();
                HOperatorSet.GenEmptyRegion(out inspectParam.IgnoreRegion);
                if (File.Exists(ClipRegionFilePath))
                {
                    inspectParam.IgnoreRegion.Dispose();
                    HOperatorSet.ReadRegion(out inspectParam.IgnoreRegion, ClipRegionFilePath);
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethMarginCheckAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethMarginCheckAnalyzeType));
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
                        ChangeOldJudgeParamToNew();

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
                    if (inspectParam is MarginCheckInspectParam)
                    {
                        this.inspectParam = inspectParam as MarginCheckInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is MarginCheckJudgeParam)
                    {
                        this.judgeParam = judgeParam as MarginCheckJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is MarginCheckBaseParam)
                    {
                        this.baseParam = baseParam as MarginCheckBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(MarginCheckInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(MarginCheckJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(MarginCheckBaseParam));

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
                HOperatorSet.WriteRegion(this.inspectParam.IgnoreRegion, ClipRegionFilePath);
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
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.边缘检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.边缘检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.边缘检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ClipRegionFilePath = newRegionPath + "\\" + InspectMethType.边缘检测 + "_" + baseParam.MethName + "\\" + "ClipRegion.hobj";
                return true;
            }
            catch (Exception ex)
            {
               
                Log.Error("方法:" + InspectMethType.边缘检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);
                
                return false;
            }
        }
        #endregion


        public double CalulateCurvature(double x1, double y1, double x2, double y2, double x3, double y3)
        {
            double x1d= x2 - x1;
            double y1d = y2 - y1;
            double x2d = x3 - x2;
            double y2d = y3 - y2;

            double crossProduct = x1d * y2d - x2d * y1d;
            double magnitude1 = Math.Sqrt(x1d * x1d + y1d * y1d); // 正确向量1模长
            double magnitude2 = Math.Sqrt(x2d * x2d + y2d * y2d); // 正确向量2模长

            return Math.Asin(crossProduct / (magnitude1 * magnitude2));
            
        }

        public double CalulateAngle(double x1,double y1,double x2,double y2)
        {
            double dx = x2 - x1;
            double dy = y2 - y1;
            double radians = Math.Atan2(dy, dx);
            double degress = radians * (180 / Math.PI);
            if (degress<0)
            {
                degress += 360;
            }
            return degress;
        }

        public void StartDieInspect(List<HObject> globalImgs,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                ///// <summary>
                ///// 检测参数
                ///// </summary>
                MarginCheckCryInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

            
                HObject emptyRegion;
                HObject inspectRegion;
                HObject edgeSplitXLD;
                HObject addRegion;
                HObject tranRegion2;
                HObject tranRegion3;
                HObject tranRegion4;
                HObject tranRegion5;
                HObject defectArea;
                HObject selectObj;
                HObject zoomRegion;
                HObject InspectSkeRegion;
                HObject aimRegion;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out addRegion);
                HOperatorSet.GenEmptyObj(out defectArea);
                HOperatorSet.GenEmptyObj(out inspectRegion);
                HOperatorSet.GenEmptyObj(out edgeSplitXLD);
                HOperatorSet.GenEmptyObj(out tranRegion2);
                HOperatorSet.GenEmptyObj(out tranRegion3);
                HOperatorSet.GenEmptyObj(out tranRegion4);
                HOperatorSet.GenEmptyObj(out tranRegion5);
                HOperatorSet.GenEmptyObj(out selectObj);
                HOperatorSet.GenEmptyObj(out zoomRegion);
                HOperatorSet.GenEmptyObj(out InspectSkeRegion);
                HOperatorSet.GenEmptyObj(out aimRegion);

                HTuple isEqual = new HTuple();
                HTuple regionNum = new HTuple();
                HTuple pointRow = new HTuple();
                HTuple pointCol = new HTuple();
                HTuple num = new HTuple();
                HTuple connectNum = new HTuple();
                HTuple holeNum = new HTuple();
                HTuple num1 = new HTuple();
                HTuple judgePointRows = new HTuple();
                HTuple judgePointCols = new HTuple();
                HTuple distanceMin = new HTuple();
                HTuple distanceMax = new HTuple();
                HTuple phi = new HTuple();

                double lastAngle = 0;
                double nowAngle = 0;
                double lastAngleDiff = 0;
                double nowAngleDiff = 0;
                double angleDiffAcc = 0;

                double rowOffset = 0;
                double colOffset = 0;

                double continueZeroDiffCount = 0;
             

                #endregion
                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;
                string ErrorLocal = commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
                List<JudgePairPoint> judgePairPoints = new List<JudgePairPoint>();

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
                        aimRegion.Dispose();
                        aimRegion.GenEmptyObj();
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                        cryInspectedInfo = new MarginCheckCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                        cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
                        if (inspectParam.ZoomRegion && inspectParam.ZoomSize != 0)
                        {
                            if (inspectParam.ZoomSize > 0)
                            {
                                zoomRegion.Dispose();
                                HOperatorSet.DilationRectangle1(region, out zoomRegion, inspectParam.ZoomSize * 2 + 1, inspectParam.ZoomSize * 2 + 1);
                            }
                            else if (inspectParam.ZoomSize < 0)
                            {
                                int a = Math.Abs(inspectParam.ZoomSize);
                                zoomRegion.Dispose();
                                HOperatorSet.ErosionRectangle1(region, out zoomRegion, a * 2 + 1, a * 2 + 1);
                            }
                            else
                            {
                                zoomRegion.Dispose();
                                HOperatorSet.Union2(region, emptyRegion, out zoomRegion);
                            }
                        }
                        else
                        {
                            zoomRegion.Dispose();
                            HOperatorSet.Union2(region, emptyRegion, out zoomRegion);
                        }

                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", zoomRegion.Clone()));
                        }

                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("忽略区域", inspectParam.IgnoreRegion.Clone()));
                        }

                        inspectRegion.Dispose();
                        HOperatorSet.Connection(zoomRegion, out inspectRegion);

                        num.Dispose();
                        HOperatorSet.CountObj(inspectRegion, out num);

                        for (int d = 0; d < num; d++)
                        {
                            tranRegion2.Dispose();
                            HOperatorSet.SelectObj(inspectRegion, out tranRegion2, d + 1);


                            connectNum.Dispose(); holeNum.Dispose();
                            HOperatorSet.ConnectAndHoles(tranRegion2, out connectNum, out holeNum);
                            if (holeNum > 0)
                            {
                                tranRegion3.Dispose();
                                HOperatorSet.FillUp(tranRegion2, out tranRegion3);
                                addRegion.Dispose();
                                HOperatorSet.Difference(tranRegion3, tranRegion2, out addRegion);
                                InspectSkeRegion.Dispose();
                                HOperatorSet.Boundary(addRegion, out InspectSkeRegion, "inner");

                            }
                            else
                            {
                                
                                addRegion.Dispose();
                                HOperatorSet.GenEmptyRegion(out addRegion);
                            }
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("区域标准位置" + d, InspectSkeRegion.Clone()));
                            }
                            DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果" + d);
                            tranRegion4.Dispose();
                            Thresholding(inspectImg, tranRegion2, defectInfo_Thres, runMode, regionParam.RegionName, out tranRegion4);


                            if (runMode == RunMode.单颗模式)
                            {
                                isEqual.Dispose();
                                HOperatorSet.TestEqualRegion(tranRegion4, emptyRegion, out isEqual);
                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    defectInfo_Thres.AddDefectRegion(tranRegion4);
                                    defectMethInfo.defectInfos.Add(defectInfo_Thres);
                                }
                                else
                                {
                                    defectMethInfo.defectInfos.Add(defectInfo_Thres);
                                }
                            }
                            tranRegion3.Dispose();
                            HOperatorSet.Connection(tranRegion4, out tranRegion3);

                            tranRegion4.Dispose();
                            HOperatorSet.SelectShape(tranRegion3, out tranRegion4, "area", "and", inspectParam.FilterSize, 99999999999999);
                            if (inspectParam.ClosingSize>0)
                            {
                                defectArea.Dispose();
                                HOperatorSet.ClosingCircle(tranRegion4, out defectArea, inspectParam.ClosingSize);
                            }
                            else
                            {
                                defectArea.Dispose();
                                defectArea = tranRegion4.Clone();
                            }
                            
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("处理后瑕疵", defectArea.Clone()));
                            }

                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(defectArea, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                tranRegion5.Dispose();
                                HOperatorSet.Union2(defectArea, addRegion, out tranRegion5);
                                tranRegion3.Dispose();
                                HOperatorSet.FillUp(tranRegion5, out tranRegion3);

                                tranRegion4.Dispose();
                                HOperatorSet.Boundary(tranRegion3, out tranRegion4, "inner");

                                tranRegion3.Dispose();
                                HOperatorSet.Difference(tranRegion4, inspectParam.IgnoreRegion, out tranRegion3);

                                tranRegion4.Dispose();
                                HOperatorSet.Skeleton(tranRegion3, out tranRegion4);
                                tranRegion3.Dispose();
                                HOperatorSet.GenContoursSkeletonXld(tranRegion4, out tranRegion3, 5, "filter");

                                //HOperatorSet.WriteRegion(tranRegion3, "D:\\3.hobj");
                                edgeSplitXLD.Dispose();
                                HOperatorSet.SmoothContoursXld(tranRegion3, out edgeSplitXLD, 9);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("轮廓边缘", edgeSplitXLD.Clone()));
                                }

                                regionNum.Dispose();
                                HOperatorSet.CountObj(edgeSplitXLD, out regionNum);

                             
                                for (int a = 0; a < regionNum; a++)
                                {
                                    foreach (JudgePairPoint item in judgePairPoints)
                                    {
                                        item.Dispose();
                                    }
                                    judgePairPoints.Clear();

                                    

                                    selectObj.Dispose();
                                    HOperatorSet.SelectObj(edgeSplitXLD, out selectObj, a + 1);
                                    pointRow.Dispose(); pointCol.Dispose();
                                    HOperatorSet.GetContourXld(selectObj, out pointRow, out pointCol);
                               
                                    if (pointRow.Length > 0)
                                    {
                                        int count = 0;
                                        int endIndex = 0;
                                        nowAngle = 0;
                                        lastAngle = 0;
                                        nowAngleDiff = 0;
                                        lastAngleDiff = 0;
                                        angleDiffAcc = 0;

                                        endIndex = 1 + inspectParam.InspectStep + inspectParam.InspectStep;
                                        
                                        judgePointRows.Dispose();
                                        judgePointRows = new HTuple();
                                        judgePointCols.Dispose();
                                        judgePointCols = new HTuple();

                                        for (int c = 0; c < pointRow.Length; c++)
                                        {
                                            #region 计算点到绘制区域得距离

                                            judgePointRows.Append(pointRow[c]);
                                            judgePointCols.Append(pointCol[c]);

                                            if (c + inspectParam.InspectStep > pointRow.Length - 1)
                                            {
                                                c = pointRow.Length - 1;
                                            }
                                            else
                                            {
                                                c = c + inspectParam.InspectStep;
                                            }
                                            #endregion
                                        }
                                     
                                        distanceMin.Dispose(); distanceMax.Dispose();
                                        HOperatorSet.DistancePr(InspectSkeRegion, judgePointRows, judgePointCols, out distanceMin, out distanceMax);
                                     

                                        if (runMode == RunMode.单颗模式)
                                        {
                                            HObject tran;
                                            HOperatorSet.GenRegionPoints(out tran, judgePointRows, judgePointCols);
                                            HObject tran1;
                                            HOperatorSet.DilationCircle(tran, out tran1, 1);
                                            defectMethInfo.defectInfos.Add(new DefectInfo("判断点数位置" + a, tran1.Clone()));
                                            tran.Dispose();
                                            tran1.Dispose();
                                        }
                                        double lastDist = 0;
                                        double nowDist = 0;
                                        double nowDistDif = 0;
                                        double distDifChange = 0;
                                        double startDist = 0;
                                        double endDist = 0;
                                        HTuple sameDiffRows = new HTuple();
                                        HTuple sameDiffCols = new HTuple();
                                        HTuple sameDiffDistances = new HTuple();
                                        HTuple rotatePointRows = new HTuple();
                                        HTuple rotatePointCols = new HTuple();
                                        //0没变化,1正变化，2负变化
                                        int dir = 0;
                                        continueZeroDiffCount = 0;
                                        for (int b = 1; b < distanceMin.Length; b++)
                                        {
                                            lastDist = distanceMin[b - 1];
                                            nowDist = distanceMin[b];
                                            nowDistDif = nowDist - lastDist;

                                            if (nowDistDif > 0)
                                            {
                                                continueZeroDiffCount = 0;
                                                if (dir == 0)
                                                {
                                                    sameDiffRows.Append(judgePointRows[b - 1]);
                                                    sameDiffRows.Append(judgePointRows[b]);
                                                    sameDiffCols.Append(judgePointCols[b - 1]);
                                                    sameDiffCols.Append(judgePointCols[b]);
                                                    sameDiffDistances.Append(distanceMin[b - 1]);
                                                    sameDiffDistances.Append(distanceMin[b]);
                                                    startDist = lastDist;

                                                    dir = 1;
                                                }
                                                else 
                                                {
                                                    sameDiffRows.Append(judgePointRows[b]);
                                                    sameDiffCols.Append(judgePointCols[b]);
                                                    sameDiffDistances.Append(distanceMin[b]);
                                                }
                                                //else if (dir == 2)
                                                //{
                                                //    endDist = distanceMin[b - 1];
                                                //    distDifChange = Math.Abs(endDist - startDist);
                                                //    if (distDifChange > inspectParam.passCalmRate && sameDiffRows.Length > inspectParam.PassLength)
                                                //    {
                                                //        rotatePointRows.Append(judgePointRows[b]);
                                                //        rotatePointCols.Append(judgePointCols[b]);
                                                //        cryInspectedInfo.RotatePoint++;
                                                //        cryInspectedInfo.ErrorPoint++;

                                                //        JudgePairPoint judgePairPoint = new JudgePairPoint(cryInspectedInfo.ErrorPoint, sameDiffRows, sameDiffCols, distDifChange);
                                                //        judgePairPoints.Add(judgePairPoint);
                                                //    }

                                                //    sameDiffRows.Dispose();
                                                //    sameDiffRows = new HTuple();
                                                //    sameDiffCols.Dispose();
                                                //    sameDiffCols = new HTuple();
                                                //    sameDiffRows.Append(judgePointRows[b - 1]);
                                                //    sameDiffCols.Append(judgePointCols[b - 1]);
                                                //    sameDiffRows.Append(judgePointRows[b]);
                                                //    sameDiffCols.Append(judgePointCols[b]);
                                                //    dir = 1;
                                                //    startDist = distanceMin[b - 1];

                                                //}
                                            }
                                            else if (nowDistDif < 0)
                                            {
                                                continueZeroDiffCount = 0;
                                                if (dir == 0)
                                                {
                                                    sameDiffRows.Append(judgePointRows[b - 1]);
                                                    sameDiffRows.Append(judgePointRows[b]);
                                                  
                                                    sameDiffCols.Append(judgePointCols[b - 1]);
                                                    sameDiffCols.Append(judgePointCols[b]);

                                                    sameDiffDistances.Append(distanceMin[b - 1]);
                                                    sameDiffDistances.Append(distanceMin[b]);

                                                    startDist = lastDist;
                                                    dir = 2;
                                                }
                                                else
                                                {
                                                    sameDiffRows.Append(judgePointRows[b]);
                                                    sameDiffCols.Append(judgePointCols[b]);
                                                    sameDiffDistances.Append(distanceMin[b]);

                                                }
                                                #region old
                                                //else if (dir == 1)
                                                //{
                                                //    endDist = lastDist;
                                                //    distDifChange = Math.Abs(endDist - startDist);
                                                //    if (distDifChange > inspectParam.passCalmRate && sameDiffRows.Length > inspectParam.PassLength)
                                                //    {
                                                //        rotatePointRows.Append(judgePointRows[b]);
                                                //        rotatePointCols.Append(judgePointCols[b]);
                                                //        cryInspectedInfo.RotatePoint++;
                                                //        cryInspectedInfo.ErrorPoint++;

                                                //        JudgePairPoint judgePairPoint = new JudgePairPoint(cryInspectedInfo.ErrorPoint,sameDiffRows, sameDiffCols, distDifChange);
                                                //        judgePairPoints.Add(judgePairPoint);
                                                //    }


                                                //    sameDiffRows.Dispose();
                                                //    sameDiffRows = new HTuple();
                                                //    sameDiffCols.Dispose();
                                                //    sameDiffCols = new HTuple();
                                                //    sameDiffRows.Append(judgePointRows[b - 1]);
                                                //    sameDiffCols.Append(judgePointCols[b - 1]);
                                                //    sameDiffRows.Append(judgePointRows[b]);
                                                //    sameDiffCols.Append(judgePointCols[b]);
                                                //    dir = 2;
                                                //    startDist = distanceMin[b - 1];
                                                //}
                                                //else if (dir == 2)
                                                //{
                                                //    sameDiffRows.Append(judgePointRows[b]);
                                                //    sameDiffCols.Append(judgePointCols[b]);
                                                //    sameDiffDistances.Append(distanceMin[b]);
                                                //}
                                                #endregion
                                            }
                                            else
                                            {
                                                if (dir != 0)
                                                {
                                                    continueZeroDiffCount++;

                                                    if (continueZeroDiffCount > inspectParam.ZeroDiffAllowLength)
                                                    {
                                                        endDist = lastDist;
                                                        distDifChange = Math.Abs(endDist - startDist);
                                                        if (sameDiffRows.Length > inspectParam.PassLength)
                                                        {
                                                            cryInspectedInfo.ErrorPoint++;

                                                            JudgePairPoint judgePairPoint = new JudgePairPoint(cryInspectedInfo.ErrorPoint, sameDiffRows, sameDiffCols, sameDiffDistances, distDifChange);
                                                            judgePairPoints.Add(judgePairPoint);
                                                        }

                                                        sameDiffRows.Dispose();
                                                        sameDiffRows = new HTuple();
                                                        sameDiffCols.Dispose();
                                                        sameDiffCols = new HTuple();
                                                        sameDiffDistances.Dispose();
                                                        sameDiffDistances = new HTuple();
                                                        dir = 0;
                                                    }
                                                    else
                                                    {
                                                        sameDiffRows.Append(judgePointRows[b]);
                                                        sameDiffCols.Append(judgePointCols[b]);
                                                        sameDiffDistances.Append(distanceMin[b]);
                                                    }
                                                }
                                            }


                                            if (b == distanceMin.Length - 1)
                                            {
                                                if (sameDiffRows.Length > 0)
                                                {
                                                    endDist = lastDist;
                                                    distDifChange = Math.Abs(endDist - startDist);
                                                    if ( sameDiffRows.Length > inspectParam.PassLength)
                                                    {
                                                        cryInspectedInfo.ErrorPoint++;
                                                        JudgePairPoint judgePairPoint = new JudgePairPoint(cryInspectedInfo.ErrorPoint, sameDiffRows, sameDiffCols, sameDiffDistances, distDifChange);
                                                        judgePairPoints.Add(judgePairPoint);
                                                    }
                                                }
                                            }
                                        }

                                        if (runMode == RunMode.单颗模式)
                                        {
                                            if (rotatePointRows.Length>0)
                                            {
                                                HObject tran;
                                                HOperatorSet.GenRegionPoints(out tran, rotatePointRows, rotatePointCols);
                                                HObject tram;
                                                HOperatorSet.DilationCircle(tran, out tram, 3.5);
                                                defectMethInfo.defectInfos.Add(new DefectInfo("转折位置" + a, tram.Clone()));
                                                tran.Dispose();
                                                tram.Dispose();
                                            }
                                           
                                        }
                                     
                                        foreach (JudgePairPoint item in judgePairPoints)
                                        {
                                            if (item.Rows.Length>0)
                                            {
                                                HTuple min;
                                                HOperatorSet.TupleMin(item.DistanceMin, out min);
                                                HTuple max;
                                                HOperatorSet.TupleMax(item.DistanceMin, out max);

                                                item.DistCharge = max - min;
                                                if (item.DistCharge>inspectParam.passCalmRate)
                                                {

                                                    HObject tram;
                                                    HOperatorSet.GenRegionPoints(out tram, item.Rows, item.Cols);
                                                    HObject tran;
                                                    HOperatorSet.DilationCircle(tram, out tran, 1);
                                                    if (runMode == RunMode.单颗模式)
                                                    {
                                                        defectMethInfo.defectInfos.Add(new DefectInfo("波动区域:" + item.Index + "||跳动幅度:" + item.DistCharge + "||跳动长度:" + item.Cols.Length, tran.Clone()));
                                                        tram.Dispose();

                                                    }
                                                    tram.Dispose();
                                                    HOperatorSet.Union2(aimRegion, tran, out tram);
                                                    aimRegion.Dispose();
                                                    aimRegion = tram;
                                                    tran.Dispose();
                                                    if (runMode != RunMode.自动模式)
                                                    {
                                                        HObject tran1;
                                                        HOperatorSet.Union2(cryInspectMes[i].CryDefectArea, aimRegion, out tran1);
                                                        cryInspectMes[i].CryDefectArea.Dispose();
                                                        cryInspectMes[i].CryDefectArea = tran1;
                                                    }
                                                    if (cryInspectedInfo.ErrorAreaLength < item.Rows.Length)
                                                    {
                                                        cryInspectedInfo.ErrorAreaLength = item.Rows.Length;
                                                    }
                                                    if (cryInspectedInfo.ContinueMaxDistanceDif < item.DistCharge)
                                                    {
                                                        cryInspectedInfo.ContinueMaxDistanceDif = item.DistCharge;
                                                    }
                                                }
                                                min.Dispose();
                                                max.Dispose();
                                            }
                                        }
                                        sameDiffRows.Dispose(); 
                                        sameDiffCols.Dispose(); 
                                        rotatePointRows.Dispose(); 
                                        rotatePointCols.Dispose(); 
                                    }
                                }
                            }
                        }
                        JudgeAnalyzeCol(ErrorLocal, regionParam, cryInspectMes[i], commonDatas, cryInspectedInfo, out bool isMethNG);
                        #region  瑕疵判断
                    //    if ((judgeParam.JudgeMode & 0x01) != 0)
                    //    {
                    //        if (cryInspectedInfo.RotatePoint > judgeParam.RotatePointMax)
                    //        {
                    //            //判为NG
                    //            cryInspectMes[i].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.边缘转折点数目过多.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);

                    //            goto JudegeStatusEnd;

                    //        }
                    //        if (cryInspectedInfo.RotatePoint < judgeParam.RotatePointMin)
                    //        {
                    //            //判为NG
                    //            cryInspectMes[i].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.边缘转折点数目过少.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);
                    //            goto JudegeStatusEnd;
                    //        }
                    //    }
                    //    if ((judgeParam.JudgeMode & 0x02) != 0)
                    //    {
                    //        if (cryInspectedInfo.ErrorPoint > judgeParam.ErrorPointMax)
                    //        {
                    //            cryInspectMes[i].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.边缘波动区域数目过多.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);
                    //            goto JudegeStatusEnd;

                    //        }
                    //        if (cryInspectedInfo.ErrorPoint < judgeParam.ErrorPointMin)
                    //        {
                    //            cryInspectMes[i].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.边缘波动区域数目过少.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);
                    //            goto JudegeStatusEnd;
                    //        }
                    //    }
                    //    if ((judgeParam.JudgeMode & 0x04) != 0)
                    //    {
                    //        if (cryInspectedInfo.ContinueMaxDistanceDif > judgeParam.MaxDistanceDifMax)
                    //        {
                    //            //判为NG
                    //            cryInspectMes[i].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.边缘最大异常幅度过大.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);

                    //            goto JudegeStatusEnd;

                    //        }
                    //        if (cryInspectedInfo.ContinueMaxDistanceDif < judgeParam.MaxDistanceDifMin)
                    //        {
                    //            cryInspectMes[i].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.边缘最大异常幅度过小.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);
                    //            goto JudegeStatusEnd;
                    //        }
                    //    }
                    //    if ((judgeParam.JudgeMode & 0x08) != 0)
                    //    {
                    //        if (cryInspectedInfo.ErrorAreaLength > judgeParam.ErrorAreaLenthMax)
                    //        {
                    //            //判为NG
                    //            cryInspectMes[i].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.边缘波动区域长度过长.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);

                    //            goto JudegeStatusEnd;

                    //        }
                    //        if (cryInspectedInfo.ContinueMaxDistanceDif < judgeParam.MaxDistanceDifMin)
                    //        {
                    //            cryInspectMes[i].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.边缘波动区域长度过短.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);
                    //            goto JudegeStatusEnd;
                    //        }
                    //    }
                    //JudegeStatusEnd:;
                        #endregion

                        if (runMode != RunMode.自动模式)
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
                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        999,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);


                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);

                    }
                }
                #region 变量释放

                emptyRegion.Dispose();
                inspectRegion.Dispose();
                edgeSplitXLD.Dispose();
                addRegion.Dispose();
                tranRegion2.Dispose();
                tranRegion3.Dispose();
                tranRegion4.Dispose();
                tranRegion5.Dispose();
                defectArea.Dispose();
                selectObj.Dispose();
                zoomRegion.Dispose();
                InspectSkeRegion.Dispose();
                aimRegion.Dispose();

                isEqual.Dispose();
                regionNum.Dispose();
                pointRow.Dispose();
                pointCol.Dispose();
                num.Dispose();
                connectNum.Dispose();
                holeNum.Dispose();
                num1.Dispose();
                judgePointRows.Dispose();
                judgePointCols.Dispose();
                distanceMin.Dispose();
                distanceMax.Dispose();
                phi.Dispose();

                #endregion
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
            if (cryInspectedInfo is MarginCheckCryInspectedInfo)
            {
                MarginCheckCryInspectedInfo info = cryInspectedInfo as MarginCheckCryInspectedInfo;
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
                    isMethNG = true;
                }
            }

        }

        double GetJudgeValue(int methTypeIndex, MarginCheckCryInspectedInfo cryInspectedInfo)
        {
            switch ((MethMarginCheckAnalyzeType)methTypeIndex)
            {
                case MethMarginCheckAnalyzeType.边缘转折点数目:
                    return cryInspectedInfo.RotatePoint;
                case MethMarginCheckAnalyzeType.边缘波动区域数目:
                    return cryInspectedInfo.ErrorPoint;
                case MethMarginCheckAnalyzeType.边缘波动区域最大幅度:
                    return cryInspectedInfo.ErrorAreaLength;
                case MethMarginCheckAnalyzeType.边缘波动区域最大长度:
                    return cryInspectedInfo.ContinueMaxDistanceDif;
                default:
                    return 0;
            }

        }

        void ChangeOldJudgeParamToNew()
        {
            foreach (var item in judgeParam.AnalyzeItems)
            {
                if (item.AnalyzeName == MethMarginCheckAnalyzeType.边缘转折点数目.ToString())
                {
                    item.JudgeMin = judgeParam.RotatePointMin;
                    item.JudgeMax = judgeParam.RotatePointMax;
                    if ((judgeParam.JudgeMode & 0x01) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethMarginCheckAnalyzeType.边缘波动区域数目.ToString())
                {
                    item.JudgeMin = judgeParam.ErrorPointMin;
                    item.JudgeMax = judgeParam.ErrorPointMax;
                    if ((judgeParam.JudgeMode & 0x02) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethMarginCheckAnalyzeType.边缘波动区域最大幅度.ToString())
                {
                    item.JudgeMin = judgeParam.MaxDistanceDifMin;
                    item.JudgeMax = judgeParam.MaxDistanceDifMax;
                    if ((judgeParam.JudgeMode & 0x04) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethMarginCheckAnalyzeType.边缘波动区域最大长度.ToString())
                {
                    item.JudgeMin = judgeParam.ErrorAreaLenthMin;
                    item.JudgeMax = judgeParam.ErrorAreaLenthMax;
                    if ((judgeParam.JudgeMode & 0x08) != 0)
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

    class JudgePairPoint
    {
        public int Index = 0;
        public HTuple Rows = new HTuple();
        public HTuple Cols = new HTuple();
        public HTuple DistanceMin = new HTuple();

        public JudgePairPoint(int index, HTuple row,HTuple col,HTuple distanceMin, double distCharge)
        {
            Index = index;
            Rows.Dispose();
            Rows = row.Clone();
            Cols.Dispose();
            Cols = col.Clone();
            DistanceMin.Dispose();
            DistanceMin = distanceMin.Clone();
            DistCharge = distCharge;
        }

        public double DistCharge = 0;

        public void Dispose()
        {
            Rows.Dispose();
            Cols.Dispose();
        }

    }

    public class MarginCheckBaseParam : BaseParam
    {

    }
    public class MarginCheckInspectParam : InspectParam
    {
     

        public bool ZoomRegion  = false;

        public int ZoomSize  = -1;


        /// <summary>
        /// 忽略区域
        /// </summary>
        [XmlIgnore]
        public HObject IgnoreRegion = new HObject();
        
      
        /// <summary>
        /// 判断步距
        /// </summary>
        [DisplayName("瑕疵过滤大小")]
        public int FilterSize { get; set; } = 5;
       
        /// <summary>
        /// 判断步距
        /// </summary>
        [DisplayName("边缘平滑大小")]
        public int ClosingSize { get; set; } = 5;



        /// <summary>
        /// 判断步距
        /// </summary>
        [DisplayName("检测步距")]
        public int InspectStep { get; set; } = 5;
        
        
        [Category("浮动区域筛选参数")]
        [DisplayName("最小跳动幅度")]
        public double passCalmRate { get; set; } = 3;

        [Category("浮动区域筛选参数")]
        [DisplayName("最小跳动长度")]
        public double PassLength { get; set; } = 3;


        [Category("浮动区域筛选参数")]
        [DisplayName("0差异区最多允许长度")]
        public double ZeroDiffAllowLength { get; set; } = 3;


    }
    public class MarginCheckJudgeParam : JudgeParam
    {
        /// <summary>
        /// 判断开启
        /// </summary>
        public int JudgeMode { get; set; }


      
        public double RotatePointMin { get; set; } = 0;

        public double RotatePointMax { get; set; } = 5;


        public double ErrorPointMin { get; set; } = 0;

        public double ErrorPointMax { get; set; } = 5;

        public double MaxDistanceDifMin { get; set; } = 0;

        public double MaxDistanceDifMax { get; set; } = 5;

     
        public double ErrorAreaLenthMin { get; set; } = 0;

        public double ErrorAreaLenthMax { get; set; } = 10;


        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();

    }

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class MarginCheckCryInspectedInfo : CryInspectedInfo
    {
        public MarginCheckCryInspectedInfo(string dieTypeName, string dieName, string regionName, string methsName, InspectMethType inspectMethType, Color color) : base(dieTypeName, dieName, regionName, methsName, inspectMethType, color)
        {

        }

        [DisplayName("异常跳动数目")]
        public int ErrorPoint { get; set; } = 0;

        [DisplayName("转折点数")]
        public int RotatePoint { get; set; } = 0;





        [DisplayName("跳动区域最长长度")]
        public double ErrorAreaLength { get; set; } = 0;

        [DisplayName("异常连续跳动最大幅度差")]
        public double ContinueMaxDistanceDif { get; set; } = 0;
    }
    public class DistanceMes
    {
        /// <summary>
        /// 瑕疵严重异常长度
        /// </summary>
        public double DistanceErrorRation = 0.0;
    }
    public enum MethMarginCheckAnalyzeType
    {
        边缘转折点数目,
        边缘波动区域数目,
        边缘波动区域最大幅度,
        边缘波动区域最大长度
    }
}
