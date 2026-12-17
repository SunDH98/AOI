using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InspectionSystem.UI
{
    public partial class FormRoughnessMethParam : UserControl
    {
        public FormRoughnessMethParam(InspectMeths.InspectParam param)
        {
            InitializeComponent();
            if (param is InspectMeths.RoughnessInspectParam)
            {
                this.Param = param as InspectMeths.RoughnessInspectParam;
            }
           
            SetParam();
        }
        InspectMeths.RoughnessInspectParam Param = new InspectMeths.RoughnessInspectParam();

        /// <summary>
        /// 参数设置
        /// </summary>
        private void SetParam()
        {
            cbx_use.Checked = (Param.FuctionMode & 0x01) != 0 ? true : false;
            ppgt_param.SelectedObject = Param;
        }
        /// <summary>
        /// 参数保存
        /// </summary>
        public void SaveParam()
        {
            Param.FuctionMode = cbx_use.Checked ? Param.FuctionMode | (0x01) : Param.FuctionMode & (0xFE);
          
        }
    }
}
