using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using DataStructure;
using System.ComponentModel;
using DataStructureBase;
using LogNetD;


namespace OutReportManager
{
    public enum RateStatus
    {
        OK,
        NG
    }
    public enum PublicReportData
    {
        产品ID,
        镭刻ID,
        产品批号_料盒ID,
        芯片刻号,
        站点,
        工序,
        层号,
        产品型号,
        配方名称,
        操作员名称,
        机台编号,
        班次符8_20_20_8,
        判断结果,
        判断日志,
        判断NG值最大项,
        统计异常最大值项,

        检测开始时间_年月日时分秒,
        检测开始时间_日月年时分秒,
        检测开始时间年月日时分秒,
        检测开始时间_年月日时分,
        检测开始时间_年月日,
        检测开始时间_年月日_横杠,
        检测开始时间_年月日_格式1,
        检测开始时间_年月,
        检测开始时间_时分秒,

        检测结束时间_年月日时分秒,
        检测结束时间_日月年时分秒,
        检测结束时间年月日时分秒,
        检测结束时间_年月日时分,
        检测结束时间_年月,
        检测结束时间_年月日,
        检测结束时间_年月日_横杠,
        检测结束时间_年月日_格式1,
        检测结束时间_时分秒,

        运行时间,
        运行时间_分秒毫秒,
        运行时间_标准式,

        载台开始时间_年月日时分秒,
        载台结束时间_年月日时分秒,
        载台运转时间,

        空洞数,
        来源NG空洞数,
        检测总数,
        检测OK数,
        检测NG数,
        检测良率,

        正面检测总数,
        正面检测OK数,
        正面检测NG数,
        正检良率,

        背面检测总数,
        背面检测OK数,
        背面检测NG数,
        背检良率,

        来源总数,
        来源OK数,
        来源NG数,
        合档后总数,
        合档后总数_含空洞,
        合档后良率,
        合档后不良率,

        合档离散后总数,
        合档离散后OK数,
        合档离散后NG数,
        合档离散后良率,

        来源OK检测NG数,
        来源OK检测OK数,
        来源NG检测NG数,
        来源NG检测OK数,
        改膜留Bin数,
        扩膜率,
        晶圆衬底角度差,
        理论颗粒数,

        AOI改Bin数,
        来源改Bin数,
        档案空AOI不为空数,
        优先级判定失败数,

        基准坐标Row,
        基准坐标Col,
        多档合NG数,
        结果内缩晶粒数,
        结果内缩后剩余OK数,
    }
    public enum PublicProbeData
    {
        输出序号,
        行坐标Y,
        列坐标X,
        机械行坐标Y,
        机械列坐标X,
        Bin值,
        NG类型,
        NG颜色,
    }
    public enum OutReportMes
    {
        读取成功,
        读取测试档文件失败,
        没有找到测试档文件,
        读取来源档发现数据有错误,
        读取测试档文件异常,
        读取测试档数据异常,
        列表数据转换二维数据失败,
        读取来源档发现标题行内容有差异,
    }
    public enum ScanDefectData
    {
       
        优先NG数,
        优先NG率,
        瑕疵NG数,
        瑕疵NG率,


        名称,//名称最后
    }

    /// <summary>
    /// 报表卡控项
    /// </summary>
    public class YeildControl
    {
        public bool isUsed { get; set; }
        public string JudgeType { get; set; }
        public double ValueMin { get; set; }
        public double ValueMax { get; set; }
        public uint SortPriority { get; set; } = 2;
        public string Value;
        public string Unit;
        public int FloatCount;
    }
    /// <summary>
    /// 报表统计项
    /// </summary>
    public class StatisticControl
    {
        public bool IsUse { get; set; }
        public string JudgeType { get; set; }
        public string Value;
    }
    public class OutResultFileHelper
    {
        public OutResultFileHelper()
        {

        }
        /// <summary>
        /// 报表输出对象
        /// </summary>
        /// <param name="fileDir">报表输出参数文件_文件夹路径</param>
        /// <param name="recipeName">配方名</param>
        public OutResultFileHelper(string fileDir)
        {
            ParamFileDir = fileDir + "\\" ;
           // RecipeName = recipeName;
            ParamFilePath = ParamFileDir + "\\" + ParamFileName;
          
            InitParam();
        }

        /// <summary>
        /// 参数文件名
        /// </summary>
        public string ParamFileName { get; set; } = "OutReportParamFile.xml";
        /// <summary>
        /// 当前参数配方
        /// </summary>
        public string RecipeName { get; set; } = "";
        /// <summary>
        /// 参数文件路径
        /// </summary>
        private string ParamFilePath;
        /// <summary>
        /// 参数文件文件夹
        /// </summary>
        private string ParamFileDir = AppDomain.CurrentDomain.BaseDirectory + "\\" + "OutReportHelper" + "\\";
        /// <summary>
        /// 参数文件
        /// </summary>
        public OutResultFileHelperParam outReportHelperParam = new OutResultFileHelperParam();


        //Mode = 1为抽检模式
        public bool OutNeedFile(ResultDispInfo resultDispInfo, ChipInfoCol stFinshChipInfo, string fileBaseDir,
                             out OutResultFileDatas outResultFileDatas, ProbeFile.RecipeCombineFileParam RecipeCombineFileParam,out string mes, string fileColDir = null, bool fastMode = false)
        {
            mes = "";
            outResultFileDatas = new OutResultFileDatas();
            outResultFileDatas.probeOutDatas = new List<ProbeOutData>();
            resultDispInfo.ReportDataColType = (int)outReportHelperParam.eReportDataColType;

            foreach (ProbeFile.ProbeFile item in outReportHelperParam.probeFiles)
            {
                ProbeOutData outdata = new ProbeOutData();
                if (!item.OutCombineResult(outReportHelperParam, fileBaseDir, stFinshChipInfo, resultDispInfo, out outdata,out mes, RecipeCombineFileParam, fileColDir, fastMode))
                {
                    return false;
                }
                outResultFileDatas.probeOutDatas.Add(outdata);

            }


            return true;
        }
        public void OutNeedMeasureFile(ref ResultDispInfo resultDispInfo, List<CMeasureItemResultData> resultData, List<CryMeasureResult> cryResultData, string fileBaseDir,
                                         out OutResultFileDatas outResultFileDatas, string fileColDir = null)
        {
            outResultFileDatas = new OutResultFileDatas ();
            outResultFileDatas.probeOutDatas = new List<ProbeOutData> ();
            int index = 1;
            foreach (var item in outReportHelperParam.measureFiles)
            {
                Measure.SelfMeasureOutData combineSelfOutData = new Measure.SelfMeasureOutData (item.Name);
                //点测文件的操作类，使用内部的合档操作函数,把原始档案转换成二维数组
                Measure.MeasureReportFile comSelfFile = item as Measure.MeasureReportFile;

                combineSelfOutData.IsOutFile = comSelfFile.measureFileParam.IsOutFile;
                combineSelfOutData.isSaveTheSameFile = comSelfFile.measureFileParam.IsTheSameFile;
             

                comSelfFile.CalData (resultDispInfo.publicReportNeedDatas, resultData, cryResultData,ref combineSelfOutData);
                //是否要进行卡控?

                OutMeasureResultFile(index, combineSelfOutData, resultData, RateStatus.OK, outReportHelperParam.IsUpLoad, fileBaseDir, fileColDir);
                outResultFileDatas.probeOutDatas.Add (combineSelfOutData);
                index++;
            }

            return;
        }
        //public void OutNeedSubStationMeasureFile(ref ResultDispInfo resultDispInfo, List<CryMeasureResult> cryResultData, string fileBaseDir,
        //                              out OutResultFileDatas outResultFileDatas, string fileColDir = null)
        //{
        //    outResultFileDatas = new OutResultFileDatas();
        //    outResultFileDatas.probeOutDatas = new List<ProbeOutData>();
        //    int index = 1;
        //    foreach (var item in outReportHelperParam.measureFiles)
        //    {
        //        Measure.SelfMeasureOutData combineSelfOutData = new Measure.SelfMeasureOutData(item.Name);
        //        //点测文件的操作类，使用内部的合档操作函数,把原始档案转换成二维数组
        //        Measure.MeasureReportFile comSelfFile = item as Measure.MeasureReportFile;

        //        combineSelfOutData.IsOutFile = comSelfFile.measureFileParam.IsOutFile;
        //        combineSelfOutData.isSaveTheSameFile = comSelfFile.measureFileParam.IsTheSameFile;


        //        comSelfFile.CalData(resultDispInfo.publicReportNeedDatas, resultData, cryResultData, ref combineSelfOutData);
        //        //是否要进行卡控?

        //        OutMeasureResultFile(index, combineSelfOutData, resultData, RateStatus.OK, outReportHelperParam.IsUpLoad, fileBaseDir, fileColDir);
        //        outResultFileDatas.probeOutDatas.Add(combineSelfOutData);
        //        index++;
        //    }

        //    return;
        //}
        //public void SimpleCombine(ref ResultDispInfo resultDispInfo, ChipInfoCol stFinshChipInfo, string fileBaseDir, out OutResultFileDatas outResultFileDatas, string fileColDir = null)
        //{
        //    outResultFileDatas = new OutResultFileDatas();
        //    outResultFileDatas.probeOutDatas = new List<ProbeOutData>();
        //    resultDispInfo.ReportDataColType = (int)outReportHelperParam.eReportDataColType;

        //    foreach (ProbeFile.ProbeFile item in outReportHelperParam.probeFiles)
        //    {
        //        if (item is ProbeFile.ComBineProbeFile)
        //        {
        //            //判断是否为点测合档
        //            #region 来源档合档
        //            CombineProbeOutData combineProbeOutData = new CombineProbeOutData(item.Name);

        //            ProbeFile.ComBineProbeFile comBineProbeFile = item as ProbeFile.ComBineProbeFile;


        //            #region 单份
        //            if (comBineProbeFile.ReadfFile(fileBaseDir + "\\OriProbeFile\\", stFinshChipInfo, combineProbeOutData) != OutReportMes.读取成功)
        //            {
        //                Log.Error("读取来源档失败");
        //                return;
        //            }
        //            #endregion

        //            if (!comBineProbeFile.SimpleCombinesNew(ref resultDispInfo.publicReportNeedDatas, stFinshChipInfo, combineProbeOutData))
        //            {
        //                resultDispInfo.JudgeMes = "来源档合档失败";
        //                return;
        //            }

        //            if (resultDispInfo.YeildState)
        //            {
        //                //报表输出
        //                OutResultFile(combineProbeOutData, stFinshChipInfo, RateStatus.OK, outReportHelperParam.IsUpLoad, fileBaseDir, fileColDir);
        //            }
        //            else
        //            {
        //                //报表输出,不上传
        //                OutResultFile(combineProbeOutData, stFinshChipInfo, RateStatus.NG, false, fileBaseDir, fileColDir);
        //            }
        //            outResultFileDatas.probeOutDatas.Add(combineProbeOutData);
        //            #endregion
        //        }

        //    }

        //    return;
        //}






        #region 数据统计



