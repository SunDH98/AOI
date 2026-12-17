using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormCryResultShow : UserControl
    {
        public FormCryResultShow()
        {
            InitializeComponent();
        }
        public class InspectResultMesCol
        {
            #region 变量
            public BindingList<InspectMeths.DefectBreakInspectedInfo> DefectBreakInspectInfo = new BindingList<InspectMeths.DefectBreakInspectedInfo>();
            public BindingList<InspectMeths.BreakLineInspectedInfo> BreakLineInspectInfo = new BindingList<InspectMeths.BreakLineInspectedInfo>();
            public BindingList<InspectMeths.CryCrackCryInspectedInfo> CryCrackInspectInfo = new BindingList<InspectMeths.CryCrackCryInspectedInfo>();
            public BindingList<InspectMeths.MeasureCryInspectedInfo> MeasureCryInspectedInfo = new BindingList<InspectMeths.MeasureCryInspectedInfo>();
            public BindingList<InspectMeths.ThresholdCryInspectedInfo> ThresholdCryInspectedInfo = new BindingList<InspectMeths.ThresholdCryInspectedInfo>();
            //public BindingList<InspectMeths.RoughnessCryInspectedInfo> RoughnessCryInspectedInfo = new BindingList<InspectMeths.RoughnessCryInspectedInfo>();
            public BindingList<InspectMeths.RegionCompleteInspectedInfo> RegionCompleteInspectedInfo = new BindingList<InspectMeths.RegionCompleteInspectedInfo>();
            public BindingList<InspectMeths.MarginCheckCryInspectedInfo> MarginCheckCryInspectedInfo = new BindingList<InspectMeths.MarginCheckCryInspectedInfo>();
            //public BindingList<InspectMeths.LineThresholdCryInspectedInfo> LineThresholdCryInspectedInfo = new BindingList<InspectMeths.LineThresholdCryInspectedInfo>();
            public BindingList<InspectMeths.FitLCCryInspectedInfo> FitLCCryInspectedInfo = new BindingList<InspectMeths.FitLCCryInspectedInfo>();
            public BindingList<InspectMeths.EdgeSizeCryInspectedInfo> EdgeSizeCryInspectedInfo = new BindingList<InspectMeths.EdgeSizeCryInspectedInfo>();
            public BindingList<InspectMeths.DeepDefectCheckInspectedInfo> DeepDefectCheckInspectedInfo = new BindingList<InspectMeths.DeepDefectCheckInspectedInfo>();
            public BindingList<InspectMeths.CryMoreInspectedInfo> CryMoreInspectedInfo = new BindingList<InspectMeths.CryMoreInspectedInfo>();
            public BindingList<InspectMeths.CryLackOfThresInspectedInfo> CryLackOfThresInspectedInfo = new BindingList<InspectMeths.CryLackOfThresInspectedInfo>();
            public BindingList<InspectMeths.ColorDiffInspectedInfo> ColorDiffInspectedInfo = new BindingList<InspectMeths.ColorDiffInspectedInfo>();
            //public BindingList<InspectMeths.CircleRingCryInspectedInfo> CircleRingCryInspectedInfo = new BindingList<InspectMeths.CircleRingCryInspectedInfo>();
            public BindingList<InspectMeths.ChipOffsetCryInspectedInfo> ChipOffsetCryInspectedInfo = new BindingList<InspectMeths.ChipOffsetCryInspectedInfo>();
            //public BindingList<InspectMeths.GrainoutburshCryInspectedInfo> GrainoutburshCryInspectedInfo = new BindingList<InspectMeths.GrainoutburshCryInspectedInfo>();
            //public BindingList<InspectMeths.AfterTheSplitCutCryInspectedInfo> AfterTheSplitCutCryInspectedInfo = new BindingList<InspectMeths.AfterTheSplitCutCryInspectedInfo>();
            public BindingList<InspectMeths.AreaClosureInspectedInfo> areaClosureInspectedInfo = new BindingList<InspectMeths.AreaClosureInspectedInfo>();

            #endregion

            public void SetDataViewSource(DataGridView data, InspectMethType type)
            {
                switch (type)
                {
                    case InspectMethType.瑕疵断开检测:
                        {
                            data.DataSource = DefectBreakInspectInfo;
                            break;
                        }
                    case InspectMethType.断线检测:
                        {
                            data.DataSource = BreakLineInspectInfo;
                            break;
                        }
                    case InspectMethType.阈值瑕疵检测:
                        {
                            data.DataSource = ThresholdCryInspectedInfo;
                            break;
                        }
                    case InspectMethType.阈值磊缺检测:
                        {
                            data.DataSource = CryLackOfThresInspectedInfo;
                            break;
                        }
                    case InspectMethType.多晶检测:
                        {
                            data.DataSource = CryMoreInspectedInfo;
                            break;
                        }
                    case InspectMethType.检测区域分割:
                        break;
                    case InspectMethType.完整性检测:
                        {
                            data.DataSource = RegionCompleteInspectedInfo;
                            break;
                        }
                    case InspectMethType.色差检测:
                        {
                            data.DataSource = ColorDiffInspectedInfo;
                            break;
                        }
                    //case InspectMethType.线状区域检测:
                    //    {
                    //        data.DataSource = LineThresholdCryInspectedInfo;
                    //        break;
                    //    }
                    case InspectMethType.大小边检测:
                        {
                            data.DataSource = EdgeSizeCryInspectedInfo;
                            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                            col.Name = "EdgeItemRation";
                            col.HeaderText = "子项边缘比";
                            data.Columns.Add(col);
                            break;
                        }
                    //case InspectMethType.环检测:
                    //    {
                    //        data.DataSource = CircleRingCryInspectedInfo;
                    //        break;
                    //    }
                    case InspectMethType.崩边检测:
                        {
                            data.DataSource = CryCrackInspectInfo;
                            break;
                        }
                    case InspectMethType.测量检测:
                        {
                            data.DataSource = MeasureCryInspectedInfo;
                            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                            col.Name = "MeasureDist";
                            col.HeaderText = "测量距离";
                            data.Columns.Add(col);
                            break;
                        }
                    case InspectMethType.拟合线圆环检测:
                        {
                            data.DataSource = FitLCCryInspectedInfo;
                            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                            col.Name = "CircleRa";
                            col.HeaderText = "结果差异";
                            data.Columns.Add(col);
                            break;
                        }
                    case InspectMethType.晶粒偏移检测:
                        {
                            data.DataSource = ChipOffsetCryInspectedInfo;
                            break;
                        }
                    case InspectMethType.深度AI瑕疵检测:
                        {
                            data.DataSource = DeepDefectCheckInspectedInfo;
                            break;
                        }
                    case InspectMethType.边缘检测:
                        {
                            data.DataSource = MarginCheckCryInspectedInfo;
                            break;
                        }
                    //case InspectMethType.晶粒完整性检测:
                    //    {
                    //        data.DataSource = GrainoutburshCryInspectedInfo;
                    //        break;
                    //    }
                    //case InspectMethType.表面粗糙检测:
                    //    {
                    //        data.DataSource = RoughnessCryInspectedInfo;
                    //        DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                    //        col.Name = "ItemDefectNum";
                    //        col.HeaderText = "单项数量";
                    //        data.Columns.Add(col);
                    //        DataGridViewTextBoxColumn col1 = new DataGridViewTextBoxColumn();
                    //        col1.Name = "ItemDefectCompactness";
                    //        col1.HeaderText = "单项密集度";
                    //        data.Columns.Add(col1);
                    //        break;
                    //    }
                    //case InspectMethType.划裂后切割道检测:
                    //    {
                    //        data.DataSource = AfterTheSplitCutCryInspectedInfo;
                    //        break;
                    //    }
                    case InspectMethType.区域闭合检测:
                        {
                            data.DataSource = areaClosureInspectedInfo;
                            break;
                        }
                    default:
                        break;
                }
                return;    
            }

            public void AddData(InspectMeths.CryInspectedInfo info, InspectMethType type)
            {
                switch (type)
                {
                    case InspectMethType.瑕疵断开检测:
                        {
                            DefectBreakInspectInfo.Add(info as InspectMeths.DefectBreakInspectedInfo);
                            break;
                        }
                    case InspectMethType.断线检测:
                        {
                            BreakLineInspectInfo.Add(info as InspectMeths.BreakLineInspectedInfo);
                            break;
                        }
                    case InspectMethType.阈值瑕疵检测:
                        {
                            ThresholdCryInspectedInfo.Add(info as InspectMeths.ThresholdCryInspectedInfo);
                            break;
                        }
                    case InspectMethType.阈值磊缺检测:
                        {
                            CryLackOfThresInspectedInfo.Add(info as InspectMeths.CryLackOfThresInspectedInfo);
                            break;
                        }
                    case InspectMethType.多晶检测:
                        {
                            CryMoreInspectedInfo.Add(info as InspectMeths.CryMoreInspectedInfo);
                            break;
                        }
                    case InspectMethType.检测区域分割:
                        break;
                    case InspectMethType.完整性检测:
                        {
                            RegionCompleteInspectedInfo.Add(info as InspectMeths.RegionCompleteInspectedInfo);
                            break;
                        }
                    case InspectMethType.色差检测:
                        {
                            ColorDiffInspectedInfo.Add(info as InspectMeths.ColorDiffInspectedInfo);
                            break;
                        }
                    //case InspectMethType.线状区域检测:
                    //    {
                    //        LineThresholdCryInspectedInfo.Add(info as InspectMeths.LineThresholdCryInspectedInfo);
                    //        break;
                    //    }
                    case InspectMethType.大小边检测:
                        {
                            EdgeSizeCryInspectedInfo.Add(info as InspectMeths.EdgeSizeCryInspectedInfo);
                            break;
                        }
                    //case InspectMethType.环检测:
                    //    {
                    //        CircleRingCryInspectedInfo.Add(info as InspectMeths.CircleRingCryInspectedInfo);
                    //        break;
                    //    }
                    case InspectMethType.崩边检测:
                        {
                            CryCrackInspectInfo.Add(info as InspectMeths.CryCrackCryInspectedInfo);
                            break;
                        }
                    case InspectMethType.测量检测:
                        {
                            MeasureCryInspectedInfo.Add(info as InspectMeths.MeasureCryInspectedInfo);
                            break;
                        }
                    case InspectMethType.拟合线圆环检测:
                        {
                            FitLCCryInspectedInfo.Add(info as InspectMeths.FitLCCryInspectedInfo);
                            break;
                        }
                    case InspectMethType.晶粒偏移检测:
                        {
                            ChipOffsetCryInspectedInfo.Add(info as InspectMeths.ChipOffsetCryInspectedInfo);
                            break;
                        }
                    case InspectMethType.深度AI瑕疵检测:
                        {
                            DeepDefectCheckInspectedInfo.Add(info as InspectMeths.DeepDefectCheckInspectedInfo);
                            break;
                        }
                      
                    case InspectMethType.边缘检测:
                        {
                            MarginCheckCryInspectedInfo.Add(info as InspectMeths.MarginCheckCryInspectedInfo);
                            break;
                        }
                    //case InspectMethType.晶粒完整性检测:
                    //    {
                    //        GrainoutburshCryInspectedInfo.Add(info as InspectMeths.GrainoutburshCryInspectedInfo);
                    //        break;
                    //    }
                    //case InspectMethType.表面粗糙检测:
                    //    {
                    //        RoughnessCryInspectedInfo.Add(info as InspectMeths.RoughnessCryInspectedInfo);
                    //        break;
                    //    }
                    //case InspectMethType.划裂后切割道检测:
                    //    {
                    //        AfterTheSplitCutCryInspectedInfo.Add(info as InspectMeths.AfterTheSplitCutCryInspectedInfo);
                    //        break;
                    //    }
                    case InspectMethType.区域闭合检测:
                        {
                            areaClosureInspectedInfo.Add(info as InspectMeths.AreaClosureInspectedInfo);
                            break;
                        }
                    default:
                        break;
                }
            }

            public void ClearData()
            {
                DefectBreakInspectInfo.Clear();
                BreakLineInspectInfo.Clear();
                CryCrackInspectInfo.Clear();
                MeasureCryInspectedInfo.Clear();
                ThresholdCryInspectedInfo.Clear();
                //RoughnessCryInspectedInfo.Clear();
                RegionCompleteInspectedInfo.Clear();
                MarginCheckCryInspectedInfo.Clear();
                //LineThresholdCryInspectedInfo.Clear();
                FitLCCryInspectedInfo.Clear();
                EdgeSizeCryInspectedInfo.Clear();
                DeepDefectCheckInspectedInfo.Clear();
                CryMoreInspectedInfo.Clear();
                CryLackOfThresInspectedInfo.Clear();
                ColorDiffInspectedInfo.Clear();
                //CircleRingCryInspectedInfo.Clear();
                ChipOffsetCryInspectedInfo.Clear();
                //GrainoutburshCryInspectedInfo.Clear();
                //AfterTheSplitCutCryInspectedInfo.Clear();
                areaClosureInspectedInfo.Clear();
            }
        }
        InspectResultMesCol MesCol = new InspectResultMesCol();
        public void UpdateMes(List<InspectMeths.CryInspectedInfo> cryInspectedInfos)
        {
            MesCol.ClearData();
            foreach (InspectMeths.CryInspectedInfo item in cryInspectedInfos)
            {
                TabPage tbp_meth = tbc_methResults.TabPages.Cast<TabPage>().FirstOrDefault(s => s.Text.Equals(item.InspectMethType.ToString()));
                DataGridView dtgv_methData;
                if (tbp_meth == null)
                {
                    tbp_meth = new TabPage(item.InspectMethType.ToString());
                    dtgv_methData = new DataGridView();
                    dtgv_methData.Name = item.InspectMethType.ToString();
                    dtgv_methData.AutoGenerateColumns = true;
                    dtgv_methData.Dock = DockStyle.Fill;
                    dtgv_methData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dtgv_methData.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
                    dtgv_methData.RowHeadersVisible = false;
                    dtgv_methData.ReadOnly = true;
                    dtgv_methData.RowsAdded += Dtgv_methData_RowsAdded;
                    dtgv_methData.ColumnAdded += Dtgv_methData_ColumnAdded;
                    MesCol.SetDataViewSource(dtgv_methData, item.InspectMethType);
                
                    MesCol.AddData(item, item.InspectMethType);
                    tbp_meth.Controls.Add(dtgv_methData);
                    tbc_methResults.TabPages.Add(tbp_meth); 
                }
                else
                {
                    MesCol.AddData(item, item.InspectMethType);
                }
               
            }
        }

        public void ClearMes()
        {
            tbc_methResults.TabPages.Clear();
        }
        private void Dtgv_methData_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {
            
            if (e.Column.Name == "MethsName")
            {
          
                e.Column.DisplayIndex = 3;
            }
            else if(e.Column.Name == "RegionName")
            {
        
                e.Column.DisplayIndex = 2;

            }
            else if (e.Column.Name == "DieTypeName")
            {

                e.Column.DisplayIndex = 0;

            }
            else if (e.Column.Name == "DieName")
            {

                e.Column.DisplayIndex = 1;

            }
        }
        private void Dtgv_methData_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            DataGridView dtgv_methData = sender as DataGridView;
            dtgv_methData.Rows[e.RowIndex].Cells["RegionName"].Style.BackColor =(Color)(dtgv_methData.Rows[e.RowIndex].Cells["RegionColor"].Value);
            if (dtgv_methData.Name == InspectMethType.测量检测.ToString())
            {
                string data = "";
                foreach (var item in MesCol.MeasureCryInspectedInfo[e.RowIndex].MeasureDist)
                {
                    data += item.ToString("f3") + ",";
                }
                dtgv_methData.Rows[e.RowIndex].Cells["MeasureDist"].Value = data;
            }
            //else if (dtgv_methData.Name == InspectMethType.表面粗糙检测.ToString())
            //{
            //    string data = "";
            //    foreach (var item in MesCol.RoughnessCryInspectedInfo[e.RowIndex].ItemDefectNum)
            //    {
            //        data += item.ToString("f3") + ",";
            //    }
            //    dtgv_methData.Rows[e.RowIndex].Cells["ItemDefectNum"].Value = data;
            //    data = "";
            //    foreach (var item in MesCol.RoughnessCryInspectedInfo[e.RowIndex].ItemDefectCompactness)
            //    {
            //        data += item.ToString("f3") + ",";
            //    }
            //    dtgv_methData.Rows[e.RowIndex].Cells["ItemDefectCompactness"].Value = data;
            //}
            else if (dtgv_methData.Name == InspectMethType.拟合线圆环检测.ToString())
            {
                string data = "";
                foreach (var item in MesCol.FitLCCryInspectedInfo[e.RowIndex].CircleRa)
                {
                    data += item.ToString("f3") + ",";
                }
                dtgv_methData.Rows[e.RowIndex].Cells["CircleRa"].Value = data;
              
            }
            else if (dtgv_methData.Name == InspectMethType.大小边检测.ToString())
            {
                string data = "";
                foreach (var item in MesCol.EdgeSizeCryInspectedInfo[e.RowIndex].EdgeItemRation)
                {
                    data += item.ToString("f3") + ",";
                }
                dtgv_methData.Rows[e.RowIndex].Cells["EdgeItemRation"].Value = data;

            }
        }
    }
}
