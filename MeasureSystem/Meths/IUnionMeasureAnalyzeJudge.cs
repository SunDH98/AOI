using InspectionSystem.InspectMeths;
using MeasureSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeasureSystem.Meths
{
    public interface IUnionMeasureAnalyzeJudge
    {
        BindingList<MeasureAnalyzeItem> GetUnionAnalyzeItem();
        BindingList<MeasureAnalyzeItem> GetAnalyzeItem();
        JudgeParam GetJudgeParam();
        BaseParam GetBaseParam();
        void JudgeAnalyzeCol(CryResultMes cryInspectMes, CommonDatas commonDatas, CryResultInfo.CryResultInfo cryInspectedInfo);

    }

}
