using DataStructure;
using DataStructureBase;
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using WaferDisp;

namespace PublicFuctionMeth
{
    public enum EroMapCryType
    {
        整体晶粒,
        最内圈
    }
    public static class ChipInfoModify
    {
        /// <summary>
        /// 从文件读取原始晶粒数据列表
        /// </summary>
        /// <param name="FilePath"></param>
        /// <param name="ChipInfoListArray"></param>
        /// <returns></returns>
        public static bool ReadOriChipInfoList(string strPath, string recipeName, out List<ChipInfo> ChipInfoListArray, out string WorkMes)
        {
            ChipInfoListArray = new List<ChipInfo>();
            WorkMes = "";
            try
            {
                string FilePath = strPath + "\\" + recipeName + "\\Products\\Ori-Map\\Ori-MapData.csv";
                if (File.Exists(FilePath))
                {
                    using (StreamReader fileRead = new StreamReader(FilePath, Encoding.Default))
                    {
                        StringBuilder str_build = new StringBuilder();
                        string mes = string.Empty;
                        //第一行是标题
                        mes = fileRead.ReadLine();
                        while (!fileRead.EndOfStream)
                        {
                            ChipInfo chipInfo = new ChipInfo();
                            str_build.Append(fileRead.ReadLine());
                            string[] data = str_build.ToString().Split(',');
                            str_build.Clear();
                            int i = 0;
                            chipInfo.m_waferrow = int.Parse(data[i++]);
                            chipInfo.m_wafercol = int.Parse(data[i++]);
                            chipInfo.m_Bin = Convert.ToInt32(data[i++]);
                            chipInfo.m_RowIndex = int.Parse(data[i++]);
                            chipInfo.m_ColIndex = int.Parse(data[i++]);
                            chipInfo.m_row_Image = int.Parse(data[i++]);
                            chipInfo.m_col_Image = int.Parse(data[i++]);
                            if (data.Length > i + 1)
                            {
                                chipInfo.m_AxisRowlocal = double.Parse(data[i++]);
                                chipInfo.m_AxisCollocal = double.Parse(data[i++]);
                                chipInfo.Mrow_Pos = int.Parse(data[i++]);
                                chipInfo.Mcol_Pos = int.Parse(data[i++]);
                            }
                            ChipInfoListArray.Add(chipInfo);
                        }

                    }
                    return true;
                }
                else
                {
                    WorkMes += "文件不存在!!";
                    return false;
                }
            }
            catch (Exception ex)
            {
                WorkMes += "读取原始晶粒文件异常\r\n" + ex.ToString();
                return false;
            }

        }
        /// <summary>
        /// 从文件读取晶粒数据列表
        /// </summary>
        /// <param name="FilePath"></param>
        /// <param name="ChipInfoListArray"></param>
        /// <returns></returns>
        public static bool ReadMeasureChipInfoList(string strPath, string recipeName, out List<ChipInfo> ChipInfoListArray)
        {
            ChipInfoListArray = new List<ChipInfo>();
            try
            {
                string FilePath = strPath + "\\" + recipeName + "\\Products\\Ori-Map\\Measure-MapData.csv";
                if (File.Exists(FilePath))
                {
                    using (StreamReader fileRead = new StreamReader(FilePath, Encoding.Default))
                    {
                        string mes = string.Empty;
                        //第一行是标题
                        mes = fileRead.ReadLine();

                        StringBuilder sb = new StringBuilder();

                        while (!fileRead.EndOfStream)
                        {
                            ChipInfo chipInfo = new ChipInfo();
                            sb.Append(fileRead.ReadLine());
                            string[] data = sb.ToString().Split(new char[] { ',' }, StringSplitOptions.None);
                            //[] data = sb.ToString().Split (',');
                            sb.Clear();

                            int i = 0;

                            chipInfo.m_waferrow = int.Parse(data[i++]);
                            chipInfo.m_wafercol = int.Parse(data[i++]);
                            chipInfo.m_Bin = int.Parse(data[i++]);
                            chipInfo.m_RowIndex = int.Parse(data[i++]);
                            chipInfo.m_ColIndex = int.Parse(data[i++]);
                            chipInfo.m_row_Image = int.Parse(data[i++]);
                            chipInfo.m_col_Image = int.Parse(data[i++]);

                            if (data.Length > i + 1)
                            {
                                chipInfo.m_AxisRowlocal = double.Parse(data[i++]);
                                chipInfo.m_AxisCollocal = double.Parse(data[i++]);
                                chipInfo.m_AxisRowWorld = double.Parse(data[i++]);
                                chipInfo.m_AxisColWorld = double.Parse(data[i++]);
                            }
                            if (data.Length >= i)
                            {
                                chipInfo.NGRegionColor = int.Parse(data[i++]);
                            }

                            ChipInfoListArray.Add(chipInfo);
                        }

                    }
                    return true;
                }
                else
                {
                    Log.Error("文件不存在:" + FilePath);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Error("读取晶粒文件异常");
                Log.Exception(ex);
                return false;
            }
        }
        public static bool WriteMeasureChipInfoList(string strPath, string recipeName, List<ChipInfo> ChipInfoListArray)
        {
            try
            {
                string FilePath = strPath + "\\" + recipeName + "\\Products\\Ori-Map\\Measure-MapData.csv";
                DirectoryInfo info = Directory.GetParent(FilePath); //当前文件路径文件夹是否存在，不存在就创建

                if (!info.Exists)
                {
                    info.Create();
                }
                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                }
                if (!File.Exists(FilePath))
                {
                    using (File.Create(FilePath)) { }
                }

                if (ChipInfoListArray.Count == 0) return true;

                StringBuilder str_build = new StringBuilder();
                using (StreamWriter fileWriter = new StreamWriter(FilePath, false, Encoding.Default))
                {
                    string mes = string.Empty;
                    //第一次生产map信息，需要重新创建文件
                    //mes = "RowIndex,ColIndex,RowImage,ColImage,Angle,AxisRowlocal,AxisCollocal," +
                    //            "WaferRow,WaferCol,Bin,CompareSource,UnSort,WaferErrorLoca,WaferErrorReason,NGRegionColor,ImagePath";
                    mes = "WaferRow,WaferCol,Bin,RowIndex,ColIndex,RowImage,ColImage, AxisRowlocal, AxisCollocal, AxisRowWorld, AxisColWorld, NGRegionColor";
                    fileWriter.WriteLine(mes);
                    foreach (ChipInfo chipinfo in ChipInfoListArray)
                    {
                        str_build = new StringBuilder();

                        str_build.Append(chipinfo.m_waferrow.ToString() + ",");
                        str_build.Append(chipinfo.m_wafercol.ToString() + ",");
                        str_build.Append(chipinfo.m_Bin.ToString() + ",");
                        str_build.Append(chipinfo.m_RowIndex + ",");
                        str_build.Append(chipinfo.m_ColIndex + ",");
                        str_build.Append(chipinfo.m_row_Image + ",");
                        str_build.Append(chipinfo.m_col_Image + ",");

                        str_build.Append(chipinfo.m_AxisRowlocal + ",");
                        str_build.Append(chipinfo.m_AxisCollocal + ",");
                        str_build.Append(chipinfo.m_AxisRowWorld + ",");
                        str_build.Append(chipinfo.m_AxisColWorld + ",");
                        str_build.Append(chipinfo.NGRegionColor + ",");

                        fileWriter.WriteLine(str_build.ToString());

                    }
                    fileWriter.Flush();
                }
            }
            catch (Exception ex)
            {

                Log.Error("晶粒列表数据写入文件异常");
                Log.Exception(ex);

                return false;
            }
            return true;
        }

