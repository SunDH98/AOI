using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataStructure;
using WaferDisp;
using DataStructureBase;
using HalconDotNet;
using System.IO;
using PublicFuctionMeth;

namespace InspectDataSummary
{
    public partial class FormAOIMapOperator : UserControl
    {
        public FormAOIMapOperator(string inspectReusltPath, string productBasePath, MapFormatSetting aoiMapSetting = null)
        {
            InitializeComponent();
            InspectResultPath = inspectReusltPath;
            ProductBasePath = productBasePath;
            AOImapSetting = aoiMapSetting;
      
            wfg_AOIMap.SelectedChipChanged += WaferDetailFontShow;
            wfg_AOIMap.SetMapConfig(aoiMapSetting);
        }

        #region 变量
        string InspectResultPath;
        string ProductBasePath;

        MapFormatSetting AOImapSetting;

        List<ChipInfo> AoiChips;
        WaferStatue mWaferStatue;
        InspectionSystem.VisionInspectPlat inspectPlat;
        /// <summary>
        /// 检测测试窗体
        /// </summary>
        InspectionSystem.PlayBackTest InspectTestForm;

        public string CurShowMapDieType { get; set; } = "All";
        public int CurDieTypeRow { get; set; } = 1;

        public int CurDieTypeColumn { get; set; } = 1;
        #endregion

        public void UpdateMes(WaferStatue waferstatue, List<ChipInfo> aoiChips)
        {
            AoiChips = aoiChips;
            mWaferStatue = waferstatue;

            wfg_AOIMap.UpdateMap(aoiChips.Cast<ChipInfoBase>().ToList());

            InspectionSystem.VisionInspectPlat inspectPlat = new InspectionSystem.VisionInspectPlat(ProductBasePath, mWaferStatue.RecipeName, InspectionSystem.InspectPlatType.正检);
            string mes;
            if (!inspectPlat.IsInitFinish(out mes))
            {
                MessageBox.Show("初始化失败:" + mes.ToString());
                inspectPlat.DisposeData();
                return;
            }
            gbx_defectCategory.Controls.Clear();
            List<string> RegionList;
            List<Color> ColorList;
            inspectPlat.GetPlatRegionList(out RegionList, out ColorList);
            RadioButton rbAll = new RadioButton();
            rbAll.Text = "All";
            rbAll.Location = new Point(5, 10);
            rbAll.CheckedChanged += Rb_CheckedChanged;
            gbx_defectCategory.Controls.Add(rbAll);

            int locaX = 5;
            int locaY = 40;
            int step = 20;
            for (int i = 0; i < RegionList.Count; i++)
            {
                RadioButton rb = new RadioButton();
                rb.Text = RegionList[i];
                rb.BackColor = ColorList[i];
                if (locaX > gbx_defectCategory.Height)
                {
                    locaX += 30;
                }
                rb.Location = new Point(locaX, locaY + i * step);
                rb.CheckedChanged += Rb_CheckedChanged;
                gbx_defectCategory.Controls.Add(rb);

                if (i == RegionList.Count-1)
                {
                    RadioButton rbAll1 = new RadioButton();
                    rbAll1.Text = "多合档NG";
                    if (locaX > gbx_defectCategory.Height)
                    {
                        locaX += 30;
                    }
                    rbAll1.BackColor = Color.DarkRed;
                    rbAll1.Location = new Point(locaX, locaY + (i + 1) * step);
                    rbAll1.CheckedChanged += Rb_CheckedChanged;
                    gbx_defectCategory.Controls.Add(rbAll1);
                }

            }
            locaX = 5;
            locaY = 30;
            step = 20;
            gbx_dieType.Controls.Clear();

            RadioButton rbAllDieType = new RadioButton();
            rbAllDieType.Text = "All";
            rbAllDieType.Location = new Point(5, 10);
            rbAllDieType.CheckedChanged += DieTypeChange_CheckedChanged;
            gbx_dieType.Controls.Add(rbAllDieType);

            for (int i = 0; i < aoiChips.First().dieTypeChipCols.Count; i++)
            {
                RadioButton rb = new RadioButton();
                rb.BackColor = Color.FromArgb(aoiChips.First().dieTypeChipCols[i].Color);
                rb.TabIndex = i;
                rb.Text = aoiChips.First().dieTypeChipCols[i].Name;
                rb.BackColor = Color.FromArgb(aoiChips.First().dieTypeChipCols[i].Color);
                if (locaX > gbx_dieType.Height)
                {
                    locaX += 30;
                }
                rb.Location = new Point(locaX, locaY + i * step);
                rb.CheckedChanged += DieTypeChange_CheckedChanged;
                gbx_dieType.Controls.Add(rb);
            }
            inspectPlat.DisposeData();
        }

