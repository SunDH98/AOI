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
    public partial class FormRegionCompleteParam : UserControl
    {
        public FormRegionCompleteParam(InspectMeths.InspectParam inspectParam)
        {
            InitializeComponent();
            if (inspectParam is InspectMeths.RegionCompleteInspectParam)
            {
                RegionCompleteInspectParam = inspectParam as InspectMeths.RegionCompleteInspectParam;
                SetParam();
            }

        }
        InspectMeths.RegionCompleteInspectParam RegionCompleteInspectParam = new InspectMeths.RegionCompleteInspectParam();
        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            for (int i = 0; i < gbx_LookType.Controls.Count; i++)
            {
                RadioButton radioButton = (RadioButton)gbx_LookType.Controls[i];
                if (radioButton.TabIndex == RegionCompleteInspectParam.LookType)
                {
                    radioButton.Checked = true;
                    break;
                }
            }
            ckb_use.Checked = (RegionCompleteInspectParam.FuctionMode & 0x01) != 0 ? true : false;
            txt_FilterSizeMin.Text = RegionCompleteInspectParam.FilterSizeMin.ToString();
            txt_FilterSizeMax.Text = RegionCompleteInspectParam.FilterSizeMax.ToString();
            nud_TMin.Value = Convert.ToDecimal(RegionCompleteInspectParam.Min);
            nud_TMax.Value = Convert.ToDecimal(RegionCompleteInspectParam.Max);
        }
        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            RegionCompleteInspectParam.FuctionMode = ckb_use.Checked ? RegionCompleteInspectParam.FuctionMode | (0x01) : RegionCompleteInspectParam.FuctionMode & (0xFE);
            RegionCompleteInspectParam.FilterSizeMin = Convert.ToDouble(txt_FilterSizeMin.Text);
            RegionCompleteInspectParam.FilterSizeMax = Convert.ToDouble(txt_FilterSizeMax.Text);
            RegionCompleteInspectParam.Min = Convert.ToDouble(nud_TMin.Value);
            RegionCompleteInspectParam.Max = Convert.ToDouble(nud_TMax.Value);
            for (int i = 0; i < gbx_LookType.Controls.Count; i++)
            {
                RadioButton radioButton = (RadioButton)gbx_LookType.Controls[i];
                if (radioButton.Checked)
                {
                    RegionCompleteInspectParam.LookType = radioButton.TabIndex;
                }
            }
        }
        #region 参数设置
        public void SetLookType(int index)
        {
            for (int i = 0; i < gbx_LookType.Controls.Count; i++)
            {
                RadioButton radioButton = (RadioButton)gbx_LookType.Controls[i];
                if (radioButton.TabIndex == index)
                {
                    radioButton.Checked = true;
                    break;
                }
            }
        }

        public void SetUse(bool value)
        {
            ckb_use.Checked = value;
        }

        public void SetFilterSizeMin(string value)
        {
            txt_FilterSizeMin.Text = value;
        }
        public void SetFilterSizeMax(string value)
        {
            txt_FilterSizeMax.Text = value;
        }
        public void SetTMin(string value)
        {
            nud_TMin.Value = Convert.ToDecimal(value);
        }
        public void SetTMax(string value)
        {
            nud_TMax.Value = Convert.ToDecimal(value);
        }
        #endregion
        #region 获取参数
        public int GetLookType()
        {
            for (int i = 0; i < gbx_LookType.Controls.Count; i++)
            {
                RadioButton radioButton = (RadioButton)gbx_LookType.Controls[i];
                if (radioButton.Checked)
                {
                    return radioButton.TabIndex;
                }
            }
            return 0;
        }

        public bool GetUse()
        {
            return ckb_use.Checked;
        }

        public string GetFilterSizeMin()
        {
            return txt_FilterSizeMin.Text;
        }
        public string GetFilterSizeMax()
        {
            return txt_FilterSizeMax.Text;
        }
        public string GetTMin()
        {
            return nud_TMin.Value.ToString();
        }
        public string GetTMax()
        {
            return nud_TMax.Value.ToString();
        }
        #endregion
    }
}
