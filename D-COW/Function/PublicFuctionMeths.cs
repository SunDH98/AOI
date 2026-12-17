using DataStructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace D_AOISystem
{
    /// <summary>
    /// 全局静态类，，存放一些通用的功能方法
    /// </summary>
    public static class PublicFuctionMeths
    {

        ///// <summary>
        ///// 获取指定文件夹里的文件路径以及文件夹路径
        ///// </summary>
        ///// <param name="AimDirPath">要搜索的文件夹路径</param>
        ///// <param name="productFiles">文件路径</param>
        ///// <param name="DirPath">文件夹路径</param>
        ///// <param name="mainPath">要搜索的文件夹路径(递归需要传入)</param>
        //public static void GetFile(string AimDirPath, ref List<string> productFiles, ref List<string> DirPath, string mainPath)
        //{
        //    //先判断当前路径下有无文件

        //    string[] filePaths = Directory.GetFiles(AimDirPath);
        //    if (filePaths.Length > 0)
        //    {
        //        //Thumbs.db
        //        for (int i = 0; i < filePaths.Length; i++)
        //        {
        //            string str = filePaths[i].Substring(mainPath.Length);
        //            if (str.Contains("Thumbs.db"))
        //            {
        //                continue;
        //            }
        //            productFiles.Add(str);
        //        }
        //    }

        //    string[] dirPath = Directory.GetDirectories(AimDirPath);
        //    if (dirPath.Length > 0)
        //    {
        //        for (int i = 0; i < dirPath.Length; i++)
        //        {
        //            DirPath.Add(dirPath[i].Substring(mainPath.Length));
        //            GetFile(dirPath[i], ref productFiles, ref DirPath, mainPath);
        //        }
        //    }


        //}


        ///// <summary>
        ///// 移动文件夹至目标位置
        ///// </summary>
        ///// <param name="list_Files">要移动文件夹里的文件路径</param>
        ///// <param name="list_DirPath">要移动文件夹里的文件夹路径</param>
        ///// <param name="aimPath">移动的终点路径(不包含最后文件夹名)</param>
        ///// <param name="newDirName">新文件夹名称</param>
        ///// <param name="oriDirPath">要移动的文件夹路径</param>
        ///// <param name="mes">信息</param>
        ///// <returns>成功返回true</returns>
        //public static bool CopyFileToSub(List<string> list_Files, List<string> list_DirPath, string aimPath, string newDirName, string oriDirPath, out string mes)
        //{
        //    FileStream fs;
        //    mes = "";
        //    //已经连接的子机路径
        //    string cilentPath = "";
        //    try
        //    {
        //        cilentPath = aimPath + "\\" + newDirName;
        //        if (!Directory.Exists(cilentPath))
        //        {
        //            Directory.CreateDirectory(cilentPath);
        //        }
        //        else
        //        {
        //            Directory.Delete(cilentPath, true);
        //            Directory.CreateDirectory(cilentPath);
        //        }
        //        foreach (string item in list_DirPath)
        //        {
        //            if (!Directory.Exists(cilentPath + item))
        //            {
        //                Directory.CreateDirectory(cilentPath + item);
        //            }
        //            else
        //            {
        //                Directory.Delete(cilentPath + item, true);
        //                Directory.CreateDirectory(cilentPath + item);
        //            }
        //        }

        //        //0-ID名称  1.文件夹路径，文件路径都是在索引2后面
        //        for (int i = 0; i < list_Files.Count; i++)
        //        {
        //            using (fs = File.Create(cilentPath + list_Files[i])) { }

        //            File.Copy(oriDirPath + list_Files[i], cilentPath + list_Files[i], true);
        //        }
        //        mes += "已传送文件至" + aimPath;
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        mes += "文件传输异常" + ex.ToString();
        //        return false;
        //    }

        //}


        //public static void AddWaferChip(ref ChipInfo[,] aimChipInfos, ChipInfo[,] oriChipInfos)
        //{
        //    try
        //    {
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            XmlSerializer xs = new XmlSerializer(typeof(ChipInfo[,]));
        //            xs.Serialize(ms, oriChipInfos);
        //            ms.Seek(0, SeekOrigin.Begin);
        //            aimChipInfos = (ChipInfo[,])xs.Deserialize(ms);
        //            ms.Close();
        //        }
        //    }
        //    catch (FileNotFoundException ex) { Log.Error("晶粒数组拷贝失败" + ex.ToString()); }
        //}
        //public static void AddWaferChip(ref List<ChipInfo> aimChipInfos, List<ChipInfo> oriChipInfos)
        //{
        //    try
        //    {
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            XmlSerializer xs = new XmlSerializer(typeof(List<ChipInfo>));
        //            xs.Serialize(ms, oriChipInfos);
        //            ms.Seek(0, SeekOrigin.Begin);
        //            aimChipInfos = (List<ChipInfo>)xs.Deserialize(ms);
        //            ms.Close();
        //        }
        //    }
        //    catch (FileNotFoundException ex) { Log.Error("数据拷贝失败" + ex.ToString()); }
        //}
        
        ///// <summary>
        ///// 深拷贝数据，二维数组不适用
        ///// </summary>
        ///// <typeparam name="T"></typeparam>
        ///// <param name="aimData"></param>
        ///// <param name="oriData"></param>
        //public static void DeepCopyData<T>(ref T aimData, T oriData)
        //{
        //    try
        //    {
        //        using (MemoryStream ms = new MemoryStream())
        //        {
        //            XmlSerializer xs = new XmlSerializer(typeof(T));
        //            xs.Serialize(ms, oriData);
        //            ms.Seek(0, SeekOrigin.Begin);
        //            aimData = (T)xs.Deserialize(ms);
        //            ms.Close();
        //        }
        //    }
        //    catch (FileNotFoundException ex) { Log.Error("数据拷贝失败" + ex.ToString()); }
        //}


        ///// <summary>
        ///// 将晶粒列表转为带坐标的二维数组，并计算数目
        ///// </summary>
        ///// <param name="m_wafer_chipdata"></param>
        ///// <param name="WaferChipinfoArray"></param>
        ///// <param name="AOINum"></param>
        ///// <param name="AOINGNum"></param>
        ///// <param name="AOIOKNum"></param>
        //public static void ChipInfoListToArray(List<ChipInfo> m_wafer_chipdata, ref ChipInfo[,] WaferChipinfoArray)
        //{
          
        //    int m_wafer_min_row;
        //    int m_wafer_min_col;
        //    int m_wafer_max_row;
        //    int m_wafer_max_col;
        //    //int BorderRemove = HW.Instance.combainFileParm.BorderRemove;
        //    //int BorderBin = HW.Instance.combainFileParm.BorderBin;
        //    //Point originIndex = new Point();
        //    try
        //    {
        //        if (m_wafer_chipdata.Count < 1) return;

        //        m_wafer_max_row = m_wafer_chipdata.Select(item => item.m_waferrow).Max();
        //        m_wafer_max_col = m_wafer_chipdata.Select(item => item.m_wafercol).Max();
        //        m_wafer_min_row = m_wafer_chipdata.Select(item => item.m_waferrow).Min();
        //        m_wafer_min_col = m_wafer_chipdata.Select(item => item.m_wafercol).Min();

        //        //originIndex.X = -m_wafer_min_x;
        //        //originIndex.Y = -m_wafer_min_y;

        //        int Width = m_wafer_max_col - m_wafer_min_col + 1;
        //        int Height = m_wafer_max_row - m_wafer_min_row + 1;

        //        WaferChipinfoArray = new ChipInfo[Height, Width];

        //        int r, c;

        //        for (int i = 0; i < m_wafer_chipdata.Count; i++)
        //        {
        //            r = m_wafer_chipdata[i].m_waferrow - m_wafer_min_row; //代表列
        //            c = m_wafer_chipdata[i].m_wafercol - m_wafer_min_col; //da

        //            //总数++
        //            if (WaferChipinfoArray[r, c] == null)
        //            {
        //                WaferChipinfoArray[r, c] = m_wafer_chipdata[i];
        //                WaferChipinfoArray[r, c].m_waferrow = r;
        //                WaferChipinfoArray[r, c].m_wafercol = c;
        //            }

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        System.Windows.Forms.MessageBox.Show(ex.Message);
        //    }
        //}

        ///// <summary>
        ///// 将晶粒列表文件写入文件
        ///// </summary>
        ///// <param name="ChipInfoListArray">晶粒列表</param>
        ///// <param name="FilePath">文件路径</param>
        //public static void WriteChipInfoList(List<ChipInfo> ChipInfoListArray, string FilePath)
        //{
        //    try
        //    {
        //        DirectoryInfo info = Directory.GetParent(FilePath); //当前文件路径文件夹是否存在，不存在就创建
        //        if (!info.Exists)
        //        {
        //            info.Create();

        //        }
        //        if (ChipInfoListArray.Count == 0) return;

        //        StringBuilder str_build = new StringBuilder();
        //        using (StreamWriter fileWriter = new StreamWriter(FilePath, false, Encoding.Default))
        //        {
        //            string mes = string.Empty;
        //            //第一次生产map信息，需要重新创建文件
        //            mes = "RowIndex,ColIndex,RowImage,ColImage,Angle,AxisRowlocal,AxisCollocal," +
        //                        "WaferRow,WaferCol,Bin,CompareSource,UnSort,WaferErrorLoca,WaferErrorReason,NGRegionColor,ImagePath";

        //            fileWriter.WriteLine(mes);
        //            foreach (ChipInfo chipinfo in ChipInfoListArray)
        //            {
        //                str_build = new StringBuilder();
        //                str_build.Append(chipinfo.m_RowIndex + ",");
        //                str_build.Append(chipinfo.m_ColIndex + ",");
        //                str_build.Append(chipinfo.m_row_Image + ",");
        //                str_build.Append(chipinfo.m_col_Image + ",");
        //                str_build.Append(chipinfo.AngleValue.ToString("F3") + ",");
        //                str_build.Append(chipinfo.m_AxisRowlocal.ToString() + ",");
        //                str_build.Append(chipinfo.m_AxisCollocal.ToString() + ",");
        //                str_build.Append(chipinfo.m_waferrow.ToString() + ",");
        //                str_build.Append(chipinfo.m_wafercol.ToString() + ",");
        //                str_build.Append(chipinfo.m_Bin.ToString() + ",");
        //                str_build.Append(chipinfo.mCompareSource.ToString() + ",");
        //                str_build.Append(chipinfo.mUnSure.ToString() + ",");
        //                str_build.Append(chipinfo.WaferErrorLoca.ToString() + ",");
        //                str_build.Append(chipinfo.WaferErrorReason.ToString() + ",");
        //                str_build.Append(chipinfo.NGRegionColor.ToString() + ",");
        //                str_build.Append(chipinfo.ImagePath.ToString());
        //                //mes = chipinfo.m_RowIndex + "," + chipinfo.m_ColIndex + "," + chipinfo.m_row_Image.ToString() + "," + chipinfo.m_col_Image.ToString() + "," + chipinfo.AngleValue.ToString("F3") + "," + chipinfo.m_AxisRowlocal.ToString() + "," + chipinfo.m_AxisCollocal.ToString() + "," + chipinfo.m_waferrow.ToString() + "," + chipinfo.m_wafercol.ToString() + "," +
        //                //     chipinfo.m_Bin.ToString() + "," + chipinfo.mCompareSource.ToString() + "," + chipinfo.mUnSure.ToString() + "," + chipinfo.WaferErrorLoca.ToString()
        //                //     + "," + chipinfo.WaferErrorReason.ToString() + "," + chipinfo.NGRegionColor.ToString();
        //                fileWriter.WriteLine(str_build.ToString());

        //            }
        //            fileWriter.Flush();
        //            fileWriter.Close();
        //        }

        //    }
        //    catch(Exception ex)
        //    {
        //        Log.Error("晶粒列表数据写入文件异常");
        //        Log.Exception(ex);
        //    }

        //}

        ///// <summary>
        ///// 从文件读取晶粒数据列表
        ///// </summary>
        ///// <param name="FilePath"></param>
        ///// <param name="ChipInfoListArray"></param>
        ///// <returns></returns>
        //public static bool ReadChipInfoList(string FilePath,out List<ChipInfo> ChipInfoListArray)
        //{
        //    ChipInfoListArray = new List<ChipInfo>();

        //    try
        //    {
        //        if (File.Exists(FilePath))
        //        {
        //            using (StreamReader fileWriter = new StreamReader(FilePath, Encoding.Default))
        //            {
        //                string mes = string.Empty;
        //                //第一行是标题
        //                mes = fileWriter.ReadLine();
        //                while (!fileWriter.EndOfStream)
        //                {
        //                    ChipInfo chipInfo = new ChipInfo();
        //                    mes = fileWriter.ReadLine();
        //                    string[] data = mes.Split(',');
        //                    chipInfo.m_RowIndex = int.Parse(data[0]);
        //                    chipInfo.m_ColIndex = int.Parse(data[1]);
        //                    chipInfo.m_row_Image = int.Parse(data[2]);
        //                    chipInfo.m_col_Image = int.Parse(data[3]);
        //                    chipInfo.AngleValue = double.Parse(data[4]);
        //                    chipInfo.m_AxisRowlocal = double.Parse(data[5]);
        //                    chipInfo.m_AxisCollocal = double.Parse(data[6]);
        //                    chipInfo.m_waferrow = int.Parse(data[7]);
        //                    chipInfo.m_wafercol = int.Parse(data[8]);
        //                    chipInfo.m_Bin = int.Parse(data[9]);
        //                    chipInfo.mCompareSource = bool.Parse(data[10]);
        //                    chipInfo.mUnSure = bool.Parse(data[11]);
        //                    chipInfo.WaferErrorLoca = data[12];
        //                    chipInfo.WaferErrorReason = data[13];
        //                    chipInfo.NGRegionColor = int.Parse(data[14]);
        //                    chipInfo.ImagePath = data[15];
        //                    ChipInfoListArray.Add(chipInfo);
        //                }

        //            }
        //            return true;
        //        }
        //        else
        //        {
        //            Log.Error("文件不存在:" + FilePath);
        //            return false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error("读取晶粒文件异常");
        //        Log.Exception(ex);
        //        return false;
        //    }
       
        //}

        //public static void CreateNewDir(string aimDir)
        //{
        //    string path = aimDir.Substring(0, aimDir.LastIndexOf("\\") - 1);
        //    if (!Directory.Exists(aimDir))
        //    {
        //        CreateNewDir(path);
        //        Directory.CreateDirectory(path);
        //    }

        //}
    }
}
