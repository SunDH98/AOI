using DataStructureBase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;

namespace OutLineResultManager
{
    public partial class FormCombineOffsetSet : Form
    {
        public FormCombineOffsetSet(MapFormatSetting mMapFormatSettingMain, MapFormatSetting mMapFormatSettingSub, MapFormatSetting mMapFormatSettingCombine,OutReportManager.ChipInfosCombineData combineChipsData)
        {
            InitializeComponent();
            this.MapFormatSettingMain = mMapFormatSettingMain;
            this.MapFormatSettingSub = mMapFormatSettingSub;
            this.MapFormatSettingCombine = mMapFormatSettingCombine;
            this.CombineChipsData = combineChipsData;

            cbx_manualNoCheckCombine.Checked = combineChipsData.SkipCombineCheck;

            wfg_main.SelectedChipChanged += WaferDetailMainShow;
            wfg_main.SetMapConfig(MapFormatSettingMain);

            wfg_sub.SelectedChipChanged += WaferDetailSubShow;
            wfg_sub.SetMapConfig(MapFormatSettingSub);

            foreach (DataStructure.ChipInfo item in combineChipsData.list_MainChipInfo)
            {
                MainChip.Add(item.Clone());
            }

            SubChip = DataStructure.AngleRotate.AngRotate((DataStructure.RotateType)combineChipsData.RotateType, combineChipsData.list_SubChipInfo);


            WaferMap waferMap = PublicFuctionMeth.WaferMapOp.UpdateWaterMap(MainChip, MapFormatSettingMain);
            wfg_main.SetMapConfig(MapFormatSettingMain);
            wfg_main.UpdateMap(MainChip.Cast<ChipInfoBase>().ToList());

            waferMap = PublicFuctionMeth.WaferMapOp.UpdateWaterMap(SubChip, mMapFormatSettingSub);
            wfg_sub.SetMapConfig(mMapFormatSettingSub);
            wfg_sub.UpdateMap(SubChip.Cast<ChipInfoBase>().ToList());


            nud_offsetRow.Value = combineChipsData.CombineRow;
            nud_offsetCol.Value = combineChipsData.CombineCol;

            nud_offsetRow.ValueChanged += nud_offsetRow_ValueChanged;
            nud_offsetCol.ValueChanged += nud_offserCol_ValueChanged;
        }

        OutReportManager.ChipInfosCombineData CombineChipsData;
        MapFormatSetting MapFormatSettingMain;
        MapFormatSetting MapFormatSettingSub;
        MapFormatSetting MapFormatSettingCombine;

        List<DataStructure.ChipInfo> MainChip = new List<DataStructure.ChipInfo>();
        List<DataStructure.ChipInfo> SubChip = new List<DataStructure.ChipInfo>();


        HalconDotNet.HWindowControl hw_imageForm = new HalconDotNet.HWindowControl();
        HalconDotNet.HObject showImage = new HalconDotNet.HObject();
        private void nud_offsetRow_ValueChanged(object sender, EventArgs e)
        {
            CombineChipsData.SetCombineOffset(Convert.ToInt32(nud_offsetRow.Value.ToString()), Convert.ToInt32(nud_offsetCol.Value.ToString()));
        }

