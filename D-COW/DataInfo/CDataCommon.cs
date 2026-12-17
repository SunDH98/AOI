using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace D_AOISystem
{
    
    //public class CSpotCheckOp
    //{
    //    public static void CalSpotCheckRowCol(WaferEditor.CParamSpotCheck param, out List<StPoint> liPoint)
    //    {
    //        liPoint = new List<StPoint>();
    //        if (param.IsUse == false) return;

    //        int RowS = param.RowIndexStart;
    //        int RowE = param.RowIndexEnd;
    //        int ColS = param.ColIndexStart;
    //        int ColE = param.ColIndexEnd;

    //        int RowDist = (RowE - RowS) + 1;
    //        int ColDist = (ColE - ColS) + 1;

    //        //行列数量肯定相等,且大于1
    //        int minDist = Math.Min(RowDist, ColDist);
    //        for (int i = 0; i < RowDist; i++)
    //        {
    //            for(int j = 0; j < ColDist; j ++)
    //            {
    //                int row = RowS + i;
    //                int col = ColS + j;
    //                StPoint point = new StPoint();
    //                point.Row = row;
    //                point.Col = col;
    //                liPoint.Add(point);
    //            }
                
    //        }
    //    }
    //    public static void CalSpotCheckRowCol(List<WaferEditor.CParamSpotCheck> listParam, out List<StPoint> liPoint)
    //    {
    //        liPoint = new List<StPoint>();
    //        foreach (WaferEditor.CParamSpotCheck item in listParam)
    //        {
    //            if (item.IsUse == false) continue;
    //            List<StPoint> point;
    //            CalSpotCheckRowCol(item, out point);
    //            liPoint.AddRange(point);
    //        }
    //    }
    //    public static void CalSpotCheckRowCol(List<WaferEditor.CParamSpotCheck> listParam, out List<List<StPoint>> liPoint)
    //    {
    //        liPoint = new List<List<StPoint>>();
    //        foreach (WaferEditor.CParamSpotCheck item in listParam)
    //        {
    //            if (item.IsUse == false) continue;
    //            List<StPoint> point;
    //            CalSpotCheckRowCol(item, out point);
    //            liPoint.Add(point);
    //        }
    //    }
    //}

    ////行列数据结构体
    //public struct StPoint
    //{
         
    //   public int Row ;
    //   public int Col;

    //   public StPoint Clone()
    //    {
    //        StPoint stPoint = new StPoint();
    //        stPoint.Row = this.Row;
    //        stPoint.Col = this.Col;
    //        return stPoint;
    //    }
    //}
}
