using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using InspectionSystem.MatchMeths;
using System.Drawing;
using System.Xml.Serialization;
using System.IO;
using System.ComponentModel;
using InspectionSystem.InspectMeths;

namespace InspectionSystem.InspectMeths
{
    public enum MethRoughnessAnalyzeType
    {
        瑕疵数目,
        瑕疵密集度,
    }
    public class Meth_Roughness:ICOTInspectMeth,IUnionAnalyzeJudge
    {
        #region 构造
        public Meth_Roughness(string regionDir, string methName)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.表面粗糙检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.表面粗糙检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.表面粗糙检测 + "_" + methName + "\\" + "BaseParam.xml";
               
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.表面粗糙检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.表面粗糙检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.表面粗糙检测.ToString() + "_" + methName + "初始化失败");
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
        public RoughnessBaseParam baseParam = new RoughnessBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public RoughnessInspectParam inspectParam = new RoughnessInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public RoughnessJudgeParam judgeParam = new RoughnessJudgeParam();

      
        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;


        #endregion

        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_Roughness)
            {
                Meth_Roughness Meth = meth as Meth_Roughness;
                inspectParam = Meth.inspectParam;
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_Roughness)
            {
                Meth_Roughness Meth = meth as Meth_Roughness;
                judgeParam = Meth.judgeParam;
            }
        }

        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.表面粗糙检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.表面粗糙检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.表面粗糙检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + InspectMethType.表面粗糙检测 + "_" + baseParam.MethName + "更新路径异常");
                Log.Exception(ex);

                return false;
            }
        }
        public InitStatus GetInitStatus()
        {
            return initStatus;
        }
    
        public bool InitParam()
        {
            try
            {

                XmlSerializer xsInspect = new XmlSerializer(typeof(RoughnessInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(RoughnessBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(RoughnessJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as RoughnessInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as RoughnessJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as RoughnessBaseParam;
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
                if (inspectParam != null)
                {
                    if (inspectParam is RoughnessInspectParam)
                    {
                        this.inspectParam = inspectParam as RoughnessInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is RoughnessJudgeParam)
                    {
                        this.judgeParam = judgeParam as RoughnessJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is RoughnessBaseParam)
                    {
                        this.baseParam = baseParam as RoughnessBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(RoughnessInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(RoughnessJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(RoughnessBaseParam));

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
        public bool GetMethAnalyzeShowMes(out string analyzeMes, out string workMes, out string classFlag)
        {
            analyzeMes = "";
            workMes = "";
            classFlag = judgeParam.ClassFlag;
            try
            {
                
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
        #region old
        //public bool StartColorInspect(List<HObject> img, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    Inspect(img, matchResult, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
        //    return true;
        //}

        //private void Inspect(List<HObject> imgs, MatchMeths.MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    //有没有开启划痕检测
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        DateTime dateTime1 = DateTime.Now;
        //        RoughnessCryInspectedInfo InspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        HObject ImageMean;
        //        HObject dynRegion;
        //        HObject aimImage;
        //        HObject tranRegion;
        //        HObject tranRegion2;
        //        HObject AllRegion;
        //        HObject imageReduced;
        //        HObject sameRegion;
        //        HObject resultRegion;

        //        HTuple Num = new HTuple();
        //        HTuple ItemNum = new HTuple();
        //        HTuple Compact = new HTuple();
        //        HTuple ItemCompact = new HTuple();
        //        HTuple row = new HTuple();
        //        HTuple col = new HTuple();


        //        HOperatorSet.GenEmptyObj(out AllRegion);
        //        HOperatorSet.GenEmptyObj(out ImageMean);
        //        HOperatorSet.GenEmptyObj(out dynRegion);
        //        HOperatorSet.GenEmptyObj(out aimImage);
        //        HOperatorSet.GenEmptyObj(out tranRegion);
        //        HOperatorSet.GenEmptyObj(out tranRegion2);
        //        HOperatorSet.GenEmptyObj(out imageReduced);
        //        HOperatorSet.GenEmptyObj(out sameRegion);
        //        HOperatorSet.GenEmptyObj(out resultRegion);

        //        try
        //        {
        //            ImageMean.Dispose();
        //            HOperatorSet.MedianImage(imgs[inspectParam.mImgType], out ImageMean, "circle", inspectParam.MedianRadius, "mirrored");

        //        }
        //        catch (Exception ex)
        //        {
        //            for (int i = 0; i < cryInspectMes.Count; i++)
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

        //        for (int i = 0; i < cryInspectMes.Count; i++)
        //        {
        //            try
        //            {
        //                InspectedInfo = new RoughnessCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域

        //                aimImage.Dispose();
        //                HOperatorSet.ReduceDomain(imgs[inspectParam.mImgType], cryInspectMes[i].AffineRegion, out aimImage);

        //                dynRegion.Dispose();
        //                switch (inspectParam.Type)
        //                {
        //                    case RoughnessInspectParam.LightDarkType.暗瑕疵:
        //                        HOperatorSet.DynThreshold(aimImage, ImageMean, out dynRegion, inspectParam.Offset, "dark");
        //                        break;
        //                    case RoughnessInspectParam.LightDarkType.亮瑕疵:
        //                        HOperatorSet.DynThreshold(aimImage, ImageMean, out dynRegion, inspectParam.Offset, "light");
        //                        break;
        //                    case RoughnessInspectParam.LightDarkType.相同灰度:
        //                        HOperatorSet.DynThreshold(aimImage, ImageMean, out dynRegion, inspectParam.Offset, "equal");
        //                        break;
        //                    case RoughnessInspectParam.LightDarkType.不同灰度:
        //                        HOperatorSet.DynThreshold(aimImage, ImageMean, out dynRegion, inspectParam.Offset, "not_equal");
        //                        break;
        //                    default:
        //                        HOperatorSet.DynThreshold(aimImage, ImageMean, out dynRegion, inspectParam.Offset, "dark");
        //                        break;
        //                }
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    defectMethInfo.defectInfos.Add(new DefectInfo("粗糙区域", dynRegion.Clone()));
        //                }
        //                //HOperatorSet.Union2(inspectResult.AllInspectRegion, dynRegion, out inspectResult.AllInspectRegion);
        //                AllRegion.Dispose();
        //                HOperatorSet.Connection(cryInspectMes[i].AffineRegion, out AllRegion);
        //                Num.Dispose();
        //                HOperatorSet.CountObj(AllRegion, out Num);
        //                for (int a = 0; a < Num; a++)
        //                {
        //                    tranRegion.Dispose();
        //                    HOperatorSet.SelectObj(AllRegion, out tranRegion, a + 1);
        //                    sameRegion.Dispose();
        //                    HOperatorSet.Intersection(dynRegion, tranRegion, out sameRegion);
        //                    tranRegion.Dispose();
        //                    HOperatorSet.Connection(sameRegion, out tranRegion);
        //                    tranRegion2.Dispose();
        //                    HOperatorSet.SelectShape(tranRegion, out tranRegion2, "area", "and", inspectParam.FilterSize, 999999999999);
        //                    tranRegion.Dispose();
        //                    HOperatorSet.SelectShape(tranRegion2, out tranRegion, (new HTuple("width")).TupleConcat("height"), "or", (
        //                        new HTuple(inspectParam.FilterWHSize)).TupleConcat(inspectParam.FilterWHSize), (new HTuple(99999999)).TupleConcat(99999999));
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectMethInfo.defectInfos.Add(new DefectInfo(a + "项过滤区域", tranRegion.Clone()));
        //                    }

        //                    ItemNum.Dispose();
        //                    HOperatorSet.CountObj(tranRegion, out ItemNum);
        //                    if (ItemNum.Length > 0)
        //                    {
        //                        InspectedInfo.ItemDefectNum.Add(ItemNum.D);
        //                    }
        //                    else
        //                    {
        //                        InspectedInfo.ItemDefectNum.Add(0);
        //                    }
        //                    ItemCompact.Dispose();
        //                    HOperatorSet.RegionFeatures(tranRegion, "compactness", out ItemCompact);
        //                    if (Compact.Length > 0)
        //                    {
        //                        InspectedInfo.ItemDefectCompactness.Add(Compact.D);
        //                    }
        //                    else
        //                    {
        //                        InspectedInfo.ItemDefectCompactness.Add(0);
        //                    }
        //                }
        //                cryInspectMes[i].cryInspectedInfos.Add(InspectedInfo);
        //                if (runMode == RunMode.单颗模式)
        //                {
        //                    DefectRegion defectRegion = cryInspectMes[i].defectRegions.Find(s => { return s.Name.Equals(regionParam.RegionName); });
        //                    if (defectRegion != null)
        //                    {
        //                        defectRegion.methInspectInfos.Add(defectMethInfo);
        //                    }
        //                }
        //                #region 瑕疵判断
        //                //长度判断
        //                if ((judgeParam.JudgeMode & 0x01) != 0)
        //                {
        //                    for (int b = 0; b < InspectedInfo.ItemDefectNum.Count; b++)
        //                    {
        //                        if (judgeParam.JudgeDefectArea)
        //                        {
        //                            if (InspectedInfo.ItemDefectNum[b] < judgeParam.DefectNumMax && InspectedInfo.ItemDefectNum[b] > judgeParam.DefectNumMin)
        //                            {
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                "第" + b + "项" + CryNG.瑕疵数目在设定范围内.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                break;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (InspectedInfo.ItemDefectNum[b] > judgeParam.DefectNumMax)
        //                            {
        //                                //判为NG
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                "第" + b + "项" + CryNG.瑕疵数目过多.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                goto JudegeStatusEnd;

        //                            }
        //                            if (InspectedInfo.ItemDefectNum[b] < judgeParam.DefectNumMin)
        //                            {
        //                                //判为NG
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                "第" + b + "项" + CryNG.瑕疵数目过少.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                goto JudegeStatusEnd;
        //                            }
        //                        }

        //                    }

        //                }
        //                //数目判断
        //                if ((judgeParam.JudgeMode & 0x02) != 0)
        //                {
        //                    for (int b = 0; b < InspectedInfo.ItemDefectCompactness.Count; b++)
        //                    {
        //                        if (judgeParam.JudgeDefectArea)
        //                        {
        //                            if (InspectedInfo.ItemDefectCompactness[b] < judgeParam.DefectCompactnessMax && InspectedInfo.ItemDefectCompactness[b] > judgeParam.DefectCompactnessMin)
        //                            {
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                "第" + b + "项" + CryNG.瑕疵密集度在设定范围内.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                break;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if (InspectedInfo.ItemDefectCompactness[b] > judgeParam.DefectCompactnessMax)
        //                            {
        //                                //判为NG
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                "第" + b + "项" + CryNG.瑕疵密集度过大.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                goto JudegeStatusEnd;

        //                            }
        //                            if (InspectedInfo.ItemDefectCompactness[b] < judgeParam.DefectCompactnessMin)
        //                            {
        //                                //判为NG
        //                                cryInspectMes[i].CryNGMes.Add(new CryNGMes(
        //                                commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
        //                                "第" + b + "项" + CryNG.瑕疵密集度过小.ToString(),
        //                                baseParam.MethNGBin,
        //                                regionParam.RegionColor.ToArgb(),
        //                                commonDatas.CurrentResultDataType));
        //                                goto JudegeStatusEnd;
        //                            }
        //                        }

        //                    }


        //                }

        //            JudegeStatusEnd:;
        //                #endregion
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

        //        ImageMean.Dispose();
        //        dynRegion.Dispose();
        //        aimImage.Dispose();
        //        tranRegion.Dispose();
        //        tranRegion2.Dispose();

        //        Num.Dispose();
        //        Compact.Dispose();
        //        row.Dispose();
        //        col.Dispose();

        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //    }
        //}
     
        #endregion
        public void StartDieInspect(HObject region, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode, bool useTranImg = false)
        {
            //有没有开启划痕检测
            if ((inspectParam.FuctionMode & 0x01) != 0)
            {
                DateTime dateTime1 = DateTime.Now;
                RoughnessCryInspectedInfo InspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                HObject ImageMean;
                HObject dynRegion;
                HObject aimImage;
                HObject tranRegion;
                HObject tranRegion2;
                HObject AllRegion;
                HObject imageReduced;
                HObject sameRegion;
                HObject resultRegion;

                HTuple Num = new HTuple();
                HTuple ItemNum = new HTuple();
                HTuple Compact = new HTuple();
                HTuple ItemCompact = new HTuple();
                HTuple row = new HTuple();
                HTuple col = new HTuple();


                HOperatorSet.GenEmptyObj(out AllRegion);
                HOperatorSet.GenEmptyObj(out ImageMean);
                HOperatorSet.GenEmptyObj(out dynRegion);
                HOperatorSet.GenEmptyObj(out aimImage);
                HOperatorSet.GenEmptyObj(out tranRegion);
                HOperatorSet.GenEmptyObj(out tranRegion2);
                HOperatorSet.GenEmptyObj(out imageReduced);
                HOperatorSet.GenEmptyObj(out sameRegion);
                HOperatorSet.GenEmptyObj(out resultRegion);

                try
                {
                    ImageMean.Dispose();
                    HOperatorSet.MedianImage(imgs[inspectParam.mImgType], out ImageMean, "circle", inspectParam.MedianRadius, "mirrored");

                }
                catch (Exception ex)
                {
                    for (int i = 0; i < cryInspectMes.Count; i++)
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
                int inspectItemIndex = commonDatas.CurrentInspectItemIndex;


                List<HObject> inspectImg;
                for (int i = 0; i < cryInspectMes.Count; i++)
                {
                    try
                    {
                        if (imgs != null)
                        {
                            inspectImg = imgs;

                        }
                        else
                        {
                            inspectImg = cryInspectMes[i].CryImages[inspectItemIndex].CryImages;
                        }


                        InspectedInfo = new RoughnessCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType);
                        defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                        ImageMean.Dispose();
                        HOperatorSet.MedianImage(inspectImg[inspectParam.mImgType], out ImageMean, "circle", inspectParam.MedianRadius, "mirrored");
                        aimImage.Dispose();
                        HOperatorSet.ReduceDomain(inspectImg[inspectParam.mImgType], region, out aimImage);

                        dynRegion.Dispose();
                        switch (inspectParam.Type)
                        {
                            case RoughnessInspectParam.LightDarkType.暗瑕疵:
                                HOperatorSet.DynThreshold(aimImage, ImageMean, out dynRegion, inspectParam.Offset, "dark");
                                break;
                            case RoughnessInspectParam.LightDarkType.亮瑕疵:
                                HOperatorSet.DynThreshold(aimImage, ImageMean, out dynRegion, inspectParam.Offset, "light");
                                break;
                            case RoughnessInspectParam.LightDarkType.相同灰度:
                                HOperatorSet.DynThreshold(aimImage, ImageMean, out dynRegion, inspectParam.Offset, "equal");
                                break;
                            case RoughnessInspectParam.LightDarkType.不同灰度:
                                HOperatorSet.DynThreshold(aimImage, ImageMean, out dynRegion, inspectParam.Offset, "not_equal");
                                break;
                            default:
                                HOperatorSet.DynThreshold(aimImage, ImageMean, out dynRegion, inspectParam.Offset, "dark");
                                break;
                        }
                        if (runMode == RunMode.单颗模式)
                        {
                            defectMethInfo.defectInfos.Add(new DefectInfo("粗糙区域", dynRegion.Clone()));
                        }

                        AllRegion.Dispose();
                        HOperatorSet.Connection(region, out AllRegion);
                        Num.Dispose();
                        HOperatorSet.CountObj(AllRegion, out Num);
                        for (int a = 0; a < Num; a++)
                        {
                            tranRegion.Dispose();
                            HOperatorSet.SelectObj(AllRegion, out tranRegion, a + 1);
                            sameRegion.Dispose();
                            HOperatorSet.Intersection(dynRegion, tranRegion, out sameRegion);
                            tranRegion.Dispose();
                            HOperatorSet.Connection(sameRegion, out tranRegion);
                            tranRegion2.Dispose();
                            HOperatorSet.SelectShape(tranRegion, out tranRegion2, "area", "and", inspectParam.FilterSize, 999999999999);
                            tranRegion.Dispose();
                            HOperatorSet.SelectShape(tranRegion2, out tranRegion, (new HTuple("width")).TupleConcat("height"), "or", (
                                new HTuple(inspectParam.FilterWHSize)).TupleConcat(inspectParam.FilterWHSize), (new HTuple(99999999)).TupleConcat(99999999));
                            if (runMode == RunMode.单颗模式)
                            {
                                defectMethInfo.defectInfos.Add(new DefectInfo(a + "项过滤区域", tranRegion.Clone()));
                            }

                            ItemNum.Dispose();
                            HOperatorSet.CountObj(tranRegion, out ItemNum);
                            if (ItemNum.Length > 0)
                            {
                                InspectedInfo.ItemDefectNum.Add(ItemNum.D);
                            }
                            else
                            {
                                InspectedInfo.ItemDefectNum.Add(0);
                            }
                            ItemCompact.Dispose();
                            HOperatorSet.RegionFeatures(tranRegion, "compactness", out ItemCompact);
                            if (Compact.Length > 0)
                            {
                                InspectedInfo.ItemDefectCompactness.Add(Compact.D);
                            }
                            else
                            {
                                InspectedInfo.ItemDefectCompactness.Add(0);
                            }
                        }
                        cryInspectMes[i].cryInspectedInfos.Add(InspectedInfo);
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
                        #region 瑕疵判断
                        //长度判断
                        if ((judgeParam.JudgeMode & 0x01) != 0)
                        {
                            for (int b = 0; b < InspectedInfo.ItemDefectNum.Count; b++)
                            {
                                if (judgeParam.JudgeDefectArea)
                                {
                                    if (InspectedInfo.ItemDefectNum[b] < judgeParam.DefectNumMax && InspectedInfo.ItemDefectNum[b] > judgeParam.DefectNumMin)
                                    {
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        "第" + b + "项" + CryNG.瑕疵数目在设定范围内.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        break;
                                    }
                                }
                                else
                                {
                                    if (InspectedInfo.ItemDefectNum[b] > judgeParam.DefectNumMax)
                                    {
                                        //判为NG
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        "第" + b + "项" + CryNG.瑕疵数目过多.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        goto JudegeStatusEnd;

                                    }
                                    if (InspectedInfo.ItemDefectNum[b] < judgeParam.DefectNumMin)
                                    {
                                        //判为NG
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        "第" + b + "项" + CryNG.瑕疵数目过少.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        goto JudegeStatusEnd;
                                    }
                                }

                            }

                        }
                        //数目判断
                        if ((judgeParam.JudgeMode & 0x02) != 0)
                        {
                            for (int b = 0; b < InspectedInfo.ItemDefectCompactness.Count; b++)
                            {
                                if (judgeParam.JudgeDefectArea)
                                {
                                    if (InspectedInfo.ItemDefectCompactness[b] < judgeParam.DefectCompactnessMax && InspectedInfo.ItemDefectCompactness[b] > judgeParam.DefectCompactnessMin)
                                    {
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        "第" + b + "项" + CryNG.瑕疵密集度在设定范围内.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        break;
                                    }
                                }
                                else
                                {
                                    if (InspectedInfo.ItemDefectCompactness[b] > judgeParam.DefectCompactnessMax)
                                    {
                                        //判为NG
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        "第" + b + "项" + CryNG.瑕疵密集度过大.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        goto JudegeStatusEnd;

                                    }
                                    if (InspectedInfo.ItemDefectCompactness[b] < judgeParam.DefectCompactnessMin)
                                    {
                                        //判为NG
                                        cryInspectMes[i].AddNGMes(commonDatas,
                                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                                        "第" + b + "项" + CryNG.瑕疵密集度过小.ToString(),
                                        baseParam.MethNGBin,
                                        regionParam.RegionColor.ToArgb(),
                                        commonDatas.CurrentResultDataType);
                                        goto JudegeStatusEnd;
                                    }
                                }
                            }
                        }

                    JudegeStatusEnd:;
                        #endregion
                    }
                    catch (Exception ex)
                    {
                        cryInspectMes[i].AddNGMes(commonDatas,
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString(),
                        "999",
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType);

                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);
                    }
                }

                ImageMean.Dispose();
                dynRegion.Dispose();
                aimImage.Dispose();
                tranRegion.Dispose();
                tranRegion2.Dispose();

                Num.Dispose();
                Compact.Dispose();
                row.Dispose();
                col.Dispose();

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
            if (cryInspectedInfo is DeepDefectCheckInspectedInfo)
            {
                DeepDefectCheckInspectedInfo info = cryInspectedInfo as DeepDefectCheckInspectedInfo;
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
                if (judgeParam.unionAnalyzeItems.Count == 0)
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
        List<double> GetJudgeValue(int methTypeIndex, RoughnessCryInspectedInfo cryInspectedInfo)
        {

            switch ((MethRoughnessAnalyzeType)methTypeIndex)
            {
                case MethRoughnessAnalyzeType.瑕疵密集度:
                    {
                        return cryInspectedInfo.ItemDefectCompactness;
                    }
                case MethRoughnessAnalyzeType.瑕疵数目:
                    {
                        return cryInspectedInfo.ItemDefectNum;
                    }
                default:
                    return new List<double>();
            }
        }


    }



    #endregion



}
public class RoughnessBaseParam : BaseParam
    {

    }
    public class RoughnessInspectParam : InspectParam
    {
        public enum LightDarkType
        {
            暗瑕疵,
            亮瑕疵,
            相同灰度,
            不同灰度
        }
       

        public int mImgType = 0;
        [XmlIgnore]
        [CategoryAttribute("检测参数"), DisplayName("图像通道")]
        public ImageType ImgType
        {
            get { return (ImageType)mImgType; }
            set { mImgType = (int)value; }
        }
        [CategoryAttribute("检测参数"), DisplayName("处理等级"),Description("等级越大,提取瑕疵对比度越大")]
        public int MedianRadius { get; set; } = 3;
    

        [CategoryAttribute("瑕疵提取参数"), DisplayName("差异值")]
        public int Offset { get; set; } = 5;
        [CategoryAttribute("瑕疵提取参数"), DisplayName("瑕疵面积过滤")]
        public int FilterSize { get; set; } = 5;
        [CategoryAttribute("瑕疵提取参数"), DisplayName("瑕疵外接宽高过滤")]
        public int FilterWHSize { get; set; } = 50;
        [CategoryAttribute("瑕疵提取参数"), DisplayName("提取方式")]
        public LightDarkType Type { get; set; } = LightDarkType.暗瑕疵;


    }

    public class RoughnessJudgeParam : JudgeParam
    {
        /// <summary>
        /// 判断开启
        /// </summary>
        public int JudgeMode { get; set; }


        public double DefectNumMin { get; set; }

        public double DefectNumMax { get; set; }

        public double DefectCompactnessMin { get; set; }
        public double DefectCompactnessMax { get; set; }

        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();


    }

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class RoughnessCryInspectedInfo : CryInspectedInfo
    {
        public RoughnessCryInspectedInfo(string dieTypeName,string dieName, string regionName, string methsName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName, regionName, methsName, inspectMethType,color)
        {

        }

        [DisplayName("单项数量")]
        public List<double> ItemDefectNum { get; set; } = new List<double>();
        [DisplayName("单项密集度")]
        public List<double> ItemDefectCompactness { get; set; } = new List<double>();

     
    }
}
