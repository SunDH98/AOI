using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D_AOISystem.Function.CreateModel
{
    public class CModelParam
    {
        public enum Metric 
        {
            use_polarity,
            ignore_color_polarity, 
            ignore_global_polarity,
            ignore_local_polarity,
        }
        public enum OPtimization
        {
            auto,
            no_pregeneration, 
            none, 
            point_reduction_high, 
            point_reduction_low, 
            point_reduction_medium, 
            pregeneration,
        }
        public enum SubPixel
        {
            none, 
            interpolation, 
            least_squares, 
            least_squares_high, 
            least_squares_very_high, 
            max_deformation1, 
            max_deformation2, 
            max_deformation3, 
            max_deformation4, 
            max_deformation5, 
            max_deformation6,
        }
        [CategoryAttribute ("创建模板信息"), DisplayName ("对比度Min")]
        public int pContrastMin { get; set; } = 20;
        [CategoryAttribute ("创建模板信息"), DisplayName ("对比度Max")]
        public int pContrastMax { get; set; } = 50;
        [CategoryAttribute ("创建模板信息"), DisplayName ("最小组件尺寸")]
        public int pComponent { get; set; } = 20;
        [CategoryAttribute ("创建模板信息"), DisplayName ("金字塔层数")]
        public int pCreatNumLevels { get; set; } = 0;
        [CategoryAttribute ("创建模板信息"), DisplayName ("起始角度")]
        public double pAngleStart { get; set; } = -5;
        [CategoryAttribute ("创建模板信息"), DisplayName ("终末角度")]
        public double pAngleExtent { get; set; } = 10;
        [CategoryAttribute ("创建模板信息"), DisplayName ("极性")]
        public Metric pMetric { get; set; } = Metric.use_polarity;
        [CategoryAttribute ("创建模板信息"), DisplayName ("优化")]
        public OPtimization pOptimization { get; set; } = OPtimization.auto;
        [CategoryAttribute ("创建模板信息"), DisplayName ("最小对比度")]
        public int pMinConstrst { get; set; } = 5;
    
        //从[高金字塔数， 低金字塔数]从高到低进行金字塔数匹配
        [CategoryAttribute ("寻找模板信息"), DisplayName ("最低金字塔层数")]
        public int pFindMldNumLevelsMin { get; set; } = 2;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("最高金字塔层数")]
        public int pFindMldNumLevelsMax { get; set; } = 4;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("最大重叠度")]
        public double pFindMldMaxOverlap { get; set; } = 0;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("亚像素")]
        public SubPixel pFindMldSubPixel { get; set; } = SubPixel.least_squares;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("贪婪值")]
        public double pFindMldGreediness { get; set; } = 0.9;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("起始角度")]
        public double pFindMldAngleStart { get; set; } = -5;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("终末角度")]
        public double pFindMldAngleExtent { get; set; } = 10;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("模板分数")]
        public double pFindMldScore { get; set; } = 0.5;
        [CategoryAttribute ("寻找模板信息"), DisplayName ("匹配个数")]
        public int pFindMldNum { get; set; } = 1;
    }
}
