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
    public class Meth_CryCrack : Re_Threshold, ICOTInspectMeth, IDefectRecord,IUnionAnalyzeJudge
    {
        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_CryCrack)
            {
                Meth_CryCrack Meth = meth as Meth_CryCrack;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_CryCrack)
            {
                Meth_CryCrack Meth = meth as Meth_CryCrack;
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
                switch ((MethCryCrackAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethCryCrackAnalyzeType.崩断数:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.CrackNumMin, judgeParam.CrackNumMax);
                        break;
                    case MethCryCrackAnalyzeType.崩边面积:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.CrackAreaMin, judgeParam.CrackAreaMax);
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
                    if (inspectParam is CryCrackInspectParam)
                    {
                        this.inspectParam = inspectParam as CryCrackInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is CryCrackJudgeParam)
                    {
                        this.judgeParam = judgeParam as CryCrackJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is CryCrackBaseParam)
                    {
                        this.baseParam = baseParam as CryCrackBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(CryCrackInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CryCrackJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CryCrackBaseParam));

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
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.崩边检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.崩边检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.崩边检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ClipRegionFilePath = newRegionPath + "\\" + InspectMethType.崩边检测 + "_" + baseParam.MethName + "\\" + "ClipRegion.hobj";
                ThresParamFilePath = newRegionPath + "\\" + InspectMethType.崩边检测 + "_" + baseParam.MethName + "\\" + "ThresholdParam.xml";
                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + InspectMethType.崩边检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);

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

                XmlSerializer xsInspect = new XmlSerializer(typeof(CryCrackInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CryCrackBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CryCrackJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as CryCrackInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as CryCrackJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as CryCrackBaseParam;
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
                else
                {
                    initStatus = InitStatus.区域切割方法所需区域未定义或文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethCryCrackAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethCryCrackAnalyzeType));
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

                        //Log.Debug("出现判断参数不一致，进行参数纠正");
                        //ChangeOldJudgeParamToNew();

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
        public CryCrackBaseParam baseParam = new CryCrackBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public CryCrackInspectParam inspectParam = new CryCrackInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public CryCrackJudgeParam judgeParam = new CryCrackJudgeParam();

     

        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;
        #endregion

        #region 构造函数
        public Meth_CryCrack(string regionDir, string methName) : base(regionDir, methName, InspectMethType.崩边检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.崩边检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.崩边检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.崩边检测 + "_" + methName + "\\" + "BaseParam.xml";
                ClipRegionFilePath = regionDir + "\\" + InspectMethType.崩边检测 + "_" + methName + "\\" + "ClipRegion.hobj";
              
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.崩边检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.崩边检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.崩边检测.ToString() + "_" + methName + "初始化失败");
                Log.Exception(ex);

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
        //        CryCrackCryInspectedInfo cryInspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject emptyRegion;
        //        HObject tranRegion;
        //        HObject tranRegion1;
        //        HObject judgeRegion;
        //        HObject loseRegion;
        //        HObject recRegion;
        //        HObject crackRegion;
        //        HObject rectangleRegion;
        //        HObject defectArea;

        //        HOperatorSet.GenEmptyRegion(out emptyRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion1);
        //        HOperatorSet.GenEmptyObj(out judgeRegion);
        //        HOperatorSet.GenEmptyObj(out loseRegion);
        //        HOperatorSet.GenEmptyObj(out recRegion);
        //        HOperatorSet.GenEmptyObj(out crackRegion);
        //        HOperatorSet.GenEmptyObj(out rectangleRegion);
        //        HOperatorSet.GenEmptyObj(out defectArea);

        //        HTuple isEqual = new HTuple();
        //        HTuple num = new HTuple();
        //        HTuple connectNum = new HTuple();
        //        HTuple holeNum = new HTuple();
        //        HTuple recArea = new HTuple();
        //        HTuple recRow = new HTuple();
        //        HTuple recColumn = new HTuple();
        //        HTuple crackArea = new HTuple();
        //        HTuple crackRow = new HTuple();
        //        HTuple crackColumn = new HTuple();
                
        //        #endregion

        //        for (int i = 0; i < cryInspectMes.Count; i++)
        //        {
        //            try
        //            {
        //                cryInspectedInfo = new CryCrackCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName,regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

        //                DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
        //                tranRegion.Dispose();
        //                Thresholding(imgs, cryInspectMes[i].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out tranRegion);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectInfo_Thres.AddDefectRegion(tranRegion);
        //                    defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                }
        //                defectArea.Dispose();
        //                HOperatorSet.FillUp(tranRegion, out defectArea);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("瑕疵填充后区域", defectArea.Clone()));
        //                }
        //                connectNum.Dispose(); holeNum.Dispose();
        //                HOperatorSet.ConnectAndHoles(defectArea, out connectNum, out holeNum);
        //                if (holeNum.Length > 0 && holeNum ==0)
        //                {
        //                    loseRegion.Dispose();
        //                    //仿射变换切割区
        //                    HOperatorSet.AffineTransRegion(inspectParam.ClipRegion, out loseRegion, cryInspectMes[i].Homat2D, "nearest_neighbor");
        //                    if (inspectParam.DiffAreaClipSize > 0)
        //                    {
        //                        HObject tran;
        //                        HOperatorSet.DilationCircle(loseRegion, out tran, inspectParam.DiffAreaClipSize);
        //                        loseRegion.Dispose();
        //                        loseRegion = tran;
        //                    }
        //                    else if (inspectParam.DiffAreaClipSize < 0)
        //                    {
        //                        HObject tran;
        //                        HOperatorSet.DilationCircle(loseRegion, out tran, inspectParam.DiffAreaClipSize);
        //                        loseRegion.Dispose();
        //                        loseRegion = tran;
        //                    }

        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("剔除区域", loseRegion.Clone()));
        //                    }

        //                    tranRegion.Dispose();
        //                    HOperatorSet.Difference(defectArea, loseRegion, out tranRegion);
        //                    crackRegion.Dispose();
        //                    HOperatorSet.FillUpShape(tranRegion, out crackRegion, "area", 0, inspectParam.FillUpAreaSize);
        //                    recRegion.Dispose();
        //                    HOperatorSet.DilationCircle(loseRegion, out recRegion,2.5);
        //                    tranRegion.Dispose();
        //                    HOperatorSet.Union2(crackRegion, recRegion, out tranRegion);
        //                    judgeRegion.Dispose();
        //                    HOperatorSet.Connection(tranRegion, out judgeRegion);
                          
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("边缘初判定区域", judgeRegion.Clone()));
        //                    }
        //                    tranRegion.Dispose();
        //                    HOperatorSet.SelectShapeStd(judgeRegion, out tranRegion, "max_area", 70);
                     
        //                    judgeRegion.Dispose();
        //                    HOperatorSet.Intersection(crackRegion, tranRegion, out judgeRegion);
                           
        //                    tranRegion.Dispose();
        //                    HOperatorSet.Difference(judgeRegion, loseRegion, out tranRegion);
        //                    tranRegion1.Dispose();
        //                    HOperatorSet.ShapeTrans(judgeRegion, out tranRegion1, "convex");

                           
        //                    recRegion.Dispose();
        //                    HOperatorSet.Difference(tranRegion1, loseRegion, out recRegion);
        //                    rectangleRegion.Dispose();
        //                    HOperatorSet.ErosionCircle(recRegion, out rectangleRegion, 3.5);

        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("模拟晶粒边缘区域", rectangleRegion.Clone()));
        //                    }
        //                    if (inspectParam.CrackAreaConnectSize>0)
        //                    {
        //                        HObject tran;
        //                        HOperatorSet.DilationCircle(tranRegion, out tran, inspectParam.CrackAreaConnectSize);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("崩边区域连接", tran.Clone()));
        //                        }
        //                        tranRegion.Dispose();
        //                        tranRegion = tran;
        //                    }
        //                    HObject tran1;
        //                    HOperatorSet.SelectShapeStd(tranRegion, out tran1, "max_area", 70);
        //                    tranRegion.Dispose();
        //                    tranRegion = tran1;
        //                    connectNum.Dispose(); holeNum.Dispose();
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("崩边判断区域", tranRegion.Clone()));
        //                    }
        //                    HOperatorSet.ConnectAndHoles(tranRegion, out connectNum, out holeNum);
        //                    if (holeNum.Length > 0 && holeNum == 0)
        //                    {
        //                        cryInspectedInfo.CrackNum = connectNum;
        //                        crackRegion.Dispose();
        //                        HOperatorSet.Difference(rectangleRegion, tranRegion, out crackRegion);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("崩边区域初提取", crackRegion.Clone()));
        //                        }
        //                        tranRegion1.Dispose();
        //                        HOperatorSet.Connection(crackRegion, out tranRegion1);
        //                        tranRegion.Dispose();
        //                        HOperatorSet.SelectShape(tranRegion1, out tranRegion, (((new HTuple("width")).TupleConcat("height")).TupleConcat("area")).TupleConcat("anisometry"), "and",
        //                            (((new HTuple(inspectParam.CrackMinWidth)).TupleConcat(inspectParam.CrackMinHeight)).TupleConcat(inspectParam.CrackArea)).TupleConcat(0),
        //                            (((new HTuple(9999999999)).TupleConcat(999999999)).TupleConcat(99999999999)).TupleConcat(inspectParam.CrackMaxRatio));


        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("崩边区域过滤后", tranRegion.Clone()));
        //                        }
        //                        num.Dispose();
        //                        HOperatorSet.CountObj(tranRegion, out num);
        //                        if (num > 0)
        //                        {
        //                            recRegion.Dispose();
        //                            HOperatorSet.GenEmptyObj(out recRegion);
        //                            for (int a = 0; a < num; a++)
        //                            {
        //                                tranRegion1.Dispose();
        //                                HOperatorSet.SelectObj(tranRegion, out tranRegion1, a + 1);
        //                                judgeRegion.Dispose();
        //                                HOperatorSet.Difference(rectangleRegion, tranRegion1, out judgeRegion);
        //                                connectNum.Dispose(); holeNum.Dispose();
        //                                HOperatorSet.ConnectAndHoles(judgeRegion, out connectNum, out holeNum);
        //                                if (holeNum.Length > 0 && holeNum == 0)
        //                                {
        //                                    HObject tran2;
        //                                    HOperatorSet.ConcatObj(recRegion, tranRegion1, out tran2);
        //                                    if (runMode == RunMode.单颗模式)
        //                                    {
        //                                        defectMethInfo.defectInfos.Add(new DefectInfo("崩边区域" + a, tranRegion1.Clone()));
        //                                    }
        //                                    recRegion.Dispose();
        //                                    recRegion = tran2;
        //                                }

        //                            }

        //                            crackArea.Dispose();
        //                            HOperatorSet.RegionFeatures(recRegion, "area", out crackArea);
        //                            if (crackArea.Length > 0)
        //                            {
        //                                HTuple max = crackArea.TupleMax();
        //                                cryInspectedInfo.CrackRation = max.D;
        //                                max.Dispose();
        //                            }
        //                            else
        //                            {
        //                                cryInspectedInfo.CrackRation = 0;
        //                            }
        //                            if (commonDatas.CryDefectRecord)
        //                            {
        //                                num.Dispose();
        //                                HOperatorSet.CountObj(recRegion, out num);
        //                                AnalyzeDefect(cryInspectMes[i], num, recRegion, commonDatas,inspectResult);
        //                            }
        //                        }

        //                    }
        //                    else
        //                    {
        //                        cryInspectedInfo.CrackNum = 0;
        //                    }
        //                }
        //                else
        //                {
        //                    cryInspectedInfo.CrackNum = 99;//大面积背崩
        //                }

        //                #region
        //                //tranRegion.Dispose();
        //                //HOperatorSet.FillUpShape(cryInspectMes[i].AffineRegion, out tranRegion, "area", 1, 100);
        //                //if (runMode == RunMode.单颗模式)
        //                //{
        //                //    defectMethInfo.defectInfos.Add(new DefectInfo("判断区", tranRegion.Clone()));
        //                //}
        //                //judgeRegion.Dispose();
        //                //HOperatorSet.Union1(tranRegion, out judgeRegion);
        //                //connectNum.Dispose(); holeNum.Dispose();
        //                //HOperatorSet.ConnectAndHoles(judgeRegion, out connectNum, out holeNum);
        //                //if (holeNum.Length > 0 && holeNum != 0)
        //                //{
        //                //    tranRegion.Dispose();
        //                //    HOperatorSet.OpeningRectangle1(judgeRegion, out tranRegion, inspectParam.ConnectSize * 2 + 1, inspectParam.ConnectSize * 2 + 1);
        //                //    loseRegion.Dispose();
        //                //    HOperatorSet.Difference(judgeRegion, tranRegion, out loseRegion);
        //                //    if (runMode == RunMode.单颗模式)
        //                //    {
        //                //        isEqual.Dispose();
        //                //        HOperatorSet.TestEqualRegion(loseRegion, emptyRegion, out isEqual);
        //                //        if (isEqual.Length > 0 && isEqual != 1)
        //                //        {
        //                //            defectMethInfo.defectInfos.Add(new DefectInfo("缺失区", loseRegion.Clone()));
        //                //        }
        //                //    }
        //                //    tranRegion1.Dispose();
        //                //    HOperatorSet.Connection(loseRegion, out tranRegion1);
        //                //    tranRegion.Dispose();
        //                //    HOperatorSet.SelectShape(tranRegion1, out tranRegion, "area", "and", inspectParam.CrackFilterMin, inspectParam.CrackFilterMax);
        //                //    if (runMode == RunMode.单颗模式)
        //                //    {
        //                //        isEqual.Dispose();
        //                //        HOperatorSet.TestEqualRegion(tranRegion, emptyRegion, out isEqual);
        //                //        if (isEqual.Length > 0 && isEqual != 1)
        //                //        {
        //                //            defectMethInfo.defectInfos.Add(new DefectInfo("缺失区过滤", tranRegion.Clone()));
        //                //        }
        //                //    }
        //                //    num.Dispose();
        //                //    HOperatorSet.CountObj(tranRegion, out num);
        //                //    if (num == 0)//没有崩到Mesa区
        //                //    {   
        //                //        tranRegion1.Dispose();
        //                //        HOperatorSet.FillUp(judgeRegion, out tranRegion1);
        //                //        recRegion.Dispose();
        //                //        HOperatorSet.ShapeTrans(tranRegion1, out recRegion, "rectangle2");
        //                //        if (runMode == RunMode.单颗模式)
        //                //        {
        //                //            defectMethInfo.defectInfos.Add(new DefectInfo("晶粒模拟大小", recRegion.Clone()));
        //                //        }
        //                //        recArea.Dispose();recRow.Dispose();recColumn.Dispose();
        //                //        HOperatorSet.AreaCenter(recRegion, out recArea, out recRow, out recColumn);
        //                //        tranRegion.Dispose();
        //                //        HOperatorSet.Difference(recRegion, tranRegion1, out tranRegion);
        //                //        crackRegion.Dispose();
        //                //        HOperatorSet.OpeningRectangle1(tranRegion, out crackRegion, inspectParam.CrackSizeFilter * 2 + 1, inspectParam.CrackSizeFilter * 2 + 1);
        //                //        if (runMode == RunMode.单颗模式)
        //                //        {
        //                //            isEqual.Dispose();
        //                //            HOperatorSet.TestEqualRegion(tranRegion, emptyRegion, out isEqual);
        //                //            if (isEqual.Length > 0 && isEqual != 1)
        //                //            {
        //                //                defectMethInfo.defectInfos.Add(new DefectInfo("崩边面积", crackRegion.Clone()));
        //                //            }
        //                //        }
        //                //        crackArea.Dispose();crackRow.Dispose();crackColumn.Dispose();
        //                //        HOperatorSet.AreaCenter(crackRegion, out crackArea, out crackRow, out crackColumn);
        //                //        if (crackArea.Length > 0)
        //                //        {
        //                //            cryInspectedInfo.CrackRation = crackArea.TupleSum() / recArea;
        //                //        }
        //                //        else
        //                //        {
        //                //            cryInspectedInfo.CrackRation = 0;
        //                //        }
        //                //        cryInspectedInfo.CrackNum = crackArea.Length;
        //                //    }
        //                //    else
        //                //    {
        //                //        cryInspectedInfo.CrackNum = num;
        //                //    }
        //                //}
        //                //else
        //                //{
        //                //    if (cryInspectMes[i].Result!=false)
        //                //    {
        //                //        //判为NG
        //                //        cryInspectMes[i].Result = false;
        //                //        cryInspectMes[i].CryNGLoca = commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName;
        //                //        cryInspectMes[i].CryNGReason = CryNG.崩边严重.ToString();
        //                //        cryInspectMes[i].Bin = baseParam.MethNGBin;
        //                //        cryInspectMes[i].NGRegionColor = regionParam.RegionColor.ToArgb();
        //                //        goto JudegeStatusEnd;
        //                //    }

        //                //}
        //                #endregion


        //                #region 判断

        //                if ((judgeParam.JudgeMode & 0x01) != 0)
        //                {
        //                    if (judgeParam.JudgeDefectArea)
        //                    {
        //                        if (cryInspectedInfo.CrackNum < judgeParam.CrackNumMax && cryInspectedInfo.CrackNum > judgeParam.CrackNumMin)
        //                        {
        //                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.崩边数目在设定范围内.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (cryInspectedInfo.CrackNum > judgeParam.CrackNumMax)
        //                        {
        //                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.崩边数目过多.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                        }
        //                        else if (cryInspectedInfo.CrackNum < judgeParam.CrackNumMin)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.崩边数目过少.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                        }
        //                    }
                        
        //                }
        //                if ((judgeParam.JudgeMode & 0x02) != 0)
        //                {
        //                    if (judgeParam.JudgeDefectArea)
        //                    {
        //                        if (cryInspectedInfo.CrackRation < judgeParam.CrackAreaMax && cryInspectedInfo.CrackRation > judgeParam.CrackAreaMin)
        //                        {
        //                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.最大崩边面积在设定范围内.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (cryInspectedInfo.CrackRation > judgeParam.CrackAreaMax)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.最大崩边面积过大.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;

        //                        }
        //                        if (cryInspectedInfo.CrackRation < judgeParam.CrackAreaMin)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.最大崩边面积过小.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }
        //                    }
                          
        //                }



        //            #endregion
        //            JudegeStatusEnd:;
        //                cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);

        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    DefectRegion defectRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                    if (defectRegion != null)
        //                    {
        //                        defectRegion.methInspectInfos.Add(defectMethInfo);
        //                    }
        //                }

        //                if (runMode == RunMode.自动模式)
        //                {
        //                    defectInfo_Thres.DefectRegion.Dispose();
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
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
        //        emptyRegion.Dispose();
        //        tranRegion.Dispose();
        //        tranRegion1.Dispose();
        //        loseRegion.Dispose();
        //        judgeRegion.Dispose();
        //        recRegion.Dispose(); 
        //        crackRegion.Dispose();
        //        rectangleRegion.Dispose();
        //        defectArea.Dispose();

        //        isEqual.Dispose() ;
        //        num.Dispose();
        //        connectNum.Dispose();
        //        holeNum.Dispose();
        //        recArea.Dispose();
        //        recRow.Dispose();
        //        recColumn.Dispose();
        //        crackArea.Dispose();
        //        crackRow.Dispose();
        //        crackColumn.Dispose() ;
        //        #endregion
        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //    }
           
        //}
        #endregion
        public void AnalyzeDefect(CryInspectMes cryInspectMes, int regionNum, HObject defectJudgeRegion, CommonDatas commonDatas,InspectResult inspectResult)
        {
            HObject selectobj = new HObject();
            HTuple defectArea = new HTuple();
            HTuple defectRow = new HTuple();
            HTuple defectColumn = new HTuple();
            HTuple defectWidth = new HTuple();
            HTuple defectHeigth = new HTuple();
            HTuple defectRatio = new HTuple();
            if (cryInspectMes.CryDefectRecord == null)
            {
                cryInspectMes.CryDefectRecord = new CryRecordData(cryInspectMes.MatchRow, cryInspectMes.MatchColumn, cryInspectMes.MatchPhi);
            }
            for (int i = 0; i < regionNum; i++)
            {
                selectobj.Dispose();
                HOperatorSet.SelectObj(defectJudgeRegion, out selectobj, i + 1);
                defectArea.Dispose(); defectRow.Dispose(); defectColumn.Dispose();
                HOperatorSet.AreaCenter(selectobj, out defectArea, out defectRow, out defectColumn);
                defectWidth.Dispose(); defectHeigth.Dispose(); defectRatio.Dispose();
                HOperatorSet.HeightWidthRatio(selectobj, out defectHeigth, out defectWidth, out defectRatio);

                CryDefectData defect = new CryDefectData(defectRow, defectColumn, commonDatas.CurrentInspectItemName);
                defect.SetDefectData(defectWidth, defectHeigth, defectArea, commonDatas.CurrentLightIndex);

                defect.SetDefectCryPostion(defectRow, defectColumn);
             
                cryInspectMes.CryDefectRecord.DefectDatas.Add(defect);

            }
            selectobj.Dispose();
            defectArea.Dispose();
            defectRow.Dispose();
            defectColumn.Dispose();
            defectWidth.Dispose();
            defectHeigth.Dispose();
            defectRatio.Dispose();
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
                CryCrackCryInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject emptyRegion;
                HObject tranRegion;
                HObject tranRegion1;
                HObject judgeRegion;
                HObject loseRegion;
                HObject recRegion;
                HObject crackRegion;
                HObject rectangleRegion;
                HObject defectArea;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out tranRegion1);
                HOperatorSet.GenEmptyObj(out judgeRegion);
                HOperatorSet.GenEmptyObj(out loseRegion);
                HOperatorSet.GenEmptyObj(out recRegion);
                HOperatorSet.GenEmptyObj(out crackRegion);
                HOperatorSet.GenEmptyObj(out rectangleRegion);
                HOperatorSet.GenEmptyObj(out defectArea);

                HTuple isEqual = new HTuple();
                HTuple num = new HTuple();
                HTuple connectNum = new HTuple();
                HTuple holeNum = new HTuple();
                HTuple recArea = new HTuple();
                HTuple recRow = new HTuple();
                HTuple recColumn = new HTuple();
                HTuple crackArea = new HTuple();
                HTuple crackRow = new HTuple();
                HTuple crackColumn = new HTuple();
                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;
                string ErrorLocal = commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName;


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
                        cryInspectedInfo = new CryCrackCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                        DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
                        tranRegion.Dispose();
                        Thresholding(inspectImg, region, defectInfo_Thres, runMode, regionParam.RegionName, out tranRegion);
                        if (runMode == RunMode.单颗模式)
                        {
                            defectInfo_Thres.AddDefectRegion(tranRegion);
                            defectMethInfo.defectInfos.Add(defectInfo_Thres);
                        }
                        defectArea.Dispose();
                        HOperatorSet.FillUp(tranRegion, out defectArea);
                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("瑕疵填充后区域", defectArea.Clone()));
                        }
                        connectNum.Dispose(); holeNum.Dispose();
                        HOperatorSet.ConnectAndHoles(defectArea, out connectNum, out holeNum);
                        if (holeNum.Length > 0 && holeNum == 0)
                        {
                            if (inspectParam.DiffAreaClipSize > 0)
                            {
                                HObject tran;
                                HOperatorSet.DilationCircle(inspectParam.ClipRegion, out tran, inspectParam.DiffAreaClipSize);
                                loseRegion.Dispose();
                                loseRegion = tran;
                            }
                            else if (inspectParam.DiffAreaClipSize < 0)
                            {
                                HObject tran;
                                HOperatorSet.DilationCircle(inspectParam.ClipRegion, out tran, inspectParam.DiffAreaClipSize);
                                loseRegion.Dispose();
                                loseRegion = tran;
                            }
                            else
                            {
                                HOperatorSet.GenEmptyObj(out loseRegion);
                                HObject tran;
                                HOperatorSet.Union2(inspectParam.ClipRegion, loseRegion, out tran);
                                loseRegion.Dispose();
                                loseRegion = tran;
                            }
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("剔除区域", loseRegion.Clone()));
                            }

                            tranRegion.Dispose();
                            HOperatorSet.Difference(defectArea, loseRegion, out tranRegion);
                            crackRegion.Dispose();
                            HOperatorSet.FillUpShape(tranRegion, out crackRegion, "area", 0, inspectParam.FillUpAreaSize);
                            recRegion.Dispose();
                            HOperatorSet.DilationCircle(loseRegion, out recRegion, 2.5);
                            tranRegion.Dispose();
                            HOperatorSet.Union2(crackRegion, recRegion, out tranRegion);
                            judgeRegion.Dispose();
                            HOperatorSet.Connection(tranRegion, out judgeRegion);

                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("边缘初判定区域", judgeRegion.Clone()));
                            }
                            tranRegion.Dispose();
                            HOperatorSet.SelectShapeStd(judgeRegion, out tranRegion, "max_area", 70);

                            judgeRegion.Dispose();
                            HOperatorSet.Intersection(crackRegion, tranRegion, out judgeRegion);

                            tranRegion.Dispose();
                            HOperatorSet.Difference(judgeRegion, loseRegion, out tranRegion);
                            tranRegion1.Dispose();
                            HOperatorSet.ShapeTrans(judgeRegion, out tranRegion1, "convex");


                            recRegion.Dispose();
                            HOperatorSet.Difference(tranRegion1, loseRegion, out recRegion);
                            rectangleRegion.Dispose();
                            HOperatorSet.ErosionCircle(recRegion, out rectangleRegion, 3.5);

                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("模拟晶粒边缘区域", rectangleRegion.Clone()));
                            }
                            if (inspectParam.CrackAreaConnectSize > 0)
                            {
                                HObject tran;
                                HOperatorSet.DilationCircle(tranRegion, out tran, inspectParam.CrackAreaConnectSize);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("崩边区域连接", tran.Clone()));
                                }
                                tranRegion.Dispose();
                                tranRegion = tran;
                            }
                            HObject tran1;
                            HOperatorSet.SelectShapeStd(tranRegion, out tran1, "max_area", 70);
                            tranRegion.Dispose();
                            tranRegion = tran1;
                            connectNum.Dispose(); holeNum.Dispose();
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("崩边判断区域", tranRegion.Clone()));
                            }
                            HOperatorSet.ConnectAndHoles(tranRegion, out connectNum, out holeNum);
                            if (holeNum.Length > 0 && holeNum == 0)
                            {
                                cryInspectedInfo.CrackNum = connectNum;
                                crackRegion.Dispose();
                                HOperatorSet.Difference(rectangleRegion, tranRegion, out crackRegion);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("崩边区域初提取", crackRegion.Clone()));
                                }
                                tranRegion1.Dispose();
                                HOperatorSet.Connection(crackRegion, out tranRegion1);
                                tranRegion.Dispose();
                                HOperatorSet.SelectShape(tranRegion1, out tranRegion, (((new HTuple("width")).TupleConcat("height")).TupleConcat("area")).TupleConcat("anisometry"), "and",
                                    (((new HTuple(inspectParam.CrackMinWidth)).TupleConcat(inspectParam.CrackMinHeight)).TupleConcat(inspectParam.CrackArea)).TupleConcat(0),
                                    (((new HTuple(9999999999)).TupleConcat(999999999)).TupleConcat(99999999999)).TupleConcat(inspectParam.CrackMaxRatio));


                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("崩边区域过滤后", tranRegion.Clone()));
                                }
                                num.Dispose();
                                HOperatorSet.CountObj(tranRegion, out num);
                                if (num > 0)
                                {
                                    recRegion.Dispose();
                                    HOperatorSet.GenEmptyObj(out recRegion);
                                    for (int a = 0; a < num; a++)
                                    {
                                        tranRegion1.Dispose();
                                        HOperatorSet.SelectObj(tranRegion, out tranRegion1, a + 1);
                                        judgeRegion.Dispose();
                                        HOperatorSet.Difference(rectangleRegion, tranRegion1, out judgeRegion);
                                        connectNum.Dispose(); holeNum.Dispose();
                                        HOperatorSet.ConnectAndHoles(judgeRegion, out connectNum, out holeNum);
                                        if (holeNum.Length > 0 && holeNum == 0)
                                        {
                                            HObject tran2;
                                            HOperatorSet.ConcatObj(recRegion, tranRegion1, out tran2);
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                defectMethInfo.defectInfos.Add(new DefectInfo("崩边区域" + a, tranRegion1.Clone()));
                                            }
                                            recRegion.Dispose();
                                            recRegion = tran2;
                                        }

                                    }

                                    crackArea.Dispose();
                                    HOperatorSet.RegionFeatures(recRegion, "area", out crackArea);
                                    if (crackArea.Length > 0)
                                    {
                                        HTuple max = crackArea.TupleMax();
                                        cryInspectedInfo.CrackRation = max.D;
                                        max.Dispose();
                                    }
                                    else
                                    {
                                        cryInspectedInfo.CrackRation = 0;
                                    }
                                    if (commonDatas.CryDefectRecord)
                                    {
                                        num.Dispose();
                                        HOperatorSet.CountObj(recRegion, out num);
                                        AnalyzeDefect(cryInspectMes[i], num, recRegion, commonDatas, inspectResult);
                                    }
                                }

                            }
                            else
                            {
                                cryInspectedInfo.CrackNum = 0;
                            }
                        }
                        else
                        {
                            cryInspectedInfo.CrackNum = 99;//大面积背崩
                        }
                        JudgeAnalyzeCol(ErrorLocal, regionParam, cryInspectMes[i], commonDatas, cryInspectedInfo, out bool isMethNG);
                        #region 判断

                        //if ((judgeParam.JudgeMode & 0x01) != 0)
                        //{
                        //    if (judgeParam.JudgeDefectArea)
                        //    {
                        //        if (cryInspectedInfo.CrackNum < judgeParam.CrackNumMax && cryInspectedInfo.CrackNum > judgeParam.CrackNumMin)
                        //        {
                        //            cryInspectMes[i].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.崩边数目在设定范围内.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //            goto JudegeStatusEnd;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (cryInspectedInfo.CrackNum > judgeParam.CrackNumMax)
                        //        {
                        //            cryInspectMes[i].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.崩边数目过多.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //        }
                        //        else if (cryInspectedInfo.CrackNum < judgeParam.CrackNumMin)
                        //        {
                        //            //判为NG
                        //            cryInspectMes[i].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.崩边数目过少.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //        }
                        //    }

                        //}
                        //if ((judgeParam.JudgeMode & 0x02) != 0)
                        //{
                        //    if (judgeParam.JudgeDefectArea)
                        //    {
                        //        if (cryInspectedInfo.CrackRation < judgeParam.CrackAreaMax && cryInspectedInfo.CrackRation > judgeParam.CrackAreaMin)
                        //        {
                        //            cryInspectMes[i].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.最大崩边面积在设定范围内.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //            goto JudegeStatusEnd;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (cryInspectedInfo.CrackRation > judgeParam.CrackAreaMax)
                        //        {
                        //            //判为NG
                        //            cryInspectMes[i].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.最大崩边面积过大.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //            goto JudegeStatusEnd;

                        //        }
                        //        if (cryInspectedInfo.CrackRation < judgeParam.CrackAreaMin)
                        //        {
                        //            //判为NG
                        //            cryInspectMes[i].AddNGMes(commonDatas,
                        //            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //            CryNG.最大崩边面积过小.ToString(),
                        //            baseParam.MethNGBin,
                        //            regionParam.RegionColor.ToArgb(),
                        //            commonDatas.CurrentResultDataType);
                        //            goto JudegeStatusEnd;
                        //        }
                        //    }

                        //}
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

                        if (runMode == RunMode.自动模式)
                        {
                            defectInfo_Thres.DefectRegion.Dispose();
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

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);

                    }
                }


                #region 变量释放
                emptyRegion.Dispose();
                tranRegion.Dispose();
                tranRegion1.Dispose();
                loseRegion.Dispose();
                judgeRegion.Dispose();
                recRegion.Dispose();
                crackRegion.Dispose();
                rectangleRegion.Dispose();
                defectArea.Dispose();

                isEqual.Dispose();
                num.Dispose();
                connectNum.Dispose();
                holeNum.Dispose();
                recArea.Dispose();
                recRow.Dispose();
                recColumn.Dispose();
                crackArea.Dispose();
                crackRow.Dispose();
                crackColumn.Dispose();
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
            if (cryInspectedInfo is CryCrackCryInspectedInfo)
            {
                CryCrackCryInspectedInfo info = cryInspectedInfo as CryCrackCryInspectedInfo;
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

        double GetJudgeValue(int methTypeIndex, CryCrackCryInspectedInfo cryInspectedInfo)
        {
            switch ((MethCryCrackAnalyzeType)methTypeIndex)
            {
                case MethCryCrackAnalyzeType.崩断数:
                    return cryInspectedInfo.CrackNum;
                case MethCryCrackAnalyzeType.崩边面积:
                    return cryInspectedInfo.CrackRation;
                default:
                    return 0;
            }
        }
    }

    public class CryCrackBaseParam : BaseParam
    {

    }
    public class CryCrackInspectParam : InspectParam
    {
     

        /// <summary>
        /// 接触边缘
        /// </summary>
        [CategoryAttribute("1.预处理参数"), DisplayName("提取瑕疵填充大小")]
        public int FillUpAreaSize { get; set; } = 10;

        /// <summary>
        /// 接触边缘
        /// </summary>
        [CategoryAttribute("1.预处理参数"), DisplayName("崩边剔除范围缩放大小")]
        public int DiffAreaClipSize { get; set; } = 1;

        /// <summary>
        /// 接触边缘
        /// </summary>
        [CategoryAttribute("2.崩边过滤参数"), DisplayName("崩边区域连接大小")]
        public int CrackAreaConnectSize { get; set; } = 0;

        /// <summary>
        /// 接触边缘
        /// </summary>
        [CategoryAttribute("2.崩边过滤参数"), DisplayName("崩边最小宽度")]
        public int CrackMinWidth { get; set; } = 5;
        /// <summary>
        /// 接触边缘
        /// </summary>
        [CategoryAttribute("2.崩边过滤参数"), DisplayName("崩边最小高度")]
        public int CrackMinHeight { get; set; } =5;
        /// <summary>
        /// 接触边缘
        /// </summary>
        [CategoryAttribute("2.崩边过滤参数"), DisplayName("崩边最大长宽比")]
        public double CrackMaxRatio { get; set; } = 10;
        /// <summary>
        /// 接触边缘
        /// </summary>
        [CategoryAttribute("2.崩边过滤参数"), DisplayName("崩边最小面积")]
        public int CrackArea { get; set; } =50;
        /// <summary>
        /// 分割区域
        /// </summary>
        [XmlIgnore]
        public HObject ClipRegion = new HObject();
    }

    public class CryCrackJudgeParam : JudgeParam
    {
        /// <summary>
        /// 判断开启
        /// </summary>
        public int JudgeMode { get; set; }


        /// <summary>
        /// 崩边最小面积比
        /// </summary>
        public double CrackAreaMin { get; set; } = 9;

        /// <summary>
        /// 崩边最大面积比
        /// </summary>
        public double CrackAreaMax { get; set; } = 30;
        /// <summary>
        /// 圆环最小长度
        /// </summary>
        public double CrackNumMin { get; set; } = 9;

        /// <summary>
        /// 圆环最大长度
        /// </summary>
        public double CrackNumMax { get; set; } = 30;


        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();

    }

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class CryCrackCryInspectedInfo : CryInspectedInfo
    {
        public CryCrackCryInspectedInfo(string dieTypeName,string dieName, string regionName, string methsName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methsName, inspectMethType,color)
        {

        }

        /// <summary>
        /// 崩断数目
        /// </summary>
        [System.ComponentModel.DisplayName("崩断数目")]
        public double CrackNum { get; set; } = 0;
        /// <summary>
        /// 最大崩边面积
        /// </summary>
        [System.ComponentModel.DisplayName("最大崩边面积")]
        public double CrackRation { get; set; } = 0;



    }

    public enum CryCrackType
    {
        缩边断开法,
        提取判断,
    }


    public enum MethCryCrackAnalyzeType
    {
        崩断数,
        崩边面积,
    }
}