        public static bool WriteSubStationChipInfoList(string strPath, string recipeName, List<ChipInfo> ChipInfoListArray)
        {
            try
            {
                string FilePath = strPath + "\\" + recipeName + "\\ChipList\\";
                DirectoryInfo info = Directory.GetParent(FilePath); //当前文件路径文件夹是否存在，不存在就创建

                if (!info.Exists)
                {
                    info.Create();
                }
                if (File.Exists(FilePath))
                {
                    File.Delete(FilePath);
                }
                if (!File.Exists(FilePath))
                {
                    using (File.Create(FilePath)) { }
                }

                if (ChipInfoListArray.Count == 0) return true;

                StringBuilder str_build = new StringBuilder();
                using (StreamWriter fileWriter = new StreamWriter(FilePath+"\\SubStationChips.csv", false, Encoding.Default))
                {
                    string mes = string.Empty;
                    //第一次生产map信息，需要重新创建文件
                    //mes = "RowIndex,ColIndex,RowImage,ColImage,Angle,AxisRowlocal,AxisCollocal," +
                    //            "WaferRow,WaferCol,Bin,CompareSource,UnSort,WaferErrorLoca,WaferErrorReason,NGRegionColor,ImagePath";
                    mes = "WaferRow,WaferCol,Bin,RowIndex,ColIndex,RowImage,ColImage, AxisRowlocal, AxisCollocal, MRowPos, MColPos, NGRegionColor";
                    fileWriter.WriteLine(mes);
                    foreach (ChipInfo chipinfo in ChipInfoListArray)
                    {
                        str_build = new StringBuilder();
                    
                        str_build.Append(chipinfo.m_waferrow.ToString() + ",");
                        str_build.Append(chipinfo.m_wafercol.ToString() + ",");
                        str_build.Append(chipinfo.m_Bin.ToString() + ",");
                        str_build.Append(chipinfo.m_RowIndex + ",");
                        str_build.Append(chipinfo.m_ColIndex + ",");
                        str_build.Append(chipinfo.m_row_Image + ",");
                        str_build.Append(chipinfo.m_col_Image + ",");

                        str_build.Append(chipinfo.m_AxisRowlocal + ",");
                        str_build.Append(chipinfo.m_AxisCollocal + ",");
            
                        str_build.Append(chipinfo.NGRegionColor + ",");
                        fileWriter.WriteLine(str_build.ToString());

                    }
                    fileWriter.Flush();
                }
            }
            catch (Exception ex)
            {

                Log.Error("晶粒列表数据写入文件异常");
                Log.Exception(ex);

                return false;
            }
            return true;
        }

