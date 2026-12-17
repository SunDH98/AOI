using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Measurement
{
    public class Meth_CirLineDistMeasure: CowInspectMethInterface
    {
        public Meth_CirLineDistMeasure(string regionDir, string methName, LogNetD.ILogNet logNet = null)
        {
            try
            {
                baseParam.MethType = InspectMethType.圆弧线宽;
                baseParam.MethName = methName;
                baseParam.MethBaseParamPath    = regionDir + "\\" + InspectMethType.圆弧线宽 + "_" + methName + "\\" + "InspectParam.xml";
                baseParam.MethInspectParamPath = regionDir + "\\" + InspectMethType.圆弧线宽 + "_" + methName + "\\" + "JudgeParam.xml";
                baseParam.MethJudgeParamPath   = regionDir + "\\" + InspectMethType.圆弧线宽 + "_" + methName + "\\" + "BaseParam.xml";
                InspectParamFilePath = baseParam.MethBaseParamPath;
                JudgeParamFilePath = baseParam.MethInspectParamPath;
                BaseParamFilePath = baseParam.MethJudgeParamPath;
                if (logNet != null)
                {
                    this.logNet = logNet;
                }
                if (InitParam ())
                {
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    //baseParam.MethType = InspectMethType.圆弧线宽;
                    //baseParam.MethName = methName;
                    //initStatus = InitStatus.检测方法初始化异常;
                }
            }
            catch(Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                if (this.logNet != null)
                {
                    logNet.WriteError ("方法:" + InspectMethType.圆弧线宽.ToString () + "_" + methName + "初始化失败");
                    logNet.WriteException (ex);
                }
            }
        }
        // 检测参数文件路径
        public string InspectParamFilePath;
        // 判断参数文件路径
        public string JudgeParamFilePath;
        // 基础参数文件路径
        public string BaseParamFilePath;
        // 方法参数保存目录
        //private string MethorParamFilePath;

        public CirLineDistBaseParam baseParam = new CirLineDistBaseParam ();
        public CirLineDistInspectParam inspectParam = new CirLineDistInspectParam ();
        public CirLineDistJudgeParam judgeParam = new CirLineDistJudgeParam ();

        public LogNetD.ILogNet logNet;

        public InitStatus initStatus;

        
        //量测系统参数,由检测台类获取
        [XmlIgnore]
        private InspectSystemParam inspectSystemParam = new InspectSystemParam ();

        #region 过渡变量
        CirLineDistMeasureInspectedInfo InspectedInfo;
        HalconWindowHelper halconWindowHelper = new HalconWindowHelper ();
        #endregion

        #region 接口方法
        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.圆弧线宽 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.圆弧线宽 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.圆弧线宽 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";

                baseParam.MethBaseParamPath = BaseParamFilePath;
                baseParam.MethInspectParamPath = InspectParamFilePath;
                baseParam.MethJudgeParamPath = JudgeParamFilePath;

                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError ("方法:" + InspectMethType.圆弧线宽 + "_" + baseParam.MethName + "更新路径异常");
                    logNet.WriteException (ex);
                }
                return false;
            }
        }


        public InitStatus GetInitStatus()
        {
            return initStatus;
        }

        public bool InitParam()
        {
            try
            {
                //HOperatorSet.GenEmptyObj (out thresSingleGainRegion);
                //HOperatorSet.GenEmptyObj (out thresSingleRegion);
                //HOperatorSet.GenEmptyObj (out aimRegion);
                //HOperatorSet.GenEmptyObj (out emptyRegion);
                inspectParam.MeasureOutputParam = new List<CirLineMeasureOutputParam> {
                    new CirLineMeasureOutputParam(false, CirLineResultDataType.上宽, "上宽"),
                    new CirLineMeasureOutputParam(false, CirLineResultDataType.下宽, "下宽"),
                    new CirLineMeasureOutputParam(true, CirLineResultDataType.中宽, "中宽")};
                //XmlSerializer xsInspect = new XmlSerializer (typeof (CirLineDistInspectParam));
                //XmlSerializer xsBase = new XmlSerializer (typeof (CirLineDistBaseParam));
                //XmlSerializer xsJudge = new XmlSerializer (typeof (CirLineDistJudgeParam));
                if (!Directory.Exists (InspectParamFilePath.Substring (0, InspectParamFilePath.LastIndexOf ("\\"))))
                {
                    //Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists (InspectParamFilePath))
                {
                    //using (Stream stream = new FileStream (InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    //{
                    //    inspectParam = xsInspect.Deserialize (stream) as CirLineDistInspectParam;
                    //    stream.Close ();
                    //}
                    inspectParam = XML.XMLSerializer<CirLineDistInspectParam>.Load (InspectParamFilePath);
                }
                else
                {
                    initStatus = InitStatus.方法检测参数文件不存在;
                    return false;
                }
                if (File.Exists (JudgeParamFilePath))
                {
                    //using (Stream stream = new FileStream (JudgeParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    //{
                    //    judgeParam = xsJudge.Deserialize (stream) as CirLineDistJudgeParam;
                    //    stream.Close ();
                    //}
                    judgeParam = XML.XMLSerializer<CirLineDistJudgeParam>.Load (JudgeParamFilePath);
                }
                else
                {
                    initStatus = InitStatus.方法判断参数文件不存在;
                    return false;
                }
                if (File.Exists (BaseParamFilePath))
                {
                    //using (Stream stream = new FileStream (BaseParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    //{
                    //    baseParam = xsBase.Deserialize (stream) as CirLineDistBaseParam;
                    //    stream.Close ();
                    //}
                    baseParam = XML.XMLSerializer<CirLineDistBaseParam>.Load (BaseParamFilePath);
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
                    logNet.WriteError ("方法参数初始化异常");
                    logNet.WriteException (ex);
                }
                initStatus = InitStatus.检测方法初始化异常;
                return false;
            }

        }

        public bool SaveParam(InspectParam inspectParam = null, JudgeParam judgeParam = null, BaseParam baseParam = null)
        {
            try
            {
                if (inspectParam != null)
                {
                    if (inspectParam is CirLineDistInspectParam)
                    {
                        this.inspectParam = inspectParam as CirLineDistInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is CirLineDistJudgeParam)
                    {
                        this.judgeParam = judgeParam as CirLineDistJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is CirLineDistBaseParam)
                    {
                        this.baseParam = baseParam as CirLineDistBaseParam;
                    }
                }

                //XmlSerializer xsInspect = new XmlSerializer (typeof (CirLineDistInspectParam));
                //XmlSerializer xsJudge = new XmlSerializer (typeof (CirLineDistJudgeParam));
                //XmlSerializer xsBase = new XmlSerializer (typeof (CirLineDistBaseParam));

                if (!Directory.Exists (InspectParamFilePath.Substring (0, InspectParamFilePath.LastIndexOf ("\\"))))
                {
                    Directory.CreateDirectory (InspectParamFilePath.Substring (0, InspectParamFilePath.LastIndexOf ("\\")));
                }
                XML.XMLSerializer<CirLineDistInspectParam>.Save (this.inspectParam, InspectParamFilePath);
                XML.XMLSerializer<CirLineDistJudgeParam>.Save (this.judgeParam, JudgeParamFilePath);
                XML.XMLSerializer<CirLineDistBaseParam>.Save (this.baseParam, BaseParamFilePath);
                //using (Stream stream = new FileStream (InspectParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                //{
                //    xsInspect.Serialize (stream, this.inspectParam);
                //    stream.Close ();
                //}
                //using (Stream stream = new FileStream (JudgeParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                //{

                //    xsJudge.Serialize (stream, this.judgeParam);
                //    stream.Close ();
                //}
                //using (Stream stream = new FileStream (BaseParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                //{
                //    xsBase.Serialize (stream, this.baseParam);
                //    stream.Close ();
                //}

                return true;
            }
            catch (Exception ex)
            {
                if (this.logNet != null)
                {
                    logNet.WriteError ("方法参数保存异常");
                    logNet.WriteException (ex);
                }
                return false;
            }
        }

        public bool StartInspect(HObject img, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {

            Inspect (img, regionParam, ref inspectResult, ref commonDatas, runMode);
            return true;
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

        public void SetSysParam(InspectSystemParam sys)
        {
            inspectSystemParam = sys;
        }
        public bool DeleteParamFile()
        {
            try
            {
                string filePath = InspectParamFilePath.Substring (0, InspectParamFilePath.LastIndexOf ("\\"));
                if (Directory.Exists (filePath))
                {
                    Directory.Delete (filePath, true);
                }
            }
            catch (Exception ex)
            {

                return false;
            }
            return true;
        }
        #endregion


        #region 检测方法
        private int Inspect(HObject img, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        {
            int nRet = 0;
            HObject ho_Contours = null, ho_UnionContors = null;
            double dMinDisc = -1;
            double dMaxDisc = -1;
            string sMsg = "";
            HOperatorSet.GenEmptyObj (out ho_UnionContors);
            try
            {
                if (inspectParam.isOpenInsp)
                {
                    for (int CryIndex = 0; CryIndex < inspectResult.CryInspectMes.Count; CryIndex++)
                    {
                        CryInspectMes mes = inspectResult.CryInspectMes[CryIndex];

                        InspectedInfo = new CirLineDistMeasureInspectedInfo (regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        InspectedInfo.RegionColor = regionParam.RegionColor;
                        InspectedInfo.InspectMethType = baseParam.MethType;
                        InspectedInfo.MethsName = baseParam.MethName;
                        InspectedInfo.RegionName = regionParam.RegionName;

                        //要使用映射后的区域进行检测                       

                        HObject measureRegion = mes.AffineRegion;
                        HTuple row, col, phi, Len1, Len2;
                        switch(regionParam.RegionType)
                        {
                            case RegionType.Rect1:
                                break;
                            case RegionType.Circle:
                                break;
                            case RegionType.Rect2:
                                break;
                            default:
                                break;
                        }
                        HOperatorSet.SmallestRectangle2 (measureRegion, out row, out col, out phi, out Len1, out Len2);
                        
                        //输入的图片是reduce后的图片
                        if (CirToCirDis (inspectResult.CryInspectMes[CryIndex].CryImg, regionParam, ref mes, out dMinDisc, out dMaxDisc, out ho_Contours, out sMsg))
                        {
                            double minDist = dMinDisc * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale;
                            double maxDist = dMaxDisc * inspectSystemParam.CamerePixRatio * inspectSystemParam.MeasureSystemScale;
                            InspectedInfo.dMinDisc = minDist *  inspectParam.Compensation;//结果距离
                            InspectedInfo.dMaxDisc = maxDist *  inspectParam.Compensation;//结果距离
                            InspectedInfo.dMidDisc = (InspectedInfo.dMinDisc + InspectedInfo.dMaxDisc) / 2;
                            JudgeResult (ref InspectedInfo);
                            foreach (var itemOutput in inspectParam.MeasureOutputParam)
                            {
                                CirLineMeasureOutputParam rectParam = new CirLineMeasureOutputParam ();
                                switch (itemOutput.DataType)
                                {
                                    case CirLineResultDataType.上宽:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dMaxDisc;
                                            rectParam.JudgeResult = InspectedInfo.strMaxAnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add (rectParam);
                                        }
                                        break;
                                    case CirLineResultDataType.下宽:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dMinDisc;
                                            rectParam.JudgeResult = InspectedInfo.strMinAnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add (rectParam);
                                        }
                                        break;
                                    case CirLineResultDataType.中宽:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dMidDisc;
                                            rectParam.JudgeResult = InspectedInfo.strMidAnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add (rectParam);
                                        }
                                        break;
                                    default:
                                        break;
                                }
                            }
                            
                            inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add (InspectedInfo);//结果信息

                            if (!halconWindowHelper.Test_HObject_Empty (ref ho_Contours))
                            {
                                if (CryIndex == 0)
                                {
                                    //inspectResult.AllInspectRegion = ho_Contours;
                                }
                                else
                                {
                                    //HOperatorSet.Union2(inspectResult.AllInspectRegion, ho_Contours, out inspectResult.AllInspectRegion);
                                }
                            }
                        }
                        else
                        {
                            double minDist = 0;
                            double maxDist = 0;
                            InspectedInfo.dMinDisc = minDist * inspectParam.Compensation;//结果距离
                            InspectedInfo.dMaxDisc = maxDist * inspectParam.Compensation;//结果距离
                            InspectedInfo.dMidDisc = (InspectedInfo.dMinDisc + InspectedInfo.dMaxDisc) / 2;
                            JudgeResult(ref InspectedInfo);
                            foreach (var itemOutput in inspectParam.MeasureOutputParam)
                            {
                                CirLineMeasureOutputParam rectParam = new CirLineMeasureOutputParam();
                                switch (itemOutput.DataType)
                                {
                                    case CirLineResultDataType.上宽:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dMaxDisc;
                                            rectParam.JudgeResult = InspectedInfo.strMaxAnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add(rectParam);
                                        }
                                        break;
                                    case CirLineResultDataType.下宽:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dMinDisc;
                                            rectParam.JudgeResult = InspectedInfo.strMinAnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add(rectParam);
                                        }
                                        break;
                                    case CirLineResultDataType.中宽:
                                        if (itemOutput.IsOutput == true)
                                        {
                                            rectParam.DataType = itemOutput.DataType;
                                            rectParam.StrOutName = itemOutput.StrOutName;
                                            rectParam.DataValue = InspectedInfo.dMidDisc;
                                            rectParam.JudgeResult = InspectedInfo.strMidAnalyResult;
                                            rectParam.IsOutput = itemOutput.IsOutput;
                                            InspectedInfo.list_OutputData.Add(rectParam);
                                        }
                                        break;
                                    default:
                                        break;
                                }
                            }
                            inspectResult.CryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);//结果信息
                        }
                        //检测晶粒信息
                        inspectResult.CryInspectMes[CryIndex] = mes;
                    }
                }


            }
            catch (Exception ex)
            {
                if (logNet != null)
                {
                    logNet.WriteError (InspectAbnormal.圆弧线宽检测异常.ToString () + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                    logNet.WriteException (ex);
                }
            }

            return nRet;
        }
        //检测方法
        private bool CirToCirDis(HObject ho_ImageReduced, RegionParam regionParam, ref CryInspectMes inspectCryMes, out double dMinDisc, out double dMaxDisc, out HObject ho_Contours, out string sMsg)
        {
            sMsg = "";

            HObject ho_Edges = null, ho_ContoursSplit = null;
            HObject ho_SelectedContours = null, ho_UnionContours = null;
            HObject ho_SelectObjFirst = null, ho_SelectObjSecond = null;
            HObject ho_SortedContours = null;
            HObject ho_Line1 = null, ho_Line2 = null;
            HObject ho_CircleFirst = null;
            HTuple hv_ContoursNum = new HTuple ();
            HTuple hv_RowBegin1 = new HTuple (), hv_ColBegin1 = new HTuple ();
            HTuple hv_RowEnd1 = new HTuple (), hv_ColEnd1 = new HTuple ();
            HTuple hv_Nr1 = new HTuple (), hv_Nc1 = new HTuple (), hv_Dist1 = new HTuple ();
            HTuple hv_Nr2 = new HTuple (), hv_Nc2 = new HTuple (), hv_Dist2 = new HTuple ();
            HTuple hv_RowBegin2 = new HTuple (), hv_ColBegin2 = new HTuple ();
            HTuple hv_RowEnd2 = new HTuple (), hv_ColEnd2 = new HTuple ();
            HTuple hv_DistanceMin = new HTuple (), hv_DistanceMax = new HTuple ();
            HTuple hv_Line2Row = new HTuple (), hv_Line2Col = new HTuple ();

            HOperatorSet.GenEmptyObj (out ho_Edges);
            HOperatorSet.GenEmptyObj (out ho_ContoursSplit);
            HOperatorSet.GenEmptyObj (out ho_SelectedContours);
            HOperatorSet.GenEmptyObj (out ho_UnionContours);
            HOperatorSet.GenEmptyObj (out ho_SortedContours);
            HOperatorSet.GenEmptyObj (out ho_Contours);
            HOperatorSet.GenEmptyObj (out ho_SelectObjFirst);
            HOperatorSet.GenEmptyObj (out ho_SelectObjSecond);
            HOperatorSet.GenEmptyObj (out ho_Line1);
            HOperatorSet.GenEmptyObj (out ho_Line2);
            HOperatorSet.GenEmptyObj (out ho_CircleFirst);
            try
            {
                DefectRegion processRegion = new DefectRegion (regionParam.RegionName, baseParam.MethName, InspectMethType.圆弧线宽);

                HTuple hwindows;
                //HOperatorSet.OpenWindow (0, 0, 1024, 1024, 0, "visible", "测试", out hwindows);
                ho_Edges.Dispose ();
                HOperatorSet.EdgesSubPix (ho_ImageReduced, out ho_Edges, "canny", 1.5, inspectParam.LowThreshold, inspectParam.HighThreshold);
                //HOperatorSet.DispImage (ho_ImageReduced, hwindows);
                //HOperatorSet.DispObj (ho_Edges, hwindows);
                ho_ContoursSplit.Dispose ();               
                ho_SelectedContours.Dispose ();
                HOperatorSet.SelectContoursXld (ho_Edges, out ho_SelectedContours, "contour_length", inspectParam.MinLineLen, inspectParam.MaxLineLen, -0.5, 0.5);

                HTuple hv_MaxArcAngleDiff = new HTuple (30).TupleRad ();
                HTuple hv_MaxArcOverlap = new HTuple (10).TupleRad ();
                HTuple hv_MaxTangentAngle = new HTuple (10);
                HTuple hv_MaxDist = 50;
                HTuple hv_MaxRadiusDiff = 40;
                HTuple hv_MaxCenterDist = 100;
                HTuple hv_Is_MergeSmallContours = "true";
                HTuple hv_Iterations = 1;
                ho_UnionContours.Dispose ();
                HOperatorSet.UnionCocircularContoursXld (ho_SelectedContours, out ho_UnionContours,
                    hv_MaxArcAngleDiff, hv_MaxArcOverlap, hv_MaxTangentAngle, hv_MaxDist, hv_MaxRadiusDiff, hv_MaxCenterDist, hv_Is_MergeSmallContours, hv_Iterations);

                HOperatorSet.SortContoursXld (ho_UnionContours, out ho_SortedContours, "upper_left", "true", inspectParam.SortEdgesMode.ToString ());

                //显示提取边缘信息
                processRegion.defectRegionInfos.Add (new DefectRegionInfo ("查找区域", PreRegionName.查找区域, inspectCryMes.AffineRegion.Clone ()));
                processRegion.defectRegionInfos.Add (new DefectRegionInfo ("边缘提取", PreRegionName.中间过程区域, ho_Edges.Clone ()));
                //显示合并排序后的边缘信息
                processRegion.defectRegionInfos.Add (new DefectRegionInfo ("Edges合并排序", PreRegionName.中间过程区域, ho_SortedContours.Clone ()));


                HOperatorSet.CountObj (ho_SortedContours, out hv_ContoursNum);
                if (hv_ContoursNum >= inspectParam.SecondEdgesIndex)
                {
                    ho_SelectObjFirst.Dispose ();
                    ho_SelectObjSecond.Dispose ();
                    HOperatorSet.SelectObj (ho_SortedContours, out ho_SelectObjFirst, inspectParam.FirstEdgesIndex);
                    HOperatorSet.SelectObj (ho_SortedContours, out ho_SelectObjSecond, inspectParam.SecondEdgesIndex);

                    HTuple Algorithm = "algebraic", MaxNumPoints = -1, MaxClosureDist = 0, ClippingEndPoints = 0, Iterations = 3, ClippingFactor = 2;
                    HTuple RowFirst, ColumnFirst, RadiusFirst, StartPhiFirst, EndPhiFirst, PointOrderFirst;
                    HOperatorSet.FitCircleContourXld (ho_SelectObjFirst, Algorithm, MaxNumPoints, MaxClosureDist, ClippingEndPoints, Iterations, ClippingFactor,
                        out RowFirst, out ColumnFirst, out RadiusFirst, out StartPhiFirst, out EndPhiFirst, out PointOrderFirst);

                    HTuple RowSecond, ColumnSecond, RadiusSecond, StartPhiSecond, EndPhiSecond, PointOrderSecond;
                    HOperatorSet.FitCircleContourXld (ho_SelectObjSecond, Algorithm, MaxNumPoints, MaxClosureDist, ClippingEndPoints, Iterations, ClippingFactor,
                        out RowSecond, out ColumnSecond, out RadiusSecond, out StartPhiSecond, out EndPhiSecond, out PointOrderSecond);

                    if(RowFirst.TupleLength() >0 )
                    {
                        ho_Line1.Dispose (); ho_CircleFirst.Dispose ();
                        HOperatorSet.GenCircleContourXld (out ho_Line1, RowFirst, ColumnFirst, RadiusFirst, StartPhiFirst, EndPhiFirst, "positive", 1);
                        HOperatorSet.GenCircleContourXld (out ho_CircleFirst, RowFirst, ColumnFirst, RadiusFirst, 0, 6.28, "positive", 1);
                    }
                    if(RowSecond.TupleLength() > 0)
                    {
                        ho_Line2.Dispose ();
                        HOperatorSet.GenCircleContourXld (out ho_Line2, RowSecond, ColumnSecond, RadiusSecond, StartPhiSecond, EndPhiSecond, "positive", 1);
                    }
                    if(RowFirst.TupleLength () > 0 && RowSecond.TupleLength () > 0)
                    {
                        ho_Contours.Dispose();
                        ho_Contours = ho_Line1.ConcatObj (ho_Line2.Clone ()).Clone ();
                        processRegion.defectRegionInfos.Add (new DefectRegionInfo ("结果区域", PreRegionName.结果区域, ho_Contours.Clone ()));

                        HOperatorSet.GetContourXld (ho_Line2, out hv_Line2Row, out hv_Line2Col);
                        HOperatorSet.DistancePc (ho_CircleFirst, hv_Line2Row, hv_Line2Col, out hv_DistanceMin, out hv_DistanceMax);

                        dMinDisc = hv_DistanceMin.TupleMin();
                        dMaxDisc = hv_DistanceMin.TupleMax();
                    }
                    else
                    {
                        dMinDisc = -1;
                        dMaxDisc = -1;
                        sMsg = "圆弧线宽量测拟合圆弧失败，或需调整检测参数";
                    }
                }
                else
                {
                    dMinDisc = -1;
                    dMaxDisc = -1;
                    sMsg = "线宽量测未得到完整的检测结果，或需调整检测参数";
                    ho_Edges.Dispose ();
                    ho_ContoursSplit.Dispose ();
                    ho_SelectedContours.Dispose ();
                    ho_UnionContours.Dispose ();

                    ho_SortedContours.Dispose ();
                    ho_SelectObjFirst.Dispose ();
                    ho_SelectObjSecond.Dispose ();

                    ho_Line1.Dispose ();
                    ho_Line2.Dispose ();
                    ho_CircleFirst.Dispose ();
                    ho_Contours.Dispose();
                    //添加到显示结果中
                    inspectCryMes.list_CryDefectRegion.Add (processRegion);
                    return false;
                }

                ho_Edges.Dispose ();
                ho_ContoursSplit.Dispose ();
                ho_SelectedContours.Dispose ();
                ho_UnionContours.Dispose ();

                ho_SortedContours.Dispose ();
                ho_SelectObjFirst.Dispose ();
                ho_SelectObjSecond.Dispose ();

                ho_Line1.Dispose ();
                ho_Line2.Dispose ();
                ho_CircleFirst.Dispose ();
                ho_Contours.Dispose();
                //添加到结果中
                inspectCryMes.list_CryDefectRegion.Add (processRegion);
                return true;

            }
            catch (Exception ex)
            {
                dMinDisc = -1;
                dMaxDisc = -1;
                ho_Edges.Dispose ();
                ho_ContoursSplit.Dispose ();
                ho_SelectedContours.Dispose ();
                ho_UnionContours.Dispose ();
                ho_SortedContours.Dispose ();
                ho_SelectObjFirst.Dispose ();
                ho_SelectObjSecond.Dispose ();
                ho_Line1.Dispose ();
                ho_Line2.Dispose ();
                ho_CircleFirst.Dispose ();
                ho_Contours.Dispose();
                sMsg = ex.ToString ();
                return false;

            }
        }

        private bool JudgeResult(ref CirLineDistMeasureInspectedInfo InspectedInfo)
        {
            //长卡控
            if (judgeParam.isDistJudge == true)
            {
                if (InspectedInfo.dMinDisc >= judgeParam.distJudgeMin && InspectedInfo.dMinDisc <= judgeParam.distJudgeMax)
                {
                    InspectedInfo.strMinAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strMinAnalyResult = JudgeResultType.NG;
                }
                if (InspectedInfo.dMaxDisc >= judgeParam.distJudgeMin && InspectedInfo.dMaxDisc <= judgeParam.distJudgeMax)
                {
                    InspectedInfo.strMaxAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strMaxAnalyResult = JudgeResultType.NG;
                }
                if (InspectedInfo.dMidDisc >= judgeParam.distJudgeMin && InspectedInfo.dMidDisc <= judgeParam.distJudgeMax)
                {
                    InspectedInfo.strMidAnalyResult = JudgeResultType.OK;
                }
                else
                {
                    InspectedInfo.strMidAnalyResult = JudgeResultType.NG;
                }
            }
            else
            {
                InspectedInfo.strMinAnalyResult = JudgeResultType.None;
                InspectedInfo.strMaxAnalyResult = JudgeResultType.None;
                InspectedInfo.strMidAnalyResult = JudgeResultType.None;
            }

            return true;
        }

        #endregion


    }

    public class CirLineDistBaseParam : BaseParam
    {

    }

    public class CirLineDistInspectParam : InspectParam
    {
        //边缘排序方式
        public enum EdgesSortMode
        {
            row,
            column,
        }
        public int FuctionMode = 0;

        public double Min = 0;

        public double Max = 255;

        public double StandardLineLength = 100;

        public bool isOpenInsp = true;
        public double LowThreshold = 20;
        public double HighThreshold = 60;
        public double Sigma = 1.5;
        public double MinLineLen = 37;
        public double MaxLineLen = 9999;
        public double MaxDistAbs = 12;
        public int FirstEdgesIndex = 1;
        public int SecondEdgesIndex = 2;
        public EdgesSortMode SortEdgesMode = EdgesSortMode.row;


        public double Compensation = 1.0;
        
        [CategoryAttribute ("方法参数信息"), DisplayName ("是否开启检测")]
        public bool bisOpenInsp
        {
            get { return isOpenInsp; }
            set { isOpenInsp = value; }
        }
        [CategoryAttribute("方法参数信息"), DisplayName("补偿值百分比")]
        public double dCompensation
        {
            get { return Compensation; }
            set { Compensation = value; }
        }
        [CategoryAttribute("方法参数信息"), DisplayName("提取边缘灰度平滑Sigma")]
        public double dSigma
        {
            get { return Sigma; }
            set { Sigma = value; }
        }

        [CategoryAttribute ("方法参数信息"), DisplayName ("提取边缘灰度差最小值")]
        public double dLowThreshold
        {
            get { return LowThreshold; }
            set { LowThreshold = value; }
        }

        [CategoryAttribute ("方法参数信息"), DisplayName ("提取边缘灰度差最大值")]
        public double dHighThreshold
        {
            get { return HighThreshold; }
            set { HighThreshold = value; }
        }

        [CategoryAttribute ("方法参数信息"), DisplayName ("筛选线段最小长度")]
        public double dMinLineLen
        {
            get { return MinLineLen; }
            set { MinLineLen = value; }
        }

        [CategoryAttribute ("方法参数信息"), DisplayName ("筛选线段最大长度")]
        public double dMaxLineLen
        {
            get { return MaxLineLen; }
            set { MaxLineLen = value; }
        }

        [CategoryAttribute ("方法参数信息"), DisplayName ("第一条边索引")]
        public int nFirstIndex
        {
            get { return FirstEdgesIndex; }
            set { if (value > 0) FirstEdgesIndex = value; }
        }

        [CategoryAttribute ("方法参数信息"), DisplayName ("第二条边索引")]
        public int nSecondIndex
        {
            get { return SecondEdgesIndex; }
            set { if (value > 1) SecondEdgesIndex = value; }
        }
        [CategoryAttribute ("方法参数信息"), DisplayName ("边缘排序方式")]
        public EdgesSortMode emSortMode
        {
            get { return SortEdgesMode; }
            set { SortEdgesMode = value; }
        }

        [Category ("测量输出项"), DisplayName ("配置输出项")]
        public List<CirLineMeasureOutputParam> MeasureOutputParam { get; set; } = new List<CirLineMeasureOutputParam>();
    }

    public class CirLineDistJudgeParam : JudgeParam
    {
        //public int JudgeMode { get; set; }
        public bool isDistJudge = false;
        public double distJudgeMin = 0;
        public double distJudgeMax = 1;
        [Category ("线宽卡控参数"), DisplayName ("是否卡控")]
        public bool IsDistJudge
        {
            get{ return isDistJudge; }
            set { isDistJudge = value; }    
        }
        [Category ("线宽卡控参数"), DisplayName ("最小值")]
        public double DistJudgeMin
        {
            get { return distJudgeMin; }
            set { distJudgeMin = value; }
        }
        [Category ("线宽卡控参数"), DisplayName ("最大值")]
        public double DistJudgeMax
        {
            get { return distJudgeMax; }
            set { distJudgeMax = value; }
        }
    }
    //量测方法输出参数配置
    public class CirLineMeasureOutputParam
    {
        public CirLineMeasureOutputParam() { }
        public CirLineMeasureOutputParam(bool isoutput, CirLineResultDataType type, string outNmae)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
        }
        public CirLineMeasureOutputParam(bool isoutput, CirLineResultDataType type, string outNmae, double data, JudgeResultType judgeResult)
        {
            IsOutput = isoutput;
            DataType = type;
            StrOutName = outNmae;
            DataValue = data;
            JudgeResult = judgeResult;
        }
        [Category ("弧线宽测量输出项"), DisplayName ("是否输出")]
        public bool IsOutput { get; set; } = true;
        [Category ("弧线宽测量输出项"), DisplayName ("输出项类型")]
        public CirLineResultDataType DataType { get; set; } = CirLineResultDataType.上宽;
        [Category ("弧线宽测量输出项"), DisplayName ("输出项名称")]
        public string StrOutName { get; set; } = "上宽";
        [Browsable (false)]
        public double DataValue = 0;//数据
        [Browsable (false)]
        public JudgeResultType JudgeResult = JudgeResultType.None;
    }
    public class CirLineDistMeasureInspectedInfo : CryInspectedInfo
    {
        public CirLineDistMeasureInspectedInfo(string regionName, string methName, InspectMethType inspectMethType) : base (regionName, methName, inspectMethType)
        {
            ;
        }
        /// <summary>
        /// 区域颜色
        /// </summary>
        public Color RegionColor;

        public double dMinDisc = -1;
        public double dMaxDisc = -1;
        public double dMidDisc = -1;
        //矩形的输出项
        public List<CirLineMeasureOutputParam> list_OutputData = new List<CirLineMeasureOutputParam> ();
        //判断结果
        public JudgeResultType strMinAnalyResult = JudgeResultType.None;
        public JudgeResultType strMaxAnalyResult = JudgeResultType.None;
        public JudgeResultType strMidAnalyResult = JudgeResultType.None;
    }
    //结果的枚举类型
    public enum CirLineResultDataType
    {
        下宽,
        上宽,
        中宽,
    }
}
