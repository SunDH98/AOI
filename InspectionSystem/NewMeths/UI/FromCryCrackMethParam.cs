using HalconDotNet;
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
    public partial class FromCryCrackMethParam : UserControl
    {
        public FromCryCrackMethParam(InspectMeths.Meth_CryCrack meth_cryCrack, VisionInspectPlat inspectPlat, VisionInspectItem inspectItem,VisionInspectDie die,CartoonRegion region)
        {
            InitializeComponent();
            this.meth_CryCrack = meth_cryCrack;
            this.InspectItem = inspectItem;
            this.InspectPlat = inspectPlat;
            this.Die = die;
            this.Region = region;
            SetParam();
        }
        InspectMeths.Meth_CryCrack meth_CryCrack;
    
        VisionInspectItem InspectItem;
        VisionInspectPlat InspectPlat;
        VisionInspectDie Die;
        CartoonRegion Region;
        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            cbx_use.Checked = (meth_CryCrack.inspectParam.FuctionMode & 0x01) != 0 ? true : false;
        
            ppgt_inspectParam.SelectedObject = meth_CryCrack.inspectParam;

            FormThresholdParam formThresholdParam = new FormThresholdParam(meth_CryCrack.thresholdParams);
            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            gbx_thresholdParams.Controls.Add(formThresholdParam);
        }
        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()

        {
            meth_CryCrack.inspectParam.FuctionMode = cbx_use.Checked ? meth_CryCrack.inspectParam.FuctionMode | (0x01) : meth_CryCrack.inspectParam.FuctionMode & (0xFE);
            if (!meth_CryCrack.inspectParam.ClipRegion.IsInitialized())
            {
                HOperatorSet.GenEmptyObj(out meth_CryCrack.inspectParam.ClipRegion);
            }
            HOperatorSet.WriteRegion(meth_CryCrack.inspectParam.ClipRegion, meth_CryCrack.ClipRegionFilePath);

        }
        private void FromCryCrackMethParam_Load(object sender, EventArgs e)
        {

        }

        private void btn_setDIffRegion_Click(object sender, EventArgs e)
        {
            FormCartRegionManager formRegionManager = new FormCartRegionManager(Region.RegionName, InspectPlat, InspectItem, Die);
            formRegionManager.ShowDialog();
            if (formRegionManager.DialogResult == DialogResult.Cancel)
            {
                meth_CryCrack.inspectParam.ClipRegion = formRegionManager.GetManagerRegion();
                MessageBox.Show("编辑区域已保存");
            }
        }
    }
}