        /// <summary>
        /// 从文件读取晶粒数据列表
        /// </summary>
        /// <param name="FilePath"></param>
        /// <param name="ChipInfoListArray"></param>
        /// <returns></returns>
        public static bool ReadSubStationChipInfoList(string strPath, string recipeName, out List<ChipInfo> ChipInfoListArray)
        {
            ChipInfoListArray = new List<ChipInfo>();
            try
            {
                string FilePath = strPath + "\\" + recipeName + "\\Products\\Ori-Map\\Measure-MapData.csv";
                if (File.Exists(FilePath))
                {
                    using (StreamReader fileRead = new StreamReader(FilePath, Encoding.Default))
                    {
                        string mes = string.Empty;
                        //第一行是标题
                        mes = fileRead.ReadLine();

                        StringBuilder sb = new StringBuilder();

                        while (!fileRead.EndOfStream)
                        {
                            ChipInfo chipInfo = new ChipInfo();
                            sb.Append(fileRead.ReadLine());
                            string[] data = sb.ToString().Split(new char[] { ',' }, StringSplitOptions.None);
                            
                            sb.Clear();
                            int i = 0;
                            chipInfo.m_waferrow = int.Parse(data[i++]);
                            chipInfo.m_wafercol = int.Parse(data[i++]);
                            chipInfo.m_Bin = Convert.ToInt32(data[i++]);
                            chipInfo.m_RowIndex = int.Parse(data[i++]);
                            chipInfo.m_ColIndex = int.Parse(data[i++]);
                            chipInfo.m_row_Image = int.Parse(data[i++]);
                            chipInfo.m_col_Image = int.Parse(data[i++]);
                            chipInfo.m_AxisRowlocal = double.Parse(data[i++]);
                            chipInfo.m_AxisCollocal = double.Parse(data[i++]);
                            chipInfo.NGRegionColor = int.Parse(data[i++]);
                            ChipInfoListArray.Add(chipInfo);
                        }

                    }
                    return true;
                }
                else
                {
                    Log.Error("文件不存在:" + FilePath);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Error("读取晶粒文件异常");
                Log.Exception(ex);
                return false;
            }
        }



        /// <summary>
        /// 将列表数据转换为数组
        /// </summary>
        /// <param name="ProbewaferChipdataList"></param>
        /// <param name="ChipInfoListList"></param>
        public static bool ListConvertChipInfoArray(List<ChipInfo> ProbewaferChipdataList, ref TwoDIndex ProbeZeroOffset, out ChipInfo[,] ChipInfoArray,out string WorkMes)
        {
            WorkMes = "";
            int m_wafer_min_x;
            int m_wafer_min_y;
            int m_wafer_max_x;
            int m_wafer_max_y;
            TwoDIndex originIndex = new TwoDIndex();
            try
            {
                m_wafer_max_x = ProbewaferChipdataList.Select(item => item.m_waferrow).Max();
                m_wafer_max_y = ProbewaferChipdataList.Select(item => item.m_wafercol).Max();
                m_wafer_min_x = ProbewaferChipdataList.Select(item => item.m_waferrow).Min();
                m_wafer_min_y = ProbewaferChipdataList.Select(item => item.m_wafercol).Min();

                originIndex.row = -m_wafer_min_x;
                originIndex.col = -m_wafer_min_y;

                ProbeZeroOffset = new TwoDIndex(originIndex.row, originIndex.col);

                int RowCount = m_wafer_max_x - m_wafer_min_x + 1;
                int ColCount = m_wafer_max_y - m_wafer_min_y + 1;

                ChipInfoArray = new ChipInfo[RowCount, ColCount];

                int r, c;
                for (int i = 0; i < ProbewaferChipdataList.Count; i++)
                {
                    r = ProbewaferChipdataList[i].m_waferrow + (int)originIndex.row; //代表列
                    c = ProbewaferChipdataList[i].m_wafercol + (int)originIndex.col; //da

                    ChipInfoArray[r, c] = ProbewaferChipdataList[i];
                }
                return true;
            }
            catch (Exception ex)
            {
                WorkMes = " 列表数据转换成数组异常:\r\n" + ex.ToString();
                ChipInfoArray = null;
                return false;
            }


        }

        public static bool ArrayConvertChipList(ChipInfo[,] array, out List<ChipInfoBase> list_chipInfo,out string WorkMes)
        {
            list_chipInfo = new List<ChipInfoBase>();
            WorkMes = "";
            try
            {
                for (int i = 0; i < array.GetLength(0); i++)
                {
                    for (int j = 0; j < array.GetLength(1); j++)
                    {
                        if (array[i, j] != null)
                        {
                            ChipInfo info = new ChipInfo(array[i, j].m_waferrow, array[i, j].m_wafercol);
                            if (info != null)
                                list_chipInfo.Add(info);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WorkMes += "报表输出::数组转换列表数据异常:" + ex.ToString();
                return false;
            }
            return true;
        }
        public static bool ArrayConvertChipList(ChipInfo[,] array, out List<ChipInfo> list_chipInfo, out string WorkMes)
        {
            list_chipInfo = new List<ChipInfo>();
            WorkMes = "";
            try
            {
                for (int i = 0; i < array.GetLength(0); i++)
                {
                    for (int j = 0; j < array.GetLength(1); j++)
                    {
                        if (array[i, j] != null)
                        {
                            ChipInfo info = new ChipInfo(array[i, j].m_waferrow, array[i, j].m_wafercol);
                            if (info != null)
                                list_chipInfo.Add(info);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WorkMes += "报表输出::数组转换列表数据异常:" + ex.ToString();
                return false;
            }
            return true;
        }

        /// <summary>
        /// 将列表数据转换为数组
        /// </summary>
        /// <param name="ProbewaferChipdataList"></param>
        /// <param name="ChipInfoListList"></param>
        public static bool ListConvertChipInfoArray(List<ChipInfoBase> ProbewaferChipdataList, ref TwoDIndex ProbeZeroOffset, out ChipInfoBase[,] ChipInfoArray, out string WorkMes)
        {
            WorkMes = "";
            int m_wafer_min_x;
            int m_wafer_min_y;
            int m_wafer_max_x;
            int m_wafer_max_y;
            TwoDIndex originIndex = new TwoDIndex();
            try
            {
                m_wafer_max_x = ProbewaferChipdataList.Select(item => item.m_waferrow).Max();
                m_wafer_max_y = ProbewaferChipdataList.Select(item => item.m_wafercol).Max();
                m_wafer_min_x = ProbewaferChipdataList.Select(item => item.m_waferrow).Min();
                m_wafer_min_y = ProbewaferChipdataList.Select(item => item.m_wafercol).Min();

                originIndex.row = -m_wafer_min_x;
                originIndex.col = -m_wafer_min_y;

                ProbeZeroOffset = new TwoDIndex(originIndex.row, originIndex.col);

                int RowCount = m_wafer_max_x - m_wafer_min_x + 1;
                int ColCount = m_wafer_max_y - m_wafer_min_y + 1;

                ChipInfoArray = new ChipInfoBase[RowCount, ColCount];

                int r, c;
                for (int i = 0; i < ProbewaferChipdataList.Count; i++)
                {
                    r = ProbewaferChipdataList[i].m_waferrow + (int)originIndex.row; //代表列
                    c = ProbewaferChipdataList[i].m_wafercol + (int)originIndex.col; //da

                    ChipInfoArray[r, c] = ProbewaferChipdataList[i];

                }
                return true;
            }
            catch (Exception ex)
            {
                WorkMes = " 列表数据转换成数组异常:\r\n" + ex.ToString();
                ChipInfoArray = null;
                return false;
            }


        }

        public static bool ArrayConvertChipList(ChipInfoBase[,] array, out List<ChipInfoBase> list_chipInfo, out string WorkMes)
        {
            list_chipInfo = new List<ChipInfoBase>();
            WorkMes = "";
            try
            {
                for (int i = 0; i < array.GetLength(0); i++)
                {
                    for (int j = 0; j < array.GetLength(1); j++)
                    {
                        if (array[i, j] != null)
                        {
                            ChipInfoBase info = new ChipInfoBase(array[i, j].m_waferrow, array[i, j].m_wafercol, array[i, j].m_Bin);
                            if (info != null)
                                list_chipInfo.Add(info);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                WorkMes += "报表输出::数组转换列表数据异常:" + ex.ToString();
                return false;
            }
            return true;
        }
        public static bool ListChipConvertBaseChipList(List<ChipInfo> chipInfos, out List<ChipInfoBase> list_baseChipInfo, out string WorkMes)
        {
            list_baseChipInfo = new List<ChipInfoBase>();
            WorkMes = "";
            try
            {
                foreach (ChipInfo chipInfo in chipInfos)
                {
                    ChipInfoBase chipInfoBase = new ChipInfoBase(chipInfo.m_waferrow, chipInfo.m_wafercol, chipInfo.m_Bin);
                    list_baseChipInfo.Add(chipInfoBase);
                }
            }
            catch (Exception ex)
            {
                WorkMes += "报表输出::列表转换base列表数据异常:" + ex.ToString();
                return false;
            }
            return true;
        }

        /// <summary>
        /// 放大Map列表
        /// </summary>
        /// <param name="maps"></param>
        /// <param name="circleNum"></param>
        public static void EnlargeMap(List<ChipInfo> maps, int circleNum)
        {
            int m_wafer_max_row = maps.Select(item => item.m_waferrow).Max();
            int m_wafer_max_col = maps.Select(item => item.m_wafercol).Max();
            int m_wafer_min_row = maps.Select(item => item.m_waferrow).Min();
            int m_wafer_min_col = maps.Select(item => item.m_wafercol).Min();

            for (int i = m_wafer_min_row; i <= m_wafer_max_row; i++)
            {
                List<ChipInfo> currentRows = maps.FindAll(s => s.m_waferrow == i);
                int minCol = currentRows.Min(s => s.m_wafercol);
                int maxCol = currentRows.Max(s => s.m_wafercol);

                for (int j = 1; j <= circleNum; j++)
                {
                    maps.Add(new ChipInfo(i, maxCol + j));
                    maps.Add(new ChipInfo(i, minCol - j));

                    if (i == m_wafer_min_row)
                    {
                        for (int m = minCol; m < maxCol; m++)
                        {
                            maps.Add(new ChipInfo(i - 1, m));
                        }
                    }
                    if (i == m_wafer_max_row)
                    {
                        for (int m = minCol; m < maxCol; m++)
                        {
                            maps.Add(new ChipInfo(i + 1, m));
                        }
                    }
                }
            }

        }

        /// <summary>
        /// 缩小Map外圈结果列表
        /// </summary>
        /// <param name="maps"></param>
        /// <param name="circleNum"></param>
        public static void ErosionMap(List<ChipInfo> maps, int circleNum,System.Drawing.Color color)
        {
            int m_wafer_max_row = maps.Select(item => item.m_waferrow).Max();
            int m_wafer_max_col = maps.Select(item => item.m_wafercol).Max();
            int m_wafer_min_row = maps.Select(item => item.m_waferrow).Min();
            int m_wafer_min_col = maps.Select(item => item.m_wafercol).Min();


            ChipsFindHelper scrHelper = new ChipsFindHelper(maps.Cast<ChipInfoBase>().ToList());
          
            for (int count = 1; count <= circleNum; count++)
            {
                for (int i = m_wafer_min_row; i <= m_wafer_max_row; i++)
                {
                    List<ChipInfo> currentRows = maps.FindAll(s => s.m_waferrow == i);
                    if (currentRows.Count == 0)
                    {
                        continue;
                    }
                    int minCol = currentRows.Min(s => s.m_wafercol);
                    int maxCol = currentRows.Max(s => s.m_wafercol);
                    List<ChipInfo> chip;
                    if (i < m_wafer_min_row + count || i > m_wafer_max_row - count)
                    {
                        chip = maps.FindAll(s => s.m_waferrow == i);
                        foreach (ChipInfo item in chip)
                        {
                            item.NGRegionColor = color.ToArgb();
                            item.WaferErrorLoca = "";
                            item.WaferErrorReason = "";
                        }
                    }

                    chip = maps.FindAll(s => (s.m_wafercol > maxCol - count) && (s.m_waferrow == i));
                    foreach (ChipInfo item in chip)
                    {
                        item.NGRegionColor = color.ToArgb();
                        item.WaferErrorLoca = "";
                        item.WaferErrorReason = "";
                    }
                    chip = maps.FindAll(s => (s.m_wafercol < minCol + count) && (s.m_waferrow == i));
                    foreach (ChipInfo item in chip)
                    {
                        item.NGRegionColor = color.ToArgb();
                        item.WaferErrorLoca = "";
                        item.WaferErrorReason = "";
                    }
                }

            }

            for (int count = 1; count <= circleNum; count++)
            {
                for (int i = m_wafer_min_col; i <= m_wafer_max_col; i++)
                {
                    List<ChipInfo> currentCols = maps.FindAll(s => s.m_wafercol == i);
                    if (currentCols.Count == 0)
                    {
                        continue;
                    }
                    int minRow = currentCols.Min(s => s.m_waferrow);
                    int maxRow = currentCols.Max(s => s.m_waferrow);
                    List<ChipInfo> chip;
                    if (i < m_wafer_min_col + count || i > m_wafer_max_col - count)
                    {
                        chip = maps.FindAll(s => s.m_wafercol == i);
                        foreach (ChipInfo item in chip)
                        {
                            item.NGRegionColor = color.ToArgb();
                            item.WaferErrorLoca = "";
                            item.WaferErrorReason = "";
                        }
                    }

                    chip = maps.FindAll(s => (s.m_waferrow > maxRow - count) && (s.m_wafercol == i));
                    foreach (ChipInfo item in chip)
                    {
                        item.NGRegionColor = color.ToArgb();
                        item.WaferErrorLoca = "";
                        item.WaferErrorReason = "";
                    }
                    chip = maps.FindAll(s => (s.m_waferrow < minRow + count) && (s.m_wafercol == i));
                    foreach (ChipInfo item in chip)
                    {
                        item.NGRegionColor = color.ToArgb();
                        item.WaferErrorLoca = "";
                        item.WaferErrorReason = "";
                    }
                }

            }

        }

        /// <summary>
        /// 缩小Map外圈结果列表
        /// </summary>
        /// <param name="maps"></param>
        /// <param name="circleNum"></param>
        public static void ErosionMap1(List<ChipInfo> maps, int circleNum, System.Drawing.Color color)
        {
            int m_wafer_min_x;
            int m_wafer_min_y;
            int m_wafer_max_x;
            int m_wafer_max_y;
            TwoDIndex originIndex = new TwoDIndex();
            try
            {
                m_wafer_max_x = maps.Select(item => item.m_waferrow).Max();
                m_wafer_max_y = maps.Select(item => item.m_wafercol).Max();
                m_wafer_min_x = maps.Select(item => item.m_waferrow).Min();
                m_wafer_min_y = maps.Select(item => item.m_wafercol).Min();

                originIndex.row = -m_wafer_min_x;
                originIndex.col = -m_wafer_min_y;

                int RowCount = m_wafer_max_x - m_wafer_min_x + 1;
                int ColCount = m_wafer_max_y - m_wafer_min_y + 1;

                ChipInfo[,] ChipInfoArray = new ChipInfo[RowCount, ColCount];

                int r, c;
                for (int i = 0; i < maps.Count; i++)
                {
                    r = maps[i].m_waferrow + (int)originIndex.row; //代表列
                    c = maps[i].m_wafercol + (int)originIndex.col; //da

                    ChipInfoArray[r, c] = maps[i];
                }
                int eroCount = 0;
                for (int i = 0; i < ChipInfoArray.GetLength(0)-1; i++)
                {
                    eroCount = 0;
                    for (int j = 0; j < ChipInfoArray.GetLength(1)-1; j++)
                    {
                        if (eroCount < circleNum)
                        {
                            if (ChipInfoArray[i, j] != null)
                            {
                                ChipInfoArray[i, j].NGRegionColor = color.ToArgb();
                                ChipInfoArray[i, j].WaferErrorLoca = "";
                                ChipInfoArray[i, j].WaferErrorLocaItem.Clear();
                                ChipInfoArray[i, j].WaferErrorLocaBin.Clear();
                                ChipInfoArray[i, j].WaferErrorReason = "";
                                ChipInfoArray[i, j].m_Bin = 1;
                                eroCount++;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                    eroCount = 0;
                    for (int j = ChipInfoArray.GetLength(1)-1; j > 0; j--)
                    {
                        if (eroCount < circleNum)
                        {
                            if (ChipInfoArray[i, j] != null)
                            {
                                ChipInfoArray[i, j].NGRegionColor = color.ToArgb();
                                ChipInfoArray[i, j].WaferErrorLoca = "";
                                ChipInfoArray[i, j].WaferErrorReason = "";
                                ChipInfoArray[i, j].m_Bin = 1;
                                ChipInfoArray[i, j].WaferErrorLocaItem.Clear();
                                ChipInfoArray[i, j].WaferErrorLocaBin.Clear();
                                eroCount++;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }


                }

                for (int i = 0; i < ChipInfoArray.GetLength(1)-1; i++)
                {
                    eroCount = 0;
                    for (int j = 0; j < ChipInfoArray.GetLength(0)-1; j++)
                    {
                        if (eroCount < circleNum)
                        {
                            if (ChipInfoArray[j, i] != null)
                            {
                                ChipInfoArray[j, i].NGRegionColor = color.ToArgb();
                                ChipInfoArray[j, i].WaferErrorLoca = "";
                                ChipInfoArray[j, i].WaferErrorReason = "";
                                ChipInfoArray[j, i].m_Bin = 1;
                                ChipInfoArray[i, j].WaferErrorLocaItem.Clear();
                                ChipInfoArray[i, j].WaferErrorLocaBin.Clear();
                                eroCount++;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                    eroCount = 0;
                    for (int j = ChipInfoArray.GetLength(0) - 1; j > 0; j--)
                    {
                        if (eroCount < circleNum)
                        {
                            if (ChipInfoArray[j, i] != null)
                            {
                                ChipInfoArray[j, i].NGRegionColor = color.ToArgb();
                                ChipInfoArray[j, i].WaferErrorLoca = "";
                                ChipInfoArray[j, i].WaferErrorReason = "";
                                ChipInfoArray[j, i].m_Bin = 1;
                                ChipInfoArray[i, j].WaferErrorLocaItem.Clear();
                                ChipInfoArray[i, j].WaferErrorLocaBin.Clear();
                                eroCount++;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }

                }
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// 缩小Map外圈结果列表,剔除
        /// </summary>
        /// <param name="maps"></param>
        /// <param name="circleNum"></param>
        public static List<ChipInfo> ErosionCryMap(List<ChipInfo> maps, int circleNum)
        {
            int m_wafer_min_x;
            int m_wafer_min_y;
            int m_wafer_max_x;
            int m_wafer_max_y;
            TwoDIndex originIndex = new TwoDIndex();
            List<ChipInfo> erosionMap = new List<ChipInfo>();
            try
            {
                m_wafer_max_x = maps.Select(item => item.m_waferrow).Max();
                m_wafer_max_y = maps.Select(item => item.m_wafercol).Max();
                m_wafer_min_x = maps.Select(item => item.m_waferrow).Min();
                m_wafer_min_y = maps.Select(item => item.m_wafercol).Min();

                originIndex.row = -m_wafer_min_x;
                originIndex.col = -m_wafer_min_y;

                int RowCount = m_wafer_max_x - m_wafer_min_x + 1;
                int ColCount = m_wafer_max_y - m_wafer_min_y + 1;

                ChipInfo[,] ChipInfoArray = new ChipInfo[RowCount, ColCount];
                ChipInfo[,] ChipInfoArrayTemp = new ChipInfo[RowCount, ColCount];
                int r, c;
                for (int i = 0; i < maps.Count; i++)
                {
                    r = maps[i].m_waferrow + (int)originIndex.row; //代表列
                    c = maps[i].m_wafercol + (int)originIndex.col; //da

                    ChipInfoArray[r, c] = maps[i];
                    ChipInfoArrayTemp[r, c] = maps[i];
                }
                int eroCount = 0;
                for (int i = 0; i < ChipInfoArray.GetLength(0) - 1; i++)
                {
                    eroCount = 0;
                    for (int j = 0; j < ChipInfoArray.GetLength(1) - 1; j++)
                    {
                        if (eroCount < circleNum)
                        {
                            if (ChipInfoArray[i, j] != null)
                            {
                                ChipInfoArray[i, j] = null;
                                eroCount++;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                    eroCount = 0;
                    for (int j = ChipInfoArray.GetLength(1) - 1; j > 0; j--)
                    {
                        if (eroCount < circleNum)
                        {
                            if (ChipInfoArray[i, j] != null)
                            {

                                ChipInfoArray[i, j] = null;
                                eroCount++;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }


                }

                for (int i = 0; i < ChipInfoArrayTemp.GetLength(1) - 1; i++)
                {
                    eroCount = 0;
                    for (int j = 0; j < ChipInfoArrayTemp.GetLength(0) - 1; j++)
                    {
                        if (eroCount < circleNum)
                        {
                            if (ChipInfoArrayTemp[j, i] != null)
                            {
                                ChipInfoArrayTemp[j, i] = null;
                                eroCount++;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                    eroCount = 0;
                    for (int j = ChipInfoArrayTemp.GetLength(0) - 1; j > 0; j--)
                    {
                        if (eroCount < circleNum)
                        {
                            if (ChipInfoArrayTemp[j, i] != null)
                            {
                                ChipInfoArrayTemp[j, i] = null;
                                eroCount++;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }

                }

                for (int i = 0; i < ChipInfoArray.GetLength(0) - 1; i++)
                {
                    for (int j = 0; j < ChipInfoArray.GetLength(1) - 1; j++)
                    {
                        if (ChipInfoArray[i, j] != null && ChipInfoArrayTemp[i, j] != null)
                        {
                            erosionMap.Add(ChipInfoArray[i, j]);
                        }
                    }
                }
                return erosionMap;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        /// <summary>
        /// 主动内缩晶粒结果，并且修改内缩位置晶粒bin值，外圈晶粒全为OK
        /// </summary>
        /// <param name="maps"></param>
        /// <param name="circleNum"></param>
        /// <param name="color"></param>
        /// <param name="eroCryBin"></param>
        /// <param name="eroMapCryType"></param>
        /// <param name="connectSize"></param>
        /// <param name="eroNum"></param>
        /// <param name="erosionChips"></param>
        public static void EroMap(List<ChipInfo> maps, int circleNum, System.Drawing.Color color, int eroCryBin, EroMapCryType eroMapCryType, int connectSize, out double eroNum, out List<ChipInfo> erosionChips)
        {
            eroNum = 0;
            erosionChips = new List<ChipInfo>();
            try
            {

                TwoDIndex twoDIndex = new TwoDIndex();
                ChipInfo[,] a_chips;
                string mes = "";
                ListConvertChipInfoArray(maps, ref twoDIndex, out a_chips, out mes);
                ChipInfo[,] a_erosionedchips;
                ListConvertChipInfoArray(maps, ref twoDIndex, out a_erosionedchips, out mes);
                HOperatorSet.SetSystem("clip_region", "false");
                double[] rows = new double[maps.Count];
                double[] cols = new double[maps.Count];
                int num = 0;
                for (int i = 0; i < a_chips.GetLength(0); i++)
                {
                    for (int j = 0; j < a_chips.GetLength(1); j++)
                    {
                        if (a_chips[i, j] != null)
                        {
                            rows[num] = i;
                            cols[num] = j;
                            num++;
                        }
                    }
                }

                HTuple h_row = new HTuple(rows);
                HTuple h_col = new HTuple(cols);
                HObject region;
                HObject tran;
                HOperatorSet.GenRegionPoints(out region, rows, cols);
                //HOperatorSet.WriteRegion(region, "D:\\2.hobj");
                HOperatorSet.FillUp(region, out tran);

                if (connectSize > 0)
                {
                    HObject tran1;
                    HOperatorSet.ClosingCircle(tran, out tran1, connectSize + 0.5);
                    tran.Dispose();
                    tran = tran1;
                }

                region.Dispose();
                HOperatorSet.ErosionCircle(tran, out region, circleNum + 0.5);

                h_row.Dispose(); h_col.Dispose();
                HOperatorSet.GetRegionPoints(region, out h_row, out h_col);
                for (int i = 0; i < h_row.Length; i++)
                {
                    if (a_erosionedchips[h_row[i], h_col[i]] != null)
                    {
                        erosionChips.Add(a_erosionedchips[h_row[i], h_col[i]]);
                    }
                }

                HObject diffRegion = null;
                switch (eroMapCryType)
                {
                    case EroMapCryType.整体晶粒:
                        {
                            HOperatorSet.Difference(tran, region, out diffRegion);
                            h_row.Dispose(); h_col.Dispose();
                            HOperatorSet.GetRegionPoints(diffRegion, out h_row, out h_col);
                            //HOperatorSet.WriteRegion(diffRegion, "D:\\1.hobj");
                            for (int i = 0; i < h_row.Length; i++)
                            {
                                if (a_chips[h_row[i], h_col[i]] != null)
                                {
                                    a_chips[h_row[i], h_col[i]].NGRegionColor = color.ToArgb();
                                    a_chips[h_row[i], h_col[i]].WaferErrorLoca = "";
                                    a_chips[h_row[i], h_col[i]].WaferErrorReason = "";
                                    a_chips[h_row[i], h_col[i]].m_Bin = eroCryBin;
                                    eroNum++;
                                }


                            }
                        }
                        break;
                    case EroMapCryType.最内圈:
                        {
                            HOperatorSet.Difference(tran, region, out diffRegion);
                            h_row.Dispose(); h_col.Dispose();
                            HOperatorSet.GetRegionPoints(diffRegion, out h_row, out h_col);
                            for (int i = 0; i < h_row.Length; i++)
                            {
                                if (a_chips[h_row[i], h_col[i]] != null)
                                {
                                    a_chips[h_row[i], h_col[i]].WaferErrorLoca = "";
                                    a_chips[h_row[i], h_col[i]].WaferErrorReason = "";
                                    a_chips[h_row[i], h_col[i]].m_Bin = 1;
                                    eroNum++;
                                }


                            }
                            diffRegion.Dispose();
                            HOperatorSet.Boundary(region, out diffRegion, "inner");
                            h_row.Dispose(); h_col.Dispose();
                            HOperatorSet.GetRegionPoints(diffRegion, out h_row, out h_col);
                            for (int i = 0; i < h_row.Length; i++)
                            {
                                if (a_chips[h_row[i], h_col[i]] != null)
                                {
                                    a_chips[h_row[i], h_col[i]].NGRegionColor = color.ToArgb();
                                    a_chips[h_row[i], h_col[i]].WaferErrorLoca = "";
                                    a_chips[h_row[i], h_col[i]].WaferErrorReason = "";
                                    a_chips[h_row[i], h_col[i]].m_Bin = eroCryBin;
                                    eroNum++;
                                }


                            }
                        }

                        break;
                    default:
                        break;
                }


                HOperatorSet.SetSystem("clip_region", "true");

                h_row.Dispose();
                h_col.Dispose();
                region.Dispose();
                tran.Dispose();
                diffRegion.Dispose();
            }
            catch (Exception ex)
            {
                Log.Error("合档内缩出现异常" + ex.Message);
            }

        }


        public static void ListConvertChipInfoArray(List<ChipInfo> chipInfos, out ChipInfo[,] array_chips)
        {
            array_chips = null;

            //把行列改为二维数组，然后使用遍历的方式进行处理
            int m_wafer_min_row;
            int m_wafer_min_col;
            int m_wafer_max_row;
            int m_wafer_max_col;
            if (chipInfos.Count < 1)
            {
                return;
            }

            m_wafer_max_row = chipInfos.Select(item => item.m_waferrow).Max();
            m_wafer_max_col = chipInfos.Select(item => item.m_wafercol).Max();
            m_wafer_min_row = chipInfos.Select(item => item.m_waferrow).Min();
            m_wafer_min_col = chipInfos.Select(item => item.m_wafercol).Min();

    

            int Width = m_wafer_max_col - m_wafer_min_col + 1;
            int Height = m_wafer_max_row - m_wafer_min_row + 1;
            array_chips = new ChipInfo[Height, Width];
            int r, c;
            for (int i = 0; i < chipInfos.Count; i++)
            {
                r = chipInfos[i].m_waferrow - m_wafer_min_row; //代表列
                c = chipInfos[i].m_wafercol - m_wafer_min_col; //da
                if (array_chips[r, c] == null)
                {
                    array_chips[r, c] = chipInfos[i];
                }
            }
            return;
        }

        //public static bool CheckChipInfoEmptyHole(List<ChipInfo> maps, List<ChipInfo> checkChips, int borderEroSize, int JudgeHoleNum, int hwOfsset, out List<ChipHolePointMes> chipHolePointMes, out string mes)
        //{
        //    mes = "";
        //    chipHolePointMes = new List<ChipHolePointMes>();
        //    HTuple rows = new HTuple();
        //    HTuple cols = new HTuple();
        //    bool ret = true;
        //    try
        //    {
        //        ChipInfo[,] array_chips;
        //        ChipInfo[,] array_checkChips;

        //        List<double> row = new List<double>();
        //        List<double> col = new List<double>();
        //        ListConvertChipInfoArray(maps, out array_chips);
        //        ListConvertChipInfoArray(checkChips, out array_checkChips);

        //        int baseRowDif = maps.Min(s => s.m_waferrow);
        //        int baseColDif = maps.Min(s => s.m_wafercol);


        //        int rowDif = 0;
        //        int colDif = 0;

        //        for (int i = 0; i < array_chips.GetLength(0); i++)
        //        {
        //            for (int j = 0; j < array_chips.GetLength(1); j++)
        //            {
        //                if (array_chips[i, j] != null)
        //                {
        //                    for (int a = 0; a < array_checkChips.GetLength(0); a++)
        //                    {
        //                        for (int b = 0; b < array_checkChips.GetLength(1); b++)
        //                        {
        //                            if (array_checkChips[a, b] != null)
        //                            {
        //                                if (array_chips[i, j].m_waferrow == array_checkChips[a, b].m_waferrow && array_chips[i, j].m_wafercol == array_checkChips[a, b].m_wafercol)
        //                                {
        //                                    rowDif = a - i;
        //                                    colDif = b - j;
        //                                    goto FindOut;
        //                                }
        //                            }
        //                        }
        //                    }

        //                }

        //            }
        //        }
        //    FindOut:

        //        for (int i = 0; i < array_chips.GetLength(0); i++)
        //        {
        //            for (int j = 0; j < array_chips.GetLength(1); j++)
        //            {
        //                if (array_chips[i, j] != null)
        //                {
        //                    row.Add(i);
        //                    col.Add(j);

        //                }
        //            }
        //        }


        //        HObject region;
        //        HObject inner;
        //        HObject tran;
        //        HObject dealRegion;
        //        HObject diffRegion;

        //        HTuple num = new HTuple();
        //        HTuple width = new HTuple();
        //        HTuple height = new HTuple();

        //        HOperatorSet.GenEmptyRegion(out dealRegion);
        //        HOperatorSet.GenEmptyRegion(out diffRegion);
        //        HOperatorSet.GenEmptyRegion(out region);
        //        HOperatorSet.GenEmptyRegion(out tran);
        //        HOperatorSet.GenEmptyRegion(out inner);
        //        HOperatorSet.SetSystem("clip_region", "false");

        //        rows.Dispose();
        //        rows = new HTuple(row.ToArray());
        //        cols.Dispose();
        //        cols = new HTuple(col.ToArray());
        //        region.Dispose();
        //        HOperatorSet.GenRegionPoints(out region, rows, cols);
        //        //HOperatorSet.WriteRegion(region, "D:\\1.hobj");
        //        tran.Dispose();
        //        HOperatorSet.FillUp(region, out tran);
        //        inner.Dispose();
        //        HOperatorSet.Difference(tran, region, out inner);
        //        //HOperatorSet.WriteRegion(inner, "D:\\4.hobj");
        //        dealRegion.Dispose();
        //        HOperatorSet.ErosionCircle(tran, out dealRegion, borderEroSize + 0.5);
        //        //HOperatorSet.WriteRegion(dealRegion, "D:\\2.hobj");


        //        diffRegion.Dispose();
        //        HOperatorSet.Intersection(inner, dealRegion, out diffRegion);
        //        //HOperatorSet.WriteRegion(diffRegion, "D:\\5.hobj");
        //        tran.Dispose();
        //        HOperatorSet.Connection(diffRegion, out tran);
        //        diffRegion.Dispose();
        //        HOperatorSet.SelectShape(tran, out diffRegion, "area", "and", JudgeHoleNum, 99999999999999);
        //        //HOperatorSet.WriteRegion(diffRegion, "D:\\3.hobj");
        //        num.Dispose();
        //        HOperatorSet.CountObj(diffRegion, out num);
        //        //HOperatorSet.WriteRegion(region, "D:\\1.hobj");
        //        for (int i = 0; i < num; i++)
        //        {
        //            region.Dispose();
        //            HOperatorSet.SelectObj(diffRegion, out region, i + 1);
        //            rows.Dispose(); cols.Dispose();
        //            HOperatorSet.GetRegionPoints(region, out rows, out cols);
        //            width.Dispose();
        //            HOperatorSet.RegionFeatures(region, "width", out width);
        //            height.Dispose();
        //            HOperatorSet.RegionFeatures(region, "height", out height);
        //            ChipHolePointMes chipHolePointMes1 = new ChipHolePointMes();
        //            chipHolePointMes1.Width = width;
        //            chipHolePointMes1.Height = height;
        //            chipHolePointMes1.HWOffset = hwOfsset;


        //            for (int b = 0; b < rows.Length; b++)
        //            {
        //                if (rows[b] < 0 || rows[b] >= array_chips.GetLength(0))
        //                {
        //                    continue;
        //                }
        //                if (cols[b] < 0 || cols[b] >= array_chips.GetLength(1))
        //                {
        //                    continue;
        //                }
        //                chipHolePointMes1.point.Add((rows[b] + baseRowDif, cols[b] + baseColDif));
        //                chipHolePointMes1.array_point.Add((rows[b], cols[b]));
        //            }
        //            chipHolePointMes.Add(chipHolePointMes1);
        //        }


        //        if (chipHolePointMes.Count > 0)
        //        {

        //            int rowAim = 0;
        //            int colAim = 0;


        //            for (int i = 0; i < chipHolePointMes.Count; i++)
        //            {
        //                HashSet<(int, int)> itemhole = new HashSet<(int, int)>();
        //                foreach ((int, int) item in chipHolePointMes[i].array_point)
        //                {
        //                    rowAim = item.Item1 + rowDif;
        //                    colAim = item.Item2 + colDif;
        //                    if (rowAim < 0 || rowAim >= array_checkChips.GetLength(0))
        //                    {
        //                        continue;
        //                    }
        //                    if (colAim < 0 || colAim >= array_checkChips.GetLength(1))
        //                    {
        //                        continue;
        //                    }

        //                    if (array_checkChips[rowAim, colAim] == null)
        //                    {
        //                        itemhole.Add((rowAim, colAim));
        //                        chipHolePointMes[i].judgeHolePoint.Add((item.Item1 + baseRowDif, item.Item2 + baseColDif));
        //                    }

        //                }

        //                chipHolePointMes[i].SetJudgeholeWidth(itemhole);
        //            }
        //            if (chipHolePointMes.FindAll(s => s.isHoleShapSame == true).Count() != 0)
        //            {
        //                ret = true;
        //            }
        //            else
        //            {
        //                mes += "存在偏移";
        //                ret = false;
        //            }

        //        }
        //        else
        //        {
        //            mes += "未获取到空洞位置,无法判断自检";
        //            ret = false;
        //        }

        //        HOperatorSet.SetSystem("clip_region", "true");

        //        region.Dispose();
        //        inner.Dispose();
        //        tran.Dispose();
        //        dealRegion.Dispose();
        //        diffRegion.Dispose();

        //        num.Dispose();
        //        width.Dispose();
        //        height.Dispose();
        //        rows.Dispose();
        //        cols.Dispose();
        //    }
        //    catch (Exception ex)
        //    {
        //        ret = false;
        //        mes += "晶粒外扩异常" + ex.Message;
        //    }



        //    return ret;
        //}
        public static bool CheckChipInfoEmptyHole(List<ChipInfo> maps, List<ChipInfo> subMaps, List<ChipInfo> checkChips, int borderEroSize, int JudgeHoleNum, int borderFilter, out List<ChipHolePointMes> chipHolePointMes, out string mes)
        {
            mes = "";
            chipHolePointMes = new List<ChipHolePointMes>();
            HTuple rows = new HTuple();
            HTuple cols = new HTuple();
            bool ret = true;
            try
            {
                ChipInfo[,] array_chips;
                ChipInfo[,] array_checkChips;
                ChipInfo[,] array_subChips;

                List<int> row = new List<int>();
                List<int> col = new List<int>();
                ListConvertChipInfoArray(maps, out array_chips);
                ListConvertChipInfoArray(checkChips, out array_checkChips);
                ListConvertChipInfoArray(subMaps, out array_subChips);

                int baseRowDif = maps.Min(s => s.m_waferrow);
                int baseColDif = maps.Min(s => s.m_wafercol);

                //同一个点位的行列偏差
                int rowDif = 0;
                int colDif = 0;

                for (int i = 0; i < array_chips.GetLength(0); i++)
                {
                    for (int j = 0; j < array_chips.GetLength(1); j++)
                    {
                        if (array_chips[i, j] != null)
                        {
                            for (int a = 0; a < array_checkChips.GetLength(0); a++)
                            {
                                for (int b = 0; b < array_checkChips.GetLength(1); b++)
                                {
                                    if (array_checkChips[a, b] != null)
                                    {
                                        if (array_chips[i, j].m_waferrow == array_checkChips[a, b].m_waferrow && array_chips[i, j].m_wafercol == array_checkChips[a, b].m_wafercol)
                                        {
                                            rowDif = a - i;
                                            colDif = b - j;
                                            goto FindOut;
                                        }
                                    }
                                }
                            }

                        }

                    }
                }
            FindOut:

                for (int i = 0; i < array_chips.GetLength(0); i++)
                {
                    for (int j = 0; j < array_chips.GetLength(1); j++)
                    {
                        if (array_chips[i, j] != null)
                        {
                            row.Add(i);
                            col.Add(j);

                        }
                    }
                }


                HObject region;
                HObject inner;
                HObject tran;
                HObject tran2;
                HObject dealRegion;
                HObject diffRegion;

                HTuple num = new HTuple();


                HOperatorSet.GenEmptyRegion(out dealRegion);
                HOperatorSet.GenEmptyRegion(out diffRegion);
                HOperatorSet.GenEmptyRegion(out region);
                HOperatorSet.GenEmptyRegion(out tran);
                HOperatorSet.GenEmptyRegion(out tran2);
                HOperatorSet.GenEmptyRegion(out inner);
                HOperatorSet.SetSystem("clip_region", "false");

                rows.Dispose();
                rows = new HTuple(row.ToArray());
                cols.Dispose();
                cols = new HTuple(col.ToArray());
                region.Dispose();
                HOperatorSet.GenRegionPoints(out region, rows, cols);
                //HOperatorSet.WriteRegion(region, "D:\\1.hobj");
                tran.Dispose();
                HOperatorSet.FillUp(region, out tran);
                inner.Dispose();
                HOperatorSet.Difference(tran, region, out inner);
                //HOperatorSet.WriteRegion(inner, "D:\\4.hobj");
                dealRegion.Dispose();
                HOperatorSet.ErosionCircle(tran, out dealRegion, borderEroSize + 0.5);
                //HOperatorSet.WriteRegion(dealRegion, "D:\\2.hobj");


                diffRegion.Dispose();
                HOperatorSet.Intersection(inner, dealRegion, out diffRegion);
                //HOperatorSet.WriteRegion(diffRegion, "D:\\5.hobj");
                tran.Dispose();
                HOperatorSet.Connection(diffRegion, out tran);
                diffRegion.Dispose();
                HOperatorSet.SelectShape(tran, out diffRegion, "area", "and", JudgeHoleNum, 99999999999999);

                if (borderFilter > 0)
                {
                    tran2.Dispose();
                    HOperatorSet.FillUp(diffRegion, out tran2);
                    //HOperatorSet.WriteRegion(tran2, "D:\\4.hobj");
                    tran.Dispose();
                    HOperatorSet.OpeningRectangle1(tran2, out tran, borderFilter, borderFilter);
                    //HOperatorSet.WriteRegion(tran, "D:\\5.hobj");
                    diffRegion.Dispose();
                    HOperatorSet.SelectShape(tran, out diffRegion, "area", "and", JudgeHoleNum, 99999999999999);
                }



                //HOperatorSet.WriteRegion(diffRegion, "D:\\3.hobj");
                num.Dispose();
                HOperatorSet.CountObj(diffRegion, out num);
                for (int i = 0; i < num; i++)
                {
                    ChipHolePointMes chipHolePointMes1 = new ChipHolePointMes();
                    chipHolePointMes1.baseRowDif = baseRowDif;
                    chipHolePointMes1.baseColDif = baseColDif;

                    region.Dispose();
                    HOperatorSet.SelectObj(diffRegion, out region, i + 1);

                    chipHolePointMes1.HoleArea.Dispose();
                    HOperatorSet.ShapeTrans(region, out chipHolePointMes1.HoleArea, "rectangle1");


                    rows.Dispose(); cols.Dispose();
                    HOperatorSet.GetRegionPoints(chipHolePointMes1.HoleArea, out rows, out cols);

                    for (int b = 0; b < rows.Length; b++)
                    {
                        if (rows[b] < 0 || rows[b] >= array_chips.GetLength(0))
                        {
                            continue;
                        }
                        if (cols[b] < 0 || cols[b] >= array_chips.GetLength(1))
                        {
                            continue;
                        }
                        chipHolePointMes1.array_point.Add((rows[b], cols[b]));
                    }

                    tran.Dispose();
                    HOperatorSet.DilationCircle(region, out tran, 2.5);
                    tran2.Dispose();
                    HOperatorSet.Difference(tran, region, out tran2);
                    rows.Dispose(); cols.Dispose();
                    HOperatorSet.GetRegionPoints(tran2, out rows, out cols);
                    //HOperatorSet.WriteRegion(tran2, "D:\\3.hobj");
                    for (int b = 0; b < rows.Length; b++)
                    {
                        chipHolePointMes1.judgeExitsPoint.Add((rows[b], cols[b]));
                    }

                    chipHolePointMes.Add(chipHolePointMes1);
                }

                //获取到空洞的位置
                if (chipHolePointMes.Count > 0)
                {
                    int rowAim = 0;
                    int colAim = 0;

                    int exiteNum = 0;
                    for (int i = 0; i < chipHolePointMes.Count; i++)
                    {
                        exiteNum = 0;
                        foreach ((int, int) item in chipHolePointMes[i].judgeExitsPoint)
                        {
                            rowAim = item.Item1 + rowDif;
                            colAim = item.Item2 + colDif;
                            if (rowAim < 0 || rowAim >= array_subChips.GetLength(0))
                            {
                                continue;
                            }
                            if (colAim < 0 || colAim >= array_subChips.GetLength(1))
                            {
                                continue;
                            }

                            if (array_subChips[rowAim, colAim] != null)
                            {
                                exiteNum++;
                            }

                        }
                        if (exiteNum > (chipHolePointMes[i].judgeExitsPoint.Count / 4.0))
                        {
                            chipHolePointMes[i].judgeHolePointRows.Dispose();
                            chipHolePointMes[i].judgeHolePointRows = new HTuple();
                            chipHolePointMes[i].judgeHolePointCols.Dispose();
                            chipHolePointMes[i].judgeHolePointCols = new HTuple();
                            chipHolePointMes[i].isNeedMark = true;
                            foreach ((int, int) item in chipHolePointMes[i].array_point)
                            {
                                rowAim = item.Item1 + rowDif;
                                colAim = item.Item2 + colDif;
                                if (rowAim < 0 || rowAim >= array_checkChips.GetLength(0))
                                {
                                    continue;
                                }
                                if (colAim < 0 || colAim >= array_checkChips.GetLength(1))
                                {
                                    continue;
                                }

                                if (array_checkChips[rowAim, colAim] == null)
                                {
                                    chipHolePointMes[i].judgeHolePointRows.Append(item.Item1);
                                    chipHolePointMes[i].judgeHolePointCols.Append(item.Item2);
                                }

                                chipHolePointMes[i].point.Add((item.Item1 + baseRowDif, item.Item2 + baseColDif));
                            }

                            chipHolePointMes[i].SetJudgeholeWidth();
                        }
                        else
                        {
                            mes += i + ":目标晶粒列表的空洞周围判断不存在晶粒\r\n";
                        }
                    }

                }


                HOperatorSet.SetSystem("clip_region", "true");

                region.Dispose();
                inner.Dispose();
                tran.Dispose();
                tran2.Dispose();
                dealRegion.Dispose();
                diffRegion.Dispose();

                num.Dispose();
                rows.Dispose();
                cols.Dispose();
            }
            catch (Exception ex)
            {
                ret = false;
                mes += "晶粒外扩异常" + ex.Message;
            }
            return ret;
        }

        public static bool GetMarkAreaAndCry(List<ChipInfo> maps, List<ChipInfo> subMaps, List<ChipInfo> checkChips, int borderEroSize, int JudgeHoleNum, out List<ChipHolePointMes> chipHolePointMes, out string mes)
        {
            mes = "";
            chipHolePointMes = new List<ChipHolePointMes>();
            HTuple rows = new HTuple();
            HTuple cols = new HTuple();
            bool ret = true;
            try
            {
                ChipInfo[,] array_chips;
                ChipInfo[,] array_checkChips;
                ChipInfo[,] array_subChips;

                List<int> row = new List<int>();
                List<int> col = new List<int>();
                ListConvertChipInfoArray(maps, out array_chips);
                ListConvertChipInfoArray(checkChips, out array_checkChips);
                ListConvertChipInfoArray(subMaps, out array_subChips);

                int baseRowDif = maps.Min(s => s.m_waferrow);
                int baseColDif = maps.Min(s => s.m_wafercol);


                int rowDif = 0;
                int colDif = 0;

                for (int i = 0; i < array_chips.GetLength(0); i++)
                {
                    for (int j = 0; j < array_chips.GetLength(1); j++)
                    {
                        if (array_chips[i, j] != null)
                        {
                            for (int a = 0; a < array_checkChips.GetLength(0); a++)
                            {
                                for (int b = 0; b < array_checkChips.GetLength(1); b++)
                                {
                                    if (array_checkChips[a, b] != null)
                                    {
                                        if (array_chips[i, j].m_waferrow == array_checkChips[a, b].m_waferrow && array_chips[i, j].m_wafercol == array_checkChips[a, b].m_wafercol)
                                        {
                                            rowDif = a - i;
                                            colDif = b - j;
                                            goto FindOut;
                                        }
                                    }
                                }
                            }

                        }

                    }
                }
            FindOut:

                for (int i = 0; i < array_chips.GetLength(0); i++)
                {
                    for (int j = 0; j < array_chips.GetLength(1); j++)
                    {
                        if (array_chips[i, j] != null)
                        {
                            row.Add(i);
                            col.Add(j);

                        }
                    }
                }


                HObject region;
                HObject inner;
                HObject tran;
                HObject tran2;
                HObject dealRegion;
                HObject diffRegion;

                HTuple num = new HTuple();
                HTuple width = new HTuple();
                HTuple height = new HTuple();

                HOperatorSet.GenEmptyRegion(out dealRegion);
                HOperatorSet.GenEmptyRegion(out diffRegion);
                HOperatorSet.GenEmptyRegion(out region);
                HOperatorSet.GenEmptyRegion(out tran);
                HOperatorSet.GenEmptyRegion(out tran2);
                HOperatorSet.GenEmptyRegion(out inner);
                HOperatorSet.SetSystem("clip_region", "false");

                rows.Dispose();
                rows = new HTuple(row.ToArray());
                cols.Dispose();
                cols = new HTuple(col.ToArray());
                region.Dispose();
                HOperatorSet.GenRegionPoints(out region, rows, cols);
                //HOperatorSet.WriteRegion(region, "D:\\1.hobj");
                tran.Dispose();
                HOperatorSet.FillUp(region, out tran);
                inner.Dispose();
                HOperatorSet.Difference(tran, region, out inner);
                //HOperatorSet.WriteRegion(inner, "D:\\4.hobj");
                dealRegion.Dispose();
                HOperatorSet.ErosionCircle(tran, out dealRegion, borderEroSize + 0.5);
                //HOperatorSet.WriteRegion(dealRegion, "D:\\2.hobj");


                diffRegion.Dispose();
                HOperatorSet.Intersection(inner, dealRegion, out diffRegion);
                //HOperatorSet.WriteRegion(diffRegion, "D:\\5.hobj");
                tran.Dispose();
                HOperatorSet.Connection(diffRegion, out tran);
                diffRegion.Dispose();
                HOperatorSet.SelectShape(tran, out diffRegion, "area", "and", JudgeHoleNum, 99999999999999);
                //HOperatorSet.WriteRegion(diffRegion, "D:\\3.hobj");
                num.Dispose();
                HOperatorSet.CountObj(diffRegion, out num);
                for (int i = 0; i < num; i++)
                {
                    region.Dispose();
                    HOperatorSet.SelectObj(diffRegion, out region, i + 1);
                    rows.Dispose(); cols.Dispose();
                    HOperatorSet.GetRegionPoints(region, out rows, out cols);

                    ChipHolePointMes chipHolePointMes1 = new ChipHolePointMes();

                    chipHolePointMes1.baseRowDif = baseRowDif;
                    chipHolePointMes1.baseColDif = baseColDif;
                    for (int b = 0; b < rows.Length; b++)
                    {
                        if (rows[b] < 0 || rows[b] >= array_chips.GetLength(0))
                        {
                            continue;
                        }
                        if (cols[b] < 0 || cols[b] >= array_chips.GetLength(1))
                        {
                            continue;
                        }
                        chipHolePointMes1.point.Add((rows[b] + baseRowDif, cols[b] + baseColDif));
                        chipHolePointMes1.array_point.Add((rows[b], cols[b]));
                    }

                    tran.Dispose();
                    HOperatorSet.DilationCircle(region, out tran, 2.5);
                    tran2.Dispose();
                    HOperatorSet.Difference(tran, region, out tran2);
                    rows.Dispose(); cols.Dispose();
                    HOperatorSet.GetRegionPoints(tran2, out rows, out cols);
                    //HOperatorSet.WriteRegion(tran2, "D:\\3.hobj");
                    for (int b = 0; b < rows.Length; b++)
                    {
                        chipHolePointMes1.judgeExitsPoint.Add((rows[b], cols[b]));
                    }

                    chipHolePointMes.Add(chipHolePointMes1);
                }

                //获取到空洞的位置
                if (chipHolePointMes.Count > 0)
                {

                    int rowAim = 0;
                    int colAim = 0;

                    int exiteNum = 0;
                    for (int i = 0; i < chipHolePointMes.Count; i++)
                    {
                        exiteNum = 0;
                        foreach ((int, int) item in chipHolePointMes[i].judgeExitsPoint)
                        {
                            rowAim = item.Item1 + rowDif;
                            colAim = item.Item2 + colDif;
                            if (rowAim < 0 || rowAim >= array_subChips.GetLength(0))
                            {
                                continue;
                            }
                            if (colAim < 0 || colAim >= array_subChips.GetLength(1))
                            {
                                continue;
                            }
                            if (array_subChips[rowAim, colAim] != null)
                            {
                                exiteNum++;
                            }

                        }
                        if (exiteNum > (chipHolePointMes[i].judgeExitsPoint.Count / 4.0))
                        {
                            foreach ((int, int) item in chipHolePointMes[i].array_point)
                            {
                                rowAim = item.Item1 + rowDif;
                                colAim = item.Item2 + colDif;
                                if (rowAim < 0 || rowAim >= array_checkChips.GetLength(0))
                                {
                                    continue;
                                }
                                if (colAim < 0 || colAim >= array_checkChips.GetLength(1))
                                {
                                    continue;
                                }

                                if (array_checkChips[rowAim, colAim] != null)
                                {
                                    chipHolePointMes[i].MoreCryPointRows.Append(item.Item1);
                                    chipHolePointMes[i].MoreCryPointCols.Append(item.Item2);
                                }

                            }
                        }

                    }
                }


                HOperatorSet.SetSystem("clip_region", "true");

                region.Dispose();
                inner.Dispose();
                tran.Dispose();
                tran2.Dispose();
                dealRegion.Dispose();
                diffRegion.Dispose();

                num.Dispose();
                width.Dispose();
                height.Dispose();
                rows.Dispose();
                cols.Dispose();
            }
            catch (Exception ex)
            {
                ret = false;
                mes += "晶粒外扩异常" + ex.Message;
            }



            return ret;
        }
        public static bool CalChipInfosOverlap(List<ChipInfo> maps, List<ChipInfo> maps2, int rowOffset, int colOffset, out double overlapValue, out string mes)
        {
            mes = "";
            overlapValue = 0;
            HObject mainRegion;
            HObject subRegion;
            HObject tran;
            HObject diffRegion;
            HObject intersectionRegion;
            HObject unionRegion;

            HTuple interArea = new HTuple();
            HTuple unionArea = new HTuple();
            HTuple t_mainRows = new HTuple();
            HTuple t_mainCols = new HTuple();
            HTuple t_subRows = new HTuple();
            HTuple t_subCols = new HTuple();

            List<int> mainRow = new List<int>();
            List<int> mainCol = new List<int>();
            List<int> subRow = new List<int>();
            List<int> subCol = new List<int>();

            HOperatorSet.GenEmptyRegion(out diffRegion);
            HOperatorSet.GenEmptyRegion(out mainRegion);
            HOperatorSet.GenEmptyRegion(out intersectionRegion);
            HOperatorSet.GenEmptyRegion(out subRegion);
            HOperatorSet.GenEmptyRegion(out unionRegion);
            HOperatorSet.GenEmptyRegion(out tran);
            HOperatorSet.GenEmptyRegion(out diffRegion);

            try
            {
                HOperatorSet.SetSystem("clip_region", "false");

                for (int i = 0; i < maps.Count; i++)
                {
                    mainRow.Add(maps[i].m_waferrow);
                    mainCol.Add(maps[i].m_wafercol);
                }
                t_mainRows.Dispose();
                t_mainRows = new HTuple(mainRow.ToArray());
                t_mainCols.Dispose();
                t_mainCols = new HTuple(mainCol.ToArray());

                for (int i = 0; i < maps2.Count; i++)
                {
                    subRow.Add(maps2[i].m_waferrow);
                    subCol.Add(maps2[i].m_wafercol);
                }
                t_subRows.Dispose();
                t_subRows = new HTuple(subRow.ToArray());
                t_subCols.Dispose();
                t_subCols = new HTuple(subCol.ToArray());



                mainRegion.Dispose();
                HOperatorSet.GenRegionPoints(out mainRegion, t_mainRows, t_mainCols);

                tran.Dispose();
                HOperatorSet.GenRegionPoints(out tran, t_subRows, t_subCols);

                HOperatorSet.MoveRegion(tran, out subRegion, -rowOffset, -colOffset);

                intersectionRegion.Dispose();
                HOperatorSet.Intersection(mainRegion, subRegion, out intersectionRegion);
                unionRegion.Dispose();
                HOperatorSet.Union2(mainRegion, subRegion, out unionRegion);

                //HOperatorSet.WriteRegion(mainRegion, "D:\\1.hobj");
                //HOperatorSet.WriteRegion(subRegion, "D:\\2.hobj");
                //HOperatorSet.WriteRegion(tran, "D:\\3.hobj");
                interArea.Dispose();
                HOperatorSet.RegionFeatures(intersectionRegion, "area", out interArea);
                unionArea.Dispose();
                HOperatorSet.RegionFeatures(unionRegion, "area", out unionArea);

                if (interArea.Length > 0 && unionArea.Length > 0)
                {
                    overlapValue = (interArea / unionArea);
                }
                else
                {
                    overlapValue = 0;
                }


                HOperatorSet.SetSystem("clip_region", "true");
                return true;
            }
            catch (Exception ex)
            {
                mes += "Maps重合度计算" + ex.Message;
                return false;
            }
            finally
            {
                mainRegion.Dispose();
                subRegion.Dispose();
                tran.Dispose();
                diffRegion.Dispose();
                intersectionRegion.Dispose();
                unionRegion.Dispose(); ;

                interArea.Dispose();
                unionArea.Dispose();
                t_mainRows.Dispose();
                t_mainCols.Dispose();
                t_subRows.Dispose();
                t_subCols.Dispose();

                mainRow.Clear();
                mainCol.Clear();
                subRow.Clear();
                subCol.Clear();
            }
        }

    }

    public class ChipHolePointMes
    {
        public HashSet<(int, int)> point = new HashSet<(int, int)>();

        /// <summary>
        /// 判断空洞区域周围是否有晶粒，防止破片
        /// </summary>
        public HashSet<(int, int)> judgeExitsPoint = new HashSet<(int, int)>();

        /// <summary>
        /// 原点左上角空洞坐标
        /// </summary>
        public HashSet<(int, int)> array_point = new HashSet<(int, int)>();

        public HTuple judgeHolePointRows = new HTuple();
        public HTuple judgeHolePointCols = new HTuple();

        public double baseRowDif = 0;
        public double baseColDif = 0;

        public bool isHoleShapSame = false;


        /// <summary>
        /// 判断是否是有效的空洞区，排除来源档破片情况
        /// </summary>
        public bool isNeedMark = false;

        /// <summary>
        /// 空洞区域
        /// </summary>
        [XmlIgnore]
        public HObject HoleArea = new HObject();


        /// <summary>
        /// 原始空洞区与合档后空洞区矩形区域差
        /// </summary>
        public HTuple AreaErrorPointRows = new HTuple();
        public HTuple AreaErrorPointCols = new HTuple();


        /// <summary>
        /// 空洞区域内晶粒点
        /// </summary>
        public HTuple MoreCryPointRows = new HTuple();
        public HTuple MoreCryPointCols = new HTuple();



        public void SetJudgeholeWidth()
        {
            HObject region;
            HOperatorSet.GenRegionPoints(out region, judgeHolePointRows, judgeHolePointCols);
            HObject tran1;
            HOperatorSet.ShapeTrans(region, out tran1, "rectangle1");

            HObject tran;
            HOperatorSet.Difference(HoleArea, tran1, out tran);


            HTuple area;
            HOperatorSet.RegionFeatures(tran, "area", out area);

            AreaErrorPointRows.Dispose();
            AreaErrorPointCols.Dispose();
            HOperatorSet.GetRegionPoints(tran, out AreaErrorPointRows, out AreaErrorPointCols);

            //HOperatorSet.WriteRegion(HoleArea, "D:\\1.hobj");
            //HOperatorSet.WriteRegion(tran1, "D:\\2.hobj");
            //HOperatorSet.WriteRegion(tran, "D:\\3.hobj");


            if (area > 0)
            {
                isHoleShapSame = false;

            }
            else
            {
                isHoleShapSame = true;
            }
            region.Dispose();
            tran1.Dispose();
            tran.Dispose();
            area.Dispose();
        }

        public void DisposeData()
        {
            judgeHolePointRows.Dispose();
            judgeHolePointCols.Dispose();
            HoleArea.Dispose();
            AreaErrorPointRows.Dispose();
            AreaErrorPointCols.Dispose();
            MoreCryPointRows.Dispose();
            MoreCryPointCols.Dispose();
            HoleArea.Dispose();
        }
    }

}
