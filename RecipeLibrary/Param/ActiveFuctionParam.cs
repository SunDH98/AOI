using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace RecipeLibrary
{
    public class ActiveFuctionParam
    {
        [CategoryAttribute("1.结果内缩配置"), DisplayName("Map图结果内缩大小")]
        public int ErrorSize { set; get; } = 0;
        [CategoryAttribute("1.结果内缩配置"), DisplayName("Map边缘连接大小")]
        public int ConnectSize { set; get; } = 0;

        public int mErosionColor = Color.DarkOliveGreen.ToArgb();
        [XmlIgnore]
        [CategoryAttribute("1.结果内缩配置"), DisplayName("内缩结果晶粒颜色")]
        public Color ErosionColor
        {
            get { return Color.FromArgb(mErosionColor); }
            set { mErosionColor = value.ToArgb(); }
        }
        [CategoryAttribute("1.结果内缩配置"), DisplayName("内缩晶粒Bin值")]
        public int ErosionBin { set; get; } = 33;
        [CategoryAttribute("1.结果内缩配置"), DisplayName("内缩结果类型")]
        public PublicFuctionMeth.EroMapCryType EroMapCryType { set; get; } = PublicFuctionMeth.EroMapCryType.整体晶粒;

    }
}