        ///// <summary>
        ///// 抽检报表数据统计
        ///// </summary>
        ///// <param name="resultDispInfo"></param>
        ///// <param name="chipInfoCol"></param>
        ///// <param name="probeOutData"></param>
        ///// <returns></returns>
        //public bool UpdateReportDataSpotCheck(ResultDispInfo resultDispInfo, ChipInfoCol chipInfoCol, ProbeOutData probeOutData)
        //{
        //    try
        //    {
        //        foreach (string item in outReportHelperParam.BList_InspectMethTypes)
        //        {
        //            resultDispInfo.AOIInspectDefectInfos.Add(new InspectDefectInfo(item));
        //            resultDispInfo.CombineInspectDefectInfos.Add(new InspectDefectInfo(item));
        //            resultDispInfo.CombineFilterInspectDefectInfos.Add(new InspectDefectInfo(item));
        //            resultDispInfo.CombineWithOriInspectDefectInfos.Add(new InspectDefectInfo(item));
        //            resultDispInfo.CombineOKInspectDefectInfos.Add(new InspectDefectInfo(item));
        //        }
        //        foreach (string item in outReportHelperParam.List_InspectMethSingleBin)
        //        {
        //            resultDispInfo.AOIInspectBinInfos.Add(new InspectDefectInfo("B" + item));
        //            resultDispInfo.CombineInspectBinInfos.Add(new InspectDefectInfo("B" + item));
        //            resultDispInfo.CombineFilterInspectBinInfos.Add(new InspectDefectInfo("B" + item));
        //            resultDispInfo.CombineWithOriInspectBinInfos.Add(new InspectDefectInfo("B" + item));
        //            resultDispInfo.CombineOKInspectBinInfos.Add(new InspectDefectInfo("B" + item));
        //        }

        //        //统计瑕疵的数量
        //        if (chipInfoCol.list_InspectedChipInfo != null)
        //        {
        //            CalInspectDefectNum(chipInfoCol.list_InspectedChipInfo, ref resultDispInfo.AOIInspectDefectInfos,ref resultDispInfo.AOIInspectDefectRegionInfos);
        //            CalInspectBinNum(chipInfoCol.list_InspectedChipInfo, ref resultDispInfo.AOIInspectBinInfos);
        //        }

        //        if (chipInfoCol.list_OriOKAOINGChipInfo != null)
        //        {
        //            CalInspectDefectNum(chipInfoCol.list_OriOKAOINGChipInfo, ref resultDispInfo.CombineInspectDefectInfos,ref resultDispInfo.CombineInspectDefectRegionInfos);
        //            CalInspectBinNum(chipInfoCol.list_OriOKAOINGChipInfo, ref resultDispInfo.CombineInspectBinInfos);
        //        }
        //        if (chipInfoCol.list_CombineOKFilerChipInfp != null)
        //        {
        //            CalInspectDefectNum(chipInfoCol.list_CombineOKFilerChipInfp, ref resultDispInfo.CombineFilterInspectDefectInfos, ref resultDispInfo.CombineFilterInspectDefectRegionInfos);
        //            CalInspectBinNum(chipInfoCol.list_CombineOKFilerChipInfp, ref resultDispInfo.CombineFilterInspectBinInfos);
        //        }
        //        if (chipInfoCol.list_AOINGInOriChipInfo != null)
        //        {
        //            CalInspectDefectNum(chipInfoCol.list_AOINGInOriChipInfo, ref resultDispInfo.CombineWithOriInspectDefectInfos,ref resultDispInfo.CombineWithOriInspectDefectRegionInfos);
        //            CalInspectBinNum(chipInfoCol.list_AOINGInOriChipInfo, ref resultDispInfo.CombineWithOriInspectBinInfos);
        //        }
        //        if (chipInfoCol.list_CombineOKChipInfo != null)
        //        {
        //            CalInspectDefectNum(chipInfoCol.list_CombineOKChipInfo, ref resultDispInfo.CombineOKInspectDefectInfos,ref resultDispInfo.CombineOKInspectDefectRegionInfos);
        //            CalInspectBinNum(chipInfoCol.list_CombineOKChipInfo, ref resultDispInfo.CombineOKInspectBinInfos);
        //        }
        //        if (chipInfoCol.list_OriChipInfo != null)
        //        {
        //            CalProbeBinNum(chipInfoCol.list_OriChipInfo, ref resultDispInfo.ProbeDataBinInfos);
        //        }

        //        probeOutData.reportOutDatas = new List<ReportOutData>();
        //        foreach (Report.Report item in outReportHelperParam.reports)
        //        {
        //            ReportOutData reportOutData = new ReportOutData();

        //            if (item is Report.UnionReport)
        //            {
        //                Report.UnionReport unionReport = item as Report.UnionReport;
        //                unionReport.CalUnionData(resultDispInfo.publicReportNeedDatas, probeOutData.reportOutDatas, reportOutData);
        //            }
        //            else if (item is Report.ProbeDataReport)
        //            {
        //                Report.ProbeDataReport probeDataReport = item as Report.ProbeDataReport;
        //                probeDataReport.CalUnionData(resultDispInfo.publicReportNeedDatas, resultDispInfo.ProbeDataBinInfos, reportOutData);
        //            }
        //            else
        //            {
        //                switch (outReportHelperParam.eReportDataColType)
        //                {
        //                    case OutResultFileHelperParam.ReportDataColType.方法名:
        //                        switch (item.reportParam.reportDataCalType)
        //                        {
        //                            case Report.ReportDataCalType.纯AOI数据:
        //                                item.CalData(resultDispInfo.publicReportNeedDatas, resultDispInfo.AOIInspectDefectInfos, resultDispInfo.AOIInspectDefectRegionInfos, reportOutData, item.reportParam.reportDataCalType);
        //                                break;
        //                            case Report.ReportDataCalType.原档AOI数据:
        //                                item.CalData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineWithOriInspectDefectInfos, resultDispInfo.CombineWithOriInspectDefectRegionInfos, reportOutData, item.reportParam.reportDataCalType);
        //                                break;
        //                            case Report.ReportDataCalType.合档数据:
        //                                item.CalData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineInspectDefectInfos, resultDispInfo.CombineInspectDefectRegionInfos, reportOutData, item.reportParam.reportDataCalType);
        //                                break;
        //                            case Report.ReportDataCalType.合档离散数据:
        //                                item.CalData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineFilterInspectDefectInfos, resultDispInfo.CombineFilterInspectDefectRegionInfos, reportOutData, item.reportParam.reportDataCalType);
        //                                break;
        //                            case Report.ReportDataCalType.合档内缩数据:
        //                                item.CalData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineOKInspectDefectInfos, resultDispInfo.CombineOKInspectDefectRegionInfos, reportOutData, item.reportParam.reportDataCalType);
        //                                break;
        //                            default:
        //                                break;
        //                        }
        //                        break;
        //                    case OutResultFileHelperParam.ReportDataColType.Bin:
        //                        switch (item.reportParam.reportDataCalType)
        //                        {
        //                            case Report.ReportDataCalType.纯AOI数据:
        //                                item.CalData(resultDispInfo.publicReportNeedDatas, resultDispInfo.AOIInspectBinInfos,null, reportOutData, item.reportParam.reportDataCalType, outReportHelperParam.eReportDataColType);
        //                                break;
        //                            case Report.ReportDataCalType.原档AOI数据:
        //                                item.CalData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineWithOriInspectBinInfos,null, reportOutData, item.reportParam.reportDataCalType,outReportHelperParam.eReportDataColType);
        //                                break;
        //                            case Report.ReportDataCalType.合档数据:
        //                                item.CalData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineInspectBinInfos,null, reportOutData, item.reportParam.reportDataCalType, outReportHelperParam.eReportDataColType);
        //                                break;
        //                            case Report.ReportDataCalType.合档离散数据:
        //                                item.CalData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineFilterInspectBinInfos,null, reportOutData, item.reportParam.reportDataCalType, outReportHelperParam.eReportDataColType);
        //                                break;
        //                            case Report.ReportDataCalType.合档内缩数据:
        //                                item.CalData(resultDispInfo.publicReportNeedDatas, resultDispInfo.CombineOKInspectBinInfos,null, reportOutData, item.reportParam.reportDataCalType, outReportHelperParam.eReportDataColType);
        //                                break;
        //                            default:
        //                                break;
        //                        }
        //                        break;
        //                    default:
        //                        break;
        //                }

        //            }

        //            reportOutData.ReportOutNameComponent = item.ReportNameComponent;
        //            reportOutData.ReportOutLocalNGPath = item.reportParam.OutFileNGPath;
        //            reportOutData.ReportOutLocalOKPath = item.reportParam.OutFileOKPath;
        //            reportOutData.ReportOutUploadPath = item.reportParam.UploadFilePath;
        //            reportOutData.isYeildControl = item.reportParam.isYeildControl;
        //            reportOutData.isSaveOnSameFile = item.reportParam.isSaveOnSameReport;
        //            reportOutData.isOutFile = item.reportParam.isOutReport;
        //            reportOutData.OutScanReport = item.reportParam.OutScanReport;
        //            reportOutData.ReportWriteType = item.reportParam.reportWriteType;
        //            probeOutData.reportOutDatas.Add(reportOutData);
        //        }
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error("报表输出::报表数据统计异常");
        //        Log.Exception(ex);
        //        return false;
        //    }
        //}
        #region 文件输出
        //private void OutResultFile(CombineProbeOutData combineProbeOutData, ChipInfoCol finshChipInfo, RateStatus rateStatus, bool isUpload, string fileDir, string fileColDir = null)
        //{
        //    #region 生成点测文件

        //    if (!Directory.Exists(fileDir + "\\Probe\\"))
        //    {
        //        Directory.CreateDirectory(fileDir + "\\Probe\\");
        //    }

        //    if (!File.Exists(fileDir + "\\Probe\\" + combineProbeOutData.ProbeOutName))
        //    {
        //        using (File.Create(fileDir + "\\Probe\\" + combineProbeOutData.ProbeOutName)) { }
        //    }
        //    using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Probe\\" + combineProbeOutData.ProbeOutName, false, Encoding.Default))
        //    {
        //        //先写点测的头文件，然后再写数据
        //        for (int i = 0; i < combineProbeOutData.ProbeFileOutData.Count; i++)
        //        {
        //            string data = combineProbeOutData.ProbeFileOutData[i];
        //            fileWriter.WriteLine(data);
        //        }
        //        fileWriter.Flush();
        //        fileWriter.Close();
        //    }
        //    combineProbeOutData.ProbeOutBaseFilePath = fileDir + "\\Probe\\" + combineProbeOutData.ProbeOutName;//这里是点测本地路径？？sunDH


        //    #endregion
        //    #region 生成报表文件
        //    if (!Directory.Exists(fileDir + "\\Report\\"))
        //    {
        //        Directory.CreateDirectory(fileDir + "\\Report\\");
        //    }
        //    foreach (ReportOutData reportOutData in combineProbeOutData.reportOutDatas)
        //    {
        //        if (reportOutData.isOutFile)
        //        {
        //            if (reportOutData.OutScanReport)
        //            {
        //                List<string> writeMes = new List<string>();

