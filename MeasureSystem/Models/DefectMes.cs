using HalconDotNet;
using MeasureSystem.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeasureSystem.Models
{
    /// <summary>
    /// 区域对应的瑕疵
    /// </summary>
    public class DefectMes
    {
    
        public DefectMes(string methorName)
        {
            MethorName = methorName;
            defectRegionInfos = new List<DefectRegionInfo>();
        }
        public DefectMes(string methorName, MeasureMethType methorType)
        {
            MethorName = methorName;
            MethorType = methorType;
            defectRegionInfos = new List<DefectRegionInfo>();
        }
        public string MethorName = "";//方法名
        public MeasureMethType MethorType = MeasureMethType.线宽检测;//方法类型
        public List<DefectRegionInfo> defectRegionInfos;

    }


    /// <summary>
    /// 区域的瑕疵信息
    /// </summary>
    public class DefectRegionInfo
    {
        public DefectRegionInfo() { HOperatorSet.GenEmptyObj(out DefectRegion); }
        public DefectRegionInfo(string name, HObject defect)
        {
            Name = name;
            DefectRegion = defect;
        }
        public DefectRegionInfo(string name, ProcessRegionMes objName, HObject defect)
        {
            Name = name;
            ObjName = objName;
            DefectRegion = defect;
        }
        public string Name = "";//实际记录的操作名
        public ProcessRegionMes ObjName = ProcessRegionMes.中间过程区域;//过程名
        public HObject DefectRegion = new HObject();//记录的操作Obj
    }

}
