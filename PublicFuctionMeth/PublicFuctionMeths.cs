using DataStructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using HalconDotNet;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace PublicFuctionMeth
{
    /// <summary>
    /// 全局静态类，，存放一些通用的功能方法
    /// </summary>
    public static class PublicFuctionMeths
    {
        [DllImport("kernel32.dll")]
        public static extern void CopyMemory(long Destination, long add, int Length);
  
        /// <summary>
        /// 深拷贝数据，二维数组不适用
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="aimData"></param>
        /// <param name="oriData"></param>
        public static void DeepCopyData<T>(ref T aimData, T oriData)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    XmlSerializer xs = new XmlSerializer(typeof(T));
                    xs.Serialize(ms, oriData);
                    ms.Seek(0, SeekOrigin.Begin);
                    aimData = (T)xs.Deserialize(ms);
                    ms.Close();
                }
            }
            catch (FileNotFoundException ex) {}
        }


        /// <summary>
        /// 将晶粒列表转为带坐标的二维数组，并计算数目
        /// </summary>
        /// <param name="m_wafer_chipdata"></param>
        /// <param name="WaferChipinfoArray"></param>
        /// <param name="AOINum"></param>
        /// <param name="AOINGNum"></param>
        /// <param name="AOIOKNum"></param>
        public static void ChipInfoListToArray(List<ChipInfo> m_wafer_chipdata, out ChipInfo[,] WaferChipinfoArray)
        {
          
            int m_wafer_min_row;
            int m_wafer_min_col;
            int m_wafer_max_row;
            int m_wafer_max_col;
            WaferChipinfoArray = null;
            //Point origiWaferChipinfoArraynIndex = new Point();
            try
            {
                if (m_wafer_chipdata.Count < 1) return ;

                m_wafer_max_row = m_wafer_chipdata.Select(item => item.m_waferrow).Max();
                m_wafer_max_col = m_wafer_chipdata.Select(item => item.m_wafercol).Max();
                m_wafer_min_row = m_wafer_chipdata.Select(item => item.m_waferrow).Min();
                m_wafer_min_col = m_wafer_chipdata.Select(item => item.m_wafercol).Min();

                //originIndex.X = -m_wafer_min_x;
                //originIndex.Y = -m_wafer_min_y;

                int Width = m_wafer_max_col - m_wafer_min_col + 1;
                int Height = m_wafer_max_row - m_wafer_min_row + 1;

                WaferChipinfoArray = new ChipInfo[Height, Width];

                int r, c;

                for (int i = 0; i < m_wafer_chipdata.Count; i++)
                {
                    r = m_wafer_chipdata[i].m_waferrow - m_wafer_min_row; //代表列
                    c = m_wafer_chipdata[i].m_wafercol - m_wafer_min_col; //da

                    //总数++
                    if (WaferChipinfoArray[r, c] == null)
                    {
                        WaferChipinfoArray[r, c] = m_wafer_chipdata[i];
                        //不需要
                        //WaferChipinfoArray[r, c].m_waferrow = r;
                        //WaferChipinfoArray[r, c].m_wafercol = c;
                    }

                }
            }
            catch (Exception ex)
            {
                
            }
        }

        /// <summary>
        /// 将晶粒列表文件写入文件
        /// </summary>
        /// <param name="ChipInfoListArray">晶粒列表</param>
        /// <param name="FilePath">文件路径</param>
        public static void WriteChipInfoList(List<ChipInfo> ChipInfoListArray, string FilePath)
        {
            try
            {
                DirectoryInfo info = Directory.GetParent(FilePath); //当前文件路径文件夹是否存在，不存在就创建
                if (!info.Exists)
                {
                    info.Create();
                }
                if (ChipInfoListArray.Count == 0) return;
                StringBuilder str_build = new StringBuilder();
                using (StreamWriter fileWriter = new StreamWriter(FilePath, false, Encoding.Default))
                {
                    string mes = string.Empty;
                    //第一次生产map信息，需要重新创建文件
                    mes = "RowIndex,ColIndex,RowImage,ColImage,Angle,AxisRowlocal,AxisCollocal," +
                                "WaferRow,WaferCol,Bin,WaferErrorLoca,NGRegionColor,ImagePath,WaferErrorLocaItem,WaferErrorLocaBin,DieTypeMes";
                    fileWriter.WriteLine(mes);

                    foreach (ChipInfo chipinfo in ChipInfoListArray)
                    {
                        str_build = new StringBuilder();
                        str_build.Append(chipinfo.m_RowIndex + ",");
                        str_build.Append(chipinfo.m_ColIndex + ",");
                        str_build.Append(chipinfo.m_row_Image + ",");
                        str_build.Append(chipinfo.m_col_Image + ",");
                        str_build.Append(chipinfo.AngleValue.ToString("F3") + ",");
                        str_build.Append(chipinfo.m_AxisRowlocal.ToString() + ",");
                        str_build.Append(chipinfo.m_AxisCollocal.ToString() + ",");
                        str_build.Append(chipinfo.m_waferrow.ToString() + ",");
                        str_build.Append(chipinfo.m_wafercol.ToString() + ",");
                        str_build.Append(chipinfo.m_Bin.ToString() + ",");
                        str_build.Append(chipinfo.WaferErrorLoca.ToString() + ",");
                        str_build.Append(chipinfo.NGRegionColor.ToString() + ",");
                        str_build.Append(chipinfo.ImagePath.ToString() + ",");

                        for (int i = 0; i < chipinfo.WaferErrorLocaItem.Count; i++)
                        {
                            if (i != 0)
                            {
                                str_build.Append("|$|");
                            }
                            str_build.Append(chipinfo.WaferErrorLocaItem[i]);
                        }
                        str_build.Append(",");
                        for (int i = 0; i < chipinfo.WaferErrorLocaBin.Count; i++)
                        {
                            if (i != 0)
                            {
                                str_build.Append("|$|");
                            }
                            str_build.Append(chipinfo.WaferErrorLocaBin[i]);
                        }
                        str_build.Append(",");
                        foreach (var dietype in chipinfo.dieTypeChipCols)
                        {
                            str_build.Append(dietype.Name + "||" + dietype.Color + "||" + dietype.DieTypeRowCount + "||" + dietype.DieTypeColumnCount + "%");
                            foreach (ChipInfo chip in dietype.Dies)
                            {

                                str_build.Append(chip.m_waferrow.ToString() + "||" + chip.m_wafercol.ToString() + "||" + chip.m_Bin + "||" + chip.WaferErrorLoca + "||" + chip.NGRegionColor + "$");
                            }
                            str_build.Append("#");
                        }


                        fileWriter.WriteLine(str_build.ToString());

                    }
                    fileWriter.Flush();
                    fileWriter.Close();
                }
            }
            catch (Exception ex)
            {

            }

        }

        /// <summary>
        /// 从文件读取晶粒数据列表
        /// </summary>
        /// <param name="FilePath"></param>
        /// <param name="ChipInfoListArray"></param>
        /// <returns></returns>
        public static bool ReadChipInfoList(string FilePath, out List<ChipInfo> ChipInfoListArray)
        {
            ChipInfoListArray = new List<ChipInfo>();

            try
            {
                if (File.Exists(FilePath))
                {
                    using (StreamReader fileWriter = new StreamReader(FilePath, Encoding.Default))
                    {
                        string mes = string.Empty;
                        //第一行是标题
                        mes = fileWriter.ReadLine();
                        StringBuilder str_build = new StringBuilder();
                        while (!fileWriter.EndOfStream)
                        {
                            ChipInfo chipInfo = new ChipInfo();
                            str_build.Append(fileWriter.ReadLine());
                            string[] data = str_build.ToString().Split(',');
                            str_build.Clear();
                            chipInfo.m_RowIndex = int.Parse(data[0]);
                            chipInfo.m_ColIndex = int.Parse(data[1]);
                            chipInfo.m_row_Image = int.Parse(data[2]);
                            chipInfo.m_col_Image = int.Parse(data[3]);
                            chipInfo.AngleValue = double.Parse(data[4]);
                            chipInfo.m_AxisRowlocal = double.Parse(data[5]);
                            chipInfo.m_AxisCollocal = double.Parse(data[6]);
                            chipInfo.m_waferrow = int.Parse(data[7]);
                            chipInfo.m_wafercol = int.Parse(data[8]);
                            chipInfo.m_Bin = int.Parse(data[9]);
                            chipInfo.WaferErrorLoca = data[10];
                            chipInfo.NGRegionColor = int.Parse(data[11]);
                            chipInfo.ImagePath = data[12];
                            string locaItems = data[13];
                            string[] st = new string[] { "|$|" };//分隔符
                            string[] chars = locaItems.Split(st, StringSplitOptions.RemoveEmptyEntries);
                            foreach (var item in chars)
                            {
                                chipInfo.WaferErrorLocaItem.Add(item);
                            }
                            locaItems = data[14];
                            st = new string[] { "|$|" };//分隔符
                            chars = locaItems.Split(st, StringSplitOptions.RemoveEmptyEntries);
                            foreach (var item in chars)
                            {
                                chipInfo.WaferErrorLocaBin.Add(item);
                            }
                            string chipMes = data[15];
                            if (chipMes!=string.Empty)
                            {
                                string[] dieTypeMes = chipMes.Split(new char[] { '#' }, StringSplitOptions.RemoveEmptyEntries);
                                foreach (var item in dieTypeMes)
                                {
                                    string dieTypeName = item.Split('%').First();
                                    string[] dietypeItemMes = dieTypeName.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
                                    DieTypeChipInfoCol dietypeCol = new DieTypeChipInfoCol(dietypeItemMes[0], Convert.ToInt32(dietypeItemMes[1]), Convert.ToInt32(dietypeItemMes[2]), Convert.ToInt32(dietypeItemMes[3]));

                                    string dieAllMes = item.Split('%').Last();
                                    string[] dieMes = dieAllMes.Split(new char[] { '$' }, StringSplitOptions.RemoveEmptyEntries);
                                    foreach (var item1 in dieMes)
                                    {
                                        string[] chipsMes = item1.Split(new string[] { "||" }, StringSplitOptions.None);
                                        ChipInfo itemChip = new ChipInfo();
                                        itemChip.m_waferrow = Convert.ToInt32(chipsMes[0]);
                                        itemChip.m_wafercol = Convert.ToInt32(chipsMes[1]);
                                        itemChip.m_Bin = Convert.ToInt32(chipsMes[2]);
                                        itemChip.WaferErrorLoca = chipsMes[3];
                                        itemChip.NGRegionColor = Convert.ToInt32(chipsMes[4]);
                                        dietypeCol.Dies.Add(itemChip);
                                    }
                                    chipInfo.dieTypeChipCols.Add(dietypeCol);
                                }
                            }
                            ChipInfoListArray.Add(chipInfo);
                        }

                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

        }


        /// <summary>
        /// 将晶粒列表文件写入文件
        /// </summary>
        /// <param name="ChipInfoListArray">晶粒列表</param>
        /// <param name="FilePath">文件路径</param>
        public static void WriteReviewChipInfoList(List<ChipInfo> ChipInfoListArray, string FilePath)
        {
            try
            {
                DirectoryInfo info = Directory.GetParent(FilePath); //当前文件路径文件夹是否存在，不存在就创建
                if (!info.Exists)
                {
                    info.Create();

                }
                if (ChipInfoListArray.Count == 0) return;

                StringBuilder str_build = new StringBuilder();
                using (StreamWriter fileWriter = new StreamWriter(FilePath, false, Encoding.Default))
                {
                    string mes = string.Empty;
                    //第一次生产map信息，需要重新创建文件
                    mes = "RowIndex,ColIndex,RowImage,ColImage,Angle,AxisRowlocal,AxisCollocal," +
                                "WaferRow,WaferCol,Bin,WaferErrorLoca,NGRegionColor,ImagePath,WaferErrorLocaItem,WaferErrorLocaBin,DieTypeMes,IsReview";
                    fileWriter.WriteLine(mes);

                    foreach (ChipInfo chipinfo in ChipInfoListArray)
                    {
                        str_build = new StringBuilder();
                        str_build.Append(chipinfo.m_RowIndex + ",");
                        str_build.Append(chipinfo.m_ColIndex + ",");
                        str_build.Append(chipinfo.m_row_Image + ",");
                        str_build.Append(chipinfo.m_col_Image + ",");
                        str_build.Append(chipinfo.AngleValue.ToString("F3") + ",");
                        str_build.Append(chipinfo.m_AxisRowlocal.ToString() + ",");
                        str_build.Append(chipinfo.m_AxisCollocal.ToString() + ",");
                        str_build.Append(chipinfo.m_waferrow.ToString() + ",");
                        str_build.Append(chipinfo.m_wafercol.ToString() + ",");
                        str_build.Append(chipinfo.m_Bin.ToString() + ",");
                        str_build.Append(chipinfo.WaferErrorLoca.ToString() + ",");
                        str_build.Append(chipinfo.NGRegionColor.ToString() + ",");
                        str_build.Append(chipinfo.ImagePath.ToString() + ",");

                        for (int i = 0; i < chipinfo.WaferErrorLocaItem.Count; i++)
                        {
                            if (i != 0)
                            {
                                str_build.Append("|$|");
                            }
                            str_build.Append(chipinfo.WaferErrorLocaItem[i]);
                        }
                        str_build.Append(",");
                        for (int i = 0; i < chipinfo.WaferErrorLocaBin.Count; i++)
                        {
                            if (i != 0)
                            {
                                str_build.Append("|$|");
                            }
                            str_build.Append(chipinfo.WaferErrorLocaBin[i]);
                        }
                        str_build.Append(",");
                        foreach (var dietype in chipinfo.dieTypeChipCols)
                        {
                            str_build.Append(dietype.Name + "||" + dietype.Color + "||" + dietype.DieTypeRowCount + "||" + dietype.DieTypeColumnCount + "%");
                            foreach (ChipInfo chip in dietype.Dies)
                            {

                                str_build.Append(chip.m_waferrow.ToString() + "||" + chip.m_wafercol.ToString() + "||" + chip.m_Bin + "||" + chip.WaferErrorLoca + "||" + chip.NGRegionColor + "$");
                            }
                            str_build.Append("#");
                        }
                        str_build.Append("," + chipinfo.IsReview);

                        fileWriter.WriteLine(str_build.ToString());

                    }
                    fileWriter.Flush();
                    fileWriter.Close();
                }

            }
            catch (Exception ex)
            {

            }

        }

        /// <summary>
        /// 从文件读取晶粒数据列表
        /// </summary>
        /// <param name="FilePath"></param>
        /// <param name="ChipInfoListArray"></param>
        /// <returns></returns>
        public static bool ReadReviewChipInfoList(string FilePath, out List<ChipInfo> ChipInfoListArray)
        {
            ChipInfoListArray = new List<ChipInfo>();

            try
            {
                if (File.Exists(FilePath))
                {
                    using (StreamReader fileWriter = new StreamReader(FilePath, Encoding.Default))
                    {
                        string mes = string.Empty;
                        //第一行是标题
                        mes = fileWriter.ReadLine();
                        StringBuilder str_build = new StringBuilder();
                        while (!fileWriter.EndOfStream)
                        {
                            ChipInfo chipInfo = new ChipInfo();
                            str_build.Append(fileWriter.ReadLine());
                            string[] data = str_build.ToString().Split(',');
                            str_build.Clear();
                            chipInfo.m_RowIndex = int.Parse(data[0]);
                            chipInfo.m_ColIndex = int.Parse(data[1]);
                            chipInfo.m_row_Image = int.Parse(data[2]);
                            chipInfo.m_col_Image = int.Parse(data[3]);
                            chipInfo.AngleValue = double.Parse(data[4]);
                            chipInfo.m_AxisRowlocal = double.Parse(data[5]);
                            chipInfo.m_AxisCollocal = double.Parse(data[6]);
                            chipInfo.m_waferrow = int.Parse(data[7]);
                            chipInfo.m_wafercol = int.Parse(data[8]);
                            chipInfo.m_Bin = int.Parse(data[9]);
                            chipInfo.WaferErrorLoca = data[10];
                            chipInfo.NGRegionColor = int.Parse(data[11]);
                            chipInfo.ImagePath = data[12];
                            string locaItems = data[13];
                            string[] st = new string[] { "|$|" };//分隔符
                            string[] chars = locaItems.Split(st, StringSplitOptions.RemoveEmptyEntries);
                            foreach (var item in chars)
                            {
                                chipInfo.WaferErrorLocaItem.Add(item);
                            }
                            locaItems = data[14];
                            st = new string[] { "|$|" };//分隔符
                            chars = locaItems.Split(st, StringSplitOptions.RemoveEmptyEntries);
                            foreach (var item in chars)
                            {
                                chipInfo.WaferErrorLocaBin.Add(item);
                            }

                            string chipMes = data[15];
                            if (chipMes != string.Empty)
                            {
                                string[] dieTypeMes = chipMes.Split(new char[] { '#' }, StringSplitOptions.RemoveEmptyEntries);
                                foreach (var item in dieTypeMes)
                                {
                                    string dieTypeName = item.Split('%').First();
                                    string[] dietypeItemMes = dieTypeName.Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
                                    DieTypeChipInfoCol dietypeCol = new DieTypeChipInfoCol(dietypeItemMes[0], Convert.ToInt32(dietypeItemMes[1]), Convert.ToInt32(dietypeItemMes[2]), Convert.ToInt32(dietypeItemMes[3]));

                                    string dieAllMes = item.Split('%').Last();
                                    string[] dieMes = dieAllMes.Split(new char[] { '$' }, StringSplitOptions.RemoveEmptyEntries);
                                    foreach (var item1 in dieMes)
                                    {
                                        string[] chipsMes = item1.Split(new string[] { "||" }, StringSplitOptions.None);
                                        ChipInfo itemChip = new ChipInfo();
                                        itemChip.m_waferrow = Convert.ToInt32(chipsMes[0]);
                                        itemChip.m_wafercol = Convert.ToInt32(chipsMes[1]);
                                        itemChip.m_Bin = Convert.ToInt32(chipsMes[2]);
                                        itemChip.WaferErrorLoca = chipsMes[3];
                                        itemChip.NGRegionColor = Convert.ToInt32(chipsMes[4]);
                                        dietypeCol.Dies.Add(itemChip);
                                    }
                                    chipInfo.dieTypeChipCols.Add(dietypeCol);
                                }
                            }

                            chipInfo.IsReview = bool.Parse(data[16]);

                            ChipInfoListArray.Add(chipInfo);
                        }

                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

        }


        public static void CreateNewDir(string aimDir)
        {
            string path = aimDir.Substring(0, aimDir.LastIndexOf("\\") - 1);
            if (!Directory.Exists(aimDir))
            {
                CreateNewDir(path);
                Directory.CreateDirectory(path);
            }

        }

        #region 将指定文件夹下面的所有内容copy到目标文件夹下面 果目标文件夹为只读属性就会报错。
        /****************************************
         * 函数名称：CopyDir
         * 功能说明：将指定文件夹下面的所有内容copy到目标文件夹下面 果目标文件夹为只读属性就会报错。
         * 参    数：srcPath:原始路径,aimPath:目标文件夹
         * 调用示列：
         *           string srcPath = Server.MapPath("test/");  
         *           string aimPath = Server.MapPath("test1/");
         *           Common.Utility.FileOperate.CopyDir(srcPath,aimPath);   
        *****************************************/
        /// <summary>
        /// 指定文件夹下面的所有内容copy到目标文件夹下面
        /// </summary>
        /// <param name="srcPath">原始路径</param>
        /// <param name="aimPath">目标文件夹</param>
        public static void CopyDir(string srcPath, string aimPath)
        {
            try
            {
                // 检查目标目录是否以目录分割字符结束如果不是则添加之
                if (aimPath[aimPath.Length - 1] != Path.DirectorySeparatorChar)
                    aimPath += Path.DirectorySeparatorChar;
                // 判断目标目录是否存在如果不存在则新建之
                if (!Directory.Exists(aimPath))
                    Directory.CreateDirectory(aimPath);
                // 得到源目录的文件列表，该里面是包含文件以及目录路径的一个数组
                //如果你指向copy目标文件下面的文件而不包含目录请使用下面的方法
                //string[] fileList = Directory.GetFiles(srcPath);
                string[] fileList = Directory.GetFileSystemEntries(srcPath);
                //遍历所有的文件和目录
                foreach (string file in fileList)
                {
                    //先当作目录处理如果存在这个目录就递归Copy该目录下面的文件

                    if (Directory.Exists(file))
                        CopyDir(file, aimPath + Path.GetFileName(file));
                    //否则直接Copy文件
                    else
                        File.Copy(file, aimPath + Path.GetFileName(file), true);
                }
            }
            catch (Exception ee)
            {
                throw new Exception(ee.ToString());
            }
        }
        #endregion
        /// <summary>
        /// HalconRGB/Gray转c#Bitmap
        /// </summary>
        /// <param name="image"></param>
        /// <param name="res"></param>
        public static void HobjectToBitMap(HObject image, out Bitmap res)
        {
            res = null;
            HTuple imgChannnel = new HTuple();

            imgChannnel.Dispose();
            HOperatorSet.CountChannels(image, out imgChannnel);
            if (imgChannnel >= 3)//RGB
            {
                try
                {
                    HTuple hred, hgreen, hblue, type, width, height;
                    HOperatorSet.GetImagePointer3(image, out hred, out hgreen, out hblue, out type, out width, out height);
                    res = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
                    Rectangle rect = new Rectangle(0, 0, width, height);
                    BitmapData bitmapData = res.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppRgb);
                    int imglength = width * height;
                    unsafe
                    {
                        byte* bptr = (byte*)bitmapData.Scan0;
                        byte* r = ((byte*)hred.L);
                        byte* g = ((byte*)hgreen.L);
                        byte* b = ((byte*)hblue.L);
                        for (int i = 0; i < imglength; i++)
                        {
                            bptr[i * 4] = (b)[i];
                            bptr[i * 4 + 1] = (g)[i];
                            bptr[i * 4 + 2] = (r)[i];
                            bptr[i * 4 + 3] = 255;
                        }
                    }

                    res.UnlockBits(bitmapData);
                    hred.Dispose();
                    hgreen.Dispose();
                    type.Dispose();
                    width.Dispose();
                    height.Dispose();
                }
                catch (Exception ex)
                {
                    res = null;
                    throw ex;
                }
            }
            else//gray
            {
                try
                {
                    HTuple pointer, type, width, height;

                    HOperatorSet.GetImagePointer1(image, out pointer, out type, out width, out height);
                    res = new Bitmap(width.I, height.I, PixelFormat.Format8bppIndexed);
                    ColorPalette pal = res.Palette;
                    for (int i = 0; i < 256; i++)
                    {
                        pal.Entries[i] = Color.FromArgb(255, i, i, i);
                    }
                    res.Palette = pal;
                    BitmapData bitmapData = res.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);
                    int pixelSize = Bitmap.GetPixelFormatSize(bitmapData.PixelFormat) / 8;
                    int stride = bitmapData.Stride;
                    long ptr = bitmapData.Scan0.ToInt64();
                    if (width % 4 == 0)
                        CopyMemory(ptr, pointer, width * height * pixelSize);
                    else
                    {
                        for (int i = 0; i < height; i++)
                        {
                            CopyMemory(ptr, pointer, width * pixelSize);
                            pointer += width;
                            ptr += bitmapData.Stride;
                        }
                    }
                    res.UnlockBits(bitmapData);
         

                }
                catch (Exception ex)
                {
                    res = null;
                    throw ex;
                }

            }
            imgChannnel.Dispose();
        }

        /// <summary>
        /// Halcongray转c#Bitmap
        /// </summary>
        /// <param name="img">图片</param>
        /// <returns></returns>
        public static Bitmap HobjectToBitMap(HObject img)
        {
            HTuple imgChannnel = new HTuple();

            imgChannnel.Dispose();
            HOperatorSet.CountChannels(img, out imgChannnel);
            if (imgChannnel >= 3)//RGB
            {
                HTuple width0 = new HTuple();
                HTuple height0 = new HTuple();
                HTuple Pointer = new HTuple();
                HTuple type = new HTuple();
                HTuple width = new HTuple();
                HTuple height = new HTuple();

                HObject InterImage = new HObject();

                width0.Dispose(); height0.Dispose();
                HOperatorSet.GetImageSize(img, out width0, out height0);
                InterImage.Dispose();
                HOperatorSet.InterleaveChannels(img, out InterImage, "bgr", 4 * width0, 0);
                Pointer.Dispose(); type.Dispose(); width.Dispose(); height.Dispose();
                HOperatorSet.GetImagePointer1(InterImage, out Pointer, out type, out width, out height);

                IntPtr ptr = Pointer;
                Bitmap map = new Bitmap(width / 4, height, width, PixelFormat.Format24bppRgb, ptr);
              
                width0.Dispose();
                height0.Dispose();
                type.Dispose();
                width.Dispose();
                height.Dispose();

                return map;

            }
            else
            {
                return null;
            }
        }

        public static HObject BitMapToHobject(Bitmap img)
        {
            try
            {
                Rectangle rec = new Rectangle(0, 0, img.Width, img.Height);
                BitmapData scrBmpData = img.LockBits(rec, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                HObject image;
                HOperatorSet.GenImageInterleaved(out image, scrBmpData.Scan0, "bgr", img.Width, img.Height, 0, "byte", 0, 0, 0, 0, -1, 0);
                img.UnlockBits(scrBmpData);
                return image;
            }
            catch (Exception)
            {
                return null;
            }
        }


        /// <summary>
        /// 打开文件夹
        /// </summary>
        /// <param name="folderPath"></param>
        public static void OpenFolder(string folderPath)
        {
            if (string.IsNullOrEmpty(folderPath)) return;

            System.Diagnostics.Process process = new System.Diagnostics.Process();
            System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo("Explorer.exe");
            psi.Arguments = folderPath;
            process.StartInfo = psi;

            try
            {
                process.Start();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                process?.Close();

            }

        }


        public static bool ReadXmlFileNode(string filePath,string aimNode,out string value,out string mes)
        {
            mes = "";
            value = "";
            if (File.Exists(filePath))
            {
                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                doc.Load(filePath); // 加载XML文件
                System.Xml.XmlNode node = doc.SelectSingleNode(aimNode); // 选择指定节点

                if (node != null)
                {
                    value = node.InnerText;// 输出节点的文本内容
                    return true;
                }
                else
                {
                    mes += "节点不存在:" + aimNode;
                    return false;
                }
            }
            else
            {
                mes += "文件不存在:" + filePath;
                return false;
            }
        }

    }
}
