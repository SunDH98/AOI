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
    public class Meth_DefectBreak : Re_Threshold,ICOTInspectMeth,IUnionAnalyzeJudge
    {
        public Meth_DefectBreak(string regionDir,string methName):base(regionDir,methName, InspectMethType.瑕疵断开检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.瑕疵断开检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.瑕疵断开检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.瑕疵断开检测 + "_" + methName + "\\" + "BaseParam.xml";
               
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.瑕疵断开检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                } 
                else
                {
                    baseParam.MethType = InspectMethType.瑕疵断开检测;
                    baseParam.MethName = methName;
                }

            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.瑕疵断开检测.ToString() + "_" + methName + "初始化失败");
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

        public DefectBreakBaseParam baseParam = new DefectBreakBaseParam();
        public DefectBreakInspectParam inspectParam =new DefectBreakInspectParam();
        public DefectBreakJudgeParam judgeParam = new DefectBreakJudgeParam();

    

        public InitStatus initStatus;


        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_DefectBreak)
            {
                Meth_DefectBreak Meth = meth as Meth_DefectBreak;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_DefectBreak)
            {
                Meth_DefectBreak Meth = meth as Meth_DefectBreak;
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
                switch ((MethDefectBreakAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethDefectBreakAnalyzeType.断开个数:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.LineBreakPointNumMin, judgeParam.LineBreakPointNumMax);
                        break;
                    case MethDefectBreakAnalyzeType.总断开长度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.LineLengthMin, judgeParam.LineLengthMax);
                        break;
                    case MethDefectBreakAnalyzeType.最长断开长度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.MaxBreakLengthMin, judgeParam.MaxBreakLengthMax);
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
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.瑕疵断开检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.瑕疵断开检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.瑕疵断开检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ThresParamFilePath = newRegionPath + "\\" + InspectMethType.瑕疵断开检测 + "_" + baseParam.MethName + "\\" + "ThresholdParam.xml";
                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + InspectMethType.瑕疵断开检测 + "_" + baseParam.MethName + "更新路径异常");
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(DefectBreakInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(DefectBreakBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(DefectBreakJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as DefectBreakInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as DefectBreakJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as DefectBreakBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethDefectBreakAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethDefectBreakAnalyzeType));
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
                    if (inspectParam is DefectBreakInspectParam)
                    {
                        this.inspectParam = inspectParam as DefectBreakInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is DefectBreakJudgeParam)
                    {
                        this.judgeParam = judgeParam as DefectBreakJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is DefectBreakBaseParam)
                    {
                        this.baseParam = baseParam as DefectBreakBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(DefectBreakInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(DefectBreakJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(DefectBreakBaseParam));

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


        public void StartDieInspect(List<HObject> globalImgs,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            //有没有开启断线检测
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                DefectBreakInspectedInfo InspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;


                HObject inspectRegion;
                HObject defectSke;
                HObject inspectRegionSke;
                HObject aimRegion;
                HObject tranRegion;
                HObject tranRegion2;
                HObject tranRegion3;
                HObject tranRegion4;
                HObject tranRegion5;
                HObject tranRegion6;
                HObject tranRegion7;
                HObject tranRegion8;
                HObject tranRegion9;
                HObject itemInspectRegion;
                HObject itemDefectRegion;
                HObject selectitemDefectRegion;
                HObject emptyRegion;
                HObject elemRegion;
                HObject DefectArea ;
                HObject ItemInspectArea ;
                HObject endPoints;
                HObject juncPoints;
                HObject smallDefect;
                HObject smallDefectDila;

                HOperatorSet.GenEmptyObj(out selectitemDefectRegion);
                HOperatorSet.GenEmptyObj(out DefectArea);
                HOperatorSet.GenEmptyObj(out ItemInspectArea);
                HOperatorSet.GenEmptyObj(out defectSke);
                HOperatorSet.GenEmptyObj(out inspectRegionSke);
                HOperatorSet.GenEmptyObj(out inspectRegion);
                HOperatorSet.GenEmptyObj(out aimRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out tranRegion2);
                HOperatorSet.GenEmptyObj(out tranRegion3);
                HOperatorSet.GenEmptyObj(out tranRegion4);
                HOperatorSet.GenEmptyObj(out tranRegion5);
                HOperatorSet.GenEmptyObj(out tranRegion6);
                HOperatorSet.GenEmptyObj(out tranRegion7);
                HOperatorSet.GenEmptyObj(out tranRegion8);
                HOperatorSet.GenEmptyObj(out tranRegion9);
                HOperatorSet.GenEmptyObj(out itemInspectRegion);
                HOperatorSet.GenEmptyObj(out itemDefectRegion);
                HOperatorSet.GenEmptyObj(out elemRegion);
                HOperatorSet.GenEmptyObj(out smallDefect);
                HOperatorSet.GenEmptyObj(out smallDefectDila);
                HOperatorSet.GenEmptyObj(out endPoints);
                HOperatorSet.GenEmptyObj(out juncPoints);
                HOperatorSet.GenEmptyRegion(out emptyRegion);

                HTuple num = new HTuple();
                HTuple connectNum = new HTuple();
                HTuple itemNum = new HTuple();
                HTuple itemRadius = new HTuple();
                HTuple holeNum = new HTuple();
                HTuple itemConnectNum = new HTuple();
                HTuple itemHoleNum = new HTuple();
                HTuple isEqual = new HTuple();
          
            
                HTuple row1 = new HTuple();
                HTuple col1 = new HTuple();
                HTuple row2 = new HTuple();
                HTuple col2 = new HTuple();
                HTuple interNum = new HTuple();
                HTuple minDistance = new HTuple();

                HTuple R1_row = new HTuple();
                HTuple R1_col = new HTuple();
                HTuple R2_row = new HTuple();
                HTuple R2_col = new HTuple();
                HTuple area = new HTuple();
                HTuple row = new HTuple();
                HTuple col = new HTuple();
                HTuple num1 = new HTuple();

         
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
                        InspectedInfo = new DefectBreakInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                    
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
                            HOperatorSet.Connection(tranRegion, out inspectRegion);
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
                        breakNum = 0;

                        tranRegion.Dispose();
                        HOperatorSet.Connection(aimRegion, out tranRegion);
                        tranRegion2.Dispose();
                        HOperatorSet.SelectShape(tranRegion, out tranRegion2, "area", "and", inspectParam.FilterSizeMin, 9999999999);


                        tranRegion.Dispose();
                        HOperatorSet.FillUpShape(tranRegion2, out tranRegion, "area", 1, 3);

                        tranRegion2.Dispose();
                        HOperatorSet.FillUp(tranRegion, out tranRegion2);

                        tranRegion4.Dispose();
                        HOperatorSet.Difference(tranRegion2, tranRegion, out tranRegion4);
                        tranRegion5.Dispose();
                        HOperatorSet.Connection(tranRegion4, out tranRegion5);
                        num.Dispose();
                        HOperatorSet.CountObj(tranRegion5, out num);
                        if (num > 0)
                        {
                          
                            for (int i = 0; i < num; i++)
                            {
                                tranRegion4.Dispose();
                                HOperatorSet.SelectObj(tranRegion5, out tranRegion4, i + 1);
                                isEqual.Dispose();
                                HOperatorSet.TestSubsetRegion(tranRegion4, inspectRegion, out isEqual);
                                if (isEqual.Length > 0 && isEqual == 1)
                                {
                                    HObject tran;
                                    HOperatorSet.Union2(tranRegion, tranRegion4, out tran);
                                    tranRegion.Dispose();
                                    tranRegion = tran;
                                }
                            }

                            tranRegion2.Dispose();
                            HOperatorSet.Union1(tranRegion, out tranRegion2);
                            tranRegion.Dispose();
                            HOperatorSet.Connection(tranRegion2, out tranRegion);
                        }

                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("过滤后区域", tranRegion.Clone()));
                        }


                        #region 过滤非主干道上得区域

                        tranRegion2.Dispose();
                        HOperatorSet.Union1(inspectRegion, out tranRegion2);

                        tranRegion3.Dispose();
                        HOperatorSet.PartitionRectangle(tranRegion2, out tranRegion3, inspectParam.ClipHW, inspectParam.ClipHW);
                        HOperatorSet.SelectShape(tranRegion3, out itemInspectRegion, "area", "and", 1, 9999999999999);

                        num.Dispose();
                        HOperatorSet.CountObj(itemInspectRegion, out num);
                     
                        DefectArea.GenEmptyObj();
                        ItemInspectArea.GenEmptyObj();
                        for (int i = 0; i < num; i++)
                        {
                            tranRegion3.Dispose();
                            HOperatorSet.SelectObj(itemInspectRegion, out tranRegion3, i + 1);
                            tranRegion6.Dispose();
                            HOperatorSet.Intersection(tranRegion3, tranRegion, out tranRegion6);
                            tranRegion5.Dispose();
                            HOperatorSet.Connection(tranRegion6, out tranRegion5);

                            interNum.Dispose();
                            HOperatorSet.CountObj(tranRegion5, out interNum);
                            if (interNum > 1)
                            {
                                HObject tran;
                                HOperatorSet.Union2(DefectArea, tranRegion5, out tran);
                                DefectArea.Dispose();
                                DefectArea = tran;

                                HObject tran1;
                                HOperatorSet.Union2(ItemInspectArea, tranRegion3, out tran1);
                                ItemInspectArea.Dispose();
                                ItemInspectArea = tran1;
                            }
                        }
                        isEqual.Dispose();
                        HOperatorSet.TestEqualObj(ItemInspectArea, emptyRegion, out isEqual);

                        itemDefectRegion.Dispose();
                        itemDefectRegion.GenEmptyObj();
                        if (isEqual.Length > 0 && isEqual == 1)
                        {

                        }
                        else
                        {
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("混杂区域", DefectArea.Clone()));
                                //HOperatorSet.WriteRegion(tranRegion, "D:\\1.hobj");
                            }
                            tranRegion6.Dispose();
                            HOperatorSet.Union1(ItemInspectArea, out tranRegion6);
                            ItemInspectArea.Dispose();
                            HOperatorSet.Connection(tranRegion6, out ItemInspectArea);

                            num.Dispose();
                            HOperatorSet.CountObj(ItemInspectArea, out num);
                            for (int i = 0; i < num; i++)
                            {
                                tranRegion2.Dispose();
                                HOperatorSet.SelectObj(ItemInspectArea, out tranRegion2, i + 1);

                                tranRegion5.Dispose();
                                HOperatorSet.DilationCircle(tranRegion2, out tranRegion5, 1.5);

                                tranRegion4.Dispose();
                                HOperatorSet.Intersection(tranRegion5, tranRegion, out tranRegion4);

                                tranRegion2.Dispose();
                                HOperatorSet.Connection(tranRegion4, out tranRegion2);

                                tranRegion3.Dispose();
                                HOperatorSet.Boundary(tranRegion5, out tranRegion3, "inner");

                                tranRegion4.Dispose();
                                HOperatorSet.Intersection(tranRegion2, tranRegion3, out tranRegion4);

                                tranRegion6.Dispose();
                                HOperatorSet.Union1(tranRegion4, out tranRegion6);
                                tranRegion4.Dispose();
                                HOperatorSet.Connection(tranRegion6, out tranRegion4);

                                connectNum.Dispose();
                                HOperatorSet.CountObj(tranRegion4, out connectNum);
                                HObject tranDefect = new HObject();
                                tranDefect.GenEmptyObj();
                                for (int b = 0; b < connectNum; b++)
                                {

                                    tranRegion6.Dispose();
                                    HOperatorSet.SelectObj(tranRegion4, out tranRegion6, b + 1);

                                    interNum.Dispose();
                                    HOperatorSet.CountObj(tranRegion2, out interNum);
                                    for (int a = 0; a < interNum; a++)
                                    {
                                        tranRegion3.Dispose();
                                        HOperatorSet.SelectObj(tranRegion2, out tranRegion3, a + 1);
                                        //HOperatorSet.WriteRegion(tranRegion3, "D:\\4.hobj");
                                        isEqual.Dispose();
                                        HOperatorSet.TestSubsetRegion(tranRegion6, tranRegion3, out isEqual);
                                        if (isEqual.Length > 0 && isEqual == 1)
                                        {
                                            HObject tran;
                                            HOperatorSet.Union2(tranDefect, tranRegion3, out tran);
                                            tranDefect.Dispose();
                                            tranDefect = tran;
                                        }
                                    }
                                }
                                tranRegion4.Dispose();
                                HOperatorSet.Difference(tranRegion2, tranDefect, out tranRegion4);
                                HObject trandefect1;
                                HOperatorSet.Difference(tranRegion, tranRegion4, out trandefect1);
                                tranRegion.Dispose();
                                tranRegion = trandefect1;


                            }

                        }

                        tranRegion2.Dispose();
                        HOperatorSet.Union1(tranRegion, out tranRegion2);
                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("多余区域剔除", tranRegion.Clone()));
                            //HOperatorSet.WriteRegion(tranRegion, "D:\\1.hobj");
                        }
                        #endregion


                        tranRegion.Dispose();
                        HOperatorSet.Connection(tranRegion2, out tranRegion);

                        #region 区域边缘平滑
                        num.Dispose();
                        HOperatorSet.CountObj(tranRegion, out num);
                        HObject Alltran;
                        HOperatorSet.GenEmptyObj(out Alltran);
                        for (int i = 0; i < num; i++)
                        {
                            tranRegion6.Dispose();
                            HOperatorSet.SelectObj(tranRegion, out tranRegion6, i + 1);


                            tranRegion3.Dispose();
                            HOperatorSet.Skeleton(tranRegion6, out tranRegion3);
                            tranRegion4.Dispose(); tranRegion5.Dispose();
                            HOperatorSet.JunctionsSkeleton(tranRegion3, out tranRegion4, out tranRegion5);
                            tranRegion5.Dispose();
                            HOperatorSet.DilationCircle(tranRegion4, out tranRegion5, 2.5);

                            tranRegion2.Dispose();
                            HOperatorSet.Difference(tranRegion3, tranRegion5, out tranRegion2);
                            tranRegion3.Dispose();
                            HOperatorSet.DilationCircle(tranRegion2, out tranRegion3, 2.5);
                            tranRegion4.Dispose();
                            HOperatorSet.Union2(tranRegion3, tranRegion6, out tranRegion4);
                            tranRegion5.Dispose();
                            HOperatorSet.Union1(tranRegion4, out tranRegion5);

                            tranRegion2.Dispose();
                            HOperatorSet.Boundary(tranRegion5, out tranRegion2, "inner");

                            tranRegion3.Dispose();
                            HOperatorSet.GenContourRegionXld(tranRegion2, out tranRegion3, "border");

                            tranRegion2.Dispose();
                            HOperatorSet.SmoothContoursXld(tranRegion3, out tranRegion2, 9);

                            tranRegion6.Dispose();
                            HOperatorSet.GenRegionContourXld(tranRegion2, out tranRegion6, "filled");
                            //HOperatorSet.WriteRegion(tranRegion6, "D:\\2.hobj");
                            interNum.Dispose();
                            HOperatorSet.CountObj(tranRegion6, out interNum);
                            if (interNum > 1)
                            {
                                tranRegion4.Dispose();
                                HOperatorSet.SelectObj(tranRegion6, out tranRegion4, 1);

                                tranRegion5.Dispose();
                                HOperatorSet.SelectObj(tranRegion6, out tranRegion5, 2);

                                tranRegion6.Dispose();
                                HOperatorSet.SymmDifference(tranRegion4, tranRegion5, out tranRegion6);

                            }
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("目标" + i, tranRegion6.Clone()));
                            }
                            HObject tran;
                            HOperatorSet.Union2(Alltran, tranRegion6, out tran);
                            Alltran.Dispose();
                            Alltran = tran;

                        }
                        tranRegion.Dispose();
                        tranRegion = Alltran;

                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("边缘平滑", tranRegion.Clone()));

                        }
                        #endregion



                        defectSke.Dispose();
                        HOperatorSet.Skeleton(tranRegion, out defectSke);
                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("结构细线", defectSke.Clone()));
                        }

                        aimRegion.Dispose();
                        aimRegion.GenEmptyObj();
                        num.Dispose();
                        HOperatorSet.CountObj(inspectRegion, out num);
                        for (int i = 0; i < num; i++)
                        {
                            #region 按区域均分
                            DefectArea.Dispose();
                            DefectArea.GenEmptyObj();

                            itemInspectRegion.Dispose();
                            HOperatorSet.SelectObj(inspectRegion, out itemInspectRegion, i + 1);

                            connectNum.Dispose();holeNum.Dispose();
                            HOperatorSet.ConnectAndHoles(itemInspectRegion, out connectNum, out holeNum);

                            inspectRegionSke.Dispose();
                            HOperatorSet.Skeleton(itemInspectRegion, out inspectRegionSke);

                            tranRegion2.Dispose();
                            HOperatorSet.Intersection(itemInspectRegion, defectSke, out tranRegion2);
                           
                            itemDefectRegion.Dispose();
                            HOperatorSet.Connection(tranRegion2, out itemDefectRegion);
                            interNum.Dispose();
                            HOperatorSet.CountObj(itemDefectRegion, out interNum);
                            //有断开
                            if (interNum > 1)
                            {
                                selectitemDefectRegion.Dispose();
                                HOperatorSet.DilationCircle(itemDefectRegion, out selectitemDefectRegion, inspectParam.JudgeStep );
                                tranRegion4.Dispose();
                                HOperatorSet.Union1(selectitemDefectRegion, out tranRegion4);
                                itemConnectNum.Dispose(); itemHoleNum.Dispose();
                                HOperatorSet.ConnectAndHoles(tranRegion4, out itemConnectNum, out itemHoleNum);
                                HOperatorSet.Connection(tranRegion4, out tranRegion3);
                                if (connectNum != interNum)
                                {
                                    //HOperatorSet.WriteRegion(tranRegion3, "D:\\2.hobj");
                                    for (int a = 0; a < itemConnectNum; a++)
                                    {
                                        elemRegion.Dispose();
                                        HOperatorSet.SelectObj(tranRegion3, out elemRegion, a + 1);
                                        
                                        smallDefectDila.Dispose();
                                        HOperatorSet.Intersection(selectitemDefectRegion, elemRegion, out smallDefectDila);

                                        smallDefect.Dispose();
                                        HOperatorSet.Intersection(itemDefectRegion, elemRegion, out smallDefect);

                                        itemNum.Dispose();
                                        HOperatorSet.CountObj(smallDefectDila, out itemNum);
                                        if (itemNum > 1)
                                        {
                                            for (int c = 0; c < itemNum; c++)
                                            {
                                                tranRegion2.Dispose();
                                                HOperatorSet.SelectObj(smallDefectDila, out tranRegion2, c + 1);
                                                for (int b = c + 1; b < itemNum; b++)
                                                {
                                                    tranRegion3.Dispose();
                                                    HOperatorSet.SelectObj(smallDefectDila, out tranRegion3, b + 1);
                                                    tranRegion4.Dispose();
                                                    HOperatorSet.Intersection(tranRegion2, tranRegion3, out tranRegion4);
                                                    isEqual.Dispose();
                                                    HOperatorSet.TestEqualObj(tranRegion4, emptyRegion, out isEqual);
                                                    if (isEqual.Length > 0 && isEqual != 1)
                                                    {
                                                        tranRegion3.Dispose();
                                                        HOperatorSet.Connection(tranRegion4, out tranRegion3);
                                                        interNum.Dispose();
                                                        HOperatorSet.CountObj(tranRegion3, out interNum);
                                                        for (int e = 0; e < interNum; e++)
                                                        {
                                                            tranRegion5.Dispose();
                                                            HOperatorSet.SelectObj(tranRegion3, out tranRegion5, e + 1);
                                                            tranRegion6.Dispose();
                                                            HOperatorSet.DilationCircle(tranRegion5, out tranRegion6, inspectParam.JudgeStep*2);
                                                            tranRegion7.Dispose();
                                                            HOperatorSet.Intersection(smallDefect, tranRegion6, out tranRegion7);
                                                            num1.Dispose();
                                                            HOperatorSet.CountObj(tranRegion7, out num1);
                                                            if (num1 == 2)
                                                            {
                                                                tranRegion8.Dispose();
                                                                HOperatorSet.SelectObj(tranRegion7, out tranRegion8, a + 1);
                                                                tranRegion9.Dispose();
                                                                HOperatorSet.SelectObj(tranRegion7, out tranRegion9, b + 1);

                                                                minDistance.Dispose(); row1.Dispose(); col1.Dispose(); row2.Dispose(); col2.Dispose();
                                                                HOperatorSet.DistanceRrMin(tranRegion8, tranRegion9, out minDistance, out row1, out col1, out row2, out col2);

                                                                breakNum++;
                                                                InspectedInfo.BreakRegionLength += minDistance;
                                                                HObject tran;
                                                                HOperatorSet.GenRegionLine(out tran, row1, col1, row2, col2);
                                                                HObject tran5;
                                                                HOperatorSet.Union2(aimRegion, tran, out tran5);
                                                                aimRegion.Dispose();
                                                                aimRegion = tran5;
                                                                if (runMode == RunMode.单颗模式)
                                                                {
                                                                    defectMethInfo.defectInfos.Add(new DefectInfo("小断开" + breakNum, tran.Clone()));
                                                                }
                                                                tran.Dispose();
                                                                if (InspectedInfo.MaxBreakRegionLength < minDistance)
                                                                {
                                                                    InspectedInfo.MaxBreakRegionLength = minDistance;
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }

                                            HObject tran6;
                                            HOperatorSet.Union2(itemDefectRegion, elemRegion, out tran6);
                                            itemDefectRegion.Dispose();
                                            itemDefectRegion = tran6;
                                        }


                                    }
                                }

                                tranRegion2.Dispose();
                                HOperatorSet.Union1(itemDefectRegion, out tranRegion2);

                                //HOperatorSet.WriteRegion(tranRegion2, "D:\\2.hobj");
                                tranRegion3.Dispose();
                                HOperatorSet.Skeleton(tranRegion2, out tranRegion3);
                                itemDefectRegion.Dispose();
                                HOperatorSet.Connection(tranRegion3, out itemDefectRegion);

                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("全局瑕疵" + breakNum, itemDefectRegion.Clone()));
                                    defectMethInfo.defectInfos.Add(new DefectInfo("全局区域" + breakNum, inspectRegionSke.Clone()));
                                }

                                selectitemDefectRegion.Dispose();
                                HOperatorSet.DilationCircle(itemDefectRegion, out selectitemDefectRegion, inspectParam.JudgeStep);

                                tranRegion3.Dispose();
                                HOperatorSet.Difference(inspectRegionSke, selectitemDefectRegion, out tranRegion3);
                                tranRegion2.Dispose();
                                HOperatorSet.Connection(tranRegion3,out tranRegion2);

                                interNum.Dispose();
                                HOperatorSet.CountObj(tranRegion2, out interNum);

                                for (int a = 0; a < interNum; a++)
                                {
                                    
                                    tranRegion3.Dispose();
                                    HOperatorSet.SelectObj(tranRegion2, out tranRegion3, a + 1);

                                    tranRegion4.Dispose();
                                    HOperatorSet.DilationCircle(tranRegion3, out tranRegion4, inspectParam.JudgeStep + 5);
                                    tranRegion5.Dispose();
                                    HOperatorSet.Intersection(itemDefectRegion, tranRegion4, out tranRegion5);
                                    tranRegion4.Dispose();
                                    HOperatorSet.Connection(tranRegion5, out tranRegion4);
                                    num1.Dispose();
                                    HOperatorSet.CountObj(tranRegion4, out num1);

                                    for (int d= 0; d< num1; d++)
                                    {
                                        HOperatorSet.SelectObj(tranRegion4, out tranRegion5, d + 1);
                                        minDistance.Dispose(); row1.Dispose(); col1.Dispose(); row2.Dispose(); col2.Dispose();
                                        HOperatorSet.DistanceRrMin(tranRegion3, tranRegion5, out minDistance, out row1, out col1, out row2, out col2);
                                        tranRegion6.Dispose();
                                        HOperatorSet.GenRegionLine(out tranRegion6, row1, col1, row2, col2);
                                        HObject tran22;
                                        HOperatorSet.Union2(tranRegion3, tranRegion6, out tran22);
                                        tranRegion3.Dispose();
                                        tranRegion3 = tran22;
                                    }
                                    itemRadius.Dispose();
                                    HOperatorSet.RegionFeatures(tranRegion3, "area", out itemRadius);
                                    if (itemRadius.Length > 0 && itemRadius > 0)
                                    {
                                        HObject tran3;
                                        HOperatorSet.Union2(aimRegion, tranRegion3, out tran3);
                                        aimRegion.Dispose();
                                        aimRegion = tran3;


                                        breakNum++;
                                        InspectedInfo.BreakRegionLength += itemRadius;
                                        if (runMode == RunMode.单颗模式)
                                        {
                                            defectMethInfo.defectInfos.Add(new DefectInfo("断开位置" + breakNum, tranRegion3.Clone()));
                                        }
                                        if (InspectedInfo.MaxBreakRegionLength < itemRadius)
                                        {
                                            InspectedInfo.MaxBreakRegionLength = itemRadius;
                                        }
                                    }
                                    #region old
                                    //row1.Dispose(); col1.Dispose();
                                    //HOperatorSet.GetRegionPoints(tranRegion3, out row1, out col1);

                                    //if (!(row1[0] == row1[row1.Length - 1] && col1[0] == col1[col1.Length]))
                                    //{
                                    //    if (row1.Length > inspectParam.JudgeStep * 2)
                                    //    {
                                    //        R1_row.Dispose();
                                    //        HOperatorSet.TupleSelectRange(row1, 0, inspectParam.JudgeStep - 1, out R1_row);

                                    //        R1_col.Dispose();
                                    //        HOperatorSet.TupleSelectRange(col1, 0, inspectParam.JudgeStep - 1, out R1_col);
                                    //        tranRegion4.Dispose();
                                    //        HOperatorSet.GenRegionPoints(out tranRegion4, R1_row, R1_col);

                                    //        HObject tran;
                                    //        HOperatorSet.Union2(DefectArea, tranRegion4, out tran);
                                    //        DefectArea.Dispose();
                                    //        DefectArea = tran;
                                    //        R2_row.Dispose();
                                    //        HOperatorSet.TupleSelectRange(row1, row1.Length - inspectParam.JudgeStep - 1, row1.Length - 1, out R2_row);

                                    //        R2_col.Dispose();
                                    //        HOperatorSet.TupleSelectRange(col1, col1.Length - inspectParam.JudgeStep - 1, col1.Length - 1, out R2_col);
                                    //        tranRegion4.Dispose();
                                    //        HOperatorSet.GenRegionPoints(out tranRegion4, R2_row, R2_col);
                                    //        HObject tran11;
                                    //        HOperatorSet.Union2(DefectArea, tranRegion4, out tran11);
                                    //        DefectArea.Dispose();
                                    //        DefectArea = tran11;

                                    //        elemRegion.Dispose();
                                    //        HOperatorSet.Difference(tranRegion3, DefectArea, out elemRegion);
                                    //        tranRegion5.Dispose();
                                    //        HOperatorSet.DilationCircle(elemRegion, out tranRegion5, inspectParam.JudgeStep);
                                    //        HObject tran2;
                                    //        HOperatorSet.Difference(inspectRegionSke, tranRegion5, out tran2);
                                    //        inspectRegionSke.Dispose();
                                    //        inspectRegionSke = tran2;


                                    //    }
                                    //    else
                                    //    {
                                    //        tranRegion4.Dispose();
                                    //        HOperatorSet.DilationCircle(tranRegion3, out tranRegion4, inspectParam.JudgeStep);
                                    //        tranRegion6.Dispose();
                                    //        HOperatorSet.Intersection(tranRegion4, itemDefectRegion, out tranRegion6);
                                    //        connectNum.Dispose(); holeNum.Dispose();
                                    //        HOperatorSet.ConnectAndHoles(tranRegion6, out connectNum, out holeNum);
                                    //        if (connectNum > 1)
                                    //        {
                                    //            tranRegion4.Dispose();
                                    //            HOperatorSet.Connection(tranRegion6, out tranRegion4);
                                    //            area.Dispose(); row.Dispose(); col.Dispose();
                                    //            HOperatorSet.AreaCenter(tranRegion4, out area, out row, out col);
                                    //            HTuple sortIndex = new HTuple();
                                    //            for (int e = 0; e < row.Length; e++)
                                    //            {
                                    //                HTuple tuple;
                                    //                HOperatorSet.TupleAdd(sortIndex, row[e] * 10000 + col[e], out tuple);
                                    //                sortIndex.Dispose();
                                    //                sortIndex = tuple;
                                    //            }
                                    //            keyIndex.Dispose();
                                    //            HOperatorSet.TupleSortIndex(sortIndex, out keyIndex);
                                    //            sortIndex.Dispose();
                                    //            for (int f = 0; f < keyIndex.Length - 1; f++)
                                    //            {
                                    //                tranRegion5.Dispose();
                                    //                HOperatorSet.SelectObj(tranRegion4, out tranRegion5, keyIndex[f]);

                                    //                tranRegion6.Dispose();
                                    //                HOperatorSet.SelectObj(tranRegion4, out tranRegion6, keyIndex[f + 1]);

                                    //                minDistance.Dispose(); row1.Dispose(); col1.Dispose(); row2.Dispose(); col2.Dispose();
                                    //                HOperatorSet.DistanceRrMin(tranRegion5, tranRegion6, out minDistance, out row1, out col1, out row2, out col2);

                                    //                breakNum++;
                                    //                if (runMode == RunMode.单颗模式)
                                    //                {
                                    //                    HObject tran;
                                    //                    HOperatorSet.GenRegionLine(out tran, row1, col1, row2, col2);

                                    //                    defectMethInfo.defectInfos.Add(new DefectInfo("小断开" + breakNum, tran.Clone()));
                                    //                }
                                    //            }
                                    //        }
                                    //        else
                                    //        {
                                    //            tranRegion5.Dispose();
                                    //            HOperatorSet.Intersection(tranRegion4, inspectRegionSke, out tranRegion5);
                                    //            area1.Dispose();
                                    //            HOperatorSet.RegionFeatures(tranRegion3, "area", out area1);
                                    //            area2.Dispose();
                                    //            HOperatorSet.RegionFeatures(tranRegion5, "area", out area2);
                                    //            length = area2 - area1;
                                    //            row.Dispose(); col.Dispose();
                                    //            HOperatorSet.GetRegionPoints(tranRegion5, out row, out col);
                                    //            row1.Dispose();
                                    //            HOperatorSet.TupleSelectRange(row, length / 2, row.Length - length / 2, out row1);
                                    //            col1.Dispose();
                                    //            HOperatorSet.TupleSelectRange(col, length / 2, row.Length - length / 2, out col1);
                                    //            tranRegion5.Dispose();
                                    //            HOperatorSet.GenRegionPoints(out tranRegion5, row1, col1);
                                    //            HObject tan;
                                    //            HOperatorSet.Difference(inspectRegionSke, tranRegion5, out tan);
                                    //            inspectRegionSke.Dispose();
                                    //            inspectRegionSke = tan;

                                    //        }


                                    //    }

                                    //}
                                    #endregion
                                }
                                #region old
                                //tranRegion3.Dispose();
                                //HOperatorSet.Union1(inspectRegionSke, out tranRegion3);
                                //inspectRegionSke.Dispose();
                                //HOperatorSet.Connection(tranRegion3, out inspectRegionSke);

                                //itemNum.Dispose();
                                //HOperatorSet.CountObj(inspectRegionSke, out itemNum);

                                //for (int g = 0; g < itemNum; g++)
                                //{
                                //    tranRegion3.Dispose();
                                //    HOperatorSet.SelectObj(inspectRegionSke, out tranRegion3, g + 1);
                                //    itemRadius.Dispose();
                                //    HOperatorSet.RegionFeatures(tranRegion3, "area", out itemRadius);
                                //    if (itemRadius.Length > 0 && itemRadius > 0)
                                //    {
                                //        HObject tran;
                                //        HOperatorSet.Union2(aimRegion, tranRegion3, out tran);
                                //        aimRegion.Dispose();
                                //        aimRegion = tran;


                                //        breakNum++;
                                //        InspectedInfo.BreakRegionLength += itemRadius;
                                //        if (runMode == RunMode.单颗模式)
                                //        {
                                //            defectMethInfo.defectInfos.Add(new DefectInfo("断开位置" + breakNum, tranRegion3.Clone()));
                                //        }
                                //        if (InspectedInfo.MaxBreakRegionLength < itemRadius)
                                //        {
                                //            InspectedInfo.MaxBreakRegionLength = itemRadius;
                                //        }

                                //    }
                                //}
                                #endregion
                            }
                            else
                            {
                                //闭合区域，却只有一个断口的情况下
                                if (holeNum > 0)
                                {
                                    connectNum.Dispose();holeNum.Dispose();
                                    HOperatorSet.ConnectAndHoles(itemDefectRegion, out connectNum, out holeNum);
                                    //HOperatorSet.WriteRegion(itemDefectRegion, "D:\\1.hobj");
                                    if (holeNum == 0)
                                    {
                                        HOperatorSet.DilationCircle(itemDefectRegion, out smallDefectDila, inspectParam.JudgeStep);
                                        itemConnectNum.Dispose();itemHoleNum.Dispose();
                                        HOperatorSet.ConnectAndHoles(smallDefectDila, out itemConnectNum, out itemHoleNum);
                                        if (itemHoleNum == 0)
                                        {
                                            tranRegion3.Dispose();
                                            HOperatorSet.Difference(inspectRegionSke, smallDefectDila, out tranRegion3);
                                         
                                            tranRegion4.Dispose();
                                            HOperatorSet.DilationCircle(tranRegion3, out tranRegion4, inspectParam.JudgeStep + 5);
                                            tranRegion5.Dispose();
                                            HOperatorSet.Intersection(smallDefectDila, tranRegion4, out tranRegion5);
                                            tranRegion4.Dispose();
                                            HOperatorSet.Connection(tranRegion5, out tranRegion4);
                                            num1.Dispose();
                                            HOperatorSet.CountObj(tranRegion4, out num1);
                                         
                                            for (int a= 0; a < num1; a++)
                                            {
                                                HOperatorSet.SelectObj(tranRegion4, out tranRegion5, a + 1);
                                                minDistance.Dispose();row1.Dispose();col1.Dispose();row2.Dispose();col2.Dispose();
                                                HOperatorSet.DistanceRrMin(tranRegion3, tranRegion5, out minDistance, out row1, out col1, out row2, out col2);
                                                tranRegion6.Dispose();
                                                HOperatorSet.GenRegionLine(out tranRegion6, row1, col1, row2, col2);
                                                HObject tran22;
                                                HOperatorSet.Union2(tranRegion3, tranRegion6, out tran22);
                                                tranRegion3.Dispose();
                                                tranRegion3 = tran22;
                                            }
                                            itemRadius.Dispose();
                                            HOperatorSet.RegionFeatures(tranRegion3, "area", out itemRadius);
                                            if (itemRadius.Length > 0 && itemRadius > 0)
                                            {
                                                HObject tran3;
                                                HOperatorSet.Union2(aimRegion, tranRegion3, out tran3);
                                                aimRegion.Dispose();
                                                aimRegion = tran3;


                                                breakNum++;
                                                InspectedInfo.BreakRegionLength += itemRadius;
                                                if (runMode == RunMode.单颗模式)
                                                {
                                                    defectMethInfo.defectInfos.Add(new DefectInfo("断开位置" + breakNum, tranRegion3.Clone()));
                                                }
                                                if (InspectedInfo.MaxBreakRegionLength < itemRadius)
                                                {
                                                    InspectedInfo.MaxBreakRegionLength = itemRadius;
                                                }

                                            }

                                        }
                                        else
                                        {
                                            //连起来
                                            tranRegion3.Dispose();
                                            HOperatorSet.Skeleton(smallDefectDila, out tranRegion3);
                                            tranRegion4.Dispose();
                                            HOperatorSet.Difference(tranRegion3, tranRegion, out tranRegion4);

                                            //HOperatorSet.WriteRegion(tranRegion3, "D:\\1.hobj");
                                            //HOperatorSet.WriteRegion(tranRegion4, "D:\\2.hobj");
                                            //HOperatorSet.WriteRegion(itemDefectRegion, "D:\\3.hobj");
                                            //HOperatorSet.WriteRegion(tranRegion, "D:\\4.hobj");
                                            tranRegion3.Dispose();
                                            HOperatorSet.Connection(tranRegion4, out tranRegion3);
                                            itemNum.Dispose();
                                            HOperatorSet.CountObj(tranRegion3, out itemNum);


                                            for (int b = 0; b < itemNum; b++)
                                            {
                                                tranRegion5.Dispose();
                                                HOperatorSet.SelectObj(tranRegion3, out tranRegion5, b + 1);

                                                itemRadius.Dispose();
                                                HOperatorSet.RegionFeatures(tranRegion5, "area", out itemRadius);
                                                if (itemRadius.Length > 0 && itemRadius > 0)
                                                {
                                                    HObject tran3;
                                                    HOperatorSet.Union2(aimRegion, tranRegion3, out tran3);
                                                    aimRegion.Dispose();
                                                    aimRegion = tran3;


                                                    breakNum++;
                                                    InspectedInfo.BreakRegionLength += itemRadius;
                                                    if (runMode == RunMode.单颗模式)
                                                    {
                                                        defectMethInfo.defectInfos.Add(new DefectInfo("断开位置" + breakNum, tranRegion5.Clone()));
                                                    }
                                                    if (InspectedInfo.MaxBreakRegionLength < itemRadius)
                                                    {
                                                        InspectedInfo.MaxBreakRegionLength = itemRadius;
                                                    }

                                                }


                                            }
                                        }
                                    }
                                }
                            }
                            #endregion
                        }


                        //检测添加信息
                        InspectedInfo.BreakLineNum = breakNum;
                     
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
                        JudgeAnalyzeCol(ErrorLocal, regionParam, cryInspectMes[CryIndex], commonDatas, InspectedInfo, out bool isMethNG);
                        #region 瑕疵判断
                    //    //断开数判断
                    //    if ((judgeParam.JudgeMode & 0x01) != 0)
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
                    //    if ((judgeParam.JudgeMode & 0x02) != 0)
                    //    {
                    //        if (judgeParam.JudgeDefectArea)
                    //        {
                    //            if (InspectedInfo.BreakRegionLength < judgeParam.BreakLengthMax && InspectedInfo.BreakRegionLength > judgeParam.BreakLengthMin)
                    //            {
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.瑕疵总断开长度在设定范围内.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);
                    //                goto JudegeStatusEnd;
                    //            }

                    //        }
                    //        else
                    //        {
                    //            if (InspectedInfo.BreakRegionLength > judgeParam.BreakLengthMax)
                    //            {
                    //                //判为NG
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.瑕疵总断开长度过长.ToString(),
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
                    //            else if (InspectedInfo.BreakRegionLength < judgeParam.BreakLengthMin)
                    //            {
                    //                //判为NG
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.瑕疵总断开长度过短.ToString(),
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
                    //    if ((judgeParam.JudgeMode & 0x04) != 0)
                    //    {
                    //        if (judgeParam.JudgeDefectArea)
                    //        {
                    //            if (InspectedInfo.MaxBreakRegionLength < judgeParam.MaxBreakLengthMax && InspectedInfo.MaxBreakRegionLength > judgeParam.MaxBreakLengthMin)
                    //            {
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.瑕疵最大断开长度在设定范围内.ToString(),
                    //                baseParam.MethNGBin,
                    //                regionParam.RegionColor.ToArgb(),
                    //                commonDatas.CurrentResultDataType);
                    //                goto JudegeStatusEnd;
                    //            }

                    //        }
                    //        else
                    //        {
                    //            if (InspectedInfo.MaxBreakRegionLength > judgeParam.MaxBreakLengthMax)
                    //            {
                    //                //判为NG
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.瑕疵最大断开长度过长.ToString(),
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
                    //            else if (InspectedInfo.MaxBreakRegionLength < judgeParam.MaxBreakLengthMin)
                    //            {
                    //                //判为NG
                    //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    //                CryNG.瑕疵最大断开长度过短.ToString(),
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
                inspectRegion.Dispose();
                defectSke.Dispose();
                inspectRegionSke.Dispose();
                aimRegion.Dispose();
                tranRegion.Dispose();
                tranRegion2.Dispose();
                tranRegion3.Dispose();
                tranRegion4.Dispose();
                tranRegion5.Dispose();
                tranRegion6.Dispose();
                tranRegion7.Dispose();
                tranRegion8.Dispose();
                tranRegion9.Dispose();
                itemInspectRegion.Dispose();
                itemDefectRegion.Dispose();
                selectitemDefectRegion.Dispose();
                emptyRegion.Dispose();
                elemRegion.Dispose();
                DefectArea.Dispose();
                ItemInspectArea.Dispose();
                endPoints.Dispose();
                juncPoints.Dispose();
                smallDefect.Dispose();
                smallDefectDila.Dispose();



                num .Dispose();
                connectNum.Dispose();
                itemNum.Dispose();
                itemRadius.Dispose();
                holeNum.Dispose();
                itemConnectNum.Dispose();
                itemHoleNum.Dispose();
                isEqual.Dispose();
                row1.Dispose();
                col1.Dispose();
                row2.Dispose();
                col2.Dispose();
                interNum.Dispose();
                minDistance.Dispose();
                R1_row.Dispose();
                R1_col.Dispose();
                R2_row.Dispose();
                R2_col.Dispose();
                area.Dispose();
                row.Dispose();
                col.Dispose();
                num1.Dispose();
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
            if (cryInspectedInfo is DefectBreakInspectedInfo)
            {
                DefectBreakInspectedInfo info = cryInspectedInfo as DefectBreakInspectedInfo;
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

        double GetJudgeValue(int methTypeIndex, DefectBreakInspectedInfo cryInspectedInfo)
        {
            switch ((MethDefectBreakAnalyzeType)methTypeIndex)
            {
                case MethDefectBreakAnalyzeType.断开个数:
                    {
                        return cryInspectedInfo.BreakLineNum;
                    }
                case MethDefectBreakAnalyzeType.总断开长度:
                    {
                        return cryInspectedInfo.BreakRegionLength;
                    }
                case MethDefectBreakAnalyzeType.最长断开长度:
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
                if (item.AnalyzeName == MethDefectBreakAnalyzeType.断开个数.ToString())
                {
                    item.JudgeMin = judgeParam.LineBreakPointNumMin;
                    item.JudgeMax = judgeParam.LineBreakPointNumMax;
                    if ((judgeParam.JudgeMode & 0x01) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethDefectBreakAnalyzeType.总断开长度.ToString())
                {
                    item.JudgeMin = judgeParam.BreakLengthMin;
                    item.JudgeMax = judgeParam.BreakLengthMax;
                    if ((judgeParam.JudgeMode & 0x02) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethDefectBreakAnalyzeType.最长断开长度.ToString())
                {
                    item.JudgeMin = judgeParam.MaxBreakLengthMin;
                    item.JudgeMax = judgeParam.MaxBreakLengthMax;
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
    public class DefectBreakBaseParam : BaseParam
    {

    }

    public class DefectBreakInspectParam : InspectParam
    {
     
        public bool ZoomRegion { get; set; }
        public int ZoomSize { get; set; }
        public int FilterSizeMin { get; set; } = 10;

        public int ClipHW { get; set; } = 20;


        public int JudgeStep { get; set; } = 10;

    }

    public class DefectBreakJudgeParam : JudgeParam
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

    public class DefectBreakInspectedInfo : CryInspectedInfo
    {
        public DefectBreakInspectedInfo(string dieTypeName,string dieName, string regionName, string methName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methName, inspectMethType,color)
        {

        }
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

    public enum MethDefectBreakAnalyzeType
    {
        断开个数,
        总断开长度,
        最长断开长度,
    }
}
