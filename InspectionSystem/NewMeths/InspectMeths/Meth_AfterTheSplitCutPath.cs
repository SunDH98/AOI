using HalconDotNet;
//using InspectionSystem.InspectMeths;
using InspectionSystem.MatchMeths;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace InspectionSystem.InspectMeths
{
    class Meth_AfterTheSplitCutPath : Re_Threshold, ICOTInspectMeth
    {

        public Meth_AfterTheSplitCutPath(string regionDir, string methName) : base(regionDir, methName, InspectMethType.划裂后切割道检测)
        {

            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.划裂后切割道检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.划裂后切割道检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.划裂后切割道检测 + "_" + methName + "\\" + "BaseParam.xml";
               
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.划裂后切割道检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.划裂后切割道检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;
                Log.Error("方法:" + InspectMethType.划裂后切割道检测.ToString() + "_" + methName + "初始化失败");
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


        public AfterTheSplitCutPathBaseParam baseParam = new AfterTheSplitCutPathBaseParam();
        public AfterTheSplitCutPathInspectParam inspectParam = new AfterTheSplitCutPathInspectParam();
        public AfterTheSplitCutPathJudgeParam judgeParam = new AfterTheSplitCutPathJudgeParam();

  
        public InitStatus initStatus;
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_AfterTheSplitCutPath)
            {
                Meth_AfterTheSplitCutPath Meth = meth as Meth_AfterTheSplitCutPath;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_AfterTheSplitCutPath)
            {
                Meth_AfterTheSplitCutPath Meth = meth as Meth_AfterTheSplitCutPath;
                judgeParam = Meth.judgeParam;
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

        public override bool InitParam()
        {
            try
            {
                if (!base.InitParam())
                {
                    initStatus = InitStatus.方法检测参数文件不存在;
                    return false;
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(AfterTheSplitCutPathInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(AfterTheSplitCutPathBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(AfterTheSplitCutPathJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as AfterTheSplitCutPathInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as AfterTheSplitCutPathJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as AfterTheSplitCutPathBaseParam;
                        stream.Close();
                    }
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
                    if (inspectParam is AfterTheSplitCutPathInspectParam)
                    {
                        this.inspectParam = inspectParam as AfterTheSplitCutPathInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is AfterTheSplitCutPathJudgeParam)
                    {
                        this.judgeParam = judgeParam as AfterTheSplitCutPathJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is AfterTheSplitCutPathBaseParam)
                    {
                        this.baseParam = baseParam as AfterTheSplitCutPathBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(AfterTheSplitCutPathInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(AfterTheSplitCutPathJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(AfterTheSplitCutPathBaseParam));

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
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.划裂后切割道检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.划裂后切割道检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.划裂后切割道检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + InspectMethType.划裂后切割道检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);

                return false;
            }
        }
        #region old
        //public bool StartColorInspect(List<HObject> img, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    Inspect(img, matchResult, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
        //    return true;
        //}
        //private void Inspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)//待编写算法
        //{
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        DateTime dateTime1 = DateTime.Now;
        //        ///// <summary>
        //        ///// 检测参数
        //        ///// </summary>
        //        AfterTheSplitCutCryInspectedInfo cryInspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;


        //        HObject emptyRegion;
        //        HObject finalThresRegion;
        //        HObject tranRegion;
        //        HObject ClosingRegion;
        //        HObject Rectangle, RectangleRegion;
        //        HObject RectRegion;
        //        HObject DiffRegion;

        //        HObject defectJudgeRegion;
        //        HObject SelectRegion;
        //        HObject DifferRegion;
        //        HObject DifferRegion1;
        //        HObject DifferRegion2;
        //        HObject FillupRegion;
        //        HObject ConnectionRegion;
        //        HObject AreaRegion;
        //        HObject cropregion;
        //        HObject ThresRegion;
        //        HObject DilaRegion;

        //        HOperatorSet.GenEmptyRegion(out DilaRegion);
        //        HOperatorSet.GenEmptyRegion(out ThresRegion);
        //        HOperatorSet.GenEmptyRegion(out cropregion);
        //        HOperatorSet.GenEmptyRegion(out emptyRegion);
        //        HOperatorSet.GenEmptyObj(out SelectRegion);
        //        HOperatorSet.GenEmptyObj(out defectJudgeRegion);
        //        HOperatorSet.GenEmptyObj(out finalThresRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out ClosingRegion);
        //        HOperatorSet.GenEmptyObj(out Rectangle);
        //        HOperatorSet.GenEmptyObj(out RectangleRegion);
        //        HOperatorSet.GenEmptyObj(out DifferRegion);
        //        HOperatorSet.GenEmptyObj(out FillupRegion);
        //        HOperatorSet.GenEmptyObj(out ConnectionRegion);
        //        HOperatorSet.GenEmptyObj(out AreaRegion);
        //        HOperatorSet.GenEmptyObj(out RectRegion);
        //        HOperatorSet.GenEmptyObj(out DiffRegion);
        //        HOperatorSet.GenEmptyObj(out DifferRegion1);
        //        HOperatorSet.GenEmptyObj(out DifferRegion2);
        //        HTuple row1 = new HTuple(), col1 = new HTuple(), row2 = new HTuple(), col2 = new HTuple();
        //        HTuple ImageW = new HTuple(0), ImageH = new HTuple(0);
        //        HTuple isEqual = new HTuple();
        //        HTuple r1 = new HTuple(0), r2 = new HTuple(0), c1 = new HTuple(0), c2 = new HTuple(0);
        //        HTuple row = new HTuple(0), col = new HTuple(0), area = new HTuple(0);
        //        HTuple mean = new HTuple(0), devation = new HTuple(0);
        //        #endregion
        //        ImageW.Dispose(); ImageH.Dispose();
        //        HOperatorSet.GetImageSize(imgs[0], out ImageH, out ImageW);



        //        for (int i = 0; i < cryInspectMes.Count; i++)
        //        {
        //            DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
        //            try
        //            {
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectInfo_Thres.AddNodeDefect("原始晶粒区域", cryInspectMes[i].AffineRegion.Clone());
        //                }

        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

        //                //是否是第一次卡控
        //                finalThresRegion.Dispose();
        //                Point_Thresholding(imgs, cryInspectMes[i].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion, inspectParam.SingleGrayValue, inspectParam);

        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
        //                    if (isEqual.Length > 0 && isEqual != 1)
        //                    {
        //                        defectInfo_Thres.AddDefectRegion(finalThresRegion);
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                    else
        //                    {
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                    defectInfo_Thres.AddNodeDefect("阈值抓的目标区域", finalThresRegion.Clone());
        //                }
        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);

        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    tranRegion.Dispose();
        //                    FillupRegion.Dispose();
        //                    HOperatorSet.FillUp(finalThresRegion, out FillupRegion);
        //                    HOperatorSet.Connection(FillupRegion, out tranRegion);
        //                    defectJudgeRegion.Dispose();
        //                    if ((judgeParam.JudgeMode & 0x01) != 0)
        //                    {
        //                        HOperatorSet.SelectShape(tranRegion, out defectJudgeRegion, "area", "and", judgeParam.DefectFilterSizeMin, judgeParam.DefectFilterSizeMax);
        //                    }
        //                    else
        //                    {
        //                        defectJudgeRegion = tranRegion;
        //                    }

        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(defectJudgeRegion, emptyRegion, out isEqual);

        //                    if (isEqual.Length > 0 && isEqual != 1)
        //                    {



        //                        //if (runMode != RunMode.自动模式)
        //                        //{
        //                        //    HOperatorSet.Union2(inspectResult.AllInspectRegion, finalThresRegion, out inspectResult.AllInspectRegion);
        //                        //}
        //                        SelectRegion.Dispose();
        //                        HOperatorSet.SelectShapeStd(defectJudgeRegion, out SelectRegion, "max_area", 70);

        //                        if (runMode == RunMode.单颗模式)
        //                        {

        //                            defectInfo_Thres.AddNodeDefect("结果判定区域", SelectRegion.Clone());
        //                        }


        //                        cryInspectedInfo = new AfterTheSplitCutCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                        cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                        CalJudgeMes(SelectRegion, i, regionParam, ref cryInspectMes, ref cryInspectedInfo, runMode, defectMethInfo, commonDatas, cryInspectMes[i].AffineRegion, defectInfo_Thres);
        //                    }
        //                    else
        //                    {
        //                        cryInspectedInfo = new AfterTheSplitCutCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                        cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                        cryInspectedInfo.DefectAreaRation = 0;
        //                        cryInspectedInfo.DefectMaxArea = 0;
        //                        cryInspectedInfo.DefectNum = 0;
        //                        cryInspectedInfo.DefectLengthErrorSerious = 0;
        //                        cryInspectedInfo.DefectLengthErrorNum = 0;

        //                        cryInspectedInfo.DefectRectangleW = 0;
        //                        cryInspectedInfo.DefectRectangleH = 0;

        //                        cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
        //                    }



        //                }
        //                else
        //                {
        //                    cryInspectedInfo = new AfterTheSplitCutCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                    cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                    cryInspectedInfo.DefectAreaRation = 0;
        //                    cryInspectedInfo.DefectMaxArea = 0;
        //                    cryInspectedInfo.DefectNum = 0;
        //                    cryInspectedInfo.DefectLengthErrorSerious = 0;
        //                    cryInspectedInfo.DefectLengthErrorNum = 0;

        //                    cryInspectedInfo.DefectRectangleW = 0;
        //                    cryInspectedInfo.DefectRectangleH = 0;

        //                    cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
        //                }


        //                JudgeStatus(i, regionParam, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);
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
        //                    defectInfo_Thres.Dispose();
        //                }


        //            }
        //            catch (Exception ex)
        //            {
        //                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
        //                "999",
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType));

        //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                Log.Exception(ex);

        //            }
        //        }

        //        emptyRegion.Dispose();
        //        finalThresRegion.Dispose();
        //        tranRegion.Dispose();
        //        ClosingRegion.Dispose();
        //        Rectangle.Dispose();
        //        RectangleRegion.Dispose();

        //        defectJudgeRegion.Dispose();
        //        SelectRegion.Dispose();
        //        DifferRegion.Dispose();
        //        ConnectionRegion.Dispose();
        //        AreaRegion.Dispose();
        //        RectRegion.Dispose();
        //        DiffRegion.Dispose();
        //        DifferRegion1.Dispose();
        //        cropregion.Dispose();
        //        DifferRegion2.Dispose();
        //        DilaRegion.Dispose();

        //        row1.Dispose();
        //        col1.Dispose();
        //        row2.Dispose();
        //        col2.Dispose();
        //        ImageW.Dispose();
        //        ImageH.Dispose();
        //        isEqual.Dispose();
        //        r1.Dispose();
        //        r2.Dispose();
        //        c1.Dispose();
        //        c2.Dispose();
        //        row.Dispose();
        //        col.Dispose();
        //        area.Dispose();
        //        mean.Dispose();
        //        devation.Dispose();
        //        ThresRegion.Dispose();
        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //    }
        //}

        #endregion

        private void JudgeStatus(int CryIndex, RegionParam regionParam, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, ref AfterTheSplitCutCryInspectedInfo cryInspectedInfo)
        {
            int regionIndex = regionParam.RegionIndex;



            //第1位 判断瑕疵面积
            if ((judgeParam.JudgeMode & 0x02) != 0)
            {
                if (cryInspectedInfo.DefectMaxArea < judgeParam.DefectMinSize)
                {
                    //判为NG
                    cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    CryNG.瑕疵过小.ToString(),
                    baseParam.MethNGBin,
                    regionParam.RegionColor.ToArgb(),
                    commonDatas.CurrentResultDataType);
                    goto JudegeStatusEnd;
                }
                if (cryInspectedInfo.DefectMaxArea > judgeParam.DefectMaxSize)
                {
                    //判为NG
                    cryInspectMes[CryIndex].AddNGMes(commonDatas,
                    commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                    CryNG.瑕疵过大.ToString(),
                    baseParam.MethNGBin,
                    regionParam.RegionColor.ToArgb(),
                    commonDatas.CurrentResultDataType);
                    goto JudegeStatusEnd;
                }
            }
            if ((judgeParam.JudgeMode & 0x04) != 0)
                {
                    if (cryInspectedInfo.DefectRectangleW >= judgeParam.RectangleWMin && cryInspectedInfo.DefectRectangleW <= judgeParam.RectangleWMax)
                    {
                       cryInspectMes[CryIndex].AddNGMes(commonDatas,
                       commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                       CryNG.缺陷外接矩形长异常.ToString(),
                       baseParam.MethNGBin,
                       regionParam.RegionColor.ToArgb(),
                       commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }
                }
                if ((judgeParam.JudgeMode & 0x08) != 0)
                {
                    if (cryInspectedInfo.DefectRectangleH >= judgeParam.RectangleHMin && cryInspectedInfo.DefectRectangleH <= judgeParam.RectangleHMax)
                    {
                       cryInspectMes[CryIndex].AddNGMes(commonDatas,
                       commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                       CryNG.缺陷外接矩形宽异常.ToString(),
                       baseParam.MethNGBin,
                       regionParam.RegionColor.ToArgb(),
                       commonDatas.CurrentResultDataType);
                        goto JudegeStatusEnd;
                    }

                
            }

        JudegeStatusEnd:;

        }
        private InspectRunStatus CalJudgeMes(HObject defectRegion, int CryIndex, RegionParam regionParam, ref List<CryInspectMes> cryInspectMes, ref AfterTheSplitCutCryInspectedInfo cryInspectedInfo, RunMode runMode, DefectMethInfo defectMethInfo, CommonDatas commonDatas, HObject Affine, DefectInfo defectInfo_Thres)
        {
            HObject defectJudgeRegion;
            HObject tranRegion;
            HObject fillupRegion;
            HObject ClosingRegion;
            HObject SelectRegion;
            HObject DifferRegion;
            HOperatorSet.GenEmptyObj(out fillupRegion);
            HOperatorSet.GenEmptyObj(out defectJudgeRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);
            HOperatorSet.GenEmptyObj(out ClosingRegion);
            HOperatorSet.GenEmptyObj(out SelectRegion);
            HOperatorSet.GenEmptyObj(out DifferRegion);


            try
            {

                HTuple r1, c1, r2, c2;
                HOperatorSet.SmallestRectangle1(defectRegion, out r1, out c1, out r2, out c2);
                if (c1.Length == 1)
                {
                    double w = c2.D - c1.D;
                    double h = r2.D - r1.D;
                    double w1 = c1.D - c2.D;
                    double h1 = r1.D - r2.D;

                    cryInspectedInfo.DefectRectangleW = w > w1 ? w : w1;
                    cryInspectedInfo.DefectRectangleH = h > h1 ? h : h1;
                }
                HTuple hv_Area;
                HOperatorSet.RegionFeatures(defectRegion, "area", out hv_Area);
                if (hv_Area.Length == 1)
                    cryInspectedInfo.DefectMaxArea = hv_Area.D;



                r1.Dispose(); r2.Dispose();
                c1.Dispose(); c2.Dispose();
                hv_Area.Dispose();
            }
            catch (Exception ex)
            {
                cryInspectMes[CryIndex].Result = false;
                cryInspectMes[CryIndex].Bin = 999;
                cryInspectMes[CryIndex].CryNGLoca = CryNG.检测过程异常.ToString();
                cryInspectMes[CryIndex].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + "瑕疵数据计算异常_" + ex.ToString();
                cryInspectMes[CryIndex].NGRegionColor = regionParam.RegionColor.ToArgb();
            }

            defectJudgeRegion.Dispose();
            tranRegion.Dispose();
            fillupRegion.Dispose();
            ClosingRegion.Dispose();
            SelectRegion.Dispose();
            DifferRegion.Dispose();
            return InspectRunStatus.检测正常;
        }


        public bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes, out string classFlag)
        {
            analyzeMes = "";
            workMes = "";
            classFlag = "";
            return false;
        }

        public void StartDieInspect(List<HObject> globalImgs,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool  useTranImg = false)
        {
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                ///// <summary>
                ///// 检测参数
                ///// </summary>
                AfterTheSplitCutCryInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;


                HObject emptyRegion;
                HObject finalThresRegion;
                HObject tranRegion;
                HObject ClosingRegion;
                HObject Rectangle, RectangleRegion;
                HObject RectRegion;
                HObject DiffRegion;

                HObject defectJudgeRegion;
                HObject SelectRegion;
                HObject DifferRegion;
                HObject DifferRegion1;
                HObject DifferRegion2;
                HObject FillupRegion;
                HObject ConnectionRegion;
                HObject AreaRegion;
                HObject cropregion;
                HObject ThresRegion;
                HObject DilaRegion;

                HOperatorSet.GenEmptyRegion(out DilaRegion);
                HOperatorSet.GenEmptyRegion(out ThresRegion);
                HOperatorSet.GenEmptyRegion(out cropregion);
                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out SelectRegion);
                HOperatorSet.GenEmptyObj(out defectJudgeRegion);
                HOperatorSet.GenEmptyObj(out finalThresRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out ClosingRegion);
                HOperatorSet.GenEmptyObj(out Rectangle);
                HOperatorSet.GenEmptyObj(out RectangleRegion);
                HOperatorSet.GenEmptyObj(out DifferRegion);
                HOperatorSet.GenEmptyObj(out FillupRegion);
                HOperatorSet.GenEmptyObj(out ConnectionRegion);
                HOperatorSet.GenEmptyObj(out AreaRegion);
                HOperatorSet.GenEmptyObj(out RectRegion);
                HOperatorSet.GenEmptyObj(out DiffRegion);
                HOperatorSet.GenEmptyObj(out DifferRegion1);
                HOperatorSet.GenEmptyObj(out DifferRegion2);
                HTuple row1 = new HTuple(), col1 = new HTuple(), row2 = new HTuple(), col2 = new HTuple();
             
                HTuple isEqual = new HTuple();
                HTuple r1 = new HTuple(0), r2 = new HTuple(0), c1 = new HTuple(0), c2 = new HTuple(0);
                HTuple row = new HTuple(0), col = new HTuple(0), area = new HTuple(0);
                HTuple mean = new HTuple(0), devation = new HTuple(0);
                #endregion


                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;
                List<HObject> inspectImg;
                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    if (useTranImg)
                    {
                        inspectImg = cryInspectMes[i].TranCryImages;
                    }
                    else
                    {
                        inspectImg = cryInspectMes[i].CryImages[inspectItemIndex].CryImages;
                    }
                    DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
                    try
                    {
                        if (runMode == RunMode.单颗模式)
                        {
                            defectInfo_Thres.AddNodeDefect("原始晶粒区域", region);
                        }

                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                        //是否是第一次卡控
                        finalThresRegion.Dispose();
                        Point_Thresholding(inspectImg, region, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion, inspectParam.SingleGrayValue, inspectParam);

                        if (runMode == RunMode.单颗模式)
                        {
                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                defectInfo_Thres.AddDefectRegion(finalThresRegion);
                                defectMethInfo.defectInfos.Add(defectInfo_Thres);
                            }
                            else
                            {
                                defectMethInfo.defectInfos.Add(defectInfo_Thres);
                            }
                            defectInfo_Thres.AddNodeDefect("阈值抓的目标区域", finalThresRegion.Clone());
                        }
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);

                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            tranRegion.Dispose();
                            FillupRegion.Dispose();
                            HOperatorSet.FillUp(finalThresRegion, out FillupRegion);
                            HOperatorSet.Connection(FillupRegion, out tranRegion);
                            defectJudgeRegion.Dispose();
                            if ((judgeParam.JudgeMode & 0x01) != 0)
                            {
                                HOperatorSet.SelectShape(tranRegion, out defectJudgeRegion, "area", "and", judgeParam.DefectFilterSizeMin, judgeParam.DefectFilterSizeMax);
                            }
                            else
                            {
                                defectJudgeRegion = tranRegion;
                            }

                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(defectJudgeRegion, emptyRegion, out isEqual);

                            if (isEqual.Length > 0 && isEqual != 1)
                            {
                                SelectRegion.Dispose();
                                HOperatorSet.SelectShapeStd(defectJudgeRegion, out SelectRegion, "max_area", 70);

                                if (runMode == RunMode.单颗模式)
                                {
                                    defectInfo_Thres.AddNodeDefect("结果判定区域", SelectRegion.Clone());
                                }


                                cryInspectedInfo = new AfterTheSplitCutCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                                CalJudgeMes(SelectRegion, i, regionParam, ref cryInspectMes, ref cryInspectedInfo, runMode, defectMethInfo, commonDatas, region, defectInfo_Thres);
                            }
                            else
                            {
                                cryInspectedInfo = new AfterTheSplitCutCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                                cryInspectedInfo.DefectAreaRation = 0;
                                cryInspectedInfo.DefectMaxArea = 0;
                                cryInspectedInfo.DefectNum = 0;
                                cryInspectedInfo.DefectLengthErrorSerious = 0;
                                cryInspectedInfo.DefectLengthErrorNum = 0;

                                cryInspectedInfo.DefectRectangleW = 0;
                                cryInspectedInfo.DefectRectangleH = 0;

                                cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
                            }



                        }
                        else
                        {
                            cryInspectedInfo = new AfterTheSplitCutCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                            cryInspectedInfo.DefectAreaRation = 0;
                            cryInspectedInfo.DefectMaxArea = 0;
                            cryInspectedInfo.DefectNum = 0;
                            cryInspectedInfo.DefectLengthErrorSerious = 0;
                            cryInspectedInfo.DefectLengthErrorNum = 0;

                            cryInspectedInfo.DefectRectangleW = 0;
                            cryInspectedInfo.DefectRectangleH = 0;

                            cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
                        }


                        JudgeStatus(i, regionParam, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);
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
                            defectInfo_Thres.Dispose();
                        }


                    }
                    catch (Exception ex)
                    {
                        cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        999,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);

                    }
                }

                emptyRegion.Dispose();
                finalThresRegion.Dispose();
                tranRegion.Dispose();
                ClosingRegion.Dispose();
                Rectangle.Dispose();
                RectangleRegion.Dispose();

                defectJudgeRegion.Dispose();
                SelectRegion.Dispose();
                DifferRegion.Dispose();
                ConnectionRegion.Dispose();
                AreaRegion.Dispose();
                RectRegion.Dispose();
                DiffRegion.Dispose();
                DifferRegion1.Dispose();
                cropregion.Dispose();
                DifferRegion2.Dispose();
                DilaRegion.Dispose();

                row1.Dispose();
                col1.Dispose();
                row2.Dispose();
                col2.Dispose();
              
                isEqual.Dispose();
                r1.Dispose();
                r2.Dispose();
                c1.Dispose();
                c2.Dispose();
                row.Dispose();
                col.Dispose();
                area.Dispose();
                mean.Dispose();
                devation.Dispose();
                ThresRegion.Dispose();
                inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
            }
        }
    }
    public class AfterTheSplitCutPathBaseParam : BaseParam
    {

    }
   
    public class AfterTheSplitCutPathInspectParam : InspectParam
    {
  

        public bool SingleGrayValue = false;

        public double Row = 1;
        public double Col = 1;

        public double Closing = 0;

        public double InnerRect = 0;

        public double SmallRect = 0;

        public double GrayValue = 20;

    }
    //分析参数
    public class AfterTheSplitCutPathJudgeParam : JudgeParam
    {
        public int JudgeMode { get; set; }

        /// <summary>
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterSizeMax { get; set; } = 9999999999;
        public double DefectFilterSizeMin { get; set; } = 9;
        /// <summary>
        /// 瑕疵最小面积
        /// </summary>
        public double DefectMinSize { get; set; } = 0;

        /// <summary>
        /// 瑕疵最大面积
        /// </summary>
        public double DefectMaxSize { get; set; } = 200;

        //提取瑕疵的外接矩形W
        public double RectangleWMax { get; set; } = 50;

        public double RectangleWMin { get; set; } = 0;

        //提取瑕疵的外接矩形H
        public double RectangleHMax { get; set; } = 50;

        public double RectangleHMin { get; set; } = 0;


    }

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class AfterTheSplitCutCryInspectedInfo : CryInspectedInfo
    {
        public AfterTheSplitCutCryInspectedInfo(string dieTypeName, string dieName,  string regionName, string methsName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methsName, inspectMethType,color)
        {

        }

        /// <summary>
        /// 最大瑕疵面积
        /// </summary>
        [System.ComponentModel.DisplayName("最大瑕疵面积")]
        public double DefectMaxArea { get; set; } = 0;

        /// <summary>
        /// 瑕疵数量
        /// </summary>
        [System.ComponentModel.DisplayName("瑕疵数量")]
        public int DefectNum { get; set; } = 0;


        /// <summary>
        /// 瑕疵面积占该区域的比例
        /// </summary>
        [System.ComponentModel.DisplayName("瑕疵面积比例")]
        public double DefectAreaRation { get; set; } = 0;
        /// <summary>
        /// 瑕疵长度异常数目
        /// </summary>
        [System.ComponentModel.DisplayName("长度异常数目")]
        public double DefectLengthErrorNum { get; set; } = 0;
        /// <summary>
        /// 瑕疵严重异常长度
        /// </summary>
        [System.ComponentModel.DisplayName("长度严重异常数值")]
        public double DefectLengthErrorSerious { get; set; } = 0;

        /// <summary>
        /// 最小圆度
        /// </summary>
        [System.ComponentModel.DisplayName("最小圆度")]
        public double DefectMinCircularity { get; set; } = 0;
        /// <summary>
        /// 最多空洞数
        /// </summary>
        [System.ComponentModel.DisplayName("最多空洞数")]
        public double DefectMaxHoleNum { get; set; } = 0;

        [System.ComponentModel.DisplayName("最大宽度")]
        public double DefectRectangleW { get; set; } = 0;
        [System.ComponentModel.DisplayName("最大高度")]
        public double DefectRectangleH { get; set; } = 0;
        /// <summary>
        /// 骨骼线面积占比
        /// </summary>
        public double DefectMaxSkeleRation = -1;


    }
}
