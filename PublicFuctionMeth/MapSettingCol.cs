using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WaferDisp;

namespace PublicFuctionMeth
{
    public class MapSettingCol
    {
        /// <summary>
        /// 外扩Map设置
        /// </summary>
        public MapFormatSetting mMapFormatSettingForChipExpand { set; get; } = new MapFormatSetting();

        /// <summary>
        /// 合档自检Map设置
        /// </summary>
        public List<MapFormatSetting> mMapFormatSettingForCombineCheck { set; get; } = new List<MapFormatSetting>();
    }
    public class MapSettingColItem
    {
        /// <summary>
        /// 外扩Map设置
        /// </summary>
        public MapFormatSetting mMapFormatSettingMain { set; get; } = new MapFormatSetting();

        /// <summary>
        /// 合档自检Map设置
        /// </summary>
        public MapFormatSetting mMapFormatSettingSub { set; get; } = new MapFormatSetting();
        /// <summary>
        /// 合档自检Map设置
        /// </summary>
        public MapFormatSetting mMapFormatSettingResult { set; get; } = new MapFormatSetting();

        public MapFormatSetting mMapFormatSettingState { set; get; } = new MapFormatSetting();
    }

}
