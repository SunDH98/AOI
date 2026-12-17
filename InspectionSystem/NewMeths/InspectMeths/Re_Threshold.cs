using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using HalconDotNet;

namespace InspectionSystem.InspectMeths
{
    public abstract class Re_Threshold
    {
        public Re_Threshold(string regionDir, string methName,InspectMethType inspectMethType)
        {
            ThresParamFilePath = regionDir + "\\" + inspectMethType + "_" + methName + "\\" + "ThresholdParam.xml";
            MethName = methName;
            InspectMethType = inspectMethType;
        }

        /// <summary>
        /// 参数
        /// </summary>
        public List<ThresholdParam> thresholdParams = new List<ThresholdParam>();
        /// <summary>
        /// 检测参数文件路径
        /// </summary>
        public string ThresParamFilePath;
        /// <summary>
        /// 检测方法名
        /// </summary>
        public string MethName;
        /// <summary>
        /// 检测方法名
        /// </summary>
        public InspectMethType InspectMethType;

        public List<ThresholdParam> GetThresholdParams()
        {
       
            return thresholdParams;
        }

        public virtual bool InitParam()
        {
            XmlSerializer xsInspect = new XmlSerializer(typeof(List<ThresholdParam>));
            if (!Directory.Exists(ThresParamFilePath.Substring(0, ThresParamFilePath.LastIndexOf("\\"))))
            {
                Directory.CreateDirectory(ThresParamFilePath.Substring(0, ThresParamFilePath.LastIndexOf("\\")));
            }
            if (File.Exists(ThresParamFilePath))
            {
                using (Stream stream = new FileStream(ThresParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    thresholdParams = xsInspect.Deserialize(stream) as List<ThresholdParam>;
                    stream.Close();
                }
                return true;
            }
            else
            {
                return false;
            }

        }

        public virtual bool SaveParam()
        {
            XmlSerializer xsInspect = new XmlSerializer(typeof(List<ThresholdParam>));
            using (Stream stream = new FileStream(ThresParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
            {
                xsInspect.Serialize(stream, this.thresholdParams);
                stream.Close();
            }
            return true;
        }

        #region NoUse
        ///// <summary>
        ///// 进行二值化
        ///// </summary>
        ///// <param name="cryInspectMes"></param>
        ///// <param name="commonDatas"></param>
        ///// <param name="runMode"></param>
        ///// <param name="ho_ThresholdRegion"></param>
        //public void Thresholding(List<HObject> Imgs, RegionImg cryImgs, HObject affineRegion, CryInspectMes cryInspectMes, RunMode runMode, string regionName, out HObject ho_ThresholdRegion)
        //{
        //    HOperatorSet.GenEmptyObj(out ho_ThresholdRegion);

        //    HObject inspectRegion;
        //    HOperatorSet.GenEmptyObj(out inspectRegion);

        //    HObject tran;
        //    HOperatorSet.Union2(inspectRegion, affineRegion, out tran);//affineRegion在这里不可以释放
        //    inspectRegion.Dispose();
        //    inspectRegion = tran;

        //    HObject emptyRegion;
        //    HOperatorSet.GenEmptyRegion(out emptyRegion);

        //    HTuple isEqual = new HTuple();
        //    //是否是第一次卡控
        //    bool firstThres = true;
        //    int ThresholdParamsNum = 0;
        //    foreach (ThresholdParam item in thresholdParams)
        //    {
        //        ThresholdParamsNum++;
        //        HObject itemThreshold;
        //        HOperatorSet.GenEmptyObj(out itemThreshold);
        //        isEqual.Dispose();
        //        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //        if (isEqual != 1)
        //        {
        //            if (item.UseClip)
        //            {
        //                #region 判断是否需要先切割成小区域来判定 
        //                HObject clipImage;
        //                HObject partitionRegion;
        //                HObject selectRegion;

        //                HOperatorSet.GenEmptyObj(out clipImage);
        //                HOperatorSet.GenEmptyObj(out partitionRegion);
        //                HOperatorSet.GenEmptyObj(out selectRegion);

        //                HTuple clipNum = new HTuple();

        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //                if (isEqual != 1)
        //                {
        //                    #region 切割Gain
        //                    partitionRegion.Dispose();
        //                    HOperatorSet.PartitionRectangle(inspectRegion, out partitionRegion, item.ClipWidth, item.ClipHeight);
        //                    clipNum.Dispose();
        //                    HOperatorSet.CountObj(partitionRegion, out clipNum);
        //                    #region 显示切割范围
        //                    //if (runMode == RunMode.单颗模式)
        //                    //{
        //                    //    isEqual.Dispose();
        //                    //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
        //                    //    if (isEqual.Length > 0 && isEqual != 1)
        //                    //    {
        //                    //        for (int i = 0; i < clipNum; i++)
        //                    //        {
        //                    //            HObject obj;
        //                    //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
        //                    //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                    //            if (defectRegion != null)
        //                    //            {
        //                    //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
        //                    //            }
        //                    //            obj.Dispose();
        //                    //        }

        //                    //    }
        //                    //}
        //                    #endregion
        //                    for (int i = 0; i < clipNum; i++)
        //                    {
        //                        selectRegion.Dispose();
        //                        HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
        //                        foreach (ThresGroupParam param in item.thresGroupParams)
        //                        {
        //                            if (param.UseGain)
        //                            {
        //                                clipImage.Dispose();
        //                                HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), selectRegion, out clipImage);
        //                                HObject gainRegion;
        //                                DynamicThd(clipImage, selectRegion, runMode, regionName, param, out gainRegion);
        //                                if (runMode == RunMode.单颗模式)
        //                                {
        //                                    isEqual.Dispose();
        //                                    HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
        //                                    if (isEqual.Length > 0 && isEqual != 1)
        //                                    {
        //                                        DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                                        if (defectRegion != null)
        //                                        {
        //                                            defectRegion.defectRegionInfos.Add(new DefectInfo(MethName + item.Name + "_Gain_切割" + i + param.ImgType.ToString(), gainRegion.Clone()));
        //                                        }
        //                                    }
        //                                }
        //                                HObject tranRegion;
        //                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
        //                                itemThreshold.Dispose();
        //                                itemThreshold = tranRegion;
        //                                gainRegion.Dispose();

        //                            }
        //                        }
        //                    }
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        isEqual.Dispose();
        //                        HOperatorSet.TestEqualRegion(itemThreshold, emptyRegion, out isEqual);
        //                        if (isEqual.Length > 0 && isEqual != 1)
        //                        {
        //                            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                            if (defectRegion != null)
        //                            {
        //                                defectRegion.defectRegionInfos.Add(new DefectInfo(MethName + item.Name + "_Gain_切割All", itemThreshold.Clone()));
        //                            }
        //                        }
        //                    }
        //                    #endregion

        //                    #region 直接阈值跟随切割
        //                    foreach (ThresGroupParam param in item.thresGroupParams)
        //                    {
        //                        HObject cropImage;
        //                        if (!firstThres)
        //                        {
        //                            HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), inspectRegion, out cropImage);
        //                        }
        //                        else
        //                        {
        //                            cropImage = cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion);
        //                        }

        //                        if (param.UseLimit)
        //                        {
        //                            HObject limitRegion;
        //                            HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                isEqual.Dispose();
        //                                HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
        //                                if (isEqual.Length > 0 && isEqual != 1)
        //                                {
        //                                    DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                                    if (defectRegion != null)
        //                                    {
        //                                        defectRegion.defectRegionInfos.Add(new DefectInfo(MethName + item.Name + "_界限" + param.ImgType.ToString(), limitRegion.Clone()));
        //                                    }
        //                                }
        //                            }
        //                            HObject tranRegion;
        //                            HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
        //                            itemThreshold.Dispose();
        //                            itemThreshold = tranRegion;
        //                            limitRegion.Dispose();
        //                        }
        //                        if (!firstThres)
        //                        {
        //                            cropImage.Dispose();
        //                        }
        //                    }
        //                    #endregion
        //                }


        //                clipImage.Dispose();
        //                partitionRegion.Dispose();
        //                selectRegion.Dispose();

        //                clipNum.Dispose();

        //                #endregion
        //            }
        //            else
        //            {
        //                #region 不进行切割直接阈值
        //                foreach (ThresGroupParam param in item.thresGroupParams)
        //                {
        //                    HObject cropImage;
        //                    #region 单组卡控

        //                    if (!firstThres)
        //                    {
        //                        HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), inspectRegion, out cropImage);
        //                    }
        //                    else
        //                    {
        //                        cropImage = cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion);
        //                    }

        //                    if (param.UseLimit)
        //                    {
        //                        HObject limitRegion;
        //                        HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);
        //                        if (runMode == RunMode.单颗模式)
        //                        {

        //                            isEqual.Dispose();
        //                            HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual != 1)
        //                            {
        //                                DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                                if (defectRegion != null)
        //                                {
        //                                    defectRegion.defectRegionInfos.Add(new DefectInfo(MethName + "_" + item.Name + "_界限_" + param.ImgType.ToString(), limitRegion.Clone()));
        //                                }
        //                            }
        //                        }
        //                        HObject tranRegion;
        //                        HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
        //                        itemThreshold.Dispose();
        //                        itemThreshold = tranRegion;

        //                        limitRegion.Dispose();
        //                    }

        //                    if (param.UseGain)
        //                    {
        //                        HObject gainRegion;
        //                        DynamicThd(cropImage, inspectRegion, runMode, regionName, param, out gainRegion);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            isEqual.Dispose();
        //                            HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual != 1)
        //                            {
        //                                DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                                if (defectRegion != null)
        //                                {
        //                                    defectRegion.defectRegionInfos.Add(new DefectInfo(MethName + item.Name + "_Gain" + param.ImgType.ToString(), gainRegion.Clone()));
        //                                }
        //                            }

        //                        }
        //                        HObject tranRegion;
        //                        HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
        //                        itemThreshold.Dispose();
        //                        itemThreshold = tranRegion;
        //                        gainRegion.Dispose();
        //                    }
        //                    #endregion

        //                    if (!firstThres)
        //                    {
        //                        cropImage.Dispose();
        //                    }

        //                }
        //                #endregion
        //            }

        //            ho_ThresholdRegion.Dispose();
        //            ho_ThresholdRegion = itemThreshold;

        //            if (runMode == RunMode.单颗模式)
        //            {
        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                    if (defectRegion != null)
        //                    {
        //                        defectRegion.defectRegionInfos.Add(new DefectInfo(MethName + item.Name + "_ThresRegion", ho_ThresholdRegion.Clone()));
        //                    }
        //                }
        //            }

        //            if (ThresholdParamsNum < thresholdParams.Count)
        //            {
        //                inspectRegion.Dispose();
        //                HOperatorSet.GenEmptyObj(out inspectRegion);
        //                HObject trans1;
        //                HOperatorSet.Union2(ho_ThresholdRegion, inspectRegion, out trans1);
        //                inspectRegion.Dispose();
        //                inspectRegion = trans1;
        //            }
        //            firstThres = false;
        //        }
        //        else
        //        {
        //            break;
        //        }


        //    }

        //    inspectRegion.Dispose();
        //    emptyRegion.Dispose();
        //    isEqual.Dispose();
        //}

        ///// <summary>
        ///// 进行二值化
        ///// </summary>
        ///// <param name="cryInspectMes"></param>
        ///// <param name="commonDatas"></param>
        ///// <param name="runMode"></param>
        ///// <param name="ho_ThresholdRegion"></param>
        //public void Thresholding(List<HObject> Imgs, RegionImg cryImgs, HObject affineRegion, CryInspectMes cryInspectMes, RunMode runMode, string regionName, List<ThresholdParam> thresholdParams, out HObject ho_ThresholdRegion)
        //{
        //    HOperatorSet.GenEmptyObj(out ho_ThresholdRegion);

        //    HObject inspectRegion;
        //    HOperatorSet.GenEmptyObj(out inspectRegion);

        //    HObject tran;
        //    HOperatorSet.Union2(inspectRegion, affineRegion, out tran);//affineRegion在这里不可以释放
        //    inspectRegion.Dispose();
        //    inspectRegion = tran;

        //    HObject emptyRegion;
        //    HOperatorSet.GenEmptyRegion(out emptyRegion);

        //    HTuple isEqual = new HTuple();
        //    //是否是第一次卡控
        //    bool firstThres = true;
        //    int ThresholdParamsNum = 0;
        //    foreach (ThresholdParam item in thresholdParams)
        //    {
        //        ThresholdParamsNum++;
        //        HObject itemThreshold;
        //        HOperatorSet.GenEmptyObj(out itemThreshold);
        //        isEqual.Dispose();
        //        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //        if (isEqual != 1)
        //        {
        //            if (item.UseClip)
        //            {
        //                #region 判断是否需要先切割成小区域来判定 
        //                HObject clipImage;
        //                HObject partitionRegion;
        //                HObject selectRegion;

        //                HOperatorSet.GenEmptyObj(out clipImage);
        //                HOperatorSet.GenEmptyObj(out partitionRegion);
        //                HOperatorSet.GenEmptyObj(out selectRegion);

        //                HTuple clipNum = new HTuple();

        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //                if (isEqual != 1)
        //                {
        //                    #region 切割Gain
        //                    partitionRegion.Dispose();
        //                    HOperatorSet.PartitionRectangle(inspectRegion, out partitionRegion, item.ClipWidth, item.ClipHeight);
        //                    clipNum.Dispose();
        //                    HOperatorSet.CountObj(partitionRegion, out clipNum);
        //                    #region 显示切割范围
        //                    //if (runMode == RunMode.单颗模式)
        //                    //{
        //                    //    isEqual.Dispose();
        //                    //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
        //                    //    if (isEqual.Length > 0 && isEqual != 1)
        //                    //    {
        //                    //        for (int i = 0; i < clipNum; i++)
        //                    //        {
        //                    //            HObject obj;
        //                    //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
        //                    //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                    //            if (defectRegion != null)
        //                    //            {
        //                    //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
        //                    //            }
        //                    //            obj.Dispose();
        //                    //        }

        //                    //    }
        //                    //}
        //                    #endregion
        //                    for (int i = 0; i < clipNum; i++)
        //                    {
        //                        selectRegion.Dispose();
        //                        HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
        //                        foreach (ThresGroupParam param in item.thresGroupParams)
        //                        {
        //                            if (param.UseGain)
        //                            {
        //                                clipImage.Dispose();
        //                                HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), selectRegion, out clipImage);
        //                                HObject gainRegion;
        //                                DynamicThd(clipImage, selectRegion, runMode, regionName, param, out gainRegion);
        //                                if (runMode == RunMode.单颗模式)
        //                                {
        //                                    isEqual.Dispose();
        //                                    HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
        //                                    if (isEqual.Length > 0 && isEqual != 1)
        //                                    {
        //                                        DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                                        if (defectRegion != null)
        //                                        {
        //                                            defectRegion.defectRegionInfos.Add(new DefectInfo(MethName + item.Name + "_Gain_切割" + i + param.ImgType.ToString(), gainRegion.Clone()));
        //                                        }
        //                                    }
        //                                }
        //                                HObject tranRegion;
        //                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
        //                                itemThreshold.Dispose();
        //                                itemThreshold = tranRegion;
        //                                gainRegion.Dispose();

        //                            }
        //                        }
        //                    }
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        isEqual.Dispose();
        //                        HOperatorSet.TestEqualRegion(itemThreshold, emptyRegion, out isEqual);
        //                        if (isEqual.Length > 0 && isEqual != 1)
        //                        {
        //                            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                            if (defectRegion != null)
        //                            {
        //                                defectRegion.defectRegionInfos.Add(new DefectInfo(MethName + item.Name + "_Gain_切割All", itemThreshold.Clone()));
        //                            }
        //                        }
        //                    }
        //                    #endregion

        //                    #region 直接阈值跟随切割
        //                    foreach (ThresGroupParam param in item.thresGroupParams)
        //                    {
        //                        HObject cropImage;
        //                        if (!firstThres)
        //                        {
        //                            HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), inspectRegion, out cropImage);
        //                        }
        //                        else
        //                        {
        //                            cropImage = cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion);
        //                        }

        //                        if (param.UseLimit)
        //                        {
        //                            HObject limitRegion;
        //                            HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                isEqual.Dispose();
        //                                HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
        //                                if (isEqual.Length > 0 && isEqual != 1)
        //                                {
        //                                    DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                                    if (defectRegion != null)
        //                                    {
        //                                        defectRegion.defectRegionInfos.Add(new DefectInfo(MethName + item.Name + "_界限" + param.ImgType.ToString(), limitRegion.Clone()));
        //                                    }
        //                                }
        //                            }
        //                            HObject tranRegion;
        //                            HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
        //                            itemThreshold.Dispose();
        //                            itemThreshold = tranRegion;
        //                            limitRegion.Dispose();
        //                        }
        //                        if (!firstThres)
        //                        {
        //                            cropImage.Dispose();
        //                        }
        //                    }
        //                    #endregion
        //                }


        //                clipImage.Dispose();
        //                partitionRegion.Dispose();
        //                selectRegion.Dispose();

        //                clipNum.Dispose();

        //                #endregion
        //            }
        //            else
        //            {
        //                #region 不进行切割直接阈值
        //                foreach (ThresGroupParam param in item.thresGroupParams)
        //                {
        //                    HObject cropImage;
        //                    #region 单组卡控

        //                    if (!firstThres)
        //                    {
        //                        HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), inspectRegion, out cropImage);
        //                    }
        //                    else
        //                    {
        //                        cropImage = cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion);
        //                    }

        //                    if (param.UseLimit)
        //                    {
        //                        HObject limitRegion;
        //                        HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);
        //                        if (runMode == RunMode.单颗模式)
        //                        {

        //                            isEqual.Dispose();
        //                            HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual != 1)
        //                            {
        //                                DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                                if (defectRegion != null)
        //                                {
        //                                    defectRegion.defectRegionInfos.Add(new DefectInfo(MethName + "_" + item.Name + "_界限_" + param.ImgType.ToString(), limitRegion.Clone()));
        //                                }
        //                            }
        //                        }
        //                        HObject tranRegion;
        //                        HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
        //                        itemThreshold.Dispose();
        //                        itemThreshold = tranRegion;

        //                        limitRegion.Dispose();
        //                    }

        //                    if (param.UseGain)
        //                    {
        //                        HObject gainRegion;
        //                        DynamicThd(cropImage, inspectRegion, runMode, regionName, param, out gainRegion);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            isEqual.Dispose();
        //                            HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual != 1)
        //                            {
        //                                DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                                if (defectRegion != null)
        //                                {
        //                                    defectRegion.defectRegionInfos.Add(new DefectInfo(MethName + item.Name + "_Gain" + param.ImgType.ToString(), gainRegion.Clone()));
        //                                }
        //                            }

        //                        }
        //                        HObject tranRegion;
        //                        HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
        //                        itemThreshold.Dispose();
        //                        itemThreshold = tranRegion;
        //                        gainRegion.Dispose();
        //                    }
        //                    #endregion

        //                    if (!firstThres)
        //                    {
        //                        cropImage.Dispose();
        //                    }

        //                }
        //                #endregion
        //            }

        //            ho_ThresholdRegion.Dispose();
        //            ho_ThresholdRegion = itemThreshold;

        //            if (runMode == RunMode.单颗模式)
        //            {
        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                    if (defectRegion != null)
        //                    {
        //                        defectRegion.defectRegionInfos.Add(new DefectInfo(MethName + item.Name + "_ThresRegion", ho_ThresholdRegion.Clone()));
        //                    }
        //                }
        //            }

        //            if (ThresholdParamsNum < thresholdParams.Count)
        //            {
        //                inspectRegion.Dispose();
        //                HOperatorSet.GenEmptyObj(out inspectRegion);
        //                HObject trans1;
        //                HOperatorSet.Union2(ho_ThresholdRegion, inspectRegion, out trans1);
        //                inspectRegion.Dispose();
        //                inspectRegion = trans1;
        //            }
        //            firstThres = false;
        //        }
        //        else
        //        {
        //            break;
        //        }


        //    }

        //    inspectRegion.Dispose();
        //    emptyRegion.Dispose();
        //    isEqual.Dispose();
        //}
        #endregion

        ///// <summary>
        ///// 根据传入的参数进行检测
        ///// </summary>
        ///// <param name="defectInfo"></param>
        ///// <param name="commonDatas"></param>
        ///// <param name="runMode"></param>
        ///// <param name="ho_ThresholdRegion"></param>
        //public void Thresholding(List<VariaCryImage> Imgs, HObject affineRegion, DefectInfo defectInfo, RunMode runMode, string regionName, List<ThresholdParam> thresholdParams, out HObject ho_ThresholdRegion)
        //{
        //    HOperatorSet.GenEmptyObj(out ho_ThresholdRegion);

        //    HObject inspectRegion;
        //    HOperatorSet.GenEmptyObj(out inspectRegion);

        //    HObject tran;
        //    HOperatorSet.Union2(inspectRegion, affineRegion, out tran);//affineRegion在这里不可以释放
        //    inspectRegion.Dispose();
        //    inspectRegion = tran;

        //    HObject emptyRegion;
        //    HOperatorSet.GenEmptyRegion(out emptyRegion);

        //    HTuple isEqual = new HTuple();
        //    //是否是第一次卡控
        //    bool firstThres = true;
        //    int ThresholdParamsNum = 0;
        //    foreach (ThresholdParam item in thresholdParams)
        //    {
        //        ThresholdParamsNum++;
        //        HObject itemThreshold;
        //        HOperatorSet.GenEmptyObj(out itemThreshold);
        //        isEqual.Dispose();
        //        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //        if (isEqual != 1)
        //        {
        //            if (item.UseClip)
        //            {
        //                #region 判断是否需要先切割成小区域来判定 
        //                HObject clipImage;
        //                HObject partitionRegion;
        //                HObject selectRegion;
        //                HObject RowRegion;
        //                HObject ColRegion;

        //                HOperatorSet.GenEmptyObj(out clipImage);
        //                HOperatorSet.GenEmptyObj(out partitionRegion);
        //                HOperatorSet.GenEmptyObj(out selectRegion);
        //                HOperatorSet.GenEmptyObj(out RowRegion);
        //                HOperatorSet.GenEmptyObj(out ColRegion);

        //                HTuple clipNum = new HTuple();

        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //                if (isEqual != 1)
        //                {
        //                    #region 切割Gain
        //                    if (item.Classic)
        //                    {
        //                        #region 分宽
        //                        RowRegion.Dispose();
        //                        HOperatorSet.ClipRegionRel(inspectRegion, out RowRegion, 0, 0, item.ClassicSize, item.ClassicSize);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            isEqual.Dispose();
        //                            HOperatorSet.TestEqualRegion(RowRegion, emptyRegion, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual != 1)
        //                            {
        //                                defectInfo.AddNodeDefect(item.Name + "_行区分区域", RowRegion.Clone());
        //                            }
        //                        }
        //                        partitionRegion.Dispose();
        //                        HOperatorSet.PartitionRectangle(RowRegion, out partitionRegion, item.ClipWidth, item.ClipHeight);
        //                        clipNum.Dispose();
        //                        HOperatorSet.CountObj(partitionRegion, out clipNum);
        //                        #region 显示切割范围
        //                        //if (runMode == RunMode.单颗模式)
        //                        //{
        //                        //    isEqual.Dispose();
        //                        //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
        //                        //    if (isEqual.Length > 0 && isEqual != 1)
        //                        //    {
        //                        //        for (int i = 0; i < clipNum; i++)
        //                        //        {
        //                        //            HObject obj;
        //                        //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
        //                        //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                        //            if (defectRegion != null)
        //                        //            {
        //                        //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
        //                        //            }
        //                        //            obj.Dispose();
        //                        //        }

        //                        //    }
        //                        //}
        //                        #endregion
        //                        for (int i = 0; i < clipNum; i++)
        //                        {
        //                            selectRegion.Dispose();
        //                            HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
        //                            foreach (ThresGroupParam param in item.thresGroupParams)
        //                            {
        //                                if (param.UseGain)
        //                                {
        //                                    clipImage.Dispose();
        //                                    HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType].CryImage, selectRegion, out clipImage);
        //                                    int min, max;
        //                                    HObject gainRegion;
        //                                    DynamicThd(clipImage, selectRegion, item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion, out min, out max);
        //                                    if (runMode == RunMode.单颗模式)
        //                                    {
        //                                        isEqual.Dispose();
        //                                        HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
        //                                        if (isEqual.Length > 0 && isEqual != 1)
        //                                        {
        //                                            defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
        //                                        }
        //                                    }
        //                                    HObject tranRegion;
        //                                    HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
        //                                    itemThreshold.Dispose();
        //                                    itemThreshold = tranRegion;
        //                                    gainRegion.Dispose();

        //                                }
        //                            }
        //                        }


        //                        #endregion

        //                        #region 分高
        //                        ColRegion.Dispose();
        //                        HOperatorSet.ClipRegionRel(inspectRegion, out ColRegion, item.ClassicSize, item.ClassicSize, 0, 0);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            isEqual.Dispose();
        //                            HOperatorSet.TestEqualRegion(ColRegion, emptyRegion, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual != 1)
        //                            {
        //                                defectInfo.AddNodeDefect(item.Name + "_竖区分区域", ColRegion.Clone());
        //                            }
        //                        }
        //                        partitionRegion.Dispose();
        //                        HOperatorSet.PartitionRectangle(ColRegion, out partitionRegion, item.ClipWidth, item.ClipHeight);
        //                        clipNum.Dispose();
        //                        HOperatorSet.CountObj(partitionRegion, out clipNum);
        //                        #region 显示切割范围
        //                        //if (runMode == RunMode.单颗模式)
        //                        //{
        //                        //    isEqual.Dispose();
        //                        //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
        //                        //    if (isEqual.Length > 0 && isEqual != 1)
        //                        //    {
        //                        //        for (int i = 0; i < clipNum; i++)
        //                        //        {
        //                        //            HObject obj;
        //                        //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
        //                        //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                        //            if (defectRegion != null)
        //                        //            {
        //                        //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
        //                        //            }
        //                        //            obj.Dispose();
        //                        //        }

        //                        //    }
        //                        //}
        //                        #endregion
        //                        for (int i = 0; i < clipNum; i++)
        //                        {
        //                            selectRegion.Dispose();
        //                            HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
        //                            foreach (ThresGroupParam param in item.thresGroupParams)
        //                            {
        //                                if (param.UseGain)
        //                                {
        //                                    clipImage.Dispose();
        //                                    HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType].CryImage, selectRegion, out clipImage);
        //                                    HObject gainRegion;
        //                                    int min, max;
        //                                    DynamicThd(clipImage, selectRegion, item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion, out min, out max);
        //                                    if (runMode == RunMode.单颗模式)
        //                                    {
        //                                        isEqual.Dispose();
        //                                        HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
        //                                        if (isEqual.Length > 0 && isEqual != 1)
        //                                        {
        //                                            defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
        //                                        }
        //                                    }
        //                                    HObject tranRegion;
        //                                    HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
        //                                    itemThreshold.Dispose();
        //                                    itemThreshold = tranRegion;
        //                                    gainRegion.Dispose();

        //                                }
        //                            }
        //                        }

        //                        #endregion
        //                    }
        //                    else
        //                    {
        //                        partitionRegion.Dispose();
        //                        HOperatorSet.PartitionRectangle(inspectRegion, out partitionRegion, item.ClipWidth, item.ClipHeight);
        //                        clipNum.Dispose();
        //                        HOperatorSet.CountObj(partitionRegion, out clipNum);
        //                        #region 显示切割范围
        //                        //if (runMode == RunMode.单颗模式)
        //                        //{
        //                        //    isEqual.Dispose();
        //                        //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
        //                        //    if (isEqual.Length > 0 && isEqual != 1)
        //                        //    {
        //                        //        for (int i = 0; i < clipNum; i++)
        //                        //        {
        //                        //            HObject obj;
        //                        //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
        //                        //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
        //                        //            if (defectRegion != null)
        //                        //            {
        //                        //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
        //                        //            }
        //                        //            obj.Dispose();
        //                        //        }

        //                        //    }
        //                        //}
        //                        #endregion
        //                        for (int i = 0; i < clipNum; i++)
        //                        {
        //                            selectRegion.Dispose();
        //                            HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
        //                            foreach (ThresGroupParam param in item.thresGroupParams)
        //                            {
        //                                if (param.UseGain)
        //                                {
        //                                    clipImage.Dispose();
        //                                    HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType].CryImage, selectRegion, out clipImage);
        //                                    HObject gainRegion;
        //                                    int min, max;
        //                                    DynamicThd(clipImage, selectRegion, item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion, out min, out max);
        //                                    if (runMode == RunMode.单颗模式)
        //                                    {
        //                                        isEqual.Dispose();
        //                                        HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
        //                                        if (isEqual.Length > 0 && isEqual != 1)
        //                                        {
        //                                            defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
        //                                        }
        //                                    }
        //                                    HObject tranRegion;
        //                                    HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
        //                                    itemThreshold.Dispose();
        //                                    itemThreshold = tranRegion;
        //                                    gainRegion.Dispose();

        //                                }
        //                            }
        //                        }
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            isEqual.Dispose();
        //                            HOperatorSet.TestEqualRegion(itemThreshold, emptyRegion, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual != 1)
        //                            {
        //                                defectInfo.AddNodeDefect(item.Name + "_Gain_切割All", itemThreshold.Clone());
        //                            }
        //                        }
        //                    }




        //                    #endregion

        //                    #region 直接阈值跟随切割
        //                    foreach (ThresGroupParam param in item.thresGroupParams)
        //                    {
        //                        HObject cropImage;
        //                        if (!firstThres)
        //                        {
        //                            HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType].CryImage, inspectRegion, out cropImage);
        //                        }
        //                        else
        //                        {
        //                            HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType].CryImage, affineRegion, out cropImage);
        //                        }

        //                        if (param.UseLimit)
        //                        {
        //                            HObject limitRegion;
        //                            HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                isEqual.Dispose();
        //                                HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
        //                                if (isEqual.Length > 0 && isEqual != 1)
        //                                {
        //                                    defectInfo.AddNodeDefect(item.Name + "_界限" + param.ImgType.ToString(), limitRegion.Clone());
        //                                }
        //                            }
        //                            HObject tranRegion;
        //                            HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
        //                            itemThreshold.Dispose();
        //                            itemThreshold = tranRegion;
        //                            limitRegion.Dispose();
        //                        }
        //                        if (!firstThres)
        //                        {
        //                            cropImage.Dispose();
        //                        }
        //                    }
        //                    #endregion
        //                }


        //                clipImage.Dispose();
        //                partitionRegion.Dispose();
        //                selectRegion.Dispose();

        //                clipNum.Dispose();

        //                #endregion
        //            }
        //            else
        //            {
        //                #region 不进行切割直接阈值
        //                foreach (ThresGroupParam param in item.thresGroupParams)
        //                {
        //                    HObject cropImage;
        //                    #region 单组卡控

        //                    if (!firstThres)
        //                    {
        //                        HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType].CryImage, inspectRegion, out cropImage);
        //                    }
        //                    else
        //                    {
        //                        HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType].CryImage, affineRegion, out cropImage);
        //                    }

        //                    if (param.UseLimit)
        //                    {
        //                        HObject limitRegion;
        //                        HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);

        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            isEqual.Dispose();
        //                            HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual != 1)
        //                            {
        //                                defectInfo.AddNodeDefect(item.Name + "_界限_" + param.ImgType.ToString(), limitRegion.Clone());
        //                            }
        //                        }

        //                        HObject tranRegion;
        //                        HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
        //                        itemThreshold.Dispose();
        //                        itemThreshold = tranRegion;

        //                        limitRegion.Dispose();
        //                    }

        //                    if (param.UseGain)
        //                    {
        //                        HObject gainRegion;
        //                        int min, max;
        //                        DynamicThd(cropImage, inspectRegion, item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion, out min, out max);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            isEqual.Dispose();
        //                            HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual != 1)
        //                            {
        //                                defectInfo.AddNodeDefect(item.Name + "_Gain" + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
        //                            }

        //                        }
        //                        HObject tranRegion;
        //                        HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
        //                        itemThreshold.Dispose();
        //                        itemThreshold = tranRegion;
        //                        gainRegion.Dispose();
        //                    }
        //                    #endregion

        //                    if (!firstThres)
        //                    {
        //                        cropImage.Dispose();
        //                    }

        //                }
        //                #endregion
        //            }


        //            if (item.UseResultDeal)
        //            {
        //                if (item.UseBorderDefectFilter)
        //                {
        //                    HObject tran1 = new HObject();
        //                    HObject tran2 = new HObject();
        //                    HObject tran3 = new HObject();

        //                    HObject border = new HObject();
        //                    HTuple num = new HTuple();
        //                    HTuple areaOri = new HTuple();
        //                    HTuple areaDif = new HTuple();
        //                    double ration = 0;
        //                    tran1.Dispose();
        //                    HOperatorSet.ErosionCircle(inspectRegion, out tran1, item.BorderArea + 0.5);
        //                    border.Dispose();
        //                    HOperatorSet.Difference(inspectRegion, tran1, out border);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectInfo.AddNodeDefect(item.Name + "_边界区", border.Clone());
        //                    }
        //                    tran1.Dispose();
        //                    HOperatorSet.Connection(itemThreshold, out tran1);
        //                    num.Dispose();
        //                    HOperatorSet.CountObj(tran1, out num);
        //                    for (int i = 0; i < num; i++)
        //                    {
        //                        tran2.Dispose();
        //                        HOperatorSet.SelectObj(tran1, out tran2, i + 1);
        //                        tran3.Dispose();
        //                        HOperatorSet.Difference(tran2, border, out tran3);

        //                        areaOri.Dispose();
        //                        HOperatorSet.RegionFeatures(tran2, "area", out areaOri);
        //                        areaDif.Dispose();
        //                        HOperatorSet.RegionFeatures(tran3, "area", out areaDif);
        //                        ration = areaDif.D / areaOri.D;
        //                        if (ration < item.PassArea)
        //                        {
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectInfo.AddNodeDefect(item.Name + "_区域比例过低剔除" + i + "比例:" + ration.ToString("f2"), tran2.Clone());
        //                            }
        //                            HObject tran4;
        //                            HOperatorSet.Difference(itemThreshold, tran2, out tran4);
        //                            itemThreshold.Dispose();
        //                            itemThreshold = tran4;
        //                        }
        //                    }
        //                    tran1.Dispose();
        //                    tran2.Dispose();
        //                    tran3.Dispose();
        //                    border.Dispose();
        //                    num.Dispose();
        //                    areaOri.Dispose();
        //                    areaDif.Dispose();
        //                }
        //                ho_ThresholdRegion.Dispose();
        //                ho_ThresholdRegion = itemThreshold;
        //            }
        //            else
        //            {

        //                ho_ThresholdRegion.Dispose();
        //                ho_ThresholdRegion = itemThreshold;
        //            }


        //            if (runMode == RunMode.单颗模式)
        //            {
        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(ho_ThresholdRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    defectInfo.AddNodeDefect(item.Name + "_ThresRegion", ho_ThresholdRegion.Clone());
        //                }
        //            }

        //            if (ThresholdParamsNum < thresholdParams.Count)
        //            {
        //                inspectRegion.Dispose();
        //                HOperatorSet.GenEmptyObj(out inspectRegion);
        //                HObject trans1;
        //                HOperatorSet.Union2(ho_ThresholdRegion, inspectRegion, out trans1);
        //                inspectRegion.Dispose();
        //                inspectRegion = trans1;
        //            }
        //            firstThres = false;
        //        }
        //        else
        //        {
        //            break;
        //        }


        //    }

        //    inspectRegion.Dispose();
        //    emptyRegion.Dispose();
        //    isEqual.Dispose();
        //}

        ///// <summary>
        ///// 用于规定区域进行的瑕疵卡控
        ///// </summary>
        ///// <param name="Imgs"></param>
        ///// <param name="affineRegion"></param>
        ///// <param name="defectInfo"></param>
        ///// <param name="runMode"></param>
        ///// <param name="regionName"></param>
        ///// <param name="ho_ThresholdRegion">检测瑕疵</param>
        //public void Thresholding(List<VariaCryImage> Imgs, HObject affineRegion, DefectInfo defectInfo, RunMode runMode, string regionName, out HObject ho_ThresholdRegion)
        //{
        //    HOperatorSet.GenEmptyObj(out ho_ThresholdRegion);

        //    HObject inspectRegion;
        //    HOperatorSet.GenEmptyObj(out inspectRegion);

        //    HObject tran;
        //    HOperatorSet.Union2(inspectRegion, affineRegion, out tran);//affineRegion在这里不可以释放
        //    inspectRegion.Dispose();
        //    inspectRegion = tran;

        //    HObject emptyRegion;
        //    HOperatorSet.GenEmptyRegion(out emptyRegion);

        //    HTuple isEqual = new HTuple();
        //    //是否是第一次卡控
        //    bool firstThres = true;
        //    int ThresholdParamsNum = 0;
        //    foreach (ThresholdParam item in thresholdParams)
        //    {
        //        ThresholdParamsNum++;
        //        HObject itemThreshold;
        //        HOperatorSet.GenEmptyObj(out itemThreshold);
        //        isEqual.Dispose();
        //        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //        if (isEqual.Length > 0 && isEqual != 1)
        //        {
        //            if (item.UseClip)
        //            {
        //                #region 判断是否需要先切割成小区域来判定 
        //                HObject clipImage;
        //                HObject partitionRegion;
        //                HObject selectRegion;
        //                HObject tranRegion1;

        //                HOperatorSet.GenEmptyObj(out clipImage);
        //                HOperatorSet.GenEmptyObj(out partitionRegion);
        //                HOperatorSet.GenEmptyObj(out selectRegion);
        //                HOperatorSet.GenEmptyObj(out tranRegion1);

        //                HTuple clipNum = new HTuple();
        //                HTuple Mean = new HTuple();
        //                HTuple Devia = new HTuple();
        //                HTuple ThreMin = new HTuple();
        //                HTuple ThreMax = new HTuple();

        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    #region 切割Gain
        //                    tranRegion1.Dispose();
        //                    HOperatorSet.PartitionRectangle(inspectRegion, out tranRegion1, item.ClipWidth, item.ClipHeight);
        //                    partitionRegion.Dispose();
        //                    HOperatorSet.SelectShape(tranRegion1, out partitionRegion, "area", "and", 2, 9999999999999);
        //                    clipNum.Dispose();
        //                    HOperatorSet.CountObj(partitionRegion, out clipNum);
        //                    #region 显示切割范围
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        isEqual.Dispose();
        //                        HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
        //                        if (isEqual.Length > 0 && isEqual != 1)
        //                        {
        //                            HObject obj;
        //                            HOperatorSet.ErosionCircle(partitionRegion, out obj, 1.5);
        //                            defectInfo.subDefectInfos.Add(new DefectInfo(MethName + item.Name + "_Gain切割范围", obj.Clone()));
        //                            obj.Dispose();
        //                        }
        //                    }
        //                    #endregion

        //                    foreach (ThresGroupParam param in item.thresGroupParams)
        //                    {
        //                        if (param.UseGain)
        //                        {
        //                            Mean.Dispose(); Devia.Dispose();
        //                            HOperatorSet.Intensity(partitionRegion, Imgs[(int)param.ImgType].CryImage, out Mean, out Devia);
        //                            ThreMin.Dispose(); ThreMax.Dispose();
        //                            CalThresValue(param, Mean, Devia, out ThreMin, out ThreMax);
        //                            for (int i = 0; i < clipNum; i++)
        //                            {
        //                                selectRegion.Dispose();
        //                                HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
        //                                clipImage.Dispose();
        //                                HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType].CryImage, selectRegion, out clipImage);
        //                                HObject gainRegion;
        //                                HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);
        //                                if (runMode == RunMode.单颗模式)
        //                                {
        //                                    isEqual.Dispose();
        //                                    HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
        //                                    if (isEqual.Length > 0 && isEqual != 1)
        //                                    {
        //                                        defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString(), gainRegion.Clone());
        //                                    }
        //                                }

        //                                HObject tranRegion;
        //                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
        //                                itemThreshold.Dispose();
        //                                itemThreshold = tranRegion;
        //                                gainRegion.Dispose();

        //                            }
        //                        }
        //                    }
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        isEqual.Dispose();
        //                        HOperatorSet.TestEqualRegion(itemThreshold, emptyRegion, out isEqual);
        //                        if (isEqual.Length > 0 && isEqual != 1)
        //                        {
        //                            defectInfo.AddNodeDefect(item.Name + "_Gain_切割All", itemThreshold.Clone());
        //                        }
        //                    }

        //                    #endregion

        //                    #region 直接阈值跟随切割
        //                    foreach (ThresGroupParam param in item.thresGroupParams)
        //                    {
        //                        HObject cropImage;
        //                        if (!firstThres)
        //                        {
        //                            HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType].CryImage, inspectRegion, out cropImage);
        //                        }
        //                        else
        //                        {
        //                            HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType].CryImage, affineRegion, out cropImage);
        //                        }

        //                        if (param.UseLimit)
        //                        {
        //                            HObject limitRegion;
        //                            HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                isEqual.Dispose();
        //                                HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
        //                                if (isEqual.Length > 0 && isEqual != 1)
        //                                {
        //                                    defectInfo.AddNodeDefect(item.Name + "_界限" + param.ImgType.ToString(), limitRegion.Clone());
        //                                }
        //                            }
        //                            HObject tranRegion;
        //                            HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
        //                            itemThreshold.Dispose();
        //                            itemThreshold = tranRegion;
        //                            limitRegion.Dispose();
        //                        }
        //                        cropImage.Dispose();
        //                    }
        //                    #endregion
        //                }


        //                clipImage.Dispose();
        //                partitionRegion.Dispose();
        //                selectRegion.Dispose();
        //                tranRegion1.Dispose();

        //                clipNum.Dispose();
        //                Mean.Dispose();
        //                Devia.Dispose();
        //                ThreMax.Dispose();
        //                ThreMin.Dispose();
        //                #endregion
        //            }
        //            else
        //            {
        //                #region 不进行切割直接阈值
        //                foreach (ThresGroupParam param in item.thresGroupParams)
        //                {
        //                    HObject cropImage;
        //                    #region 单组卡控

        //                    if (!firstThres)
        //                    {
        //                        HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType].CryImage, inspectRegion, out cropImage);
        //                    }
        //                    else
        //                    {
        //                        HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType].CryImage, affineRegion, out cropImage);
        //                    }

        //                    if (param.UseLimit)
        //                    {
        //                        HObject limitRegion;
        //                        HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);

        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            isEqual.Dispose();
        //                            HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual != 1)
        //                            {
        //                                defectInfo.AddNodeDefect(item.Name + "_界限_" + param.ImgType.ToString(), limitRegion.Clone());
        //                            }
        //                        }

        //                        HObject tranRegion;
        //                        HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
        //                        itemThreshold.Dispose();
        //                        itemThreshold = tranRegion;

        //                        limitRegion.Dispose();
        //                    }

        //                    if (param.UseGain)
        //                    {
        //                        HObject gainRegion;
        //                        int min, max;
        //                        DynamicThd(cropImage, inspectRegion, item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion, out min, out max);
        //                        if (runMode == RunMode.单颗模式)
        //                        {
        //                            isEqual.Dispose();
        //                            HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
        //                            if (isEqual.Length > 0 && isEqual != 1)
        //                            {
        //                                defectInfo.AddNodeDefect(item.Name + "_Gain" + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
        //                            }
        //                        }
        //                        HObject tranRegion;
        //                        HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
        //                        itemThreshold.Dispose();
        //                        itemThreshold = tranRegion;
        //                        gainRegion.Dispose();
        //                    }
        //                    #endregion
        //                    cropImage.Dispose();
        //                }
        //                #endregion
        //            }


        //            if (item.UseResultDeal)
        //            {
        //                if (item.UseBorderDefectFilter)
        //                {
        //                    HObject tran1 = new HObject();
        //                    HObject tran2 = new HObject();
        //                    HObject tran3 = new HObject();

        //                    HObject border = new HObject();
        //                    HTuple num = new HTuple();
        //                    HTuple areaOri = new HTuple();
        //                    HTuple areaDif = new HTuple();
        //                    double ration = 0;
        //                    tran1.Dispose();
        //                    HOperatorSet.ErosionCircle(inspectRegion, out tran1, item.BorderArea + 0.5);

        //                    border.Dispose();
        //                    HOperatorSet.Difference(inspectRegion, tran1, out border);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectInfo.AddNodeDefect(item.Name + "_边界区", border.Clone());
        //                    }
        //                    tran1.Dispose();
        //                    HOperatorSet.Connection(itemThreshold, out tran1);
        //                    num.Dispose();
        //                    HOperatorSet.CountObj(tran1, out num);
        //                    for (int i = 0; i < num; i++)
        //                    {
        //                        tran2.Dispose();
        //                        HOperatorSet.SelectObj(tran1, out tran2, i + 1);
        //                        tran3.Dispose();
        //                        HOperatorSet.Difference(tran2, border, out tran3);
        //                        areaOri.Dispose();
        //                        HOperatorSet.RegionFeatures(tran2, "area", out areaOri);
        //                        areaDif.Dispose();
        //                        HOperatorSet.RegionFeatures(tran3, "area", out areaDif);
        //                        ration = (areaDif.D / areaOri.D) * 100;
        //                        if (ration < item.PassArea)
        //                        {
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectInfo.AddNodeDefect(item.Name + "_区域比例过低剔除" + i + "比例:" + ration.ToString("f2"), tran2.Clone());
        //                            }
        //                            HObject tran4;
        //                            HOperatorSet.Difference(itemThreshold, tran2, out tran4);
        //                            itemThreshold.Dispose();
        //                            itemThreshold = tran4;
        //                        }
        //                    }
        //                    tran1.Dispose();
        //                    tran2.Dispose();
        //                    tran3.Dispose();
        //                    border.Dispose();
        //                    num.Dispose();
        //                    areaOri.Dispose();
        //                    areaDif.Dispose();
        //                }
        //                ho_ThresholdRegion.Dispose();
        //                ho_ThresholdRegion = itemThreshold;
        //            }
        //            else
        //            {

        //                ho_ThresholdRegion.Dispose();
        //                ho_ThresholdRegion = itemThreshold;
        //            }


        //            if (runMode == RunMode.单颗模式)
        //            {
        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    defectInfo.AddNodeDefect(item.Name + "_ThresRegion", ho_ThresholdRegion.Clone());
        //                }
        //            }

        //            if (ThresholdParamsNum < thresholdParams.Count)
        //            {
        //                inspectRegion.Dispose();
        //                HOperatorSet.GenEmptyObj(out inspectRegion);
        //                HObject trans1;
        //                HOperatorSet.Union2(ho_ThresholdRegion, inspectRegion, out trans1);
        //                inspectRegion.Dispose();
        //                inspectRegion = trans1;
        //            }
        //            firstThres = false;
        //        }
        //    }

        //    inspectRegion.Dispose();
        //    emptyRegion.Dispose();
        //    isEqual.Dispose();
        //}

        /// <summary>
        /// 根据传入的参数进行检测
        /// </summary>
        /// <param name="defectInfo"></param>
        /// <param name="commonDatas"></param>
        /// <param name="runMode"></param>
        /// <param name="ho_ThresholdRegion"></param>
        public void Thresholding(List<HObject> Imgs, RegionImg cryImgs, HObject affineRegion, DefectInfo defectInfo, RunMode runMode, string regionName,List<ThresholdParam> thresholdParams, out HObject ho_ThresholdRegion)
        {
            HOperatorSet.GenEmptyObj(out ho_ThresholdRegion);

            HObject inspectRegion;
            HOperatorSet.GenEmptyObj(out inspectRegion);

            HObject tran;
            HOperatorSet.Union2(inspectRegion, affineRegion, out tran);//affineRegion在这里不可以释放
            inspectRegion.Dispose();
            inspectRegion = tran;

            HObject emptyRegion;
            HOperatorSet.GenEmptyRegion(out emptyRegion);

            HTuple isEqual = new HTuple();
            //是否是第一次卡控
            bool firstThres = true;
            int ThresholdParamsNum = 0;
            foreach (ThresholdParam item in thresholdParams)
            {
                ThresholdParamsNum++;
                HObject itemThreshold;
                HOperatorSet.GenEmptyObj(out itemThreshold);
                isEqual.Dispose();
                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
                if (isEqual != 1)
                {
                    if (item.UseClip)
                    {
                        #region 判断是否需要先切割成小区域来判定 
                        HObject clipImage;
                        HObject partitionRegion;
                        HObject selectRegion;
                        HObject RowRegion;
                        HObject ColRegion;

                        HOperatorSet.GenEmptyObj(out clipImage);
                        HOperatorSet.GenEmptyObj(out partitionRegion);
                        HOperatorSet.GenEmptyObj(out selectRegion);
                        HOperatorSet.GenEmptyObj(out RowRegion);
                        HOperatorSet.GenEmptyObj(out ColRegion);

                        HTuple clipNum = new HTuple();

                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
                        if (isEqual != 1)
                        {
                            #region 切割Gain
                            if (item.Classic)
                            {
                                #region 分宽
                                RowRegion.Dispose();
                                HOperatorSet.ClipRegionRel(inspectRegion,out RowRegion, 0, 0, item.ClassicSize, item.ClassicSize);
                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(RowRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_行区分区域", RowRegion.Clone());
                                    }
                                }
                                partitionRegion.Dispose();
                                HOperatorSet.PartitionRectangle(RowRegion, out partitionRegion, item.ClipWidth, item.ClipHeight);
                                clipNum.Dispose();
                                HOperatorSet.CountObj(partitionRegion, out clipNum);
                                #region 显示切割范围
                                //if (runMode == RunMode.单颗模式)
                                //{
                                //    isEqual.Dispose();
                                //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
                                //    if (isEqual.Length > 0 && isEqual != 1)
                                //    {
                                //        for (int i = 0; i < clipNum; i++)
                                //        {
                                //            HObject obj;
                                //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
                                //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
                                //            if (defectRegion != null)
                                //            {
                                //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
                                //            }
                                //            obj.Dispose();
                                //        }

                                //    }
                                //}
                                #endregion
                                for (int i = 0; i < clipNum; i++)
                                {
                                    selectRegion.Dispose();
                                    HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                    foreach (ThresGroupParam param in item.thresGroupParams)
                                    {
                                        if (param.UseGain)
                                        {
                                            clipImage.Dispose();
                                            HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), selectRegion, out clipImage);
                                            HObject gainRegion;
                                            int min, max;
                                            DynamicThd(clipImage, selectRegion,item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion, out min, out max);
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                isEqual.Dispose();
                                                HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                                                if (isEqual.Length > 0 && isEqual != 1)
                                                {
                                                    defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
                                                }
                                            }
                                            HObject tranRegion;
                                            HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                                            itemThreshold.Dispose();
                                            itemThreshold = tranRegion;
                                            gainRegion.Dispose();

                                        }
                                    }
                                }


                                #endregion

                                #region 分高
                                ColRegion.Dispose();
                                HOperatorSet.ClipRegionRel(inspectRegion, out ColRegion, item.ClassicSize, item.ClassicSize, 0, 0);
                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(ColRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_竖区分区域", ColRegion.Clone());
                                    }
                                }
                                partitionRegion.Dispose();
                                HOperatorSet.PartitionRectangle(ColRegion, out partitionRegion, item.ClipWidth, item.ClipHeight);
                                clipNum.Dispose();
                                HOperatorSet.CountObj(partitionRegion, out clipNum);
                                #region 显示切割范围
                                //if (runMode == RunMode.单颗模式)
                                //{
                                //    isEqual.Dispose();
                                //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
                                //    if (isEqual.Length > 0 && isEqual != 1)
                                //    {
                                //        for (int i = 0; i < clipNum; i++)
                                //        {
                                //            HObject obj;
                                //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
                                //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
                                //            if (defectRegion != null)
                                //            {
                                //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
                                //            }
                                //            obj.Dispose();
                                //        }

                                //    }
                                //}
                                #endregion
                                for (int i = 0; i < clipNum; i++)
                                {
                                    selectRegion.Dispose();
                                    HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                    foreach (ThresGroupParam param in item.thresGroupParams)
                                    {
                                        if (param.UseGain)
                                        {
                                            clipImage.Dispose();
                                            HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), selectRegion, out clipImage);
                                            HObject gainRegion;
                                            int min, max;
                                            DynamicThd(clipImage, selectRegion,item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion,out min,out max);
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                isEqual.Dispose();
                                                HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                                                if (isEqual.Length > 0 && isEqual != 1)
                                                {
                                                    defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
                                                }
                                            }
                                            HObject tranRegion;
                                            HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                                            itemThreshold.Dispose();
                                            itemThreshold = tranRegion;
                                            gainRegion.Dispose();

                                        }
                                    }
                                }

                                #endregion
                            }
                            else
                            {
                                partitionRegion.Dispose();
                                HOperatorSet.PartitionRectangle(inspectRegion, out partitionRegion, item.ClipWidth, item.ClipHeight);
                                clipNum.Dispose();
                                HOperatorSet.CountObj(partitionRegion, out clipNum);
                                #region 显示切割范围
                                //if (runMode == RunMode.单颗模式)
                                //{
                                //    isEqual.Dispose();
                                //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
                                //    if (isEqual.Length > 0 && isEqual != 1)
                                //    {
                                //        for (int i = 0; i < clipNum; i++)
                                //        {
                                //            HObject obj;
                                //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
                                //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
                                //            if (defectRegion != null)
                                //            {
                                //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
                                //            }
                                //            obj.Dispose();
                                //        }
                                //    }
                                //}
                                #endregion
                                for (int i = 0; i < clipNum; i++)
                                {
                                    selectRegion.Dispose();
                                    HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                    foreach (ThresGroupParam param in item.thresGroupParams)
                                    {
                                        if (param.UseGain)
                                        {
                                            clipImage.Dispose();
                                            HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), selectRegion, out clipImage);
                                            HObject gainRegion;
                                            int min, max;
                                            DynamicThd(clipImage, selectRegion,item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion,out min,out max);
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                isEqual.Dispose();
                                                HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                                                if (isEqual.Length > 0 && isEqual != 1)
                                                {
                                                    defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
                                                }
                                            }
                                            HObject tranRegion;
                                            HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                                            itemThreshold.Dispose();
                                            itemThreshold = tranRegion;
                                            gainRegion.Dispose();

                                        }
                                    }
                                }
                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(itemThreshold, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_Gain_切割All", itemThreshold.Clone());
                                    }
                                }
                            }



                        
                            #endregion

                            #region 直接阈值跟随切割
                            foreach (ThresGroupParam param in item.thresGroupParams)
                            {
                                HObject cropImage;
                                if (!firstThres)
                                {
                                    HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), inspectRegion, out cropImage);
                                }
                                else
                                {
                                    cropImage = cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion);
                                }

                                if (param.UseLimit)
                                {
                                    HObject limitRegion;
                                    HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        isEqual.Dispose();
                                        HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
                                        if (isEqual.Length > 0 && isEqual != 1)
                                        {
                                            defectInfo.AddNodeDefect(item.Name + "_界限" + param.ImgType.ToString(), limitRegion.Clone());
                                        }
                                    }
                                    HObject tranRegion;
                                    HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
                                    itemThreshold.Dispose();
                                    itemThreshold = tranRegion;
                                    limitRegion.Dispose();
                                }
                                if (!firstThres)
                                {
                                    cropImage.Dispose();
                                }
                            }
                            #endregion
                        }


                        clipImage.Dispose();
                        partitionRegion.Dispose();
                        selectRegion.Dispose();

                        clipNum.Dispose();

                        #endregion
                    }
                    else
                    {
                        #region 不进行切割直接阈值
                        foreach (ThresGroupParam param in item.thresGroupParams)
                        {
                            HObject cropImage;
                            #region 单组卡控

                            if (!firstThres)
                            {
                                HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), inspectRegion, out cropImage);
                            }
                            else
                            {
                                cropImage = cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion);
                            }

                            if (param.UseLimit)
                            {
                                HObject limitRegion;
                                HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);

                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_界限_" + param.ImgType.ToString(), limitRegion.Clone());
                                    }
                                }

                                HObject tranRegion;
                                HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
                                itemThreshold.Dispose();
                                itemThreshold = tranRegion;

                                limitRegion.Dispose();
                            }

                            if (param.UseGain)
                            {
                                HObject gainRegion;
                                int min, max;
                                DynamicThd(cropImage, inspectRegion,item.UseGlobalAverageGray ,runMode, regionName, param, out gainRegion,out min,out max);
                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_Gain" + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
                                    }

                                }
                                HObject tranRegion;
                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                                itemThreshold.Dispose();
                                itemThreshold = tranRegion;
                                gainRegion.Dispose();
                            }
                            #endregion

                            if (!firstThres)
                            {
                                cropImage.Dispose();
                            }

                        }
                        #endregion
                    }

                    if (item.UseResultDeal)
                    {
                        if (item.UseBorderDefectFilter)
                        {
                            HObject tran1 = new HObject();
                            HObject tran2 = new HObject();
                            HObject tran3 = new HObject();
                       
                            HObject border = new HObject();
                            HTuple num = new HTuple();
                            HTuple areaOri = new HTuple();
                            HTuple areaDif = new HTuple();
                            double ration = 0;
                            tran1.Dispose();
                            HOperatorSet.ErosionCircle(inspectRegion, out tran1, item.BorderArea+0.5);
                            border.Dispose();
                            HOperatorSet.Difference(inspectRegion, tran1, out border);
                            if (runMode == RunMode.单颗模式)
                            {
                                defectInfo.AddNodeDefect(item.Name + "_边界区", border.Clone());
                            }
                            tran1.Dispose();
                            HOperatorSet.Connection(itemThreshold, out tran1);
                            num.Dispose();
                            HOperatorSet.CountObj(tran1, out num);
                            for (int i = 0; i < num; i++)
                            {
                                tran2.Dispose();
                                HOperatorSet.SelectObj(tran1, out tran2, i + 1);
                                tran3.Dispose();
                                HOperatorSet.Difference(tran2, border, out tran3);
                              
                                areaOri.Dispose();
                                HOperatorSet.RegionFeatures(tran2, "area", out areaOri);
                                areaDif.Dispose();
                                HOperatorSet.RegionFeatures(tran3, "area", out areaDif);
                                ration = areaDif.D / areaOri.D;
                                if (ration < item.PassArea)
                                {
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_区域比例过低剔除" + i + "比例:" + ration.ToString("f2"), tran2.Clone());
                                    }
                                    HObject tran4;
                                    HOperatorSet.Difference(itemThreshold, tran2, out tran4);
                                    itemThreshold.Dispose();
                                    itemThreshold = tran4;
                                }
                            }
                            tran1.Dispose();
                            tran2.Dispose();
                            tran3.Dispose();
                            border.Dispose();
                            num.Dispose();
                            areaOri.Dispose();
                            areaDif.Dispose();
                        }
                        ho_ThresholdRegion.Dispose();
                        ho_ThresholdRegion = itemThreshold;
                    }
                    else
                    {
                        ho_ThresholdRegion.Dispose();
                        ho_ThresholdRegion = itemThreshold;
                    }

                    if (runMode == RunMode.单颗模式)
                    {
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(ho_ThresholdRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            defectInfo.AddNodeDefect(item.Name + "_ThresRegion", ho_ThresholdRegion.Clone());
                        }
                    }

                    if (ThresholdParamsNum < thresholdParams.Count)
                    {
                        inspectRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out inspectRegion);
                        HObject trans1;
                        HOperatorSet.Union2(ho_ThresholdRegion, inspectRegion, out trans1);
                        inspectRegion.Dispose();
                        inspectRegion = trans1;
                    }
                    firstThres = false;
                }
                else
                {
                    break;
                }


            }

            inspectRegion.Dispose();
            emptyRegion.Dispose();
            isEqual.Dispose();
        }




        /// <summary>
        /// 根据传入的参数进行检测
        /// </summary>
        /// <param name="defectInfo"></param>
        /// <param name="commonDatas"></param>
        /// <param name="runMode"></param>
        /// <param name="ho_ThresholdRegion"></param>
        public void Thresholding(List<HObject> Imgs, HObject affineRegion, DefectInfo defectInfo, RunMode runMode, string regionName, List<ThresholdParam> thresholdParams, out HObject ho_ThresholdRegion)
        {
            HOperatorSet.GenEmptyObj(out ho_ThresholdRegion);

            HObject inspectRegion;
            HOperatorSet.GenEmptyObj(out inspectRegion);

            HObject tran;
            HOperatorSet.Union2(inspectRegion, affineRegion, out tran);//affineRegion在这里不可以释放
            inspectRegion.Dispose();
            inspectRegion = tran;

            HObject emptyRegion;
            HOperatorSet.GenEmptyRegion(out emptyRegion);

            HTuple isEqual = new HTuple();
            //是否是第一次卡控
            bool firstThres = true;
            int ThresholdParamsNum = 0;
            foreach (ThresholdParam item in thresholdParams)
            {
                ThresholdParamsNum++;
                HObject itemThreshold;
                HOperatorSet.GenEmptyObj(out itemThreshold);
                isEqual.Dispose();
                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
                if (isEqual != 1)
                {
                    if (item.UseClip)
                    {
                        #region 判断是否需要先切割成小区域来判定 
                        HObject clipImage;
                        HObject partitionRegion;
                        HObject selectRegion;
                        HObject RowRegion;
                        HObject ColRegion;

                        HOperatorSet.GenEmptyObj(out clipImage);
                        HOperatorSet.GenEmptyObj(out partitionRegion);
                        HOperatorSet.GenEmptyObj(out selectRegion);
                        HOperatorSet.GenEmptyObj(out RowRegion);
                        HOperatorSet.GenEmptyObj(out ColRegion);

                        HTuple clipNum = new HTuple();

                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
                        if (isEqual != 1)
                        {
                            #region 切割Gain
                            if (item.Classic)
                            {
                                #region 分宽
                                RowRegion.Dispose();
                                HOperatorSet.ClipRegionRel(inspectRegion, out RowRegion, 0, 0, item.ClassicSize, item.ClassicSize);
                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(RowRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_行区分区域", RowRegion.Clone());
                                    }
                                }
                                partitionRegion.Dispose();
                                HOperatorSet.PartitionRectangle(RowRegion, out partitionRegion, item.ClipWidth, item.ClipHeight);
                                clipNum.Dispose();
                                HOperatorSet.CountObj(partitionRegion, out clipNum);
                                #region 显示切割范围
                                //if (runMode == RunMode.单颗模式)
                                //{
                                //    isEqual.Dispose();
                                //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
                                //    if (isEqual.Length > 0 && isEqual != 1)
                                //    {
                                //        for (int i = 0; i < clipNum; i++)
                                //        {
                                //            HObject obj;
                                //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
                                //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
                                //            if (defectRegion != null)
                                //            {
                                //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
                                //            }
                                //            obj.Dispose();
                                //        }

                                //    }
                                //}
                                #endregion
                                for (int i = 0; i < clipNum; i++)
                                {
                                    selectRegion.Dispose();
                                    HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                    foreach (ThresGroupParam param in item.thresGroupParams)
                                    {
                                        if (param.UseGain)
                                        {
                                            clipImage.Dispose();
                                            HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], selectRegion, out clipImage);
                                            int min, max;
                                            HObject gainRegion;
                                            DynamicThd(clipImage, selectRegion,item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion, out min, out max);
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                isEqual.Dispose();
                                                HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                                                if (isEqual.Length > 0 && isEqual != 1)
                                                {
                                                    defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
                                                }
                                            }
                                            HObject tranRegion;
                                            HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                                            itemThreshold.Dispose();
                                            itemThreshold = tranRegion;
                                            gainRegion.Dispose();

                                        }
                                    }
                                }


                                #endregion

                                #region 分高
                                ColRegion.Dispose();
                                HOperatorSet.ClipRegionRel(inspectRegion, out ColRegion, item.ClassicSize, item.ClassicSize, 0, 0);
                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(ColRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_竖区分区域", ColRegion.Clone());
                                    }
                                }
                                partitionRegion.Dispose();
                                HOperatorSet.PartitionRectangle(ColRegion, out partitionRegion, item.ClipWidth, item.ClipHeight);
                                clipNum.Dispose();
                                HOperatorSet.CountObj(partitionRegion, out clipNum);
                                #region 显示切割范围
                                //if (runMode == RunMode.单颗模式)
                                //{
                                //    isEqual.Dispose();
                                //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
                                //    if (isEqual.Length > 0 && isEqual != 1)
                                //    {
                                //        for (int i = 0; i < clipNum; i++)
                                //        {
                                //            HObject obj;
                                //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
                                //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
                                //            if (defectRegion != null)
                                //            {
                                //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
                                //            }
                                //            obj.Dispose();
                                //        }

                                //    }
                                //}
                                #endregion
                                for (int i = 0; i < clipNum; i++)
                                {
                                    selectRegion.Dispose();
                                    HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                    foreach (ThresGroupParam param in item.thresGroupParams)
                                    {
                                        if (param.UseGain)
                                        {
                                            clipImage.Dispose();
                                            HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], selectRegion, out clipImage);
                                            HObject gainRegion;
                                            int min, max;
                                            DynamicThd(clipImage, selectRegion, item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion, out min, out max);
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                isEqual.Dispose();
                                                HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                                                if (isEqual.Length > 0 && isEqual != 1)
                                                {
                                                    defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
                                                }
                                            }
                                            HObject tranRegion;
                                            HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                                            itemThreshold.Dispose();
                                            itemThreshold = tranRegion;
                                            gainRegion.Dispose();

                                        }
                                    }
                                }

                                #endregion
                            }
                            else
                            {
                                partitionRegion.Dispose();
                                HOperatorSet.PartitionRectangle(inspectRegion, out partitionRegion, item.ClipWidth, item.ClipHeight);
                                clipNum.Dispose();
                                HOperatorSet.CountObj(partitionRegion, out clipNum);
                                #region 显示切割范围
                                //if (runMode == RunMode.单颗模式)
                                //{
                                //    isEqual.Dispose();
                                //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
                                //    if (isEqual.Length > 0 && isEqual != 1)
                                //    {
                                //        for (int i = 0; i < clipNum; i++)
                                //        {
                                //            HObject obj;
                                //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
                                //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
                                //            if (defectRegion != null)
                                //            {
                                //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
                                //            }
                                //            obj.Dispose();
                                //        }

                                //    }
                                //}
                                #endregion
                                for (int i = 0; i < clipNum; i++)
                                {
                                    selectRegion.Dispose();
                                    HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                    foreach (ThresGroupParam param in item.thresGroupParams)
                                    {
                                        if (param.UseGain)
                                        {
                                            clipImage.Dispose();
                                            HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], selectRegion, out clipImage);
                                            HObject gainRegion;
                                            int min, max;
                                            DynamicThd(clipImage, selectRegion, item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion, out min, out max);
                                            if (runMode == RunMode.单颗模式)
                                            {
                                                isEqual.Dispose();
                                                HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                                                if (isEqual.Length > 0 && isEqual != 1)
                                                {
                                                    defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
                                                }
                                            }
                                            HObject tranRegion;
                                            HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                                            itemThreshold.Dispose();
                                            itemThreshold = tranRegion;
                                            gainRegion.Dispose();

                                        }
                                    }
                                }
                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(itemThreshold, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_Gain_切割All", itemThreshold.Clone());
                                    }
                                }
                            }




                            #endregion

                            #region 直接阈值跟随切割
                            foreach (ThresGroupParam param in item.thresGroupParams)
                            {
                                HObject cropImage;
                                if (!firstThres)
                                {
                                    HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], inspectRegion, out cropImage);
                                }
                                else
                                {
                                    HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], affineRegion, out cropImage);
                                }

                                if (param.UseLimit)
                                {
                                    HObject limitRegion;
                                    HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        isEqual.Dispose();
                                        HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
                                        if (isEqual.Length > 0 && isEqual != 1)
                                        {
                                            defectInfo.AddNodeDefect(item.Name + "_界限" + param.ImgType.ToString(), limitRegion.Clone());
                                        }
                                    }
                                    HObject tranRegion;
                                    HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
                                    itemThreshold.Dispose();
                                    itemThreshold = tranRegion;
                                    limitRegion.Dispose();
                                }
                                if (!firstThres)
                                {
                                    cropImage.Dispose();
                                }
                            }
                            #endregion
                        }


                        clipImage.Dispose();
                        partitionRegion.Dispose();
                        selectRegion.Dispose();

                        clipNum.Dispose();

                        #endregion
                    }
                    else
                    {
                        #region 不进行切割直接阈值
                        foreach (ThresGroupParam param in item.thresGroupParams)
                        {
                            HObject cropImage;
                            #region 单组卡控

                            if (!firstThres)
                            {
                                HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], inspectRegion, out cropImage);
                            }
                            else
                            {
                                HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], affineRegion, out cropImage);
                            }

                            if (param.UseLimit)
                            {
                                HObject limitRegion;
                                HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);

                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_界限_" + param.ImgType.ToString(), limitRegion.Clone());
                                    }
                                }

                                HObject tranRegion;
                                HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
                                itemThreshold.Dispose();
                                itemThreshold = tranRegion;

                                limitRegion.Dispose();
                            }

                            if (param.UseGain)
                            {
                                HObject gainRegion;
                                int min, max;
                                DynamicThd(cropImage, inspectRegion, item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion, out min, out max);
                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_Gain" + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
                                    }

                                }
                                HObject tranRegion;
                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                                itemThreshold.Dispose();
                                itemThreshold = tranRegion;
                                gainRegion.Dispose();
                            }
                            #endregion

                            if (!firstThres)
                            {
                                cropImage.Dispose();
                            }

                        }
                        #endregion
                    }


                    if (item.UseResultDeal)
                    {
                        if (item.UseBorderDefectFilter)
                        {
                            HObject tran1 = new HObject();
                            HObject tran2 = new HObject();
                            HObject tran3 = new HObject();

                            HObject border = new HObject();
                            HTuple num = new HTuple();
                            HTuple areaOri = new HTuple();
                            HTuple areaDif = new HTuple();
                            double ration = 0;
                            tran1.Dispose();
                            HOperatorSet.ErosionCircle(inspectRegion, out tran1, item.BorderArea+0.5);
                            border.Dispose();
                            HOperatorSet.Difference(inspectRegion, tran1, out border);
                            if (runMode == RunMode.单颗模式)
                            {
                                defectInfo.AddNodeDefect(item.Name + "_边界区", border.Clone());
                            }
                            tran1.Dispose();
                            HOperatorSet.Connection(itemThreshold, out tran1);
                            num.Dispose();
                            HOperatorSet.CountObj(tran1, out num);
                            for (int i = 0; i < num; i++)
                            {
                                tran2.Dispose();
                                HOperatorSet.SelectObj(tran1, out tran2, i + 1);
                                tran3.Dispose();
                                HOperatorSet.Difference(tran2, border, out tran3);
                           
                                areaOri.Dispose();
                                HOperatorSet.RegionFeatures(tran2, "area", out areaOri);
                                areaDif.Dispose();
                                HOperatorSet.RegionFeatures(tran3, "area", out areaDif);
                                ration = areaDif.D / areaOri.D;
                                if (ration < item.PassArea)
                                {
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_区域比例过低剔除" + i + "比例:" + ration.ToString("f2"), tran2.Clone());
                                    }
                                    HObject tran4;
                                    HOperatorSet.Difference(itemThreshold, tran2, out tran4);
                                    itemThreshold.Dispose();
                                    itemThreshold = tran4;
                                }
                            }
                            tran1.Dispose();
                            tran2.Dispose();
                            tran3.Dispose();
                            border.Dispose();
                            num.Dispose();
                            areaOri.Dispose();
                            areaDif.Dispose();
                        }
                        ho_ThresholdRegion.Dispose();
                        ho_ThresholdRegion = itemThreshold;
                    }
                    else
                    {

                        ho_ThresholdRegion.Dispose();
                        ho_ThresholdRegion = itemThreshold;
                    }


                    if (runMode == RunMode.单颗模式)
                    {
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(ho_ThresholdRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            defectInfo.AddNodeDefect(item.Name + "_ThresRegion", ho_ThresholdRegion.Clone());
                        }
                    }

                    if (ThresholdParamsNum < thresholdParams.Count)
                    {
                        inspectRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out inspectRegion);
                        HObject trans1;
                        HOperatorSet.Union2(ho_ThresholdRegion, inspectRegion, out trans1);
                        inspectRegion.Dispose();
                        inspectRegion = trans1;
                    }
                    firstThres = false;
                }
                else
                {
                    break;
                }


            }

            inspectRegion.Dispose();
            emptyRegion.Dispose();
            isEqual.Dispose();
        }

        /// <summary>
        /// 进行二值化
        /// </summary>
        /// <param name="defectInfo"></param>
        /// <param name="commonDatas"></param>
        /// <param name="runMode"></param>
        /// <param name="ho_ThresholdRegion"></param>
        public void Thresholding(List<HObject> Imgs, RegionImg cryImgs, HObject affineRegion, DefectInfo defectInfo, RunMode runMode, string regionName, out HObject ho_ThresholdRegion)
        {
            HOperatorSet.GenEmptyObj(out ho_ThresholdRegion);

            HObject inspectRegion;
            HOperatorSet.GenEmptyObj(out inspectRegion);

            HObject tran;
            HOperatorSet.Union2(inspectRegion, affineRegion, out tran);//affineRegion在这里不可以释放
            inspectRegion.Dispose();
            inspectRegion = tran;

            HObject emptyRegion;
            HOperatorSet.GenEmptyRegion(out emptyRegion);

            HTuple isEqual = new HTuple();
            //是否是第一次卡控
            bool firstThres = true;
            int ThresholdParamsNum = 0;
            foreach (ThresholdParam item in thresholdParams)
            {
                ThresholdParamsNum++;
                HObject itemThreshold;
                HOperatorSet.GenEmptyObj(out itemThreshold);
                isEqual.Dispose();
                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
                if (isEqual != 1)
                {
                    if (item.UseClip)
                    {
                        #region 判断是否需要先切割成小区域来判定 
                        HObject clipImage;
                        HObject partitionRegion;
                        HObject selectRegion;

                        HOperatorSet.GenEmptyObj(out clipImage);
                        HOperatorSet.GenEmptyObj(out partitionRegion);
                        HOperatorSet.GenEmptyObj(out selectRegion);

                        HTuple clipNum = new HTuple();
                        HTuple Mean = new HTuple();
                        HTuple Devia = new HTuple();
                        HTuple ThreMin = new HTuple();
                        HTuple ThreMax = new HTuple();

                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
                        if (isEqual != 1)
                        {
                            #region 切割Gain
                            partitionRegion.Dispose();
                            HOperatorSet.PartitionRectangle(inspectRegion, out partitionRegion, item.ClipWidth, item.ClipHeight);
                            clipNum.Dispose();
                            HOperatorSet.CountObj(partitionRegion, out clipNum);
                            #region 显示切割范围
                            //if (runMode == RunMode.单颗模式)
                            //{
                            //    isEqual.Dispose();
                            //    HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
                            //    if (isEqual.Length > 0 && isEqual != 1)
                            //    {
                            //        for (int i = 0; i < clipNum; i++)
                            //        {
                            //            HObject obj;
                            //            HOperatorSet.SelectObj(partitionRegion, out obj, i + 1);
                            //            DefectRegion defectRegion = cryInspectMes.defectRegions.Find(s => { return s.Name.Equals(regionName); });
                            //            if (defectRegion != null)
                            //            {
                            //                defectRegion.defectRegionInfos.Add(new DefectRegionInfo(MethName + item.Name + "_Gain切割范围" + i, obj.Clone()));
                            //            }
                            //            obj.Dispose();
                            //        }

                            //    }
                            //}
                            #endregion
                            #region old
                            //for (int i = 0; i < clipNum; i++)
                            //{
                            //    selectRegion.Dispose();
                            //    HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                            //    foreach (ThresGroupParam param in item.thresGroupParams)
                            //    {
                            //        if (param.UseGain)
                            //        {
                            //            clipImage.Dispose();
                            //            HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), selectRegion, out clipImage);
                            //            HObject gainRegion;
                            //            DynamicThd(clipImage, selectRegion, runMode, regionName, param, out gainRegion);
                            //            if (runMode == RunMode.单颗模式)
                            //            {
                            //                isEqual.Dispose();
                            //                HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                            //                if (isEqual.Length > 0 && isEqual != 1)
                            //                {
                            //                    defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString(), gainRegion.Clone());
                            //                }
                            //            }
                            //            HObject tranRegion;
                            //            HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                            //            itemThreshold.Dispose();
                            //            itemThreshold = tranRegion;
                            //            gainRegion.Dispose();

                            //        }
                            //    }
                            //}
                            //if (runMode == RunMode.单颗模式)
                            //{
                            //    isEqual.Dispose();
                            //    HOperatorSet.TestEqualRegion(itemThreshold, emptyRegion, out isEqual);
                            //    if (isEqual.Length > 0 && isEqual != 1)
                            //    {
                            //        defectInfo.AddNodeDefect(item.Name + "_Gain_切割All", itemThreshold.Clone());
                            //    }
                            //}
                            #endregion
                            foreach (ThresGroupParam param in item.thresGroupParams)
                            {
                                if (param.UseGain)
                                {
                                    Mean.Dispose(); Devia.Dispose();
                                    HOperatorSet.Intensity(partitionRegion, Imgs[(int)param.ImgType], out Mean, out Devia);
                                    ThreMin.Dispose(); ThreMax.Dispose();
                                    CalThresValue(param, Mean, Devia, out ThreMin, out ThreMax);
                                    for (int i = 0; i < clipNum; i++)
                                    {
                                        selectRegion.Dispose();
                                        HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                        clipImage.Dispose();
                                        HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], selectRegion, out clipImage);
                                        HObject gainRegion;
                                        HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);
                                        if (runMode == RunMode.单颗模式)
                                        {
                                            isEqual.Dispose();
                                            HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                                            if (isEqual.Length > 0 && isEqual != 1)
                                            {
                                                defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString(), gainRegion.Clone());
                                            }
                                        }

                                        HObject tranRegion;
                                        HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                                        itemThreshold.Dispose();
                                        itemThreshold = tranRegion;
                                        gainRegion.Dispose();

                                    }
                                }
                            }
                            if (runMode == RunMode.单颗模式)
                            {
                                isEqual.Dispose();
                                HOperatorSet.TestEqualRegion(itemThreshold, emptyRegion, out isEqual);
                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    defectInfo.AddNodeDefect(item.Name + "_Gain_切割All", itemThreshold.Clone());
                                }
                            }

                            #endregion

                            #region 直接阈值跟随切割
                            foreach (ThresGroupParam param in item.thresGroupParams)
                            {
                                HObject cropImage;
                                if (!firstThres)
                                {
                                    HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), inspectRegion, out cropImage);
                                }
                                else
                                {
                                    cropImage = cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion);
                                }

                                if (param.UseLimit)
                                {
                                    HObject limitRegion;
                                    HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        isEqual.Dispose();
                                        HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
                                        if (isEqual.Length > 0 && isEqual != 1)
                                        {
                                            defectInfo.AddNodeDefect(item.Name + "_界限" + param.ImgType.ToString(), limitRegion.Clone());
                                        }
                                    }
                                    HObject tranRegion;
                                    HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
                                    itemThreshold.Dispose();
                                    itemThreshold = tranRegion;
                                    limitRegion.Dispose();
                                }
                                if (!firstThres)
                                {
                                    cropImage.Dispose();
                                }
                            }
                            #endregion
                        }


                        clipImage.Dispose();
                        partitionRegion.Dispose();
                        selectRegion.Dispose();

                        clipNum.Dispose();
                        Mean.Dispose();
                        Devia.Dispose();
                        ThreMax.Dispose();
                        ThreMin.Dispose();
                        #endregion
                    }
                    else
                    {
                        #region 不进行切割直接阈值
                        foreach (ThresGroupParam param in item.thresGroupParams)
                        {
                            HObject cropImage;
                            #region 单组卡控

                            if (!firstThres)
                            {
                                HOperatorSet.ReduceDomain(cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion), inspectRegion, out cropImage);
                            }
                            else
                            {
                                cropImage = cryImgs.GetChannelRegion(Imgs, param.ImgType, affineRegion);
                            }

                            if (param.UseLimit)
                            {
                                HObject limitRegion;
                                HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);

                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_界限_" + param.ImgType.ToString(), limitRegion.Clone());
                                    }
                                }

                                HObject tranRegion;
                                HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
                                itemThreshold.Dispose();
                                itemThreshold = tranRegion;

                                limitRegion.Dispose();
                            }

                            if (param.UseGain)
                            {
                                HObject gainRegion;
                                int min, max;
                                DynamicThd(cropImage, inspectRegion,item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion,out min,out max);
                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_Gain" + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
                                    }

                                }
                                HObject tranRegion;
                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                                itemThreshold.Dispose();
                                itemThreshold = tranRegion;
                                gainRegion.Dispose();
                            }
                            #endregion

                            if (!firstThres)
                            {
                                cropImage.Dispose();
                            }

                        }
                        #endregion
                    }


                    if (item.UseResultDeal)
                    {
                        if (item.UseBorderDefectFilter)
                        {
                            HObject tran1 = new HObject();
                            HObject tran2 = new HObject();
                            HObject tran3 = new HObject();

                            HObject border = new HObject();
                            HTuple num = new HTuple();
                            HTuple areaOri = new HTuple();
                            HTuple areaDif = new HTuple();
                            double ration = 0;
                            tran1.Dispose();
                            HOperatorSet.ErosionCircle(inspectRegion, out tran1, item.BorderArea+0.5);
                            border.Dispose();
                            HOperatorSet.Difference(inspectRegion, tran1, out border);
                            if (runMode == RunMode.单颗模式)
                            {
                                defectInfo.AddNodeDefect(item.Name + "_边界区", border.Clone());
                            }
                            tran1.Dispose();
                            HOperatorSet.Connection(itemThreshold, out tran1);
                            num.Dispose();
                            HOperatorSet.CountObj(tran1, out num);
                            for (int i = 0; i < num; i++)
                            {
                                tran2.Dispose();
                                HOperatorSet.SelectObj(tran1, out tran2, i + 1);
                                tran3.Dispose();
                                HOperatorSet.Difference(tran2, border, out tran3);
                                areaOri.Dispose();
                                HOperatorSet.RegionFeatures(tran2, "area", out areaOri);
                                areaDif.Dispose();
                                HOperatorSet.RegionFeatures(tran3, "area", out areaDif);
                                ration = areaDif.D / areaOri.D;
                                if (ration < item.PassArea)
                                {
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_区域比例过低剔除" + i + "比例:" + ration.ToString("f2"), tran2.Clone());
                                    }
                                    HObject tran4;
                                    HOperatorSet.Difference(itemThreshold, tran2, out tran4);
                                    itemThreshold.Dispose();
                                    itemThreshold = tran4;
                                }
                            }
                            tran1.Dispose();
                            tran2.Dispose();
                            tran3.Dispose();
                            border.Dispose();
                            num.Dispose();
                            areaOri.Dispose();
                            areaDif.Dispose();
                        }
                        ho_ThresholdRegion.Dispose();
                        ho_ThresholdRegion = itemThreshold;
                    }
                    else
                    {

                        ho_ThresholdRegion.Dispose();
                        ho_ThresholdRegion = itemThreshold;
                    }


                    if (runMode == RunMode.单颗模式)
                    {
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            defectInfo.AddNodeDefect(item.Name + "_ThresRegion", ho_ThresholdRegion.Clone());
                        }
                    }

                    if (ThresholdParamsNum < thresholdParams.Count)
                    {
                        inspectRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out inspectRegion);
                        HObject trans1;
                        HOperatorSet.Union2(ho_ThresholdRegion, inspectRegion, out trans1);
                        inspectRegion.Dispose();
                        inspectRegion = trans1;
                    }
                    firstThres = false;
                }
                else
                {
                    break;
                }


            }

            inspectRegion.Dispose();
            emptyRegion.Dispose();
            isEqual.Dispose();
        }

        /// <summary>
        /// 用于规定区域进行的瑕疵卡控
        /// </summary>
        /// <param name="Imgs"></param>
        /// <param name="affineRegion"></param>
        /// <param name="defectInfo"></param>
        /// <param name="runMode"></param>
        /// <param name="regionName"></param>
        /// <param name="ho_ThresholdRegion">检测瑕疵</param>
        public void Thresholding(List<HObject> Imgs, HObject affineRegion, DefectInfo defectInfo, RunMode runMode, string regionName, out HObject ho_ThresholdRegion)
        {
            HOperatorSet.GenEmptyObj(out ho_ThresholdRegion);

            HObject inspectRegion;
            HOperatorSet.GenEmptyObj(out inspectRegion);

            HObject tran;
            HOperatorSet.Union2(inspectRegion, affineRegion, out tran);//affineRegion在这里不可以释放
            inspectRegion.Dispose();
            inspectRegion = tran;

            HObject emptyRegion;
            HOperatorSet.GenEmptyRegion(out emptyRegion);

            HTuple isEqual = new HTuple();
            //是否是第一次卡控
            bool firstThres = true;
            int ThresholdParamsNum = 0;
            foreach (ThresholdParam item in thresholdParams)
            {
                ThresholdParamsNum++;
                HObject itemThreshold;
                HOperatorSet.GenEmptyObj(out itemThreshold);
                isEqual.Dispose();
                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
                if (isEqual.Length > 0 && isEqual != 1)
                {
                    if (item.UseClip)
                    {
                        #region 判断是否需要先切割成小区域来判定 
                        HObject clipImage;
                        HObject partitionRegion;
                        HObject selectRegion;
                        HObject tranRegion1;

                        HOperatorSet.GenEmptyObj(out clipImage);
                        HOperatorSet.GenEmptyObj(out partitionRegion);
                        HOperatorSet.GenEmptyObj(out selectRegion);
                        HOperatorSet.GenEmptyObj(out tranRegion1);

                        HTuple clipNum = new HTuple();
                        HTuple Mean = new HTuple();
                        HTuple Devia = new HTuple();
                        HTuple ThreMin = new HTuple();
                        HTuple ThreMax = new HTuple();

                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            #region 切割Gain
                            tranRegion1.Dispose();
                            HOperatorSet.PartitionRectangle(inspectRegion, out tranRegion1, item.ClipWidth, item.ClipHeight);
                            partitionRegion.Dispose();
                            HOperatorSet.SelectShape(tranRegion1, out partitionRegion, "area", "and", 2, 9999999999999);
                            clipNum.Dispose();
                            HOperatorSet.CountObj(partitionRegion, out clipNum);
                            #region 显示切割范围
                            if (runMode == RunMode.单颗模式)
                            {
                                isEqual.Dispose();
                                HOperatorSet.TestEqualRegion(partitionRegion, emptyRegion, out isEqual);
                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    HObject obj;
                                    HOperatorSet.ErosionCircle(partitionRegion, out obj, 1.5);
                                    defectInfo.subDefectInfos.Add(new DefectInfo(MethName + item.Name + "_Gain切割范围", obj.Clone()));
                                    obj.Dispose();
                                }
                            }
                            #endregion

                            foreach (ThresGroupParam param in item.thresGroupParams)
                            {
                                if (param.UseGain)
                                {
                                    Mean.Dispose(); Devia.Dispose();
                                    HOperatorSet.Intensity(partitionRegion, Imgs[(int)param.ImgType], out Mean, out Devia);
                                    ThreMin.Dispose(); ThreMax.Dispose();
                                    CalThresValue(param, Mean, Devia, out ThreMin, out ThreMax);
                                    for (int i = 0; i < clipNum; i++)
                                    {
                                        selectRegion.Dispose();
                                        HOperatorSet.SelectObj(partitionRegion, out selectRegion, i + 1);
                                        clipImage.Dispose();
                                        HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], selectRegion, out clipImage);
                                        HObject gainRegion;
                                        HOperatorSet.Threshold(clipImage, out gainRegion, ThreMin[i], ThreMax[i]);
                                        if (runMode == RunMode.单颗模式)
                                        {
                                            isEqual.Dispose();
                                            HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                                            if (isEqual.Length > 0 && isEqual != 1)
                                            {
                                                defectInfo.AddNodeDefect(item.Name + "_Gain_切割" + i + param.ImgType.ToString(), gainRegion.Clone());
                                            }
                                        }

                                        HObject tranRegion;
                                        HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                                        itemThreshold.Dispose();
                                        itemThreshold = tranRegion;
                                        gainRegion.Dispose();

                                    }
                                }
                            }
                            if (runMode == RunMode.单颗模式)
                            {
                                isEqual.Dispose();
                                HOperatorSet.TestEqualRegion(itemThreshold, emptyRegion, out isEqual);
                                if (isEqual.Length > 0 && isEqual != 1)
                                {
                                    defectInfo.AddNodeDefect(item.Name + "_Gain_切割All", itemThreshold.Clone());
                                }
                            }

                            #endregion

                            #region 直接阈值跟随切割
                            foreach (ThresGroupParam param in item.thresGroupParams)
                            {
                                HObject cropImage;
                                if (!firstThres)
                                {
                                    HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], inspectRegion, out cropImage);
                                }
                                else
                                {
                                    HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], affineRegion, out cropImage);
                                }

                                if (param.UseLimit)
                                {
                                    HObject limitRegion;
                                    HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        isEqual.Dispose();
                                        HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
                                        if (isEqual.Length > 0 && isEqual != 1)
                                        {
                                            defectInfo.AddNodeDefect(item.Name + "_界限" + param.ImgType.ToString(), limitRegion.Clone());
                                        }
                                    }
                                    HObject tranRegion;
                                    HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
                                    itemThreshold.Dispose();
                                    itemThreshold = tranRegion;
                                    limitRegion.Dispose();
                                }
                                cropImage.Dispose();
                            }
                            #endregion
                        }


                        clipImage.Dispose();
                        partitionRegion.Dispose();
                        selectRegion.Dispose();
                        tranRegion1.Dispose();

                        clipNum.Dispose();
                        Mean.Dispose();
                        Devia.Dispose();
                        ThreMax.Dispose();
                        ThreMin.Dispose();
                        #endregion
                    }
                    else
                    {
                        #region 不进行切割直接阈值
                        foreach (ThresGroupParam param in item.thresGroupParams)
                        {
                            HObject cropImage;
                            #region 单组卡控

                            if (!firstThres)
                            {
                                HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], inspectRegion, out cropImage);
                            }
                            else
                            {
                                HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], affineRegion, out cropImage);
                            }

                            if (param.UseLimit)
                            {
                                HObject limitRegion;
                                HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);

                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_界限_" + param.ImgType.ToString(), limitRegion.Clone());
                                    }
                                }

                                HObject tranRegion;
                                HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
                                itemThreshold.Dispose();
                                itemThreshold = tranRegion;

                                limitRegion.Dispose();
                            }

                            if (param.UseGain)
                            {
                                HObject gainRegion;
                                int min, max;
                                DynamicThd(cropImage, inspectRegion, item.UseGlobalAverageGray, runMode, regionName, param, out gainRegion,out min,out max);
                                if (runMode == RunMode.单颗模式)
                                {
                                    isEqual.Dispose();
                                    HOperatorSet.TestEqualRegion(gainRegion, emptyRegion, out isEqual);
                                    if (isEqual.Length > 0 && isEqual != 1)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_Gain" + param.ImgType.ToString() + "GrayValue" + min + "-" + max, gainRegion.Clone());
                                    }
                                }
                                HObject tranRegion;
                                HOperatorSet.Union2(itemThreshold, gainRegion, out tranRegion);
                                itemThreshold.Dispose();
                                itemThreshold = tranRegion;
                                gainRegion.Dispose();
                            }
                            #endregion
                            cropImage.Dispose();
                        }
                        #endregion
                    }


                    if (item.UseResultDeal)
                    {
                        if (item.UseBorderDefectFilter)
                        {
                            HObject tran1 = new HObject();
                            HObject tran2 = new HObject();
                            HObject tran3 = new HObject();

                            HObject border = new HObject();
                            HTuple num = new HTuple();
                            HTuple areaOri = new HTuple();
                            HTuple areaDif = new HTuple();
                            double ration = 0;
                            tran1.Dispose();
                            HOperatorSet.ErosionCircle(inspectRegion, out tran1, item.BorderArea + 0.5);

                            border.Dispose();
                            HOperatorSet.Difference(inspectRegion, tran1, out border);
                            if (runMode == RunMode.单颗模式)
                            {
                                defectInfo.AddNodeDefect(item.Name + "_边界区", border.Clone());
                            }
                            tran1.Dispose();
                            HOperatorSet.Connection(itemThreshold, out tran1);
                            num.Dispose();
                            HOperatorSet.CountObj(tran1, out num);
                            for (int i = 0; i < num; i++)
                            {
                                tran2.Dispose();
                                HOperatorSet.SelectObj(tran1, out tran2, i + 1);
                                tran3.Dispose();
                                HOperatorSet.Difference(tran2, border, out tran3);
                                areaOri.Dispose();
                                HOperatorSet.RegionFeatures(tran2, "area", out areaOri);
                                areaDif.Dispose();
                                HOperatorSet.RegionFeatures(tran3, "area", out areaDif);
                                ration = (areaDif.D / areaOri.D) * 100;
                                if (ration < item.PassArea)
                                {
                                    if (runMode == RunMode.单颗模式)
                                    {
                                        defectInfo.AddNodeDefect(item.Name + "_区域比例过低剔除" + i + "比例:" + ration.ToString("f2"), tran2.Clone());
                                    }
                                    HObject tran4;
                                    HOperatorSet.Difference(itemThreshold, tran2, out tran4);
                                    itemThreshold.Dispose();
                                    itemThreshold = tran4;
                                }
                            }
                            tran1.Dispose();
                            tran2.Dispose();
                            tran3.Dispose();
                            border.Dispose();
                            num.Dispose();
                            areaOri.Dispose();
                            areaDif.Dispose();
                        }
                        ho_ThresholdRegion.Dispose();
                        ho_ThresholdRegion = itemThreshold;
                    }
                    else
                    {

                        ho_ThresholdRegion.Dispose();
                        ho_ThresholdRegion = itemThreshold;
                    }


                    if (runMode == RunMode.单颗模式)
                    {
                        isEqual.Dispose();
                        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
                        if (isEqual.Length > 0 && isEqual != 1)
                        {
                            defectInfo.AddNodeDefect(item.Name + "_ThresRegion", ho_ThresholdRegion.Clone());
                        }
                    }

                    if (ThresholdParamsNum < thresholdParams.Count)
                    {
                        inspectRegion.Dispose();
                        HOperatorSet.GenEmptyObj(out inspectRegion);
                        HObject trans1;
                        HOperatorSet.Union2(ho_ThresholdRegion, inspectRegion, out trans1);
                        inspectRegion.Dispose();
                        inspectRegion = trans1;
                    }
                    firstThres = false;
                }
            }

            inspectRegion.Dispose();
            emptyRegion.Dispose();
            isEqual.Dispose();
        } 
        #region 划裂后切割道检测方法
        //public void Point_Thresholding(List<HObject> Imgs, HObject affineRegion, DefectInfo defectInfo, RunMode runMode, string regionName, out HObject ho_ThresholdRegion,bool PointGray, AfterTheSplitCutPathInspectParam inspectParam)
        //{
        //    HTuple row = new HTuple(0), col = new HTuple(0), area = new HTuple(0),grayval = new HTuple(0);
        //    HOperatorSet.AreaCenter(affineRegion,out area,out row,out col);


        //    HOperatorSet.GenEmptyObj(out ho_ThresholdRegion);
        //    HObject inspectRegion;
        //    HOperatorSet.GenEmptyObj(out inspectRegion);
        //    HObject cross;
        //    HOperatorSet.GenEmptyObj(out cross);
        //    HObject tran;
        //    HOperatorSet.Union2(inspectRegion, affineRegion, out tran);//affineRegion在这里不可以释放
        //    inspectRegion.Dispose();
        //    inspectRegion = tran;

        //    HObject emptyRegion;
        //    HOperatorSet.GenEmptyRegion(out emptyRegion);

        //    HTuple isEqual = new HTuple();
        //    //是否是第一次卡控
        //    bool firstThres = true;
        //    int ThresholdParamsNum = 0;
        //    foreach (ThresholdParam item in thresholdParams)
        //    {
        //        ThresholdParamsNum++;
        //        HObject itemThreshold;
        //        HOperatorSet.GenEmptyObj(out itemThreshold);
        //        isEqual.Dispose();
        //        HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //        if (isEqual.Length > 0 && isEqual != 1)
        //        {
                   
        //            #region 不进行切割直接阈值
        //            foreach (ThresGroupParam param in item.thresGroupParams)
        //            {
        //                HObject cropImage;
        //                #region 单组卡控

        //                if (!firstThres)
        //                {
        //                    HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], inspectRegion, out cropImage);
        //                }
        //                else
        //                {
        //                    HOperatorSet.ReduceDomain(Imgs[(int)param.ImgType], affineRegion, out cropImage);
        //                }
                        
        //                if (param.UseLimit)
        //                {
        //                    grayval.Dispose();
        //                    HOperatorSet.GetGrayval(Imgs[(int)param.ImgType], row+ inspectParam.Row, col+ inspectParam.Col, out grayval);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        cross.Dispose();
        //                        HOperatorSet.GenCrossContourXld(out cross, row + inspectParam.Row, col + inspectParam.Col,10,0);
        //                        defectInfo.AddNodeDefect(item.Name + "参考点灰度值" + param.ImgType.ToString(), cross.Clone());
        //                    }

        //                    HObject limitRegion;
        //                    HOperatorSet.GenEmptyObj( out limitRegion);
        //                    if (PointGray)
        //                    {
        //                        if(param.Polarity == PolarityType.亮)
        //                        {
        //                            HOperatorSet.Threshold(cropImage, out limitRegion, grayval+ grayval* param.GainRatio, 255);
        //                        }
        //                        else
        //                        {
        //                            HOperatorSet.Threshold(cropImage, out limitRegion, 0, grayval+grayval * param.GainRatio);
        //                        }
        //                    }
        //                    else
        //                    {
                               
        //                        HOperatorSet.Threshold(cropImage, out limitRegion, param.Min, param.Max);
        //                    }

                            

        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        isEqual.Dispose();
        //                        HOperatorSet.TestEqualRegion(limitRegion, emptyRegion, out isEqual);
        //                        if (isEqual.Length > 0 && isEqual != 1)
        //                        {
        //                            defectInfo.AddNodeDefect(item.Name + "_界限_" + param.ImgType.ToString(), limitRegion.Clone());
        //                        }
        //                    }
        //                    HObject tranRegion;
        //                    HOperatorSet.Union2(itemThreshold, limitRegion, out tranRegion);
        //                    itemThreshold.Dispose();
        //                    itemThreshold = tranRegion;

        //                    limitRegion.Dispose();
        //                }
        //                #endregion
        //                 cropImage.Dispose();
        //            }
        //            if (item.UseResultDeal)
        //            {
        //                if (item.UseBorderDefectFilter)
        //                {
        //                    HObject tran1 = new HObject();
        //                    HObject tran2 = new HObject();
        //                    HObject tran3 = new HObject();

        //                    HObject border = new HObject();
        //                    HTuple num = new HTuple();
        //                    HTuple areaOri = new HTuple();
        //                    HTuple areaDif = new HTuple();
        //                    double ration = 0;
        //                    tran1.Dispose();
        //                    HOperatorSet.ErosionCircle(inspectRegion, out tran1, item.BorderArea + 0.5);
        //                    border.Dispose();
        //                    HOperatorSet.Difference(inspectRegion, tran1, out border);
        //                    if (runMode == RunMode.单颗模式)
        //                    {
        //                        defectInfo.AddNodeDefect(item.Name + "_边界区", border.Clone());
        //                    }
        //                    tran1.Dispose();
        //                    HOperatorSet.Connection(itemThreshold, out tran1);
        //                    num.Dispose();
        //                    HOperatorSet.CountObj(tran1, out num);
        //                    for (int i = 0; i < num; i++)
        //                    {
        //                        tran2.Dispose();
        //                        HOperatorSet.SelectObj(tran1, out tran2, i + 1);
        //                        tran3.Dispose();
        //                        HOperatorSet.Difference(tran2, border, out tran3);
        //                        areaOri.Dispose();
        //                        HOperatorSet.RegionFeatures(tran2, "area", out areaOri);
        //                        areaDif.Dispose();
        //                        HOperatorSet.RegionFeatures(tran3, "area", out areaDif);
        //                        ration = areaDif.D / areaOri.D;
        //                        if (ration < item.PassArea)
        //                        {
        //                            if (runMode == RunMode.单颗模式)
        //                            {
        //                                defectInfo.AddNodeDefect(item.Name + "_区域比例过低剔除" + i + "比例:" + ration.ToString("f2"), tran2.Clone());
        //                            }
        //                            HObject tran4;
        //                            HOperatorSet.Difference(itemThreshold, tran2, out tran4);
        //                            itemThreshold.Dispose();
        //                            itemThreshold = tran4;
        //                        }
        //                    }
        //                    tran1.Dispose();
        //                    tran2.Dispose();
        //                    tran3.Dispose();
        //                    border.Dispose();
        //                    num.Dispose();
        //                    areaOri.Dispose();
        //                    areaDif.Dispose();
        //                }
        //                ho_ThresholdRegion.Dispose();
        //                ho_ThresholdRegion = itemThreshold;
        //            }
        //            else
        //            {

        //                ho_ThresholdRegion.Dispose();
        //                ho_ThresholdRegion = itemThreshold;
        //            }
        //            #endregion
        //            if (runMode == RunMode.单颗模式)
        //            {
        //                isEqual.Dispose();
        //                HOperatorSet.TestEqualRegion(inspectRegion, emptyRegion, out isEqual);
        //                if (isEqual.Length > 0 && isEqual != 1)
        //                {
        //                    defectInfo.AddNodeDefect(item.Name + "_ThresRegion", ho_ThresholdRegion.Clone());
        //                }
        //            }

        //            if (ThresholdParamsNum < thresholdParams.Count)
        //            {
        //                inspectRegion.Dispose();
        //                HOperatorSet.GenEmptyObj(out inspectRegion);
        //                HObject trans1;
        //                HOperatorSet.Union2(ho_ThresholdRegion, inspectRegion, out trans1);
        //                inspectRegion.Dispose();
        //                inspectRegion = trans1;
        //            }
        //            firstThres = false;
        //        }
        //    }
        //    row.Dispose();
        //    col.Dispose();
        //    area.Dispose();
        //    grayval.Dispose();
        //    inspectRegion.Dispose();
        //    emptyRegion.Dispose();
        //    isEqual.Dispose();
        //    cross.Dispose();
        //}
        #endregion
        /// <summary>
        /// 计算gain值 min、max
        /// </summary>
        /// <param name="ho_Image"></param>
        /// <param name="ho_RegionAffineTrans"></param>
        /// <param name="hv_Min"></param>
        /// <param name="hv_Max"></param>
        /// <returns></returns>
        protected void DynamicThd(HObject cryImg,HObject affineRegion,bool useGlobalAverage, RunMode runMode, string regionName, ThresGroupParam groupParam, out HObject ThresRegion,out int min,out int max)
        {
            HOperatorSet.GenEmptyObj(out ThresRegion);

            min = 0; max = 255;
            CalThresValue(cryImg, affineRegion, groupParam, useGlobalAverage, out min, out max);
            ThresRegion.Dispose();
            HOperatorSet.Threshold(cryImg, out ThresRegion, min, max);
        }

        protected void CalThresValue(HObject ho_Image, HObject ho_RegionAffineTrans, ThresGroupParam groupParam, bool useGlobalAverage, out int Min, out int Max)
        {

            Min = 0;
            Max = 255;

            HTuple hv_Mean;
            HTuple hv_Deviation;
            if (useGlobalAverage)
            {
                hv_Mean = new HTuple(groupParam.globalAverageGray);
                hv_Deviation = new HTuple();
            }
            else
            {
                HOperatorSet.Intensity(ho_RegionAffineTrans, ho_Image, out hv_Mean, out hv_Deviation);
            }

            int mean = (int)(hv_Mean.D + (groupParam.GainRatio * hv_Mean.D));
            mean += groupParam.GainValue;
            if (groupParam.Polarity == PolarityType.亮)
            {
                if (mean>255)
                {
                    mean = 255;
                }
                else if (mean<0)
                {
                    mean = 0;
                }
              
                Min = mean;
            }
            else if (groupParam.Polarity == PolarityType.暗)
            {
                if (mean < 0)
                {
                    mean = 0;
                }
                else if (mean>255)
                {
                    mean = 255;
                }
                Max = mean;
            }
            hv_Mean.Dispose();
            hv_Deviation.Dispose();
        }
        protected void CalThresValue(ThresGroupParam groupParam, HTuple Mean,HTuple Devia, out HTuple Min, out HTuple Max)
        {
            Min = new HTuple();
            Max = new HTuple();
            for (int i = 0; i < Mean.Length; i++)
            {
                int mean = (int)(Mean[i].D + (groupParam.GainRatio * Mean[i].D));
                mean += groupParam.GainValue;
                if (groupParam.Polarity == PolarityType.亮)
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
                else if (groupParam.Polarity == PolarityType.暗)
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
       
            if (groupParam.Polarity == PolarityType.亮)
            {
                CalAveragerThresValue(groupParam,ref Min);
            }
            else if(groupParam.Polarity == PolarityType.暗)
            {
                CalAveragerThresValue(groupParam, ref Max);
            }
            #endregion 
        }
   

        protected void CalAveragerThresValue(ThresGroupParam groupParam, ref HTuple AverageValue)
        {
            #region 根据安全值对出现异常瑕疵的剔除
            HTuple Media=new HTuple();
            HTuple constTupleHigh=new HTuple(), constTupleLow=new HTuple();
            HTuple high=new HTuple(),low=new HTuple();
            HTuple lowTuple=new HTuple(), highTuple=new HTuple();

            Media.Dispose();
            HOperatorSet.TupleMedian(AverageValue, out Media);
            constTupleHigh.Dispose();
            HOperatorSet.TupleGenConst(AverageValue.Length, Media + groupParam.AverageValue, out constTupleHigh);
            constTupleLow.Dispose();
            HOperatorSet.TupleGenConst(AverageValue.Length, Media - groupParam.AverageValue, out constTupleLow);

            high.Dispose();
            HOperatorSet.TupleGreaterElem(AverageValue, constTupleHigh, out high);
            low.Dispose();
            HOperatorSet.TupleLessElem(AverageValue, constTupleLow, out low);

            lowTuple.Dispose();
            HOperatorSet.TupleFind(low, 1, out lowTuple);
            highTuple.Dispose();
            HOperatorSet.TupleFind(high, 1, out highTuple);

            if (lowTuple.Length>0&&lowTuple!=-1)
            {
                HTuple tran;
                HOperatorSet.TupleReplace(AverageValue, lowTuple, Media - groupParam.AverageValue, out tran);
                AverageValue.Dispose();
                AverageValue = tran;
            }
            if (highTuple.Length > 0 && highTuple != -1)
            {
                HTuple tran1;
                HOperatorSet.TupleReplace(AverageValue, highTuple, Media + groupParam.AverageValue, out tran1);
                AverageValue.Dispose();
                AverageValue = tran1;
            }

            Media.Dispose();
            constTupleHigh.Dispose();
            constTupleLow.Dispose();
            high.Dispose();
            low.Dispose();
            lowTuple.Dispose();
            highTuple.Dispose() ;

            #endregion
        }


        public void GlobalAverageGrayCal(HObject region, List<CryInspectMes> cryInspectMes, List<ThresholdParam> param, RunMode runMode, string regionName,int ItemIndex)
        {

            HObject AllCryImage;
            HOperatorSet.GenEmptyObj(out AllCryImage);
        
        
            HTuple hv_Mean=new HTuple(), hv_Deviation = new HTuple();
            foreach (ThresholdParam item in param)
            {
                item.ResetGlobalAverageValue();
                foreach (ThresGroupParam groups in item.thresGroupParams)
                {
                    foreach (CryInspectMes mes in cryInspectMes)
                    {
                        HObject tran;
                        HOperatorSet.ConcatObj(AllCryImage, mes.CryImages[ItemIndex].CryImages[(int)groups.ImgType], out tran);
                        AllCryImage.Dispose();
                        AllCryImage = tran;
                     }


                    hv_Mean.Dispose(); hv_Deviation.Dispose();
                    HOperatorSet.Intensity(region, AllCryImage, out hv_Mean, out hv_Deviation);
                    groups.globalAverageGray = (int)hv_Mean.TupleMedian().D;
                }
            }

   
            hv_Mean.Dispose();
            hv_Deviation.Dispose();
            AllCryImage.Dispose();
        }

    }

    public class ThresholdParam
    {
        public ThresholdParam()
        {

        }

        public ThresholdParam(string name)
        {
            Name = name;
        }

        public string Name;

        public BindingList<ThresGroupParam> thresGroupParams = new BindingList<ThresGroupParam>();

        public bool UseClip { get; set; } = false;
        public int ClipWidth { get; set; } = 100;
        public int ClipHeight { get; set; } = 100;

        public bool Classic;
        public int ClassicSize;

        /// <summary>
        /// 进行结果处理
        /// </summary>
        public bool UseResultDeal=false;


        public bool EnableRegionDeal = false;

        public bool UseBorderDefectFilter { get; set; } = false;

        public int BorderArea { get; set; } = 2;
        public int PassArea { get; set; } = 70;

        public bool UseGlobalAverageGray { get; set; }


        public void ResetGlobalAverageValue()
        {
            foreach (ThresGroupParam item in thresGroupParams)
            {
                item.globalAverageGray = -1;
            }
        }
    }
    public class ThresGroupParam
    {
        public bool UseLimit { get; set; }
        public int Min { get; set; } = 0;
        public int Max { get; set; } = 255;
        public bool UseGain { get; set; }
        public double GainRatio { get; set; } = 0;
        public int GainValue { get; set; } = 0;
        public int AverageValue { get; set; } = 10;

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


        /// <summary>
        /// 全局的灰度均值
        /// </summary>
        [XmlIgnore]
        public int globalAverageGray = -1;
    }
    
}
