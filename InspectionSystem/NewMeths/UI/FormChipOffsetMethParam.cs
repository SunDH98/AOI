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
    public partial class FormChipOffsetMethParam : UserControl
    {
        public FormChipOffsetMethParam(InspectMeths.InspectParam inspectParam)
        {
            InitializeComponent();
            if(inspectParam is InspectMeths.ChipOffsetInspectParam)
            {
                chipInfoOffsetParam = inspectParam as InspectMeths.ChipOffsetInspectParam;
            }
            Init();
        }
        InspectMeths.ChipOffsetInspectParam chipInfoOffsetParam = new InspectMeths.ChipOffsetInspectParam();
        void Init()
        {
            ckb_isUse.Checked = (chipInfoOffsetParam.FuctionMode & 0x01) != 0 ? true : false;
            nud_RowDist.Value = chipInfoOffsetParam.RowDist;
            nud_ColDist.Value = chipInfoOffsetParam.ColDist;
            nud_RefNearNum.Value = chipInfoOffsetParam.NearNum;
        }
        public void SaveParam()
        {
            chipInfoOffsetParam.FuctionMode = ckb_isUse.Checked ? chipInfoOffsetParam.FuctionMode | (0x01) : chipInfoOffsetParam.FuctionMode & (0xFE);
            chipInfoOffsetParam.RowDist = Convert.ToInt32(nud_RowDist.Value);
            chipInfoOffsetParam.ColDist = Convert.ToInt32(nud_ColDist.Value);
            chipInfoOffsetParam.NearNum = Convert.ToInt32(nud_RefNearNum.Value);
        }
    }
}
