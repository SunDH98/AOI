using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectionSystem.UI
{
    public partial class FormGrainoutburstMethParam : UserControl
    {
        public FormGrainoutburstMethParam(InspectMeths.InspectParam inspectParam, List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();
            if(inspectParam is InspectMeths.GrainoutburshInspectParam)
            {
                grainoutburshInspect = inspectParam as InspectMeths.GrainoutburshInspectParam;
            }
            this.thresholdParams = thresholdParams;


            SetParam();
        }


        InspectMeths.GrainoutburshInspectParam grainoutburshInspect = new InspectMeths.GrainoutburshInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;


        private void SetParam()
        {
            ckb_breakLineUse.Checked = (grainoutburshInspect.FuctionMode & 0x01) != 0 ? true : false;

            ckb_TopUse.Checked = grainoutburshInspect.UseTop;
            ckb_LeftUse.Checked = grainoutburshInspect.UseLeft;
            ckb_BottomUse.Checked = grainoutburshInspect.UseBottom;
            ckb_RightUse.Checked = grainoutburshInspect.UseRight;


            TopUpDown1.Value = Convert.ToDecimal(grainoutburshInspect.TopIlluminate);
            BottomUpDown2.Value = Convert.ToDecimal(grainoutburshInspect.BottomIlluminate);
            LeftUpDown3.Value = Convert.ToDecimal(grainoutburshInspect.LeftIlluminate);
            RightUpDown4.Value = Convert.ToDecimal(grainoutburshInspect.RightIlluminate);
            ClosingDown4.Value = Convert.ToDecimal(grainoutburshInspect.ClosingRectangle);
            ckb_PolCrysTalLineUse.Checked = grainoutburshInspect.PolCrysTalLine;
            ckb_WAndHUse.Checked = grainoutburshInspect.UseWAndH;

            ckb_Cut.Checked = grainoutburshInspect.CutUse;
            CutDown2.Value = Convert.ToDecimal(grainoutburshInspect.CutLong);

            UI.FormThresholdParam formThresholdParam = new UI.FormThresholdParam(thresholdParams);

            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            pnl_thresholdParams.Controls.Add(formThresholdParam);
        }

        public void SaveParam()
        {
            grainoutburshInspect.FuctionMode = ckb_breakLineUse.Checked ? grainoutburshInspect.FuctionMode | (0x01) : grainoutburshInspect.FuctionMode & (0xFE);

            grainoutburshInspect.UseTop = ckb_TopUse.Checked;
            grainoutburshInspect.UseBottom = ckb_BottomUse.Checked;
            grainoutburshInspect.UseLeft = ckb_LeftUse.Checked;
            grainoutburshInspect.UseRight = ckb_RightUse.Checked;
            grainoutburshInspect.PolCrysTalLine = ckb_PolCrysTalLineUse.Checked;

            grainoutburshInspect.TopIlluminate = Convert.ToDouble((double)TopUpDown1.Value);
            grainoutburshInspect.BottomIlluminate = Convert.ToDouble((double)BottomUpDown2.Value);
            grainoutburshInspect.LeftIlluminate = Convert.ToDouble((double)LeftUpDown3.Value);
            grainoutburshInspect.RightIlluminate = Convert.ToDouble((double)RightUpDown4.Value);
            grainoutburshInspect.ClosingRectangle = Convert.ToDouble((double)ClosingDown4.Value);
            grainoutburshInspect.UseWAndH = ckb_WAndHUse.Checked;

            grainoutburshInspect.CutUse = ckb_Cut.Checked;
            grainoutburshInspect.CutLong= Convert.ToDouble((double)(CutDown2.Value));

        }
    }
}
