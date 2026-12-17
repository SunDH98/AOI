using HalconDotNet;
using InspectionSystem.InspectMeths;
using MeasureSystem.Enums;
using MeasureSystem.Meths;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MeasureSystem.Views
{
    public partial class FormCryMeasureResultShow : UserControl
    {
        public FormCryMeasureResultShow()
        {
            InitializeComponent();
        }
        public class InspectResultMesCol
        {
            #region 变量
          
            public BindingList<Meths.LineToLineDisInspectedInfo> meth_LineToLineDisInfo = new BindingList<Meths.LineToLineDisInspectedInfo>();
            public BindingList<Meths.CircularMeasureInspectedInfo> meth_CircularMeasureInfo = new BindingList<Meths.CircularMeasureInspectedInfo>();
            public BindingList<Meths.CircularToCircularDisInspectedInfo> meth_CircularToCircularDisInfo = new BindingList<Meths.CircularToCircularDisInspectedInfo>();
            public BindingList<Meths.Meth_CircleDistancesInspectedInfo> meth_CircleDistancesInfo = new BindingList<Meths.Meth_CircleDistancesInspectedInfo>();
            public BindingList<Meths.Meth_FitLineWidthInspectedInfo> meth_FitLineWidthInfo = new BindingList<Meths.Meth_FitLineWidthInspectedInfo>();
            public BindingList<Meths.Meth_PositionOffsetInspectedInfo> meth_PositionOffsetInfo = new BindingList<Meths.Meth_PositionOffsetInspectedInfo>();

            #endregion

            public void SetDataViewSource(DataGridView data, MeasureMethType type)
            {
                switch (type)
                {
                    case MeasureMethType.圆形检测:
                        {
                            data.DataSource = meth_CircularMeasureInfo;
                            break;
                        }
                    case MeasureMethType.线宽检测:
                        {
                            data.DataSource = meth_LineToLineDisInfo;
                            break;
                        }
                    case MeasureMethType.多拟合圆检测:
                        {
                            data.DataSource = meth_CircleDistancesInfo;
                            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                            col.Name = "CircleRadius";
                            col.HeaderText = MethCircleDistancesAnalyzeType.半径.ToString();
                            data.Columns.Add(col);

                            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
                            col2.Name = "CircleDiameter";
                            col2.HeaderText = MethCircleDistancesAnalyzeType.直径.ToString();
                            data.Columns.Add(col2);

                            DataGridViewTextBoxColumn col3 = new DataGridViewTextBoxColumn();
                            col3.Name = "CircleArea";
                            col3.HeaderText = MethCircleDistancesAnalyzeType.面积.ToString();
                            data.Columns.Add(col3);

                            DataGridViewTextBoxColumn col4 = new DataGridViewTextBoxColumn();
                            col4.Name = "CirclePerimeter";
                            col4.HeaderText = MethCircleDistancesAnalyzeType.周长.ToString();
                            data.Columns.Add(col4);
                            break;
                        }
                    case MeasureMethType.拟合线宽检测:
                        {
                            data.DataSource = meth_FitLineWidthInfo;
                            break;
                        }
                    case MeasureMethType.圆心距检测:
                        {
                            data.DataSource = meth_CircularToCircularDisInfo;
                            break;
                        }
                    case MeasureMethType.位置偏移检测:
                        {
                            data.DataSource = meth_PositionOffsetInfo;
                            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                            col.Name = "PositionOffset";
                            col.HeaderText = MethPositionOffsetAnalyzeType.线宽差值.ToString();
                            data.Columns.Add(col);

                            DataGridViewTextBoxColumn col2 = new DataGridViewTextBoxColumn();
                            col2.Name = "LineWidth";
                            col2.HeaderText = MethPositionOffsetAnalyzeType.线宽.ToString();
                            data.Columns.Add(col2);
                            break;
                        }
                    default:
                        break;
                }
               
                return;    
            }

            public void AddData(CryResultInfo.CryResultInfo info, MeasureMethType type)
            {
                switch (type)
                {
                    case MeasureMethType.圆形检测:
                        {
                            meth_CircularMeasureInfo.Add(info as CircularMeasureInspectedInfo);
                            break;
                        }
                    case MeasureMethType.线宽检测:
                        {
                            meth_LineToLineDisInfo.Add(info as LineToLineDisInspectedInfo);
                            break;
                        }
                    case MeasureMethType.多拟合圆检测:
                        {
                            meth_CircleDistancesInfo.Add(info as Meth_CircleDistancesInspectedInfo);
                            break;
                        }
                    case MeasureMethType.拟合线宽检测:
                        {
                            meth_FitLineWidthInfo.Add(info as Meth_FitLineWidthInspectedInfo);
                            break;
                        }
                    case MeasureMethType.圆心距检测:
                        {
                            meth_CircularToCircularDisInfo.Add(info as CircularToCircularDisInspectedInfo);
                            break;
                        }
                    case MeasureMethType.位置偏移检测:
                        {
                            meth_PositionOffsetInfo.Add(info as Meth_PositionOffsetInspectedInfo);
                            break;
                        }
                    default:
                        break;
                }
            }

            public void ClearData()
            {
                meth_LineToLineDisInfo.Clear();
                meth_CircularMeasureInfo.Clear();
                meth_CircularToCircularDisInfo.Clear();
                meth_CircleDistancesInfo.Clear();
                meth_FitLineWidthInfo.Clear();
                meth_PositionOffsetInfo.Clear();
            }
        }
        InspectResultMesCol MesCol = new InspectResultMesCol();
        public void UpdateMes(List<CryResultInfo.CryResultInfo> cryInspectedInfos)
        {
            MesCol.ClearData();
            foreach (CryResultInfo.CryResultInfo item in cryInspectedInfos)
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
          
                e.Column.DisplayIndex = 0;
            }
            else if (e.Column.Name=="InspectMethType")
            {
                e.Column.DisplayIndex = 1;
            }
        }
        private void Dtgv_methData_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            DataGridView dtgv_methData = sender as DataGridView;
            if (dtgv_methData.Name == MeasureMethType.多拟合圆检测.ToString())
            {
                string data1 = "";
                string data2 = "";
                string data3 = "";
                string data4 = "";
                foreach (var item in MesCol.meth_CircleDistancesInfo[e.RowIndex].circleDatas)
                {
                    data1 += item.CircleRadius.ToString("f3") + ",";
                    data2 += item.CircleDiameter.ToString("f3") + ",";
                    data3 += item.CircleArea.ToString("f3") + ",";
                    data4 += item.CirclePerimeter.ToString("f3") + ",";
                }
                dtgv_methData.Rows[e.RowIndex].Cells["CircleRadius"].Value = data1;
                dtgv_methData.Rows[e.RowIndex].Cells["CircleDiameter"].Value = data2;
                dtgv_methData.Rows[e.RowIndex].Cells["CircleArea"].Value = data3;
                dtgv_methData.Rows[e.RowIndex].Cells["CirclePerimeter"].Value = data4;
            }
            else if (dtgv_methData.Name == MeasureMethType.位置偏移检测.ToString())
            {
                string data1 = "";
                string data2 = "";
             
                foreach (var item in MesCol.meth_PositionOffsetInfo[e.RowIndex].PositionOffsetValue)
                {
                    data1 += item.ToString("f3") + ",";
                }
                dtgv_methData.Rows[e.RowIndex].Cells["PositionOffset"].Value = data1;
                foreach (var item in MesCol.meth_PositionOffsetInfo[e.RowIndex].LineWidthValues)
                {
                    data2 += item.ToString("f3") + ",";
                }
                dtgv_methData.Rows[e.RowIndex].Cells["LineWidth"].Value = data2;
            }

            var infos = dtgv_methData.DataSource;
            if (infos is IEnumerable<CryResultInfo.CryResultInfo> enumerable)
            {
                foreach (var item in enumerable.ToList()[e.RowIndex].JudgeMesItem)
                {
                    for (int i = 0; i < dtgv_methData.Rows[e.RowIndex].Cells.Count; i++)
                    {
                        if (dtgv_methData.Rows[e.RowIndex].Cells[i].OwningColumn.HeaderText==item.Key)
                        {
                            if (item.Value == JudgeResultType.OK)
                            {
                                dtgv_methData.Rows[e.RowIndex].Cells[i].Style.BackColor = Color.Green;
                            }
                            else if (item.Value == JudgeResultType.NG)
                            {
                                dtgv_methData.Rows[e.RowIndex].Cells[i].Style.BackColor = Color.Red;
                            }
                            else
                            {
                                dtgv_methData.Rows[e.RowIndex].Cells[i].Style.BackColor = Color.Gray;
                            }
                            break;
                        }
                    }
                }
            }
           

        }
    }
}
