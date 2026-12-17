using DataStructure;
using DataStructureBase;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using WaferDisp;

namespace OutReportManager.ProbeFile
{
    public class CombineSelfFile : ProbeFile
    {
        public CombineSelfFile(string FileName) : base(FileName)
        {

        }
        public CombineSelfFile()
        {

        }

        /// <summary>
        /// 点测前标题每项
        /// </summary>
        public List<ProbeFontItemModel> fontDataItemCols = new List<ProbeFontItemModel> ();

        /// <summary>
        /// 点测数据每项
        /// </summary>
        public List<ProbeItemModel> DataItemCols = new List<ProbeItemModel> ();


        public SelfComBineParam CombineSelfParam_1 = new SelfComBineParam();

        /// <summary>
        /// 保存文件参数
        /// </summary>
        public ProbeFileParam CombineSelfFileParam = new ProbeFileParam ();
      
   
   


        /// <summary>
        /// 数据统计计算
        /// </summary>
        /// <param name="reportPublicData"></param>
        /// <param name="chipInfos_AOI"></param>
        public bool GenProbeOutData(List<publicReportNeedData> reportPublicDatas, ChipInfoCol chipInfoCol, CombineSelfOutData CombineSelfOutData)
        {
            try
            {
                string[] reportNameItem = ProbeReportNameComponent.Split('+');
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
                CombineSelfOutData.ProbeOutName = string.Join("", reportNameItem);

                foreach (var item in fontDataItemCols)
                {
                    ProbeFontItemData probeFontItemData = new ProbeFontItemData(item.HeadText, item.SplitSymbol);
                    if (item.DataComponent.Contains('+'))
                    {
                        string[] data = item.DataComponent.Split('+');
                        ArrayList dataArray = new ArrayList(data);
                        if (dataArray.Count > 1)
                        {
                            for (int i = 0; i < dataArray.Count; i++)
                            {
                                if (reportPublicDatas.Find(s => s.Name == dataArray[i].ToString()) != null)
                                {
                                    data[i] = reportPublicDatas.Find(s => s.Name == dataArray[i].ToString()).Value.ToString();
                                }
                                else
                                {
                                    data[i] = dataArray[i].ToString();
                                }
                            }
                        }

                        probeFontItemData.Value = string.Join("", data);
                    }
                    else
                    {
                        if (reportPublicDatas.Find(s => s.Name == item.DataComponent) != null)
                        {
                            probeFontItemData.Value = reportPublicDatas.Find(s => s.Name == item.DataComponent).Value.ToString();
                        }
                        else
                        {
                            probeFontItemData.Value = item.DataComponent;
                        }
                    }
                    CombineSelfOutData.probeFontItemDatas.Add(probeFontItemData);
                }

                CombineSelfOutData.ProbeFileOutData = new List<string>();

                StringBuilder sb_data = new StringBuilder();
                string bin = "0";
                //数据头

                if (CombineSelfParam_1.OutMapData)
                {
                    ChipInfo[,] chip;
                    TwoDIndex index = new TwoDIndex();
                    string mes;
                    PublicFuctionMeth.ChipInfoModify.ListConvertChipInfoArray(chipInfoCol.list_FinalCombineChipInfo, ref index, out chip, out mes);
                    CombineSelfOutData.ProbeFileOutData.Add("WAFER MAP");
                    for (int i = 0; i < chip.GetLength(0); i++)
                    {
                        string Bin = "";
                        for (int j = 0; j < chip.GetLength(1); j++)
                        {
                            if (chip[i, j] != null)
                            {
                                Bin += chip[i, j].m_Bin;
                            }
                            else
                            {
                                Bin += ".";
                            }
                        }
                        CombineSelfOutData.ProbeFileOutData.Add(Bin);
                    }
                }
                else
                {
                    foreach (var item in DataItemCols)
                    {
                        ProbeItemData probeItemData = new ProbeItemData(item.HeadText);
                        CombineSelfOutData.probeItemDatas.Add(probeItemData);
                    }

                    foreach (var chipinfo in chipInfoCol.list_FinalCombineChipInfo)
                    {
                        sb_data = new StringBuilder();
                        #region 单晶粒数据
                        foreach (var item in DataItemCols)
                        {
                            ProbeItemData probeItemData = new ProbeItemData(item.HeadText);
                            if (item.DataComponent.Contains('+'))
                            {
                                string[] datas = item.DataComponent.Split('+');
                                ArrayList dataArray = new ArrayList(datas);
                                if (dataArray.Count > 1)
                                {
                                    for (int a = 0; a < dataArray.Count; a++)
                                    {
                                        if (dataArray[a].Equals("行坐标Y"))
                                        {
                                            sb_data.Append(chipinfo.m_waferrow.ToString());
                                        }
                                        else if (dataArray[a].Equals("列坐标X"))
                                        {
                                            sb_data.Append(chipinfo.m_wafercol.ToString());
                                        }
                                        else if (dataArray[a].Equals("机械行坐标Y"))
                                        {
                                            sb_data.Append(chipinfo.m_AxisRowlocal.ToString());
                                        }
                                        else if (dataArray[a].Equals("机械列坐标X"))
                                        {
                                            sb_data.Append(chipinfo.m_AxisCollocal.ToString());
                                        }
                                        else if (dataArray[a].Equals("Bin值"))
                                        {
                                            bin = chipinfo.m_Bin.ToString();
                                            sb_data.Append(bin.ToString());
                                        }
                                        else
                                        {
                                            sb_data.Append(dataArray[a]);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (item.DataComponent.Equals("行坐标Y"))
                                {
                                    sb_data.Append(chipinfo.m_waferrow.ToString());
                                }
                                else if (item.DataComponent.Equals("列坐标X"))
                                {
                                    sb_data.Append(chipinfo.m_wafercol.ToString());
                                }
                                else if (item.DataComponent.Equals("机械行坐标Y"))
                                {
                                    sb_data.Append(chipinfo.m_AxisRowlocal.ToString());
                                }
                                else if (item.DataComponent.Equals("机械列坐标X"))
                                {
                                    sb_data.Append(chipinfo.m_AxisCollocal.ToString());
                                }
                                else if (item.DataComponent.Equals("Bin值"))
                                {
                                    bin = chipinfo.m_Bin.ToString();
                                    sb_data.Append(bin.ToString());
                                }
                                else
                                {
                                    sb_data.Append(item.DataComponent);
                                }
                            }
                            sb_data.Append(",");
                        }
                        #endregion
                        CombineSelfOutData.ProbeFileOutData.Add(sb_data.ToString());
                    }

                }

                #region 统计

                double AllNum = chipInfoCol.list_CombineStateChipInfo.Count;
                double OKNum = 0;
                double NGNum = 0;
                List<ChipBinRecord> chipRecords = new List<ChipBinRecord>();

                foreach (ChipInfo item in chipInfoCol.list_CombineStateChipInfo)
                {
                    if (!CombineSelfParam_1.OKBinCol.Contains(item.m_Bin.ToString()))
                    {
                        NGNum++;
                    }
                    else
                    {
                        OKNum++;
                    }
                    ChipBinRecord chip = chipRecords.Find(s => s.Bin == item.m_Bin.ToString());
                    if (chip != null)
                    {
                        chip.Num++;
                    }
                    else
                    {
                        chipRecords.Add(new ChipBinRecord(item.m_Bin.ToString(), 1));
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
                string flag = "";
                foreach (var item in chipRecords)
                {
                    if (CombineSelfParam_1.OKBinCol.Contains(item.Bin))
                    {
                        flag = "P";
                    }
                    else
                    {
                        flag = "F";
                    }
                    CombineSelfOutData.ResultMesShow += ("BIN  =" + item.Bin + "  " + item.Num + "  " + item.Ration.ToString("f2") + "  " + flag + "\r\n");
                }
                CombineSelfOutData.ResultMesShow += ("PassDie  =" + OKNum + "  " + ((OKNum / AllNum) * 100).ToString("f2") + "\r\n");
                CombineSelfOutData.ResultMesShow += ("FailDie  =" + NGNum + "  " + ((NGNum / AllNum) * 100).ToString("f2") + "\r\n");
                CombineSelfOutData.ResultMesShow += ("TotalDie  =" + AllNum);
                #endregion


                return true;
            }
            catch (Exception ex)
            {
                Log.Error("报表输出::合档数据统计异常");
                Log.Exception(ex);
                return false;
            }
        }


        public bool CalDataCheckSpot(List<publicReportNeedData> reportPublicDatas, ChipInfoCol chipInfoCol, CombineSelfOutData CombineSelfOutData)
        {
            try
            {
                string[] reportNameItem = ProbeReportNameComponent.Split('+');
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
                CombineSelfOutData.ProbeOutName = string.Join("", reportNameItem);

                foreach (var item in fontDataItemCols)
                {
                    ProbeFontItemData probeFontItemData = new ProbeFontItemData(item.HeadText, item.SplitSymbol);
                    if (item.DataComponent.Contains('+'))
                    {
                        string[] data = item.DataComponent.Split('+');
                        ArrayList dataArray = new ArrayList(data);
                        if (dataArray.Count > 1)
                        {
                            for (int i = 0; i < dataArray.Count; i++)
                            {
                                if (reportPublicDatas.Find(s => s.Name == dataArray[i].ToString()) != null)
                                {
                                    data[i] = reportPublicDatas.Find(s => s.Name == dataArray[i].ToString()).Value.ToString();
                                }
                                else
                                {
                                    data[i] = dataArray[i].ToString();
                                }
                            }
                        }

                        probeFontItemData.Value = string.Join("", data);
                    }
                    else
                    {
                        if (reportPublicDatas.Find(s => s.Name == item.DataComponent) != null)
                        {
                            probeFontItemData.Value = reportPublicDatas.Find(s => s.Name == item.DataComponent).Value.ToString();
                        }
                        else
                        {
                            probeFontItemData.Value = item.DataComponent;
                        }
                    }
                    CombineSelfOutData.probeFontItemDatas.Add(probeFontItemData);
                }

                CombineSelfOutData.ProbeFileOutData = new List<string>();

                DataStructure.ChipInfo chipinfo;
                StringBuilder sb_data = new StringBuilder();
                int bin = 0;
                //数据头
                foreach (var item in DataItemCols)
                {
                    ProbeItemData probeItemData = new ProbeItemData(item.HeadText);
                    CombineSelfOutData.probeItemDatas.Add(probeItemData);
                }
                //数据,抽检不需要数据
                //for (int i = 0; i < chipInfoCol.arry_FinalCombineChipInfo.GetLength(0); i++)
                //{
                //    for (int j = 0; j < chipInfoCol.arry_FinalCombineChipInfo.GetLength(1); j++)
                //    {
                //        if (chipInfoCol.arry_FinalCombineChipInfo[i, j] != null)
                //        {
                //            sb_data = new StringBuilder();
                //            chipinfo = chipInfoCol.arry_FinalCombineChipInfo[i, j];
                //            #region 单晶粒数据
                //            foreach (var item in DataItemCols)
                //            {
                //                ProbeItemData probeItemData = new ProbeItemData(item.HeadText);
                //                if (item.DataComponent.Contains('+'))
                //                {
                //                    string[] datas = item.DataComponent.Split('+');
                //                    ArrayList dataArray = new ArrayList(datas);
                //                    if (dataArray.Count > 1)
                //                    {
                //                        for (int a = 0; a < dataArray.Count; a++)
                //                        {
                //                            if (dataArray[a].Equals("行坐标Y"))
                //                            {
                //                                sb_data.Append(chipinfo.m_waferrow.ToString());
                //                            }
                //                            else if (dataArray[a].Equals("列坐标X"))
                //                            {
                //                                sb_data.Append(chipinfo.m_wafercol.ToString());
                //                            }
                //                            else if (dataArray[a].Equals("机械行坐标Y"))
                //                            {
                //                                sb_data.Append(chipinfo.m_AxisRowlocal.ToString());
                //                            }
                //                            else if (dataArray[a].Equals("机械列坐标X"))
                //                            {
                //                                sb_data.Append(chipinfo.m_AxisCollocal.ToString());
                //                            }
                //                            else if (dataArray[a].Equals("Bin值"))
                //                            {
                //                                bin = chipinfo.m_Bin;
                //                                sb_data.Append(bin.ToString());
                //                            }
                //                            else
                //                            {
                //                                sb_data.Append(dataArray[a]);
                //                            }
                //                        }
                //                    }
                //                }
                //                else
                //                {
                //                    if (item.DataComponent.Equals("行坐标Y"))
                //                    {
                //                        sb_data.Append(chipinfo.m_waferrow.ToString());
                //                    }
                //                    else if (item.DataComponent.Equals("列坐标X"))
                //                    {
                //                        sb_data.Append(chipinfo.m_wafercol.ToString());
                //                    }
                //                    else if (item.DataComponent.Equals("机械行坐标Y"))
                //                    {
                //                        sb_data.Append(chipinfo.m_AxisRowlocal.ToString());
                //                    }
                //                    else if (item.DataComponent.Equals("机械列坐标X"))
                //                    {
                //                        sb_data.Append(chipinfo.m_AxisCollocal.ToString());
                //                    }
                //                    else if (item.DataComponent.Equals("Bin值"))
                //                    {
                //                        bin = chipinfo.m_Bin;
                //                        sb_data.Append(bin.ToString());
                //                    }
                //                    else
                //                    {
                //                        sb_data.Append(item.DataComponent);
                //                    }
                //                }
                //                sb_data.Append(",");
                //            }
                //            #endregion
                //            CombineSelfOutData.ProbeFileOutData.Add(sb_data.ToString());
                //        }
                //    }
                //}
                return true;
            }
            catch (Exception ex)
            {
                //OutResultFileHelper.Log.Error("报表输出::合档数据统计异常");
                //OutResultFileHelper.Log.Exception(ex);
                return false;
            }
        }

        #region new
        private bool StartCombine(int RowOffset, int ColOffset, ChipInfoCol stFinshChipInfo, CombineSelfOutData combineProbeOutData, bool fastMode1 = false)
        {
            try
            {
                ChipsFindHelper scrHelper = new ChipsFindHelper(stFinshChipInfo.list_FinalCombineChipInfo.Cast<ChipInfoBase>().ToList());
                ChipsFindHelper desHelper = new ChipsFindHelper(stFinshChipInfo.list_InspectedChipInfoRotate.Cast<ChipInfoBase>().ToList());
                #region 找原始档起始点,目标档的坐标
                ChipInfoBase orilocaChip = scrHelper.Find(0, 0);
                ChipInfoBase endlocaChip = desHelper.Find(RowOffset, ColOffset);
                if (orilocaChip != null&& endlocaChip!=null)
                {
                    int m_wafer_min_x = stFinshChipInfo.list_FinalCombineChipInfo.Select(item => item.m_waferrow).Min();
                    int m_wafer_min_y = stFinshChipInfo.list_FinalCombineChipInfo.Select(item => item.m_wafercol).Min();

                    combineProbeOutData.combineResultData.OriBaseRow = endlocaChip.m_waferrow - m_wafer_min_x - RowOffset;
                    combineProbeOutData.combineResultData.OriBaseCol = endlocaChip.m_wafercol - m_wafer_min_y - ColOffset;
                }
                #endregion
                for (int i = 0; i < stFinshChipInfo.list_FinalCombineChipInfo.Count; i++)
                {
                    int row = stFinshChipInfo.list_FinalCombineChipInfo[i].m_waferrow;
                    int col = stFinshChipInfo.list_FinalCombineChipInfo[i].m_wafercol;

                    int endRow = row + RowOffset;
                    int endCol = col + ColOffset;

                    ChipInfoBase scrChip = scrHelper.Find(row, col);
                    ChipInfoBase desChip = desHelper.Find(endRow, endCol);

                    if (desChip != null)
                    {
                        if (scrChip.m_Bin.ToString() != CombineSelfParam_1.ProbeNGBin)
                        {
                            combineProbeOutData.combineResultData.来源OK数++;
                            #region 来源OKBin

                            if (desChip is ChipInfo)
                            {
                                ChipInfo chip = desChip as ChipInfo;


                                if (chip.m_Bin != 1)//大于1代表AOING
                                {
                                    #region 来源OKAOING
                                    combineProbeOutData.combineResultData.来源OK_AOING++;

                                    ChipInfo chipAOING = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol, chip.WaferErrorLocaItem, chip.WaferErrorLocaBin);
                                    chipAOING.m_Bin = chip.m_Bin;
                                    chipAOING.NGRegionColor = chip.NGRegionColor;
                                    chipAOING.WaferErrorLoca = chip.WaferErrorLoca;
                                    chipAOING.WaferErrorReason = chip.WaferErrorReason;
                                    stFinshChipInfo.list_OriOKAOINGChipInfo.Add(chipAOING);


                                    ChipInfo chipAOINGInOri = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol, chip.WaferErrorLocaItem, chip.WaferErrorLocaBin);
                                    chipAOINGInOri.m_Bin = chip.m_Bin;
                                    chipAOINGInOri.NGRegionColor = chip.NGRegionColor;
                                    chipAOINGInOri.WaferErrorLoca = chip.WaferErrorLoca;
                                    chipAOINGInOri.WaferErrorReason = chip.WaferErrorReason;
                                    stFinshChipInfo.list_AOINGInOriChipInfo.Add(chipAOINGInOri);


                                    ChipInfo chiptmp = chip.Clone();
                                    chiptmp.m_waferrow = scrChip.m_waferrow;
                                    chiptmp.m_wafercol = scrChip.m_wafercol;
                                    stFinshChipInfo.list_CombineOKChipInfo.Add(chiptmp);

                                    #region 改Bin操作
                                    bool re = true;
                                    #region 特殊的Bin值设置
                                    foreach (ProbeSpecialBinReset mResultBinReset in CombineSelfParam_1.ProbeSpecialBinResets)
                                    {
                                        if (mResultBinReset.SpecialBin == scrChip.m_Bin.ToString()) //如果是特殊的电性Bin
                                        {
                                            if (mResultBinReset.needToJudge)
                                            {
                                                if (chip.WaferErrorLoca == mResultBinReset.ResultDefect)
                                                {
                                                    scrChip.m_Bin = Convert.ToInt16(mResultBinReset.ResetBin);
                                                    combineProbeOutData.combineResultData.改膜留Bin数++;
                                                    re = false;
                                                }
                                            }
                                        }
                                    }
                                    #region 修改AOI特殊项BIN值
                                    foreach (AOISpecialDefectBinSet mResultBinReset in CombineSelfParam_1.AOISpecialDefectBinSets)
                                    {
                                        if (mResultBinReset.AOISpecialDefect == desChip.m_Bin.ToString()) //如果AOI是特殊Bin
                                        {
                                            scrChip.m_Bin = Convert.ToInt16(mResultBinReset.SpecialDefectBin);
                                            combineProbeOutData.combineResultData.AOI改Bin数++;
                                            re = false;
                                            break;
                                        }
                                    }
                                    #endregion
                                    #region 修改来源制定Bin的值
                                    foreach (ProbeSpecialBinChange mResultBinReset in CombineSelfParam_1.ProbeSpecialBinChanges)
                                    {
                                        if (mResultBinReset.SpecialBin == scrChip.m_Bin.ToString())
                                        {
                                            scrChip.m_Bin = Convert.ToInt16(mResultBinReset.ResetBin);
                                            combineProbeOutData.combineResultData.来源改Bin数++;
                                            re = false;
                                            break;
                                        }
                                    }
                                    #endregion
                                    if (re)
                                    {
                                        scrChip.m_Bin = Convert.ToInt16(CombineSelfParam_1.AOINGBin); //只有非特殊Bin才是150
                                    }
                                    #endregion
                                    #endregion
                                    #endregion



                                    ChipInfo chipState = chip.Clone();
                                    chipState.m_waferrow = scrChip.m_waferrow;
                                    chipState.m_wafercol = scrChip.m_wafercol;
                                    chipState.m_Bin = scrChip.m_Bin;
                                    stFinshChipInfo.list_CombineStateChipInfo.Add(chipState);


                                }
                                else
                                {
                                    #region 来源OKAOIOK
                                    combineProbeOutData.combineResultData.来源OK_AOIOK++;
                                    scrChip.m_Bin = Convert.ToInt16(CombineSelfParam_1.AOIOKBin);


                                    ChipInfo chiptmp = chip.Clone();
                                    chiptmp.m_waferrow = scrChip.m_waferrow;
                                    chiptmp.m_wafercol = scrChip.m_wafercol;
                                    stFinshChipInfo.list_CombineOKChipInfo.Add(chiptmp);


                                    ChipInfo chipState = chip.Clone();
                                    chipState.m_Bin = scrChip.m_Bin;
                                    chipState.m_waferrow = scrChip.m_waferrow;
                                    chipState.m_wafercol = scrChip.m_wafercol;
                                    stFinshChipInfo.list_CombineStateChipInfo.Add(chipState);

                                    #endregion
                                }
                            }
                            combineProbeOutData.combineResultData.合档后总数++;
                            #endregion
                        }
                        else
                        {
                            combineProbeOutData.combineResultData.来源NG数++;
                            #region 来源NGBin
                            if (desChip is ChipInfo)
                            {
                                ChipInfo chip = desChip as ChipInfo;

                              
                                if (chip.m_Bin != 1)
                                {
                                    combineProbeOutData.combineResultData.来源NG_AOING++;
                                    #region 来源NGAOING

                                    #region 改Bin操作
                                    bool re = true;
                                    #region 特殊的Bin值设置
                                    foreach (ProbeSpecialBinReset mResultBinReset in CombineSelfParam_1.ProbeSpecialBinResets)
                                    {
                                        if (mResultBinReset.SpecialBin == scrChip.m_Bin.ToString()) //如果是特殊的电性Bin
                                        {
                                            if (mResultBinReset.needToJudge)
                                            {
                                                if (chip.WaferErrorLoca == mResultBinReset.ResultDefect)
                                                {
                                                    scrChip.m_Bin = Convert.ToInt16(mResultBinReset.ResetBin);
                                                    combineProbeOutData.combineResultData.改膜留Bin数++;
                                                    re = false;
                                                }
                                            }
                                        }
                                    }
                                    #region 修改AOI特殊项BIN值
                                    foreach (AOISpecialDefectBinSet mResultBinReset in CombineSelfParam_1.AOISpecialDefectBinSets)
                                    {
                                        if (mResultBinReset.AOISpecialDefect == desChip.m_Bin.ToString()) //如果AOI是特殊Bin
                                        {
                                            scrChip.m_Bin = Convert.ToInt16(mResultBinReset.SpecialDefectBin);
                                            combineProbeOutData.combineResultData.AOI改Bin数++;
                                            re = false;
                                            break;
                                        }
                                    }
                                    #endregion
                                    #region 修改来源制定Bin的值
                                    foreach (ProbeSpecialBinChange mResultBinReset in CombineSelfParam_1.ProbeSpecialBinChanges)
                                    {
                                        if (mResultBinReset.SpecialBin == scrChip.m_Bin.ToString()) //如果AOI是特殊Bin
                                        {
                                            scrChip.m_Bin = Convert.ToInt16(mResultBinReset.ResetBin);
                                            combineProbeOutData.combineResultData.来源改Bin数++;
                                            re = false;
                                            break;
                                        }
                                    }
                                    #endregion
                                    if (re)
                                    {
                                        scrChip.m_Bin = Convert.ToInt16(CombineSelfParam_1.ProbeNGAOINGBin);
                                    }
                                    #endregion
                                    #endregion

                                    ChipInfo chipAOINGInOri = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol, chip.WaferErrorLocaItem, chip.WaferErrorLocaBin);
                                    chipAOINGInOri.m_Bin = chip.m_Bin;
                                    chipAOINGInOri.NGRegionColor = chip.NGRegionColor;
                                    chipAOINGInOri.WaferErrorLoca = chip.WaferErrorLoca;
                                    chipAOINGInOri.WaferErrorReason = chip.WaferErrorReason;
                                    stFinshChipInfo.list_AOINGInOriChipInfo.Add(chipAOINGInOri);

                                    ChipInfo chipState = chip.Clone();
                                    chipState.NGRegionColor = Color.DarkRed.ToArgb();
                                    chipState.m_waferrow = scrChip.m_waferrow;
                                    chipState.m_wafercol = scrChip.m_wafercol;
                                    chipState.m_Bin = scrChip.m_Bin;
                                    stFinshChipInfo.list_CombineStateChipInfo.Add(chipState);

                                    #endregion
                                }
                                else
                                {
                                    combineProbeOutData.combineResultData.来源NG_AOIOK++;
                                    #region 来源NGAOIOK


                                    ChipInfo chipState = chip.Clone();
                                    chipState.m_waferrow = scrChip.m_waferrow;
                                    chipState.m_wafercol = scrChip.m_wafercol;
                                    chipState.m_Bin = scrChip.m_Bin;
                                    chipState.NGRegionColor = Color.DarkRed.ToArgb();
                                    stFinshChipInfo.list_CombineStateChipInfo.Add(chipState);

                                    #endregion
                                }

                                ChipInfo chipInfo = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol, chip.WaferErrorLocaItem, chip.WaferErrorLocaBin);
                                chipInfo.m_Bin = 1;
                                chipInfo.NGRegionColor = chip.NGRegionColor;//点测NG得晶粒在合档视图里面按检测的颜色走。
                                stFinshChipInfo.list_CombineOKChipInfo.Add(chipInfo);
                            }
                            #endregion
                        }
                        desChip.IsMark = true;
                    }
                    else
                    {
                        #region 来源有AOI空晶粒
                        if (scrChip is ChipInfo)
                        {
                            ChipInfo chip = scrChip as ChipInfo;
                            chip.m_Bin = Convert.ToInt16(CombineSelfParam_1.EmptyBin);//空洞Bin


                            ChipInfo chipState = chip.Clone();
                            chipState.m_waferrow = scrChip.m_waferrow;
                            chipState.m_wafercol = scrChip.m_wafercol;
                            chipState.m_Bin = scrChip.m_Bin;
                            chipState.NGRegionColor = CombineSelfParam_1.EmptyColor;
                            stFinshChipInfo.list_CombineStateChipInfo.Add(chipState);



                            ChipInfo chipCombineInfo = chip.Clone();
                            chipCombineInfo.m_Bin = Convert.ToInt16(CombineSelfParam_1.EmptyBin);
                            chipCombineInfo.NGRegionColor = CombineSelfParam_1.EmptyColor;
                            stFinshChipInfo.list_CombineOKChipInfo.Add(chipCombineInfo);

                            if (chip.m_Bin.ToString() == CombineSelfParam_1.ProbeNGBin)
                            {
                                combineProbeOutData.combineResultData.来源NG空洞数++;//保持点测NG，改点不为NULL,
                                combineProbeOutData.combineResultData.来源NG数++;
                                combineProbeOutData.combineResultData.来源NG_AOING++;//来源档NGAOI空  算来源NGAOING                    
                            }
                            else
                            {
                                combineProbeOutData.combineResultData.来源OK数++;
                                combineProbeOutData.combineResultData.空洞数++;
                            }

                        }

                        #endregion
                    }
                    combineProbeOutData.combineResultData.来源总数++;
                }

                #region AOI有来源Null
                List<ChipInfoBase> tempList = stFinshChipInfo.list_InspectedChipInfoRotate.Cast<ChipInfoBase>().ToList().FindAll(s => s.IsMark == false);

                foreach (ChipInfoBase item in tempList)
                {
                    ChipInfo chip = item as ChipInfo;
                    ChipInfo chipInfo = chip.Clone();
                    chipInfo.m_waferrow = item.m_waferrow - RowOffset;
                    chipInfo.m_wafercol = item.m_wafercol - ColOffset;
                    bool re = true;
                    foreach (AOISpecialDefectBinSet mResultBinReset in CombineSelfParam_1.AOISpecialDefectBinSets)
                    {
                        if (mResultBinReset.AOISpecialDefect == chipInfo.m_Bin.ToString()) //如果是特殊Bin
                        {
                            chipInfo.m_Bin = Convert.ToInt16(mResultBinReset.SpecialDefectBin);
                            combineProbeOutData.combineResultData.AOI改Bin数++;
                            re = false;
                            break;
                        }
                    }
                    if (re)
                    {
                        chipInfo.m_Bin = Convert.ToInt16(CombineSelfParam_1.ProbeNullAOIMatchBin);
                    }

                    chipInfo.NGRegionColor = CombineSelfParam_1.ProbeNullAOIMatchColor.ToArgb();
                    stFinshChipInfo.list_CombineOKChipInfo.Add(chipInfo);

                    if (CombineSelfParam_1.ProbeNullAOIMatchBinAdd)
                    {
                        ChipInfo chipState = chip.Clone();
                        chipState.m_waferrow = item.m_waferrow - RowOffset;
                        chipState.m_wafercol = item.m_wafercol - ColOffset;
                        chipState.m_Bin = Convert.ToInt16(CombineSelfParam_1.ProbeNullAOIMatchBin);
                        chipState.NGRegionColor = Convert.ToInt16(CombineSelfParam_1.probeNullAOIMatchColor);
                        stFinshChipInfo.list_CombineStateChipInfo.Add(chipState);
                    }
                

                    combineProbeOutData.combineResultData.AOI超限数++;
                }
                #endregion
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("报表输出::AOI与来源档合档异常");
                
                Log.Exception(ex);
                return false;
            }
            
        }
        #endregion

        public override bool OutCombineResult(OutResultFileHelperParam outReportHelperParam, string fileBasePath, ChipInfoCol stFinshChipInfo, ResultDispInfo resultDispInfo, out ProbeOutData ProbeOutData,out string mes, RecipeCombineFileParam recipeCombineFileParam = null,string fileColDir = null, bool fastMode = false)
        {
            mes = "";
            CombineSelfOutData CombineProbeOutData = new CombineSelfOutData(this.Name);
            ProbeOutData = CombineProbeOutData;
            try
            {
                if (stFinshChipInfo.list_OriChipInfo.Count < 1 || stFinshChipInfo.list_InspectedChipInfo.Count < 5)
                {
                    mes += this.Name + ":原始晶粒数组与AOI晶粒数组为空,合档失败退出";
                    Log.Error(this.Name + ":原始晶粒数组与AOI晶粒数组为空,合档失败退出");
                    return false;
                }
                ChipInfosCombineData chipInfosCombineData = stFinshChipInfo.chipInfosCombineDatas.FirstOrDefault(s => s.Name.Equals("主检合档"));
                if (chipInfosCombineData == null)
                {
                    chipInfosCombineData = new ChipInfosCombineData("主检合档");
                    stFinshChipInfo.chipInfosCombineDatas.Insert(0, chipInfosCombineData);
                }
                //进行合档,并统计好数据
                if (!MethPriorityCollect(ref resultDispInfo.publicReportNeedDatas, stFinshChipInfo.list_InspectedChipInfo, CombineProbeOutData))
                {
                    mes += this.Name + ":统计晶粒优先级异常";
                    Log.Error(this.Name + ":统计晶粒优先级异常");
                    return false;
                }



                TwoDIndex Offset = new TwoDIndex();
                //1,旋转晶粒数组方向
                RotateType mRotateType = CombineSelfParam_1.mRotateType;
                stFinshChipInfo.list_InspectedChipInfoRotate = AngleRotate.AngRotate(mRotateType, stFinshChipInfo.list_InspectedChipInfo);//旋转目标MAP行列 //需要同时旋转原始档案的行列坐标
                stFinshChipInfo.list_FinalCombineChipInfo = AngleRotate.AngRotate(mRotateType, stFinshChipInfo.list_OriChipInfo); //旋转原始档案MAP的行列
                if (chipInfosCombineData.UseOffset)
                {
                    Log.Info("使用指定偏移量:R_" + chipInfosCombineData.CombineRow + "||C_" + chipInfosCombineData.CombineCol);
                    Offset.row = chipInfosCombineData.CombineRow;
                    Offset.col = chipInfosCombineData.CombineCol;
                }
                else
                {
                    #region 新合档方式
                    switch (CombineSelfParam_1.combineMode)
                    {
                        case CombineMode.空洞点:
                            try
                            {
                                int borderRemove = CombineSelfParam_1.BorderRemove;
                                if (!WaferDisp.WaferAlignment.AlignmentByMark(stFinshChipInfo.list_FinalCombineChipInfo.Cast<ChipInfoBase>().ToList(), stFinshChipInfo.list_InspectedChipInfoRotate.Cast<ChipInfoBase>().ToList(), out Offset.row, out Offset.col, false))
                                {
                                    mes += "新合档算法失败";
                                    Log.Error("新合档算法失败");
                                    return false;
                                }
                            }
                            catch (Exception ex)
                            {
                                mes += "新合档算法失败";
                                Log.Error("新合档算法异常");
                                Log.Exception(ex);
                                return false;
                            }
                            break;
                        case CombineMode.边缘与空洞:
                            #region 新合档方式
                            try
                            {
                                if (!WaferAlignment.Execute(stFinshChipInfo.list_FinalCombineChipInfo.Cast<ChipInfoBase>().ToList(), stFinshChipInfo.list_InspectedChipInfoRotate.Cast<ChipInfoBase>().ToList(), out Offset.row, out Offset.col))
                                {
                                    mes += "新合档算法失败，偏移量计算失败";
                                    Log.Error("新合档算法失败，偏移量计算失败");
                                    return false;
                                }
                            }
                            catch (Exception ex)
                            {
                                mes += "新合档算法失败，偏移量计算失败";
                                Log.Error("新合档算法异常");
                                Log.Exception(ex);
                                return false;
                            }
                            #endregion
                            break;
                        default:
                            break;
                    }
                    #endregion
                    Log.Info("偏移量:R_" + Offset.row + "||C_" + Offset.col);
                }
                chipInfosCombineData.CombineRow = Offset.row;
                chipInfosCombineData.CombineCol = Offset.col;
                chipInfosCombineData.RotateType= (int)CombineSelfParam_1.mRotateType;

                if (!StartCombine(Offset.row, Offset.col, stFinshChipInfo, CombineProbeOutData, fastMode))
                {
                    resultDispInfo.JudgeMes = "来源档合档失败";
                    return false;
                }

                if (CombineSelfParam_1.MapErosion > 0)
                {
                    PublicFuctionMeth.ChipInfoModify.ErosionMap(stFinshChipInfo.list_CombineOKChipInfo, CombineSelfParam_1.MapErosion, CombineSelfParam_1.MapErosionColor);
                }

                #region 离散消除
                if (CombineSelfParam_1.UseCombineFilter)
                {
                    try
                    {
                        //5.进行离散消除
                        List<ChipInfo> chipInfos = new List<ChipInfo>();
                        foreach (ChipInfo item in stFinshChipInfo.list_CombineOKChipInfo)
                        {
                            chipInfos.Add(item.Clone());
                        }

                        //从ChipInfo转InfoBase 
                        List<ChipInfoBase> chipInfoBases = new List<ChipInfoBase>();
                        foreach (ChipInfo item in chipInfos)
                        {
                            if (item is ChipInfoBase)
                            {
                                chipInfoBases.Add(item as ChipInfoBase);
                            }
                        }
                        WaferDisp.WaferAlignment.RemoveDispersedPoint2(chipInfoBases, CombineSelfParam_1.FilterAreaSize, 1, CombineSelfParam_1.CountourRemove);
                        foreach (ChipInfoBase item in chipInfoBases)
                        {
                            if (item is ChipInfo)
                            {
                                ChipInfo chipInfo = item as ChipInfo;
                                if (chipInfo.m_Bin == 1)
                                {
                                    if (chipInfo.WaferErrorLoca != "")
                                    {
                                        chipInfo.NGRegionColor = CombineSelfParam_1.FilterCryColor.ToArgb();
                                        chipInfo.WaferErrorLoca = "";
                                    }
                                }
                                stFinshChipInfo.list_CombineOKFilerChipInfp.Add(item as ChipInfo);
                            }
                        }
                        CalChipInfoData(stFinshChipInfo.list_CombineOKFilerChipInfp, CombineProbeOutData);

                    }
                    catch (Exception ex)
                    {
                        mes += "报表输出::离散消除异常";
                        Log.Error("报表输出::离散消除异常");
                        Log.Exception(ex);
                    }
                }

                #endregion

                if (!fastMode)
                {
                    chipInfosCombineData.SetMainChips(ChipInfosCombineData.SetMapType.Main, stFinshChipInfo.list_OriChipInfo);
                    chipInfosCombineData.SetMainChips(ChipInfosCombineData.SetMapType.Sub, stFinshChipInfo.list_InspectedChipInfo);
                    chipInfosCombineData.SetMainChips(ChipInfosCombineData.SetMapType.State, stFinshChipInfo.list_CombineStateChipInfo);
                    chipInfosCombineData.SetMainChips(ChipInfosCombineData.SetMapType.CombineOK, stFinshChipInfo.list_CombineOKChipInfo);
                }

                UpdatePublicData(resultDispInfo.publicReportNeedDatas, CombineProbeOutData);

                GenProbeOutData(resultDispInfo.publicReportNeedDatas, stFinshChipInfo, CombineProbeOutData);

           

                UpdateReportData(outReportHelperParam, resultDispInfo, stFinshChipInfo, ProbeOutData);
                resultDispInfo.YeildState = YeildJudge(outReportHelperParam, ProbeOutData, out resultDispInfo.JudgeMes);
                string statisticMes = "";
                StatisticReport(outReportHelperParam, ProbeOutData, out statisticMes);
                OutResultFile(CombineProbeOutData, stFinshChipInfo, fileBasePath, fileColDir);
                return true;
            }
            catch (Exception ex)
            {
                mes += this.Name + ":合档输出数据过程出现异常" + ex.Message;
                Log.Error(this.Name + ":合档输出数据过程出现异常" + ex.Message);
                return false;
            }
        }

    }
    public class SelfCombineResultData:ResultData
    {
   
