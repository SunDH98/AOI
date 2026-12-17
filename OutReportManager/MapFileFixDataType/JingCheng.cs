using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataStructure;
using System.Collections;
using DataStructureBase;

namespace OutReportManager.MapFileFixDataType
{
    public class JingCheng : IMapTypeFileData
    {

        CombineProbeOutData combineProbeOutData;
        public void CombineOutFixData(ProbeFile.ProbeReadParam probeReadParam, List<publicReportNeedData> publicReportNeedData, ChipInfoCol stFinshChipInfo, CombineProbeOutData combineProbeOutData,List<string> probeNGBins)
        {
            int row = 0;
            int col = 0;
            int rowIndex = 0;
            this.combineProbeOutData = combineProbeOutData;
            WaferDisp.ChipsFindHelper scrHelper = new WaferDisp.ChipsFindHelper(stFinshChipInfo.list_FinalCombineChipInfo.Cast<ChipInfoBase>().ToList());
            ChipInfoBase orChip = new ChipInfo();

            //先写点测的头文件，然后再写数据
            for (int i = 0; i < probeReadParam.map_HeadDataStartLine; i++)
            {
                string prodata = string.Empty;
                string data = combineProbeOutData.ProbeFileOriData[i];

                if (probeReadParam.UseHeadDataModify)
                {
                    string[] strArray2 = data.Split(probeReadParam.map_SpiltSymbol);
                    if (i == probeReadParam.IndexStartTime)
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
                                prodata += strArray2[a] + ",";
                            }

                        }
                    }
                    else if (i == probeReadParam.IndexEndTime)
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
                                prodata += strArray2[a] + ",";
                            }

                        }
                    }
                    else if (i == probeReadParam.IndexMachineID)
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
                                prodata += strArray2[a] + ",";
                            }

                        }
                    }
                    else if (i == probeReadParam.IndexRecipe)
                    {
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
                                prodata += strArray2[a] + ",";
                            }

                        }
                    }
                    else
                    {

                    }
                }
                else
                {
                    prodata = data;
                }
                combineProbeOutData.ProbeFileOutData.Add(prodata);
            }

            double AllNum = stFinshChipInfo.list_FinalCombineChipInfo.Count;
            double OKNum = 0;
            double NGNum = 0;
            List<ProbeFile.ChipBinRecord> chipRecords = new List<ProbeFile.ChipBinRecord>();
            foreach (var item in ConvertNumberToLetter(probeReadParam.AllBinCol[0]))//修改报错sunDH
            {
                chipRecords.Add(new ProbeFile.ChipBinRecord(item, 0));
            }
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
                ProbeFile.ChipBinRecord chip = chipRecords.Find(s => s.Bin == item.m_Bin.ToString());
                if (chip != null)
                {
                    chip.Num++;
                }

            }
            for (int i = 0; i < chipRecords.Count; i++)
            {
                if ((chipRecords[i].Bin).All(Char.IsUpper))
                {
                    chipRecords[i].Bin = ConverttoLetterNumber(chipRecords[i].Bin[0]).ToString();
                }
            }
            combineProbeOutData.ProbeFileOutData.Add("");
            foreach (var item in chipRecords)
            {
                item.CalRation(AllNum);
            }

            foreach (var item in chipRecords)
            {
                combineProbeOutData.ProbeFileOutData.Add("BIN=" + item.Bin + "  " + item.Num);
            }
            combineProbeOutData.ProbeFileOutData.Add("");
            for (int i = probeReadParam.map_DataStartLine; i < combineProbeOutData.ProbeFileOriData.Count; i++)
            {
                string prodata = string.Empty;
                string data = combineProbeOutData.ProbeFileOriData[i];

                //数据写入?????
                if (i >= probeReadParam.map_DataStartLine)
                {
                    char[] dataMes = data.ToCharArray();
                    try//sunDH
                    {
                        for (int a = 0; a < dataMes.Length; a++)
                        {
                            if (dataMes[a] != probeReadParam.map_EmptyChipFlag && dataMes[a] != probeReadParam.map_MarkChipFlag)
                            {
                                orChip = scrHelper.Find(rowIndex, a);
                                dataMes[a] = Convert.ToChar(orChip.m_Bin.ToString());
                                //dataMes[a] = (char)Convert.ToInt32(orChip.m_Bin);
                            }
                        }
                    }
                    catch (Exception E)//????
                    {
                        throw; 
                    }
                    prodata = new string(dataMes);
                    combineProbeOutData.ProbeFileOutData.Add(prodata);
                    rowIndex++;
                }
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
                ProbeFileOutData.Add("[ BIN SUMMARY]");//sunDH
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
                // if (combineProbeOutData.ProbeFileOriData[i].Equals(""))//YT的来源档没有开头标题sunDH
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
                        AllBinCol[j] = ALLbin[j].Substring(4, 2);//?????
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

    }
}
