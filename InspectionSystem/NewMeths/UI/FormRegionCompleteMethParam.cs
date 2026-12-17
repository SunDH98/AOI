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
    public partial class FormRegionCompleteParam : UserControl
    {
        public FormRegionCompleteParam(InspectMeths.InspectParam inspectParam,List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();
            if (inspectParam is InspectMeths.RegionCompleteInspectParam)
            {
                RegionCompleteInspectParam = inspectParam as InspectMeths.RegionCompleteInspectParam;
            }
            this.thresholdParams = thresholdParams;
            SetParam();
        }
        InspectMeths.RegionCompleteInspectParam RegionCompleteInspectParam = new InspectMeths.RegionCompleteInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;
        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            ckb_use.Checked = (RegionCompleteInspectParam.FuctionMode & 0x01) != 0 ? true : false;
            txt_FilterSizeMin.Text = RegionCompleteInspectParam.FilterSizeMin.ToString();
            txt_FilterSizeMax.Text = RegionCompleteInspectParam.FilterSizeMax.ToString();
            nud_zoomSize.Value = RegionCompleteInspectParam.ZoomSize;
            cbx_useZoom.Checked = RegionCompleteInspectParam.ZoomRegion;
            FormThresholdParam formThresholdParam = new FormThresholdParam(thresholdParams);

            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            pnl_thresholdParams.Controls.Add(formThresholdParam);

           
        }
        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            RegionCompleteInspectParam.FuctionMode = ckb_use.Checked ? RegionCompleteInspectParam.FuctionMode | (0x01) : RegionCompleteInspectParam.FuctionMode & (0xFE);
            RegionCompleteInspectParam.FilterSizeMin = Convert.ToDouble(txt_FilterSizeMin.Text);
            RegionCompleteInspectParam.FilterSizeMax = Convert.ToDouble(txt_FilterSizeMax.Text);
            RegionCompleteInspectParam.ZoomSize = Convert.ToInt32(nud_zoomSize.Value);
            RegionCompleteInspectParam.ZoomRegion = cbx_useZoom.Checked;

        }

        private void ckb_use_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbx_useZoom_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
