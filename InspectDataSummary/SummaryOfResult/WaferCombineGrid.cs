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

namespace InspectDataSummary
{
    public partial class WaferCombineGrid : UserControl
    {
        public WaferCombineGrid(MapFormatSetting mMapFormatSettingAOI, MapFormatSetting mapFormatSettingProbe, MapFormatSetting mapFormatSettingCombine)
        {
            InitializeComponent();
            wfg_main.SetMapConfig(mMapFormatSettingAOI);
            wfg_sub.SetMapConfig(mMapFormatSettingAOI);
            wfg_combineState.SetMapConfig(mapFormatSettingCombine);
            wfg_combineOK.SetMapConfig(mapFormatSettingCombine);
        }
        public WaferCombineGrid(MapFormatSetting mMapFormatSettingMain, MapFormatSetting mapFormatSettingSub, MapFormatSetting mapFormatSettingCombine, MapFormatSetting mapFormatSettingState)
        {
            InitializeComponent();
            wfg_main.SetMapConfig(mMapFormatSettingMain);
            wfg_sub.SetMapConfig(mapFormatSettingSub);
            wfg_combineState.SetMapConfig(mapFormatSettingState);
            wfg_combineOK.SetMapConfig(mapFormatSettingCombine);
        }
        public void SetMap(List<DataStructureBase.ChipInfoBase> MainMap, List<DataStructureBase.ChipInfoBase> SubMap, List<DataStructureBase.ChipInfoBase> combineStateMap, List<DataStructureBase.ChipInfoBase> combineOKMap)
        {
            wfg_main.UpdateMap(MainMap);
            wfg_sub.UpdateMap(SubMap);
            wfg_combineState.UpdateMap(combineStateMap);
            wfg_combineOK.UpdateMap(combineOKMap);
        }

        public void SetMaskArea(List<RegionPoint> area)
        {
            wfg_combineState.SetMarkData(area);
        }
        
        public void SetMapConfig(MapFormatSetting mMapFormatSettingMain, MapFormatSetting mapFormatSettingSub, MapFormatSetting mapFormatSettingCombine, MapFormatSetting mapFormatSettingState)
        {
            wfg_main.SetMapConfig(mMapFormatSettingMain);
            wfg_sub.SetMapConfig(mapFormatSettingSub);
            wfg_combineState.SetMapConfig(mapFormatSettingState);
            wfg_combineOK.SetMapConfig(mapFormatSettingCombine);
        }
    }
}
