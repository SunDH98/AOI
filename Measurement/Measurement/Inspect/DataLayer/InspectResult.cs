using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HalconDotNet;

namespace Measurement
{
    public class InspectResult
    {
        public InspectResult()
        {
            AllInspectRegion = new HObject ();
            AllInspectRegion.GenEmptyObj ();
            CryInspectMes = new List<CryInspectMes> ();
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
        public List<CryInspectMes> CryInspectMes;

        /// <summary>
        /// 运行时间
        /// </summary>
        public string InspectRunTime;
        /// <summary>
        /// 第几道光
        /// </summary>
        public int InspectItemImageIndex = 0;

        public InspectPlatType InspectPlatType = InspectPlatType.量测;
        /// <summary>
        /// 清除相关的halcon变量
        /// </summary>
        public void DisposeData()
        {
            if(AllInspectRegion != null)
                AllInspectRegion.Dispose ();
            

            foreach (var item in CryInspectMes)
            {
                if(item.AffineRegion != null)
                    item.AffineRegion.Dispose ();
                if(item.Homat2D != null)
                    item.Homat2D.Dispose ();
                if(item.cryInspectedInfos != null)
                    item.cryInspectedInfos.Clear ();

                foreach (var defectRegion in item.list_CryDefectRegion)
                {
                    foreach (var info in defectRegion.defectRegionInfos)
                    {
                        if(info.DefectRegion != null)
                            info.DefectRegion.Dispose ();
                    }
                }
                item.list_CryDefectRegion.Clear ();
                
            }
        }

    }

    public class CryInspectMesRegioin
    {
        public CryInspectMesRegioin()
        {

            AffineRegion = new HObject();
            CryImg = new HObject();
        }

        public string RegionName = "";

        /// <summary>
        /// 该晶粒变换矩阵
        /// </summary>
        public HTuple Homat2D;
        /// <summary>
        /// 该晶粒检测结果
        /// </summary>
        public bool Result = true;

        /// <summary>
        /// 该晶粒变换过去的区域，只有对应的检测项变换过去的区域
        /// </summary>
        public HObject AffineRegion;
        /// <summary>
        /// 该晶粒的检测图像,根据卡通图分割后的图像
        /// </summary>
        public HObject CryImg;

        /// <summary>
        /// 缓存区域内的瑕疵区域信息，用于显示和统计使用
        /// </summary>
        public List<DefectRegion> list_CryDefectRegion = new List<DefectRegion>();


    }
    /// <summary>
    /// 单个晶粒的所有检测信息
    /// </summary>
    public class CryInspectMes
    {
        public CryInspectMes()
        {

            AffineRegion = new HObject ();
            CryImg = new HObject ();
        }
        /// <summary>
        /// 定位行坐标
        /// </summary>
        public double MatchRow;
        /// <summary>
        /// 定位列坐标
        /// </summary>
        public double MatchColumn;
        /// <summary>
        /// 定位角度
        /// </summary>
        public double MatchPhi;
        /// <summary>
        /// 定位分数
        /// </summary>
        public double MatchScore;
        /// <summary>
        /// 该晶粒变换矩阵
        /// </summary>
        public HTuple Homat2D;
        /// <summary>
        /// 该晶粒检测结果
        /// </summary>
        public bool Result = true;

        /// <summary>
        /// 该晶粒变换过去的区域，只有对应的检测项变换过去的区域
        /// </summary>
        public HObject AffineRegion;
        /// <summary>
        /// 该晶粒的检测图像,根据卡通图分割后的图像
        /// </summary>
        public HObject CryImg;

        public List<CryInspectMesRegioin> cryInspectMesRegioins = new List<CryInspectMesRegioin>();
        /// <summary>
        /// 缓存区域内的瑕疵区域信息，用于显示和统计使用
        /// </summary>
        public List<DefectRegion> list_CryDefectRegion = new List<DefectRegion>();
        ///// <summary>
        ///// 进程区域信息，只用于显示，和截图使用
        ///// </summary>
        //public List<MeasureProcessResultRegion> list_ProcessRegion = new List<MeasureProcessResultRegion>();
        /// <summary>
        /// 晶粒检测后的信息(区域名，方法名，方法，以及每个方法的结果信息)
        /// </summary>
        public List<CryInspectedInfo> cryInspectedInfos = new List<CryInspectedInfo> ();
        /// <summary>
        /// 定位点
        /// </summary>
        public InspectionSystem.CryInspectPoint mCryInspectPoint;

        public void SetCryInspectPoint(InspectionSystem.CryInspectPoint cryInspectPoint)
        {
            mCryInspectPoint = cryInspectPoint;
            MatchRow = cryInspectPoint.cryMatchPoints[0].Row;
            MatchColumn = cryInspectPoint.cryMatchPoints[0].Col;
            MatchPhi = cryInspectPoint.cryMatchPoints[0].Angle;
            MatchScore = cryInspectPoint.cryMatchPoints[0].Score;
        }
    }

    /// <summary>
    /// 区域对应的瑕疵
    /// </summary>
    public class DefectRegion
    {
        public DefectRegion(string name)
        {
            Name = name;
            defectRegionInfos = new List<DefectRegionInfo> ();
        }
        public DefectRegion(string regionname , string methorName)
        {
            Name = regionname;
            MethorName = methorName;
            defectRegionInfos = new List<DefectRegionInfo> ();
        }
        public DefectRegion(string regionname, string methorName, InspectMethType methorType)
        {
            Name = regionname;
            MethorName = methorName;
            MethorType = methorType;
            defectRegionInfos = new List<DefectRegionInfo> ();
        }
        public string Name = "";//区域名
        public string MethorName = "";//方法名
        public InspectMethType MethorType = InspectMethType.线宽检测;//方法类型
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
        public DefectRegionInfo (string name , PreRegionName objName, HObject defect)
        {
            Name = name;
            ObjName = objName;
            DefectRegion = defect;
        }
        public string Name = "";//实际记录的操作名
        public PreRegionName ObjName = PreRegionName.中间过程区域;//过程名
        public HObject DefectRegion = new HObject ();//记录的操作Obj
    }
    ///// <summary>
    ///// 检测过程中间结果区域，用于显示和截图使用
    ///// </summary>
    //public class MeasureProcessResultRegion
    //{
    //    public MeasureProcessResultRegion(string name)
    //    {
    //        Name = name;
    //        list_RegionInfo = new List<MeasureProcessResultRegionInfo>();
    //    }
        
    //    public string Name ;//当前区域名,方法名
    //    public List<MeasureProcessResultRegionInfo> list_RegionInfo;//过程区域队列
    //}
    ///// <summary>
    ///// 每个过程中的区域数据，用于显示观察
    ///// </summary>
    //public class MeasureProcessResultRegionInfo
    //{
    //    public MeasureProcessResultRegionInfo(string name, HObject region)
    //    {
    //        Name = name;
    //        ProcessResultRegion = region;
    //    }

    //    public string Name = "";//区域名称
    //    public HObject ProcessResultRegion = new HObject ();//过程区域
    //}
    public enum PreRegionName
    {
        结果区域,
        测量区域,
        中间过程区域,
        查找区域,
    }
}
