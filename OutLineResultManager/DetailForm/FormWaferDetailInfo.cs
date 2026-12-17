using DataStructure;
using DataStructureBase;
using HalconDotNet;
using OutLineResultManager;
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

namespace D_COW
{
   
    public partial class FormWaferDetailInfo : Form
    {
        public FormWaferDetailInfo(WaferStatue waferStatue)
        {
            InitializeComponent();
            this.waferStatue = waferStatue;
            this.Text = waferStatue.WaferID;
            //Init();
            //string ImagePath = saveDirPath + "\\" + waferID + "\\Front\\" + filename + ".hobj";
           // HW.Instance.TcpServer.itcpServer.ImageSavePath;
        }

        public FormWaferDetailInfo(string  waferStatuePath)
        {
            InitializeComponent();
            if (!File.Exists(waferStatuePath))
            {
                MessageBox.Show("未找到改数据文件:" + waferStatuePath);
            }
            waferStatue = XMLSerializer<WaferStatue>.Load(waferStatuePath);
            if (waferStatue != null)
            {
                this.Text = waferStatue.WaferID;
            }
            else
            {
            }
         
            //Init();
            //string ImagePath = saveDirPath + "\\" + waferID + "\\Front\\" + filename + ".hobj";
            // HW.Instance.TcpServer.itcpServer.ImageSavePath;
        }

        OutLineResultHelperParam outLineResultHelperParam;
        /// <summary>
        /// Map类型
        /// </summary>
        public enum eumWaferType
        {
            eumWaferFont,
            eumWaferBack,
            eumWaferAoi,
            eumWaferProbe,
            eumWaferCombine
        }
        /// <summary>
        /// 晶粒数据对象
        /// </summary>
        WaferStatue waferStatue;

        //正面图片列表
        List<HObject> imageListFontTemp = new List<HObject> ();
        //正面图片当前索引
        int FontImgIndex = 0;
        //反面图片列表
        List<HObject> imageListBackTemp = new List<HObject>();
        //反面图片当前索引
        int BackImgIndex = 0;

