using HalconDotNet;
using SubInspectStation.Models;
using SubInspectStation.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubInspectStation.Work
{
    interface IWorker
    {
        void Work(DevicesCol devicesCol, PublicWorkParam workParam,ref WorkedResult resultdata);
    }

    public enum ResultStates
    {
        Null,
        OK,
        NG,

    }
    public class PublicWorkParam
    {
        [System.ComponentModel.CategoryAttribute("检测系统参数"), System.ComponentModel.DisplayName("组名")]
        public string GroupName { get; set; } = "";
        [System.ComponentModel.CategoryAttribute("检测系统参数"), System.ComponentModel.DisplayName("系统分辨率")]
        public double CamerePixRatio { get; set; } = 0.00017;
        [System.ComponentModel.CategoryAttribute("检测系统参数"), System.ComponentModel.DisplayName("系统比率")]
        public double MeasureSystemScale { get; set; } = 1;
    }
  
  
 
}
