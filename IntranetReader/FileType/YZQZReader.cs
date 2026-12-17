using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MesForQZ;
namespace IntranetReader.FileType
{
    public class YZQZReader : ReadFile
    {
        public YZQZReader()
        {
        }

        public YZQZReadFileParam readFileParam = new YZQZReadFileParam();
        QzMES qz = new QzMES();
        public override bool ReadByScan(string ScanMes, string machineID, int waferLayNo, bool isInverse, ref string mes, out List<string> data, out string headText)
        {
            data = new List<string>();
            headText = "";
            Stopwatch watch = new Stopwatch();
            string WorkStationName = "Unfind";
            int WorkStationIndex = 0;
            if (readFileParam.IsToReadByMes)
            {
                #region 从mes调档

                watch.Restart();
                //while (true)
                //{
                //    if (watch.ElapsedMilliseconds > (readFileParam.WaitDataFileTime * 1000))
                //    {
                //        mes += "获取批号数据文件超时\r\n";
                //        return false;
                //    }
                //    if (File.Exists(readFileParam.ReadFileDir + "\\" + ScanMes + readFileParam.FileNameAdd + readFileParam.FileSuffix))
                //    {
                //        break;
                //    }
                //    Thread.Sleep(1000);
                //}
                bool find = false;
                Encoding codeing = Encoding.Default;
                switch(readFileParam.ReadFileEncodingType)
                {
                    case FileEncodingType.Default:
                        codeing = Encoding.Default;
                        break;
                    case FileEncodingType.ASCII:
                        codeing = Encoding.ASCII;
                        break;
                    case FileEncodingType.BigEndianUnicode:
                        codeing = Encoding.BigEndianUnicode;
                        break;
                    case FileEncodingType.Unicode:
                        codeing = Encoding.Unicode;
                        break;
                    case FileEncodingType.UTF32:
                        codeing = Encoding.UTF32;
                        break;
                    case FileEncodingType.UTF7:
                        codeing = Encoding.UTF7;
                        break;
                    case FileEncodingType.UTF8:
                        codeing = Encoding.UTF8;
                        break;
                }

                MsgInfo msg = qz.GetInfo(ScanMes);
                if(msg != null)
                {
                    string HeadText = "片层数,片号,配方,镭刻码,站点";
                    string dataText = "";
                    if(msg.Status == ResultStatus.Success)
                    {
                        string split = ",";
                        for(int i= 0; i< msg.Recipes.Count;i++)
                        {
                            int serialNumber = msg.Recipes[i].LayerNo;
                            string LaserId = msg.Recipes[i].LaserID;
                            string RecipeName = msg.Recipes[i].RecipeName;
                            string WaferId = msg.Recipes[i].WaferId;
                            string station = msg.Recipes[i].Station;
                            dataText = serialNumber.ToString() + "," + WaferId + "," + RecipeName + "," + LaserId + "," + station;
                            data.Add(dataText);
                        }
                        headText = HeadText;
                    }
                    else
                    {
                        mes += "调档失败::" + msg.Status.ToString() + "信息为::" + msg.Message;
                        //System.Windows.Forms.MessageBox.Show("调档失败::" + msg.Status.ToString() + "信息为::" + msg.Message);
                        return false;
                    }
                }

                //using (StreamReader sr = new StreamReader(readFileParam.ReadFileDir + "\\" + ScanMes + readFileParam.FileNameAdd + readFileParam.FileSuffix, codeing))
                //{
                //    try
                //    {
                //        string text;
                //        int rowIndex = 0;
                //        while (!sr.EndOfStream)
                //        {
                //            text = sr.ReadLine();
                //            string[] strArray = text.Split(readFileParam.Decollator);
                //            //到了读取点测档的晶粒数据的地方
                //            if ((rowIndex >= readFileParam.FirstDataIndex) && (text != ""))
                //            {
                //                data.Add(text);
                //                if (find)
                //                {
                //                    string[] item = text.Split(readFileParam.Decollator);
                //                    if (item.Length > WorkStationIndex)
                //                    {
                //                        WorkStationName = item[WorkStationIndex];
                //                    }

                //                }
                //            }
                //            else if (rowIndex == readFileParam.HeadTextIndex)
                //            {
                //                headText = text;
                //            }
                //            rowIndex++;
                //        }
                //    }
                //    catch (Exception ex)
                //    {
                //        mes += "读取文件异常\r\n";
                //        mes += ex.ToString() + "\r\n";
                //        return false;
                //    }
                //}
                //try
                //{
                //    if (!Directory.Exists(readFileParam.BackUpFileDir + "\\"))
                //    {
                //        Directory.CreateDirectory(readFileParam.BackUpFileDir + "\\");
                //    }
                //    if (File.Exists(readFileParam.ReadFileDir + "\\" + ScanMes + readFileParam.FileSuffix))
                //    {
                //        if (File.Exists(readFileParam.BackUpFileDir + "\\" + ScanMes + readFileParam.FileSuffix))
                //        {
                //            string backUpFileName = readFileParam.BackUpFileDir + "\\" + ScanMes + "_副本" + readFileParam.FileSuffix;
                //            File.Copy(readFileParam.ReadFileDir + "\\" + ScanMes + readFileParam.FileSuffix, backUpFileName, true);
                //        }
                //        else
                //        {
                //            File.Copy(readFileParam.ReadFileDir + "\\" + ScanMes + readFileParam.FileSuffix, readFileParam.BackUpFileDir + "\\" + ScanMes + readFileParam.FileSuffix, true);
                //        }
                //    }
                //    if (data.Count < 1)
                //    {
                //        mes += "批号文件读取料片数目为0,请检查该批号料片状态\r\n";
                //        return false;
                //    }
                //}
                //catch (Exception ex)
                //{
                //    mes += "删除已读批号文件异常\r\n";
                //    mes += ex.ToString() + "\r\n";
                //    return false;
                //}
                #region 在规定路径下写入获取批号信息
                //if (readFileParam.AddHeadInWriteFile)
                //{
                //    using (StreamWriter sw = new StreamWriter(readFileParam.WriteScanDataPath + "\\" + readFileParam.HeadInWriteFile + readFileParam.WriteFileDecollator + ScanMes + ".txt", false, Encoding.Default))
                //    {
                //        sw.WriteLine(ScanMes + "," + machineID + "," + WorkStationName);
                //        sw.Close();
                //    }
                //}
                //else
                //{
                //    using (StreamWriter sw = new StreamWriter(readFileParam.WriteScanDataPath + "\\" + ScanMes + ".txt", false, Encoding.Default))
                //    {
                //        sw.WriteLine(ScanMes + "," + machineID + "," + WorkStationName);
                //        sw.Close();
                //    }
                //}
                #endregion
                return true;
                #endregion
            }
            else
            {
                #region 离线调档
                if (!File.Exists(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileNameAdd + readFileParam.FileSuffix))
                {
                    mes += "离线调档---读取文件不存在:" + readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileNameAdd + readFileParam.FileSuffix + "\r\n";
                    return false;
                }
                bool find = false;
                Encoding codeing = Encoding.Default;
                switch (readFileParam.OutLineReadFileEncodingType)
                {
                    case FileEncodingType.Default:
                        codeing = Encoding.Default;
                        break;
                    case FileEncodingType.ASCII:
                        codeing = Encoding.ASCII;
                        break;
                    case FileEncodingType.BigEndianUnicode:
                        codeing = Encoding.BigEndianUnicode;
                        break;
                    case FileEncodingType.Unicode:
                        codeing = Encoding.Unicode;
                        break;
                    case FileEncodingType.UTF32:
                        codeing = Encoding.UTF32;
                        break;
                    case FileEncodingType.UTF7:
                        codeing = Encoding.UTF7;
                        break;
                    case FileEncodingType.UTF8:
                        codeing = Encoding.UTF8;
                        break;
                }
                using (StreamReader sr = new StreamReader(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileNameAdd + readFileParam.FileSuffix, codeing))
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
                                if (find)
                                {
                                    string[] item = text.Split(readFileParam.Decollator);
                                    if (item.Length > WorkStationIndex)
                                    {
                                        WorkStationName = item[WorkStationIndex];
                                    }

                                }
                            }
                            else if (rowIndex == readFileParam.HeadTextIndex)
                            {
                                headText = text;
                                //string[] item = text.Split(readFileParam.Decollator);
                                //for (int i = 0; i < item.Length; i++)
                                //{
                                //    if (item[i] == readFileParam.WaferStationName)
                                //    {
                                //        find = true;
                                //        WorkStationIndex = i;
                                //    }
                                //}
                                //if (!find)
                                //{
                                //    WorkStationIndex = -1;
                                //}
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
                try
                {
                    if (!Directory.Exists(readFileParam.OutlineBackUpFileDir + "\\"))
                    {
                        Directory.CreateDirectory(readFileParam.OutlineBackUpFileDir + "\\");
                    }
                    if (File.Exists(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileNameAdd + readFileParam.FileSuffix))
                    {
                        if (File.Exists(readFileParam.OutlineBackUpFileDir + "\\" + ScanMes + readFileParam.FileNameAdd + readFileParam.FileSuffix))
                        {
                            string backUpFileName = readFileParam.OutlineBackUpFileDir + "\\" + ScanMes + readFileParam.FileNameAdd + "_副本" + readFileParam.FileSuffix;
                            File.Copy(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileNameAdd + readFileParam.FileSuffix, backUpFileName, true);
                        }
                        else
                        {
                            File.Copy(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileNameAdd + readFileParam.FileSuffix, readFileParam.OutlineBackUpFileDir + "\\" + ScanMes + readFileParam.FileNameAdd + readFileParam.FileSuffix, true);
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
        public override bool ReadByFilePath(string filePath, ref string mes, out List<string> data, out string headText)
        {
            data = new List<string>();
            headText = "";
            if (!File.Exists(filePath))
            {
                mes += "读取文件不存在\r\n";
                return false;
            }
            Encoding codeing = Encoding.Default;
            switch (readFileParam.OutLineReadFileEncodingType)
            {
                case FileEncodingType.Default:
                    codeing = Encoding.Default;
                    break;
                case FileEncodingType.ASCII:
                    codeing = Encoding.ASCII;
                    break;
                case FileEncodingType.BigEndianUnicode:
                    codeing = Encoding.BigEndianUnicode;
                    break;
                case FileEncodingType.Unicode:
                    codeing = Encoding.Unicode;
                    break;
                case FileEncodingType.UTF32:
                    codeing = Encoding.UTF32;
                    break;
                case FileEncodingType.UTF7:
                    codeing = Encoding.UTF7;
                    break;
                case FileEncodingType.UTF8:
                    codeing = Encoding.UTF8;
                    break;
            }
            using (StreamReader sr = new StreamReader(filePath, codeing))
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
                if (HaveRecipe.FirstOrDefault(s => s.Equals(mes[readFileParam.RecipeIndex])) != null)
                {
                    recipes.Add(mes[readFileParam.RecipeIndex]);
                }
                else
                {
                    ErrorMes += "机台不存在配方:" + mes[readFileParam.RecipeIndex];
                    recipes.Add("");
                }
            }
            return true;
        }
        public override ReadFileParam GetFileParam()
        {
            return readFileParam;
        }
    }
    public class YZQZReadFileParam : ReadFileParam
    {

        [CategoryAttribute("批号文件配置"), DisplayName("批次文件名附加")]
        public string FileNameAdd { get; set; } = "-Recipe";

        [CategoryAttribute("Mes调档配置"), DisplayName("获取批次文件夹路径")]
        public string ReadFileDir { get; set; } = "C:\\";
        [CategoryAttribute("Mes调档配置"), DisplayName("等待数据文件时间")]
        public int WaitDataFileTime { get; set; } = 5;
        [CategoryAttribute("Mes调档配置"), DisplayName("读取文件后备份路径")]
        public string BackUpFileDir { get; set; } = "D:\\BackUpFileData";

        [CategoryAttribute("Mes调档配置"), DisplayName("读取文件编码格式")]
        public FileEncodingType ReadFileEncodingType { get; set; } = FileEncodingType.Default;
        //[CategoryAttribute("Mes调档后配置"), DisplayName("写入获批次文件路径")]
        //public string WriteScanDataPath { get; set; } = "C:\\";
        //[CategoryAttribute("Mes调档后配置"), DisplayName("批号文件是否添加前缀")]
        //public bool AddHeadInWriteFile { get; set; } = false;
        //[CategoryAttribute("Mes调档后配置"), DisplayName("批号文件前缀")]
        //public string HeadInWriteFile { get; set; } = "DZ-1";
        //[CategoryAttribute("Mes调档后配置"), DisplayName("批号文件前缀分隔符")]
        //public string WriteFileDecollator { get; set; } = "_";
        //[CategoryAttribute("Mes调档后配置"), DisplayName("站点列名称")]
        //public string WaferStationName { get; set; } = "站点";

        [CategoryAttribute("离线调档配置"), DisplayName("离线档案路径")]
        public string OutlineFileDir { get; set; } = "C:\\";
        [CategoryAttribute("离线调档配置"), DisplayName("读取文件后删除")]
        public bool OutlineDeleteAfterRead { get; set; } = false;
        [CategoryAttribute("离线调档配置"), DisplayName("读取文件后备份路径")]
        public string OutlineBackUpFileDir { get; set; } = "D:\\OutlineBackUpFileData";
        [CategoryAttribute("离线调档配置"), DisplayName("读取文件编码格式")]
        public FileEncodingType OutLineReadFileEncodingType { get; set; } = FileEncodingType.Default;

    }
}