        private void Init()
        {
            wfg_font.SelectedChipChanged += WaferDetailFontShow;
            //wfg_back.SelectedChipChanged += WaferDetailBackShow;

            wfg_font.SetMapConfig(outLineResultHelperParam.mMapFormatSetting);
            //wfg_back.SetMapConfig(HW.Instance.mMapFormatSettingBack);

            //wfg_aoiforfont.SetMapConfig(HW.Instance.mMapFormatSetting);
            //wfg_aoiforback.SetMapConfig(HW.Instance.mMapFormatSetting);
            //wfg_aoiforaoi.SetMapConfig(HW.Instance.mMapFormatSetting);

            wfg_combineforcombine.SetMapConfig(HW.Instance.mMapFormatSetting);
            wfg_combineforaoi.SetMapConfig(HW.Instance.mMapFormatSetting);
            wfg_combineforprobe.SetMapConfig(HW.Instance.mMapFormatSetting);

            #region 读取正面晶粒列表
            if (waferStatue.m_stfinshChipInfo.list_FontChipInfo != null&& waferStatue.m_stfinshChipInfo.list_FontChipInfo.Count>0)
            {
                PublicFuctionMeths.ChipInfoListToArray(waferStatue.m_stfinshChipInfo.list_FontChipInfo, ref waferStatue.m_stfinshChipInfo.arry_FonrChipInfo);
            }
            else
            {
                if (File.Exists(HW.Instance.TcpServer.itcpServer.ResultPath+"\\"+waferStatue.WaferID+"\\AOIFontChipInfo.csv"))
                {
                    PublicFuctionMeths.ReadChipInfoList(HW.Instance.TcpServer.itcpServer.ResultPath + "\\" + waferStatue.WaferID + "\\AOIFontChipInfo.csv", out waferStatue.m_stfinshChipInfo.list_FontChipInfo);
                    PublicFuctionMeths.ChipInfoListToArray(waferStatue.m_stfinshChipInfo.list_FontChipInfo, ref waferStatue.m_stfinshChipInfo.arry_FonrChipInfo);
                }
            }
            #endregion
            //#region 读取背面晶粒列表
            //if (waferStatue.m_stfinshChipInfo.list_BackChipInfo!=null&& waferStatue.m_stfinshChipInfo.list_BackChipInfo.Count>0)
            //{
            //    PublicFuctionMeths.ChipInfoListToArray(waferStatue.m_stfinshChipInfo.list_BackChipInfo, ref waferStatue.m_stfinshChipInfo.arry_BackChipInfo);
            //}
            //else
            //{
            //    if (File.Exists(HW.Instance.TcpServer.itcpServer.ResultPath + "\\" + waferStatue.WaferID + "\\AOIBackChipInfo.csv"))
            //    {
            //        PublicFuctionMeths.ReadChipInfoList(HW.Instance.TcpServer.itcpServer.ResultPath + "\\" + waferStatue.WaferID + "\\AOIBackChipInfo.csv", out waferStatue.m_stfinshChipInfo.list_BackChipInfo);
            //        PublicFuctionMeths.ChipInfoListToArray(waferStatue.m_stfinshChipInfo.list_BackChipInfo, ref waferStatue.m_stfinshChipInfo.arry_BackChipInfo);
            //    }
            //}
            //#endregion
            #region 读取合档晶粒列表
            if (waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo != null && waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo.Count > 0)
            {
                PublicFuctionMeths.ChipInfoListToArray(waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo, ref waferStatue.m_stfinshChipInfo.arry_FinalCombineChipInfo);
            }
            else
            {
                if (File.Exists(HW.Instance.TcpServer.itcpServer.ResultPath + "\\" + waferStatue.WaferID + "\\AOICombineChipInfo.csv"))
                {
                    PublicFuctionMeths.ReadChipInfoList(HW.Instance.TcpServer.itcpServer.ResultPath + "\\" + waferStatue.WaferID + "\\AOICombineChipInfo.csv", out waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo);
                    PublicFuctionMeths.ChipInfoListToArray(waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo, ref waferStatue.m_stfinshChipInfo.arry_FinalCombineChipInfo);
                }
            }

            #endregion

            #region 生成Map圆饼图
            if (waferStatue.m_stfinshChipInfo.arry_FonrChipInfo != null && waferStatue.m_stfinshChipInfo.arry_FonrChipInfo.Length > 10)
            {
                //生成正检圆饼图，并显示
                WaferMapGen(waferStatue.m_stfinshChipInfo.arry_FonrChipInfo, eumWaferType.eumWaferFont);
            }
            //if (waferStatue.m_stfinshChipInfo.arry_BackChipInfo != null && waferStatue.m_stfinshChipInfo.arry_BackChipInfo.Length > 10)
            //{
            //    //生成背检圆饼图，并显示
            //    WaferMapGen(waferStatue.m_stfinshChipInfo.arry_BackChipInfo, eumWaferType.eumWaferFont);
            //}
            //if (waferStatue.m_stfinshChipInfo.arry_FBCombineChipInfo != null && waferStatue.m_stfinshChipInfo.arry_FBCombineChipInfo.Length > 10)
            //{
            //    //生成正背检AOI圆饼图，并显示
            //    WaferMapGen(waferStatue.m_stfinshChipInfo.arry_FBCombineChipInfo, eumWaferType.eumWaferAoi);
            //}
            if (waferStatue.m_stfinshChipInfo.arry_ProbeChipInfo != null && waferStatue.m_stfinshChipInfo.arry_ProbeChipInfo.Length > 10)
            {
                //生成点测圆饼图，并显示
                WaferMapGen(waferStatue.m_stfinshChipInfo.arry_ProbeChipInfo, eumWaferType.eumWaferProbe);
            }
            if (waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo != null && waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo.Count > 10)
            {
                //生成合档圆饼图，并显示
                WaferMapGen(waferStatue.m_stfinshChipInfo.list_FinalCombineChipInfo, eumWaferType.eumWaferCombine);
            }
            #endregion

            #region 显示窗体初始化
            FontAndBackLightTimeControl();
            #endregion

            ////报表文件
            //if (waferStatue.reports != null)
            //{
            //    TabControl tbc_reports = new TabControl();
            //    tbc_reports.Dock = DockStyle.Fill;
            //    AddReportFile(tbc_reports);
            //    tbp_reportFile.Controls.Add(tbc_reports);
            //}
            ////点测文件
            //if (waferStatue.probeFiles != null)
            //{
            //    TabControl tbc_reports = new TabControl();
            //    tbc_reports.Dock = DockStyle.Fill;
            //    AddProbeFile(tbc_reports);
            //}

            if (waferStatue.OutResultFileDatas!=null)
            {
                TabControl tbc_probeFile = new TabControl();
                tbc_probeFile.Dock = DockStyle.Fill;
                AddProbeFile(tbc_probeFile);
            }

            //信息统计界面
            if (waferStatue.resultDispInfo != null)
            {
                formSimpleResultInfo.UpdateInfo(waferStatue.resultDispInfo);
            }

            AddDebugParam();
        }

