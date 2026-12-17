using DataStructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataStructure
{
    public class MapFileOperator
    {
        static string m_OriMapFileName = "\\Ori-Map\\Ori-MapData.csv";
        static string m_MeasureMapFileName = "\\Ori-Map\\Measure-MapData.csv";
        public static bool ModifyChipData(List<ChipInfo> ChipInfoListArray, string bin, int color, out List<ChipInfo> ChipListArray)
        {
            ChipListArray = new List<ChipInfo>();
            try
            {
                foreach (ChipInfo item in ChipInfoListArray)
                {
                    ChipInfo chip = item;
                    chip.m_Bin = Convert.ToInt32(bin);
                    chip.NGRegionColor = color;
                    ChipListArray.Add(chip);
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 晶粒必须的内容,MAP行，Map列，MapBin，图像行坐标，图像列坐标，拍照行坐标，拍照列坐标
        /// </summary>
        /// <param name="strPath"></param>
        /// <param name="recipeName"></param>
        /// <param name="ChipInfoListArray"></param>
        /// <param name="logNet"></param>

        //保存原始Map数据-保存到配方根目录-路径默认为
        public static bool WriteChipInfoList(string strPath, string recipeName, List<ChipInfo> ChipInfoListArray)
        {
            try
            {
                string FilePath = strPath + "\\" + recipeName + "\\Products\\" + m_OriMapFileName;
                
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
                    mes = "WaferRow,WaferCol,Bin,RowIndex,ColIndex,RowImage,ColImage, AxisRowlocal, AxisCollocal, MRowPos, MColPos, NGRegionColor";
                    fileWriter.WriteLine(mes);
                    foreach (ChipInfo chipinfo in ChipInfoListArray)
                    {
                        str_build = new StringBuilder();
                        //str_build.Append (chipinfo.m_RowIndex + ",");
                        //str_build.Append (chipinfo.m_ColIndex + ",");
                        //str_build.Append (chipinfo.m_row_Image + ",");
                        //str_build.Append (chipinfo.m_col_Image + ",");
                        //str_build.Append (chipinfo.AngleValue.ToString ("F3") + ",");
                        //str_build.Append (chipinfo.m_AxisRowlocal.ToString () + ",");
                        //str_build.Append (chipinfo.m_AxisCollocal.ToString () + ",");
                        str_build.Append(chipinfo.m_waferrow.ToString() + ",");
                        str_build.Append(chipinfo.m_wafercol.ToString() + ",");
                        str_build.Append(chipinfo.m_Bin.ToString() + ",");
                        str_build.Append(chipinfo.m_RowIndex + ",");
                        str_build.Append(chipinfo.m_ColIndex + ",");
                        str_build.Append(chipinfo.m_row_Image + ",");
                        str_build.Append(chipinfo.m_col_Image + ",");

                        str_build.Append(chipinfo.m_AxisRowlocal + ",");
                        str_build.Append(chipinfo.m_AxisCollocal + ",");
                        str_build.Append(chipinfo.Mrow_Pos + ",");
                        str_build.Append(chipinfo.Mcol_Pos + ",");
                        str_build.Append(chipinfo.NGRegionColor + ",");
                        //str_build.Append (chipinfo.mCompareSource.ToString () + ",");
                        //str_build.Append (chipinfo.mUnSure.ToString () + ",");
                        //str_build.Append (chipinfo.WaferErrorLoca.ToString () + ",");
                        //str_build.Append (chipinfo.WaferErrorReason.ToString () + ",");
                        //str_build.Append (chipinfo.NGRegionColor.ToString () + ",");
                        //str_build.Append (chipinfo.ImagePath.ToString ());
                        //mes = chipinfo.m_RowIndex + "," + chipinfo.m_ColIndex + "," + chipinfo.m_row_Image.ToString() + "," + chipinfo.m_col_Image.ToString() + "," + chipinfo.AngleValue.ToString("F3") + "," + chipinfo.m_AxisRowlocal.ToString() + "," + chipinfo.m_AxisCollocal.ToString() + "," + chipinfo.m_waferrow.ToString() + "," + chipinfo.m_wafercol.ToString() + "," +
                        //     chipinfo.m_Bin.ToString() + "," + chipinfo.mCompareSource.ToString() + "," + chipinfo.mUnSure.ToString() + "," + chipinfo.WaferErrorLoca.ToString()
                        //     + "," + chipinfo.WaferErrorReason.ToString() + "," + chipinfo.NGRegionColor.ToString();
                        fileWriter.WriteLine(str_build.ToString());

                    }
                    fileWriter.Flush();
                }
                //fileWriter.Flush();
                //fileWriter.Close();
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
        public static bool ReadChipInfoList(string strPath, string recipeName, out List<ChipInfo> ChipInfoListArray)
        {
            ChipInfoListArray = new List<ChipInfo>();
            try
            {

                string FilePath = strPath + "\\" + recipeName + "\\Products\\" + m_OriMapFileName;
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

                            //mes = fileRead.ReadLine();
                            //string[] data = mes.Split(',');

                            int i = 0;
                            //chipInfo.AngleValue = double.Parse (data[4]);
                            //chipInfo.m_AxisRowlocal = double.Parse (data[0]);
                            //chipInfo.m_AxisCollocal = double.Parse (data[1]);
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
                            if (data.Length >= i)
                            {
                                chipInfo.NGRegionColor = int.Parse(data[i++]);
                            }
                                //chipInfo.m_AxisRowlocal = double.Parse (data[5]);
                                //chipInfo.m_AxisCollocal = double.Parse (data[6]);
                                //chipInfo.m_waferrow = int.Parse (data[7]);
                                //chipInfo.m_wafercol = int.Parse (data[8]);
                                //chipInfo.m_Bin = int.Parse (data[9]);
                                //chipInfo.mCompareSource = bool.Parse (data[10]);
                                //chipInfo.mUnSure = bool.Parse (data[11]);
                                //chipInfo.WaferErrorLoca = data[12];
                                //chipInfo.WaferErrorReason = data[13];
                                //chipInfo.NGRegionColor = int.Parse (data[14]);
                                //chipInfo.ImagePath = data[15];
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
                string FilePath = strPath + "\\" + recipeName + "\\Products\\" + m_MeasureMapFileName;
                DirectoryInfo info = Directory.GetParent(FilePath); //当前文件路径文件夹是否存在，不存在就创建

                if (!info.Exists)
                {
                    info.Create();
                }
                if(File.Exists(FilePath))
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
                    mes = "WaferRow,WaferCol,Bin,RowIndex,ColIndex,RowImage,ColImage, AxisRowlocal, AxisCollocal, MRowPos, MColPos, NGRegionColor";
                    fileWriter.WriteLine(mes);
                    foreach (ChipInfo chipinfo in ChipInfoListArray)
                    {
                        str_build = new StringBuilder();
                        //str_build.Append (chipinfo.m_RowIndex + ",");
                        //str_build.Append (chipinfo.m_ColIndex + ",");
                        //str_build.Append (chipinfo.m_row_Image + ",");
                        //str_build.Append (chipinfo.m_col_Image + ",");
                        //str_build.Append (chipinfo.AngleValue.ToString ("F3") + ",");
                        //str_build.Append (chipinfo.m_AxisRowlocal.ToString () + ",");
                        //str_build.Append (chipinfo.m_AxisCollocal.ToString () + ",");
                        str_build.Append(chipinfo.m_waferrow.ToString() + ",");
                        str_build.Append(chipinfo.m_wafercol.ToString() + ",");
                        str_build.Append(chipinfo.m_Bin.ToString() + ",");
                        str_build.Append(chipinfo.m_RowIndex + ",");
                        str_build.Append(chipinfo.m_ColIndex + ",");
                        str_build.Append(chipinfo.m_row_Image + ",");
                        str_build.Append(chipinfo.m_col_Image + ",");

                        str_build.Append(chipinfo.m_AxisRowlocal + ",");
                        str_build.Append(chipinfo.m_AxisCollocal + ",");
                        str_build.Append(chipinfo.Mrow_Pos + ",");
                        str_build.Append(chipinfo.Mcol_Pos + ",");
                        str_build.Append (chipinfo.NGRegionColor + ",");
                        //str_build.Append (chipinfo.mCompareSource.ToString () + ",");
                        //str_build.Append (chipinfo.mUnSure.ToString () + ",");
                        //str_build.Append (chipinfo.WaferErrorLoca.ToString () + ",");
                        //str_build.Append (chipinfo.WaferErrorReason.ToString () + ",");
                        //str_build.Append (chipinfo.NGRegionColor.ToString () + ",");
                        //str_build.Append (chipinfo.ImagePath.ToString ());
                        //mes = chipinfo.m_RowIndex + "," + chipinfo.m_ColIndex + "," + chipinfo.m_row_Image.ToString() + "," + chipinfo.m_col_Image.ToString() + "," + chipinfo.AngleValue.ToString("F3") + "," + chipinfo.m_AxisRowlocal.ToString() + "," + chipinfo.m_AxisCollocal.ToString() + "," + chipinfo.m_waferrow.ToString() + "," + chipinfo.m_wafercol.ToString() + "," +
                        //     chipinfo.m_Bin.ToString() + "," + chipinfo.mCompareSource.ToString() + "," + chipinfo.mUnSure.ToString() + "," + chipinfo.WaferErrorLoca.ToString()
                        //     + "," + chipinfo.WaferErrorReason.ToString() + "," + chipinfo.NGRegionColor.ToString();
                        fileWriter.WriteLine(str_build.ToString());

                    }
                    fileWriter.Flush();
                }
                //fileWriter.Flush();
                //fileWriter.Close();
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
        public static bool ReadMeasureChipInfoList(string strPath, string recipeName, out List<ChipInfo> ChipInfoListArray)
        {
            ChipInfoListArray = new List<ChipInfo>();
            try
            {
                string FilePath = strPath + "\\" + recipeName + "\\Products\\" + m_MeasureMapFileName;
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
    }
}
