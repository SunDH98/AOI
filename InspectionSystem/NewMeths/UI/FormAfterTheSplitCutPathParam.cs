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
    public partial class FormAfterTheSplitCutPathParam : UserControl
    {
        public FormAfterTheSplitCutPathParam(InspectMeths.InspectParam inspectParam, List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();

            
            if (inspectParam is InspectMeths.AfterTheSplitCutPathInspectParam)
            {
                AfterTheSplitCutPathInspect = inspectParam as InspectMeths.AfterTheSplitCutPathInspectParam;
            }
            this.thresholdParams = thresholdParams;


            SetParam();
        }

        InspectMeths.AfterTheSplitCutPathInspectParam AfterTheSplitCutPathInspect = new InspectMeths.AfterTheSplitCutPathInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;
        private void SetParam()
        {
            ckb_SplitCuteUse.Checked = (AfterTheSplitCutPathInspect.FuctionMode & 0x01) != 0 ? true : false;
            ckb_SingleGrayValue.Checked = AfterTheSplitCutPathInspect.SingleGrayValue;
           
           ROWDown1.Value = Convert.ToDecimal(AfterTheSplitCutPathInspect.Row);
            COLDown1.Value= Convert.ToDecimal(AfterTheSplitCutPathInspect.Col);
            CloseUpDown1.Value = Convert.ToDecimal(AfterTheSplitCutPathInspect.Closing);
            InnerUpDown1.Value = Convert.ToDecimal(AfterTheSplitCutPathInspect.InnerRect);
            SmallUpDown1.Value = Convert.ToDecimal(AfterTheSplitCutPathInspect.SmallRect);
            GrayValueUpDown1.Value = Convert.ToDecimal(AfterTheSplitCutPathInspect.GrayValue);

            UI.FormThresholdParam formThresholdParam = new UI.FormThresholdParam(thresholdParams);

            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            pnl_thresholdParams.Controls.Add(formThresholdParam);
        }

        public void SaveParam()
        {

            AfterTheSplitCutPathInspect.FuctionMode = ckb_SplitCuteUse.Checked ? AfterTheSplitCutPathInspect.FuctionMode | (0x01) : AfterTheSplitCutPathInspect.FuctionMode & (0xFE);
            AfterTheSplitCutPathInspect.SingleGrayValue = ckb_SingleGrayValue.Checked;

            AfterTheSplitCutPathInspect.Row = Convert.ToDouble((double)ROWDown1.Value);
            AfterTheSplitCutPathInspect.Col = Convert.ToDouble((double)COLDown1.Value);
            AfterTheSplitCutPathInspect.Closing= Convert.ToDouble((double)CloseUpDown1.Value);
            AfterTheSplitCutPathInspect.InnerRect = Convert.ToDouble((double)InnerUpDown1.Value);
            AfterTheSplitCutPathInspect.SmallRect = Convert.ToDouble((double)SmallUpDown1.Value);
            AfterTheSplitCutPathInspect.GrayValue= Convert.ToDouble((double)GrayValueUpDown1.Value);
        }


    }
}
