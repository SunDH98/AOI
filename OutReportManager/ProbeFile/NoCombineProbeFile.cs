using DataStructure;
using DataStructureBase;
using OutReportManager.ProbeFile;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace OutReportManager.ProbeFile
{
    public class NoCombineProbeFile:ProbeFile
    {

        public NoCombineProbeFile(string FileName) : base(FileName)
        {

        }
        public NoCombineProbeFile()
        {

        }
        /// <summary>
        /// 点测前标题每项
        /// </summary>
        public List<ProbeFontItemModel> fontDataItemCols = new List<ProbeFontItemModel>();

        /// <summary>
        /// 点测数据每项
        /// </summary>
        public List<ProbeItemModel> DataItemCols = new List<ProbeItemModel>();

        /// <summary>
        /// 参数设置
        /// </summary>
        public NoCombineProbeFileParam ProbeFileParam = new NoCombineProbeFileParam();
      
        /// <summary>
        /// 数据统计计算
        /// </summary>
        /// <param name="reportPublicData"></param>
        /// <param name="chipInfos_AOI"></param>
        public bool GenProbeOutData(List<publicReportNeedData> reportPublicDatas, ChipInfoCol chipInfoCol,NoCombineProbeOutData noCombineProbeOutData)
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
                noCombineProbeOutData.ProbeOutName = string.Join("", reportNameItem);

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
                    noCombineProbeOutData.probeFontItemDatas.Add(probeFontItemData);
                }

                noCombineProbeOutData.ProbeFileOutData = new List<string>();
              
                StringBuilder sb_data = new StringBuilder();
                //数据头
                foreach (var item in DataItemCols)
                {
                    ProbeItemData probeItemData = new ProbeItemData(item.HeadText);
                    noCombineProbeOutData.probeItemDatas.Add(probeItemData);
                }
                switch (ProbeFileParam.ProbeTypes)
                {
                    case NoCombineProbeFileParam.NOCombineProbeType.坐标式:
                        {
                            string 行坐标Y = PublicProbeData.行坐标Y.ToString();
                            string 列坐标X = PublicProbeData.列坐标X.ToString();
                            string 机械行坐标Y = PublicProbeData.机械行坐标Y.ToString();
                            string 机械列坐标X = PublicProbeData.机械列坐标X.ToString();
                            string Bin值 = PublicProbeData.Bin值.ToString();
                            string NG类型 = PublicProbeData.NG类型.ToString();
                            string NG颜色 = PublicProbeData.NG颜色.ToString();
                            string 输出序号 = PublicProbeData.输出序号.ToString();
                            int num = 1;
                            foreach (ChipInfo chipinfo in chipInfoCol.list_FinalCombineChipInfo)
                            {
                                sb_data = new StringBuilder();


                                #region 单晶粒数据
                                for (int i = 0; i < DataItemCols.Count; i++)
                                {
                                    ProbeItemModel item = DataItemCols[i];

                                    ProbeItemData probeItemData = new ProbeItemData(item.HeadText);
                                    if (item.DataComponent.Contains('+'))
                                    {
                                        string[] datas = item.DataComponent.Split('+');
                                        ArrayList dataArray = new ArrayList(datas);
                                        if (dataArray.Count > 1)
                                        {
                                            for (int a = 0; a < dataArray.Count; a++)
                                            {
                                                if (dataArray[a].Equals(行坐标Y))
                                                {
                                                    sb_data.Append(chipinfo.m_waferrow.ToString());
                                                }
                                                else if (dataArray[a].Equals(列坐标X))
                                                {
                                                    sb_data.Append(chipinfo.m_wafercol.ToString());
                                                }
                                                else if (dataArray[a].Equals(机械行坐标Y))
                                                {
                                                    sb_data.Append(chipinfo.m_AxisRowlocal.ToString());
                                                }
                                                else if (dataArray[a].Equals(机械列坐标X))
                                                {
                                                    sb_data.Append(chipinfo.m_AxisCollocal.ToString());
                                                }
                                                else if (dataArray[a].Equals(Bin值))
                                                {
                                                    if (ProbeFileParam.OutBinWithThree)
                                                    {
                                                        sb_data.Append(ProbeFileParam.NGBinFlagAddd + chipinfo.m_Bin.ToString("D3"));
                                                    }
                                                    else
                                                    {
                                                        sb_data.Append(ProbeFileParam.NGBinFlagAddd + chipinfo.m_Bin.ToString());
                                                    }

                                                }
                                                else if (dataArray[a].Equals(NG类型))
                                                {
                                                    sb_data.Append(chipinfo.WaferErrorLoca.ToString());
                                                }
                                                else if (dataArray[a].Equals(NG颜色))
                                                {
                                                    sb_data.Append(chipinfo.NGRegionColor.ToString());
                                                }
                                                else if (dataArray[a].Equals(输出序号))
                                                {
                                                    sb_data.Append(num);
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
                                        if (item.DataComponent.Equals(行坐标Y))
                                        {
                                            sb_data.Append(chipinfo.m_waferrow.ToString());
                                        }
                                        else if (item.DataComponent.Equals(列坐标X))
                                        {
                                            sb_data.Append(chipinfo.m_wafercol.ToString());
                                        }
                                        else if (item.DataComponent.Equals(机械行坐标Y))
                                        {
                                            sb_data.Append(chipinfo.m_AxisRowlocal.ToString());
                                        }
                                        else if (item.DataComponent.Equals(机械列坐标X))
                                        {
                                            sb_data.Append(chipinfo.m_AxisCollocal.ToString());
                                        }
                                        else if (item.DataComponent.Equals(Bin值))
                                        {
                                            if (ProbeFileParam.OutBinWithThree)
                                            {
                                                sb_data.Append(ProbeFileParam.NGBinFlagAddd + chipinfo.m_Bin.ToString("D3"));
                                            }
                                            else
                                            {
                                                sb_data.Append(ProbeFileParam.NGBinFlagAddd + chipinfo.m_Bin.ToString());
                                            }
                                            

                                        }
                                        else if (item.DataComponent.Equals(NG类型))
                                        {
                                            sb_data.Append(chipinfo.WaferErrorLoca.ToString());
                                        }
                                        else if (item.DataComponent.Equals(NG颜色))
                                        {
                                            sb_data.Append(chipinfo.NGRegionColor.ToString());
                                        }
                                        else if (item.DataComponent.Equals(输出序号))
                                        {
                                            sb_data.Append(num);
                                        }
                                        else
                                        {
                                            sb_data.Append(item.DataComponent);
                                        }
                                    }
                                   
                                    if (i!= DataItemCols.Count-1)
                                    {
                                        sb_data.Append(",");

                                    }
                                }
                              

                                #endregion
                                noCombineProbeOutData.ProbeFileOutData.Add(sb_data.ToString());
                                num++;
                            }
                            break;
                        }

                    case NoCombineProbeFileParam.NOCombineProbeType.Map式:
                        {
                            MapFileFixDataType.MapFixDataOutConfig config = new MapFileFixDataType.MapFixDataOutConfig();
                            config.NGBin = ProbeFileParam.NGBin;
                            config.UseSummaryOut = ProbeFileParam.UseSummaryOut;

                            MapFileFixDataType.IMapTypeFileData FixData = null;
                            switch (ProbeFileParam.mMapFixDataType)
                            {
                                case MapFixDataType.FormatJC:
                                    FixData = new MapFileFixDataType.JingCheng();
                                    break;
                                case MapFixDataType.FormatCCC:
                                    FixData = new MapFileFixDataType.ChenChenChen();
                                    break;
                                default:
                                    break;
                            }
                            FixData.NoCombineOutFixData(noCombineProbeOutData.ProbeFileOutData, chipInfoCol.list_FinalCombineChipInfo, config);
                        }
                        break;
                    default:
                        break;
                }

                #region 统计

                double AllNum = chipInfoCol.list_FinalCombineChipInfo.Count;
                double OKNum = 0;
                double NGNum = 0;
                List<ChipBinRecord> chipRecords = new List<ChipBinRecord>();

                foreach (ChipInfo item in chipInfoCol.list_FinalCombineChipInfo)
                {
                    if (item.m_Bin == ProbeFileParam.OKBin)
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

                noCombineProbeOutData.ResultMesShow += ("PassDie  =" + OKNum + "  " + ((OKNum / AllNum) * 100).ToString("f2") + "\r\n");
                noCombineProbeOutData.ResultMesShow += ("FailDie  =" + NGNum + "  " + ((NGNum / AllNum) * 100).ToString("f2") + "\r\n");
                noCombineProbeOutData.ResultMesShow += ("TotalDie  =" + AllNum);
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

        private void StartCombine(ChipInfoCol stFinshChipInfo, NoCombineProbeOutData combineProbeOutData)
        {
            try
            {
                foreach (ChipInfo item in stFinshChipInfo.list_InspectedChipInfoRotate)
                {
                    ChipInfo chip = new ChipInfo(item.m_waferrow, item.m_wafercol);
                    chip.m_AxisRowlocal = item.m_AxisRowlocal;
                    chip.m_AxisCollocal = item.m_AxisCollocal;
                    chip.NGRegionColor = item.NGRegionColor;
                    chip.WaferErrorLoca = item.WaferErrorLoca;

                
                    if (item.m_Bin != 1) //AOINGBin>1
                    {
                        combineProbeOutData.combineResultData.AOING数++;

                        if (ProbeFileParam.NGBinReset)
                        {
                            bool re = true;
                            #region 修改AOI特殊项BIN值
                            foreach (AOISpecialDefectBinSet mResultBinReset in ProbeFileParam.AOISpecialDefectBinSets)
                            {
                                if (mResultBinReset.Enable)
                                {
                                    if (mResultBinReset.AOISpecialDefect == item.m_Bin.ToString()) //如果AOI是特殊Bin
                                    {
                                        chip.m_Bin = Convert.ToInt16(mResultBinReset.AOISpecialDefect);
                                        combineProbeOutData.combineResultData.AOI改Bin数++;
                                        re = false;
                                        break;
                                    }
                                }
                            }
                            #endregion
                            //再输出坐标档是再输出要设置的NGBin
                            if (re)
                            {
                                chip.m_Bin = Convert.ToInt16(ProbeFileParam.NGBin);
                            }
                        }
                        else
                        {
                            chip.m_Bin = item.m_Bin;
                        }

                    }
                    else
                    {
                        chip.m_Bin = ProbeFileParam.OKBin;
                        combineProbeOutData.combineResultData.AOIOK数++;
                    }
                    combineProbeOutData.combineResultData.AOI总数++;
                    stFinshChipInfo.list_FinalCombineChipInfo.Add(chip);
                }
              
                stFinshChipInfo.list_CombineOKChipInfo = stFinshChipInfo.list_InspectedChipInfoRotate;
            }
            catch (Exception ex)
            {
                Log.Error("报表输出::AOI与来源档合档异常");
                Log.Exception(ex);
                string strEx = ex.ToString();
            }

        }

        public override bool OutCombineResult(OutResultFileHelperParam outReportHelperParam, string fileBasePath, ChipInfoCol stFinshChipInfo, ResultDispInfo resultDispInfo, out ProbeOutData ProbeOutData,out string mes, RecipeCombineFileParam recipeCombineFileParam = null, string fileColDir = null, bool fastMode = false)
        {
            mes = "";
            NoCombineProbeOutData CombineProbeOutData = new NoCombineProbeOutData(this.Name);
            ProbeOutData = CombineProbeOutData;
            try
            {
                ProbeOutData.IsOutFile= ProbeFileParam.IsOutFile;
                if (stFinshChipInfo.list_InspectedChipInfo != null && stFinshChipInfo.list_InspectedChipInfo.Count > 0)
                {
                    //进行合档,并统计好数据
                    if (!MethPriorityCollect(ref resultDispInfo.publicReportNeedDatas, stFinshChipInfo.list_InspectedChipInfo, CombineProbeOutData))
                    {
                        mes += this.Name + ":统计晶粒优先级异常";
                        Log.Error(this.Name + ":统计晶粒优先级异常");
                        return false;
                    }
                    //1,旋转 
                    RotateType mRotateType = ProbeFileParam.mRotateType;
                    stFinshChipInfo.list_InspectedChipInfoRotate = AngleRotate.AngRotate(mRotateType, stFinshChipInfo.list_InspectedChipInfo);

                    if (ProbeFileParam.ErrorSize > 0)
                    {
                        double eroNum;
                        List<ChipInfo> eroedChips;
                        PublicFuctionMeth.ChipInfoModify.EroMap(stFinshChipInfo.list_InspectedChipInfoRotate, ProbeFileParam.ErrorSize, ProbeFileParam.ErosionColor, ProbeFileParam.ErosionBin, ProbeFileParam.EroMapCryType,ProbeFileParam.ConnectSize, out eroNum,out eroedChips);
                    
                    }
                    StartCombine(stFinshChipInfo, CombineProbeOutData);
                    #region 离散消除
                    if (ProbeFileParam.UseCombineFilter)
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
                            WaferDisp.WaferAlignment.RemoveDispersedPoint2(chipInfoBases, ProbeFileParam.FilterAreaSize, 1, ProbeFileParam.CountourRemove);
                            foreach (ChipInfoBase item in chipInfoBases)
                            {
                                if (item is ChipInfo)
                                {
                                    ChipInfo chipInfo = item as ChipInfo;
                                    if (chipInfo.m_Bin == 1)
                                    {
                                        if (chipInfo.WaferErrorLoca != "")
                                        {
                                            chipInfo.NGRegionColor = ProbeFileParam.FilterCryColor.ToArgb();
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
                            mes += this.Name + ":统计晶粒优先级异常";
                            Log.Error("报表输出::离散消除异常");
                            Log.Exception(ex);
                        }
                    }

                    #endregion
                     
                    GenProbeOutData(resultDispInfo.publicReportNeedDatas, stFinshChipInfo, CombineProbeOutData);
                    UpdatePublicData(resultDispInfo.publicReportNeedDatas, CombineProbeOutData);
                    UpdateReportData(outReportHelperParam, resultDispInfo, stFinshChipInfo, ProbeOutData);
                    resultDispInfo.YeildState = YeildJudge(outReportHelperParam, ProbeOutData, out resultDispInfo.JudgeMes);
                    string statisticMes = "";
                    StatisticReport(outReportHelperParam, ProbeOutData, out statisticMes);
                    OutResultFile(CombineProbeOutData, stFinshChipInfo, fileBasePath, fileColDir);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                mes += this.Name + ":统计晶粒优先级异常";
                Log.Error(this.Name + ":不合档输出数据过程出现异常" + ex.Message);
                return false;
            }
       
        }

    }
    public class NoCombineResultData:ResultData
    {
      

    }
    public class NoCombineProbeFileParam : ProbeFileParam
    {
        public enum NOCombineProbeType
        {
            坐标式,
            Map式,
        }

        [CategoryAttribute("1.来源档配置"), DisplayName("输出坐标文件样式")]
        public NOCombineProbeType ProbeTypes { get; set; } = NOCombineProbeType.坐标式;

        [Category("1-1.Map式坐标文件配置")]
        [DisplayName("开启检测摘要信息输出")]
        public bool UseSummaryOut { get; set; } = false;
        [CategoryAttribute("1-1.Map式坐标文件配置"), DisplayName("Map式文件后缀信息格式")]
        public MapFixDataType mMapFixDataType { get; set; } = MapFixDataType.FormatJC;


        [CategoryAttribute("2.合档配置"), DisplayName("旋转角度")]
        public RotateType mRotateType { set; get; }
    

        [CategoryAttribute("3.Bin值设定"), DisplayName("NG晶粒Bin设置")]
        public bool NGBinReset { get; set; } = false;
        [CategoryAttribute("3.Bin值设定"), DisplayName("三位制Bin输出")]
        public bool OutBinWithThree { get; set; } = false;
        [CategoryAttribute("3.Bin值设定"), DisplayName("NGBin前缀符")]
        public string NGBinFlagAddd { get; set; } = "";
        [CategoryAttribute("3.Bin值设定"), DisplayName("NGBin值")]
        public string NGBin { get; set; } = "152";
        [CategoryAttribute("3.Bin值设定"), DisplayName("OKBin值")]
        public int OKBin { get; set; } = 155;
        [CategoryAttribute("3.Bin值设定"), DisplayName("AOI特殊瑕疵Bin值设置")]
        public List<AOISpecialDefectBinSet> AOISpecialDefectBinSets { get; set; } = new List<AOISpecialDefectBinSet>();
     
        [CategoryAttribute("4.结果内缩配置"), DisplayName("Map图结果内缩大小")]
        public int ErrorSize { set; get; } = 0;
        [CategoryAttribute("4.结果内缩配置"), DisplayName("Map边缘连接大小")]
        public int ConnectSize { set; get; } = 0;

        public int mErosionColor = Color.DarkOliveGreen.ToArgb();
        [XmlIgnore]
        [CategoryAttribute("4.结果内缩配置"), DisplayName("内缩结果晶粒颜色")]
        public Color ErosionColor
        {
            get { return Color.FromArgb(mErosionColor); }
            set { mErosionColor = value.ToArgb(); }
        }
        [CategoryAttribute("4.结果内缩配置"), DisplayName("内缩晶粒Bin值")]
        public int ErosionBin { set; get; } = 33;
        [CategoryAttribute("4.结果内缩配置"), DisplayName("内缩结果类型")]
        public PublicFuctionMeth.EroMapCryType EroMapCryType { set; get; } = PublicFuctionMeth.EroMapCryType.整体晶粒;


        #region 离散数据
        [CategoryAttribute("离散设置"), DisplayName("启用离散消除")]
        public bool UseCombineFilter { get; set; } = false;
        [CategoryAttribute("离散设置"), DisplayName("离散点最小面积")]
        public int FilterAreaSize { get; set; } = 9;
        [CategoryAttribute("离散设置"), DisplayName("边缘剔除")]
        public int CountourRemove { get; set; } = 2;

        public int FilterCryColorArgb = 0;
        [XmlIgnore]
        [CategoryAttribute("离散设置"), DisplayName("离散晶粒颜色")]
        public Color FilterCryColor
        {
            get { return Color.FromArgb(FilterCryColorArgb); }
            set { FilterCryColorArgb = value.ToArgb(); }
        }
        #endregion
    }
}
