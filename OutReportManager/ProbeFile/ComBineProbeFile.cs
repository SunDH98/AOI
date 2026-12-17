using DataStructure;
using DataStructureBase;
using HalconDotNet;
using PublicFuctionMeth.CommonBehavior;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using WaferDisp;

namespace OutReportManager.ProbeFile
{
    public class ComBineProbeFile : ProbeFile, ISourceFileCombine, PublicFuctionMeth.CommonBehavior.IObjPathSettingBehavior
    {
        public ComBineProbeFile(string name) : base(name)
        {

        }
        public ComBineProbeFile()
        {
        }

        #region 参数
        /// <summary>
        /// 基础参数
        /// </summary>
        public CombineProbeBaseParam combineProbeBaseParam = new CombineProbeBaseParam();

        /// <summary>
        /// 合档参数设置
        /// </summary>
        public ProbeComBineParam comBineParam = new ProbeComBineParam();

        /// <summary>
        /// 点测文件读取设置
        /// </summary>
        public ProbeReadParam probeReadParam = new ProbeReadParam();

        #endregion


        #region 合档流程方法
        private void StartSimpleCombine(int RowOffset, int ColOffset, ChipInfoCol stFinshChipInfo, CombineProbeOutData combineProbeOutData)
        {
            try
            {
                ChipsFindHelper scrHelper = new ChipsFindHelper(stFinshChipInfo.list_FinalCombineChipInfo.Cast<ChipInfoBase>().ToList());
                ChipsFindHelper desHelper = new ChipsFindHelper(stFinshChipInfo.list_InspectedChipInfoRotate.Cast<ChipInfoBase>().ToList());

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
                        ChipInfo orichip = scrChip as ChipInfo;
                        ChipInfo resultchip = desChip as ChipInfo;

                        orichip.WaferErrorLoca = resultchip.WaferErrorLoca;

                        if (!comBineParam.ProbeNGBinSafe.Contains(scrChip.m_Bin.ToString()))
                        {
                            combineProbeOutData.combineResultData.来源OK数++;
                            #region 来源OKBin

                            if (desChip is ChipInfo)
                            {
                                ChipInfo chip = desChip as ChipInfo;

                                ChipInfo chipState = chip.Clone();
                                chipState.m_waferrow = scrChip.m_waferrow;
                                chipState.m_wafercol = scrChip.m_wafercol;

                                if (chip.m_Bin != 1)//大于1代表AOING
                                {
                                    #region 来源OKAOING
                                    combineProbeOutData.combineResultData.来源OK_AOING++;

                                    scrChip.m_Bin = desChip.m_Bin;
                                    #endregion
                                }
                                else
                                {
                                    #region 来源OKAOIOK
                                    combineProbeOutData.combineResultData.来源OK_AOIOK++;
                                    #endregion
                                }
                            }


                            combineProbeOutData.combineResultData.合档后总数++;
                            combineProbeOutData.combineResultData.合档后总数_含空洞++;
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
                                    scrChip.m_Bin = chip.m_Bin;
                                    #endregion
                                }
                                else
                                {
                                    combineProbeOutData.combineResultData.来源NG_AOIOK++;
                                    #region 来源NGAOIOK

                                    #endregion
                                }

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

                            if (comBineParam.EmptyBinReset)
                            {
                                chip.m_Bin = Convert.ToInt16(comBineParam.EmptyBin);//空洞Bin
                            }

                            if (comBineParam.ProbeNGBinSafe.Contains(chip.m_Bin.ToString()))
                            {
                                combineProbeOutData.combineResultData.来源NG空洞数++;
                                combineProbeOutData.combineResultData.来源NG数++;
                                combineProbeOutData.combineResultData.来源NG_AOING++;//来源档NGAOI空  算来源NGAOING                    
                            }
                            else
                            {
                                combineProbeOutData.combineResultData.来源OK数++;
                                combineProbeOutData.combineResultData.空洞数++;
                                combineProbeOutData.combineResultData.合档后总数_含空洞++;
                            }

                        }

                        #endregion
                    }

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
                    foreach (AOISpecialDefectBinSet mResultBinReset in comBineParam.AOISpecialDefectBinSets)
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
                        chipInfo.m_Bin = Convert.ToInt16(comBineParam.ProbeNullAOIMatchBin);
                    }

