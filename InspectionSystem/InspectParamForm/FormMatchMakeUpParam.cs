using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace InspectionSystem
{
    public partial class FormMatchMakeUpParam : Form
    {
        public FormMatchMakeUpParam(VisionInspectPlat locationMakeUpParam)
        {
            InitializeComponent();
            this.inspcetPlat = locationMakeUpParam;
            Init();
        }
        VisionInspectPlat inspcetPlat;

        private void Init()
        {

            nud_colAllowDiifRange.Value = Convert.ToDecimal(inspcetPlat.inspectPlatParam.LocationMakeUpParam.ColAllowDiifRange);
            nud_rowAllowDiifRange.Value = Convert.ToDecimal(inspcetPlat.inspectPlatParam.LocationMakeUpParam.RowAllowDiifRange);
            ckb_isUse.Checked = inspcetPlat.inspectPlatParam.LocationMakeUpParam.UseLocationMakeUp;
            nud_dilaSize.Value = inspcetPlat.inspectPlatParam.LocationMakeUpParam.DilaSize;
            nud_iteraCount.Value = inspcetPlat.inspectPlatParam.LocationMakeUpParam.IteraCount;
            nud_inspectNum.Value = inspcetPlat.inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum;
        }
        private void btn_saveParam_Click(object sender, EventArgs e)
        {
            inspcetPlat.inspectPlatParam.LocationMakeUpParam.ColAllowDiifRange = Convert.ToDouble(nud_colAllowDiifRange.Value);
            inspcetPlat.inspectPlatParam.LocationMakeUpParam.RowAllowDiifRange = Convert.ToDouble(nud_rowAllowDiifRange.Value);
            inspcetPlat.inspectPlatParam.LocationMakeUpParam.UseLocationMakeUp = ckb_isUse.Checked;
            inspcetPlat.inspectPlatParam.LocationMakeUpParam.DilaSize = Convert.ToInt32(nud_dilaSize.Value);
            inspcetPlat.inspectPlatParam.LocationMakeUpParam.IteraCount = Convert.ToInt32(nud_iteraCount.Value);
            inspcetPlat.inspectPlatParam.LocationMakeUpParam.MakeUpInspectNum = Convert.ToInt32(nud_inspectNum.Value);

            inspcetPlat.SaveParam();
        }

        private void ckb_isUse_CheckedChanged(object sender, EventArgs e)
        {
            //if (ckb_isUse.Checked)
            //{
            //    string mes ="";
            //    foreach (var item in inspcetPlat.InspectItems)
            //    {
            //        if (item.inspectItemParam.UseToInspect)
            //        {
            //            if (item.matchMeth.GetInitStatus() != InitStatus.初始化完成)
            //            {
            //                mes += item.InspectItemName + item.matchMeth.GetInitStatus() + "\r\n";
            //            }
            //        }
            //    }
            //    if (mes!=string.Empty)
            //    {
            //        MessageBox.Show("无法开启误差补偿功能:\r\n" + mes);
            //        ckb_isUse.Checked = false; 
            //    }
            //}
        }
    }
}
