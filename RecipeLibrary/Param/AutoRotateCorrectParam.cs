using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace RecipeLibrary
{
    public class AutoRotateCorrectParam
    {
        public enum LineDir
        {
            左,
            右,
            上,
            下
        }


        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("2-1:料片角度补偿")]
        public double AngleMakeUp { get; set; } = -0.01;
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("2-2:平边位置")]
        public LineDir lineDir { get; set; } = LineDir.右;
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("2-3:显示预处理图像")]
        public bool ShowDealImg { get; set; } = false;
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("2-4:边缘位置补偿:+远离/-靠近中心")]
        public double LocaMakeUp { get; set; } = 10;
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("2-5:边缘移动补偿:+远离/-靠近中心")]
        public double MoveMakeUp { get; set; } = 0;

        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("2-6:平边提取方法")]
        public InspectMeth inspectMeth { get; set; } = InspectMeth.二值化提取线;


        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("1-1:图像预处理-对比度系数")]
        public double ScaleMult { get; set; } = 30;
      
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("1-2:图像预处理-对比度补偿")]
        public double ScaleAdd { get; set; } = -50;
 
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("1-2:图像预处理-灰度腐蚀大小")]
        public double GrayClosingSize { get; set; } = 1;

        
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("3-1:衬底处理参数-边缘灰度Min")]
        public int ThresMin { get; set; } = 0;
    
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("3-2:衬底处理参数-边缘灰度Max")]
        public int ThresMax { get; set; } = 100;
   
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("3-3:衬底处理参数-边缘最小长度")]
        public double Length { get; set; } = 1000;

        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("3-4:衬底处理参数-处理宽大小")]
        public double openingWidthSize { get; set; } = 50;

        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("3-5:衬底处理参数-处理高大小")]
        public double openingHeightSize { get; set; } = 100;


        public double FindLineRecRow = 0;
        public double FindLineRecColumn = 0;
        public double FindLineRecPhi = 0;
        public double FindLineRecLength1 = 0;
        public double FindLineRecLength2 = 0;

        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("4.1:拟合边参数-卡尺数目")]
        public int CailberNum { get; set; } = 1000;
   
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("4.2:拟合边参数-边缘平滑")]
        public double Sigma { get; set; } = 0.5;
      
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("4.3:拟合边参数-差异幅度")]
        public double ThresholdValue { get; set; } = 10;

        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("4.3:拟合边参数-忽略几分之一的点数")]
        public double IgnoreNum { get; set; } = 5;
 
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("4.3:拟合边参数-提取极性")]
        public Transition transition { get; set; } = Transition.negative;

        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("4.3:拟合边参数-提取点")]
        public PointSelect pointSelect { get; set; } = PointSelect.first;

        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("4.3:拟合边参数-开启点过滤功能")]
        public bool UsePointFilter { get; set; } = false;
 
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("4.3:拟合边参数-需求点区域放大")]
        public int FilterAreaDilaSize { get; set; } = 10;


        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("5-1:0轴速度")]
        public double Vel0 { get; set; } = 100;
        [CategoryAttribute("3.衬底平边角度检测"), DisplayName("5-2:1轴速度")]
        public double Vel1 { get; set; } = 100;
        [Category("3.衬底平边角度检测")]
        [DisplayName("6.1:NG数据保存设置-仅保存NG图片")]
        public bool SaveOnlyNG { get; set; } = true;
        [Category("3.衬底平边角度检测")]
        [DisplayName("6.2:NG数据保存设置-衬底角度NG存图,0为不开启，其余值为正负卡控范围")]
        public double AngleCheckNgSave { get; set; } = 0.4;
        [Category("3.衬底平边角度检测")]
        [DisplayName("6.3:NG数据保存设置-保存路径")]
        public string SavePath { get; set; } = "D:\\WaferAlignNGImg";

        [CategoryAttribute("2.大晶体扫描"), DisplayName("1.提取切割道灰度最小值")]
        public double ThMin { get; set; } = 0;
        [CategoryAttribute("2.大晶体扫描"), DisplayName("2.提取切割道灰度最大值")]
        public double ThMax { get; set; } = 15;
        [CategoryAttribute("2.大晶体扫描"), DisplayName("3.处理高宽大小")]
        public double opSize { get; set; } = 400;
        [CategoryAttribute("2.大晶体扫描"), DisplayName("4.十字切割道最小面积")]
        public double crossAreaMin { get; set; } = 100;
        [CategoryAttribute("2.大晶体扫描"), DisplayName("5.显示预处理图像")]
        public bool ShowCrossDealImg { get; set; } = false;


        [CategoryAttribute("1.晶圆片转正"), DisplayName("2.1:定位参数-起始角度")]
        public double StartAngle { get; set; } = -15;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("2.2:定位参数-角度范围")]
        public double StepAngle { get; set; } = 30;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("2.3:定位参数-匹配数目")]
        public int MatchNum { get; set; } = 100;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("2.4:定位参数-匹配分数")]
        public double MatchScore { get; set; } = 0.65;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("2.5:定位参数-转正允许误差")]
        public double RoatateAllowOffset { get; set; } = 0.2;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("2.6:定位参数-转正最大判断次数")]
        public double RoatateCount { get; set; } = 4;
      

        [CategoryAttribute("1.晶圆片转正"), DisplayName("1.1:启用多次转正")]
        public bool EnableMutilRotate { get; set; } = false;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("1.2:转正扩散范围")]
        public int DilaArea { get; set; } = 50;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("1.3:多次转正点位次数")]
        public int RotateCount { get; set; } = 8;
        [CategoryAttribute("1.晶圆片转正"), DisplayName("1.4:启用一次定位转正"), DescriptionAttribute("启用后，一次定位后便直接转正，不再确认转正角度")]
        public bool RotateWaferOnce { get; set; } = false;



        public enum InspectMeth
        {
            拟合线,
            二值化提取线,
        }
        public enum Transition
        {
            all,
            positive,
            negative
        }
        public enum PointSelect
        {
            all,
            first,
            last,
        }

        public class WaferAlignData
        {
            public WaferAlignData(string name, HObject region)
            {
                Name = name;
                Region = region;
            }
            public string Name = "";
            public HObject Region;


        }
    }

}
