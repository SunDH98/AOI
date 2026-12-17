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
    public class Meth_ColorDiff : ICOTInspectMeth,IUnionAnalyzeJudge
    {

        public Meth_ColorDiff(string regionDir, string methName)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.色差检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.色差检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.色差检测 + "_" + methName + "\\" + "BaseParam.xml";
               
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.色差检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.色差检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.色差检测.ToString() + "_" + methName + "初始化失败");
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

        public ColorDiffBaseParam baseParam = new ColorDiffBaseParam();
        public ColorDiffInspectParam inspectParam = new ColorDiffInspectParam();
        public ColorDiffJudgeParam judgeParam = new ColorDiffJudgeParam();

        

        public InitStatus initStatus;

        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_ColorDiff)
            {
                Meth_ColorDiff Meth = meth as Meth_ColorDiff;
                inspectParam = Meth.inspectParam;
      
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_ColorDiff)
            {
                Meth_ColorDiff Meth = meth as Meth_ColorDiff;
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
                switch ((MethColorDiffAnalyzeType)judgeParam.AnalyzeType)
                {
                    case MethColorDiffAnalyzeType.瑕疵大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectMinSize, judgeParam.DefectMaxSize);
                        break;
                    case MethColorDiffAnalyzeType.瑕疵比例大小:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectRatioMin, judgeParam.DefectRatioMax);
                        break;
                    case MethColorDiffAnalyzeType.瑕疵数目:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectNumMin, judgeParam.DefectNumMax);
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

        public BaseParam GetBaseParam()
        {
            return baseParam;
        }


        public bool InitParam()
        {
            try
            {

                XmlSerializer xsInspect = new XmlSerializer(typeof(ColorDiffInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(ColorDiffBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(ColorDiffJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as ColorDiffInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as ColorDiffJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as ColorDiffBaseParam;
                        stream.Close();
                    }
                }
                else
                {
                    initStatus = InitStatus.方法基础参数文件不存在;
                    return false;
                }
                //正常情况下除了第一次
                if (judgeParam.AnalyzeItems.Count != Enum.GetNames(typeof(MethColorDiffAnalyzeType)).Length)
                {
                    string[] judgeItems = Enum.GetNames(typeof(MethColorDiffAnalyzeType));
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
                //base.SaveParam();

                if (inspectParam != null)
                {
                    if (inspectParam is ColorDiffInspectParam)
                    {
                        this.inspectParam = inspectParam as ColorDiffInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is ColorDiffJudgeParam)
                    {
                        this.judgeParam = judgeParam as ColorDiffJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is ColorDiffBaseParam)
                    {
                        this.baseParam = baseParam as ColorDiffBaseParam;
                    }
                }

                XmlSerializer xsInspect = new XmlSerializer(typeof(ColorDiffInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(ColorDiffJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(ColorDiffBaseParam));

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
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.色差检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.色差检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.色差检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("方法:" + InspectMethType.色差检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);
                return false;
            }
        }

        public void DisposeData()
        {
          
        }
        #endregion

        #region old
        //public bool StartColorInspect(List<HObject> img, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{

        //    Inspect(img, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
        //    return true;
        //}
        //private void Inspect(List<HObject> imgs, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    //有无开启色差检测
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        DateTime dateTime1 = DateTime.Now;
        //        ColorDiffInspectedInfo InspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject emptyObj;
        //        HObject imgHReduced;
        //        HObject imgSReduced;
        //        HObject imgVReduced;
        //        HObject imgRReduced;
        //        HObject imgGReduced;
        //        HObject imgBReduced;
        //        HObject imgH;
        //        HObject imgS;
        //        HObject imgV;

        //        HObject regionH;
        //        HObject regionS;
        //        HObject regionV;
        //        HObject regionR;
        //        HObject regionG;
        //        HObject regionB;

        //        HObject aimRegion;
        //        HObject tranRegion1;
        //        HObject tranRegion;
        //        HObject partitionRegion;
        //        HObject selectRegion;
        //        HObject clipImage;
        //        HObject itemThreshold;

        //        HOperatorSet.GenEmptyObj(out emptyObj);
        //        HOperatorSet.GenEmptyObj(out imgHReduced);
        //        HOperatorSet.GenEmptyObj(out imgSReduced);
        //        HOperatorSet.GenEmptyObj(out imgVReduced);
        //        HOperatorSet.GenEmptyObj(out imgRReduced);
        //        HOperatorSet.GenEmptyObj(out imgGReduced);
        //        HOperatorSet.GenEmptyObj(out imgBReduced);
        //        HOperatorSet.GenEmptyObj(out imgH);
        //        HOperatorSet.GenEmptyObj(out imgS);
        //        HOperatorSet.GenEmptyObj(out imgV);
        //        HOperatorSet.GenEmptyObj(out regionH);
        //        HOperatorSet.GenEmptyObj(out regionS);
        //        HOperatorSet.GenEmptyObj(out regionV);
        //        HOperatorSet.GenEmptyObj(out regionR);
        //        HOperatorSet.GenEmptyObj(out regionG);
        //        HOperatorSet.GenEmptyObj(out regionB);
        //        HOperatorSet.GenEmptyObj(out aimRegion);
        //        HOperatorSet.GenEmptyObj(out partitionRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion1);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out selectRegion);
        //        HOperatorSet.GenEmptyObj(out clipImage);
        //        HOperatorSet.GenEmptyObj(out itemThreshold);

        //        HTuple isEqual = new HTuple();
        //        HTuple clipNum = new HTuple();
        //        HTuple Mean = new HTuple();
        //        HTuple Devia = new HTuple();
        //        HTuple ThreMin = new HTuple();
        //        HTuple ThreMax = new HTuple();

        //        //先转化图像
        //        imgH.Dispose(); imgS.Dispose(); imgV.Dispose();
        //        HOperatorSet.TransFromRgb(imgs[((int)ImageType.红)], imgs[((int)ImageType.绿)], imgs[((int)ImageType.蓝)], out imgH, out imgS, out imgV, "hsv");

        //        #endregion
        //        for (int CryIndex = 0; CryIndex < cryInspectMes.Count; CryIndex++)
        //        {
        //            try
        //            {
        //                //测试模式下不管OK  或者NG都要进行检测
        //                InspectedInfo = new ColorDiffInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName,regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                InspectedInfo.RegionColor = regionParam.RegionColor;
                      
        //                aimRegion.Dispose();
        //                HOperatorSet.GenEmptyObj(out aimRegion);

        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
        //                HObject tranRegionCopy;
        //                HOperatorSet.Union2(cryInspectMes[CryIndex].AffineRegion, aimRegion, out tranRegionCopy);
        //                aimRegion.Dispose();
        //                aimRegion = tranRegionCopy;
                  
        //                #region H通道判断
        //                if ((inspectParam.FuctionMode & 0x02) != 0)
        //                {
        //                    regionH.Dispose();
        //                    HOperatorSet.GenEmptyObj(out regionH);
                     
        //                    imgHReduced.Dispose();
        //                    HOperatorSet.ReduceDomain(imgH, cryInspectMes[CryIndex].AffineRegion, out imgHReduced);
        //                    if (inspectParam.HLimitUse)
        //                    {
        //                        HObject tran1;
        //                        HOperatorSet.Threshold(imgHReduced, out tran1, inspectParam.Hmin, inspectParam.Hmax);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("H通道界限结果", tran1.Clone()));
        //                        }
        //                        HObject tran;
        //                        HOperatorSet.Union2(regionH, tran1, out tran);
        //                        regionH.Dispose();
        //                        regionH = tran;
        //                    }
        //                    if (inspectParam.HGainUse)
        //                    {
        //                        if (inspectParam.HClip)
        //                        {
        //                            partitionRegion.Dispose();
        //                            HOperatorSet.PartitionRectangle(aimRegion, out partitionRegion, inspectParam.HClipSize, inspectParam.HClipSize);
        //                            tranRegion.Dispose();
        //                            HOperatorSet.SelectShape(partitionRegion, out tranRegion, "area", "and", 2, 9999999999999);
        //                            clipNum.Dispose();
        //                            HOperatorSet.CountObj(partitionRegion, out clipNum);
        //                            Mean.Dispose(); Devia.Dispose();
        //                            HOperatorSet.Intensity(partitionRegion, imgHReduced, out Mean, out Devia);
        //                            ThreMin.Dispose(); ThreMax.Dispose();
        //                            CalThresValue(inspectParam.HGainType,inspectParam.HGain,inspectParam.HSafe, Mean, Devia, out ThreMin, out ThreMax);
        //                            itemThreshold.Dispose();
        //                            HOperatorSet.GenEmptyObj(out itemThreshold);
        //                            for (int i = 0; i < clipNum; i++)
        //                            {
        //                                selectRegion.Dispose();
        //                                HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
        //                                clipImage.Dispose();
        //                                HOperatorSet.ReduceDomain(imgHReduced, selectRegion, out clipImage);
        //                                HObject gainRegion;
        //                                HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);

        //                                HObject tranRegion3;
        //                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion3);
        //                                itemThreshold.Dispose();
        //                                itemThreshold = tranRegion3;
        //                                gainRegion.Dispose();

        //                            }
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("H通道Gain结果", itemThreshold.Clone()));
        //                            }
        //                            HObject tran;
        //                            HOperatorSet.Union2(regionH, itemThreshold, out tran);
        //                            regionH.Dispose();
        //                            regionH = tran;
        //                        }
        //                        else
        //                        {
        //                            HObject tranH;
        //                            DynamicThd(imgHReduced, cryInspectMes[CryIndex].AffineRegion, inspectParam.HGain, inspectParam.HGainType, out tranH);
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("H通道Gain结果", tranH.Clone()));
        //                            }
        //                            HObject tranH2;
        //                            HOperatorSet.Union2(regionH, tranH, out tranH2);
        //                            regionH.Dispose();
        //                            regionH = tranH2;
        //                        }
        //                    }
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("H通道结果", regionH.Clone()));
        //                    }
        //                    HObject tran2;
        //                    HOperatorSet.Intersection(aimRegion, regionH, out tran2);
        //                    aimRegion.Dispose();
        //                    aimRegion = tran2;
        //                }
        //                #endregion
        //                #region S通道判断
        //                if ((inspectParam.FuctionMode & 0x04) != 0)
        //                {
        //                    regionS.Dispose();
        //                    HOperatorSet.GenEmptyObj(out regionS);
        //                    imgSReduced.Dispose();
        //                    HOperatorSet.ReduceDomain(imgS, cryInspectMes[CryIndex].AffineRegion, out imgSReduced);
        //                    if (inspectParam.SLimitUse)
        //                    {
        //                        HObject tran1;
        //                        HOperatorSet.Threshold(imgSReduced, out tran1, inspectParam.Smin, inspectParam.Smax);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("S通道界限结果", tran1.Clone()));
        //                        }
        //                        HObject tranS;
        //                        HOperatorSet.Union2(regionS, tran1, out tranS);
        //                        regionS.Dispose();
        //                        regionS = tranS;
        //                    }
        //                    if (inspectParam.SGainUse)
        //                    {
        //                        if (inspectParam.SClip)
        //                        {
        //                            partitionRegion.Dispose();
        //                            HOperatorSet.PartitionRectangle(aimRegion, out partitionRegion, inspectParam.SClipSize, inspectParam.SClipSize);
        //                            tranRegion.Dispose();
        //                            HOperatorSet.SelectShape(partitionRegion, out tranRegion, "area", "and", 2, 9999999999999);
        //                            clipNum.Dispose();
        //                            HOperatorSet.CountObj(partitionRegion, out clipNum);
        //                            Mean.Dispose(); Devia.Dispose();
        //                            HOperatorSet.Intensity(partitionRegion, imgSReduced, out Mean, out Devia);
        //                            ThreMin.Dispose(); ThreMax.Dispose();
        //                            CalThresValue(inspectParam.SGainType, inspectParam.SGain,inspectParam.SSafe, Mean, Devia, out ThreMin, out ThreMax);
        //                            itemThreshold.Dispose();
        //                            HOperatorSet.GenEmptyObj(out itemThreshold);
        //                            for (int i = 0; i < clipNum; i++)
        //                            {
        //                                selectRegion.Dispose();
        //                                HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
        //                                clipImage.Dispose();
        //                                HOperatorSet.ReduceDomain(imgSReduced, selectRegion, out clipImage);
        //                                HObject gainRegion;
        //                                HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);

        //                                HObject tranRegion3;
        //                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion3);
        //                                itemThreshold.Dispose();
        //                                itemThreshold = tranRegion3;
        //                                gainRegion.Dispose();

        //                            }
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("S通道Gain结果", itemThreshold.Clone()));
        //                            }
        //                            HObject tranS;
        //                            HOperatorSet.Union2(regionS, itemThreshold, out tranS);
        //                            regionS.Dispose();
        //                            regionS = tranS;
        //                        }
        //                        else
        //                        {
        //                            HObject tranS;
        //                            DynamicThd(imgSReduced, cryInspectMes[CryIndex].AffineRegion, inspectParam.SGain, inspectParam.SGainType, out tranS);
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("S通道Gain结果", tranS.Clone()));
        //                            }
        //                            HObject tranS1;
        //                            HOperatorSet.Union2(regionS, tranS, out tranS1);
        //                            regionS.Dispose();
        //                            regionS = tranS1;
        //                        }
        //                    }
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("S通道结果", regionS.Clone()));
        //                    }
        //                    HObject tran;
        //                    HOperatorSet.Intersection(aimRegion, regionS, out tran);
        //                    aimRegion.Dispose();
        //                    aimRegion = tran;
        //                }
        //                #endregion
        //                #region V通道判断
        //                if ((inspectParam.FuctionMode & 0x08) != 0)
        //                {
        //                    regionV.Dispose();
        //                    HOperatorSet.GenEmptyObj(out regionV);
        //                    imgVReduced.Dispose();
        //                    HOperatorSet.ReduceDomain(imgV, cryInspectMes[CryIndex].AffineRegion, out imgVReduced);
        //                    if (inspectParam.VLimitUse)
        //                    {
        //                        HObject tran1;
        //                        HOperatorSet.Threshold(imgVReduced, out tran1, inspectParam.Vmin, inspectParam.Vmax);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("V通道界限结果", tran1.Clone()));
        //                        }
        //                        HObject tran2;
        //                        HOperatorSet.Union2(regionV, tran1, out tran2);
        //                        regionV.Dispose();
        //                        regionV = tran2;
        //                    }
        //                    if (inspectParam.VGainUse)
        //                    {
        //                        if (inspectParam.VClip)
        //                        {
        //                            partitionRegion.Dispose();
        //                            HOperatorSet.PartitionRectangle(aimRegion, out partitionRegion, inspectParam.VClipSize, inspectParam.VClipSize);
        //                            tranRegion.Dispose();
        //                            HOperatorSet.SelectShape(partitionRegion, out tranRegion, "area", "and", 2, 9999999999999);
        //                            clipNum.Dispose();
        //                            HOperatorSet.CountObj(partitionRegion, out clipNum);
        //                            Mean.Dispose(); Devia.Dispose();
        //                            HOperatorSet.Intensity(partitionRegion, imgVReduced, out Mean, out Devia);
        //                            ThreMin.Dispose(); ThreMax.Dispose();
        //                            CalThresValue(inspectParam.VGainType, inspectParam.VGain,inspectParam.VSafe, Mean, Devia, out ThreMin, out ThreMax);
        //                            itemThreshold.Dispose();
        //                            HOperatorSet.GenEmptyObj(out itemThreshold);
        //                            for (int i = 0; i < clipNum; i++)
        //                            {
        //                                selectRegion.Dispose();
        //                                HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
        //                                clipImage.Dispose();
        //                                HOperatorSet.ReduceDomain(imgVReduced, selectRegion, out clipImage);
        //                                HObject gainRegion;
        //                                HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);

        //                                HObject tranRegion3;
        //                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion3);
        //                                itemThreshold.Dispose();
        //                                itemThreshold = tranRegion3;
        //                                gainRegion.Dispose();

        //                            }
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("V通道Gain结果", itemThreshold.Clone()));
        //                            }
        //                            HObject tranV;
        //                            HOperatorSet.Union2(regionV, itemThreshold, out tranV);
        //                            regionV.Dispose();
        //                            regionV = tranV;
        //                        }
        //                        else
        //                        {
        //                            HObject tranV;
        //                            DynamicThd(imgVReduced, cryInspectMes[CryIndex].AffineRegion, inspectParam.VGain, inspectParam.VGainType, out tranV);
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("V通道Gain结果", tranV.Clone()));
        //                            }
        //                            HObject tranV2;
        //                            HOperatorSet.Union2(tranV, regionV, out tranV2);
        //                            regionV.Dispose();
        //                            regionV = tranV2;
        //                        }
        //                    }
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("V通道结果", regionV.Clone()));
        //                    }
        //                    HObject tran;
        //                    HOperatorSet.Intersection(aimRegion, regionV, out tran);
        //                    aimRegion.Dispose();
        //                    aimRegion = tran;
        //                }
        //                #endregion
        //                #region R通道判断
        //                if ((inspectParam.FuctionMode & 0x10) != 0)
        //                {
        //                    regionR.Dispose();
        //                    HOperatorSet.GenEmptyObj(out regionR);
        //                    imgRReduced.Dispose();
        //                    HOperatorSet.ReduceDomain(imgs[((int)ImageType.红)], cryInspectMes[CryIndex].AffineRegion, out imgRReduced);
        //                    if (inspectParam.RLimitUse)
        //                    {
        //                        HObject tran1;
        //                        HOperatorSet.Threshold(imgRReduced, out tran1, inspectParam.Rmin, inspectParam.Rmax);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("R通道界限结果", tran1.Clone()));
        //                        }
        //                        HObject tran2;
        //                        HOperatorSet.Union2(regionR, tran1, out tran2);
        //                        regionR.Dispose();
        //                        regionR = tran2;
        //                    }
        //                    if (inspectParam.RGainUse)
        //                    {
        //                        if (inspectParam.RClip)
        //                        {
        //                            partitionRegion.Dispose();
        //                            HOperatorSet.PartitionRectangle(aimRegion, out partitionRegion, inspectParam.RClipSize, inspectParam.RClipSize);
        //                            tranRegion.Dispose();
        //                            HOperatorSet.SelectShape(partitionRegion, out tranRegion, "area", "and", 2, 9999999999999);
        //                            clipNum.Dispose();
        //                            HOperatorSet.CountObj(partitionRegion, out clipNum);
        //                            Mean.Dispose(); Devia.Dispose();
        //                            HOperatorSet.Intensity(partitionRegion, imgRReduced, out Mean, out Devia);
        //                            ThreMin.Dispose(); ThreMax.Dispose();
        //                            CalThresValue(inspectParam.RGainType, inspectParam.RGain,inspectParam.RSafe, Mean, Devia, out ThreMin, out ThreMax);
        //                            itemThreshold.Dispose();
        //                            HOperatorSet.GenEmptyObj(out itemThreshold);
        //                            for (int i = 0; i < clipNum; i++)
        //                            {
        //                                selectRegion.Dispose();
        //                                HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
        //                                clipImage.Dispose();
        //                                HOperatorSet.ReduceDomain(imgRReduced, selectRegion, out clipImage);
        //                                HObject gainRegion;
        //                                HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);

        //                                HObject tranRegion3;
        //                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion3);
        //                                itemThreshold.Dispose();
        //                                itemThreshold = tranRegion3;
        //                                gainRegion.Dispose();

        //                            }
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("R通道Gain结果", itemThreshold.Clone()));
        //                            }
        //                            HObject tranR;
        //                            HOperatorSet.Union2(regionR, itemThreshold, out tranR);
        //                            regionR.Dispose();
        //                            regionR = tranR;
        //                        }
        //                        else
        //                        {
        //                            HObject tranR;
        //                            DynamicThd(imgRReduced, cryInspectMes[CryIndex].AffineRegion, inspectParam.RGain, inspectParam.RGainType, out tranR);
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("R通道Gain结果", tranR.Clone()));
        //                            }
        //                            HObject tranR2;
        //                            HOperatorSet.Union2(regionR, tranR, out tranR2);
        //                            regionR.Dispose();
        //                            regionR = tranR2;
        //                        }
        //                    }
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("R通道结果", regionR.Clone()));
        //                    }
        //                    HObject tran;
        //                    HOperatorSet.Intersection(aimRegion, regionR, out tran);
        //                    aimRegion.Dispose();
        //                    aimRegion = tran;
        //                }
        //                #endregion
        //                #region G通道判断
        //                if ((inspectParam.FuctionMode & 0x20) != 0)
        //                {
        //                    regionG.Dispose();
        //                    HOperatorSet.GenEmptyObj(out regionG);
        //                    imgGReduced.Dispose();
        //                    HOperatorSet.ReduceDomain(imgs[((int)ImageType.绿)], cryInspectMes[CryIndex].AffineRegion, out imgGReduced);
        //                    if (inspectParam.GLimitUse)
        //                    {
        //                        HObject tran1;
        //                        HOperatorSet.Threshold(imgGReduced, out tran1, inspectParam.Gmin, inspectParam.Gmax);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("G通道界限结果", tran1.Clone()));
        //                        }
        //                        HObject tran2;
        //                        HOperatorSet.Union2(regionG, tran1, out tran2);
        //                        regionG.Dispose();
        //                        regionG = tran2;
        //                    }
        //                    if (inspectParam.GGainUse)
        //                    {
        //                        if (inspectParam.GClip)
        //                        {
        //                            partitionRegion.Dispose();
        //                            HOperatorSet.PartitionRectangle(aimRegion, out partitionRegion, inspectParam.GClipSize, inspectParam.GClipSize);
        //                            tranRegion.Dispose();
        //                            HOperatorSet.SelectShape(partitionRegion, out tranRegion, "area", "and", 2, 9999999999999);
        //                            clipNum.Dispose();
        //                            HOperatorSet.CountObj(partitionRegion, out clipNum);
        //                            Mean.Dispose(); Devia.Dispose();
        //                            HOperatorSet.Intensity(partitionRegion, imgGReduced, out Mean, out Devia);
        //                            ThreMin.Dispose(); ThreMax.Dispose();
        //                            CalThresValue(inspectParam.GGainType, inspectParam.GGain,inspectParam.GSafe, Mean, Devia, out ThreMin, out ThreMax);
        //                            itemThreshold.Dispose();
        //                            HOperatorSet.GenEmptyObj(out itemThreshold);
        //                            for (int i = 0; i < clipNum; i++)
        //                            {
        //                                selectRegion.Dispose();
        //                                HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
        //                                clipImage.Dispose();
        //                                HOperatorSet.ReduceDomain(imgGReduced, selectRegion, out clipImage);
        //                                HObject gainRegion;
        //                                HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);

        //                                HObject tranRegion3;
        //                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion3);
        //                                itemThreshold.Dispose();
        //                                itemThreshold = tranRegion3;
        //                                gainRegion.Dispose();

        //                            }
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("G通道Gain结果", itemThreshold.Clone()));
        //                            }
        //                            HObject tranG;
        //                            HOperatorSet.Union2(regionG, itemThreshold, out tranG);
        //                            regionG.Dispose();
        //                            regionG = tranG;
        //                        }
        //                        else
        //                        {
        //                            HObject tranG;
        //                            DynamicThd(imgGReduced, cryInspectMes[CryIndex].AffineRegion, inspectParam.GGain, inspectParam.GGainType, out tranG);
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("G通道Gain结果", tranG.Clone()));
        //                            }
        //                            HObject tranG2;
        //                            HOperatorSet.Union2(regionG, tranG, out tranG2);
        //                            regionG.Dispose();
        //                            regionG = tranG2;
        //                        }
        //                    }
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("G通道结果", regionG.Clone()));
        //                    }
        //                    HObject tran;
        //                    HOperatorSet.Intersection(aimRegion, regionG, out tran);
        //                    aimRegion.Dispose();
        //                    aimRegion = tran;
        //                }
        //                #endregion
        //                #region B通道判断
        //                if ((inspectParam.FuctionMode & 0x40) != 0)
        //                {
        //                    regionB.Dispose();
        //                    HOperatorSet.GenEmptyObj(out regionB);
        //                    imgBReduced.Dispose();
        //                    HOperatorSet.ReduceDomain(imgs[((int)ImageType.蓝)], cryInspectMes[CryIndex].AffineRegion, out imgBReduced);
        //                    if (inspectParam.BLimitUse)
        //                    {
        //                        HObject tran1;
        //                        HOperatorSet.Threshold(imgBReduced, out tran1, inspectParam.Bmin, inspectParam.Bmax);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            defectMethInfo.defectInfos.Add(new DefectInfo("B通道界限结果", tran1.Clone()));
        //                        }
        //                        HObject tran2;
        //                        HOperatorSet.Union2(regionB, tran1, out tran2);
        //                        regionB.Dispose();
        //                        regionB = tran2;
        //                    }
        //                    if (inspectParam.BGainUse)
        //                    {
        //                        if (inspectParam.BClip)
        //                        {
        //                            partitionRegion.Dispose();
        //                            HOperatorSet.PartitionRectangle(aimRegion, out partitionRegion, inspectParam.BClipSize, inspectParam.BClipSize);
        //                            tranRegion.Dispose();
        //                            HOperatorSet.SelectShape(partitionRegion, out tranRegion, "area", "and", 2, 9999999999999);
        //                            clipNum.Dispose();
        //                            HOperatorSet.CountObj(partitionRegion, out clipNum);
        //                            Mean.Dispose(); Devia.Dispose();
        //                            HOperatorSet.Intensity(partitionRegion, imgBReduced, out Mean, out Devia);
        //                            ThreMin.Dispose(); ThreMax.Dispose();
        //                            CalThresValue(inspectParam.BGainType, inspectParam.BGain,inspectParam.BSafe, Mean, Devia, out ThreMin, out ThreMax);
        //                            itemThreshold.Dispose();
        //                            HOperatorSet.GenEmptyObj(out itemThreshold);
        //                            for (int i = 0; i < clipNum; i++)
        //                            {
        //                                selectRegion.Dispose();
        //                                HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
        //                                clipImage.Dispose();
        //                                HOperatorSet.ReduceDomain(imgBReduced, selectRegion, out clipImage);
        //                                HObject gainRegion;
        //                                HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);

        //                                HObject tranRegion3;
        //                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion3);
        //                                itemThreshold.Dispose();
        //                                itemThreshold = tranRegion3;
        //                                gainRegion.Dispose();

        //                            }
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("B通道Gain结果", itemThreshold.Clone()));
        //                            }
        //                            HObject tranB;
        //                            HOperatorSet.Union2(regionB, itemThreshold, out tranB);
        //                            regionB.Dispose();
        //                            regionB = tranB;
        //                        }
        //                        else
        //                        {
        //                            HObject tranB;
        //                            DynamicThd(imgBReduced, cryInspectMes[CryIndex].AffineRegion, inspectParam.BGain, inspectParam.BGainType, out tranB);
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectMethInfo.defectInfos.Add(new DefectInfo("B通道Gain结果", tranB.Clone()));
        //                            }
        //                            HObject tranB2;
        //                            HOperatorSet.Union2(tranB, regionB, out tranB2);
        //                            regionB.Dispose();
        //                            regionB = tranB2;
        //                        }
        //                    }
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo("B通道结果", regionB.Clone()));
        //                    }
        //                    HObject tran;
        //                    HOperatorSet.Intersection(aimRegion, regionB, out tran);
        //                    aimRegion.Dispose();
        //                    aimRegion = tran;
        //                }
        //                #endregion

        //                if (inspectParam.DiffColor)
        //                {
        //                    HObject tran1;
        //                    HOperatorSet.Difference(cryInspectMes[CryIndex].AffineRegion, aimRegion, out tran1);
        //                    aimRegion.Dispose();
        //                    aimRegion = tran1;
        //                }

        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("瑕疵结果", aimRegion.Clone()));
        //                }
        //                if (runMode != RunMode.自动模式)
        //                {
        //                    HOperatorSet.Union2(inspectResult.AllInspectRegion, aimRegion, out inspectResult.AllInspectRegion);
        //                }
        //                CalJudgeMes(aimRegion, CryIndex, regionParam, ref cryInspectMes, ref InspectedInfo, runMode);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    DefectRegion defectRegion = cryInspectMes[CryIndex].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                    if (defectRegion != null)
        //                    {
        //                        defectRegion.methInspectInfos.Add(defectMethInfo);
        //                    }
        //                }
        //                #region 判断
        //                int regionIndex = regionParam.RegionIndex;
        //                // 判断大小
        //                //第三位 判断大小
        //                if ((judgeParam.JudgeMode & 0x04) != 0)
        //                {
        //                    if (judgeParam.JudgeDefectArea)
        //                    {
        //                        if (InspectedInfo.DefectMaxArea < judgeParam.DefectMaxSize && InspectedInfo.DefectMaxArea > judgeParam.DefectMinSize)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.瑕疵大小在设定范围内.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (InspectedInfo.DefectMaxArea > judgeParam.DefectMaxSize)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.瑕疵过大.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;

        //                        }
        //                        if (InspectedInfo.DefectMaxArea < judgeParam.DefectMinSize)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.瑕疵过小.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }
        //                    }
        //                }

        //                //判断比例
        //                //第四位 判断比例
        //                if ((judgeParam.JudgeMode & 0x08) != 0)
        //                {
        //                    if (judgeParam.JudgeDefectArea)
        //                    {
        //                        if (InspectedInfo.DefectAreaRation < judgeParam.DefectRatioMax && InspectedInfo.DefectAreaRation > judgeParam.DefectRatioMin)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.瑕疵比例在设定范围内.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (InspectedInfo.DefectAreaRation > judgeParam.DefectRatioMax)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.瑕疵比例过大.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }
        //                        if (InspectedInfo.DefectAreaRation < judgeParam.DefectRatioMin)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.瑕疵比例过小.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }
        //                    }
                         
        //                }

        //                //判断比例
        //                //第五位 判断个数
        //                if ((judgeParam.JudgeMode & 0x10) != 0)
        //                {
        //                    if (judgeParam.JudgeDefectArea)
        //                    {
        //                        if (InspectedInfo.DefectNum < judgeParam.DefectNumMax && InspectedInfo.DefectNum > judgeParam.DefectNumMin)
        //                        {
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.瑕疵数目在设定范围内.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        if (InspectedInfo.DefectNum > judgeParam.DefectNumMax)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.瑕疵数目过多.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }
        //                        if (InspectedInfo.DefectNum < judgeParam.DefectNumMin)
        //                        {
        //                            //判为NG
        //                            cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
        //                            commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                            CryNG.瑕疵数目过少.ToString(),
        //                            baseParam.MethNGBin,
        //                            regionParam.RegionColor.ToArgb(),
        //                            commonDatas.CurrentResultDataType));
        //                            goto JudegeStatusEnd;
        //                        }

        //                    }
                        
        //                }
        //                #endregion
        //            JudegeStatusEnd:;
        //            }
        //            catch (Exception ex)
        //            {
        //                cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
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
        //        emptyObj.Dispose();
        //        imgHReduced.Dispose();
        //        imgSReduced.Dispose();
        //        imgVReduced.Dispose();
        //        imgRReduced.Dispose();
        //        imgGReduced.Dispose();
        //        imgBReduced.Dispose();
        //        imgH.Dispose();
        //        imgS.Dispose();
        //        imgV.Dispose();
        //        regionH.Dispose();
        //        regionS.Dispose();
        //        regionV.Dispose();
        //        regionR.Dispose();
        //        regionG.Dispose();
        //        regionB.Dispose();
        //        aimRegion.Dispose();
        //        tranRegion1.Dispose();
        //        tranRegion.Dispose();
        //        partitionRegion.Dispose();
        //        selectRegion.Dispose();
        //        clipImage.Dispose();
        //        itemThreshold.Dispose();

        //        isEqual.Dispose();
        //        clipNum.Dispose();
        //        Mean.Dispose();
        //        Devia.Dispose();
        //        ThreMin.Dispose();
        //        ThreMax.Dispose();
        //        #endregion
        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //    }
        //}
        #endregion

        /// <summary>
        /// 计算用来判断的数据
        /// </summary>
        /// <returns></returns>
        private InspectRunStatus CalJudgeMes(HObject defectRegion, int CryIndex, RegionParam regionParam, ref List<CryInspectMes> cryInspectMes, ref ColorDiffInspectedInfo cryInspectedInfo, DefectMethInfo methInfo, RunMode runMode)
        {
            HObject defectJudgeRegion;
            HObject tranRegion;

            HOperatorSet.GenEmptyObj(out defectJudgeRegion);
            HOperatorSet.GenEmptyObj(out tranRegion);

            HTuple regionNum = new HTuple(), JudegeNum = new HTuple();
            HTuple hv_Area = new HTuple(), hv_MaxArea = new HTuple(), hv_SumArea = new HTuple(), hv_AreaRation = new HTuple();
       

            tranRegion.Dispose();
            HOperatorSet.Connection(defectRegion, out tranRegion);
         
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
              
                methInfo.defectInfos.Add(new DefectInfo(baseParam.MethName + "_滤除", defectJudgeRegion.Clone()));
                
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
             
                    hv_AreaRation.Dispose();
                    HOperatorSet.TupleDiv(hv_SumArea, regionParam.RegionStandArea, out hv_AreaRation);
                

                hv_AreaRation = hv_AreaRation * 100;
             

                cryInspectedInfo.DefectAreaRation = hv_AreaRation.D;
                cryInspectedInfo.DefectMaxArea = hv_MaxArea.D;
                cryInspectedInfo.DefectNum = JudegeNum;
              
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

            return InspectRunStatus.检测正常;
        }


        /// <summary>
        /// 计算gain值 min、max
        /// </summary>
        /// <param name="ho_Image"></param>
        /// <param name="ho_RegionAffineTrans"></param>
        /// <param name="hv_Min"></param>
        /// <param name="hv_Max"></param>
        /// <returns></returns>
        protected void DynamicThd(HObject cryImg, HObject affineRegion, double gainValue,double gainType, out HObject ThresRegion)
        {
            HOperatorSet.GenEmptyObj(out ThresRegion);

            int min1, max1;
            int Min = 0;
            int Max = 255;

            HTuple hv_Mean;
            HTuple hv_Deviation;
            HOperatorSet.Intensity(affineRegion, cryImg, out hv_Mean, out hv_Deviation);

            int mean = (int)(hv_Mean.D + (gainValue * hv_Mean.D));
            if (gainType == (int)PolarityType.亮)
            {
                if (mean > 255)
                {
                    mean = 255;
                }
                else if (mean < 0)
                {
                    mean = 0;
                }

                Min = mean;
            }
            else if (gainType == (int)PolarityType.暗)
            {
                if (mean < 0)
                {
                    mean = 0;
                }
                else if (mean > 255)
                {
                    mean = 255;
                }
                Max = mean;
            }
            hv_Mean.Dispose();
            hv_Deviation.Dispose();
            ThresRegion.Dispose();
            HOperatorSet.Threshold(cryImg, out ThresRegion, Min, Max);
        }
        protected void CalThresValue(int polarityType, double gainRatio,int safe, HTuple Mean, HTuple Devia, out HTuple Min, out HTuple Max)
        {
            Min = new HTuple();
            Max = new HTuple();
            for (int i = 0; i < Mean.Length; i++)
            {
                int mean = (int)(Mean[i].D + (gainRatio * Mean[i].D));
                if (polarityType == 1)
                {
                    if (mean > 255)
                    {
                        mean = 255;
                    }
                    else if (mean < 0)
                    {
                        mean = 0;
                    }
                    HTuple tran;
                    HOperatorSet.TupleConcat(Min, mean, out tran);
                    Min.Dispose();
                    Min = tran;
                    HTuple tran1;
                    HOperatorSet.TupleConcat(Max, 255, out tran1);
                    Max.Dispose();
                    Max = tran1;

                }
                else if (polarityType == 2)
                {
                    if (mean < 0)
                    {
                        mean = 0;
                    }
                    else if (mean > 255)
                    {
                        mean = 255;
                    }
                    HTuple tran;
                    HOperatorSet.TupleConcat(Min, 0, out tran);
                    Min.Dispose();
                    Min = tran;
                    HTuple tran1;
                    HOperatorSet.TupleConcat(Max, mean, out tran1);
                    Max.Dispose();
                    Max = tran1;
                }
            }

            #region 根据安全值对出现异常瑕疵的剔除

            if (polarityType == 1)
            {
                CalAveragerThresValue(safe, ref Min);
            }
            else if (polarityType == 2)
            {
                CalAveragerThresValue(safe, ref Max);
            }
            #endregion 
        }
        protected void CalAveragerThresValue(int saveValue, ref HTuple AverageValue)
        {
            #region 根据安全值对出现异常瑕疵的剔除
            HTuple Media = new HTuple();
            HTuple constTupleHigh = new HTuple(), constTupleLow = new HTuple();
            HTuple high = new HTuple(), low = new HTuple();
            HTuple lowTuple = new HTuple(), highTuple = new HTuple();

            Media.Dispose();
            HOperatorSet.TupleMedian(AverageValue, out Media);
            constTupleHigh.Dispose();
            HOperatorSet.TupleGenConst(AverageValue.Length, Media + saveValue, out constTupleHigh);
            constTupleLow.Dispose();
            HOperatorSet.TupleGenConst(AverageValue.Length, Media - saveValue, out constTupleLow);

            high.Dispose();
            HOperatorSet.TupleGreaterElem(AverageValue, constTupleHigh, out high);
            low.Dispose();
            HOperatorSet.TupleLessElem(AverageValue, constTupleLow, out low);

            lowTuple.Dispose();
            HOperatorSet.TupleFind(low, 1, out lowTuple);
            highTuple.Dispose();
            HOperatorSet.TupleFind(high, 1, out highTuple);

            if (lowTuple.Length > 0 && lowTuple != -1)
            {
                HTuple tran;
                HOperatorSet.TupleReplace(AverageValue, lowTuple, Media - saveValue, out tran);
                AverageValue.Dispose();
                AverageValue = tran;
            }
            if (highTuple.Length > 0 && highTuple != -1)
            {
                HTuple tran1;
                HOperatorSet.TupleReplace(AverageValue, highTuple, Media + saveValue, out tran1);
                AverageValue.Dispose();
                AverageValue = tran1;
            }

            Media.Dispose();
            constTupleHigh.Dispose();
            constTupleLow.Dispose();
            high.Dispose();
            low.Dispose();
            lowTuple.Dispose();
            highTuple.Dispose();

            #endregion
        }

        public void StartDieInspect(List<HObject> globalImgs,HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            //有无开启色差检测
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                #region 变量定义
                DateTime dateTime1 = DateTime.Now;
                ColorDiffInspectedInfo InspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject emptyObj;
                HObject imgHReduced;
                HObject imgSReduced;
                HObject imgVReduced;
                HObject imgRReduced;
                HObject imgGReduced;
                HObject imgBReduced;
                HObject imgH;
                HObject imgS;
                HObject imgV;

                HObject regionH;
                HObject regionS;
                HObject regionV;
                HObject regionR;
                HObject regionG;
                HObject regionB;

                HObject aimRegion;
                HObject tranRegion1;
                HObject tranRegion;
                HObject partitionRegion;
                HObject selectRegion;
                HObject clipImage;
                HObject itemThreshold;

                HOperatorSet.GenEmptyObj(out emptyObj);
                HOperatorSet.GenEmptyObj(out imgHReduced);
                HOperatorSet.GenEmptyObj(out imgSReduced);
                HOperatorSet.GenEmptyObj(out imgVReduced);
                HOperatorSet.GenEmptyObj(out imgRReduced);
                HOperatorSet.GenEmptyObj(out imgGReduced);
                HOperatorSet.GenEmptyObj(out imgBReduced);
                HOperatorSet.GenEmptyObj(out imgH);
                HOperatorSet.GenEmptyObj(out imgS);
                HOperatorSet.GenEmptyObj(out imgV);
                HOperatorSet.GenEmptyObj(out regionH);
                HOperatorSet.GenEmptyObj(out regionS);
                HOperatorSet.GenEmptyObj(out regionV);
                HOperatorSet.GenEmptyObj(out regionR);
                HOperatorSet.GenEmptyObj(out regionG);
                HOperatorSet.GenEmptyObj(out regionB);
                HOperatorSet.GenEmptyObj(out aimRegion);
                HOperatorSet.GenEmptyObj(out partitionRegion);
                HOperatorSet.GenEmptyObj(out tranRegion1);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out selectRegion);
                HOperatorSet.GenEmptyObj(out clipImage);
                HOperatorSet.GenEmptyObj(out itemThreshold);

                HTuple isEqual = new HTuple();
                HTuple clipNum = new HTuple();
                HTuple Mean = new HTuple();
                HTuple Devia = new HTuple();
                HTuple ThreMin = new HTuple();
                HTuple ThreMax = new HTuple();

                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;
                string ErrorLocal = commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName;


                List<HObject> inspectImg;

                #endregion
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
                        InspectedInfo = new ColorDiffInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                      

                        aimRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out aimRegion);

                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                        HObject tranRegionCopy;
                        HOperatorSet.Union2(region, aimRegion, out tranRegionCopy);
                        aimRegion.Dispose();
                        aimRegion = tranRegionCopy;

                        if ((inspectParam.FuctionMode & 0x02) != 0|| (inspectParam.FuctionMode & 0x04) != 0|| (inspectParam.FuctionMode & 0x08) != 0)
                        {
                            //先转化图像
                            imgH.Dispose(); imgS.Dispose(); imgV.Dispose();
                            HOperatorSet.TransFromRgb(inspectImg[((int)ImageType.红)], inspectImg[((int)ImageType.绿)], inspectImg[((int)ImageType.蓝)], out imgH, out imgS, out imgV, "hsv");

                            #region H通道判断
                            if ((inspectParam.FuctionMode & 0x02) != 0)
                            {
                                regionH.Dispose();
                                HOperatorSet.GenEmptyObj(out regionH);

                                imgHReduced.Dispose();
                                HOperatorSet.ReduceDomain(imgH, region, out imgHReduced);
                                if (inspectParam.HLimitUse)
                                {
                                    HObject tran1;
                                    HOperatorSet.Threshold(imgHReduced, out tran1, inspectParam.Hmin, inspectParam.Hmax);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("H通道界限结果", tran1.Clone()));
                                    }
                                    HObject tran;
                                    HOperatorSet.Union2(regionH, tran1, out tran);
                                    regionH.Dispose();
                                    regionH = tran;
                                }
                                if (inspectParam.HGainUse)
                                {
                                    if (inspectParam.HClip)
                                    {
                                        partitionRegion.Dispose();
                                        HOperatorSet.PartitionRectangle(aimRegion, out partitionRegion, inspectParam.HClipSize, inspectParam.HClipSize);
                                        tranRegion.Dispose();
                                        HOperatorSet.SelectShape(partitionRegion, out tranRegion, "area", "and", 2, 9999999999999);
                                        clipNum.Dispose();
                                        HOperatorSet.CountObj(partitionRegion, out clipNum);
                                        Mean.Dispose(); Devia.Dispose();
                                        HOperatorSet.Intensity(partitionRegion, imgHReduced, out Mean, out Devia);
                                        ThreMin.Dispose(); ThreMax.Dispose();
                                        CalThresValue(inspectParam.HGainType, inspectParam.HGain, inspectParam.HSafe, Mean, Devia, out ThreMin, out ThreMax);
                                        itemThreshold.Dispose();
                                        HOperatorSet.GenEmptyObj(out itemThreshold);
                                        for (int i = 0; i < clipNum; i++)
                                        {
                                            selectRegion.Dispose();
                                            HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                            clipImage.Dispose();
                                            HOperatorSet.ReduceDomain(imgHReduced, selectRegion, out clipImage);
                                            HObject gainRegion;
                                            HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);

                                            HObject tranRegion3;
                                            HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion3);
                                            itemThreshold.Dispose();
                                            itemThreshold = tranRegion3;
                                            gainRegion.Dispose();

                                        }
                                        if (runMode == RunMode.单颗模式)
                                        {
                                            defectMethInfo.defectInfos.Add(new DefectInfo("H通道Gain结果", itemThreshold.Clone()));
                                        }
                                        HObject tran;
                                        HOperatorSet.Union2(regionH, itemThreshold, out tran);
                                        regionH.Dispose();
                                        regionH = tran;
                                    }
                                    else
                                    {
                                        HObject tranH;
                                        DynamicThd(imgHReduced, region, inspectParam.HGain, inspectParam.HGainType, out tranH);
                                        if (runMode == RunMode.单颗模式)
                                        {
                                            defectMethInfo.defectInfos.Add(new DefectInfo("H通道Gain结果", tranH.Clone()));
                                        }
                                        HObject tranH2;
                                        HOperatorSet.Union2(regionH, tranH, out tranH2);
                                        regionH.Dispose();
                                        regionH = tranH2;
                                    }
                                }
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("H通道结果", regionH.Clone()));
                                }
                                HObject tran2;
                                HOperatorSet.Intersection(aimRegion, regionH, out tran2);
                                aimRegion.Dispose();
                                aimRegion = tran2;
                            }
                            #endregion
                            #region S通道判断
                            if ((inspectParam.FuctionMode & 0x04) != 0)
                            {
                                regionS.Dispose();
                                HOperatorSet.GenEmptyObj(out regionS);
                                imgSReduced.Dispose();
                                HOperatorSet.ReduceDomain(imgS, region, out imgSReduced);
                                if (inspectParam.SLimitUse)
                                {
                                    HObject tran1;
                                    HOperatorSet.Threshold(imgSReduced, out tran1, inspectParam.Smin, inspectParam.Smax);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("S通道界限结果", tran1.Clone()));
                                    }
                                    HObject tranS;
                                    HOperatorSet.Union2(regionS, tran1, out tranS);
                                    regionS.Dispose();
                                    regionS = tranS;
                                }
                                if (inspectParam.SGainUse)
                                {
                                    if (inspectParam.SClip)
                                    {
                                        partitionRegion.Dispose();
                                        HOperatorSet.PartitionRectangle(aimRegion, out partitionRegion, inspectParam.SClipSize, inspectParam.SClipSize);
                                        tranRegion.Dispose();
                                        HOperatorSet.SelectShape(partitionRegion, out tranRegion, "area", "and", 2, 9999999999999);
                                        clipNum.Dispose();
                                        HOperatorSet.CountObj(partitionRegion, out clipNum);
                                        Mean.Dispose(); Devia.Dispose();
                                        HOperatorSet.Intensity(partitionRegion, imgSReduced, out Mean, out Devia);
                                        ThreMin.Dispose(); ThreMax.Dispose();
                                        CalThresValue(inspectParam.SGainType, inspectParam.SGain, inspectParam.SSafe, Mean, Devia, out ThreMin, out ThreMax);
                                        itemThreshold.Dispose();
                                        HOperatorSet.GenEmptyObj(out itemThreshold);
                                        for (int i = 0; i < clipNum; i++)
                                        {
                                            selectRegion.Dispose();
                                            HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                            clipImage.Dispose();
                                            HOperatorSet.ReduceDomain(imgSReduced, selectRegion, out clipImage);
                                            HObject gainRegion;
                                            HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);

                                            HObject tranRegion3;
                                            HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion3);
                                            itemThreshold.Dispose();
                                            itemThreshold = tranRegion3;
                                            gainRegion.Dispose();

                                        }
                                        if (runMode == RunMode.单颗模式)
                                        {
                                            defectMethInfo.defectInfos.Add(new DefectInfo("S通道Gain结果", itemThreshold.Clone()));
                                        }
                                        HObject tranS;
                                        HOperatorSet.Union2(regionS, itemThreshold, out tranS);
                                        regionS.Dispose();
                                        regionS = tranS;
                                    }
                                    else
                                    {
                                        HObject tranS;
                                        DynamicThd(imgSReduced, region, inspectParam.SGain, inspectParam.SGainType, out tranS);
                                        if (runMode == RunMode.单颗模式)
                                        {
                                            defectMethInfo.defectInfos.Add(new DefectInfo("S通道Gain结果", tranS.Clone()));
                                        }
                                        HObject tranS1;
                                        HOperatorSet.Union2(regionS, tranS, out tranS1);
                                        regionS.Dispose();
                                        regionS = tranS1;
                                    }
                                }
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("S通道结果", regionS.Clone()));
                                }
                                HObject tran;
                                HOperatorSet.Intersection(aimRegion, regionS, out tran);
                                aimRegion.Dispose();
                                aimRegion = tran;
                            }
                            #endregion
                            #region V通道判断
                            if ((inspectParam.FuctionMode & 0x08) != 0)
                            {
                                regionV.Dispose();
                                HOperatorSet.GenEmptyObj(out regionV);
                                imgVReduced.Dispose();
                                HOperatorSet.ReduceDomain(imgV, region, out imgVReduced);
                                if (inspectParam.VLimitUse)
                                {
                                    HObject tran1;
                                    HOperatorSet.Threshold(imgVReduced, out tran1, inspectParam.Vmin, inspectParam.Vmax);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("V通道界限结果", tran1.Clone()));
                                    }
                                    HObject tran2;
                                    HOperatorSet.Union2(regionV, tran1, out tran2);
                                    regionV.Dispose();
                                    regionV = tran2;
                                }
                                if (inspectParam.VGainUse)
                                {
                                    if (inspectParam.VClip)
                                    {
                                        partitionRegion.Dispose();
                                        HOperatorSet.PartitionRectangle(aimRegion, out partitionRegion, inspectParam.VClipSize, inspectParam.VClipSize);
                                        tranRegion.Dispose();
                                        HOperatorSet.SelectShape(partitionRegion, out tranRegion, "area", "and", 2, 9999999999999);
                                        clipNum.Dispose();
                                        HOperatorSet.CountObj(partitionRegion, out clipNum);
                                        Mean.Dispose(); Devia.Dispose();
                                        HOperatorSet.Intensity(partitionRegion, imgVReduced, out Mean, out Devia);
                                        ThreMin.Dispose(); ThreMax.Dispose();
                                        CalThresValue(inspectParam.VGainType, inspectParam.VGain, inspectParam.VSafe, Mean, Devia, out ThreMin, out ThreMax);
                                        itemThreshold.Dispose();
                                        HOperatorSet.GenEmptyObj(out itemThreshold);
                                        for (int i = 0; i < clipNum; i++)
                                        {
                                            selectRegion.Dispose();
                                            HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                            clipImage.Dispose();
                                            HOperatorSet.ReduceDomain(imgVReduced, selectRegion, out clipImage);
                                            HObject gainRegion;
                                            HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);

                                            HObject tranRegion3;
                                            HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion3);
                                            itemThreshold.Dispose();
                                            itemThreshold = tranRegion3;
                                            gainRegion.Dispose();

                                        }
                                        if (runMode == RunMode.单颗模式)
                                        {
                                            defectMethInfo.defectInfos.Add(new DefectInfo("V通道Gain结果", itemThreshold.Clone()));
                                        }
                                        HObject tranV;
                                        HOperatorSet.Union2(regionV, itemThreshold, out tranV);
                                        regionV.Dispose();
                                        regionV = tranV;
                                    }
                                    else
                                    {
                                        HObject tranV;
                                        DynamicThd(imgVReduced, region, inspectParam.VGain, inspectParam.VGainType, out tranV);
                                        if (runMode == RunMode.单颗模式)
                                        {
                                            defectMethInfo.defectInfos.Add(new DefectInfo("V通道Gain结果", tranV.Clone()));
                                        }
                                        HObject tranV2;
                                        HOperatorSet.Union2(tranV, regionV, out tranV2);
                                        regionV.Dispose();
                                        regionV = tranV2;
                                    }
                                }
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("V通道结果", regionV.Clone()));
                                }
                                HObject tran;
                                HOperatorSet.Intersection(aimRegion, regionV, out tran);
                                aimRegion.Dispose();
                                aimRegion = tran;
                            }
                            #endregion
                        }

                        #region R通道判断
                        if ((inspectParam.FuctionMode & 0x10) != 0)
                        {
                            regionR.Dispose();
                            HOperatorSet.GenEmptyObj(out regionR);
                            imgRReduced.Dispose();
                            HOperatorSet.ReduceDomain(inspectImg[((int)ImageType.红)], region, out imgRReduced);
                            if (inspectParam.RLimitUse)
                            {
                                HObject tran1;
                                HOperatorSet.Threshold(imgRReduced, out tran1, inspectParam.Rmin, inspectParam.Rmax);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("R通道界限结果", tran1.Clone()));
                                }
                                HObject tran2;
                                HOperatorSet.Union2(regionR, tran1, out tran2);
                                regionR.Dispose();
                                regionR = tran2;
                            }
                            if (inspectParam.RGainUse)
                            {
                                if (inspectParam.RClip)
                                {
                                    partitionRegion.Dispose();
                                    HOperatorSet.PartitionRectangle(aimRegion, out partitionRegion, inspectParam.RClipSize, inspectParam.RClipSize);
                                    tranRegion.Dispose();
                                    HOperatorSet.SelectShape(partitionRegion, out tranRegion, "area", "and", 2, 9999999999999);
                                    clipNum.Dispose();
                                    HOperatorSet.CountObj(partitionRegion, out clipNum);
                                    Mean.Dispose(); Devia.Dispose();
                                    HOperatorSet.Intensity(partitionRegion, imgRReduced, out Mean, out Devia);
                                    ThreMin.Dispose(); ThreMax.Dispose();
                                    CalThresValue(inspectParam.RGainType, inspectParam.RGain, inspectParam.RSafe, Mean, Devia, out ThreMin, out ThreMax);
                                    itemThreshold.Dispose();
                                    HOperatorSet.GenEmptyObj(out itemThreshold);
                                    for (int i = 0; i < clipNum; i++)
                                    {
                                        selectRegion.Dispose();
                                        HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                        clipImage.Dispose();
                                        HOperatorSet.ReduceDomain(imgRReduced, selectRegion, out clipImage);
                                        HObject gainRegion;
                                        HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);

                                        HObject tranRegion3;
                                        HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion3);
                                        itemThreshold.Dispose();
                                        itemThreshold = tranRegion3;
                                        gainRegion.Dispose();

                                    }
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("R通道Gain结果", itemThreshold.Clone()));
                                    }
                                    HObject tranR;
                                    HOperatorSet.Union2(regionR, itemThreshold, out tranR);
                                    regionR.Dispose();
                                    regionR = tranR;
                                }
                                else
                                {
                                    HObject tranR;
                                    DynamicThd(imgRReduced, region, inspectParam.RGain, inspectParam.RGainType, out tranR);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("R通道Gain结果", tranR.Clone()));
                                    }
                                    HObject tranR2;
                                    HOperatorSet.Union2(regionR, tranR, out tranR2);
                                    regionR.Dispose();
                                    regionR = tranR2;
                                }
                            }
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("R通道结果", regionR.Clone()));
                            }
                            HObject tran;
                            HOperatorSet.Intersection(aimRegion, regionR, out tran);
                            aimRegion.Dispose();
                            aimRegion = tran;
                        }
                        #endregion
                        #region G通道判断
                        if ((inspectParam.FuctionMode & 0x20) != 0)
                        {
                            regionG.Dispose();
                            HOperatorSet.GenEmptyObj(out regionG);
                            imgGReduced.Dispose();
                            HOperatorSet.ReduceDomain(inspectImg[((int)ImageType.绿)], region, out imgGReduced);
                            if (inspectParam.GLimitUse)
                            {
                                HObject tran1;
                                HOperatorSet.Threshold(imgGReduced, out tran1, inspectParam.Gmin, inspectParam.Gmax);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("G通道界限结果", tran1.Clone()));
                                }
                                HObject tran2;
                                HOperatorSet.Union2(regionG, tran1, out tran2);
                                regionG.Dispose();
                                regionG = tran2;
                            }
                            if (inspectParam.GGainUse)
                            {
                                if (inspectParam.GClip)
                                {
                                    partitionRegion.Dispose();
                                    HOperatorSet.PartitionRectangle(aimRegion, out partitionRegion, inspectParam.GClipSize, inspectParam.GClipSize);
                                    tranRegion.Dispose();
                                    HOperatorSet.SelectShape(partitionRegion, out tranRegion, "area", "and", 2, 9999999999999);
                                    clipNum.Dispose();
                                    HOperatorSet.CountObj(partitionRegion, out clipNum);
                                    Mean.Dispose(); Devia.Dispose();
                                    HOperatorSet.Intensity(partitionRegion, imgGReduced, out Mean, out Devia);
                                    ThreMin.Dispose(); ThreMax.Dispose();
                                    CalThresValue(inspectParam.GGainType, inspectParam.GGain, inspectParam.GSafe, Mean, Devia, out ThreMin, out ThreMax);
                                    itemThreshold.Dispose();
                                    HOperatorSet.GenEmptyObj(out itemThreshold);
                                    for (int i = 0; i < clipNum; i++)
                                    {
                                        selectRegion.Dispose();
                                        HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                        clipImage.Dispose();
                                        HOperatorSet.ReduceDomain(imgGReduced, selectRegion, out clipImage);
                                        HObject gainRegion;
                                        HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);

                                        HObject tranRegion3;
                                        HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion3);
                                        itemThreshold.Dispose();
                                        itemThreshold = tranRegion3;
                                        gainRegion.Dispose();

                                    }
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("G通道Gain结果", itemThreshold.Clone()));
                                    }
                                    HObject tranG;
                                    HOperatorSet.Union2(regionG, itemThreshold, out tranG);
                                    regionG.Dispose();
                                    regionG = tranG;
                                }
                                else
                                {
                                    HObject tranG;
                                    DynamicThd(imgGReduced, region, inspectParam.GGain, inspectParam.GGainType, out tranG);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("G通道Gain结果", tranG.Clone()));
                                    }
                                    HObject tranG2;
                                    HOperatorSet.Union2(regionG, tranG, out tranG2);
                                    regionG.Dispose();
                                    regionG = tranG2;
                                }
                            }
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("G通道结果", regionG.Clone()));
                            }
                            HObject tran;
                            HOperatorSet.Intersection(aimRegion, regionG, out tran);
                            aimRegion.Dispose();
                            aimRegion = tran;
                        }
                        #endregion
                        #region B通道判断
                        if ((inspectParam.FuctionMode & 0x40) != 0)
                        {
                            regionB.Dispose();
                            HOperatorSet.GenEmptyObj(out regionB);
                            imgBReduced.Dispose();
                            HOperatorSet.ReduceDomain(inspectImg[((int)ImageType.蓝)], region, out imgBReduced);
                            if (inspectParam.BLimitUse)
                            {
                                HObject tran1;
                                HOperatorSet.Threshold(imgBReduced, out tran1, inspectParam.Bmin, inspectParam.Bmax);
                                if (runMode == RunMode.单颗模式)
                                {
                                    defectMethInfo.defectInfos.Add(new DefectInfo("B通道界限结果", tran1.Clone()));
                                }
                                HObject tran2;
                                HOperatorSet.Union2(regionB, tran1, out tran2);
                                regionB.Dispose();
                                regionB = tran2;
                            }
                            if (inspectParam.BGainUse)
                            {
                                if (inspectParam.BClip)
                                {
                                    partitionRegion.Dispose();
                                    HOperatorSet.PartitionRectangle(aimRegion, out partitionRegion, inspectParam.BClipSize, inspectParam.BClipSize);
                                    tranRegion.Dispose();
                                    HOperatorSet.SelectShape(partitionRegion, out tranRegion, "area", "and", 2, 9999999999999);
                                    clipNum.Dispose();
                                    HOperatorSet.CountObj(partitionRegion, out clipNum);
                                    Mean.Dispose(); Devia.Dispose();
                                    HOperatorSet.Intensity(partitionRegion, imgBReduced, out Mean, out Devia);
                                    ThreMin.Dispose(); ThreMax.Dispose();
                                    CalThresValue(inspectParam.BGainType, inspectParam.BGain, inspectParam.BSafe, Mean, Devia, out ThreMin, out ThreMax);
                                    itemThreshold.Dispose();
                                    HOperatorSet.GenEmptyObj(out itemThreshold);
                                    for (int i = 0; i < clipNum; i++)
                                    {
                                        selectRegion.Dispose();
                                        HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                        clipImage.Dispose();
                                        HOperatorSet.ReduceDomain(imgBReduced, selectRegion, out clipImage);
                                        HObject gainRegion;
                                        HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);

                                        HObject tranRegion3;
                                        HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion3);
                                        itemThreshold.Dispose();
                                        itemThreshold = tranRegion3;
                                        gainRegion.Dispose();

                                    }
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("B通道Gain结果", itemThreshold.Clone()));
                                    }
                                    HObject tranB;
                                    HOperatorSet.Union2(regionB, itemThreshold, out tranB);
                                    regionB.Dispose();
                                    regionB = tranB;
                                }
                                else
                                {
                                    HObject tranB;
                                    DynamicThd(imgBReduced, region, inspectParam.BGain, inspectParam.BGainType, out tranB);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectMethInfo.defectInfos.Add(new DefectInfo("B通道Gain结果", tranB.Clone()));
                                    }
                                    HObject tranB2;
                                    HOperatorSet.Union2(tranB, regionB, out tranB2);
                                    regionB.Dispose();
                                    regionB = tranB2;
                                }
                            }
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo("B通道结果", regionB.Clone()));
                            }
                            HObject tran;
                            HOperatorSet.Intersection(aimRegion, regionB, out tran);
                            aimRegion.Dispose();
                            aimRegion = tran;
                        }
                        #endregion

                        if (inspectParam.DiffColor)
                        {
                            HObject tran1;
                            HOperatorSet.Difference(region, aimRegion, out tran1);
                            aimRegion.Dispose();
                            aimRegion = tran1;
                        }

                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("瑕疵结果", aimRegion.Clone()));
                        }
                        if (runMode != RunMode.自动模式)
                        {
                            HObject tran;
                            HOperatorSet.Union2(cryInspectMes[CryIndex].CryDefectArea, aimRegion, out tran);
                            cryInspectMes[CryIndex].CryDefectArea.Dispose();
                            cryInspectMes[CryIndex].CryDefectArea = tran;
                           
                        }
                        CalJudgeMes(aimRegion, CryIndex, regionParam, ref cryInspectMes, ref InspectedInfo, defectMethInfo,runMode);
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
                        //    int regionIndex = regionParam.RegionIndex;
                        //    // 判断大小
                        //    //第三位 判断大小
                        //    if ((judgeParam.JudgeMode & 0x04) != 0)
                        //    {
                        //        if (judgeParam.JudgeDefectArea)
                        //        {
                        //            if (InspectedInfo.DefectMaxArea < judgeParam.DefectMaxSize && InspectedInfo.DefectMaxArea > judgeParam.DefectMinSize)
                        //            {
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" +commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.瑕疵大小在设定范围内.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                goto JudegeStatusEnd;
                        //            }
                        //        }
                        //        else
                        //        {
                        //            if (InspectedInfo.DefectMaxArea > judgeParam.DefectMaxSize)
                        //            {
                        //                //判为NG
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                  commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.瑕疵过大.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                goto JudegeStatusEnd;

                        //            }
                        //            if (InspectedInfo.DefectMaxArea < judgeParam.DefectMinSize)
                        //            {
                        //                //判为NG
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                  commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.瑕疵过小.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                goto JudegeStatusEnd;
                        //            }
                        //        }
                        //    }

                        //    //判断比例
                        //    //第四位 判断比例
                        //    if ((judgeParam.JudgeMode & 0x08) != 0)
                        //    {
                        //        if (judgeParam.JudgeDefectArea)
                        //        {
                        //            if (InspectedInfo.DefectAreaRation < judgeParam.DefectRatioMax && InspectedInfo.DefectAreaRation > judgeParam.DefectRatioMin)
                        //            {
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                  commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.瑕疵比例在设定范围内.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                goto JudegeStatusEnd;
                        //            }
                        //        }
                        //        else
                        //        {
                        //            if (InspectedInfo.DefectAreaRation > judgeParam.DefectRatioMax)
                        //            {
                        //                //判为NG
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                  commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.瑕疵比例过大.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                goto JudegeStatusEnd;
                        //            }
                        //            if (InspectedInfo.DefectAreaRation < judgeParam.DefectRatioMin)
                        //            {
                        //                //判为NG
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                 commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.瑕疵比例过小.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                goto JudegeStatusEnd;
                        //            }
                        //        }

                        //    }

                        //    //判断比例
                        //    //第五位 判断个数
                        //    if ((judgeParam.JudgeMode & 0x10) != 0)
                        //    {
                        //        if (judgeParam.JudgeDefectArea)
                        //        {
                        //            if (InspectedInfo.DefectNum < judgeParam.DefectNumMax && InspectedInfo.DefectNum > judgeParam.DefectNumMin)
                        //            {
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                  commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.瑕疵数目在设定范围内.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                goto JudegeStatusEnd;
                        //            }
                        //        }
                        //        else
                        //        {
                        //            if (InspectedInfo.DefectNum > judgeParam.DefectNumMax)
                        //            {
                        //                //判为NG
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                  commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.瑕疵数目过多.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
                        //                goto JudegeStatusEnd;
                        //            }
                        //            if (InspectedInfo.DefectNum < judgeParam.DefectNumMin)
                        //            {
                        //                //判为NG
                        //                cryInspectMes[CryIndex].AddNGMes(commonDatas,
                        //                  commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        //                CryNG.瑕疵数目过少.ToString(),
                        //                baseParam.MethNGBin,
                        //                regionParam.RegionColor.ToArgb(),
                        //                commonDatas.CurrentResultDataType);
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

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);

                    }
                }

                #region 变量释放
                emptyObj.Dispose();
                imgHReduced.Dispose();
                imgSReduced.Dispose();
                imgVReduced.Dispose();
                imgRReduced.Dispose();
                imgGReduced.Dispose();
                imgBReduced.Dispose();
                imgH.Dispose();
                imgS.Dispose();
                imgV.Dispose();
                regionH.Dispose();
                regionS.Dispose();
                regionV.Dispose();
                regionR.Dispose();
                regionG.Dispose();
                regionB.Dispose();
                aimRegion.Dispose();
                tranRegion1.Dispose();
                tranRegion.Dispose();
                partitionRegion.Dispose();
                selectRegion.Dispose();
                clipImage.Dispose();
                itemThreshold.Dispose();

                isEqual.Dispose();
                clipNum.Dispose();
                Mean.Dispose();
                Devia.Dispose();
                ThreMin.Dispose();
                ThreMax.Dispose();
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

        public void JudgeAnalyzeCol(string errorLocal, RegionParam regionParam, CryInspectMes cryInspectMes, CommonDatas commonDatas, CryInspectedInfo cryInspectedInfo, out bool isMethError)
        {
            isMethError = false;
            if (cryInspectedInfo is ColorDiffInspectedInfo)
            {
                ColorDiffInspectedInfo info = cryInspectedInfo as ColorDiffInspectedInfo;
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
        double GetJudgeValue(int methTypeIndex, ColorDiffInspectedInfo cryInspectedInfo)
        {

            switch ((MethColorDiffAnalyzeType)methTypeIndex)
            {
                case MethColorDiffAnalyzeType.瑕疵大小:
                    {
                        return cryInspectedInfo.DefectMaxArea;
                    }
                case MethColorDiffAnalyzeType.瑕疵比例大小:
                    {
                        return cryInspectedInfo.DefectAreaRation;
                    }
                case MethColorDiffAnalyzeType.瑕疵数目:
                    {
                        return cryInspectedInfo.DefectNum;
                    }
                default:
                    return 0;
            }
        }

        void ChangeOldJudgeParamToNew()
        {
            foreach (var item in judgeParam.AnalyzeItems)
            {
                if (item.AnalyzeName == MethColorDiffAnalyzeType.瑕疵大小.ToString())
                {
                    item.JudgeMin = judgeParam.DefectMinSize;
                    item.JudgeMax = judgeParam.DefectMaxSize;
                    if ((judgeParam.JudgeMode & 0x04) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethColorDiffAnalyzeType.瑕疵数目.ToString())
                {
                    item.JudgeMin = judgeParam.DefectNumMin;
                    item.JudgeMax = judgeParam.DefectNumMax;
                    if ((judgeParam.JudgeMode & 0x10) != 0)
                    {
                        item.Enable = true;
                    }
                    else
                    {
                        item.Enable = false;
                    }
                }
                else if (item.AnalyzeName == MethColorDiffAnalyzeType.瑕疵比例大小.ToString())
                {
                    item.JudgeMin = judgeParam.DefectRatioMin;
                    item.JudgeMax = judgeParam.DefectRatioMax;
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

            if ((judgeParam.JudgeMode & 0x01) != 0)
            {
                inspectParam.EnalbeDefectFilterSize = true;
            }
            else
            {
                inspectParam.EnalbeDefectFilterSize = false;
            }
            inspectParam.DefectFilterSizeMin = judgeParam.DefectFilterSizeMin;
            inspectParam.DefectFilterSizeMax = judgeParam.DefectFilterSizeMax;
        }
    }


    public class ColorDiffBaseParam : BaseParam
    {

    }

    public class ColorDiffInspectParam : InspectParam
    {
    

        public bool DiffColor { get; set; } = false;



        public bool HLimitUse = false;
        public int Hmin = 0;
        public int Hmax = 255;

        public bool SLimitUse = false;
        public int Smin = 0;
        public int Smax = 255;

        public bool VLimitUse = false;
        public int Vmin = 0;
        public int Vmax = 255;

        public bool RLimitUse = false;
        public int Rmin = 0;
        public int Rmax = 255;

        public bool GLimitUse = false;
        public int Gmin = 0;
        public int Gmax = 255;

        public bool BLimitUse = false;
        public int Bmin = 0;
        public int Bmax = 255;

        public bool HGainUse = false;
        public double HGain = 0;
        public int HGainType = 1;
  

        public bool SGainUse = false;
        public double SGain = 0;
        public int SGainType = 1;

        public bool VGainUse = false;
        public double VGain = 0;
        public int VGainType = 1;

        public bool RGainUse = false;
        public double RGain = 0;
        public int RGainType = 1;

        public bool GGainUse = false;
        public double GGain = 0;
        public int GGainType = 1;

        public bool BGainUse = false;
        public double BGain = 0;
        public int BGainType = 1;

        public bool HClip { get; set; } = false;
        public int HClipSize { get; set; } = 100;
        public int HSafe { get; set; } = 10;
        public bool SClip { get; set; } = false;
        public int SClipSize { get; set; } = 100;
        public int SSafe { get; set; } = 10;
        public bool VClip { get; set; } = false;
        public int VClipSize { get; set; } = 100;
        public int VSafe { get; set; } = 10;
        public bool RClip { get; set; } = false;
        public int RClipSize { get; set; } = 100;
        public int RSafe { get; set; } = 10;
        public bool GClip { get; set; } = false;
        public int GClipSize { get; set; } = 100;
        public int GSafe { get; set; } = 10;
        public bool BClip { get; set; } = false;
        public int BClipSize { get; set; } = 100;
        public int BSafe { get; set; } = 10;



        public bool EnalbeDefectFilterSize { get; set; } = false;
        /// <summary>
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterSizeMin { get; set; } = 9;

        /// <summary>
        /// 瑕疵滤除大小
        /// </summary>
        public double DefectFilterSizeMax { get; set; } = 9999999;


    }

    public class ColorDiffJudgeParam : JudgeParam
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
        public double DefectFilterSizeMax { get; set; } = 9999999;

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
        public double DefectNumMin { get; set; } = 0;

        /// <summary>
        /// 瑕疵最多数目
        /// </summary>
        public double DefectNumMax { get; set; } = 5;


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

        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();

    }

    public class ColorDiffInspectedInfo : CryInspectedInfo
    {
        public ColorDiffInspectedInfo(string dieTypeName,string dieName, string regionName, string methName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methName, inspectMethType,color)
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

    }

    public enum MethColorDiffAnalyzeType
    {
        瑕疵大小,
        瑕疵比例大小,
        瑕疵数目,
    }
}
