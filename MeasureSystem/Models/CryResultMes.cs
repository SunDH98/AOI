using HalconDotNet;
using InspectionSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeasureSystem.Models
{
    /// <summary>
    /// 单个晶粒的所有检测信息
    /// </summary>
    public class CryResultMes
    {
        public CryResultMes()
        {
            AffineRegion = new HObject();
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
        public HTuple Homat2D=new HTuple();
        /// <summary>
        /// 该晶粒检测结果
        /// </summary>
        public bool Result = true;

        /// <summary>
        /// 该晶粒变换过去的区域，只有对应的检测项变换过去的区域
        /// </summary>
        public HObject AffineRegion;


        /// 晶粒检测后的信息(区域名，方法名，方法，以及每个方法的结果信息)
        /// </summary>
        public List<CryResultInfo.CryResultInfo> cryInspectedInfos = new List<CryResultInfo.CryResultInfo>();

        /// <summary>
        /// 定位点
        /// </summary>
        public CryInspectPoint mCryInspectPoint;
        public void SetCryInspectPoint(CryInspectPoint cryInspectPoint)
        {
            mCryInspectPoint = cryInspectPoint;
            MatchRow = cryInspectPoint.cryMatchPoints[0].Row;
            MatchColumn = cryInspectPoint.cryMatchPoints[0].Col;
            MatchPhi = cryInspectPoint.cryMatchPoints[0].Angle;
            MatchScore = cryInspectPoint.cryMatchPoints[0].Score;
        }

        public void Dispose()
        {
            AffineRegion?.Dispose();
            Homat2D?.Dispose();
        }
    }
}
