using DataStructure;
using DataStructureBase;
using HalconDotNet;
using PublicFuctionMeth;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;

namespace InspectDataSummary
{
    public partial class FormWaferDetailInfo2 : Form
    {
        public class ReadChipListCol
        {
            public enum ChipReadType
            {
                Map,
                ChipData,
            }
            public ReadChipListCol(string filePath, FuctionName fuction, ChipReadType type)
            {
                this.FilePath = filePath;
                this.fuction = fuction;
                this.chipReadType = type;
            }
            public string FilePath = "";
            public bool IsReadFinish = false;
            public FuctionName fuction = FuctionName.检测Map;
            public ChipReadType chipReadType = ChipReadType.Map;
        }

        public class ReadItemChipListCol
        {
            public ReadItemChipListCol(string mainFilePath,string subFilePath,string stateFilePath,string resultFilePath, string name)
            {
                MainFilePath = mainFilePath;
                SubFilePath = subFilePath;
                StateFilePath = stateFilePath;
                ResultFilePath = resultFilePath;
                Name = name;
             
            }
            public string MainFilePath { get; set; }
            public string SubFilePath { get; set; }
            public string StateFilePath { get; set; }
            public string ResultFilePath { get; set; }
            public bool IsReadFinish = false;
            public string Name ="";
         
        }
        public enum FuctionName
        {
            检测Map,
            检测瑕疵外扩Map,
            背面Map,
            正面Map,
            合档OKMap,
            来源档Map,
            合档输出结果Map,
            合档StateMap,
            合档离散Map,
            调试信息,
            预扫信息,
        }
        public FormWaferDetailInfo2(string inspectReusltPath, string productBasePath, List<PublicFuctionMeth.MapSettingColItem> mapSettingColItems=null, MapFormatSetting AOImapSetting = null, MapFormatSetting AOIBackmapSetting = null, MapFormatSetting OriMapSetting = null, MapFormatSetting CombineMapSetting = null, MapFormatSetting CombineOKMapSetting = null)
        {
            InitializeComponent();
            //ReadParam();
            this.TopLevel = false;
            detailInfoParam.InspectResultPath = inspectReusltPath;
            detailInfoParam.ProductBasePath = productBasePath;
            if (AOImapSetting!=null)
            {
                detailInfoParam.mMapFormatSettingAOI = AOImapSetting;
            }
            if (OriMapSetting != null)
            {
                detailInfoParam.mMapFormatSettingOri = OriMapSetting;
            }
            if (AOIBackmapSetting != null)
            {
                detailInfoParam.mMapFormatSettingBack = AOIBackmapSetting;
            }
            if (CombineMapSetting != null)
            {
                detailInfoParam.mMapFormatSettingCombine = CombineMapSetting;
            }
            if (CombineOKMapSetting != null)
            {
                detailInfoParam.mMapFormatSettingCombineOK = CombineOKMapSetting;
            }
            if (mapSettingColItems!=null)
            {
                detailInfoParam.mapSettingColItems = mapSettingColItems;
            }
        }
        public FormWaferDetailInfo2(WaferStatue waferStatue, string inspectReusltPath, string productBasePath, List<PublicFuctionMeth.MapSettingColItem> mapSettingColItems = null, MapFormatSetting AOImapSetting = null, MapFormatSetting AOIBackmapSetting = null, MapFormatSetting OriMapSetting = null, MapFormatSetting CombineMapSetting = null, MapFormatSetting CombineOKMapSetting = null)
        {
            InitializeComponent();
            //ReadParam();
            this.waferStatue = waferStatue;
            this.Text = waferStatue.WaferID;
            detailInfoParam.InspectResultPath = inspectReusltPath;
            detailInfoParam.ProductBasePath = productBasePath;
            if (AOImapSetting != null)
            {
                detailInfoParam.mMapFormatSettingAOI = AOImapSetting;

            }
            if (AOIBackmapSetting!=null)
            {
                detailInfoParam.mMapFormatSettingBack = AOIBackmapSetting;
            }
            if (OriMapSetting!=null)
            {
                detailInfoParam.mMapFormatSettingOri = OriMapSetting;
            }
            if (CombineMapSetting != null)
            {
                detailInfoParam.mMapFormatSettingCombine = CombineMapSetting;
            }
            if (CombineOKMapSetting != null)
            {
                detailInfoParam.mMapFormatSettingCombineOK = CombineOKMapSetting;
            }
            if (mapSettingColItems != null)
            {
                detailInfoParam.mapSettingColItems = mapSettingColItems;
            }
            this.Text = waferStatue.WaferID;
            this.Enabled = false;
            //InitParam();
        }

