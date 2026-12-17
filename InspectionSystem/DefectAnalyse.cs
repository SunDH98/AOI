using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Inspection_COT;
using HalconDotNet;
using System.Diagnostics;

namespace Inspection_COT
{
    public partial class DefectAnalyse : Form
    {
        public delegate void UpdateInpectItem(Inspection_COT.COTInspectItem inspectItem);

        public event UpdateInpectItem eUpdateInspectItem;

        public DefectAnalyse(Inspection_COT.COTInspectItem inspectItem)
        {
            InitializeComponent();
            this.InspectItem = inspectItem;
            InitJudge();
        }

        private Inspection_COT.COTInspectItem InspectItem;

        private void InitJudge()
        {
            bool Flag;
            int rowIndex;

            DataViewInit(dtgv_darkDefectFilterArea);
            DataViewInit(dtgv_lightDefectFilterArea);

            DataViewInit(dtgv_darkStandScratchLength);
            DataViewInit(dtgv_lightStandScratchLength);

            DataViewInit(dtgv_darkDefectArea);
            DataViewInit(dtgv_lightDefectArea);

            DataViewInit(dtgv_darkDefectAreaRation);
            DataViewInit(dtgv_lightDefectAreaRation);

            DataViewInit(dtgv_darkDefectNum);
            DataViewInit(dtgv_lightDefectNum);

            DataViewInit(dtgv_darkScratchJudge);
            DataViewInit(dtgv_lightScratchJudge);

            DataViewInit(dtgv_darkScratchNum);
            DataViewInit(dtgv_lightScratchNum);

            DataViewInit(DefectBreakLineRationDataView);
            DataViewInit(DefectBreakNumDataView);

            DataViewInit(dtgv_darkCryLackOfArea);
            DataViewInit(dtgv_lightCryLackOfArea);

            DataViewInit(dtgv_darkCryLackOfNum);
            DataViewInit(dtgv_lightCryLackOfNum);

            DataViewInit(dtgv_cryMoreHeight);
            DataViewInit(dtgv_cryMoreWidth);

            for (int i = 0; i < InspectItem.regions.Count; i++)
            {
                Inspection_COT.CartoonRegion inspectRegion = InspectItem.GetRegionItem(InspectItem.regions[i].RegionName);
                if (inspectRegion != null)
                {
                 
                    if (inspectRegion is Inspection_COT.CartoonRegion)
                    {
                        Inspection_COT.CartoonRegion cartoonRegion = inspectRegion as Inspection_COT.CartoonRegion;
                        foreach (var meth in cartoonRegion.InspectMeths)
                        {
                            //if (meth is Inspection_COTNew.InspectMeths.Meth_Threshold)
                            //{
                            //    #region 二值化瑕疵异常数据
                            //    Inspection_COTNew.InspectMeths.Meth_Threshold meth_Threshold = meth as Inspection_COTNew.InspectMeths.Meth_Threshold;
                            //    if (meth_Threshold.baseParam.methType == Inspection_COTNew.InspectMethType.亮瑕疵检测)
                            //    {
                                  
                            //        if ((meth_Threshold.judgeParam.JudgeMode & 0x01) != 0)
                            //        {
                            //            Flag = true;
                            //        }
                            //        else
                            //        {
                            //            Flag = false;
                            //        }
                            //        rowIndex = dtgv_lightDefectFilterArea.Rows.Add(Flag, " 瑕疵滤除大小", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectFilterSizeMin, meth_Threshold.judgeParam.DefectFilterSizeMax, "Pixel");
                            //        dtgv_lightDefectFilterArea.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
                            //        if ((meth_Threshold.judgeParam.JudgeMode & 0x02) != 0)
                            //        {
                            //            Flag = true;
                            //        }
                            //        else
                            //        {
                            //            Flag = false;
                            //        }
                            //        rowIndex = dtgv_lightStandScratchLength.Rows.Add(Flag, "长度滤除大小", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectStandLengthMin, meth_Threshold.judgeParam.DefectStandLengthMax, "Pixel");
                            //        dtgv_lightStandScratchLength.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
                            //        if ((meth_Threshold.judgeParam.JudgeMode & 0x04) != 0)
                            //        {
                            //            Flag = true;
                            //        }
                            //        else
                            //        {
                            //            Flag = false;
                            //        }
                            //        rowIndex = dtgv_lightDefectArea.Rows.Add(Flag, "瑕疵大小", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectMinSize, meth_Threshold.judgeParam.DefectMaxSize, "Pixel");
                            //        dtgv_lightDefectArea.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
                            //        if ((meth_Threshold.judgeParam.JudgeMode & 0x08) != 0)
                            //        {
                            //            Flag = true;
                            //        }
                            //        else
                            //        {
                            //            Flag = false;
                            //        }
                            //        rowIndex = dtgv_lightDefectAreaRation.Rows.Add(Flag, "瑕疵比例大小", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectRatioMin, meth_Threshold.judgeParam.DefectRatioMax, "%");
                            //        dtgv_lightDefectAreaRation.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
                            //        if ((meth_Threshold.judgeParam.JudgeMode & 0x10) != 0)
                            //        {
                            //            Flag = true;
                            //        }
                            //        else
                            //        {
                            //            Flag = false;
                            //        }
                            //        rowIndex = dtgv_lightDefectNum.Rows.Add(Flag, "瑕疵数目", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectNumMin, meth_Threshold.judgeParam.DefectNumMax, "个");
                            //        dtgv_lightDefectNum.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
                            //        if ((meth_Threshold.judgeParam.JudgeMode & 0x20) != 0)
                            //        {
                            //            Flag = true;
                            //        }
                            //        else
                            //        {
                            //            Flag = false;
                            //        }
                            //        rowIndex = dtgv_lightScratchNum.Rows.Add(Flag, "瑕疵长度异常数目", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectLengthNumMin, meth_Threshold.judgeParam.DefectLengthNumMax, "个");
                            //        dtgv_lightScratchNum.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
                            //        if ((meth_Threshold.judgeParam.JudgeMode & 0x40) != 0)
                            //        {
                            //            Flag = true;
                            //        }
                            //        else
                            //        {
                            //            Flag = false;
                            //        }
                            //        rowIndex = dtgv_lightScratchJudge.Rows.Add(Flag, "瑕疵长度严重异常", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_Threshold.judgeParam.DefectSeriousLengthMin, meth_Threshold.judgeParam.DefectSeriousLengthMax, "Pixel");
                            //        dtgv_lightScratchJudge.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
                                 
                            //    }
                            //    #endregion
                            //}
                            //else if (meth is Inspection_COTNew.InspectMeths.Meth_BreakLine)
                            //{
                            //    #region 断线数据设置
                            //    Inspection_COTNew.InspectMeths.Meth_BreakLine meth_BreakLine = meth as Inspection_COTNew.InspectMeths.Meth_BreakLine;
                            
                            //    if ((meth_BreakLine.judgeParam.JudgeMode & 0x01) != 0)
                            //    {
                            //        Flag = true;
                            //    }
                            //    else
                            //    {
                            //        Flag = false;
                            //    }
                            //    rowIndex = DefectBreakLineRationDataView.Rows.Add(Flag, "断线百分比长度", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_BreakLine.judgeParam.LineLengthMin, meth_BreakLine.judgeParam.LineLengthMax, "%");
                            //    DefectBreakLineRationDataView.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
                            //    if ((meth_BreakLine.judgeParam.JudgeMode & 0x02) != 0)
                            //    {
                            //        Flag = true;
                            //    }
                            //    else
                            //    {
                            //        Flag = false;
                            //    }

                            //    rowIndex = DefectBreakNumDataView.Rows.Add(Flag, "断线个数", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_BreakLine.judgeParam.LineBreakPointNumMin, meth_BreakLine.judgeParam.LineBreakPointNumMax, "个");
                            //    DefectBreakNumDataView.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
                            //    #endregion
                            //}
                            //else if (meth is Inspection_COTNew.InspectMeths.Meth_CrystalLackOf)
                            //{
                            //    #region 磊缺数据设置
                            //    Inspection_COTNew.InspectMeths.Meth_CrystalLackOf meth_CrystalLackOf = meth as Inspection_COTNew.InspectMeths.Meth_CrystalLackOf;

                            //    if ((meth_CrystalLackOf.judgeParam.JudgeMode & 0x01) != 0)
                            //    {
                            //        Flag = true;
                            //    }
                            //    else
                            //    {
                            //        Flag = false;
                            //    }
                            //    rowIndex = dtgv_lightCryLackOfArea.Rows.Add(Flag, "磊缺大小", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_CrystalLackOf.judgeParam.CrystalLackOfAreaMin, meth_CrystalLackOf.judgeParam.CrystalLackOfAreaMax, "Pixel");
                            //    dtgv_lightCryLackOfArea.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
                            //    if ((meth_CrystalLackOf.judgeParam.JudgeMode & 0x02) != 0)
                            //    {
                            //        Flag = true;
                            //    }
                            //    else
                            //    {
                            //        Flag = false;
                            //    }
                            //    rowIndex = dtgv_lightCryLackOfNum.Rows.Add(Flag, "磊缺数目", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_CrystalLackOf.judgeParam.CrystalLackOfNumMin, meth_CrystalLackOf.judgeParam.CrystalLackOfNumMax, "个");
                            //    dtgv_lightCryLackOfNum.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;

                            //    #endregion
                            //}
                            //else if (meth is Inspection_COTNew.InspectMeths.Meth_CrystalMore)
                            //{

                            //    #region 多晶数据设置
                            //    Inspection_COTNew.InspectMeths.Meth_CrystalMore meth_CtystalMore = meth as Inspection_COTNew.InspectMeths.Meth_CrystalMore;
                            //    if ((meth_CtystalMore.judgeParam.JudgeMode & 0x01) != 0)
                            //    {
                            //        Flag = true;
                            //    }
                            //    else
                            //    {
                            //        Flag = false;
                            //    }
                            //    rowIndex = dtgv_cryMoreHeight.Rows.Add(Flag, "多晶高度", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_CtystalMore.judgeParam.CryMoreHeightLengthMin, meth_CtystalMore.judgeParam.CryMoreHeightLengthMax, "Pixel");
                            //    dtgv_cryMoreHeight.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
                            //    if ((meth_CtystalMore.judgeParam.JudgeMode & 0x02) != 0)
                            //    {
                            //        Flag = true;
                            //    }
                            //    else
                            //    {
                            //        Flag = false;
                            //    }
                            //    rowIndex = dtgv_cryMoreWidth.Rows.Add(Flag, "多晶宽度", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_CtystalMore.judgeParam.CryMoreWidthLengthMin, meth_CtystalMore.judgeParam.CryMoreWidthLengthMax, "Pixel");
                            //    dtgv_cryMoreWidth.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
                            //    #endregion
                            //}
                        }
                    }
                 
                }
            }
            #region 特殊项
            //for (int i = 0; i < InspectItem.regions.Count; i++)
            //{
            //    Inspection_COTNew.InspectRegion inspectRegion = InspectItem.GetSpecialRegionByIndex(i);
            //    if (inspectRegion!=null)
            //    {
            //        if (inspectRegion is Inspection_COTNew.SpecialRegion)
            //        {
            //            Inspection_COTNew.SpecialRegion specialRegion = inspectRegion as Inspection_COTNew.SpecialRegion;
            //            foreach (var meth in specialRegion.InspectMeths)
            //            {
            //                if (meth is Inspection_COTNew.InspectMeths.Meth_CrystalLackOf)
            //                {
            //                    Inspection_COTNew.InspectMeths.Meth_CrystalLackOf meth_CrystalLackOf = meth as Inspection_COTNew.InspectMeths.Meth_CrystalLackOf;
            //                    if (meth_CrystalLackOf.baseParam.methType == Inspection_COTNew.InspectMethType.亮磊缺检测)
            //                    {
            //                        #region 亮磊缺数据设置
            //                        if ((meth_CrystalLackOf.judgeParam.JudgeMode & 0x01) != 0)
            //                        {
            //                            Flag = true;
            //                        }
            //                        else
            //                        {
            //                            Flag = false;
            //                        }
            //                        rowIndex = dtgv_lightCryLackOfArea.Rows.Add(Flag, "磊缺大小", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_CrystalLackOf.judgeParam.CrystalLackOfAreaMin, meth_CrystalLackOf.judgeParam.CrystalLackOfAreaMax, "Pixel");
            //                        dtgv_lightCryLackOfArea.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
            //                        if ((meth_CrystalLackOf.judgeParam.JudgeMode & 0x02) != 0)
            //                        {
            //                            Flag = true;
            //                        }
            //                        else
            //                        {
            //                            Flag = false;
            //                        }
            //                        rowIndex = dtgv_lightCryLackOfNum.Rows.Add(Flag, "磊缺数目", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_CrystalLackOf.judgeParam.CrystalLackOfNumMin, meth_CrystalLackOf.judgeParam.CrystalLackOfNumMax, "个");
            //                        dtgv_lightCryLackOfNum.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
            //                        #endregion
            //                    }
            //                    else if (meth_CrystalLackOf.baseParam.methType == Inspection_COTNew.InspectMethType.暗磊缺检测)
            //                    {
            //                        #region 暗磊缺数据设置
            //                        if ((meth_CrystalLackOf.judgeParam.JudgeMode & 0x01) != 0)
            //                        {
            //                            Flag = true;
            //                        }
            //                        else
            //                        {
            //                            Flag = false;
            //                        }
            //                        rowIndex = dtgv_darkCryLackOfArea.Rows.Add(Flag, "磊缺大小", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_CrystalLackOf.judgeParam.CrystalLackOfAreaMin, meth_CrystalLackOf.judgeParam.CrystalLackOfAreaMax, "Pixel");
            //                        dtgv_darkCryLackOfArea.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
            //                        if ((meth_CrystalLackOf.judgeParam.JudgeMode & 0x02) != 0)
            //                        {
            //                            Flag = true;
            //                        }
            //                        else
            //                        {
            //                            Flag = false;
            //                        }
            //                        rowIndex = dtgv_darkCryLackOfNum.Rows.Add(Flag, "磊缺数目", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_CrystalLackOf.judgeParam.CrystalLackOfNumMin, meth_CrystalLackOf.judgeParam.CrystalLackOfNumMax, "个");
            //                        dtgv_darkCryLackOfNum.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
            //                        #endregion
            //                    }


            //                }
            //                else if (meth is Inspection_COTNew.InspectMeths.Meth_CrystalMore)
            //                {
            //                    #region 多晶数据设置
            //                    Inspection_COTNew.InspectMeths.Meth_CrystalMore meth_CtystalMore = meth as Inspection_COTNew.InspectMeths.Meth_CrystalMore;
            //                    if ((meth_CtystalMore.judgeParam.JudgeMode & 0x01) != 0)
            //                    {
            //                        Flag = true;
            //                    }
            //                    else
            //                    {
            //                        Flag = false;
            //                    }
            //                    rowIndex = dtgv_cryMoreHeight.Rows.Add(Flag, "多晶高度", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_CtystalMore.judgeParam.CryMoreHeightLengthMin, meth_CtystalMore.judgeParam.CryMoreHeightLengthMax, "Pixel");
            //                    dtgv_cryMoreHeight.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;
            //                    if ((meth_CtystalMore.judgeParam.JudgeMode & 0x02) != 0)
            //                    {
            //                        Flag = true;
            //                    }
            //                    else
            //                    {
            //                        Flag = false;
            //                    }
            //                    rowIndex = dtgv_cryMoreWidth.Rows.Add(Flag, "多晶宽度", inspectRegion.RegionName, meth.GetBaseParam().methType, meth.GetBaseParam().MethName, meth_CtystalMore.judgeParam.CryMoreWidthLengthMin, meth_CtystalMore.judgeParam.CryMoreWidthLengthMax, "Pixel");
            //                    dtgv_cryMoreWidth.Rows[rowIndex].Cells["regionName"].Style.BackColor = inspectRegion.regionParam.RegionColor;

            //                    #endregion
            //                }
            //            }

            //        }
            //    }
             
            //}
            #endregion
            try
            {
                HTuple hv_Width = null, hv_Height = null;
                HObject ho_ColorImg = null;
                HOperatorSet.GenEmptyObj(out ho_ColorImg);
                HOperatorSet.ReadImage(out ho_ColorImg, InspectItem.InspectItemPath + "\\" + "ColorFul.bmp");
                HOperatorSet.GetImageSize(ho_ColorImg, out hv_Width, out hv_Height);
                HOperatorSet.SetPart(hWind_Criterial.HalconWindow, 0, 0, hv_Height - 1, hv_Width - 1);
                HOperatorSet.DispObj(ho_ColorImg, hWind_Criterial.HalconWindow);

                foreach (var item in InspectItem.regions)
                {
                    DataGridViewRow dataGridViewRow = new DataGridViewRow();

                    if (item is Inspection_COT.CartoonRegion)
                    {
                        int index = dtgv_regionMes.Rows.Add(item.RegionName, item.regionParam.RegionStandArea, "Pixel");
                        dtgv_regionMes.Rows[index].Cells[0].Style.BackColor = item.regionParam.RegionColor;
                    }
                }
                InspectItem.SaveParam();

            }
            catch (HalconException HDevExpDefaultException)
            {
                //LogRegister.RegisterLogMessage("判别参数设置到窗体初始化" + HDevExpDefaultException.Message, RegisterMessageType.Error, InspectionFlow.hv_Errorlogpath);
                //Debug.Assert(false, "判别参数设置到窗体出错");
            }
        }


