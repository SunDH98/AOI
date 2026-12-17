using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Inspection_COW.UI
{
    public partial class FormCryLackOfThresParam : UserControl
    {
        public FormCryLackOfThresParam()
        {
            InitializeComponent();
        }
        public FormCryLackOfThresParam(InspectMeths.InspectParam inspectParam)
        {
            InitializeComponent();
            cbx_polarityType.DataSource = Enum.GetNames(typeof(PolarityType));
            if (inspectParam is InspectMeths.CryStalLackOfThresInspectParam)
            {
                CryStalLackOfInspectParam = inspectParam as InspectMeths.CryStalLackOfThresInspectParam;
                SetParam();
            }

        }
        /// <summary>
        /// 检测参数
        /// </summary>
        InspectMeths.CryStalLackOfThresInspectParam CryStalLackOfInspectParam = new InspectMeths.CryStalLackOfThresInspectParam();

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            //for (int i = 0; i < gbx_LackOfLookType.Controls.Count; i++)
            //{
            //    RadioButton radioButton = (RadioButton)gbx_LackOfLookType.Controls[i];
            //    if (radioButton.TabIndex == CryStalLackOfInspectParam.LackOfLookType)
            //    {
            //        radioButton.Checked = true;
            //        break;
            //    }
            //}
            cbx_polarityType.SelectedIndex = this.cbx_polarityType.FindString(CryStalLackOfInspectParam.PolarityType.ToString());
            ckb_isUse.Checked= (CryStalLackOfInspectParam.FutionMode & 0x01) != 0 ? true : false;
            nud_thresValueDiff.Value = Convert.ToDecimal(CryStalLackOfInspectParam.thresValueDiff);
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

        }

        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            //for (int i = 0; i < gbx_LackOfLookType.Controls.Count; i++)
            //{
            //    RadioButton radioButton = (RadioButton)gbx_LackOfLookType.Controls[i];
            //    if (radioButton.Checked)
            //    {
            //        CryStalLackOfInspectParam.LackOfLookType = radioButton.TabIndex;
            //    }
            //}
            CryStalLackOfInspectParam.PolarityType = (PolarityType)Enum.Parse(typeof(PolarityType), cbx_polarityType.SelectedItem.ToString(), false);
            CryStalLackOfInspectParam.FutionMode = ckb_isUse.Checked ? CryStalLackOfInspectParam.FutionMode | (0x01) : CryStalLackOfInspectParam.FutionMode & (0xFE);

            CryStalLackOfInspectParam.FilterSizeMin = Convert.ToDouble(txt_filterSizeMin.Text);
            CryStalLackOfInspectParam.FilterSizeMax = Convert.ToDouble(txt_filterSizeMax.Text);
            
            CryStalLackOfInspectParam.CrySizeMin = Convert.ToDouble(txt_crySizeMin.Text);
            CryStalLackOfInspectParam.CrySizeMax = Convert.ToDouble(txt_crySizeMax.Text);
            CryStalLackOfInspectParam.SkeletonLength = Convert.ToDouble(txt_skeletonLength.Text);
            CryStalLackOfInspectParam.UnionMaxDistAbs = Convert.ToDouble(txt_unionMaxDistAbs.Text);
            CryStalLackOfInspectParam.UnionMaxDistRel = Convert.ToDouble(txt_unionMaxDistRel.Text);
            CryStalLackOfInspectParam.thresValueDiff = Convert.ToDouble(nud_thresValueDiff.Value);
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
        }
    }
}