        private void AddReportFile(TabControl tbc_reports)
        {
            foreach (var probeOutData in waferStatue.OutResultFileDatas.probeOutDatas)
            {
                foreach (var report in probeOutData.reportOutDatas)
                {
                    TabPage tbp_report = new TabPage();
                    tbp_report.Text = report.ReportOutName;
                    DataGridView dtgv = new DataGridView();
                    dtgv.Dock = DockStyle.Fill;
                    dtgv.Columns.Add("colReportText", "标题");
                    dtgv.Columns.Add("colReportValue", "值");

                    foreach (var item in report.reportItemDatas)
                    {
                        dtgv.Rows.Add(new object[] { item.HeadText, item.Value });
                    }
                    tbp_report.Controls.Add(dtgv);
                    tbc_reports.TabPages.Add(tbp_report);
                }
            }
        }
        private void AddProbeFile(TabControl tbc_reports)
        {
            foreach (var probe in waferStatue.OutResultFileDatas.probeOutDatas)
            {
                TabPage tbp_probe = new TabPage();
                tbp_probe.Text = probe.Name + ":" + probe.ProbeOutName;

                //TableLayoutPanel tblp = new TableLayoutPanel();
                //tblp.RowCount = 2;
                //tblp.Dock = DockStyle.Fill;
                //tblp.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
                //tblp.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

                DataGridView dtgv_probeFileData = new DataGridView();
                dtgv_probeFileData.Dock = DockStyle.Fill;
                dtgv_probeFileData.AutoGenerateColumns = true;
                string[] data;
                foreach (var item in probe.ProbeFileOutData)
                {
                    data = item.Split(',');
                    dtgv_probeFileData.Rows.Add(data);
                }
                #region old
                //if (probe is OutReport.ProbeFile.ComBineProbeFile)
                //{
                //    OutReport.ProbeFile.ComBineProbeFile comBineProbeFile = probe as OutReport.ProbeFile.ComBineProbeFile;
                //    DataGridView dtgv_probeHead = new DataGridView();
                //    dtgv_probeHead.Dock = DockStyle.Fill;
                //    dtgv_probeHead.AutoGenerateColumns = true;
                //    string[] data;
                //    for (int i = 0; i < comBineProbeFile.probeReadParam.DataStartLine; i++)
                //    {
                //        data = comBineProbeFile.ProbeFileOutData[i].Split(',');
                //        dtgv_probeHead.Rows.Add(data);
                //    }
                //    tblp.Controls.Add(dtgv_probeHead, 0, 0);

                //    DataGridView dtgv_probeData = new DataGridView();
                //    dtgv_probeData.Dock = DockStyle.Fill;
                //    dtgv_probeData.AutoGenerateColumns = true;
                //    for (int i = comBineProbeFile.probeReadParam.DataStartLine; i < comBineProbeFile.ProbeFileOutData.Count; i++)
                //    {
                //        data = comBineProbeFile.ProbeFileOutData[i].Split(',');
                //        dtgv_probeData.Rows.Add(data);
                //    }
                //    tblp.Controls.Add(dtgv_probeData, 0, 1);

                //    tbp_probe.Controls.Add(tblp);
                //    tbc_reports.TabPages.Add(tbp_probe);

                //}
                //else if (probe is OutReport.ProbeFile.NoCombineProbeFile)
                //{
                //    OutReport.ProbeFile.NoCombineProbeFile noCombineProbeFile = probe as OutReport.ProbeFile.NoCombineProbeFile;
                //    DataGridView dtgv_probeHead = new DataGridView();
                //    dtgv_probeHead.Dock = DockStyle.Fill;
                //    dtgv_probeHead.AutoGenerateColumns = true;
                //    foreach (var item in noCombineProbeFile.fontDataItemCols)
                //    {
                //        dtgv_probeHead.Rows.Add(item.HeadText, item.Value);
                //    }
                //    tblp.Controls.Add(dtgv_probeHead, 0, 0);

                //    DataGridView dtgv_probeData = new DataGridView();
                //    dtgv_probeData.Dock = DockStyle.Fill;
                //    dtgv_probeData.AutoGenerateColumns = true;

                //    for (int i = 0; i < noCombineProbeFile.ProbeDataToOut.Count; i++)
                //    {
                //        dtgv_probeData.Rows.Add(noCombineProbeFile.ProbeDataToOut[i].Split(','));
                //    }
                //    tblp.Controls.Add(dtgv_probeData, 0, 1);
                //    tbp_probe.Controls.Add(tblp);
                //    tbc_reports.TabPages.Add(tbp_probe);
                //}
                #endregion
                tbp_probe.Controls.Add(dtgv_probeFileData);
                tbc_reports.TabPages.Add(tbp_reportFile);
            }
            tbp_probeFile.Controls.Add(tbc_reports);
        }

