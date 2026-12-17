using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace OutReportManager
{
    public class ResultDispInfo
    {
        public bool YeildState;
        public string JudgeMes = "";
        
        /// <summary>
        /// 公共数据
        /// </summary>
        [XmlIgnore]
        public Dictionary<string, object> publicReportNeedData = new Dictionary<string, object>();


        /// <summary>
        /// 公共数据
        /// </summary>
        public List<publicReportNeedData> publicReportNeedDatas = new List<publicReportNeedData>();


        /// <summary>
        /// 显示的瑕疵数目统计
        /// </summary>
        public List<RegionResultCount> regionResultCounts = new List<RegionResultCount>();

        /// <summary>
        /// 统计的方式
        /// </summary>
        public int ReportDataColType = -1;

        #region methType

        /// <summary>
        /// 纯AOI瑕疵数目
        /// </summary>
        public List<InspectDefectInfo> AOIInspectDefectInfos = new List<InspectDefectInfo>();
        /// <summary>
        /// 合档后瑕疵数
        /// </summary>
        public List<InspectDefectInfo> CombineInspectDefectInfos = new List<InspectDefectInfo>();
        /// <summary>
        /// 合档离散消除后瑕疵数
        /// </summary>
        public List<InspectDefectInfo> CombineFilterInspectDefectInfos = new List<InspectDefectInfo>();
        /// <summary>
        /// 合档后再来源档基础上的AOI瑕疵数
        /// </summary>
        public List<InspectDefectInfo> CombineWithOriInspectDefectInfos = new List<InspectDefectInfo>();
        /// <summary>
        /// 合档后再来源档基础上的AOI瑕疵数
        /// </summary>
        public List<InspectDefectInfo> CombineOKInspectDefectInfos = new List<InspectDefectInfo>();



        ///// <summary>
        ///// 纯AOI瑕疵数比例
        ///// </summary>
        //public List<InspectDefectInfo> AOIInspectDefectRationInfos = new List<InspectDefectInfo>();
        ///// <summary>
        ///// 合档后瑕疵数比例
        ///// </summary>
        //public List<InspectDefectInfo> CombineInspectDefectRationInfos = new List<InspectDefectInfo>();
        ///// <summary>
        ///// 合档离散消除后瑕疵数比例
        ///// </summary>
        //public List<InspectDefectInfo> CombineFilterInspectDefectRationInfos = new List<InspectDefectInfo>();
        ///// <summary>
        ///// 合档后再来源档基础上的AOI瑕疵数比例
        ///// </summary>
        //public List<InspectDefectInfo> CombineWithOriInspectDefectRationInfos = new List<InspectDefectInfo>();
        ///// <summary>
        ///// 合档后再来源档基础上的AOI瑕疵数比例
        ///// </summary>
        //public List<InspectDefectInfo> CombineOKInspectDefectRationInfos = new List<InspectDefectInfo>();



        /// <summary>
        /// 区域纯AOI瑕疵数目
        /// </summary>
        public List<InspectDefectInfo> AOIInspectDefectRegionInfos = new List<InspectDefectInfo>();
        /// <summary>
        /// 区域合档后瑕疵数
        /// </summary>
        public List<InspectDefectInfo> CombineInspectDefectRegionInfos = new List<InspectDefectInfo>();
        /// <summary>
        /// 区域合档离散消除后瑕疵数
        /// </summary>
        public List<InspectDefectInfo> CombineFilterInspectDefectRegionInfos = new List<InspectDefectInfo>();
        /// <summary>
        /// 区域合档后再来源档基础上的AOI瑕疵数
        /// </summary>
        public List<InspectDefectInfo> CombineWithOriInspectDefectRegionInfos = new List<InspectDefectInfo>();
        /// <summary>
        /// 区域合档后再来源档基础上的AOI瑕疵数
        /// </summary>
        public List<InspectDefectInfo> CombineOKInspectDefectRegionInfos = new List<InspectDefectInfo>();

        #endregion

        #region methBin
        /// <summary>
        /// 纯AOI瑕疵数目
        /// </summary>
        public List<InspectDefectInfo> AOIInspectBinInfos = new List<InspectDefectInfo>();
        /// <summary>
        /// 合档后瑕疵数
        /// </summary>
        public List<InspectDefectInfo> CombineInspectBinInfos = new List<InspectDefectInfo>();
        /// <summary>
        /// 合档离散消除后瑕疵数
        /// </summary>
        public List<InspectDefectInfo> CombineFilterInspectBinInfos = new List<InspectDefectInfo>();
        /// <summary>
        /// 合档后再来源档基础上的AOI瑕疵数
        /// </summary>
        public List<InspectDefectInfo> CombineWithOriInspectBinInfos = new List<InspectDefectInfo>();
        /// <summary>
        /// 合档后再来源档基础上的AOI瑕疵数
        /// </summary>
        public List<InspectDefectInfo> CombineOKInspectBinInfos = new List<InspectDefectInfo>();

        ///// <summary>
        ///// 纯AOI瑕疵数比例
        ///// </summary>
        //public List<InspectDefectInfo> AOIInspectBinRationInfos = new List<InspectDefectInfo>();
        ///// <summary>
        ///// 合档后瑕疵数比例
        ///// </summary>
        //public List<InspectDefectInfo> CombineInspectBinRationInfos = new List<InspectDefectInfo>();
        ///// <summary>
        ///// 合档离散消除后瑕疵数比例
        ///// </summary>
        //public List<InspectDefectInfo> CombineFilterInspectBinRationInfos = new List<InspectDefectInfo>();
        ///// <summary>
        ///// 合档后再来源档基础上的AOI瑕疵数比例
        ///// </summary>
        //public List<InspectDefectInfo> CombineWithOriInspectBinRationInfos = new List<InspectDefectInfo>();
        ///// <summary>
        ///// 合档后再来源档基础上的AOI瑕疵数比例
        ///// </summary>
        //public List<InspectDefectInfo> CombineOKInspectBinRationInfos = new List<InspectDefectInfo>();

        #endregion

        #region ProbeBin
        /// <summary>
        /// 纯AOI瑕疵数目
        /// </summary>
        public List<InspectDefectInfo> ProbeDataBinInfos = new List<InspectDefectInfo>();
        #endregion
    }

    public class publicReportNeedData
    {
        public publicReportNeedData(string name,object value)
        {
            Name = name;
            Value = value;
        }
        public publicReportNeedData()
        {

        }
        public string Name = "";
        public object Value = "";

    }
    public class InspectDefectInfo
    {
        public InspectDefectInfo(string defectName)
        {
            DefectName = defectName;
        }
        public InspectDefectInfo(string defectName,int startNum)
        {
            DefectName = defectName;
            Num = startNum;
        }
        public InspectDefectInfo(string defectName,string remarks)
        {
            DefectName = defectName;
            Remarks = remarks;
        }
        public InspectDefectInfo()
        { }
        public string Remarks = "";
        public string DefectName = "";
        public int RegionColor = 0;
        public double Num = 0;
        public double ItemNum = 0;



        public string[] DefectNameItem
        {
            get
            {
                 
                return DefectName.Split('+');
            }
        }

        public string GetDefectRation()
        {
            if (ItemNum != 0)
            {
                return ((Num / ItemNum) * 100).ToString();
            }
            else
            {
                return "0";
            }
        }

        public string GetDefectRationInAll(double all)
        {
            if (all != 0)
            {
                return ((ItemNum / all) * 100).ToString();
            }
            else
            {
                return "0";
            }
        }
        public string GetDefectRation(double all)
        {
            if (all != 0)
            {
                return ((Num / all) * 100).ToString();
            }
            else
            {
                return "0";
            }
        }
        public string GetAllDefectMes(double all)
        {
            string mes = "";
            if (all != 0)
            {
                mes += Num + ",";
                mes += ((Num / all) * 100).ToString("f3") + ",";
                mes += ItemNum + ",";
                mes += ((ItemNum / all) * 100).ToString("f3");
            }
            return mes;
        }

       
        /// <summary>
        /// 获取瑕疵异常的区域名
        /// </summary>
        /// <returns></returns>
        public string GetDefectRegionName()
        {
            string[] strs = DefectName.Split('&');
            if (strs.Length>=4)
            {
                return strs[2];//区域名在第四位
            }
            else 
            {
                return "ErrorName";
            }
        }
        public string GetDefectName()
        {
            return DefectName;
        }
    }
    
    public class RegionResultCount
    {
        public RegionResultCount(int color)
        {
            RegionColor = color;
        }
        public RegionResultCount()
        {

        }
        public int RegionColor = 0;
        public double Num = 0;
    }


  
}