        //                foreach (var item in reportOutData.reportFontItemDatas)
        //                {
        //                    writeMes.Add(item.GenSanMes());
        //                }
        //                string headText = "";
        //                for (int i = 0; i < reportOutData.reportDataHeadTextDatas.Count; i++)
        //                {
        //                    if (i != 0)
        //                    {
        //                        headText += ",";
        //                    }
        //                    headText += reportOutData.reportDataHeadTextDatas[i].HeadText;
        //                }
        //                writeMes.Add(headText);

        //                for (int i = 0; i < reportOutData.reportItemDatas.Count; i++)
        //                {
        //                    writeMes.Add(reportOutData.reportItemDatas[i].GenMes(reportOutData.reportDataHeadTextDatas));
        //                }
        //                using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Report\\" + reportOutData.ReportOutName, false, Encoding.Default))
        //                {

        //                    foreach (string item in writeMes)
        //                    {
        //                        fileWriter.WriteLine(item);
        //                    }
        //                    fileWriter.Flush();
        //                    fileWriter.Close();
        //                }
        //            }
        //            else
        //            {
        //                StringBuilder str_reportHead = new StringBuilder();
        //                StringBuilder str_reportData = new StringBuilder();
        //                switch (reportOutData.ReportWriteType)
        //                {
        //                    case Report.ReportWriteType.横向:
        //                        {
        //                            for (int i = 0; i < reportOutData.reportItemDatas.Count; i++)
        //                            {

        //                                if (reportOutData.reportItemDatas[i].IsOut)
        //                                {
        //                                    try
        //                                    {
        //                                        if (i == reportOutData.reportItemDatas.Count - 1)
        //                                        {
        //                                            str_reportHead.Append(reportOutData.reportItemDatas[i].HeadText + reportOutData.reportItemDatas[i].SpiltSymbol);
        //                                            if (Regex.IsMatch(reportOutData.reportItemDatas[i].Value, @"^[+-]?\d*[.]?\d*$") && reportOutData.reportItemDatas[i].Value != string.Empty)
        //                                            {
        //                                                reportOutData.reportItemDatas[i].Value = Convert.ToDouble(reportOutData.reportItemDatas[i].Value).ToString("f" + reportOutData.reportItemDatas[i].FloatCount);
        //                                                str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit);
        //                                            }
        //                                            else
        //                                            {
        //                                                str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit);
        //                                            }
        //                                        }
        //                                        else
        //                                        {
        //                                            str_reportHead.Append(reportOutData.reportItemDatas[i].HeadText + "," + reportOutData.reportItemDatas[i].SpiltSymbol);
        //                                            if (Regex.IsMatch(reportOutData.reportItemDatas[i].Value, @"^[+-]?\d*[.]?\d*$") && reportOutData.reportItemDatas[i].Value != string.Empty)
        //                                            {
        //                                                reportOutData.reportItemDatas[i].Value = Convert.ToDouble(reportOutData.reportItemDatas[i].Value).ToString("f" + reportOutData.reportItemDatas[i].FloatCount);
        //                                                str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit + ",");
        //                                            }
        //                                            else
        //                                            {
        //                                                str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit + ",");
        //                                            }
        //                                        }

        //                                    }
        //                                    catch (Exception ex)
        //                                    {
        //                                        Log.Error("报表输出::报表数据统计转换小数点出现异常:请检查配置内容" + reportOutData.reportItemDatas[i].HeadText + "||结果:" + reportOutData.reportItemDatas[i].Value);
        //                                        Log.Error(ex.Message);
        //                                        reportOutData.reportItemDatas[i].Value = "Error";
        //                                    }

        //                                }
        //                            }
        //                            reportOutData.reportOutHeadData = str_reportHead.ToString();
        //                            reportOutData.reportOutValueData = str_reportData.ToString();

        //                            using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Report\\" + reportOutData.ReportOutName, false, Encoding.Default))
        //                            {
        //                                //写入标题
        //                                fileWriter.WriteLine(reportOutData.reportOutHeadData);
        //                                //数据写入
        //                                fileWriter.WriteLine(reportOutData.reportOutValueData);
        //                                fileWriter.Flush();
        //                                fileWriter.Close();
        //                            }

        //                        }
        //                        break;
        //                    case Report.ReportWriteType.竖向:
        //                        {
        //                            using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Report\\" + reportOutData.ReportOutName, false, Encoding.Default))
        //                            {
        //                                int m = 0;
        //                                foreach (var item in reportOutData.reportItemDatas)
        //                                {
        //                                    str_reportHead.Append(item.HeadText + item.SpiltSymbol);
        //                                    if (item.FloatCount > 0 && item.Value != string.Empty && Regex.IsMatch(item.Value, @"^[+-]?\d*[.]?\d*$"))
        //                                    {
        //                                        item.Value = Convert.ToDouble(item.Value).ToString("f" + item.FloatCount);
        //                                        str_reportHead.Append(item.Value + item.Unit);
        //                                    }
        //                                    else
        //                                    {
        //                                        str_reportHead.Append(item.Value + item.Unit);
        //                                    }
        //                                    reportOutData.reportOutHeadData = str_reportHead.ToString();
        //                                    fileWriter.WriteLine(reportOutData.reportOutHeadData);
        //                                    str_reportHead.Clear();
        //                                    m++;
        //                                }

        //                                fileWriter.Flush();
        //                                fileWriter.Close();
        //                            }




        //                        }
        //                        break;
        //                    default:
        //                        break;
        //                }
        //            }

        //        }
        //        reportOutData.ReportOutBaseFilePath = fileDir + "\\Report\\" + reportOutData.ReportOutName;
        //    }

        //    #endregion

        //    #region 复制至本地OK、NG文件夹
        //    if (rateStatus == RateStatus.OK)
        //    {

        //        OutUpdatePath = combineProbeOutData.ProbeOutUploadPath;
        //        //复制点测文件至本地OK路径
        //        if (!File.Exists(OutUpdatePath))//sunDH
        //        {
        //            if (!Directory.Exists(combineProbeOutData.ProbeOutLocalOKPath))
        //            {
        //                Directory.CreateDirectory(combineProbeOutData.ProbeOutLocalOKPath);
        //            }
        //            using (File.Create(OutUpdatePath + "\\" + combineProbeOutData.ProbeOutName)) { }
        //            File.Copy(combineProbeOutData.ProbeOutBaseFilePath, combineProbeOutData.ProbeOutLocalOKPath + "\\" + combineProbeOutData.ProbeOutName, true);
        //            File.Copy(combineProbeOutData.ProbeOutBaseFilePath, OutUpdatePath + "\\" + combineProbeOutData.ProbeOutName, true);//sunDH这里是否为点测输出路径

        //        }
        //        foreach (ReportOutData item in combineProbeOutData.reportOutDatas)
        //        {
        //            if (File.Exists(item.ReportOutBaseFilePath))
        //            {
        //                if (!Directory.Exists(item.ReportOutLocalOKPath))//sunDH
        //                {
        //                    Directory.CreateDirectory(item.ReportOutLocalOKPath);
        //                }
        //                if (item.OutScanReport)
        //                {
        //                    using (File.Create(item.ReportOutLocalOKPath + "\\" + item.ReportOutName)) { }
        //                    File.Copy(item.ReportOutBaseFilePath, item.ReportOutLocalOKPath + "\\" + item.ReportOutName, true);
        //                }
        //                else
        //                {
        //                    if (item.isSaveOnSameFile)
        //                    {
        //                        string HeadTextdata = "";
        //                        string Valuedata = "";
        //                        using (StreamReader sr = new StreamReader(item.ReportOutBaseFilePath, Encoding.Default))
        //                        {
        //                            HeadTextdata = sr.ReadLine();//读标题
        //                            Valuedata = sr.ReadLine();//数据
        //                            sr.Close();
        //                        }
        //                        if (File.Exists(item.ReportOutLocalOKPath + "\\" + item.ReportOutName))
        //                        {
        //                            using (StreamWriter sw = new StreamWriter(item.ReportOutLocalOKPath + "\\" + item.ReportOutName, true, Encoding.Default))
        //                            {
        //                                sw.WriteLine(Valuedata);
        //                                sw.Flush();
        //                                sw.Close();
        //                            }
        //                        }
        //                        else
        //                        {
        //                            using (StreamWriter sw = new StreamWriter(item.ReportOutLocalOKPath + "\\" + item.ReportOutName, true, Encoding.Default))
        //                            {
        //                                sw.WriteLine(HeadTextdata);
        //                                sw.WriteLine(Valuedata);
        //                                sw.Flush();
        //                                sw.Close();
        //                            }
        //                        }

        //                    }
        //                    else
        //                    {
        //                        using (File.Create(item.ReportOutLocalOKPath + "\\" + item.ReportOutName)) { }
        //                        File.Copy(item.ReportOutBaseFilePath, item.ReportOutLocalOKPath + "\\" + item.ReportOutName, true);
        //                    }
        //                }

        //            }
        //        }
        //    }
        //    else if (rateStatus == RateStatus.NG)
        //    {
        //        //复制点测文件至本地NG路径
        //        if (File.Exists(combineProbeOutData.ProbeOutBaseFilePath))
        //        {
        //            if (!Directory.Exists(combineProbeOutData.ProbeOutLocalNGPath))
        //            {
        //                Directory.CreateDirectory(combineProbeOutData.ProbeOutLocalNGPath);
        //            }
        //            using (File.Create(combineProbeOutData.ProbeOutLocalNGPath + "\\" + combineProbeOutData.ProbeOutName)) { }
        //            File.Copy(combineProbeOutData.ProbeOutBaseFilePath, combineProbeOutData.ProbeOutLocalNGPath + "\\" + combineProbeOutData.ProbeOutName, true);
        //        }
        //        foreach (ReportOutData item in combineProbeOutData.reportOutDatas)
        //        {
        //            if (File.Exists(item.ReportOutBaseFilePath))
        //            {
        //                if (!Directory.Exists(item.ReportOutLocalNGPath))
        //                {
        //                    Directory.CreateDirectory(item.ReportOutLocalNGPath);
        //                }
        //                if (item.OutScanReport)
        //                {
        //                    using (File.Create(item.ReportOutLocalNGPath + "\\" + item.ReportOutName)) { }
        //                    File.Copy(item.ReportOutBaseFilePath, item.ReportOutLocalNGPath + "\\" + item.ReportOutName, true);
        //                }
        //                else
        //                {
        //                    if (item.isSaveOnSameFile)
        //                    {
        //                        string HeadTextdata = "";
        //                        string Valuedata = "";
        //                        using (StreamReader sr = new StreamReader(item.ReportOutBaseFilePath, Encoding.Default))
        //                        {
        //                            HeadTextdata = sr.ReadLine();//读标题
        //                            Valuedata = sr.ReadLine();//数据
        //                            sr.Close();
        //                        }
        //                        if (File.Exists(item.ReportOutLocalNGPath + "\\" + item.ReportOutName))
        //                        {
        //                            using (StreamWriter sw = new StreamWriter(item.ReportOutLocalNGPath + "\\" + item.ReportOutName, true, Encoding.Default))
        //                            {
        //                                sw.WriteLine(Valuedata);
        //                                sw.Flush();
        //                                sw.Close();
        //                            }
        //                        }
        //                        else
        //                        {
        //                            using (StreamWriter sw = new StreamWriter(item.ReportOutLocalNGPath + "\\" + item.ReportOutName, true, Encoding.Default))
        //                            {
        //                                sw.WriteLine(HeadTextdata);
        //                                sw.WriteLine(Valuedata);
        //                                sw.Flush();
        //                                sw.Close();
        //                            }
        //                        }

