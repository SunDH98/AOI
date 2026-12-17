using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubInspectStation.Param
{
    public class StationSystemParam
    {
        [CategoryAttribute("量测系统参数"), DisplayName("系统比率")]
        public double MeasureSystemScale { get; set; } = 1;

        [CategoryAttribute("量测系统参数"), DisplayName("复检相机比例")]
        public double MeasureCameraPixel { get; set; } = 1;

    }
}