        /// <summary>
        /// 表格设置初始化
        /// </summary>
        private void DataViewInit(DataGridView DataView)
        {
            DataView.RowHeadersVisible = false;
            DataView.AutoGenerateColumns = false;
            DataView.AllowUserToAddRows = false;

            DataView.Columns.Add("tips", "检测条件");
            DataView.Columns.Add("regionName", "区域名称");
            DataView.Columns.Add("methType", "方法类型");
            DataView.Columns.Add("methName", "方法名");
            DataView.Columns.Add("paramMin", "参数Min");
            DataView.Columns.Add("paramMax", "参数Max");
            DataView.Columns.Add("unit", "单位");

            DataGridViewCheckBoxColumn cb = new DataGridViewCheckBoxColumn();
            cb.HeaderText = "开启";
            cb.Name = "use";
            DataView.Columns.Insert(0, cb);

            DataView.Columns[1].ReadOnly = true;
            DataView.Columns[2].ReadOnly = true;
            DataView.Columns[3].ReadOnly = true;
            DataView.Columns[4].ReadOnly = true;
            DataView.Columns[7].ReadOnly = true;

            DataView.Columns[0].Width = 60;
            DataView.Columns[1].Width = 150;
            DataView.Columns[2].Width = 100;
            DataView.Columns[3].Width = 100;
            DataView.Columns[4].Width = 100;
            DataView.Columns[5].Width = 60;
            DataView.Columns[6].Width = 60;
            DataView.Columns[7].Width = 60;
            //DataView.Rows.Add(false, 1, 1, 1);

        }

