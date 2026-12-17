using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeasureSystem.Models
{
    public class MeasureResult
    {

        public MeasureResult()
        {
            AllInspectRegion = new HObject();
            AllInspectRegion.GenEmptyObj();
            CryInspectMes = new List<CryResultMes>();
        }
        /// <summary>
        /// 该检测结果对应的检测项名称 
        /// </summary>
        public string InspectItemName = "";
        /// <summary>
        /// 该检测项的匹配原点Row
        /// </summary>
        public double MatchLocalRow = 0;
        /// <summary>
        /// 该检测项的匹配原点Column
        /// </summary>
        public double MatchLocalColumn = 0;
        /// <summary>
        /// 该检测项的匹配原点Angle
        /// </summary>
        public double MatchLocalAngle = 0;
        /// <summary>
        /// 该图的采集行坐标
        /// </summary>
        public int GrabRow = 0;
        /// <summary>
        /// 该图的采集列坐标
        /// </summary>
        public int GrabColumn = 0;
        /// <summary>
        /// 每道光对应的检测的区域
        /// </summary>
        public HObject AllInspectRegion;

        /// <summary>
        /// 存取每个晶粒的信息,(一个晶粒会对应多个测量区域,每个测量区域可能对应多个检测方法)
        /// </summary>
        public List<CryResultMes> CryInspectMes;

        /// <summary>
        /// 运行时间
        /// </summary>
        public string InspectRunTime;
   

     
        /// <summary>
        /// 清除相关的halcon变量
        /// </summary>
        public void DisposeData()
        {
            if (AllInspectRegion != null)
                AllInspectRegion.Dispose();


            foreach (var item in CryInspectMes)
            {
                if (item.AffineRegion != null)
                    item.AffineRegion.Dispose();
                if (item.Homat2D != null)
                    item.Homat2D.Dispose();
                if (item.cryInspectedInfos != null)
                    item.cryInspectedInfos.Clear();

                foreach (var cryinfo in item.cryInspectedInfos)
                {
                    foreach (var info in cryinfo.MethDefect.defectRegionInfos)
                    {
                        if (info.DefectRegion != null)
                            info.DefectRegion.Dispose();
                    }

                    cryinfo.MethDefect.defectRegionInfos.Clear();
                }
               
            }
        }

    }
}
