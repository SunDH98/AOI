using DataStructure;
using DataStructureBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace OutReportManager.MapFileFixDataType
{
    
    public class SanAnJiCheng : IMapTypeFileData
    {
        public void CombineOutFixData(ProbeFile.ProbeReadParam probeReadParam, List<publicReportNeedData> publicReportNeedData, ChipInfoCol stFinshChipInfo, CombineProbeOutData combineProbeOutData, List<string> probeNGBins)
        {
            int num = 0;
            int rowIndex = 0;
            bool isMapDataFinish = false;

            WaferDisp.ChipsFindHelper scrHelper = new WaferDisp.ChipsFindHelper(stFinshChipInfo.list_FinalCombineChipInfo.Cast<ChipInfoBase>().ToList());
            ChipInfoBase orChip = new ChipInfo();

            //先写点测的头文件，然后再写数据
            for (int i = 0; i < combineProbeOutData.ProbeFileOriData.Count; i++)
            {
                string prodata = string.Empty;
                string data = combineProbeOutData.ProbeFileOriData[i];

                //数据写入
                if ((num >= probeReadParam.map_DataStartLine) && !isMapDataFinish)
                {
                    if (data == probeReadParam.map_DataEndSTR)
                    {
                        isMapDataFinish = true;
                        combineProbeOutData.ProbeFileOutData.Add(data);
                        num++;
                        continue;
                    }

                    switch (probeReadParam._MapProbeFileDataType)
                    {
                        case ProbeFile.ProbeReadParam.MapProbeFileDataType.字节型:
                            {
                                char[] dataMes = data.ToCharArray();
                                for (int a = 0; a < dataMes.Length; a++)
                                {
                                    if (dataMes[a] != probeReadParam.map_EmptyChipFlag && dataMes[a] != probeReadParam.map_MarkChipFlag)
                                    {
                                        if (!probeNGBins.Contains(dataMes[a].ToString()))
                                        {
                                            orChip = scrHelper.Find(rowIndex, a);
                                            char bin;
                                            if (Char.TryParse(orChip.m_Bin.ToString(), out bin))
                                            {
                                                dataMes[a] = bin;
                                            }
                                        }
                                    }
                                }
                                prodata = new string(dataMes);
                            }
                            break;
                        case ProbeFile.ProbeReadParam.MapProbeFileDataType.字符型:
                            {
                                string rowText = data.Replace(probeReadParam.map_RowHeadTextStr, "");
                                string[] dataMes = rowText.Split(probeReadParam.map_SpiltSymbolStr.ToCharArray());
                        
                                for (int a = 0; a < dataMes.Length; a++)
                                {
                                    if (dataMes[a] != probeReadParam.map_EmptyChipFlagStr && dataMes[a] != probeReadParam.map_MarkChipFlagStr)
                                    {
                                        if (!probeNGBins.Contains(dataMes[a].ToString()))
                                        {
                                            orChip = scrHelper.Find(rowIndex, a);
                                            if (orChip!=null&& orChip.m_Bin>1)
                                            {
                                                dataMes[a] = orChip.m_Bin.ToString("000");
                                            }
                                        }
                                    }
                                }
                                StringBuilder stringBuilder = new StringBuilder();
                                stringBuilder.Append(probeReadParam.map_RowHeadTextStr);
                                for (int a = 0;a< dataMes.Length; a++)
                                {
                                    stringBuilder.Append(dataMes[a]);
                                    
                                    if (a!= dataMes.Length-1)
                                    {
                                        stringBuilder.Append(probeReadParam.map_SpiltSymbolStr);

                                    }
                                }
                                prodata=stringBuilder.ToString();
                            }
                            break;
                        default:
                            break;
                    }

                    combineProbeOutData.ProbeFileOutData.Add(prodata);
                    rowIndex++;
                }
                else if (probeReadParam.UseHeadDataModify)
                {
                    string[] strArray2 = data.Split(':');
                    if (num == probeReadParam.IndexStartTime)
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
                                prodata += strArray2[a] + ":";
                            }

                        }
                    }
                    else if (num == probeReadParam.IndexEndTime)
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
                                prodata += strArray2[a] + ":";
                            }

                        }
                    }
                    else if (num == probeReadParam.LotNo)//LotNo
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
                    else if (num == probeReadParam.WaferNo)//waferNo
                    {
                        publicReportNeedData publicData = publicReportNeedData.FirstOrDefault(s => s.Name == PublicReportData.产品ID.ToString());

                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a == strArray2.Length - 1)
                            {
                                if (publicData != null)
                                {
                                    string[] waferID = publicData.Value.ToString().Split('-');
                                    if(waferID.Length>1)
                                        prodata += waferID[1];
                                    else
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
                    else if (num == probeReadParam.IndexMachineID)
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
                                prodata += strArray2[a] + ":";
                            }

                        }
                    }
                    else if (num == probeReadParam.IndexRecipe)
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
                                prodata += strArray2[a] + ":";
                            }

                        }
                    }
                    else
                    {
                        prodata = data;
                    }
                    combineProbeOutData.ProbeFileOutData.Add(prodata);
                }
                else //直接写入文档
                {
                    combineProbeOutData.ProbeFileOutData.Add(data);
                }

                num++; //只有特定的行才开始有数据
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
    }
}
