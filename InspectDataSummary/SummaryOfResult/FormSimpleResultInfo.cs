using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectDataSummary
{
    public partial class FormSimpleResultInfo : UserControl
    {
        public FormSimpleResultInfo()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 更新窗体信息
        /// </summary>
        /// <param name="resultDispInfo"></param>
        public void UpdateInfo(OutReportManager.ResultDispInfo resultDispInfo)
        {
            this.BeginInvoke(new Action(() => {

                try
                {
                    #region 检测总数
                    if (resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.检测总数.ToString()) != null)
                    {
                        lbl_inspectAllNum.Text = resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.检测总数.ToString()).Value.ToString();
                    }
                    else
                    {
                        lbl_inspectAllNum.Text = "NoFound";
                    }
                    #endregion
                    #region 检测OK数
                    if (resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.检测OK数.ToString()) != null)
                    {
                        lbl_inspectOKNum.Text = resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.检测OK数.ToString()).Value.ToString();
                    }
                    else
                    {
                        lbl_inspectOKNum.Text = "NoFound";
                    }
                    #endregion
                    #region 检测NG数
                    if (resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.检测NG数.ToString()) != null)
                    {
                        lbl_inspectNGNum.Text = resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.检测NG数.ToString()).Value.ToString();
                    }
                    else
                    {
                        lbl_inspectNGNum.Text = "NoFound";
                    }
                    #endregion
                    #region 检测良率
                    if (resultDispInfo.publicReportNeedDatas.Find(s=>s.Name== OutReportManager.PublicReportData.检测良率.ToString())!=null)
                    {
                        lbl_rate.Text = resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.检测良率.ToString()).Value.ToString();
                    }
                    else
                    {
                        lbl_rate.Text = "NoFound";
                    }
                    #endregion

                    #region 正检总数
                    if (resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.正面检测总数.ToString()) != null)
                    {
                        lbl_fInspectAllNum.Text = resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.正面检测总数.ToString()).Value.ToString();
                    }
                    else
                    {
                        lbl_fInspectAllNum.Text = "NoFound";
                    }
                    #endregion
                    #region 正检OK数
                    if (resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.正面检测OK数.ToString()) != null)
                    {
                        lbl_fInspectOKNum.Text = resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.正面检测OK数.ToString()).Value.ToString();
                    }
                    else
                    {
                        lbl_fInspectOKNum.Text = "NoFound";
                    }
                    #endregion
                    #region 正检NG数
                    if (resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.正面检测NG数.ToString()) != null)
                    {
                        lbl_fInspectNGNum.Text = resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.正面检测NG数.ToString()).Value.ToString();
                    }
                    else
                    {
                        lbl_fInspectNGNum.Text = "NoFound";
                    }
                    #endregion
                    #region 正检良率
                    if (resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.正检良率.ToString()) != null)
                    {
                        lbl_fRate.Text = resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.正检良率.ToString()).Value.ToString();
                    }
                    else
                    {
                        lbl_fRate.Text = "NoFound";
                    }
                    #endregion

                    #region 背面总数
                    if (resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.背面检测总数.ToString()) != null)
                    {
                        lbl_bInspectAllNum.Text = resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.背面检测总数.ToString()).Value.ToString();
                    }
                    else
                    {
                        lbl_bInspectAllNum.Text = "NoFound";
                    }
                    #endregion
                    #region 背检OK数
                    if (resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.背面检测OK数.ToString()) != null)
                    {
                        lbl_bInspectOKNum.Text = resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.背面检测OK数.ToString()).Value.ToString();
                    }
                    else
                    {
                        lbl_bInspectOKNum.Text = "NoFound";
                    }
                    #endregion
                    #region 背检NG数
                    if (resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.背面检测NG数.ToString()) != null)
                    {
                        lbl_bInspectNGNum.Text = resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.背面检测NG数.ToString()).Value.ToString();
                    }
                    else
                    {
                        lbl_bInspectNGNum.Text = "NoFound";
                    }
                    #endregion
                    #region 背检良率
                    if (resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.背检良率.ToString()) != null)
                    {
                        lbl_bRate.Text = resultDispInfo.publicReportNeedDatas.Find(s => s.Name == OutReportManager.PublicReportData.背检良率.ToString()).Value.ToString();
                    }
                    else
                    {
                        lbl_bRate.Text = "NoFound";
                    }
                    #endregion

                    if (resultDispInfo.ReportDataColType == (int)OutReportManager.OutResultFileHelperParam.ReportDataColType.方法名)
                    {
                        dtgv_AOIData.Rows.Clear();
                        foreach (OutReportManager.InspectDefectInfo item in resultDispInfo.AOIInspectDefectInfos)
                        {
                            if (item.Num > 0)
                            {
                                DataGridViewRow row = dtgv_AOIData.Rows.Cast<DataGridViewRow>().FirstOrDefault(s => s.Cells["colDefectName"].Style.BackColor.ToArgb() == item.RegionColor);
                                if (row != null)
                                {
                                    row.Cells["colDefectNum"].Value = Convert.ToDouble(row.Cells["colDefectNum"].Value.ToString()) + Convert.ToDouble(item.Num);
                                }
                                else
                                {
                                    dtgv_AOIData.Rows.Add(new object[] { item.GetDefectRegionName(), item.Num });
                                    int i = dtgv_AOIData.Rows.GetLastRow(DataGridViewElementStates.Visible);
                                    Color color = Color.FromArgb(item.RegionColor);
                                    dtgv_AOIData.Rows[i].Cells["colDefectName"].Style.BackColor = color;
                                }
                            }
                        }

                        dtgv_combineData.Rows.Clear();

                        foreach (OutReportManager.InspectDefectInfo item in resultDispInfo.CombineInspectDefectInfos)
                        {

                            if (item.Num > 0)
                            {
                                DataGridViewRow row = dtgv_combineData.Rows.Cast<DataGridViewRow>().FirstOrDefault(s => s.Cells["colCombineName"].Style.BackColor.ToArgb() == item.RegionColor);
                                if (row != null)
                                {
                                    row.Cells["colCombineNum"].Value = Convert.ToDouble(row.Cells["colCombineNum"].Value.ToString()) + Convert.ToDouble(item.Num);
                                }
                                else
                                {
                                    dtgv_combineData.Rows.Add(new object[] { item.GetDefectRegionName(), item.Num });
                                    int i = dtgv_combineData.Rows.GetLastRow(DataGridViewElementStates.Visible);
                                    Color color = Color.FromArgb(item.RegionColor);
                                    dtgv_combineData.Rows[i].Cells["colCombineName"].Style.BackColor = color;
                                }
                            }

                        }

                        dtgv_combineFilterData.Rows.Clear();

                        foreach (OutReportManager.InspectDefectInfo item in resultDispInfo.CombineFilterInspectDefectInfos)
                        {

                            if (item.Num > 0)
                            {
                                DataGridViewRow row = dtgv_combineFilterData.Rows.Cast<DataGridViewRow>().FirstOrDefault(s => s.Cells["col_combineFilterName"].Style.BackColor.ToArgb() == item.RegionColor);
                                if (row != null)
                                {
                                    row.Cells["col_combineFilterNum"].Value = Convert.ToDouble(row.Cells["col_combineFilterNum"].Value.ToString()) + Convert.ToDouble(item.Num);
                                }
                                else
                                {
                                    dtgv_combineFilterData.Rows.Add(new object[] { item.GetDefectRegionName(), item.Num });
                                    int i = dtgv_combineFilterData.Rows.GetLastRow(DataGridViewElementStates.Visible);
                                    Color color = Color.FromArgb(item.RegionColor);
                                    dtgv_combineFilterData.Rows[i].Cells["col_combineFilterName"].Style.BackColor = color;
                                }
                            }

                        }
                    }
                    else if (resultDispInfo.ReportDataColType == (int)OutReportManager.OutResultFileHelperParam.ReportDataColType.Bin)
                    {
                        dtgv_AOIData.Rows.Clear();
                        foreach (OutReportManager.InspectDefectInfo item in resultDispInfo.AOIInspectBinInfos)
                        {
                            if (item.Num > 0)
                            {
                                DataGridViewRow row = dtgv_AOIData.Rows.Cast<DataGridViewRow>().FirstOrDefault(s => s.Cells["colDefectName"].Style.BackColor.ToArgb() == item.RegionColor);
                                if (row != null)
                                {
                                    row.Cells["colDefectNum"].Value = Convert.ToDouble(row.Cells["colDefectNum"].Value.ToString()) + Convert.ToDouble(item.Num);
                                }
                                else
                                {
                                    dtgv_AOIData.Rows.Add(new object[] { item.GetDefectName(), item.Num });
                                    int i = dtgv_AOIData.Rows.GetLastRow(DataGridViewElementStates.Visible);
                                    Color color = Color.FromArgb(item.RegionColor);
                                    dtgv_AOIData.Rows[i].Cells["colDefectName"].Style.BackColor = color;
                                }
                            }
                        }

                        dtgv_combineData.Rows.Clear();

                        foreach (OutReportManager.InspectDefectInfo item in resultDispInfo.CombineInspectDefectInfos)
                        {

                            if (item.Num > 0)
                            {
                                DataGridViewRow row = dtgv_combineData.Rows.Cast<DataGridViewRow>().FirstOrDefault(s => s.Cells["colCombineName"].Style.BackColor.ToArgb() == item.RegionColor);
                                if (row != null)
                                {
                                    row.Cells["colCombineNum"].Value = Convert.ToDouble(row.Cells["colCombineNum"].Value.ToString()) + Convert.ToDouble(item.Num);
                                }
                                else
                                {
                                    dtgv_combineData.Rows.Add(new object[] { item.GetDefectName(), item.Num });
                                    int i = dtgv_combineData.Rows.GetLastRow(DataGridViewElementStates.Visible);
                                    Color color = Color.FromArgb(item.RegionColor);
                                    dtgv_combineData.Rows[i].Cells["colCombineName"].Style.BackColor = color;
                                }
                            }

                        }

                        dtgv_combineFilterData.Rows.Clear();

                        foreach (OutReportManager.InspectDefectInfo item in resultDispInfo.CombineFilterInspectDefectInfos)
                        {

                            if (item.Num > 0)
                            {
                                DataGridViewRow row = dtgv_combineFilterData.Rows.Cast<DataGridViewRow>().FirstOrDefault(s => s.Cells["col_combineFilterName"].Style.BackColor.ToArgb() == item.RegionColor);
                                if (row != null)
                                {
                                    row.Cells["col_combineFilterNum"].Value = Convert.ToDouble(row.Cells["col_combineFilterNum"].Value.ToString()) + Convert.ToDouble(item.Num);
                                }
                                else
                                {
                                    dtgv_combineFilterData.Rows.Add(new object[] { item.GetDefectName(), item.Num });
                                    int i = dtgv_combineFilterData.Rows.GetLastRow(DataGridViewElementStates.Visible);
                                    Color color = Color.FromArgb(item.RegionColor);
                                    dtgv_combineFilterData.Rows[i].Cells["col_combineFilterName"].Style.BackColor = color;
                                }
                            }

                        }
                    }
                  
                }
                catch (Exception ex)
                {

                }
            }));
           
        }
    }
}
