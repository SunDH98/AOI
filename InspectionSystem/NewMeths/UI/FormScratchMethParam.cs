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
    public partial class FormScratchMethParam : UserControl
    {
    
        public FormScratchMethParam(InspectMeths.InspectParam inspectParam, List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();

          
            if (inspectParam is InspectMeths.ScratchInspectParam)
            {
                scratchInspectParam = inspectParam as InspectMeths.ScratchInspectParam;
            }
            this.thresholdParams = thresholdParams;
            SetParam();

        }
        /// <summary>
        /// 检测参数
        /// </summary>
        InspectMeths.ScratchInspectParam scratchInspectParam = new InspectMeths.ScratchInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            ckb_breakLineUse.Checked = (scratchInspectParam.FuctionMode & 0x01) != 0 ? true : false;

            ppgt_param.SelectedObject = scratchInspectParam;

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
            scratchInspectParam.FuctionMode = ckb_breakLineUse.Checked ? scratchInspectParam.FuctionMode | (0x01) : scratchInspectParam.FuctionMode & (0xFE);
        
        }

    }
}
