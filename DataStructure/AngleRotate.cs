/**********************************************

      类 名 称:AngleRotate
      命名空间:D_COW.Function
      创建时间:2021/5/8 18:25:16
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using DataStructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructure
{
    public class AngleRotate
    {
        /// <summary>
        /// 行互换
        /// </summary>
        /// <param name="Data"></param>
        /// <param name="ReverseData"></param>
        public static ChipInfo[,] RowExchange(ChipInfo[,] Data)
        {
            int row = Data.GetLength(0);
            int col = Data.GetLength(1);
            ChipInfo[,] ReverseData = new ChipInfo[row, col];
            int m_row = row / 2;
            for (int i = 0; i < m_row; i++)
                for (int j = 0; j < col; j++)
                {
                    ChipInfo k = Data[i, j];
                    ReverseData[i, j] = Data[row - 1 - i, j];
                    ReverseData[row - 1 - i, j] = k;
                    if (ReverseData[i, j] != null)
                    {
                        //ReverseData[i, j].m_waferrow = i;
                        //ReverseData[i, j].m_wafercol = j;

                        ReverseData[i, j].m_waferrow = -Data[row - 1 - i, j].m_waferrow;
                    }
                    if (ReverseData[row - 1 - i, j] != null)
                    {
                        //ReverseData[row - 1 - i, j].m_waferrow = row - 1 - i;
                        //ReverseData[row - 1 - i, j].m_wafercol = j;

                        ReverseData[row - 1 - i, j].m_waferrow = -k.m_waferrow;
                    }

                }
            int value = row % 2; //如果是1，代表是奇数，还要对中间的值赋值，偶数就不用
            if (value > 0) //奇数
            {
                for (int j = 0; j < col; j++)
                {
                    if (Data[m_row, j] != null)
                    {
                        //ReverseData[m_row, j] = Data[m_row, j];
                        //ReverseData[m_row, j].m_waferrow = m_row;
                        //ReverseData[m_row, j].m_wafercol = j;

                        ReverseData[m_row, j] = Data[m_row, j];
                        int waferRow = Data[m_row, j].m_waferrow;
                        int waferCol = Data[m_row, j].m_wafercol;
                        ReverseData[m_row, j].m_waferrow = waferRow;
                        ReverseData[m_row, j].m_wafercol = waferCol;
                    }
                }
            }


            return ReverseData;
        }
        /// <summary>
        /// 行互换
        /// </summary>
        /// <param name="Data"></param>
        /// <param name="ReverseData"></param>
        public static List<ChipInfo> RowExchange(List<ChipInfo> Data)
        {
            List<ChipInfo> ReverseData = new List<ChipInfo>();

            foreach (ChipInfo item in Data)
            {
                ChipInfo chip = item.Clone();
                chip.m_waferrow = -item.m_waferrow;
                ReverseData.Add(chip);
            }
            return ReverseData;
        }

        /// <summary>
        /// 列互换
        /// </summary>
        /// <param name="ReverseData"></param>
        public static ChipInfo[,] ColExchange(ChipInfo[,] Data)
        {
            int row = Data.GetLength(0);
            int col = Data.GetLength(1);
            ChipInfo[,] ReverseData = new ChipInfo[row, col];
            int mcol = col / 2;
            for (int i = 0; i < row; i++)
                for (int j = 0; j < mcol; j++)
                {
                    //ChipInfo k = Data[i][j];
                    ReverseData[i, j] = Data[i, col - 1 - j];
                    ReverseData[i, col - 1 - j] = Data[i, j];
                    if (ReverseData[i, j] != null)
                    {
                        //ReverseData[i, j].m_waferrow = i;
                        //ReverseData[i, j].m_wafercol = j;

                        ReverseData[i, j].m_wafercol = -Data[i, col - 1 - j].m_wafercol;

                    }
                    if (ReverseData[i, col - 1 - j] != null)
                    {
                        //ReverseData[i, col - 1 - j].m_waferrow = i;
                        //ReverseData[i, col - 1 - j].m_wafercol = col - 1 - j;

                        ReverseData[i, col - 1 - j].m_wafercol = -Data[i, j].m_wafercol;
                    }
                }

            int value = col % 2; //如果是1，代表是奇数，还要对中间的值赋值，偶数就不用
            if (value > 0) //奇数
            {
                for (int i = 0; i < row; i++)
                {
                    if (Data[i, mcol] != null)
                    {
                        //ReverseData[i, mcol] = Data[i, mcol];
                        //ReverseData[i, mcol].m_waferrow = i;
                        //ReverseData[i, mcol].m_wafercol = mcol;


                        ReverseData[i, mcol] = Data[i, mcol];
                        int waferRow = Data[i, mcol].m_waferrow;
                        int waferCol = Data[i, mcol].m_wafercol;
                        ReverseData[i, mcol].m_waferrow = waferRow;
                        ReverseData[i, mcol].m_wafercol = waferCol;
                    }
                }
            }

            return ReverseData;
        }

        /// <summary>
        /// 列互换
        /// </summary>
        /// <param name="ReverseData"></param>
        public static List< ChipInfo> ColExchange(List<ChipInfo> Data)
        {
            List<ChipInfo> ReverseData = new List<ChipInfo>();

            foreach (ChipInfo item in Data)
            {
                ChipInfo chip = item.Clone();
                chip.m_wafercol = -item.m_wafercol;
                ReverseData.Add(chip);
            }
            return ReverseData;
        }

        public static ChipInfo[,] Reverse(ChipInfo[,] Data)
        {
            int row = Data.GetLength(0);
            int col = Data.GetLength(1);
            ChipInfo[,] ReverseData = new ChipInfo[col, row];

            for (int i = 0; i < row; i++)
                for (int j = 0; j < col; j++)
                {
                    //ReverseData[j, i] = Data[i, j];
                    if (Data[i, j] != null)
                    {
                        ReverseData[j, i] = Data[i, j];
                        int waferRow = Data[i, j].m_wafercol;
                        int waferCol = Data[i, j].m_waferrow;
                        ReverseData[j, i].m_waferrow = waferRow;
                        ReverseData[j, i].m_wafercol = waferCol;
                    }
                }

            return ReverseData;
        }

        public static List<ChipInfo> Reverse(List<ChipInfo> Data)
        {
            List<ChipInfo> ReverseData = new List<ChipInfo>();

            foreach (ChipInfo item in Data)
            {
                ChipInfo chip = item.Clone();
                chip.m_wafercol = item.m_waferrow;
                chip.m_waferrow = item.m_wafercol;
                ReverseData.Add(chip);
            }
            return ReverseData;
        }







        /// <summary>
        /// 旋转90度是对矩阵转置，然后列对换
        /// </summary>
        /// <param name="Data"></param>
        /// <param name="ReverseData"></param>
        public static ChipInfo[,] Angle90(ChipInfo[,] Data)
        {
            int row = Data.GetLength(0);
            int col = Data.GetLength(1);
            ChipInfo[,] ReverseData = new ChipInfo[row, col];
            ChipInfo[,] TranData = new ChipInfo[row, col];
            TranData = Reverse(Data);
            //for (int i = 0; i < row; i++)
            //    for (int j = 0; j < col; j++)
            //    {
            //        ReverseData[j, i] = Data[i, j];
            //    }

            ReverseData = ColExchange(TranData);

            return ReverseData;
        }

        /// <summary>
        /// 旋转90度是对矩阵转置，然后列对换
        /// </summary>
        /// <param name="Data"></param>
        /// <param name="ReverseData"></param>
        public static List<ChipInfo> Angle90(List<ChipInfo> Data)
        {

            List<ChipInfo> ReverseData = new List<ChipInfo>();
            List<ChipInfo> TranData = new List<ChipInfo>();
            TranData = Reverse(Data);
            ReverseData = ColExchange(TranData);
            return ReverseData;
        }

        /// <summary>
        /// 先将行对换，后将列对换
        /// </summary>
        /// <param name="Data"></param>
        /// <returns></returns>
        public static ChipInfo[,] Angle180(ChipInfo[,] Data)
        {
            int row = Data.GetLength(0);
            int col = Data.GetLength(1);
            ChipInfo[,] ReverseData = new ChipInfo[row, col];
            ChipInfo[,] TranData = new ChipInfo[row, col];
            TranData = RowExchange(Data); //行对换，列对换
            ReverseData = ColExchange(TranData);

            return ReverseData;
        }
        /// <summary>
        /// 先将行对换，后将列对换
        /// </summary>
        /// <param name="Data"></param>
        /// <returns></returns>
        public static List< ChipInfo> Angle180(List<ChipInfo> Data)
        {
            List<ChipInfo> ReverseData = new List<ChipInfo>();
            List<ChipInfo> TranData = new List<ChipInfo>();
            TranData = RowExchange(Data); //行对换，列对换
            ReverseData = ColExchange(TranData);
            return ReverseData;
        }
        /// <summary>
        /// 转置数据,然后行互换
        /// </summary>
        /// <param name="Data"></param>
        /// <returns></returns>
        public static ChipInfo[,] Angle270(ChipInfo[,] Data)
        {
            int row = Data.GetLength(0);
            int col = Data.GetLength(1);
            ChipInfo[,] ReverseData = new ChipInfo[row, col];
            ChipInfo[,] TranData = new ChipInfo[row, col];
            TranData = Reverse(Data);
            ReverseData = RowExchange(TranData);
            return ReverseData;
        }
        /// <summary>
        /// 转置数据,然后行互换
        /// </summary>
        /// <param name="Data"></param>
        /// <returns></returns>
        public static List<ChipInfo> Angle270(List<ChipInfo> Data)
        {
            List<ChipInfo> ReverseData = new List<ChipInfo>();
            List<ChipInfo> TranData = new List<ChipInfo>();
            TranData = Reverse(Data);
            ReverseData = RowExchange(TranData);
            return ReverseData;
        }




        public static ChipInfo[,] AngRotate(RotateType mRotateType, ChipInfo[,] Data)
        {
            ChipInfo[,] ReverseData = null;
            ChipInfo[,] TranData = null;
            switch (mRotateType)
            {
                case RotateType.Rotate90:
                    ReverseData = Angle90(Data);
                    break;
                case RotateType.Rotate180:
                    ReverseData = Angle180(Data);
                    break;
                case RotateType.Rotate270:
                    ReverseData = Angle270(Data);
                    break;

                case RotateType.Rotate90AndRowExChange:
                    TranData = Angle90(Data);
                    ReverseData = RowExchange(TranData);
                    break;
                case RotateType.Rotate180AndRowExChange:
                    TranData = Angle180(Data);
                    ReverseData = RowExchange(TranData);
                    break;
                case RotateType.Rotate270AndRowExChange:
                    TranData = Angle270(Data);
                    ReverseData = RowExchange(TranData);
                    break;

                case RotateType.Rotate90AndColExChange:
                    TranData = Angle90(Data);
                    ReverseData = ColExchange(TranData);
                    break;
                case RotateType.Rotate180AndColExChange:
                    TranData = Angle180(Data);
                    ReverseData = ColExchange(TranData);
                    break;
                case RotateType.Rotate270AndColwExChange:
                    TranData = Angle270(Data);
                    ReverseData = ColExchange(TranData);
                    break;
                case RotateType.RowExChange:
                    ReverseData = RowExchange(Data);
                    break;
                case RotateType.ColExChange:
                    ReverseData = ColExchange(Data);
                    break;
                default:
                    ReverseData = Data;
                    break;
            }

            return ReverseData;

        }

        public static List<ChipInfo> AngRotate(RotateType mRotateType, List<ChipInfo> Data)
        {
            List<ChipInfo> ReverseData = new List<ChipInfo>();
            List<ChipInfo> TranData = new List<ChipInfo>();
            switch (mRotateType)
            {
                case RotateType.Rotate90:
                    ReverseData = Angle90(Data);
                    break;
                case RotateType.Rotate180:
                    ReverseData = Angle180(Data);
                    break;
                case RotateType.Rotate270:
                    ReverseData = Angle270(Data);
                    break;

                case RotateType.Rotate90AndRowExChange:
                    TranData = Angle90(Data);
                    ReverseData = RowExchange(TranData);
                    break;
                case RotateType.Rotate180AndRowExChange:
                    TranData = Angle180(Data);
                    ReverseData = RowExchange(TranData);
                    break;
                case RotateType.Rotate270AndRowExChange:
                    TranData = Angle270(Data);
                    ReverseData = RowExchange(TranData);
                    break;

                case RotateType.Rotate90AndColExChange:
                    TranData = Angle90(Data);
                    ReverseData = ColExchange(TranData);
                    break;
                case RotateType.Rotate180AndColExChange:
                    TranData = Angle180(Data);
                    ReverseData = ColExchange(TranData);
                    break;
                case RotateType.Rotate270AndColwExChange:
                    TranData = Angle270(Data);
                    ReverseData = ColExchange(TranData);
                    break;
                case RotateType.RowExChange:
                    ReverseData = RowExchange(Data);
                    break;
                case RotateType.ColExChange:
                    ReverseData = ColExchange(Data);
                    break;
                default:
                    foreach (ChipInfo item in Data)
                    {
                        ReverseData.Add(item.Clone());
                    }
                    break;
            }

            return ReverseData;

        }

        public static void ReturnAngRotatePoint(RotateType mRotateType, int rotateRow,int rotateColumn,out int row,out int column)
        {
            row = 0;
            column = 0;
            switch (mRotateType)
            {
                case RotateType.Rotate90:
                    row = rotateColumn;
                    column = rotateRow;
                    row = -row;
                    break;
                case RotateType.Rotate180:
                    row = -rotateRow;
                    column = -rotateColumn;
                    break;
                case RotateType.Rotate270:
                    row = rotateColumn;
                    column = rotateRow;
                    column = -column;
                    break;
                case RotateType.None:
                    row = rotateRow;
                    column = rotateColumn;
                    break;

            }
        }

    }

    public enum RotateType
    {

        /// <summary>
        /// 行互换
        /// </summary>
        RowExChange = 0,
        /// <summary>
        /// 列互换
        /// </summary>
        ColExChange = 1,

        /// <summary>
        /// 旋转90度
        /// </summary>
        Rotate90 = 2,
        /// <summary>
        /// 旋转180度
        /// </summary>
        Rotate180 = 3,
        /// <summary>
        /// 旋转270度
        /// </summary>
        Rotate270 = 4,


        /// <summary>
        /// 旋转90度和行互换
        /// </summary>
        Rotate90AndRowExChange = 5,
        /// <summary>
        /// 旋转180度和行互换
        /// </summary>
        Rotate180AndRowExChange = 6,
        /// <summary>
        /// 旋转270度和行互换
        /// </summary>
        Rotate270AndRowExChange = 7,

        /// <summary>
        /// 旋转90度和列互换
        /// </summary>
        Rotate90AndColExChange = 8,
        /// <summary>
        /// 旋转180度和列互换
        /// </summary>
        Rotate180AndColExChange = 9,
        /// <summary>
        /// 旋转270度和列互换
        /// </summary>
        Rotate270AndColwExChange = 10,

        /// <summary>
        /// 不做任何旋转
        /// </summary>
        None = 11
    }
}
