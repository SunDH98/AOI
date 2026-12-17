using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using HalconDotNet;
using InspectionSystem.MatchMeths;

namespace InspectionSystem.InspectMeths
{
    public class Meth_ChipOffset : ICOTInspectMeth,IUnionAnalyzeJudge
    {
        #region 构造
        public Meth_ChipOffset(string regionDir, string methName)
        {
            try
            {
                InspectParamFilePath = regionDir + "\\" + InspectMethType.晶粒偏移检测 + "_" + methName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = regionDir + "\\" + InspectMethType.晶粒偏移检测 + "_" + methName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = regionDir + "\\" + InspectMethType.晶粒偏移检测 + "_" + methName + "\\" + "BaseParam.xml";
             
                if (InitParam())
                {
                    baseParam.MethType = InspectMethType.晶粒偏移检测;
                    baseParam.MethName = methName;
                    initStatus = InitStatus.初始化完成;
                }
                else
                {
                    baseParam.MethType = InspectMethType.晶粒偏移检测;
                    baseParam.MethName = methName;
                }
            }
            catch (Exception ex)
            {
                initStatus = InitStatus.检测方法初始化异常;

                Log.Error("方法:" + InspectMethType.晶粒偏移检测.ToString() + "_" + methName + "初始化失败");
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
        public ChipOffsetBaseParam baseParam = new ChipOffsetBaseParam();
        /// <summary>
        /// 检测参数
        /// </summary>
        public ChipOffsetInspectParam inspectParam = new ChipOffsetInspectParam();
        /// <summary>
        /// 判断参数
        /// </summary>
        public ChipOffsetJudgeParam judgeParam = new ChipOffsetJudgeParam();


        /// <summary>
        /// 初始化状态
        /// </summary>
        public InitStatus initStatus;
        #endregion

        #region 接口方法
        public void SetInspectParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_ChipOffset)
            {
                Meth_ChipOffset Meth = meth as Meth_ChipOffset;
                inspectParam = Meth.inspectParam;
        
            }
        }
        public void SetJudgeParam(ICOTInspectMeth meth)
        {
            if (meth is Meth_ChipOffset)
            {
                Meth_ChipOffset Meth = meth as Meth_ChipOffset;
                judgeParam = Meth.judgeParam;
            }
        }

        public bool UpdateInspectMethPath(string newRegionPath)
        {
            try
            {
                InspectParamFilePath = newRegionPath + "\\" + InspectMethType.晶粒偏移检测 + "_" + baseParam.MethName + "\\" + "InspectParam.xml";
                JudgeParamFilePath = newRegionPath + "\\" + InspectMethType.晶粒偏移检测 + "_" + baseParam.MethName + "\\" + "JudgeParam.xml";
                BaseParamFilePath = newRegionPath + "\\" + InspectMethType.晶粒偏移检测 + "_" + baseParam.MethName + "\\" + "BaseParam.xml";
                return true;
            }
            catch (Exception ex)
            {

                Log.Error("方法:" + InspectMethType.晶粒偏移检测 + "_" + baseParam.MethName + "更新路径异常");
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
                switch ((ChipOffsetAnalyzeType)judgeParam.AnalyzeType)
                {
                    case ChipOffsetAnalyzeType.行偏移:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectRowOffsetMin, judgeParam.DefectRowOffsetMax);
                        break;
                    case ChipOffsetAnalyzeType.列偏移:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectColOffsetMin, judgeParam.DefectColOffsetMax);
                        break;
                    case ChipOffsetAnalyzeType.角度偏移_相对于模板:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectModelAngleOffsetMin, judgeParam.DefectModelAngleOffsetMax);
                        break;
                    case ChipOffsetAnalyzeType.角度偏移值_相对于图片晶体均值:
                        analyzeMes = string.Format(judgeParam.JudgeShowMes, judgeParam.DefectAngleOffsetMin, judgeParam.DefectAngleOffsetMax);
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


        //public bool StartColorInspect(List<HObject> imgs, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    Inspect(imgs, matchResult, regionParam, ref inspectResult, ref commonDatas, runMode);
        //    return true;
        //}

