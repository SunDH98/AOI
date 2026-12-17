using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Inspection_COW.UI
{
    public partial class FormDeepThresholdMethParam : UserControl
    {
        public FormDeepThresholdMethParam(InspectMeths.InspectParam inspectParam, List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();
        

            if (inspectParam is InspectMeths.DeepThresholdInspectParam)
            {
                breakLineInspectParam = inspectParam as InspectMeths.DeepThresholdInspectParam;
            }
            this.thresholdParams = thresholdParams;
            SetParam();
        }
        /// <summary>
        /// 检测参数
        /// </summary>
        InspectMeths.DeepThresholdInspectParam breakLineInspectParam = new InspectMeths.DeepThresholdInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;


        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            ckb_isUse.Checked = (breakLineInspectParam.FuctionMode & 0x01) != 0 ? true : false;
            ckb_useAllThreshold.Checked = (breakLineInspectParam.FuctionMode & 0x02) != 0 ? true : false;
            txt_clipWidth.Text = breakLineInspectParam.ClipWidth.ToString();
            txt_clipHeight.Text = breakLineInspectParam.ClipHeight.ToString();
         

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
            breakLineInspectParam.FuctionMode = ckb_isUse.Checked ? breakLineInspectParam.FuctionMode | (0x01) : breakLineInspectParam.FuctionMode & (0xFE);
            breakLineInspectParam.FuctionMode = ckb_useAllThreshold.Checked ? breakLineInspectParam.FuctionMode | (0x02) : breakLineInspectParam.FuctionMode & (0xFD);
            breakLineInspectParam.ClipWidth = Convert.ToInt32(txt_clipWidth.Text);
            breakLineInspectParam.ClipHeight = Convert.ToInt32(txt_clipHeight.Text);
      
        }
    }
}