        public int 来源特殊Bin数 = 0;//点测MAP特殊缺陷bin值
    
    }


    public class SelfComBineParam
    {
    
        //显示空洞bin
        private int EmptyBinSet = 121;

        public int EmptyColor = Color.DarkRed.ToArgb();
        /// <summary>
        /// 来源NullAOI定位颜色
        /// </summary>
        public int probeNullAOIMatchColor = Color.DarkRed.ToArgb();

        //显示超限BIN
        private int m_AOIOverBin = -1;

        /// 晶粒异常时的Bin值
        /// </summary>
        private int mAOINGBin = 150;

        /// <summary>
        /// 晶粒OKbin
        /// </summary>
        private int mAOIOKBin = 1;

  
        /// <summary>
        /// 合档匹配率
        /// </summary>
        private double mProbeAOIMatchRate = 0.9;
        /// <summary>
        /// 偏移率
        /// </summary>
        public int mMoveDistance = 5;
        /// <summary>
        /// 点测特殊bin设置
        /// </summary>
        private List<ProbeSpecialBinReset> mProbeSpecialBinResets = new List<ProbeSpecialBinReset>();
        /// <summary>
        /// AOI特殊Bin设置
        /// </summary>
        private List<AOISpecialDefectBinSet> mAOISpecialDefectBinSets = new List<AOISpecialDefectBinSet>();
        /// <summary>
        /// AOI特殊Bin设置
        /// </summary>
        private List<ProbeSpecialBinChange>  mProbeSpecialBinChanges = new List<ProbeSpecialBinChange>();

