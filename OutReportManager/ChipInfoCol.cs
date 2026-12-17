using DataStructure;
using DataStructureBase;
using HalconDotNet;
using OutReportManager.ProbeFile;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using WaferDisp;

namespace OutReportManager
{
    public class ChipInfoCol
    {
        #region 正检相关晶粒数据
        /// <summary>
        /// 正检晶粒列表
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_FontChipInfo = new List<ChipInfo>();
        /// <summary>
        /// 正检晶粒外扩列表
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_FontChipExpandInfo = new List<ChipInfo>();
        #endregion

        #region 检测合档相关晶粒数据

        /// <summary>
        /// AOI检测后晶粒列表
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_InspectedChipInfo = new List<ChipInfo>();


        /// <summary>
        ///  AOI检测后旋转晶粒列表
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_InspectedChipInfoRotate = new List<ChipInfo>();
        #endregion


        /// <summary>
        /// 纯正面检测晶粒
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_OriFontChipInfo = new List<ChipInfo>();
        /// <summary>
        /// 纯背面检测晶粒
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_OriBackChipInfo = new List<ChipInfo>();



        #region 多合档状态视图检视
        /// <summary>
        /// 保存两个Map的合档视图
        /// </summary>
        public List<ChipInfosCombineData> chipInfosCombineDatas = new List<ChipInfosCombineData>();
     
        #endregion

        #region 点测文件相关晶粒数据
        /// <summary>
        /// 多来源文件列表
        /// </summary>
        [XmlIgnore]
        public List<List<ChipInfo>> list_subProbeChipInfos = new List<List<ChipInfo>>();

        /// <summary>
        /// 多来源档文件相关信息列表
        /// </summary>
        [XmlIgnore]
        public List<SubOriFileMes> SubOriFileMeses = new List<SubOriFileMes>();

        /// <summary>
        /// 来源档读取原始数据列表
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_OriChipInfo = new List<ChipInfo>();


        /// <summary>
        /// 最终输出坐标档晶粒
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_FinalCombineChipInfo = new List<ChipInfo>();
     
        #endregion

    
        #region 统计数据用相关晶粒列表
        /// <summary>
        /// 点测OKAOING的晶粒列表
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_OriOKAOINGChipInfo = new List<ChipInfo>();

        /// <summary>
        /// 合档OK后以原始档为基础保存的晶粒
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_CombineOKChipInfo = new List<ChipInfo>();

        /// <summary>
        /// 合档后以原始档为基础保存AOING的晶粒
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_AOINGInOriChipInfo = new List<ChipInfo>();

        /// <summary>
        /// 合档OK后以原始档为基础保存的并进行离散消除晶粒
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_CombineOKFilerChipInfp = new List<ChipInfo>();
        /// <summary>
        /// 合档OK后以原始档为基础保存的并进行离散消除晶粒
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_CombineStateChipInfo = new List<ChipInfo>();
        #endregion

        /// <summary>
        /// 点测文件原始数据
        /// </summary>
        [XmlIgnore]
        public List<string> list_ProbeFileOriData = new List<string>();
        /// <summary>
        /// 点测文件输出数据
        /// </summary>
        [XmlIgnore]
        public List<string> list_ProbeFileOutData = new List<string>() ;

    }
    public class ChipInfosCombineData
    {
        public enum SetMapType
        {
            Main,
            Sub,
            State,
            CombineOK
        }
        public ChipInfosCombineData()
        {

        }
        public ChipInfosCombineData(string name)
        {
            Name = name;
        }

        /// <summary>
        /// 是否允许进行手动合档开关
        /// </summary>
        [XmlIgnore]
        public bool AllowToManualCombine { get; set; } = false;


        public string Name { get; set; } = "";
        /// <summary>
        /// 合档是否成功
        /// </summary>
        public bool CombineSuccessed { get; set; } = false;

        public bool SkipCombineCheck { get; set; } = false;
        /// <summary>
        /// 是否使用指定偏移量合档
        /// </summary>
        public bool UseOffset { get; set; } = false;
        /// <summary>
        /// 合档偏移行
        /// </summary>
        public int CombineRow { get; set; } = -99;
        /// <summary>
        /// 合档偏移列
        /// </summary>
        public int CombineCol { get; set; } = -99;

