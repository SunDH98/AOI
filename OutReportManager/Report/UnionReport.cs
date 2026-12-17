using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutReportManager.Report
{
    public class UnionReport : Report
    {
        public UnionReport(string reportName):base (reportName)
        {
           
        }
        public UnionReport()
        {

        }

        public BindingList<UnionReportItemModel> unionReportItemModels = new BindingList<UnionReportItemModel>();


        /// <summary>
        /// 计算报表各项的数据
        /// </summary>
        /// <param name="reportPublicDatas"></param>
        /// <param name="InspectDefectsNum"></param>
        public void CalUnionData(List<publicReportNeedData> reportPublicDatas,List<ReportOutData> searchReportOutDatas, ReportOutData reportOutData)
        {
            try
            {
                string[] reportNameItem = ReportNameComponent.Split('+');
                publicReportNeedData publicReportNeedData;
                for (int i = 0; i < reportNameItem.Length; i++)
                {
                    publicReportNeedData = reportPublicDatas.Find(s => s.Name == reportNameItem[i]);
                    if (publicReportNeedData != null)
                    {
                        reportNameItem[i] = publicReportNeedData.Value.ToString();
                    }

                }
                //定义报表输出名称
                reportOutData.ReportOutName = string.Join("", reportNameItem);
                reportOutData.reportItemDatas = new List<ReportItemData>();
                //统计各项瑕疵
                foreach (UnionReportItemModel item in unionReportItemModels)
                {
                    ReportOutData searchReportData = searchReportOutDatas.Find(s => s.ReportOutNameComponent.Equals(item.ReportForm));
                    if (searchReportData != null)
                    {
                        ReportItemData searchData = searchReportData.reportItemDatas.Find(s => s.HeadText.Equals(item.HeadText));
                        if (searchData != null)
                        {
                            ReportItemData reportItemData = new ReportItemData(searchData.HeadText, searchData.FloatCount, searchData.Unit, item.IsOut, searchData.SpiltSymbol);
                            reportItemData.Value = searchData.Value;
                            reportOutData.reportItemDatas.Add(reportItemData);
                        }
                        else
                        {
                            ReportItemData reportItemData = new ReportItemData("NoAimData:" + item.HeadText + "|" + item.ReportForm, 0, "", item.IsOut, "");
                            reportOutData.reportItemDatas.Add(reportItemData);
                        }
                    }
                    else
                    {
                        ReportItemData reportItemData = new ReportItemData("NoAimReport:" + item.HeadText + "|" + item.ReportForm, 0, "", item.IsOut, "");
                        reportOutData.reportItemDatas.Add(reportItemData);
                    }

                   
                }
            }
            catch (Exception ex)
            {
                Log.Error("报表统计数据出现异常");
                Log.Exception(ex);
            }

        }

    }

    public class UnionReportItemModel
    {
        /// <summary>
        /// 是否输出该项
        /// </summary>
        public bool IsOut { get; set; } = true;

        /// <summary>
        /// 行标题
        /// </summary>
        public string HeadText { get; set; } = "";

        /// <summary>
        /// 哪一份报表数据
        /// </summary>
        public string ReportForm { get; set; } = "";
    }
}
