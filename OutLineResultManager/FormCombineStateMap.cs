using DataStructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WaferDisp;

namespace OutLineResultManager
{
    public partial class FormCombineStateMap : Form
    {
        public FormCombineStateMap(MapFormatSetting mapFormatSettingCombine,OutReportManager.ChipInfosCombineData combineData)
        {
            InitializeComponent();

            waferGrid1.SetMapConfig(mapFormatSettingCombine);

            List<ChipInfo> chips = new List<ChipInfo>();

            this.combineData = combineData;
            WaferMap waferMap = PublicFuctionMeth.WaferMapOp.UpdateWaterMap(chips, mapFormatSettingCombine);
            waferGrid1.UpdateMap(combineData.list_ChipCombineStatue.Cast<DataStructureBase.ChipInfoBase>().ToList());
            waferGrid1.SetMarkData(combineData.MarkArea);
            waferGrid1.UpdateMap();
        }
        MapFormatSetting MapFormatSettingCombine;
        OutReportManager.ChipInfosCombineData combineData;

        private void FormCombineStateMap_FormClosing(object sender, FormClosingEventArgs e)
        {
            waferGrid1.Dispose();
            this.Dispose();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = sender as RadioButton;
            if (radioButton.Checked)
            {
                if (radioButton.Text == "显示检测位置")
                {
                    waferGrid1.SetMarkData(combineData.MarkArea);
                    waferGrid1.UpdateMap();
                }
                else if (radioButton.Text == "显示判断区域")
                {
                    waferGrid1.SetMarkData(combineData.MarkJudgeArea);
                    waferGrid1.UpdateMap();
                }

            }


        }

    
    }
}
