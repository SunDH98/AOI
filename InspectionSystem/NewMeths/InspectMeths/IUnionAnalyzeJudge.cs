using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InspectionSystem.InspectMeths
{
    public interface IUnionAnalyzeJudge
    {
        BindingList<AnalyzeItem> GetUnionAnalyzeItem();
        BindingList<AnalyzeItem> GetAnalyzeItem();
        JudgeParam GetJudgeParam();
        BaseParam GetBaseParam();
        void JudgeAnalyzeCol(string errorLocal, RegionParam regionParam, CryInspectMes cryInspectMes, CommonDatas commonDatas, CryInspectedInfo cryInspectedInfo,out bool methError);

    }

    public class AnalyzeItem
    {
        public AnalyzeItem() { }
        public AnalyzeItem(string name, int Index, string unit="")
        {
            AnalyzeName = name;
            Unit = unit;
            AnalyzeIndex = Index;
            ErrorDescrible = name + "判断NG";
        }

      
        [DisplayName("启用")]
        public bool Enable { get; set; }

        [DisplayName("判断条件"), ReadOnly(true)]
        public string AnalyzeName { get; set; }
     
    
        [DisplayName("卡控Min")]
        public double JudgeMin { get; set; } = 0;
        [DisplayName("卡控Max")]
        public double JudgeMax { get; set; } = 999999;
        [DisplayName("单位")]
        public string Unit { get; set; } = "//";
        [DisplayName("枚举索引"),ReadOnly(true)]
        public int AnalyzeIndex { get; set; }
        


        public string ErrorDescrible;


        public bool JudgeItemReuslt(double value,JudgeAndOrType judgeAndOrType)
        {

            switch (judgeAndOrType)
            {
                case JudgeAndOrType.范围外异常:
                    {
                        if (value > JudgeMax || value < JudgeMin)
                        {
                            return false;
                        }
                    }
                    break;
                case JudgeAndOrType.范围内异常:
                    {
                        if (value < JudgeMax && value > JudgeMin)
                        {
                            return false;
                        }
                    }
                    break;
                default:
                    break;
            }
            return true;
        }
    }

}
