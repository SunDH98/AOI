using InspectionSystem;
using MeasureSystem.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace MeasureSystem.Models
{
    public class MeasureAnalyzeItem : InspectionSystem.InspectMeths.AnalyzeItem
    {
        public MeasureAnalyzeItem() { }
        public MeasureAnalyzeItem(string name, int Index, string unit= ""):base(name, Index, unit) { }
        

        [DisplayName("是否输出")]
        public bool IsOutMes { get; set; } = true;



        public bool mStandardJudgeEnable = false;
        [DisplayName("启用标准误差卡控")]
        public bool StandardJudgeEnable
        {
            get
            {
                return mStandardJudgeEnable;
            }
            set
            {
                if (value)
                {
                    Enable = false;
                }
                mStandardJudgeEnable = value;
            }
        
        }


        [DisplayName("标准值")]
        public double StandardValue { get; set; } = 0;


        [DisplayName("标准误差区间")]
        public double StandardValueDif { get; set; } = 0;

        public bool JudgeStandItemReuslt(double value)
        {
            if (Math.Abs(StandardValue - value) < StandardValueDif)
            {
                return true;
            }
            else
            { 
                return false;
            }
        }
    }
}