        //                    }
        //                    else
        //                    {
        //                        using (File.Create(item.ReportOutLocalNGPath + "\\" + item.ReportOutName)) { }
        //                        File.Copy(item.ReportOutBaseFilePath, item.ReportOutLocalNGPath + "\\" + item.ReportOutName, true);
        //                    }
        //                }

        //            }
        //        }
        //    }
        //    #endregion

        //    #region 上传至网络
        //    if (isUpload)
        //    {
        //        //复制点测文件至本地OK路径
        //        if (File.Exists(combineProbeOutData.ProbeOutBaseFilePath))
        //        {
        //            if (!Directory.Exists(combineProbeOutData.ProbeOutUploadPath))
        //            {
        //                Directory.CreateDirectory(combineProbeOutData.ProbeOutUploadPath);
        //            }
        //            using (File.Create(combineProbeOutData.ProbeOutUploadPath + "\\" + combineProbeOutData.ProbeOutName)) { }
        //            File.Copy(combineProbeOutData.ProbeOutBaseFilePath, combineProbeOutData.ProbeOutUploadPath + "\\" + combineProbeOutData.ProbeOutName, true);
        //        }
        //        foreach (ReportOutData item in combineProbeOutData.reportOutDatas)
        //        {
        //            if (File.Exists(item.ReportOutBaseFilePath))
        //            {
        //                if (!Directory.Exists(item.ReportOutUploadPath))
        //                {
        //                    Directory.CreateDirectory(item.ReportOutUploadPath);
        //                }

        //                if (item.OutScanReport)
        //                {
        //                    using (File.Create(item.ReportOutUploadPath + "\\" + item.ReportOutName)) { }
        //                    File.Copy(item.ReportOutBaseFilePath, item.ReportOutUploadPath + "\\" + item.ReportOutName, true);
        //                }
        //                else
        //                {
        //                    if (item.isSaveOnSameFile)
        //                    {
        //                        string HeadTextdata = "";
        //                        string Valuedata = "";
        //                        using (StreamReader sr = new StreamReader(item.ReportOutBaseFilePath, Encoding.Default))
        //                        {
        //                            HeadTextdata = sr.ReadLine();//读标题
        //                            Valuedata = sr.ReadLine();//数据
        //                            sr.Close();
        //                        }
        //                        if (File.Exists(item.ReportOutUploadPath + "\\" + item.ReportOutName))
        //                        {
        //                            using (StreamWriter sw = new StreamWriter(item.ReportOutUploadPath + "\\" + item.ReportOutName, true, Encoding.Default))
        //                            {
        //                                sw.WriteLine(Valuedata);
        //                                sw.Flush();
        //                                sw.Close();
        //                            }
        //                        }
        //                        else
        //                        {
        //                            using (StreamWriter sw = new StreamWriter(item.ReportOutUploadPath + "\\" + item.ReportOutName, true, Encoding.Default))
        //                            {
        //                                sw.WriteLine(HeadTextdata);
        //                                sw.WriteLine(Valuedata);
        //                                sw.Flush();
        //                                sw.Close();
        //                            }
        //                        }

        //                    }
        //                    else
        //                    {
        //                        using (File.Create(item.ReportOutUploadPath + "\\" + item.ReportOutName)) { }
        //                        File.Copy(item.ReportOutBaseFilePath, item.ReportOutUploadPath + "\\" + item.ReportOutName, true);
        //                    }
        //                }

        //            }
        //        }
        //    }
        //    #endregion

        //    #region 移动至统一文件夹
        //    if (fileColDir != null)
        //    {
        //        //复制报表文件至本地OK路径
        //        #region 复制点测文件
        //        if (File.Exists(combineProbeOutData.ProbeOutBaseFilePath))
        //        {
        //            if (!Directory.Exists(fileColDir))
        //            {
        //                Directory.CreateDirectory(fileColDir);
        //            }
        //            using (File.Create(fileColDir + "\\ProbeFlag" + combineProbeOutData.ProbeOutName)) { }
        //            File.Copy(combineProbeOutData.ProbeOutBaseFilePath, fileColDir + "\\ProbeFlag" + combineProbeOutData.ProbeOutName, true);
        //        }
        //        #endregion
        //        int index = 1;
        //        foreach (ReportOutData item in combineProbeOutData.reportOutDatas)
        //        {
        //            if (File.Exists(item.ReportOutBaseFilePath))
        //            {
        //                if (!Directory.Exists(fileColDir))
        //                {
        //                    Directory.CreateDirectory(fileColDir);
        //                }
        //                if (item.OutScanReport)
        //                {
        //                    using (File.Create(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName)) { }
        //                    File.Copy(item.ReportOutBaseFilePath, fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true);
        //                }
        //                else
        //                {
        //                    if (item.isSaveOnSameFile)
        //                    {
        //                        string HeadTextdata = "";
        //                        string Valuedata = "";
        //                        using (StreamReader sr = new StreamReader(item.ReportOutBaseFilePath, Encoding.Default))
        //                        {
        //                            HeadTextdata = sr.ReadLine();//读标题
        //                            Valuedata = sr.ReadLine();//数据
        //                            sr.Close();
        //                        }
        //                        if (File.Exists(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName))
        //                        {
        //                            using (StreamWriter sw = new StreamWriter(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true, Encoding.Default))
        //                            {
        //                                sw.WriteLine(Valuedata);
        //                                sw.Flush();
        //                                sw.Close();
        //                            }
        //                        }
        //                        else
        //                        {
        //                            using (StreamWriter sw = new StreamWriter(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true, Encoding.Default))
        //                            {
        //                                sw.WriteLine(HeadTextdata);
        //                                sw.WriteLine(Valuedata);
        //                                sw.Flush();
        //                                sw.Close();
        //                            }
        //                        }
        //                    }
        //                    else
        //                    {
        //                        using (File.Create(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName)) { }
        //                        File.Copy(item.ReportOutBaseFilePath, fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true);
        //                    }
        //                }

        //            }
        //            index++;
        //        }
        //    }
        //    #endregion

        //}
        //private void OutResultFile(NoCombineProbeOutData noCombineProbeOutData, ChipInfoCol chipInfoCol, RateStatus rateStatus, bool isUpload, string fileDir, string fileColDir = null)
        //{
        //    #region 生成点测文件
        //    if (!Directory.Exists(fileDir + "\\Probe\\"))
        //    {
        //        Directory.CreateDirectory(fileDir + "\\Probe\\");
        //    }
        //    if (File.Exists(fileDir + "\\Probe\\" + noCombineProbeOutData.ProbeOutName))
        //    {
        //        using (File.Create(fileDir + "\\Probe\\" + noCombineProbeOutData.ProbeOutName)) { }
        //    }
        //    StringBuilder str_ProreportHead = new StringBuilder();

        //    using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Probe\\" + noCombineProbeOutData.ProbeOutName, false, Encoding.Default))
        //    {
        //        foreach (ProbeFontItemData item in noCombineProbeOutData.probeFontItemDatas)
        //        {
        //            if (item.HeadText != string.Empty)
        //            {
        //                fileWriter.WriteLine(item.HeadText + item.SplitSymbol + item.Value);
        //            }
        //            else
        //            {
        //                fileWriter.WriteLine("");
        //            }

        //        }
        //        int index = 1;
        //        foreach (ProbeItemData item in noCombineProbeOutData.probeItemDatas)
        //        {
        //            if (index == 1)
        //            {
        //                str_ProreportHead.Append(item.HeadText);
        //            }
        //            else
        //            {
        //                if (item.HeadText != string.Empty)
        //                {
        //                    str_ProreportHead.Append("," + item.HeadText);
        //                }
        //            }

        //            index++;
        //        }
        //        fileWriter.WriteLine(str_ProreportHead.ToString());
        //        //先写点测的头文件，然后再写数据
        //        for (int i = 0; i < noCombineProbeOutData.ProbeFileOutData.Count; i++)
        //        {
        //            string data = noCombineProbeOutData.ProbeFileOutData[i];
        //            fileWriter.WriteLine(data);
        //        }
        //        fileWriter.Flush();
        //        fileWriter.Close();
        //    }

        //    noCombineProbeOutData.ProbeOutBaseFilePath = fileDir + "\\Probe\\" + noCombineProbeOutData.ProbeOutName;
        //    #endregion
        //    #region 生成报表文件
        //    if (!Directory.Exists(fileDir + "\\Report\\"))
        //    {
        //        Directory.CreateDirectory(fileDir + "\\Report\\");
        //    }
        //    foreach (ReportOutData reportOutData in noCombineProbeOutData.reportOutDatas)
        //    {

        //        if (reportOutData.OutScanReport)
        //        {
        //            List<string> writeMes = new List<string>();

        //            foreach (var item in reportOutData.reportFontItemDatas)
        //            {
        //                writeMes.Add(item.GenSanMes());
        //            }
        //            string headText = "";
        //            for (int i = 0; i < reportOutData.reportDataHeadTextDatas.Count; i++)
        //            {
        //                if (i != 0)
        //                {
        //                    headText += ",";
        //                }
        //                headText += reportOutData.reportDataHeadTextDatas[i].HeadText;
        //            }
        //            writeMes.Add(headText);

        //            for (int i = 0; i < reportOutData.reportItemDatas.Count; i++)
        //            {
        //                writeMes.Add(reportOutData.reportItemDatas[i].GenMes(reportOutData.reportDataHeadTextDatas));
        //            }
        //            using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Report\\" + reportOutData.ReportOutName, false, Encoding.Default))
        //            {

        //                foreach (string item in writeMes)
        //                {
        //                    fileWriter.WriteLine(item);
        //                }
        //                fileWriter.Flush();
        //                fileWriter.Close();
        //            }
        //        }

        //        else
        //        {
        //            StringBuilder str_reportHead = new StringBuilder();
        //            StringBuilder str_reportData = new StringBuilder();

        //            switch (reportOutData.ReportWriteType)
        //            {
        //                case Report.ReportWriteType.横向:
        //                    {
        //                        for (int i = 0; i < reportOutData.reportItemDatas.Count; i++)
        //                        {

        //                            if (reportOutData.reportItemDatas[i].IsOut)
        //                            {
        //                                if (i == reportOutData.reportItemDatas.Count - 1)
        //                                {
        //                                    str_reportHead.Append(reportOutData.reportItemDatas[i].HeadText + reportOutData.reportItemDatas[i].SpiltSymbol);
        //                                    if (Regex.IsMatch(reportOutData.reportItemDatas[i].Value, @"^[+-]?\d*[.]?\d*$") && reportOutData.reportItemDatas[i].Value != string.Empty)
        //                                    {