        private void nud_offserCol_ValueChanged(object sender, EventArgs e)
        {
            CombineChipsData.SetCombineOffset(Convert.ToInt32(nud_offsetRow.Value.ToString()), Convert.ToInt32(nud_offsetCol.Value.ToString()));
        }
        private void WaferDetailMainShow(TwoDIndex dIndex)
        {
            if (cbx_setOffset.Checked)
            {
                lbl_mainLocaRow.Text = dIndex.row.ToString();
                lbl_mainLocaCol.Text = dIndex.col.ToString();

                if (lbl_subLocaRow.Text != string.Empty && lbl_subLocaCol.Text != string.Empty)
                {
                    int Row = Convert.ToInt32(lbl_subLocaRow.Text) - Convert.ToInt32(lbl_mainLocaRow.Text);
                    int Col = Convert.ToInt32(lbl_subLocaCol.Text) - Convert.ToInt32(lbl_mainLocaCol.Text);

                    nud_offsetRow.Value = Row;
                    nud_offsetCol.Value = Col;
                    CombineChipsData.SetCombineOffset(Row, Col);
                }
            }
            int row = Convert.ToInt32(nud_offsetRow.Value);
            int col = Convert.ToInt32(nud_offsetCol.Value);
            int searchSize = Convert.ToInt32(nud_searchSize.Value);


            DataStructure.ChipInfo chip1 = MainChip.Find(s => s.m_waferrow == dIndex.row && s.m_wafercol == dIndex.col);
            if (chip1 != null)
            {
                if (rbtn_checkGroup1.Checked)
                {
                    lbl_g1Point1.Text = chip1.m_waferrow + "," + chip1.m_wafercol;
                }
                else if (rbtn_checkGroup2.Checked)
                {
                    lbl_g2Point1.Text = chip1.m_waferrow + "," + chip1.m_wafercol;
                }
            }


            var chip = SubChip.Find(s => s.m_waferrow == (dIndex.row + row) && s.m_wafercol == (dIndex.col + col));
            if (chip != null)
            {
                RegionPoint regionPoint = new RegionPoint() { startCell = new TwoDIndex(chip.m_waferrow - searchSize, chip.m_wafercol - searchSize), endCell = new TwoDIndex(chip.m_waferrow + searchSize, chip.m_wafercol + searchSize) };
                wfg_sub.SetMarkRegion(new List<RegionPoint>() { regionPoint });
                wfg_sub.UpdateMap();


            }



        }
        private void WaferDetailSubShow(TwoDIndex dIndex)
        {
            if (cbx_setOffset.Checked)
            {
                lbl_subLocaRow.Text = dIndex.row.ToString();
                lbl_subLocaCol.Text = dIndex.col.ToString();

                if (lbl_mainLocaRow.Text != string.Empty && lbl_mainLocaCol.Text != string.Empty)
                {
                    int Row = Convert.ToInt32(lbl_subLocaRow.Text) - Convert.ToInt32(lbl_mainLocaRow.Text);
                    int Col = Convert.ToInt32(lbl_subLocaCol.Text) - Convert.ToInt32(lbl_mainLocaCol.Text);

                    nud_offsetRow.Value = Row;
                    nud_offsetCol.Value = Col;
                    CombineChipsData.SetCombineOffset(Row, Col);
                }
            }


            DataStructure.ChipInfo chip = SubChip.Find(s => s.m_waferrow == dIndex.row && s.m_wafercol == dIndex.col);
            if (chip!=null)
            {
                if (rbtn_checkGroup1.Checked)
                {
                    lbl_g1point2.Text = chip.m_waferrow + "," + chip.m_wafercol;
                }
                else if (rbtn_checkGroup2.Checked)
                {
                    lbl_g2Point2.Text = chip.m_waferrow + "," + chip.m_wafercol;
                }
                if (System.IO.File.Exists(chip.ImagePath))
                {
                    string imgdir = chip.ImagePath.Substring(0, chip.ImagePath.LastIndexOf("\\"));
                    string format = chip.ImagePath.Substring(chip.ImagePath.LastIndexOf('.'));
                    if (format == ".raw")
                    {
                        //读图
                        byte[] bytes = null;
                        int nLength = 0;
                        string errMsg = string.Empty;
                        showImage.Dispose();
                        if (ImageConvertCenter.ImageConvertHelper.Instance.ReadBytes(ref bytes, ref nLength, chip.ImagePath, out errMsg))
                        {
                            int itemIndex = 0;
                            int ImgWidth = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(itemIndex).ImgWidth;
                            int ImgHeight = ImageConvertCenter.ImageConvertHelper.Instance.GetParam(itemIndex).ImgHeight;
                            showImage.Dispose();
                            if (!ImageConvertCenter.ImageConvertHelper.Instance.CameraImageConvert(itemIndex, bytes, ImgWidth, ImgHeight, out showImage, out errMsg))
                            {
                                MessageBox.Show(errMsg);
                                return;
                            }
                        }
                        else
                        {
                            MessageBox.Show("读取图片数据失败:" + errMsg);
                            return;
                        }

                        HalconDotNet.HOperatorSet.DispCross(hWindow_main.HalconWindow, chip.m_row_Image, chip.m_col_Image, 150, 0);
                        HalconDotNet.HObject tran;
                        HalconDotNet.HOperatorSet.GenCrossContourXld(out tran, chip.m_row_Image, chip.m_col_Image, 500, 0);
                        hWindow_main.DispImage(showImage);
                        hWindow_main.DispObj(tran);
                        tran.Dispose();
                    }
                }
                else
                {
                    //MessageBox.Show("图像文件不存在:" + chip.ImagePath);
                }
            }
            int row = Convert.ToInt32(nud_offsetRow.Value);
            int col = Convert.ToInt32(nud_offsetCol.Value);
            int searchSize= Convert.ToInt32(nud_searchSize.Value);
            var chip1 = MainChip.Find(s => s.m_waferrow == (dIndex.row - row) && s.m_wafercol == (dIndex.col - col));
            if (chip1 != null)
            {
                RegionPoint regionPoint = new RegionPoint() { startCell = new TwoDIndex(chip1.m_waferrow - searchSize, chip1.m_wafercol - searchSize), endCell = new TwoDIndex(chip1.m_waferrow + searchSize, chip1.m_wafercol + searchSize) };
                wfg_main.SetMarkRegion(new List<RegionPoint>() { regionPoint });
                wfg_main.UpdateMap();
              
            }
        }

