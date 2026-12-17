using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace OutReportManager.Report
{
    [XmlInclude(typeof(ProbeDataReport))]
    [XmlInclude(typeof(UnionReport))]
    [XmlInclude(typeof(ScanReport))]
    public class Report 
    {
        public Report(string reportName)
        {
            this.ReportNameComponent = reportName;
        }
        public Report()
        {

        }

        public ReportParam reportParam = new ReportParam();


        /// <summary>
        /// 该报表的名称，即由哪些数据组成
        /// </summary>
        public string ReportNameComponent = "";


        /// <summary>
        /// 报表每项
        /// </summary>
        public BindingList<ReportItemModel> reportDataCols = new BindingList<ReportItemModel>();



        /// <summary>
        /// 计算报表各项的数据
        /// </summary>
        /// <param name="reportPublicDatas"></param>
        /// <param name="InspectDefectsNum"></param>
        public void CalReportModelData(List<publicReportNeedData> reportPublicDatas, List<InspectDefectInfo> InspectDefectsNum, List<InspectDefectInfo> InspectDefectsRegionNum, ReportOutData reportOutData, ReportDataCalType dataCalType, OutResultFileHelperParam.ReportDataColType coltype = OutResultFileHelperParam.ReportDataColType.方法名)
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
                if (this is ScanReport)
                {
                    ScanReport item = this as ScanReport;
                    item.CalScanData(reportPublicDatas, reportOutData, InspectDefectsNum, InspectDefectsRegionNum);
                }

                //统计各项瑕疵
                foreach (ReportItemModel item in reportDataCols)
                {
                    ReportItemData reportItemData = new ReportItemData(item.HeadText, item.floatCount, item.unit, item.IsOut, item.SpiltSymbol);
                    string DataComponent = "";
                    switch (coltype)
                    {
                        case OutResultFileHelperParam.ReportDataColType.方法名:
                            DataComponent = item.DataComponent;
                            break;
                        case OutResultFileHelperParam.ReportDataColType.Bin:
                            DataComponent = item.DataComponentWithBin;
                            break;
                        default:
                            break;
                    }
                    if (DataComponent != null)
                    {
                        string value = "";
                        if (DataComponent.Contains(','))
                        {
                            string[] mes = DataComponent.Split(',');
                            string itemValue = "";

                            for (int i = 0; i < mes.Length; i++)
                            {
                                if (i != 0)
                                {
                                    value += ",";
                                }
                                if (GetReportItemResult(item, mes[i], reportPublicDatas, InspectDefectsNum, InspectDefectsRegionNum, out itemValue))
                                {
                                    value += itemValue;
                                }
                                else
                                {
                                    value += "Error::统计失败||" + mes[i] + "||";
                                }

                            }
                            reportItemData.Value = value;
                        }
                        else
                        {
                            if (GetReportItemResult(item, DataComponent, reportPublicDatas, InspectDefectsNum, InspectDefectsRegionNum, out value))
                            {
                                reportItemData.Value = value;
                            }
                            else
                            {
                                reportItemData.Value = "Error::统计失败" + item.HeadText;
                            }
                        }

                        #region old
                        //if (!item.OutDefectRation)
                        //{
                        //    string value = "";
                        //    if (DataComponent.Contains(','))
                        //    {
                        //        string[] mes = DataComponent.Split(',');
                        //        string itemValue = "";

                        //        for (int i = 0; i < mes.Length; i++)
                        //        {
                        //            if (i != 0)
                        //            {
                        //                value += ",";
                        //            }
                        //            if (GetReportItemResult(item, mes[i], reportPublicDatas, InspectDefectsNum, InspectDefectsRegionNum, out itemValue))
                        //            {
                        //                value += itemValue;
                        //            }
                        //            else
                        //            {
                        //                value += "Error::统计失败||" + mes[i] + "||";
                        //            }

                        //        }
                        //        reportItemData.Value = value;
                        //    }
                        //    else
                        //    {
                        //        if (GetReportItemResult(item, DataComponent, reportPublicDatas, InspectDefectsNum, InspectDefectsRegionNum, out value))
                        //        {
                        //            reportItemData.Value = value;
                        //        }
                        //        else
                        //        {
                        //            reportItemData.Value = "Error::统计失败" + item.HeadText;
                        //        }
                        //    }
                        //}
                        //else
                        //{

                        //    string replaceData = GetSectionDataToCalDefectRation(item, DataComponent, reportPublicDatas, InspectDefectsRationNum, dataCalType, item.OutAllMes);
                        //    if (replaceData.Contains("CalResult$"))
                        //    {
                        //        reportItemData.Value = replaceData.Split('$').Last();
                        //    }
                        //    else if (replaceData.Contains("AllMes$"))
                        //    {
                        //        string value = replaceData.Split('$').Last();
                        //        string[] datas = value.Split(',');
                        //        foreach (string mes in datas)
                        //        {
                        //            reportItemData.Datas.Add(mes);
                        //        }
                        //        reportItemData.Value = datas.Last();
                        //    }
                        //    else
                        //    {
                        //        reportItemData.Value = replaceData;
                        //    }
                        //}
                        #endregion 
                    }
                    else
                    {
                        reportItemData.Value = "Error::数据组成为空,统计失败";
                    }
                    reportOutData.reportItemDatas.Add(reportItemData);
                }
            }
            catch (Exception ex)
            {
                Log.Error("报表统计数据出现异常");
                Log.Exception(ex);
            }

        }







        public bool GetReportItemResult(ReportItemModel itemModel, string DataComponent, List<publicReportNeedData> reportPublicDatas, List<InspectDefectInfo> InspectDefectsNum, List<InspectDefectInfo> InspectDefectsRegionNum,out string value)
        {
            value = "";
            try
            {
                if (DataComponent.Contains('('))
                {
                    string itemData = DataComponent;
                    //拿到最外圈括号内的公式,(剔除括号)
                    int a = DataComponent.IndexOf('(');
                    int b = DataComponent.LastIndexOf(')') + 1;
                    int length = b - a;
                    string sectionData = DataComponent.Substring(a, length);
                    string canData = sectionData.Substring(sectionData.IndexOf('(') + 1, sectionData.LastIndexOf(')') - 1);
                    string replaceData = GetSectionData(itemModel,canData, reportPublicDatas, InspectDefectsNum, InspectDefectsRegionNum);
                    itemData = itemData.Replace(sectionData, replaceData);

                    replaceData = GetSectionData(itemModel,itemData, reportPublicDatas, InspectDefectsNum, InspectDefectsRegionNum);

                    if (replaceData.Contains("CalResult$"))
                    {
                        value = replaceData.Split('$').Last();
                    }
                    else
                    {
                        value = replaceData;
                    }
                    
                }
                else
                {
                    string replaceData = GetSectionData(itemModel,DataComponent, reportPublicDatas, InspectDefectsNum, InspectDefectsRegionNum);
                    if (replaceData.Contains("CalResult$"))
                    {
                        value = replaceData.Split('$').Last();
                    }
                    else
                    {
                        value = replaceData;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("获取报表单项数据出现异常"+ DataComponent);
                Log.Exception(ex);
                return false;
            }
        
        }

        /// <summary>
        /// 获取括号内计算公式结果
        /// </summary>
        /// <param name="section">传入公式不包含外圈括号</param>
        /// <param name="reportPublicDatas"></param>
        /// <param name="InspectDefectsNum"></param>
        /// <returns></returns>
        private string GetSectionData(ReportItemModel itemModel, string section, List<publicReportNeedData> reportPublicDatas, List<InspectDefectInfo> InspectDefectsNum, List<InspectDefectInfo> InspectRegionDefectsNum)
        {
            //section = section.Substring(1, section.Length - 2);
            publicReportNeedData publicReportNeedData;
            if (section.Contains("("))
            {
                int a = section.IndexOf('(');
                int b = section.LastIndexOf(')') + 1;
                int length = b - a;
                string sectionData = section.Substring(a, length);
                string canData = sectionData.Substring(sectionData.IndexOf('(') + 1, sectionData.LastIndexOf(')') - 1);

                string replaceData = GetSectionData(itemModel, canData, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                section = section.Replace(sectionData, replaceData);
                string value1 = "";
                string value2 = "";
                string[] data = Regex.Split(section, @"(?<=[+*/-])|(?=[+*/-])");
                List<string> dataList = new List<string>(data);

                //先乘除
                for (int i = 0; i < dataList.Count; i++)
                {
                    if (dataList[i].Equals("*"))
                    {
                        #region *
                        //获取运算符前后的两个数据
                        if (i - 1 >= 0)
                        {
                            value1 = GetComData(dataList[i - 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                        }

                        if (i + 1 <= dataList.Count)
                        {
                            value2 = GetComData(dataList[i + 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                        }
                        dataList[i] = Calculation('*', value1, value2).ToString();
                        dataList.RemoveAt(i + 1);
                        dataList.RemoveAt(i - 1);
                        i--;
                        #endregion
                    }
                    else if (dataList[i].Equals("/"))
                    {
                        #region /
                        //获取运算符前后的两个数据
                        if (i - 1 >= 0)
                        {
                            value1 = GetComData(dataList[i - 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                        }

                        if (i + 1 <= dataList.Count)
                        {
                            value2= GetComData(dataList[i + 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                        }
                        dataList[i] = Calculation('/', value1, value2).ToString();
                        dataList.RemoveAt(i + 1);
                        dataList.RemoveAt(i - 1);
                        i--;
                        #endregion
                    }
                }
                //再相加
                for (int i = 0; i < dataList.Count; i++)
                {
                    if (dataList[i].Equals("+"))
                    {
                        #region +
                        if (i - 1 >= 0)
                        {
                            value1 = GetComData(dataList[i - 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                        }

                        if (i + 1 <= dataList.Count)
                        {
                            value2 = GetComData(dataList[i + 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                        }
                        dataList[i] = Calculation('+', value1, value2).ToString();
                        dataList.RemoveAt(i + 1);
                        dataList.RemoveAt(i - 1);
                        i--;
                        #endregion
                    }
                    else if (dataList[i].Equals("-"))
                    {
                        #region -
                        //获取运算符前后的两个数据
                        if (i - 1 >= 0)
                        {
                            value1 = GetComData(dataList[i - 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                        }

                        if (i + 1 <= dataList.Count)
                        {
                            value2 = GetComData(dataList[i + 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                        }
                        dataList[i] = Calculation('-', value1, value2).ToString();
                        dataList.RemoveAt(i + 1);
                        dataList.RemoveAt(i - 1);
                        i--;
                        #endregion
                    }
                }
                return "CalResult$" + dataList[0].ToString();

            }
            else
            {
                string value1 = "";
                string value2 = "";

                //根据运算符分割并保留分割符
                string[] data = section.Split(new char[] { '(', ')' });
                data = Regex.Split(section, @"(?<=[+*/-])|(?=[+*/-])");
                List<string> dataList = new List<string>(data);
                if (dataList.Count > 1)
                {
                    //先乘除
                    for (int i = 0; i < dataList.Count; i++)
                    {

                        if (dataList[i].Equals("*"))
                        {
                            #region *
                            //获取运算符前后的两个数据
                            if (i - 1 >= 0)
                            {
                                value1 = GetComData(dataList[i - 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                            }

                            if (i + 1 <= dataList.Count)
                            {
                                value2 = GetComData(dataList[i + 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                            }
                            dataList[i] = Calculation('*', value1, value2).ToString();
                            dataList.RemoveAt(i + 1);
                            dataList.RemoveAt(i - 1);
                            i--;
                            #endregion
                        }
                        else if (dataList[i].Equals("/"))
                        {
                            #region /
                            //获取运算符前后的两个数据
                            if (i - 1 >= 0)
                            {
                                value1 = GetComData(dataList[i - 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                            }

                            if (i + 1 <= dataList.Count)
                            {
                                value2 = GetComData(dataList[i + 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                            }
                            dataList[i] = Calculation('/', value1, value2).ToString();
                            dataList.RemoveAt(i + 1);
                            dataList.RemoveAt(i - 1);
                            i--;
                            #endregion
                        }
                    }
                    //再相加
                    for (int i = 0; i < dataList.Count; i++)
                    {
                        if (dataList[i].Equals("+"))
                        {
                            #region +
                            if (i - 1 >= 0)
                            {
                                value1 = GetComData(dataList[i - 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                            }

                            if (i + 1 <= dataList.Count)
                            {
                                value2 = GetComData(dataList[i + 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                            }
                            dataList[i] = Calculation('+', value1, value2).ToString();
                            dataList.RemoveAt(i + 1);
                            dataList.RemoveAt(i - 1);
                            i--;
                            #endregion
                        }
                        else if (dataList[i].Equals("-"))
                        {
                            #region -
                            //获取运算符前后的两个数据
                            if (i - 1 >= 0)
                            {
                                value1 = GetComData(dataList[i - 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                            }

                            if (i + 1 <= dataList.Count)
                            {
                                value2 = GetComData(dataList[i + 1], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                            }
                            dataList[i] = Calculation('-', value1, value2).ToString();
                            dataList.RemoveAt(i + 1);
                            dataList.RemoveAt(i - 1);
                            i--;
                            #endregion
                        }
                    }
                    return "CalResult$" + dataList[0].ToString();
                }
                else
                {
                   
                    return GetComData(dataList[0], itemModel, reportPublicDatas, InspectDefectsNum, InspectRegionDefectsNum);
                }

            }
        }

        public string GetComData(string data, ReportItemModel itemModel, List<publicReportNeedData> reportPublicDatas, List<InspectDefectInfo> InspectDefectsNum, List<InspectDefectInfo> InspectRegionDefectsNum)
        {
            string value;
            publicReportNeedData publicReportNeedData = reportPublicDatas.Find(s => s.Name == data);
            if (publicReportNeedData != null)
            {
                value = publicReportNeedData.Value.ToString();
            }
            else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(data); }) != null)
            {

                if (itemModel.UseAllItemNum)
                {
                    if (itemModel.OutDefectRation)
                    {
                        double all = 0;
                        switch (itemModel.mRationAllNumType)
                        {
                            case ReportItemModel.RationAllNumType.检测总数:
                                all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("检测总数")).Value);
                                break;
                            case ReportItemModel.RationAllNumType.来源总数:
                                all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("检测总数")).Value);
                                break;
                            case ReportItemModel.RationAllNumType.合档后总数:
                                all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("合档后总数_含空洞")).Value);
                                break;
                            default:
                                break;
                        }
                        value = InspectDefectsNum.Find(s => { return s.DefectName.Equals(data); }).GetDefectRationInAll(all);
                    }
                    else
                    {
                        value = InspectDefectsNum.Find(s => { return s.DefectName.Equals(data); }).ItemNum.ToString();
                    }
                }
                else
                {
                    if (itemModel.OutDefectRation)
                    {
                        double all = 0;
                        switch (itemModel.mRationAllNumType)
                        {
                            case ReportItemModel.RationAllNumType.检测总数:
                                all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("检测总数")).Value);
                                break;
                            case ReportItemModel.RationAllNumType.来源总数:
                                all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("检测总数")).Value);
                                break;
                            case ReportItemModel.RationAllNumType.合档后总数:
                                all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("合档后总数_含空洞")).Value);
                                break;
                            default:
                                break;
                        }
                        value = InspectDefectsNum.Find(s => { return s.DefectName.Equals(data); }).GetDefectRation(all);
                    }
                    else
                    {
                        value = InspectDefectsNum.Find(s => { return s.DefectName.Equals(data); }).Num.ToString();
                    }
                   
                }
            }
            else if (InspectRegionDefectsNum!=null&& InspectRegionDefectsNum.Find(s => { return s.DefectName.Equals(data); }) != null)
            {
                if (itemModel.UseAllItemNum)
                {
                    if (itemModel.OutDefectRation)
                    {
                        double all = 0;
                        switch (itemModel.mRationAllNumType)
                        {
                            case ReportItemModel.RationAllNumType.检测总数:
                                all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("检测总数")).Value);
                                break;
                            case ReportItemModel.RationAllNumType.来源总数:
                                all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("检测总数")).Value);
                                break;
                            case ReportItemModel.RationAllNumType.合档后总数:
                                all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("合档后总数_含空洞")).Value);
                                break;
                            default:
                                break;
                        }
                        value = InspectRegionDefectsNum.Find(s => { return s.DefectName.Equals(data); }).GetDefectRationInAll(all);
                    }
                    else
                    {
                        value = InspectRegionDefectsNum.Find(s => { return s.DefectName.Equals(data); }).ItemNum.ToString();
                    }
                }
                else
                {
                    if (itemModel.OutDefectRation)
                    {
                        double all = 0;
                        switch (itemModel.mRationAllNumType)
                        {
                            case ReportItemModel.RationAllNumType.检测总数:
                                all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("检测总数")).Value);
                                break;
                            case ReportItemModel.RationAllNumType.来源总数:
                                all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("检测总数")).Value);
                                break;
                            case ReportItemModel.RationAllNumType.合档后总数:
                                all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("合档后总数_含空洞")).Value);
                                break;
                            default:
                                break;
                        }
                        value = InspectRegionDefectsNum.Find(s => { return s.DefectName.Equals(data); }).GetDefectRation(all);
                    }
                    else
                    {
                        value = InspectRegionDefectsNum.Find(s => { return s.DefectName.Equals(data); }).Num.ToString();
                    }
                }

            }
            else if (data.ToString().Contains("CalResult$"))
            {
                value = data.ToString().Split('$').Last();
            }
            else if (Regex.IsMatch(data.ToString(), @"^[+-]?\d*[.]?\d*$"))
            {
                value = data.ToString();
            }
            else
            {
                //value1 = "Error:" + dataList[i - 1].ToString();
                value = data.ToString();
            }

            return value;
        }
        /// <summary>
        /// 获取括号内计算公式结果
        /// </summary>
        /// <param name="section">传入公式不包含外圈括号</param>
        /// <param name="reportPublicDatas"></param>
        /// <param name="InspectDefectsNum"></param>
        /// <returns></returns>
        private string GetSectionDataToCalDefectRation(ReportItemModel itemModel, string section, List<publicReportNeedData> reportPublicDatas, List<InspectDefectInfo> InspectDefectsNum ,ReportDataCalType dataCalType,bool OutAll)
        {

            double all = 0;
            switch (itemModel.mRationAllNumType)
            {
                case ReportItemModel.RationAllNumType.检测总数:
                    all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("检测总数")).Value);
                    break;
                case ReportItemModel.RationAllNumType.来源总数:
                    all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("检测总数")).Value);
                    break;
                case ReportItemModel.RationAllNumType.合档后总数:
                    all = Convert.ToDouble(reportPublicDatas.Find(s => s.Name.Equals("合档后总数_含空洞")).Value);
                    break;
                default:
                    break;
            }


            InspectDefectInfo defecctInfo = InspectDefectsNum.Find(s => { return s.DefectName.Equals(section); });
            if (defecctInfo != null)
            {
                if (OutAll)
                {
                    return "AllMes$" + defecctInfo.GetAllDefectMes(all);
                }
                else
                {
                    return "CalResult$" + defecctInfo.GetDefectRationInAll(all);
                }
            }
            return "Error:找不到相同类型瑕疵比例类型" + section.ToString();
        }
        /// <summary>
        /// 计算
        /// </summary>
        /// <param name="reportPublicData"></param>
        /// <param name="InspectDefectsNum"></param>
        /// <param name="Operator"></param>
        /// <param name="value1"></param>
        /// <param name="value2"></param>
        /// <returns></returns>
        private string Calculation(char Operator, string value1, string value2)
        {
            if (Regex.IsMatch(value1, @"^[+-]?\d*[.]?\d*$") && Regex.IsMatch(value2, @"^[+-]?\d*[.]?\d*$"))
            {

                switch (Operator)
                {
                    case '*':
                        return (Convert.ToDouble(value1) * Convert.ToDouble(value2)).ToString();

                    case '+':
                        return (Convert.ToDouble(value1) + Convert.ToDouble(value2)).ToString();

                    case '-':
                        return (Convert.ToDouble(value1) - Convert.ToDouble(value2)).ToString();

                    case '/':
                        if (Convert.ToDouble(value2) != 0)
                        {
                            return (Convert.ToDouble(value1) / Convert.ToDouble(value2)).ToString("f5");
                        }
                        else
                        {
                            return "0";
                        }
                    default:
                        return "Error";
                }
            }
            else
            {
                return "Error:" + value1 + "|" + value2;
            }

        }
    }

    public enum ReportDataCalType
    {
        纯AOI数据,
        原档AOI数据,
        合档数据,
        合档离散数据,
        合档内缩数据,
    }
    public enum ReportWriteType
    {
        横向,
        竖向
    }
    public class ReportParam
    {
        public bool isOutReport = false;
        /// <summary>
        /// 是否作为良率卡控的报表
        /// </summary>
        public bool isYeildControl = false;

        /// <summary>
        /// 统计数据类型
        /// </summary>
        public ReportDataCalType reportDataCalType = ReportDataCalType.合档数据;

        /// <summary>
        /// 统计数据类型
        /// </summary>
        public ReportWriteType reportWriteType = ReportWriteType.横向;

        /// <summary>
        /// 保存在同一文件内
        /// </summary>
        public bool isSaveOnSameReport = false;

        public bool OutScanReport = false;

        public List<string> InspectMethItem = new List<string>();

        public BindingList<YeildControl> yieldControl = new BindingList<YeildControl>();
        public BindingList<StatisticControl> statisticControl = new BindingList<StatisticControl>();
     
    }
   

}
