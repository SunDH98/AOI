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
    public partial class FormCirlcleRingMethParam : UserControl
    {
        public FormCirlcleRingMethParam(InspectMeths.InspectParam thresholdInspectParam, List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();
            if (thresholdInspectParam is InspectMeths.CircleRingInspectParam)
            {
                this.thresholdInspectParam = thresholdInspectParam as InspectMeths.CircleRingInspectParam;
            }
            this.thresholdParams = thresholdParams;
            SetParam();
        }
        InspectMeths.CircleRingInspectParam thresholdInspectParam = new InspectMeths.CircleRingInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;


        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            cbx_use.Checked = (thresholdInspectParam.FuctionMode & 0x01) != 0 ? true : false;

            FormThresholdParam formThresholdParam = new FormThresholdParam(thresholdParams);
            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            gbx_thresholdParams.Controls.Add(formThresholdParam);

            ppgt_param.SelectedObject = thresholdInspectParam;
        }

        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            thresholdInspectParam.FuctionMode = cbx_use.Checked ? thresholdInspectParam.FuctionMode | (0x01) : thresholdInspectParam.FuctionMode & (0xFE);
        
        }
    }
}
