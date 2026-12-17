using DataStructure;
using DataStructureBase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using OutReportManager.ProbeFile;
using System.Text.RegularExpressions;
using System.IO;

namespace OutReportManager.ProbeFile
{
    [XmlInclude(typeof(ComBineProbeFile))]
    [XmlInclude(typeof(NoCombineProbeFile))]
    [XmlInclude(typeof(CombineSelfFile))]
    public abstract class ProbeFile
    {
        public ProbeFile(string reportName)
        {
            this.ProbeReportNameComponent = reportName;
        }

        public ProbeFile()
        {

        }

        public string Name = "";

        /// <summary> 
        /// 该点测的名称，即由哪些数据组成
        /// </summary>
        public string ProbeReportNameComponent = "";

        /// <summary>
        /// 最终要输出点测文件时候的名称
        /// </summary>
        public string ProbeReportOutName = "";



        public virtual bool OutCombineResult(OutResultFileHelperParam outReportHelperParam, string fileBasePath, ChipInfoCol stFinshChipInfo, ResultDispInfo resultDispInfo, out ProbeOutData ProbeOutData,out string mes, RecipeCombineFileParam recipeCombineFileParam = null, string fileColDir = null, bool fastMode = false)
        {
            mes = "";
            ProbeOutData = new ProbeOutData();
            return true;
        }
        public virtual bool OutSimpleCombineResult(OutResultFileHelperParam outReportHelperParam, string fileBaseDir, ChipInfoCol stFinshChipInfo, ResultDispInfo resultDispInfo, out ProbeOutData ProbeOutData, string fileColDir = null)
        {
            ProbeOutData = new ProbeOutData();
            return true;
        }


        #region 瑕疵计算

