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
    public partial class FormLineThresholdMethParam : UserControl
    {
        public FormLineThresholdMethParam(InspectMeths.InspectParam lineThresholdInspectParam,List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();
            if (lineThresholdInspectParam is InspectMeths.LineThresholdInspectParam)
            {
                this.lineThresholdInspectParam = lineThresholdInspectParam as InspectMeths.LineThresholdInspectParam;
            }
            this.thresholdParams = thresholdParams;
          
            SetParam();
        }

        InspectMeths.LineThresholdInspectParam lineThresholdInspectParam = new InspectMeths.LineThresholdInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;
     
        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            ckb_useThreshold.Checked = (lineThresholdInspectParam.FuctionMode & 0x01) != 0 ? true : false;

            FormThresholdParam formThresholdParam = new FormThresholdParam(thresholdParams);
            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            gbx_thresholdParamDefect.Controls.Add(formThresholdParam);

            FormThresholdParam formThresholdParamRegion = new FormThresholdParam(lineThresholdInspectParam.thresholdParams);
            formThresholdParamRegion.Dock = DockStyle.Fill;
            formThresholdParamRegion.Show();
            gbx_thresholdParamRegion.Controls.Add(formThresholdParamRegion);

            ppgt_param.SelectedObject = lineThresholdInspectParam;
        }
        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            lineThresholdInspectParam.FuctionMode = ckb_useThreshold.Checked ? lineThresholdInspectParam.FuctionMode | (0x01) : lineThresholdInspectParam.FuctionMode & (0xFE);
          
        }
    }
}