        public bool CanDisposeWafer { get; set; } = false;
        /// <summary>
        /// 晶粒数据对象
        /// </summary>
        WaferStatue waferStatue;

        Color MapBackColor;

        public string ParamFilePath = AppDomain.CurrentDomain.BaseDirectory + "\\Param\\WaferDetailFormParam.xml";
        FormWaferDetailInfoParam detailInfoParam = new FormWaferDetailInfoParam();

        /// <summary>
        /// AOIMap图
        /// </summary>
        WaferGrid wfg_FontMap;
   
        /// <summary>
        /// 合档状态Map
        /// </summary>
        WaferCombineGrid waferCombineGrid;

        /// <summary>
        /// 正面Map数据统计
        /// </summary>
        FormMapDataAnalyze fontMapDataAnalyze;
        /// <summary>
        /// 调试信息窗口
        /// </summary>
        FormDebugInfo formDebugInfo;
        /// <summary>
        /// 预扫信息
        /// </summary>
        PrescanPlat.FormPrescanCheck formPrescanCheck;

        FormAOIMapOperator formAOIMapOperator;

        FormAOIMapOperator formCombineMapOperator;

        List<ReadChipListCol> ReadChipListCols = new List<ReadChipListCol>();
        List<ReadItemChipListCol> ReadItemChipListCols = new List<ReadItemChipListCol>();
     