        [CategoryAttribute("1.来源档配置"), DisplayName("NG Bin值")]
        public string ProbeNGBin { get; set; } = "151";
        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(System.Drawing.Design.UITypeEditor))]
        [Category("1.来源档配置")]
        [DisplayName("OK值统计范围")]
        public List<string> OKBinCol { get; set; } = new List<string>();

        /// <summary>
        /// 剔除的边缘个数
        /// </summary>
        [CategoryAttribute("2.合档配置"), DisplayName("合档后内缩个数")]
        public int MapErosion { set; get; } = 0;

        public int m_MapErosionColor = Color.Black.ToArgb();
        [XmlIgnore]
        [CategoryAttribute("2.合档配置"), DisplayName("缩放后颜色")]
        public Color MapErosionColor
        {
            get { return Color.FromArgb(m_MapErosionColor); }
            set { m_MapErosionColor = value.ToArgb(); }
        }

        [CategoryAttribute("2.合档配置"), DisplayName("旋转角度")]
        public RotateType mRotateType { set; get; }

        [CategoryAttribute("2.合档配置"), DisplayName("合档模式")]
        public CombineMode combineMode { set; get; } = CombineMode.空洞点;

        #region Bin设定

        [CategoryAttribute("3.Bin值设定"), DisplayName("AOI NG Bin值")]
        public string AOINGBin { get; set; } = "150";

