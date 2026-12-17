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
    public partial class FormThresholdMethParam : UserControl
    {
        public FormThresholdMethParam(VisionInspectItem InspectItem, InspectMeths.InspectParam thresholdInspectParam, List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();
            if (thresholdInspectParam is InspectMeths.ThresholdInspectParam)
            {
                this.thresholdInspectParam = thresholdInspectParam as InspectMeths.ThresholdInspectParam;
            }
            this.thresholdParams = thresholdParams;
            GlobalInspectItem = InspectItem;
            SetParam();
        }
        InspectMeths.ThresholdInspectParam thresholdInspectParam = new InspectMeths.ThresholdInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;
        VisionInspectItem GlobalInspectItem;
        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            cbx_use.Checked = (thresholdInspectParam.FuctionMode & 0x01) != 0 ? true : false;
            nud_zoomSize.Value = thresholdInspectParam.ZoomSize;
            cbx_useZoom.Checked = thresholdInspectParam.ZoomRegion;
            cbx_useVariaResult.Checked = thresholdInspectParam.UseCompareReust; 

            FormThresholdParam formThresholdParam = new FormThresholdParam(thresholdParams);
            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            gbx_thresholdParams.Controls.Add(formThresholdParam);


          


            cbx_unionDefect.Checked = thresholdInspectParam.UnionDefect;
            nud_unionArea.Value = thresholdInspectParam.UnionArea;

            foreach (var item in GlobalInspectItem.VaritionModels)
            {
                foreach (var itemModel in item.VaritionParam.VaritionItemModels)
                {
                    cbx_varitionItem.Items.Add(itemModel.ItemName);
                }
            }
            cbx_varitionItem.SelectedItem = thresholdInspectParam.UseVaritionItemName;


            cbx_enableDefectSizeFilter.Checked = thresholdInspectParam.EnableDefectFilterSize;
            nud_defectFilterSizeMax.Value = Convert.ToDecimal(thresholdInspectParam.DefectFilterSizeMax);
            nud_defectFilterSizeMin.Value = Convert.ToDecimal(thresholdInspectParam.DefectFilterSizeMin);

            cbx_enableDefectFilterHoleNum.Checked = thresholdInspectParam.EnableDefectFilterHoleNum;
            nud_defectFilterHoleNumMax.Value = Convert.ToDecimal(thresholdInspectParam.DefectFilterHoleNumMax);
            nud_defectFilterHoleNumMin.Value = Convert.ToDecimal(thresholdInspectParam.DefectFilterHoleNumMin);

            cbx_enableDefectFilterHWRation.Checked = thresholdInspectParam.EnableDefectFilterHWRation;
            nud_defectFilterHWRationMax.Value = Convert.ToDecimal(thresholdInspectParam.DefectFilterHWRationMax);
            nud_defectFilterHWRationMin.Value = Convert.ToDecimal(thresholdInspectParam.DefectFilterHWRationMin);

            cbx_enableDefectFilterCircularity.Checked = thresholdInspectParam.EnableDefectFilterCircularity;
            nud_defectFilterCircularityMax.Value = Convert.ToDecimal(thresholdInspectParam.DefectFilterCircularityMax);
            nud_defectFilterCircularityMin.Value = Convert.ToDecimal(thresholdInspectParam.DefectFilterCircularityMin);

            cbx_enableDefectFilterRectangularity.Checked = thresholdInspectParam.EnableDefectFilterRectangularity;
            nud_defectFilterRectangularityMax.Value = Convert.ToDecimal(thresholdInspectParam.DefectFilterRectangularityMax);
            nud_defectFilterRectangularityMin.Value = Convert.ToDecimal(thresholdInspectParam.DefectFilterRectangularityMin);

            cbx_enableDefectFilterContlength.Checked = thresholdInspectParam.EnableDefectFilterContlength;
            nud_defectFilterContLengthMax.Value = Convert.ToDecimal(thresholdInspectParam.DefectFilterContlengthMax);
            nud_defectFilterContLengthMin.Value = Convert.ToDecimal(thresholdInspectParam.DefectFilterContlengthMin);

            cbx_enableClip.Checked = thresholdInspectParam.EnableGetClipRgion;
            txt_ClipRegionMes.Text = thresholdInspectParam.ClipRgionMes;

        }
        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            thresholdInspectParam.FuctionMode = cbx_use.Checked ? thresholdInspectParam.FuctionMode | (0x01) : thresholdInspectParam.FuctionMode & (0xFE);
            thresholdInspectParam.ZoomSize = Convert.ToInt32(nud_zoomSize.Value);
            thresholdInspectParam.ZoomRegion = cbx_useZoom.Checked;
            thresholdInspectParam.UseCompareReust = cbx_useVariaResult.Checked;

            thresholdInspectParam.UnionDefect = cbx_unionDefect.Checked;
            thresholdInspectParam.UnionArea = Convert.ToInt32(nud_unionArea.Value);
            if (cbx_varitionItem.SelectedItem != null)
            {
                thresholdInspectParam.UseVaritionItemName = cbx_varitionItem.SelectedItem.ToString();
            }
            else
            {
                thresholdInspectParam.UseVaritionItemName = "Null";
            }


            thresholdInspectParam.EnableDefectFilterSize = cbx_enableDefectSizeFilter.Checked;
            thresholdInspectParam.DefectFilterSizeMax = (double)nud_defectFilterSizeMax.Value;
            thresholdInspectParam.DefectFilterSizeMin = (double)nud_defectFilterSizeMin.Value;

            thresholdInspectParam.EnableDefectFilterHoleNum = cbx_enableDefectFilterHoleNum.Checked;
            thresholdInspectParam.DefectFilterHoleNumMax = (double)nud_defectFilterHoleNumMax.Value;
            thresholdInspectParam.DefectFilterHoleNumMin = (double)nud_defectFilterHoleNumMin.Value;

            thresholdInspectParam.EnableDefectFilterCircularity = cbx_enableDefectFilterCircularity.Checked;
            thresholdInspectParam.DefectFilterCircularityMax = (double)nud_defectFilterCircularityMax.Value;
            thresholdInspectParam.DefectFilterCircularityMin = (double)nud_defectFilterCircularityMin.Value;

            thresholdInspectParam.EnableDefectFilterHWRation = cbx_enableDefectFilterHWRation.Checked;
            thresholdInspectParam.DefectFilterHWRationMax = (double)nud_defectFilterHWRationMax.Value;
            thresholdInspectParam.DefectFilterHWRationMin = (double)nud_defectFilterHWRationMin.Value;


            thresholdInspectParam.EnableDefectFilterContlength = cbx_enableDefectFilterContlength.Checked;
            thresholdInspectParam.DefectFilterContlengthMax = (double)nud_defectFilterContLengthMax.Value;
            thresholdInspectParam.DefectFilterContlengthMin = (double)nud_defectFilterContLengthMin.Value;

            thresholdInspectParam.EnableDefectFilterRectangularity = cbx_enableDefectFilterRectangularity.Checked;
            thresholdInspectParam.DefectFilterRectangularityMax = (double)nud_defectFilterRectangularityMax.Value;
            thresholdInspectParam.DefectFilterRectangularityMin = (double)nud_defectFilterRectangularityMin.Value;

            thresholdInspectParam.EnableGetClipRgion = cbx_enableClip.Checked;
            thresholdInspectParam.ClipRgionMes = txt_ClipRegionMes.Text;
        }
    }
}
