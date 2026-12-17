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
    public partial class FormBreakLineMethParam : UserControl
    {
    
        public FormBreakLineMethParam(InspectMeths.InspectParam inspectParam, List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();

          
            if (inspectParam is InspectMeths.BreakLineInspectParam)
            {
                breakLineInspectParam = inspectParam as InspectMeths.BreakLineInspectParam;
            }
            this.thresholdParams = thresholdParams;
            SetParam();

        }
        /// <summary>
        /// 检测参数
        /// </summary>
        InspectMeths.BreakLineInspectParam breakLineInspectParam = new InspectMeths.BreakLineInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            ckb_breakLineUse.Checked = (breakLineInspectParam.FuctionMode & 0x01) != 0 ? true : false;
            ckb_isClosedContour.Checked = breakLineInspectParam.ClosedContour;
            nud_zoomSize.Value = breakLineInspectParam.ZoomSize;
            nud_filterSize.Value = breakLineInspectParam.FilterSizeMin;
            cbx_useZoom.Checked = breakLineInspectParam.ZoomRegion;
            cbx_thickLine.Checked = breakLineInspectParam.ThickLine;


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
            breakLineInspectParam.FuctionMode = ckb_breakLineUse.Checked ? breakLineInspectParam.FuctionMode | (0x01) : breakLineInspectParam.FuctionMode & (0xFE);
            breakLineInspectParam.ClosedContour = ckb_isClosedContour.Checked;

            breakLineInspectParam.ZoomSize = Convert.ToInt32(nud_zoomSize.Value);
            breakLineInspectParam.FilterSizeMin = Convert.ToInt32(nud_filterSize.Value);
            breakLineInspectParam.ZoomRegion = cbx_useZoom.Checked;
            breakLineInspectParam.ThickLine = cbx_thickLine.Checked;
        }

    }
}
