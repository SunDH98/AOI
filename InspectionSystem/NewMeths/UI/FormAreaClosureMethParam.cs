using InspectionSystem.InspectMeths;
using InspectionSystem.UI;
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
    public partial class FormAreaClosureMethParam : UserControl
    {

        public FormAreaClosureMethParam(InspectMeths.InspectParam thresholdInspectParam, List<InspectMeths.ThresholdParam> thresholdParams)
        {
            InitializeComponent();
            if (thresholdInspectParam is InspectMeths.AreaClosureInspectParam)
            {
                this.thresholdInspectParam = thresholdInspectParam as InspectMeths.AreaClosureInspectParam;
            }
            this.thresholdParams = thresholdParams;
        
            SetParam();
        }
        InspectMeths.AreaClosureInspectParam thresholdInspectParam = new InspectMeths.AreaClosureInspectParam();
        List<InspectMeths.ThresholdParam> thresholdParams;

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            cbx_use.Checked = (thresholdInspectParam.FuctionMode & 0x01) != 0 ? true : false;

            nud_zoomSize.Value = thresholdInspectParam.ZoomSize ;
            cbx_useZoom.Checked = thresholdInspectParam.ZoomRegion;

            nud_outContourZoomSize.Value = thresholdInspectParam.OutZoomSize;
            cbx_outContourZoom.Checked = thresholdInspectParam.OutZoomRegion;

            nud_innerContourZoomSize.Value = thresholdInspectParam.InnerZoomSize;
            cbx_innerContourZoom.Checked = thresholdInspectParam.InnerZoomRegion;

            nud_connectSize.Value = thresholdInspectParam.ConnactSize;
            nud_clipHW.Value = thresholdInspectParam.ClipWH;
            nud_defectJudgeSize.Value = (decimal)thresholdInspectParam.DefectJudgeSize;

            cbx_defectFilter.Checked = thresholdInspectParam.EnableDefectFilter;
            nud_judgeFilterSize.Value = thresholdInspectParam.MinDefectSize;
            nud_defectRatio.Value = thresholdInspectParam.MinDefectAnisometry;
            nud_defectJudgeArea.Value = thresholdInspectParam.DefectJudgeArea;

            FormThresholdParam formThresholdParam = new FormThresholdParam(thresholdParams);
            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            pnl_thres.Controls.Add(formThresholdParam);

       
        }
        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            thresholdInspectParam.FuctionMode = cbx_use.Checked ? thresholdInspectParam.FuctionMode | (0x01) : thresholdInspectParam.FuctionMode & (0xFE);
            
            thresholdInspectParam.ZoomSize = Convert.ToInt32(nud_zoomSize.Value);
            thresholdInspectParam.ZoomRegion = cbx_useZoom.Checked;
            thresholdInspectParam.InnerZoomSize = Convert.ToInt32(nud_innerContourZoomSize.Value);
            thresholdInspectParam.InnerZoomRegion = cbx_innerContourZoom.Checked;
            thresholdInspectParam.OutZoomSize = Convert.ToInt32(nud_outContourZoomSize.Value);
            thresholdInspectParam.OutZoomRegion = cbx_outContourZoom.Checked;

            thresholdInspectParam.ConnactSize = Convert.ToInt32(nud_connectSize.Value);
            thresholdInspectParam.ClipWH = Convert.ToInt32(nud_clipHW.Value);
            thresholdInspectParam.DefectJudgeSize = (double)nud_defectJudgeSize.Value;

            thresholdInspectParam.EnableDefectFilter = cbx_defectFilter.Checked;
            thresholdInspectParam.MinDefectSize = Convert.ToInt32(nud_judgeFilterSize.Value);
            thresholdInspectParam.MinDefectAnisometry = Convert.ToInt32(nud_defectRatio.Value);
            thresholdInspectParam.DefectJudgeArea = Convert.ToInt32(nud_defectJudgeArea.Value);
        }

        private void nud_defectJudgeSize_ValueChanged(object sender, EventArgs e)
        {

        }
    }

  
}