        private void btn_calOffset_Click(object sender, EventArgs e)
        {
            int Row = Convert.ToInt32(lbl_subLocaRow.Text) - Convert.ToInt32(lbl_mainLocaRow.Text);
            int Col = Convert.ToInt32(lbl_subLocaCol.Text) - Convert.ToInt32(lbl_mainLocaCol.Text);

            nud_offsetRow.Value = Row;
            nud_offsetCol.Value = Col;
            CombineChipsData.SetCombineOffset(Row, Col);
        }

        private void btn_combine_Click(object sender, EventArgs e)
        {
            CombineChipsData.CombineRow = Convert.ToInt32(nud_offsetRow.Value);
            CombineChipsData.CombineCol = Convert.ToInt32(nud_offsetCol.Value);





            if (CombineChipsData.OutLineCombineTest(CombineChipsData.CombineRow, CombineChipsData.CombineCol))
            {
                string workMes = "";
                if (!CombineChipsData.CombineCheck(out workMes))
                {
                    MessageBox.Show("合档自检失败" + workMes);
                }
                FormCombineStateMap form = new FormCombineStateMap(MapFormatSettingCombine, CombineChipsData);
                form.Show();
            }
        }

   
        private void cbx_manualNoCheckCombine_CheckedChanged(object sender, EventArgs e)
        {
            CombineChipsData.SkipCombineCheck = cbx_manualNoCheckCombine.Checked;
        }

        private void btn_checkDif_Click(object sender, EventArgs e)
        {

            string g1point1Row, g1point1Col, g1point2Row, g1point2Col;
            string g2point1Row, g2point1Col, g2point2Row, g2point2Col;
            string g1point1Mes = lbl_g1Point1.Text;
            string g1point2Mes = lbl_g1point2.Text;
            string g2point1Mes = lbl_g2Point1.Text;
            string g2point2Mes = lbl_g2Point2.Text;
            if (g1point1Mes != string.Empty && g1point2Mes != string.Empty && g2point1Mes != string.Empty && g2point2Mes != string.Empty)
            {
                g1point1Row = g1point1Mes.Split(',').First();
                g1point1Col = g1point1Mes.Split(',').Last();
                g1point2Row = g1point2Mes.Split(',').First();
                g1point2Col = g1point2Mes.Split(',').Last();

                double g1RowDif = Convert.ToInt32(g1point2Row) - Convert.ToInt32(g1point1Row);
                double g1ColDif = Convert.ToInt32(g1point2Col) - Convert.ToInt32(g1point1Col);

                g2point1Row = g2point1Mes.Split(',').First();
                g2point1Col = g2point1Mes.Split(',').Last();
                g2point2Row = g2point2Mes.Split(',').First();
                g2point2Col = g2point2Mes.Split(',').Last();

                double g2RowDif = Convert.ToInt32(g2point2Row) - Convert.ToInt32(g2point1Row);
                double g2ColDif = Convert.ToInt32(g2point2Col) - Convert.ToInt32(g2point1Col);

                lbl_g1DIf.Text = "R:" + g1RowDif + "_C:" + g1ColDif;
                lbl_g2Dif.Text = "R:" + g2RowDif + "_C:" + g2ColDif;
                if (g1RowDif == g2RowDif && g1ColDif == g2ColDif)
                {
                    nud_offsetRow.Value = (decimal)g1RowDif;
                    nud_offsetCol.Value = (decimal)g1ColDif;
                    CombineChipsData.SetCombineOffset(Convert.ToInt32(g1RowDif), Convert.ToInt32(g1ColDif));
                }
                else
                {
                    MessageBox.Show("选择的两组数据偏差值不一致，请检查");
                }


            }
            else
            {
                MessageBox.Show("存在点位未进行选择，无法校验!!");
            }
        }
    }
}