        [CategoryAttribute("3.Bin值设定"), DisplayName("AOI OK Bin值")]
        public string AOIOKBin { get; set; } = "1";

        [CategoryAttribute("3.Bin值设定"), DisplayName("来源NGAOINGBin值")]
        public string ProbeNGAOINGBin { get; set; } = "156";
        [CategoryAttribute("3.Bin值设定"), DisplayName("来源空AOI定位Bin")]
        public string ProbeNullAOIMatchBin { get; set; } = "156";
        [CategoryAttribute("3.Bin值设定"), DisplayName("来源空AOI定位数据补充")]
        public bool ProbeNullAOIMatchBinAdd { get; set; } = false;

        [CategoryAttribute("3.Bin值设定"), DisplayName("空洞 Bin值")]
        public string EmptyBin { get; set; } = "156";
        [CategoryAttribute("3.Bin值设定"), DisplayName("点测特殊Bin重置")]
        public List<ProbeSpecialBinReset> ProbeSpecialBinResets
        {
            get { return mProbeSpecialBinResets; }
            set { mProbeSpecialBinResets = value; }
        }

        [CategoryAttribute("3.Bin值设定"), DisplayName("AOI特殊瑕疵Bin值设置")]
        public List<AOISpecialDefectBinSet> AOISpecialDefectBinSets
        {
            get { return mAOISpecialDefectBinSets; }
            set { mAOISpecialDefectBinSets = value; }
        }
        [CategoryAttribute("3.Bin值设定"), DisplayName("来源Bin设置")]
        public List<ProbeSpecialBinChange> ProbeSpecialBinChanges
        {
            get { return mProbeSpecialBinChanges; }
            set { mProbeSpecialBinChanges = value; }
        }
        [XmlIgnore]
        [CategoryAttribute("4.主合档颜色档配置"), DisplayName("空洞Color")]
        public Color AOIEmptyColor
        {
            get { return Color.FromArgb(EmptyColor); }
            set { EmptyColor = value.ToArgb(); }
        }
        [XmlIgnore]
        [CategoryAttribute("4.主合档颜色档配置"), DisplayName("来源空AOI定位Color")]
        public Color ProbeNullAOIMatchColor
        {
            get { return Color.FromArgb(probeNullAOIMatchColor); }
            set { probeNullAOIMatchColor = value.ToArgb(); }
        }
        #endregion


