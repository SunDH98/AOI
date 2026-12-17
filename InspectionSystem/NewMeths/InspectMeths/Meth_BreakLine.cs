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
    public class Meth_BreakLine : Re_Threshold,ICOTInspectMeth,IUnionAnalyzeJudge
    {
        public Meth_BreakLine(string regionDir,string methName):base(regionDir,methName, InspectMethType.断线检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.断线检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.断线检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.断线检测 + "_" + methName + "\\" + "BaseParam.xml";
               
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.断线检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                } 
                else
                {
                    baseParam.MethType = InspectMethType.断线检测;
                    baseParam.MethName = methName;
                }

            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.断线检测.ToString() + "_" + methName + "初始化失败");
                Log.Exception(ex);

            }

        }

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

        public BreakLineBaseParam baseParam = new BreakLineBaseParam();
        public BreakLineInspectParam inspectParam=new BreakLineInspectParam();
        public BreakLineJudgeParam judgeParam = new BreakLineJudgeParam();

    

        public InitStatus initStatus;


        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_BreakLine)
            {
                Meth_BreakLine Meth = meth as Meth_BreakLine;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_BreakLine)
            {
                Meth_BreakLine Meth = meth as Meth_BreakLine;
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
                switch ((MethBreakLineAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethBreakLineAnalyzeType.断开个数:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.LineBreakPointNumMin, judgeParam.LineBreakPointNumMax);
                        break;
                    case MethBreakLineAnalyzeType.断线百分比长度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.LineLengthMin, judgeParam.LineLengthMax);
                        break;
                    case MethBreakLineAnalyzeType.最长断开长度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.MaxBreakLengthMin, judgeParam.MaxBreakLengthMax);
                        break;
                    case MethBreakLineAnalyzeType.总断开长度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.BreakLengthMin, judgeParam.BreakLengthMax);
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
        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.断线检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.断线检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.断线检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ThresParamFilePath = newRegionPath + "\\" + InspectMethType.断线检测 + "_" + baseParam.MethName + "\\" + "ThresholdParam.xml";
                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + InspectMethType.断线检测 + "_" + baseParam.MethName + "更新路径异常");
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(BreakLineInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(BreakLineBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(BreakLineJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as BreakLineInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as BreakLineJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as BreakLineBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethBreakLineAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethBreakLineAnalyzeType));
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
                    if (inspectParam is BreakLineInspectParam)
                    {
                        this.inspectParam = inspectParam as BreakLineInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is BreakLineJudgeParam)
                    {
                        this.judgeParam = judgeParam as BreakLineJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is BreakLineBaseParam)
                    {
                        this.baseParam = baseParam as BreakLineBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(BreakLineInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(BreakLineJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(BreakLineBaseParam));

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


        #endregion


        #region old
        //public bool StartColorInspect(List<HObject> img, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{

        //    Inspect(img, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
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

        //    //有没有开启断线检测
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        DateTime dateTime1 = DateTime.Now;
        //        BreakLineInspectedInfo InspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject aimRegion;
        //        HObject tranRegion;
        //        HObject tranRegion2;
        //        HObject tranRegion3;
        //        HObject tranRegion4;
        //        HObject tranRegion5;
        //        HObject emptyRegion;
        //        HObject countourXLD;
        //        HObject filterCountourXLD;
        //        HObject removeRegion;

        //        HOperatorSet.GenEmptyObj(out aimRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion2);
        //        HOperatorSet.GenEmptyObj(out tranRegion3);
        //        HOperatorSet.GenEmptyObj(out tranRegion4);
        //        HOperatorSet.GenEmptyObj(out tranRegion5);
        //        HOperatorSet.GenEmptyObj(out countourXLD);
        //        HOperatorSet.GenEmptyObj(out filterCountourXLD);
        //        HOperatorSet.GenEmptyObj(out removeRegion);
        //        HOperatorSet.GenEmptyRegion(out emptyRegion);

        //        HTuple num = new HTuple();
        //        HTuple hv_SkeletonContLength = new HTuple();
        //        HTuple hv_SkeletonContLengthSum = new HTuple();
        //        HTuple isEqual = new HTuple();
        //        HTuple isClosed = new HTuple();


        //        double LineRation;
        //        double breakNum;
        //        #endregion

        //        //根据单颗进行提取，并进行Gain值提取
        //        for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
        //        {
        //            try
        //            {
        //                //测试模式下不管OK  或者NG都要进行检测
        //                InspectedInfo = new BreakLineInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                InspectedInfo.RegionColor = regionParam.RegionColor;
        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

        //                DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
        //                aimRegion.Dispose();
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
        //                    Thresholding(imgs, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out aimRegion);
        //                }
        //                else
        //                {
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", cryInspectMes[CryIndex].AffineRegion.Clone()));
        //                    }

        //                    Thresholding(imgs, cryInspectMes[CryIndex].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out aimRegion);
        //                }

        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(aimRegion, emptyRegion, out isEqual);
        //                    if (isEqual.Length > 0 && isEqual != 1)
        //                    {
        //                        defectInfo_Thres.AddDefectRegion(aimRegion);
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                    else
        //                    {
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                }


        //                tranRegion.Dispose();
        //                HOperatorSet.Connection(aimRegion, out tranRegion);
        //                tranRegion2.Dispose();
        //                HOperatorSet.SelectShape(tranRegion, out tranRegion2, "area", "and", inspectParam.FilterSizeMin, 9999999999);
        //                tranRegion.Dispose();
        //                HOperatorSet.FillUpShape(tranRegion2, out tranRegion, "area", 1, 3);

        //                if (inspectParam.ThickLine)
        //                {
        //                    tranRegion3.Dispose();
        //                    HOperatorSet.DilationCircle(tranRegion, out tranRegion3, 1.5);
        //                    tranRegion2.Dispose();
        //                    HOperatorSet.GenContourRegionXld(tranRegion3, out tranRegion2, "center");
        //                    tranRegion.Dispose();
        //                    HOperatorSet.SmoothContoursXld(tranRegion2, out tranRegion, 9);
        //                    tranRegion2.Dispose();
        //                    HOperatorSet.GenRegionContourXld(tranRegion, out tranRegion2, "margin");

        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("线边界", tranRegion2.Clone()));
        //                    }
        //                    tranRegion3.Dispose();
        //                    HOperatorSet.GenRegionContourXld(tranRegion, out tranRegion3, "filled");
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("线范围", tranRegion3.Clone()));
        //                    }
        //                    tranRegion.Dispose();
        //                    HOperatorSet.Difference(tranRegion3, tranRegion2, out tranRegion);

        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("瑕疵线", tranRegion.Clone()));
        //                    }
        //                }

        //                aimRegion.Dispose();
        //                HOperatorSet.Skeleton(tranRegion, out aimRegion);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("结构细线", aimRegion.Clone()));
        //                }
        //                tranRegion3.Dispose();
        //                HOperatorSet.SelectShape(aimRegion, out tranRegion3, "area", "and", 1, inspectParam.DefectSizeMin);
        //                num.Dispose();
        //                HOperatorSet.CountObj(tranRegion3, out num);
        //                removeRegion.Dispose();
        //                removeRegion.GenEmptyObj();
        //                for (int i = 0; i < num; i++)
        //                {
        //                    tranRegion4.Dispose();
        //                    HOperatorSet.SelectObj(tranRegion3, out tranRegion4, i + 1);
        //                    tranRegion5.Dispose();
        //                    HOperatorSet.Intersection(cryInspectMes[CryIndex].AffineRegion, tranRegion4, out tranRegion5);
        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(tranRegion5, emptyRegion, out isEqual);
        //                    if (isEqual.Length > 0 && isEqual == 1)
        //                    {
        //                        HObject tran;
        //                        HOperatorSet.Union2(removeRegion, tranRegion4, out tran);
        //                        removeRegion.Dispose();
        //                        removeRegion = tran;
        //                    }
        //                }
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("过滤区域", removeRegion.Clone()));
        //                }
        //                tranRegion5.Dispose();
        //                HOperatorSet.Difference(aimRegion, removeRegion, out tranRegion5);
        //                aimRegion.Dispose();
        //                HOperatorSet.SelectShape(tranRegion5, out aimRegion, "area", "and", 1, 99999999999);


        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(aimRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    DefectInfo defectInfoLine = new DefectInfo("线");
        //                    countourXLD.Dispose();
        //                    HOperatorSet.GenContoursSkeletonXld(aimRegion, out countourXLD, 1, "filter");
        //                    filterCountourXLD.Dispose();
        //                    HOperatorSet.UnionAdjacentContoursXld(countourXLD, out filterCountourXLD, 2, 2, "attr_keep");
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        HTuple count;
        //                        HOperatorSet.CountObj(filterCountourXLD, out count);
        //                        HObject reg = new HObject();
        //                        reg.GenEmptyObj();
        //                        HObject regPloy = new HObject();
        //                        regPloy.GenEmptyObj();
        //                        HObject reg1 = new HObject();
        //                        reg1.GenEmptyObj();
        //                        HObject unionRegion = new HObject();
        //                        unionRegion.GenEmptyObj();
        //                        HTuple row = new HTuple(), col = new HTuple(), phi = new HTuple(), len = new HTuple();

        //                        for (int i = 0; i < count; i++)
        //                        {
        //                            HOperatorSet.SelectObj(filterCountourXLD, out reg, i + 1);
        //                            HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
        //                            HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
        //                            HOperatorSet.GenRegionPolygon(out reg1, row, col);
        //                            HObject tran;
        //                            HOperatorSet.Union2(unionRegion, reg1, out tran);
        //                            unionRegion.Dispose();
        //                            unionRegion = tran;
        //                        }
        //                        defectInfoLine.AddNodeDefect("线初成", unionRegion.Clone());
        //                        reg.Dispose();
        //                        reg1.Dispose();
        //                        regPloy.Dispose();
        //                        unionRegion.Dispose();

        //                        row.Dispose();
        //                        col.Dispose();
        //                        phi.Dispose();
        //                        len.Dispose();
        //                        count.Dispose();
        //                    }
        //                    countourXLD.Dispose();
        //                    HOperatorSet.SelectShapeXld(filterCountourXLD, out countourXLD, "contlength", "and", inspectParam.FilterSizeMin, 9999999999);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        HTuple count;
        //                        HOperatorSet.CountObj(countourXLD, out count);
        //                        HObject reg = new HObject();
        //                        reg.GenEmptyObj();
        //                        HObject regPloy = new HObject();
        //                        regPloy.GenEmptyObj();
        //                        HObject reg1 = new HObject();
        //                        reg1.GenEmptyObj();
        //                        HObject unionRegion = new HObject();
        //                        unionRegion.GenEmptyObj();
        //                        HTuple row = new HTuple(), col = new HTuple(), phi = new HTuple(), len = new HTuple();

        //                        for (int i = 0; i < count; i++)
        //                        {
        //                            HOperatorSet.SelectObj(countourXLD, out reg, i + 1);
        //                            HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
        //                            HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
        //                            HOperatorSet.GenRegionPolygon(out reg1, row, col);
        //                            HObject tran;
        //                            HOperatorSet.Union2(unionRegion, reg1, out tran);
        //                            unionRegion.Dispose();
        //                            unionRegion = tran;
        //                        }
        //                        defectInfoLine.AddDefectRegion(unionRegion);
        //                        defectInfoLine.AddNodeDefect("线", unionRegion.Clone());
        //                        reg.Dispose();
        //                        reg1.Dispose();
        //                        regPloy.Dispose();
        //                        unionRegion.Dispose();

        //                        row.Dispose();
        //                        col.Dispose();
        //                        phi.Dispose();
        //                        len.Dispose();
        //                        count.Dispose();
        //                    }
        //                    num.Dispose();
        //                    HOperatorSet.CountObj(countourXLD, out num);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        HObject reg = new HObject();
        //                        reg.GenEmptyObj();
        //                        HObject regPloy = new HObject();
        //                        regPloy.GenEmptyObj();
        //                        HObject reg1 = new HObject();
        //                        reg1.GenEmptyObj();
        //                        HTuple row = new HTuple(), col = new HTuple(), phi = new HTuple(), len = new HTuple();

        //                        for (int i = 0; i < num; i++)
        //                        {
        //                            HOperatorSet.SelectObj(countourXLD, out reg, i + 1);
        //                            HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
        //                            HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
        //                            HOperatorSet.GenRegionPolygon(out reg1, row, col);
        //                            defectInfoLine.AddNodeDefect("Line" + i, reg1.Clone());
        //                        }

        //                        reg.Dispose();
        //                        reg1.Dispose();
        //                        regPloy.Dispose();
        //                        row.Dispose();

        //                        defectMethInfo.defectInfos.Add(defectInfoLine);
        //                    }

        //                    breakNum = num.I;
        //                    double regionNum;
        //                    //使用了区域分割之后区域的大小会改变
        //                    if (regionParam.IsUseClipRegion)
        //                    {
        //                        regionNum = regionParam.clipRegionShapeParams[CryIndex].RegionNum;
        //                    }
        //                    else
        //                    {
        //                        regionNum = regionParam.RegionNum;
        //                    }
        //                    if (inspectParam.ClosedContour)
        //                    {
        //                        isClosed.Dispose();
        //                        HOperatorSet.TestClosedXld(countourXLD, out isClosed);


        //                        for (int i = 0; i < isClosed.Length; i++)
        //                        {
        //                            if (i > regionNum)
        //                            {
        //                                break;
        //                            }
        //                            if (isClosed[i] == 0)
        //                            {
        //                                breakNum++;
        //                                if (runMode == RunMode.单颗模式)
        //                                {
        //                                    HObject tran;
        //                                    HOperatorSet.SelectObj(countourXLD, out tran, i + 1);
        //                                    defectMethInfo.defectInfos.Add(new DefectInfo("未闭合轮廓" + i, tran.Clone()));
        //                                    tran.Dispose();
        //                                }
        //                            }
        //                        }
        //                    }
        //                    breakNum = breakNum - regionNum;

        //                    if (num.I > 0)
        //                    {
        //                        hv_SkeletonContLength.Dispose();
        //                        HOperatorSet.LengthXld(countourXLD, out hv_SkeletonContLength);
        //                        hv_SkeletonContLengthSum.Dispose();
        //                        HOperatorSet.TupleSum(hv_SkeletonContLength, out hv_SkeletonContLengthSum);
        //                        //可能有两个
        //                        if (regionParam.IsUseClipRegion)
        //                        {
        //                            LineRation = hv_SkeletonContLengthSum.D / regionParam.clipRegionShapeParams[CryIndex].RegionSkeletonLength;
        //                        }
        //                        else
        //                        {
        //                            LineRation = hv_SkeletonContLengthSum.D / regionParam.RegionSkeletonLength;
        //                        }

        //                        LineRation = LineRation * 100;
        //                    }
        //                    else
        //                    {
        //                        breakNum = 0;
        //                        LineRation = 0;
        //                    }
        //                }
        //                else
        //                {
        //                    breakNum = 0;
        //                    LineRation = 0;
        //                }
        //                //检测添加信息
        //                InspectedInfo.BreakLineNum = breakNum;
        //                InspectedInfo.BreakLineLengthRation = LineRation;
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
        //                //长度判断
        //                if ((judgeParam.JudgeMode & 0x01) != 0)
        //                {

        //                    if (judgeParam.JudgeDefectArea)
        //                    {
        //                        if (InspectedInfo.BreakLineLengthRation < judgeParam.LineLengthMax && InspectedInfo.BreakLineLengthRation > judgeParam.LineLengthMin)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.断线百分比长度在设定范围内.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }

        //                    }
        //                    else
        //                    {
        //                        if (InspectedInfo.BreakLineLengthRation > judgeParam.LineLengthMax)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.断线百分比长度过长.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, aimRegion, out inspectResult.AllInspectRegion);
        //                            }
        //                            goto JudegeStatusEnd;

        //                            //判为NG
        //                        }

        //                        if (InspectedInfo.BreakLineLengthRation < judgeParam.LineLengthMin)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.断线百分比长度过短.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, aimRegion, out inspectResult.AllInspectRegion);
        //                            }
        //                            goto JudegeStatusEnd;
        //                        }
        //                    }

        //                }
        //                //断开数判断
        //                if ((judgeParam.JudgeMode & 0x02) != 0)
        //                {
        //                    if (judgeParam.JudgeDefectArea)
        //                    {
        //                        if (InspectedInfo.BreakLineNum < judgeParam.LineBreakPointNumMax && InspectedInfo.BreakLineNum > judgeParam.LineBreakPointNumMin)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.断开数目在设定范围内.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }

        //                    }
        //                    else
        //                    {
        //                        if (InspectedInfo.BreakLineNum > judgeParam.LineBreakPointNumMax)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.断开数目过多.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, aimRegion, out inspectResult.AllInspectRegion);
        //                            }
        //                            goto JudegeStatusEnd;

        //                        }
        //                        else if (InspectedInfo.BreakLineNum < judgeParam.LineBreakPointNumMin)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.断开数目过少.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, aimRegion, out inspectResult.AllInspectRegion);
        //                            }
        //                            goto JudegeStatusEnd;
        //                        }
        //                    }

        //                }
        //            JudegeStatusEnd:;
        //                #endregion

        //            }
        //            catch (Exception ex)
        //            {
        //                cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
        //                "999",
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType));

        //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                Log.Exception(ex);

        //            }
        //        }

        //        #region 变量释放

        //        aimRegion.Dispose();
        //        tranRegion.Dispose();
        //        tranRegion2.Dispose();
        //        tranRegion3.Dispose();
        //        tranRegion4.Dispose();
        //        tranRegion5.Dispose();
        //        emptyRegion.Dispose();
        //        countourXLD.Dispose();
        //        filterCountourXLD.Dispose();
        //        removeRegion.Dispose();


        //        num.Dispose();
        //        hv_SkeletonContLength.Dispose();
        //        hv_SkeletonContLengthSum.Dispose();
        //        isEqual.Dispose();
        //        isClosed.Dispose();
        //        #endregion
        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //    }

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
        //    BreakLineInspectedInfo InspectedInfo;
        //    //有没有开启断线检测
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject aimRegion;
        //        HObject tranRegion;
        //        HObject tranRegion2;
        //        HObject tranRegion3;
        //        HObject emptyRegion;
        //        HObject countourXLD;
        //        HObject filterCountourXLD;

        //        HOperatorSet.GenEmptyObj(out aimRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion2);
        //        HOperatorSet.GenEmptyObj(out tranRegion3);
        //        HOperatorSet.GenEmptyObj(out countourXLD);
        //        HOperatorSet.GenEmptyObj(out filterCountourXLD);
        //        HOperatorSet.GenEmptyRegion(out emptyRegion);

        //        HTuple num = new HTuple();
        //        HTuple hv_SkeletonContLength = new HTuple(), hv_SkeletonContLengthSum = new HTuple();
        //        HTuple isEqual = new HTuple();
        //        HTuple isClosed = new HTuple();


        //        double LineRation;
        //        double breakNum;
        //        #endregion

        //        //根据单颗进行提取，并进行Gain值提取
        //        for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
        //        {
        //            try
        //            {
        //                //测试模式下不管OK  或者NG都要进行检测
        //                InspectedInfo = new BreakLineInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                InspectedInfo.RegionColor = regionParam.RegionColor;
        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

        //                if (cryInspectMes[CryIndex].Result == false)
        //                {
        //                    if (runMode == RunMode.自动模式)
        //                    {
        //                        continue;
        //                    }
        //                    else
        //                    {
        //                        goto Inspect;
        //                    }

        //                }

        //            Inspect:
        //                DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
        //                aimRegion.Dispose();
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
        //                    Thresholding(imgs, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out aimRegion);
        //                }
        //                else
        //                {
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", cryInspectMes[CryIndex].AffineRegion.Clone()));
        //                    }

        //                    Thresholding(imgs, cryInspectMes[CryIndex].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out aimRegion);
        //                }

        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(aimRegion, emptyRegion, out isEqual);
        //                    if (isEqual.Length > 0 && isEqual != 1)
        //                    {
        //                        defectInfo_Thres.AddDefectRegion(aimRegion);
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                    else
        //                    {
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                }
        //                tranRegion.Dispose();
        //                HOperatorSet.Connection(aimRegion, out tranRegion);
        //                tranRegion2.Dispose();
        //                HOperatorSet.SelectShape(tranRegion, out tranRegion2, "area", "and", inspectParam.FilterSizeMin, 9999999999);
        //                tranRegion.Dispose();
        //                HOperatorSet.FillUpShape(tranRegion2, out tranRegion, "area", 1, 3);
        //                if (inspectParam.ThickLine)
        //                {
        //                    tranRegion3.Dispose();
        //                    HOperatorSet.DilationCircle(tranRegion, out tranRegion3, 2);
        //                    tranRegion2.Dispose();
        //                    HOperatorSet.GenContourRegionXld(tranRegion3, out tranRegion2, "center");
        //                    tranRegion.Dispose();
        //                    HOperatorSet.SmoothContoursXld(tranRegion2, out tranRegion, 9);
        //                    tranRegion2.Dispose();
        //                    HOperatorSet.GenRegionContourXld(tranRegion, out tranRegion2, "margin");
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("线边界", tranRegion2.Clone()));
        //                    }
        //                    tranRegion3.Dispose();
        //                    HOperatorSet.GenRegionContourXld(tranRegion, out tranRegion3, "filled");
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("线范围", tranRegion3.Clone()));
        //                    }
        //                    tranRegion.Dispose();
        //                    HOperatorSet.Difference(tranRegion3, tranRegion2, out tranRegion);

        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("瑕疵线", tranRegion.Clone()));
        //                    }
        //                }

        //                aimRegion.Dispose();
        //                HOperatorSet.Skeleton(tranRegion, out aimRegion);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("结构细线", aimRegion.Clone()));
        //                }
        //                DefectInfo defectInfoLine = new DefectInfo("线");

        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(aimRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    countourXLD.Dispose();
        //                    HOperatorSet.GenContoursSkeletonXld(aimRegion, out countourXLD, 1, "filter");
        //                    filterCountourXLD.Dispose();
        //                    HOperatorSet.UnionAdjacentContoursXld(countourXLD, out filterCountourXLD, 2, 2, "attr_keep");
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        HTuple count;
        //                        HOperatorSet.CountObj(filterCountourXLD, out count);
        //                        HObject reg = new HObject();
        //                        reg.GenEmptyObj();
        //                        HObject regPloy = new HObject();
        //                        regPloy.GenEmptyObj();
        //                        HObject reg1 = new HObject();
        //                        reg1.GenEmptyObj();
        //                        HObject unionRegion = new HObject();
        //                        unionRegion.GenEmptyObj();
        //                        HTuple row = new HTuple(), col = new HTuple(), phi = new HTuple(), len = new HTuple();

        //                        for (int i = 0; i < count; i++)
        //                        {
        //                            HOperatorSet.SelectObj(filterCountourXLD, out reg, i + 1);
        //                            HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
        //                            HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
        //                            HOperatorSet.GenRegionPolygon(out reg1, row, col);
        //                            HObject tran;
        //                            HOperatorSet.Union2(unionRegion, reg1, out tran);
        //                            unionRegion.Dispose();
        //                            unionRegion = tran;
        //                        }
        //                        defectInfoLine.AddNodeDefect("线初成", unionRegion.Clone());
        //                        reg.Dispose();
        //                        reg1.Dispose();
        //                        regPloy.Dispose();
        //                        unionRegion.Dispose();

        //                        row.Dispose();
        //                        col.Dispose();
        //                        phi.Dispose();
        //                        len.Dispose();
        //                        count.Dispose();
        //                    }
        //                    countourXLD.Dispose();
        //                    HOperatorSet.SelectShapeXld(filterCountourXLD, out countourXLD, "contlength", "and", inspectParam.FilterSizeMin, 9999999999);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        HTuple count;
        //                        HOperatorSet.CountObj(countourXLD, out count);
        //                        HObject reg = new HObject();
        //                        reg.GenEmptyObj();
        //                        HObject regPloy = new HObject();
        //                        regPloy.GenEmptyObj();
        //                        HObject reg1 = new HObject();
        //                        reg1.GenEmptyObj();
        //                        HObject unionRegion = new HObject();
        //                        unionRegion.GenEmptyObj();
        //                        HTuple row = new HTuple(), col = new HTuple(), phi = new HTuple(), len = new HTuple();

        //                        for (int i = 0; i < count; i++)
        //                        {
        //                            HOperatorSet.SelectObj(countourXLD, out reg, i + 1);
        //                            HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
        //                            HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
        //                            HOperatorSet.GenRegionPolygon(out reg1, row, col);
        //                            HObject tran;
        //                            HOperatorSet.Union2(unionRegion, reg1, out tran);
        //                            unionRegion.Dispose();
        //                            unionRegion = tran;
        //                        }
        //                        defectInfoLine.AddDefectRegion(unionRegion);
        //                        defectInfoLine.AddNodeDefect("线", unionRegion.Clone());
        //                        reg.Dispose();
        //                        reg1.Dispose();
        //                        regPloy.Dispose();
        //                        unionRegion.Dispose();

        //                        row.Dispose();
        //                        col.Dispose();
        //                        phi.Dispose();
        //                        len.Dispose();
        //                        count.Dispose();
        //                    }
        //                    num.Dispose();
        //                    HOperatorSet.CountObj(countourXLD, out num);
        //                    if (runMode==RunMode.单颗模式)
        //                    {
        //                        HObject reg = new HObject();
        //                        reg.GenEmptyObj();
        //                        HObject regPloy = new HObject();
        //                        regPloy.GenEmptyObj();
        //                        HObject reg1 = new HObject();
        //                        reg1.GenEmptyObj();
        //                        HTuple row = new HTuple(), col = new HTuple(), phi = new HTuple(), len = new HTuple();

        //                        for (int i = 0; i < num; i++)
        //                        {
        //                            HOperatorSet.SelectObj(countourXLD, out reg, i + 1);
        //                            HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
        //                            HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
        //                            HOperatorSet.GenRegionPolygon(out reg1, row, col);
        //                            defectInfoLine.AddNodeDefect("Line" + i, reg1.Clone());
        //                        }

        //                        reg.Dispose();
        //                        reg1.Dispose();
        //                        regPloy.Dispose();
        //                        row.Dispose();

        //                    }

        //                    defectMethInfo.defectInfos.Add(defectInfoLine);
        //                    breakNum = num.I;
        //                    double regionNum;
        //                    //使用了区域分割之后区域的大小会改变
        //                    if (regionParam.IsUseClipRegion)
        //                    {
        //                        regionNum= regionParam.clipRegionShapeParams[CryIndex].RegionNum;
        //                    }
        //                    else
        //                    {
        //                        regionNum=  regionParam.RegionNum;
        //                    }
        //                    if (inspectParam.ClosedContour)
        //                    {
        //                        isClosed.Dispose();
        //                        HOperatorSet.TestClosedXld(countourXLD, out isClosed);


        //                        for (int i = 0; i < isClosed.Length; i++)
        //                        {
        //                            if (i > regionNum)
        //                            {
        //                                break;
        //                            }
        //                            if (isClosed[i] == 0)
        //                            {
        //                                breakNum++;
        //                                if (runMode == RunMode.单颗模式)
        //                                {
        //                                    HObject tran;
        //                                    HOperatorSet.SelectObj(countourXLD, out tran, i + 1);
        //                                    defectMethInfo.defectInfos.Add(new DefectInfo("未闭合轮廓" + i, tran.Clone()));
        //                                    tran.Dispose();
        //                                }
        //                            }
        //                        }
        //                    }
        //                    breakNum = breakNum - regionNum;

        //                    if (num.I > 0)
        //                    {
        //                        hv_SkeletonContLength.Dispose();
        //                        HOperatorSet.LengthXld(countourXLD, out hv_SkeletonContLength);
        //                        hv_SkeletonContLengthSum.Dispose();
        //                        HOperatorSet.TupleSum(hv_SkeletonContLength, out hv_SkeletonContLengthSum);
        //                        //可能有两个
        //                        if (regionParam.IsUseClipRegion)
        //                        {
        //                            LineRation = hv_SkeletonContLengthSum.D / regionParam.clipRegionShapeParams[CryIndex].RegionSkeletonLength;
        //                        }
        //                        else
        //                        {
        //                            LineRation = hv_SkeletonContLengthSum.D / regionParam.RegionSkeletonLength;
        //                        }

        //                        LineRation = LineRation * 100;
        //                    }
        //                    else
        //                    {
        //                        breakNum = 0;
        //                        LineRation = 0;
        //                    }
        //                }
        //                else
        //                {
        //                    breakNum = 0;
        //                    LineRation = 0;
        //                }
        //                //检测添加信息
        //                InspectedInfo.BreakLineNum = breakNum;
        //                InspectedInfo.BreakLineLengthRation = LineRation;
        //                cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                    if (defectRegion != null)
        //                    {
        //                        defectRegion.methInspectInfos.Add(defectMethInfo);
        //                    }
        //                }
        //                if (cryInspectMes[CryIndex].Result != false)
        //                {
        //                    #region 瑕疵判断
        //                    //长度判断
        //                    if ((judgeParam.JudgeMode & 0x01) != 0)
        //                    {
        //                        if (InspectedInfo.BreakLineLengthRation > judgeParam.LineLengthMax)
        //                        {
        //                            cryInspectMes[CryIndex].Result = false;
        //                            cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;
        //                            cryInspectMes[CryIndex].CryNGReason = CryNG.断线百分比长度过长.ToString();
        //                            cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
        //                            cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();

        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, aimRegion, out inspectResult.AllInspectRegion);
        //                            }


        //                            //判为NG
        //                        }
        //                        else if (InspectedInfo.BreakLineLengthRation < judgeParam.LineLengthMin)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].Result = false;
        //                            cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;
        //                            cryInspectMes[CryIndex].CryNGReason = CryNG.断线百分比长度过短.ToString();
        //                            cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
        //                            cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, aimRegion, out inspectResult.AllInspectRegion);
        //                            }
        //                        }
        //                    }
        //                    //断开数判断
        //                    if ((judgeParam.JudgeMode & 0x02) != 0)
        //                    {
        //                        if (InspectedInfo.BreakLineNum > judgeParam.LineBreakPointNumMax)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].Result = false;
        //                            cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
        //                            cryInspectMes[CryIndex].CryNGReason = CryNG.断开数目过多.ToString();
        //                            cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
        //                            cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, aimRegion, out inspectResult.AllInspectRegion);
        //                            }


        //                        }
        //                        else if (InspectedInfo.BreakLineNum < judgeParam.LineBreakPointNumMin)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].Result = false;
        //                            cryInspectMes[CryIndex].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName;
        //                            cryInspectMes[CryIndex].CryNGReason = CryNG.断开数目过少.ToString();
        //                            cryInspectMes[CryIndex].Bin = baseParam.MethNGBin;
        //                            cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
        //                            if (runMode != RunMode.自动模式)
        //                            {
        //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, aimRegion, out inspectResult.AllInspectRegion);
        //                            }

        //                        }
        //                    }
        //                    #endregion
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                cryInspectMes[CryIndex].Result = false;
        //                cryInspectMes[CryIndex].CryNGLoca = CryNG.检测过程异常.ToString();
        //                cryInspectMes[CryIndex].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString();
        //                cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
        //                cryInspectMes[CryIndex].Bin = 999;

        //                if (logNet != null)
        //                {
        //                    Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName  + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                    Log.Exception(ex);
        //                }
        //            }
        //        }

        //        #region 变量释放

        //        aimRegion.Dispose();
        //        tranRegion.Dispose();
        //        tranRegion2.Dispose();
        //        tranRegion3.Dispose();
        //        emptyRegion.Dispose();
        //        countourXLD.Dispose();
        //        filterCountourXLD.Dispose();

        //        num.Dispose();
        //        hv_SkeletonContLength.Dispose();
        //        hv_SkeletonContLengthSum.Dispose();
        //        isEqual.Dispose();
        //        #endregion

        //    }

        //}
        #endregion


        public void StartDieInspect(List<HObject> globalImgs,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            //有没有开启断线检测
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                BreakLineInspectedInfo InspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;


                HObject inspectRegion;
                HObject endPoints;
                HObject jucPoints;

                HObject aimRegion;
                HObject tranRegion;
                HObject tranRegion2;
                HObject tranRegion3;
                HObject tranRegion4;
                HObject tranRegion5;
                HObject tranRegion6;
                HObject emptyRegion;
                HObject countourXLD;
                HObject filterCountourXLD;
                HObject removeRegion;

                HOperatorSet.GenEmptyObj(out inspectRegion);
                HOperatorSet.GenEmptyObj(out endPoints);
                HOperatorSet.GenEmptyObj(out jucPoints);
                HOperatorSet.GenEmptyObj(out aimRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out tranRegion2);
                HOperatorSet.GenEmptyObj(out tranRegion3);
                HOperatorSet.GenEmptyObj(out tranRegion4);
                HOperatorSet.GenEmptyObj(out tranRegion5);
                HOperatorSet.GenEmptyObj(out tranRegion6);
                HOperatorSet.GenEmptyObj(out countourXLD);
                HOperatorSet.GenEmptyObj(out filterCountourXLD);
                HOperatorSet.GenEmptyObj(out removeRegion);
                HOperatorSet.GenEmptyRegion(out emptyRegion);

                HTuple num = new HTuple();
                HTuple hv_SkeletonContLength = new HTuple();
                HTuple hv_SkeletonContLengthSum = new HTuple();
                HTuple isEqual = new HTuple();
                HTuple isClosed = new HTuple();

                HTuple row1 = new HTuple();
                HTuple col1 = new HTuple();
                HTuple row2 = new HTuple();
                HTuple col2 = new HTuple();
                HTuple interNum = new HTuple();
                HTuple minDistance = new HTuple();
               

                double LineRation;
                double breakNum;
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
                        InspectedInfo = new BreakLineInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                    
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                        DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
                        aimRegion.Dispose();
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
                            Thresholding(inspectImg, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out aimRegion);
                            inspectRegion.Dispose();
                            HOperatorSet.Connection(tranRegion, out inspectRegion);
                        }
                        else
                        {
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", region.Clone()));
                            }

                            Thresholding(inspectImg, region, defectInfo_Thres, runMode, regionParam.RegionName, out aimRegion);
                            inspectRegion.Dispose();
                            HOperatorSet.Connection(region, out inspectRegion);
                        }

                        if (runMode == RunMode.单颗模式)
                        {
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(aimRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                defectInfo_Thres.AddDefectRegion(aimRegion);
                                defectMethInfo.defectInfos.Add(defectInfo_Thres);
                            }
                            else
                            {
                                defectMethInfo.defectInfos.Add(defectInfo_Thres);
                            }
                        }


                        tranRegion.Dispose();
                        HOperatorSet.Connection(aimRegion, out tranRegion);
                        tranRegion2.Dispose();
                        HOperatorSet.SelectShape(tranRegion, out tranRegion2, "area", "and", inspectParam.FilterSizeMin, 9999999999);
                        tranRegion.Dispose();
                        HOperatorSet.FillUpShape(tranRegion2, out tranRegion, "area", 1, 3);

                        if (inspectParam.ThickLine)
                        {
                            tranRegion3.Dispose();
                            HOperatorSet.DilationCircle(tranRegion, out tranRegion3, 1.5);
                            tranRegion2.Dispose();
                            HOperatorSet.GenContourRegionXld(tranRegion3, out tranRegion2, "center");
                            tranRegion.Dispose();
                            HOperatorSet.SmoothContoursXld(tranRegion2, out tranRegion, 9);
                            tranRegion2.Dispose();
                            HOperatorSet.GenRegionContourXld(tranRegion, out tranRegion2, "margin");

                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("线边界", tranRegion2.Clone()));
                            }
                            tranRegion3.Dispose();
                            HOperatorSet.GenRegionContourXld(tranRegion, out tranRegion3, "filled");
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("线范围", tranRegion3.Clone()));
                            }
                            tranRegion.Dispose();
                            HOperatorSet.Difference(tranRegion3, tranRegion2, out tranRegion);

                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("瑕疵线", tranRegion.Clone()));
                            }
                        }

                        aimRegion.Dispose();
                        HOperatorSet.Skeleton(tranRegion, out aimRegion);
                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("结构细线", aimRegion.Clone()));
                        }

                        num.Dispose();
                        HOperatorSet.CountObj(inspectRegion, out num);

                        for (int i = 0; i < num; i++)
                        {
                            tranRegion.Dispose();
                            HOperatorSet.SelectObj(inspectRegion, out tranRegion, i + 1);
                            tranRegion3.Dispose();
                            HOperatorSet.Intersection(tranRegion, aimRegion, out tranRegion3);
                            tranRegion2.Dispose();
                            HOperatorSet.Connection(tranRegion3, out tranRegion2);

                            tranRegion3.Dispose();
                            HOperatorSet.SortRegion(tranRegion2, out tranRegion3, "first_point", "true", "row");

                            tranRegion2.Dispose();
                            HOperatorSet.SortRegion(tranRegion3, out tranRegion2, "first_point", "true", "column");

                            tranRegion3.Dispose(); jucPoints.Dispose();
                            HOperatorSet.JunctionsSkeleton(tranRegion2, out tranRegion3, out jucPoints);

                            endPoints.Dispose();
                            HOperatorSet.SelectShape(tranRegion3, out endPoints, "area", "and", 1, 9999999999999999);

                            interNum.Dispose();
                            HOperatorSet.CountObj(endPoints, out interNum);
                            if (interNum.I > 1)
                            {
                                for (int a = 0; a < interNum - 1; a++)
                                {
                                    tranRegion3.Dispose();
                                    HOperatorSet.SelectObj(endPoints, out tranRegion5, a + 1);
                                    tranRegion4.Dispose();
                                    HOperatorSet.SelectObj(endPoints, out tranRegion4, a + 2);
                                    minDistance.Dispose(); row1.Dispose(); col1.Dispose(); row2.Dispose(); col2.Dispose();
                                    HOperatorSet.DistanceRrMin(tranRegion5, tranRegion4, out minDistance, out row1, out col1, out row2, out col2);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        tranRegion6.Dispose();
                                        HOperatorSet.GenRegionLine(out tranRegion6, row1, col1, row2, col2);

                                        defectMethInfo.defectInfos.Add(new DefectInfo("断开区" + i + a, tranRegion6.Clone()));
                                    }

                                    InspectedInfo.BreakRegionLength += minDistance.D;
                                    if (InspectedInfo.MaxBreakRegionLength < minDistance.D)
                                    {
                                        InspectedInfo.MaxBreakRegionLength = minDistance.D;
                                    }
                                }
                            }

                        }


                        tranRegion3.Dispose();
                        HOperatorSet.SelectShape(aimRegion, out tranRegion3, "area", "and", 1, inspectParam.DefectSizeMin);
                        num.Dispose();
                        HOperatorSet.CountObj(tranRegion3, out num);
                        removeRegion.Dispose();
                        removeRegion.GenEmptyObj();
                        for (int i = 0; i < num; i++)
                        {
                            tranRegion4.Dispose();
                            HOperatorSet.SelectObj(tranRegion3, out tranRegion4, i + 1);
                            tranRegion5.Dispose();
                            HOperatorSet.Intersection(region, tranRegion4, out tranRegion5);
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(tranRegion5, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual == 1)
                            {
                                HObject tran;
                                HOperatorSet.Union2(removeRegion, tranRegion4, out tran);
                                removeRegion.Dispose();
                                removeRegion = tran;
                            }
                        }
                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("过滤区域", removeRegion.Clone()));
                        }
                        tranRegion5.Dispose();
                        HOperatorSet.Difference(aimRegion, removeRegion, out tranRegion5);
                        aimRegion.Dispose();
                        HOperatorSet.SelectShape(tranRegion5, out aimRegion, "area", "and", 1, 99999999999);


                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(aimRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            DefectInfo defectInfoLine = new DefectInfo("线");
                            countourXLD.Dispose();
                            HOperatorSet.GenContoursSkeletonXld(aimRegion, out countourXLD, 1, "filter");
                            filterCountourXLD.Dispose();
                            HOperatorSet.UnionAdjacentContoursXld(countourXLD, out filterCountourXLD, 2, 2, "attr_keep");
                            if (runMode == RunMode.单颗模式)
                            {
                                HTuple count;
                                HOperatorSet.CountObj(filterCountourXLD, out count);
                                HObject reg = new HObject();
                                reg.GenEmptyObj();
                                HObject regPloy = new HObject();
                                regPloy.GenEmptyObj();
                                HObject reg1 = new HObject();
                                reg1.GenEmptyObj();
                                HObject unionRegion = new HObject();
                                unionRegion.GenEmptyObj();
                                HTuple row = new HTuple(), col = new HTuple(), phi = new HTuple(), len = new HTuple();

                                for (int i = 0; i < count; i++)
                                {
                                    HOperatorSet.SelectObj(filterCountourXLD, out reg, i + 1);
                                    HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
                                    HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
                                    HOperatorSet.GenRegionPolygon(out reg1, row, col);
                                    HObject tran;
                                    HOperatorSet.Union2(unionRegion, reg1, out tran);
                                    unionRegion.Dispose();
                                    unionRegion = tran;
                                }
                                defectInfoLine.AddNodeDefect("线初成", unionRegion.Clone());
                                reg.Dispose();
                                reg1.Dispose();
                                regPloy.Dispose();
                                unionRegion.Dispose();

                                row.Dispose();
                                col.Dispose();
                                phi.Dispose();
                                len.Dispose();
                                count.Dispose();
                            }
                            countourXLD.Dispose();
                            HOperatorSet.SelectShapeXld(filterCountourXLD, out countourXLD, "contlength", "and", inspectParam.FilterSizeMin, 9999999999);
                            if (runMode == RunMode.单颗模式)
                            {
                                HTuple count;
                                HOperatorSet.CountObj(countourXLD, out count);
                                HObject reg = new HObject();
                                reg.GenEmptyObj();
                                HObject regPloy = new HObject();
                                regPloy.GenEmptyObj();
                                HObject reg1 = new HObject();
                                reg1.GenEmptyObj();
                                HObject unionRegion = new HObject();
                                unionRegion.GenEmptyObj();
                                HTuple row = new HTuple(), col = new HTuple(), phi = new HTuple(), len = new HTuple();

                                for (int i = 0; i < count; i++)
                                {
                                    HOperatorSet.SelectObj(countourXLD, out reg, i + 1);
                                    HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
                                    HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
                                    HOperatorSet.GenRegionPolygon(out reg1, row, col);
                                    HObject tran;
                                    HOperatorSet.Union2(unionRegion, reg1, out tran);
                                    unionRegion.Dispose();
                                    unionRegion = tran;
                                }
                                defectInfoLine.AddDefectRegion(unionRegion);
                                defectInfoLine.AddNodeDefect("线", unionRegion.Clone());
                                reg.Dispose();
                                reg1.Dispose();
                                regPloy.Dispose();
                                unionRegion.Dispose();

                                row.Dispose();
                                col.Dispose();
                                phi.Dispose();
                                len.Dispose();
                                count.Dispose();
                            }
                            num.Dispose();
                            HOperatorSet.CountObj(countourXLD, out num);
                            if (runMode == RunMode.单颗模式)
                            {
                                HObject reg = new HObject();
                                reg.GenEmptyObj();
                                HObject regPloy = new HObject();
                                regPloy.GenEmptyObj();
                                HObject reg1 = new HObject();
                                reg1.GenEmptyObj();
                                HTuple row = new HTuple(), col = new HTuple(), phi = new HTuple(), len = new HTuple();

                                for (int i = 0; i < num; i++)
                                {
                                    HOperatorSet.SelectObj(countourXLD, out reg, i + 1);
                                    HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
                                    HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
                                    HOperatorSet.GenRegionPolygon(out reg1, row, col);
                                    defectInfoLine.AddNodeDefect("Line" + i, reg1.Clone());
                                }

                                reg.Dispose();
                                reg1.Dispose();
                                regPloy.Dispose();
                                row.Dispose();

                                defectMethInfo.defectInfos.Add(defectInfoLine);
                            }

                            breakNum = num.I;
                            double regionNum;
                            //使用了区域分割之后区域的大小会改变
                      
                                regionNum = regionParam.RegionNum;
                        
                            if (inspectParam.ClosedContour)
                            {
                                isClosed.Dispose();
                                HOperatorSet.TestClosedXld(countourXLD, out isClosed);


                                for (int i = 0; i < isClosed.Length; i++)
                                {
                                    if (i > regionNum)
                                    {
                                        break;
                                    }
                                    if (isClosed[i] == 0)
                                    {
                                        breakNum++;
                                        if (runMode == RunMode.单颗模式)
                                        {
                                            HObject tran;
                                            HOperatorSet.SelectObj(countourXLD, out tran, i + 1);
                                            defectMethInfo.defectInfos.Add(new DefectInfo("未闭合轮廓" + i, tran.Clone()));
                                            tran.Dispose();
                                        }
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

                                LineRation = hv_SkeletonContLengthSum.D / regionParam.RegionSkeletonLength;


                                LineRation = LineRation * 100;
                            }
                            else
                            {
                                breakNum = 0;
                                LineRation = 0;
                            }
                        }
                        else
                        {
                            breakNum = 0;
                            LineRation = 0;
                        }
                        //检测添加信息
                        InspectedInfo.BreakLineNum = breakNum;
                        InspectedInfo.BreakLineLengthRation = LineRation;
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
                        JudgeAnalyzeCol(ErrorLocal, regionParam, cryInspectMes[CryIndex], commonDatas, InspectedInfo,out bool isMethError);
                        if (isMethError)
                        {
                            if (runMode != RunMode.自动模式)
                            {
                                HObject tran;
                                HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, aimRegion, out tran);
                                cryInspectMes[CryIndex].CryDefectArea.Dispose();
                                cryInspectMes[CryIndex].CryDefectArea = tran;
                            }
                        }
                        #region 瑕疵判断
                    //    //长度判断
                    //    if ((judgeParam.JudgeMode & 0x01) != 0)
                    //    {

                    //        if (judgeParam.JudgeDefectArea)
                    //        {
                    //            if (InspectedInfo.BreakLineLengthRation < judgeParam.LineLengthMax && InspectedInfo.BreakLineLengthRation > judgeParam.LineLengthMin)
                    //            {
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.断线百分比长度在设定范围内.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);
                    //                goto JudegeStatusEnd;
                    //            }

                    //        }
                    //        else
                    //        {
                    //            if (InspectedInfo.BreakLineLengthRation > judgeParam.LineLengthMax)
                    //            {
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.断线百分比长度过长.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);
                    //                if (runMode != RunMode.自动模式)
                    //                {
                    //                    HObject tran;
                    //                    HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, aimRegion, out tran);
                    //                    cryInspectMes[CryIndex].CryDefectArea.Dispose();
                    //                    cryInspectMes[CryIndex].CryDefectArea = tran;
                    //                }
                    //                goto JudegeStatusEnd;

                    //                //判为NG
                    //            }

                    //            if (InspectedInfo.BreakLineLengthRation < judgeParam.LineLengthMin)
                    //            {
                    //                //判为NG
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.断线百分比长度过短.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);
                    //                if (runMode != RunMode.自动模式)
                    //                {
                    //                    HObject tran;
                    //                    HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, aimRegion, out tran);
                    //                    cryInspectMes[CryIndex].CryDefectArea.Dispose();
                    //                    cryInspectMes[CryIndex].CryDefectArea = tran;
                    //                }
                    //                goto JudegeStatusEnd;
                    //            }
                    //        }

                    //    }
                    //    //断开数判断
                    //    if ((judgeParam.JudgeMode & 0x02) != 0)
                    //    {
                    //        if (judgeParam.JudgeDefectArea)
                    //        {
                    //            if (InspectedInfo.BreakLineNum < judgeParam.LineBreakPointNumMax && InspectedInfo.BreakLineNum > judgeParam.LineBreakPointNumMin)
                    //            {
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.断开数目在设定范围内.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);
                    //                goto JudegeStatusEnd;
                    //            }

                    //        }
                    //        else
                    //        {
                    //            if (InspectedInfo.BreakLineNum > judgeParam.LineBreakPointNumMax)
                    //            {
                    //                //判为NG
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.断开数目过多.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);
                    //                if (runMode != RunMode.自动模式)
                    //                {
                    //                    HObject tran;
                    //                    HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, aimRegion, out tran);
                    //                    cryInspectMes[CryIndex].CryDefectArea.Dispose();
                    //                    cryInspectMes[CryIndex].CryDefectArea = tran;
                    //                }
                    //                goto JudegeStatusEnd;

                    //            }
                    //            else if (InspectedInfo.BreakLineNum < judgeParam.LineBreakPointNumMin)
                    //            {
                    //                //判为NG
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.断开数目过少.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);
                    //                if (runMode != RunMode.自动模式)
                    //                {
                    //                    HObject tran;
                    //                    HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, aimRegion, out tran);
                    //                    cryInspectMes[CryIndex].CryDefectArea.Dispose();
                    //                    cryInspectMes[CryIndex].CryDefectArea = tran;
                    //                }
                    //                goto JudegeStatusEnd;
                    //            }
                    //        }

                    //    }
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

                aimRegion.Dispose();
                tranRegion.Dispose();
                tranRegion2.Dispose();
                tranRegion3.Dispose();
                tranRegion4.Dispose();
                tranRegion5.Dispose();
                emptyRegion.Dispose();
                countourXLD.Dispose();
                filterCountourXLD.Dispose();
                removeRegion.Dispose();


                num.Dispose();
                hv_SkeletonContLength.Dispose();
                hv_SkeletonContLengthSum.Dispose();
                isEqual.Dispose();
                isClosed.Dispose();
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

        public void JudgeAnalyzeCol(string errorLocal, RegionParam regionParam, CryInspectMes cryInspectMes, CommonDatas commonDatas, CryInspectedInfo cryInspectedInfo,out bool isMethError)
        {
            isMethError = false;
            if (cryInspectedInfo is BreakLineInspectedInfo)
            {
                BreakLineInspectedInfo info = cryInspectedInfo as BreakLineInspectedInfo;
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
        double GetJudgeValue(int methTypeIndex, BreakLineInspectedInfo cryInspectedInfo)
        {
            switch ((MethBreakLineAnalyzeType)methTypeIndex)
            {
                case MethBreakLineAnalyzeType.断线百分比长度:
                    {
                       return cryInspectedInfo.BreakLineLengthRation;
                    }
                case MethBreakLineAnalyzeType.断开个数:
                    {
                        return cryInspectedInfo.BreakLineNum;
                    }
                case MethBreakLineAnalyzeType.总断开长度:
                    {
                        return cryInspectedInfo.BreakRegionLength;
                    }
                case MethBreakLineAnalyzeType.最长断开长度:
                    {
                        return cryInspectedInfo.MaxBreakRegionLength;
                    }
                default:
                    return 0;
            }
        }

        void ChangeOldJudgeParamToNew()
        {
            foreach (var item in judgeParam.AnalyzeItems)
            {
                if (item.AnalyzeName == "断线百分比长度")
                {
                    item.JudgeMin = judgeParam.LineLengthMin;
                    item.JudgeMax = judgeParam.LineLengthMax;
                    if ((judgeParam.JudgeMode & 0x01) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == "断开个数")
                {
                    item.JudgeMin = judgeParam.LineBreakPointNumMin;
                    item.JudgeMax = judgeParam.LineBreakPointNumMax;
                    if ((judgeParam.JudgeMode & 0x02) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == "总断开长度")
                {
                    item.JudgeMin = judgeParam.BreakLengthMin;
                    item.JudgeMax = judgeParam.BreakLengthMax;
                    if ((judgeParam.JudgeMode & 0x04) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == "最长断开长度")
                {
                    item.JudgeMin = judgeParam.MaxBreakLengthMin;
                    item.JudgeMax = judgeParam.MaxBreakLengthMax;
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
    public class BreakLineBaseParam : BaseParam
    {
        
    }

    public class BreakLineInspectParam : InspectParam
    {
     
        public bool ZoomRegion { get; set; }
        public int ZoomSize { get; set; }
        public int FilterSizeMin { get; set; } = 10;

        public int DefectSizeMin { get; set; } = 50;

        public bool ClosedContour { get; set; } = false;

        public bool ThickLine { get; set; } = false;
    }

    public class BreakLineJudgeParam : JudgeParam
    {
        public int JudgeMode { get; set; }

        public double LineLengthMax = 110;

        public double LineLengthMin = 99;

        public double LineBreakPointNumMax = 5;

        public double LineBreakPointNumMin = 0;

        public double BreakLengthMax = 5;

        public double BreakLengthMin = 0;

        public double MaxBreakLengthMax = 5;

        public double MaxBreakLengthMin = 0;

        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();

    }

    public class BreakLineInspectedInfo : CryInspectedInfo
    {
        public BreakLineInspectedInfo(string dieTypeName,string dieName, string regionName, string methName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methName, inspectMethType,color)
        {

        }

        /// <summary>
        /// 线的长度百分比
        /// </summary>
        [DisplayName("线长度(%)")]
        public double BreakLineLengthRation { get; set; } = 0;

        /// <summary>
        /// 断线的个数
        /// </summary>
        [DisplayName("断开数")]
        public double BreakLineNum { get; set; } = 0;

        /// <summary>
        /// 断线的个数
        /// </summary>
        [DisplayName("总断开长度")]
        public double BreakRegionLength { get; set; } = 0;
        /// <summary>
        /// 断线的个数
        /// </summary>
        [DisplayName("最大断开长度")]
        public double MaxBreakRegionLength { get; set; } = 0;

    }

    public enum MethBreakLineAnalyzeType
    {
        断线百分比长度,
        断开个数,
        总断开长度,
        最长断开长度,
    }
}
