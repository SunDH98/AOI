using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace IntranetReader.FileType
{
    public class NCZCReader : ReadFile
    {
        public NCZCReadFileParam readFileParam = new NCZCReadFileParam();
        /// <summary>
        /// 文件夹信息
        /// </summary>
        [XmlIgnore]
        DirectoryInfo directInfo;

        /// <summary>
        /// 文件夹信息
        /// </summary>
        [XmlIgnore]
        FileInfo[] FileInfos;

        [XmlIgnore]
        bool isReadDirectInfoFinish = true;
        public override ReadFileParam GetFileParam()
        {
            return readFileParam;
        }

        public override bool ReadByScan(string ScanMes, string machineID, int waferLayNo, bool isInverse, ref string mes, out List<string> data, out string headText)
        {
            data = new List<string>();
            headText = "";
            Stopwatch watch = new Stopwatch();
            if (readFileParam.IsToReadByMes)
            {
                FileInfo file;
             
                #region 从mes调档
                watch.Restart();
                //不判断文件是否存在,直接去读
                while (true)
                {
                    if (watch.ElapsedMilliseconds > (readFileParam.WaitDataFileTime * 1000))
                    {
                        mes += "获取批号数据文件超时\r\n";
                        return false;
                    }
                    if (!isReadDirectInfoFinish)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }
                    file = FileInfos.FirstOrDefault(s => s.Name.Contains(ScanMes + readFileParam.FileSuffix));
                    if (file != null)
                    {
                        break;
                    }

                    GetDirInfo(ref mes);
                    file = FileInfos.FirstOrDefault(s => s.Name.Contains(ScanMes + readFileParam.FileSuffix));
                    if (file != null)
                    {
                        break;
                    }
                    Thread.Sleep(1000);
                }

                //while (true)
                //{
                //    if (watch.ElapsedMilliseconds > (readFileParam.WaitDataFileTime * 1000))
                //    {
                //        mes += "获取批号数据文件超时\r\n";
                //        return false;
                //    }
                //    if (File.Exists(readFileParam.ReadFileDir + "\\" + ScanMes + readFileParam.FileSuffix))
                //    {
                //        break;
                //    }
                //    Thread.Sleep(1000);
                //}
                //try
                //{
                //    if (!Directory.Exists(readFileParam.BackUpFileDir + "\\"))
                //    {
                //        Directory.CreateDirectory(readFileParam.BackUpFileDir + "\\");
                //    }
                //    if (File.Exists(readFileParam.BackUpFileDir + "\\" + ScanMes + readFileParam.FileSuffix))
                //    {
                //        File.Delete(readFileParam.BackUpFileDir + "\\" + ScanMes + readFileParam.FileSuffix);
                //    }
                //    File.Copy(readFileParam.ReadFileDir + "\\" + ScanMes + readFileParam.FileSuffix, readFileParam.BackUpFileDir + "\\" + ScanMes + readFileParam.FileSuffix);
                //}
                //catch (Exception ex)
                //{
                //    mes += "复制调档读取文件异常\r\n";
                //    mes += ex.Message + "\r\n";
                //    return false;
                //}


                try
                {
                    #region old
                    //using (StreamReader sr = new StreamReader(readFileParam.BackUpFileDir + "\\" + ScanMes + readFileParam.FileSuffix, Encoding.Default))
                    using (StreamReader sr = new StreamReader(file.FullName, Encoding.Default))
                    {
                        try
                        {
                            string text;
                            int rowIndex = 0;
                            while (!sr.EndOfStream)
                            {
                                text = sr.ReadLine();
                                string[] strArray = text.Split(readFileParam.Decollator);
                                //到了读取点测档的晶粒数据的地方
                                if ((rowIndex >= readFileParam.FirstDataIndex) && (text != ""))
                                {
                                    data.Add(text);
                                }
                                else if (rowIndex == readFileParam.HeadTextIndex)
                                {
                                    headText = text;
                                }
                                rowIndex++;
                            }
                        }
                        catch (Exception ex)
                        {
                            mes += "读取文件异常\r\n";
                            mes += ex.ToString() + "\r\n";
                            return false;
                        }
                    }
                    #endregion
                }
                catch (Exception ex)
                {
                    mes += "读取调档文件失败" + ex.Message;
                    return false;
                }
           
                if (isInverse)
                {
                    while (data.Count != waferLayNo)
                    {
                        data.Add("unknow");
                    }
                    data.Reverse();
                }
                try
                {
                    if (!Directory.Exists(readFileParam.BackUpFileDir + "\\"))
                    {
                        Directory.CreateDirectory(readFileParam.BackUpFileDir + "\\");
                    }
                    if (File.Exists(readFileParam.ReadFileDir + "\\" + ScanMes + readFileParam.FileSuffix))
                    {
                        if (File.Exists(readFileParam.BackUpFileDir + "\\" + ScanMes + readFileParam.FileSuffix))
                        {
                            string backUpFileName = readFileParam.BackUpFileDir + "\\" + ScanMes + "_副本" + readFileParam.FileSuffix;
                            File.Copy(readFileParam.ReadFileDir + "\\" + ScanMes + readFileParam.FileSuffix, backUpFileName, true);
                        }
                        else
                        {
                            File.Copy(readFileParam.ReadFileDir + "\\" + ScanMes + readFileParam.FileSuffix, readFileParam.BackUpFileDir + "\\" + ScanMes + readFileParam.FileSuffix, true);
                        }
                    }

                    if (data.Count < 1)
                    {
                        mes += "批号文件读取料片数目为0,请检查该批号料片状态\r\n";
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    mes += "删除已读批号文件异常\r\n";
                    mes += ex.ToString() + "\r\n";
                    return false;
                }

                return true;
                #endregion
            }
            else
            {
                #region 离线调档
                if (!File.Exists(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileSuffix))
                {
                    mes += "离线调档---读取文件不存在:" + readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileSuffix + "\r\n";
                    return false;
                }
                using (StreamReader sr = new StreamReader(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileSuffix, Encoding.Default))
                {
                    try
                    {
                        string text;
                        int rowIndex = 0;
                        while (!sr.EndOfStream)
                        {
                            text = sr.ReadLine();
                            string[] strArray = text.Split(readFileParam.Decollator);
                            //到了读取点测档的晶粒数据的地方
                            if ((rowIndex >= readFileParam.FirstDataIndex) && (text != ""))
                            {
                                data.Add(text);
                            }
                            else if (rowIndex == readFileParam.HeadTextIndex)
                            {
                                headText = text;
                            }
                            rowIndex++;
                        }
                    }
                    catch (Exception ex)
                    {
                        mes += "读取文件异常\r\n";
                        mes += ex.ToString() + "\r\n";
                        return false;
                    }
                }
                if (isInverse)
                {
                    data.Reverse();
                }
                try
                {
                    if (!Directory.Exists(readFileParam.OutlineBackUpFileDir + "\\"))
                    {
                        Directory.CreateDirectory(readFileParam.OutlineBackUpFileDir + "\\");
                    }
                    if (File.Exists(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileSuffix))
                    {
                        if (File.Exists(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileSuffix))
                        {
                            string backUpFileName = readFileParam.OutlineBackUpFileDir + "\\" + ScanMes + "_副本" + readFileParam.FileSuffix;
                            File.Copy(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileSuffix, backUpFileName, true);
                        }
                        else
                        {
                            File.Copy(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileSuffix, readFileParam.OutlineBackUpFileDir + "\\" + ScanMes + readFileParam.FileSuffix, true);
                        }
                    }

                 
                    if (data.Count < 1)
                    {
                        mes += "批号文件读取料片数目为0,请检查该批号料片状态\r\n";
                        return false;
                    }

                }
                catch (Exception ex)
                {
                    mes += "删除已读批号文件异常\r\n";
                    mes += ex.ToString() + "\r\n";
                    return false;
                }
                if (data.Count < 1)
                {
                    mes += "批号文件读取料片数目为0,请检查该批号料片状态\r\n";
                    return false;
                }
                return true;
                #endregion
            }
        }

        public override bool GetDirInfo(ref string mes)
        {
            try
            {
                isReadDirectInfoFinish = false;
                if (directInfo!=null)
                {
                    directInfo = null;
                    directInfo = new DirectoryInfo(readFileParam.ReadFileDir + "\\");
                    FileInfos = directInfo.GetFiles("*.csv");
                }
                else
                {
                    directInfo = new DirectoryInfo(readFileParam.ReadFileDir + "\\");
                    FileInfos = directInfo.GetFiles("*.csv");
                }
                isReadDirectInfoFinish = true;
                mes += "读取调档文件信息完成" + readFileParam.ReadFileDir + "\\";
                return true;
            }
            catch (Exception ex)
            {
                isReadDirectInfoFinish = false;
                mes += "读取调档文件信息异常" + ex.Message;
                return false;
            }
        }

        public override bool ReadByFilePath(string filePath, ref string mes, out List<string> data, out string headText)
        {
            data = new List<string>();
            headText = "";
            if (!File.Exists(filePath))
            {
                mes += "读取文件不存在\r\n";
                return false;
            }
            using (StreamReader sr = new StreamReader(filePath, Encoding.Default))
            {
                try
                {
                    string text;
                    int rowIndex = 0;
                    while (!sr.EndOfStream)
                    {
                        text = sr.ReadLine();
                        string[] strArray = text.Split(readFileParam.Decollator);
                        //到了读取点测档的晶粒数据的地方
                        if ((rowIndex >= readFileParam.FirstDataIndex) && (text != ""))
                        {
                            data.Add(text);
                        }
                        else if (rowIndex == readFileParam.HeadTextIndex)
                        {
                            headText = text;
                        }

                        rowIndex++;
                    }
                }
                catch (Exception ex)
                {
                    mes += "读取文件异常\r\n";
                    mes += ex.ToString() + "\r\n";
                    return false;
                }
            }
            return true;
        }
        public override bool FindRecipe(List<string> data, ref string ErrorMes, BindingList<string> HaveRecipe, out List<string> recipes)
        {
            recipes = new List<string>();
            foreach (string item in data)
            {
                string[] mes = item.Split(',');

                if (mes.Length > readFileParam.RecipeIndex)
                {
                    if (HaveRecipe.FirstOrDefault(s => s.Equals(mes[readFileParam.RecipeIndex])) != null)
                    {
                        recipes.Add(mes[readFileParam.RecipeIndex]);
                    }
                    else
                    {
                        ErrorMes += "机台不存在配方:" + mes[readFileParam.RecipeIndex];
                        return false;
                    }
                }
                else
                {
                    ErrorMes += "读取批号文件长度不符:" + mes.Length;
                    return false;
                }
            }
            return true;
        }

        //    public override bool FindRecipe(List<CassetReadData> cassetReadDatas, ref string ErrorMes, BindingList<string> HaveRecipe, out List<string> recipes)
        //    {
        //        recipes = new List<string>();
        //        foreach (CassetReadData cassetReadData in cassetReadDatas)
        //        {
        //            foreach (string item in cassetReadData.data)
        //            {
        //                string[] mes = item.Split(',');
        //                if (readFileParam.RecipeAddStationName)
        //                {
        //                    if (mes.Length > readFileParam.RecipeIndex && mes.Length > readFileParam.StationIndex)
        //                    {
        //                        string recipeName = mes[readFileParam.RecipeIndex] + readFileParam.RecipeAddSymbol + mes[readFileParam.StationIndex];
        //                        if (HaveRecipe.FirstOrDefault(s => s.Equals(recipeName)) != null)
        //                        {
        //                            recipes.Add(recipeName);
        //                        }
        //                        else
        //                        {
        //                            ErrorMes += "机台不存在配方:" + recipeName;
        //                            return false;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        ErrorMes += "读取批号文件长度不符:" + mes.Length;
        //                        return false;
        //                    }

        //                }
        //                else
        //                {
        //                    if (mes.Length > readFileParam.RecipeIndex)
        //                    {
        //                        if (HaveRecipe.FirstOrDefault(s => s.Equals(mes[readFileParam.RecipeIndex])) != null)
        //                        {
        //                            recipes.Add(mes[readFileParam.RecipeIndex]);
        //                        }
        //                        else
        //                        {
        //                            ErrorMes += "机台不存在配方:" + mes[readFileParam.RecipeIndex];
        //                            return false;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        ErrorMes += "读取批号文件长度不符:" + mes.Length;
        //                        return false;
        //                    }
        //                }

        //            }
        //        }

        //        return true;
        //    }
        //}

        public class NCZCReadFileParam : ReadFileParam
        {
            [CategoryAttribute("Mes调档配置"), DisplayName("等待数据文件时间")]
            public int WaitDataFileTime { get; set; } = 5;
            [CategoryAttribute("Mes调档配置"), DisplayName("片号数据文件夹路径")]
            public string ReadFileDir { get; set; } = "C:\\";
            [CategoryAttribute("Mes调档配置"), DisplayName("读取文件后备份路径")]
            public string BackUpFileDir { get; set; } = "D:\\BackUpFileData";

            [CategoryAttribute("离线调档配置"), DisplayName("离线档案路径")]
            public string OutlineFileDir { get; set; } = "C:\\";
            [CategoryAttribute("离线调档配置"), DisplayName("读取文件后备份路径")]
            public string OutlineBackUpFileDir { get; set; } = "D:\\OutlineBackUpFileData";

        }
    }
}
