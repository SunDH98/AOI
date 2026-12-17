using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace PublicFuctionMeth
{
    public class ScanShotPoint
    {
        public ScanShotPoint() { }
        public ScanShotPoint(int index,int row, int col, double axisRow, double axisCol,double imageAxisRow,double imageAxisCol,int rowDirect,int colDirect)
        {
            Index = index;

            Row = row;
            Col = col;

            SnapAxisRow = axisRow;
            SnapAxisCol = axisCol;

            ImageAxisRow = imageAxisRow;
            ImageAxisCol = imageAxisCol;

            RowDirect = rowDirect;
            ColDirect = colDirect;
        }
     

        public bool Use { get; set; } = true;

        public int Index { get; set; } = -1;

        public int Row { get; set; }
        public int Col { get; set; }

        public int RowDirect { get; set; } = 1;
        public int ColDirect { get; set; } = 1;

        public double FinalAxisRow
        {
            get
            {
                return SnapAxisRow + (PreAxisOffsetRow * RowDirect);
            }

        }
        public double FinalAxisColumn
        {
            get
            {
                return SnapAxisCol + (PreAxisOffsetColumn * ColDirect);
            }
        }

        public double FinalImageAxisRow
        {
            get
            {
                return ImageAxisRow + PreAxisOffsetRow;
            }

        }
        public double FinalImageAxisColumn
        {
            get
            {
                return ImageAxisCol + PreAxisOffsetColumn;
            }
        }


        public double SnapAxisRow { get; set; }
      
        public double SnapAxisCol { get; set; }


        public double ImageAxisRow { get; set; }
        public double ImageAxisCol { get; set; }


        public double PreAxisOffsetRow { get; set; } = 0;
        public double PreAxisOffsetColumn { get; set; } = 0;

        #region 预扫相机对应图像坐标
        public double ImageRowPre { get; set; }
        public double ImageColPre { get; set; }
        #endregion


        public bool SpotCheckPoint { get; set; } = false;

        public override string ToString()
        {
            return "第" + Index + "次||R:" + Row + "||C:" + Col + "||AxisRow:" + SnapAxisRow + "||AxisCol:" + SnapAxisCol;
        }
        public void Init()
        {
            PreAxisOffsetColumn = 0;
            PreAxisOffsetRow = 0;
        }
    }
}
