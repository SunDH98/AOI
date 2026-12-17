using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace OutReportManager.Report
{
    public class ScanReport : Report
    {
        public ScanReport(string reportName) : base(reportName)
        {

        }
        public ScanReport()
        {

        }

        /// <summary>
        /// 报表前置数据
        /// </summary>
        public BindingList<ScanReportFontItemModel> FontItemModel = new BindingList<ScanReportFontItemModel>();

        /// <summary>
        /// 报表数据标题
        /// </summary>
        public BindingList<ScanReportDataHeadTextModel> DataHeadTextModel = new BindingList<ScanReportDataHeadTextModel>();

        public void CalScanData(List<publicReportNeedData> reportPublicDatas, ReportOutData reportOutData, List<InspectDefectInfo> InspectDefectsNum, List<InspectDefectInfo> InspectRegionDefectsNum)
        {
            foreach (ScanReportFontItemModel item in FontItemModel)
            {
                string value;
                ReportFontItemData reportItemData = new ReportFontItemData(item.HeadText, item.SplitSymbol);
                if (GetReportItemResult(item,item.DataComponent, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum,out value))
                {
                    reportItemData.Value = value;
                }
                else
                {
                    reportItemData.Value = "GetError";
                }
                reportOutData.reportFontItemDatas.Add(reportItemData);
            }

            foreach (ScanReportDataHeadTextModel item in DataHeadTextModel)
            {
                ReportDataHeadTextData reportHeadTextData = new ReportDataHeadTextData(item.HeadText, item.DataComponent);
                reportOutData.reportDataHeadTextDatas.Add(reportHeadTextData);
            }
        }
    }

    public class ScanReportFontItemModel:ReportItemModel
    {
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

    public class ScanReportDataHeadTextModel
    {
        public string HeadText { get; set; } = "";

        /// <summary>
        /// 数据组成
        /// </summary>
        public string DataComponent { get; set; } = "";
        /// <summary>
        /// 要输出的内容
        /// </summary>
        [XmlIgnore]
        public string Value = "";
    }

}
