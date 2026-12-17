using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectionSystem.UI
{
    public partial class FormThinkLineMethParam : UserControl
    {
        public FormThinkLineMethParam(InspectMeths.InspectParam thinkLineInspectParam, List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();
            if (thinkLineInspectParam is InspectMeths.ThinkLineInspectParam)
            {
                this.thinkLineInspectParam = thinkLineInspectParam as InspectMeths.ThinkLineInspectParam;
            }
            this.thresholdParams = thresholdParams;
            SetParam();
        }
        InspectMeths.ThinkLineInspectParam thinkLineInspectParam = new InspectMeths.ThinkLineInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            cbx_use.Checked = (thinkLineInspectParam.FuctionMode & 0x01) != 0 ? true : false;

            FormThresholdParam formThresholdParam = new FormThresholdParam(thresholdParams);
            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            gbx_thresholdParams.Controls.Add(formThresholdParam);


            ppgt_param.SelectedObject = thinkLineInspectParam;
        }

        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            thinkLineInspectParam.FuctionMode = cbx_use.Checked ? thinkLineInspectParam.FuctionMode | (0x01) : thinkLineInspectParam.FuctionMode & (0xFE);
          
        }
    }
}
