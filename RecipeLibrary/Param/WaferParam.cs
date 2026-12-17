/**********************************************

      类 名 称:WaferParam
      命名空间:D_COW.DataInfo
      创建时间:2021/5/4 15:12:41
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using PublicFuctionMeth;

namespace RecipeLibrary
{
    public class WaferParam
    {
        [DisplayName("晶圆尺寸(英寸)")]
        public double WaferSize { set; get; } = 4;

        [DisplayName("扩膜率")]
        public double EnlargeRate { set; get; } = 1.2;

        [DisplayName("晶粒宽度")]
        public int ChipWidth { set; get; }

        [DisplayName("晶粒高度")]
        public int ChipHeiht { set; get; }

        [DisplayName("晶粒行间距(Pix)")]
        public int ChipRowDis { set; get; }

        [DisplayName("晶粒列间距(Pix)")]
        public int ChipColDis { set; get; }

        [DisplayName("两图之间晶粒重合比例")]
        public double ChipOverLap { set; get; }

        [Category("排序参数")]
        [DisplayName("允许误差间隔排序")]
        public bool AllowGapDis { set; get; } = false;
        [Category("排序参数")]
        [DisplayName("误差间隔")]
        public int GapDis { get; set; } = 2;
        [Category("排序参数")]
        [DisplayName("缩放比例")]
        public int Scale { get; set; } = 20;

     
        [Category("大晶体检测参数")]
        [DisplayName("开启大晶体检测")]
        public bool LargeCrystal { set; get; } = false;
        [Category("大晶体检测参数")]
        [DisplayName("指定单视野大晶体行数")]
        public int LargechipRowNum { set; get; } = 0;
        [Category("大晶体检测参数")]
        [DisplayName("指定单视野大晶体列数")]
        public int LargechipColNum { set; get; } = 0;


        public double mRowScanStep = 0;
        [Category("扫描数据")]
        [DisplayName("行扫描步距")]
        public double RowScanStep { get { return mRowScanStep; } }

        public double mColScanStep = 0;
        [Category("扫描数据")]
        [DisplayName("列扫描步距")]
        public double ColScanStep { get { return mColScanStep; } }

        public int mRowScanCount = 0;
        [Category("扫描数据")]
        [DisplayName("行扫描数目")]
        public int RowScanCount { get { return mRowScanCount; } }

        public int mColScanCount = 0;
        [Category("扫描数据")]
        [DisplayName("列扫描数目")]
        public int ColScanCount { get { return mColScanCount; } }

        public double mWaferChipRadius = 0;
        [Category("扫描数据")]
        [DisplayName("扫描晶元半径")]
        public double WaferChipRadius { get { return mWaferChipRadius; } }


        public double mRowScanStartPoint = 0;
        [Category("扫描数据")]
        [DisplayName("行扫描起点坐标")]
        public double RowScanStartPoint { get { return mRowScanStartPoint; } }

        public double mColumnScanStartPoint = 0;
        [Category("扫描数据")]
        [DisplayName("列扫描起点坐标")]
        public double ColumnScanStartPoint { get { return mColumnScanStartPoint; } }

        public void CalPlatScanData(bool rowFirst, double cameraPixel, double imgWidthMM, double imgHeightMM, int RowAxisOrientation, int ColAxisOrientation, double centerPointRow, double centerPointCol, out List<ScanShotPoint> scanShotPoints)
        {
            scanShotPoints = new List<ScanShotPoint>();

            //晶圆半径
            mWaferChipRadius = 25.4 * WaferSize * EnlargeRate / 2;

            //运动扫描的步距
            mRowScanStep = imgHeightMM - ChipRowDis * cameraPixel * ChipOverLap;
            mColScanStep = imgWidthMM - ChipColDis * cameraPixel * ChipOverLap;

            //确定总共扫描的行列数
            mRowScanCount = (int)Math.Ceiling(WaferChipRadius * 2 / RowScanStep);
            mColScanCount = (int)Math.Ceiling(WaferChipRadius * 2 / ColScanStep);

            //起点
            mRowScanStartPoint = centerPointRow - (WaferChipRadius * RowAxisOrientation * -1);
            mColumnScanStartPoint = centerPointCol - (WaferChipRadius * ColAxisOrientation * -1);


            int count = 0;
            if (rowFirst)
            {
               
                for (int r = 0; r < ColScanCount; r++)
                {
                    int scanNum = r % 2; //如果是0就是顺行，如果是1就是逆行
                    if (scanNum == 0)
                    {
                        for (int c = 0; c < RowScanCount; c++)
                        {

                            double row = mRowScanStartPoint + c * RowScanStep * RowAxisOrientation*-1;
                            double col = mColumnScanStartPoint + r * ColScanStep * ColAxisOrientation*-1;

                            double imageRow = mRowScanStartPoint + c * RowScanStep;
                            double imageCol = mColumnScanStartPoint + r * ColScanStep;

                            if (PointInCircle(row, col, centerPointRow, centerPointCol, WaferChipRadius))
                            {
                                scanShotPoints.Add(new ScanShotPoint(count,c, r, row, col, imageRow, imageCol,RowAxisOrientation,ColAxisOrientation));
                            }

                            count++;
                        }
                    }
                    else
                    {
                        for (int c = RowScanCount - 1; c > -1; c--)
                        {

                            double row = RowScanStartPoint + c * RowScanStep * RowAxisOrientation * -1;
                            double col = ColumnScanStartPoint + r * ColScanStep * ColAxisOrientation * -1;

                            double imageRow = RowScanStartPoint + c * RowScanStep;
                            double imageCol = ColumnScanStartPoint + r * ColScanStep;

                            if (PointInCircle(row, col, centerPointRow, centerPointCol, WaferChipRadius))
                            { 
                                scanShotPoints.Add(new ScanShotPoint(count,c, r, row, col, imageRow, imageCol,RowAxisOrientation,ColAxisOrientation));
                            }
                            count++;
                        }
                    }
                }
            }
            else
            {
                for (int r = 0; r < RowScanCount; r++)
                {
                    int scanNum = r % 2; //如果是0就是顺行，如果是1就是逆行
                    if (scanNum == 0)
                    {
                        for (int c = 0; c < ColScanCount; c++)
                        {

                            double row = RowScanStartPoint + r * RowScanStep * RowAxisOrientation * -1;
                            double col = ColumnScanStartPoint + c * ColScanStep * ColAxisOrientation * -1;

                            double imageRow = RowScanStartPoint + r * RowScanStep;
                            double imageCol = ColumnScanStartPoint + c * ColScanStep;

                            if (PointInCircle(row, col, centerPointRow, centerPointCol, WaferChipRadius))
                            {
                                scanShotPoints.Add(new ScanShotPoint(count,r, c, row, col, imageRow, imageCol,RowAxisOrientation,ColAxisOrientation));
                            }
                            count++;
                        }
                    }
                    else
                    {
                        for (int c = ColScanCount - 1; c > -1; c--)
                        {

                            double row = RowScanStartPoint + r * RowScanStep * RowAxisOrientation * -1;
                            double col = ColumnScanStartPoint + c * ColScanStep * ColAxisOrientation * -1;

                            double imageRow = RowScanStartPoint + r * RowScanStep;
                            double imageCol = ColumnScanStartPoint + c * ColScanStep;

                            if (PointInCircle(row, col, centerPointRow, centerPointCol, WaferChipRadius))
                            {
                                scanShotPoints.Add(new ScanShotPoint(count, r, c, row, col, imageRow, imageCol, RowAxisOrientation, ColAxisOrientation));
                            }
                            count++;
                        }
                    }
                }
            }
        
        }


   

        /// <summary>
        /// 拍照位置是不是在圆里，避免多拍照
        /// </summary>
        /// <param name="RowSnapPoint">0轴 </param>
        /// <param name="ColSnapPoint"></param>
        /// <param name="RowCenterPoint">0轴</param>
        /// <param name="ColCenterPoint"></param>
        /// <param name="?"></param>
        /// <param name="WaferSize"></param>
        /// <returns></returns>
        public bool PointInCircle(double RowSnapPoint, double ColSnapPoint, double RowCenterPoint, double ColCenterPoint, double CircleRadius)
        {
            double Distance = Math.Sqrt((RowSnapPoint - RowCenterPoint) * (RowSnapPoint - RowCenterPoint) +
                                        (ColSnapPoint - ColCenterPoint) * (ColSnapPoint - ColCenterPoint));

            if (Distance > CircleRadius + 7.68) //代表在圆的外面多加一点长度
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