        private void AddDebugParam()
        {
            lbx_imageSendInfo.Items.Clear();
            foreach (var item in waferStatue.debugParam.ImageFileInfoSendList)
            {
                lbx_imageSendInfo.Items.Add(item);
            }
            lbx_unKnowData.Items.Clear();
            foreach (var item in waferStatue.debugParam.UnKnowRecData)
            {
                lbx_unKnowData.Items.Add(item);
            }
            lbx_noSendData.Items.Clear();
            foreach (var item in waferStatue.ImageFileInfoList)
            {
                lbx_noSendData.Items.Add(item);
            }
            txt_numToSend.Text = waferStatue.debugParam.SendImgNum.ToString();
            txt_sendNum.Text = waferStatue.debugParam.SendTimes.ToString();

            foreach (var item in waferStatue.debugParam.slaveColDatas)
            {
                TabPage tbp_slave = new TabPage();

                tbp_slave.Text = item.ClientName;
                FormSlaveDataCol obj = new FormSlaveDataCol(item);
                obj.TopLevel = false;
                obj.Dock = DockStyle.Fill;
                tbp_slave.Controls.Add(obj);
                obj.Show();
                tbc_slaveData.TabPages.Add(tbp_slave);

            }

        }

        public void UpdateData(WaferStatue waferStatue)
        {
            this.waferStatue = waferStatue;
            this.Text = waferStatue.WaferID;
            Init ();
        }


