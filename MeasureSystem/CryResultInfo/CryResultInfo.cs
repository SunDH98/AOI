using MeasureSystem.Enums;
using MeasureSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeasureSystem.CryResultInfo
{
    public abstract class CryResultInfo
    {
        public CryResultInfo(string methsName, MeasureMethType inspectMethType)
        {

            MethsName = methsName;
            InspectMethType = inspectMethType;
            MethDefect = new DefectMes(MethsName);
        }
        [DisplayName("方法名")]
        public string MethsName { get; set; } = "";
        [DisplayName("方法类型")]
        public MeasureMethType InspectMethType { get; set; }

        public Dictionary<string, JudgeResultType> JudgeMesItem = new Dictionary<string, JudgeResultType>();

        //检测的输出项
        public List<MeasureOutputMes> list_OutputData = new List<MeasureOutputMes>();

        /// <summary>
        /// 缓存区域内的瑕疵区域信息，用于显示和统计使用
        /// </summary>
        public DefectMes MethDefect;

    }
}
