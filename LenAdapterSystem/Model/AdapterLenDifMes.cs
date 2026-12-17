using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LenAdapterSystem.Model
{
    public class AdapterLenDifMes
    {
        [DisplayName("转镜索引")]
        public int LenIndex { get; set; }
        [DisplayName("基础转镜")]
        public bool BaseLen { get; set; }
        [DisplayName("行偏差")]
        public double RowDif { get; set; }
        [DisplayName("列偏差")]
        public double ColDif { get; set; }
        [DisplayName("角度偏差")]
        public double PhiDif { get; set; }
        [DisplayName("高度偏差")]
        public double FocusDif { get; set; }
        [DisplayName("像素大小")]
        public double LensPixels { get; set; }

    }
}
