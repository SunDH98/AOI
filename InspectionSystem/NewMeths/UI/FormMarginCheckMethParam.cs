using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InspectionSystem.InspectMeths;

namespace InspectionSystem.UI
{
    public partial class FormMarginCheckMethParam : UserControl
    {
        public FormMarginCheckMethParam(InspectMeths.InspectParam thresholdInspectParam, List<InspectMeths.ThresholdParam> thresholdParams, VisionInspectItem inspectItem)
        {
            InitializeComponent();
            if (thresholdInspectParam is InspectMeths.MarginCheckInspectParam)
            {
                this.Param = thresholdInspectParam as InspectMeths.MarginCheckInspectParam;
            }
            this.thresholdParams = thresholdParams;
            InspectItem = inspectItem;
            ppgt_inspectParam.SelectedObject = thresholdInspectParam;
            SetParam();
        }
        InspectMeths.MarginCheckInspectParam Param = new InspectMeths.MarginCheckInspectParam();
        VisionInspectItem InspectItem;
        List<InspectMeths.ThresholdParam> thresholdParams;
        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            cbx_use.Checked = (Param.FuctionMode & 0x01) != 0 ? true : false;
            nud_zoomSize.Value = Param.ZoomSize;
            cbx_useZoom.Checked = Param.ZoomRegion;

            FormThresholdParam formThresholdParam = new FormThresholdParam(thresholdParams);
            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            gbx_thresholdParams.Controls.Add(formThresholdParam);

        }
        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            Param.FuctionMode = cbx_use.Checked ? Param.FuctionMode | (0x01) : Param.FuctionMode & (0xFE);
            Param.ZoomSize = Convert.ToInt32(nud_zoomSize.Value);
            Param.ZoomRegion = cbx_useZoom.Checked;
        }

        private void btn_setDIffRegion_Click(object sender, EventArgs e)
        {
            FormRegionManager formRegionManager = new FormRegionManager(Param.IgnoreRegion, InspectItem);
            formRegionManager.ShowDialog();
            if (formRegionManager.DialogResult == DialogResult.Cancel)
            {
                Param.IgnoreRegion = formRegionManager.ManagerRegion;
                MessageBox.Show("编辑区域已保存");
            }
        }
    }
}
