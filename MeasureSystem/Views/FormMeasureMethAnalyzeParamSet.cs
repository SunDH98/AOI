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
using MeasureSystem;

using MeasureSystem.Models;


namespace MeasureSystem.Views
{
    public partial class FormMeasureMethAnalyzeParamSet : UserControl
    {
        public FormMeasureMethAnalyzeParamSet(IUnionMeasureAnalyzeJudge meth)
        {
            InitializeComponent();
            UnionAnalyzeMeth = meth;

            UnionAnalyzeItems = UnionAnalyzeMeth.GetUnionAnalyzeItem();
            AnalyzeItems = UnionAnalyzeMeth.GetAnalyzeItem();
            JudgeParam = meth.GetJudgeParam();
     

            dtgv_analyzeSet.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dtgv_analyzeSet.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.AllCells;
            dtgv_unionAnalyzeItems.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dtgv_unionAnalyzeItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        IUnionMeasureAnalyzeJudge UnionAnalyzeMeth;
        BindingList<Models.MeasureAnalyzeItem> AnalyzeItems;
        BindingList<Models.MeasureAnalyzeItem> UnionAnalyzeItems;
        InspectionSystem.InspectMeths.JudgeParam JudgeParam;
     

        private void FormMethAnalyzeParamSet_Load(object sender, EventArgs e)
        {
            Init();
        }

        void Init()
        {
          
            this.gbx_MethType.Text = UnionAnalyzeMeth.GetBaseParam().MethType.ToString();
            InspectionSystem.FormAnalyzeMes anaylze = null;
            if (UnionAnalyzeMeth is Meth_CircleDistances)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethCircleDistancesAnalyzeType));
                anaylze = new InspectionSystem.FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethCircleDistancesAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is Meth_CircularMeasure)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethCircleMeasureAnalyzeType));
                anaylze = new InspectionSystem.FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethCircleMeasureAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is Meth_CircularToCircularDist)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethCircularToCircularAnalyzeType));
                anaylze = new InspectionSystem.FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethCircularToCircularAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is Meth_LineToLineDis)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethLineToLineDisAnalyzeType));
                anaylze = new InspectionSystem.FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethLineToLineDisAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is Meth_FitLineWidth)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethFitLineWidthAnalyzeType));
                anaylze = new InspectionSystem.FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethFitLineWidthAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is Meth_PositionOffset)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethPositionOffsetAnalyzeType));
                anaylze = new InspectionSystem.FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethPositionOffsetAnalyzeType)));
            }
          
            if (anaylze!=null)
            {
                anaylze.Dock = DockStyle.Fill;
                anaylze.Show();
                pnl_analyzeType.Controls.Add(anaylze);
            }
            dtgv_unionAnalyzeItems.DataSource = UnionAnalyzeItems;
            dtgv_analyzeSet.DataSource = AnalyzeItems;
        }


        private void btn_addUnionItem_Click(object sender, EventArgs e)
        {
            if (cbx_ItemAnalyzeType.SelectedItem!=null)
            {
                MeasureAnalyzeItem analyzeItem = UnionAnalyzeItems.FirstOrDefault(s => s.AnalyzeName == cbx_ItemAnalyzeType.SelectedItem.ToString());
                if (analyzeItem!=null)
                {
                    MessageBox.Show("已存在相同卡控项" + cbx_ItemAnalyzeType.SelectedItem.ToString());
                    return;
                }
                UnionAnalyzeItems.Add(new MeasureAnalyzeItem(cbx_ItemAnalyzeType.SelectedItem.ToString(),cbx_ItemAnalyzeType.SelectedIndex));
            }
        }

        private void btn_delUnionItem_Click(object sender, EventArgs e)
        {
            if (dtgv_unionAnalyzeItems.SelectedCells!=null)
            {
                DataGridViewCell selectcell = dtgv_unionAnalyzeItems.SelectedCells[0];
                if (DialogResult.Yes== MessageBox.Show("是否删除选择卡控项:"+ UnionAnalyzeItems[selectcell.RowIndex].AnalyzeName,"Tips",MessageBoxButtons.YesNo))
                {
                    UnionAnalyzeItems.RemoveAt(selectcell.RowIndex);
                }
            }
        }
    }
}