        #region 合档自检
        [CategoryAttribute("5.合档自检方式"), DisplayName("开启合档自检")]
        public bool UseCombineCheck { set; get; } = true;
        [CategoryAttribute("5.合档自检方式"), DisplayName("轮廓内缩")]
        public int BorderRemove { set; get; } = 2;
        [CategoryAttribute("5.合档自检方式"), DisplayName("标记点面积")]
        public int MarkArea { set; get; } = 2;
        #endregion

        #region 离散

        [CategoryAttribute("6.离散设置"), DisplayName("启用离散消除")]
        public bool UseCombineFilter { get; set; } = false;
        [CategoryAttribute("6.离散设置"), DisplayName("离散点最小面积")]
        public int FilterAreaSize { get; set; } = 9;
        [CategoryAttribute("6.离散设置"), DisplayName("边缘剔除")]
        public int CountourRemove { get; set; } = 2;

        public int FilterCryColorArgb = 0;
        [XmlIgnore]
        [CategoryAttribute("6.离散设置"), DisplayName("离散晶粒颜色")]
        public Color FilterCryColor
        {
            get { return Color.FromArgb(FilterCryColorArgb); }
            set { FilterCryColorArgb = value.ToArgb(); }
        }
        #endregion

        [CategoryAttribute("7.特殊设置"), DisplayName("Map坐标数据输出")]
        public bool OutMapData { get; set; } = false;


      



    }
}