        public int CombineFileType { get; set; } = 0;
        public int RotateType { get; set; } = 11;

        /// <summary>
        /// 主MAP
        /// </summary>
        public List<RegionPoint> MarkArea = new List<RegionPoint>();


        public List<RegionPoint> MarkJudgeArea = new List<RegionPoint>();

       
        public CombineCheckParam CombineCheckParam;
        /// <summary>
        /// 主MAP
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_MainChipInfo = new List<ChipInfo>();
        /// <summary>
        /// 副MAP
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_SubChipInfo = new List<ChipInfo>();
        /// <summary>
        /// Rotate副MAP
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_RotateSubChipInfo = new List<ChipInfo>();
        /// <summary>
        /// 合档状态Map
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_ChipCombineStatue = new List<ChipInfo>();
        /// <summary>
        ///  合档MapOK
        /// </summary>
        [XmlIgnore]
        public List<ChipInfo> list_ChipCombineOK = new List<ChipInfo>();



        /// <summary>
        /// 设置Map,克隆晶粒数据
        /// </summary>
        /// <param name="mapType"></param>
        /// <param name="chipInfos"></param>
        public void SetMainChips(SetMapType mapType, List<ChipInfo> chipInfos)
        {
            switch (mapType)
            {
                case SetMapType.Main:
                    list_MainChipInfo.Clear();
                    foreach (ChipInfo item in chipInfos)
                    {
                        list_MainChipInfo.Add(item.Clone());
                    }
                    break;
                case SetMapType.Sub:
                    list_SubChipInfo.Clear();
                    foreach (ChipInfo item in chipInfos)
                    {
                        list_SubChipInfo.Add(item.Clone());
                    }
                    break;
                case SetMapType.State:
                    list_ChipCombineStatue.Clear();
                    foreach (ChipInfo item in chipInfos)
                    {
                        list_ChipCombineStatue.Add(item.Clone());
                    }
                    break;
                case SetMapType.CombineOK:
                    list_ChipCombineOK.Clear();
                    foreach (ChipInfo item in chipInfos)
                    {
                        list_ChipCombineOK.Add(item.Clone());
                    }
                    break;
                default:
                    break;
            }

        }

        /// <summary>
        /// 设置合档偏移
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        public void SetCombineOffset(int row, int col)
        {
            CombineRow = row;
            CombineCol = col;
            UseOffset = true;
            AllowToManualCombine = true;
        }