        public void UpdateData(string cassetID, string waferID,string station)
        {
            if (!File.Exists(detailInfoParam.InspectResultPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml"))
            {
                MessageBox.Show("未找到改数据文件:" + detailInfoParam.InspectResultPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
                return;
            }

            if (waferStatue != null)
            {
                waferStatue.ClearChipInfoData();
            }
            waferStatue = null;
            waferStatue = XMLSerializer<WaferStatue>.Load(detailInfoParam.InspectResultPath + "\\" + cassetID + "$" + station + "\\" + waferID + "\\WaferData.xml");
            if (waferStatue != null)
            {
                waferStatue.WaferID = waferID;
                waferStatue.CassetID = cassetID;
                waferStatue.WaferStation = station;
                this.Text = waferStatue.WaferID;
                this.Enabled = false;
                InitParam(); 
            }
            else
            {
                MessageBox.Show("wafer对象序列化失败");
            }
        }

        public void UpdateData(WaferStatue mWaferStatue)
        {
            if (waferStatue != null)
            {
                waferStatue.ClearChipInfoData();
            }
            waferStatue = mWaferStatue;
            CanDisposeWafer = true;
            if (waferStatue != null)
            {
                this.Text = waferStatue.WaferID;
                this.Enabled = false;
                InitParam();
            }
            else
            {
                MessageBox.Show("wafer对象序列化失败");
            }
        }

        private void InitParam()
        {
            try
            {
                if (waferStatue!=null)
                {
                    ReadItemChipListCols.Clear();
                    ReadChipListCols.Clear();
                    #region AOI结果晶粒列表
                    if (File.Exists(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOIFontChipInfo.csv"))
                    {
                        lbx_fuction.Items.Add(FuctionName.检测Map.ToString());
                        ReadChipListCols.Add(new ReadChipListCol(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOIFontChipInfo.csv", FuctionName.检测Map, ReadChipListCol.ChipReadType.Map));
                    }

                    #endregion
                    #region AOING外扩结果晶粒列表
                    if (File.Exists(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOIFontNGExpandChipInfo.csv"))
                    {
                        lbx_fuction.Items.Add(FuctionName.检测瑕疵外扩Map.ToString());
                        ReadChipListCols.Add(new ReadChipListCol(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOIFontNGExpandChipInfo.csv", FuctionName.检测瑕疵外扩Map, ReadChipListCol.ChipReadType.Map));
                    }

                    #endregion
                    #region 正面晶粒列表

                    if (File.Exists(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\OriFontChipInfo.csv"))
                    {
                        lbx_fuction.Items.Add(FuctionName.正面Map.ToString());
                        ReadChipListCols.Add(new ReadChipListCol(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\OriFontChipInfo.csv", FuctionName.正面Map, ReadChipListCol.ChipReadType.Map));
                    }

                    #endregion
                    #region 背面晶粒列表

                    if (File.Exists(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\OriBackChipInfo.csv"))
                    {
                        lbx_fuction.Items.Add(FuctionName.背面Map.ToString());
                        ReadChipListCols.Add(new ReadChipListCol(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\OriBackChipInfo.csv", FuctionName.背面Map, ReadChipListCol.ChipReadType.Map));
                    }

                    #endregion
                    #region 合档OK晶粒列表
                    if (File.Exists(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOICombineOKChipInfo.csv"))
                    {
                        lbx_fuction.Items.Add(FuctionName.合档OKMap.ToString());
                        ReadChipListCols.Add(new ReadChipListCol(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOICombineOKChipInfo.csv", FuctionName.合档OKMap, ReadChipListCol.ChipReadType.Map));
                    }

                    #endregion
                    #region 点测晶粒列表

                    if (File.Exists(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\OriChipInfo.csv"))
                    {
                        lbx_fuction.Items.Add(FuctionName.来源档Map.ToString());
                        ReadChipListCols.Add(new ReadChipListCol(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\OriChipInfo.csv", FuctionName.来源档Map, ReadChipListCol.ChipReadType.Map));
                    }

                    #endregion
                    #region 合档离散晶粒列表
                    if (File.Exists(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOICombineFilterChipInfo.csv"))
                    {
                        lbx_fuction.Items.Add(FuctionName.合档离散Map.ToString());
                        ReadChipListCols.Add(new ReadChipListCol(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOICombineFilterChipInfo.csv", FuctionName.合档离散Map, ReadChipListCol.ChipReadType.Map));
                    }

                    #endregion
                    #region 合档晶粒列表
                    if (File.Exists(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOICombineChipInfo.csv"))
                    {
                        lbx_fuction.Items.Add(FuctionName.合档输出结果Map.ToString());
                        ReadChipListCols.Add(new ReadChipListCol(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOICombineChipInfo.csv", FuctionName.合档输出结果Map, ReadChipListCol.ChipReadType.Map));
                    }

                    #endregion
                    #region 合档晶粒列表
                    if (File.Exists(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOICombineStateChipInfo.csv"))
                    {
                        lbx_fuction.Items.Add(FuctionName.合档StateMap.ToString());
                        ReadChipListCols.Add(new ReadChipListCol(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\AOICombineStateChipInfo.csv", FuctionName.合档StateMap, ReadChipListCol.ChipReadType.Map));

                    }

                    #endregion
                    #region 子项晶粒列表
                    DirectoryInfo info = new DirectoryInfo(detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\SubChipCombineData");
                    if (info.Exists)
                    {
                        DirectoryInfo[] dataInfos = info.GetDirectories();

                        foreach (DirectoryInfo item in dataInfos)
                        {
                            lbx_fuction.Items.Add("子项合档:" + item.Name);
                            ReadItemChipListCols.Add(new ReadItemChipListCol(item.FullName + "\\MainChipInfo.csv", item.FullName + "\\SubChipInfo.csv", item.FullName + "\\StateChipInfo.csv", item.FullName + "\\CombineOKChipInfo.csv", "子项合档:" + item.Name));
                        }
                    }

                    #endregion
                    #region 显示报表
                    tbp_reportFile.Controls.Clear();
                    string ReportFileDir = detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\" + "Report";
                    if (Directory.Exists(ReportFileDir))
                    {
                        TabControl tbc_report = new TabControl();
                        tbc_report.Dock = DockStyle.Fill;
                        DirectoryInfo reportDir = new DirectoryInfo(ReportFileDir);
                        FileInfo[] reports = reportDir.GetFiles();
                        foreach (FileInfo item in reports)
                        {
                            string[] headText;
                            string[] value;
                            if (item.Extension == ".csv")
                            {
                                TabPage tbp_report = new TabPage(item.Name);
                                ReadReportData(item.FullName, out headText, out value);
                                DataGridView dtgv = new DataGridView();
                                dtgv.Dock = DockStyle.Fill;
                                dtgv.Columns.Add("colReportText", "标题");
                                dtgv.Columns.Add("colReportValue", "值");
                                dtgv.RowHeadersVisible = false;
                                if (headText.Length == value.Length)
                                {
                                    for (int i = 0; i < headText.Length; i++)
                                    {
                                        dtgv.Rows.Add(new object[] { headText[i], value[i] });
                                    }

                                }
                                else
                                {
                                    dtgv.Rows.Add(new object[] { "报表长度不符异常", headText.Length + ":" + value.Length });
                                }
                                tbp_report.Controls.Add(dtgv);
                                tbc_report.TabPages.Add(tbp_report);

                            }
                        }
                        tbp_reportFile.Controls.Add(tbc_report);
                    }
                    #endregion
                    #region 信息统计界面
                    if (waferStatue.resultDispInfo != null)
                    {
                        formSimpleResultInfo.UpdateInfo(waferStatue.resultDispInfo);
                    }
                    #endregion
                    #region 调试信息
                    lbx_fuction.Items.Add(FuctionName.调试信息.ToString());
                    #endregion

                    #region 预扫
                    if (waferStatue.WaferPrescan)
                    {
                        lbx_fuction.Items.Add(FuctionName.预扫信息.ToString());
                    }
                 
                    #endregion
                    this.Enabled = true;
                }
             
            }
            catch (Exception ex)
            {
                this.Enabled = true;
                MessageBox.Show("加载参数失败," + ex.ToString());
            }
         
        }
        bool ReadReportData(string filePath,out string[] headText,out string[] value)
        {
            headText = new string[] { };
            value = new string[] { };
            using (StreamReader sr = new StreamReader(filePath, Encoding.Default))
            {
                try
                {

                    headText = sr.ReadLine().Split(',');
                    value = sr.ReadLine().Split(',');

                }
                catch (Exception ex)
                {
                    return false;
                }
            }
            return true;
        }

        #region 参数操作
        bool ReadParam()
        {
            detailInfoParam = XMLSerializer<FormWaferDetailInfoParam>.Load(ParamFilePath);

            if (detailInfoParam == null)
            {
                detailInfoParam = new FormWaferDetailInfoParam();
                return false;
            }
            return true;
        }
        public bool SaveParam()
        {
            return XMLSerializer<FormWaferDetailInfoParam>.Save(detailInfoParam, ParamFilePath);
        }
        #endregion

        private void btn_loadWafer_Click(object sender, EventArgs e)
        {
            UpdateData(txt_cassetID.Text.Trim(), txt_waferID.Text.Trim(), txt_station.Text.Trim());
        }


        private void FormWaferDetailInfo_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (wfg_FontMap != null)
            {
                wfg_FontMap.Dispose();
            }
          
            if (waferCombineGrid!=null)
            {
                waferCombineGrid.Dispose();
            }
            if (fontMapDataAnalyze!=null)
            {
                fontMapDataAnalyze.Dispose();
            }
            if (formAOIMapOperator!=null)
            {
                formAOIMapOperator.DisposeData();
                formAOIMapOperator.Dispose();

            }
            if (formCombineMapOperator != null)
            {
                formCombineMapOperator.DisposeData();
                formCombineMapOperator.Dispose();

            }
            detailInfoParam.mMapFormatSettingAOI = null;

            if (CanDisposeWafer)
            {
                waferStatue?.ClearChipInfoData();
            }
        }

        private void FormWaferDetailInfo_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Dispose();
        }

        private void btn_openNGImg_Click(object sender, EventArgs e)
        {
            string path = detailInfoParam.InspectResultPath + "\\" + waferStatue.CassetID + "$" + waferStatue.WaferStation + "\\" + waferStatue.WaferID + "\\CryNGImg";
            PublicFuctionMeth.PublicFuctionMeths.OpenFolder(path);
        }

        private void lbx_fuction_DoubleClick(object sender, EventArgs e)
        {
            if (lbx_fuction.SelectedIndex != -1)
            {
                pnl_win.Controls.Clear();
                if (lbx_fuction.SelectedItem.ToString() == FuctionName.检测Map.ToString())
                {
                    if (formAOIMapOperator != null)
                    {
                      
                    }
                    else
                    {
                        formAOIMapOperator = new FormAOIMapOperator( detailInfoParam.InspectResultPath, detailInfoParam.ProductBasePath, detailInfoParam.mMapFormatSettingAOI);
                        formAOIMapOperator.Dock = DockStyle.Fill;
                        formAOIMapOperator.Show();
                    }
                    ReadChipListCol readCol = ReadChipListCols.Find(s => s.fuction == FuctionName.检测Map);
                    if (readCol != null)
                    {
                        if (!readCol.IsReadFinish)
                        {
                            PublicFuctionMeths.ReadChipInfoList(readCol.FilePath, out waferStatue.m_stfinshChipInfo.list_FontChipInfo);
                            readCol.IsReadFinish = true;
                        }
                    }

                    formAOIMapOperator.UpdateMes(waferStatue, waferStatue.m_stfinshChipInfo.list_FontChipInfo);
                    pnl_win.Controls.Add(formAOIMapOperator);
                }
                else if (lbx_fuction.SelectedItem.ToString()==FuctionName.正面Map.ToString())
                {
                    if (fontMapDataAnalyze == null)
                    {
                        fontMapDataAnalyze = new FormMapDataAnalyze(waferStatue.RecipeName, detailInfoParam.ProductBasePath);
                        fontMapDataAnalyze.Dock = DockStyle.Fill;
                        fontMapDataAnalyze.TopLevel = false;
                        fontMapDataAnalyze.FormBorderStyle = FormBorderStyle.None;
                        fontMapDataAnalyze.Show();
                    }
                    ReadChipListCol readCol = ReadChipListCols.Find(s => s.fuction == FuctionName.正面Map);
                    if (readCol != null)
                    {
                        if (!readCol.IsReadFinish)
                        {
                            PublicFuctionMeths.ReadChipInfoList(readCol.FilePath, out waferStatue.m_stfinshChipInfo.list_OriFontChipInfo);
                            readCol.IsReadFinish = true;
                        }
                    }
                    fontMapDataAnalyze.UpDateMes(detailInfoParam.mMapFormatSettingAOI, waferStatue.m_stfinshChipInfo.list_OriFontChipInfo);
                    pnl_win.Controls.Add(fontMapDataAnalyze);
                }
                else if (lbx_fuction.SelectedItem.ToString() == FuctionName.背面Map.ToString())
                {
                    if (fontMapDataAnalyze == null)
                    {
                        fontMapDataAnalyze = new FormMapDataAnalyze(waferStatue.RecipeName, detailInfoParam.ProductBasePath);
                        fontMapDataAnalyze.Dock = DockStyle.Fill;
                        fontMapDataAnalyze.TopLevel = false;
                        fontMapDataAnalyze.FormBorderStyle = FormBorderStyle.None;
                        fontMapDataAnalyze.Show();
                    }
                    ReadChipListCol readCol = ReadChipListCols.Find(s => s.fuction == FuctionName.背面Map);
                    if (readCol != null)
                    {
                        if (!readCol.IsReadFinish)
                        {
                            PublicFuctionMeths.ReadChipInfoList(readCol.FilePath, out waferStatue.m_stfinshChipInfo.list_OriBackChipInfo);
                            readCol.IsReadFinish = true;
                        }
                    }
                    fontMapDataAnalyze.UpDateMes(detailInfoParam.mMapFormatSettingAOI, waferStatue.m_stfinshChipInfo.list_OriBackChipInfo);
                    pnl_win.Controls.Add(fontMapDataAnalyze);
                }
                else if (lbx_fuction.SelectedItem.ToString() == FuctionName.合档OKMap.ToString())
                {
                    if (wfg_FontMap == null)
                    {
                        wfg_FontMap = new WaferGrid();
                        wfg_FontMap.Dock = DockStyle.Fill;
                    }
                    else
                    {
                        wfg_FontMap.SelectedChipChanged = null;
                    }
                    ReadChipListCol readCol = ReadChipListCols.Find(s => s.fuction == FuctionName.合档OKMap);
                    if (readCol != null)
                    {
                        if (!readCol.IsReadFinish)
                        {
                            PublicFuctionMeths.ReadChipInfoList(readCol.FilePath, out waferStatue.m_stfinshChipInfo.list_CombineOKChipInfo);
                            readCol.IsReadFinish = true;
                        }
                    }
                    wfg_FontMap.SetMapConfig(detailInfoParam.mMapFormatSettingCombineOK);
                    wfg_FontMap.UpdateMap(waferStatue.m_stfinshChipInfo.list_CombineOKChipInfo.Cast<ChipInfoBase>().ToList());
                    pnl_win.Controls.Add(wfg_FontMap);
                }
                else if (lbx_fuction.SelectedItem.ToString() == FuctionName.检测瑕疵外扩Map.ToString())
                {
                    if (wfg_FontMap == null)
                    {
                        wfg_FontMap = new WaferGrid();
                        wfg_FontMap.Dock = DockStyle.Fill;
                    }
                    else
                    {
                        wfg_FontMap.SelectedChipChanged = null;
                    }
                    ReadChipListCol readCol = ReadChipListCols.Find(s => s.fuction == FuctionName.检测瑕疵外扩Map);
                    if (readCol != null)
                    {
                        if (!readCol.IsReadFinish)
                        {
                            PublicFuctionMeths.ReadChipInfoList(readCol.FilePath, out waferStatue.m_stfinshChipInfo.list_FontChipExpandInfo);
                            readCol.IsReadFinish = true;
                        }
                    }
                    wfg_FontMap.SetMapConfig(detailInfoParam.mMapFormatSettingAOI);
                    wfg_FontMap.UpdateMap(waferStatue.m_stfinshChipInfo.list_FontChipExpandInfo.Cast<ChipInfoBase>().ToList());
                    pnl_win.Controls.Add(wfg_FontMap);
                }
                else if (lbx_fuction.SelectedItem.ToString() == FuctionName.合档StateMap.ToString())
                {
                    //if (wfg_FontMap == null)
                    //{
                    //    wfg_FontMap = new WaferGrid();
                    //    wfg_FontMap.Dock = DockStyle.Fill;
                    //}
                    //else
                    //{
                    //    wfg_FontMap.SelectedChipChanged = null;
                    //}
                    //ReadChipListCol readCol = ReadChipListCols.Find(s => s.fuction == FuctionName.合档StateMap);
                    //if (readCol != null)
                    //{
                    //    if (!readCol.IsReadFinish)
                    //    {
                    //        PublicFuctionMeths.ReadChipInfoList(readCol.FilePath, out waferStatue.m_stfinshChipInfo.list_CombineStateChipInfo);
                    //        readCol.IsReadFinish = true;
                    //    }
                    //}
                    //wfg_FontMap.SetMapConfig(detailInfoParam.mMapFormatSettingCombineOK);
                    //wfg_FontMap.UpdateMap(waferStatue.m_stfinshChipInfo.list_CombineStateChipInfo.Cast<ChipInfoBase>().ToList());
                    //pnl_win.Controls.Add(wfg_FontMap);


                    if (formCombineMapOperator != null)
                    {

                    }
                    else
                    {
                        formCombineMapOperator = new FormAOIMapOperator(detailInfoParam.InspectResultPath, detailInfoParam.ProductBasePath, detailInfoParam.mMapFormatSettingAOI);
                        formCombineMapOperator.Dock = DockStyle.Fill;
                        formCombineMapOperator.Show();
                    }
                    ReadChipListCol readCol = ReadChipListCols.Find(s => s.fuction == FuctionName.合档StateMap);
                    if (readCol != null)
                    {
                        if (!readCol.IsReadFinish)
                        {
                            PublicFuctionMeths.ReadChipInfoList(readCol.FilePath, out waferStatue.m_stfinshChipInfo.list_CombineStateChipInfo);
                            readCol.IsReadFinish = true;
                        }
                    }

                    formCombineMapOperator.UpdateMes(waferStatue, waferStatue.m_stfinshChipInfo.list_CombineStateChipInfo);
                    pnl_win.Controls.Add(formCombineMapOperator);

                }
                else if (lbx_fuction.SelectedItem.ToString() == FuctionName.来源档Map.ToString())
                {
                    if (wfg_FontMap == null)
                    {
                        wfg_FontMap = new WaferGrid();
                        wfg_FontMap.Dock = DockStyle.Fill;
                    }
                    else
                    {
                        wfg_FontMap.SelectedChipChanged = null;
                    }
                    ReadChipListCol readCol = ReadChipListCols.Find(s => s.fuction == FuctionName.来源档Map);
                    if (readCol != null)
                    {
                        if (!readCol.IsReadFinish)
                        {
                            PublicFuctionMeths.ReadChipInfoList(readCol.FilePath, out waferStatue.m_stfinshChipInfo.list_OriChipInfo);
                            readCol.IsReadFinish = true;
                        }
                    }
                    wfg_FontMap.SetMapConfig(detailInfoParam.mMapFormatSettingOri);
                    wfg_FontMap.UpdateMap(waferStatue.m_stfinshChipInfo.list_OriChipInfo.Cast<ChipInfoBase>().ToList());
                    pnl_win.Controls.Add(wfg_FontMap);
                }
                else if (lbx_fuction.SelectedItem.ToString() == FuctionName.合档离散Map.ToString())
                {
                    if (wfg_FontMap == null)
                    {
                        wfg_FontMap = new WaferGrid();
                        wfg_FontMap.Dock = DockStyle.Fill;
                    }
                    else
                    {
                        wfg_FontMap.SelectedChipChanged = null;
                    }
                    ReadChipListCol readCol = ReadChipListCols.Find(s => s.fuction == FuctionName.合档离散Map);
                    if (readCol != null)
                    {
                        if (!readCol.IsReadFinish)
                        {
                            PublicFuctionMeths.ReadChipInfoList(readCol.FilePath, out waferStatue.m_stfinshChipInfo.list_CombineOKFilerChipInfp);
                            readCol.IsReadFinish = true;
                        }
                    }
                    wfg_FontMap.SetMapConfig(detailInfoParam.mMapFormatSettingCombine);
                    wfg_FontMap.UpdateMap(waferStatue.m_stfinshChipInfo.list_CombineOKFilerChipInfp.Cast<ChipInfoBase>().ToList());
                    pnl_win.Controls.Add(wfg_FontMap);
                }
                else if (lbx_fuction.SelectedItem.ToString() == FuctionName.合档输出结果Map.ToString())
                {
                    if (wfg_FontMap == null)
                    {
                        wfg_FontMap = new WaferGrid();
                        wfg_FontMap.Dock = DockStyle.Fill;
                    }
                    else
                    {
                        wfg_FontMap.SelectedChipChanged = null;
                    }
                    ReadChipListCol readCol = ReadChipListCols.Find(s => s.fuction == FuctionName.合档输出结果Map);
                    if (readCol != null)
                    {
                        if (!readCol.IsReadFinish)
                        {
                            PublicFuctionMeths.ReadChipInfoList(readCol.FilePath, out waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo);
                            readCol.IsReadFinish = true;
                        }
                    }
                    wfg_FontMap.SetMapConfig(detailInfoParam.mMapFormatSettingCombine);
                    wfg_FontMap.UpdateMap(waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo.Cast<ChipInfoBase>().ToList());
                    pnl_win.Controls.Add(wfg_FontMap);
                }
                else if (lbx_fuction.SelectedItem.ToString().Contains("子项合档"))
                {
                    string name = lbx_fuction.SelectedItem.ToString().Split(':').Last();
                    ReadItemChipListCol readCol = ReadItemChipListCols.Find(s => s.Name == lbx_fuction.SelectedItem.ToString());
                    OutReportManager.ChipInfosCombineData data = waferStatue.m_stfinshChipInfo.chipInfosCombineDatas.FirstOrDefault(s => s.Name == name);
                    int index = waferStatue.m_stfinshChipInfo.chipInfosCombineDatas.IndexOf(data);
                    MapSettingColItem mapSettingColItem = detailInfoParam.GetMapSetColItem(index);
                    if (waferCombineGrid == null)
                    {
                        waferCombineGrid = new WaferCombineGrid(mapSettingColItem.mMapFormatSettingMain, mapSettingColItem.mMapFormatSettingSub, mapSettingColItem.mMapFormatSettingResult, mapSettingColItem.mMapFormatSettingState);
                        waferCombineGrid.Dock = DockStyle.Fill;
                        waferCombineGrid.Show();
                    }
                    else
                    {
                        waferCombineGrid.SetMapConfig(mapSettingColItem.mMapFormatSettingMain, mapSettingColItem.mMapFormatSettingSub, mapSettingColItem.mMapFormatSettingResult, mapSettingColItem.mMapFormatSettingState);
                    }
                    if (readCol != null&&data!=null)
                    {
                        if (!readCol.IsReadFinish)
                        {
                            PublicFuctionMeths.ReadChipInfoList(readCol.MainFilePath, out data.list_MainChipInfo);
                            PublicFuctionMeths.ReadChipInfoList(readCol.SubFilePath, out data.list_SubChipInfo);
                            PublicFuctionMeths.ReadChipInfoList(readCol.StateFilePath, out data.list_ChipCombineStatue);
                            PublicFuctionMeths.ReadChipInfoList(readCol.ResultFilePath, out data.list_ChipCombineOK);
                            readCol.IsReadFinish = true;
                        }

                        data.list_RotateSubChipInfo = AngleRotate.AngRotate((RotateType)data.RotateType, data.list_SubChipInfo);
                        waferCombineGrid.SetMap(data.list_MainChipInfo.Cast<ChipInfoBase>().ToList(),
                                              data.list_RotateSubChipInfo.Cast<ChipInfoBase>().ToList(),
                                            data.list_ChipCombineStatue.Cast<ChipInfoBase>().ToList(),
                                            data.list_ChipCombineOK.Cast<ChipInfoBase>().ToList());
                        waferCombineGrid.SetMaskArea(data.MarkArea);
                    }
                    pnl_win.Controls.Add(waferCombineGrid);
                }
                else if (lbx_fuction.SelectedItem.ToString() == FuctionName.调试信息.ToString())
                {
                    if (formDebugInfo==null)
                    {
                        formDebugInfo = new FormDebugInfo();
                        formDebugInfo.Dock = DockStyle.Fill;
                        formDebugInfo.Show();
                    }
                    formDebugInfo.UpdateMes(waferStatue.debugParam);
                    pnl_win.Controls.Add(formDebugInfo);

                }
                else if (lbx_fuction.SelectedItem.ToString() == FuctionName.预扫信息.ToString())
                {
                    PrescanPlat.PrescanParam param = PrescanPlat.PrescanParam.LoadParam(waferStatue.RecipeDir);
                    if (param == null)
                    {
                        Log.Error("加载晶圆预扫参数失败," + waferStatue.RecipeDir);

                    }

                    if (formPrescanCheck == null)
                    {
                        formPrescanCheck = new PrescanPlat.FormPrescanCheck();
                        formPrescanCheck.FormBorderStyle = FormBorderStyle.None;
                        formPrescanCheck.Dock = DockStyle.Fill;
                        formPrescanCheck.TopLevel = false;
                        formPrescanCheck.Show();
                    }
                    formPrescanCheck.UpdataData(param,param.globalFindWafer, waferStatue.scanShotMes, waferStatue.shotPoint);
                    pnl_win.Controls.Add(formPrescanCheck);

                }
            }
        }
    }

    public class FormWaferDetailInfoParam
    {
        public string InspectResultPath { get; set; } = "T:\\Data";
        public string ProductBasePath { get; set; } = "C:\\RecipeParam\\Products";


        /// <summary>
        /// 主map图设置数据
        /// </summary>
        public MapFormatSetting mMapFormatSettingAOI { set; get; } = new MapFormatSetting();
        /// <summary>
        /// 辅map图设置数据
        /// </summary>
        public MapFormatSetting mMapFormatSettingBack { set; get; } = new MapFormatSetting();
        /// <summary>
        /// 原始档案map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingOri { set; get; } = new MapFormatSetting();
        /// <summary>
        /// 合档map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingCombine { set; get; } = new MapFormatSetting();
        /// <summary>
        /// 合档map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingCombineState { set; get; } = new MapFormatSetting();
        /// <summary>
        /// 合档map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingCombineOK { set; get; } = new MapFormatSetting();



        /// <summary>
        ///子项合档主Map
        /// </summary>
        public MapFormatSetting mMapFormatSettingItemCombineMain = new MapFormatSetting();
        /// <summary>
        /// 合档map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingItemCombineSub = new MapFormatSetting();
        /// <summary>
        /// 合档状态Map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingItemCombineState = new MapFormatSetting();
        /// <summary>
        /// 合档完成map图设置参数
        /// </summary>
        public MapFormatSetting mMapFormatSettingItemCombineResult = new MapFormatSetting();

        public List<MapSettingColItem> mapSettingColItems = new List<MapSettingColItem>();
        public PublicFuctionMeth.MapSettingColItem GetMapSetColItem(int i)
        {

            while (mapSettingColItems.Count <= i)
            {
                mapSettingColItems.Add(new PublicFuctionMeth.MapSettingColItem());
            }

            return mapSettingColItems[i];
        }

        public void ClearMapFormSetting()
        {
            mMapFormatSettingAOI = null;
            mMapFormatSettingBack = null;
            mMapFormatSettingOri = null;
            mMapFormatSettingCombine = null;
            mMapFormatSettingCombineOK = null;
            mMapFormatSettingItemCombineMain = null;
            mMapFormatSettingItemCombineSub = null;
            mMapFormatSettingItemCombineState = null;
            mMapFormatSettingItemCombineResult = null;
        }
    }
}
