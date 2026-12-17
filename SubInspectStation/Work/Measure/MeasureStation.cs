using DataStructure;
using HalconDotNet;
using SubInspectStation.Param;
using SubInspectStation.Parma;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace SubInspectStation.Work.MeasureWork
{
    public class MeasureWorker:IWorker
    {
     
    }

    public class CMeasureResult
    {
        public CMeasureResult() { }

        /// 开始检测时间
        public DateTime InspectStartTime { get; set; }
        /// 检测结束时间
        public DateTime InspectEndTime { get; set; }
        /// 检测时间
        public string InspectTime { get; set; }
        public TimeSpan InspectedTime { get; set; }
        //料盒号
        public int CassertteNo { set; get; } = 0;
        /// 层号
        public int LayerNo { set; get; } = 0;
        /// 检测模式
        public int inspectMode { set; get; } = 1;
        /// 料盒ID
        public string CassetID { set; get; } = "";
        /// 配方名称
        public string RecipeName { set; get; } = "";

        //ID
        public string WaferID = "";
        //状态
        public string Status = "";
        //工序
        public string WaferProcess = "Null";
        //站点
        public string WaferStation = "Station";
        //opid
        public string OperatorName = "AOI-3";
        //机器ID
        public string MachineName = "AOI-3";
     
        public List<DataStructure.CMeasureItemResultData> list_MethorItemValue = new List<DataStructure.CMeasureItemResultData>();//每个检测项对应的值

        public List<List<CMeasureItemResultData>> list_CryMethorItemValue = new List<List<CMeasureItemResultData>>();//每个晶粒检测项对应的值
    }
}
