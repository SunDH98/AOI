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
    public partial class FormColorDiffMethParam : UserControl
    {
        public FormColorDiffMethParam(InspectMeths.InspectParam inspectParam)
        {
            InitializeComponent();

            if (inspectParam is InspectMeths.ColorDiffInspectParam)
            {
                colorDiffInspectParam = inspectParam as InspectMeths.ColorDiffInspectParam;
            }
           
            SetParam();
        }

        /// <summary>
        /// 检测参数
        /// </summary>
        InspectMeths.ColorDiffInspectParam colorDiffInspectParam = new InspectMeths.ColorDiffInspectParam();

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            ckb_isUse.Checked = (colorDiffInspectParam.FuctionMode & 0x01) != 0 ? true : false;
            ckb_addH.Checked = (colorDiffInspectParam.FuctionMode & 0x02) != 0 ? true : false;
            ckb_addS.Checked = (colorDiffInspectParam.FuctionMode & 0x04) != 0 ? true : false;
            ckb_addV.Checked = (colorDiffInspectParam.FuctionMode & 0x08) != 0 ? true : false;
            ckb_addR.Checked = (colorDiffInspectParam.FuctionMode & 0x10) != 0 ? true : false;
            ckb_addG.Checked = (colorDiffInspectParam.FuctionMode & 0x20) != 0 ? true : false;
            ckb_addB.Checked = (colorDiffInspectParam.FuctionMode & 0x40) != 0 ? true : false;

            cbx_diffColor.Checked = colorDiffInspectParam.DiffColor;
       

            nud_hMax.Value = colorDiffInspectParam.Hmax;
            nud_hMin.Value = colorDiffInspectParam.Hmin;
            nud_sMax.Value = colorDiffInspectParam.Smax;
            nud_sMin.Value = colorDiffInspectParam.Smin;
            nud_vMax.Value = colorDiffInspectParam.Vmax;
            nud_vMin.Value = colorDiffInspectParam.Vmin;

            nud_rMax.Value = colorDiffInspectParam.Rmax;
            nud_rMin.Value = colorDiffInspectParam.Rmin;
            nud_gMax.Value = colorDiffInspectParam.Gmax;
            nud_gMin.Value = colorDiffInspectParam.Gmin;
            nud_bMax.Value = colorDiffInspectParam.Bmax;
            nud_bMin.Value = colorDiffInspectParam.Bmin;


            cbx_hLimitUse.Checked = colorDiffInspectParam.HLimitUse;
            cbx_sLimitUse.Checked = colorDiffInspectParam.SLimitUse;
            cbx_vLimitUse.Checked = colorDiffInspectParam.VLimitUse;
            cbx_rLimitUse.Checked = colorDiffInspectParam.RLimitUse;
            cbx_gLimitUse.Checked = colorDiffInspectParam.GLimitUse;
            cbx_bLimitUse.Checked = colorDiffInspectParam.BLimitUse;


            cbx_hGainUse.Checked = colorDiffInspectParam.HGainUse;
            cbx_sGainUse.Checked = colorDiffInspectParam.SGainUse;
            cbx_vGainUse.Checked = colorDiffInspectParam.VGainUse;
            cbx_rGainUse.Checked = colorDiffInspectParam.RGainUse;
            cbx_gGainUse.Checked = colorDiffInspectParam.GGainUse;
            cbx_bGainUse.Checked = colorDiffInspectParam.BGainUse;

            nud_hGain.Value = Convert.ToDecimal(colorDiffInspectParam.HGain);
            nud_sGain.Value = Convert.ToDecimal(colorDiffInspectParam.SGain);
            nud_vGain.Value = Convert.ToDecimal(colorDiffInspectParam.VGain);
            nud_rGain.Value = Convert.ToDecimal(colorDiffInspectParam.RGain);
            nud_gGain.Value = Convert.ToDecimal(colorDiffInspectParam.GGain);
            nud_bGain.Value = Convert.ToDecimal(colorDiffInspectParam.BGain);

            nud_hGainType.Value = colorDiffInspectParam.HGainType;
            nud_sGainType.Value = colorDiffInspectParam.SGainType;
            nud_vGainType.Value = colorDiffInspectParam.VGainType;
            nud_rGainType.Value = colorDiffInspectParam.RGainType;
            nud_gGainType.Value = colorDiffInspectParam.GGainType;
            nud_bGainType.Value = colorDiffInspectParam.BGainType;



            cbx_hClip.Checked = colorDiffInspectParam.HClip;
            cbx_sClip.Checked = colorDiffInspectParam.SClip;
            cbx_vClip.Checked = colorDiffInspectParam.VClip;
            cbx_rClip.Checked = colorDiffInspectParam.RClip;
            cbx_gClip.Checked = colorDiffInspectParam.GClip;
            cbx_bClip.Checked = colorDiffInspectParam.BClip;

            nud_hClipSize.Value= colorDiffInspectParam.HClipSize;
            nud_sClipSize.Value = colorDiffInspectParam.SClipSize;
            nud_vClipSize.Value = colorDiffInspectParam.VClipSize;
            nud_rClipSize.Value = colorDiffInspectParam.RClipSize;
            nud_gClipSize.Value = colorDiffInspectParam.GClipSize;
            nud_bClipSize.Value = colorDiffInspectParam.BClipSize;

            nud_hSafe.Value = colorDiffInspectParam.HSafe;
            nud_sSafe.Value = colorDiffInspectParam.SSafe;
            nud_vSafe.Value = colorDiffInspectParam.VSafe;
            nud_rSafe.Value = colorDiffInspectParam.RSafe;
            nud_gSafe.Value = colorDiffInspectParam.GSafe;
            nud_bSafe.Value = colorDiffInspectParam.BSafe;

            cbx_enableDefectSizeFilter.Checked = colorDiffInspectParam.EnalbeDefectFilterSize;
            nud_defectFilterSizeMax.Value = Convert.ToDecimal(colorDiffInspectParam.DefectFilterSizeMax);
            nud_defectFilterSizeMin.Value = Convert.ToDecimal(colorDiffInspectParam.DefectFilterSizeMin);
        }

        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            colorDiffInspectParam.FuctionMode = ckb_isUse.Checked ? colorDiffInspectParam.FuctionMode | (0x01) : colorDiffInspectParam.FuctionMode & (0xFE);
            colorDiffInspectParam.FuctionMode = ckb_addH.Checked ? colorDiffInspectParam.FuctionMode | (0x02) : colorDiffInspectParam.FuctionMode & (0xFD);
            colorDiffInspectParam.FuctionMode = ckb_addS.Checked ? colorDiffInspectParam.FuctionMode | (0x04) : colorDiffInspectParam.FuctionMode & (0xFB);
            colorDiffInspectParam.FuctionMode = ckb_addV.Checked ? colorDiffInspectParam.FuctionMode | (0x08) : colorDiffInspectParam.FuctionMode & (0xF7);

            colorDiffInspectParam.FuctionMode = ckb_addR.Checked ? colorDiffInspectParam.FuctionMode | (0x10) : colorDiffInspectParam.FuctionMode & (0xEF);
            colorDiffInspectParam.FuctionMode = ckb_addG.Checked ? colorDiffInspectParam.FuctionMode | (0x20) : colorDiffInspectParam.FuctionMode & (0xDF);
            colorDiffInspectParam.FuctionMode = ckb_addB.Checked ? colorDiffInspectParam.FuctionMode | (0x40) : colorDiffInspectParam.FuctionMode & (0xBF);
            
            colorDiffInspectParam.DiffColor = cbx_diffColor.Checked;


            colorDiffInspectParam.Hmax = Convert.ToInt16(nud_hMax.Value);
            colorDiffInspectParam.Hmin = Convert.ToInt16(nud_hMin.Value);
            colorDiffInspectParam.Smax = Convert.ToInt16(nud_sMax.Value);
            colorDiffInspectParam.Smin = Convert.ToInt16(nud_sMin.Value);
            colorDiffInspectParam.Vmax = Convert.ToInt16(nud_vMax.Value);
            colorDiffInspectParam.Vmin = Convert.ToInt16(nud_vMin.Value);

            colorDiffInspectParam.Rmax = Convert.ToInt16(nud_rMax.Value);
            colorDiffInspectParam.Rmin = Convert.ToInt16(nud_rMin.Value);
            colorDiffInspectParam.Gmax = Convert.ToInt16(nud_gMax.Value);
            colorDiffInspectParam.Gmin = Convert.ToInt16(nud_gMin.Value);
            colorDiffInspectParam.Bmax = Convert.ToInt16(nud_bMax.Value);
            colorDiffInspectParam.Bmin = Convert.ToInt16(nud_bMin.Value);

            colorDiffInspectParam.HLimitUse = cbx_hLimitUse.Checked;
            colorDiffInspectParam.SLimitUse = cbx_sLimitUse.Checked;
            colorDiffInspectParam.VLimitUse = cbx_vLimitUse.Checked;
            colorDiffInspectParam.RLimitUse = cbx_rLimitUse.Checked;
            colorDiffInspectParam.GLimitUse = cbx_gLimitUse.Checked;
            colorDiffInspectParam.BLimitUse = cbx_bLimitUse.Checked;


            colorDiffInspectParam.HGainUse = cbx_hGainUse.Checked;
            colorDiffInspectParam.SGainUse = cbx_sGainUse.Checked;
            colorDiffInspectParam.VGainUse = cbx_vGainUse.Checked;
            colorDiffInspectParam.RGainUse = cbx_rGainUse.Checked;
            colorDiffInspectParam.GGainUse = cbx_gGainUse.Checked;
            colorDiffInspectParam.BGainUse = cbx_bGainUse.Checked;

            colorDiffInspectParam.HGain = Convert.ToDouble(nud_hGain.Value);
            colorDiffInspectParam.SGain = Convert.ToDouble(nud_sGain.Value);
            colorDiffInspectParam.VGain = Convert.ToDouble(nud_vGain.Value);
            colorDiffInspectParam.RGain = Convert.ToDouble(nud_rGain.Value);
            colorDiffInspectParam.GGain = Convert.ToDouble(nud_gGain.Value);
            colorDiffInspectParam.BGain = Convert.ToDouble(nud_bGain.Value);

            colorDiffInspectParam.HGainType = Convert.ToInt16(nud_hGainType.Value);
            colorDiffInspectParam.SGainType = Convert.ToInt16(nud_sGainType.Value);
            colorDiffInspectParam.VGainType = Convert.ToInt16(nud_vGainType.Value);
            colorDiffInspectParam.RGainType = Convert.ToInt16(nud_rGainType.Value);
            colorDiffInspectParam.GGainType = Convert.ToInt16(nud_gGainType.Value);
            colorDiffInspectParam.BGainType = Convert.ToInt16(nud_bGainType.Value);

            colorDiffInspectParam.HClip = cbx_hClip.Checked;
            colorDiffInspectParam.SClip = cbx_sClip.Checked;
            colorDiffInspectParam.VClip = cbx_vClip.Checked;
            colorDiffInspectParam.RClip = cbx_rClip.Checked;
            colorDiffInspectParam.GClip = cbx_gClip.Checked;
            colorDiffInspectParam.BClip = cbx_bClip.Checked;

            colorDiffInspectParam.HClipSize = Convert.ToInt32(nud_hClipSize.Value);
            colorDiffInspectParam.SClipSize = Convert.ToInt32(nud_sClipSize.Value);
            colorDiffInspectParam.VClipSize = Convert.ToInt32(nud_vClipSize.Value);
            colorDiffInspectParam.RClipSize = Convert.ToInt32(nud_rClipSize.Value);
            colorDiffInspectParam.GClipSize = Convert.ToInt32(nud_gClipSize.Value);
            colorDiffInspectParam.BClipSize = Convert.ToInt32(nud_bClipSize.Value);

            colorDiffInspectParam.HSafe = Convert.ToInt32(nud_hSafe.Value);
            colorDiffInspectParam.SSafe = Convert.ToInt32(nud_sSafe.Value);
            colorDiffInspectParam.VSafe = Convert.ToInt32(nud_vSafe.Value);
            colorDiffInspectParam.RSafe = Convert.ToInt32(nud_rSafe.Value);
            colorDiffInspectParam.GSafe = Convert.ToInt32(nud_gSafe.Value);
            colorDiffInspectParam.BSafe = Convert.ToInt32(nud_bSafe.Value);


            colorDiffInspectParam.EnalbeDefectFilterSize = cbx_enableDefectSizeFilter.Checked;
            colorDiffInspectParam.DefectFilterSizeMax = (double)nud_defectFilterSizeMax.Value;
            colorDiffInspectParam.DefectFilterSizeMin = (double)nud_defectFilterSizeMin.Value;
        }

        private void Ckb_isUse_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void FormColorDiffMethParam_Load(object sender, EventArgs e)
        {

        }
    }
}
