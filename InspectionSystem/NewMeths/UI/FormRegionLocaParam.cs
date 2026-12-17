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
    public partial class FormRegionLocaParam : UserControl
    {
        public FormRegionLocaParam(InspectMeths.RegionLocaParam regionLocaParam)
        {
            InitializeComponent();
            this.regionLocaParam = regionLocaParam;
            SetParam();
        }

        InspectMeths.RegionLocaParam regionLocaParam;

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
           
            FormThresholdParam formThresholdParam = new FormThresholdParam(regionLocaParam.ThresholdParams);
            formThresholdParam.Dock = DockStyle.Fill;
            formThresholdParam.Show();
            gbx_thresholdParams.Controls.Add(formThresholdParam);

            ppgt_dealParam.SelectedObject = regionLocaParam;
        }
    }
}