        public bool CombineCheck(out string workMes, CombineCheckParam combineCheckParam = null)
        {
            workMes = string.Empty;
            if (SkipCombineCheck)
            {
                workMes += "已设置跳过合档自检";
                return true;
            }
            if (combineCheckParam != null)
            {
                CombineCheckParam = combineCheckParam;
            }
            if (CombineCheckParam == null)
            {
                workMes += "未保存合档自检参数,无法进行合档判断";
                return false;
            }
            if (CombineCheckParam.CombineCheckNum != -1)
            {
                if (list_MainChipInfo.Count < CombineCheckParam.CombineCheckNum)
                {
                    workMes += "主Map数目过少,不进行合档判断";
                    return true;
                }
                if (list_ChipCombineStatue.Count < CombineCheckParam.CombineCheckNum)
                {
                    workMes += "副Map数目过少,不进行合档判断";
                    return true;
                }
            }
            MarkArea.Clear();
            MarkJudgeArea.Clear();

            switch (CombineCheckParam.CombinecCheckType)
            {
                case CombinecCheckType.固定空洞位检测:
                    {
                        List<List<ChipInfo>> holeAreas = new List<List<ChipInfo>>();
                        foreach (CheckHoleArea item in CombineCheckParam.checkHoleAreas)
                        {
                            //list_ChipCombineStatue.Where(s => item.checkChipPoints.Where(a => a.Row == s.m_waferrow && a.Col == s.m_wafercol));

                            HashSet<(int, int)> datas = new HashSet<(int, int)>(item.checkChipPoints.Select(p => (p.Row, p.Col)));
                            List<ChipInfo> chipInfos = list_ChipCombineStatue.Where(p => datas.Contains((p.m_waferrow, p.m_wafercol))).ToList();
                            holeAreas.Add(chipInfos);

                            int startRow = item.checkChipPoints.Min(s => s.Row);
                            int startCol = item.checkChipPoints.Min(s => s.Col);
                            int endRow = item.checkChipPoints.Max(s => s.Row);
                            int endCol = item.checkChipPoints.Max(s => s.Col);
                            MarkArea.Add(new RegionPoint() { startCell = new TwoDIndex(startRow, startCol), endCell = new TwoDIndex(endRow, endCol) });
                        }
                        switch (CombineCheckParam.固定空洞判断方式)
                        {
                            case 固定空洞判断方式.单空洞区域判断:
                                {
                                    bool ret = true;
                                    for (int i = 0; i < holeAreas.Count; i++)
                                    {
                                        if (holeAreas[i].Count > CombineCheckParam.JudgeHoleNum)
                                        {
                                            workMes += Name + "固定自检空洞区单空洞发现多余晶粒:" + holeAreas[i].Count + "\r\n";
                                            int startRow = holeAreas[i].Min(s => s.m_waferrow);
                                            int startCol = holeAreas[i].Min(s => s.m_wafercol);
                                            int endRow = holeAreas[i].Max(s => s.m_waferrow);
                                            int endCol = holeAreas[i].Max(s => s.m_wafercol);
                                            MarkJudgeArea.Add(new RegionPoint() { startCell = new TwoDIndex(startRow, startCol), endCell = new TwoDIndex(endRow, endCol) });
                                            ret = false;
                                        }
                                    }

                                    return ret;
                                }

                            case 固定空洞判断方式.总空洞区域判断:
                                {
                                    int num = holeAreas.Sum(s => s.Count);
                                    if (num > CombineCheckParam.JudgeHoleNum)
                                    {
                                        workMes += Name + "固定自检空洞区发现多余晶粒:" + num;
                                        for (int i = 0; i < holeAreas.Count; i++)
                                        {
                                            List<ChipInfo> holeMark = holeAreas[i];
                                            if (holeMark.Count > 0)
                                            {
                                                int startRow = holeMark.Min(s => s.m_waferrow);
                                                int startCol = holeMark.Min(s => s.m_wafercol);
                                                int endRow = holeMark.Max(s => s.m_waferrow);
                                                int endCol = holeMark.Max(s => s.m_wafercol);
                                                MarkJudgeArea.Add(new RegionPoint() { startCell = new TwoDIndex(startRow, startCol), endCell = new TwoDIndex(endRow, endCol) });
                                            }

                                        }

                                        return false;
                                    }
                                }
                                break;
                            default:
                                break;
                        }


                    }
                    break;
                case CombinecCheckType.空洞位置自检:
                    {
                        try
                        {

                            bool ret = true;

                            List<PublicFuctionMeth.ChipHolePointMes> chipHolePointMes = new List<PublicFuctionMeth.ChipHolePointMes>();
                            list_RotateSubChipInfo = AngleRotate.AngRotate((RotateType)RotateType, list_SubChipInfo);

                            switch (CombineCheckParam.emptyHoleCheckType)
                            {
                                case 空洞位置自检类型.合档后空洞区宽高:
                                    {

                                        string mes = "";
                                        if (!PublicFuctionMeth.ChipInfoModify.CheckChipInfoEmptyHole(list_MainChipInfo, list_RotateSubChipInfo, list_ChipCombineStatue, CombineCheckParam.BorderRemove, CombineCheckParam.MarkArea, CombineCheckParam.BorderSizeFilter, out chipHolePointMes, out mes))
                                        {
                                            workMes += Name + "发现合档存在问题:" + mes;
                                            return false;

                                        }
                                        double AllMarkNum = chipHolePointMes.Where(s => s.isNeedMark).Count();
                                        if (AllMarkNum > 0)
                                        {
                                            double errorMark = chipHolePointMes.FindAll(s => s.isHoleShapSame == false).Count();
                                            double value = 0;

                                            value = (errorMark / AllMarkNum) * 100;
                                            if (value > CombineCheckParam.ErrorMarkRation)
                                            {
                                                workMes += "空洞点异常占比过大:" + value;
                                                ret = false;
                                            }



                                            MarkArea.Clear();
                                            MarkJudgeArea.Clear();
                                            CombineSuccessed = true;
                                            foreach (PublicFuctionMeth.ChipHolePointMes item in chipHolePointMes)
                                            {
                                                if (item.array_point.Count > 0)
                                                {
                                                    int row1 = item.array_point.Min(s => s.Item1);
                                                    int row2 = item.array_point.Max(s => s.Item1);
                                                    int col1 = item.array_point.Min(s => s.Item2);
                                                    int col2 = item.array_point.Max(s => s.Item2);

                                                    RegionPoint regionPoint = new RegionPoint() { startCell = new TwoDIndex(row1 + Convert.ToInt32(item.baseRowDif), col1 + Convert.ToInt32(item.baseColDif)), endCell = new TwoDIndex(row2 + Convert.ToInt32(item.baseRowDif), col2 + Convert.ToInt32(item.baseColDif)) };
                                                    MarkArea.Add(regionPoint);

                                                }
                                                if (item.AreaErrorPointRows.Length > 0)
                                                {
                                                    HTuple row1 = item.AreaErrorPointRows.TupleMin();
                                                    HTuple row2 = item.AreaErrorPointRows.TupleMax();
                                                    HTuple col1 = item.AreaErrorPointCols.TupleMin();
                                                    HTuple col2 = item.AreaErrorPointCols.TupleMax();

                                                    RegionPoint regionPoint = new RegionPoint() { startCell = new TwoDIndex(row1.I + Convert.ToInt32(item.baseRowDif), col1 + Convert.ToInt32(item.baseColDif)), endCell = new TwoDIndex(row2 + Convert.ToInt32(item.baseRowDif), col2 + Convert.ToInt32(item.baseColDif)) };
                                                    MarkJudgeArea.Add(regionPoint);
                                                    row1.Dispose();
                                                    row2.Dispose();
                                                    col1.Dispose();
                                                    col2.Dispose();


                                                }

                                            }
                                        }
                                        else
                                        {
                                            if (CombineCheckParam.SetEmptyWhenEmptyless)
                                            {
                                                mes += "未找到空洞区域，自检失败!";
                                                ret = false;
                                            }
                                        }
                                        return ret;
                                    }

                                case 空洞位置自检类型.合档后多余晶粒数目占比:
                                    {
                                        string mes = "";
                                        if (!PublicFuctionMeth.ChipInfoModify.GetMarkAreaAndCry(list_MainChipInfo, list_RotateSubChipInfo, list_ChipCombineStatue, CombineCheckParam.BorderRemove, CombineCheckParam.MarkArea, out chipHolePointMes, out mes))
                                        {
                                            workMes += Name + "发现合档存在问题:" + mes;
                                            return false;
                                        }
                                        else
                                        {
                                            ret = true;
                                        }
                                        if (chipHolePointMes.Count > 0)
                                        {
                                            double holeCryNum = 0;
                                            double holeArea = 0;
                                            foreach (var item in chipHolePointMes)
                                            {
                                                holeArea += item.array_point.Count;
                                                holeCryNum += item.MoreCryPointRows.Length;
                                            }

                                            double value = (holeCryNum / holeArea) * 100;

                                            if (value > CombineCheckParam.NumRation)
                                            {
                                                workMes += "空洞点位置多余晶粒占比过大:" + value;
                                                ret = false;
                                            }

                                            MarkArea.Clear();
                                            MarkJudgeArea.Clear();
                                            CombineSuccessed = true;
                                            foreach (PublicFuctionMeth.ChipHolePointMes item in chipHolePointMes)
                                            {
                                                if (item.array_point.Count > 0)
                                                {
                                                    int row1 = item.array_point.Min(s => s.Item1);
                                                    int row2 = item.array_point.Max(s => s.Item1);
                                                    int col1 = item.array_point.Min(s => s.Item2);
                                                    int col2 = item.array_point.Max(s => s.Item2);

                                                    RegionPoint regionPoint = new RegionPoint() { startCell = new TwoDIndex(row1 + Convert.ToInt32(item.baseRowDif), col1 + Convert.ToInt32(item.baseColDif)), endCell = new TwoDIndex(row2 + Convert.ToInt32(item.baseRowDif), col2 + Convert.ToInt32(item.baseColDif)) };
                                                    MarkArea.Add(regionPoint);

                                                }
                                                if (item.MoreCryPointRows.Length > 0)
                                                {
                                                    HTuple row1 = item.MoreCryPointRows.TupleMin();
                                                    HTuple row2 = item.MoreCryPointRows.TupleMax();
                                                    HTuple col1 = item.MoreCryPointCols.TupleMin();
                                                    HTuple col2 = item.MoreCryPointCols.TupleMax();

                                                    RegionPoint regionPoint = new RegionPoint() { startCell = new TwoDIndex(row1.I + Convert.ToInt32(item.baseRowDif), col1 + Convert.ToInt32(item.baseColDif)), endCell = new TwoDIndex(row2 + Convert.ToInt32(item.baseRowDif), col2 + Convert.ToInt32(item.baseColDif)) };
                                                    MarkJudgeArea.Add(regionPoint);
                                                    row1.Dispose();
                                                    row2.Dispose();
                                                    col1.Dispose();
                                                    col2.Dispose();


                                                }

                                            }
                                        }
                                        else
                                        {
                                            if (CombineCheckParam.SetEmptyWhenEmptyless)
                                            {
                                                mes += "未找到空洞区域，自检失败!";
                                                ret = false;
                                            }
                                        }
                                        return ret;
                                    }
                                default:
                                    return false;
                            }
                        }
                        catch (Exception ex)
                        {
                            workMes += Name + "合档自检出现异常" + ex.Message;
                            return false;
                        }
                    }
                case CombinecCheckType.Map重合度检测:
                    {
                        try
                        {
                            bool ret = true;

                            List<PublicFuctionMeth.ChipHolePointMes> chipHolePointMes = new List<PublicFuctionMeth.ChipHolePointMes>();
                            list_RotateSubChipInfo = AngleRotate.AngRotate((RotateType)RotateType, list_SubChipInfo);
                            string mes = "";
                            if (!PublicFuctionMeth.ChipInfoModify.CalChipInfosOverlap(list_MainChipInfo, list_RotateSubChipInfo, CombineRow, CombineCol, out double overlapVale, out mes))
                            {
                                workMes += Name + "计算map重合时失败:" + mes;
                                ret = false;
                            }
                            else
                            {
                                Log.Info("map重合度为:" + overlapVale);
                                ret = true;
                            }
                            if (CombineCheckParam.AllowOverLap > overlapVale)
                            {
                                workMes += Name + "Map重合率过低:" + overlapVale;
                                ret = false;
                            }
                            else
                            {
                                ret = true;
                            }


                            MarkArea.Clear();
                            MarkJudgeArea.Clear();
                            CombineSuccessed = true;

                            return ret;
                        }
                        catch (Exception ex)
                        {
                            workMes += Name + "合档自检出现异常" + ex.Message;
                            return false;
                        }
                    }
                default:
                    break;
            }
            return true;


        }

