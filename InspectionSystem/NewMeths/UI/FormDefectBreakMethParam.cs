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
    public partial class FormDefectBreakMethParam : UserControl
    {
    
        public FormDefectBreakMethParam(InspectMeths.InspectParam inspectParam, List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();

          
            if (inspectParam is InspectMeths.DefectBreakInspectParam)
            {
                InspectParam = inspectParam as InspectMeths.DefectBreakInspectParam;
            }
            this.thresholdParams = thresholdParams;
            SetParam();

        }
        /// <summary>
        /// 检测参数
        /// </summary>
        InspectMeths.DefectBreakInspectParam InspectParam = new InspectMeths.DefectBreakInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            ckb_breakLineUse.Checked = (InspectParam.FuctionMode & 0x01) != 0 ? true : false;
          
            nud_zoomSize.Value = InspectParam.ZoomSize;
            nud_filterSize.Value = InspectParam.FilterSizeMin;
            cbx_useZoom.Checked = InspectParam.ZoomRegion;
            nud_ClipHW.Value = InspectParam.ClipHW;
            nud_judgeStep.Value = InspectParam.JudgeStep;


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
            InspectParam.FuctionMode = ckb_breakLineUse.Checked ? InspectParam.FuctionMode | (0x01) : InspectParam.FuctionMode & (0xFE);
           
            InspectParam.ZoomSize = Convert.ToInt32(nud_zoomSize.Value);
            InspectParam.FilterSizeMin = Convert.ToInt32(nud_filterSize.Value);
            InspectParam.ZoomRegion = cbx_useZoom.Checked;
            InspectParam.ClipHW = Convert.ToInt32(nud_ClipHW.Value);
            InspectParam.JudgeStep= Convert.ToInt32(nud_judgeStep.Value);

        }

    }
}
