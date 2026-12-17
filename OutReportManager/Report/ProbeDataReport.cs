using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace OutReportManager.Report
{
    public class ProbeDataReport : Report
    {
        public ProbeDataReport(string reportName):base (reportName)
        {

        }
        public ProbeDataReport()
        {

        }


        /// <summary>
        /// 计算报表各项的数据
        /// </summary>
        /// <param name="reportPublicDatas"></param>
        /// <param name="InspectDefectsNum"></param>
        public void CalUnionData(List<publicReportNeedData> reportPublicDatas, List<InspectDefectInfo> InspectDefectsNum, ReportOutData reportOutData)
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
                foreach (ReportItemModel item in reportDataCols)
                {
                    ReportItemData reportItemData = new ReportItemData(item.HeadText, item.floatCount, item.unit, item.IsOut,item.SpiltSymbol);
                    string DataComponent = "";
                  
                     DataComponent = item.DataComponent;
                      
                    if (DataComponent != null)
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
                            string replaceData = GetSectionData(canData, reportPublicDatas, InspectDefectsNum);
                            itemData = itemData.Replace(sectionData, replaceData);

                            replaceData = GetSectionData(itemData, reportPublicDatas, InspectDefectsNum);

                            if (replaceData.Contains("CalResult$"))
                            {
                                reportItemData.Value = replaceData.Split('$').Last();
                            }
                            else
                            {
                                reportItemData.Value = replaceData;
                            }
                        }
                        else
                        {
                            string replaceData = GetSectionData(DataComponent, reportPublicDatas, InspectDefectsNum);
                            if (replaceData.Contains("CalResult$"))
                            {
                                reportItemData.Value = replaceData.Split('$').Last();
                            }
                            else
                            {
                                reportItemData.Value = replaceData;
                            }
                        }
                    }
                    else
                    {
                        reportItemData.Value = "数据组成为空,统计失败";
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
        /// <summary>
        /// 获取括号内计算公式结果
        /// </summary>
        /// <param name="section">传入公式不包含外圈括号</param>
        /// <param name="reportPublicDatas"></param>
        /// <param name="InspectDefectsNum"></param>
        /// <returns></returns>
        private string GetSectionData(string section, List<publicReportNeedData> reportPublicDatas, List<InspectDefectInfo> InspectDefectsNum)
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

                string replaceData = GetSectionData(canData, reportPublicDatas, InspectDefectsNum);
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
                            publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i - 1]);
                            if (publicReportNeedData != null)
                            {
                                value1 = publicReportNeedData.Value.ToString();
                            }
                            else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }) != null)
                            {
                                value1 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }).Num.ToString();
                            }
                            else if (dataList[i - 1].ToString().Contains("CalResult$"))
                            {
                                value1 = dataList[i - 1].ToString().Split('$').Last();
                            }
                            else
                            {
                                //value1 = "Error:" + dataList[i - 1].ToString();
                                value1 = dataList[i - 1].ToString();
                            }
                        }

                        if (i + 1 <= dataList.Count)
                        {
                            publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i + 1]);
                            if (publicReportNeedData != null)
                            {
                                value2 = publicReportNeedData.Value.ToString();
                            }
                            else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }) != null)
                            {
                                value2 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }).Num.ToString();
                            }
                            else if (dataList[i + 1].ToString().Contains("CalResult$"))
                            {
                                value2 = dataList[i + 1].ToString().Split('$').Last();
                            }
                            else
                            {
                                //value2 = "Error:" + dataList[i + 1].ToString();
                                value2 = dataList[i + 1].ToString();
                            }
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
                            publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i - 1]);
                            if (publicReportNeedData != null)
                            {
                                value1 = publicReportNeedData.Value.ToString();
                            }
                            else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }) != null)
                            {
                                value1 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }).Num.ToString();
                            }
                            else if (dataList[i - 1].ToString().Contains("CalResult$"))
                            {
                                value1 = dataList[i - 1].ToString().Split('$').Last();
                            }
                            else
                            {
                                //value1 = "Error:" + dataList[i - 1].ToString();
                                value1 = dataList[i - 1].ToString();
                            }
                        }

                        if (i + 1 <= dataList.Count)
                        {
                            publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i + 1]);
                            if (publicReportNeedData != null)
                            {
                                value2 = publicReportNeedData.Value.ToString();
                            }
                            else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }) != null)
                            {
                                value2 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }).Num.ToString();
                            }
                            else if (dataList[i + 1].ToString().Contains("CalResult$"))
                            {
                                value2 = dataList[i + 1].ToString().Split('$').Last();
                            }
                            else
                            {
                                //value2 = "Error:" + dataList[i + 1].ToString();
                                value2 = dataList[i + 1].ToString();
                            }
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
                            publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i - 1]);
                            //获取运算符前后的两个数据
                            if (publicReportNeedData != null)
                            {
                                value1 = publicReportNeedData.Value.ToString();
                            }
                            else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }) != null)
                            {
                                value1 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }).Num.ToString();
                            }
                            else if (dataList[i - 1].ToString().Contains("CalResult$"))
                            {
                                value1 = dataList[i - 1].ToString().Split('$').Last();
                            }
                            else
                            {
                                //value1 = "Error:" + dataList[i - 1].ToString();
                                value1 = dataList[i - 1].ToString();
                            }
                        }


                        if (i + 1 <= dataList.Count)
                        {
                            publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i + 1]);
                            if (publicReportNeedData != null)
                            {
                                value2 = publicReportNeedData.Value.ToString();
                            }
                            else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }) != null)
                            {
                                value2 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }).Num.ToString();
                            }
                            else if (dataList[i + 1].ToString().Contains("CalResult$"))
                            {
                                value2 = dataList[i + 1].ToString().Split('$').Last();
                            }
                            else
                            {
                                //value2 = "Error:" + dataList[i + 1].ToString();
                                value2 = dataList[i + 1].ToString();
                            }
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
                            publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i - 1]);
                            if (publicReportNeedData != null)
                            {
                                value1 = publicReportNeedData.Value.ToString();
                            }
                            else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }) != null)
                            {
                                value1 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }).Num.ToString();
                            }
                            else if (dataList[i - 1].ToString().Contains("CalResult$"))
                            {
                                value1 = dataList[i - 1].ToString().Split('$').Last();
                            }
                            else
                            {
                                //value1 = "Error:" + dataList[i - 1].ToString();
                                value1 = dataList[i - 1].ToString();
                            }
                        }

                        if (i + 1 <= dataList.Count)
                        {
                            publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i + 1]);
                            if (publicReportNeedData != null)
                            {
                                value2 = publicReportNeedData.Value.ToString();
                            }
                            else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }) != null)
                            {
                                value2 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }).Num.ToString();
                            }
                            else if (dataList[i + 1].ToString().Contains("CalResult$"))
                            {
                                value2 = dataList[i + 1].ToString().Split('$').Last();
                            }
                            else
                            {
                                //value2 = "Error:" + dataList[i + 1].ToString();
                                value2 = dataList[i + 1].ToString();
                            }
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
                                publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i - 1]);
                                if (publicReportNeedData != null)
                                {
                                    value1 = publicReportNeedData.Value.ToString();
                                }
                                else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }) != null)
                                {
                                    value1 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }).Num.ToString();
                                }
                                else if (dataList[i - 1].ToString().Contains("CalResult$"))
                                {
                                    value1 = dataList[i - 1].ToString().Split('$').Last();
                                }
                                else
                                {
                                    //value1 = "Error:" + dataList[i - 1].ToString();
                                    value1 = dataList[i - 1].ToString();
                                }
                            }

                            if (i + 1 <= dataList.Count)
                            {
                                publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i + 1]);
                                if (publicReportNeedData != null)
                                {
                                    value2 = publicReportNeedData.Value.ToString();
                                }
                                else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }) != null)
                                {
                                    value2 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }).Num.ToString();
                                }
                                else if (dataList[i + 1].ToString().Contains("CalResult$"))
                                {
                                    value2 = dataList[i + 1].ToString().Split('$').Last();
                                }
                                else
                                {
                                    //value2 = "Error:" + dataList[i + 1].ToString();
                                    value2 = dataList[i + 1].ToString();
                                }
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
                                publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i - 1]);
                                if (publicReportNeedData != null)
                                {
                                    value1 = publicReportNeedData.Value.ToString();
                                }
                                else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }) != null)
                                {
                                    value1 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }).Num.ToString();
                                }
                                else if (dataList[i - 1].ToString().Contains("CalResult$"))
                                {
                                    value1 = dataList[i - 1].ToString().Split('$').Last();
                                }
                                else
                                {
                                    //value1 = "Error:" + dataList[i - 1].ToString();
                                    value1 = dataList[i - 1].ToString();
                                }
                            }

                            if (i + 1 <= dataList.Count)
                            {
                                publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i + 1]);
                                if (publicReportNeedData != null)
                                {
                                    value2 = publicReportNeedData.Value.ToString();
                                }
                                else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }) != null)
                                {
                                    value2 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }).Num.ToString();
                                }
                                else if (dataList[i + 1].ToString().Contains("CalResult$"))
                                {
                                    value2 = dataList[i + 1].ToString().Split('$').Last();
                                }
                                else
                                {
                                    value2 = "Error:" + dataList[i + 1].ToString();
                                    value2 = dataList[i + 1].ToString();
                                }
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
                                publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i - 1]);
                                //获取运算符前后的两个数据
                                if (publicReportNeedData != null)
                                {
                                    value1 = publicReportNeedData.Value.ToString();
                                }
                                else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }) != null)
                                {
                                    value1 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }).Num.ToString();
                                }
                                else if (dataList[i - 1].ToString().Contains("CalResult$"))
                                {
                                    value1 = dataList[i - 1].ToString().Split('$').Last();
                                }
                                else
                                {
                                    //value1 = "Error:" + dataList[i - 1].ToString();
                                    value1 = dataList[i - 1].ToString();
                                }
                            }


                            if (i + 1 <= dataList.Count)
                            {
                                publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i + 1]);
                                if (publicReportNeedData != null)
                                {
                                    value2 = publicReportNeedData.Value.ToString();
                                }
                                else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }) != null)
                                {
                                    value2 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }).Num.ToString();
                                }
                                else if (dataList[i + 1].ToString().Contains("CalResult$"))
                                {
                                    value2 = dataList[i + 1].ToString().Split('$').Last();
                                }
                                else
                                {
                                    //value2 = "Error:" + dataList[i + 1].ToString();
                                    value2 = dataList[i + 1].ToString();
                                }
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
                                publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i - 1]);
                                if (publicReportNeedData != null)
                                {
                                    value1 = publicReportNeedData.Value.ToString();
                                }
                                else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }) != null)
                                {
                                    value1 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i - 1]); }).Num.ToString();
                                }
                                else if (dataList[i - 1].ToString().Contains("CalResult$"))
                                {
                                    value1 = dataList[i - 1].ToString().Split('$').Last();
                                }
                                else
                                {
                                    //value1 = "Error:" + dataList[i - 1].ToString();
                                    value1 = dataList[i - 1].ToString();
                                }
                            }

                            if (i + 1 <= dataList.Count)
                            {
                                publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[i + 1]);
                                if (publicReportNeedData != null)
                                {
                                    value2 = publicReportNeedData.Value.ToString();
                                }
                                else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }) != null)
                                {
                                    value2 = InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[i + 1]); }).Num.ToString();
                                }
                                else if (dataList[i + 1].ToString().Contains("CalResult$"))
                                {
                                    value2 = dataList[i + 1].ToString().Split('$').Last();
                                }
                                else
                                {
                                    //value2 = "Error:"+ dataList[i + 1].ToString();
                                    value2 = dataList[i + 1].ToString();
                                }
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
                    publicReportNeedData = reportPublicDatas.Find(s => s.Name == dataList[0]);
                    if (publicReportNeedData != null)
                    {
                        return publicReportNeedData.Value.ToString();
                    }
                    else if (InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[0]); }) != null)
                    {
                        return InspectDefectsNum.Find(s => { return s.DefectName.Equals(dataList[0]); }).Num.ToString();
                    }
                    else if (dataList[0].ToString().Contains("CalResult$"))
                    {
                        return dataList[0].ToString().Split('$').Last();
                    }
                    else
                    {
                        //return dataList[0].ToString();
                        return "0";
                    }
                }

            }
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

    public class ProbeDataReportItemModel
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
        /// 数据组成
        /// </summary>
        public string DataComponent { get; set; } = "";

        /// <summary>
        /// 小数点位
        /// </summary>
        public int floatCount = 0;

        /// <summary>
        /// 单位
        /// </summary>
        public string unit = "";
    }
}