        private void WaferDetailFontShow(TwoDIndex dIndex)
        {
            //显示正检图片            
            //获取晶粒信息
            if (!(waferStatue.m_stfinshChipInfo.arry_FonrChipInfo != null && waferStatue.m_stfinshChipInfo.arry_FonrChipInfo.Length > 1))
            {
                return;
            }
            ChipInfo chip = waferStatue.m_stfinshChipInfo.arry_FonrChipInfo[dIndex.row, dIndex.col];
            //清空缓存图片
            foreach (HObject item in imageListFontTemp)
            {
                item.Dispose ();
            }
            imageListFontTemp.Clear ();

            List<string> imgPaths = new List<string> ();
            HObject img;
            if (chip != null && File.Exists (chip.ImagePath))
            {
                string imgdir = chip.ImagePath.Substring (0, chip.ImagePath.LastIndexOf ("\\"));
                for (int i = 0; i < RecipeData.Instance.lightConfig.lightTimes; i++)
                {
                    string imgPath = imgdir + "\\" + chip.m_RowIndex.ToString () + "_" + chip.m_ColIndex.ToString () + "_" + 0 + "_" + i.ToString () + "." + HW.Instance.basicParam.SaveImageFormat;
                    imgPaths.Add (imgPath);
                    HOperatorSet.ReadImage (out img, imgPath);
                    imageListFontTemp.Add (img);
                }
            }
            else
            {
                return;
            }
            if (ckb_fontInspect.Checked)
            {
                Inspection_COW.COWInspectPlat inspectPlat = new Inspection_COW.COWInspectPlat(HW.Instance.RecipeParam.ProductBasePath, HW.Instance.RecipeParam.CurrentProject, Inspection_COW.InspectPlatType.正检);
                string mes;
                if (!inspectPlat.IsInitFinish(out mes))
                {
                    MessageBox.Show("初始化失败:" + mes.ToString());
                    return;
                }

                Inspection_COW.PlayBackTest pl = new Inspection_COW.PlayBackTest(inspectPlat, imgPaths, chip.m_row_Image, chip.m_col_Image);
                pl.ShowDialog();

            }
            int row = chip.m_row_Image;
            int col = chip.m_col_Image;

            int rowdis = RecipeData.Instance.waferParam.ChipRowDis;
            int coldis = RecipeData.Instance.waferParam.ChipColDis;

            HObject reg;
            HOperatorSet.GenRectangle1 (out reg, row - rowdis / 2, col - coldis / 2, row + rowdis / 2, col + coldis / 2);

            ShowImageAndRegion (imageListFontTemp[FontImgIndex], reg);

        }
        private void WaferDetailBackShow(TwoDIndex dIndex)
        {
            //显示背检图片
            //获取晶粒信息
            if (!(waferStatue.m_stfinshChipInfo.arry_BackChipInfo != null && waferStatue.m_stfinshChipInfo.arry_BackChipInfo.Length > 1))
            {
                return;
            }
            ChipInfo chip = waferStatue.m_stfinshChipInfo.arry_BackChipInfo[dIndex.row, dIndex.col];
            //清空缓存图片
            foreach (HObject item in imageListBackTemp)
            {
                item.Dispose ();
            }
            imageListBackTemp.Clear ();

            List<string> imgPaths = new List<string> ();
            HObject img;
            if (chip != null && File.Exists (chip.ImagePath))
            {
                string imgdir = chip.ImagePath.Substring (0, chip.ImagePath.LastIndexOf ("\\"));
                for (int i = 0; i < RecipeData.Instance.lightConfig.lightTimesMeasure; i++)
                {
                    string imgPath = imgdir + "\\" + chip.m_RowIndex.ToString () + "_" + chip.m_ColIndex.ToString () + "_" + 0 + "_" + i.ToString () + "." + HW.Instance.basicParam.SaveImageFormat;
                    imgPaths.Add (imgPath);
                    HOperatorSet.ReadImage (out img, imgPath);
                    imageListBackTemp.Add (img);
                }
            }
            else
            {
                return;
            }

            if (ckb_backInspect.Checked)
            {
                Inspection_COW.COWInspectPlat inspectPlat = new Inspection_COW.COWInspectPlat(HW.Instance.RecipeParam.ProductBasePath, HW.Instance.RecipeParam.CurrentProject, Inspection_COW.InspectPlatType.正检);
                string mes;
                if (!inspectPlat.IsInitFinish(out mes))
                {
                    MessageBox.Show("初始化失败:" + mes.ToString());
                    return;
                }

                Inspection_COW.PlayBackTest pl = new Inspection_COW.PlayBackTest(inspectPlat, imgPaths, chip.m_row_Image, chip.m_col_Image);
                pl.ShowDialog();

            }


            int row = chip.m_row_Image;
            int col = chip.m_col_Image;

            int rowdis = RecipeData.Instance.waferParam.ChipRowDisBack;
            int coldis = RecipeData.Instance.waferParam.ChipColDisBack;

            HObject reg;
            HOperatorSet.GenRectangle1 (out reg, row - rowdis / 2, col - coldis / 2, row + rowdis / 2, col + coldis / 2);

            ShowImageAndRegion (imageListBackTemp[FontImgIndex], reg);


        }
        /// <summary>
        /// 根据输入的点数据和类型生成对应类型的MAP图
        /// </summary>
        /// <param name="chips"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private void WaferMapGen(ChipInfo[,] chips, eumWaferType type)
        {
            this.Invoke(new Action(() =>
            {
                switch (type)
                {
                    case eumWaferType.eumWaferFont:
                        wfg_font.Map = MapParse(chips);
                        wfg_aoiforfont.Map = wfg_font.Map;
                        break;
                    case eumWaferType.eumWaferBack:
                        wfg_back.Map = MapParse(chips);
                        wfg_aoiforback.Map = wfg_back.Map;
                        break;
                    case eumWaferType.eumWaferAoi:
                        wfg_aoiforaoi.Map = MapParse(chips);
                        wfg_combineforaoi.Map = wfg_aoiforaoi.Map;
                        break;
                    case eumWaferType.eumWaferProbe:
                        wfg_combineforprobe.Map = MapParse(chips);
                        break;
                    case eumWaferType.eumWaferCombine:
                        wfg_combineforcombine.Map = MapParse(chips);
                        break;
                    default:
                        wfg_font.Map = MapParse(chips);
                        break;
                }

            }));

            return;
        }
        /// <summary>
        /// 根据输入的点数据和类型生成对应类型的MAP图
        /// </summary>
        /// <param name="listChips"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private void WaferMapGen(List<ChipInfo> chips, eumWaferType type)
        {

            this.Invoke (new Action (() =>
            {
                switch (type)
                {
                    case eumWaferType.eumWaferFont:
                        wfg_font.Map = MapParse (chips);
                        wfg_aoiforfont.Map = wfg_font.Map;
                        break;
                    case eumWaferType.eumWaferBack:
                        wfg_back.Map = MapParse (chips);
                        wfg_aoiforback.Map = wfg_back.Map;
                        break;
                    case eumWaferType.eumWaferAoi:
                        wfg_aoiforaoi.Map = MapParse (chips);
                        wfg_combineforaoi.Map = wfg_aoiforaoi.Map;
                        break;
                    case eumWaferType.eumWaferProbe:
                        wfg_combineforprobe.Map = MapParse (chips);
                        break;
                    case eumWaferType.eumWaferCombine:
                        wfg_combineforcombine.Map = MapParse (chips);
                        break;
                    default:
                        wfg_font.Map = MapParse (chips);
                        break;
                }
            }));
            return ;
        }
        /// <summary>
        /// 根据输入数据生成Map
        /// </summary>
        /// <param name="chips"></param>
        /// <returns></returns>
        private WaferMap MapParse(ChipInfo[ , ] chips)
        {
            WaferMap map = new WaferMap ();
            List<ChipInfo> listChip = new List<ChipInfo> ();
                for (int i = 0; i < chips.GetLength (0); i++)
                {
                    for (int j = 0; j < chips.GetLength (1); j++)
                    {
                        if (chips[i, j] != null)
                        {
                            listChip.Add (chips[i, j]);
                        }
                    }
                }
           map = new WaferMapOp ().UpdateWaterMap (listChip);
           return map;
        }
        /// <summary>
        /// 根据输入数据生成Map
        /// </summary>
        /// <param name="chips"></param>
        /// <returns></returns>
        private WaferMap MapParse(List<ChipInfo> chips)
        {
            WaferMap map = new WaferMap ();
            map = new WaferMapOp ().UpdateWaterMap (chips);
            return map;
        }

