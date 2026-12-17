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
    public partial class FormCryMoreMethParam : UserControl
    {
        public FormCryMoreMethParam()
        {
            InitializeComponent();
        }
        public FormCryMoreMethParam(InspectMeths.InspectParam cryMoreInspectParam, List<InspectMeths.ThresholdParam> thresholdParams,VisionInspectItem visionInspectItem,VisionInspectPlat visionInspectPlat)
        {
            InitializeComponent();
            if (cryMoreInspectParam is InspectMeths.CryMoreInspectParam)
            {
                this.cryMoreInspectParam = cryMoreInspectParam as InspectMeths.CryMoreInspectParam;
            }
            this.thresholdParams = thresholdParams;
            InspectPlat = visionInspectPlat;
            InspectItem = visionInspectItem;
            SetParam();
        }
        VisionInspectPlat InspectPlat;
        VisionInspectItem InspectItem;
        InspectMeths.CryMoreInspectParam cryMoreInspectParam = new InspectMeths.CryMoreInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;
        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            ckb_useCryMore.Checked = (cryMoreInspectParam.FuctionMode & 0x01) != 0 ? true : false;
            nud_topRation.Value = cryMoreInspectParam.TopRation;
            nud_downRation.Value = cryMoreInspectParam.DownRation;
            nud_leftRation.Value = cryMoreInspectParam.LeftRation;
            nud_rightRation.Value = cryMoreInspectParam.RightRation;
            nud_eroSize.Value = cryMoreInspectParam.EroSize;
         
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
            cryMoreInspectParam.FuctionMode = ckb_useCryMore.Checked ? cryMoreInspectParam.FuctionMode | (0x01) : cryMoreInspectParam.FuctionMode & (0xFE);
       

            cryMoreInspectParam.TopRation = Convert.ToInt32(nud_topRation.Value);
            cryMoreInspectParam.DownRation = Convert.ToInt32(nud_downRation.Value);
            cryMoreInspectParam.LeftRation = Convert.ToInt32(nud_leftRation.Value);
            cryMoreInspectParam.RightRation = Convert.ToInt32(nud_rightRation.Value);
            cryMoreInspectParam.EroSize = Convert.ToInt32(nud_eroSize.Value);
            //return cryMoreInspectParam;
        }

   
    }
}
