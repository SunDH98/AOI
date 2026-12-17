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
    /// <summary>
    /// 多晶检测
    /// </summary>
    public class Meth_CrystalMore :Re_Threshold,ICOTInspectMeth,IUnionAnalyzeJudge
    {
        public Meth_CrystalMore(string regionDir, string methName) : base(regionDir, methName, InspectMethType.多晶检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.多晶检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.多晶检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.多晶检测 + "_" + methName + "\\" + "BaseParam.xml";
              
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.多晶检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.多晶检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;
                Log.Error("方法:" + InspectMethType.多晶检测.ToString() + "_" + methName + "初始化失败");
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

        public CryMoreBaseParam baseParam = new CryMoreBaseParam();
        public CryMoreInspectParam inspectParam = new CryMoreInspectParam();
        public CryMoreJudgeParam judgeParam = new CryMoreJudgeParam();

  
        public InitStatus initStatus;

        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_CrystalMore)
            {
                Meth_CrystalMore Meth = meth as Meth_CrystalMore;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_CrystalMore)
            {
                Meth_CrystalMore Meth = meth as Meth_CrystalMore;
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
                switch ((MethCryMoreAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethCryMoreAnalyzeType.多晶宽度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.CryMoreWidthLengthMin, judgeParam.CryMoreWidthLengthMax);
                        break;
                    case MethCryMoreAnalyzeType.多晶高度:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.CryMoreHeightLengthMin, judgeParam.CryMoreHeightLengthMax);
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
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.多晶检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.多晶检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.多晶检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ThresParamFilePath = newRegionPath + "\\" + InspectMethType.多晶检测 + "_" + baseParam.MethName + "\\" + "ThresholdParam.xml";
                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + InspectMethType.多晶检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);

                return false;
            }
        }

        public InitStatus GetInitStatus()
        {
            return initStatus;
        }
    
        //public bool StartColorInspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    Inspect(imgs, matchResult, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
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
        public override bool InitParam()
        {
            try
            {
                if (!base.InitParam())
                {
                    initStatus = InitStatus.方法检测参数文件不存在;
                    return false;
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(CryMoreInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CryMoreBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CryMoreJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as CryMoreInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as CryMoreJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as CryMoreBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethCryMoreAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethCryMoreAnalyzeType));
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
                    if (inspectParam is CryMoreInspectParam)
                    {
                        this.inspectParam = inspectParam as CryMoreInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is CryMoreJudgeParam)
                    {
                        this.judgeParam = judgeParam as CryMoreJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is CryMoreBaseParam)
                    {
                        this.baseParam = baseParam as CryMoreBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(CryMoreInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(CryMoreJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(CryMoreBaseParam));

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
           
        }
        #endregion

        //private void Inspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    //多晶启用
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        DateTime dateTime1 = DateTime.Now;
        //        CryMoreInspectedInfo InspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject Region;
        //        HObject WidthDilaRegion;
        //        HObject HeightDilaRegion;
        //        HObject moveRegion;
        //        HObject InspectRegion;
        //        HObject WidthDilaMoveRegion;
        //        HObject HeightDilaMoveRegion;
        //        HObject transRegion1;
        //        HObject transRegion2;
        //        HObject rotateInspectRegion;
        //        HObject diffWidthRotateInspectRegion;
        //        HObject diffHeightRotateInspectRegion;
        //        HObject emptyRegion;
            


        //        HOperatorSet.GenEmptyObj(out Region);
        //        HOperatorSet.GenEmptyObj(out WidthDilaRegion);
        //        HOperatorSet.GenEmptyObj(out HeightDilaRegion);
        //        HOperatorSet.GenEmptyObj(out WidthDilaMoveRegion);
        //        HOperatorSet.GenEmptyObj(out HeightDilaMoveRegion);
        //        HOperatorSet.GenEmptyObj(out moveRegion);
        //        HOperatorSet.GenEmptyObj(out InspectRegion);
        //        HOperatorSet.GenEmptyObj(out transRegion1);
        //        HOperatorSet.GenEmptyObj(out transRegion2);
        //        HOperatorSet.GenEmptyObj(out rotateInspectRegion);
        //        HOperatorSet.GenEmptyObj(out diffWidthRotateInspectRegion);
        //        HOperatorSet.GenEmptyObj(out diffHeightRotateInspectRegion);
        //        HOperatorSet.GenEmptyRegion(out emptyRegion);

        //        HTuple cryMoreWidths = new HTuple();
        //        HTuple cryMoreHeights = new HTuple();
        //        HTuple cryMoreWidth = new HTuple();
        //        HTuple cryMoreHeight = new HTuple();
        //        HTuple cryMoreHeightLength = new HTuple();
        //        HTuple cryMoreWidthLength = new HTuple();
        //        HTuple sq_cryMoreHeightLength = new HTuple();
        //        HTuple sq_cryMoreWidthLength = new HTuple();
        //        HTuple RotateHom2D = new HTuple();
        //        HTuple isEqual = new HTuple();

        //        #endregion

        //        try
        //        {
        //            Region.Dispose();
        //            HOperatorSet.GenRectangle1(out Region, 0, 0, regionParam.ImgHeight, regionParam.ImgWidth);
        //            transRegion1.Dispose();
        //            HOperatorSet.DilationRectangle1(Region, out transRegion1, inspectParam.WidthRation * 2 + 1, inspectParam.HeightRation * 2 + 1);
        //            transRegion2.Dispose();
        //            HOperatorSet.ErosionRectangle1(transRegion1, out transRegion2, inspectParam.EroWidthSize * 2 + 1, inspectParam.EroHeightSize * 2 + 1);

        //            WidthDilaRegion.Dispose();
        //            HOperatorSet.DilationRectangle1(Region, out WidthDilaRegion, inspectParam.WidthRation * 4 + 1, (inspectParam.HeightRation - inspectParam.EroHeightSize) * 2-1);
        //            HeightDilaRegion.Dispose();
        //            HOperatorSet.DilationRectangle1(Region, out HeightDilaRegion,(inspectParam.WidthRation  - inspectParam.EroWidthSize)*2-1, inspectParam.HeightRation * 4 + 1);

        //            //在原有的矩形框中进行生成一大，一小的矩形框，得到中间的区域，类似于切割道外部区域，若晶体
        //            Region.Dispose();
        //            HOperatorSet.Difference(transRegion1, transRegion2, out Region);

        //            //进行偏移补偿，因为是次要区域没有在上一步进行赋值
        //            foreach (var item in matchResult.matchLocations)
        //            {
        //                if (item.InspectItemName == commonDatas.CurrentInspectItemName)
        //                {
        //                    moveRegion.Dispose();
        //                    HOperatorSet.MoveRegion(Region, out moveRegion, item.MatchRowMakeUpValue * 2, item.MatchColMakeUpValue * 2);
        //                    break;
        //                }
        //            }

        //            for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
        //            {
        //                try
        //                {
                       
        //                    InspectedInfo = new CryMoreInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                     

        //                    defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

        //                    transRegion1.Dispose();
        //                    HOperatorSet.AffineTransRegion(moveRegion, out transRegion1, cryInspectMes[CryIndex].Homat2D, "nearest_neighbor");
        //                    WidthDilaMoveRegion.Dispose();
        //                    HOperatorSet.AffineTransRegion(WidthDilaRegion, out WidthDilaMoveRegion, cryInspectMes[CryIndex].Homat2D, "nearest_neighbor");
        //                    HeightDilaMoveRegion.Dispose();
        //                    HOperatorSet.AffineTransRegion(HeightDilaRegion, out HeightDilaMoveRegion, cryInspectMes[CryIndex].Homat2D, "nearest_neighbor");
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("_判断区", transRegion1.Clone()));
        //                    }
                     
        //                    DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
        //                    InspectRegion.Dispose();
        //                    //Thresholding(imgs, cryInspectMes[CryIndex].InspectRegionImg, transRegion1, defectInfo_Thres, runMode, regionParam.RegionName, out InspectRegion);
        //                    Thresholding(imgs, transRegion1, defectInfo_Thres, runMode, regionParam.RegionName, out InspectRegion);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        isEqual.Dispose();
        //                        HOperatorSet.TestEqualRegion(InspectRegion, emptyRegion, out isEqual);
        //                        if (isEqual.Length > 0 && isEqual != 1)
        //                        {
        //                            defectInfo_Thres.AddDefectRegion(InspectRegion);
        //                            defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                        }
        //                        else
        //                        {
        //                            defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                        }
        //                    }
        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(InspectRegion, emptyRegion, out isEqual);
        //                    if (isEqual.Length > 0 && isEqual != 1)
        //                    {
        //                        RotateHom2D.Dispose();
        //                        HOperatorSet.VectorAngleToRigid(cryInspectMes[CryIndex].MatchRow, cryInspectMes[CryIndex].MatchColumn, cryInspectMes[CryIndex].MatchPhi,
        //                                                 cryInspectMes[CryIndex].MatchRow, cryInspectMes[CryIndex].MatchColumn, -(inspectResult.MatchLocalAngle), out RotateHom2D);
        //                        rotateInspectRegion.Dispose();
        //                        HOperatorSet.AffineTransRegion(InspectRegion, out rotateInspectRegion, RotateHom2D, "nearest_neighbor");
        //                        diffWidthRotateInspectRegion.Dispose();
        //                        HOperatorSet.AffineTransRegion(WidthDilaMoveRegion, out diffWidthRotateInspectRegion, RotateHom2D, "nearest_neighbor");
        //                        diffHeightRotateInspectRegion.Dispose();
        //                        HOperatorSet.AffineTransRegion(HeightDilaMoveRegion, out diffHeightRotateInspectRegion, RotateHom2D, "nearest_neighbor");
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("_高剔除区域", diffHeightRotateInspectRegion.Clone()));
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("_宽剔除区域", diffWidthRotateInspectRegion.Clone()));
        //                        }
        //                        #region 计算多晶高度,先切割掉上下方的区域,提取左右两边的区域,计算出多晶高度

        //                        //HOperatorSet.ClipRegionRel(rotateInspectRegion, out transRegion1, inspectParam.HeightRation + 5, inspectParam.WidthRation + 5, 0, 0);
        //                        transRegion1.Dispose();
        //                        HOperatorSet.Difference(rotateInspectRegion, diffHeightRotateInspectRegion, out transRegion1);
        //                        transRegion2.Dispose();
        //                        HOperatorSet.Connection(transRegion1, out transRegion2);
        //                        transRegion1.Dispose();
        //                        HOperatorSet.SelectShapeStd(transRegion2, out transRegion1, "max_area", 70);
        //                        isEqual.Dispose();
        //                        HOperatorSet.TestEqualRegion(transRegion1, emptyRegion, out isEqual);
        //                        if (isEqual.Length > 0 && isEqual != 1)
        //                        {
        //                            cryMoreWidths.Dispose();
        //                            HOperatorSet.RegionFeatures(transRegion1, "width", out cryMoreWidths);
        //                            cryMoreHeights.Dispose();
        //                            HOperatorSet.RegionFeatures(transRegion1, "height", out cryMoreHeights);
        //                            cryMoreWidth.Dispose();
        //                            HOperatorSet.TupleMult(cryMoreWidths, cryMoreWidths, out cryMoreWidth);
        //                            cryMoreHeight.Dispose();
        //                            HOperatorSet.TupleMult(cryMoreHeights, cryMoreHeights, out cryMoreHeight);
        //                            sq_cryMoreHeightLength.Dispose();
        //                            HOperatorSet.TupleAdd(cryMoreWidth, cryMoreHeight, out sq_cryMoreHeightLength);
        //                            cryMoreHeightLength.Dispose();
        //                            HOperatorSet.TupleSqrt(sq_cryMoreHeightLength, out cryMoreHeightLength);
        //                            InspectedInfo.CryMoreHeightLength = cryMoreHeightLength.D;
        //                        }
        //                        else
        //                        {
        //                            InspectedInfo.CryMoreHeightLength = 0;
        //                        }
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            HOperatorSet.VectorAngleToRigid(cryInspectMes[CryIndex].MatchRow, cryInspectMes[CryIndex].MatchColumn, (inspectResult.MatchLocalAngle),
        //                                               cryInspectMes[CryIndex].MatchRow, cryInspectMes[CryIndex].MatchColumn, cryInspectMes[CryIndex].MatchPhi, out RotateHom2D);
        //                            HOperatorSet.AffineTransRegion(transRegion1, out transRegion1, RotateHom2D, "nearest_neighbor");
                                 
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("_高度", transRegion1.Clone()));
        //                        }
        //                        #endregion

        //                        #region 计算多晶宽度,先切割掉左右方的区域,提取上下两边的区域,计算出多晶宽度
        //                        transRegion1.Dispose();
        //                        //HOperatorSet.ClipRegionRel(rotateInspectRegion, out transRegion1, 0, 0, inspectParam.HeightRation + 5, inspectParam.HeightRation + 5);
        //                        HOperatorSet.Difference(rotateInspectRegion, diffWidthRotateInspectRegion, out transRegion1);
        //                        transRegion2.Dispose();
        //                        HOperatorSet.Connection(transRegion1, out transRegion2);
        //                        transRegion1.Dispose();
        //                        HOperatorSet.SelectShapeStd(transRegion2, out transRegion1, "max_area", 70);
        //                        isEqual.Dispose();
        //                        HOperatorSet.TestEqualRegion(transRegion1, emptyRegion, out isEqual);
        //                        if (isEqual.Length > 0 && isEqual != 1)
        //                        {
        //                            cryMoreWidths.Dispose();
        //                            HOperatorSet.RegionFeatures(transRegion1, "width", out cryMoreWidths);
        //                            cryMoreHeights.Dispose();
        //                            HOperatorSet.RegionFeatures(transRegion1, "height", out cryMoreHeights);
        //                            cryMoreWidth.Dispose();
        //                            HOperatorSet.TupleMult(cryMoreWidths, cryMoreWidths, out cryMoreWidth);
        //                            cryMoreHeight.Dispose();
        //                            HOperatorSet.TupleMult(cryMoreHeights, cryMoreHeights, out cryMoreHeight);
        //                            sq_cryMoreWidthLength.Dispose();
        //                            HOperatorSet.TupleAdd(cryMoreWidth, cryMoreHeight, out sq_cryMoreWidthLength);
        //                            cryMoreWidthLength.Dispose();
        //                            HOperatorSet.TupleSqrt(sq_cryMoreWidthLength, out cryMoreWidthLength);
        //                            InspectedInfo.CryMoreWidthLength = cryMoreWidthLength.D;
        //                        }
        //                        else
        //                        {
        //                            InspectedInfo.CryMoreWidthLength = 0;
        //                        }
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            HOperatorSet.VectorAngleToRigid(cryInspectMes[CryIndex].MatchRow, cryInspectMes[CryIndex].MatchColumn, (inspectResult.MatchLocalAngle),
        //                                               cryInspectMes[CryIndex].MatchRow, cryInspectMes[CryIndex].MatchColumn, cryInspectMes[CryIndex].MatchPhi, out RotateHom2D);
        //                            HOperatorSet.AffineTransRegion(transRegion1, out transRegion1, RotateHom2D, "nearest_neighbor");
                               
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("_宽度", transRegion1.Clone()));
        //                        }
        //                        #endregion
        //                    }
        //                    else
        //                    {
        //                        InspectedInfo.CryMoreHeightLength = 0;
        //                        InspectedInfo.CryMoreWidthLength = 0;
        //                    }

        //                    cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        string dieTypeName = commonDatas.CurrentInspectDieTypeName;
        //                        string dieName = commonDatas.CurrentInspectDieName;
        //                        DefectDieTypeInfo dieType = cryInspectMes[CryIndex].defectDieTypeInfos.Find(s => s.Name.Equals(dieTypeName));
        //                        if (dieType != null)
        //                        {
        //                            DefectDieInfo die = dieType.DieInspectInfos.FirstOrDefault(s => s.Name.Equals(dieName));
        //                            if (die != null)
        //                            {
        //                                DefectRegion defectRegion = die.RegionInspectInfos.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                                if (defectRegion != null)
        //                                {
        //                                    defectRegion.methInspectInfos.Add(defectMethInfo);
        //                                }
        //                            }
        //                        }
        //                    }
        //                    #region 判断
        //                    //NG的不做判断

        //                    if ((judgeParam.JudgeMode & 0x01) != 0)
        //                    {
        //                        if (judgeParam.JudgeDefectArea)
        //                        {
        //                            if (InspectedInfo.CryMoreHeightLength < judgeParam.CryMoreHeightLengthMax && InspectedInfo.CryMoreHeightLength > judgeParam.CryMoreHeightLengthMin)
        //                            {
        //                                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.多晶高度在设定范围内.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType);
        //                                goto JudgeEnd;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (InspectedInfo.CryMoreHeightLength >= judgeParam.CryMoreHeightLengthMax)
        //                            {
        //                                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.多晶高度异常.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType);


        //                                if (runMode != RunMode.自动模式)
        //                                {
        //                                    HOperatorSet.Union2(inspectResult.AllInspectRegion, InspectRegion, out inspectResult.AllInspectRegion);
        //                                }
        //                                goto JudgeEnd;
        //                            }
        //                            else if (InspectedInfo.CryMoreHeightLength < judgeParam.CryMoreHeightLengthMin)
        //                            {
        //                                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                                 commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.多晶高度异常.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType);
        //                                if (runMode != RunMode.自动模式)
        //                                {
        //                                    HOperatorSet.Union2(inspectResult.AllInspectRegion, InspectRegion, out inspectResult.AllInspectRegion);
        //                                }
        //                                goto JudgeEnd;
        //                            }
        //                        }
                             
        //                    }
        //                    if ((judgeParam.JudgeMode & 0x02) != 0)
        //                    {
        //                        if (judgeParam.JudgeDefectArea)
        //                        {
        //                            if (InspectedInfo.CryMoreWidthLength < judgeParam.CryMoreWidthLengthMax && InspectedInfo.CryMoreWidthLength > judgeParam.CryMoreWidthLengthMin)
        //                            {
        //                                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                                 commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.多晶宽度在设定范围内.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType);
        //                                goto JudgeEnd;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (InspectedInfo.CryMoreWidthLength >= judgeParam.CryMoreWidthLengthMax)
        //                            {
        //                                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.多晶宽度异常.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType);
        //                                if (runMode != RunMode.自动模式)
        //                                {
        //                                    HOperatorSet.Union2(inspectResult.AllInspectRegion, InspectRegion, out inspectResult.AllInspectRegion);
        //                                }
        //                                goto JudgeEnd;
        //                            }
        //                            else if (InspectedInfo.CryMoreWidthLength < judgeParam.CryMoreWidthLengthMin)
        //                            {
        //                                cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                CryNG.多晶宽度异常.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType);
        //                                if (runMode != RunMode.自动模式)
        //                                {
        //                                    HOperatorSet.Union2(inspectResult.AllInspectRegion, InspectRegion, out inspectResult.AllInspectRegion);
        //                                }
        //                                goto JudgeEnd;
        //                            }
        //                        }
                         
        //                    }


        //                #endregion
        //                JudgeEnd:;
        //                }
        //                catch (Exception ex)
        //                {
        //                    cryInspectMes[CryIndex].AddNGMes(commonDatas,
        //                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                    CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
        //                    999,
        //                    regionParam.RegionColor.ToArgb(),
        //                    commonDatas.CurrentResultDataType);

        //                    Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                    Log.Exception(ex);

        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
        //            {
        //                cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //               commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
        //                999,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType));
        //            }

        //            Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //            Log.Exception(ex);

        //        }
        //        finally
        //        {
        //            #region 变量释放
        //            moveRegion.Dispose();
        //            Region.Dispose();
        //            WidthDilaRegion.Dispose();
        //            HeightDilaRegion.Dispose();
        //            HeightDilaMoveRegion.Dispose();
        //            WidthDilaMoveRegion.Dispose();
        //            InspectRegion.Dispose();
        //            transRegion1.Dispose();
        //            transRegion2.Dispose();
        //            rotateInspectRegion.Dispose();
        //            diffHeightRotateInspectRegion.Dispose();
        //            diffWidthRotateInspectRegion.Dispose();
        //            emptyRegion.Dispose();


        //            cryMoreWidths.Dispose();
        //            cryMoreHeights.Dispose();
        //            cryMoreWidth.Dispose();
        //            cryMoreHeight.Dispose();
        //            cryMoreHeightLength.Dispose();
        //            cryMoreWidthLength.Dispose();
        //            sq_cryMoreHeightLength.Dispose();
        //            sq_cryMoreWidthLength.Dispose();
        //            RotateHom2D.Dispose();
        //            isEqual.Dispose();

                 
        //            #endregion
        //        }
        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //    }
         
        //}

        public void StartDieInspect(List<HObject> globalImgs,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            //多晶启用
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                CryMoreInspectedInfo InspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject cryRegion;
                HObject moveRegion;
                HObject InspectRegion;
                HObject transRegion1;
                HObject transRegion2;
                HObject cryMoreWidthRegion;
                HObject cryMoreHeightRegion;
                HObject emptyRegion;

                HOperatorSet.GenEmptyObj(out cryRegion);
                HOperatorSet.GenEmptyObj(out moveRegion);
                HOperatorSet.GenEmptyObj(out InspectRegion);
                HOperatorSet.GenEmptyObj(out transRegion1);
                HOperatorSet.GenEmptyObj(out transRegion2);
                HOperatorSet.GenEmptyObj(out cryMoreWidthRegion);
                HOperatorSet.GenEmptyObj(out cryMoreHeightRegion);
                HOperatorSet.GenEmptyRegion(out emptyRegion);

                HTuple cryMoreWidths = new HTuple();
                HTuple cryMoreHeights = new HTuple();
                HTuple cryMoreWidth = new HTuple();
                HTuple cryMoreHeight = new HTuple();
                HTuple cryMoreHeightLength = new HTuple();
                HTuple cryMoreWidthLength = new HTuple();
                HTuple sq_cryMoreHeightLength = new HTuple();
                HTuple sq_cryMoreWidthLength = new HTuple();
                HTuple RotateHom2D = new HTuple();
                HTuple isEqual = new HTuple();
                HTuple row = new HTuple();
                HTuple col = new HTuple();
                HTuple angle = new HTuple();
                HTuple leng1 = new HTuple();
                HTuple leng2 = new HTuple();

                #endregion

                try
                {
                    transRegion1.Dispose();
                    HOperatorSet.GenRectangle1(out transRegion1, inspectParam.TopRation, inspectParam.LeftRation, regionParam.ImgHeight - inspectParam.DownRation, regionParam.ImgWidth - inspectParam.RightRation);
                 
                    transRegion2.Dispose();
                    HOperatorSet.ErosionRectangle1(transRegion1, out transRegion2, inspectParam.EroSize * 2 + 1, inspectParam.EroSize * 2 + 1);
                 

                    //在原有的矩形框中进行生成一大，一小的矩形框，得到中间的区域，类似于切割道外部区域，若晶体
                    cryRegion.Dispose();
                    HOperatorSet.Difference(transRegion1, transRegion2, out cryRegion);

                    int inspectItemIndex = commonDatas.CurrentInspectItemIndex;
                    string ErrorLocal = commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName;

                    List<HObject> inspectImg;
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
                            InspectedInfo = new CryMoreInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                          

                            defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("_判断区", cryRegion.Clone()));
                            }

                            DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
                            InspectRegion.Dispose();
                      
                            Thresholding(inspectImg, cryRegion, defectInfo_Thres, runMode, regionParam.RegionName, out InspectRegion);
                            if (runMode == RunMode.单颗模式)
                            {
                                isEqual.Dispose();
                                HOperatorSet.TestEqualRegion(InspectRegion, emptyRegion, out isEqual);
                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    defectInfo_Thres.AddDefectRegion(InspectRegion);
                                    defectMethInfo.defectInfos.Add(defectInfo_Thres);
                                }
                                else
                                {
                                    defectMethInfo.defectInfos.Add(defectInfo_Thres);
                                }
                            }
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(InspectRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                             
                                #region 计算多晶高度,先切割掉上下方的区域,提取左右两边的区域,计算出多晶高度
                                transRegion1.Dispose();
                                HOperatorSet.OpeningRectangle1(InspectRegion, out transRegion1,1, inspectParam.EroSize * 4 + 1);
                                isEqual.Dispose();
                                HOperatorSet.TestEqualRegion(transRegion1, emptyRegion, out isEqual);
                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    cryMoreHeightRegion.Dispose();
                                    HOperatorSet.Connection(transRegion1, out cryMoreHeightRegion);

                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("_高度", cryMoreHeightRegion.Clone()));
                                    }
                                    row.Dispose();col.Dispose();angle.Dispose();leng1.Dispose();leng2.Dispose();
                                    HOperatorSet.SmallestRectangle2(cryMoreHeightRegion, out row, out col, out angle, out leng1, out leng2);
                                    cryMoreHeight.Dispose();
                                    HOperatorSet.TupleMax(leng1, out cryMoreHeight);
                                    InspectedInfo.CryMoreHeightLength = cryMoreHeight * 2;
                                }
                                else
                                {
                                    InspectedInfo.CryMoreHeightLength = 0;
                                }
                                #endregion

                                #region 计算多晶宽度,先切割掉左右方的区域,提取上下两边的区域,计算出多晶宽度
                                transRegion1.Dispose();
                                HOperatorSet.OpeningRectangle1(InspectRegion, out transRegion1, inspectParam.EroSize * 4 + 1, 1);
                                isEqual.Dispose();
                                HOperatorSet.TestEqualRegion(transRegion1, emptyRegion, out isEqual);
                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    cryMoreWidthRegion.Dispose();
                                    HOperatorSet.Connection(transRegion1, out cryMoreWidthRegion);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("_宽度", cryMoreWidthRegion.Clone()));
                                    }
                                    row.Dispose(); col.Dispose(); angle.Dispose(); leng1.Dispose(); leng2.Dispose();
                                    HOperatorSet.SmallestRectangle2(cryMoreWidthRegion, out row, out col, out angle, out leng1, out leng2);
                                    cryMoreWidth.Dispose();
                                    HOperatorSet.TupleMax(leng1, out cryMoreWidth);
                                    InspectedInfo.CryMoreWidthLength = cryMoreWidth * 2;
                                }
                                else
                                {
                                    InspectedInfo.CryMoreWidthLength = 0;
                                }
                               
                                #endregion
                            }
                            else
                            {
                                InspectedInfo.CryMoreHeightLength = 0;
                                InspectedInfo.CryMoreWidthLength = 0;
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


                            #region 判断
                        //    //NG的不做判断

                        //    if ((judgeParam.JudgeMode & 0x01) != 0)
                        //    {
                        //        if (judgeParam.JudgeDefectArea)
                        //        {
                        //            if (InspectedInfo.CryMoreHeightLength < judgeParam.CryMoreHeightLengthMax && InspectedInfo.CryMoreHeightLength > judgeParam.CryMoreHeightLengthMin)
                        //            {
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.多晶高度在设定范围内.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                goto JudgeEnd;
                        //            }
                        //        }
                        //        else
                        //        {
                        //            if (InspectedInfo.CryMoreHeightLength >= judgeParam.CryMoreHeightLengthMax)
                        //            {
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.多晶高度异常.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                if (runMode != RunMode.自动模式)
                        //                {
                        //                    HObject tran;
                        //                    HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, cryMoreHeightRegion, out tran);
                        //                    cryInspectMes[CryIndex].CryDefectArea.Dispose();
                        //                    cryInspectMes[CryIndex].CryDefectArea = tran;

                        //                }
                        //                goto JudgeEnd;
                        //            }
                        //            else if (InspectedInfo.CryMoreHeightLength < judgeParam.CryMoreHeightLengthMin)
                        //            {
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.多晶高度异常.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                if (runMode != RunMode.自动模式)
                        //                {
                        //                    HObject tran;
                        //                    HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, cryMoreHeightRegion, out tran);
                        //                    cryInspectMes[CryIndex].CryDefectArea.Dispose();
                        //                    cryInspectMes[CryIndex].CryDefectArea = tran;

                        //                }
                        //                goto JudgeEnd;
                        //            }
                        //        }

                        //    }
                        //    if ((judgeParam.JudgeMode & 0x02) != 0)
                        //    {
                        //        if (judgeParam.JudgeDefectArea)
                        //        {
                        //            if (InspectedInfo.CryMoreWidthLength < judgeParam.CryMoreWidthLengthMax && InspectedInfo.CryMoreWidthLength > judgeParam.CryMoreWidthLengthMin)
                        //            {
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.多晶宽度在设定范围内.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                goto JudgeEnd;
                        //            }
                        //        }
                        //        else
                        //        {
                        //            if (InspectedInfo.CryMoreWidthLength >= judgeParam.CryMoreWidthLengthMax)
                        //            {
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.多晶宽度异常.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                if (runMode != RunMode.自动模式)
                        //                {
                        //                    HObject tran;
                        //                    HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, cryMoreWidthRegion, out tran);
                        //                    cryInspectMes[CryIndex].CryDefectArea.Dispose();
                        //                    cryInspectMes[CryIndex].CryDefectArea = tran;

                        //                }
                        //                goto JudgeEnd;
                        //            }
                        //            else if (InspectedInfo.CryMoreWidthLength < judgeParam.CryMoreWidthLengthMin)
                        //            {
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.多晶宽度异常.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                if (runMode != RunMode.自动模式)
                        //                {
                        //                    HObject tran;
                        //                    HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, cryMoreWidthRegion, out tran);
                        //                    cryInspectMes[CryIndex].CryDefectArea.Dispose();
                        //                    cryInspectMes[CryIndex].CryDefectArea = tran;

                        //                }
                        //                goto JudgeEnd;
                        //            }
                        //        }
                        //    }
                        //JudgeEnd:;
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
                }
                catch (Exception ex)
                {
                    for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
                    {
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        999,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);
                    }

                    Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                    Log.Exception(ex);

                }
                finally
                {
                    #region 变量释放
                    moveRegion.Dispose();
                    cryRegion.Dispose();
                    InspectRegion.Dispose();
                    transRegion1.Dispose();
                    transRegion2.Dispose();
                    emptyRegion.Dispose();


                    cryMoreWidths.Dispose();
                    cryMoreHeights.Dispose();
                    cryMoreWidth.Dispose();
                    cryMoreHeight.Dispose();
                    cryMoreHeightLength.Dispose();
                    cryMoreWidthLength.Dispose();
                    sq_cryMoreHeightLength.Dispose();
                    sq_cryMoreWidthLength.Dispose();
                    RotateHom2D.Dispose();
                    isEqual.Dispose();
                    row.Dispose();
                    col.Dispose();
                    angle.Dispose();
                    leng1.Dispose();
                    leng2.Dispose();

                    #endregion
                }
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
            if (cryInspectedInfo is CryMoreInspectedInfo)
            {
                CryMoreInspectedInfo info = cryInspectedInfo as CryMoreInspectedInfo;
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
        double GetJudgeValue(int methTypeIndex, CryMoreInspectedInfo cryInspectedInfo)
        {
            switch ((MethCryMoreAnalyzeType)methTypeIndex)
            {
                case MethCryMoreAnalyzeType.多晶宽度:
                    {
                        return cryInspectedInfo.CryMoreWidthLength;
                    }
                case MethCryMoreAnalyzeType.多晶高度:
                    {
                        return cryInspectedInfo.CryMoreHeightLength;
                    }
                default:
                    return 0;
            }
        }

        void ChangeOldJudgeParamToNew()
        {
            foreach (var item in judgeParam.AnalyzeItems)
            {
                if (item.AnalyzeName == MethCryMoreAnalyzeType.多晶宽度.ToString())
                {
                    item.JudgeMin = judgeParam.CryMoreWidthLengthMin;
                    item.JudgeMax = judgeParam.CryMoreWidthLengthMax;
                    if ((judgeParam.JudgeMode & 0x01) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethCryMoreAnalyzeType.多晶高度.ToString())
                {
                    item.JudgeMin = judgeParam.CryMoreHeightLengthMin;
                    item.JudgeMax = judgeParam.CryMoreHeightLengthMax;
                    if ((judgeParam.JudgeMode & 0x02) != 0)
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

    public class CryMoreBaseParam : BaseParam
    {
   
    }

    public class CryMoreInspectParam : InspectParam
    {

        public int TopRation = 10;

        public int DownRation = 10;
        public int LeftRation = 10;

        public int RightRation = 10;

        public int EroSize = 1;
   
    }

    public class CryMoreJudgeParam : JudgeParam
    {
        public int JudgeMode;

        public double CryMoreHeightLengthMin = 0;
        public double CryMoreHeightLengthMax = 50;
        public double CryMoreWidthLengthMin = 0;
        public double CryMoreWidthLengthMax = 50;
        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();
    }

    public class CryMoreInspectedInfo:CryInspectedInfo
    {
        public CryMoreInspectedInfo(string dieTypeName,string dieName,string regionName, string methName,InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methName, inspectMethType,color)
        {

        }


        /// <summary>
        /// 多晶的高度
        /// </summary>
        [System.ComponentModel.DisplayName("多晶高度")]
        public double CryMoreHeightLength { get; set; } = 0;

        /// <summary>
        /// 多晶的宽度
        /// </summary>
        [System.ComponentModel.DisplayName("多晶宽度")]
        public double CryMoreWidthLength { get; set; } = 0;

    }

    public enum MethCryMoreAnalyzeType
    {
        多晶高度,
        多晶宽度
    }
}
