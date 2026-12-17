using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InspectionSystem.UI
{
    public partial class FormCryLackOfThresMethParam : UserControl
    {
        public FormCryLackOfThresMethParam()
        {
            InitializeComponent();
        }
        public FormCryLackOfThresMethParam(VisionInspectItem InspectItem, InspectMeths.InspectParam inspectParam, List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();
            if (inspectParam is InspectMeths.CryStalLackOfThresInspectParam)
            {
                CryStalLackOfInspectParam = inspectParam as InspectMeths.CryStalLackOfThresInspectParam;
                this.thresholdParams = thresholdParams;
                GlobalInspectItem = InspectItem;
                SetParam();
            }

        }
        /// <summary>
        /// 检测参数
        /// </summary>
        InspectMeths.CryStalLackOfThresInspectParam CryStalLackOfInspectParam = new InspectMeths.CryStalLackOfThresInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;
        VisionInspectItem GlobalInspectItem;
        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
        
            ckb_isUse.Checked= (CryStalLackOfInspectParam.FuctionMode & 0x01) != 0 ? true : false;
      
            txt_crySizeMax.Text = CryStalLackOfInspectParam.CrySizeMax.ToString();
            txt_crySizeMin.Text = CryStalLackOfInspectParam.CrySizeMin.ToString();
            nud_filterLineLengthMax.Value = Convert.ToDecimal(CryStalLackOfInspectParam.FilterLineLengthMax);
            nud_filterLineLengthMin.Value = Convert.ToDecimal(CryStalLackOfInspectParam.FilterLineLengthMin);
            txt_filterSizeMax.Text = CryStalLackOfInspectParam.FilterSizeMax.ToString();
            txt_filterSizeMin.Text = CryStalLackOfInspectParam.FilterSizeMin.ToString();
            txt_skeletonLength.Text = CryStalLackOfInspectParam.SkeletonLength.ToString();
            txt_unionMaxDistAbs.Text = CryStalLackOfInspectParam.UnionMaxDistAbs.ToString();
            txt_unionMaxDistRel.Text = CryStalLackOfInspectParam.UnionMaxDistRel.ToString();
            nud_filterLineConvexityMax.Value = Convert.ToDecimal(CryStalLackOfInspectParam.FilterLineConvexityMax);
            nud_filterLineConvexityMin.Value = Convert.ToDecimal(CryStalLackOfInspectParam.FilterLineConvexityMin);
            nud_filterLineCircularityMax.Value = Convert.ToDecimal(CryStalLackOfInspectParam.FilterLineCircularityMax);
            nud_filterLineCircularityMin.Value = Convert.ToDecimal(CryStalLackOfInspectParam.FilterLineCircularityMin);
            nud_firstAreaMax.Value = Convert.ToDecimal(CryStalLackOfInspectParam.First_AreaMax);
            nud_firstAreaMin.Value = Convert.ToDecimal(CryStalLackOfInspectParam.First_AreaMin);
            nud_firstBulkinessMax.Value = Convert.ToDecimal(CryStalLackOfInspectParam.First_BulkinessMax);
            nud_firstBulkinessMin.Value = Convert.ToDecimal(CryStalLackOfInspectParam.First_BulkinessMin);
            nud_firstCompactnessMax.Value = Convert.ToDecimal(CryStalLackOfInspectParam.First_CompactnessMax);
            nud_firstCompactnessMin.Value = Convert.ToDecimal(CryStalLackOfInspectParam.First_CompactnessMin);
            nud_outerMin.Value = Convert.ToDecimal(CryStalLackOfInspectParam.First_OuterRadiusMin);
            nud_outerMax.Value = Convert.ToDecimal(CryStalLackOfInspectParam.First_OuterRadiusMax);

            nud_anisometryMin.Value = Convert.ToDecimal(CryStalLackOfInspectParam.AnisometryMin);
            nud_anisometryMax.Value = Convert.ToDecimal(CryStalLackOfInspectParam.AnisometryMax);

            FormThresholdParam formThresholdParam = new FormThresholdParam(thresholdParams);

            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            pnl_thresholdParams.Controls.Add(formThresholdParam);

            nud_zoomSize.Value = CryStalLackOfInspectParam.ZoomSize;
            cbx_useZoom.Checked = CryStalLackOfInspectParam.ZoomRegion;
            cbx_useVariaResult.Checked = CryStalLackOfInspectParam.UseCompareReust;
            cbx_unionDefect.Checked = CryStalLackOfInspectParam.UnionDefect;
            nud_unionArea.Value = CryStalLackOfInspectParam.UnionArea;

            foreach (var item in GlobalInspectItem.VaritionModels)
            {
                foreach (var itemModel in item.VaritionParam.VaritionItemModels)
                {
                    cbx_varitionItem.Items.Add(itemModel.ItemName);
                }
            }
            cbx_varitionItem.SelectedItem = CryStalLackOfInspectParam.UseVaritionItemName;

        }

        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
        
            CryStalLackOfInspectParam.FuctionMode = ckb_isUse.Checked ? CryStalLackOfInspectParam.FuctionMode | (0x01) : CryStalLackOfInspectParam.FuctionMode & (0xFE);

            CryStalLackOfInspectParam.FilterSizeMin = Convert.ToDouble(txt_filterSizeMin.Text);
            CryStalLackOfInspectParam.FilterSizeMax = Convert.ToDouble(txt_filterSizeMax.Text);
            
            CryStalLackOfInspectParam.CrySizeMin = Convert.ToDouble(txt_crySizeMin.Text);
            CryStalLackOfInspectParam.CrySizeMax = Convert.ToDouble(txt_crySizeMax.Text);
            CryStalLackOfInspectParam.SkeletonLength = Convert.ToDouble(txt_skeletonLength.Text);
            CryStalLackOfInspectParam.UnionMaxDistAbs = Convert.ToDouble(txt_unionMaxDistAbs.Text);
            CryStalLackOfInspectParam.UnionMaxDistRel = Convert.ToDouble(txt_unionMaxDistRel.Text);
            CryStalLackOfInspectParam.FilterLineLengthMax = Convert.ToDouble(nud_filterLineLengthMax.Value);
            CryStalLackOfInspectParam.FilterLineLengthMin = Convert.ToDouble(nud_filterLineLengthMin.Value);
            CryStalLackOfInspectParam.FilterLineConvexityMax = Convert.ToDouble(nud_filterLineConvexityMax.Value);
            CryStalLackOfInspectParam.FilterLineConvexityMin = Convert.ToDouble(nud_filterLineConvexityMin.Value);
            CryStalLackOfInspectParam.FilterLineCircularityMax = Convert.ToDouble(nud_filterLineCircularityMax.Value);
            CryStalLackOfInspectParam.FilterLineCircularityMin = Convert.ToDouble(nud_filterLineCircularityMin.Value);

            CryStalLackOfInspectParam.First_AreaMax = Convert.ToDouble(nud_firstAreaMax.Value);
            CryStalLackOfInspectParam.First_AreaMin = Convert.ToDouble(nud_firstAreaMin.Value);
            CryStalLackOfInspectParam.First_BulkinessMax = Convert.ToDouble(nud_firstBulkinessMax.Value);
            CryStalLackOfInspectParam.First_BulkinessMin = Convert.ToDouble(nud_firstBulkinessMin.Value);
            CryStalLackOfInspectParam.First_CompactnessMax = Convert.ToDouble(nud_firstCompactnessMax.Value);
            CryStalLackOfInspectParam.First_CompactnessMin = Convert.ToDouble(nud_firstCompactnessMin.Value);
            CryStalLackOfInspectParam.AnisometryMax = Convert.ToDouble(nud_anisometryMax.Value);
            CryStalLackOfInspectParam.AnisometryMin = Convert.ToDouble(nud_anisometryMin.Value);
            CryStalLackOfInspectParam.First_OuterRadiusMax = Convert.ToDouble(nud_outerMax.Value);
            CryStalLackOfInspectParam.First_OuterRadiusMin = Convert.ToDouble(nud_outerMin.Value);

            CryStalLackOfInspectParam.ZoomSize = Convert.ToInt32(nud_zoomSize.Value);
            CryStalLackOfInspectParam.ZoomRegion = cbx_useZoom.Checked;
            CryStalLackOfInspectParam.UseCompareReust = cbx_useVariaResult.Checked;

            CryStalLackOfInspectParam.UnionDefect = cbx_unionDefect.Checked;
            CryStalLackOfInspectParam.UnionArea = Convert.ToInt32(nud_unionArea.Value);
            if (cbx_varitionItem.SelectedItem != null)
            {
                CryStalLackOfInspectParam.UseVaritionItemName = cbx_varitionItem.SelectedItem.ToString();
            }
            else
            {
                CryStalLackOfInspectParam.UseVaritionItemName = "Null";
            }
        }
    }
}
