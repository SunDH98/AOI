using HalconDotNet;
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
    //public enum CryLookType
    //{
    //    检测区域大小,
    //    提取线区域,
    //    初筛选线区域,
    //    磊缺圆,
    //    不查看
    //}
    //class Meth_CrystalLackOf :ICOTInspectMeth
    //{

    //    public Meth_CrystalLackOf(string regionDir,string methName)
    //    {
    //        try
    //        {
    //            InspectParamFilePath = regionDir + "\\" + InspectMethType.磊缺检测 + "_" + methName + "\\" + "InspectParam.xml";
    //            JudgeParamFilePath = regionDir + "\\" + InspectMethType.磊缺检测 + "_" + methName + "\\" + "JudgeParam.xml";
    //            BaseParamFilePath = regionDir + "\\" + InspectMethType.磊缺检测 + "_" + methName + "\\" + "BaseParam.xml";
           
    //            if (InitParam())
    //            {
    //                baseParam.MethType = InspectMethType.磊缺检测;
    //                baseParam.MethName = methName;
    //                initStatus = InitStatus.初始化完成;
    //            }
    //            else
    //            {
    //                baseParam.MethType = InspectMethType.磊缺检测;
    //                baseParam.MethName = methName;
    //            }
    //        }
    //        catch(Exception ex)
    //        {
    //            initStatus = InitStatus.检测方法初始化异常;

    //            Log.Error("方法:" + InspectMethType.磊缺检测.ToString() + "_" + methName + "初始化失败");
    //            Log.Exception(ex);

    //        }

    //    }

    //    /// <summary>
    //    /// 检测参数文件路径
    //    /// </summary>
    //    public string InspectParamFilePath;
    //    /// <summary>
    //    /// 判断参数文件路径
    //    /// </summary>
    //    public string JudgeParamFilePath;
    //    /// <summary>
    //    /// 基础参数文件路径
    //    /// </summary>
    //    public string BaseParamFilePath;

    //    /// <summary>
    //    /// 基础参数
    //    /// </summary>
    //    public CryStalLackOfBaseParam baseParam = new CryStalLackOfBaseParam();
    //    /// <summary>
    //    /// 检测参数
    //    /// </summary>
    //    public CryStalLackOfInspectParam inspectParam = new CryStalLackOfInspectParam();
    //    /// <summary>
    //    /// 判断参数
    //    /// </summary>
    //    public CryStalLackOfJudgeParam judgeParam = new CryStalLackOfJudgeParam();

    

    //    public InitStatus initStatus;


    //    #region 接口方法
    //    public bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes,out string classFlag)
    //    {
    //        analyzeMes = "";
    //        workMes = "";
    //        classFlag = judgeParam.ClassFlag;
    //        try
    //        {
    //            switch ((CrystalLackOfAnalyzeType)judgeParam.AnalyzeType)
    //            {
    //                case CrystalLackOfAnalyzeType.磊缺大小:
    //                    analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.CrystalLackOfAreaMin, judgeParam.CrystalLackOfAreaMax);
    //                    break;
    //                case CrystalLackOfAnalyzeType.磊缺数目:
    //                    analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.CrystalLackOfNumMin, judgeParam.CrystalLackOfNumMax);
    //                    break;
    //                default:
    //                    analyzeMes += "未定义数据类型";
    //                    break;
    //            }
    //            return true;
    //        }
    //        catch (Exception ex)
    //        {
    //            workMes += ex.Message;
    //            return false;
    //        }
    //    }
    //    public bool UpdateInspectMethPath(string newRegionPath)
    //    {
    //        try
    //        {
    //            InspectParamFilePath = newRegionPath + "\\" + InspectMethType.磊缺检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
    //            JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.磊缺检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
    //            BaseParamFilePath = newRegionPath + "\\" + InspectMethType.磊缺检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
    //            return true;
    //        }
    //        catch (Exception ex)
    //        {
    //            Log.Error("方法:" + InspectMethType.磊缺检测 + "_" + baseParam.MethName + "更新路径异常");
    //            Log.Exception(ex);

    //            return false;
    //        }
    //    }
    //    public InitStatus GetInitStatus()
    //    {
    //        return initStatus;
    //    }

      
    //    public bool StartColorInspect(List<HObject> img, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
    //    {
    //        Inspect(img, matchResult, regionParam, ref inspectResult, ref  cryInspectMes, ref commonDatas, runMode);
    //        return true;
    //    }
    //    public InspectParam GetInspectParam()
    //    {
    //        return inspectParam;
    //    }

    //    public JudgeParam GetJudgeParam()
    //    {
    //        return judgeParam;
    //    }

    //    public BaseParam GetBaseParam()
    //    {
    //        return baseParam;
    //    }
    //    public bool InitParam()
    //    {
    //        try
    //        {

    //            XmlSerializer xsInspect = new XmlSerializer(typeof(CryStalLackOfInspectParam));
    //            XmlSerializer xsBase = new XmlSerializer(typeof(CryStalLackOfBaseParam));
    //            XmlSerializer xsJudge = new XmlSerializer(typeof(CryStalLackOfJudgeParam));
    //            if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
    //            {
    //                Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
    //            }
    //            if (File.Exists(InspectParamFilePath))
    //            {
    //                using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
    //                {
    //                    inspectParam = xsInspect.Deserialize(stream) as CryStalLackOfInspectParam;
    //                    stream.Close();
    //                }
    //            }
    //            else
    //            {
    //                initStatus = InitStatus.方法检测参数文件不存在;
    //                return false;
    //            }
    //            if (File.Exists(JudgeParamFilePath))
    //            {
    //                using (Stream stream = new FileStream(JudgeParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
    //                {
    //                    judgeParam = xsJudge.Deserialize(stream) as CryStalLackOfJudgeParam;
    //                    stream.Close();
    //                }
    //            }
    //            else
    //            {
    //                initStatus = InitStatus.方法判断参数文件不存在;
    //                return false;
    //            }
    //            if (File.Exists(BaseParamFilePath))
    //            {
    //                using (Stream stream = new FileStream(BaseParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
    //                {
    //                    baseParam = xsBase.Deserialize(stream) as CryStalLackOfBaseParam;
    //                    stream.Close();
    //                }
    //            }
    //            else
    //            {
    //                initStatus = InitStatus.方法基础参数文件不存在;
    //                return false;
    //            }
    //            return true;
    //        }
    //        catch (Exception ex)
    //        {
    //            Log.Error("方法参数初始化异常");
    //            Log.Exception(ex);
    //            return false;
    //        }

    //    }

    //    public bool SaveParam(InspectParam inspectParam = null, JudgeParam judgeParam = null, BaseParam baseParam = null)
    //    {
    //        try
    //        {
    //            if (inspectParam != null)
    //            {
    //                if (inspectParam is BreakLineInspectParam)
    //                {
    //                    this.inspectParam = inspectParam as CryStalLackOfInspectParam;
    //                }
    //            }
    //            if (judgeParam != null)
    //            {
    //                if (judgeParam is BreakLineJudgeParam)
    //                {
    //                    this.judgeParam = judgeParam as CryStalLackOfJudgeParam;
    //                }
    //            }
    //            if (baseParam != null)
    //            {
    //                if (baseParam is BreakLineBaseParam)
    //                {
    //                    this.baseParam = baseParam as CryStalLackOfBaseParam;
    //                }
    //            }

    //            XmlSerializer xsInspect = new XmlSerializer(typeof(CryStalLackOfInspectParam));
    //            XmlSerializer xsJudge = new XmlSerializer(typeof(CryStalLackOfJudgeParam));
    //            XmlSerializer xsBase = new XmlSerializer(typeof(CryStalLackOfBaseParam));

    //            using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
    //            {
    //                xsInspect.Serialize(stream, this.inspectParam);
    //                stream.Close();
    //            }
    //            using (Stream stream = new FileStream(JudgeParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
    //            {

    //                xsJudge.Serialize(stream, this.judgeParam);
    //                stream.Close();
    //            }
    //            using (Stream stream = new FileStream(BaseParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
    //            {

    //                xsBase.Serialize(stream, this.baseParam);
    //                stream.Close();
    //            }
    //            return true;
    //        }
    //        catch (Exception ex)
    //        {
    //            Log.Error("方法参数保存异常");
    //            Log.Exception(ex);
    //            return false;
    //        }
    //    }
    //    public void DisposeData()
    //    {
           
    //    }
    //    #endregion

    //    public void Inspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
    //    {
          
    //        //有没有开启磊缺检测
    //        if ((inspectParam.FutionMode & 0x01) != 0)
    //        {
    //            #region 变量定义
    //            DateTime dateTime1 = DateTime.Now;
    //            CryLackOfInspectedInfo InspectedInfo;
    //            HObject inspectRegion;
    //            HObject thresRegion;
    //            HObject InspectImgReduced;
    //            HObject LineRegionXLD;
    //            HObject selectRegionXLD;
    //            HObject FitCircleRegionXLD;
    //            HObject inspectImage;
    //            HObject tranImg;
    //            HObject imgRegion;
    //            HObject tranRegion1;
    //            HObject emptyObj;
    //            HObject emptyRegion;


    //            HOperatorSet.GenEmptyRegion(out inspectRegion);
    //            HOperatorSet.GenEmptyObj(out thresRegion);
    //            HOperatorSet.GenEmptyObj(out InspectImgReduced);
    //            HOperatorSet.GenEmptyObj(out LineRegionXLD);
    //            HOperatorSet.GenEmptyObj(out selectRegionXLD);
    //            HOperatorSet.GenEmptyObj(out FitCircleRegionXLD);
    //            HOperatorSet.GenEmptyObj(out inspectImage);
    //            HOperatorSet.GenEmptyObj(out tranImg);
    //            HOperatorSet.GenEmptyObj(out imgRegion);
    //            HOperatorSet.GenEmptyObj(out tranRegion1);
    //            HOperatorSet.GenEmptyObj(out emptyObj);
    //            HOperatorSet.GenEmptyRegion(out emptyRegion);


    //            HTuple isEqual = new HTuple(), hv_RaTemp = new HTuple(), hv_RbTemp = new HTuple(), hv_PhiTemp = new HTuple();
    //            HTuple hv_CompactnessTemp = new HTuple(), hv_ConvenityTemp = new HTuple(), hv_LengthTemp = new HTuple(), Length = new HTuple();
    //            HTuple hv_DarkCrystalRa = new HTuple(), hv_DarkCrystalConvenity = new HTuple(), hv_DarkCrystalCompactness = new HTuple(), hv_DarkCrystalRb = new HTuple();
    //            HTuple hv_RaGreater = new HTuple(), hv_ConvenityGreater = new HTuple(), hv_CompactnessLess = new HTuple(), hv_RbGreater = new HTuple();
    //            HTuple hv_FinalBand = new HTuple(), hv_BAnd1 = new HTuple(), hv_BAnd2 = new HTuple();
    //            HTuple defectArea = new HTuple(), defectAreaMax = new HTuple();
    //            HTuple hv_regionIndex = new HTuple();
    //            HTuple fitRow = new HTuple(), fitColumn = new HTuple(), fitRadius = new HTuple(), fitStartPhi = new HTuple(), fitEndPhi = new HTuple(), fitPointOrder = new HTuple();
    //            HTuple hv_DarkCrystalRaMin = new HTuple(), hv_DarkCrystalRaMax = new HTuple(), hv_RaMinGreater = new HTuple(), hv_RaMaxLess = new HTuple();
    //            #endregion

    //            try
    //            {
    //                thresRegion.Dispose();
    //                HOperatorSet.Threshold(imgs[0], out thresRegion, inspectParam.TMin, inspectParam.TMax);
    //                imgRegion.Dispose();
    //                HOperatorSet.Threshold(imgs[0], out imgRegion, 0, 255);
    //                if (inspectParam.DilaSize > 0)
    //                {
    //                    tranRegion1.Dispose();
    //                    HOperatorSet.DilationCircle(thresRegion, out tranRegion1, inspectParam.DilaSize);
    //                    thresRegion.Dispose();
    //                    thresRegion = tranRegion1;
    //                }
    //                isEqual.Dispose();
    //                HOperatorSet.TestEqualRegion(thresRegion, emptyRegion, out isEqual);


    //                if (isEqual != 1)
    //                {
    //                    inspectRegion.Dispose();
    //                    HOperatorSet.Difference(imgRegion, thresRegion, out inspectRegion);
    //                    tranImg.Dispose();
    //                    HOperatorSet.ReduceDomain(imgs[0], inspectRegion, out tranImg);
    //                    inspectImage.Dispose();
    //                    HOperatorSet.GaussFilter(tranImg, out inspectImage, 3);
    //                }
    //                else
    //                {
    //                    inspectImage.Dispose();
    //                    HOperatorSet.GaussFilter(imgs[0], out inspectImage, 3);
    //                }

    //                #region 晶粒检测
    //                for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
    //                {
    //                    try
    //                    {
    //                        InspectedInfo = new CryLackOfInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
    //                        InspectedInfo.RegionColor = regionParam.RegionColor;
    //                        inspectRegion.Dispose();
    //                        if (inspectParam.EroSize > 0)
    //                        {
    //                            HOperatorSet.ErosionCircle(cryInspectMes[CryIndex].AffineRegion, out inspectRegion, inspectParam.EroSize);
    //                        }
    //                        else
    //                        {
    //                            inspectRegion = cryInspectMes[CryIndex].AffineRegion.Clone();
    //                        }


    //                        if (inspectParam.LackOfLookType == (int)CryLookType.检测区域大小)
    //                        {
    //                            if (runMode != RunMode.自动模式)
    //                            {
    //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, inspectRegion, out inspectResult.AllInspectRegion);
    //                            }
    //                        }
    //                        if (runMode == RunMode.单颗模式)
    //                        {
    //                            DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
    //                            if (defectRegion != null)
    //                            {
    //                                defectRegion.defectRegionInfos.Add(new DefectInfo(baseParam.MethName + "_检测区域", inspectRegion.Clone()));
    //                            }
    //                        }

    //                        InspectImgReduced.Dispose();
    //                        HOperatorSet.ReduceDomain(inspectImage, inspectRegion, out InspectImgReduced);
    //                        LineRegionXLD.Dispose();
    //                        HOperatorSet.LinesGauss(InspectImgReduced, out LineRegionXLD, inspectParam.Sigma, inspectParam.Low, inspectParam.Height, inspectParam.GetLinePolarity, "false", "bar-shaped", "false");




    //                        //显示提取线的区域
    //                        if (inspectParam.LackOfLookType == (int)CryLookType.提取线区域)
    //                        {
    //                            if (runMode != RunMode.自动模式)
    //                            {
    //                                HTuple lineNumber;
    //                                HOperatorSet.CountObj(LineRegionXLD, out lineNumber);
    //                                //显示面积使用

    //                                HObject reg = new HObject();
    //                                reg.GenEmptyObj();
    //                                HObject regPloy = new HObject();
    //                                regPloy.GenEmptyObj();
    //                                HObject reg1 = new HObject();
    //                                reg1.GenEmptyObj();
    //                                HTuple row, col, phi, len;

    //                                for (int i = 0; i < lineNumber; i++)
    //                                {
    //                                    HOperatorSet.SelectObj(LineRegionXLD, out reg, i + 1);
    //                                    HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                    HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                    HOperatorSet.GenRegionPolygon(out reg1, row, col);
    //                                    HOperatorSet.Union2(inspectResult.AllInspectRegion, reg1, out inspectResult.AllInspectRegion);
    //                                }
    //                            }
    //                        }
    //                        else
    //                        {
    //                            if (runMode == RunMode.单颗模式)
    //                            {
    //                                HTuple lineNumber;
    //                                HOperatorSet.CountObj(LineRegionXLD, out lineNumber);
    //                                //显示面积使用

    //                                HObject reg = new HObject();
    //                                reg.GenEmptyObj();
    //                                HObject regPloy = new HObject();
    //                                regPloy.GenEmptyObj();
    //                                HObject reg1 = new HObject();
    //                                reg1.GenEmptyObj();
    //                                HTuple row, col, phi, len;

    //                                for (int i = 0; i < lineNumber; i++)
    //                                {
    //                                    HOperatorSet.SelectObj(LineRegionXLD, out reg, i + 1);
    //                                    HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                    HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                    HOperatorSet.GenRegionPolygon(out reg1, row, col);
    //                                }

    //                                DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
    //                                if (defectRegion != null)
    //                                {
    //                                    defectRegion.defectRegionInfos.Add(new DefectInfo(baseParam.MethName + "_提取线区域", reg1.Clone()));
    //                                }
    //                            }
    //                        }

    //                        //太小的线段不需要
    //                        tranRegion1.Dispose();
    //                        HOperatorSet.SelectShapeXld(LineRegionXLD, out tranRegion1, "contlength", "and", inspectParam.FilterSizeMin, inspectParam.FilterSizeMax);
    //                        LineRegionXLD.Dispose();
    //                        HOperatorSet.UnionCotangentialContoursXld(tranRegion1, out LineRegionXLD, 0, 30, 0.785398, 25, 10, 2, "attr_forget");
    //                        isEqual.Dispose();
    //                        HOperatorSet.TestEqualObj(LineRegionXLD, emptyObj, out isEqual);
    //                        if (isEqual != 1)
    //                        {
    //                            hv_RaTemp.Dispose(); hv_RbTemp.Dispose(); hv_PhiTemp.Dispose();
    //                            HOperatorSet.EllipticAxisXld(LineRegionXLD, out hv_RaTemp, out hv_RbTemp, out hv_PhiTemp);
    //                            hv_CompactnessTemp.Dispose();
    //                            HOperatorSet.CompactnessXld(LineRegionXLD, out hv_CompactnessTemp);
    //                            hv_ConvenityTemp.Dispose();
    //                            HOperatorSet.ConvexityXld(LineRegionXLD, out hv_ConvenityTemp);
    //                            hv_LengthTemp.Dispose();
    //                            HOperatorSet.LengthXld(LineRegionXLD, out hv_LengthTemp);
    //                            Length.Dispose();
    //                            HOperatorSet.TupleLength(hv_LengthTemp, out Length);

    //                            hv_DarkCrystalRa.Dispose();
    //                            HOperatorSet.TupleGenConst(Length, inspectParam.Ra, out hv_DarkCrystalRa);
    //                            hv_DarkCrystalRb.Dispose();
    //                            HOperatorSet.TupleGenConst(Length, inspectParam.Rb, out hv_DarkCrystalRb);
    //                            hv_DarkCrystalConvenity.Dispose();
    //                            HOperatorSet.TupleGenConst(Length, inspectParam.Convenity, out hv_DarkCrystalConvenity);
    //                            hv_DarkCrystalCompactness.Dispose();
    //                            HOperatorSet.TupleGenConst(Length, inspectParam.Compactness, out hv_DarkCrystalCompactness);

    //                            //测试两个长度相同的元组，在同一索引下的元素是否大于，等于，小于另一个，true返回1，false返回0,返回同样长度的0，1,结果
    //                            hv_RaGreater.Dispose();
    //                            HOperatorSet.TupleGreaterElem(hv_RaTemp, hv_DarkCrystalRa, out hv_RaGreater);
    //                            hv_RbGreater.Dispose();
    //                            HOperatorSet.TupleGreaterElem(hv_RbTemp, hv_DarkCrystalRb, out hv_RbGreater);
    //                            hv_CompactnessLess.Dispose();
    //                            HOperatorSet.TupleLessElem(hv_CompactnessTemp, hv_DarkCrystalCompactness, out hv_CompactnessLess);
    //                            hv_ConvenityGreater.Dispose();
    //                            HOperatorSet.TupleGreaterElem(hv_ConvenityTemp, hv_DarkCrystalConvenity, out hv_ConvenityGreater);
    //                            hv_BAnd1.Dispose();
    //                            HOperatorSet.TupleBand(hv_RaGreater, hv_ConvenityGreater, out hv_BAnd1);
    //                            hv_BAnd2.Dispose();
    //                            HOperatorSet.TupleBand(hv_CompactnessLess, hv_RbGreater, out hv_BAnd2);
    //                            hv_FinalBand.Dispose();
    //                            HOperatorSet.TupleBand(hv_BAnd1, hv_BAnd2, out hv_FinalBand);
    //                            defectArea.Dispose();
    //                            HOperatorSet.TupleSelectMask(hv_LengthTemp, hv_FinalBand, out defectArea);

    //                            if (inspectParam.LackOfLookType == (int)CryLookType.初筛选线区域)
    //                            {
    //                                if (runMode != RunMode.自动模式)
    //                                {
    //                                    HTuple ind;
    //                                    HObject reg = new HObject();
    //                                    reg.GenEmptyObj();
    //                                    HObject regPloy = new HObject();
    //                                    regPloy.GenEmptyObj();
    //                                    HObject reg1 = new HObject();
    //                                    reg1.GenEmptyObj();
    //                                    HTuple row, col, phi, len;

    //                                    HOperatorSet.TupleFind(hv_FinalBand, 1, out ind);
    //                                    if (ind < 0 && ind.Length < 2)
    //                                    {

    //                                    }
    //                                    else
    //                                    {
    //                                        HOperatorSet.TupleAdd(ind, 1, out ind);

    //                                        for (int i = 0; i < ind.Length; i++)
    //                                        {
    //                                            HOperatorSet.SelectObj(LineRegionXLD, out reg, ind[i]);
    //                                            HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                            HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                            HOperatorSet.GenRegionPolygon(out reg1, row, col);
    //                                            HOperatorSet.Union2(inspectResult.AllInspectRegion, reg1, out inspectResult.AllInspectRegion);
    //                                        }
    //                                    }
    //                                }
    //                            }
    //                            else
    //                            {
    //                                if (runMode == RunMode.单颗模式)
    //                                {
    //                                    HTuple ind;
    //                                    HObject reg = new HObject();
    //                                    reg.GenEmptyObj();
    //                                    HObject regPloy = new HObject();
    //                                    regPloy.GenEmptyObj();
    //                                    HObject reg1 = new HObject();
    //                                    reg1.GenEmptyObj();
    //                                    HTuple row, col, phi, len;

    //                                    HOperatorSet.TupleFind(hv_FinalBand, 1, out ind);
    //                                    if (ind < 0 && ind.Length < 2)
    //                                    {

    //                                    }
    //                                    else
    //                                    {
    //                                        HOperatorSet.TupleAdd(ind, 1, out ind);

    //                                        for (int i = 0; i < ind.Length; i++)
    //                                        {
    //                                            HOperatorSet.SelectObj(LineRegionXLD, out reg, ind[i]);
    //                                            HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                            HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                            HOperatorSet.GenRegionPolygon(out reg1, row, col);

    //                                        }
    //                                    }

    //                                    DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
    //                                    if (defectRegion != null)
    //                                    {
    //                                        defectRegion.defectRegionInfos.Add(new DefectInfo(baseParam.MethName + "_初筛选线区域", reg1.Clone()));
    //                                    }
    //                                }
    //                            }

    //                            if (defectArea.Length > 0)
    //                            {
    //                                hv_regionIndex.Dispose();
    //                                hv_regionIndex = new HTuple();
    //                                for (int a = 0; a < hv_FinalBand.Length; a++)
    //                                {
    //                                    if (hv_FinalBand[a] != 0)
    //                                    {
    //                                        HTuple tranRegionIndex;
    //                                        HOperatorSet.TupleConcat(hv_regionIndex, a + 1, out tranRegionIndex);
    //                                        hv_regionIndex.Dispose();
    //                                        hv_regionIndex = tranRegionIndex;
    //                                    }
    //                                }

    //                                selectRegionXLD.Dispose();
    //                                HOperatorSet.SelectObj(LineRegionXLD, out selectRegionXLD, hv_regionIndex);
    //                                fitRow.Dispose(); fitColumn.Dispose(); fitRadius.Dispose(); fitStartPhi.Dispose(); fitEndPhi.Dispose(); fitPointOrder.Dispose();
    //                                HOperatorSet.FitCircleContourXld(selectRegionXLD, "algebraic", -1, 0, 0, 3, 2, out fitRow, out fitColumn, out fitRadius, out fitStartPhi, out fitEndPhi, out fitPointOrder);
    //                                FitCircleRegionXLD.Dispose();
    //                                HOperatorSet.GenCircleContourXld(out FitCircleRegionXLD, fitRow, fitColumn, fitRadius, 0, 6.28318, "positive", 1);
    //                                hv_RaTemp.Dispose(); hv_RbTemp.Dispose(); hv_PhiTemp.Dispose();
    //                                HOperatorSet.EllipticAxisXld(FitCircleRegionXLD, out hv_RaTemp, out hv_RbTemp, out hv_PhiTemp);
    //                                hv_LengthTemp.Dispose();
    //                                HOperatorSet.LengthXld(selectRegionXLD, out hv_LengthTemp);
    //                                Length.Dispose();
    //                                HOperatorSet.TupleLength(hv_RaTemp, out Length);

    //                                //判定参数
    //                                hv_DarkCrystalRaMin.Dispose();
    //                                HOperatorSet.TupleGenConst(Length, inspectParam.CrySizeMin, out hv_DarkCrystalRaMin);
    //                                hv_DarkCrystalRaMax.Dispose();
    //                                HOperatorSet.TupleGenConst(Length, inspectParam.CrySizeMax, out hv_DarkCrystalRaMax);

    //                                hv_RaMinGreater.Dispose(); hv_RaMaxLess.Dispose();
    //                                HOperatorSet.TupleGreaterElem(hv_RaTemp, hv_DarkCrystalRaMin, out hv_RaMinGreater);
    //                                HOperatorSet.TupleLessElem(hv_RaTemp, hv_DarkCrystalRaMax, out hv_RaMaxLess);
    //                                hv_FinalBand.Dispose();
    //                                HOperatorSet.TupleBand(hv_RaMinGreater, hv_RaMaxLess, out hv_FinalBand);

    //                                //在一样长度的元组中，在hv_AreaTemp中提取hv_BAnd元素为1的索引的元素
    //                                defectArea.Dispose();
    //                                HOperatorSet.TupleSelectMask(hv_RaTemp, hv_FinalBand, out defectArea);

    //                                if (inspectParam.LackOfLookType == (int)CryLookType.磊缺圆)
    //                                {
    //                                    if (runMode != RunMode.自动模式)
    //                                    {
    //                                        HTuple ind;
    //                                        HObject reg = new HObject();
    //                                        reg.GenEmptyObj();
    //                                        HObject regPloy = new HObject();
    //                                        regPloy.GenEmptyObj();
    //                                        HObject reg1 = new HObject();
    //                                        reg1.GenEmptyObj();
    //                                        HTuple row, col, phi, len;

    //                                        HOperatorSet.TupleFind(hv_FinalBand, 1, out ind);
    //                                        if (ind < 0 && ind.Length < 2)
    //                                        {

    //                                        }
    //                                        else
    //                                        {
    //                                            HOperatorSet.TupleAdd(ind, 1, out ind);

    //                                            for (int i = 0; i < ind.Length; i++)
    //                                            {
    //                                                HOperatorSet.SelectObj(LineRegionXLD, out reg, ind[i]);
    //                                                HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                                HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                                HOperatorSet.GenRegionPolygon(out reg1, row, col);
    //                                                HOperatorSet.Union2(inspectResult.AllInspectRegion, reg1, out inspectResult.AllInspectRegion);
    //                                                HOperatorSet.SelectObj(FitCircleRegionXLD, out reg, ind[i]);
    //                                                HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                                HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                                HOperatorSet.GenRegionPolygon(out reg1, row, col);
    //                                                HOperatorSet.Union2(inspectResult.AllInspectRegion, reg1, out inspectResult.AllInspectRegion);
    //                                            }
    //                                        }

    //                                    }

    //                                }
    //                                else
    //                                {
    //                                    if (runMode == RunMode.单颗模式)
    //                                    {
    //                                        HTuple ind;
    //                                        HObject reg = new HObject();
    //                                        reg.GenEmptyObj();
    //                                        HObject regPloy = new HObject();
    //                                        regPloy.GenEmptyObj();
    //                                        HObject reg1 = new HObject();
    //                                        reg1.GenEmptyObj();
    //                                        HTuple row, col, phi, len;

    //                                        HOperatorSet.TupleFind(hv_FinalBand, 1, out ind);
    //                                        if (ind < 0 && ind.Length < 2)
    //                                        {

    //                                        }
    //                                        else
    //                                        {
    //                                            HOperatorSet.TupleAdd(ind, 1, out ind);

    //                                            for (int i = 0; i < ind.Length; i++)
    //                                            {
    //                                                HOperatorSet.SelectObj(LineRegionXLD, out reg, ind[i]);
    //                                                HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                                HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                                HOperatorSet.GenRegionPolygon(out reg1, row, col);
    //                                                HOperatorSet.Union2(inspectResult.AllInspectRegion, reg1, out inspectResult.AllInspectRegion);
    //                                                HOperatorSet.SelectObj(FitCircleRegionXLD, out reg, ind[i]);
    //                                                HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                                HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                                HOperatorSet.GenRegionPolygon(out reg1, row, col);

    //                                            }
    //                                        }
    //                                        DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
    //                                        if (defectRegion != null)
    //                                        {
    //                                            defectRegion.defectRegionInfos.Add(new DefectInfo(baseParam.MethName + "_磊缺圆", reg1.Clone()));
    //                                        }
    //                                    }

    //                                }

    //                                if (defectArea.Length > 0)
    //                                {
    //                                    defectAreaMax.Dispose();
    //                                    HOperatorSet.TupleMax(defectArea, out defectAreaMax);
    //                                    InspectedInfo.LackOfArea = defectAreaMax;
    //                                }
    //                                else
    //                                {
    //                                    InspectedInfo.LackOfArea = 0;
    //                                }
    //                                InspectedInfo.LackOfNum = defectArea.Length;
    //                            }
    //                            else
    //                            {
    //                                InspectedInfo.LackOfArea = 0;
    //                                InspectedInfo.LackOfNum = 0;
    //                            }

    //                        }
    //                        else
    //                        {
    //                            InspectedInfo.LackOfArea = 0;
    //                            InspectedInfo.LackOfNum = 0;
    //                        }

    //                        cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);

    //                        #region 判断状态
    //                        //判断面积
    //                        if ((judgeParam.JudgeMode & 0x01) != 0)
    //                        {
    //                            if (judgeParam.JudgeDefectArea)
    //                            {
    //                                if (InspectedInfo.LackOfArea < judgeParam.CrystalLackOfAreaMax && InspectedInfo.LackOfArea > judgeParam.CrystalLackOfAreaMin)
    //                                {
    //                                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                                    CryNG.磊缺面积在设定范围内.ToString(),
    //                                    baseParam.MethNGBin,
    //                                    regionParam.RegionColor.ToArgb(),
    //                                    commonDatas.CurrentResultDataType));
    //                                    goto JudegeStatusEnd;
    //                                }
    //                            }
    //                            else
    //                            {
    //                                if (InspectedInfo.LackOfArea >= judgeParam.CrystalLackOfAreaMax)
    //                                {
    //                                    //判为NG
    //                                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                                    CryNG.磊缺面积过大.ToString(),
    //                                    baseParam.MethNGBin,
    //                                    regionParam.RegionColor.ToArgb(),
    //                                    commonDatas.CurrentResultDataType));
    //                                    goto JudegeStatusEnd;
    //                                }
    //                                else if (InspectedInfo.LackOfArea < judgeParam.CrystalLackOfAreaMin)
    //                                {
    //                                    //判为NG
    //                                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                                    CryNG.磊缺面积过小.ToString(),
    //                                    baseParam.MethNGBin,
    //                                    regionParam.RegionColor.ToArgb(),
    //                                    commonDatas.CurrentResultDataType));
    //                                    goto JudegeStatusEnd;
    //                                }
    //                            }
                              

    //                        }

    //                        if ((judgeParam.JudgeMode & 0x02) != 0)
    //                        {
    //                            if (judgeParam.JudgeDefectArea)
    //                            {
    //                                if (InspectedInfo.LackOfNum < judgeParam.CrystalLackOfNumMax && InspectedInfo.LackOfNum > judgeParam.CrystalLackOfNumMin)
    //                                {
    //                                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                                    CryNG.磊缺数量在设定范围内.ToString(),
    //                                    baseParam.MethNGBin,
    //                                    regionParam.RegionColor.ToArgb(),
    //                                    commonDatas.CurrentResultDataType));
    //                                    goto JudegeStatusEnd;
    //                                }
    //                            }
    //                            else
    //                            {
    //                                if (InspectedInfo.LackOfNum >= judgeParam.CrystalLackOfNumMax)
    //                                {
    //                                    //判为NG
    //                                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                                    CryNG.磊缺数量过多.ToString(),
    //                                    baseParam.MethNGBin,
    //                                    regionParam.RegionColor.ToArgb(),
    //                                    commonDatas.CurrentResultDataType));
    //                                    goto JudegeStatusEnd;

    //                                }
    //                                else if (InspectedInfo.LackOfNum < judgeParam.CrystalLackOfNumMin)
    //                                {
    //                                    //判为NG
    //                                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                                    CryNG.磊缺数量过少.ToString(),
    //                                    baseParam.MethNGBin,
    //                                    regionParam.RegionColor.ToArgb(),
    //                                    commonDatas.CurrentResultDataType));
    //                                    goto JudegeStatusEnd;
    //                                }
    //                            }
                             
    //                        }
    //                    #endregion
    //                    JudegeStatusEnd:;

    //                    }
    //                    catch (Exception ex)
    //                    {
    //                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
    //                        "999",
    //                        regionParam.RegionColor.ToArgb(),
    //                        commonDatas.CurrentResultDataType));

    //                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
    //                        Log.Exception(ex);

    //                    }

    //                }


    //                #endregion
    //            }
    //            catch (Exception ex)
    //            {
    //                for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
    //                {
    //                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                    CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
    //                    "999",
    //                    regionParam.RegionColor.ToArgb(),
    //                    commonDatas.CurrentResultDataType));
    //                }

    //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
    //                Log.Exception(ex);

    //            }
    //            finally
    //            {
    //                #region 变量释放  
    //                inspectRegion.Dispose();
    //                thresRegion.Dispose();
    //                InspectImgReduced.Dispose();
    //                LineRegionXLD.Dispose();
    //                selectRegionXLD.Dispose();
    //                FitCircleRegionXLD.Dispose();
    //                inspectImage.Dispose();
    //                tranImg.Dispose();
    //                imgRegion.Dispose();
    //                tranRegion1.Dispose();
    //                emptyObj.Dispose();
    //                emptyRegion.Dispose();

 

    //                isEqual.Dispose();
    //                hv_RaTemp.Dispose();
    //                hv_RbTemp.Dispose();
    //                hv_PhiTemp.Dispose();
    //                hv_CompactnessTemp.Dispose();
    //                hv_ConvenityTemp.Dispose();
    //                hv_LengthTemp.Dispose();
    //                Length.Dispose();
    //                hv_DarkCrystalRa.Dispose();
    //                hv_DarkCrystalConvenity.Dispose();
    //                hv_DarkCrystalCompactness.Dispose();
    //                hv_DarkCrystalRb.Dispose();
    //                hv_RaGreater.Dispose();
    //                hv_ConvenityGreater.Dispose();
    //                hv_CompactnessLess.Dispose();
    //                hv_RbGreater.Dispose();
    //                hv_FinalBand.Dispose();
    //                hv_BAnd1.Dispose();
    //                hv_BAnd2.Dispose();
    //                defectArea.Dispose();
    //                defectAreaMax.Dispose();
    //                hv_regionIndex.Dispose();
    //                fitRow.Dispose();
    //                fitColumn.Dispose();
    //                fitRadius.Dispose();
    //                fitStartPhi.Dispose();
    //                fitEndPhi.Dispose();
    //                fitPointOrder.Dispose();
    //                hv_DarkCrystalRaMin.Dispose();
    //                hv_DarkCrystalRaMax.Dispose();
    //                hv_RaMinGreater.Dispose();
    //                hv_RaMaxLess.Dispose();
    //                #endregion
    //                inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
    //            }

    //        }
           
    //    }

    //    public void StartDieInspect(HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, List<HObject> imgs = null)
    //    {
    //        //有没有开启磊缺检测
    //        if ((inspectParam.FutionMode & 0x01) != 0)
    //        {
    //            #region 变量定义
    //            DateTime dateTime1 = DateTime.Now;
    //            CryLackOfInspectedInfo InspectedInfo;
    //            HObject inspectRegion;
    //            HObject thresRegion;
    //            HObject InspectImgReduced;
    //            HObject LineRegionXLD;
    //            HObject selectRegionXLD;
    //            HObject FitCircleRegionXLD;
    //            HObject inspectImage;
    //            HObject tranImg;
    //            HObject imgRegion;
    //            HObject tranRegion1;
    //            HObject emptyObj;
    //            HObject emptyRegion;


    //            HOperatorSet.GenEmptyRegion(out inspectRegion);
    //            HOperatorSet.GenEmptyObj(out thresRegion);
    //            HOperatorSet.GenEmptyObj(out InspectImgReduced);
    //            HOperatorSet.GenEmptyObj(out LineRegionXLD);
    //            HOperatorSet.GenEmptyObj(out selectRegionXLD);
    //            HOperatorSet.GenEmptyObj(out FitCircleRegionXLD);
    //            HOperatorSet.GenEmptyObj(out inspectImage);
    //            HOperatorSet.GenEmptyObj(out tranImg);
    //            HOperatorSet.GenEmptyObj(out imgRegion);
    //            HOperatorSet.GenEmptyObj(out tranRegion1);
    //            HOperatorSet.GenEmptyObj(out emptyObj);
    //            HOperatorSet.GenEmptyRegion(out emptyRegion);


    //            HTuple isEqual = new HTuple(), hv_RaTemp = new HTuple(), hv_RbTemp = new HTuple(), hv_PhiTemp = new HTuple();
    //            HTuple hv_CompactnessTemp = new HTuple(), hv_ConvenityTemp = new HTuple(), hv_LengthTemp = new HTuple(), Length = new HTuple();
    //            HTuple hv_DarkCrystalRa = new HTuple(), hv_DarkCrystalConvenity = new HTuple(), hv_DarkCrystalCompactness = new HTuple(), hv_DarkCrystalRb = new HTuple();
    //            HTuple hv_RaGreater = new HTuple(), hv_ConvenityGreater = new HTuple(), hv_CompactnessLess = new HTuple(), hv_RbGreater = new HTuple();
    //            HTuple hv_FinalBand = new HTuple(), hv_BAnd1 = new HTuple(), hv_BAnd2 = new HTuple();
    //            HTuple defectArea = new HTuple(), defectAreaMax = new HTuple();
    //            HTuple hv_regionIndex = new HTuple();
    //            HTuple fitRow = new HTuple(), fitColumn = new HTuple(), fitRadius = new HTuple(), fitStartPhi = new HTuple(), fitEndPhi = new HTuple(), fitPointOrder = new HTuple();
    //            HTuple hv_DarkCrystalRaMin = new HTuple(), hv_DarkCrystalRaMax = new HTuple(), hv_RaMinGreater = new HTuple(), hv_RaMaxLess = new HTuple();
    //            #endregion

    //            try
    //            {
    //                thresRegion.Dispose();
    //                HOperatorSet.Threshold(imgs[0], out thresRegion, inspectParam.TMin, inspectParam.TMax);
    //                imgRegion.Dispose();
    //                HOperatorSet.Threshold(imgs[0], out imgRegion, 0, 255);
    //                if (inspectParam.DilaSize > 0)
    //                {
    //                    tranRegion1.Dispose();
    //                    HOperatorSet.DilationCircle(thresRegion, out tranRegion1, inspectParam.DilaSize);
    //                    thresRegion.Dispose();
    //                    thresRegion = tranRegion1;
    //                }
    //                isEqual.Dispose();
    //                HOperatorSet.TestEqualRegion(thresRegion, emptyRegion, out isEqual);


    //                if (isEqual != 1)
    //                {
    //                    inspectRegion.Dispose();
    //                    HOperatorSet.Difference(imgRegion, thresRegion, out inspectRegion);
    //                    tranImg.Dispose();
    //                    HOperatorSet.ReduceDomain(imgs[0], inspectRegion, out tranImg);
    //                    inspectImage.Dispose();
    //                    HOperatorSet.GaussFilter(tranImg, out inspectImage, 3);
    //                }
    //                else
    //                {
    //                    inspectImage.Dispose();
    //                    HOperatorSet.GaussFilter(imgs[0], out inspectImage, 3);
    //                }

    //                #region 晶粒检测
    //                for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
    //                {
    //                    try
    //                    {
    //                        InspectedInfo = new CryLackOfInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
    //                        InspectedInfo.RegionColor = regionParam.RegionColor;
    //                        inspectRegion.Dispose();
    //                        if (inspectParam.EroSize > 0)
    //                        {
    //                            HOperatorSet.ErosionCircle(cryInspectMes[CryIndex].AffineRegion, out inspectRegion, inspectParam.EroSize);
    //                        }
    //                        else
    //                        {
    //                            inspectRegion = cryInspectMes[CryIndex].AffineRegion.Clone();
    //                        }


    //                        if (inspectParam.LackOfLookType == (int)CryLookType.检测区域大小)
    //                        {
    //                            if (runMode != RunMode.自动模式)
    //                            {
    //                                HOperatorSet.Union2(inspectResult.AllInspectRegion, inspectRegion, out inspectResult.AllInspectRegion);
    //                            }
    //                        }
    //                        if (runMode == RunMode.单颗模式)
    //                        {
    //                            DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
    //                            if (defectRegion != null)
    //                            {
    //                                defectRegion.defectRegionInfos.Add(new DefectInfo(baseParam.MethName + "_检测区域", inspectRegion.Clone()));
    //                            }
    //                        }

    //                        InspectImgReduced.Dispose();
    //                        HOperatorSet.ReduceDomain(inspectImage, inspectRegion, out InspectImgReduced);
    //                        LineRegionXLD.Dispose();
    //                        HOperatorSet.LinesGauss(InspectImgReduced, out LineRegionXLD, inspectParam.Sigma, inspectParam.Low, inspectParam.Height, inspectParam.GetLinePolarity, "false", "bar-shaped", "false");




    //                        //显示提取线的区域
    //                        if (inspectParam.LackOfLookType == (int)CryLookType.提取线区域)
    //                        {
    //                            if (runMode != RunMode.自动模式)
    //                            {
    //                                HTuple lineNumber;
    //                                HOperatorSet.CountObj(LineRegionXLD, out lineNumber);
    //                                //显示面积使用

    //                                HObject reg = new HObject();
    //                                reg.GenEmptyObj();
    //                                HObject regPloy = new HObject();
    //                                regPloy.GenEmptyObj();
    //                                HObject reg1 = new HObject();
    //                                reg1.GenEmptyObj();
    //                                HTuple row, col, phi, len;

    //                                for (int i = 0; i < lineNumber; i++)
    //                                {
    //                                    HOperatorSet.SelectObj(LineRegionXLD, out reg, i + 1);
    //                                    HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                    HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                    HOperatorSet.GenRegionPolygon(out reg1, row, col);
    //                                    HOperatorSet.Union2(inspectResult.AllInspectRegion, reg1, out inspectResult.AllInspectRegion);
    //                                }
    //                            }
    //                        }
    //                        else
    //                        {
    //                            if (runMode == RunMode.单颗模式)
    //                            {
    //                                HTuple lineNumber;
    //                                HOperatorSet.CountObj(LineRegionXLD, out lineNumber);
    //                                //显示面积使用

    //                                HObject reg = new HObject();
    //                                reg.GenEmptyObj();
    //                                HObject regPloy = new HObject();
    //                                regPloy.GenEmptyObj();
    //                                HObject reg1 = new HObject();
    //                                reg1.GenEmptyObj();
    //                                HTuple row, col, phi, len;

    //                                for (int i = 0; i < lineNumber; i++)
    //                                {
    //                                    HOperatorSet.SelectObj(LineRegionXLD, out reg, i + 1);
    //                                    HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                    HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                    HOperatorSet.GenRegionPolygon(out reg1, row, col);
    //                                }

    //                                DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
    //                                if (defectRegion != null)
    //                                {
    //                                    defectRegion.defectRegionInfos.Add(new DefectInfo(baseParam.MethName + "_提取线区域", reg1.Clone()));
    //                                }
    //                            }
    //                        }

    //                        //太小的线段不需要
    //                        tranRegion1.Dispose();
    //                        HOperatorSet.SelectShapeXld(LineRegionXLD, out tranRegion1, "contlength", "and", inspectParam.FilterSizeMin, inspectParam.FilterSizeMax);
    //                        LineRegionXLD.Dispose();
    //                        HOperatorSet.UnionCotangentialContoursXld(tranRegion1, out LineRegionXLD, 0, 30, 0.785398, 25, 10, 2, "attr_forget");
    //                        isEqual.Dispose();
    //                        HOperatorSet.TestEqualObj(LineRegionXLD, emptyObj, out isEqual);
    //                        if (isEqual != 1)
    //                        {
    //                            hv_RaTemp.Dispose(); hv_RbTemp.Dispose(); hv_PhiTemp.Dispose();
    //                            HOperatorSet.EllipticAxisXld(LineRegionXLD, out hv_RaTemp, out hv_RbTemp, out hv_PhiTemp);
    //                            hv_CompactnessTemp.Dispose();
    //                            HOperatorSet.CompactnessXld(LineRegionXLD, out hv_CompactnessTemp);
    //                            hv_ConvenityTemp.Dispose();
    //                            HOperatorSet.ConvexityXld(LineRegionXLD, out hv_ConvenityTemp);
    //                            hv_LengthTemp.Dispose();
    //                            HOperatorSet.LengthXld(LineRegionXLD, out hv_LengthTemp);
    //                            Length.Dispose();
    //                            HOperatorSet.TupleLength(hv_LengthTemp, out Length);

    //                            hv_DarkCrystalRa.Dispose();
    //                            HOperatorSet.TupleGenConst(Length, inspectParam.Ra, out hv_DarkCrystalRa);
    //                            hv_DarkCrystalRb.Dispose();
    //                            HOperatorSet.TupleGenConst(Length, inspectParam.Rb, out hv_DarkCrystalRb);
    //                            hv_DarkCrystalConvenity.Dispose();
    //                            HOperatorSet.TupleGenConst(Length, inspectParam.Convenity, out hv_DarkCrystalConvenity);
    //                            hv_DarkCrystalCompactness.Dispose();
    //                            HOperatorSet.TupleGenConst(Length, inspectParam.Compactness, out hv_DarkCrystalCompactness);

    //                            //测试两个长度相同的元组，在同一索引下的元素是否大于，等于，小于另一个，true返回1，false返回0,返回同样长度的0，1,结果
    //                            hv_RaGreater.Dispose();
    //                            HOperatorSet.TupleGreaterElem(hv_RaTemp, hv_DarkCrystalRa, out hv_RaGreater);
    //                            hv_RbGreater.Dispose();
    //                            HOperatorSet.TupleGreaterElem(hv_RbTemp, hv_DarkCrystalRb, out hv_RbGreater);
    //                            hv_CompactnessLess.Dispose();
    //                            HOperatorSet.TupleLessElem(hv_CompactnessTemp, hv_DarkCrystalCompactness, out hv_CompactnessLess);
    //                            hv_ConvenityGreater.Dispose();
    //                            HOperatorSet.TupleGreaterElem(hv_ConvenityTemp, hv_DarkCrystalConvenity, out hv_ConvenityGreater);
    //                            hv_BAnd1.Dispose();
    //                            HOperatorSet.TupleBand(hv_RaGreater, hv_ConvenityGreater, out hv_BAnd1);
    //                            hv_BAnd2.Dispose();
    //                            HOperatorSet.TupleBand(hv_CompactnessLess, hv_RbGreater, out hv_BAnd2);
    //                            hv_FinalBand.Dispose();
    //                            HOperatorSet.TupleBand(hv_BAnd1, hv_BAnd2, out hv_FinalBand);
    //                            defectArea.Dispose();
    //                            HOperatorSet.TupleSelectMask(hv_LengthTemp, hv_FinalBand, out defectArea);

    //                            if (inspectParam.LackOfLookType == (int)CryLookType.初筛选线区域)
    //                            {
    //                                if (runMode != RunMode.自动模式)
    //                                {
    //                                    HTuple ind;
    //                                    HObject reg = new HObject();
    //                                    reg.GenEmptyObj();
    //                                    HObject regPloy = new HObject();
    //                                    regPloy.GenEmptyObj();
    //                                    HObject reg1 = new HObject();
    //                                    reg1.GenEmptyObj();
    //                                    HTuple row, col, phi, len;

    //                                    HOperatorSet.TupleFind(hv_FinalBand, 1, out ind);
    //                                    if (ind < 0 && ind.Length < 2)
    //                                    {

    //                                    }
    //                                    else
    //                                    {
    //                                        HOperatorSet.TupleAdd(ind, 1, out ind);

    //                                        for (int i = 0; i < ind.Length; i++)
    //                                        {
    //                                            HOperatorSet.SelectObj(LineRegionXLD, out reg, ind[i]);
    //                                            HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                            HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                            HOperatorSet.GenRegionPolygon(out reg1, row, col);
    //                                            HOperatorSet.Union2(inspectResult.AllInspectRegion, reg1, out inspectResult.AllInspectRegion);
    //                                        }
    //                                    }
    //                                }
    //                            }
    //                            else
    //                            {
    //                                if (runMode == RunMode.单颗模式)
    //                                {
    //                                    HTuple ind;
    //                                    HObject reg = new HObject();
    //                                    reg.GenEmptyObj();
    //                                    HObject regPloy = new HObject();
    //                                    regPloy.GenEmptyObj();
    //                                    HObject reg1 = new HObject();
    //                                    reg1.GenEmptyObj();
    //                                    HTuple row, col, phi, len;

    //                                    HOperatorSet.TupleFind(hv_FinalBand, 1, out ind);
    //                                    if (ind < 0 && ind.Length < 2)
    //                                    {

    //                                    }
    //                                    else
    //                                    {
    //                                        HOperatorSet.TupleAdd(ind, 1, out ind);

    //                                        for (int i = 0; i < ind.Length; i++)
    //                                        {
    //                                            HOperatorSet.SelectObj(LineRegionXLD, out reg, ind[i]);
    //                                            HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                            HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                            HOperatorSet.GenRegionPolygon(out reg1, row, col);

    //                                        }
    //                                    }

    //                                    DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
    //                                    if (defectRegion != null)
    //                                    {
    //                                        defectRegion.defectRegionInfos.Add(new DefectInfo(baseParam.MethName + "_初筛选线区域", reg1.Clone()));
    //                                    }
    //                                }
    //                            }

    //                            if (defectArea.Length > 0)
    //                            {
    //                                hv_regionIndex.Dispose();
    //                                hv_regionIndex = new HTuple();
    //                                for (int a = 0; a < hv_FinalBand.Length; a++)
    //                                {
    //                                    if (hv_FinalBand[a] != 0)
    //                                    {
    //                                        HTuple tranRegionIndex;
    //                                        HOperatorSet.TupleConcat(hv_regionIndex, a + 1, out tranRegionIndex);
    //                                        hv_regionIndex.Dispose();
    //                                        hv_regionIndex = tranRegionIndex;
    //                                    }
    //                                }

    //                                selectRegionXLD.Dispose();
    //                                HOperatorSet.SelectObj(LineRegionXLD, out selectRegionXLD, hv_regionIndex);
    //                                fitRow.Dispose(); fitColumn.Dispose(); fitRadius.Dispose(); fitStartPhi.Dispose(); fitEndPhi.Dispose(); fitPointOrder.Dispose();
    //                                HOperatorSet.FitCircleContourXld(selectRegionXLD, "algebraic", -1, 0, 0, 3, 2, out fitRow, out fitColumn, out fitRadius, out fitStartPhi, out fitEndPhi, out fitPointOrder);
    //                                FitCircleRegionXLD.Dispose();
    //                                HOperatorSet.GenCircleContourXld(out FitCircleRegionXLD, fitRow, fitColumn, fitRadius, 0, 6.28318, "positive", 1);
    //                                hv_RaTemp.Dispose(); hv_RbTemp.Dispose(); hv_PhiTemp.Dispose();
    //                                HOperatorSet.EllipticAxisXld(FitCircleRegionXLD, out hv_RaTemp, out hv_RbTemp, out hv_PhiTemp);
    //                                hv_LengthTemp.Dispose();
    //                                HOperatorSet.LengthXld(selectRegionXLD, out hv_LengthTemp);
    //                                Length.Dispose();
    //                                HOperatorSet.TupleLength(hv_RaTemp, out Length);

    //                                //判定参数
    //                                hv_DarkCrystalRaMin.Dispose();
    //                                HOperatorSet.TupleGenConst(Length, inspectParam.CrySizeMin, out hv_DarkCrystalRaMin);
    //                                hv_DarkCrystalRaMax.Dispose();
    //                                HOperatorSet.TupleGenConst(Length, inspectParam.CrySizeMax, out hv_DarkCrystalRaMax);

    //                                hv_RaMinGreater.Dispose(); hv_RaMaxLess.Dispose();
    //                                HOperatorSet.TupleGreaterElem(hv_RaTemp, hv_DarkCrystalRaMin, out hv_RaMinGreater);
    //                                HOperatorSet.TupleLessElem(hv_RaTemp, hv_DarkCrystalRaMax, out hv_RaMaxLess);
    //                                hv_FinalBand.Dispose();
    //                                HOperatorSet.TupleBand(hv_RaMinGreater, hv_RaMaxLess, out hv_FinalBand);

    //                                //在一样长度的元组中，在hv_AreaTemp中提取hv_BAnd元素为1的索引的元素
    //                                defectArea.Dispose();
    //                                HOperatorSet.TupleSelectMask(hv_RaTemp, hv_FinalBand, out defectArea);

    //                                if (inspectParam.LackOfLookType == (int)CryLookType.磊缺圆)
    //                                {
    //                                    if (runMode != RunMode.自动模式)
    //                                    {
    //                                        HTuple ind;
    //                                        HObject reg = new HObject();
    //                                        reg.GenEmptyObj();
    //                                        HObject regPloy = new HObject();
    //                                        regPloy.GenEmptyObj();
    //                                        HObject reg1 = new HObject();
    //                                        reg1.GenEmptyObj();
    //                                        HTuple row, col, phi, len;

    //                                        HOperatorSet.TupleFind(hv_FinalBand, 1, out ind);
    //                                        if (ind < 0 && ind.Length < 2)
    //                                        {

    //                                        }
    //                                        else
    //                                        {
    //                                            HOperatorSet.TupleAdd(ind, 1, out ind);

    //                                            for (int i = 0; i < ind.Length; i++)
    //                                            {
    //                                                HOperatorSet.SelectObj(LineRegionXLD, out reg, ind[i]);
    //                                                HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                                HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                                HOperatorSet.GenRegionPolygon(out reg1, row, col);
    //                                                HOperatorSet.Union2(inspectResult.AllInspectRegion, reg1, out inspectResult.AllInspectRegion);
    //                                                HOperatorSet.SelectObj(FitCircleRegionXLD, out reg, ind[i]);
    //                                                HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                                HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                                HOperatorSet.GenRegionPolygon(out reg1, row, col);
    //                                                HOperatorSet.Union2(inspectResult.AllInspectRegion, reg1, out inspectResult.AllInspectRegion);
    //                                            }
    //                                        }

    //                                    }

    //                                }
    //                                else
    //                                {
    //                                    if (runMode == RunMode.单颗模式)
    //                                    {
    //                                        HTuple ind;
    //                                        HObject reg = new HObject();
    //                                        reg.GenEmptyObj();
    //                                        HObject regPloy = new HObject();
    //                                        regPloy.GenEmptyObj();
    //                                        HObject reg1 = new HObject();
    //                                        reg1.GenEmptyObj();
    //                                        HTuple row, col, phi, len;

    //                                        HOperatorSet.TupleFind(hv_FinalBand, 1, out ind);
    //                                        if (ind < 0 && ind.Length < 2)
    //                                        {

    //                                        }
    //                                        else
    //                                        {
    //                                            HOperatorSet.TupleAdd(ind, 1, out ind);

    //                                            for (int i = 0; i < ind.Length; i++)
    //                                            {
    //                                                HOperatorSet.SelectObj(LineRegionXLD, out reg, ind[i]);
    //                                                HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                                HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                                HOperatorSet.GenRegionPolygon(out reg1, row, col);
    //                                                HOperatorSet.Union2(inspectResult.AllInspectRegion, reg1, out inspectResult.AllInspectRegion);
    //                                                HOperatorSet.SelectObj(FitCircleRegionXLD, out reg, ind[i]);
    //                                                HOperatorSet.GenPolygonsXld(reg, out regPloy, "ramer", 2);
    //                                                HOperatorSet.GetPolygonXld(regPloy, out row, out col, out len, out phi);
    //                                                HOperatorSet.GenRegionPolygon(out reg1, row, col);

    //                                            }
    //                                        }
    //                                        DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
    //                                        if (defectRegion != null)
    //                                        {
    //                                            defectRegion.defectRegionInfos.Add(new DefectInfo(baseParam.MethName + "_磊缺圆", reg1.Clone()));
    //                                        }
    //                                    }

    //                                }

    //                                if (defectArea.Length > 0)
    //                                {
    //                                    defectAreaMax.Dispose();
    //                                    HOperatorSet.TupleMax(defectArea, out defectAreaMax);
    //                                    InspectedInfo.LackOfArea = defectAreaMax;
    //                                }
    //                                else
    //                                {
    //                                    InspectedInfo.LackOfArea = 0;
    //                                }
    //                                InspectedInfo.LackOfNum = defectArea.Length;
    //                            }
    //                            else
    //                            {
    //                                InspectedInfo.LackOfArea = 0;
    //                                InspectedInfo.LackOfNum = 0;
    //                            }

    //                        }
    //                        else
    //                        {
    //                            InspectedInfo.LackOfArea = 0;
    //                            InspectedInfo.LackOfNum = 0;
    //                        }

    //                        cryInspectMes[CryIndex].cryInspectedInfos.Add(InspectedInfo);

    //                        #region 判断状态
    //                        //判断面积
    //                        if ((judgeParam.JudgeMode & 0x01) != 0)
    //                        {
    //                            if (judgeParam.JudgeDefectArea)
    //                            {
    //                                if (InspectedInfo.LackOfArea < judgeParam.CrystalLackOfAreaMax && InspectedInfo.LackOfArea > judgeParam.CrystalLackOfAreaMin)
    //                                {
    //                                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                                    CryNG.磊缺面积在设定范围内.ToString(),
    //                                    baseParam.MethNGBin,
    //                                    regionParam.RegionColor.ToArgb(),
    //                                    commonDatas.CurrentResultDataType));
    //                                    goto JudegeStatusEnd;
    //                                }
    //                            }
    //                            else
    //                            {
    //                                if (InspectedInfo.LackOfArea >= judgeParam.CrystalLackOfAreaMax)
    //                                {
    //                                    //判为NG
    //                                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                                    CryNG.磊缺面积过大.ToString(),
    //                                    baseParam.MethNGBin,
    //                                    regionParam.RegionColor.ToArgb(),
    //                                    commonDatas.CurrentResultDataType));
    //                                    goto JudegeStatusEnd;
    //                                }
    //                                else if (InspectedInfo.LackOfArea < judgeParam.CrystalLackOfAreaMin)
    //                                {
    //                                    //判为NG
    //                                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                                    CryNG.磊缺面积过小.ToString(),
    //                                    baseParam.MethNGBin,
    //                                    regionParam.RegionColor.ToArgb(),
    //                                    commonDatas.CurrentResultDataType));
    //                                    goto JudegeStatusEnd;
    //                                }
    //                            }


    //                        }

    //                        if ((judgeParam.JudgeMode & 0x02) != 0)
    //                        {
    //                            if (judgeParam.JudgeDefectArea)
    //                            {
    //                                if (InspectedInfo.LackOfNum < judgeParam.CrystalLackOfNumMax && InspectedInfo.LackOfNum > judgeParam.CrystalLackOfNumMin)
    //                                {
    //                                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                                    CryNG.磊缺数量在设定范围内.ToString(),
    //                                    baseParam.MethNGBin,
    //                                    regionParam.RegionColor.ToArgb(),
    //                                    commonDatas.CurrentResultDataType));
    //                                    goto JudegeStatusEnd;
    //                                }
    //                            }
    //                            else
    //                            {
    //                                if (InspectedInfo.LackOfNum >= judgeParam.CrystalLackOfNumMax)
    //                                {
    //                                    //判为NG
    //                                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                                    CryNG.磊缺数量过多.ToString(),
    //                                    baseParam.MethNGBin,
    //                                    regionParam.RegionColor.ToArgb(),
    //                                    commonDatas.CurrentResultDataType));
    //                                    goto JudegeStatusEnd;

    //                                }
    //                                else if (InspectedInfo.LackOfNum < judgeParam.CrystalLackOfNumMin)
    //                                {
    //                                    //判为NG
    //                                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                                    CryNG.磊缺数量过少.ToString(),
    //                                    baseParam.MethNGBin,
    //                                    regionParam.RegionColor.ToArgb(),
    //                                    commonDatas.CurrentResultDataType));
    //                                    goto JudegeStatusEnd;
    //                                }
    //                            }

    //                        }
    //                    #endregion
    //                    JudegeStatusEnd:;

    //                    }
    //                    catch (Exception ex)
    //                    {
    //                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
    //                        "999",
    //                        regionParam.RegionColor.ToArgb(),
    //                        commonDatas.CurrentResultDataType));

    //                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
    //                        Log.Exception(ex);

    //                    }

    //                }


    //                #endregion
    //            }
    //            catch (Exception ex)
    //            {
    //                for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
    //                {
    //                    cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
    //                    commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
    //                    CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
    //                    "999",
    //                    regionParam.RegionColor.ToArgb(),
    //                    commonDatas.CurrentResultDataType));
    //                }

    //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
    //                Log.Exception(ex);

    //            }
    //            finally
    //            {
    //                #region 变量释放  
    //                inspectRegion.Dispose();
    //                thresRegion.Dispose();
    //                InspectImgReduced.Dispose();
    //                LineRegionXLD.Dispose();
    //                selectRegionXLD.Dispose();
    //                FitCircleRegionXLD.Dispose();
    //                inspectImage.Dispose();
    //                tranImg.Dispose();
    //                imgRegion.Dispose();
    //                tranRegion1.Dispose();
    //                emptyObj.Dispose();
    //                emptyRegion.Dispose();



    //                isEqual.Dispose();
    //                hv_RaTemp.Dispose();
    //                hv_RbTemp.Dispose();
    //                hv_PhiTemp.Dispose();
    //                hv_CompactnessTemp.Dispose();
    //                hv_ConvenityTemp.Dispose();
    //                hv_LengthTemp.Dispose();
    //                Length.Dispose();
    //                hv_DarkCrystalRa.Dispose();
    //                hv_DarkCrystalConvenity.Dispose();
    //                hv_DarkCrystalCompactness.Dispose();
    //                hv_DarkCrystalRb.Dispose();
    //                hv_RaGreater.Dispose();
    //                hv_ConvenityGreater.Dispose();
    //                hv_CompactnessLess.Dispose();
    //                hv_RbGreater.Dispose();
    //                hv_FinalBand.Dispose();
    //                hv_BAnd1.Dispose();
    //                hv_BAnd2.Dispose();
    //                defectArea.Dispose();
    //                defectAreaMax.Dispose();
    //                hv_regionIndex.Dispose();
    //                fitRow.Dispose();
    //                fitColumn.Dispose();
    //                fitRadius.Dispose();
    //                fitStartPhi.Dispose();
    //                fitEndPhi.Dispose();
    //                fitPointOrder.Dispose();
    //                hv_DarkCrystalRaMin.Dispose();
    //                hv_DarkCrystalRaMax.Dispose();
    //                hv_RaMinGreater.Dispose();
    //                hv_RaMaxLess.Dispose();
    //                #endregion
    //                inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
    //            }

    //        }
    //    }
    //}
    //public class CryStalLackOfBaseParam:BaseParam
    //{
     
    //}
    //public class CryStalLackOfInspectParam:InspectParam
    //{
    //    public int FutionMode;

      


    //    public double EroSize;

    //    public double TMin;
    //    public double TMax;
    //    public double DilaSize;

    //    public double Sigma;
    //    public double Low;
    //    public double Height;
    //    public string GetLinePolarity = "dark";

    //    public double FilterSizeMin;
    //    public double FilterSizeMax;

    //    public double Ra;
    //    public double Rb;
    //    public double Convenity;
    //    public double Compactness;


    //    public double CrySizeMin;
    //    public double CrySizeMax;

    //    public int LackOfLookType = 0;

    //}
    //public class CryStalLackOfJudgeParam:JudgeParam
    //{
    //    public int JudgeMode;

    //    public double CrystalLackOfAreaMax=18;

    //    public double CrystalLackOfAreaMin=5;

    //    public double CrystalLackOfNumMax=1;

    //    public double CrystalLackOfNumMin=0;

    //}

    //public class CryLackOfInspectedInfo : CryInspectedInfo
    //{
    //    public CryLackOfInspectedInfo(string dieTypeName,string dieName,string regionName,string methName,InspectMethType inspectMethType):base(dieTypeName,dieName, regionName,methName, inspectMethType)
    //    {
        
    //    }


    //    /// <summary>
    //    /// 磊缺数量，(各个区域)
    //    /// </summary>
    //    [System.ComponentModel.DisplayName("磊缺数量")]
    //    public int LackOfNum { get; set; } = 0;
    //    /// <summary>
    //    /// 暗磊缺面积，(各个区域)
    //    /// </summary>
    //    [System.ComponentModel.DisplayName("磊缺面积")]
    //    public double LackOfArea { get; set; } = 0;
    //}

}