        //                                        reportOutData.reportItemDatas[i].Value = Convert.ToDouble(reportOutData.reportItemDatas[i].Value).ToString("f" + reportOutData.reportItemDatas[i].FloatCount);
        //                                        str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit);
        //                                    }
        //                                    else
        //                                    {
        //                                        str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit);
        //                                    }
        //                                }
        //                                else
        //                                {
        //                                    str_reportHead.Append(reportOutData.reportItemDatas[i].HeadText + "," + reportOutData.reportItemDatas[i].SpiltSymbol);
        //                                    if (Regex.IsMatch(reportOutData.reportItemDatas[i].Value, @"^[+-]?\d*[.]?\d*$") && reportOutData.reportItemDatas[i].Value != string.Empty)
        //                                    {
        //                                        reportOutData.reportItemDatas[i].Value = Convert.ToDouble(reportOutData.reportItemDatas[i].Value).ToString("f" + reportOutData.reportItemDatas[i].FloatCount);
        //                                        str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit + ",");
        //                                    }
        //                                    else
        //                                    {
        //                                        str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit + ",");
        //                                    }
        //                                }

        //                            }
        //                        }
        //                        reportOutData.reportOutHeadData = str_reportHead.ToString();
        //                        reportOutData.reportOutValueData = str_reportData.ToString();

        //                        using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Report\\" + reportOutData.ReportOutName, false, Encoding.Default))
        //                        {
        //                            //写入标题
        //                            fileWriter.WriteLine(reportOutData.reportOutHeadData);
        //                            //数据写入
        //                            fileWriter.WriteLine(reportOutData.reportOutValueData);
        //                            fileWriter.Flush();
        //                            fileWriter.Close();
        //                        }

        //                    }
        //                    break;
        //                case Report.ReportWriteType.竖向:
        //                    {
        //                        using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Report\\" + reportOutData.ReportOutName, false, Encoding.Default))
        //                        {
        //                            int m = 0;
        //                            foreach (var item in reportOutData.reportItemDatas)
        //                            {
        //                                str_reportHead.Append(item.HeadText + item.SpiltSymbol);
        //                                if (item.FloatCount > 0 && item.Value != string.Empty && Regex.IsMatch(item.Value, @"^[+-]?\d*[.]?\d*$"))
        //                                {
        //                                    item.Value = Convert.ToDouble(item.Value).ToString("f" + item.FloatCount);
        //                                    str_reportHead.Append(item.Value + item.Unit);
        //                                }
        //                                else
        //                                {
        //                                    str_reportHead.Append(item.Value + item.Unit);
        //                                }
        //                                reportOutData.reportOutHeadData = str_reportHead.ToString();
        //                                fileWriter.WriteLine(reportOutData.reportOutHeadData);
        //                                str_reportHead.Clear();
        //                                m++;
        //                            }

        //                            fileWriter.Flush();
        //                            fileWriter.Close();
        //                        }




        //                    }
        //                    break;
        //                default:
        //                    break;
        //            }
        //        }


        //        reportOutData.ReportOutBaseFilePath = fileDir + "\\Report\\" + reportOutData.ReportOutName;
        //    }

        //    #endregion

        //    #region 是否移动至统一文件夹上
        //    if (fileColDir != null)
        //    {
        //        //复制点测文件至本地OK路径
        //        if (File.Exists(noCombineProbeOutData.ProbeOutBaseFilePath))
        //        {
        //            if (!Directory.Exists(fileColDir))
        //            {
        //                Directory.CreateDirectory(fileColDir);
        //            }
        //            using (File.Create(fileColDir + "\\ProbeFlag" + noCombineProbeOutData.ProbeOutName)) { }
        //            File.Copy(noCombineProbeOutData.ProbeOutBaseFilePath, fileColDir + "\\ProbeFlag" + noCombineProbeOutData.ProbeOutName, true);
        //        }
        //        int index = 1;
        //        foreach (ReportOutData item in noCombineProbeOutData.reportOutDatas)
        //        {
        //            if (File.Exists(item.ReportOutBaseFilePath))
        //            {
        //                if (!Directory.Exists(fileColDir))
        //                {
        //                    Directory.CreateDirectory(fileColDir);
        //                }
        //                if (item.OutScanReport)
        //                {
        //                    using (File.Create(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName)) { }
        //                    File.Copy(item.ReportOutBaseFilePath, fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true);
        //                }
        //                else
        //                {
        //                    if (item.isSaveOnSameFile)
        //                    {
        //                        string HeadTextdata = "";
        //                        string Valuedata = "";
        //                        using (StreamReader sr = new StreamReader(item.ReportOutBaseFilePath, Encoding.Default))
        //                        {
        //                            HeadTextdata = sr.ReadLine();//读标题
        //                            Valuedata = sr.ReadLine();//数据
        //                            sr.Close();
        //                        }
        //                        if (File.Exists(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName))
        //                        {
        //                            using (StreamWriter sw = new StreamWriter(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true, Encoding.Default))
        //                            {
        //                                sw.WriteLine(Valuedata);
        //                                sw.Flush();
        //                                sw.Close();
        //                            }
        //                        }
        //                        else
        //                        {
        //                            using (StreamWriter sw = new StreamWriter(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true, Encoding.Default))
        //                            {
        //                                sw.WriteLine(HeadTextdata);
        //                                sw.WriteLine(Valuedata);
        //                                sw.Flush();
        //                                sw.Close();
        //                            }
        //                        }

        //                    }
        //                    else
        //                    {
        //                        using (File.Create(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName)) { }
        //                        File.Copy(item.ReportOutBaseFilePath, fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true);
        //                    }
        //                }

        //            }
        //            index++;
        //        }
        //    }
        //    #endregion
        //}
        //private void OutResultFile(CombineSelfOutData combineProbeOutData, ChipInfoCol finshChipInfo, RateStatus rateStatus, bool isUpload, string fileDir, string fileColDir = null)
        //{
        //    try
        //    {
        //        #region 生成点测文件
        //        if (!Directory.Exists(fileDir + "\\Probe\\"))
        //        {
        //            Directory.CreateDirectory(fileDir + "\\Probe\\");
        //        }
        //        if (!File.Exists(fileDir + "\\Probe\\" + combineProbeOutData.ProbeOutName))
        //        {
        //            using (File.Create(fileDir + "\\Probe\\" + combineProbeOutData.ProbeOutName)) { }
        //        }
        //        StringBuilder str_ProreportHead = new StringBuilder();
        //        using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Probe\\" + combineProbeOutData.ProbeOutName, false, Encoding.Default))
        //        {
        //            foreach (ProbeFontItemData item in combineProbeOutData.probeFontItemDatas)
        //            {
        //                if (item.HeadText != string.Empty)
        //                {
        //                    fileWriter.WriteLine(item.HeadText + item.SplitSymbol + item.Value);
        //                }
        //                else
        //                {
        //                    fileWriter.WriteLine("");
        //                }

        //            }
        //            int index = 1;
        //            foreach (ProbeItemData item in combineProbeOutData.probeItemDatas)
        //            {
        //                if (index == 1)
        //                {
        //                    str_ProreportHead.Append(item.HeadText);
        //                }
        //                else
        //                {
        //                    if (item.HeadText != string.Empty)
        //                    {
        //                        str_ProreportHead.Append("," + item.HeadText);
        //                    }
        //                }

        //                index++;
        //            }
        //            fileWriter.WriteLine(str_ProreportHead.ToString());
        //            //先写点测的头文件，然后再写数据
        //            for (int i = 0; i < combineProbeOutData.ProbeFileOutData.Count; i++)
        //            {
        //                string data = combineProbeOutData.ProbeFileOutData[i];
        //                fileWriter.WriteLine(data);
        //            }
        //            fileWriter.Flush();
        //            fileWriter.Close();
        //        }
        //        combineProbeOutData.ProbeOutBaseFilePath = fileDir + "\\Probe\\" + combineProbeOutData.ProbeOutName;
        //        #endregion

        //        #region 生成报表文件
        //        if (!Directory.Exists(fileDir + "\\Report\\"))
        //        {
        //            Directory.CreateDirectory(fileDir + "\\Report\\");
        //        }
        //        foreach (ReportOutData reportOutData in combineProbeOutData.reportOutDatas)
        //        {
        //            if (reportOutData.isOutFile)
        //            {
        //                if (reportOutData.OutScanReport)
        //                {
        //                    List<string> writeMes = new List<string>();

        //                    foreach (var item in reportOutData.reportFontItemDatas)
        //                    {
        //                        writeMes.Add(item.GenSanMes());
        //                    }
        //                    string headText = "";
        //                    for (int i = 0; i < reportOutData.reportDataHeadTextDatas.Count; i++)
        //                    {
        //                        if (i != 0)
        //                        {
        //                            headText += ",";
        //                        }
        //                        headText += reportOutData.reportDataHeadTextDatas[i].HeadText;
        //                    }
        //                    writeMes.Add(headText);

        //                    for (int i = 0; i < reportOutData.reportItemDatas.Count; i++)
        //                    {
        //                        writeMes.Add(reportOutData.reportItemDatas[i].GenMes(reportOutData.reportDataHeadTextDatas));
        //                    }
        //                    using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Report\\" + reportOutData.ReportOutName, false, Encoding.Default))
        //                    {

        //                        foreach (string item in writeMes)
        //                        {
        //                            fileWriter.WriteLine(item);
        //                        }
        //                        fileWriter.Flush();
        //                        fileWriter.Close();
        //                    }
        //                }
        //                else
        //                {
        //                    StringBuilder str_reportHead = new StringBuilder();
        //                    StringBuilder str_reportData = new StringBuilder();
        //                    switch (reportOutData.ReportWriteType)
        //                    {
        //                        case Report.ReportWriteType.横向:
        //                            {
        //                                for (int i = 0; i < reportOutData.reportItemDatas.Count; i++)
        //                                {

        //                                    if (reportOutData.reportItemDatas[i].IsOut)
        //                                    {
        //                                        if (i == reportOutData.reportItemDatas.Count - 1)
        //                                        {
        //                                            str_reportHead.Append(reportOutData.reportItemDatas[i].HeadText + reportOutData.reportItemDatas[i].SpiltSymbol);
        //                                            if (Regex.IsMatch(reportOutData.reportItemDatas[i].Value, @"^[+-]?\d*[.]?\d*$") && reportOutData.reportItemDatas[i].Value != string.Empty)
        //                                            {
        //                                                reportOutData.reportItemDatas[i].Value = Convert.ToDouble(reportOutData.reportItemDatas[i].Value).ToString("f" + reportOutData.reportItemDatas[i].FloatCount);
        //                                                str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit);
        //                                            }
        //                                            else
        //                                            {
        //                                                str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit);
        //                                            }
        //                                        }
        //                                        else
        //                                        {
        //                                            str_reportHead.Append(reportOutData.reportItemDatas[i].HeadText + "," + reportOutData.reportItemDatas[i].SpiltSymbol);
        //                                            if (Regex.IsMatch(reportOutData.reportItemDatas[i].Value, @"^[+-]?\d*[.]?\d*$") && reportOutData.reportItemDatas[i].Value != string.Empty)
        //                                            {
        //                                                reportOutData.reportItemDatas[i].Value = Convert.ToDouble(reportOutData.reportItemDatas[i].Value).ToString("f" + reportOutData.reportItemDatas[i].FloatCount);
        //                                                str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit + ",");
        //                                            }
        //                                            else
        //                                            {
        //                                                str_reportData.Append(reportOutData.reportItemDatas[i].Value + reportOutData.reportItemDatas[i].Unit + ",");
        //                                            }
        //                                        }

