using HalconDotNet;
using InspectionSystem.MatchMeths;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace InspectionSystem.InspectMeths
{
    public class Meth_ThinkLine:Re_Threshold,ICOTInspectMeth
    {
        #region 构造
        public Meth_ThinkLine(string regionDir, string methName) : base(regionDir, methName, InspectMethType.细线检测)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.细线检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.细线检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.细线检测 + "_" + methName + "\\" + "BaseParam.xml";
            
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.细线检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.细线检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.细线检测.ToString() + "_" + methName + "初始化失败");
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
        /// 基础参数
        /// </summary>
        public ThinkLineBaseParam baseParam = new ThinkLineBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public ThinkLineInspectParam inspectParam = new ThinkLineInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public ThinkLineJudgeParam judgeParam = new ThinkLineJudgeParam();

    
        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;


        #endregion


        #region 接口方法
        public bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes,out string classFlag)
        {
            analyzeMes = "";
            workMes = "";
            classFlag = judgeParam.ClassFlag;
            try
            {
                switch ((LineThresholdAnalyzeType)judgeParam.AnalyzeType)
                {
                    case LineThresholdAnalyzeType.瑕疵滤除大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectFilterSizeMin, judgeParam.DefectFilterSizeMax);
                        break;
                    case LineThresholdAnalyzeType.长度滤除大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectStandLengthMin, judgeParam.DefectStandLengthMax);
                        break;
                    case LineThresholdAnalyzeType.瑕疵大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectMinSize, judgeParam.DefectMaxSize);
                        break;
                    case LineThresholdAnalyzeType.瑕疵比例大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectRatioMin, judgeParam.DefectRatioMax);
                        break;
                    case LineThresholdAnalyzeType.瑕疵数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectNumMin, judgeParam.DefectNumMax);
                        break;
                    case LineThresholdAnalyzeType.瑕疵长度异常数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectLengthNumMin, judgeParam.DefectLengthNumMax);
                        break;
                    case LineThresholdAnalyzeType.瑕疵长度严重异常:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectSeriousLengthMin, judgeParam.DefectSeriousLengthMax);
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
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.细线检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.细线检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.细线检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法:" + InspectMethType.细线检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);
                return false;
            }
        }

        public InitStatus GetInitStatus()
        {
            return initStatus;
        }


        public bool StartColorInspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        {
            Inspect(imgs, matchResult, regionParam, ref inspectResult, ref  cryInspectMes, ref commonDatas, runMode);
            return true;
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

                XmlSerializer xsInspect = new XmlSerializer(typeof(ThinkLineInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(ThinkLineBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(ThinkLineJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as ThinkLineInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as ThinkLineJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as ThinkLineBaseParam;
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


        public bool SaveParam(InspectParam inspectParam = null, JudgeParam judgeParam = null, BaseParam baseParam = null)
        {
            try
            {
                base.SaveParam();
                if (inspectParam != null)
                {
                    if (inspectParam is ThinkLineInspectParam)
                    {
                        this.inspectParam = inspectParam as ThinkLineInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is ThresholdJudgeParam)
                    {
                        this.judgeParam = judgeParam as ThinkLineJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is ThresholdBaseParam)
                    {
                        this.baseParam = baseParam as ThinkLineBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(ThinkLineInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(ThinkLineJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(ThinkLineBaseParam));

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
        #region old
        //private void Inspect(List<HObject> imgs, MatchMeths.MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    ///// <summary>
        //    ///// 检测参数
        //    ///// </summary>
        //    ThinkLineCryInspectedInfo cryInspectedInfo;
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject emptyRegion;
        //        HObject InspectRegion;
        //        HObject dealImage;
        //        HObject finalThresRegion;
        //        HObject tranRegion;
        //        HObject ItemRegion;
        //        HObject RowRegion;
        //        HObject ColRegion;
        //        HObject OtherRegion;
        //        HObject partitionRegion;
        //        HObject tranImg;
        //        HObject tranRegion2;
        //        HObject ShapTran;

        //        HObject RowDefectRegion;
        //        HObject ColDefectRegion;
        //        HObject OtherDefectRegion;

        //        HOperatorSet.GenEmptyRegion(out emptyRegion);
        //        HOperatorSet.GenEmptyObj(out InspectRegion);
        //        HOperatorSet.GenEmptyObj(out dealImage);
        //        HOperatorSet.GenEmptyObj(out finalThresRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out RowRegion);
        //        HOperatorSet.GenEmptyObj(out ColRegion);
        //        HOperatorSet.GenEmptyObj(out OtherRegion);
        //        HOperatorSet.GenEmptyObj(out partitionRegion);
        //        HOperatorSet.GenEmptyObj(out ItemRegion);
        //        HOperatorSet.GenEmptyObj(out tranImg);
        //        HOperatorSet.GenEmptyObj(out tranRegion2);
        //        HOperatorSet.GenEmptyObj(out ShapTran);
        //        HOperatorSet.GenEmptyObj(out RowDefectRegion);
        //        HOperatorSet.GenEmptyObj(out ColDefectRegion);
        //        HOperatorSet.GenEmptyObj(out OtherDefectRegion);

        //        HTuple Mean = new HTuple();
        //        HTuple Devia = new HTuple();
        //        HTuple isEqual = new HTuple();
        //        HTuple RegionNum = new HTuple();
        //        HTuple clipNum = new HTuple();
        //        HTuple SubMean = new HTuple();
        //        HTuple SubDevia = new HTuple();
        //        HTuple RegionPointRow = new HTuple();
        //        HTuple RegionPointCol = new HTuple();
        //        HTuple RegionPointGray = new HTuple();
        //        #endregion


        //        for (int i = 0; i < cryInspectMes.Count; i++)
        //        {
        //            try
        //            {
        //                cryInspectedInfo = new ThinkLineCryInspectedInfo(regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
        //                InspectRegion.Dispose();
        //                HOperatorSet.DilationCircle(cryInspectMes[i].AffineRegion, out InspectRegion, inspectParam.DilaSize);
        //                if (runMode==RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("检测范围", InspectRegion.Clone()));
        //                }

        //                #region 划分区域
        //                DefectInfo defectInfo_RegionLoca = new DefectInfo("区分区域");
        //                dealImage.Dispose();
        //                HOperatorSet.ReduceDomain(imgs[(int)inspectParam.InspectImgType], InspectRegion, out dealImage);
        //                RowRegion.Dispose();
        //                HOperatorSet.ClipRegionRel(InspectRegion, out RowRegion, 0, 0, inspectParam.ClassicRowSize, inspectParam.ClassicRowSize);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectInfo_RegionLoca.subDefectInfos.Add(new DefectInfo("水平区域", RowRegion.Clone()));
        //                }
        //                ColRegion.Dispose();
        //                HOperatorSet.ClipRegionRel(InspectRegion, out ColRegion, inspectParam.ClassicColSize, inspectParam.ClassicColSize, 0, 0);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectInfo_RegionLoca.subDefectInfos.Add(new DefectInfo("竖直区域", ColRegion.Clone()));
        //                }

        //                tranRegion.Dispose();
        //                HOperatorSet.Union2(ColRegion, RowRegion, out tranRegion);
        //                OtherRegion.Dispose();
        //                HOperatorSet.Difference(InspectRegion, tranRegion, out OtherRegion);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectInfo_RegionLoca.subDefectInfos.Add(new DefectInfo("其他区域", OtherRegion.Clone()));
        //                    defectMethInfo.defectInfos.Add(defectInfo_RegionLoca);
        //                }
        //                #endregion

        //                #region 水平
        //                DefectInfo defectInfo_RegionRow = new DefectInfo("水平区域");
        //                RowDefectRegion.Dispose();
        //                RowDefectRegion.GenEmptyObj();
        //                tranRegion.Dispose();
        //                HOperatorSet.PartitionRectangle(RowRegion, out tranRegion, inspectParam.ClipSize, inspectParam.ClipSize);
        //                partitionRegion.Dispose();
        //                HOperatorSet.SelectShape(tranRegion, out partitionRegion, "area", "and", 2, 999999999);
        //                Mean.Dispose();Devia.Dispose();
        //                HOperatorSet.Intensity(partitionRegion, dealImage, out Mean, out Devia);
        //                RegionNum.Dispose();
        //                HOperatorSet.CountObj(partitionRegion, out RegionNum);
        //                for (int index = 0; index < RegionNum; index++)
        //                {
        //                    ItemRegion.Dispose();
        //                    HOperatorSet.SelectObj(partitionRegion, out ItemRegion, index + 1);
        //                    tranImg.Dispose();
        //                    HOperatorSet.ReduceDomain(dealImage, ItemRegion, out tranImg);
        //                    if (Devia[index] > inspectParam.PassRank)
        //                    {
        //                        tranRegion.Dispose();
        //                        if (inspectParam.PolarityType==PolarityType.暗)
        //                        {
        //                            HOperatorSet.Threshold(tranImg, out tranRegion, 0, Mean[index] + Mean[index] * inspectParam.GainRate);
        //                        }
        //                        else
        //                        {
        //                            HOperatorSet.Threshold(tranImg, out tranRegion, Mean[index] + Mean[index] * inspectParam.GainRate, 255);
        //                        }
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectInfo_RegionRow.subDefectInfos.Add(new DefectInfo("OKRate_" + index, tranRegion.Clone())); 
        //                        }
        //                    }
        //                    else
        //                    {
        //                        tranRegion.Dispose();
        //                        HOperatorSet.Threshold(tranImg, out tranRegion, Mean[index] - Devia[index], Mean[index] + Devia[index]);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectInfo_RegionRow.subDefectInfos.Add(new DefectInfo("NGRate_" + index, tranRegion.Clone()));
        //                        }
        //                    }
        //                    tranRegion2.Dispose();
        //                    HOperatorSet.DilationRectangle1(tranRegion, out tranRegion2, inspectParam.ClipSize, 1);
        //                    ShapTran.Dispose();
        //                    HOperatorSet.ShapeTrans(tranRegion2, out ShapTran, "inner_rectangle1");
        //                    tranRegion2.Dispose();
        //                    HOperatorSet.Intersection(ItemRegion, ShapTran, out tranRegion2);

        //                    if (inspectParam.UseGrayFilter)
        //                    {
        //                        HObject tran5;
        //                        FilterGrayRegion(dealImage, tranRegion2, ref cryInspectedInfo, runMode, out tran5);
        //                        tranRegion2.Dispose();
        //                        tranRegion2 = tran5;
        //                    }

        //                    HObject tran;
        //                    HOperatorSet.Union2(RowDefectRegion, tranRegion2, out tran);
        //                    RowDefectRegion.Dispose();
        //                    RowDefectRegion = tran;
        //                }

        //                HObject tran2;
        //                HOperatorSet.ClosingRectangle1(RowDefectRegion, out tran2, 20, 1);
        //                RowDefectRegion.Dispose();
        //                RowDefectRegion = tran2;
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectInfo_RegionRow.AddDefectRegion(tran2);
        //                    defectMethInfo.defectInfos.Add(defectInfo_RegionRow);
        //                }
        //                #endregion
        //                #region 竖直
        //                DefectInfo defectInfo_RegionCol = new DefectInfo("竖直区域");
        //                ColDefectRegion.Dispose();
        //                ColDefectRegion.GenEmptyObj();
        //                tranRegion.Dispose();
        //                HOperatorSet.PartitionRectangle(ColRegion, out tranRegion, inspectParam.ClipSize, inspectParam.ClipSize);
        //                partitionRegion.Dispose();
        //                HOperatorSet.SelectShape(tranRegion, out partitionRegion, "area", "and", 2, 999999999);
        //                Mean.Dispose(); Devia.Dispose();
        //                HOperatorSet.Intensity(partitionRegion, dealImage, out Mean, out Devia);
        //                RegionNum.Dispose();
        //                HOperatorSet.CountObj(partitionRegion, out RegionNum);
        //                for (int index = 0; index < RegionNum; index++)
        //                {
        //                    ItemRegion.Dispose();
        //                    HOperatorSet.SelectObj(partitionRegion, out ItemRegion, index + 1);
        //                    tranImg.Dispose();
        //                    HOperatorSet.ReduceDomain(dealImage, ItemRegion, out tranImg);
        //                    if (Devia[index] > inspectParam.PassRank)
        //                    {
        //                        tranRegion.Dispose();
        //                        if (inspectParam.PolarityType == PolarityType.暗)
        //                        {
        //                            HOperatorSet.Threshold(tranImg, out tranRegion, 0, Mean[index] + Mean[index] * inspectParam.GainRate);
        //                        }
        //                        else
        //                        {
        //                            HOperatorSet.Threshold(tranImg, out tranRegion, Mean[index] + Mean[index] * inspectParam.GainRate, 255);
        //                        }
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectInfo_RegionCol.subDefectInfos.Add(new DefectInfo("OKRate_" + index, tranRegion.Clone()));
        //                        }
        //                    }
        //                    else
        //                    {
        //                        tranRegion.Dispose();
        //                        HOperatorSet.Threshold(tranImg, out tranRegion, Mean[index] - Devia[index], Mean[index] + Devia[index]);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectInfo_RegionCol.subDefectInfos.Add(new DefectInfo("NGRate_" + index, tranRegion.Clone()));
        //                        }
        //                    }
        //                    tranRegion2.Dispose();
        //                    HOperatorSet.DilationRectangle1(tranRegion, out tranRegion2, 1, inspectParam.ClipSize);
        //                    ShapTran.Dispose();
        //                    HOperatorSet.ShapeTrans(tranRegion2, out ShapTran, "inner_rectangle1");
        //                    tranRegion2.Dispose();
        //                    HOperatorSet.Intersection(ShapTran, ItemRegion, out tranRegion2);

        //                    if (inspectParam.UseGrayFilter)
        //                    {
        //                        HObject tran5;
        //                        FilterGrayRegion(dealImage, tranRegion2, ref cryInspectedInfo, runMode, out tran5);
        //                        tranRegion2.Dispose();
        //                        tranRegion2 = tran5;
        //                    }

        //                    HObject tran;
        //                    HOperatorSet.Union2(ColDefectRegion, tranRegion2, out tran);
        //                    ColDefectRegion.Dispose();
        //                    ColDefectRegion = tran;
        //                }

        //                HObject tran3;
        //                HOperatorSet.ClosingRectangle1(ColDefectRegion, out tran3, 1, 20);
        //                ColDefectRegion.Dispose();
        //                ColDefectRegion = tran3;
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectInfo_RegionCol.AddDefectRegion(ColDefectRegion);
        //                    defectMethInfo.defectInfos.Add(defectInfo_RegionCol);
        //                }
        //                #endregion
        //                #region 其他
        //                DefectInfo defectInfo_RegionOther = new DefectInfo("其他区域");
        //                OtherDefectRegion.Dispose();
        //                OtherDefectRegion.GenEmptyObj();

        //                partitionRegion.Dispose();
        //                HOperatorSet.SelectShape(OtherRegion, out partitionRegion, "area", "and", 2, 999999999);
        //                Mean.Dispose(); Devia.Dispose();
        //                HOperatorSet.Intensity(OtherRegion, dealImage, out Mean, out Devia);
        //                RegionNum.Dispose();
        //                HOperatorSet.CountObj(OtherRegion, out RegionNum);
        //                for (int index = 0; index < RegionNum; index++)
        //                {
        //                    ItemRegion.Dispose();
        //                    HOperatorSet.SelectObj(partitionRegion, out ItemRegion, index + 1);
        //                    tranImg.Dispose();
        //                    HOperatorSet.ReduceDomain(dealImage, ItemRegion, out tranImg);
        //                    if (Devia[index] > inspectParam.PassRank)
        //                    {
        //                        tranRegion.Dispose();
        //                        if (inspectParam.PolarityType == PolarityType.暗)
        //                        {
        //                            HOperatorSet.Threshold(tranImg, out tranRegion, 0, Mean[index] + Mean[index] * inspectParam.GainRate);
        //                        }
        //                        else
        //                        {
        //                            HOperatorSet.Threshold(tranImg, out tranRegion, Mean[index] + Mean[index] * inspectParam.GainRate, 255);
        //                        }
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectInfo_RegionOther.subDefectInfos.Add(new DefectInfo("OKRate_" + index, tranRegion.Clone()));
        //                        }
        //                    }
        //                    else
        //                    {
        //                        tranRegion.Dispose();
        //                        HOperatorSet.Threshold(tranImg, out tranRegion, Mean[index] - Devia[index], Mean[index] + Devia[index]);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectInfo_RegionOther.subDefectInfos.Add(new DefectInfo("NGRate_" + index, tranRegion.Clone()));
        //                        }
        //                    }
        //                    tranRegion2.Dispose();
        //                    HOperatorSet.ClosingCircle(tranRegion, out tranRegion2, inspectParam.ClipSize / 2);

        //                    if (inspectParam.UseGrayFilter)
        //                    {
        //                        HObject tran5;
        //                        FilterGrayRegion(dealImage, tranRegion2, ref cryInspectedInfo, runMode, out tran5);
        //                        tranRegion2.Dispose();
        //                        tranRegion2 = tran5;
        //                    }

        //                    HObject tran;
        //                    HOperatorSet.Union2(OtherDefectRegion, tranRegion2, out tran);
        //                    OtherDefectRegion.Dispose();
        //                    OtherDefectRegion = tran;
        //                }

        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectInfo_RegionOther.AddDefectRegion(OtherDefectRegion);
        //                    defectMethInfo.defectInfos.Add(defectInfo_RegionOther);
        //                }
        //                #endregion
        //                tranRegion.Dispose();
        //                HOperatorSet.Union2(RowDefectRegion, ColDefectRegion, out tranRegion);
        //                HObject tran4;
        //                HOperatorSet.Union2(tranRegion, OtherDefectRegion, out tran4);
        //                tranRegion.Dispose();
        //                tranRegion = tran4;

        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("最终提取区域", tranRegion.Clone()));
        //                }
        //                DefectInfo defectInfo_Thres = new DefectInfo("瑕疵提取结果");
        //                finalThresRegion.Dispose();
        //                //Thresholding(imgs, cryInspectMes[i].InspectRegionImg, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
        //                Thresholding(imgs, tranRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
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
        //                }
        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    if (runMode != RunMode.自动模式)
        //                    {
        //                        HOperatorSet.Union2(inspectResult.AllInspectRegion, finalThresRegion, out inspectResult.AllInspectRegion);
        //                    }
        //                    CalJudgeMes(finalThresRegion, i, regionParam, ref cryInspectMes, ref cryInspectedInfo, runMode);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        DefectRegion defectRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                        if (defectRegion != null)
        //                        {
        //                            defectRegion.methInspectInfos.Add(defectMethInfo);
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    cryInspectedInfo.DefectAreaRation = 0;
        //                    cryInspectedInfo.DefectMaxArea = 0;
        //                    cryInspectedInfo.DefectNum = 0;
        //                    cryInspectedInfo.DefectLengthErrorSerious = 0;
        //                    cryInspectedInfo.DefectLengthErrorNum = 0;
        //                    cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        DefectRegion defectRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                        if (defectRegion != null)
        //                        {
        //                            defectRegion.methInspectInfos.Add(defectMethInfo);
        //                        }
        //                    }
        //                }
        //                JudgeStatus(i, regionParam, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);
        //            }
        //            catch (Exception ex)
        //            {
        //                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
        //                999,
        //                regionParam.RegionColor.ToArgb(),
        //                commonDatas.CurrentResultDataType));

        //                if (logNet != null)
        //                {
        //                    Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                    Log.Exception(ex);
        //                }
        //            }
        //        }
        //        #region 变量释放

        //        emptyRegion.Dispose();
        //        InspectRegion.Dispose();
        //        dealImage.Dispose();
        //        finalThresRegion.Dispose();
        //        tranRegion.Dispose();
        //        ItemRegion.Dispose();
        //        RowRegion.Dispose();
        //        ColRegion.Dispose();
        //        OtherRegion.Dispose();
        //        partitionRegion.Dispose();
        //        tranImg.Dispose();
        //        tranRegion2.Dispose();
        //        ShapTran.Dispose();
        //        RowDefectRegion.Dispose();
        //        ColDefectRegion.Dispose();
        //        OtherDefectRegion.Dispose();


        //        Mean.Dispose();
        //        Devia.Dispose();
        //        isEqual.Dispose();
        //        RegionNum.Dispose();
        //        clipNum.Dispose();
        //        #endregion
        //    }

        //}

        //private void FilterGrayRegion(HObject dealImage, HObject region, ref ThinkLineCryInspectedInfo cryInspectedInfo, RunMode runMode, out HObject thresholdRegion)
        //{
        //    HTuple SubMean = new HTuple();
        //    HTuple SubDevia = new HTuple();
        //    HTuple RegionPointRow = new HTuple();
        //    HTuple RegionPointCol = new HTuple();
        //    HTuple RegionPointGray = new HTuple();
        //    HTuple constTuple = new HTuple();
        //    HTuple greaterTuple = new HTuple();
        //    HTuple selectRow = new HTuple();
        //    HTuple selectCol = new HTuple();

        //    HObject ponitRegion;

        //    HOperatorSet.GenEmptyObj(out ponitRegion);
        //    HOperatorSet.GenEmptyObj(out thresholdRegion);

        //    try
        //    {
        //        SubMean.Dispose(); SubDevia.Dispose();
        //        HOperatorSet.Intensity(region, dealImage, out SubMean, out SubDevia);
        //        RegionPointRow.Dispose(); RegionPointCol.Dispose();
        //        HOperatorSet.GetRegionPoints(region, out RegionPointRow, out RegionPointCol);
        //        RegionPointGray.Dispose();
        //        HOperatorSet.GetGrayval(dealImage, RegionPointRow, RegionPointCol, out RegionPointGray);
        //        HOperatorSet.TupleGenConst(RegionPointGray.Length, SubMean + inspectParam.OKGrayValue, out constTuple);
        //        HOperatorSet.TupleGreaterElem(RegionPointGray, constTuple, out greaterTuple);
        //        HOperatorSet.TupleSelectMask(RegionPointRow, greaterTuple, out selectRow);
        //        HOperatorSet.TupleSelectMask(RegionPointCol, greaterTuple, out selectCol);
        //        HOperatorSet.GenRegionPoints(out ponitRegion, selectRow, selectCol);
        //        HOperatorSet.Difference(region, ponitRegion, out thresholdRegion);

        //    }
        //    catch (Exception ex)
        //    {

        //    }

        //    SubMean.Dispose();
        //    SubDevia.Dispose();
        //    RegionPointRow.Dispose();
        //    RegionPointCol.Dispose();
        //    RegionPointGray.Dispose();
        //    constTuple.Dispose();
        //    greaterTuple.Dispose();
        //    selectRow.Dispose();
        //    selectCol.Dispose();

        //    ponitRegion.Dispose();

        //}


        #endregion
        /// <summary>
        /// 判断检测结果
        /// </summary>
        /// <param name="defectRegion"></param>
        /// <param name="CryIndex"></param>
        /// <param name="regionIndex"></param>
        /// <param name="inspectResult"></param>
        /// <returns></returns>
        private void JudgeStatus(int CryIndex, RegionParam regionParam, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, ref ThinkLineCryInspectedInfo cryInspectedInfo)
        {
            int regionIndex = regionParam.RegionIndex;
            // 判断大小
            //第三位 判断大小
            if ((judgeParam.JudgeMode & 0x04) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectMaxArea < judgeParam.DefectMaxSize && cryInspectedInfo.DefectMaxArea > judgeParam.DefectMinSize)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵大小在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectMaxArea > judgeParam.DefectMaxSize)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;

                    }
                    if (cryInspectedInfo.DefectMaxArea < judgeParam.DefectMinSize)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵过小.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
              
            }

            //判断比例
            //第四位 判断比例
            if ((judgeParam.JudgeMode & 0x08) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectAreaRation < judgeParam.DefectRatioMax && cryInspectedInfo.DefectMaxArea > judgeParam.DefectRatioMin)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵比例在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectAreaRation > judgeParam.DefectRatioMax)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵比例过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectAreaRation < judgeParam.DefectRatioMin)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵比例过小.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
          
            }

            //判断比例
            //第五位 判断个数
            if ((judgeParam.JudgeMode & 0x10) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectNum < judgeParam.DefectNumMax && cryInspectedInfo.DefectMaxArea > judgeParam.DefectNumMin)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵数目在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectNum > judgeParam.DefectNumMax)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵数目过多.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectNum < judgeParam.DefectNumMin)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵数目过少.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
              
            }

            //判断比例
            //第六位 判断长度个数
            if ((judgeParam.JudgeMode & 0x20) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectLengthErrorNum < judgeParam.DefectLengthNumMax && cryInspectedInfo.DefectLengthErrorNum > judgeParam.DefectLengthNumMin)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵长度异常数目在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectLengthErrorNum > judgeParam.DefectLengthNumMax)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵长度异常数目过多.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectLengthErrorNum < judgeParam.DefectLengthNumMin)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵长度异常数目过少.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
            
            }
            //判断比例
            //第七位 判断最长度NG
            if ((judgeParam.JudgeMode & 0x40) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectLengthErrorSerious < judgeParam.DefectSeriousLengthMax && cryInspectedInfo.DefectLengthErrorSerious > judgeParam.DefectSeriousLengthMin)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵长度异常严重在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectLengthErrorSerious > judgeParam.DefectSeriousLengthMax)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵长度异常严重.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectLengthErrorSerious < judgeParam.DefectSeriousLengthMin)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.瑕疵长度异常严重.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
               
            }
        JudegeStatusEnd:;
        }

        /// <summary>
        /// 计算用来判断的数据
        /// </summary>
        /// <returns></returns>
        private InspectRunStatus CalJudgeMes(HObject defectRegion, int CryIndex, RegionParam regionParam, ref List<CryInspectMes> cryInspectMes, ref ThinkLineCryInspectedInfo cryInspectedInfo, RunMode runMode)
        {
            HObject defectJudgeRegion;
            HObject tranRegion;

            HOperatorSet.GenEmptyObj(out defectJudgeRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);

            HTuple regionNum = new HTuple(), JudegeNum = new HTuple();
            HTuple hv_Area = new HTuple(), hv_MaxArea = new HTuple(), hv_SumArea = new HTuple(), hv_AreaRation = new HTuple();
            HTuple hv_ScratchWidth = new HTuple(), hv_ScratchHeight = new HTuple(), hv_MaxScratchLength = new HTuple(), ScratchLengths = new HTuple();
            HTuple width = new HTuple(), height = new HTuple();
            HTuple scratchNum = new HTuple(), judgeTuple = new HTuple(), greaterIndex = new HTuple();



            tranRegion.Dispose();
            HOperatorSet.Connection(defectRegion, out tranRegion);
            int regionIndex = regionParam.RegionIndex;


            defectJudgeRegion.Dispose();
            if ((judgeParam.JudgeMode & 0x01) != 0)
            {
                HOperatorSet.SelectShape(tranRegion, out defectJudgeRegion, "area", "and", judgeParam.DefectFilterSizeMin, judgeParam.DefectFilterSizeMax);
            }
            else
            {
                defectJudgeRegion = tranRegion;
            }
            if (runMode == RunMode.单颗模式)
            {
                DefectRegion defectRegionData = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                if (defectRegionData != null)
                {
                    defectRegionData.defectRegionInfos.Add(new DefectInfo(baseParam.MethName + "_滤除", defectJudgeRegion.Clone()));
                }
            }
            regionNum.Dispose();
            HOperatorSet.CountObj(defectJudgeRegion, out regionNum);
            if (regionNum > 0)
            {
                JudegeNum.Dispose();
                HOperatorSet.CountObj(defectJudgeRegion, out JudegeNum);
                hv_Area.Dispose();
                HOperatorSet.RegionFeatures(defectJudgeRegion, "area", out hv_Area);
                hv_MaxArea.Dispose();
                HOperatorSet.TupleMax(hv_Area, out hv_MaxArea);
                hv_SumArea.Dispose();
                HOperatorSet.TupleSum(hv_Area, out hv_SumArea);
                if (regionParam.IsUseClipRegion)
                {
                    //如果使用了切割区域，该区域的 标准大小就已经变了，需要重新计算
                    hv_AreaRation.Dispose();
                    HOperatorSet.TupleDiv(hv_SumArea, regionParam.clipRegionShapeParams[CryIndex].RegionStandArea, out hv_AreaRation);
                }
                else
                {
                    hv_AreaRation.Dispose();
                    HOperatorSet.TupleDiv(hv_SumArea, regionParam.RegionStandArea, out hv_AreaRation);
                }

                hv_AreaRation = hv_AreaRation * 100;
                //缺陷的划伤相关信息

                hv_ScratchWidth.Dispose();
                HOperatorSet.RegionFeatures(defectJudgeRegion, "width", out hv_ScratchWidth);
                hv_ScratchHeight.Dispose();
                HOperatorSet.RegionFeatures(defectJudgeRegion, "height", out hv_ScratchHeight);
                width.Dispose();
                HOperatorSet.TupleMult(hv_ScratchWidth, hv_ScratchWidth, out width);
                height.Dispose();
                HOperatorSet.TupleMult(hv_ScratchHeight, hv_ScratchHeight, out height);
                ScratchLengths.Dispose();
                HOperatorSet.TupleAdd(width, height, out ScratchLengths);
                HTuple ScratchLengthsTemp;
                HOperatorSet.TupleSqrt(ScratchLengths, out ScratchLengthsTemp);
                ScratchLengths.Dispose();
                ScratchLengths = ScratchLengthsTemp;
                scratchNum.Dispose();
                HOperatorSet.TupleLength(ScratchLengths, out scratchNum);
                if (scratchNum > 0)
                {
                    //第二位，长度滤除
                    if ((judgeParam.JudgeMode & 0x02) != 0)
                    {
                        judgeTuple.Dispose();
                        HOperatorSet.TupleGenConst(scratchNum, judgeParam.DefectStandLengthMin, out judgeTuple);
                        greaterIndex.Dispose();
                        HOperatorSet.TupleGreaterElem(ScratchLengths, judgeTuple, out greaterIndex);
                        HTuple ScratchLengthsTemp2;
                        HOperatorSet.TupleSelectMask(ScratchLengths, greaterIndex, out ScratchLengthsTemp2);
                        ScratchLengths.Dispose();
                        ScratchLengths = ScratchLengthsTemp2;
                        scratchNum.Dispose();
                        HOperatorSet.TupleLength(ScratchLengths, out scratchNum);
                        if (scratchNum > 0)
                        {
                            judgeTuple.Dispose();
                            HOperatorSet.TupleGenConst(scratchNum, judgeParam.DefectStandLengthMax, out judgeTuple);
                            greaterIndex.Dispose();
                            HOperatorSet.TupleLessElem(ScratchLengths, judgeTuple, out greaterIndex);
                            HTuple ScratchLengthsTemp3;
                            HOperatorSet.TupleSelectMask(ScratchLengths, greaterIndex, out ScratchLengthsTemp3);
                            ScratchLengths.Dispose();
                            ScratchLengths = ScratchLengthsTemp3;
                            scratchNum.Dispose();
                            HOperatorSet.TupleLength(ScratchLengths, out scratchNum);
                        }
                        else
                        {
                            scratchNum = 0;
                        }
                    }
                    if (scratchNum == 0)
                    {
                        hv_MaxScratchLength = 0;
                    }
                    else
                    {
                        hv_MaxScratchLength.Dispose();
                        HOperatorSet.TupleMax(ScratchLengths, out hv_MaxScratchLength);
                    }
                }
                else
                {
                    hv_MaxScratchLength = 0;
                }


                cryInspectedInfo.DefectAreaRation = hv_AreaRation.D;
                cryInspectedInfo.DefectMaxArea = hv_MaxArea.D;
                cryInspectedInfo.DefectNum = JudegeNum;
                cryInspectedInfo.DefectLengthErrorSerious = hv_MaxScratchLength.D;
                cryInspectedInfo.DefectLengthErrorNum = scratchNum;

                cryInspectMes[CryIndex].cryInspectedInfos.Add(cryInspectedInfo);
            }
            else
            {
                cryInspectMes[CryIndex].cryInspectedInfos.Add(cryInspectedInfo);
            }

            defectJudgeRegion.Dispose();
            tranRegion.Dispose();



            regionNum.Dispose();
            JudegeNum.Dispose();
            hv_Area.Dispose();
            hv_MaxArea.Dispose();
            hv_SumArea.Dispose();
            hv_AreaRation.Dispose();
            hv_ScratchWidth.Dispose();
            hv_ScratchHeight.Dispose();
            hv_MaxScratchLength.Dispose();
            ScratchLengths.Dispose();
            width.Dispose();
            height.Dispose();
            scratchNum.Dispose();
            judgeTuple.Dispose();
            greaterIndex.Dispose();


            return InspectRunStatus.检测正常;
        }
        /// <summary>
        /// 计算用来判断的数据
        /// </summary>
        /// <returns></returns>
 
        private void Inspect(List<HObject> imgs, MatchMeths.MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        {
           
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                ///// <summary>
                ///// 检测参数
                ///// </summary>
                ThinkLineCryInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject emptyRegion;
                HObject finalThresRegion;
                HObject inspectRegion;
                HObject tranRegion;
                HObject clipImage;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out finalThresRegion);
                HOperatorSet.GenEmptyObj(out inspectRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out clipImage);
          
                HTuple isEqual = new HTuple();

                #endregion

                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    try
                    {
                        cryInspectedInfo = new ThinkLineCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        cryInspectedInfo.RegionColor = regionParam.RegionColor;
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                        clipImage.Dispose();
                        HOperatorSet.ReduceDomain(imgs[inspectParam.mImgType], cryInspectMes[i].AffineRegion, out clipImage);
                        tranRegion.Dispose();
                        HOperatorSet.VarThreshold(clipImage, out tranRegion, inspectParam.ClipHW, inspectParam.ClipHW, 0.01, 0.1, inspectParam.Polarity.ToString());
                        inspectRegion.Dispose();
                        HOperatorSet.ClosingRectangle1(tranRegion, out inspectRegion, inspectParam.ConcatSize, inspectParam.ConcatSize);


                        DefectInfo defectInfo_Thres = new DefectInfo("瑕疵初提取结果");
                        finalThresRegion.Dispose();
                        Thresholding(imgs, cryInspectMes[i].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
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
                        }

                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            if (runMode != RunMode.自动模式)
                            {
                                HOperatorSet.Union2(inspectResult.AllInspectRegion, finalThresRegion, out inspectResult.AllInspectRegion);
                            }
                            CalJudgeMes(finalThresRegion, i, regionParam, ref cryInspectMes, ref cryInspectedInfo, runMode);
                        }
                        else
                        {
                            cryInspectedInfo.DefectAreaRation = 0;
                            cryInspectedInfo.DefectMaxArea = 0;
                            cryInspectedInfo.DefectNum = 0;
                            cryInspectedInfo.DefectLengthErrorSerious = 0;
                            cryInspectedInfo.DefectLengthErrorNum = 0;
                            cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
                        }

                        if (runMode == RunMode.单颗模式)
                        {
                            DefectRegion defectRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                            if (defectRegion != null)
                            {
                                defectRegion.methInspectInfos.Add(defectMethInfo);
                            }
                        }
                        JudgeStatus(i, regionParam, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);
                    }
                    catch (Exception ex)
                    {
                        cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        "999",
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);
                    }
                }
                #region 变量释放

                emptyRegion.Dispose();
                finalThresRegion.Dispose();
                inspectRegion.Dispose();
                tranRegion.Dispose();
                clipImage.Dispose();
                          
                isEqual.Dispose();
           
                #endregion
                inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
            }

        }
    

        public void StartDieInspect(HObject region, RegionParam regionParam, MatchResult matchResult, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, List<HObject> imgs = null)
        {
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                ///// <summary>
                ///// 检测参数
                ///// </summary>
                ThinkLineCryInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject emptyRegion;
                HObject finalThresRegion;
                HObject inspectRegion;
                HObject tranRegion;
                HObject clipImage;

                HOperatorSet.GenEmptyRegion(out emptyRegion);
                HOperatorSet.GenEmptyObj(out finalThresRegion);
                HOperatorSet.GenEmptyObj(out inspectRegion);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out clipImage);

                HTuple isEqual = new HTuple();

                #endregion

                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    try
                    {
                        cryInspectedInfo = new ThinkLineCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        cryInspectedInfo.RegionColor = regionParam.RegionColor;
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

                        clipImage.Dispose();
                        HOperatorSet.ReduceDomain(imgs[inspectParam.mImgType], cryInspectMes[i].AffineRegion, out clipImage);
                        tranRegion.Dispose();
                        HOperatorSet.VarThreshold(clipImage, out tranRegion, inspectParam.ClipHW, inspectParam.ClipHW, 0.01, 0.1, inspectParam.Polarity.ToString());
                        inspectRegion.Dispose();
                        HOperatorSet.ClosingRectangle1(tranRegion, out inspectRegion, inspectParam.ConcatSize, inspectParam.ConcatSize);


                        DefectInfo defectInfo_Thres = new DefectInfo("瑕疵初提取结果");
                        finalThresRegion.Dispose();
                        Thresholding(imgs, cryInspectMes[i].AffineRegion, defectInfo_Thres, runMode, regionParam.RegionName, out finalThresRegion);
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
                        }

                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(finalThresRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            if (runMode != RunMode.自动模式)
                            {
                                HOperatorSet.Union2(inspectResult.AllInspectRegion, finalThresRegion, out inspectResult.AllInspectRegion);
                            }
                            CalJudgeMes(finalThresRegion, i, regionParam, ref cryInspectMes, ref cryInspectedInfo, runMode);
                        }
                        else
                        {
                            cryInspectedInfo.DefectAreaRation = 0;
                            cryInspectedInfo.DefectMaxArea = 0;
                            cryInspectedInfo.DefectNum = 0;
                            cryInspectedInfo.DefectLengthErrorSerious = 0;
                            cryInspectedInfo.DefectLengthErrorNum = 0;
                            cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);
                        }

                        if (runMode == RunMode.单颗模式)
                        {
                            DefectRegion defectRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
                            if (defectRegion != null)
                            {
                                defectRegion.methInspectInfos.Add(defectMethInfo);
                            }
                        }
                        JudgeStatus(i, regionParam, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);
                    }
                    catch (Exception ex)
                    {
                        cryInspectMes[i].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        "999",
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);
                    }
                }
                #region 变量释放

                emptyRegion.Dispose();
                finalThresRegion.Dispose();
                inspectRegion.Dispose();
                tranRegion.Dispose();
                clipImage.Dispose();

                isEqual.Dispose();

                #endregion
                inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
            }
        }
    }

    public class ThinkLineBaseParam : BaseParam
    {

    }
    public class ThinkLineInspectParam : InspectParam
    {
        public int FuctionMode;

        [CategoryAttribute("基本参数"), DisplayName("断开宽高")]
        public double ConcatSize { get; set; } = 2.5;

        [CategoryAttribute("基本参数"), DisplayName("切割宽高")]
        public int ClipHW { get; set; } = 75;

        public int mPolarityType = 1;
        [XmlIgnore]
        public PolarityType Polarity
        {
            get { return (PolarityType)mPolarityType; }
            set { mPolarityType = (int)value; }
        }
        public int mImgType = 0;
        [XmlIgnore]
        public ImageType ImgType
        {
            get { return (ImageType)mImgType; }
            set { mImgType = (int)value; }
        }

  

    }

    public class ThinkLineJudgeParam : JudgeParam
    {
        /// <summary>
        /// 判断开启
        /// </summary>
        public int JudgeMode { get; set; }


        /// <summary>
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterSizeMin { get; set; } = 9;

        /// <summary>
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterSizeMax { get; set; } = 9999999999;

        /// <summary>
        /// 瑕疵最小面积
        /// </summary>
        public double DefectMinSize { get; set; } = 0;

        /// <summary>
        /// 瑕疵最大面积
        /// </summary>
        public double DefectMaxSize { get; set; } = 200;

        /// <summary>
        /// 瑕疵最大比例
        /// </summary>
        public double DefectRatioMax { get; set; } = 10;

        /// <summary>
        /// 瑕疵最小比例
        /// </summary>
        public double DefectRatioMin { get; set; } = 0;

        /// <summary>
        /// 瑕疵最少数目
        /// </summary>
        public double DefectNumMin { get; set; } = 5;

        /// <summary>
        /// 瑕疵最多数目
        /// </summary>
        public double DefectNumMax { get; set; } = 0;



        /// <summary>
        /// 瑕疵严重长度
        /// </summary>
        public double DefectSeriousLengthMax { get; set; }

        /// <summary>
        /// 瑕疵严重长度
        /// </summary>
        public double DefectSeriousLengthMin { get; set; }

        /// <summary>
        /// 瑕疵长度NG数目最少
        /// </summary>
        public double DefectLengthNumMin { get; set; }

        /// <summary>
        /// 瑕疵长度NG数目最多
        /// </summary>
        public double DefectLengthNumMax { get; set; }


        /// <summary>
        /// 瑕疵标准长度
        /// </summary>
        public double DefectStandLengthMin { get; set; }
        /// <summary>
        /// 瑕疵标准长度
        /// </summary>
        public double DefectStandLengthMax { get; set; }
        /// <summary>
        /// 该区域的标准大小
        /// </summary>
        public double StandardAreaSize { get; set; }
    }

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class ThinkLineCryInspectedInfo : CryInspectedInfo
    {
        public ThinkLineCryInspectedInfo(string dieTypeName,string dieName,string regionName, string methsName, InspectMethType inspectMethType) : base(dieTypeName,dieName, regionName, methsName, inspectMethType)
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
        /// 瑕疵严重异常长度
        /// </summary>
        [System.ComponentModel.DisplayName("长度严重异常数值")]
        public double DefectLengthErrorSerious { get; set; } = 0;
        /// <summary>
        /// 瑕疵长度异常数目
        /// </summary>
        [System.ComponentModel.DisplayName("长度异常数目")]
        public double DefectLengthErrorNum { get; set; } = 0;




    }
}
