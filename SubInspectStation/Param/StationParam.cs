using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using WaferDisp;

namespace SubInspectStation.Param
{
    public class StationParam
    {
        [DisplayName("主检相机与复检相机中点Row偏移/pixel")]
        public double pRowOffset { get; set; }
        [DisplayName("主检相机与复检相机中点Column偏移/pixel")]
        public double pColOffset { get; set; }
    


        [CategoryAttribute("检测系统参数"), DisplayName("系统比率")]
        public double MeasureSystemScale { get; set; } = 1;
        [CategoryAttribute("检测系统参数"),DisplayName("主拍摄中心Row")]
        public double MainWorkAxisRow { get; set; }
        [CategoryAttribute("检测系统参数"),DisplayName("主拍摄中心Col")]
        public double MainWorkAxisCol { get; set; }


        [CategoryAttribute("功能参数"), DisplayName("复检合档超时时间")]
        public uint pCombineTimeOut { get; set; } = 6000;

        [CategoryAttribute("功能参数"),DisplayName("保存过程图像")]
        public bool SaveWorkImage { get; set; } = false;
        [CategoryAttribute("功能参数"), DisplayName("保存图像路径")]
        public string SaveImageDir { get; set; } = "D:\\DirectMeasureImg";

        [CategoryAttribute("硬件参数"), DisplayName("图像行轴索引")]
        public int RowAxisIndex { get; set; } = 0;
        [CategoryAttribute("硬件参数"), DisplayName("图像列轴索引")]
        public int ColAxisIndex { get; set; } = 1;
        [CategoryAttribute("硬件参数"), DisplayName("图像高度轴索引")]
        public int FocusAxisIndex { get; set; } = 2;
        [CategoryAttribute("硬件参数"), DisplayName("图像角度轴索引")]
        public int AngleAxisIndex { get; set; } = 3;
        [CategoryAttribute("硬件参数"), DisplayName("行轴速度")]
        public double RowVel { get; set; } = 50;
        [CategoryAttribute("硬件参数"), DisplayName("列轴速度")]
        public double ColVel { get; set; } = 50;
        [CategoryAttribute("硬件参数"), DisplayName("高度轴速度")]
        public double FocusVel { get; set; } = 5;
        [CategoryAttribute("硬件参数"), DisplayName("旋转轴速度")]
        public double RotateVel { get; set; } = 5;
      
        [CategoryAttribute("硬件参数"), DisplayName("物镜切换器索引(-1为不存在)")]
        public int LenAdapterIndex { get; set; } = -1;




        public MapFormatSetting mMapFormatSettingOri = new MapFormatSetting();
    }

}