        //                                    }
        //                                }
        //                                reportOutData.reportOutHeadData = str_reportHead.ToString();
        //                                reportOutData.reportOutValueData = str_reportData.ToString();

        //                                using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Report\\" + reportOutData.ReportOutName, false, Encoding.Default))
        //                                {
        //                                    //写入标题
        //                                    fileWriter.WriteLine(reportOutData.reportOutHeadData);
        //                                    //数据写入
        //                                    fileWriter.WriteLine(reportOutData.reportOutValueData);
        //                                    fileWriter.Flush();
        //                                    fileWriter.Close();
        //                                }

        //                            }
        //                            break;
        //                        case Report.ReportWriteType.竖向:
        //                            {
        //                                using (StreamWriter fileWriter = new StreamWriter(fileDir + "\\Report\\" + reportOutData.ReportOutName, false, Encoding.Default))
        //                                {
        //                                    int m = 0;
        //                                    foreach (var item in reportOutData.reportItemDatas)
        //                                    {
        //                                        str_reportHead.Append(item.HeadText + item.SpiltSymbol);
        //                                        if (item.FloatCount > 0 && item.Value != string.Empty && Regex.IsMatch(item.Value, @"^[+-]?\d*[.]?\d*$"))
        //                                        {
        //                                            item.Value = Convert.ToDouble(item.Value).ToString("f" + item.FloatCount);
        //                                            str_reportHead.Append(item.Value + item.Unit);
        //                                        }
        //                                        else
        //                                        {
        //                                            str_reportHead.Append(item.Value + item.Unit);
        //                                        }
        //                                        reportOutData.reportOutHeadData = str_reportHead.ToString();
        //                                        fileWriter.WriteLine(reportOutData.reportOutHeadData);
        //                                        str_reportHead.Clear();
        //                                        m++;
        //                                    }

        //                                    fileWriter.Flush();
        //                                    fileWriter.Close();
        //                                }

        //                            }
        //                            break;
        //                        default:
        //                            break;
        //                    }
        //                }

        //            }
        //            reportOutData.ReportOutBaseFilePath = fileDir + "\\Report\\" + reportOutData.ReportOutName;
        //        }

        //        #endregion

        //        #region 复制至本地OK、NG文件夹
        //        if (rateStatus == RateStatus.OK)
        //        {
        //            //复制点测文件至本地OK路径
        //            #region 复制点测文件
        //            if (File.Exists(combineProbeOutData.ProbeOutBaseFilePath))
        //            {
        //                if (!Directory.Exists(combineProbeOutData.ProbeOutLocalOKPath))
        //                {
        //                    Directory.CreateDirectory(combineProbeOutData.ProbeOutLocalOKPath);
        //                }
        //                using (File.Create(combineProbeOutData.ProbeOutLocalOKPath + "\\" + combineProbeOutData.ProbeOutName)) { }
        //                File.Copy(combineProbeOutData.ProbeOutBaseFilePath, combineProbeOutData.ProbeOutLocalOKPath + "\\" + combineProbeOutData.ProbeOutName, true);
        //            }
        //            #endregion
        //            foreach (ReportOutData item in combineProbeOutData.reportOutDatas)
        //            {
        //                if (File.Exists(item.ReportOutBaseFilePath))
        //                {
        //                    if (!Directory.Exists(item.ReportOutLocalOKPath))
        //                    {
        //                        Directory.CreateDirectory(item.ReportOutLocalOKPath);
        //                    }
        //                    if (item.OutScanReport)
        //                    {
        //                        using (File.Create(item.ReportOutLocalOKPath + "\\" + item.ReportOutName)) { }
        //                        File.Copy(item.ReportOutBaseFilePath, item.ReportOutLocalOKPath + "\\" + item.ReportOutName, true);
        //                    }
        //                    else
        //                    {
        //                        if (item.isSaveOnSameFile)
        //                        {
        //                            string HeadTextdata = "";
        //                            string Valuedata = "";
        //                            using (StreamReader sr = new StreamReader(item.ReportOutBaseFilePath, Encoding.Default))
        //                            {
        //                                HeadTextdata = sr.ReadLine();//读标题
        //                                Valuedata = sr.ReadLine();//数据
        //                                sr.Close();
        //                            }
        //                            if (!Directory.Exists(item.ReportOutLocalOKPath))
        //                            {
        //                                Directory.CreateDirectory(item.ReportOutLocalOKPath);
        //                            }
        //                            if (File.Exists(item.ReportOutLocalOKPath + "\\" + item.ReportOutName))
        //                            {
        //                                using (StreamWriter sw = new StreamWriter(item.ReportOutLocalOKPath + "\\" + item.ReportOutName, true, Encoding.Default))
        //                                {
        //                                    sw.WriteLine(Valuedata);
        //                                    sw.Flush();
        //                                    sw.Close();
        //                                }
        //                            }
        //                            else
        //                            {
        //                                using (StreamWriter sw = new StreamWriter(item.ReportOutLocalOKPath + "\\" + item.ReportOutName, true, Encoding.Default))
        //                                {
        //                                    sw.WriteLine(HeadTextdata);
        //                                    sw.WriteLine(Valuedata);
        //                                    sw.Flush();
        //                                    sw.Close();
        //                                }
        //                            }

        //                        }
        //                        else
        //                        {
        //                            using (File.Create(item.ReportOutLocalOKPath + "\\" + item.ReportOutName)) { }
        //                            File.Copy(item.ReportOutBaseFilePath, item.ReportOutLocalOKPath + "\\" + item.ReportOutName, true);
        //                        }
        //                    }

        //                }
        //            }

        //        }
        //        else if (rateStatus == RateStatus.NG)
        //        {
        //            //复制点测文件至本地NG路径
        //            #region 复制点测文件
        //            if (File.Exists(combineProbeOutData.ProbeOutBaseFilePath))
        //            {
        //                if (!Directory.Exists(combineProbeOutData.ProbeOutLocalNGPath))
        //                {
        //                    Directory.CreateDirectory(combineProbeOutData.ProbeOutLocalNGPath);
        //                }
        //                using (File.Create(combineProbeOutData.ProbeOutLocalNGPath + "\\" + combineProbeOutData.ProbeOutName)) { }
        //                File.Copy(combineProbeOutData.ProbeOutBaseFilePath, combineProbeOutData.ProbeOutLocalNGPath + "\\" + combineProbeOutData.ProbeOutName, true);
        //            }
        //            #endregion
        //            foreach (ReportOutData item in combineProbeOutData.reportOutDatas)
        //            {
        //                if (File.Exists(item.ReportOutBaseFilePath))
        //                {
        //                    if (!Directory.Exists(item.ReportOutLocalNGPath))
        //                    {
        //                        Directory.CreateDirectory(item.ReportOutLocalNGPath);
        //                    }
        //                    if (item.isOutFile)
        //                    {
        //                        using (File.Create(item.ReportOutLocalNGPath + "\\" + item.ReportOutName)) { }
        //                        File.Copy(item.ReportOutBaseFilePath, item.ReportOutLocalNGPath + "\\" + item.ReportOutName, true);
        //                    }
        //                    else
        //                    {
        //                        if (item.isSaveOnSameFile)
        //                        {
        //                            string HeadTextdata = "";
        //                            string Valuedata = "";
        //                            using (StreamReader sr = new StreamReader(item.ReportOutBaseFilePath, Encoding.Default))
        //                            {
        //                                HeadTextdata = sr.ReadLine();//读标题
        //                                Valuedata = sr.ReadLine();//数据
        //                                sr.Close();
        //                            }
        //                            if (!Directory.Exists(item.ReportOutLocalNGPath))
        //                            {
        //                                Directory.CreateDirectory(item.ReportOutLocalNGPath);
        //                            }
        //                            if (File.Exists(item.ReportOutLocalNGPath + "\\" + item.ReportOutName))
        //                            {
        //                                using (StreamWriter sw = new StreamWriter(item.ReportOutLocalNGPath + "\\" + item.ReportOutName, true, Encoding.Default))
        //                                {
        //                                    sw.WriteLine(Valuedata);
        //                                    sw.Flush();
        //                                    sw.Close();
        //                                }
        //                            }
        //                            else
        //                            {
        //                                using (StreamWriter sw = new StreamWriter(item.ReportOutLocalNGPath + "\\" + item.ReportOutName, true, Encoding.Default))
        //                                {
        //                                    sw.WriteLine(HeadTextdata);
        //                                    sw.WriteLine(Valuedata);
        //                                    sw.Flush();
        //                                    sw.Close();
        //                                }
        //                            }

        //                        }
        //                        else
        //                        {
        //                            using (File.Create(item.ReportOutLocalNGPath + "\\" + item.ReportOutName)) { }
        //                            File.Copy(item.ReportOutBaseFilePath, item.ReportOutLocalNGPath + "\\" + item.ReportOutName, true);
        //                        }
        //                    }

        //                }
        //            }
        //        }
        //        #endregion

        //        #region 上传至网络
        //        if (isUpload)
        //        {
        //            //复制点测文件至本地OK路径
        //            #region 复制点测文件
        //            if (File.Exists(combineProbeOutData.ProbeOutBaseFilePath))
        //            {
        //                if (!Directory.Exists(combineProbeOutData.ProbeOutUploadPath))
        //                {
        //                    Directory.CreateDirectory(combineProbeOutData.ProbeOutUploadPath);
        //                }
        //                using (File.Create(combineProbeOutData.ProbeOutUploadPath + "\\" + combineProbeOutData.ProbeOutName)) { }
        //                File.Copy(combineProbeOutData.ProbeOutBaseFilePath, combineProbeOutData.ProbeOutUploadPath + "\\" + combineProbeOutData.ProbeOutName, true);
        //            }
        //            #endregion
        //            foreach (ReportOutData item in combineProbeOutData.reportOutDatas)
        //            {
        //                if (File.Exists(item.ReportOutBaseFilePath))
        //                {
        //                    if (!Directory.Exists(item.ReportOutUploadPath))
        //                    {
        //                        Directory.CreateDirectory(item.ReportOutUploadPath);
        //                    }
        //                    if (item.OutScanReport)
        //                    {
        //                        using (File.Create(item.ReportOutUploadPath + "\\" + item.ReportOutName)) { }
        //                        File.Copy(item.ReportOutBaseFilePath, item.ReportOutUploadPath + "\\" + item.ReportOutName, true);
        //                    }
        //                    else
        //                    {
        //                        if (item.isSaveOnSameFile)
        //                        {
        //                            string HeadTextdata = "";
        //                            string Valuedata = "";
        //                            using (StreamReader sr = new StreamReader(item.ReportOutBaseFilePath, Encoding.Default))
        //                            {
        //                                HeadTextdata = sr.ReadLine();//读标题
        //                                Valuedata = sr.ReadLine();//数据
        //                                sr.Close();
        //                            }
        //                            if (File.Exists(item.ReportOutUploadPath + "\\" + item.ReportOutName))
        //                            {
        //                                using (StreamWriter sw = new StreamWriter(item.ReportOutUploadPath + "\\" + item.ReportOutName, true, Encoding.Default))
        //                                {
        //                                    sw.WriteLine(Valuedata);
        //                                    sw.Flush();
        //                                    sw.Close();
        //                                }
        //                            }
        //                            else
        //                            {
        //                                using (StreamWriter sw = new StreamWriter(item.ReportOutUploadPath + "\\" + item.ReportOutName, true, Encoding.Default))
        //                                {
        //                                    sw.WriteLine(HeadTextdata);
        //                                    sw.WriteLine(Valuedata);
        //                                    sw.Flush();
        //                                    sw.Close();
        //                                }
        //                            }