                    combineProbeOutData.combineResultData.AOI超限数++;
                }
                #endregion
            }
            catch (Exception ex)
            {
                Log.Error("报表输出::AOI与来源档合档异常");
                Log.Exception(ex);
            }
        }
        /// <summary>
        /// 将AOI和点测合档,AOI的数据和点测的偏差row，col,即AOI的加row，col是点测的数据，不知道点测的会不会超出数组
        /// COW点测合档测试
        /// </summary>
        /// <param name="RowOffset"></param>
        /// <param name="ColOffset"></param>
        /// <param name="ProbeChipInfoArray"></param>
        /// <param name="AOIChipInfoArray"></param>
        /// <param name="BinValue"></param>
        private void StartCombine(int RowOffset, int ColOffset, ChipInfoCol stFinshChipInfo, CombineProbeOutData combineProbeOutData, bool fastMode1 = false)
        {
            try
            {
                ChipsFindHelper scrHelper = new ChipsFindHelper(stFinshChipInfo.list_FinalCombineChipInfo.Cast<ChipInfoBase>().ToList());
                ChipsFindHelper desHelper = new ChipsFindHelper(stFinshChipInfo.list_InspectedChipInfoRotate.Cast<ChipInfoBase>().ToList());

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
                        ChipInfo orichip = scrChip as ChipInfo;
                        ChipInfo resultchip = desChip as ChipInfo;
                        orichip.GetChipLocal(resultchip);
                        if (!comBineParam.ProbeNGBinSafe.Contains(scrChip.m_Bin.ToString()))
                        {
                            combineProbeOutData.combineResultData.来源OK数++;
                            #region 来源OKBin
                            orichip.WaferErrorLoca = resultchip.WaferErrorLoca;
                            orichip.NGRegionColor = desChip.NGRegionColor;
                            if (desChip is ChipInfo)
                            {
                                //ChipInfo chip = desChip as ChipInfo;
                                if (resultchip.m_Bin != 1)//大于1代表AOING
                                {
                                    #region 来源OKAOING
                                    combineProbeOutData.combineResultData.来源OK_AOING++;
                                    bool isItemCombineNG = false;
                                    foreach (SubOriFileMes item in stFinshChipInfo.SubOriFileMeses)
                                    {
                                        if (item.NGBinWrite == resultchip.m_Bin.ToString())
                                        {
                                            scrChip.m_Bin = resultchip.m_Bin;
                                            orichip.NGRegionColor = item.NGBinColor;
                                            isItemCombineNG = true;
                                            combineProbeOutData.combineResultData.子项合档NG数++;
                                            break;
                                        }
                                    }

                                    ChipInfo chipAOING = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol, resultchip.WaferErrorLocaItem, resultchip.WaferErrorLocaBin);
                                    chipAOING.m_Bin = resultchip.m_Bin;
                                    chipAOING.NGRegionColor = resultchip.NGRegionColor;
                                    chipAOING.WaferErrorLoca = resultchip.WaferErrorLoca;
                                    chipAOING.WaferErrorReason = resultchip.WaferErrorReason;
                                    stFinshChipInfo.list_OriOKAOINGChipInfo.Add(chipAOING);


                                    ChipInfo chipAOINGInOri = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol, resultchip.WaferErrorLocaItem, resultchip.WaferErrorLocaBin);
                                    chipAOINGInOri.m_Bin = resultchip.m_Bin;
                                    chipAOINGInOri.NGRegionColor = resultchip.NGRegionColor;
                                    chipAOINGInOri.WaferErrorLoca = resultchip.WaferErrorLoca;
                                    chipAOINGInOri.WaferErrorReason = resultchip.WaferErrorReason;
                                    stFinshChipInfo.list_AOINGInOriChipInfo.Add(chipAOINGInOri);


                                    ChipInfo chiptmp = resultchip.Clone();
                                    chiptmp.m_waferrow = scrChip.m_waferrow;
                                    chiptmp.m_wafercol = scrChip.m_wafercol;
                                    if (isItemCombineNG)
                                    {
                                        chiptmp.NGRegionColor = orichip.NGRegionColor;
                                    }
                                    stFinshChipInfo.list_CombineOKChipInfo.Add(chiptmp);

                                    #region 改Bin操作
                                    bool re = true;
                                    #region 特殊的Bin值设置
                                    foreach (ProbeSpecialBinReset mResultBinReset in comBineParam.ProbeSpecialBinResets)
                                    {
                                        if (mResultBinReset.SpecialBin == scrChip.m_Bin.ToString()) //如果是特殊的电性Bin
                                        {
                                            if (mResultBinReset.needToJudge)
                                            {
                                                if (resultchip.WaferErrorLoca == mResultBinReset.ResultDefect)
                                                {
                                                    scrChip.m_Bin = Convert.ToInt16(mResultBinReset.ResetBin);
                                                    combineProbeOutData.combineResultData.改膜留Bin数++;
                                                    re = false;
                                                }
                                            }
                                            else
                                            {
                                                scrChip.m_Bin = Convert.ToInt16(mResultBinReset.ResetBin);
                                                combineProbeOutData.combineResultData.改膜留Bin数++;
                                                re = false;

                                            }
                                        }
                                    }
                                    #region 修改AOI特殊项BIN值
                                    foreach (AOISpecialDefectBinSet mResultBinReset in comBineParam.AOISpecialDefectBinSets)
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
                                    foreach (ProbeSpecialBinChange mResultBinReset in comBineParam.ProbeSpecialBinChanges)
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
                                        if (comBineParam.AOINGBinFollowInspectBin)
                                        {
                                            scrChip.m_Bin = resultchip.m_Bin;
                                        }
                                        else
                                        {
                                            if (!isItemCombineNG)
                                            {
                                                scrChip.m_Bin = Convert.ToInt16(comBineParam.AOINGBin);
                                            }

                                        }
                                    }
                                    #endregion
                                    #endregion
                                    #endregion


                                    ChipInfo chipState = resultchip.Clone();
                                    chipState.m_waferrow = scrChip.m_waferrow;
                                    chipState.m_wafercol = scrChip.m_wafercol;
                                    chipState.m_Bin = scrChip.m_Bin;

                                    stFinshChipInfo.list_CombineStateChipInfo.Add(chipState);

                                }
                                else
                                {
                                    #region 来源OKAOIOK
                                    combineProbeOutData.combineResultData.来源OK_AOIOK++;

                                    ChipInfo chiptmp = resultchip.Clone();
                                    chiptmp.m_waferrow = scrChip.m_waferrow;
                                    chiptmp.m_wafercol = scrChip.m_wafercol;
                                    stFinshChipInfo.list_CombineOKChipInfo.Add(chiptmp);


                                    ChipInfo chipState = resultchip.Clone();
                                    chipState.m_waferrow = scrChip.m_waferrow;
                                    chipState.m_wafercol = scrChip.m_wafercol;
                                    chipState.m_Bin = scrChip.m_Bin;
                                    stFinshChipInfo.list_CombineStateChipInfo.Add(chipState);

                                    #endregion
                                }
                            }


                            combineProbeOutData.combineResultData.合档后总数++;
                            combineProbeOutData.combineResultData.合档后总数_含空洞++;
                            #endregion
                        }
                        else
                        {
                            combineProbeOutData.combineResultData.来源NG数++;
                            orichip.NGRegionColor = comBineParam.probeNGBinColor;//保护Bin颜色
                            #region 来源NGBin
                            if (desChip is ChipInfo)
                            {
                                ChipInfo chip = desChip as ChipInfo;


                                if (chip.m_Bin != 1)
                                {
                                    combineProbeOutData.combineResultData.来源NG_AOING++;
                                    #region 来源NGAOING

                                    if (comBineParam.ProbeNGAOINGBinReset)
                                    {
                                        #region 改Bin操作
                                        bool re = true;
                                        #region 特殊的Bin值设置
                                        foreach (ProbeSpecialBinReset mResultBinReset in comBineParam.ProbeSpecialBinResets)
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
                                                else
                                                {
                                                    scrChip.m_Bin = Convert.ToInt16(mResultBinReset.ResetBin);
                                                    combineProbeOutData.combineResultData.改膜留Bin数++;
                                                    re = false;
                                                }
                                            }
                                        }
                                        #region 修改AOI特殊项BIN值
                                        foreach (AOISpecialDefectBinSet mResultBinReset in comBineParam.AOISpecialDefectBinSets)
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
                                        foreach (ProbeSpecialBinChange mResultBinReset in comBineParam.ProbeSpecialBinChanges)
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
                                            if (!comBineParam.ProbeNGAOINGBinResetWhenAOISpecial)
                                            {
                                                scrChip.m_Bin = Convert.ToInt16(comBineParam.ProbeNGAOINGBin);
                                            }

                                        }
                                        #endregion
                                        #endregion
                                    }


                                    ChipInfo chipAOINGInOri = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol, chip.WaferErrorLocaItem, chip.WaferErrorLocaBin);
                                    chipAOINGInOri.m_Bin = chip.m_Bin;
                                    chipAOINGInOri.NGRegionColor = chip.NGRegionColor;
                                    chipAOINGInOri.WaferErrorLoca = chip.WaferErrorLoca;
                                    chipAOINGInOri.WaferErrorReason = chip.WaferErrorReason;
                                    stFinshChipInfo.list_AOINGInOriChipInfo.Add(chipAOINGInOri);
                                    #endregion

                                }
                                else
                                {
                                    combineProbeOutData.combineResultData.来源NG_AOIOK++;
                                    #region 来源NGAOIOK

                                    #endregion
                                }
                                if (comBineParam.ProbeNGBinResetAOING)
                                {
                                    scrChip.m_Bin = Convert.ToInt16(comBineParam.AOINGBin);
                                }

                                ChipInfo chipInfo = chip.Clone();
                                chipInfo.m_Bin = scrChip.m_Bin;
                                chipInfo.m_waferrow = scrChip.m_waferrow;
                                chipInfo.m_wafercol = scrChip.m_wafercol;
                                chipInfo.NGRegionColor=scrChip.NGRegionColor;
                                stFinshChipInfo.list_CombineOKChipInfo.Add(chipInfo);



                                ChipInfo chipState = chip.Clone();
                                chipState.m_waferrow = scrChip.m_waferrow;
                                chipState.m_wafercol = scrChip.m_wafercol;
                                chipState.m_Bin = scrChip.m_Bin;
                                chipState.WaferErrorLoca = "";
                                chipState.WaferErrorLocaItem.Clear();
                                chipState.WaferErrorLocaBin.Clear();
                                chipState.NGRegionColor = comBineParam.probeNGBinColor;
                                stFinshChipInfo.list_CombineStateChipInfo.Add(chipState);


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
                            chip.NGRegionColor = comBineParam.EmptyColor;//保护Bin颜色
                            if (comBineParam.EmptyBinReset)
                            {
                                if (comBineParam.ModifyProbeOKWhenEmpty)
                                {
                                    if (!comBineParam.ProbeNGBinSafe.Contains(chip.m_Bin.ToString()))
                                    {
                                        chip.m_Bin = Convert.ToInt16(comBineParam.EmptyBin);//空洞Bin
                                    }
                                }
                                else
                                {
                                    chip.m_Bin = Convert.ToInt16(comBineParam.EmptyBin);//空洞Bin
                                }

                            }

                            ChipInfo chipState = chip.Clone();
                            chipState.m_waferrow = scrChip.m_waferrow;
                            chipState.m_wafercol = scrChip.m_wafercol;
                            chipState.m_Bin = scrChip.m_Bin;
                            chipState.WaferErrorLoca = "";
                            chipState.WaferErrorLocaItem.Clear();
                            chipState.WaferErrorLocaBin.Clear();
                            chipState.NGRegionColor = comBineParam.EmptyColor;
                            stFinshChipInfo.list_CombineStateChipInfo.Add(chipState);


                            ChipInfo chipCombineInfo = chip.Clone();
                            chipCombineInfo.m_Bin = Convert.ToInt16(comBineParam.EmptyBin);
                            chipCombineInfo.NGRegionColor = comBineParam.EmptyColor;
                            stFinshChipInfo.list_CombineOKChipInfo.Add(chipCombineInfo);

                            if (comBineParam.ProbeNGBinSafe.Contains(chip.m_Bin.ToString()))
                            {
                                combineProbeOutData.combineResultData.来源NG空洞数++;
                                combineProbeOutData.combineResultData.来源NG数++;
                                combineProbeOutData.combineResultData.来源NG_AOING++;//来源档NGAOI空  算来源NGAOING                    
                            }
                            else
                            {
                                combineProbeOutData.combineResultData.来源OK数++;
                                combineProbeOutData.combineResultData.空洞数++;
                                combineProbeOutData.combineResultData.合档后总数_含空洞++;
                            }

                        }

                        #endregion
                    }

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
                    foreach (AOISpecialDefectBinSet mResultBinReset in comBineParam.AOISpecialDefectBinSets)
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
                        chipInfo.m_Bin = Convert.ToInt16(comBineParam.ProbeNullAOIMatchBin);
                    }

                    combineProbeOutData.ProbeMatchErrorList.Add(chipInfo.m_wafercol + "," + chipInfo.m_waferrow + "," + chipInfo.m_Bin);

                    chipInfo.NGRegionColor = comBineParam.ProbeNullAOIMatchColor.ToArgb();
                    stFinshChipInfo.list_CombineOKChipInfo.Add(chipInfo);

                    ChipInfo chipState = chip.Clone();
                    chipState.m_waferrow = item.m_waferrow - RowOffset;
                    chipState.m_wafercol = item.m_wafercol - ColOffset;
                    chipState.m_Bin = Convert.ToInt16(comBineParam.ProbeNullAOIMatchBin);
                    chipState.WaferErrorLoca = "";
                    chipState.WaferErrorLocaItem.Clear();
                    chipState.WaferErrorLocaBin.Clear();
                    chipState.NGRegionColor = comBineParam.probeNullAOIMatchColor;
                    stFinshChipInfo.list_CombineStateChipInfo.Add(chipState);

                    combineProbeOutData.combineResultData.AOI超限数++;
                }
                #endregion
            }
            catch (Exception ex)
            {
                Log.Error("报表输出::AOI与来源档合档异常");
                Log.Exception(ex);
            }
        }

       

        #endregion


        #region 生成合档后坐标文档
        /// <summary>
        /// 生成点测数据,
        /// </summary>
        /// <param name="path"></param>
        private void GenProbeOutData(ref List<publicReportNeedData> publicReportNeedData, ChipInfoCol stFinshChipInfo, CombineProbeOutData combineProbeOutData)
        {
            ///通过设定的来源档名称找到来源档。
            try
            {
                string[] reportNameItem = ProbeReportNameComponent.Split('+');
                publicReportNeedData ReportNeedData;

                for (int i = 0; i < reportNameItem.Length; i++)
                {
                    ReportNeedData = publicReportNeedData.Find(s => s.Name == reportNameItem[i]);
                    if (ReportNeedData != null)
                    {
                        reportNameItem[i] = ReportNeedData.Value.ToString();
                    }
                }
                //确认来源档的名称
                combineProbeOutData.ProbeOutName = string.Join("", reportNameItem);//sunDH来源档名称
            }
            catch (Exception ex)
            {
                Log.Error("来源档文件名解析异常");
                Log.Exception(ex);
                return;
            }


            switch (probeReadParam.ProbeTypes)
            {
                case ProbeReadParam.ProbeType.坐标式:
                    GenLocaProbeOutData(ref publicReportNeedData, stFinshChipInfo, combineProbeOutData);
                    break;
                case ProbeReadParam.ProbeType.Map式:
                    GenMapProbeOutData(ref publicReportNeedData, stFinshChipInfo, combineProbeOutData);
                    break;
                default:
                    break;
            }


            #region 统计

            double AllNum = stFinshChipInfo.list_FinalCombineChipInfo.Count;
            double OKNum = 0;
            double NGNum = 0;
            List<ChipBinRecord> chipRecords = new List<ChipBinRecord>();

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
            try
            {
                chipRecords.Sort((a, b) =>
                {
                    if (Convert.ToInt32(a.Bin) > Convert.ToInt32(b.Bin))
                    {
                        return 1;
                    }
                    else
                    {
                        return -1;
                    }
                });
            }
            catch (Exception)
            {
                Log.Debug("存在非整型Bin值,不排序");
            }

            string flag = "";
            foreach (var item in chipRecords)
            {
                if (probeReadParam.OKBinCol.Contains(item.Bin))
                {
                    flag = "P";
                }
                else
                {
                    flag = "F";
                }
                combineProbeOutData.ResultMesShow += ("BIN  =" + item.Bin + "  " + item.Num + "  " + item.Ration.ToString("f2") + "  " + flag + "\r\n");
            }
            combineProbeOutData.ResultMesShow += ("PassDie  =" + OKNum + "  " + ((OKNum / AllNum) * 100).ToString("f2") + "\r\n");
            combineProbeOutData.ResultMesShow += ("FailDie  =" + NGNum + "  " + ((NGNum / AllNum) * 100).ToString("f2") + "\r\n");
            combineProbeOutData.ResultMesShow += ("TotalDie  =" + AllNum);
            #endregion

        }

        void GenLocaProbeOutData(ref List<publicReportNeedData> publicReportNeedData, ChipInfoCol stFinshChipInfo, CombineProbeOutData combineProbeOutData)
        {
            combineProbeOutData.ProbeFileOutData = new List<string>();
            int num = 0;
            int row = 0;
            int col = 0;
            string mes = string.Empty;

            ChipsFindHelper scrHelper = new ChipsFindHelper(stFinshChipInfo.list_FinalCombineChipInfo.Cast<ChipInfoBase>().ToList());
            ChipsFindHelper oriHelper=null;
            if (probeReadParam.UseDefectBinOut)
            {
                oriHelper = new ChipsFindHelper(stFinshChipInfo.list_OriChipInfo.Cast<ChipInfoBase>().ToList());
            }
            ChipInfoBase orChip = new ChipInfo();
            StringBuilder prodata = new StringBuilder();
            //先写点测的头 文件，然后再写数据
            for (int i = 0; i < combineProbeOutData.ProbeFileOriData.Count; i++)
            {
                string data = combineProbeOutData.ProbeFileOriData[i];

              


                //数据写入
                if ((num >= probeReadParam.loca_DataStartLine) && (data != "")) //parse chip data from starting row index.，从m_data_start_line_idx行开始有数据
                {
                    string[] strArray2 = data.Split(probeReadParam.loca_SpiltSymbol);

                    foreach (string item in probeReadParam.addNewbin)
                    {
                        Array.Resize(ref strArray2, strArray2.Length + 1);
                    }


                    if ((strArray2.Length != 0) && (strArray2.Length >= 3)) //要读取X，Y，Bin的值，所以大于3
                    {
                        row = Convert.ToInt32(strArray2[probeReadParam.loca_DataXColIndex]); //行坐标
                        col = Convert.ToInt32(strArray2[probeReadParam.loca_DataYColIndex]); //列坐标

                        //mapFileSetting.m_bin_idx //Bin值的位置
                    }

                    prodata.Clear();
                    for (int j = 0; j < strArray2.Length; j++)
                    {
                        //当到达了bin值那一列，如果点测不为空，就将bin值写进去，
                        if (j == probeReadParam.loca_DataBinColIndex)
                        {
                            orChip = scrHelper.Find(row, col);
                            if (!probeReadParam.UseDefectBinOut)
                            {
                                if (probeReadParam.binWithSymbol)
                                {
                                    try
                                    {
                                        char[] datas = strArray2[j].ToCharArray();

                                        char[] bin_c = orChip.m_Bin.ToString().ToCharArray();
                                        int lengthDif = datas.Length - bin_c.Length;
                                        for (int a = 0; a < bin_c.Length; a++)
                                        {
                                            datas[a + lengthDif] = bin_c[a];
                                        }
                                        prodata.Append(new string(datas));
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error("生成坐标档写入Bin数据出现异常" + ex.Message);
                                    }


                                }
                                else
                                {
                                    if (orChip != null)
                                    {
                                        ChipInfo chip = orChip as ChipInfo;

                                        prodata.Append(orChip.m_Bin.ToString());
                                    }
                                }
                            }
                            else
                            {
                                orChip = oriHelper.Find(row, col);
                                if (orChip != null)
                                {
                                    ChipInfo chip = orChip as ChipInfo;

                                    prodata.Append(orChip.m_Bin.ToString());
                                }
                            }

                        }
                        else if (probeReadParam.UseDefectNameOut && j == probeReadParam.DefectOutNameIndex)
                        {
                            orChip = scrHelper.Find(row, col);
                            if (orChip != null)
                            {

                                if (orChip is ChipInfo)
                                {
                                    ChipInfo chip = orChip as ChipInfo;

                                    if (chip.WaferErrorLoca != string.Empty)
                                    {
                                        if (chip.WaferErrorLoca == "多合档NG")
                                        {
                                            prodata.Append("多合档NG");

                                        }
                                        else
                                        {
                                            DefectNameOut nameOut = probeReadParam.DefectNameOuts.Find(s => s.DefectName.Equals(chip.WaferErrorLoca));
                                            if (nameOut != null && nameOut.OutDefectName != string.Empty)
                                            {
                                                prodata.Append(nameOut.OutDefectName);
                                            }
                                            else
                                            {
                                                prodata.Append("未找到瑕疵:" + chip.WaferErrorLoca + "的输出名-需配置添加-或输出名为空");
                                            }
                                        }

                                    }

                                }
                            }
                        }
                        else if (probeReadParam.UseDefectBinOut && j == strArray2.Length - probeReadParam.addNewbin.Count) //新增列写入值01 - probeReadParam.addNewbin.Count
                        {

                            orChip = scrHelper.Find(row, col);
                            if (orChip != null)
                            {
                                ChipInfo chip = orChip as ChipInfo;
                                prodata.Append(orChip.m_Bin.ToString());
                            }
                        }
                        else
                        {
                            prodata.Append(strArray2[j]);
                        }
                        if (j != strArray2.Length - 1) prodata.Append(",");

                    }

                    combineProbeOutData.ProbeFileOutData.Add(prodata.ToString());

                }
                else if (probeReadParam.UseHeadDataModify)
                {
                    string[] strArray2 = data.Split(probeReadParam.loca_SpiltSymbol);
                    prodata.Clear();
                    if (num == probeReadParam.IndexStartTime)
                    {
                        publicReportNeedData publicData = publicReportNeedData.FirstOrDefault(s => s.Name == PublicReportData.检测开始时间_年月日时分秒.ToString());

                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a == strArray2.Length - 1)
                            {
                                if (publicData != null)
                                {
                                    prodata.Append(publicData.Value);
                                }
                                else
                                {
                                    prodata.Append("找不到" + PublicReportData.检测开始时间_年月日时分秒.ToString() + "数据");
                                }

                            }
                            else
                            {
                                prodata.Append(strArray2[a] + ",");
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
                                    prodata.Append(publicData.Value);
                                }
                                else
                                {
                                    prodata.Append("找不到" + PublicReportData.检测结束时间_年月日时分秒.ToString() + "数据");
                                }

                            }
                            else
                            {
                                prodata.Append(strArray2[a] + ",");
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
                                    prodata.Append(publicData.Value);
                                }
                                else
                                {
                                    prodata.Append("找不到" + PublicReportData.机台编号.ToString() + "数据");
                                }

                            }
                            else
                            {
                                prodata.Append(strArray2[a] + ",");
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
                                    prodata.Append(publicData.Value);
                                }
                                else
                                {
                                    prodata.Append("找不到" + PublicReportData.配方名称.ToString() + "数据");
                                }

                            }
                            else
                            {
                                prodata.Append(strArray2[a] + ",");
                            }

                        }
                    }
                    else if (num == probeReadParam.loca_DataStartLine - 1)
                    {

                        for (int a = 0; a < strArray2.Length; a++)
                        {
                            if (a + 1 == strArray2.Length)
                            {
                                prodata.Append(strArray2[a] + ",");//加上原报表的最后一列数据
                                int o = 1;
                                foreach (string item in probeReadParam.addNewbin)
                                {
                                    Array.Resize(ref strArray2, strArray2.Length + 1);
                                    strArray2[a + o] = item;

                                    prodata.Append(strArray2[a + o] + ",");
                                    o++;
                                }
                                break;
                            }
                            else
                            {
                                prodata.Append(strArray2[a] + ",");
                            }
                        }
                    }
                    else
                    {
                        prodata.Append(data);
                    }
                    combineProbeOutData.ProbeFileOutData.Add(prodata.ToString());
                }
                else //直接写入文档
                {

                    combineProbeOutData.ProbeFileOutData.Add(data);
                }

                num++; //只有特定的行才开始有数据
            }
            if (comBineParam.ProbeNullAOIMatchBinAdd)
            {
                for (int a = 0; a < combineProbeOutData.ProbeMatchErrorList.Count; a++)
                {
                    combineProbeOutData.ProbeFileOutData.Add(combineProbeOutData.ProbeMatchErrorList[a]);
                }
            }
        }

        #region Map式文件生成
        /// <summary>
        /// 生成点测数据,
        /// </summary>
        /// <param name="path"></param>
        private void GenMapProbeOutData(ref List<publicReportNeedData> publicReportNeedData, ChipInfoCol stFinshChipInfo, CombineProbeOutData combineProbeOutData)
        {
            combineProbeOutData.ProbeFileOutData = new List<string>();

            MapFileFixDataType.IMapTypeFileData FixData = null;

            if (probeReadParam.mRotateType != RotateType.None)
            {
                List<ChipInfo> chips = AngleRotate.AngRotate(probeReadParam.mRotateType, stFinshChipInfo.list_FinalCombineChipInfo);
                stFinshChipInfo.list_FinalCombineChipInfo.Clear();
                stFinshChipInfo.list_FinalCombineChipInfo = chips;
            }

            switch (probeReadParam.FileFormat)
            {
                case MapFixDataType.FormatCCC:
                    FixData = new MapFileFixDataType.ChenChenChen();
                    break;
                case MapFixDataType.FormatJC:
                    FixData = new MapFileFixDataType.JingCheng();
                    break;
                case MapFixDataType.FormatYT:
                    FixData = new MapFileFixDataType.YunTian();
                    break;
                case MapFixDataType.FormatSA:
                    FixData = new MapFileFixDataType.SanAnJiCheng();
                    break;
                default:
                    break;
            }
            FixData.CombineOutFixData(probeReadParam, publicReportNeedData, stFinshChipInfo, combineProbeOutData, comBineParam.ProbeNGBinSafe);
        }


        #endregion
        #endregion


        #region 来源文件操作
        public bool IsDataFileExit(string oriPath, string waferID, string deviceNameID, string recipeName, string cassetID, string station,out string mes)
        {
            mes = "";
            try
            {
               
                #region 单份
                try
                {
                    string probeFileDir = "";
                    string probeFilePath = "";
                    if (!File.Exists(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\OriProbe" + probeReadParam.FileSubFix))
                    {
                        string fileName = "";
                        if (probeReadParam.EnableConstFileName)
                        {

                            fileName = probeReadParam.ConstFileName;
                        }
                        else
                        {
                            fileName = waferID + probeReadParam.FileSubFix;
                        }

                        if (probeReadParam.FindFileWidthDeviceName)
                        {
                            if (deviceNameID == "")
                            {
                                mes += "料号信息为空:无法通过料号进行寻找来源档,请查看料号是否配置！！";
                                Log.Error("料号信息为空:无法通过料号进行寻找来源档,请查看料号是否配置！！");
                                return false;
                            }
                            probeFileDir = combineProbeBaseParam.FilefromPath + "\\" + deviceNameID + "\\";
                        }
                        else if (probeReadParam.FindFileWidthRecipeName)
                        {
                            probeFileDir = combineProbeBaseParam.FilefromPath + "\\" + recipeName + "\\";
                        }
                        else
                        {
                            probeFileDir = combineProbeBaseParam.FilefromPath + "\\";
                        }
                        Log.Info("开始从目标路径寻找坐标档:" + probeFileDir);
                        if (File.Exists(probeFileDir + "\\" + fileName))
                        {
                            probeFilePath = probeFileDir + "\\" + fileName;
                            if (!Directory.Exists(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\"))
                            {
                                Directory.CreateDirectory(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\");
                            }
                            File.Copy(probeFileDir + "\\" + fileName, oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\OriProbe" + probeReadParam.FileSubFix);
                        }
                        else
                        {
                            DirectoryInfo dir_Info = new DirectoryInfo(probeFileDir);
                            DirectoryInfo[] itemDir_info = dir_Info.GetDirectories();
                            foreach (var item in itemDir_info)
                            {
                                if (JudgeFileExIT(item, fileName, ref probeFilePath))
                                {
                                    if (!Directory.Exists(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\"))
                                    {
                                        Directory.CreateDirectory(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\");
                                    }
                                    File.Copy(probeFilePath, oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\OriProbe" + probeReadParam.FileSubFix);
                                    goto FileSeed;
                                }
                                Log.Info("寻找来源档文件:" + item.FullName);
                            }
                            mes += "指定路径下所有根目录找不到来源档文件" + probeFileDir;
                            Log.Info("指定路径下所有根目录找不到来源档文件");
                            return false;
                        }
                    }
                FileSeed:
                    Log.Info("寻找到来源档文件:" + probeFilePath);

                    foreach (SubInspectFileReadParam item in comBineParam.subInspectFileReadParams)
                    {
                        Log.Info("开始寻找子项来源档文件:" + item.FileName);
                        try
                        {
                            if (!File.Exists(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\" + item.FileName + "OriProbe" + item.FileSubFix))
                            {
                                string fileName = waferID + item.FileSubFix;
                                probeFilePath = item.FilePath + "\\" + waferID + item.FileSubFix;

                                if (File.Exists(probeFilePath))
                                {

                                    if (!Directory.Exists(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\"))
                                    {
                                        Directory.CreateDirectory(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\");
                                    }
                                    File.Copy(probeFilePath, oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\" + item.FileName + "OriProbe" + item.FileSubFix);

                                }
                                else
                                {
                                    DirectoryInfo dir_Info = new DirectoryInfo(item.FilePath);
                                    DirectoryInfo[] itemDir_info = dir_Info.GetDirectories();
                                    foreach (var itemDir in itemDir_info)
                                    {
                                        if (JudgeFileExIT(itemDir, fileName, ref probeFilePath))
                                        {
                                            Log.Info("找到子项来源档文件:" + probeFilePath);
                                            if (!Directory.Exists(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\"))
                                            {
                                                Directory.CreateDirectory(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\");
                                            }
                                            File.Copy(probeFilePath, oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\" + item.FileName + "OriProbe.csv");
                                            goto SubFileSeed;
                                        }
                                    }
                                    mes += item.FileName + "寻找来源失败,文件不存在！";
                                    return false;
                                }
                            }
                        SubFileSeed:;
                        }
                        catch (Exception ex)
                        {
                            Log.Error("寻找子项来源档时异常:" + item.FileName + ex.Message);
                        }

                    }

                    return true;
                }
                catch (Exception ex)
                {
                    Log.Error("寻找来源档时异常:" + ex.Message);
                    return false;
                }
                #endregion


            }
            catch (Exception ex)
            {
                Log.Info("寻找来源档文件异常");
                Log.Exception(ex);
                return false;
            }
        }
        public bool IsDataFileExit(string oriPath, string waferID, string deviceNameID, string recipeName, string cassetID, string station,string ScoureFileName, out string mes)
        {
            mes = "";
            try
            {

                #region 单份
                try
                {
                    string probeFileDir = "";
                    string probeFilePath = "";
                    if (!File.Exists(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\OriProbe" + probeReadParam.FileSubFix))
                    {
                        string fileName = "";
                        if (probeReadParam.EnableConstFileName)
                        {

                            fileName = ScoureFileName/*probeReadParam.ConstFileName*/;
                        }
                        else
                        {
                            fileName = waferID + probeReadParam.FileSubFix;
                        }

                        if (probeReadParam.FindFileWidthDeviceName)
                        {
                            if (deviceNameID == "")
                            {
                                mes += "料号信息为空:无法通过料号进行寻找来源档,请查看料号是否配置！！";
                                Log.Error("料号信息为空:无法通过料号进行寻找来源档,请查看料号是否配置！！");
                                return false;
                            }
                            probeFileDir = combineProbeBaseParam.FilefromPath + "\\" + deviceNameID + "\\";
                        }
                        else if (probeReadParam.FindFileWidthRecipeName)
                        {
                            probeFileDir = combineProbeBaseParam.FilefromPath + "\\" + recipeName + "\\";
                        }
                        else
                        {
                            probeFileDir = combineProbeBaseParam.FilefromPath + "\\";
                        }
                        Log.Info("开始从目标路径寻找坐标档:" + probeFileDir);
                        if (File.Exists(probeFileDir + "\\" + fileName))
                        {
                            probeFilePath = probeFileDir + "\\" + fileName;
                            if (!Directory.Exists(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\"))
                            {
                                Directory.CreateDirectory(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\");
                            }
                            File.Copy(probeFileDir + "\\" + fileName, oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\OriProbe" + probeReadParam.FileSubFix);
                        }
                        else
                        {
                            DirectoryInfo dir_Info = new DirectoryInfo(probeFileDir);
                            DirectoryInfo[] itemDir_info = dir_Info.GetDirectories();
                            foreach (var item in itemDir_info)
                            {
                                if (JudgeFileExIT(item, fileName, ref probeFilePath))
                                {
                                    if (!Directory.Exists(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\"))
                                    {
                                        Directory.CreateDirectory(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\");
                                    }
                                    File.Copy(probeFilePath, oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\OriProbe" + probeReadParam.FileSubFix);
                                    goto FileSeed;
                                }
                                Log.Info("寻找来源档文件:" + item.FullName);
                            }
                            mes += "指定路径下所有根目录找不到来源档文件" + probeFileDir;
                            Log.Info("指定路径下所有根目录找不到来源档文件");
                            return false;
                        }
                    }
                FileSeed:
                    Log.Info("寻找到来源档文件:" + probeFilePath);

                    foreach (SubInspectFileReadParam item in comBineParam.subInspectFileReadParams)
                    {
                        Log.Info("开始寻找子项来源档文件:" + item.FileName);
                        try
                        {
                            if (!File.Exists(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\" + item.FileName + "OriProbe" + item.FileSubFix))
                            {
                                string fileName = waferID + item.FileSubFix;
                                probeFilePath = item.FilePath + "\\" + waferID + item.FileSubFix;

                                if (File.Exists(probeFilePath))
                                {

                                    if (!Directory.Exists(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\"))
                                    {
                                        Directory.CreateDirectory(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\");
                                    }
                                    File.Copy(probeFilePath, oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\" + item.FileName + "OriProbe" + item.FileSubFix);

                                }
                                else
                                {
                                    DirectoryInfo dir_Info = new DirectoryInfo(item.FilePath);
                                    DirectoryInfo[] itemDir_info = dir_Info.GetDirectories();
                                    foreach (var itemDir in itemDir_info)
                                    {
                                        if (JudgeFileExIT(itemDir, fileName, ref probeFilePath))
                                        {
                                            Log.Info("找到子项来源档文件:" + probeFilePath);
                                            if (!Directory.Exists(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\"))
                                            {
                                                Directory.CreateDirectory(oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\");
                                            }
                                            File.Copy(probeFilePath, oriPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\OriProbeFile\\" + item.FileName + "OriProbe.csv");
                                            goto SubFileSeed;
                                        }
                                    }
                                    mes += item.FileName + "寻找来源失败,文件不存在！";
                                    return false;
                                }
                            }
                        SubFileSeed:;
                        }
                        catch (Exception ex)
                        {
                            Log.Error("寻找子项来源档时异常:" + item.FileName + ex.Message);
                        }

                    }

                    return true;
                }
                catch (Exception ex)
                {
                    Log.Error("寻找来源档时异常:" + ex.Message);
                    return false;
                }
                #endregion


            }
            catch (Exception ex)
            {
                Log.Info("寻找来源档文件异常");
                Log.Exception(ex);
                return false;
            }
        }

        public bool JudgeFileExIT(DirectoryInfo dirInfo, string fileName, ref string filePath)
        {
            try
            {
                if (File.Exists(dirInfo.FullName + "\\" + fileName))
                {
                    filePath = dirInfo.FullName + "\\" + fileName;
                    return true;
                }
                else
                {
                    DirectoryInfo[] dirItem_info = dirInfo.GetDirectories();

                    foreach (DirectoryInfo item in dirItem_info)
                    {
                        if (JudgeFileExIT(item, fileName, ref filePath))
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        public OutReportMes ReadfFile(string filePath, ChipInfoCol chipInfoCol, CombineProbeOutData combineProbeOutData,out string mes)
        {
            mes = "";
            foreach (ChipInfo item in chipInfoCol.list_OriChipInfo)
            {
                item.DisposeData();
            }
            chipInfoCol.list_OriChipInfo.Clear();
            combineProbeOutData.ProbeFileOriData = new List<string>();
            if (!File.Exists(filePath + "OriProbe" + probeReadParam.FileSubFix))
            {
                mes += "来源档文件不存在！！";
                return OutReportMes.没有找到测试档文件;
            }


            string[] waferIDOn = filePath.Split('\\');//sunDH
            string[] waferID = waferIDOn[3].Split('-');
            combineProbeOutData.ProbeOutName = filePath.Substring(filePath.LastIndexOf('\\') + 1);// waferID[1]+".txt";//  filePath.Substring(filePath.LastIndexOf('\\') + 1)

            try
            {
                OutReportMes readState = OutReportMes.读取成功;
                switch (probeReadParam.ProbeTypes)
                {
                    case ProbeReadParam.ProbeType.坐标式:
                        readState = ReadLocaFile(filePath, chipInfoCol, combineProbeOutData,out mes);
                        break;
                    case ProbeReadParam.ProbeType.Map式:
                        readState = ReadMapFile(filePath, chipInfoCol, combineProbeOutData, out mes);
                        break;
                    default:
                        break;
                }
                if (readState != OutReportMes.读取成功)
                {
                    return readState;
                }

                foreach (var item in comBineParam.subInspectFileReadParams)
                {
                    if (ReadSubFile(filePath, chipInfoCol, item,out mes) != OutReportMes.读取成功)
                    {
                        return OutReportMes.读取测试档文件异常;
                    }
                }



                return OutReportMes.读取成功;
            }
            catch (Exception ex)
            {
                Log.Error("报表输出::读取来源档数据异常");
                Log.Exception(ex);
                return OutReportMes.读取测试档数据异常;
            }
        }
        public OutReportMes ReadSubFile(string filePath, ChipInfoCol chipInfoCol, SubInspectFileReadParam subInspectFileReadParam,out string mes)
        {
            mes = "";
            List<ChipInfo> chips = new List<ChipInfo>();
            if (!File.Exists(filePath + subInspectFileReadParam.FileName + "OriProbe" + subInspectFileReadParam.FileSubFix))
            {
                return OutReportMes.没有找到测试档文件;
            }
            bool readState = false;
            switch (subInspectFileReadParam.ProbeTypes)
            {
                case ProbeReadParam.ProbeType.坐标式:
                    readState = ReadSubLocaFile(filePath, chipInfoCol, subInspectFileReadParam);
                    break;
                case ProbeReadParam.ProbeType.Map式:
                    readState = ReadSubMapFile(filePath, chipInfoCol, subInspectFileReadParam);
                    break;
                default:
                    break;
            }
            if (readState)
            {
                return OutReportMes.读取成功;
            }
            else
            {
                return OutReportMes.读取测试档文件失败;
            }
        }

        OutReportMes ReadLocaFile(string filePath, ChipInfoCol chipInfoCol, CombineProbeOutData combineProbeOutData,out string mes)
        {
            mes = "";
            try
            {
                using (StreamReader sr = new StreamReader(filePath + "OriProbe" + probeReadParam.FileSubFix))
                {
                    string text;
                    int rowIndex = 0;
                    while (!sr.EndOfStream)
                    {
                        int x;
                        int y;
                        string bin = "0";
                        text = sr.ReadLine();

                        string[] strArray = text.Split(probeReadParam.loca_SpiltSymbol);

                        if (rowIndex == probeReadParam.headtextIndex)
                        {
                            if (probeReadParam.headtextIndexJudge)
                            {
                                if (probeReadParam.headtextValue != text)
                                {
                                    return OutReportMes.读取来源档发现标题行内容有差异;
                                }
                            }
                        }
                        //到了读取点测档的晶粒数据的地方
                        if ((rowIndex >= probeReadParam.loca_DataStartLine) && (text != ""))
                        {
                            if ((strArray.Length != 0) && (strArray.Length >= 3)) //要读取X，Y，Bin的值，所以大于3
                            {
                                x = Convert.ToInt32(strArray[probeReadParam.loca_DataXColIndex]); //行值
                                y = Convert.ToInt32(strArray[probeReadParam.loca_DataYColIndex]); //列值
                                bin = strArray[probeReadParam.loca_DataBinColIndex]; //Bin值
                                //if (probeReadParam.binWithSymbol)
                                //{
                                //    if (!System.Text.RegularExpressions.Regex.IsMatch(bin, @"^[a-zA-Z0-9]+$"))
                                //    {
                                //        return OutReportMes.读取来源档发现数据有错误;
                                //    }
                                //    char[] binData = bin.ToCharArray();
                                //    bin = new string(binData.Skip(2).ToArray());
                                //}
                                //else
                                //{
                                //    if (!System.Text.RegularExpressions.Regex.IsMatch(bin, @"^[0-9]+$"))
                                //    {
                                //        return OutReportMes.读取来源档发现数据有错误;
                                //    }
                                //}

                                if (probeReadParam.binWithSymbol)
                                {
                                    if (!System.Text.RegularExpressions.Regex.IsMatch(bin, @"^(?=.*[a-zA-Z])(?=.*\d)[a-zA-Z0-9]+$"))
                                    {
                                        mes += "来源档Bin列数据存在非法字符:" + bin;
                                        return OutReportMes.读取来源档发现数据有错误;
                                    }

                                    char[] binData = bin.ToCharArray();
                                    bin = new string(binData.Skip(2).ToArray());
                                }
                                else
                                {
                                    if (!System.Text.RegularExpressions.Regex.IsMatch(bin, @"^[0-9]+$"))
                                    {
                                        mes += "来源档Bin列数据存在非法字符:" + bin;
                                        return OutReportMes.读取来源档发现数据有错误;
                                    }
                                }

                                ChipInfo chip = new ChipInfo(x, y);
                                chip.m_Bin = Convert.ToInt32(bin);
                                if (comBineParam.ProbeNGBinSafe.Contains(bin))
                                {
                                    chip.NGRegionColor = comBineParam.probeNGBinColor;
                                }
                                else
                                {
                                    chip.NGRegionColor = Color.DarkOliveGreen.ToArgb();
                                }
                                chipInfoCol.list_OriChipInfo.Add(chip);

                            }
                            combineProbeOutData.combineResultData.来源总数++;
                        }
                        rowIndex++;
                        combineProbeOutData.ProbeFileOriData.Add(text); //将所有的数据放入列表中，方便以后读写                     
                    }
                }
                return OutReportMes.读取成功;
            }
            catch (Exception ex)
            {
                Log.Error("报表输出::读取坐标式来源档数据异常,请排查来源档文件或对应读取设置是否有变::" + filePath + "OriProbe" + probeReadParam.FileSubFix);
                Log.Error("异常信息" + ex.Message);
                return OutReportMes.读取测试档数据异常;
            }
        }
        OutReportMes ReadMapFile(string filePath, ChipInfoCol chipInfoCol, CombineProbeOutData combineProbeOutData,out string mes)
        {
            mes = "";
            try
            {
                using (StreamReader sr = new StreamReader(filePath + "OriProbe" + probeReadParam.FileSubFix))
                {
                    string text;
                    string rowText;
                    int rowIndex = 0;
                    int chipRow = 0;
                    char[] data;
                    string[] str_data;
                    bool readDataFinish = false;
                    while (!sr.EndOfStream)
                    {
                        text = sr.ReadLine();
                        //到了读取点测档的晶粒数据的地方
                        if ((rowIndex >= probeReadParam.map_DataStartLine) && !readDataFinish)
                        {
                            if (text == probeReadParam.map_DataEndSTR)
                            {
                                combineProbeOutData.ProbeFileOriData.Add(text);
                                readDataFinish = true;
                                rowIndex++;
                                continue;
                            }
                            readDataFinish = false;

                            switch (probeReadParam._MapProbeFileDataType)
                            {
                                case ProbeReadParam.MapProbeFileDataType.字节型:
                                    {
                                        data = text.ToCharArray();
                                        for (int i = 0; i < data.Length; i++)
                                        {
                                            if (data[i] != probeReadParam.map_EmptyChipFlag)
                                            {
                                                if (data[i] != probeReadParam.map_MarkChipFlag)
                                                {
                                                    ChipInfo chip = new ChipInfo(chipRow, i);
                                                    chip.m_Bin = Convert.ToInt16(data[i]);
                                                    if (comBineParam.ProbeNGBinSafe.Contains(chip.m_Bin.ToString()))
                                                    {
                                                        chip.NGRegionColor = comBineParam.probeNGBinColor;
                                                    }
                                                    else
                                                    {
                                                        chip.NGRegionColor = Color.DarkOliveGreen.ToArgb();
                                                    }
                                                    chipInfoCol.list_OriChipInfo.Add(chip);
                                                    combineProbeOutData.combineResultData.来源总数++;
                                                }

                                            }
                                        }
                                    }
                                    break;
                                case ProbeReadParam.MapProbeFileDataType.字符型:
                                    {
                                        rowText = text.Replace(probeReadParam.map_RowHeadTextStr, "");
                                        str_data = rowText.Split(probeReadParam.map_SpiltSymbolStr.ToCharArray());
                                        for (int i = 0; i < str_data.Length; i++)
                                        {
                                            if (str_data[i] != probeReadParam.map_EmptyChipFlagStr)
                                            {
                                                if (str_data[i] != probeReadParam.map_MarkChipFlagStr)
                                                {
                                                    ChipInfo chip = new ChipInfo(chipRow, i);
                                                    chip.m_Bin = Convert.ToInt32(str_data[i]);
                                                    if (comBineParam.ProbeNGBinSafe.Contains(chip.m_Bin.ToString()))
                                                    {
                                                        chip.NGRegionColor = comBineParam.probeNGBinColor;
                                                    }
                                                    else
                                                    {
                                                        chip.NGRegionColor = Color.DarkOliveGreen.ToArgb();
                                                    }
                                                    chipInfoCol.list_OriChipInfo.Add(chip);
                                                    combineProbeOutData.combineResultData.来源总数++;
                                                }
                                            }
                                        }
                                    }
                                    break;
                                default:
                                    break;
                            }
                            chipRow++;
                        }
                        rowIndex++;
                        combineProbeOutData.ProbeFileOriData.Add(text); //将所有的数据放入列表中，方便以后读写                     
                    }
                }
                return OutReportMes.读取成功;
            }
            catch (Exception ex)
            {
                Log.Error("报表输出::读取Map来源档数据异常");
                Log.Exception(ex);
                return OutReportMes.读取测试档数据异常;
            }
        }

        bool ReadSubLocaFile(string filePath, ChipInfoCol chipInfoCol, SubInspectFileReadParam subInspectFileReadParam)
        {
            List<ChipInfo> chips = new List<ChipInfo>();
            SubOriFileMes subOriFileMes = new SubOriFileMes();

            try
            {
                using (StreamReader sr = new StreamReader(filePath + subInspectFileReadParam.FileName + "OriProbe" + subInspectFileReadParam.FileSubFix))
                {
                    string text;
                    int rowIndex = 0;
                    while (!sr.EndOfStream)
                    {
                        int x;
                        int y;
                        string bin = "0";
                        text = sr.ReadLine();

                        string[] strArray = text.Split(subInspectFileReadParam.loca_SpiltSymbol);

                        //到了读取点测档的晶粒数据的地方
                        if ((rowIndex >= subInspectFileReadParam.loca_DataStartLine) && (text != ""))
                        {

                            if ((strArray.Length != 0) && (strArray.Length >= 3)) //要读取X，Y，Bin的值，所以大于3
                            {
                                x = Convert.ToInt32(strArray[subInspectFileReadParam.loca_DataXColIndex]); //行值
                                y = Convert.ToInt32(strArray[subInspectFileReadParam.loca_DataYColIndex]); //列值
                                bin = strArray[subInspectFileReadParam.loca_DataBinColIndex]; //Bin值
                                if (bin != subInspectFileReadParam.MarkBin)
                                {
                                    chips.Add(new ChipInfo(new TwoDIndex(x, y), MapType.ProbeMap, Convert.ToInt16(bin)));
                                }
                                else
                                {

                                }

                            }

                        }
                        rowIndex++;
                    }
                    subOriFileMes.OKBin = subInspectFileReadParam.OKBin;
                    subOriFileMes.NGBinWrite = subInspectFileReadParam.NGCryWriteBin;
                    subOriFileMes.NGBinColor = subInspectFileReadParam.NGCryColor.ToArgb();
                    subOriFileMes.OriChips = chips;
                    chipInfoCol.SubOriFileMeses.Add(subOriFileMes);
                    chipInfoCol.list_subProbeChipInfos.Add(chips);
                }

                return true;
            }
            catch (Exception ex)
            {
                Log.Error("报表输出::读取子项坐标式来源档数据异常,请排查来源档文件或对应读取设置是否有变::" + filePath + subInspectFileReadParam.FileName + "OriProbe" + subInspectFileReadParam.FileSubFix);
                Log.Error("异常信息" + ex.Message);
                return false;
            }
        }
        bool ReadSubMapFile(string filePath, ChipInfoCol chipInfoCol, SubInspectFileReadParam subInspectFileReadParam)
        {
            List<ChipInfo> chips = new List<ChipInfo>();
            try
            {
                using (StreamReader sr = new StreamReader(filePath + "OriProbe" + subInspectFileReadParam.FileSubFix))
                {
                    string text;
                    int rowIndex = 0;
                    int chipRow = 0;
                    char[] data;
                    bool readDataFinish = false;
                    while (!sr.EndOfStream)
                    {
                        text = sr.ReadLine();
                        //到了读取点测档的晶粒数据的地方
                        if ((rowIndex >= subInspectFileReadParam.map_DataStartLine) && !readDataFinish)
                        {
                            if (text == subInspectFileReadParam.map_DataEndSTR)
                            {
                                readDataFinish = true;
                                rowIndex++;
                                continue;
                            }
                            readDataFinish = false;
                            data = text.ToCharArray();
                            for (int i = 0; i < data.Length; i++)
                            {
                                if (data[i] != subInspectFileReadParam.map_EmptyChipFlag)
                                {

                                    if (data[i] != subInspectFileReadParam.map_MarkChipFlag)
                                    {
                                        ChipInfo chip = new ChipInfo(chipRow, i);
                                        chip.m_Bin = Convert.ToInt16(data[i]);
                                        chips.Add(chip);
                                    }


                                }
                            }
                            chipRow++;
                        }
                        rowIndex++;
                    }
                    chipInfoCol.list_subProbeChipInfos.Add(chips);
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error("报表输出::读取Map来源档数据异常");
                Log.Exception(ex);
                return false;
            }
        }

        #endregion

        #region 子项合档
        private bool SubChipsCombine(ChipInfoCol stFinshChipInfo, CombineProbeOutData combineProbeOutData)
        {
            List<ChipInfo> subCombineChip = new List<ChipInfo>();
            int offSetRow = 0;
            int offSetCol = 0;
            try
            {
                if (stFinshChipInfo.SubOriFileMeses.Count > 0)
                {
                    Log.Info("开始进行子项合档！！");
                    for (int i = 0; i < stFinshChipInfo.SubOriFileMeses.Count; i++)
                    {
                        subCombineChip = AngleRotate.AngRotate(comBineParam.subInspectFileReadParams[i].mRotateType, stFinshChipInfo.SubOriFileMeses[i].OriChips);
                        ChipInfosCombineData chipInfosCombineData1 = stFinshChipInfo.chipInfosCombineDatas.FirstOrDefault(s => s.Name.Equals("AOI子项合档_" + (i + 1)));
                        if (chipInfosCombineData1 == null)
                        {
                            chipInfosCombineData1 = new ChipInfosCombineData("AOI子项合档_" + (i + 1));
                            stFinshChipInfo.chipInfosCombineDatas.Add(chipInfosCombineData1);
                        }
                        if (chipInfosCombineData1.UseOffset)
                        {
                            offSetRow = chipInfosCombineData1.CombineRow;
                            offSetCol = chipInfosCombineData1.CombineCol;
                            Log.Info("AOI子项合档_" + (i + 1) + "直接合档||R:" + offSetRow + "C:" + offSetCol);
                        }
                        else
                        {
                            Log.Info("AOI子项合档_" + (i + 1) + "合档:进行合档偏移计算");
                            ChipsOffsetCal(comBineParam.subInspectFileReadParams[i].combineMode, stFinshChipInfo.list_InspectedChipInfo, subCombineChip, out offSetRow, out offSetCol);
                            chipInfosCombineData1.CombineRow = offSetRow;
                            chipInfosCombineData1.CombineCol = offSetCol;
                            Log.Info("AOI子项合档_" + (i + 1) + "偏移量:R_" + offSetRow + "||C_" + offSetCol);

                        }
                        List<ChipInfo> itemCombineStatue1 = new List<ChipInfo>();
                        List<ChipInfo> itemCombineOK1 = new List<ChipInfo>();

                        chipInfosCombineData1.RotateType = (int)comBineParam.subInspectFileReadParams[i].mRotateType;

                        chipInfosCombineData1.SetMainChips(ChipInfosCombineData.SetMapType.Main, stFinshChipInfo.list_InspectedChipInfo);
                        chipInfosCombineData1.SetMainChips(ChipInfosCombineData.SetMapType.Sub, stFinshChipInfo.SubOriFileMeses[i].OriChips);
                        if (!CombineMain(stFinshChipInfo.list_InspectedChipInfo, subCombineChip, offSetRow, offSetCol, 1, stFinshChipInfo.SubOriFileMeses[i], combineProbeOutData, out itemCombineStatue1, out itemCombineOK1))
                        {
                            Log.Error("AOI子项合档_" + (i + 1) + "合档:进行合档偏移计算" + "合档失败");
                            return false;
                        }

                        chipInfosCombineData1.SetMainChips(ChipInfosCombineData.SetMapType.State, itemCombineStatue1);
                        chipInfosCombineData1.SetMainChips(ChipInfosCombineData.SetMapType.CombineOK, itemCombineOK1);

                    }
                    Log.Info("子项合档完成！！");
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private bool ChipsOffsetCal(CombineMode combineMode, List<ChipInfo> mainChip, List<ChipInfo> subChip, out int offSetRow, out int offSetCol)
        {
            offSetRow = 0;
            offSetCol = 0;

            try
            {
                switch (combineMode)
                {
                    case CombineMode.空洞点:
                        try
                        {
                            if (!WaferAlignment.AlignmentByMark(mainChip.Cast<ChipInfoBase>().ToList(), subChip.Cast<ChipInfoBase>().ToList(), out offSetRow, out offSetCol, false))
                            {
                                Log.Error("新合档算法失败");
                                return false;
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error("新合档算法异常");
                            Log.Exception(ex);
                            return false;
                        }
                        break;
                    case CombineMode.边缘与空洞:
                        try
                        {
                            if (!WaferAlignment.Execute(mainChip.Cast<ChipInfoBase>().ToList(), subChip.Cast<ChipInfoBase>().ToList(), out offSetRow, out offSetCol))
                            {
                                Log.Error("新合档算法失败，偏移量计算失败");
                                return false;
                            }
                        }
                        catch (Exception ex)
                        {
                            Log.Error("新合档算法异常");
                            Log.Exception(ex);
                            return false;
                        }
                        break;
                    default:
                        break;
                }
                return true;

            }
            catch (Exception ex)
            {
                Log.Error("新合档算法异常");
                Log.Exception(ex);
                return false;
            }
        }



        /// <summary>
        /// 合档逻辑
        /// </summary>
        /// <param name="scr"></param>
        /// <param name="des"></param>
        /// <param name="offRow"></param>
        /// <param name="offCol"></param>
        public bool CombineMain(List<ChipInfo> scr, List<ChipInfo> des, int offRow, int offCol, int scrOKBin, SubOriFileMes subOriFileMes, CombineProbeOutData combineProbeOutData, out List<ChipInfo> combineState, out List<ChipInfo> combineOK)
        {
            combineState = new List<ChipInfo>();
            combineOK = new List<ChipInfo>();
            try
            {
                ChipsFindHelper scrHelper = new ChipsFindHelper(scr.Cast<ChipInfoBase>().ToList());
                ChipsFindHelper desHelper = new ChipsFindHelper(des.Cast<ChipInfoBase>().ToList());
                int desOKBin = Convert.ToInt32(subOriFileMes.OKBin);
                int combineNGBinWrite = Convert.ToInt32(subOriFileMes.NGBinWrite);
                //遍历所有晶粒
                for (int i = 0; i < scr.Count; i++)
                {
                    int row = scr[i].m_waferrow;
                    int col = scr[i].m_wafercol;

                    int endRow = row + offRow;
                    int endCol = col + offCol;


                    ChipInfo scrChip = scrHelper.Find(row, col) as ChipInfo;
                    ChipInfo desChip = desHelper.Find(endRow, endCol) as ChipInfo;
                    if (desChip == null)
                    {
                        if (scrChip.m_Bin == scrOKBin)
                        {
                            scrChip.m_Bin = combineNGBinWrite;
                            scrChip.WaferErrorLoca = "多合档NG";
                            scrChip.NGRegionColor = subOriFileMes.NGBinColor;
                        }

                        scrChip.WaferErrorLocaItem.Add("多合档NG");

                        ChipInfo chipInfo = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol);
                        chipInfo.m_Bin = scrChip.m_Bin;
                        chipInfo.WaferErrorLoca = scrChip.WaferErrorLoca;
                        chipInfo.NGRegionColor = comBineParam.MainHaveSubNone.ToArgb();
                        combineState.Add(chipInfo);
                    }
                    else
                    {
                        if (scrChip.m_Bin == scrOKBin && desChip.m_Bin != desOKBin)
                        {
                            scrChip.m_Bin = combineNGBinWrite;
                            scrChip.WaferErrorLoca = "多合档NG";
                            scrChip.WaferErrorLocaItem.Add("多合档NG");
                            scrChip.NGRegionColor = subOriFileMes.NGBinColor;
                            ChipInfo chipInfo = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol);
                            chipInfo.m_Bin = desChip.m_Bin;
                            chipInfo.NGRegionColor = comBineParam.MainOKSubNG.ToArgb();
                            combineState.Add(chipInfo);

                            ChipInfo chipTemp = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol);
                            chipTemp.m_Bin = desChip.m_Bin;
                            chipTemp.WaferErrorLoca = desChip.WaferErrorLoca;
                            chipTemp.NGRegionColor = subOriFileMes.NGBinColor;
                            combineOK.Add(chipTemp);
                        }
                        else if (scrChip.m_Bin != scrOKBin && desChip.m_Bin == desOKBin)
                        {
                            ChipInfo chipInfo = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol);
                            chipInfo.m_Bin = scrChip.m_Bin;
                            chipInfo.NGRegionColor = comBineParam.MainNGSubOK.ToArgb();
                            combineState.Add(chipInfo);

                            ChipInfo chipTemp = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol);
                            chipTemp.m_Bin = scrChip.m_Bin;
                            chipTemp.WaferErrorLoca = scrChip.WaferErrorLoca;
                            chipTemp.NGRegionColor = scrChip.NGRegionColor;
                            combineOK.Add(chipTemp);
                        }
                        else if (scrChip.m_Bin == scrOKBin && desChip.m_Bin == desOKBin)
                        {
                            ChipInfo chipInfo = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol);
                            chipInfo.m_Bin = scrChip.m_Bin;
                            chipInfo.NGRegionColor = comBineParam.MainOKSubOK.ToArgb();
                            combineState.Add(chipInfo);

                            ChipInfo chipTemp = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol);
                            chipTemp.m_Bin = scrChip.m_Bin;
                            chipTemp.WaferErrorLoca = scrChip.WaferErrorLoca;
                            chipTemp.NGRegionColor = scrChip.NGRegionColor;
                            combineOK.Add(chipTemp);
                        }
                        else if (scrChip.m_Bin != scrOKBin && desChip.m_Bin != desOKBin)
                        {
                            scrChip.WaferErrorLocaItem.Add("多合档NG");

                            ChipInfo chipInfo = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol);
                            chipInfo.m_Bin = scrChip.m_Bin;
                            chipInfo.NGRegionColor = comBineParam.MainNGSubNG.ToArgb();
                            combineState.Add(chipInfo);

                            ChipInfo chipTemp = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol);
                            chipTemp.m_Bin = scrChip.m_Bin;
                            chipTemp.WaferErrorLoca = scrChip.WaferErrorLoca;
                            chipTemp.NGRegionColor = scrChip.NGRegionColor;
                            combineOK.Add(chipTemp);
                        }
                        desChip.IsMark = true;
                    }

                }

                List<ChipInfoBase> tempList = des.Cast<ChipInfoBase>().ToList().FindAll(s => s.IsMark == false);

                foreach (ChipInfoBase item in tempList)
                {
                    ChipInfo chip = new ChipInfo(item.m_waferrow - offRow, item.m_wafercol - offCol);
                    //ChipInfo TEMP = combineState.FirstOrDefault(S => S.m_waferrow == chip.m_waferrow && S.m_wafercol == chip.m_wafercol);
                    //if (TEMP != null)
                    //{

                    //}
                    chip.m_Bin = item.m_Bin;
                    chip.NGRegionColor = comBineParam.MainNoneSubHave.ToArgb();
                    combineState.Add(chip);
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        #endregion


        public override bool OutCombineResult(OutResultFileHelperParam outReportHelperParam, string fileBasePath, ChipInfoCol stFinshChipInfo, ResultDispInfo resultDispInfo, out ProbeOutData ProbeOutData,out string mes, RecipeCombineFileParam recipeCombineFileParam = null, string fileColDir = null, bool fastMode = false)
        {
            mes = "";
            CombineProbeOutData CombineProbeOutData = new CombineProbeOutData(this.Name);
            ProbeOutData = CombineProbeOutData;
            try
            {
                if (recipeCombineFileParam != null && recipeCombineFileParam.EnableRecipeParam)
                {
                    probeReadParam.binWithSymbol = recipeCombineFileParam.BinWithSymbol;
                }


                OutReportMes outReportMes = ReadfFile(fileBasePath + "\\OriProbeFile\\", stFinshChipInfo, CombineProbeOutData,out string mes1);
                if (outReportMes != OutReportMes.读取成功)
                {
                    mes += this.Name + ":读取来源档失败-" + outReportMes + "|" + mes1;
                    return false;
                }
                //进行合档,并统计好数据
                if (!MethPriorityCollect(ref resultDispInfo.publicReportNeedDatas, stFinshChipInfo.list_InspectedChipInfo, CombineProbeOutData))
                {
                    Log.Error(this.Name + ":统计晶粒优先级异常");
                    return false;
                }

                if (!SubChipsCombine(stFinshChipInfo, CombineProbeOutData))
                {
                    mes += "子项来源档合档失败";
                    resultDispInfo.JudgeMes = "子项来源档合档失败";
                    return false;
                }

                ChipInfosCombineData chipInfosCombineData = stFinshChipInfo.chipInfosCombineDatas.FirstOrDefault(s => s.Name.Equals("主检合档"));
                if (chipInfosCombineData == null)
                {
                    chipInfosCombineData = new ChipInfosCombineData("主检合档");
                    stFinshChipInfo.chipInfosCombineDatas.Insert(0, chipInfosCombineData);
                }
                //1,旋转 只旋转AOI自己，不旋转来源档
                RotateType mRotateType = comBineParam.mRotateType;
                stFinshChipInfo.list_InspectedChipInfoRotate = AngleRotate.AngRotate(mRotateType, stFinshChipInfo.list_InspectedChipInfo);
                stFinshChipInfo.list_FinalCombineChipInfo.Clear();
                foreach (ChipInfo item in stFinshChipInfo.list_OriChipInfo)
                {
                    stFinshChipInfo.list_FinalCombineChipInfo.Add(item.Clone());
                }

                TwoDIndex Offset = new TwoDIndex();


                if (chipInfosCombineData.UseOffset)
                {
                    Log.Info("使用指定偏移量:R_" + chipInfosCombineData.CombineRow + "||C_" + chipInfosCombineData.CombineCol);
                    Offset.row = chipInfosCombineData.CombineRow;
                    Offset.col = chipInfosCombineData.CombineCol;
                }
                else
                {
                    #region 合档
                    try
                    {
                        switch (comBineParam.combineMode)
                        {
                            case CombineMode.空洞点:
                                try
                                {
                                    if (!WaferAlignment.AlignmentByMark(stFinshChipInfo.list_OriChipInfo.Cast<ChipInfoBase>().ToList(), stFinshChipInfo.list_InspectedChipInfoRotate.Cast<ChipInfoBase>().ToList(), out Offset.row, out Offset.col, false, comBineParam.MarkEroCircleNum))
                                    {
                                        mes += "合档算法计算偏移失败::主Map数量--" + stFinshChipInfo.list_OriChipInfo.Count + "副Map数量--" + stFinshChipInfo.list_InspectedChipInfoRotate.Count;
                                        Log.Error("合档算法计算偏移失败::主Map数量--" + stFinshChipInfo.list_OriChipInfo.Count + "副Map数量--" + stFinshChipInfo.list_InspectedChipInfoRotate.Count);
                                        return false;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Log.Error("合档算法出现异常::主Map数量--" + stFinshChipInfo.list_OriChipInfo.Count + "副Map数量--" + stFinshChipInfo.list_InspectedChipInfoRotate.Count);
                                    Log.Error(ex.Message);
                                    return false;
                                }
                                break;
                            case CombineMode.边缘与空洞:
                                try
                                {
                                    if (!WaferAlignment.Execute(stFinshChipInfo.list_OriChipInfo.Cast<ChipInfoBase>().ToList(), stFinshChipInfo.list_InspectedChipInfoRotate.Cast<ChipInfoBase>().ToList(), out Offset.row, out Offset.col))
                                    {
                                        mes += "合档算法计算偏移失败::主Map数量--" + stFinshChipInfo.list_OriChipInfo.Count + "副Map数量--" + stFinshChipInfo.list_InspectedChipInfoRotate.Count;
                                        Log.Error("合档算法计算偏移失败::主Map数量--" + stFinshChipInfo.list_OriChipInfo.Count + "副Map数量--" + stFinshChipInfo.list_InspectedChipInfoRotate.Count);
                                        return false;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    mes += "合档算法出现异常::主Map数量--" + stFinshChipInfo.list_OriChipInfo.Count + "副Map数量--" + stFinshChipInfo.list_InspectedChipInfoRotate.Count;
                                    Log.Error("合档算法出现异常::主Map数量--" + stFinshChipInfo.list_OriChipInfo.Count + "副Map数量--" + stFinshChipInfo.list_InspectedChipInfoRotate.Count);
                                    Log.Error(ex.Message);
                                    return false;
                                }
                                break;
                            default:
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error("合档算法出现异常::主Map数量--" + stFinshChipInfo.list_OriChipInfo.Count + "副Map数量--" + stFinshChipInfo.list_InspectedChipInfoRotate.Count);
                        Log.Error(ex.Message);
                        return false;
                    }
                    #endregion
                    Log.Info("偏移量:R_" + Offset.row + "||C_" + Offset.col);
                }
                chipInfosCombineData.CombineRow = Offset.row;
                chipInfosCombineData.CombineCol = Offset.col;
                chipInfosCombineData.RotateType = (int)comBineParam.mRotateType;


                //4,合档
                StartCombine((int)Offset.row, (int)Offset.col, stFinshChipInfo, CombineProbeOutData, fastMode);
                if (!fastMode)
                {
                    chipInfosCombineData.SetMainChips(ChipInfosCombineData.SetMapType.Main, stFinshChipInfo.list_OriChipInfo);
                    chipInfosCombineData.SetMainChips(ChipInfosCombineData.SetMapType.Sub, stFinshChipInfo.list_InspectedChipInfo);
                    chipInfosCombineData.SetMainChips(ChipInfosCombineData.SetMapType.State, stFinshChipInfo.list_CombineStateChipInfo);
                    chipInfosCombineData.SetMainChips(ChipInfosCombineData.SetMapType.CombineOK, stFinshChipInfo.list_CombineOKChipInfo);
                }

                if (comBineParam.MapErosion > 0)
                {
                    PublicFuctionMeth.ChipInfoModify.ErosionMap(stFinshChipInfo.list_CombineOKChipInfo, comBineParam.MapErosion, comBineParam.MapErosionColor);
                }

                #region 离散消除
                if (comBineParam.UseCombineFilter)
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
                        WaferDisp.WaferAlignment.RemoveDispersedPoint2(chipInfoBases, comBineParam.FilterAreaSize, 1, comBineParam.CountourRemove);
                        foreach (ChipInfoBase item in chipInfoBases)
                        {
                            if (item is ChipInfo)
                            {
                                ChipInfo chipInfo = item as ChipInfo;
                                if (chipInfo.m_Bin == 1)
                                {
                                    if (chipInfo.WaferErrorLoca != "")
                                    {
                                        chipInfo.NGRegionColor = comBineParam.FilterCryColor.ToArgb();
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

                //生成公共数据
                UpdatePublicData(resultDispInfo.publicReportNeedDatas, CombineProbeOutData);

                //生成合档文件数据
                GenProbeOutData(ref resultDispInfo.publicReportNeedDatas, stFinshChipInfo, CombineProbeOutData);

                UpdateReportData(outReportHelperParam, resultDispInfo, stFinshChipInfo, ProbeOutData);
                resultDispInfo.YeildState = YeildJudge(outReportHelperParam, ProbeOutData, out resultDispInfo.JudgeMes);
                string statisticMes = "";
                StatisticReport(outReportHelperParam, ProbeOutData, out statisticMes);
                OutResultFile(CombineProbeOutData, stFinshChipInfo, fileBasePath, fileColDir);
                return true;
            }
            catch (Exception ex)
            {
                mes += ":合档输出数据过程出现异常";
                Log.Error(this.Name + ":合档输出数据过程出现异常" + ex.Message);
                return false;
            }
        }

        public override bool OutSimpleCombineResult(OutResultFileHelperParam outReportHelperParam, string fileBaseDir, ChipInfoCol stFinshChipInfo, ResultDispInfo resultDispInfo, out ProbeOutData ProbeOutData, string fileColDir = null)
        {
            CombineProbeOutData CombineProbeOutData = new CombineProbeOutData(this.Name);
            ProbeOutData = CombineProbeOutData;
            try
            {
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(this.Name + ":合档输出数据过程出现异常" + ex.Message);
                return false;
            }

        }

        public ObjPathSettingData GetPathSetting()
        {
            ObjPathSettingData objPathSettingData = new ObjPathSettingData();

            objPathSettingData.Name = "来源档配置";

            objPathSettingData.PathDescribles.Add(new ObjPathSettingData.PathDescrible() { Text = "来源档路径", Path = combineProbeBaseParam.FilefromPath });

            return objPathSettingData;

        }
    }

    public class CombineResultData : ResultData
    {

    }

    public class CombineProbeBaseParam : ProbeFileParam
    {
        /// <summary>
        /// 来源档路径设置
        /// </summary>
        public string FilefromPath = "C:\\";
    }

    public class ProbeComBineParam
    {

        /// <summary>
        /// 空洞异常颜色
        /// </summary>
        public int EmptyColor = Color.DarkRed.ToArgb();
        /// <summary>
        /// 保护bin颜色
        /// </summary>
        public int probeNGBinColor = Color.DarkCyan.ToArgb();
        /// <summary>
        /// 来源NullAOI定位颜色
        /// </summary>
        public int probeNullAOIMatchColor = Color.DarkRed.ToArgb();


        /// <summary>
        /// 点测特殊bin设置
        /// </summary>
        private List<ProbeSpecialBinReset> mProbeSpecialBinResets = new List<ProbeSpecialBinReset>();
      
        /// <summary>
        /// AOI特殊Bin设置
        /// </summary>
        private List<ProbeSpecialBinChange> mProbeSpecialBinChanges = new List<ProbeSpecialBinChange>();




        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(System.Drawing.Design.UITypeEditor))]
        [CategoryAttribute("1.来源档配置"), DisplayName("来源NG保护Bin"), Description("保护的Bin不允许改动")]
        public List<string> ProbeNGBinSafe { get; set; } = new List<string>();


        [CategoryAttribute("2.合档配置"), DisplayName("旋转角度")]
        public RotateType mRotateType { set; get; } = RotateType.None;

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

        [CategoryAttribute("2.合档配置"), DisplayName("合档模式")]
        public CombineMode combineMode { set; get; } = CombineMode.空洞点;
        [CategoryAttribute("2.合档配置"), DisplayName("空洞合档内缩数目")]
        public int MarkEroCircleNum { set; get; } =2;


        [CategoryAttribute("3.Bin值设定"), DisplayName("1.来源OKAOING Bin值")]
        public string AOINGBin { get; set; } = "150";
        [CategoryAttribute("3.Bin值设定"), DisplayName("1-1.开启来源OKAOING时,Bin为实际算法Bin"), Description("开启时,将来源档OKAOING晶粒Bin设置为实际算法Bin值，否则按来源OKAOING设置Bin输出")]
        public bool AOINGBinFollowInspectBin { get; set; } = false;

        [CategoryAttribute("3.Bin值设定"), DisplayName("2-1.开启空洞晶粒修改Bin值"), Description("开启时,空洞晶粒时修改Bin值为空洞Bin,否则不修改Bin值")]
        public bool EmptyBinReset { get; set; } = true;
        [CategoryAttribute("3.Bin值设定"), DisplayName("2-2.开启仅修改来源OK晶粒为空洞Bin"), Description("开启,空洞仅当该晶粒为来源OK时才晶粒修改为空洞Bin,否则出现空洞就输出空洞Bin")]
        public bool ModifyProbeOKWhenEmpty { get; set; } = true;
        [CategoryAttribute("3.Bin值设定"), DisplayName("2-3.空洞 Bin值")]
        public string EmptyBin { get; set; } = "157";

        [CategoryAttribute("3.Bin值设定"), DisplayName("3-1-1.启用来源NGAOING_Bin值修改")]
        public bool ProbeNGAOINGBinReset { get; set; } = false;

        [CategoryAttribute("3.Bin值设定"), DisplayName("3-1-2.来源NGAOINGBin值")]
        public string ProbeNGAOINGBin { get; set; } = "153";
        [CategoryAttribute("3.Bin值设定"), DisplayName("3-1-3.启用仅AOI特殊瑕疵Bin修改")]
        public bool ProbeNGAOINGBinResetWhenAOISpecial { get; set; } = false;


        [CategoryAttribute("3.Bin值设定"), DisplayName("3-2-1.来源空AOI定位Bin")]
        public string ProbeNullAOIMatchBin { get; set; } = "156";
        [CategoryAttribute("3.Bin值设定"), DisplayName("3-2-2.来源空AOI定位数据补充")]
        public bool ProbeNullAOIMatchBinAdd { get; set; } = false;


        [CategoryAttribute("3.Bin值设定"), DisplayName("3-3.点测特殊Bin重置")]
        public List<ProbeSpecialBinReset> ProbeSpecialBinResets
        {
            get { return mProbeSpecialBinResets; }
            set { mProbeSpecialBinResets = value; }
        }


        public List<AOISpecialDefectBinSet> AOISpecialDefectBinSets = new List<AOISpecialDefectBinSet>();


        [CategoryAttribute("3.Bin值设定"), DisplayName("3-5.来源Bin设置")]
        public List<ProbeSpecialBinChange> ProbeSpecialBinChanges
        {
            get { return mProbeSpecialBinChanges; }
            set { mProbeSpecialBinChanges = value; }
        }
        [CategoryAttribute("3.Bin值设定"), DisplayName("3-6.开启来源NG统一为AOING Bin值"), Description("开启时,将来源档晶粒NG最终修改成AOINGBin值，无视其他来源NG的晶粒Bin设置")]
        public bool ProbeNGBinResetAOING { get; set; } = false;





        [XmlIgnore]
        [CategoryAttribute("4.主合档颜色档配置"), DisplayName("空洞Color")]
        public Color AOIEmptyColor
        {
            get { return Color.FromArgb(EmptyColor); }
            set { EmptyColor = value.ToArgb(); }
        }
        [XmlIgnore]
        [CategoryAttribute("4.主合档颜色档配置"), DisplayName("保护Bin颜色")]
        public Color ProbeNGBinColor
        {
            get { return Color.FromArgb(probeNGBinColor); }
            set { probeNGBinColor = value.ToArgb(); }
        }
        [XmlIgnore]
        [CategoryAttribute("4.主合档颜色档配置"), DisplayName("来源空AOI定位Color")]
        public Color ProbeNullAOIMatchColor
        {
            get { return Color.FromArgb(probeNullAOIMatchColor); }
            set { probeNullAOIMatchColor = value.ToArgb(); }
        }



        #region 离散数据
        [CategoryAttribute("6.离散设置"), DisplayName("启用离散消除")]
        public bool UseCombineFilter { get; set; } = false;
        [CategoryAttribute("6.离散设置"), DisplayName("离散点最小面积")]
        public int FilterAreaSize { get; set; } = 9;
        [CategoryAttribute("6.离散设置"), DisplayName("边缘剔除")]
        public int CountourRemove { get; set; } = 2;

        public int FilterCryColorArgb = Color.DarkOliveGreen.ToArgb();
        [XmlIgnore]
        [CategoryAttribute("6.离散设置"), DisplayName("离散晶粒颜色")]
        public Color FilterCryColor
        {
            get { return Color.FromArgb(FilterCryColorArgb); }
            set { FilterCryColorArgb = value.ToArgb(); }
        }
        #endregion

        #region 子项合档参数
        public int m_MainHaveSubNone = Color.Yellow.ToArgb();
        [XmlIgnore]
        [CategoryAttribute("7.子项合档参数设置"), DisplayName("主有副无")]
        public Color MainHaveSubNone
        {
            get { return Color.FromArgb(m_MainHaveSubNone); }
            set { m_MainHaveSubNone = value.ToArgb(); }
        }
        public int m_MainNoneSubHave = Color.Blue.ToArgb();
        [XmlIgnore]
        [CategoryAttribute("7.子项合档参数设置"), DisplayName("主无副有")]
        public Color MainNoneSubHave
        {
            get { return Color.FromArgb(m_MainNoneSubHave); }
            set { m_MainNoneSubHave = value.ToArgb(); }
        }
        public int m_MainOKSubNG = Color.Pink.ToArgb();
        [XmlIgnore]
        [CategoryAttribute("7.子项合档参数设置"), DisplayName("主OK副NG")]
        public Color MainOKSubNG
        {
            get { return Color.FromArgb(m_MainOKSubNG); }
            set { m_MainOKSubNG = value.ToArgb(); }
        }
        public int m_MainNGSubOK = Color.OrangeRed.ToArgb();
        [XmlIgnore]
        [CategoryAttribute("7.子项合档参数设置"), DisplayName("主NG副OK")]
        public Color MainNGSubOK
        {
            get { return Color.FromArgb(m_MainNGSubOK); }
            set { m_MainNGSubOK = value.ToArgb(); }
        }
        public int m_MainOKSubOK = Color.Green.ToArgb();
        [XmlIgnore]
        [CategoryAttribute("7.子项合档参数设置"), DisplayName("主OK副OK")]
        public Color MainOKSubOK
        {
            get { return Color.FromArgb(m_MainOKSubOK); }
            set { m_MainOKSubOK = value.ToArgb(); }
        }
        public int m_MainNGSubNG = Color.Red.ToArgb();
        [XmlIgnore]
        [CategoryAttribute("7.子项合档参数设置"), DisplayName("主NG副NG")]
        public Color MainNGSubNG
        {
            get { return Color.FromArgb(m_MainNGSubNG); }
            set { m_MainNGSubNG = value.ToArgb(); }
        }

        [CategoryAttribute("7.子项合档参数设置"), DisplayName("子项合档参数")]
        public List<SubInspectFileReadParam> subInspectFileReadParams { set; get; } = new List<SubInspectFileReadParam>();
        #endregion
    }

    [TypeConverter(typeof(ProbeReadParamTypeConverter))]
    public class ProbeReadParam:INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public void PropertyChange([CallerMemberName]string name="")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public enum ProbeType
        {
            坐标式,
            Map式,
        }
        public enum ProbeFileFormat
        {
            FormatCCC,
            FormatJC,
        }
        public enum MapProbeFileDataType
        {
            字节型,
            字符型 
        }

    
        public ProbeType probeType = ProbeType.坐标式;
        [Category("1.来源文件样式配置")]
        [DisplayName("来源文件样式")]
        [XmlIgnore]
        public ProbeType ProbeTypes
        {
            get { return probeType; }
            set { probeType = value; PropertyChange(); }
        }



        [Category("1.来源文件样式配置")]
        [DisplayName("来源文件后缀格式")]
        public string FileSubFix { get; set; } = ".csv";

        [Category("2.读取文件配置")]
        [DisplayName("路径附加料号")]
        public bool FindFileWidthDeviceName { get; set; }

        [Category("2.读取文件配置")]
        [DisplayName("路径附加配方名")]
        public bool FindFileWidthRecipeName { get; set; }

        [Category("2.读取文件配置")]
        [DisplayName("固定来源档名称")]
        public bool EnableConstFileName { get; set; }

        [Category("2.读取文件配置")]
        [DisplayName("来源档名称")]
        public string ConstFileName { get; set; }

        #region 坐标式配置
        [Category("3.1坐标式_来源档配置")]
        [DisplayName("首数据行索引")]
        [Description("第一行数据的索引")]
        public int loca_DataStartLine { get; set; } = 10;
        [Category("3.1坐标式_来源档配置")]
        [DisplayName("X列索引")]
        [Description("X坐标的列索引")]
        public int loca_DataXColIndex { get; set; } = 0;
        [Category("3.1坐标式_来源档配置")]
        [DisplayName("Y列索引")]
        [Description("Y坐标索引")]
        public int loca_DataYColIndex { get; set; } = 1;
        [Category("3.1坐标式_来源档配置")]
        [DisplayName("Bin列索引")]
        [Description("Bin值索引")]
        public int loca_DataBinColIndex { get; set; } = 2;
        [Category("3.1坐标式_来源档配置")]
        [DisplayName("bin值附带前缀")]
        public bool binWithSymbol { get; set; } = false;

        [Category("3.1坐标式_来源档配置")]
        [DisplayName("数据分割符")]
        [Description("单行数据分割符")]
        public char loca_SpiltSymbol { get; set; } = ',';


        [Category("3.1坐标式_来源档配置")]
        [DisplayName("标题行索引卡控")]
        public bool headtextIndexJudge { get; set; } = false;

        [Category("3.1坐标式_来源档配置")]
        [DisplayName("标题行内容")]
        public string headtextValue { get; set; } = "";


        [Category("3.1坐标式_来源档配置")]
        [DisplayName("标题行索引位置")]
        public int headtextIndex { get; set; } = 1;

        [Category("3.2坐标式_来源档输出配置")]
        [DisplayName("1-3:输出瑕疵名配置")]
        public List<DefectNameOut> DefectNameOuts { get; set; } = new List<DefectNameOut>();
        [Category("3.2坐标式_来源档输出配置")]
        [DisplayName("1-1:启用瑕疵名输出")]
        public bool UseDefectNameOut { get; set; } = false;
        [Category("3.2坐标式_来源档输出配置")]
        [DisplayName("1-2:瑕疵名输出列位置")]
        public int DefectOutNameIndex { get; set; } = -1;

        [Category("3.2坐标式_来源档输出配置")]
        [DisplayName("2-1:是否新增Bin值列"), Description("启用后将不会")]
        public bool UseDefectBinOut { get; set; } = false;
        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(System.Drawing.Design.UITypeEditor))]
        [Category("3.2坐标式_来源档输出配置")]
        [DisplayName("2-2:新增标题名")]
        public List<string> addNewbin { get; set; } = new List<string>();

        #endregion

        #region Map式配置

        public MapProbeFileDataType mapProbeFileDataType;
        [Category("4.1Map式_来源档配置")]
        [DisplayName("晶粒数据类型")]
        [XmlIgnore]
        public MapProbeFileDataType _MapProbeFileDataType
        {
            get { return mapProbeFileDataType; }
            set { mapProbeFileDataType = value; PropertyChange(); }
        }

        [Category("4.1Map式_来源档配置")]
        [DisplayName("1.首数据行索引")]
        [Description("第一行数据的索引")]
        public int map_DataStartLine { get; set; } = 10;

        [Category("4.1Map式_来源档配置")]
        [DisplayName("标题数据结束行")]
        [Description("标题数据的最后一行索引")]
        public int map_HeadDataStartLine { get; set; } = 5;

        [Category("4.1Map式_来源档配置")]
        [DisplayName("数据结束行内容")]
        public string map_DataEndSTR { get; set; } = "";


        [Category("4.1Map式_来源档字节数据配置")]
        [DisplayName("空晶粒标识")]
        public char map_EmptyChipFlag { get; set; } = '.';

        [Category("4.1Map式_来源档字节数据配置")]
        [DisplayName("Mark晶粒标识")]
        public char map_MarkChipFlag { get; set; } = 'M';
        [Category("4.1Map式_来源档字节数据配置")]
        [DisplayName("数据分割符")]
        [Description("单行数据分割符")]
        public char map_SpiltSymbol { get; set; } = ',';


        [Category("4.1Map式_来源档字符数据配置")]
        [DisplayName("空晶粒标识")]
        public string map_EmptyChipFlagStr { get; set; } = "___";

        [Category("4.1Map式_来源档字符数据配置")]
        [DisplayName("Mark晶粒标识")]
        public string map_MarkChipFlagStr { get; set; } = "Mark";
        [Category("4.1Map式_来源档字符数据配置")]
        [DisplayName("数据分割符")]
        [XmlText]
        [Description("单行数据分割符")]
        public string map_SpiltSymbolStr { get; set; } = " ";
        [Category("4.1Map式_来源档字符数据配置")]
        [DisplayName("晶粒数据行标题")]
        public string map_RowHeadTextStr { get; set; } = " ";






        [Category("4.3Map式_来源档输出配置")]
        [DisplayName("开启检测摘要信息输出")]
        public bool UseSummaryOut { get; set; } = false;
        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(System.Drawing.Design.UITypeEditor))]
        [Category("4.3Map式_来源档输出配置")]
        [DisplayName("OK值统计范围")]
        public List<string> OKBinCol { get; set; } = new List<string>();
        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(System.Drawing.Design.UITypeEditor))]
        [Category("4.3Map式_来源档输出配置")]
        [DisplayName("所有Bin值统计范围")]
        public List<string> AllBinCol { get; set; } = new List<string>();


        [Category("4.3Map式_来源档输出配置")]
        [DisplayName("文件格式")]
        public MapFixDataType FileFormat { get; set; } = MapFixDataType.FormatCCC;
        [Category("4.3Map式_来源档输出配置")]
        [DisplayName("合档后Map在旋转角度")]
        public RotateType mRotateType { set; get; } = RotateType.None;
        #endregion

        #region 附加配置
        [Category("来源档标题数据配置")]
        [DisplayName("开启标题数据修改")]
        public bool UseHeadDataModify { get; set; } = false;
        [Category("来源档标题数据配置")]
        [DisplayName("开始时间修改索引")]
        public int IndexStartTime { get; set; } = -1;
        [Category("来源档标题数据配置")]
        [DisplayName("结束时间修改索引")]
        public int IndexEndTime { get; set; } = -1;
        [Category("来源档标题数据配置")]
        [DisplayName("机台号修改索引")]
        public int IndexMachineID { get; set; } = -1;
        [Category("来源档标题数据配置")]
        [DisplayName("配方名修改索引")]
        public int IndexRecipe { get; set; } = -1;
        [Category("来源档标题数据配置")]
        [DisplayName("检测总数修改索引")]
        public int IndexAllNum { get; set; } = -1;
        [Category("来源档标题数据配置")]
        [DisplayName("检测OK数修改索引")]
        public int IndexOKNum { get; set; } = -1;
        [Category("来源档标题数据配置")]
        [DisplayName("检测NG数修改索引")]
        public int IndexNGNum { get; set; } = -1;
        [Category("来源档标题数据配置")]
        [DisplayName("检测良率修改索引")]
        public int IndexRate { get; set; } = -1;
        [Category("来源档标题数据配置")]
        [DisplayName("XNum修改索引")]
        public int IndexXNum { get; set; } = -1;

        [Category("来源档标题数据配置")]
        [DisplayName("CassetteID")]

        public int LotNo { get; set; } = -1;
        [Category("来源档标题数据配置")]
        [DisplayName("WraferID")]
        public int WaferNo { get; set; } = -1;
        #endregion


    }


    public class ProbeReadParamTypeConverter:TypeConverter
    {
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
        {
            ProbeReadParam probeReadParam = value as ProbeReadParam;
            if (probeReadParam==null)
            {
                return base.GetProperties(context, value, attributes);
            }

            var properity = TypeDescriptor.GetProperties(value, attributes);
            var filterProperty = new List<PropertyDescriptor>();
           
            switch (probeReadParam.ProbeTypes)
            {
                case ProbeReadParam.ProbeType.坐标式:
                    {
                        foreach (PropertyDescriptor item in properity)
                        {
                            if (!item.Category.Contains("Map式"))
                            {
                                filterProperty.Add(item);
                            } 
                        }
                    }
                    break;
                case ProbeReadParam.ProbeType.Map式:
                    {
                        foreach (PropertyDescriptor item in properity)
                        {
                            if (!item.Category.Contains("坐标式"))
                            {
                                switch (probeReadParam._MapProbeFileDataType)
                                {
                                    case ProbeReadParam.MapProbeFileDataType.字节型:
                                        {
                                            if (!item.Category.Contains("来源档字符数据配置"))
                                            {
                                                filterProperty.Add(item);
                                            }
                                        }
                                        break;
                                    case ProbeReadParam.MapProbeFileDataType.字符型:
                                        {
                                            if (!item.Category.Contains("来源档字节数据配置"))
                                            {
                                                filterProperty.Add(item);
                                            }
                                        }
                                        break;
                                    default:
                                        break;
                                }
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            return new PropertyDescriptorCollection(filterProperty.ToArray());
        }
        public override bool GetPropertiesSupported(ITypeDescriptorContext context)
        {
            return true;
        }
    }

    public class ProbeSpecialBinReset
    {
        private int mResetBin = -100;
        private string mResultDefect = "";
        public bool mNeedToJudge = false;

        [CategoryAttribute("合档"), DisplayName("特殊电性Bin")]
        public string SpecialBin { get; set; } = "100";

        [CategoryAttribute("合档"), DisplayName("重置Bin")]
        public string ResetBin { get; set; } = "100";

        [CategoryAttribute("合档"), DisplayName("是否需要判断瑕疵类型")]
        public bool needToJudge
        {
            get { return mNeedToJudge; }
            set { mNeedToJudge = value; }
        }

        [CategoryAttribute("合档"), DisplayName("指定的特殊缺陷项")]
        public string ResultDefect
        {
            get { return mResultDefect; }
            set { mResultDefect = value; }
        }

    }
    public class AOISpecialDefectBinSet
    {
        [CategoryAttribute("合档"), DisplayName("启用")]
        public bool Enable { get; set; } = false;

        [CategoryAttribute("合档"), DisplayName("方法辨识名")]
        public string DescriptionName { get; set; } = "99";

        [CategoryAttribute("合档"), DisplayName("方法Bin"), ReadOnly(true)]
        public string AOISpecialDefect { get; set; } = "99";

        [CategoryAttribute("合档"), DisplayName("输出Bin值设定")]
        public string SpecialDefectBin { get; set; } = "100";

    }
    public class DefectNameOut
    {
        public DefectNameOut() { }
        public DefectNameOut(string defectName)
        {
            DefectName = defectName;
        }
        [DisplayName("程序瑕疵名")]
        public string DefectName { get; set; } = "";
        [DisplayName("输出瑕疵名")]
        public string OutDefectName { get; set; } = "";

        public override string ToString()
        {
            return DefectName;
        }

    }

    public class SubInspectFileReadParam
    {

        [Category("1.基础配置")]
        [DisplayName("文件名称")]
        [Description("该来源文件的标识名")]
        public string FileName { get; set; } = "File1";
        [Category("1.基础配置")]
        [DisplayName("文件路径")]
        [Description("该来源文件的获取路径")]
        public string FilePath { get; set; } = "D:\\";
        [Category("1.基础配置")]
        [DisplayName("文件后缀")]
        public string FileSubFix { get; set; } = ".csv";
        [Category("1.基础配置")]
        [DisplayName("来源文件样式")]
        public ProbeReadParam.ProbeType ProbeTypes { get; set; } = ProbeReadParam.ProbeType.坐标式;
        [Category("1.1参数配置")]
        [DisplayName("旋转角度")]
        public RotateType mRotateType { set; get; } = RotateType.None;
        [Category("1.1参数配置"), DisplayName("合档模式")]
        public CombineMode combineMode { set; get; } = CombineMode.边缘与空洞;

        [Category("1.1参数配置")]
        [DisplayName("标志点Bin")]
        [Description("晶粒的标记点bin值，为空时不判断")]
        public string MarkBin { get; set; } = "128";

        [Category("1.1参数配置")]
        [DisplayName("来源OKBin标识")]
        [Description("晶粒的OKBin值，其余值为NGBin")]
        public string OKBin { get; set; } = "1";

        [Category("1.1参数配置")]
        [DisplayName("合档NGBin")]
        [Description("合档时NG晶粒写入Bin值")]
        public string NGCryWriteBin { get; set; } = "153";

        public int mNGCryColor = Color.OrangeRed.ToArgb();
        [Category("1.1参数配置")]
        [DisplayName("合档NGBin颜色")]
        [Description("合档时NG晶粒显示的颜色")]
        [XmlIgnore]
        public Color NGCryColor
        {
            get { return Color.FromArgb(mNGCryColor); }
            set { mNGCryColor = value.ToArgb(); }
        }


        [Category("2.1坐标式来源文件读取配置")]
        [DisplayName("首数据行索引")]
        [Description("第一行数据的索引")]
        public int loca_DataStartLine { get; set; } = 10;
        [Category("2.1坐标式来源文件读取配置")]
        [DisplayName("数据分割符")]
        [Description("单行数据分割符")]
        public char loca_SpiltSymbol { get; set; } = ',';


        [Category("2.1坐标式来源文件读取配置")]
        [DisplayName("Bin列索引")]
        [Description("Bin值索引")]
        public int loca_DataBinColIndex { get; set; } = 2;
        [Category("2.1坐标式来源文件读取配置")]
        [DisplayName("bin值附带前缀")]
        [Description("Bin值索引")]
        public bool binWithSymbol { get; set; } = false;


        [Category("2.1坐标式来源文件读取配置")]
        [DisplayName("晶粒NG类型索引")]
        [Description("检测NG信息的索引，-1为不读取")]
        public int loca_ErrorLoca { get; set; } = -1;
        [Category("2.1坐标式来源文件读取配置")]
        [DisplayName("3.晶粒NG颜色索引")]
        [Description("检测NG颜色的索引，-1为不读取")]
        public int loca_ErrorColor { get; set; } = -1;

        [Category("2.1坐标式来源文件读取配置")]
        [DisplayName("X列索引")]
        [Description("X坐标的列索引")]
        public int loca_DataXColIndex { get; set; } = 0;
        [Category("2.1坐标式来源文件读取配置")]
        [DisplayName("Y列索引")]
        [Description("Y坐标索引")]
        public int loca_DataYColIndex { get; set; } = 1;





        [Category("3.1Map式来源档配置")]
        [DisplayName("首数据行索引")]
        [Description("第一行数据的索引")]
        public int map_DataStartLine { get; set; } = 10;

        [Category("3.1Map式来源档配置")]
        [DisplayName("空晶粒标识")]
        public char map_EmptyChipFlag { get; set; } = '.';

        [Category("3.1Map式来源档配置")]
        [DisplayName("Mark晶粒标识")]
        public char map_MarkChipFlag { get; set; } = 'M';
        [Category("3.1Map式来源档配置")]
        [DisplayName("数据分割符")]
        [Description("单行数据分割符")]
        public char map_SpiltSymbol { get; set; } = ',';
        [Category("3.1Map式来源档配置")]
        [DisplayName("数据结束行内容")]
        public string map_DataEndSTR { get; set; } = "";

    }

    public class SubOriFileMes
    {
        public string OKBin { get; set; } = "1";
        public string NGBinWrite { get; set; } = "153";

        public List<ChipInfo> OriChips { get; set; } = new List<ChipInfo>();

        public int NGBinColor = Color.OrangeRed.ToArgb();
    }

}
