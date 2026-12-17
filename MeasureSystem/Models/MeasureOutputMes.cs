using MeasureSystem.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeasureSystem.Models
{
    public class MeasureOutputMes
    {
        public MeasureOutputMes( string outNmae,double pixelValue, JudgeResultType judgeResultType,double dataValue , MeasureAnalyzeItem measureAnalyzeItem)
        {
            StrMethOutName = outNmae;
            IsOutPut = measureAnalyzeItem.IsOutMes;
          
            DataType = measureAnalyzeItem.AnalyzeName;
            DataUpperLimit = measureAnalyzeItem.JudgeMax;
            DataLowerLimt = measureAnalyzeItem.JudgeMin;
            PixelValue= pixelValue;
            StandardValue = measureAnalyzeItem.StandardValue;
            StandardValueDif=measureAnalyzeItem.StandardValueDif;
            DataValue = dataValue;
            JudgeResult = judgeResultType;


        }
        public bool IsOutPut = false;
        [DisplayName("卡控区间Max"),System.ComponentModel.Browsable(false)]
        public double DataUpperLimit { get; set; } = 1;
        [DisplayName("卡控区间Min"),System.ComponentModel.Browsable(false)]
        public double DataLowerLimt { get; set; } = 0;

        [DisplayName("方法像素比例"), System.ComponentModel.Browsable(false)]
        public double PixelValue { get; set; } = 0;

        [DisplayName("输出项类型")]
        public string DataType { get; set; } = "";
        [DisplayName("输出项方法名称")]
        public string StrMethOutName { get; set; } = "线宽";
        [DisplayName("标准值")]
        public double StandardValue { get; set; } = 0;
        [DisplayName("标准值误差区间")]
        public double StandardValueDif { get; set; } = 0;
        [DisplayName("结果数值"),Browsable(false)]
        public double DataValue { get; set; } = 0;//数据
        [DisplayName("卡控结果"), Browsable(false)]
        public JudgeResultType JudgeResult { get; set; } = JudgeResultType.None;

        [DisplayName("结果标准差"), Browsable(false)]
        public double DiffDataValue
        {
            get
            {
                return Math.Abs(DataValue - StandardValue);
            }
        }

    }
}
