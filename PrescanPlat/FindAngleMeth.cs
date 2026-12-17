using HalconDotNet;
using InspectionSystem.MatchMeths;
using OPTC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace PrescanPlat
{
    public class FindAngleMeth
    {       
        /// <summary>
        /// 定位对象
        /// </summary>
        [XmlIgnore]
        public MatchItem globalMatchMeth;

        public FindAngleParam param = new FindAngleParam();

        public void InitMatch(string path)
        {
            if (param != null)
            {
                switch (param.mMatchClassType)
                {
                    case InspectionSystem.MatchMeths.MatchClassType.常规定位:
                        globalMatchMeth = new InspectionSystem.MatchMeths.MatchMeth(path,"定位");
                        break;
                    case InspectionSystem.MatchMeths.MatchClassType.模糊定位:
                        globalMatchMeth = new InspectionSystem.MatchMeths.NCCMatchMeth(path,"定位");
                        break;
                    default:
                        break;
                }

            }
        }

        public void SaveMatch()
        {
            globalMatchMeth?.SaveParam();
        }
    }

    public class FindAngleParam
    {
        [CategoryAttribute("1.晶圆片转正"), DisplayName("开启预准台晶元转正")]
        public bool EnableFindAngle { get; set; } = false;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("提前预转角度")]
        public double FontAngleOffset { get; set; } = 0;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("转正后补偿角度")]
        public double AngleOffset { get; set; } = 0;



        [CategoryAttribute("2.定位参数"), DisplayName("1:起始角度")]
        public double StartAngle { get; set; } = -15;
        [CategoryAttribute("2.定位参数"), DisplayName("2:角度范围")]
        public double StepAngle { get; set; } = 30;
        [CategoryAttribute("2.定位参数"), DisplayName("3:匹配数目")]
        public int MatchNum { get; set; } = 100;
        [CategoryAttribute("2.定位参数"), DisplayName("4:匹配分数")]
        public double MatchScore { get; set; } = 0.65;
        [CategoryAttribute("2.定位参数"), DisplayName("5:转正允许误差")]
        public double RoatateAllowOffset { get; set; } = 0.2;
        [CategoryAttribute("2.定位参数"), DisplayName("6:转正最大判断次数")]
        public double RoatateCount { get; set; } = 4;



        public LightConfig lightConfig = new LightConfig();
        public InspectionSystem.MatchMeths.MatchClassType mMatchClassType;
    }
}
