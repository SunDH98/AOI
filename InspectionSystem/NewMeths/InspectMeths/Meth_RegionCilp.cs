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
    class Meth_RegionCilp :Re_Threshold, ICOTInspectMeth
    {
        public  Meth_RegionCilp(string regionDir, string methName):base(regionDir,methName, InspectMethType.检测区域分割)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.检测区域分割 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.检测区域分割 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.检测区域分割 + "_" + methName + "\\" + "BaseParam.xml";
                ClipRegionPath = regionDir + "\\" + InspectMethType.检测区域分割 + "_" + methName + "\\" + "ClipRegion.hobj";
              
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.检测区域分割;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.检测区域分割;
                    baseParam.MethName = methName;
                }
              
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.检测区域分割.ToString() + "_" + methName + "初始化失败");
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
        /// <summary>
        /// 切割区域的路径
        /// </summary>
        public string ClipRegionPath;

        public RegionClipBaseParam baseParam = new RegionClipBaseParam();
        public RegionClipInspectParam inspectParam = new RegionClipInspectParam();
        public RegionClipJudgeParam judgeParam = new RegionClipJudgeParam();

   

        public InitStatus initStatus;


        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_RegionCilp)
            {
                Meth_RegionCilp Meth = meth as Meth_RegionCilp;
                inspectParam = Meth.inspectParam;
                thresholdParams = Meth.thresholdParams;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_RegionCilp)
            {
                Meth_RegionCilp Meth = meth as Meth_RegionCilp;
                judgeParam = Meth.judgeParam;
            }
        }

        public bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes,out string classFlag)
        {
            analyzeMes = "方法未实现定义";
            workMes = "";
            classFlag = judgeParam.ClassFlag;
            return false;

        }
        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.检测区域分割 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.检测区域分割 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.检测区域分割 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                ClipRegionPath= newRegionPath + "\\" + InspectMethType.检测区域分割 + "_" + baseParam.MethName + "\\" + "ClipRegion.hobj";
                ThresParamFilePath = newRegionPath + "\\" + InspectMethType.检测区域分割 + "_" + baseParam.MethName + "\\" + "ThresholdParam.xml";
                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + InspectMethType.检测区域分割 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);

                return false;
            }
        }
        public InitStatus GetInitStatus()
        {
            return initStatus;
        }
        public BaseParam GetBaseParam()
        {
            return baseParam;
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
                XmlSerializer xsInspect = new XmlSerializer(typeof(RegionClipInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(RegionClipBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(RegionClipJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as RegionClipInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as RegionClipJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as RegionClipBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                if (File.Exists(ClipRegionPath))
                {
                    inspectParam.ClipRegion.GenEmptyObj();
                    HOperatorSet.ReadRegion(out inspectParam.ClipRegion, ClipRegionPath);
                }
                else
                {
                    HOperatorSet.GenEmptyObj(out inspectParam.ClipRegion);
                    initStatus = InitStatus.区域切割方法所需区域未定义或文件不存在;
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
                    if (inspectParam is RegionClipInspectParam)
                    {
                        this.inspectParam = inspectParam as RegionClipInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is RegionClipJudgeParam)
                    {
                        this.judgeParam = judgeParam as RegionClipJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is RegionClipBaseParam)
                    {
                        this.baseParam = baseParam as RegionClipBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(RegionClipInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(RegionClipJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(RegionClipBaseParam));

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

                if (this.inspectParam.ClipRegion != null)
                {
                    HOperatorSet.WriteRegion(this.inspectParam.ClipRegion, ClipRegionPath);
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
            inspectParam.ClipRegion.Dispose();
        }
        #endregion

        #region old
        //public bool StartColorInspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    Inspect(imgs, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
        //    return true;
        //}
        //private void Inspect(List<HObject> imgs, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{

        //    //启用分割
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        DateTime dateTime1 = DateTime.Now;
        //        InspectMethCommonData methCommonData;
        //        RegionClipInspectedInfo InspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject InspectRegion;
        //        HObject rotateInspectRegion;
        //        HObject tranRegion;
        //        HObject tranRegion2;
        //        HObject clipReigonAffine;
        //        HObject emptyRegion;

        //        HOperatorSet.GenEmptyObj(out InspectRegion);
        //        HOperatorSet.GenEmptyObj(out rotateInspectRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion2);
        //        HOperatorSet.GenEmptyObj(out clipReigonAffine);
        //        HOperatorSet.GenEmptyRegion(out emptyRegion);

        //        HTuple RotateHom2D = new HTuple(), oriRotateHom2D = new HTuple(), isEqual = new HTuple();
        //        #endregion

        //        string curInspectItemName = commonDatas.CurrentInspectItemName;
        //        string curInspectRegionName = commonDatas.CurrentInspectRegionName;


        //        //必须设置，不然当此矩形在图像边缘的时候，生成的矩形区域将被截断，不是一个完整的区域
        //        //HOperatorSet.SetSystem("clip_region", "false");

        //        for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
        //        {
        //            try
        //            {
        //                methCommonData = new InspectMethCommonData(baseParam.MethName);

        //                InspectedInfo = new RegionClipInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                InspectedInfo.RegionColor = regionParam.RegionColor;

        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

        //                DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
        //                InspectRegion.Dispose();
        //                //Thresholding(imgs,cryInspectMes[CryIndex].InspectRegionImg, cryInspectMes[CryIndex].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out InspectRegion);
        //                Thresholding(imgs, cryInspectMes[CryIndex].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out InspectRegion);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(InspectRegion, emptyRegion, out isEqual);
        //                    if (isEqual.Length > 0 && isEqual != 1)
        //                    {
        //                        defectInfo_Thres.AddDefectRegion(InspectRegion);
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                    else
        //                    {
        //                        defectMethInfo.defectInfos.Add(defectInfo_Thres);
        //                    }
        //                }
        //                //去除瑕疵边缘
        //                tranRegion2.Dispose();
        //                HOperatorSet.FillUp(InspectRegion, out tranRegion2);
        //                tranRegion.Dispose();
        //                HOperatorSet.ShapeTrans(tranRegion2, out tranRegion, "convex");
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("提取区域补全", tranRegion.Clone()));
        //                }
        //                tranRegion2.Dispose();
        //                HOperatorSet.OpeningRectangle1(tranRegion, out tranRegion2, inspectParam.FileterSize * 2 + 1, inspectParam.FileterSize * 2 + 1);
        //                tranRegion.Dispose();
        //                HOperatorSet.Intersection(InspectRegion, tranRegion2, out tranRegion);

        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("边缘过滤区域", tranRegion.Clone()));
        //                }
        //                InspectRegion.Dispose();
        //                HOperatorSet.ClosingRectangle1(tranRegion, out InspectRegion, inspectParam.ConnectSize * 2 + 1, inspectParam.ConnectSize * 2 + 1);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("连接后区域", InspectRegion.Clone()));
        //                }


        //                tranRegion.Dispose();
        //                HOperatorSet.Connection(InspectRegion, out tranRegion);
        //                InspectRegion.Dispose();
        //                HOperatorSet.SelectShape(tranRegion, out InspectRegion, (new HTuple("row")).TupleConcat("column"), "and",
        //                  (new HTuple(cryInspectMes[CryIndex].MatchRow - inspectParam.SearchSize)).TupleConcat(cryInspectMes[CryIndex].MatchColumn - inspectParam.SearchSize),
        //                  (new HTuple(cryInspectMes[CryIndex].MatchRow + inspectParam.SearchSize)).TupleConcat(cryInspectMes[CryIndex].MatchColumn + inspectParam.SearchSize));

        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(InspectRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    #region 有提取区域
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("选中区域", InspectRegion.Clone()));
        //                    }
        //                    tranRegion.Dispose();
        //                    HOperatorSet.FillUp(InspectRegion, out tranRegion);

        //                    if (inspectParam.IsDealRegion)
        //                    {
        //                        tranRegion2.Dispose();
        //                        HOperatorSet.ShapeTrans(tranRegion, out tranRegion2, "rectangle2");
        //                        HOperatorSet.ErosionCircle(tranRegion2, out rotateInspectRegion, 2);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("转换区域", rotateInspectRegion.Clone()));
        //                        }
        //                        tranRegion2.Dispose();
        //                        HOperatorSet.Difference(rotateInspectRegion, tranRegion, out tranRegion2);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("删减区域", tranRegion2.Clone()));
        //                        }
        //                        rotateInspectRegion.Dispose();
        //                        HOperatorSet.Connection(tranRegion2, out rotateInspectRegion);
        //                        tranRegion2.Dispose();
        //                        HOperatorSet.SelectShape(rotateInspectRegion, out tranRegion2, "area", "and", 100, 99999);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("存留区域", tranRegion2.Clone()));
        //                        }
        //                        rotateInspectRegion.Dispose();
        //                        HOperatorSet.Union2(tranRegion, tranRegion2, out rotateInspectRegion);

        //                        //计算转正角度
        //                        //RotateHom2D.Dispose();
        //                        //HOperatorSet.VectorAngleToRigid(cryInspectMes[CryIndex].MatchRow, cryInspectMes[CryIndex].MatchColumn, cryInspectMes[CryIndex].MatchPhi,
        //                        //                                cryInspectMes[CryIndex].MatchRow, cryInspectMes[CryIndex].MatchColumn, -(inspectResult.MatchLocalAngle), out RotateHom2D);
        //                        //rotateInspectRegion.Dispose();
        //                        //HOperatorSet.AffineTransRegion(tranRegion, out rotateInspectRegion, RotateHom2D, "nearest_neighbor");

        //                        //tranRegion.Dispose();
        //                        //HOperatorSet.DilationRectangle1(rotateInspectRegion, out tranRegion, inspectParam.EroWidthSize * 2, inspectParam.EroHeightSize * 2);
        //                        //rotateInspectRegion.Dispose();
        //                        //HOperatorSet.FillUp(tranRegion, out rotateInspectRegion);
        //                        //tranRegion.Dispose();
        //                        //HOperatorSet.ErosionRectangle1(rotateInspectRegion, out tranRegion, inspectParam.EroWidthSize * 2, inspectParam.EroHeightSize * 2);
        //                        //rotateInspectRegion.Dispose();
        //                        //HOperatorSet.Union1(tranRegion, out rotateInspectRegion);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("处理区域", rotateInspectRegion.Clone()));
        //                        }
        //                        //转回原角度
        //                        //RotateHom2D.Dispose();
        //                        //HOperatorSet.HomMat2dIdentity(out RotateHom2D);
        //                        //oriRotateHom2D.Dispose();
        //                        //HOperatorSet.HomMat2dRotate(RotateHom2D, inspectResult.CryInspectMes[CryIndex].MatchPhi, inspectResult.CryInspectMes[CryIndex].MatchRow, inspectResult.CryInspectMes[CryIndex].MatchColumn, out oriRotateHom2D);
        //                        //tranRegion.Dispose();
        //                        //HOperatorSet.AffineTransRegion(rotateInspectRegion, out tranRegion, oriRotateHom2D, "nearest_neighbor");
        //                    }
        //                    else
        //                    {
        //                        rotateInspectRegion.Dispose();
        //                        rotateInspectRegion = InspectRegion.Clone();
        //                    }

        //                    InspectRegion.Dispose();
        //                    HOperatorSet.FillUp(rotateInspectRegion, out InspectRegion);

        //                    clipReigonAffine.Dispose();
        //                    //仿射变换切割区
        //                    HOperatorSet.AffineTransRegion(inspectParam.ClipRegion, out clipReigonAffine, cryInspectMes[CryIndex].Homat2D, "nearest_neighbor");
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("剔除部分", clipReigonAffine.Clone()));
        //                    }
        //                    methCommonData.ClipRegion.Dispose();
        //                    HOperatorSet.Difference(InspectRegion, clipReigonAffine, out methCommonData.ClipRegion);

        //                    isEqual.Dispose();
        //                    HOperatorSet.TestEqualRegion(methCommonData.ClipRegion, emptyRegion, out isEqual);
        //                    if (isEqual.Length > 0 && isEqual == 1)
        //                    {
        //                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                        CryNG.区域切割提取不到区域.ToString(),
        //                        baseParam.MethNGBin,
        //                        regionParam.RegionColor.ToArgb(),
        //                        commonDatas.CurrentResultDataType));
        //                    }

        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("分割结果", methCommonData.ClipRegion.Clone()));
        //                    }
        //                    cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);

        //                    //返回当前晶粒对应的检测项，检测区域的公共数据对象
        //                    (commonDatas.cryCommonDatas[CryIndex].
        //                        inspectItemCommonDatas.Find(s => { return s.InspectItemName.Equals(curInspectItemName); })).
        //                        regionCommonDatas.Find(s => { return s.InspectRegionName.Equals(curInspectRegionName); }).inspectMethCommonDatas.Add(methCommonData);

        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                        if (defectRegion != null)
        //                        {
        //                            defectRegion.methInspectInfos.Add(defectMethInfo);
        //                        }
        //                    }
        //                    #endregion
        //                }
        //                else
        //                {
        //                    #region 没有提取到瑕疵
        //                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                    CryNG.区域切割提取不到区域.ToString(),
        //                    baseParam.MethNGBin,
        //                    regionParam.RegionColor.ToArgb(),
        //                    commonDatas.CurrentResultDataType));

        //                    methCommonData.ClipRegion.Dispose();
        //                    HOperatorSet.GenRectangle2(out methCommonData.ClipRegion, cryInspectMes[CryIndex].MatchRow, cryInspectMes[CryIndex].MatchColumn, inspectResult.MatchLocalAngle, regionParam.ImgWidth / 2, regionParam.ImgHeight / 2);
        //                    //返回当前晶粒对应的检测项，检测区域的公共数据对象
        //                    (commonDatas.cryCommonDatas[CryIndex].
        //                        inspectItemCommonDatas.Find(s => { return s.InspectItemName.Equals(curInspectItemName); })).
        //                        regionCommonDatas.Find(s => { return s.InspectRegionName.Equals(curInspectRegionName); }).inspectMethCommonDatas.Add(methCommonData);

        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                        if (defectRegion != null)
        //                        {
        //                            defectRegion.methInspectInfos.Add(defectMethInfo);
        //                        }
        //                    }
        //                    #endregion
        //                }
        //            }
        //            catch (Exception ex)
        //            {
        //                cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                cryInspectMes[CryIndex].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
        //                "999",
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType));

        //                methCommonData = new InspectMethCommonData(baseParam.MethName);
        //                methCommonData.ClipRegion.GenEmptyObj();
        //                string a = commonDatas.CurrentInspectItemName;
        //                string b = commonDatas.CurrentInspectRegionName;
        //                //返回当前晶粒对应的检测项，检测区域的公共数据对象
        //                (commonDatas.cryCommonDatas[CryIndex].
        //                    inspectItemCommonDatas.Find(s => { return s.InspectItemName.Equals(a); })).
        //                    regionCommonDatas.Find(s => { return s.InspectRegionName.Equals(b); }).inspectMethCommonDatas.Add(methCommonData);


        //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                Log.Exception(ex);

        //            }
        //        }

        //        #region 变量释放
        //        InspectRegion.Dispose();
        //        rotateInspectRegion.Dispose();
        //        tranRegion.Dispose();
        //        clipReigonAffine.Dispose();
        //        emptyRegion.Dispose();

        //        RotateHom2D.Dispose();
        //        oriRotateHom2D.Dispose();
        //        isEqual.Dispose();
        //        #endregion
        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //    }

        //}
        #endregion

        public void StartDieInspect(List<HObject> globalImgs,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            //启用分割
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                InspectMethCommonData methCommonData;
                RegionClipInspectedInfo InspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject InspectRegion;
                HObject rotateInspectRegion;
                HObject tranRegion;
                HObject tranRegion2;
                HObject clipReigonAffine;
                HObject emptyRegion;

                HOperatorSet.GenEmptyObj(out InspectRegion);
                HOperatorSet.GenEmptyObj(out rotateInspectRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out tranRegion2);
                HOperatorSet.GenEmptyObj(out clipReigonAffine);
                HOperatorSet.GenEmptyRegion(out emptyRegion);

                HTuple RotateHom2D = new HTuple(), oriRotateHom2D = new HTuple(), isEqual = new HTuple();
                #endregion

                string curInspectItemName = commonDatas.CurrentInspectItemName;
                string curInspectRegionName = commonDatas.CurrentInspectRegionName;
                string curInspectDieTypeName = commonDatas.CurrentInspectDieTypeName;
                string curInspectDieName = commonDatas.CurrentInspectDieName;
                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;


                List<HObject> inspectImg;
                //必须设置，不然当此矩形在图像边缘的时候，生成的矩形区域将被截断，不是一个完整的区域
                //HOperatorSet.SetSystem("clip_region", "false");

                commonDatas.AddCommonData(curInspectItemName, curInspectDieTypeName, curInspectDieName, curInspectRegionName);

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
                        methCommonData = new InspectMethCommonData(baseParam.MethName);

                        InspectedInfo = new RegionClipInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
      

                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                        DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
                        InspectRegion.Dispose();
                        Thresholding(inspectImg, region, defectInfo_Thres, runMode, regionParam.RegionName, out InspectRegion);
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
                        //去除瑕疵边缘
                        tranRegion2.Dispose();
                        HOperatorSet.FillUp(InspectRegion, out tranRegion2);
                        tranRegion.Dispose();
                        HOperatorSet.ShapeTrans(tranRegion2, out tranRegion, "convex");
                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("提取区域补全", tranRegion.Clone()));
                        }
                        tranRegion2.Dispose();
                        HOperatorSet.OpeningRectangle1(tranRegion, out tranRegion2, inspectParam.FileterSize * 2 + 1, inspectParam.FileterSize * 2 + 1);
                        tranRegion.Dispose();
                        HOperatorSet.Intersection(InspectRegion, tranRegion2, out tranRegion);

                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("边缘过滤区域", tranRegion.Clone()));
                        }
                        InspectRegion.Dispose();
                        HOperatorSet.ClosingRectangle1(tranRegion, out InspectRegion, inspectParam.ConnectSize * 2 + 1, inspectParam.ConnectSize * 2 + 1);
                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("连接后区域", InspectRegion.Clone()));
                        }


                        tranRegion.Dispose();
                        HOperatorSet.Connection(InspectRegion, out tranRegion);
                        InspectRegion.Dispose();
                        HOperatorSet.SelectShape(tranRegion, out InspectRegion, (new HTuple("row")).TupleConcat("column"), "and",
                          (new HTuple((regionParam.ImgHeight / 2) - inspectParam.SearchSize)).TupleConcat((regionParam.ImgWidth / 2) - inspectParam.SearchSize),
                          (new HTuple((regionParam.ImgHeight / 2) + inspectParam.SearchSize)).TupleConcat((regionParam.ImgWidth / 2) + inspectParam.SearchSize));

                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(InspectRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            #region 有提取区域
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("选中区域", InspectRegion.Clone()));
                            }
                            tranRegion.Dispose();
                            HOperatorSet.FillUp(InspectRegion, out tranRegion);

                            if (inspectParam.IsDealRegion)
                            {
                                tranRegion2.Dispose();
                                HOperatorSet.ShapeTrans(tranRegion, out tranRegion2, "rectangle2");
                                rotateInspectRegion.Dispose();
                                HOperatorSet.ErosionCircle(tranRegion2, out rotateInspectRegion, 2);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("转换区域", rotateInspectRegion.Clone()));
                                }
                                tranRegion2.Dispose();
                                HOperatorSet.Difference(rotateInspectRegion, tranRegion, out tranRegion2);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("删减区域", tranRegion2.Clone()));
                                }
                                rotateInspectRegion.Dispose();
                                HOperatorSet.Connection(tranRegion2, out rotateInspectRegion);
                                tranRegion2.Dispose();
                                HOperatorSet.SelectShape(rotateInspectRegion, out tranRegion2, "area", "and", 100, 9999999);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("存留区域", tranRegion2.Clone()));
                                }
                                rotateInspectRegion.Dispose();
                                HOperatorSet.Union2(tranRegion, tranRegion2, out rotateInspectRegion);

                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("处理区域", rotateInspectRegion.Clone()));
                                }
                               
                            }
                            else
                            {
                                rotateInspectRegion.Dispose();
                                rotateInspectRegion = InspectRegion.Clone();
                            }

                            InspectRegion.Dispose();
                            HOperatorSet.FillUp(rotateInspectRegion, out InspectRegion);

                        
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("剔除部分", inspectParam.ClipRegion.Clone()));
                            }
                            methCommonData.ClipRegion.Dispose();
                            HOperatorSet.Difference(InspectRegion, inspectParam.ClipRegion, out methCommonData.ClipRegion);

                            isEqual.Dispose();
                            HOperatorSet.TestEqualRegion(methCommonData.ClipRegion, emptyRegion, out isEqual);
                            if (isEqual.Length > 0 && isEqual == 1)
                            {
                                cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                CryNG.区域切割提取不到区域.ToString(),
                                baseParam.MethNGBin,
                                regionParam.RegionColor.ToArgb(),
                                commonDatas.CurrentResultDataType));
                            }

                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("分割结果", methCommonData.ClipRegion.Clone()));
                            }
                            cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);

                            //返回当前晶粒对应的检测项，检测区域的公共数据对象
                            (commonDatas.cryCommonDatas[CryIndex].
                                inspectItemCommonDatas.Find(s => { return s.InspectItemName.Equals(curInspectItemName); })).
                                dieTypeCommonDatas.Find(s => { return s.Name.Equals(curInspectDieTypeName); }).
                                inspectDieCommonDatas.Find(s=>s.Name.Equals(curInspectDieName)).
                                inspectRegionCommonDatas.Find(s=>s.InspectRegionName.Equals(curInspectRegionName)).
                                inspectMethCommonDatas.Add(methCommonData);
                           
                            #endregion
                        }
                        else
                        {
                            #region 没有提取到瑕疵
                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                            commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                            CryNG.区域切割提取不到区域.ToString(),
                            baseParam.MethNGBin,
                            regionParam.RegionColor.ToArgb(),
                            commonDatas.CurrentResultDataType));

                            methCommonData.ClipRegion.Dispose();
                            HOperatorSet.GenRectangle2(out methCommonData.ClipRegion, regionParam.ImgHeight / 2, regionParam.ImgWidth / 2, 0, regionParam.ImgWidth / 2, regionParam.ImgHeight / 2);
                            //返回当前晶粒对应的检测项，检测区域的公共数据对象
                            (commonDatas.cryCommonDatas[CryIndex].
                                 inspectItemCommonDatas.Find(s => { return s.InspectItemName.Equals(curInspectItemName); })).
                                 dieTypeCommonDatas.Find(s => { return s.Name.Equals(curInspectDieTypeName); }).
                                 inspectDieCommonDatas.Find(s => s.Name.Equals(curInspectDieName)).
                                 inspectRegionCommonDatas.Find(s => s.InspectRegionName.Equals(curInspectRegionName)).
                                 inspectMethCommonDatas.Add(methCommonData);

                            #endregion
                        }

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
                    }
                    catch (Exception ex)
                    {
                        cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        cryInspectMes[CryIndex].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        999,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);

                        methCommonData = new InspectMethCommonData(baseParam.MethName);
                        methCommonData.ClipRegion.GenEmptyObj();
                        string a = commonDatas.CurrentInspectItemName;
                        string b = commonDatas.CurrentInspectRegionName;
                        //返回当前晶粒对应的检测项，检测区域的公共数据对象
                        (commonDatas.cryCommonDatas[CryIndex].
                                 inspectItemCommonDatas.Find(s => { return s.InspectItemName.Equals(curInspectItemName); })).
                                 dieTypeCommonDatas.Find(s => { return s.Name.Equals(curInspectDieTypeName); }).
                                 inspectDieCommonDatas.Find(s => s.Name.Equals(curInspectDieName)).
                                 inspectRegionCommonDatas.Find(s => s.InspectRegionName.Equals(curInspectRegionName)).
                                 inspectMethCommonDatas.Add(methCommonData);


                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);

                    }
                }

                #region 变量释放
                InspectRegion.Dispose();
                rotateInspectRegion.Dispose();
                tranRegion.Dispose();
                tranRegion2.Dispose();
                clipReigonAffine.Dispose();
                emptyRegion.Dispose();

                RotateHom2D.Dispose();
                oriRotateHom2D.Dispose();
                isEqual.Dispose();
                #endregion
                inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
            }
        }
    }

    #region 方法参数
    public class RegionClipBaseParam : BaseParam
    {

    }
    public class RegionClipInspectParam : InspectParam
    {
        public RegionClipInspectParam()
        {
            HOperatorSet.GenEmptyObj(out ClipRegion);
        }
        public bool IsShowClipRegion=false;
      

        /// <summary>
        /// 边缘过滤大小
        /// </summary>
        [CategoryAttribute("区域预处理"), DisplayName("噪点去除大小")]
        public double FileterSize { get; set; } = 1;
        /// <summary>
        /// 区域接触大小
        /// </summary>
        [CategoryAttribute("区域预处理"), DisplayName("区域接触大小")]
        public double ConnectSize { get; set; } = 1;
        /// <summary>
        /// 区域落点范围
        /// </summary>
        [CategoryAttribute("区域预处理"), DisplayName("区域落点范围")]
        public double SearchSize { get; set; } = 15;

        [CategoryAttribute("提取区域再处理"), DisplayName("提取区域再处理")]
        public bool IsDealRegion { get; set; } = false;
        /// <summary>
        /// 提取区补全大小
        /// </summary>
        [CategoryAttribute("提取区域再处理"), DisplayName("区域补全大小")]
        public double FillUpSize { get; set; } = 1;

        /// <summary>
        /// 分割区域
        /// </summary>
        [XmlIgnore]
        public HObject ClipRegion;

    }
    public class RegionClipJudgeParam : JudgeParam
    {
        public int JudgeMode;

        public double CryMoreHeightLengthMin;
        public double CryMoreHeightLengthMax;
        public double CryMoreWidthLengthMin;
        public double CryMoreWidthLengthMax;

    }
    public class RegionClipInspectedInfo : CryInspectedInfo
    {
        public RegionClipInspectedInfo(string dieTypeName,string dieName, string regionName, string methName,InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methName, inspectMethType,color)
        {

        }
      

        public HObject clipRegion = new HObject();

    }
    #endregion
}
