using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InspectionSystem.MatchMeths
{
    public class MatchResultCol
    {
        /// <summary>
        /// 用于检测定位的晶粒
        /// </summary>
        public List<CryInspectPoint> CryInspectPoints = new List<CryInspectPoint>();

        public List<MatchResult> MatchResults = new List<MatchResult>();
        public double CryWidth = 0;
        public double CryHeight = 0;
        public bool GetMathchLocalData(string name, out double row, out double col, out double angle)
        {
            row = 0;
            col = 0;
            angle = 0;
            MatchResult matchResult = MatchResults.FirstOrDefault(s => s.MatchName == name);
            if (matchResult != null)
            {
                row = matchResult.matchModelLocalRow;
                col = matchResult.matchModelLocalCol;
                angle = matchResult.matchModelLocalAngle;
                return true;
            }
            else
            {
                return false;
            }
        }

        public void GetCryInspectPoints()
        {
            for (int i = 0; i < MatchResults.Count; i++)
            {
                if (i == 0)
                {
                    foreach (CryMatchPoint point in MatchResults[i].matchPoint)
                    {
                        CryInspectPoint cryInspectPoint = new CryInspectPoint();
              

                        cryInspectPoint.AddMatchPoint(point);
                        CryInspectPoints.Add(cryInspectPoint);
                    }
                }
                else
                {
                    foreach (CryMatchPoint item in MatchResults[i].matchPoint)
                    {
                        CryInspectPoint cryInspectPoint = CryInspectPoints.FirstOrDefault(s => Math.Abs(s.cryMatchPoints[0].Row - item.Row) <= Math.Abs(CryHeight-30) && (Math.Abs(s.cryMatchPoints[0].Col - item.Col) <= Math.Abs(CryWidth - 30)));
                        if (cryInspectPoint != null)
                        {
                            cryInspectPoint.AddMatchPoint(item);
                        }
                        else
                        {
                            cryInspectPoint = new CryInspectPoint();
          
                            cryInspectPoint.AddMatchPoint(item);
                            CryInspectPoints.Add(cryInspectPoint);
                        }
                    }
                }
            }
        }
        public void AddMatchResult(MatchResult matchResult)
        {
            MatchResults.Add(matchResult);
        }

        public void DisposeData()
        {
            foreach (CryInspectPoint item in CryInspectPoints)
            {
                item.DisposeData();
            }
            CryInspectPoints.Clear();
            foreach (MatchResult item in MatchResults)
            {
                item.DisposeData();
            }
            MatchResults.Clear();
        }
    }


    /// <summary>
    /// 匹配结果
    /// </summary>
    public class MatchResult
    {
        public MatchResult() { }
        public MatchResult(string name)
        {
            MatchName = name;
        }
        public string MatchName { get; set; }
        public List<MatchLocation> matchLocations = new List<MatchLocation>();
        public List<CryMatchPoint> matchPoint = new List<CryMatchPoint>();


        public double matchModelLocalRow = 0;
        public double matchModelLocalCol = 0;
        public double matchModelLocalAngle = 0;

        public HTuple Rows = new HTuple();
        //public List<double> DRows = new List<double>();

        public HTuple Columns = new HTuple();
        //public List<double> DColumns = new List<double>();

        public HTuple Phis = new HTuple();
        //public List<double> DPhis = new List<double>();

        public HTuple Scores = new HTuple();
        //public List<double> DScores = new List<double>();

        public List<string> StageTime = new List<string>();


        /// <summary>
        /// 图像偏移数据,用于存定位补偿的相关信息
        /// </summary>
        public List<ImageOffset> ImageOffsets = new List<ImageOffset>();

    
        //public void FindMatchPoint(ref HTuple rows, ref HTuple cols, ref HTuple angles, ref HTuple scores, string name)
        //{
        //    HTuple rowGreater = new HTuple();
        //    HTuple rowLess = new HTuple();
        //    HTuple colGreater = new HTuple();
        //    HTuple colLess = new HTuple();
        //    HTuple rowMatch = new HTuple();
        //    HTuple colMatch = new HTuple();
        //    HTuple finalMatch = new HTuple();
        //    HTuple index = new HTuple();
        //    foreach (CryMatchPoint item in matchPoint)
        //    {
        //        if (rows.Length < 1)
        //        {
        //            return;
        //        }
        //        rowGreater.Dispose();
        //        HOperatorSet.TupleGreaterElem(rows, item.MatchAreaRowMin, out rowGreater);
        //        rowLess.Dispose();
        //        HOperatorSet.TupleLessElem(rows, item.MatchAreaRowMax, out rowLess);
        //        colGreater.Dispose();
        //        HOperatorSet.TupleGreaterElem(cols, item.MatchAreaColMin, out colGreater);
        //        colLess.Dispose();
        //        HOperatorSet.TupleLessElem(cols, item.MatchAreaColMax, out colLess);
        //        rowMatch.Dispose();
        //        HOperatorSet.TupleAnd(rowGreater, rowLess, out rowMatch);
        //        colMatch.Dispose();
        //        HOperatorSet.TupleAnd(colGreater, colLess, out colMatch);
        //        finalMatch.Dispose();
        //        HOperatorSet.TupleAnd(rowMatch, colMatch, out finalMatch);
        //        index.Dispose();
        //        HOperatorSet.TupleFind(finalMatch, 1, out index);
        //        if (index != -1)
        //        {
        //            int ind = index[0];
        //            item.subMatchPoint.Add(new CryMatchPoint(rows[ind].D, cols[ind].D, angles[ind].D, scores[ind].D, 0, name));
        //            HTuple rowsTran;
        //            rowsTran = rows.TupleRemove(ind);
        //            rows.Dispose();
        //            rows = rowsTran;
        //            HTuple colsTran;
        //            colsTran = cols.TupleRemove(ind);
        //            cols.Dispose();
        //            cols = colsTran;
        //            HTuple anglesTran;
        //            anglesTran = angles.TupleRemove(ind);
        //            angles.Dispose();
        //            angles = anglesTran;
        //            HTuple scoreTran;
        //            scoreTran = scores.TupleRemove(ind);
        //            scores.Dispose();
        //            scores = scoreTran;

        //        }
        //    }

        //    rowGreater.Dispose();
        //    rowLess.Dispose();
        //    colGreater.Dispose();
        //    colLess.Dispose();
        //    rowMatch.Dispose();
        //    colMatch.Dispose();
        //    finalMatch.Dispose();
        //    index.Dispose();

        //}

        public void AddMatchPoint(double row, double col, double angle, double score, int index, string pointClass)
        {
            matchPoint.Add(new CryMatchPoint(row, col, angle, score, matchModelLocalRow, matchModelLocalCol, matchModelLocalAngle, MatchName));
            Rows.Append(row);
            Columns.Append(col);
            Phis.Append(angle);
            Scores.Append(score);
        }

        public void DisposeData()
        {
            Rows.Dispose();
            Columns.Dispose();
            Phis.Dispose();
            Scores.Dispose();

            foreach (CryMatchPoint item in matchPoint)
            {
                item.DisposeData();
            }
            matchPoint.Clear();
            matchPoint = null;
            foreach (ImageOffset item in ImageOffsets)
            {
                item.DisposeData();
            }
            ImageOffsets.Clear();
            ImageOffsets = null;
            //foreach (MatchLocation item in matchLocations)
            //{
            //    item.Dispose();
            //}
            //matchLocations.Clear();
            //matchLocations = null;

            //DRows.Clear();
            //DRows = null;

            //DColumns.Clear();
            //DColumns = null;

            //DPhis.Clear();
            //DPhis = null;

            //DScores.Clear();
            //DScores = null;

            StageTime.Clear();
            StageTime = null;
        }
    }
    public class MatchDiff
    {
        public MatchDiff() { }
        public MatchDiff(string name)
        {
            InspectItemName = name;
        }
        public string InspectItemName = "";
        public double ColumnDiff = 0;
        public double RowDiff = 0;
        public double AngleDiff = 0;
    }
    /// <summary>
    /// 每个检测项的模板原点，因各个项不同
    /// </summary>
    public class MatchLocation
    {
        public MatchLocation()
        {
            MatchLocaRow = new HTuple(0);
            MatchLocaCol = new HTuple(0);
            MatchLocaPhi = new HTuple(0);

            MatchLocaRowDiff = new HTuple(0);
            MatchLocaColDiff = new HTuple(0);
            MatchLocaPhiDiff = new HTuple(0);

            MatchRowMakeUpValue = new HTuple(0);
            MatchColMakeUpValue = new HTuple(0);
            MatchPhiMakeUpValue = new HTuple(0);
        }

        public string InspectItemName = "";

        /// <summary>
        /// 已计算过偏移值得模板中心坐标
        /// </summary>
        public HTuple MatchLocaRow;
        public HTuple MatchLocaCol;
        public HTuple MatchLocaPhi;


        /// <summary>
        /// 保存位置校正的行列角度偏差值
        /// </summary>
        public HTuple MatchLocaRowDiff;
        public HTuple MatchLocaColDiff;
        public HTuple MatchLocaPhiDiff;


        /// <summary>
        /// 行列坐标以及角度的补偿值
        /// </summary>
        public HTuple MatchRowMakeUpValue;
        public HTuple MatchColMakeUpValue;
        public HTuple MatchPhiMakeUpValue;

        public void Dispose()
        {
            MatchLocaRow.Dispose();
            MatchLocaCol.Dispose();
            MatchLocaPhi.Dispose();

            MatchLocaRowDiff.Dispose();
            MatchLocaColDiff.Dispose();
            MatchLocaPhiDiff.Dispose();

            MatchRowMakeUpValue.Dispose();
            MatchColMakeUpValue.Dispose();
            MatchPhiMakeUpValue.Dispose();
        }

    }
    public class ImageOffset
    {
        public ImageOffset(string name)
        {
            Name = name;
        }
        public string Name = "";

        //用于定位补偿晶粒位置
        public List<double> OffsetCryRows = new List<double>();
        public List<double> OffsetCryColumns = new List<double>();
        public List<double> OffsetCryPhis = new List<double>();

        //在当前光的定位到的晶粒数据
        public List<double> MatchOffsetCryRows = new List<double>();
        public List<double> MatchOffsetCryColumns = new List<double>();
        public List<double> MatchOffsetCryPhis = new List<double>();

        /// <summary>
        /// 跟主定位模板之间的中心差
        /// </summary>
        public double BaseModelCenterOffsetRow = 0;
        public double BaseModelCenterOffsetCol = 0;

        //补偿的值
        public double OffsetRowValue = 0;
        public double OffsetColValue = 0;

        //迭代数目
        public int IteraNum = 0;

        public void DisposeData()
        {

        }
    }
}