        //                        }
        //                        else
        //                        {
        //                            using (File.Create(item.ReportOutUploadPath + "\\" + item.ReportOutName)) { }
        //                            File.Copy(item.ReportOutBaseFilePath, item.ReportOutUploadPath + "\\" + item.ReportOutName, true);
        //                        }
        //                    }

        //                }
        //            }
        //        }
        //        #endregion

        //        #region 移动至统一文件夹
        //        if (fileColDir != null)
        //        {
        //            //复制报表文件至本地OK路径
        //            #region 复制点测文件
        //            if (File.Exists(combineProbeOutData.ProbeOutBaseFilePath))
        //            {
        //                if (!Directory.Exists(fileColDir))
        //                {
        //                    Directory.CreateDirectory(fileColDir);
        //                }
        //                using (File.Create(fileColDir + "\\ProbeFlag" + combineProbeOutData.ProbeOutName)) { }
        //                File.Copy(combineProbeOutData.ProbeOutBaseFilePath, fileColDir + "\\ProbeFlag" + combineProbeOutData.ProbeOutName, true);
        //            }
        //            #endregion
        //            int index = 1;
        //            foreach (ReportOutData item in combineProbeOutData.reportOutDatas)
        //            {
        //                if (File.Exists(item.ReportOutBaseFilePath))
        //                {
        //                    if (!Directory.Exists(fileColDir))
        //                    {
        //                        Directory.CreateDirectory(fileColDir);
        //                    }
        //                    if (item.OutScanReport)
        //                    {
        //                        using (File.Create(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName)) { }
        //                        File.Copy(item.ReportOutBaseFilePath, fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true);
        //                    }
        //                    else
        //                    {
        //                        if (item.isSaveOnSameFile)
        //                        {
        //                            string HeadTextdata = "";
        //                            string Valuedata = "";
        //                            using (StreamReader sr = new StreamReader(item.ReportOutBaseFilePath, Encoding.Default))
        //                            {
        //                                HeadTextdata = sr.ReadLine();//读标题
        //                                Valuedata = sr.ReadLine();//数据
        //                                sr.Close();
        //                            }
        //                            if (File.Exists(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName))
        //                            {
        //                                using (StreamWriter sw = new StreamWriter(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true, Encoding.Default))
        //                                {
        //                                    sw.WriteLine(Valuedata);
        //                                    sw.Flush();
        //                                    sw.Close();
        //                                }
        //                            }
        //                            else
        //                            {
        //                                using (StreamWriter sw = new StreamWriter(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true, Encoding.Default))
        //                                {
        //                                    sw.WriteLine(HeadTextdata);
        //                                    sw.WriteLine(Valuedata);
        //                                    sw.Flush();
        //                                    sw.Close();
        //                                }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            using (File.Create(fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName)) { }
        //                            File.Copy(item.ReportOutBaseFilePath, fileColDir + "\\ReportFlag" + index.ToString() + item.ReportOutName, true);
        //                        }
        //                    }

        //                }
        //                index++;
        //            }
        //        }
        //        #endregion
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error("报表输出::输出结果文件异常");
        //        Log.Exception(ex);
        //        return;
        //    }
        //    return;
        //}

        #endregion

        private void OutMeasureResultFile(int index, Measure.SelfMeasureOutData measureOutData, List<DataStructure.CMeasureItemResultData> resultData, RateStatus rateStatus, bool isUpload, string fileDir, string fileColDir = null)
        {
            try
            {
                #region 生成各项数据项
                if (!Directory.Exists(fileDir + "\\Measure\\"))
                {
                    Directory.CreateDirectory(fileDir + "\\Measure\\");
                }
                string ProbeFullFileName = fileDir + "\\Measure\\" + measureOutData.ProbeOutName;
                if (!File.Exists(ProbeFullFileName))
                {
                    using (File.Create(ProbeFullFileName)) { }
                }

                StringBuilder str_ProreportHead = new StringBuilder();
                StringBuilder str_FontHead = new StringBuilder();
                StringBuilder str_FontData = new StringBuilder();
                using (StreamWriter fileWriter = new StreamWriter(ProbeFullFileName, false, Encoding.Default))
                {
                    //写入报表项
                    foreach (Measure.MeasureFontItemData item in measureOutData.FontItemDatas)
                    {
                        str_FontHead.Append(item.HeadText + ",");
                        str_FontData.Append(item.Value + ",");
                    }
                    if (str_FontHead.Length != 0)
                    {
                        fileWriter.WriteLine(str_FontHead);//写入头
                        fileWriter.WriteLine(str_FontData);//写入数据
                    }

                    //写入量测点数据
                    foreach (Measure.MeasureItemData item in measureOutData.ItemDatas)
                    {
                        str_ProreportHead.Append(item.HeadText + ",");
                    }
                    fileWriter.WriteLine(str_ProreportHead.ToString());//写入数据头
                    //先写头文件，然后再写数据
                    for (int i = 0; i < measureOutData.ProbeFileOutData.Count; i++)
                    {
                        string data = measureOutData.ProbeFileOutData[i];
                        fileWriter.WriteLine(data);
                    }
                    fileWriter.Flush();
                    fileWriter.Close();
                }
                measureOutData.ProbeOutBaseFilePath = fileDir + "\\Measure\\" + measureOutData.ProbeOutName;//点测路径sunDH
                #endregion

                #region 是否移动至统一文件夹上
                if (fileColDir != null)
                {
                    //复制点测文件至本地OK路径
                    if (File.Exists(measureOutData.ProbeOutBaseFilePath))
                    {
                        if (!Directory.Exists(fileColDir))
                        {
                            Directory.CreateDirectory(fileColDir);
                        }
                        using (File.Create(fileColDir + "\\MeasureFlag" + index + measureOutData.ProbeOutName)) { }
                        File.Copy(measureOutData.ProbeOutBaseFilePath, fileColDir + "\\MeasureFlag" + index + measureOutData.ProbeOutName, true);
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                //
                //异常
                return;
            }
            return;
        }
        public static string  OutUpdatePath;
        #endregion
   
        #region 私有方法
   

        /// <summary>
        /// 参数初始化
        /// </summary>
        private void InitParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(OutResultFileHelperParam));
              
                if (File.Exists(ParamFilePath))
                {
                    using (Stream stream = new FileStream(ParamFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        outReportHelperParam = xs.Deserialize(stream) as OutResultFileHelperParam;
                        stream.Close();
                    }
                }
                else
                {
                    outReportHelperParam = new OutResultFileHelperParam();
                }

            }
            catch (Exception ex)
            {
                Log.Error("报表生成参数对象生成异常");
                Log.Exception(ex);
            }
         

        }
        private void Save(OutResultFileHelperParam param)
        {
            outReportHelperParam = param;
            SaveParam();
        }

        /// <summary>
        /// 保存检测项参数，以及匹配参数
        /// </summary>
        public void SaveParam()
        {
            try
            {
                XmlSerializer xs = new XmlSerializer(typeof(OutResultFileHelperParam));
                using (Stream stream = new FileStream(ParamFilePath, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    xs.Serialize(stream, outReportHelperParam);
                    stream.Close();
                }
            }
            catch(Exception ex)
            {
                Log.Error("报表输出::保存参数异常");
                Log.Exception(ex);
            }
        }

        #endregion
    }

    /// <summary>
    /// 报表输出对象参数
    /// </summary>
    public class OutResultFileHelperParam
    { 
        public enum ReportDataColType
        {
            方法名,
            Bin
        }
        public OutResultFileHelperParam()
        {

        }


        ///// <summary>
        ///// 对象名称-对应方案名称
        ///// </summary>
        //public string CurProductName = "";

        /// <summary>
        /// 检测方案的文件夹路径
        /// </summary>
        public string ProductDir = "C:\\Products";

        /// <summary>
        /// 需不需要合档
        /// </summary>
        public bool NeedCombine;

        public ReportDataColType eReportDataColType = ReportDataColType.方法名;

        /// <summary>
        /// 是否上传至网络
        /// </summary>
        public bool IsUpLoad = false;

        /// <summary>
        /// 报表项
        /// </summary>
        public List<Report.Report> reports = new List<Report.Report>();

        /// <summary>
        /// 未合档的点测文件输出
        /// </summary>
        public List<ProbeFile.ProbeFile> probeFiles = new List<ProbeFile.ProbeFile>();

        //量测项
        public List<Measure.MeasureReportFile> measureFiles = new List<Measure.MeasureReportFile> ();


        public List<string> list_methMesCol = new List<string>();

        /// <summary>
        /// 检测瑕疵在哪项拿区的类型
        /// </summary>
        public List<string> BList_InspectMethTypes=new List<string>();

        /// <summary>
        /// 检测瑕疵在哪项拿区的类型
        /// </summary>
        public List<string> BList_InspectMethBin = new List<string>();

        /// <summary>
        /// 单独Bin
        /// </summary>
        public List<string> List_InspectMethSingleBin = new List<string>();
        /// <summary>
        /// 检测瑕疵在哪项拿区的类型
        /// </summary>
        public List<string> BList_InspectBinWithMethTypes = new List<string>();
        /// <summary>
        /// 用来卡控良率的报表
        /// </summary>
        public string JudgeReport = "";

        /// <summary>
        /// 报表良率卡控项
        /// </summary>
        public List<YeildControl> yeildControls = new List<YeildControl>();
    }


    #region 自定义报表输出各类模板
    public class OutResultFileDatas
    {
        [XmlIgnore]
        public List<ProbeOutData> probeOutDatas = new List<ProbeOutData>();
        public void ClearData()
        {
            foreach(ProbeOutData item in probeOutDatas)
            {
                item.ClearData();
            }
        }
    }
     
    /// <summary>
    /// 报表文件数据
    /// </summary>
    public class ReportOutData
    {
     
        /// <summary>
        /// 报表各项数据
        /// </summary>
        public List<ReportItemData> reportItemDatas=new List<ReportItemData>();

        public List<ReportFontItemData> reportFontItemDatas=new List<ReportFontItemData>();

        public List<ReportDataHeadTextData> reportDataHeadTextDatas=new List<ReportDataHeadTextData>();

        /// <summary>
        /// 输出报表标题数据
        /// </summary>
        public string reportOutHeadData = "";
        /// <summary>
        /// 输出报表值数据
        /// </summary>
        public string reportOutValueData = "";
        /// <summary>
        /// 报表输出名称
        /// </summary>
        public string ReportOutName = "";