        public void Dispose()
        {
            list_MainChipInfo.Clear();
            list_SubChipInfo.Clear();
            list_ChipCombineStatue.Clear();
            list_ChipCombineOK.Clear();

            list_RotateSubChipInfo.Clear();
        }

        public bool ReadChip(string path, out string workMes)
        {
            workMes = "";
            path += "\\SubChipCombineData";
            try
            {
                if (System.IO.Directory.Exists(path + "\\" + Name))
                {
                    PublicFuctionMeth.PublicFuctionMeths.ReadChipInfoList(path + "\\" + Name + "\\MainChipInfo.csv", out list_MainChipInfo);
                    PublicFuctionMeth.PublicFuctionMeths.ReadChipInfoList(path + "\\" + Name + "\\SubChipInfo.csv", out list_SubChipInfo);
                    PublicFuctionMeth.PublicFuctionMeths.ReadChipInfoList(path + "\\" + Name + "\\StateChipInfo.csv", out list_ChipCombineStatue);
                    PublicFuctionMeth.PublicFuctionMeths.ReadChipInfoList(path + "\\" + Name + "\\CombineOKChipInfo.csv", out list_ChipCombineOK);
                    return true;
                }
                else
                {
                    workMes += "晶粒数据文件夹不存在," + path + "\\" + Name;
                    return false;
                }
            }
            catch (Exception ex)
            {
                workMes += "读取晶粒数据文件夹异常:" + path + "\\" + Name + ex.Message;
                return false;
            }
        }
        public bool ReadCombineobjChip(string path, out string workMes)
        {
            workMes = "";
            path += "\\SubChipCombineData";
            try
            {
                if (System.IO.Directory.Exists(path + "\\" + Name))
                {
                    PublicFuctionMeth.PublicFuctionMeths.ReadChipInfoList(path + "\\" + Name + "\\MainChipInfo.csv", out list_MainChipInfo);
                    PublicFuctionMeth.PublicFuctionMeths.ReadChipInfoList(path + "\\" + Name + "\\SubChipInfo.csv", out list_SubChipInfo);
                    return true;
                }
                else
                {
                    workMes += "晶粒数据文件夹不存在," + path + "\\" + Name;
                    return false;
                }
            }
            catch (Exception ex)
            {
                workMes += "读取晶粒数据文件夹异常:" + path + "\\" + Name + ex.Message;
                return false;
            }
        }
        public bool OutLineCombineTest(int RowOffset, int ColOffset)
        {
            list_ChipCombineStatue.Clear();

            List<ChipInfo> subChipsRotate = DataStructure.AngleRotate.AngRotate((DataStructure.RotateType)RotateType, list_SubChipInfo);

            try
            {
                ChipsFindHelper scrHelper = new ChipsFindHelper(list_MainChipInfo.Cast<ChipInfoBase>().ToList());
                ChipsFindHelper desHelper = new ChipsFindHelper(subChipsRotate.Cast<ChipInfoBase>().ToList());

                for (int i = 0; i < list_MainChipInfo.Count; i++)
                {
                    int row = list_MainChipInfo[i].m_waferrow;
                    int col = list_MainChipInfo[i].m_wafercol;

                    int endRow = row + RowOffset;
                    int endCol = col + ColOffset;

                    ChipInfoBase scrChip = scrHelper.Find(row, col);
                    ChipInfoBase desChip = desHelper.Find(endRow, endCol);

                    if (desChip != null)
                    {
                        ChipInfo chipState = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol);
                        chipState.NGRegionColor = Color.Green.ToArgb();
                        chipState.m_Bin = 1;
                        list_ChipCombineStatue.Add(chipState);
                        desChip.IsMark = true;
                    }
                    else
                    {
                        #region 来源有AOI空晶粒
                        if (scrChip is ChipInfo)
                        {
                            ChipInfo chipState = new ChipInfo(scrChip.m_waferrow, scrChip.m_wafercol);
                            chipState.m_Bin = 1;
                            chipState.NGRegionColor = Color.Red.ToArgb();
                            list_ChipCombineStatue.Add(chipState);
                        }

                        #endregion
                    }
                }

                #region AOI有来源Null
                List<ChipInfoBase> tempList = subChipsRotate.Cast<ChipInfoBase>().ToList().FindAll(s => s.IsMark == false);
                foreach (ChipInfoBase item in tempList)
                {
                    ChipInfo chipInfo = new ChipInfo(item.m_waferrow - RowOffset, item.m_wafercol - ColOffset);
                    chipInfo.m_Bin = 1;
                    ChipInfo chipState = new ChipInfo(item.m_waferrow - RowOffset, item.m_wafercol - ColOffset);
                    chipState.NGRegionColor = Color.Blue.ToArgb();
                    list_ChipCombineStatue.Add(chipState);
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

    }
}
