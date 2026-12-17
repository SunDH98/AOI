using HalconDotNet;
using InspectionSystem.MatchMeths;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Serialization;

namespace InspectionSystem.InspectMeths
{
    public class Meth_AreaClosure : Re_Threshold,ICOTInspectMeth,IUnionAnalyzeJudge
    {
        public Meth_AreaClosure(string regionDir,string methName):base(regionDir,methName, InspectMethType.区域闭合检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.区域闭合检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.区域闭合检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.区域闭合检测 + "_" + methName + "\\" + "BaseParam.xml";
           
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.区域闭合检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                } 
                else
                {
                    baseParam.MethType = InspectMethType.区域闭合检测;
                    baseParam.MethName = methName;
                }
              
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.区域闭合检测.ToString() + "_" + methName + "初始化失败");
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

        public AreaClosureBaseParam baseParam = new AreaClosureBaseParam();
        public AreaClosureInspectParam inspectParam = new AreaClosureInspectParam();
        public AreaClosureJudgeParam judgeParam = new AreaClosureJudgeParam();


        public InitStatus initStatus;


        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_AreaClosure)
            {
                Meth_AreaClosure Meth = meth as Meth_AreaClosure;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_AreaClosure)
            {
                Meth_AreaClosure Meth = meth as Meth_AreaClosure;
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

                switch ((MethAreaClosureAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethAreaClosureAnalyzeType.区域异常个数:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.BreakRegionNumMin, judgeParam.BreakRegionNumMax);
                        break;
                    case MethAreaClosureAnalyzeType.区域断开总长度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.BreakRegionLengthMin, judgeParam.BreakRegionLengthMax);
                        break;
                    case MethAreaClosureAnalyzeType.区域最大断开长度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.BreakRegionLengthMaxMin, judgeParam.BreakRegionLengthMaxMax);
                        break;
                    default:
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
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.区域闭合检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.区域闭合检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.区域闭合检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法:" + InspectMethType.区域闭合检测 + "_" + baseParam.MethName + "更新路径异常");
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(AreaClosureInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(AreaClosureBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(AreaClosureJudgeParam));
             
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as AreaClosureInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as AreaClosureJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as AreaClosureBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethAreaClosureAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethAreaClosureAnalyzeType));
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
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (inspectParam != null)
                {
                    if (inspectParam is AreaClosureInspectParam)
                    {
                        this.inspectParam = inspectParam as AreaClosureInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is AreaClosureJudgeParam)
                    {
                        this.judgeParam = judgeParam as AreaClosureJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is AreaClosureBaseParam)
                    {
                        this.baseParam = baseParam as AreaClosureBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(AreaClosureInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(AreaClosureJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(AreaClosureBaseParam));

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
     
        //public bool StartColorInspect(List<HObject> img, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{

        //    Inspect(img, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
        //    return true;
        //}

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

        public void StartDieInspect(List<HObject> globalImgs, HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            AreaClosureInspectedInfo InspectedInfo;
            //有没有开启断线检测
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;
                HObject InspectRegion;
                HObject aimRegion;
                HObject tranRegion;
                HObject tranRegion2;
                HObject tranRegion3;
                HObject tranRegion4;
                HObject defectW;
                HObject defectH;
                HObject defectDilaW;
                HObject defectDilaH;
                HObject emptyRegion;
                HObject defectArea;
                HObject skeRegion;
                HObject smallDefectRegion;


                HOperatorSet.GenEmptyObj(out InspectRegion);
                HOperatorSet.GenEmptyObj(out aimRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out tranRegion2);
                HOperatorSet.GenEmptyObj(out tranRegion3);
                HOperatorSet.GenEmptyObj(out tranRegion4);
                HOperatorSet.GenEmptyObj(out defectDilaW);
                HOperatorSet.GenEmptyObj(out defectDilaH);
                HOperatorSet.GenEmptyObj(out smallDefectRegion);
                HOperatorSet.GenEmptyObj(out defectW);
                HOperatorSet.GenEmptyObj(out defectH);
                HOperatorSet.GenEmptyObj(out defectArea);
                HOperatorSet.GenEmptyObj(out skeRegion);

                HOperatorSet.GenEmptyRegion(out emptyRegion);

                HTuple num = new HTuple();
                HTuple isEqual = new HTuple();
                HTuple connectNum = new HTuple();
                HTuple holeNum = new HTuple();
                HTuple count = new HTuple();
                HTuple oriArea = new HTuple();
                HTuple fillArea = new HTuple();
                HTuple itemRadius = new HTuple();
               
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
                        InspectedInfo = new AreaClosureInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);

                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                        DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
                        aimRegion.Dispose();
                        if (inspectParam.ZoomRegion && inspectParam.ZoomSize != 0)
                        {
                            if (inspectParam.ZoomSize > 0)
                            {
                                InspectRegion.Dispose();
                                HOperatorSet.DilationCircle(region, out InspectRegion, inspectParam.ZoomSize + 0.5);
                            }
                            else if (inspectParam.ZoomSize < 0)
                            {
                                int a = Math.Abs(inspectParam.ZoomSize);
                                InspectRegion.Dispose();
                                HOperatorSet.ErosionCircle(region, out InspectRegion, a + 0.5);
                            }
                        }
                        else
                        {
                            InspectRegion.GenEmptyObj();
                            HObject tran;
                            HOperatorSet.Union2(InspectRegion, region, out tran);
                            InspectRegion.Dispose();
                            InspectRegion = tran;
                        }


                        if (inspectParam.OutZoomRegion && inspectParam.OutZoomSize > 0)
                        {
                            tranRegion.Dispose();
                            HOperatorSet.FillUp(InspectRegion, out tranRegion);
                            tranRegion3.Dispose();
                            HOperatorSet.Difference(tranRegion, InspectRegion, out tranRegion3);
                            if (inspectParam.OutZoomSize>0)
                            {

                                tranRegion2.Dispose();
                                HOperatorSet.DilationCircle(tranRegion, out tranRegion2, inspectParam.OutZoomSize);
                            }
                            else
                            {
                                tranRegion2.Dispose();
                                HOperatorSet.ErosionCircle(tranRegion, out tranRegion2, inspectParam.OutZoomSize);

                            }
                            InspectRegion.Dispose();
                            HOperatorSet.Difference(tranRegion2, tranRegion3, out InspectRegion);
                        }

                        if (inspectParam.InnerZoomRegion && inspectParam.InnerZoomSize != 0)
                        {
                            tranRegion.Dispose();
                            HOperatorSet.FillUp(InspectRegion, out tranRegion);
                            tranRegion2.Dispose();
                            HOperatorSet.Difference(tranRegion, InspectRegion, out tranRegion2);

                            if (inspectParam.InnerZoomSize>0)
                            { 
                                tranRegion3.Dispose();
                                HOperatorSet.ErosionCircle(tranRegion2,out tranRegion3, inspectParam.InnerZoomSize);
                            }
                            else
                            {
                                tranRegion3.Dispose();
                                HOperatorSet.DilationCircle(tranRegion2, out tranRegion3, Math.Abs(inspectParam.InnerZoomSize));
                            }
                         
                            InspectRegion.Dispose();
                            HOperatorSet.Difference(tranRegion, tranRegion3, out InspectRegion);
                        }


                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("检测区域", InspectRegion.Clone()));
                        }
                        Thresholding(inspectImg, InspectRegion, defectInfo_Thres, runMode, regionParam.RegionName, out aimRegion);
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
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(aimRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            oriArea.Dispose();
                            HOperatorSet.RegionFeatures(aimRegion, "area", out oriArea);

                            tranRegion2.Dispose();
                            HOperatorSet.FillUp(aimRegion, out tranRegion2);
                            fillArea.Dispose();
                            HOperatorSet.RegionFeatures(tranRegion2, "area", out fillArea);

                            if (fillArea.D / oriArea.D < 3)
                            {
                                tranRegion.Dispose();
                                HOperatorSet.FillUpShape(aimRegion, out tranRegion, "area", 1, 50);
                                aimRegion.Dispose();
                                HOperatorSet.OpeningCircle(tranRegion, out aimRegion, 1);

                                if (inspectParam.EnableDefectFilter)
                                {
                                    tranRegion3.Dispose();
                                    HOperatorSet.Connection(aimRegion, out tranRegion3);

                                    smallDefectRegion.Dispose();
                                    HOperatorSet.SelectShape(tranRegion3, out smallDefectRegion,
                                    (new HTuple("area")).TupleConcat("anisometry"), "and",
                                    (new HTuple(1)).TupleConcat(1),
                                    (new HTuple(inspectParam.MinDefectSize)).TupleConcat(inspectParam.MinDefectAnisometry));
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("待过滤瑕疵区域", smallDefectRegion.Clone()));
                                    }
                                    tranRegion3.Dispose();
                                    HOperatorSet.Difference(aimRegion, smallDefectRegion, out tranRegion3);
                                    aimRegion.Dispose();
                                    HOperatorSet.Union1(tranRegion3, out aimRegion);



                                    if (inspectParam.DefectJudgeArea>0)
                                    {
                                        num.Dispose();
                                        HOperatorSet.CountObj(smallDefectRegion, out num);
                                        for (int i = 0; i < num; i++)
                                        {
                                            tranRegion3.Dispose();
                                            HOperatorSet.SelectObj(smallDefectRegion, out tranRegion3, i + 1);
                                            tranRegion.Dispose();
                                            HOperatorSet.DilationCircle(tranRegion3, out tranRegion, inspectParam.DefectJudgeArea);
                                            tranRegion4.Dispose();
                                            HOperatorSet.Intersection(aimRegion, tranRegion, out tranRegion4);
                                            connectNum.Dispose(); holeNum.Dispose();
                                            HOperatorSet.ConnectAndHoles(tranRegion4, out connectNum, out holeNum);
                                            if (connectNum.Length == 0 || connectNum > 1)
                                            {
                                                HObject tran;
                                                HOperatorSet.Union2(aimRegion, tranRegion3, out tran);
                                                aimRegion.Dispose();
                                                aimRegion = tran;
                                            }
                                            else
                                            {
                                                if (runMode == RunMode.单颗模式)
                                                {
                                                    defectMethInfo.defectInfos.Add(new DefectInfo("过滤掉瑕疵" + i, tranRegion3.Clone()));
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        tranRegion.Dispose();
                                        tranRegion = aimRegion.Clone();
                                    }
                                }

                        
                                if (inspectParam.ConnactSize > 0)
                                {
                                    tranRegion.Dispose();
                                    HOperatorSet.ClosingCircle(aimRegion, out tranRegion, inspectParam.ConnactSize);
                                }
                                else
                                {
                                    tranRegion.Dispose();
                                    tranRegion = aimRegion.Clone();
                                }

                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("检测区域1", tranRegion.Clone()));
                                }
                                defectW.Dispose();
                                HOperatorSet.OpeningRectangle1(tranRegion, out defectW, inspectParam.ClipWH, 1);
                                defectDilaW.Dispose();
                                HOperatorSet.DilationRectangle1(defectW, out defectDilaW, inspectParam.ClipWH * 8, 1);

                                defectH.Dispose();
                                HOperatorSet.OpeningRectangle1(tranRegion, out defectH, 1, inspectParam.ClipWH);
                                defectDilaH.Dispose();
                                HOperatorSet.DilationRectangle1(defectH, out defectDilaH, 1, inspectParam.ClipWH * 8);
                                defectArea.Dispose();
                                HOperatorSet.Union2(defectDilaH, defectDilaW, out defectArea);

                                connectNum.Dispose(); holeNum.Dispose();
                                HOperatorSet.ConnectAndHoles(defectArea, out connectNum, out holeNum);
                                if (holeNum.Length > 0 && holeNum > 0)
                                {
                                    tranRegion2.Dispose();
                                    HOperatorSet.Difference(defectArea, tranRegion, out tranRegion2);
                                    defectArea.Dispose();
                                    HOperatorSet.Intersection(tranRegion2, InspectRegion, out defectArea);
                                    tranRegion3.Dispose();
                                    HOperatorSet.OpeningCircle(defectArea, out tranRegion3, 1.5);
                                    defectArea.Dispose();
                                    HOperatorSet.Connection(tranRegion3, out defectArea);
                                    num.Dispose();
                                    HOperatorSet.CountObj(defectArea, out num);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("初步异常区域", defectArea.Clone()));
                                    }

                                    for (int i = 0; i < num; i++)
                                    {
                                        tranRegion2.Dispose();
                                        HOperatorSet.SelectObj(defectArea, out tranRegion2, i + 1);
                                        tranRegion3.Dispose();
                                        HOperatorSet.DilationCircle(tranRegion2, out tranRegion3, inspectParam.DefectJudgeSize);
                                        defectW.Dispose();
                                        HOperatorSet.Intersection(tranRegion3, tranRegion, out defectW);
                                        connectNum.Dispose(); holeNum.Dispose();
                                        HOperatorSet.ConnectAndHoles(defectW, out connectNum, out holeNum);
                                        if (connectNum.Length > 0 && connectNum > 1)
                                        {
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                defectMethInfo.defectInfos.Add(new DefectInfo("瑕疵" + i, tranRegion2.Clone()));
                                            }
                                            if (runMode != RunMode.自动模式)
                                            {
                                                HObject tran;
                                                HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, tranRegion2, out tran);
                                                cryInspectMes[CryIndex].CryDefectArea.Dispose();
                                                cryInspectMes[CryIndex].CryDefectArea = tran;

                                            }
                                            InspectedInfo.BreakRegionNum++;
                                            itemRadius.Dispose();
                                            HOperatorSet.RegionFeatures(tranRegion2, "outer_radius", out itemRadius);
                                            if (itemRadius.Length > 0)
                                            {
                                                InspectedInfo.BreakRegionLength += itemRadius * 2;
                                            }
                                            if (InspectedInfo.BreakRegionLengthMax < itemRadius * 2)
                                            {
                                                InspectedInfo.BreakRegionLengthMax = itemRadius * 2;
                                            }
                                        }


                                    }
                                }
                                else
                                {
                                    defectArea.Dispose();
                                    HOperatorSet.Union2(defectW, defectH, out defectArea);

                                    skeRegion.Dispose();
                                    HOperatorSet.Skeleton(InspectRegion, out skeRegion);

                                    if (inspectParam.ConnactSize > 0)
                                    {
                                        tranRegion3.Dispose();
                                        HOperatorSet.DilationCircle(defectArea, out tranRegion3, inspectParam.ConnactSize);
                                    }
                                    else
                                    {
                                        tranRegion3.Dispose();
                                        tranRegion3 = defectArea.Clone();
                                    }


                                    tranRegion2.Dispose();
                                    HOperatorSet.Difference(skeRegion, tranRegion3, out tranRegion2);
                                    tranRegion3.Dispose();
                                    HOperatorSet.Connection(tranRegion2, out tranRegion3);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("严重过长瑕疵区", tranRegion3.Clone()));
                                    }
                                    if (runMode != RunMode.自动模式)
                                    {
                                        HObject tran;
                                        HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, tranRegion3, out tran);
                                        cryInspectMes[CryIndex].CryDefectArea.Dispose();
                                        cryInspectMes[CryIndex].CryDefectArea = tran;

                                    }

                                    itemRadius.Dispose();
                                    HOperatorSet.RegionFeatures(tranRegion3, "area", out itemRadius);
                                    HOperatorSet.CountObj(tranRegion3, out num);
                                    InspectedInfo.BreakRegionNum = num;
                                    count.Dispose();
                                    HOperatorSet.TupleMax(itemRadius, out count);
                                    InspectedInfo.BreakRegionLengthMax = count;
                                    count.Dispose();
                                    HOperatorSet.TupleSum(itemRadius, out count);
                                    InspectedInfo.BreakRegionLength = count;
                                    
                                }
                              
                            }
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
                    //    //长度判断
                    //    if ((judgeParam.JudgeMode & 0x01) != 0)
                    //    {
                    //        if (InspectedInfo.BreakRegionNum > judgeParam.BreakRegionNumMax)
                    //        {
                    //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.区域断开数目过多.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);
                    //            goto JudegeStatusEnd;

                    //        }
                    //        else if (InspectedInfo.BreakRegionNum < judgeParam.BreakRegionNumMin)
                    //        {
                    //            //判为NG
                    //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.区域断开数目过少.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);
                    //            goto JudegeStatusEnd;
                    //        }
                    //    }
                    //    if ((judgeParam.JudgeMode & 0x02) != 0)
                    //    {
                    //        if (InspectedInfo.BreakRegionLength > judgeParam.BreakRegionLengthMax)
                    //        {
                    //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.断线总断开长度过长.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);
                    //            goto JudegeStatusEnd;
                    //        }
                    //        else if (InspectedInfo.BreakRegionLength < judgeParam.BreakRegionLengthMin)
                    //        {
                    //            //判为NG
                    //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.断线总断开长度过短.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);
                    //            goto JudegeStatusEnd;
                    //        }
                    //    }
                    //    if ((judgeParam.JudgeMode & 0x04) != 0)
                    //    {
                    //        if (InspectedInfo.BreakRegionLengthMax > judgeParam.BreakRegionLengthMaxMax)
                    //        {
                    //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.最大断开长度过长.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);
                    //            goto JudegeStatusEnd;
                    //        }
                    //        else if (InspectedInfo.BreakRegionLengthMax < judgeParam.BreakRegionLengthMaxMin)
                    //        {
                    //            //判为NG
                    //            cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //            CryNG.最大断开长度过短.ToString(),
                    //            baseParam.MethNGBin,
                    //            regionParam.RegionColor.ToArgb(),
                    //            commonDatas.CurrentResultDataType);
                    //            goto JudegeStatusEnd;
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

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);

                    }
                }

                #region 变量释放

                InspectRegion.Dispose();
                aimRegion.Dispose();
                tranRegion.Dispose();
                tranRegion2.Dispose();
                tranRegion3.Dispose();
                tranRegion4.Dispose();
                defectW.Dispose();
                defectH.Dispose();
                defectDilaW.Dispose();
                defectDilaH.Dispose();
                emptyRegion.Dispose();
                defectArea.Dispose();
                smallDefectRegion.Dispose();


                num.Dispose();
                isEqual.Dispose();
                connectNum.Dispose();
                holeNum.Dispose();
                count.Dispose();
                oriArea.Dispose();
                fillArea.Dispose();
                itemRadius.Dispose();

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

        public void JudgeAnalyzeCol(string errorLocal, RegionParam regionParam, CryInspectMes cryInspectMes, CommonDatas commonDatas, CryInspectedInfo cryInspectedInfo, out bool isMethError)
        {
            isMethError = false;
            if (cryInspectedInfo is AreaClosureInspectedInfo)
            {
                AreaClosureInspectedInfo info = cryInspectedInfo as AreaClosureInspectedInfo;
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
        double GetJudgeValue(int methTypeIndex, AreaClosureInspectedInfo cryInspectedInfo)
        {
            switch ((MethAreaClosureAnalyzeType)methTypeIndex)
            {
                case MethAreaClosureAnalyzeType.区域异常个数:
                    {
                        return cryInspectedInfo.BreakRegionNum;
                    }
                case MethAreaClosureAnalyzeType.区域断开总长度:
                    {
                        return cryInspectedInfo.BreakRegionLength;
                    }
                case MethAreaClosureAnalyzeType.区域最大断开长度:
                    {
                        return cryInspectedInfo.BreakRegionLengthMax;
                    }
                default:
                    return 0;
            }
        }

        void ChangeOldJudgeParamToNew()
        {
            foreach (var item in judgeParam.AnalyzeItems)
            {
                if (item.AnalyzeName == MethAreaClosureAnalyzeType.区域异常个数.ToString())
                {
                    item.JudgeMin = judgeParam.BreakRegionNumMin;
                    item.JudgeMax = judgeParam.BreakRegionNumMax;
                    if ((judgeParam.JudgeMode & 0x01) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethAreaClosureAnalyzeType.区域断开总长度.ToString())
                {
                    item.JudgeMin = judgeParam.BreakRegionLengthMin;
                    item.JudgeMax = judgeParam.BreakRegionLengthMax;
                    if ((judgeParam.JudgeMode & 0x02) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethAreaClosureAnalyzeType.区域最大断开长度.ToString())
                {
                    item.JudgeMin = judgeParam.BreakRegionLengthMaxMin;
                    item.JudgeMax = judgeParam.BreakRegionLengthMaxMax;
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
    public class AreaClosureBaseParam : BaseParam
    {
        
    }

    public class AreaClosureInspectParam : InspectParam
    {
        public bool ZoomRegion { get; set; } = false;
        public int ZoomSize { get; set; } = 1;

        public bool OutZoomRegion { get; set; } = false;
        public int OutZoomSize { get; set; } = 1;
        public bool InnerZoomRegion { get; set; } = false;
        public int InnerZoomSize { get; set; } = 1;
        public int ClipWH { get; set; } = 20;

        public int ConnactSize { get; set; } = 5;


        public double DefectJudgeSize { get; set; } =2.5;


        public bool EnableDefectFilter { get; set; } = false;

        public int MinDefectSize { get; set; } = 10;

        public int MinDefectAnisometry { get; set; } = 2;
        public int DefectJudgeArea { get; set; } = 2;


    }

    public class AreaClosureJudgeParam : JudgeParam
    {
        public int JudgeMode { get; set; }


        public double BreakRegionNumMax = 0;

        public double BreakRegionNumMin = 0;

        public double BreakRegionLengthMax = 0;

        public double BreakRegionLengthMin = 0;

        public double BreakRegionLengthMaxMax = 0;

        public double BreakRegionLengthMaxMin = 0;

        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();

    }

    public class AreaClosureInspectedInfo : CryInspectedInfo
    {
        public AreaClosureInspectedInfo(string dieTypeName, string dieName, string regionName, string methName, InspectMethType inspectMethType, Color color) : base(dieTypeName, dieName, regionName, methName, inspectMethType, color)
        {

        }

        [DisplayName("区域异常断开数目")]
        public double BreakRegionNum { get; set; } = 0;
        [DisplayName("区域断开总长度")]
        public double BreakRegionLength { get; set; } = 0;
        [DisplayName("最大区域断开长度")]
        public double BreakRegionLengthMax { get; set; } = 0;

    }

    public enum MethAreaClosureAnalyzeType
    {
        区域异常个数,
        区域断开总长度,
        区域最大断开长度,
    }
}
