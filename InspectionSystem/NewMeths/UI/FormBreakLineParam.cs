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
    public partial class FormBreakLineParam : UserControl
    {
        public FormBreakLineParam()
        {
            InitializeComponent();

            cbx_breakLineType.DataSource = System.Enum.GetNames(typeof(Inspection_COW.PolarityType));
        }
        public FormBreakLineParam(InspectMeths.InspectParam inspectParam)
        {
            InitializeComponent();

            cbx_breakLineType.DataSource = System.Enum.GetNames(typeof(Inspection_COW.PolarityType));

            if (inspectParam is InspectMeths.BreakLineInspectParam)
            {
                breakLineInspectParam = inspectParam as InspectMeths.BreakLineInspectParam;
                SetParam();
            }



        }
        /// <summary>
        /// 检测参数
        /// </summary>
        InspectMeths.BreakLineInspectParam breakLineInspectParam = new InspectMeths.BreakLineInspectParam();

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            ckb_breakLineUse.Checked = (breakLineInspectParam.FuctionMode & 0x01) != 0 ? true : false;
            ckb_useLimitThres.Checked = (breakLineInspectParam.FuctionMode & 0x02) != 0 ? true : false;
            txt_breakLineRatio.Text = breakLineInspectParam.GainRatio.ToString();
            txt_breakLineTMax.Text = breakLineInspectParam.Max.ToString();
            txt_breakLineTMin.Text = breakLineInspectParam.Min.ToString();
            cbx_breakLineType.SelectedIndex = this.cbx_breakLineType.FindString(breakLineInspectParam.polarityType.ToString());
        }

        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            breakLineInspectParam.FuctionMode = ckb_breakLineUse.Checked ? breakLineInspectParam.FuctionMode | (0x01) : breakLineInspectParam.FuctionMode & (0xFE);
            breakLineInspectParam.FuctionMode = ckb_useLimitThres.Checked ? breakLineInspectParam.FuctionMode | (0x02) : breakLineInspectParam.FuctionMode & (0xFD);
            breakLineInspectParam.GainRatio = Convert.ToDouble(txt_breakLineRatio.Text);
            breakLineInspectParam.Min = Convert.ToDouble(txt_breakLineTMin.Text);
            breakLineInspectParam.Max = Convert.ToDouble(txt_breakLineTMax.Text);
            breakLineInspectParam.polarityType = (PolarityType)Enum.Parse(typeof(PolarityType), cbx_breakLineType.SelectedItem.ToString(), false);
        }



        public void SetUse(bool value)
        {
            ckb_breakLineUse.Checked = value;
        }

        public void SetUseLimit(bool value)
        {
            ckb_useLimitThres.Checked = value;
        }

        public void SetTMax(string value)
        {
            txt_breakLineTMax.Text = value.ToString();
        }
        public void SetTMin(string value)
        {
            txt_breakLineTMin.Text = value.ToString();
        }
        public void SetRatio(string value)
        {
            txt_breakLineRatio.Text = value.ToString();
        }
        public void SetPolarityType(string value)
        {
            cbx_breakLineType.SelectedIndex = this.cbx_breakLineType.FindString(value);
        }

        public bool GetUse()
        {
            return ckb_breakLineUse.Checked;
        }
        public bool GetLimitThresUse()
        {
            return ckb_useLimitThres.Checked;
        }

        public string GetTMax()
        {
            return txt_breakLineTMax.Text;
        }

        public string GetTMin()
        {
            return txt_breakLineTMin.Text;
        }
        public string GetRatio()
        {
            return txt_breakLineRatio.Text;
        }
        public string GetPolarityType()
        {
            return cbx_breakLineType.SelectedItem.ToString();
        }
    }
}