        public bool InitParam()
        {
            try
            {
                XmlSerializer xsInspect = new XmlSerializer(typeof(ChipOffsetInspectParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(ChipOffsetBaseParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(ChipOffsetJudgeParam));
                if (!Directory.Exists(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory(InspectParamFilePath.Substring(0, InspectParamFilePath.LastIndexOf("\\")));
                }
                if (File.Exists(InspectParamFilePath))
                {
                    using (Stream stream = new FileStream(InspectParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        inspectParam = xsInspect.Deserialize(stream) as ChipOffsetInspectParam;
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
                        judgeParam = xsJudge.Deserialize(stream) as ChipOffsetJudgeParam;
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
                        baseParam = xsBase.Deserialize(stream) as ChipOffsetBaseParam;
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
                    if (inspectParam is ChipOffsetInspectParam)
                    {
                        this.inspectParam = inspectParam as ChipOffsetInspectParam;
                    }
                }
                if (judgeParam != null)
                {
                    if (judgeParam is ChipOffsetJudgeParam)
                    {
                        this.judgeParam = judgeParam as ChipOffsetJudgeParam;
                    }
                }
                if (baseParam != null)
                {
                    if (baseParam is ChipOffsetBaseParam)
                    {
                        this.baseParam = baseParam as ChipOffsetBaseParam;
                    }
                }
                XmlSerializer xsInspect = new XmlSerializer(typeof(ChipOffsetInspectParam));
                XmlSerializer xsJudge = new XmlSerializer(typeof(ChipOffsetJudgeParam));
                XmlSerializer xsBase = new XmlSerializer(typeof(ChipOffsetBaseParam));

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
        //public bool StartColorInspect(List<HObject> img, MatchResult matchResult, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{

        //    Inspect(img, regionParam, ref inspectResult, ref cryInspectMes, ref commonDatas, runMode);
        //    return true;
        //}
        //private void Inspect(List<HObject> imgs, RegionParam regionParam, ref InspectResult inspectResult, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, RunMode runMode)
        //{
        //    if ((inspectParam.FuctionMode & 0x01) != 0)
        //    {
        //        #region 变量定义
        //        DateTime dateTime1 = DateTime.Now;
        //        ///// <summary>
        //        ///// 检测参数
        //        ///// </summary>
        //        ChipOffsetCryInspectedInfo cryInspectedInfo;
        //        //存储检测方法获取到的阶段瑕疵区域
        //        DefectMethInfo defectMethInfo;

        //        double RowDist = inspectParam.RowDist;
        //        double ColDist = inspectParam.ColDist;
        //        double RowOffset = 0;
        //        double ColOffset = 0;
        //        double ModelAngleOffset = 0;
        //        double AngleOffset = 0;
        //        double AngleOffsetMean = 0;
        //        #endregion
        //        //先进行排序。
        //        List<ChipInfoOffset> chipInfos = new List<ChipInfoOffset>();
        //        try
        //        {
        //            for (int i = 0; i < cryInspectMes.Count; i++)
        //            {
        //                ChipInfoOffset chipInfo = new ChipInfoOffset();
        //                chipInfo.m_row_Image = cryInspectMes[i].MatchRow;
        //                chipInfo.m_col_Image = cryInspectMes[i].MatchRow;
        //                chipInfo.m_Angle_Image = cryInspectMes[i].MatchPhi;
        //                chipInfos.Add(chipInfo);
        //                AngleOffsetMean += chipInfo.m_Angle_Image;
        //            }
        //            ChipInfoOffset.Sort(chipInfos, RowDist * 9 / 10, ColDist * 9 / 10);
        //            AngleOffsetMean = AngleOffsetMean / cryInspectMes.Count;
        //        }
        //        catch (Exception ex)
        //        {

        //        }


        //        for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
        //        {
        //            try
        //            {
        //                //defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
        //                AngleOffset = Math.Abs(Math.Abs(AngleOffsetMean) - Math.Abs(inspectResult.CryInspectMes[i].MatchPhi));
        //                ModelAngleOffset = Math.Abs(inspectResult.CryInspectMes[i].MatchPhi);
        //                CalChipOffset(chipInfos, cryInspectMes[i], out RowOffset, out ColOffset);


        //                cryInspectedInfo = new ChipOffsetCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName,regionParam.RegionName, baseParam.MethName, baseParam.MethType);
        //                cryInspectedInfo.RegionColor = regionParam.RegionColor;
        //                cryInspectedInfo.DefectRowDistOffset = RowOffset;
        //                cryInspectedInfo.DefectColDistOffset = ColOffset;
        //                cryInspectedInfo.DefectModelAngleOffset = ModelAngleOffset;
        //                cryInspectedInfo.DefectAngleOffset = AngleOffset;
        //                cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);

        //                JudgeStatus(i, regionParam, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);
        //            }
        //            catch (Exception ex)
        //            {
        //                inspectResult.CryInspectMes[i].Result = false;
        //                inspectResult.CryInspectMes[i].Bin = "999";
        //                inspectResult.CryInspectMes[i].CryNGLoca = CryNG.检测过程异常.ToString();
        //                inspectResult.CryInspectMes[i].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString();
        //                inspectResult.CryInspectMes[i].NGRegionColor = regionParam.RegionColor.ToArgb();


        //                Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
        //                Log.Exception(ex);

        //            }
        //        }
        //        inspectResult.StageTime.Add(baseParam.MethName + ":" + (DateTime.Now - dateTime1).TotalMilliseconds.ToString("f3"));
        //    }

        //}
        #endregion
        //计算偏移值
        bool CalChipOffset(List<ChipInfoOffset> chipInfos, CryInspectMes cryInspectMes, out double RowOffset, out double ColOffset)
        {
            bool ret = true;
            RowOffset = 0;
            ColOffset = 0;
            try
            {
                int nearDist = inspectParam.NearNum;
                //默认不存在角度
                double RowDist = inspectParam.RowDist;
                double ColDist = inspectParam.ColDist;
                double distDeviation = 10;//基准误差像素值

                ChipInfoOffset chipInfoOffset = chipInfos.Find(s => ((s.m_row_Image == cryInspectMes.MatchRow) && (s.m_col_Image == cryInspectMes.MatchColumn)));
                if (chipInfoOffset != null)
                {
                    //8邻域
                    List<ChipInfoOffset> chipInfoRowResults = new List<ChipInfoOffset>();
                    List<ChipInfoOffset> chipInfoColResults = new List<ChipInfoOffset>();
                    int rowIndex = chipInfoOffset.m_waferrow;
                    int colIndex = chipInfoOffset.m_wafercol;
                    double rowImage = chipInfoOffset.m_row_Image;
                    double colImage = chipInfoOffset.m_col_Image;
                    for (int i = (-nearDist); i < 0; i++)
                    {
                        //double RowRefDist = RowDist * i;
                        //double ColRefDist = ColDist * i;
                        for (int j = (-nearDist); j <= nearDist; j++)
                        {
                            //行
                            ChipInfoOffset RowTopChip = chipInfos.Find(s => ((s.m_waferrow == rowIndex + i) && (s.m_wafercol == colIndex + j)));
                            ChipInfoOffset RowDownChip = chipInfos.Find(s => ((s.m_waferrow == rowIndex - i) && (s.m_wafercol == colIndex + j)));
                            //列
                            ChipInfoOffset ColLeftChip = chipInfos.Find(s => ((s.m_waferrow == rowIndex + j) && (s.m_wafercol == colIndex + i)));
                            ChipInfoOffset ColRightChip = chipInfos.Find(s => ((s.m_waferrow == rowIndex + j) && (s.m_wafercol == colIndex - i)));

                            double RowTopDist = 0, RowDownDist = 0;
                            double ColLeftDist = 0, ColRightDist = 0;
                            bool isExistRowTopChip = false, isExistRowDownChip = false;
                            bool isExistColLeftChip = false, isExistColRightChip = false;
                            if (RowTopChip != null)
                            {
                                isExistRowTopChip = true;
                                RowTopDist = Math.Abs(rowImage - RowTopChip.m_row_Image);
                            }
                            if (RowDownChip != null)
                            {
                                isExistRowDownChip = true;
                                RowDownDist = Math.Abs(rowImage - RowDownChip.m_row_Image);
                            }
                            if (ColLeftChip != null)
                            {
                                isExistColLeftChip = true;
                                ColLeftDist = Math.Abs(colImage - ColLeftChip.m_col_Image);
                            }
                            if (ColRightChip != null)
                            {
                                isExistColRightChip = true;
                                ColRightDist = Math.Abs(colImage - ColRightChip.m_col_Image);
                            }
                            ChipInfoOffset chip = new ChipInfoOffset();

                            if (isExistRowTopChip && isExistRowDownChip)
                            {
                                chip = RowTopChip.Clone();
                                chip.m_row_Dist = (RowTopDist + RowDownDist) / (Math.Abs(i) * 2);
                                chip.m_row_Dist_Index = Math.Abs(i);
                                chip.m_isRow_Dist_Pair = true;
                                chipInfoRowResults.Add(chip);
                            }
                            else if (isExistRowTopChip)
                            {
                                chip = RowTopChip.Clone();
                                chip.m_row_Dist = RowTopDist / (Math.Abs(i));
                                chip.m_row_Dist_Index = Math.Abs(i);
                                chip.m_isRow_Dist_Pair = false;
                                chipInfoRowResults.Add(chip);
                            }
                            else if (isExistRowDownChip)
                            {
                                chip = RowDownChip.Clone();
                                chip.m_row_Dist = RowDownDist / (Math.Abs(i));
                                chip.m_row_Dist_Index = Math.Abs(i);
                                chip.m_isRow_Dist_Pair = false;
                                chipInfoRowResults.Add(chip);
                            }
                            else
                            {

                            }

                            if (isExistColLeftChip && isExistColRightChip)
                            {
                                chip = ColLeftChip.Clone();
                                chip.m_col_Dist = (ColLeftDist + ColRightDist) / (Math.Abs(i) * 2);
                                chip.m_col_Dist_Index = Math.Abs(i);
                                chip.m_isRow_Dist_Pair = true;
                                chipInfoColResults.Add(chip);
                            }
                            else if (isExistColLeftChip)
                            {
                                chip = ColLeftChip.Clone();
                                chip.m_col_Dist = ColLeftDist / (Math.Abs(i));
                                chip.m_col_Dist_Index = Math.Abs(i);
                                chip.m_isRow_Dist_Pair = false;
                                chipInfoColResults.Add(chip);
                            }
                            else if (isExistColRightChip)
                            {
                                chip = ColRightChip.Clone();
                                chip.m_col_Dist = ColRightDist / (Math.Abs(i));
                                chip.m_col_Dist_Index = Math.Abs(i);
                                chip.m_isRow_Dist_Pair = false;
                                chipInfoColResults.Add(chip);
                            }
                            else
                            {

                            }
                        }
                    }
                    //bool isBaseChip = false;
                    //确定基准
                    ChipInfoOffset chipInfoBase = new ChipInfoOffset();
                    double chipBaseDist = 0;
                    if (chipInfoRowResults.Count > 2)
                    {
                        chipInfoRowResults.Sort((x, y) => { if (x.m_row_Dist > y.m_row_Dist) return 1; else return -1; });

                        int midIndex = chipInfoRowResults.Count / 2;
                        chipInfoBase = chipInfoRowResults[midIndex];
                        chipBaseDist = chipInfoBase.m_row_Dist;
                        if (chipBaseDist > RowDist + distDeviation || chipBaseDist < RowDist - distDeviation)
                        {
                            chipBaseDist = RowDist;
                        }
                        RowOffset = Math.Abs(Math.Abs(rowImage - chipInfoBase.m_row_Image) - chipBaseDist * chipInfoBase.m_row_Dist_Index);
                    }
                    else if (chipInfoRowResults.Count > 0)
                    {
                        if (chipInfoRowResults.Count == 1)
                        {
                            chipInfoBase = chipInfoRowResults[0];
                            chipBaseDist = chipInfoBase.m_row_Dist;
                            if (chipBaseDist > RowDist + distDeviation || chipBaseDist < RowDist - distDeviation)
                            {
                                chipBaseDist = RowDist;
                            }
                            RowOffset = Math.Abs(Math.Abs(rowImage - chipInfoBase.m_row_Image) - chipBaseDist * chipInfoBase.m_row_Dist_Index);
                        }
                        else
                        {
                            chipInfoBase = chipInfoRowResults[0];
                            double chipInfoFirstDist = chipInfoBase.m_row_Dist;
                            chipInfoBase = chipInfoRowResults[1];
                            double chipInfoSecondDist = chipInfoBase.m_row_Dist;
                            if (chipInfoFirstDist < RowDist + distDeviation && chipInfoFirstDist > RowDist - distDeviation)
                            {
                                chipBaseDist = chipInfoFirstDist;
                            }
                            else if (chipInfoSecondDist < RowDist + distDeviation && chipInfoSecondDist > RowDist - distDeviation)
                            {
                                chipBaseDist = chipInfoSecondDist;
                            }
                            else
                            {
                                chipBaseDist = RowDist;
                            }
                            RowOffset = Math.Abs(Math.Abs(rowImage - chipInfoBase.m_row_Image) - chipBaseDist * chipInfoBase.m_row_Dist_Index);
                        }
                    }
                    else
                    {
                        RowOffset = 0;
                    }
                    if (chipInfoColResults.Count > 2)
                    {
                        chipInfoColResults.Sort((x, y) => { if (x.m_col_Dist > y.m_col_Dist) return 1; else return -1; });
                        int midIndex = chipInfoColResults.Count / 2;
                        chipInfoBase = chipInfoColResults[midIndex];
                        chipBaseDist = chipInfoBase.m_col_Dist;
                        if (chipBaseDist > ColDist + distDeviation || chipBaseDist < ColDist - distDeviation)
                        {
                            chipBaseDist = ColDist;
                        }
                        ColOffset = Math.Abs(Math.Abs(colImage - chipInfoBase.m_col_Image) - chipBaseDist * chipInfoBase.m_col_Dist_Index);
                    }
                    else if (chipInfoColResults.Count > 0)
                    {
                        if (chipInfoColResults.Count == 1)
                        {
                            chipInfoBase = chipInfoColResults[0];
                            chipBaseDist = chipInfoBase.m_col_Dist;
                            if (chipBaseDist > ColDist + distDeviation || chipBaseDist < ColDist - distDeviation)
                            {
                                chipBaseDist = ColDist;
                            }
                            ColOffset = Math.Abs(Math.Abs(colImage - chipInfoBase.m_col_Image) - chipBaseDist * chipInfoBase.m_col_Dist_Index);
                        }
                        else
                        {
                            chipInfoBase = chipInfoColResults[0];
                            double chipInfoFirstDist = chipInfoBase.m_col_Dist;
                            chipInfoBase = chipInfoColResults[1];
                            double chipInfoSecondDist = chipInfoBase.m_col_Dist;
                            if (chipInfoFirstDist < ColDist + distDeviation && chipInfoFirstDist > ColDist - distDeviation)
                            {
                                chipBaseDist = chipInfoFirstDist;
                            }
                            else if (chipInfoSecondDist < ColDist + distDeviation && chipInfoSecondDist > ColDist - distDeviation)
                            {
                                chipBaseDist = chipInfoSecondDist;
                            }
                            else
                            {
                                chipBaseDist = ColDist;
                            }
                            ColOffset = Math.Abs(Math.Abs(colImage - chipInfoBase.m_col_Image) - chipBaseDist * chipInfoBase.m_col_Dist_Index);
                        }
                    }
                    else
                    {
                        ColOffset = 0;
                    }
          
                }
            }
            catch (Exception ex)
            {
                ret = false;
            }
            return ret;
        }
        /// <summary>
        /// 判断检测结果
        /// </summary>
        /// <param name="defectRegion"></param>
        /// <param name="CryIndex"></param>
        /// <param name="regionIndex"></param>
        /// <param name="inspectResult"></param>
        /// <returns></returns>
        private void JudgeStatus(int CryIndex, RegionParam regionParam, ref List<CryInspectMes> cryInspectMes, ref CommonDatas commonDatas, ref ChipOffsetCryInspectedInfo cryInspectedInfo)
        {
            int regionIndex = regionParam.RegionIndex;
          
            if ((judgeParam.JudgeMode & 0x01) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectRowDistOffset < judgeParam.DefectRowOffsetMax && cryInspectedInfo.DefectRowDistOffset > judgeParam.DefectRowOffsetMin)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.行偏移在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }

                }
                else
                {
                    if (cryInspectedInfo.DefectRowDistOffset > judgeParam.DefectRowOffsetMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.行偏移过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectRowDistOffset < judgeParam.DefectRowOffsetMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                        commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.行偏移过小.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
               
            }
            if ((judgeParam.JudgeMode & 0x02) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectColDistOffset < judgeParam.DefectColOffsetMax && cryInspectedInfo.DefectColDistOffset > judgeParam.DefectColOffsetMin)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.列偏移在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }

                }
                else
                {
                    if (cryInspectedInfo.DefectColDistOffset > judgeParam.DefectColOffsetMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.列偏移过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectColDistOffset < judgeParam.DefectColOffsetMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.列偏移过小.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
             
            }
            if ((judgeParam.JudgeMode & 0x04) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectModelAngleOffset < judgeParam.DefectModelAngleOffsetMax && cryInspectedInfo.DefectModelAngleOffset > judgeParam.DefectModelAngleOffsetMin)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.角度相对于模板偏移在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectModelAngleOffset > judgeParam.DefectModelAngleOffsetMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.角度相对于模板偏移过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectModelAngleOffset < judgeParam.DefectModelAngleOffsetMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.角度相对于模板偏移过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
            }
            if ((judgeParam.JudgeMode & 0x08) != 0)
            {
                if (judgeParam.JudgeDefectArea)
                {
                    if (cryInspectedInfo.DefectAngleOffset < judgeParam.DefectAngleOffsetMax && cryInspectedInfo.DefectAngleOffset > judgeParam.DefectAngleOffsetMin)
                    {
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.角度相对于图片晶体均值偏移在设定范围内.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
                else
                {
                    if (cryInspectedInfo.DefectAngleOffset > judgeParam.DefectAngleOffsetMax)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.角度相对于图片晶体均值偏移过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                    if (cryInspectedInfo.DefectAngleOffset < judgeParam.DefectAngleOffsetMin)
                    {
                        //判为NG
                        cryInspectMes[CryIndex].CryNGMes.Add(new CryNGMes(
                         commonDatas.CurrentInspectItemName + "&" + commonDatas.CurrentInspectDieTypeName + "&" + commonDatas.CurrentInspectDieName + "&" + regionParam.RegionName + "&" + baseParam.MethName,
                        CryNG.角度相对于图片晶体均值偏移过大.ToString(),
                        baseParam.MethNGBin,
                        regionParam.RegionColor.ToArgb(),
                        commonDatas.CurrentResultDataType));
                        goto JudegeStatusEnd;
                    }
                }
              
            }
        JudegeStatusEnd:;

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
                ChipOffsetCryInspectedInfo cryInspectedInfo;
                //存储检测方法获取到的阶段瑕疵区域
                DefectMethInfo defectMethInfo;

                double RowDist = inspectParam.RowDist;
                double ColDist = inspectParam.ColDist;
                double RowOffset = 0;
                double ColOffset = 0;
                double ModelAngleOffset = 0;
                double AngleOffset = 0;
                double AngleOffsetMean = 0;
                #endregion
                //先进行排序。
                List<ChipInfoOffset> chipInfos = new List<ChipInfoOffset>();
                try
                {
                    for (int i = 0; i < cryInspectMes.Count; i++)
                    {
                        ChipInfoOffset chipInfo = new ChipInfoOffset();
                        chipInfo.m_row_Image = cryInspectMes[i].MatchRow;
                        chipInfo.m_col_Image = cryInspectMes[i].MatchRow;
                        chipInfo.m_Angle_Image = cryInspectMes[i].MatchPhi;
                        chipInfos.Add(chipInfo);
                        AngleOffsetMean += chipInfo.m_Angle_Image;
                    }
                    ChipInfoOffset.Sort(chipInfos, RowDist * 9 / 10, ColDist * 9 / 10);
                    AngleOffsetMean = AngleOffsetMean / cryInspectMes.Count;
                }
                catch (Exception ex)
                {

                }


                for (int i = 0; i < inspectResult.CryInspectMes.Count; i++)
                {
                    try
                    {
                        //defectMethInfo = new DefectMethInfo(baseParam.MethName);//存储检测方法获取到的阶段瑕疵区域
                        AngleOffset = Math.Abs(Math.Abs(AngleOffsetMean) - Math.Abs(inspectResult.CryInspectMes[i].MatchPhi));
                        ModelAngleOffset = Math.Abs(inspectResult.CryInspectMes[i].MatchPhi);
                        CalChipOffset(chipInfos, cryInspectMes[i], out RowOffset, out ColOffset);


                        cryInspectedInfo = new ChipOffsetCryInspectedInfo(commonDatas.CurrentInspectDieTypeName, commonDatas.CurrentInspectDieName, regionParam.RegionName, baseParam.MethName, baseParam.MethType, regionParam.RegionColor);
                        cryInspectedInfo.DefectRowDistOffset = RowOffset;
                        cryInspectedInfo.DefectColDistOffset = ColOffset;
                        cryInspectedInfo.DefectModelAngleOffset = ModelAngleOffset;
                        cryInspectedInfo.DefectAngleOffset = AngleOffset;
                        cryInspectMes[i].cryInspectedInfos.Add(cryInspectedInfo);

                        JudgeStatus(i, regionParam, ref cryInspectMes, ref commonDatas, ref cryInspectedInfo);
                    }
                    catch (Exception ex)
                    {
                        inspectResult.CryInspectMes[i].Result = false;
                        inspectResult.CryInspectMes[i].Bin = 999;
                        inspectResult.CryInspectMes[i].CryNGLoca = CryNG.检测过程异常.ToString();
                        inspectResult.CryInspectMes[i].CryNGReason = CryNG.检测过程异常.ToString() + ":" + baseParam.MethName + "_" + ex.ToString();
                        inspectResult.CryInspectMes[i].NGRegionColor = regionParam.RegionColor.ToArgb();


                        Log.Error(CryNG.检测过程异常.ToString() + ":" + commonDatas.CurrentInspectPlatType + "&" + commonDatas.CurrentInspectItemName + "&" + regionParam.RegionName + "&" + baseParam.MethName);
                        Log.Exception(ex);

                    }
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

        public void JudgeAnalyzeCol(string errorLocal, RegionParam regionParam, CryInspectMes cryInspectMes, CommonDatas commonDatas, CryInspectedInfo cryInspectedInfo, out bool isMethNG)
        {
            isMethNG = false;
            if (cryInspectedInfo is ChipOffsetCryInspectedInfo)
            {
                ChipOffsetCryInspectedInfo info = cryInspectedInfo as ChipOffsetCryInspectedInfo;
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

        double GetJudgeValue(int methTypeIndex, ChipOffsetCryInspectedInfo cryInspectedInfo)
        {
            switch ((MethChipOffsetAnalyzeType)methTypeIndex)
            {
                case MethChipOffsetAnalyzeType.行偏移:
                    {
                        return cryInspectedInfo.DefectRowDistOffset;
                    }
                case MethChipOffsetAnalyzeType.列偏移:
                    {
                        return cryInspectedInfo.DefectColDistOffset;
                    }

                case MethChipOffsetAnalyzeType.角度偏移值_相对于模板:
                    {
                        return cryInspectedInfo.DefectAngleOffset;
                    }

                case MethChipOffsetAnalyzeType.角度偏移值_相对于图片晶体均值:
                    {
                        return cryInspectedInfo.DefectModelAngleOffset;
                    }
                default:
                    return 0;

            }
        }
    }
    public class ChipInfoOffset
    {

        public int m_waferrow = 0;
        public int m_wafercol = 0;
        public double m_row_Image = 0;
        public double m_col_Image = 0;
        public double m_Angle_Image = 0;
        public double m_row_Offset = 0;
        public double m_col_Offset = 0;
        public double m_row_Dist = 0;
        public double m_col_Dist = 0;
        public int m_row_Dist_Index = 1;
        public int m_col_Dist_Index = 1;
        public bool m_isRow_Dist_Pair = false;
        public bool m_isCol_Dist_Pair = false;

        public ChipInfoOffset Clone()
        {
            ChipInfoOffset chipInfoOffset = new ChipInfoOffset();
            chipInfoOffset.m_waferrow = this.m_waferrow;
            chipInfoOffset.m_wafercol = this.m_wafercol;
            chipInfoOffset.m_row_Image = this.m_row_Image;
            chipInfoOffset.m_col_Image = this.m_col_Image;
            chipInfoOffset.m_Angle_Image = this.m_Angle_Image;
            chipInfoOffset.m_row_Offset = this.m_row_Offset;
            chipInfoOffset.m_col_Offset = this.m_col_Offset;
            chipInfoOffset.m_row_Dist = this.m_row_Dist;
            chipInfoOffset.m_col_Dist = this.m_col_Dist;
            chipInfoOffset.m_row_Dist_Index = this.m_row_Dist_Index;
            chipInfoOffset.m_col_Dist_Index = this.m_col_Dist_Index;
            chipInfoOffset.m_isRow_Dist_Pair = this.m_isRow_Dist_Pair;
            chipInfoOffset.m_isCol_Dist_Pair = this.m_isCol_Dist_Pair;
            return chipInfoOffset;
        }
        public static void Sort(List<ChipInfoOffset> ChipInfoListArray, double RowDis, double ColDis)
        {
            SOrderByRow(ChipInfoListArray, RowDis);
            SOrderByCol(ChipInfoListArray, ColDis);
        }
        static void SOrderByRow(List<ChipInfoOffset> ChipInfoListArray, double RowDis)
        {
            List<ChipInfoOffset> chips = ChipInfoListArray;

            chips = chips.OrderBy((o) => o.m_row_Image).ToList();

            double minRowDis = RowDis;//行间距

            List<ChipInfoOffset> sRow = new List<ChipInfoOffset>();

            ChipInfoOffset temp = chips[0];//首个
            int rowNum = 0;
            for (int i = 0; i < chips.Count; i++)
            {

                if (Math.Abs(temp.m_row_Image - chips[i].m_row_Image) < minRowDis)
                {
                    sRow.Add(chips[i]);
                    chips[i].m_waferrow = rowNum;
                }
                else//如果大于行差，则进入下一行
                {
                    temp = chips[i];
                    sRow.Clear();

                    rowNum++;

                    sRow.Add(chips[i]);
                    chips[i].m_waferrow = rowNum;
                }
            }
        }
        static void SOrderByCol(List<ChipInfoOffset> ChipInfoListArray, double ColDis)
        {
            List<ChipInfoOffset> chips = ChipInfoListArray;

            chips = chips.OrderBy((o) => o.m_col_Image).ToList();

            double minColDis = ColDis;//列间距

            List<ChipInfoOffset> sCol = new List<ChipInfoOffset>();

            ChipInfoOffset temp = chips[0];//首个
            int colNum = 0;
            for (int i = 0; i < chips.Count; i++)
            {

                if (Math.Abs(temp.m_col_Image - chips[i].m_col_Image) < minColDis)
                {
                    sCol.Add(chips[i]);
                    chips[i].m_wafercol = colNum;
                }
                else//如果大于列差，则进入下一列
                {
                    temp = chips[i];
                    sCol.Clear();
                    colNum++;

                    sCol.Add(chips[i]);
                    chips[i].m_wafercol = colNum;
                }
            }
        }
    }
    public class ChipOffsetBaseParam : BaseParam
    {

    }
    public class ChipOffsetInspectParam : InspectParam
    {
     

        //public bool ZoomRegion { get; set; } = false;

        //public int ZoomSize { get; set; } = -1;

        public int RowDist { get; set; } = 100;
        public int ColDist { get; set; } = 100;
        public int NearNum { get; set; } = 2;
    }
    public class ChipOffsetJudgeParam : JudgeParam
    {
        /// <summary>
        /// 判断开启
        /// </summary>
        public int JudgeMode { get; set; }
        /// <summary>
        /// 行偏移最小值
        /// </summary>
        public double DefectRowOffsetMin { get; set; } = 0;
        /// <summary>
        /// 行偏移最大值
        /// </summary>
        public double DefectRowOffsetMax { get; set; } = 10;
        /// <summary>
        /// 列偏移最小值
        /// </summary>
        public double DefectColOffsetMin { get; set; } = 0;
        /// <summary>
        /// 列偏移最大值
        /// </summary>
        public double DefectColOffsetMax { get; set; } = 10;
        /// <summary>
        /// 角度偏移最小值（相对于模板）
        /// </summary>
        public double DefectModelAngleOffsetMin { get; set; } = 0;
        /// <summary>
        ///  角度偏移最大值（相对于模板）
        /// </summary>
        public double DefectModelAngleOffsetMax { get; set; } = 0.5;

        /// <summary>
        /// 角度偏移最小值（相对于图片晶体均值）
        /// </summary>
        public double DefectAngleOffsetMin { get; set; } = 0;
        /// <summary>
        ///  角度偏移最大值（相对于图片晶体均值）
        /// </summary>
        public double DefectAngleOffsetMax { get; set; } = 0.5;

        public BindingList<AnalyzeItem> AnalyzeItems = new BindingList<AnalyzeItem>();

        public BindingList<AnalyzeItem> unionAnalyzeItems = new BindingList<AnalyzeItem>();
    }

    /// <summary>
    /// 存储该区域的异常信息
    /// </summary>
    public class ChipOffsetCryInspectedInfo : CryInspectedInfo
    {
        public ChipOffsetCryInspectedInfo(string dieTypeName,string dieName,string regionName, string methsName, InspectMethType inspectMethType,Color color) : base(dieTypeName,dieName,regionName, methsName, inspectMethType,color)
        {

        }

        /// <summary>
        /// 行偏移值
        /// </summary>
        [System.ComponentModel.DisplayName("行偏移")]
        public double DefectRowDistOffset { get; set; } = 0;
        /// <summary>
        /// 列偏移值
        /// </summary>
        [System.ComponentModel.DisplayName("列偏移")]
        public double DefectColDistOffset { get; set; } = 0;
        /// <summary>
        /// 角度偏移值（相对于模板）
        /// </summary>
        [System.ComponentModel.DisplayName("角度偏移值（相对于模板")]
        public double DefectModelAngleOffset { get; set; } = 0;
        /// <summary>
        /// c
        /// </summary>
        [System.ComponentModel.DisplayName("角度偏移值（相对于图片晶体均值）")]
        public double DefectAngleOffset { get; set; } = 0;


    }
    public enum MethChipOffsetAnalyzeType
    {
        行偏移,
        列偏移,
        角度偏移值_相对于模板,
        角度偏移值_相对于图片晶体均值,
        
    }
}
