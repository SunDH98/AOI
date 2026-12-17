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
    public partial class FormCryMoreParam : UserControl
    {
        public FormCryMoreParam()
        {
            InitializeComponent();
        }
        public FormCryMoreParam(InspectMeths.InspectParam cryMoreInspectParam)
        {
            InitializeComponent();
            if (cryMoreInspectParam is InspectMeths.CryMoreInspectParam)
            {
                this.cryMoreInspectParam = cryMoreInspectParam as InspectMeths.CryMoreInspectParam;
            }
           
            SetParam();
        }


        InspectMeths.CryMoreInspectParam cryMoreInspectParam = new InspectMeths.CryMoreInspectParam();
        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            ckb_useCryMore.Checked = (cryMoreInspectParam.FuctionMode & 0x01) != 0 ? true : false;
            txt_cryMoreWidthRation.Text = cryMoreInspectParam.WidthRation.ToString();
            txt_cryMoreHeightRation.Text = cryMoreInspectParam.HeightRation.ToString();
            txt_cryMoreEroWidthSize.Text = cryMoreInspectParam.EroWidthSize.ToString();
            txt_cryMoreEroHeightSize.Text = cryMoreInspectParam.EroHeightSize.ToString();
            txt_cryMoreThdMax.Text = cryMoreInspectParam.ThresMax.ToString();
            txt_cryMoreThdMin.Text = cryMoreInspectParam.ThresMin.ToString();
        }

        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            cryMoreInspectParam.FuctionMode = ckb_useCryMore.Checked ? cryMoreInspectParam.FuctionMode | (0x01) : cryMoreInspectParam.FuctionMode & (0xFE);
            cryMoreInspectParam.WidthRation = Convert.ToDouble(txt_cryMoreWidthRation.Text);
            cryMoreInspectParam.HeightRation = Convert.ToDouble(txt_cryMoreHeightRation.Text);
            cryMoreInspectParam.EroWidthSize= Convert.ToDouble(txt_cryMoreEroWidthSize.Text);
            cryMoreInspectParam.EroHeightSize= Convert.ToDouble(txt_cryMoreEroHeightSize.Text);
            cryMoreInspectParam.ThresMax= Convert.ToDouble(txt_cryMoreThdMax.Text);
            cryMoreInspectParam.ThresMin = Convert.ToDouble(txt_cryMoreThdMin.Text);

            //return cryMoreInspectParam;
        }


        public void SetWidthRation(string value)
        {
            txt_cryMoreWidthRation.Text = value;
        }
        public void SetHeightRation(string value)
        {
            txt_cryMoreHeightRation.Text = value;
        }
        public void SetEroWidthSize(string value)
        {
            txt_cryMoreEroWidthSize.Text = value;
        }
        public void SetEroHeightSize(string value)
        {
            txt_cryMoreEroHeightSize.Text = value;
        }
        public void SetThdMax(string value)
        {
            txt_cryMoreThdMax.Text = value;
        }
        public void SetThdMin(string value)
        {
            txt_cryMoreThdMin.Text = value;
        }
        public void SetUse(bool value)
        {
            ckb_useCryMore.Checked = value;
        }



        public string GetWidthRation()
        {
            return txt_cryMoreWidthRation.Text;
        }
        public string GetHeightRation()
        {
            return txt_cryMoreHeightRation.Text;
        }
        public string GetEroWidthSize()
        {
            return txt_cryMoreEroWidthSize.Text;
        }
        public string GetEroHeightSize()
        {
            return txt_cryMoreEroHeightSize.Text;
        }
        public string GetThdMax()
        {
            return txt_cryMoreThdMax.Text;
        }
        public string GetThdMin()
        {
            return txt_cryMoreThdMin.Text;
        }
        public bool GetUse()
        {
            return ckb_useCryMore.Checked;
        }


    }
}