        /// <summary>
        /// 先统计数据
        /// </summary>
        /// <param name="publicReportNeedData">公共数据</param>
        /// <param name="chipInfos_AOI_Probe">点测晶粒数组</param>
        /// <param name="chipInfos_AOI">AOI检测晶粒数组</param>
        /// <param name="inspectMethsName">该配方中含有的检测方法</param>
        public bool UpdateReportData(OutResultFileHelperParam outReportHelperParam, ResultDispInfo resultDispInfo, ChipInfoCol chipInfoCol, ProbeOutData probeOutData)
        {
            try
            {
                foreach (string item in outReportHelperParam.BList_InspectMethTypes)
                {
                    resultDispInfo.AOIInspectDefectInfos.Add(new InspectDefectInfo(item));
                    resultDispInfo.CombineInspectDefectInfos.Add(new InspectDefectInfo(item));
                    resultDispInfo.CombineFilterInspectDefectInfos.Add(new InspectDefectInfo(item));
                    resultDispInfo.CombineWithOriInspectDefectInfos.Add(new InspectDefectInfo(item));
                    resultDispInfo.CombineOKInspectDefectInfos.Add(new InspectDefectInfo(item));
                }
                //以区域为主题进行统计  第一区
                foreach (string item in outReportHelperParam.BList_InspectMethTypes)
                {
                    string[] mes = item.Split('&');
                    if (mes.Length == 5)
                    {
                        if (resultDispInfo.AOIInspectDefectRegionInfos.FirstOrDefault(s => s.DefectName.Equals(mes[3])) != null)
                        {
                            continue;
                        }
                        resultDispInfo.AOIInspectDefectRegionInfos.Add(new InspectDefectInfo(mes[3]));
                        resultDispInfo.CombineInspectDefectRegionInfos.Add(new InspectDefectInfo(mes[3]));
                        resultDispInfo.CombineFilterInspectDefectRegionInfos.Add(new InspectDefectInfo(mes[3]));
                        resultDispInfo.CombineWithOriInspectDefectRegionInfos.Add(new InspectDefectInfo(mes[3]));
                        resultDispInfo.CombineOKInspectDefectRegionInfos.Add(new InspectDefectInfo(mes[3]));
                    }
                    else
                    {
                        Log.Error("报表输出::统计数据时获取不到区域:" + item);
                    }
                }

                foreach (string item in outReportHelperParam.List_InspectMethSingleBin)
                {
                    resultDispInfo.AOIInspectBinInfos.Add(new InspectDefectInfo("B" + item));
                    resultDispInfo.CombineInspectBinInfos.Add(new InspectDefectInfo("B" + item));
                    resultDispInfo.CombineFilterInspectBinInfos.Add(new InspectDefectInfo("B" + item));
                    resultDispInfo.CombineWithOriInspectBinInfos.Add(new InspectDefectInfo("B" + item));
                    resultDispInfo.CombineOKInspectBinInfos.Add(new InspectDefectInfo("B" + item));
                }


                //统计瑕疵的数量
                if (chipInfoCol.list_InspectedChipInfo != null)
                {
                    CalInspectDefectNum(chipInfoCol.list_InspectedChipInfo, ref resultDispInfo.AOIInspectDefectInfos, ref resultDispInfo.AOIInspectDefectRegionInfos);
                    CalInspectBinNum(chipInfoCol.list_InspectedChipInfo, ref resultDispInfo.AOIInspectBinInfos);
                }
                if (chipInfoCol.list_OriOKAOINGChipInfo != null)
                {
                    CalInspectDefectNum(chipInfoCol.list_OriOKAOINGChipInfo, ref resultDispInfo.CombineInspectDefectInfos, ref resultDispInfo.CombineInspectDefectRegionInfos);
                    CalInspectBinNum(chipInfoCol.list_OriOKAOINGChipInfo, ref resultDispInfo.CombineInspectBinInfos);
                }
                if (chipInfoCol.list_CombineOKFilerChipInfp != null)
                {
                    CalInspectDefectNum(chipInfoCol.list_CombineOKFilerChipInfp, ref resultDispInfo.CombineFilterInspectDefectInfos, ref resultDispInfo.CombineFilterInspectDefectRegionInfos);
                    CalInspectBinNum(chipInfoCol.list_CombineOKFilerChipInfp, ref resultDispInfo.CombineFilterInspectBinInfos);
                }
                if (chipInfoCol.list_AOINGInOriChipInfo != null)
                {
                    CalInspectDefectNum(chipInfoCol.list_AOINGInOriChipInfo, ref resultDispInfo.CombineWithOriInspectDefectInfos, ref resultDispInfo.CombineWithOriInspectDefectRegionInfos);
                    CalInspectBinNum(chipInfoCol.list_AOINGInOriChipInfo, ref resultDispInfo.CombineWithOriInspectBinInfos);
                }
                if (chipInfoCol.list_CombineOKChipInfo != null)
                {
                    CalInspectDefectNum(chipInfoCol.list_CombineOKChipInfo, ref resultDispInfo.CombineOKInspectDefectInfos, ref resultDispInfo.CombineOKInspectDefectRegionInfos);
                    CalInspectBinNum(chipInfoCol.list_CombineOKChipInfo, ref resultDispInfo.CombineOKInspectBinInfos);
                }
                if (chipInfoCol.list_OriChipInfo != null)
                {
                    CalProbeBinNum(chipInfoCol.list_OriChipInfo, ref resultDispInfo.ProbeDataBinInfos);
                }



                probeOutData.reportOutDatas = new List<ReportOutData>();
                foreach (Report.Report item in outReportHelperParam.reports)
                {
                    ReportOutData reportOutData = new ReportOutData();

                    if (item is Report.UnionReport)
                    {
                        Report.UnionReport unionReport = item as Report.UnionReport;
                        unionReport.CalUnionData(resultDispInfo.publicReportNeedDatas, probeOutData.reportOutDatas, reportOutData);
                    }
                    else if (item is Report.ProbeDataReport)
                    {
                        Report.ProbeDataReport probeDataReport = item as Report.ProbeDataReport;
                        probeDataReport.CalUnionData(resultDispInfo.publicReportNeedDatas, resultDispInfo.ProbeDataBinInfos, reportOutData);
                    }
                    else
                    {
                        //IEnumerable<ReportItemModel> reportItemModels = item.reportDataCols.Where(s => s.OutDefectRation == true);
                        //if (reportItemModels.Count() > 0)
                        //{
                        //    foreach (var model in reportItemModels)
                        //    {
                        //        resultDispInfo.AOIInspectDefectRationInfos.Add(new InspectDefectInfo(model.DataComponent));
                        //        resultDispInfo.CombineInspectDefectRationInfos.Add(new InspectDefectInfo(model.DataComponent));
                        //        resultDispInfo.CombineFilterInspectDefectRationInfos.Add(new InspectDefectInfo(model.DataComponent));
                        //        resultDispInfo.CombineWithOriInspectDefectRationInfos.Add(new InspectDefectInfo(model.DataComponent));
                        //        resultDispInfo.CombineOKInspectDefectRationInfos.Add(new InspectDefectInfo(model.DataComponent));

                        //        resultDispInfo.AOIInspectBinRationInfos.Add(new InspectDefectInfo(model.DataComponentWithBin));
                        //        resultDispInfo.CombineInspectBinRationInfos.Add(new InspectDefectInfo(model.DataComponentWithBin));
                        //        resultDispInfo.CombineFilterInspectBinRationInfos.Add(new InspectDefectInfo(model.DataComponentWithBin));
                        //        resultDispInfo.CombineWithOriInspectBinRationInfos.Add(new InspectDefectInfo(model.DataComponentWithBin));
                        //        resultDispInfo.CombineOKInspectBinRationInfos.Add(new InspectDefectInfo(model.DataComponentWithBin));
                        //    }

                        //    //统计瑕疵的数量
                        //    if (chipInfoCol.list_InspectedChipInfo != null)
                        //    {
                        //        CalInspectDefectRationNum(chipInfoCol.list_InspectedChipInfo, ref resultDispInfo.AOIInspectDefectRationInfos);

                        //    }
                        //    if (chipInfoCol.list_OriOKAOINGChipInfo != null)
                        //    {
                        //        CalInspectDefectRationNum(chipInfoCol.list_OriOKAOINGChipInfo, ref resultDispInfo.CombineInspectDefectRationInfos);

                        //    }
                        //    if (chipInfoCol.list_CombineOKFilerChipInfp != null)
                        //    {
                        //        CalInspectDefectRationNum(chipInfoCol.list_CombineOKFilerChipInfp, ref resultDispInfo.CombineFilterInspectDefectRationInfos);

                        //    }
                        //    if (chipInfoCol.list_AOINGInOriChipInfo != null)
                        //    {
                        //        CalInspectDefectRationNum(chipInfoCol.list_AOINGInOriChipInfo, ref resultDispInfo.CombineWithOriInspectDefectRationInfos);

                        //    }
                        //    if (chipInfoCol.list_CombineOKChipInfo != null)
                        //    {
                        //        CalInspectDefectRationNum(chipInfoCol.list_CombineOKChipInfo, ref resultDispInfo.CombineOKInspectDefectRationInfos);

                        //    }
                        //}

                        switch (outReportHelperParam.eReportDataColType)
                        {
                            case OutResultFileHelperParam.ReportDataColType.方法名:
                                switch (item.reportParam.reportDataCalType)
                                {
                                    case Report.ReportDataCalType.纯AOI数据:
                                        {
                                            item.CalReportModelData(resultDispInfo.publicReportNeedDatas, resultDispInfo.AOIInspectDefectInfos, resultDispInfo.AOIInspectDefectRegionInfos, reportOutData, item.reportParam.reportDataCalType);
                                            break;
                                        }
                                    case Report.ReportDataCalType.原档AOI数据:
                                        {
                                            item.CalReportModelData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineWithOriInspectDefectInfos, resultDispInfo.CombineWithOriInspectDefectRegionInfos, reportOutData, item.reportParam.reportDataCalType);
                                            break;
                                        }
                                    case Report.ReportDataCalType.合档数据:
                                        {
                                            item.CalReportModelData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineInspectDefectInfos, resultDispInfo.CombineInspectDefectRegionInfos, reportOutData, item.reportParam.reportDataCalType);
                                            break;
                                        }
                                    case Report.ReportDataCalType.合档离散数据:
                                        {
                                            item.CalReportModelData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineFilterInspectDefectInfos, resultDispInfo.CombineFilterInspectDefectRegionInfos, reportOutData, item.reportParam.reportDataCalType);
                                            break;
                                        }
                                    case Report.ReportDataCalType.合档内缩数据:
                                        {
                                            item.CalReportModelData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineOKInspectDefectInfos, resultDispInfo.CombineOKInspectDefectRegionInfos, reportOutData, item.reportParam.reportDataCalType);
                                            break;
                                        }
                                    default:
                                        break;
                                }
                                break;
                            case OutResultFileHelperParam.ReportDataColType.Bin:
                                switch (item.reportParam.reportDataCalType)
                                {
                                    case Report.ReportDataCalType.纯AOI数据:
                                        item.CalReportModelData(resultDispInfo.publicReportNeedDatas, resultDispInfo.AOIInspectBinInfos, null, reportOutData, item.reportParam.reportDataCalType, outReportHelperParam.eReportDataColType);
                                        break;
                                    case Report.ReportDataCalType.原档AOI数据:
                                        item.CalReportModelData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineWithOriInspectBinInfos, null, reportOutData, item.reportParam.reportDataCalType, outReportHelperParam.eReportDataColType);
                                        break;
                                    case Report.ReportDataCalType.合档数据:
                                        item.CalReportModelData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineInspectBinInfos, null, reportOutData, item.reportParam.reportDataCalType, outReportHelperParam.eReportDataColType);
                                        break;
                                    case Report.ReportDataCalType.合档离散数据:
                                        item.CalReportModelData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineFilterInspectBinInfos, null, reportOutData, item.reportParam.reportDataCalType, outReportHelperParam.eReportDataColType);
                                        break;
                                    case Report.ReportDataCalType.合档内缩数据:
                                        item.CalReportModelData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineOKInspectBinInfos, null, reportOutData, item.reportParam.reportDataCalType, outReportHelperParam.eReportDataColType);
                                        break;
                                    default:
                                        break;
                                }
                                break;
                            default:
                                break;
                        }

                    }

                    reportOutData.ReportOutNameComponent = item.ReportNameComponent;
  
                    reportOutData.isYeildControl = item.reportParam.isYeildControl;
                    reportOutData.isSaveOnSameFile = item.reportParam.isSaveOnSameReport;
                    reportOutData.isOutFile = item.reportParam.isOutReport;
                    reportOutData.ReportWriteType = item.reportParam.reportWriteType;
                    if (item is Report.ScanReport)
                    {
                        reportOutData.OutScanReport = true;
                    }
                    probeOutData.reportOutDatas.Add(reportOutData);
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("报表输出::报表数据统计过程异常");
                Log.Exception(ex);
                return false;
            }
        }
        /// <summary>
        /// 计算合档后数组的瑕疵数目
        /// </summary>
        /// <param name="reportPublicData"></param>
        /// <param name=""></param>
        /// <param name="chipInfos_AOI_Probe"></param>
        private void CalInspectDefectNum(List<ChipInfo> chipInfos_AOI_Probe, ref List<InspectDefectInfo> inspectDefectInfos, ref List<InspectDefectInfo> inspectDefectRegionInfos)
        {
            try
            {
                //统计瑕疵个数
                foreach (ChipInfo item in chipInfos_AOI_Probe)
                {
                    string mWaferStatus = item.WaferErrorLoca;
                    if (mWaferStatus != "")
                    {
                        #region 统计方法瑕疵
                        InspectDefectInfo inspectDefectInfo = inspectDefectInfos.Find(s => { return s.DefectName == mWaferStatus; });
                        if (inspectDefectInfo != null)
                        {
                            inspectDefectInfo.RegionColor = item.NGRegionColor;
                            inspectDefectInfo.Num++;
                        }
                        else
                        {
                            if (mWaferStatus == "多合档NG")
                            {
                                inspectDefectInfo = inspectDefectInfos.Find(s => { return s.DefectName == "多合档NG"; });
                                if (inspectDefectInfo != null)
                                {
                                    inspectDefectInfo.RegionColor = item.NGRegionColor;
                                    inspectDefectInfo.Num++;
                                }
                                else
                                {
                                    inspectDefectInfos.Add(new InspectDefectInfo("多合档NG", 1));
                                }
                            }
                            else
                            {
                                inspectDefectInfos.Add(new InspectDefectInfo(mWaferStatus, "意外字符"));
                            }
                        }
                        #endregion

                        string[] mes = mWaferStatus.Split('&');
                        if (mes.Length == 5)
                        {
                            InspectDefectInfo inspectDefectRegionInfo = inspectDefectRegionInfos.Find(s => { return s.DefectName == mes[3]; });
                            if (inspectDefectRegionInfo != null)
                            {
                                inspectDefectRegionInfo.RegionColor = item.NGRegionColor;
                                inspectDefectRegionInfo.Num++;
                            }
                            else
                            {
                                inspectDefectRegionInfos.Add(new InspectDefectInfo(mWaferStatus, "意外字符"));
                                Log.Error("报表数据:统计到未记录字符:" + mWaferStatus);
                            }
                        }
                        else
                        {
                            if (mWaferStatus != "多合档NG")
                            {
                                inspectDefectRegionInfos.Add(new InspectDefectInfo(mWaferStatus, "意外字符"));
                                Log.Error("报表数据:统计到未记录字符:" + mWaferStatus);
                            }
                        }
                    }
                }

                List<string> colRegionDefect = new List<string>();
                //统计瑕疵个数
                foreach (ChipInfo item in chipInfos_AOI_Probe)
                {
                    if (item.WaferErrorLocaItem.Count > 0)
                    {
                        colRegionDefect.Clear();
                        foreach (string errorItem in item.WaferErrorLocaItem)
                        {
                            InspectDefectInfo inspectDefectInfo = inspectDefectInfos.Find(s => { return s.DefectName == errorItem; });
                            if (inspectDefectInfo != null)
                            {
                                inspectDefectInfo.ItemNum++;
                            }
                            else
                            {
                                inspectDefectInfos.Add(new InspectDefectInfo(errorItem, "意外字符"));
                            }

                            string[] mes = errorItem.Split('&');
                            if (mes.Length == 5)
                            {
                                if (!colRegionDefect.Contains(mes[3]))
                                {
                                    InspectDefectInfo inspectDefectRegionInfo = inspectDefectRegionInfos.Find(s => { return s.DefectName == mes[3]; });
                                    if (inspectDefectRegionInfo != null)
                                    {
                                        colRegionDefect.Add(mes[3]);
                                        inspectDefectRegionInfo.ItemNum++;
                                    }
                                    else
                                    {
                                        colRegionDefect.Add(mes[3]);
                                        inspectDefectRegionInfos.Add(new InspectDefectInfo(errorItem, "意外字符"));
                                        //Log.Error("报表数据:子项瑕疵统计到未记录字符:" + errorItem);
                                    }
                                }

                            }
                            else
                            {
                                inspectDefectRegionInfos.Add(new InspectDefectInfo(errorItem, "意外字符"));
                                //Log.Error("报表数据:子项瑕疵统计到未记录字符:" + errorItem);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("报表数据:统计瑕疵数目出现异常:" + ex.Message);
                Log.Exception(ex);
            }

        }
        /// <summary>
        /// 计算
        /// </summary>
        /// <param name="reportPublicData"></param>
        /// <param name=""></param>
        /// <param name="chipInfos_AOI_Probe"></param>
        private void CalInspectDefectRationNum(List<ChipInfo> chipInfos_AOI_Probe, ref List<InspectDefectInfo> inspectDefectInfos)
        {
            try
            {
                //统计瑕疵个数
                foreach (ChipInfo item in chipInfos_AOI_Probe)
                {
                    string mWaferStatus = item.WaferErrorLoca;
                    if (mWaferStatus != "")
                    {
                        #region 统计方法瑕疵
                        List<InspectDefectInfo> inspectDefectInfo = inspectDefectInfos.FindAll(s => s.DefectNameItem.FirstOrDefault(a => a.Equals(mWaferStatus)) != null);
                        if (inspectDefectInfo != null && inspectDefectInfo.Count > 0)
                        {
                            foreach (var info in inspectDefectInfo)
                            {
                                info.RegionColor = item.NGRegionColor;
                                info.Num++;
                            }

                        }
                        #endregion
                    }
                }

                //List<InspectDefectInfo> DefectInfoRecord = new List<InspectDefectInfo>();
                //统计瑕疵个数
                foreach (ChipInfo item in chipInfos_AOI_Probe)
                {
                    if (item.WaferErrorLocaItem.Count > 0)
                    {
                        //DefectInfoRecord.Clear();
                        foreach (string errorItem in item.WaferErrorLocaItem)
                        {
                            List<InspectDefectInfo> inspectDefectInfo = inspectDefectInfos.FindAll(s => s.DefectNameItem.FirstOrDefault(a => a.Equals(errorItem)) != null);
                            if (inspectDefectInfo != null && inspectDefectInfo.Count > 0)
                            {
                                foreach (var info in inspectDefectInfo)
                                {
                                    info.ItemNum++;
                                    //DefectInfoRecord.Add(info);
                                }

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("报表数据:统计瑕疵数目出现异常:" + ex.Message);
                Log.Exception(ex);
            }

        }


        /// <summary>
        /// 计算合档后数组的瑕疵数目
        /// </summary>
        /// <param name="reportPublicData"></param>
        /// <param name=""></param>
        /// <param name="chipInfos_AOI_Probe"></param>
        private void CalInspectBinNum(List<ChipInfo> chipInfos_AOI_Probe, ref List<InspectDefectInfo> inspectBinInfos)
        {
            //统计瑕疵个数
            foreach (ChipInfo item in chipInfos_AOI_Probe)
            {
                string mWaferStatus = "B" + item.m_Bin.ToString();
                if (mWaferStatus != "B1")
                {
                    if (mWaferStatus != "")
                    {
                        InspectDefectInfo inspectDefectInfo = inspectBinInfos.Find(s => { return s.DefectName.Contains(mWaferStatus); });
                        if (inspectDefectInfo != null)
                        {
                            inspectDefectInfo.RegionColor = item.NGRegionColor;
                            inspectDefectInfo.Num++;
                        }
                        else
                        {
                            inspectBinInfos.Add(new InspectDefectInfo(mWaferStatus, "意外字符"));
                        }

                    }
                }
            }
            foreach (ChipInfo item in chipInfos_AOI_Probe)
            {
                if (item.WaferErrorLocaBin.Count > 0)
                {
                    foreach (string errorItem in item.WaferErrorLocaBin)
                    {
                        InspectDefectInfo inspectDefectInfo = inspectBinInfos.Find(s => { return s.DefectName.Contains(errorItem); });
                        if (inspectDefectInfo != null)
                        {
                            inspectDefectInfo.ItemNum++;
                        }
                        else
                        {
                            inspectBinInfos.Add(new InspectDefectInfo(errorItem, "意外字符"));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 计算合档后数组的瑕疵数目
        /// </summary>
        /// <param name="reportPublicData"></param>
        /// <param name=""></param>
        /// <param name="chipInfos_AOI_Probe"></param>
        private void CalProbeBinNum(List<ChipInfo> chipInfos_Probe, ref List<InspectDefectInfo> inspectBinInfos)
        {
            //统计瑕疵个数
            foreach (ChipInfo item in chipInfos_Probe)
            {
                string mWaferStatus = item.m_Bin.ToString();
                if (mWaferStatus != "")
                {
                    InspectDefectInfo inspectDefectInfo = inspectBinInfos.Find(s => { return s.DefectName.Contains(mWaferStatus); });
                    if (inspectDefectInfo != null)
                    {
                        inspectDefectInfo.RegionColor = item.NGRegionColor;
                        inspectDefectInfo.Num++;
                    }
                    else
                    {
                        InspectDefectInfo infoItem = new InspectDefectInfo(mWaferStatus);
                        infoItem.Num++;
                        inspectBinInfos.Add(infoItem);
                    }

                }
            }
        }
        #endregion

        /// <summary>
        /// 判断是否通过
        /// </summary>
        /// <param name="mes"></param>
        /// <returns></returns>
        protected bool YeildJudge(OutResultFileHelperParam outReportHelperParam,ProbeOutData probeOutData, out string mes)
        {
            mes = "";
            try
            {
                int useNum = 0;
                int passNum = 0;
                string yeildControlNGMes = "";
                foreach (Report.Report reportItem in outReportHelperParam.reports)
                {
                    List<YeildControl> yeildControlsNG = new List<YeildControl>();//卡控的NG项
                    YeildControl reportItemDataNGMax = new YeildControl();
                    if (reportItem.reportParam.isYeildControl)
                    {
                        ReportOutData reportOutData = probeOutData.reportOutDatas.Find(s => { return s.ReportOutNameComponent.Equals(reportItem.ReportNameComponent); });
                        if (reportOutData == null)
                        {
                            mes += "未找到报表" + reportItem.ReportNameComponent + "|卡控失败";
                            continue;
                        }

                        if (reportItem is Report.ScanReport)
                        {
                            foreach (YeildControl yeildItem in reportItem.reportParam.yieldControl)
                            {
                                if (yeildItem.isUsed)
                                {
                                    useNum++;
                                    ReportFontItemData fontItemData = reportOutData.reportFontItemDatas.Find(s => s.HeadText.Equals(yeildItem.JudgeType));
                                    if (fontItemData != null)
                                    {
                                        yeildItem.Value = fontItemData.Value;
                                        if (fontItemData.Value != string.Empty && Regex.IsMatch(fontItemData.Value, @"^[+-]?\d*[.]?\d*$"))
                                        {
                                            double value = Convert.ToDouble(fontItemData.Value);
                                            if (value > yeildItem.ValueMax)
                                            {
                                                mes += yeildItem.JudgeType + "过大:" + value + "-";
                                                yeildControlsNG.Add(yeildItem);
                                            }
                                            else if (value < yeildItem.ValueMin)
                                            {
                                                mes += yeildItem.JudgeType + "过小:" + value + "-";
                                                yeildControlsNG.Add(yeildItem);
                                            }
                                            else
                                            {
                                                if (useNum == 1)
                                                {
                                                    mes += yeildItem.JudgeType + "正常:" + value + "-";
                                                }
                                                passNum++;
                                            }
                                        }
                                        else
                                        {
                                            mes += yeildItem.JudgeType + "无法比较卡控-";
                                        }
                                    }
                                    else
                                    {
                                        ReportItemData reportItemData = reportOutData.reportItemDatas.Find(s => { return s.HeadText.Equals(yeildItem.JudgeType); });
                                        if (reportItemData == null)
                                        {
                                            mes += "未找到该卡控项" + yeildItem.JudgeType + "|卡控失败";
                                        }
                                        else
                                        {
                                            yeildItem.Value = reportItemData.Value;
                                            yeildItem.Unit = reportItemData.Unit;
                                            yeildItem.FloatCount = reportItemData.FloatCount;
                                            if (reportItemData.Value != string.Empty && Regex.IsMatch(reportItemData.Value, @"^[+-]?\d*[.]?\d*$"))
                                            {
                                                double value = Convert.ToDouble(reportItemData.Value);
                                                if (value > yeildItem.ValueMax)
                                                {
                                                    mes += yeildItem.JudgeType + "过大:" + value + "-";
                                                    yeildControlsNG.Add(yeildItem);
                                                }
                                                else if (value < yeildItem.ValueMin)
                                                {
                                                    mes += yeildItem.JudgeType + "过小:" + value + "-";
                                                    yeildControlsNG.Add(yeildItem);
                                                }
                                                else
                                                {
                                                    if (useNum == 1)
                                                    {
                                                        mes += yeildItem.JudgeType + "正常:" + value + "-";
                                                    }
                                                    passNum++;
                                                }
                                            }
                                            else
                                            {
                                                mes += yeildItem.JudgeType + "无法比较卡控-";
                                            }
                                        }

                                    }

                                }


                            }
                        }
                        else
                        {
                            foreach (YeildControl yeildItem in reportItem.reportParam.yieldControl)
                            {
                                if (yeildItem.isUsed)
                                {
                                    useNum++;
                                    ReportItemData reportItemData = reportOutData.reportItemDatas.Find(s => { return s.HeadText.Equals(yeildItem.JudgeType); });
                                    if (reportItemData == null)
                                    {
                                        mes += "未找到该卡控项" + yeildItem.JudgeType + "|卡控失败";
                                    }
                                    else
                                    {
                                        yeildItem.Value = reportItemData.Value;
                                        yeildItem.Unit = reportItemData.Unit;
                                        yeildItem.FloatCount = reportItemData.FloatCount;
                                        if (reportItemData.Value != string.Empty && Regex.IsMatch(reportItemData.Value, @"^[+-]?\d*[.]?\d*$"))
                                        {
                                            double value = Convert.ToDouble(reportItemData.Value);
                                            if (value > yeildItem.ValueMax)
                                            {
                                                mes += yeildItem.JudgeType + "过大:" + value + "-";
                                                yeildControlsNG.Add(yeildItem);
                                            }
                                            else if (value < yeildItem.ValueMin)
                                            {
                                                mes += yeildItem.JudgeType + "过小:" + value + "-";
                                                yeildControlsNG.Add(yeildItem);
                                            }
                                            else
                                            {
                                                if (useNum == 1)
                                                {
                                                    mes += yeildItem.JudgeType + "正常:" + value + "-";
                                                }
                                                passNum++;
                                            }
                                        }
                                        else
                                        {
                                            mes += yeildItem.JudgeType + "无法比较卡控-";
                                        }
                                    }

                                }


                            }
                        }


                    }
                    try
                    {
                        if (yeildControlsNG.Count > 0)
                        {
                            //大概应该要排序两次
                            yeildControlsNG.Sort((x, y) =>
                            {
                                int result1 = 0;
                                uint xPriority = 0;
                                uint yPriority = 0;
                                double Xvalue = 0;
                                xPriority = x.SortPriority;
                                yPriority = y.SortPriority;
                                double.TryParse(x.Value, out Xvalue);
                                double Yvalue = 0;
                                double.TryParse(y.Value, out Yvalue);
                                if (xPriority > yPriority)
                                {
                                    result1 = 1;
                                }
                                else if (xPriority == yPriority)
                                {
                                    if (Xvalue < Yvalue)
                                    {
                                        result1 = 1;//交换位置
                                    }
                                    else
                                    {
                                        result1 = -1;
                                    }
                                }
                                else
                                {
                                    result1 = -1;//位置不变
                                }
                                return result1;
                            });

                            reportItemDataNGMax = yeildControlsNG[0];
                            yeildControlNGMes = reportItemDataNGMax.JudgeType + ":" + reportItemDataNGMax.Value + reportItemDataNGMax.Unit;
                        }
                        ReportItemModel reportItemModelNGMax = reportItem.reportDataCols.FirstOrDefault(s => s.DataComponent.Contains(PublicReportData.判断NG值最大项.ToString()));
                        if (reportItemModelNGMax != null)
                        {
                            //string 
                            ReportOutData reportOutData = probeOutData.reportOutDatas.Find(s => { return s.ReportOutNameComponent.Equals(reportItem.ReportNameComponent); });
                            if (reportOutData != null)
                            {
                                ReportItemData reportItemData = reportOutData.reportItemDatas.Find(s => { return s.HeadText.Equals(reportItemModelNGMax.HeadText); });
                                if (reportItemData != null)
                                {
                                    reportItemData.Value = yeildControlNGMes;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }


                if (useNum == 0)
                {
                    mes += "未选择卡控报表，卡控失败";
                }
                foreach (Report.Report reportItem in outReportHelperParam.reports)
                {
                    ReportItemModel reportItemModel = reportItem.reportDataCols.FirstOrDefault(s => s.DataComponent.Contains(PublicReportData.判断日志.ToString()));
                    if (reportItemModel != null)
                    {
                        ReportOutData reportOutData = probeOutData.reportOutDatas.Find(s => { return s.ReportOutNameComponent.Equals(reportItem.ReportNameComponent); });
                        if (reportOutData != null)
                        {
                            ReportItemData reportItemData = reportOutData.reportItemDatas.Find(s => { return s.HeadText.Equals(reportItemModel.HeadText); });
                            if (reportItemData != null)
                            {
                                reportItemData.Value = mes;
                            }
                        }
                    }
                }
                bool result = false;
                if (useNum == 0)
                {
                    result = false;
                }
                if (useNum == passNum)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
                foreach (Report.Report reportItem in outReportHelperParam.reports)
                {
                    ReportItemModel reportItemModel = reportItem.reportDataCols.FirstOrDefault(s => s.DataComponent.Contains(PublicReportData.判断结果.ToString()));
                    if (reportItemModel != null)
                    {
                        ReportOutData reportOutData = probeOutData.reportOutDatas.Find(s => { return s.ReportOutNameComponent.Equals(reportItem.ReportNameComponent); });
                        if (reportOutData != null)
                        {
                            ReportItemData reportItemData = reportOutData.reportItemDatas.Find(s => { return s.HeadText.Equals(reportItemModel.HeadText); });
                            if (reportItemData != null)
                            {
                                reportItemData.Value = result == true ? "OK" : "NG";
                            }
                        }
                    }
                }
                return result;

            }
            catch (Exception ex)
            {
                Log.Info("报表判断检测结果异常");
                Log.Exception(ex);
                return false;
            }
        }

        protected bool StatisticReport(OutResultFileHelperParam outReportHelperParam,ProbeOutData probeOutData, out string mes)
        {
            mes = "";
            try
            {
                int useNum = 0;
                int passNum = 0;
                foreach (Report.Report reportItem in outReportHelperParam.reports)
                {
                    ReportOutData reportOutData = probeOutData.reportOutDatas.Find(s => { return s.ReportOutNameComponent.Equals(reportItem.ReportNameComponent); });
                    if (reportOutData == null)
                    {
                        //mes += "未找到报表" + reportItem.ReportNameComponent + "|卡控失败";
                        continue;
                    }
                    List<ReportItemData> reportItemStatistics = new List<ReportItemData>();
                    foreach (StatisticControl Item in reportItem.reportParam.statisticControl)
                    {
                        if (Item.IsUse)
                        {
                            useNum++;
                            ReportItemData reportItemData = reportOutData.reportItemDatas.Find(s => { return s.HeadText.Equals(Item.JudgeType); });
                            if (reportItemData == null)
                            {
                                continue;
                            }
                            else
                            {
                                reportItemStatistics.Add(reportItemData);
                            }
                        }
                    }
                    ReportItemData reportItemDataNGMax = null;
                    if (reportItemStatistics.Count > 0)
                    {
                        try
                        {
                            reportItemStatistics.Sort((x, y) =>
                            {
                                double Xvalue = 0;
                                double.TryParse(x.Value, out Xvalue);
                                double Yvalue = 0;
                                double.TryParse(y.Value, out Yvalue);
                                int result = 0;
                                if (Xvalue < Yvalue)
                                {
                                    result = 1;//交换位置
                                }
                                else
                                {
                                    result = -1;
                                }
                                return result;
                            });
                        }
                        catch (Exception ex)
                        {

                        }
                        reportItemDataNGMax = reportItemStatistics[0];
                        mes = reportItemDataNGMax.HeadText + ":" + reportItemDataNGMax.Value + reportItemDataNGMax.Unit;
                    }
                    ReportItemModel reportItemModel = reportItem.reportDataCols.FirstOrDefault(s => s.DataComponent.Contains(PublicReportData.统计异常最大值项.ToString()));
                    if (reportItemModel != null)
                    {
                        ReportOutData reportOutDataNGMax = probeOutData.reportOutDatas.Find(s => { return s.ReportOutNameComponent.Equals(reportItem.ReportNameComponent); });
                        if (reportOutDataNGMax != null)
                        {
                            ReportItemData reportItemData = reportOutDataNGMax.reportItemDatas.Find(s => { return s.HeadText.Equals(reportItemModel.HeadText); });
                            if (reportItemData != null)
                            {
                                reportItemData.Value = mes;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        protected void OutResultFile(ProbeOutData combineOutData, ChipInfoCol finshChipInfo, string fileDir, string fileColDir = null)
        {
            #region 生成点测文件

            if (!Directory.Exists(fileDir + "\\Probe\\"))
            {
                Directory.CreateDirectory(fileDir + "\\Probe\\");
            }

            if (!File.Exists(fileDir + "\\Probe\\" + combineOutData.ProbeOutName))
            {
                using (File.Create(fileDir + "\\Probe\\" + combineOutData.ProbeOutName)) { }
            }
            if (combineOutData is CombineProbeOutData)
            {
                CombineProbeOutData probeOutData = combineOutData as CombineProbeOutData;
                using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Probe\\" + combineOutData.ProbeOutName, false, Encoding.Default))
                {
                    //先写点测的头文件，然后再写数据
                    for (int i = 0; i < probeOutData.ProbeFileOutData.Count; i++)
                    {
                        string data = probeOutData.ProbeFileOutData[i];
                        fileWriter.WriteLine(data);
                    }
                    fileWriter.Flush();
                    fileWriter.Close();
                }

            }
            else if (combineOutData is NoCombineProbeOutData)
            {
                NoCombineProbeOutData NoCombineProbeOutData = combineOutData as NoCombineProbeOutData;

                StringBuilder str_ProreportHead = new StringBuilder();

                using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Probe\\" + NoCombineProbeOutData.ProbeOutName, false, Encoding.Default))
                {
                    foreach (ProbeFontItemData item in NoCombineProbeOutData.probeFontItemDatas)
                    {
                        if (item.HeadText != string.Empty)
                        {
                            fileWriter.WriteLine(item.HeadText + item.SplitSymbol + item.Value);
                        }
                        else
                        {
                            fileWriter.WriteLine("");
                        }

                    }
                    int index = 1;
                    foreach (ProbeItemData item in NoCombineProbeOutData.probeItemDatas)
                    {
                        if (item.HeadText!=string.Empty)
                        {
                            if (index == 1)
                            {
                                str_ProreportHead.Append(item.HeadText);
                            }
                            else
                            {
                                if (item.HeadText != string.Empty)
                                {
                                    str_ProreportHead.Append("," + item.HeadText);
                                }
                            }
                            index++;
                        }
                    }
                    if (str_ProreportHead.ToString()!=string.Empty)
                    {
                        fileWriter.WriteLine(str_ProreportHead.ToString());
                    }
                  
                    //先写点测的头文件，然后再写数据
                    for (int i = 0; i < NoCombineProbeOutData.ProbeFileOutData.Count; i++)
                    {
                        string data = NoCombineProbeOutData.ProbeFileOutData[i];
                        fileWriter.WriteLine(data);
                    }
                    fileWriter.Flush();
                    fileWriter.Close();
                }
            }
            else if (combineOutData is CombineSelfOutData)
            {
                CombineSelfOutData CombineSelfProbeOutData = combineOutData as CombineSelfOutData;
                StringBuilder str_ProreportHead = new StringBuilder();
                using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Probe\\" + CombineSelfProbeOutData.ProbeOutName, false, Encoding.Default))
                {
                    foreach (ProbeFontItemData item in CombineSelfProbeOutData.probeFontItemDatas)
                    {
                        if (item.HeadText != string.Empty)
                        {
                            fileWriter.WriteLine(item.HeadText + item.SplitSymbol + item.Value);
                        }
                        else
                        {
                            fileWriter.WriteLine("");
                        }

                    }
                    int index = 1;
                    foreach (ProbeItemData item in CombineSelfProbeOutData.probeItemDatas)
                    {
                        if (index == 1)
                        {
                            str_ProreportHead.Append(item.HeadText);
                        }
                        else
                        {
                            if (item.HeadText != string.Empty)
                            {
                                str_ProreportHead.Append("," + item.HeadText);
                            }
                        }

                        index++;
                    }
                    fileWriter.WriteLine(str_ProreportHead.ToString());
                    //先写点测的头文件，然后再写数据
                    for (int i = 0; i < CombineSelfProbeOutData.ProbeFileOutData.Count; i++)
                    {
                        string data = CombineSelfProbeOutData.ProbeFileOutData[i];
                        fileWriter.WriteLine(data);
                    }
                    fileWriter.Flush();
                    fileWriter.Close();
                }
            }
            combineOutData.ProbeOutBaseFilePath = fileDir + "\\Probe\\" + combineOutData.ProbeOutName;//这里是点测本地路径？？sunDH


            #endregion
            #region 生成报表文件
            if (!Directory.Exists(fileDir + "\\Report\\"))
            {
                Directory.CreateDirectory(fileDir + "\\Report\\");
            }
            foreach (ReportOutData reportOutData in combineOutData.reportOutDatas)
            {
                if (reportOutData.isOutFile)
                {
                    if (reportOutData.OutScanReport)
                    {
                        List<string> writeMes = new List<string>();

                        foreach (var item in reportOutData.reportFontItemDatas)
                        {
                            writeMes.Add(item.GenSanMes());
                        }
                        string headText = "";
                        for (int i = 0; i < reportOutData.reportDataHeadTextDatas.Count; i++)
                        {
                            if (i != 0)
                            {
                                headText += ",";
                            }
                            headText += reportOutData.reportDataHeadTextDatas[i].HeadText;
                        }
                        writeMes.Add(headText);

                        for (int i = 0; i < reportOutData.reportItemDatas.Count; i++)
                        {
                            writeMes.Add(reportOutData.reportItemDatas[i].GenMes(reportOutData.reportDataHeadTextDatas));
                        }
                        using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Report\\" + reportOutData.ReportOutName, false, Encoding.Default))
                        {

                            foreach (string item in writeMes)
                            {
                                fileWriter.WriteLine(item);
                            }
                            fileWriter.Flush();
                            fileWriter.Close();
                        }
                    }
                    else
                    {
                        StringBuilder str_reportHead = new StringBuilder();
                        StringBuilder str_reportData = new StringBuilder();
                        switch (reportOutData.ReportWriteType)
                        {
                            case Report.ReportWriteType.横向:
                                {
                                    for (int i = 0; i < reportOutData.reportItemDatas.Count; i++)
                                    {

                                        if (reportOutData.reportItemDatas[i].IsOut)
                                        {
                                            try
                                            {
                                                if (i == reportOutData.reportItemDatas.Count - 1)
                                                {
                                                    str_reportHead.Append(reportOutData.reportItemDatas[i].HeadText + reportOutData.reportItemDatas[i].SpiltSymbol);
                                                    if (Regex.IsMatch(reportOutData.reportItemDatas[i].Value, @"^[+-]?\d*[.]?\d*$") && reportOutData.reportItemDatas[i].Value != string.Empty)
                                                    {
                                                        reportOutData.reportItemDatas[i].Value = Convert.ToDouble(reportOutData.reportItemDatas[i].Value).ToString("f" + reportOutData.reportItemDatas[i].FloatCount);
                                                        str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit);
                                                    }
                                                    else
                                                    {
                                                        str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit);
                                                    }
                                                }
                                                else
                                                {
                                                    str_reportHead.Append(reportOutData.reportItemDatas[i].HeadText + "," + reportOutData.reportItemDatas[i].SpiltSymbol);
                                                    if (Regex.IsMatch(reportOutData.reportItemDatas[i].Value, @"^[+-]?\d*[.]?\d*$") && reportOutData.reportItemDatas[i].Value != string.Empty)
                                                    {
                                                        reportOutData.reportItemDatas[i].Value = Convert.ToDouble(reportOutData.reportItemDatas[i].Value).ToString("f" + reportOutData.reportItemDatas[i].FloatCount);
                                                        str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit + ",");
                                                    }
                                                    else
                                                    {
                                                        str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit + ",");
                                                    }
                                                }

                                            }
                                            catch (Exception ex)
                                            {
                                                Log.Error("报表输出::报表数据统计转换小数点出现异常:请检查配置内容" + reportOutData.reportItemDatas[i].HeadText + "||结果:" + reportOutData.reportItemDatas[i].Value);
                                                Log.Error(ex.Message);
                                                reportOutData.reportItemDatas[i].Value = "Error";
                                            }

                                        }
                                    }
                                    reportOutData.reportOutHeadData = str_reportHead.ToString();
                                    reportOutData.reportOutValueData = str_reportData.ToString();

                                    using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Report\\" + reportOutData.ReportOutName, false, Encoding.Default))
                                    {
                                        //写入标题
                                        fileWriter.WriteLine(reportOutData.reportOutHeadData);
                                        //数据写入
                                        fileWriter.WriteLine(reportOutData.reportOutValueData);
                                        fileWriter.Flush();
                                        fileWriter.Close();
                                    }

                                }
                                break;
                            case Report.ReportWriteType.竖向:
                                {
                                    using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Report\\" + reportOutData.ReportOutName, false, Encoding.Default))
                                    {
                                        int m = 0;
                                        foreach (var item in reportOutData.reportItemDatas)
                                        {
                                            str_reportHead.Append(item.HeadText + item.SpiltSymbol);
                                            if (item.FloatCount > 0 && item.Value != string.Empty && Regex.IsMatch(item.Value, @"^[+-]?\d*[.]?\d*$"))
                                            {
                                                item.Value = Convert.ToDouble(item.Value).ToString("f" + item.FloatCount);
                                                str_reportHead.Append(item.Value + item.Unit);
                                            }
                                            else
                                            {
                                                str_reportHead.Append(item.Value + item.Unit);
                                            }
                                            reportOutData.reportOutHeadData = str_reportHead.ToString();
                                            fileWriter.WriteLine(reportOutData.reportOutHeadData);
                                            str_reportHead.Clear();
                                            m++;
                                        }

                                        fileWriter.Flush();
                                        fileWriter.Close();
                                    }




                                }
                                break;
                            default:
                                break;
                        }
                    }

                }
                reportOutData.ReportOutBaseFilePath = fileDir + "\\Report\\" + reportOutData.ReportOutName;
            }

            #endregion
            #region 移动至统一文件夹
            if (fileColDir != null)
            {
                //复制报表文件至本地OK路径
                #region 复制点测文件
                if (File.Exists(combineOutData.ProbeOutBaseFilePath))
                {
                    if (!Directory.Exists(fileColDir))
                    {
                        Directory.CreateDirectory(fileColDir);
                    }
                    using (File.Create(fileColDir + "\\ProbeFlag" + combineOutData.ProbeOutName)) { }
                    File.Copy(combineOutData.ProbeOutBaseFilePath, fileColDir + "\\ProbeFlag" + combineOutData.ProbeOutName, true);
                }
                #endregion
                int index = 1;
                foreach (ReportOutData item in combineOutData.reportOutDatas)
                {
                    if (File.Exists(item.ReportOutBaseFilePath))
                    {
                        if (!Directory.Exists(fileColDir))
                        {
                            Directory.CreateDirectory(fileColDir);
                        }
                        if (item.OutScanReport)
                        {
                            using (File.Create(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName)) { }
                            File.Copy(item.ReportOutBaseFilePath, fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true);
                        }
                        else
                        {
                            if (item.isSaveOnSameFile)
                            {
                                string HeadTextdata = "";
                                string Valuedata = "";
                                using (StreamReader sr = new StreamReader(item.ReportOutBaseFilePath, Encoding.Default))
                                {
                                    HeadTextdata = sr.ReadLine();//读标题
                                    Valuedata = sr.ReadLine();//数据
                                    sr.Close();
                                }
                                if (File.Exists(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName))
                                {
                                    using (StreamWriter sw = new StreamWriter(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true, Encoding.Default))
                                    {
                                        sw.WriteLine(Valuedata);
                                        sw.Flush();
                                        sw.Close();
                                    }
                                }
                                else
                                {
                                    using (StreamWriter sw = new StreamWriter(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true, Encoding.Default))
                                    {
                                        sw.WriteLine(HeadTextdata);
                                        sw.WriteLine(Valuedata);
                                        sw.Flush();
                                        sw.Close();
                                    }
                                }
                            }
                            else
                            {
                                using (File.Create(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName)) { }
                                File.Copy(item.ReportOutBaseFilePath, fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true);
                            }
                        }

                    }
                    index++;
                }
            }
            #endregion
        }

        protected void UpdatePublicData(List<publicReportNeedData> ReportNeedData, ProbeOutData CombineOutData)
        {
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.多档合NG数.ToString(), CombineOutData.combineResultData.子项合档NG数));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.来源总数.ToString(), CombineOutData.combineResultData.来源总数));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.来源OK数.ToString(), CombineOutData.combineResultData.来源OK数));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.来源NG数.ToString(), CombineOutData.combineResultData.来源NG数));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.合档后总数.ToString(), CombineOutData.combineResultData.合档后总数));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.合档后总数_含空洞.ToString(), CombineOutData.combineResultData.合档后总数_含空洞));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.来源OK检测OK数.ToString(), CombineOutData.combineResultData.来源OK_AOIOK));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.来源OK检测NG数.ToString(), CombineOutData.combineResultData.来源OK_AOING));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.来源NG检测OK数.ToString(), CombineOutData.combineResultData.来源NG_AOIOK));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.来源NG检测NG数.ToString(), CombineOutData.combineResultData.来源NG_AOING));

            ReportNeedData.Add(new publicReportNeedData(PublicReportData.合档后良率.ToString(), ((double)CombineOutData.combineResultData.来源OK_AOIOK / CombineOutData.combineResultData.来源OK数 * 100).ToString("f4")));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.合档后不良率.ToString(), ((double)CombineOutData.combineResultData.来源OK_AOING / CombineOutData.combineResultData.来源OK数 * 100).ToString("f4")));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.空洞数.ToString(), CombineOutData.combineResultData.空洞数));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.来源NG空洞数.ToString(), CombineOutData.combineResultData.来源NG空洞数));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.改膜留Bin数.ToString(), CombineOutData.combineResultData.改膜留Bin数));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.来源改Bin数.ToString(), CombineOutData.combineResultData.来源改Bin数));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.AOI改Bin数.ToString(), CombineOutData.combineResultData.AOI改Bin数));

            ReportNeedData.Add(new publicReportNeedData(PublicReportData.合档离散后OK数.ToString(), CombineOutData.combineResultData.合档离散后OK数));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.合档离散后NG数.ToString(), CombineOutData.combineResultData.合档离散后NG数));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.合档离散后总数.ToString(), CombineOutData.combineResultData.合档离散后总数));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.合档离散后良率.ToString(), ((double)CombineOutData.combineResultData.合档离散后OK数 / CombineOutData.combineResultData.合档离散后总数 * 100).ToString("f4")));

            ReportNeedData.Add(new publicReportNeedData(PublicReportData.基准坐标Row.ToString(), CombineOutData.combineResultData.OriBaseRow));
            ReportNeedData.Add(new publicReportNeedData(PublicReportData.基准坐标Col.ToString(), CombineOutData.combineResultData.OriBaseCol));
          
            
        }

        protected void CalChipInfoData(List<ChipInfo> chipInfos, ProbeOutData CombineOutData)
        {
            foreach (ChipInfo item in chipInfos)
            {
                if (item.m_Bin != 1)
                {
                    CombineOutData.combineResultData.合档离散后NG数++;
                }
                else
                {
                    CombineOutData.combineResultData.合档离散后OK数++;
                }
                CombineOutData.combineResultData.合档离散后总数++;
            }
        }



        /// <summary>
        /// 查看有无检测优先级判断失败的晶粒
        /// </summary>
        /// <param name="publicReportNeedDatas"></param>
        /// <param name="inspectList"></param>
        /// <returns></returns>
        protected bool MethPriorityCollect(ref List<publicReportNeedData> publicReportNeedDatas, List<ChipInfo> inspectList, ProbeOutData combineProbeOutData)
        {
            try
            {
                foreach (ChipInfo item in inspectList)
                {
                    if (item.WaferErrorLoca.Contains("Error&"))
                    {
                        combineProbeOutData.combineResultData.优先级判定失败数++;
                    }
                }

                publicReportNeedDatas.Add(new publicReportNeedData(PublicReportData.优先级判定失败数.ToString(), combineProbeOutData.combineResultData.优先级判定失败数));
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
    public class ResultData
    {
        public int OriBaseRow = -9999;
        public int OriBaseCol = -9999;

        public double 子项合档NG数 = 0;

        public double 来源总数 = 0;
        public double 来源OK数 = 0;
        public double 来源NG数 = 0;

        public double AOI总数 = 0;
        public double AOING数 = 0;
        public double AOIOK数 = 0;

        public double 合档后总数 = 0;
        public double 合档后总数_含空洞 = 0;
        public double 空洞数 = 0;

        public double 合档离散后总数 = 0;
        public double 合档离散后OK数 = 0;
        public double 合档离散后NG数 = 0;

        public double 来源OK_AOING = 0;
        public double 来源OK_AOIOK = 0;
        public double 来源NG_AOIOK = 0;
        public double 来源NG_AOING = 0;
        public double 来源NG空洞数 = 0;

        public double 改膜留Bin数 = 0;
        public double AOI超限数 = 0;
        public double AOI改Bin数 = 0;
        public double 来源改Bin数 = 0;
        public double 优先级判定失败数 = 0;
    
    }
    public class ChipBinRecord
    {
        public ChipBinRecord(string bin, int num)
        {
            Bin = bin;
            Num = num;
        }
        public string Bin;
        public int Num;
        public double Ration;
        public void CalRation(double num)
        {
            Ration = (Num / num) * 100;
        }
    }
    public enum CombineMode
    {
        空洞点,
        边缘与空洞,
    }



    public class CombineParam
    {

    }

 


    public class ProbeFileParam
    {
        public bool IsOutFile = false;
      
    }

    public class ProbeSpecialBinChange
    {
        [CategoryAttribute("合档"), DisplayName("来源Bin")]
        public string SpecialBin { get; set; } = "100";

        [CategoryAttribute("合档"), DisplayName("重设Bin")]
        public string ResetBin { get; set; } = "100";
       
    }

    public enum MapFixDataType
    {
        FormatJC,
        FormatCCC,
        FormatYT,
        FormatSA,
    }
}
