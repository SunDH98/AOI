using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HalconDotNet;

namespace InspectionSystem.UI
{
    public partial class FormRegionClipMethParam : UserControl
    {
        HObject selectRegion = new HObject();
        HObject dispRegion = new HObject();
        HObject paintRegion = new HObject();
        
        VisionInspectItem globalInspectItem;
        VisionInspectPlat globalInspectPlat;
        VisionInspectDie globalInspectDie;

        public FormRegionClipMethParam(VisionInspectItem inspectItem)
        {
            InitializeComponent();

            this.globalInspectItem = inspectItem;

            Init();

            selectRegion.GenEmptyObj();
            dispRegion.GenEmptyObj();
            paintRegion.GenEmptyObj();
        }


        public FormRegionClipMethParam(VisionInspectPlat plat, VisionInspectItem inspectItem,InspectMeths.InspectParam regionClipInspectParam,List<InspectMeths.ThresholdParam> thresholdParams,VisionInspectDie inspectDie)
        {
            InitializeComponent();

            this.globalInspectItem = inspectItem;
            globalInspectPlat = plat;
            globalInspectDie = inspectDie;
            if (regionClipInspectParam is InspectMeths.RegionClipInspectParam)
            {
                this.regionClipInspectParam = regionClipInspectParam as InspectMeths.RegionClipInspectParam;
            }
            this.thresholdParams = thresholdParams;

            Init();
       

            selectRegion.GenEmptyObj();
            paintRegion.GenEmptyObj();
        }

        InspectMeths.RegionClipInspectParam regionClipInspectParam=new InspectMeths.RegionClipInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;
      
        private void Init()
        {
            SetParam();
        }

     
        private void FormRegionClipParam_Load(object sender, EventArgs e)
        {
            HOperatorSet.SetPart(hWind.HalconWindow, 0, 0, globalInspectItem.inspectItemParam.CartImageHeight - 1, globalInspectItem.inspectItemParam.CartImageWidth - 1);
            HOperatorSet.SetColor(hWind.HalconWindow, "blue");
            HOperatorSet.DispObj(dispRegion, hWind.HalconWindow);
        }

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            ckb_use.Checked = (regionClipInspectParam.FuctionMode & 0x01) != 0 ? true : false;

            dispRegion = regionClipInspectParam.ClipRegion.Clone();

            FormThresholdParam formThresholdParam = new FormThresholdParam(thresholdParams);
            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            gbx_thresholdParams.Controls.Add(formThresholdParam);

            ppgt_inspectParam.SelectedObject = regionClipInspectParam;
        }

        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            regionClipInspectParam.FuctionMode = ckb_use.Checked ? regionClipInspectParam.FuctionMode | (0x01) : regionClipInspectParam.FuctionMode & (0xFE);
       
            regionClipInspectParam.ClipRegion = dispRegion.Clone();

        }

     
        private void btn_setDIffRegion_Click(object sender, EventArgs e)
        {
            FormCartRegionManager formRegionManager = new FormCartRegionManager(regionClipInspectParam.ClipRegion, globalInspectPlat, globalInspectItem, globalInspectDie);
            formRegionManager.ShowDialog();
            if (formRegionManager.DialogResult == DialogResult.Cancel)
            {
                dispRegion = formRegionManager.GetManagerRegion();
                hWind.ClearROI();
                hWind.DispObj(dispRegion);
                MessageBox.Show("编辑区域已获取");
            }
        }
    }
}