        /// <summary>
        /// 报表输出名组成
        /// </summary>
        public string ReportOutNameComponent;

     
        /// <summary>
        /// 是否用来判断
        /// </summary>
        public bool isYeildControl;
        /// <summary>
        /// 是否输出文件
        /// </summary>
        public bool isOutFile;
        /// <summary>
        /// 是否保存在同一文件上
        /// </summary>
        public bool isSaveOnSameFile;
        /// <summary>
        /// 是否输出文件
        /// </summary>
        public bool OutScanReport = false;
        /// <summary>
        /// 报表写入样式
        /// </summary>
        public Report.ReportWriteType ReportWriteType = Report.ReportWriteType.横向;

        /// <summary>
        /// 报表基础路径
        /// </summary>
        public string ReportOutBaseFilePath = "";

    }
    /// <summary>
    /// 报表各项输出数据
    /// </summary>
    public class ReportItemData
    {
        public ReportItemData()
        {

        }
        public ReportItemData(string headText,int floatCount,string unit,bool isOut,string splitSymbol)
        {
            this.HeadText = headText;
            this.FloatCount = floatCount;
            this.Unit = unit;
            this.IsOut = isOut;
            this.SpiltSymbol = splitSymbol;
        }
        /// <summary>
        /// 是否输出该项
        /// </summary>
        public bool IsOut;
        /// <summary>
        /// 各项行标题
        /// </summary>
        public string HeadText = "";
        /// <summary>
        /// 要输出的内容
        /// </summary>
        public string Value = "";
        /// <summary>
        /// 小数点位
        /// </summary>
        public int FloatCount = 0;

        /// <summary>
        /// 分割符
        /// </summary>
        public string SpiltSymbol = "";
        /// <summary>
        /// 单位
        /// </summary>
        public string Unit = "";

        public List<string> Datas = new List<string>();

        public string GenMes(List<ReportDataHeadTextData> headText)
        {
            StringBuilder mes =new StringBuilder();
            string data = "";
            try
            {
                for (int i = 0; i < headText.Count; i++)
                {
                    if (i != 0)
                    {
                        mes.Append(",");
                    }

                    if (headText[i].DefectData == ScanDefectData.名称.ToString())
                    {
                        data = HeadText;
                    }
                    else if (headText[i].DefectData == ScanDefectData.优先NG数.ToString())
                    {
                        data = Datas[(int)ScanDefectData.优先NG数];
                    }
                    else if (headText[i].DefectData == ScanDefectData.优先NG率.ToString())
                    {
                        data = Datas[(int)ScanDefectData.优先NG率];
                    }
                    else if (headText[i].DefectData == ScanDefectData.瑕疵NG数.ToString())
                    {
                        data = Datas[(int)ScanDefectData.瑕疵NG数];
                    }
                    else if (headText[i].DefectData == ScanDefectData.瑕疵NG率.ToString())
                    {
                        data = Datas[(int)ScanDefectData.瑕疵NG率];
                    }
                    if (FloatCount > 0 && Regex.IsMatch(data, @"^[+-]?\d*[.]?\d*$"))
                    {
                        data = Convert.ToDouble(data).ToString("f" + FloatCount);
                        data = data + Unit;
                    }
                    else
                    {
                        data = data + Unit;
                    }
                    mes.Append(data);
                }
            }
            catch (Exception ex)
            {

            }
        
            return mes.ToString();
        }


    }
    /// <summary>
    /// 报表各项输出数据
    /// </summary>
    public class ReportFontItemData
    {
        public ReportFontItemData()
        {

        }
        public ReportFontItemData(string headText, string splitSymbol)
        {
            this.HeadText = headText;
        }

        /// <summary>
        /// 各项行标题
        /// </summary>
        public string HeadText = "";
        /// <summary>
        /// 要输出的内容
        /// </summary>
        public string Value = "";
        /// <summary>
        /// 分割符
        /// </summary>
        public string SplitSymbol = ",";


        public string GenSanMes()
        {
            return HeadText + SplitSymbol + Value;
        }

    }
    /// <summary>
    /// 报表各项输出数据
    /// </summary>
    public class ReportDataHeadTextData
    {
        public ReportDataHeadTextData()
        {

        }
        public ReportDataHeadTextData(string headText, string defectData)
        {
            this.HeadText = headText;
            this.DefectData = defectData;
        }

        /// <summary>
        /// 各项行标题
        /// </summary>
        public string HeadText = "";
        /// <summary>
        /// 要输出的内容
        /// </summary>
        public string DefectData;
    }

    /// <summary>
    /// 报表各项输出模板
    /// </summary>
    public class ReportItemModel
    {
        public enum RationAllNumType
        {
            检测总数,
            来源总数,
            合档后总数,
        }

        /// <summary>
        /// 是否输出该项
        /// </summary>
        public bool IsOut { get; set; } = true;

        /// <summary>
        /// 数据组成
        /// </summary>
        public string DataComponent { get; set; } = "";


        /// <summary>
        /// 输出比例
        /// </summary>
        public bool OutDefectRation { get; set; } = false;
        /// <summary>
        /// 输出所有占比信息
        /// </summary>
        public bool OutAllMes { get; set; } = false;
        /// <summary>
        /// 统计所有瑕疵数目
        /// </summary>
        public bool UseAllItemNum { get; set; } = false;
        public RationAllNumType mRationAllNumType { get; set; } = RationAllNumType.合档后总数;


      
        /// <summary>
        /// 数据组成
        /// </summary>
        public string DataComponentWithBin { get; set; } = "";
        /// <summary>
        /// 行标题
        /// </summary>
        public string HeadText  { get; set; }

        /// <summary>
        /// 小数点位
        /// </summary>
        public int floatCount = 0;
        /// <summary>
        /// 小数点位
        /// </summary>
        public string SpiltSymbol = "";
        /// <summary>
        /// 单位
        /// </summary>
        public string unit = "";
    }


    /// <summary>
    /// 点测文件输出的数据
    /// </summary>
    [XmlInclude(typeof(CombineProbeOutData))]
    [XmlInclude(typeof(NoCombineProbeOutData))]
    [XmlInclude(typeof(CombineSelfOutData))]
    [XmlInclude(typeof(Measure.SelfMeasureOutData))]
    public class ProbeOutData
    {
        public ProbeOutData()
        { }
        public ProbeOutData(string name)
        {
            this.Name = name;
        }
        public string Name = "";
        /// <summary>
        /// 来源档名称
        /// </summary>
        public string ProbeOutName = "";
        /// <summary>
        /// 读取点测文件后的数据统计
        /// </summary>
        public ProbeFile.ResultData combineResultData = new ProbeFile.ResultData();
        /// <summary>
        /// 输出的报表文件数据
        /// </summary>
        public List<ReportOutData> reportOutDatas=new List<ReportOutData>();
        /// <summary>
        /// 报表输出的数据
        /// </summary>
        public List<string> ProbeFileOutData = new List<string>();

        /// <summary>
        /// 点测文件输出路径
        /// </summary>
        public string ProbeOutBaseFilePath = "";

        public string ResultMesShow { get; set; } = "";

        /// <summary>
        /// 是否输出文件
        /// </summary>
        public bool IsOutFile;
        
        public void ClearData()
        {
            if(ProbeFileOutData != null)
                ProbeFileOutData.Clear();
        }
    }

    /// <summary>
    /// 合档点测文件输出的数据
    /// </summary>
    public class CombineProbeOutData : ProbeOutData
    {
        public CombineProbeOutData()
        {

        }
        public CombineProbeOutData(string name):base(name)
        {

        }


        /// <summary>
        /// 来源档的原始数据
        /// </summary>
        public List<string> ProbeFileOriData = new List<string>();


        /// <summary>
        /// 点测没匹配到，但是AOI匹配到了，需要在点测的数据上补上
        /// </summary>
        public List<string> ProbeMatchErrorList = new List<string>();


   
    }
    /// <summary>
    /// 不合档点测文件输出的数据
    /// </summary>
    public class NoCombineProbeOutData:ProbeOutData
    {
        public NoCombineProbeOutData() 
        {

        }
        public NoCombineProbeOutData(string name):base(name)
        {

        }
        /// <summary>
        /// 点测前置各项数据
        /// </summary>
        public List<ProbeFontItemData> probeFontItemDatas = new List<ProbeFontItemData>();

        /// <summary>
        /// 点测各项数据
        /// </summary>
        public List<ProbeItemData> probeItemDatas = new List<ProbeItemData>();
    }
    /// <summary>
    /// 自己合档文件输出数据
    /// </summary>
    public class CombineSelfOutData:ProbeOutData 
    {
        public CombineSelfOutData()
        {
            
        }
        public CombineSelfOutData(string name):base (name)
        {
            
        }
        /// <summary>
        /// 点测前置各项数据
        /// </summary>
        public List<ProbeFontItemData> probeFontItemDatas = new List<ProbeFontItemData> ();

        /// <summary>
        /// 点测各项数据
        /// </summary>
        public List<ProbeItemData> probeItemDatas = new List<ProbeItemData> ();

       
    }
    /// <summary>
    /// 点测各项输出数据
    /// </summary>
    public class ProbeItemData
    {
        public ProbeItemData()
        { }
        public ProbeItemData(string headText)
        {
            this.HeadText = headText;
        }
        public string HeadText = "";
        /// <summary>
        /// 要输出的内容
        /// </summary>
        [XmlIgnore]
        public string Value = "";
    }
    /// <summary>
    /// 点测前置各项输出数据
    /// </summary>
    public class ProbeFontItemData
    {
        public ProbeFontItemData()
        { }
        public ProbeFontItemData(string headText)
        {
            this.HeadText = headText;
        }
    public ProbeFontItemData(string headText, string splitSymbol)
        {
            this.HeadText = headText;
            this.SplitSymbol = splitSymbol;
        }
        public string HeadText = "";
        [XmlIgnore]
        public string Value = "";
        public string SplitSymbol = ",";
    }

    /// <summary>
    /// 点测前置各项输出模板
    /// </summary>
    public class ProbeFontItemModel
    {
        public string HeadText = "";

        /// <summary>
        /// 数据组成
        /// </summary>
        public string DataComponent = "";
        /// <summary>
        /// 要输出的内容
        /// </summary>
        [XmlIgnore]
        public string Value = "";
        /// <summary>
        /// 分割符
        /// </summary>
        public string SplitSymbol = ",";
    }
    /// <summary>
    /// 点测输出内容模板
    /// </summary>
    public class ProbeItemModel
    {
        public string HeadText = "";

        /// <summary>
        /// 数据组成
        /// </summary>
        public string DataComponent = "";

        /// <summary>
        /// 要输出的内容
        /// </summary>
        [XmlIgnore]
        public string Value = "";
    }
    #endregion


    public class InspectTypeData
    {
        /// <summary>
        /// 检测瑕疵在哪项哪区的类型
        /// </summary>
        public List<string> BList_InspectMethTypes=new List<string>();
        /// <summary>
        /// 检测瑕疵定义的Bin值类型
        /// </summary>
        public List<string> BList_InspectMethBin = new List<string>();
        public List<string> BList_InspectMethTypeWithBin = new List<string>();
    }

    public class ReportYeildControlMes
    {
        public ReportYeildControlMes() { }
        public ReportYeildControlMes(string reportName, BindingList<YeildControl> yeildControls)
        {
            ReportName = reportName;
            YeildControls = yeildControls;
        }
        public string ReportName { get; set; }

        public BindingList<YeildControl> YeildControls;
    }
}