        private void ShowImageAndRegion(HObject image, HObject region)
        {
            if(null != image && true == image.IsInitialized())
                hWindow_WaferFont.DispImage (image);

            if (region != null)
            {
                hWindow_WaferFont.DispObj (region);
            }
        }
        private void FontAndBackLightTimeControl()
        {
            //groupBox_FontView.Controls.Clear ();
            //groupBox_BackView.Controls.Clear ();

            int locaX = 10;
            int locaY = 15;

            for (int i = 0; i < HW.Instance.lightConfig.lightTimes; i++)
            {
                RadioButton radioButton = new RadioButton ();
                radioButton.Text = i.ToString ();
                radioButton.Size = new Size (70, 30);
                radioButton.Location = new Point (locaX + radioButton.Width * i, locaY);
                radioButton.TabIndex = i;
                radioButton.CheckedChanged += FontImgChange;
                groupBox_FontView.Controls.Add (radioButton);
            }
            for (int i = 0; i < HW.Instance.lightConfig.lightTimesMeasure; i++)
            {
                RadioButton radioButton = new RadioButton ();
                radioButton.Text = i.ToString ();
                radioButton.Size = new Size (70, 30);
                radioButton.Location = new Point (locaX + radioButton.Width * i, locaY);
                radioButton.CheckedChanged += BackImgChange;
                groupBox_BackView.Controls.Add (radioButton);
            }
        }
        private void FontImgChange(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Checked)
            {
                FontImgIndex = radioButton.TabIndex;
                if (imageListFontTemp.Count >= FontImgIndex)
                {
                    hWindow_WaferFont.DispImage (imageListFontTemp[FontImgIndex]);
                }
            }
        }
        private void BackImgChange(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;
            if (radioButton.Checked)
            {
                BackImgIndex = radioButton.TabIndex;
                if (imageListBackTemp.Count >= BackImgIndex)
                {
                    hWindow_WaferBack.DispImage (imageListBackTemp[BackImgIndex]);
                }
            }
        }

        private void FormWaferDetailInfo_Load(object sender, EventArgs e)
        {
            if (waferStatue!=null)
            {
                Init();
            }
            else
            {
                this.Close();
            }
        }
    }
}