        private void Rb_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb.Checked)
            {
                string text = rb.Text;
           
                if (text=="All")
                {
                    wfg_AOIMap.UpdateMap(AoiChips.Cast<ChipInfoBase>().ToList());
                }
                else
                {
                    int okColor = Color.DarkSeaGreen.ToArgb();
                    ChipInfo okchip = AoiChips.FirstOrDefault(s => s.m_Bin == 1);
                    if (okchip!=null)
                    {
                        okColor = okchip.NGRegionColor;
                    }
                    List<ChipInfo> chips = new List<ChipInfo>();
                    foreach (ChipInfo item in AoiChips)
                    {
                        ChipInfo chip = item.Clone();
                        foreach (var itemi in item.WaferErrorLocaItem)
                        {
                            if (itemi.Contains(text))
                            {
                                chip.NGRegionColor = rb.BackColor.ToArgb();
                                break;
                            }
                            chip.NGRegionColor = okColor;
                        }
                        chips.Add(chip);
                    }
                    wfg_AOIMap.UpdateMap(chips.Cast<ChipInfoBase>().ToList());
                }
            }
        }
        private void DieTypeChange_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb.Checked)
            {
                string text = rb.Text;
                CurShowMapDieType = text;
                if (text == "All")
                {
                    wfg_AOIMap.UpdateMap(AoiChips.Cast<ChipInfoBase>().ToList());
                }
                else
                {
                    List<ChipInfo> dieChips = new List<ChipInfo>();   
                    foreach (ChipInfo chip in AoiChips)
                    {
                        CurDieTypeColumn = chip.dieTypeChipCols[rb.TabIndex].DieTypeColumnCount;
                        CurDieTypeRow = chip.dieTypeChipCols[rb.TabIndex].DieTypeRowCount;


                        for (int i = 0; i < chip.dieTypeChipCols[rb.TabIndex].Dies.Count; i++)
                        {
                            ChipInfo newchip = chip.dieTypeChipCols[rb.TabIndex].Dies[i].Clone();

                            newchip.m_waferrow = chip.m_waferrow * CurDieTypeRow + chip.dieTypeChipCols[rb.TabIndex].Dies[i].m_waferrow;
                            newchip.m_wafercol = chip.m_wafercol * CurDieTypeColumn + chip.dieTypeChipCols[rb.TabIndex].Dies[i].m_wafercol;

                            dieChips.Add(newchip);
                        }
                      
                    }
                    wfg_AOIMap.UpdateMap(dieChips.Cast<ChipInfoBase>().ToList());
          
                }
            }
        }
        private void WaferDetailFontShow(TwoDIndex dIndex)
        {
            //显示正检图片            
            //获取晶粒信息
            if (!(AoiChips != null && AoiChips.Count > 1))
            {
                return;
            }
            ChipInfo chip = new ChipInfo();
            if (CurShowMapDieType != "All")
            {
                DieTypeChipInfoCol dieTypeCol = AoiChips.First().dieTypeChipCols.Find(s => s.Name == CurShowMapDieType);
                int rowCount = dIndex.row % CurDieTypeRow;

                int columnCount = dIndex.col % CurDieTypeColumn;
                chip = AoiChips.Find(s => s.m_waferrow == rowCount && s.m_wafercol == columnCount);
            }
            else
            {
                chip = AoiChips.Find(s => s.m_waferrow == dIndex.row && s.m_wafercol == dIndex.col);
            }


            if (chip != null)
            {
                txt_errorLocals.Text = chip.WaferErrorLoca;
                txt_errorBin.Text = chip.m_Bin.ToString();

                lbx_inspectErrorLocals.Items.Clear();
                lbx_inspectErrorLocals.Items.AddRange(chip.WaferErrorLocaItem.ToArray());

                HObject cryNGImg;
                if (FindNGCryImg(chip, InspectResultPath + "\\" + mWaferStatue.CassetID + "$" + mWaferStatue.WaferStation + "\\" + mWaferStatue.WaferID + "\\CryNGImg\\", out cryNGImg))
                {
                    hw_defectImage.DispImage(cryNGImg);

                }
                cryNGImg.Dispose();
                List<string> imgPaths = new List<string>();
                if (File.Exists(chip.ImagePath))
                {
                    string imgdir = chip.ImagePath.Substring(0, chip.ImagePath.LastIndexOf("\\"));
                    string format = chip.ImagePath.Substring(chip.ImagePath.LastIndexOf('.'));
                    if (format == ".raw")
                    {
                        for (int i = 0; i < mWaferStatue.LightCount; i++)
                        {
                            string imgPath = imgdir + "\\" + chip.m_RowIndex.ToString() + "_" + chip.m_ColIndex.ToString() + "_" + 0 + "_" + i.ToString() + format;
                            imgPaths.Add(imgPath);
                        }
                    }
                    ShowImageAndRegion(chip, mWaferStatue, imgPaths);
                }
                else
                {
                    Log.Debug("未找到检测原图:" + chip.ImagePath);
                }
            }
        }
        private bool FindNGCryImg(ChipInfo chipInfo, string ImgDir, out HObject Img)
        {
            HOperatorSet.GenEmptyObj(out Img);
            if (Directory.Exists(ImgDir))
            {
                DirectoryInfo cryNGDirInfo = new DirectoryInfo(ImgDir);
                FileInfo[] cryNGFileInfos = cryNGDirInfo.GetFiles("*.jpg");
                int row = (int)chipInfo.m_row_Image;
                int col = (int)chipInfo.m_col_Image;
                foreach (FileInfo item in cryNGFileInfos)
                {
                    string[] mes = item.Name.Split('_');
                    if (chipInfo.m_RowIndex.ToString() == mes[0] && chipInfo.m_ColIndex.ToString() == mes[1])
                    {
                     
                        if (row.ToString() == mes[2] && col.ToString() == mes[3])
                        {
                            Img.Dispose();
                            HOperatorSet.ReadImage(out Img, item.FullName);
                            return true;
                        }
                    }
                }
                return false;
            }
            else
            {
                return false;
            }
        }
        private void ShowImageAndRegion(ChipInfo chipInfo, WaferStatue waferStatue, List<string> imgPaths)
        {
            if (cbx_inspect.Checked)
            {
                if (inspectPlat!=null)
                {
                    inspectPlat.DisposeData();
                }
                inspectPlat = new InspectionSystem.VisionInspectPlat(ProductBasePath, waferStatue.RecipeName, InspectionSystem.InspectPlatType.正检);
                string mes;
                if (!inspectPlat.IsInitFinish(out mes))
                {
                    MessageBox.Show("初始化失败:" + mes.ToString());
                    inspectPlat.DisposeData();
                    return;
                }
                if (InspectTestForm == null || InspectTestForm.IsDisposed)
                {
                    InspectTestForm = new InspectionSystem.PlayBackTest(inspectPlat, imgPaths,null, chipInfo.m_row_Image, chipInfo.m_col_Image, true);
                }
                else
                {
                    InspectTestForm.UpdateInspectObj(inspectPlat, imgPaths, chipInfo.m_row_Image, chipInfo.m_col_Image);
                }
                //InspectionSystem.PlayBackTest InspectTestForm = new InspectionSystem.PlayBackTest(inspectPlat, imgPaths, chipInfo.m_row_Image, chipInfo.m_col_Image, true);
                InspectTestForm.Show();
            }
        }

        public void DisposeData()
        {
            if (InspectTestForm!=null)
            {
                InspectTestForm.Dispose();
            }

            if (inspectPlat != null)
            {
                inspectPlat.DisposeData();
            }
        }
    }
}
