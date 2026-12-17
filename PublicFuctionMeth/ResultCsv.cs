using DataStructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PublicFuctionMeth
{

    public class ResultCsv
    {
        /// <summary>
        /// 读共享的csv文档
        /// </summary>
        /// <param name="FilePath"></param>
        /// <param name="mapFileSetting"></param>
        /// <returns></returns>
        public static List<ChipInfo> ReadCSV(string FilePath, string splitChar = ",")
        {
            int positionindex = 0;
            int SnapRowIndex = positionindex++;
            int SnapColIndex = positionindex++;
            int ImageRowIndex = positionindex++;
            int ImageColIndex = positionindex++;
            int AngleIndex = positionindex++;
            int AxisRowIndex = positionindex++;
            int AxisColIndex = positionindex++;
            int AxisRowWorldIndex = positionindex++;
            int AxisColWorldIndex = positionindex++;
            int WaferRowIndex = positionindex++;
            int WaferColIndex = positionindex++;
            int BinIndex = positionindex++;
            int WaferErrorLocal = positionindex++;
            int Color = positionindex++;
            int nImagePath = positionindex++;
            int FontColorIndex = positionindex++;
            int FontBinIndex = positionindex++;
            int FontErrorLocaIndex = positionindex++;
            int BackColorIndex = positionindex++;
            int BackBinIndex = positionindex++;
            int BackErrorLocaIndex = positionindex++;

            int WaferErrorLocaItems = positionindex++;
            int WaferErrorLocaBins = positionindex++;

            List<ChipInfo> ChipInfoList = new List<ChipInfo>();


            bool isExis = false;
            FileInfo fileinfo = new FileInfo(FilePath);
            DirectoryInfo dirinfo = new DirectoryInfo(Path.GetDirectoryName(FilePath));

            string waferID = dirinfo.Parent.Name;
            int CameraID = dirinfo.Name == "Front" ? 0 : 1;
            string FrontBack = CameraID == 0 ? "Front" : "Back";

            for (int i = 0; i < 200; i++)
            {
                if (File.Exists(FilePath))
                {
                    isExis = true;
                    //Console.WriteLine("读取{0}次成功",i);
                    break;
                }
                Thread.Sleep(10);

                fileinfo.Refresh();
                dirinfo.Refresh();
            }


            if (isExis)
            {
                try
                {
                    int num = -1;

                    using (StreamReader reader = new StreamReader(FilePath, Encoding.UTF8))
                    {
                        string text = "";
                        #region
                        while (!reader.EndOfStream)
                        {
                            text = reader.ReadLine();
                            num++;

                            string[] strArray = StaticMtd.Split(splitChar, text);
                            if (strArray.Length < 16)
                            {

                            }
                            ChipInfo chipinfo = new ChipInfo();
                            if ((num >= 1) && (text != ""))//parse chip data from starting row index.，从第一行开始有数据
                            {
                                string[] strArray2 = StaticMtd.Split(splitChar, text);
                                if ((strArray2.Length != 0) && (strArray2.Length >= 3)) //要读取X，Y，Bin的值，所以大于3
                                {
                                    chipinfo.m_RowIndex = Convert.ToInt32(strArray2[SnapRowIndex]);
                                    chipinfo.m_ColIndex = Convert.ToInt32(strArray2[SnapColIndex]);
                                    chipinfo.m_row_Image = Convert.ToInt32(strArray2[ImageRowIndex]);
                                    chipinfo.m_col_Image = Convert.ToInt32(strArray2[ImageColIndex]);
                                    chipinfo.AngleValue = Convert.ToDouble(strArray2[AngleIndex]);
                                    chipinfo.m_AxisRowlocal = Convert.ToDouble(strArray2[AxisRowIndex]);
                                    chipinfo.m_AxisCollocal = Convert.ToDouble(strArray2[AxisColIndex]);
                                    chipinfo.m_AxisRowWorld = Convert.ToDouble(strArray2[AxisRowWorldIndex]);
                                    chipinfo.m_AxisColWorld = Convert.ToDouble(strArray2[AxisColWorldIndex]);
                                    chipinfo.m_waferrow = Convert.ToInt32(strArray2[WaferRowIndex]);
                                    chipinfo.m_wafercol = Convert.ToInt32(strArray2[WaferColIndex]);
                                    chipinfo.m_Bin = Convert.ToInt32(strArray2[BinIndex]);
                                    chipinfo.WaferErrorLoca = strArray2[WaferErrorLocal];
                                    chipinfo.NGRegionColor = Convert.ToInt32(strArray2[Color]);
                                    chipinfo.ImagePath = strArray2[nImagePath];

                                    chipinfo.FontNGRegionColor = Convert.ToInt32(strArray2[FontColorIndex]);
                                    chipinfo.FontBin = Convert.ToInt32(strArray2[FontBinIndex]);
                                    chipinfo.FontWaferErrorLoca = strArray2[FontErrorLocaIndex];

                                    chipinfo.BackNGRegionColor = Convert.ToInt32(strArray2[BackColorIndex]);
                                    chipinfo.BackBin = Convert.ToInt32(strArray2[BackBinIndex]);
                                    chipinfo.BackWaferErrorLoca = strArray2[BackErrorLocaIndex];

                                    string locaItems = strArray2[WaferErrorLocaItems];
                                    string[] st = new string[] { "|$|" };//分隔符
                                    string[] chars = locaItems.Split(st, StringSplitOptions.RemoveEmptyEntries);
                                    foreach (var item in chars)
                                    {
                                        chipinfo.WaferErrorLocaItem.Add(item);
                                    }
                                    locaItems = strArray2[WaferErrorLocaBins];
                                    st = new string[] { "|$|" };//分隔符
                                    chars = locaItems.Split(st, StringSplitOptions.RemoveEmptyEntries);
                                    foreach (var item in chars)
                                    {
                                        chipinfo.WaferErrorLocaBin.Add(item);
                                    }

                                    ChipInfoList.Add(chipinfo);
                                }
                            }

                        }
                        #endregion

                    }
                }
                catch (Exception ex)
                {
                    Log.Error("ReadCSV异常");
                    return null;
                }
            }
            else
            {
                Log.Error("CSV文件不存在");
            }


            if (ChipInfoList.Count == 0)
            {
                Console.WriteLine("读取csv出错,结果为空");
            }

            return ChipInfoList;
        }



        public static void WriteCSV(List<ChipInfo> ChipInfoListArray, string FilePath, string fileName)
        {
            try
            {
                DirectoryInfo info = Directory.GetParent(FilePath); //当前文件路径文件夹是否存在，不存在就创建
                if (!info.Exists)
                {
                    info.Create();

                }
                if (ChipInfoListArray.Count == 0) return;
                string pathfile = FilePath;

                if (!Directory.Exists("C:\\WaferData\\"))
                {
                    Directory.CreateDirectory("C:\\WaferData\\");
                }
                string localFile = "C:\\WaferData\\" + fileName;



                StringBuilder waferErrorItem;
                StringBuilder waferErrorBin;
                using (StreamWriter fileWriter = new StreamWriter(localFile, false, Encoding.UTF8))
                {
                    int index = 0;
                    string mes = string.Empty;
                    foreach (ChipInfo chipinfo in ChipInfoListArray)
                    {
                        if (index == 0) //第一次生产map信息，需要重新创建文件
                        {
                            mes = "RowIndex,ColIndex,RowImage,ColImage,Angle,AxisRowlocal,AxisCollocal,AxisRowWorld,AxisColWorld," +
                                  "WaferRow,WaferCol,Bin,WaferErrorLoca,Color,ImageFile," +
                                  "FontColor,FontBin,FontWaferErrorLoca," +
                                  "BackColor,BackBin,BackWaferErrorLoca,WaferErrorLocaItem,WaferErrorLocaBin";

                            fileWriter.WriteLine(mes);
                        }
                        index++;
                        waferErrorItem = new StringBuilder();
                        for (int i = 0; i < chipinfo.WaferErrorLocaItem.Count; i++)
                        {
                            if (i != 0)
                            {
                                waferErrorItem.Append("|$|");
                            }
                            waferErrorItem.Append(chipinfo.WaferErrorLocaItem[i]);
                        }
                        waferErrorBin = new StringBuilder();
                        for (int i = 0; i < chipinfo.WaferErrorLocaBin.Count; i++)
                        {
                            if (i != 0)
                            {
                                waferErrorBin.Append("|$|");
                            }
                            waferErrorBin.Append(chipinfo.WaferErrorLocaBin[i]);
                        }
                        mes = chipinfo.m_RowIndex + "," + chipinfo.m_ColIndex + "," + chipinfo.m_row_Image.ToString() + "," + chipinfo.m_col_Image.ToString() + "," + chipinfo.AngleValue.ToString("F3") + ","
                            + chipinfo.m_AxisRowlocal.ToString() + "," + chipinfo.m_AxisCollocal.ToString() + "," + chipinfo.m_AxisRowWorld.ToString() + "," + chipinfo.m_AxisColWorld.ToString() + ","
                             + chipinfo.m_waferrow.ToString() + "," + chipinfo.m_wafercol.ToString() + "," +
                             chipinfo.m_Bin.ToString() + ',' + chipinfo.WaferErrorLoca.ToString() + "," + chipinfo.NGRegionColor.ToString() + "," + chipinfo.ImagePath + "," +
                             chipinfo.FontNGRegionColor.ToString() + "," + chipinfo.FontBin + "," + chipinfo.FontWaferErrorLoca + "," +
                             chipinfo.BackNGRegionColor.ToString() + "," + chipinfo.BackBin + "," + chipinfo.BackWaferErrorLoca + "," +
                             waferErrorItem.ToString() + "," + waferErrorBin.ToString();

                        fileWriter.WriteLine(mes);

                    }
                    fileWriter.Flush();
                    fileWriter.Close();
                    fileWriter.Dispose();
                }

                if (File.Exists(localFile))
                {
                    File.Copy(localFile, FilePath, true);
                    File.Delete(localFile);
                }
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
            }
        }
        public static void WriteCSV(List<ChipInfo> ChipInfoListArray, string FilePath)
        {
            try
            {
                DirectoryInfo info = Directory.GetParent(FilePath); //当前文件路径文件夹是否存在，不存在就创建
                if (!info.Exists)
                {
                    info.Create();

                }
                if (ChipInfoListArray.Count == 0) return;
                string pathfile = ".csv";
                pathfile = FilePath;

                StringBuilder waferErrorItem;
                StringBuilder waferErrorBin;
                using (StreamWriter fileWriter = new StreamWriter(pathfile, false, Encoding.UTF8))
                {
                    int index = 0;
                    string mes = string.Empty;
                    foreach (ChipInfo chipinfo in ChipInfoListArray)
                    {
                        if (index == 0) //第一次生产map信息，需要重新创建文件
                        {
                            mes = "RowIndex,ColIndex,RowImage,ColImage,Angle,AxisRowlocal,AxisCollocal,AxisRowWorld,AxisColWorld," +
                                  "WaferRow,WaferCol,Bin,WaferErrorLoca,Color,ImageFile," +
                                  "FontColor,FontBin,FontWaferErrorLoca," +
                                  "BackColor,BackBin,BackWaferErrorLoca,WaferErrorLocaItem,WaferErrorLocaBin";

                            fileWriter.WriteLine(mes);
                        }
                        index++;
                        waferErrorItem = new StringBuilder();
                        for (int i = 0; i < chipinfo.WaferErrorLocaItem.Count; i++)
                        {
                            if (i != 0)
                            {
                                waferErrorItem.Append("|$|");
                            }
                            waferErrorItem.Append(chipinfo.WaferErrorLocaItem[i]);
                        }
                        waferErrorBin = new StringBuilder();
                        for (int i = 0; i < chipinfo.WaferErrorLocaBin.Count; i++)
                        {
                            if (i != 0)
                            {
                                waferErrorBin.Append("|$|");
                            }
                            waferErrorBin.Append(chipinfo.WaferErrorLocaBin[i]);
                        }
                        mes = chipinfo.m_RowIndex + "," + chipinfo.m_ColIndex + "," + chipinfo.m_row_Image.ToString() + "," + chipinfo.m_col_Image.ToString() + "," + chipinfo.AngleValue.ToString("F3") + ","
                            + chipinfo.m_AxisRowlocal.ToString() + "," + chipinfo.m_AxisCollocal.ToString() + "," + chipinfo.m_AxisRowWorld.ToString() + "," + chipinfo.m_AxisColWorld.ToString() + ","
                             + chipinfo.m_waferrow.ToString() + "," + chipinfo.m_wafercol.ToString() + "," +
                             chipinfo.m_Bin.ToString() + ',' + chipinfo.WaferErrorLoca.ToString() + "," + chipinfo.NGRegionColor.ToString() + "," + chipinfo.ImagePath + "," +
                             chipinfo.FontNGRegionColor.ToString() + "," + chipinfo.FontBin + "," + chipinfo.FontWaferErrorLoca + "," +
                             chipinfo.BackNGRegionColor.ToString() + "," + chipinfo.BackBin + "," + chipinfo.BackWaferErrorLoca + "," +
                             waferErrorItem.ToString() + "," + waferErrorBin.ToString();

                        fileWriter.WriteLine(mes);

                    }
                    fileWriter.Flush();
                    fileWriter.Close();
                    fileWriter.Dispose();
                }
            }
            catch (Exception ex)
            {
                Log.Exception(ex);
            }
        }



        public class StaticMtd
        {
            public static string[] Split(char separator, string Text)
            {
                char[] chArray = new char[] { separator };
                return Text.Split(chArray, StringSplitOptions.None);
            }

            public static string[] Split(string separator, string Text)
            {
                string[] strArray = new string[] { separator };
                return Text.Split(strArray, StringSplitOptions.None);
            }

            public static string RemoveNonDigit(string strWord)
            {

                return strWord;// digitsOnly.Replace(strWord, "");
            }
        }

    }

}
