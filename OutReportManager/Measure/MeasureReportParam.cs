using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace OutReportManager.Measure
{
    //量测报表公共项
    public enum PublicMeasureReportData
    {
        产品ID,
        产品批号_料盒ID,
        配方名称,
        芯片刻号,
        工序,
        站点,
        操作员名称,
        机台编号,
        检测开始时间_年月日_横杠,
        检测开始时间_年月日时分秒,
        检测开始时间_年月日时分,
        检测开始时间_年月日,
        检测开始时间_年月,
        检测开始时间_时分秒,
        检测结束时间_年月日_横杠,
        检测结束时间_年月日时分秒,
        检测结束时间_年月日时分,
        检测结束时间_年月,
        检测结束时间_年月日,
        检测结束时间_时分秒,
        班次符8_30,

        运行时间,
        运行时间_分秒毫秒,
        运行时间_标准式,

        检测总数,
        检测OK数,
        检测NG数,
        检测良率,

        All量测数据,
        All量测标准差数据,
    
    }
    ////量测数据公共项
    public enum PublicMeasureData
    {
        产品ID,                              //产品ID
        产品批号_料盒ID,                     //批号
        配方名称,                            //配方名
        检测开始时间_年月日时分秒,           //检测开始时间
        检测结束时间_年月日时分秒,           //检测结束时间
        机台编号,                            //机台编号
        晶元序号,                            //序号

        Chip_X,                     //晶粒列坐标
        Chip_Y,                     //晶粒行坐标
        GroupName,                  //组名
        InspResultType,             //测量结果类型,（上宽,下宽，半径,矩形长宽，检测方法NG名）
        InspMethorName,             //方法名
        InspMethorRegionName,       //检测区域名
        InspMethorData,             //检测方法数据
        InspResult,                 //检测方法结果
        InspNGLog,                  //检测NG信息
    }
    //量测输出数据
    //[XmlInclude(typeof(SelfMeasureOutData))]
    //public class MeasureOutData 
    //{
    //    public MeasureOutData()
    //    {

    //    }
    //    public MeasureOutData(string name) 
    //    {
    //        Name = name;
    //    }
    //    public string Name = "";
    //    // 量测输出名称
    //    public string MeasureOutName = "";
    //    // 点测本地输出OK路径
    //    public string MeasureOutLocalOKPath = "";
    //    // 点测本地输出NG路径
    //    public string MeasureOutLocalNGPath = "";
    //    // 点测上传路径
    //    public string MeasureOutUploadPath = "";
    //    // 输出的报表文件数据
    //    public List<ReportOutData> reportOutDatas;
    //    // 报表输出的数据
    //    public List<string> MeasureFileOutData = new List<string> ();
    //    // 量测文件输出路径
    //    public string MeasureOutBaseFilePath = "";
    //    // 是否输出文件
    //    public bool IsOutFile;
    //    //是否判断,如果不进行判断，都默认OK
    //    public bool IsJudge;
    //}

    public class SelfMeasureOutData: ProbeOutData
    {
        public SelfMeasureOutData()
        {
            
        }
        public SelfMeasureOutData(string name):base(name)
        {
           
        }
        // 点测前置各项数据
        public List<MeasureFontItemData> FontItemDatas = new List<MeasureFontItemData> ();
        // 点测各项数据
        public List<MeasureItemData> ItemDatas = new List<MeasureItemData> ();
        //保存到同一文件夹
        public bool isSaveTheSameFile = false;
    }
    /// <summary>
    /// 量测前置各项输出模板
    /// </summary>
    public class MeasureFontItemModel
    {
        public string HeadText = "";
        // 数据组成
        public string DataComponent = "";
        // 要输出的内容
        [XmlIgnore]
        public string Value = "";
    }
    /// <summary>
    /// 量测输出内容模板
    /// </summary>
    public class MeasureItemModel
    {
        public string HeadText = "";
        // 数据组成
        public string DataComponent = "";
        // 要输出的内容
        [XmlIgnore]
        public string Value = "";
    }
    /// <summary>
    /// 量测各项输出数据(表头+数据)
    /// </summary>
    public class MeasureItemData
    {
        public MeasureItemData()
        { }
        public MeasureItemData(string headText)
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
    /// 量测前置各项输出数据
    /// </summary>
    public class MeasureFontItemData
    {
        public MeasureFontItemData()
        { }
        public MeasureFontItemData(string headText)
        {
            this.HeadText = headText;
        }
        public string HeadText = "";
        [XmlIgnore]
        public string Value = "";
    }
    //测量数据统计
    //public class CalResultData
    //{
    //    public int 测量总数 = 0;
    //    public int 测量NG数 = 0;
    //    public int 测量OK数 = 0;

    //}

    //量测报表数据
    public class MeasureReportFile
    {
        public MeasureReportFile(string FileName) 
        {
            MeasureReportNameComponent = FileName;
        }
        public MeasureReportFile()
        {

        }
        public string Name = "";
        /// <summary> 
        /// 该量测的名称，即由哪些数据组成
        /// </summary>
        public string MeasureReportNameComponent = "";
        /// <summary>
        /// 最终要输出量测文件时候的名称
        /// </summary>
        public string MeasureReportOutName = "";
        //前置标题每项,需要写成一行
        public List<MeasureFontItemModel> fontDataItemCols = new List<MeasureFontItemModel> ();
        //数据标题每项
        public List<MeasureItemModel> DataItemCols = new List<MeasureItemModel> ();
        //量测文件参数_保存的位置
        public MeasureFileParam measureFileParam = new MeasureFileParam ();
        //统计总数
        //public CalResultData resultDataNum = new CalResultData ();

        /// <summary>
        /// 点测文件要输出的数据，所有行
        /// </summary>
        public List<string> ProbeDataToOut = new List<string> ();

        /// <summary>
        /// 数据统计计算
        /// </summary>
        /// <param name="reportPublicData"></param>
        /// <param name="chipInfos_AOI"></param>
        public void CalData(List<publicReportNeedData> reportPublicDatas, List<DataStructure.CMeasureItemResultData> resultData, List<DataStructure.CryMeasureResult> cryResultData, ref SelfMeasureOutData MeasureOutData)
        {
            string[] reportNameItem = MeasureReportNameComponent.Split('+');//报表文件名数据组合
            publicReportNeedData publicReportNeedData;
            for (int i = 0; i < reportNameItem.Length; i++)
            {
                publicReportNeedData = reportPublicDatas.Find(s => s.Name == reportNameItem[i]);//在公共数据中找到对应名字的数据当做报表名称
                if (publicReportNeedData != null)
                {
                    reportNameItem[i] = publicReportNeedData.Value.ToString();
                }

            }
            //定义报表输出名称
            MeasureOutData.ProbeOutName = string.Join("", reportNameItem);
            //前置项报表内容,使用公共数据统计
            foreach (var item in fontDataItemCols)
            {
                MeasureFontItemData FontItemData = new MeasureFontItemData(item.HeadText);
                if (item.DataComponent.Contains('+'))
                {
                    string[] data = item.DataComponent.Split('+');
                    ArrayList dataArray = new ArrayList(data);
                    if (dataArray.Count > 1)
                    {
                        for (int i = 0; i < dataArray.Count; i++)
                        {
                            if (reportPublicDatas.Find(s => s.Name == dataArray[i].ToString()) != null)//在公共数据中找到对应的名字，然后取数据当做数据项
                            {
                                data[i] = reportPublicDatas.Find(s => s.Name == dataArray[i].ToString()).Value.ToString();
                            }
                            else
                            {
                                data[i] = item.DataComponent;//如果在公共数据中找不到对应的Name，则认为这个字符串
                            }
                        }
                    }

                    FontItemData.Value = string.Join("", data);
                }
                else
                {
                    publicReportNeedData data = reportPublicDatas.Find(s => s.Name == item.DataComponent);
                    if (data != null)
                    {
                        if (data.Name == PublicMeasureReportData.All量测数据.ToString())
                        {
                            string oriHeadText = FontItemData.HeadText;
                            string newHeadText = "";
                            string newValue = "";
                            for (int i = 0; i < cryResultData.Count; i++)
                            {
                                if (i!=0)
                                {
                                    newHeadText += ",";
                                    newValue += ",";
                                }
                                newHeadText += oriHeadText + (i + 1);
                                newValue += cryResultData[i].itemResults.Max(s => s.ResultData);
                            }
                            FontItemData.HeadText = newHeadText;
                            FontItemData.Value = newValue;
                        }
                        else if (data.Name == PublicMeasureReportData.All量测标准差数据.ToString())
                        {
                            string oriHeadText = FontItemData.HeadText;
                            string newHeadText = "";
                            string newValue = "";
                            for (int i = 0; i < cryResultData.Count; i++)
                            {
                                if (i != 0)
                                {
                                    newHeadText += ",";
                                    newValue += ",";
                                }
                                newHeadText += oriHeadText + (i + 1);
                                newValue += cryResultData[i].itemResults.OrderBy(s => Math.Abs(Convert.ToDouble(s.ResultDiffData))).Last().ResultData;
                            }
                            FontItemData.HeadText = newHeadText;
                            FontItemData.Value = newValue;
                        }
                        else
                        {
                            //如果不包含+号,则找到的就是对应项的值
                            FontItemData.Value = reportPublicDatas.Find(s => s.Name == item.DataComponent).Value.ToString();
                        }

                    }
                    else
                    {
                        FontItemData.Value = item.DataComponent;
                    }
                }
                MeasureOutData.FontItemDatas.Add(FontItemData);//前置项结果
            }

            MeasureOutData.ProbeFileOutData = new List<string>();

            StringBuilder sb_data = new StringBuilder();
            //数据-数据头
            foreach (var item in DataItemCols)
            {
                MeasureItemData probeItemData = new MeasureItemData(item.HeadText);
                MeasureOutData.ItemDatas.Add(probeItemData);
            }

            publicReportNeedData publicReportNeedData2;
            //遍历N个结果,把结果一个个写入到缓存中   
            for (int j = 0; j < resultData.Count; j++)
            {
                sb_data = new StringBuilder();
                DataStructure.CMeasureItemResultData chipinfo = resultData[j];

                #region 单晶粒数据
                //这里遍历配置了多少项输出数据
                foreach (var item in DataItemCols)//按顺序记录数据
                {
                    MeasureItemData probeItemData = new MeasureItemData(item.HeadText);
                    if (item.DataComponent.Contains('+'))
                    {
                        string[] datas = item.DataComponent.Split('+');//切割数据组成
                        ArrayList dataArray = new ArrayList(datas);
                        for (int a = 0; a < dataArray.Count; a++)
                        {
                            string databuf = dataArray[a].ToString().Replace(" ", "");
                            //判断头和尾是否存在空格,有则添加
                            string strStart = "";
                            string strEnd = "";
                            if (dataArray[a].ToString().Length > 0)
                            {
                                char chStart = dataArray[a].ToString().ToCharArray()[0];
                                if (chStart == ' ')
                                {
                                    strStart = " ";
                                }
                                char chEnd = dataArray[a].ToString().ToCharArray()[dataArray[a].ToString().Length - 1];
                                if (chEnd == ' ')
                                {
                                    strEnd = " ";
                                }
                            }


                            if (databuf.Equals(PublicMeasureData.产品ID.ToString()))
                            {
                                publicReportNeedData2 = reportPublicDatas.Find(s => s.Name == PublicMeasureReportData.产品ID.ToString());
                                if (publicReportNeedData2 != null)
                                {
                                    sb_data.Append(strStart + publicReportNeedData2.Value.ToString() + strEnd);
                                }

                            }
                            else if (databuf.Equals(PublicMeasureData.产品批号_料盒ID.ToString()))
                            {
                                publicReportNeedData2 = reportPublicDatas.Find(s => s.Name == PublicMeasureReportData.产品批号_料盒ID.ToString());
                                if (publicReportNeedData2 != null)
                                {
                                    sb_data.Append(strStart + publicReportNeedData2.Value.ToString() + strEnd);
                                }
                            }
                            else if (databuf.Equals(PublicMeasureData.配方名称.ToString()))
                            {
                                publicReportNeedData2 = reportPublicDatas.Find(s => s.Name == PublicMeasureReportData.配方名称.ToString());
                                if (publicReportNeedData2 != null)
                                {
                                    sb_data.Append(strStart + publicReportNeedData2.Value.ToString() + strEnd);
                                }
                            }
                            else if (databuf.Equals(PublicMeasureData.检测开始时间_年月日时分秒.ToString()))
                            {
                                publicReportNeedData2 = reportPublicDatas.Find(s => s.Name == PublicMeasureReportData.检测开始时间_年月日时分秒.ToString());
                                if (publicReportNeedData2 != null)
                                {
                                    sb_data.Append(strStart + publicReportNeedData2.Value.ToString() + strEnd);
                                }
                            }
                            else if (databuf.Equals(PublicMeasureData.检测结束时间_年月日时分秒.ToString()))
                            {
                                publicReportNeedData2 = reportPublicDatas.Find(s => s.Name == PublicMeasureReportData.检测结束时间_年月日时分秒.ToString());
                                if (publicReportNeedData2 != null)
                                {
                                    sb_data.Append(strStart + publicReportNeedData2.Value.ToString() + strEnd);
                                }
                            }
                            else if (databuf.Equals(PublicMeasureData.机台编号.ToString()))
                            {
                                publicReportNeedData2 = reportPublicDatas.Find(s => s.Name == PublicMeasureReportData.机台编号.ToString());
                                if (publicReportNeedData2 != null)
                                {
                                    sb_data.Append(strStart + publicReportNeedData2.Value.ToString() + strEnd);
                                }
                            }
                            else if (databuf.Equals(PublicMeasureData.Chip_X.ToString()))
                            {
                                sb_data.Append(strStart + chipinfo.nCol.ToString() + strEnd);
                            }
                            else if (databuf.Equals(PublicMeasureData.Chip_Y.ToString()))
                            {
                                sb_data.Append(strStart + chipinfo.nRow.ToString() + strEnd);
                            }
                            else if (databuf.Equals(PublicMeasureData.GroupName.ToString()))
                            {
                                sb_data.Append(strStart + chipinfo.strPosIndexName + strEnd);
                            }
                            else if (databuf.Equals(PublicMeasureData.InspMethorRegionName.ToString()))
                            {
                                sb_data.Append(strStart + chipinfo.RegionName + strEnd);
                            }
                            else if (databuf.Equals(PublicMeasureData.InspMethorName.ToString()))
                            {
                                sb_data.Append(strStart + chipinfo.MethorName + strEnd);
                            }
                            else if (databuf.Equals(PublicMeasureData.InspResultType.ToString()))
                            {
                                sb_data.Append(strStart + chipinfo.ResultName + strEnd);
                            }
                            else if (databuf.Equals(PublicMeasureData.InspNGLog.ToString()))
                            {
                                sb_data.Append(strStart + chipinfo.ResultState + strEnd);
                            }
                            else if (databuf.Equals(PublicMeasureData.晶元序号.ToString()))
                            {
                                sb_data.Append(strStart + chipinfo.ResultState + strEnd);
                            }
                            else if (databuf.Equals(PublicMeasureData.InspMethorData.ToString()))
                            {
                                sb_data.Append(strStart + chipinfo.ResultData.ToString() + strEnd);
                            }
                            else if (databuf.Equals(PublicMeasureData.InspResult.ToString()))
                            {
                                sb_data.Append(strStart + chipinfo.ResultState + strEnd);
                            }
                            else
                            {
                                //如果没有能匹配上的值，那使用传入得值
                                sb_data.Append(strStart + dataArray[a] + strEnd);
                            }
                        }
                    }
                    else
                    {
                        string databuf = item.DataComponent.ToString().Replace(" ", "");
                        string strStart = "";
                        string strEnd = "";
                        if (item.DataComponent.Length > 0)
                        {
                            char chStart = item.DataComponent.ToCharArray()[0];
                            if (chStart == ' ')
                            {
                                strStart = " ";
                            }
                            char chEnd = item.DataComponent.ToCharArray()[item.DataComponent.Length - 1];
                            if (chEnd == ' ')
                            {
                                strEnd = " ";
                            }
                        }

                        if (databuf.Equals(PublicMeasureData.产品ID.ToString()))
                        {
                            publicReportNeedData2 = reportPublicDatas.Find(s => s.Name == PublicMeasureReportData.产品ID.ToString());
                            if (publicReportNeedData2 != null)
                            {
                                sb_data.Append(strStart + publicReportNeedData2.Value.ToString() + strEnd);
                            }

                        }
                        else if (databuf.Equals(PublicMeasureData.产品批号_料盒ID.ToString()))
                        {
                            publicReportNeedData2 = reportPublicDatas.Find(s => s.Name == PublicMeasureReportData.产品批号_料盒ID.ToString());
                            if (publicReportNeedData2 != null)
                            {
                                sb_data.Append(strStart + publicReportNeedData2.Value.ToString() + strEnd);
                            }
                        }
                        else if (databuf.Equals(PublicMeasureData.配方名称.ToString()))
                        {
                            publicReportNeedData2 = reportPublicDatas.Find(s => s.Name == PublicMeasureReportData.配方名称.ToString());
                            if (publicReportNeedData2 != null)
                            {
                                sb_data.Append(strStart + publicReportNeedData2.Value.ToString() + strEnd);
                            }
                        }
                        else if (databuf.Equals(PublicMeasureData.检测开始时间_年月日时分秒.ToString()))
                        {
                            publicReportNeedData2 = reportPublicDatas.Find(s => s.Name == PublicMeasureReportData.检测开始时间_年月日时分秒.ToString());
                            if (publicReportNeedData2 != null)
                            {
                                sb_data.Append(strStart + publicReportNeedData2.Value.ToString() + strEnd);
                            }
                        }
                        else if (databuf.Equals(PublicMeasureData.检测结束时间_年月日时分秒.ToString()))
                        {
                            publicReportNeedData2 = reportPublicDatas.Find(s => s.Name == PublicMeasureReportData.检测结束时间_年月日时分秒.ToString());
                            if (publicReportNeedData2 != null)
                            {
                                sb_data.Append(strStart + publicReportNeedData2.Value.ToString() + strEnd);
                            }
                        }
                        else if (databuf.Equals(PublicMeasureData.机台编号.ToString()))
                        {
                            publicReportNeedData2 = reportPublicDatas.Find(s => s.Name == PublicMeasureReportData.机台编号.ToString());
                            if (publicReportNeedData2 != null)
                            {
                                sb_data.Append(strStart + publicReportNeedData2.Value.ToString() + strEnd);
                            }
                        }
                        else if (databuf.Equals(PublicMeasureData.Chip_X.ToString()))
                        {
                            sb_data.Append(strStart + chipinfo.nCol.ToString() + strEnd);
                        }
                        else if (databuf.Equals(PublicMeasureData.Chip_Y.ToString()))
                        {
                            sb_data.Append(strStart + chipinfo.nRow.ToString() + strEnd);
                        }
                        else if (databuf.Equals(PublicMeasureData.GroupName.ToString()))
                        {
                            sb_data.Append(strStart + chipinfo.strPosIndexName + strEnd);
                        }
                        else if (databuf.Equals(PublicMeasureData.InspMethorRegionName.ToString()))
                        {
                            sb_data.Append(strStart + chipinfo.RegionName + strEnd);
                        }
                        else if (databuf.Equals(PublicMeasureData.InspMethorName.ToString()))
                        {
                            sb_data.Append(strStart + chipinfo.MethorName + strEnd);
                        }
                        else if (databuf.Equals(PublicMeasureData.InspResultType.ToString()))
                        {
                            sb_data.Append(strStart + chipinfo.ResultName + strEnd);
                        }
                        else if (databuf.Equals(PublicMeasureData.InspNGLog.ToString()))
                        {
                            sb_data.Append(strStart + chipinfo.ResultState + strEnd);
                        }
                        else if (databuf.Equals(PublicMeasureData.InspMethorData.ToString()))
                        {
                            sb_data.Append(strStart + chipinfo.ResultData.ToString() + strEnd);
                        }
                        else if (databuf.Equals(PublicMeasureData.InspResult.ToString()))
                        {
                            sb_data.Append(strStart + chipinfo.ResultState + strEnd);
                        }
                        else if (databuf.Equals(PublicMeasureData.晶元序号.ToString()))
                        {
                            sb_data.Append(strStart + chipinfo.CryIndex + strEnd);// chipinfo.ResultState ,, chipinfo.CryIndex
                        }
                        else
                        {
                            //如果没有能匹配上的值，那使用传入得值
                            sb_data.Append(strStart + item.DataComponent + strEnd);
                        }
                    }
                    sb_data.Append(",");
                  
                }
                #endregion
                MeasureOutData.ProbeFileOutData.Add(sb_data.ToString());
            }

        }


        //上传点测文件
        public void UploadProbeFile(string fileDir)
        {
            string path = measureFileParam.FileUploadPath;
            if (File.Exists (fileDir + "\\" + MeasureReportOutName))
            {
                if (!Directory.Exists (path))
                {
                    Directory.CreateDirectory (path);
                }
                using (File.Create (path + "\\" + MeasureReportOutName)) { }
                File.Copy (fileDir + "\\" + MeasureReportOutName, path + "\\" + MeasureReportOutName, true);
            }
        }
        /// <summary>
        /// 输出点测文件
        /// </summary>
        /// <param name="rateStatus"></param>
        /// <param name="isUpload"></param>
        public void GenProbeFile(RateStatus rateStatus, bool isUpload, string fileDir)
        {
            string path = "";
            try
            {
                GenReport (fileDir);

                if (rateStatus == RateStatus.OK)
                {
                    path = measureFileParam.FileLocaOKPath;
                }
                else
                {
                    path = measureFileParam.FileLocaNGPath;
                }
                if (File.Exists (fileDir + "\\" + MeasureReportOutName))
                {
                    if (!Directory.Exists (path))
                    {
                        Directory.CreateDirectory (path);
                    }
                    using (File.Create (path + "\\" + MeasureReportOutName)) { }
                    File.Copy (fileDir + "\\" + MeasureReportOutName, path + "\\" + MeasureReportOutName, true);
                }

                if (isUpload)
                {
                    path = measureFileParam.FileUploadPath;
                    if (File.Exists (fileDir + "\\" + MeasureReportOutName))
                    {
                        if (!Directory.Exists (path))
                        {
                            Directory.CreateDirectory (path);
                        }
                        using (File.Create (path + "\\" + MeasureReportOutName)) { }
                        File.Copy (fileDir + "\\" + MeasureReportOutName, path + "\\" + MeasureReportOutName, true);
                    }
                }

            }
            catch (Exception ex)
            {
                //HW.Log.Error("生成点测文件异常!!");
                //HW.Log.Exception(ex);
            }
        }

        /// <summary>
        /// 输出报表
        /// </summary>
        /// <param name="filePathSamePart"></param>
        private void GenReport(string filePathSamePart)
        {

            StringBuilder str_reportHead = new StringBuilder ();

            using (File.Create (filePathSamePart + "\\" + MeasureReportOutName)) { }

            using (StreamWriter fileWriter = new StreamWriter (filePathSamePart + "\\" + MeasureReportOutName, true, Encoding.Default))
            {
                foreach (MeasureFontItemModel item in fontDataItemCols)
                {
                    fileWriter.WriteLine (item.HeadText + "," + item.Value);
                }
                foreach (MeasureItemModel item in DataItemCols)
                {
                    str_reportHead.Append (item.HeadText + ",");
                }
                fileWriter.WriteLine (str_reportHead.ToString ());

                foreach (string item in ProbeDataToOut)
                {
                    fileWriter.WriteLine (item);
                }
                //数据写入
                fileWriter.Flush ();
                fileWriter.Close ();
            }

        }

        public bool UnionFile(List<string> files, string unionFile)
        {
            try
            {
                List<List<string>> allFilesData = new List<List<string>> ();
                foreach (var item in files)
                {
                    List<string> list_FileData = new List<string> ();
                    if(File.Exists(item))
                    {
                        using (StreamReader reader = new StreamReader (item, Encoding.UTF8))
                        {
                            while (!reader.EndOfStream)
                            {
                                string readData = reader.ReadLine ();
                                list_FileData.Add (readData);
                            }
                            reader.Close ();
                        }                            
                    }
                    allFilesData.Add (list_FileData);
                }

                if(!Directory.Exists(unionFile.Substring(0, unionFile.LastIndexOf("\\"))))
                {
                    Directory.CreateDirectory (unionFile.Substring (0, unionFile.LastIndexOf ("\\")));
                }
                if(!File.Exists(unionFile))
                {
                    using (File.Create (unionFile)) { }
                }

                using (StreamWriter writer = new StreamWriter (unionFile))
                {
                    foreach (var item in allFilesData)
                    {
                        foreach (var item1 in item)
                        {
                            writer.WriteLine (item1);
                        }
                    }
                    writer.Flush ();
                    writer.Close ();
                }

            }
            catch(Exception ex)
            {
                return false;
            }
            return true;
        }

    }
    public class MeasureFileParam
    {
        public bool IsOutFile = false;
        public bool IsTheSameFile = false;
        public string FileLocaOKPath = "C:\\";
        public string FileLocaNGPath = "C:\\";
        public string FileUploadPath = "C:\\";
    }

}
