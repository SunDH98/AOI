/**
* 命名空间: MainFrame
*
* 功 能： 图像汇总排序
* 类 名： CombianImage
* 作 者： DingHw
* 
* Ver 变更日期      负责人   变更内容
* ───────────────────────────────────
* 
*
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataStructure;

namespace D_AOISystem
{


    public class SignalOrder
    {
        /// <summary>
        /// 单张排序
        /// </summary>
        /// <param name="ChipInfoListArray"></param>
        /// <param name="RowDis">像素间距</param>
        /// <param name="ColDis">像素间距</param>
        public static void Sort(List<ChipInfo> ChipInfoListArray,double RowDis,double ColDis)
        {
            SOrderByRow(ChipInfoListArray, RowDis);
            SOrderByCol(ChipInfoListArray, ColDis);
        }


         static void SOrderByRow(List<ChipInfo> ChipInfoListArray, double RowDis)
        {
            List<ChipInfo> chips = ChipInfoListArray;

            chips = chips.OrderBy((o) => o.m_row_Image).ToList();

            double minRowDis = RowDis;//行间距

            List<ChipInfo> sRow = new List<ChipInfo>();


            ChipInfo temp = chips[0];//首个
            int rowNum = 0;
            for (int i = 0; i < chips.Count; i++)
            {

                if (Math.Abs(temp.m_row_Image - chips[i].m_row_Image) < minRowDis)
                {
                    sRow.Add(chips[i]);
                    chips[i].m_waferrow = rowNum;
                }
                else//如果大于行差，则进入下一行
                {
                    temp = chips[i];
                    sRow.Clear();

                    rowNum++;

                    sRow.Add(chips[i]);
                    chips[i].m_waferrow = rowNum;
                }
            }
        }



         static void SOrderByCol(List<ChipInfo> ChipInfoListArray, double ColDis)
         {
            List<ChipInfo> chips = ChipInfoListArray;

            chips = chips.OrderBy((o) => o.m_col_Image).ToList();

            double minColDis = ColDis;//列间距

            List<ChipInfo> sCol = new List<ChipInfo>();

            ChipInfo temp = chips[0];//首个
            int colNum = 0;
            for (int i = 0; i < chips.Count; i++)
            {

                if (Math.Abs(temp.m_col_Image - chips[i].m_col_Image) < minColDis)
                {
                    sCol.Add(chips[i]);
                    chips[i].m_wafercol = colNum;
                }
                else//如果大于列差，则进入下一列
                {
                    temp = chips[i];
                    sCol.Clear();
                    colNum++;

                    sCol.Add(chips[i]);
                    chips[i].m_wafercol = colNum;
                }
            }
        }

        /// <summary>
        /// 单张排序
        /// </summary>
        /// <param name="ChipInfoListArray"></param>
        /// <param name="RowDis">像素间距</param>
        /// <param name="ColDis">像素间距</param>
        public static void Sort(List<ChipInfo> ChipInfoListArray, double RowDis, double ColDis, double distPix)
        {
            //先找出相邻的拍照行列的晶粒,进行排序
            SOrderByRow(ChipInfoListArray, RowDis, distPix);
            SOrderByCol(ChipInfoListArray, ColDis, distPix);
        }

        static void SOrderByRow(List<ChipInfo> ChipInfoListArray, double RowDis, double distPix)
        {
            List<ChipInfo> chips = ChipInfoListArray;

            chips = chips.OrderBy((o) => o.m_AxisRowlocal).ToList();

            double minRowDis = RowDis * distPix;//行间距

            List<ChipInfo> sRow = new List<ChipInfo>();


            ChipInfo temp = chips[0];//首个
            int rowNum = 0;
            for (int i = 0; i < chips.Count; i++)
            {

                if (Math.Abs(temp.m_AxisRowlocal - chips[i].m_AxisRowlocal) < minRowDis * 8 / 10)
                {
                    sRow.Add(chips[i]);
                    chips[i].m_waferrow = rowNum;
                }
                else //如果大于行差，则进入下一行
                {

                    double dist = Math.Abs(temp.m_AxisRowlocal - chips[i].m_AxisRowlocal);//判断4舍五入
                    double distNum = (dist / minRowDis);
                    int nDistNum = (int)distNum;
                    double distdecimals = distNum - nDistNum;//或者取余运算
                    if (distdecimals >= 0.8)
                        nDistNum++;

                    temp = chips[i];
                    sRow.Clear();

                    if (nDistNum == 0)
                        rowNum++;
                    else
                        rowNum += nDistNum;

                    sRow.Add(chips[i]);
                    chips[i].m_waferrow = rowNum;
                }
                //temp = chips[i];
            }
        }



        static void SOrderByCol(List<ChipInfo> ChipInfoListArray, double ColDis, double distPix)
        {
            List<ChipInfo> chips = ChipInfoListArray;

            chips = chips.OrderBy((o) => o.m_AxisCollocal).ToList();

            double minColDis = ColDis * distPix;//列间距

            List<ChipInfo> sCol = new List<ChipInfo>();

            ChipInfo temp = chips[0];//首个
            int colNum = 0;
            for (int i = 0; i < chips.Count; i++)
            {

                if (Math.Abs(temp.m_AxisCollocal - chips[i].m_AxisCollocal) < minColDis * 8 / 10)
                {
                    sCol.Add(chips[i]);
                    chips[i].m_wafercol = colNum;
                }
                else//如果大于列差，则进入下一列
                {
                    double dist = Math.Abs(temp.m_AxisCollocal - chips[i].m_AxisCollocal);//判断4舍五入
                    double distNum = (dist / minColDis);
                    int nDistNum = (int)distNum;
                    double distdecimals = distNum - nDistNum;//或者取余运算
                    if (distdecimals >= 0.8)
                        nDistNum++;

                    temp = chips[i];
                    sCol.Clear();

                    if (nDistNum == 0)
                        colNum++;
                    else
                        colNum += nDistNum;
                    sCol.Add(chips[i]);
                    chips[i].m_wafercol = colNum;
                }
            }
        }

    }


}
