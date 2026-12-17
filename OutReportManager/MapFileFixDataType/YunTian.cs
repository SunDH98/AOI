using DataStructureBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataStructure;
using System.Collections;

namespace OutReportManager.MapFileFixDataType
{
    public class YunTian : IMapTypeFileData
    {
        CombineProbeOutData combineProbeOutData;
        public void CombineOutFixData(ProbeFile.ProbeReadParam probeReadParam, List<publicReportNeedData> publicReportNeedData, ChipInfoCol stFinshChipInfo, CombineProbeOutData combineProbeOutData, List<string> probeNGBins)
        {
            int row = 0;
            int col = 0;
            int rowIndex = 0;
            this.combineProbeOutData = combineProbeOutData;
            WaferDisp.ChipsFindHelper scrHelper = new WaferDisp.ChipsFindHelper(stFinshChipInfo.list_FinalCombineChipInfo.Cast<ChipInfoBase>().ToList());
            ChipInfoBase orChip = new ChipInfo();
            for (int i = probeReadParam.map_DataStartLine; i < combineProbeOutData.ProbeFileOriData.Count; i++)
            {
                string prodata = string.Empty;
                string data = combineProbeOutData.ProbeFileOriData[i];
                if (data == probeReadParam.map_DataEndSTR)
                {
                    break;
                }
                //数据写入
                if (i >= probeReadParam.map_DataStartLine)
                {
                    char[] dataMes = data.ToCharArray();


                    for (int a = 0; a < dataMes.Length; a++)
                    {
                        try
                        {
                            if (dataMes[a] != probeReadParam.map_EmptyChipFlag && dataMes[a] != probeReadParam.map_MarkChipFlag)
                            {
                                orChip = scrHelper.Find(rowIndex, a);
                                dataMes[a] = Convert.ToChar(orChip.m_Bin.ToString());
                                //dataMes[a] = (char)Convert.ToInt32(orChip.m_Bin);
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error("获取无法转字符串Bin值：" + orChip.m_waferrow + "\\" + orChip.m_wafercol + "\\" + orChip.m_Bin);
                        }

                    }
                    prodata = new string(dataMes);
                    combineProbeOutData.ProbeFileOutData.Add(prodata);
                    rowIndex++;
                }
            }

            double AllNum = stFinshChipInfo.list_FinalCombineChipInfo.Count;
            double OKNum = 0;
            double NGNum = 0;
            double XNum = 0;
            List<ProbeFile.ChipBinRecord> chipRecords = new List<ProbeFile.ChipBinRecord>();


            for (int i = 0; i < 10; i++)
            {
                string dd = combineProbeOutData.ProbeFileOutData[i];
            }

            ArrayList list_LetterNumber = new ArrayList();
            list_LetterNumber = GetLetterNumber(combineProbeOutData.ProbeFileOutData);


            foreach (ChipInfo item in stFinshChipInfo.list_FinalCombineChipInfo)
            {
                if (!probeReadParam.OKBinCol.Contains(item.m_Bin.ToString()))
                {
                    NGNum++;
                }
                else
                {
                    OKNum++;
                }
                if (item.m_Bin.ToString() == "X")
                {
                    XNum++;
                }
                ProbeFile.ChipBinRecord chip = chipRecords.Find(s => s.Bin == item.m_Bin.ToString());
                if (chip != null)
                {
                    chip.Num++;
                }
            }
            double rate = (OKNum / AllNum) % 100;

            for (int i = rowIndex; i < combineProbeOutData.ProbeFileOriData.Count - 1; i++)
            {
                string prodata = string.Empty;
                string data = combineProbeOutData.ProbeFileOriData[i + 1];//排除终止符
                if (probeReadParam.UseHeadDataModify)
                {
                    string[] strArray2 = data.Split(':');
                    int oriIndex = i - rowIndex;
                    if (oriIndex == probeReadParam.IndexStartTime)
                    {
                        publicReportNeedData publicData = publicReportNeedData.FirstOrDefault(s => s.Name == PublicReportData.检测开始时间_年月日时分秒.ToString());

                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a == strArray2.Length - 1)
                            {
                                if (publicData != null)
                                {
                                    prodata += publicData.Value;
                                }
                                else
                                {
                                    prodata += "找不到" + PublicReportData.检测开始时间_年月日时分秒.ToString() + "数据";
                                }

                            }
                            else
                            {
                                prodata += strArray2[a] + ':';
                            }

                        }
                    }
                    else if (oriIndex == probeReadParam.IndexEndTime)
                    {
                        publicReportNeedData publicData = publicReportNeedData.FirstOrDefault(s => s.Name == PublicReportData.检测结束时间_年月日时分秒.ToString());

                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a == strArray2.Length - 1)
                            {
                                if (publicData != null)
                                {
                                    prodata += publicData.Value;
                                }
                                else
                                {
                                    prodata += "找不到" + PublicReportData.检测结束时间_年月日时分秒.ToString() + "数据";
                                }

                            }
                            else
                            {
                                prodata += strArray2[a] + ':';
                            }

                        }
                    }
                    else if (oriIndex == probeReadParam.IndexMachineID)
                    {
                        publicReportNeedData publicData = publicReportNeedData.FirstOrDefault(s => s.Name == PublicReportData.机台编号.ToString());

                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a == strArray2.Length - 1)
                            {
                                if (publicData != null)
                                {
                                    prodata += publicData.Value;
                                }
                                else
                                {
                                    prodata += "找不到" + PublicReportData.机台编号.ToString() + "数据";
                                }

                            }
                            else
                            {
                                prodata += strArray2[a] + ':';
                            }

                        }
                    }
                    else if (oriIndex == probeReadParam.IndexRecipe)
                    {
                        combineProbeOutData.ProbeFileOutData.Add("============ Wafer Information () ===========");//补充分隔符
                        publicReportNeedData publicData = publicReportNeedData.FirstOrDefault(s => s.Name == PublicReportData.配方名称.ToString());

                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a == strArray2.Length - 1)
                            {
                                if (publicData != null)
                                {
                                    prodata += publicData.Value;
                                }
                                else
                                {
                                    prodata += "找不到" + PublicReportData.配方名称.ToString() + "数据";
                                }

                            }
                            else
                            {
                                prodata += strArray2[a] + ':';
                            }

                        }
                    }
                    else if (oriIndex == probeReadParam.IndexAllNum)
                    {
                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a == strArray2.Length - 1)
                            {
                                prodata += AllNum;
                            }
                            else
                            {
                                prodata += strArray2[a] + ':';
                            }
                        }
                    }
                    else if (oriIndex == probeReadParam.IndexOKNum)
                    {
                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a == strArray2.Length - 1)
                            {
                                prodata += OKNum;
                            }
                            else
                            {
                                prodata += strArray2[a] + ':';
                            }
                        }
                    }
                    else if (oriIndex == probeReadParam.IndexNGNum)
                    {
                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a == strArray2.Length - 1)
                            {
                                prodata += NGNum;
                            }
                            else
                            {
                                prodata += strArray2[a] + ':';
                            }
                        }
                    }
                    else if (oriIndex == probeReadParam.IndexRate)
                    {
                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a == strArray2.Length - 1)
                            {

                                //string jkj = rate.ToString("0.00");
                                string rate1 = rate.ToString("0.0000");
                                rate = Convert.ToDouble(rate1) * 100;
                                prodata += rate.ToString() + @"%";
                            }
                            else
                            {
                                prodata += strArray2[a] + ':';
                            }
                        }
                    }
                    //else if (oriIndex == probeReadParam.IndexXNum)//后面总结Bin值
                    //{
                    //    for (int a = 0; a < strArray2.Length; a++)
                    //    {
                    //        if (a == strArray2.Length - 1)
                    //        {
                    //            prodata += NGNum;
                    //        }
                    //        else
                    //        {
                    //            prodata += strArray2[a] + ':';
                    //        }
                    //    }
                    //}
                    else if (oriIndex == probeReadParam.LotNo)//LotNo
                    {
                        publicReportNeedData publicData = publicReportNeedData.FirstOrDefault(s => s.Name == PublicReportData.产品批号_料盒ID.ToString());

                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a == strArray2.Length - 1)
                            {
                                if (publicData != null)
                                {
                                    string[] waferID = publicData.Value.ToString().Split('-');
                                    prodata += waferID[0];
                                }
                                else
                                {
                                    prodata += "找不到" + PublicReportData.配方名称.ToString() + "数据";
                                }

                            }
                            else
                            {
                                prodata += strArray2[a] + ':';
                            }

                        }
                    }
                    else if (oriIndex == probeReadParam.WaferNo)//waferNo
                    {
                        publicReportNeedData publicData = publicReportNeedData.FirstOrDefault(s => s.Name == PublicReportData.产品ID.ToString());

                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a == strArray2.Length - 1)
                            {
                                if (publicData != null)
                                {
                                    string[] waferID = publicData.Value.ToString().Split('-');
                                    prodata += waferID[0];
                                }
                                else
                                {
                                    prodata += "找不到" + PublicReportData.配方名称.ToString() + "数据";
                                }

                            }
                            else
                            {
                                prodata += strArray2[a] + ':';
                            }
                        }
                    }
                    else
                    {
                        prodata = data;
                    }
                }
                else
                {
                    prodata = data;
                }
                combineProbeOutData.ProbeFileOutData.Add(prodata);
            }
            //combineProbeOutData.ProbeFileOutData.Add("Bin-X-Bad:" + XNum.ToString());//补充来源档没有的X值

            foreach (char_arr arr2 in list_LetterNumber)//输出Bin结果包括X
            {
                if (arr2.Letter == "1" || arr2.Letter == ".")
                {
                    continue;
                }
                combineProbeOutData.ProbeFileOutData.Add("Bin-" + arr2.Letter + "-Bad:" + ":" + arr2.Number);
            }

        }

        public void NoCombineOutFixData(List<string> ProbeFileOutData, List<ChipInfo> chipss, MapFixDataOutConfig config)
        {
            StringBuilder sb_data = new StringBuilder();
            List<string> maps = new List<string>();
            ChipInfo[,] chips;
            PublicFuctionMeth.PublicFuctionMeths.ChipInfoListToArray(chipss, out chips);
            for (int i = 0; i < chips.GetLength(0) - 1; i++)
            {
                List<char> items = new List<char>();
                for (int a = 0; a < chips.GetLength(1) - 1; a++)
                {
                    if (chips[i, a] != null)
                    {
                        if (chips[i, a].m_Bin != 1)
                        {
                            char bin;
                            Char.TryParse(config.NGBin, out bin);
                            items.Add(bin);
                        }
                        else
                        {
                            items.Add('1');
                        }


                    }
                    else
                    {
                        items.Add(' ');
                    }
                }
                string STR = new string(items.ToArray());
                ProbeFileOutData.Add(STR);
            }

            if (config.UseSummaryOut)
            {

                double AllNum = chipss.Count;
                double OKNum = 0;
                double NGNum = 0;
                List<ProbeFile.ChipBinRecord> chipRecords = new List<ProbeFile.ChipBinRecord>();

                foreach (ChipInfo item in chipss)
                {
                    if (item.m_Bin.ToString() != "1")
                    {
                        NGNum++;
                    }
                    else
                    {
                        OKNum++;
                    }
                    ProbeFile.ChipBinRecord chip = chipRecords.Find(s => s.Bin == item.m_Bin.ToString());
                    if (chip != null)
                    {
                        chip.Num++;
                    }
                    else
                    {
                        chipRecords.Add(new ProbeFile.ChipBinRecord(item.m_Bin.ToString(), 0));
                    }
                }
                foreach (var item in chipRecords)
                {
                    item.CalRation(AllNum);
                }

                chipRecords.Sort((a, b) =>
                {
                    if (a.Bin.ToCharArray().FirstOrDefault() > b.Bin.ToCharArray().FirstOrDefault())
                    {
                        return 1;
                    }
                    else
                    {
                        return -1;
                    }
                });
                ProbeFileOutData.Add("[ BIN SUMMARY]");
                ProbeFileOutData.Add("BIN No. QUAN. Yield% P/F Bin Description");
                ProbeFileOutData.Add("========================================================");
                string flag = "";
                foreach (var item in chipRecords)
                {
                    if (item.Bin == "1")
                    {
                        flag = "P";
                    }
                    else
                    {
                        flag = "F";
                    }
                    ProbeFileOutData.Add("BIN  =" + item.Bin + "  " + item.Num + "  " + item.Ration.ToString("f2") + "  " + flag);
                }
                ProbeFileOutData.Add("========================================================");
                ProbeFileOutData.Add("PassDie  =" + OKNum + "  " + ((OKNum / AllNum) * 100).ToString("f2"));
                ProbeFileOutData.Add("FailDie  =" + NGNum + "  " + ((NGNum / AllNum) * 100).ToString("f2"));
                ProbeFileOutData.Add("TotalDie  =" + AllNum);
            }
        }


        public string[] ConvertNumberToLetter(string Binself)//数字转字母
        {
            List<string> ALLbin = new List<string>();
            int n = 0;
            for (int i = 0; i < combineProbeOutData.ProbeFileOriData.Count; i++)
            {
                if (combineProbeOutData.ProbeFileOriData[i].Equals(""))
                {
                    i++;
                    while (!combineProbeOutData.ProbeFileOriData[i].Equals(""))
                    {
                        ALLbin.Add(combineProbeOutData.ProbeFileOriData[i]);
                        n++;
                        i++;
                    }
                    string[] AllBinCol = new string[ALLbin.Count + 1];
                    for (int j = 0; j < ALLbin.Count; j++)
                    {
                        AllBinCol[j] = ALLbin[j].Substring(4, 2);
                        AllBinCol[j] = AllBinCol[j].Trim();
                    }
                    AllBinCol[n] = Binself;
                    int Bincol = 0;
                    foreach (var item in AllBinCol)
                    {

                        int inputNumber;
                        if (int.TryParse(item.ToString(), out inputNumber) && inputNumber >= 10 && inputNumber <= 35)
                        {
                            char correspondingLetter = Convert.ToChar(inputNumber - 10 + 'A');
                            AllBinCol[Bincol] = Convert.ToString(correspondingLetter);
                        }
                        Bincol++;
                    }

                    return AllBinCol;
                }
            }
            return null;
        }
        static int ConverttoLetterNumber(char number)//字母转数字
        {
            if (number < 'A' || number > 'Z')
            {
                Console.Write("输入字符不是字母");
            }
            return (int)(number - 'A') + 10;
        }

        public List<string> GetLetterNumber(string bin)
        {
            List<string> Letter = new List<string>();


            bin.Contains("A");

            switch (bin)
            {





                default:
                    break;
            }






            return Letter;
        }

        static int List_contains(ArrayList arrayList, string str2)//提取字母和数字的数量
        {
            int a = -1;
            foreach (char_arr arr in arrayList)
            {
                if (arr.Letter == str2)
                {
                    a = arrayList.IndexOf(arr);
                }
            }
            return a;
        }
        static ArrayList GetLetterNumber(List<string> args)
        {
            ArrayList list1 = new ArrayList();
            foreach (var item in args)
            {
                String str = item;
                String str2 = "";
                int num = str.Length;

                for (int i = 0; i < num; i++)
                {
                    str2 = str.Substring(0, 1);
                    str = str.Remove(0, 1);
                    //Console.WriteLine(str2);
                    char_arr arr = new char_arr();
                    int n = List_contains(list1, str2);
                    if (n != -1)
                    {
                        arr = (char_arr)list1[n];
                        list1.RemoveAt(n);
                        arr.Number++;
                        list1.Add(arr);
                    }
                    else
                    {
                        arr.Letter = str2;
                        arr.Number++;
                        list1.Add(arr);
                    }
                }
            }
            return list1;


        }

    }
    public class char_arr
    {
        string letter = null;
        int number = 0;
        public string Letter
        {
            get
            {
                return letter;

            }
            set
            {
                letter = value;
            }
        }
        public int Number
        {
            get
            {
                return number;
            }
            set
            {
                number = value;
            }
        }

    }
}