        /// <summary>
        /// 参数保存
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ParameterSet_Click(object sender, EventArgs e)
        {
            try
            {
                bool Flag;

                #region 瑕疵过滤设置
                foreach (var region in InspectItem.regions)
                {
                    if (region is Inspection_COT.CartoonRegion)
                    {
                        Inspection_COT.CartoonRegion cartoonRegion = region as Inspection_COT.CartoonRegion;
                        foreach (var meth in cartoonRegion.InspectMeths)
                        {
                            //if (meth is Inspection_COTNew.InspectMeths.Meth_Threshold)
                            //{
                            //    #region
                            //    Inspection_COTNew.InspectMeths.Meth_Threshold meth_Threshold = meth as Inspection_COTNew.InspectMeths.Meth_Threshold;

                            //    if (meth_Threshold.baseParam.methType == Inspection_COTNew.InspectMethType.亮瑕疵检测)
                            //    {
                            //        #region 瑕疵过滤设置

                            //        for (int i = 0; i < dtgv_lightDefectFilterArea.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_lightDefectFilterArea.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_lightDefectFilterArea.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_lightDefectFilterArea.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x01) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFFE);
                            //                    meth_Threshold.judgeParam.DefectFilterSizeMin = Convert.ToDouble(dtgv_lightDefectFilterArea.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectFilterSizeMax = Convert.ToDouble(dtgv_lightDefectFilterArea.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion

                            //        #region 瑕疵长度设置
                            //        for (int i = 0; i < dtgv_lightStandScratchLength.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_lightStandScratchLength.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_lightStandScratchLength.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_lightStandScratchLength.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x02) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFFD);
                            //                    meth_Threshold.judgeParam.DefectStandLengthMin = Convert.ToDouble(dtgv_lightStandScratchLength.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectStandLengthMax = Convert.ToDouble(dtgv_lightStandScratchLength.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion

                            //        #region 瑕疵大小设置

                            //        for (int i = 0; i < dtgv_lightDefectArea.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_lightDefectArea.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_lightDefectArea.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_lightDefectArea.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x04) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFFB);
                            //                    meth_Threshold.judgeParam.DefectMinSize = Convert.ToDouble(dtgv_lightDefectArea.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectMaxSize = Convert.ToDouble(dtgv_lightDefectArea.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion

                            //        #region 瑕疵比例大小设置

                            //        for (int i = 0; i < dtgv_lightDefectAreaRation.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_lightDefectAreaRation.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_lightDefectAreaRation.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_lightDefectAreaRation.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x08) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFF7);
                            //                    meth_Threshold.judgeParam.DefectRatioMin = Convert.ToDouble(dtgv_lightDefectAreaRation.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectRatioMax = Convert.ToDouble(dtgv_lightDefectAreaRation.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion

                            //        #region 瑕疵数目设置


                            //        for (int i = 0; i < dtgv_lightDefectNum.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_lightDefectNum.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_lightDefectNum.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_lightDefectNum.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x10) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFEF);
                            //                    meth_Threshold.judgeParam.DefectNumMin = Convert.ToDouble(dtgv_lightDefectNum.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectNumMax = Convert.ToDouble(dtgv_lightDefectNum.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion

                            //        #region 瑕疵长度数目设置
                            //        for (int i = 0; i < dtgv_lightScratchNum.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_lightScratchNum.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_lightScratchNum.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_lightScratchNum.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x20) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFDF);
                            //                    meth_Threshold.judgeParam.DefectLengthNumMin = Convert.ToDouble(dtgv_lightScratchNum.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectLengthNumMax = Convert.ToDouble(dtgv_lightScratchNum.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion

                            //        #region 瑕疵严重长度设置

                            //        for (int i = 0; i < dtgv_lightScratchJudge.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_lightScratchJudge.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_lightScratchJudge.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_lightScratchJudge.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x40) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFBF);
                            //                    meth_Threshold.judgeParam.DefectSeriousLengthMin = Convert.ToDouble(dtgv_lightScratchJudge.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectSeriousLengthMax = Convert.ToDouble(dtgv_lightScratchJudge.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion
                            //    }
                            //    else if (meth_Threshold.baseParam.methType == Inspection_COTNew.InspectMethType.暗瑕疵检测)
                            //    {
                            //        #region 瑕疵过滤设置

                            //        for (int i = 0; i < dtgv_darkDefectFilterArea.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_darkDefectFilterArea.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_darkDefectFilterArea.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_darkDefectFilterArea.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x01) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFFE);
                            //                    meth_Threshold.judgeParam.DefectFilterSizeMin = Convert.ToDouble(dtgv_darkDefectFilterArea.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectFilterSizeMax = Convert.ToDouble(dtgv_darkDefectFilterArea.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }


                            //        #endregion

                            //        #region 瑕疵长度设置
                            //        for (int i = 0; i < dtgv_darkStandScratchLength.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_darkStandScratchLength.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_darkStandScratchLength.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_darkStandScratchLength.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x02) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFFD);
                            //                    meth_Threshold.judgeParam.DefectStandLengthMin = Convert.ToDouble(dtgv_darkStandScratchLength.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectStandLengthMax = Convert.ToDouble(dtgv_darkStandScratchLength.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion

                            //        #region 瑕疵大小设置

                            //        for (int i = 0; i < dtgv_darkDefectArea.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_darkDefectArea.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_darkDefectArea.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_darkDefectArea.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x04) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFFB);
                            //                    meth_Threshold.judgeParam.DefectMinSize = Convert.ToDouble(dtgv_darkDefectArea.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectMaxSize = Convert.ToDouble(dtgv_darkDefectArea.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion

                            //        #region 瑕疵比例大小设置

                            //        for (int i = 0; i < dtgv_darkDefectAreaRation.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_darkDefectAreaRation.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_darkDefectAreaRation.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_darkDefectAreaRation.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x08) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFF7);
                            //                    meth_Threshold.judgeParam.DefectRatioMin = Convert.ToDouble(dtgv_darkDefectAreaRation.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectRatioMax = Convert.ToDouble(dtgv_darkDefectAreaRation.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion

                            //        #region 瑕疵数目设置


                            //        for (int i = 0; i < dtgv_darkDefectNum.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_darkDefectNum.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_darkDefectNum.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_darkDefectNum.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x10) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFEF);
                            //                    meth_Threshold.judgeParam.DefectNumMin = Convert.ToDouble(dtgv_darkDefectNum.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectNumMax = Convert.ToDouble(dtgv_darkDefectNum.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion

                            //        #region 瑕疵长度数目设置
                            //        for (int i = 0; i < dtgv_darkScratchNum.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_darkScratchNum.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_darkScratchNum.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_darkScratchNum.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x20) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFDF);
                            //                    meth_Threshold.judgeParam.DefectLengthNumMin = Convert.ToDouble(dtgv_darkScratchNum.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectLengthNumMax = Convert.ToDouble(dtgv_darkScratchNum.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion

                            //        #region 瑕疵严重长度设置

                            //        for (int i = 0; i < dtgv_darkScratchJudge.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_darkScratchJudge.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_Threshold.baseParam.MethName == dtgv_darkScratchJudge.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_darkScratchJudge.Rows[i].Cells["use"].Value;
                            //                    meth_Threshold.judgeParam.JudgeMode = Flag ? meth_Threshold.judgeParam.JudgeMode | (0x40) : meth_Threshold.judgeParam.JudgeMode & (0x3FFFBF);
                            //                    meth_Threshold.judgeParam.DefectSeriousLengthMin = Convert.ToDouble(dtgv_darkScratchJudge.Rows[i].Cells["paramMin"].Value);
                            //                    meth_Threshold.judgeParam.DefectSeriousLengthMax = Convert.ToDouble(dtgv_darkScratchJudge.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //        #endregion
                            //    }


                            //    #endregion

                            //}
                            //else if (meth is Inspection_COTNew.InspectMeths.Meth_BreakLine)
                            //{
                            //    Inspection_COTNew.InspectMeths.Meth_BreakLine meth_BreakLine = meth as Inspection_COTNew.InspectMeths.Meth_BreakLine;

                            //    for (int i = 0; i < DefectBreakLineRationDataView.Rows.Count; i++)
                            //    {
                            //        if (region.RegionName == DefectBreakLineRationDataView.Rows[i].Cells["regionName"].Value.ToString())
                            //        {
                            //            if (meth_BreakLine.baseParam.MethName == DefectBreakLineRationDataView.Rows[i].Cells["methName"].Value.ToString())
                            //            {
                            //                Flag = (bool)DefectBreakLineRationDataView.Rows[i].Cells["use"].Value;
                            //                meth_BreakLine.judgeParam.JudgeMode = Flag ? meth_BreakLine.judgeParam.JudgeMode | (0x01) : meth_BreakLine.judgeParam.JudgeMode & (0x3FFFFE);
                            //                meth_BreakLine.judgeParam.LineLengthMin = Convert.ToDouble(DefectBreakLineRationDataView.Rows[i].Cells["paramMin"].Value);
                            //                meth_BreakLine.judgeParam.LineLengthMax = Convert.ToDouble(DefectBreakLineRationDataView.Rows[i].Cells["paramMax"].Value);
                            //                break;
                            //            }
                            //        }
                            //    }

                            //    for (int i = 0; i < DefectBreakNumDataView.Rows.Count; i++)
                            //    {
                            //        if (region.RegionName == DefectBreakNumDataView.Rows[i].Cells["regionName"].Value.ToString())
                            //        {
                            //            if (meth_BreakLine.baseParam.MethName == DefectBreakNumDataView.Rows[i].Cells["methName"].Value.ToString())
                            //            {
                            //                Flag = (bool)DefectBreakNumDataView.Rows[i].Cells["use"].Value;
                            //                meth_BreakLine.judgeParam.JudgeMode = Flag ? meth_BreakLine.judgeParam.JudgeMode | (0x02) : meth_BreakLine.judgeParam.JudgeMode & (0x3FFFFD);
                            //                meth_BreakLine.judgeParam.LineBreakPointNumMin = Convert.ToDouble(DefectBreakNumDataView.Rows[i].Cells["paramMin"].Value);
                            //                meth_BreakLine.judgeParam.LineBreakPointNumMax = Convert.ToDouble(DefectBreakNumDataView.Rows[i].Cells["paramMax"].Value);
                            //                break;
                            //            }
                            //        }
                            //    }

                            //}
                            //else if (meth is Inspection_COTNew.InspectMeths.Meth_CrystalMore)
                            //{
                            //    Inspection_COTNew.InspectMeths.Meth_CrystalMore meth_CrystalMore = meth as Inspection_COTNew.InspectMeths.Meth_CrystalMore;
                            //    for (int i = 0; i < dtgv_cryMoreHeight.Rows.Count; i++)
                            //    {
                            //        if (region.RegionName == dtgv_cryMoreHeight.Rows[i].Cells["regionName"].Value.ToString())
                            //        {
                            //            if (meth_CrystalMore.baseParam.MethName == dtgv_cryMoreHeight.Rows[i].Cells["methName"].Value.ToString())
                            //            {
                            //                Flag = (bool)dtgv_cryMoreHeight.Rows[i].Cells["use"].Value;
                            //                meth_CrystalMore.judgeParam.JudgeMode = Flag ? meth_CrystalMore.judgeParam.JudgeMode | (0x01) : meth_CrystalMore.judgeParam.JudgeMode & (0x3FFFFE);
                            //                meth_CrystalMore.judgeParam.CryMoreHeightLengthMin = Convert.ToDouble(dtgv_cryMoreHeight.Rows[i].Cells["paramMin"].Value);
                            //                meth_CrystalMore.judgeParam.CryMoreHeightLengthMax = Convert.ToDouble(dtgv_cryMoreHeight.Rows[i].Cells["paramMax"].Value);
                            //                break;
                            //            }
                            //        }
                            //    }
                            //    for (int i = 0; i < dtgv_cryMoreWidth.Rows.Count; i++)
                            //    {
                            //        if (region.RegionName == dtgv_cryMoreWidth.Rows[i].Cells["regionName"].Value.ToString())
                            //        {
                            //            if (meth_CrystalMore.baseParam.MethName == dtgv_cryMoreHeight.Rows[i].Cells["methName"].Value.ToString())
                            //            {
                            //                Flag = (bool)dtgv_cryMoreWidth.Rows[i].Cells["use"].Value;
                            //                meth_CrystalMore.judgeParam.JudgeMode = Flag ? meth_CrystalMore.judgeParam.JudgeMode | (0x02) : meth_CrystalMore.judgeParam.JudgeMode & (0x3FFFFD);
                            //                meth_CrystalMore.judgeParam.CryMoreWidthLengthMin = Convert.ToDouble(dtgv_cryMoreWidth.Rows[i].Cells["paramMin"].Value);
                            //                meth_CrystalMore.judgeParam.CryMoreWidthLengthMax = Convert.ToDouble(dtgv_cryMoreWidth.Rows[i].Cells["paramMax"].Value);
                            //                break;
                            //            }
                            //        }
                            //    }
                            //}
                            //else if (meth is Inspection_COTNew.InspectMeths.Meth_CrystalLackOf)
                            //{
                            //    Inspection_COTNew.InspectMeths.Meth_CrystalLackOf meth_CrystalLackOf = meth as Inspection_COTNew.InspectMeths.Meth_CrystalLackOf;

                            //    if (meth_CrystalLackOf.baseParam.methType == Inspection_COTNew.InspectMethType.亮磊缺检测)
                            //    {
                            //        for (int i = 0; i < dtgv_lightCryLackOfArea.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_lightCryLackOfArea.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_CrystalLackOf.baseParam.MethName == dtgv_lightCryLackOfArea.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_lightCryLackOfArea.Rows[i].Cells["use"].Value;
                            //                    meth_CrystalLackOf.judgeParam.JudgeMode = Flag ? meth_CrystalLackOf.judgeParam.JudgeMode | (0x01) : meth_CrystalLackOf.judgeParam.JudgeMode & (0x3FFFFE);
                            //                    meth_CrystalLackOf.judgeParam.CrystalLackOfAreaMin = Convert.ToDouble(dtgv_lightCryLackOfArea.Rows[i].Cells["paramMin"].Value);
                            //                    meth_CrystalLackOf.judgeParam.CrystalLackOfAreaMax = Convert.ToDouble(dtgv_lightCryLackOfArea.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }
                            //        for (int i = 0; i < dtgv_darkCryLackOfNum.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_lightCryLackOfNum.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_CrystalLackOf.baseParam.MethName == dtgv_lightCryLackOfNum.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_lightCryLackOfNum.Rows[i].Cells["use"].Value;
                            //                    meth_CrystalLackOf.judgeParam.JudgeMode = Flag ? meth_CrystalLackOf.judgeParam.JudgeMode | (0x02) : meth_CrystalLackOf.judgeParam.JudgeMode & (0x3FFFFD);
                            //                    meth_CrystalLackOf.judgeParam.CrystalLackOfNumMin = Convert.ToDouble(dtgv_lightCryLackOfNum.Rows[i].Cells["paramMin"].Value);
                            //                    meth_CrystalLackOf.judgeParam.CrystalLackOfNumMax = Convert.ToDouble(dtgv_lightCryLackOfNum.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }
                            //    }
                            //    else if (meth_CrystalLackOf.baseParam.methType == Inspection_COTNew.InspectMethType.暗磊缺检测)
                            //    {
                            //        for (int i = 0; i < dtgv_darkCryLackOfArea.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_darkCryLackOfArea.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_CrystalLackOf.baseParam.MethName == dtgv_darkCryLackOfArea.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_darkCryLackOfArea.Rows[i].Cells["use"].Value;
                            //                    meth_CrystalLackOf.judgeParam.JudgeMode = Flag ? meth_CrystalLackOf.judgeParam.JudgeMode | (0x01) : meth_CrystalLackOf.judgeParam.JudgeMode & (0x3FFFFE);
                            //                    meth_CrystalLackOf.judgeParam.CrystalLackOfAreaMin = Convert.ToDouble(dtgv_darkCryLackOfArea.Rows[i].Cells["paramMin"].Value);
                            //                    meth_CrystalLackOf.judgeParam.CrystalLackOfAreaMax = Convert.ToDouble(dtgv_darkCryLackOfArea.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }
                            //        for (int i = 0; i < dtgv_darkCryLackOfNum.Rows.Count; i++)
                            //        {
                            //            if (region.RegionName == dtgv_darkCryLackOfNum.Rows[i].Cells["regionName"].Value.ToString())
                            //            {
                            //                if (meth_CrystalLackOf.baseParam.MethName == dtgv_darkCryLackOfNum.Rows[i].Cells["methName"].Value.ToString())
                            //                {
                            //                    Flag = (bool)dtgv_darkCryLackOfNum.Rows[i].Cells["use"].Value;
                            //                    meth_CrystalLackOf.judgeParam.JudgeMode = Flag ? meth_CrystalLackOf.judgeParam.JudgeMode | (0x02) : meth_CrystalLackOf.judgeParam.JudgeMode & (0x3FFFFD);
                            //                    meth_CrystalLackOf.judgeParam.CrystalLackOfNumMin = Convert.ToDouble(dtgv_darkCryLackOfNum.Rows[i].Cells["paramMin"].Value);
                            //                    meth_CrystalLackOf.judgeParam.CrystalLackOfNumMax = Convert.ToDouble(dtgv_darkCryLackOfNum.Rows[i].Cells["paramMax"].Value);
                            //                    break;
                            //                }
                            //            }
                            //        }

                            //    }


                            //}
                        }
                    }
                }
                #endregion

                InspectItem.SaveParam();
                MessageBox.Show("保存成功");
            
            }
            catch (HalconException HDevExpDefaultException)
            {
                //LogRegister.RegisterLogMessage("判别参数保存到文件" + HDevExpDefaultException.Message, RegisterMessageType.Error, InspectionFlow.hv_Errorlogpath);
                Debug.Assert(false, "判别参数保存到文件出错");
            }
        }

        private void DefectAnalyse_Load(object sender, EventArgs e)
        {

        }

        private void DefectAnalyse_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (eUpdateInspectItem != null)
            {
                eUpdateInspectItem(InspectItem);
            }
         
        }
    }
}
