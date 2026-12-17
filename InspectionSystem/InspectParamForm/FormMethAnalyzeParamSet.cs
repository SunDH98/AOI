using InspectionSystem.InspectMeths;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormMethAnalyzeParamSet : UserControl
    {
        public FormMethAnalyzeParamSet(CartoonRegion cartoonRegion, InspectMeths.IUnionAnalyzeJudge meth)
        {
            InitializeComponent();
            UnionAnalyzeMeth = meth;

            UnionAnalyzeItems = UnionAnalyzeMeth.GetUnionAnalyzeItem();
            AnalyzeItems = UnionAnalyzeMeth.GetAnalyzeItem();
            JudgeParam = meth.GetJudgeParam();
            GlobalCartoon = cartoonRegion;

            dtgv_analyzeSet.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dtgv_analyzeSet.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.AllCells;
            dtgv_unionAnalyzeItems.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dtgv_unionAnalyzeItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }
      
        InspectMeths.IUnionAnalyzeJudge UnionAnalyzeMeth;
        BindingList<AnalyzeItem> AnalyzeItems;
        BindingList<AnalyzeItem> UnionAnalyzeItems;
        JudgeParam JudgeParam;
        CartoonRegion GlobalCartoon;

        private void FormMethAnalyzeParamSet_Load(object sender, EventArgs e)
        {
            Init();
        }

        void Init()
        {
            this.btn_color.BackColor = GlobalCartoon.regionParam.RegionColor;
            this.gbx_MethType.Text = UnionAnalyzeMeth.GetBaseParam().MethType.ToString();
            FormAnalyzeMes anaylze = null;
            if (UnionAnalyzeMeth is InspectMeths.Meth_Threshold)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethThresholdAnalyzeType));
                anaylze = new FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethThresholdAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is InspectMeths.Meth_BreakLine)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethBreakLineAnalyzeType));
                anaylze = new FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethBreakLineAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is InspectMeths.Meth_AreaClosure)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethAreaClosureAnalyzeType));
                anaylze = new FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethAreaClosureAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is InspectMeths.Meth_CrystalLackOfThres)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethCrystalLackOfAnalyzeType));
                anaylze = new FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethCrystalLackOfAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is InspectMeths.Meth_CrystalMore)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethCryMoreAnalyzeType));
                anaylze = new FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethCryMoreAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is InspectMeths.Meth_ColorDiff)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethColorDiffAnalyzeType));
                anaylze = new FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethColorDiffAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is InspectMeths.Meth_RegionComplete)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethRegionCompleteAnalyzeType));
                anaylze = new FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethRegionCompleteAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is InspectMeths.Meth_Measure)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethMeasureAnalyzeType));
                anaylze = new FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethMeasureAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is InspectMeths.Meth_FitLC)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethFitLCMeasureAnalyzeType));
                anaylze = new FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethFitLCMeasureAnalyzeType)));
            }
            else if (UnionAnalyzeMeth is InspectMeths.Meth_DeepDefectCheck)
            {
                cbx_ItemAnalyzeType.DataSource = Enum.GetValues(typeof(MethDeepDefectCheckAnalyzeType));
                anaylze = new FormAnalyzeMes(JudgeParam, Enum.GetValues(typeof(MethDeepDefectCheckAnalyzeType)));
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
           
                AnalyzeItem analyzeItem = UnionAnalyzeItems.FirstOrDefault(s => s.AnalyzeName == cbx_ItemAnalyzeType.SelectedItem.ToString());
                if (analyzeItem!=null)
                {
                    MessageBox.Show("已存在相同卡控项" + cbx_ItemAnalyzeType.SelectedItem.ToString());
                    return;
                }

                UnionAnalyzeItems.Add(new AnalyzeItem(cbx_ItemAnalyzeType.SelectedItem.ToString(),cbx_ItemAnalyzeType.SelectedIndex));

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
