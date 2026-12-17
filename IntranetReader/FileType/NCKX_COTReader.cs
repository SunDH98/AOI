using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using System.Collections;

namespace IntranetReader.FileType
{
    public class NCKX_COTReader : ReadFile
    {
        public NCKX_COTReader()
        {
        }

        public NCKX_COTReadeFileParam readFileParam = new NCKX_COTReadeFileParam();

        [System.Xml.Serialization.XmlIgnore]
        public List<JudgeData> JudgeDatas { get; set; } = new List<JudgeData>();
        public override bool ReadByScan(string ScanMes, string machineID, int waferLayNo, bool isInverse, ref string mes, out List<string> data, out string headText)
        {
            data = new List<string>();
            headText = "";
            Stopwatch watch = new Stopwatch();
            if (readFileParam.IsToReadByMes)
            {
                #region 从mes调档
                DirectoryInfo directoryInfo = new DirectoryInfo(readFileParam.RecipeModelFile);
                string filePath = "";
                if (directoryInfo.Exists)
                {
                    headText = "CassetID";
                    data.Add(ScanMes.Substring(0, readFileParam.WaferLenth));
                   
                    //当前调档类属性
                    JudgeDatas.Clear();
                    JudgeDatas = new List<JudgeData>();
                    FileInfo[] files = directoryInfo.GetFiles();
                    if (files.Count() > 0)
                    {
                        bool isFind = false;
                        foreach (var item in files)
                        {
                            if (isFind)
                            {
                                break;
                            }
                            try
                            {
                                using (StreamReader sr = new StreamReader(readFileParam.RecipeModelFile, Encoding.Default))
                                {
                                    string head = sr.ReadLine();//第一行为-1默认列
                                    if (head == "芯片投片汇总表")
                                    {
                                        isFind = true;
                                        sr.ReadLine();
                                        sr.ReadLine();
                                        string readData = "";
                                        string[] readDatas;
                                        while (!sr.EndOfStream)
                                        {
                                            readData = sr.ReadLine();
                                            readDatas = readData.Split(',');
                                            if (readDatas.Length >5)
                                            {
                                                JudgeDatas.Add(new JudgeData(readDatas[2], readDatas[5]));
                                            }
                                            else
                                            {
                                                mes += "读取调档模板数据长度有误::" + readData;
                                                return false;
                                            }
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                mes += "读取调档文件异常::请查看文件是否被打开或内容有误+\r\n" + ex.Message;
                                return false;
                            }
                        }
                    }
                }
                else
                {
                    mes += "调档模板文件夹中不存在！！::" + readFileParam.RecipeModelFile;
                }
                return true;
                #endregion
            }
            else
            {

                #region 离线调档
                if (!File.Exists(readFileParam.OutlineFileDir + "\\" + readFileParam.OutlineName + readFileParam.OutlineSuffix))
                {
                    mes += "离线调档---读取文件不存在:" + readFileParam.OutlineFileDir + "\\" + readFileParam.OutlineName + readFileParam.FileSuffix + "\r\n";
                    return false;
                }
                using (StreamReader sr = new StreamReader(readFileParam.OutlineFileDir + "\\" + readFileParam.OutlineName + readFileParam.FileSuffix, Encoding.Default))
                {

                    try
                    {
                        string text;
                        int rowIndex = 0;
                        while (!sr.EndOfStream)
                        {
                            text = sr.ReadLine();
                            string[] strArray = text.Split(readFileParam.Decollator);
                            //读取文件数据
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

                    if (readFileParam.OutlineDeleteAfterRead)
                    {
                        if (File.Exists(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileSuffix))
                        {
                            File.Delete(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileSuffix);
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

                JudgeData judge = JudgeDatas.FirstOrDefault(s =>
                  s.WerferID == item);
                if (judge != null)
                {
                    if (HaveRecipe.FirstOrDefault(s => s.Equals(judge.Recipe)) != null)
                    {
                        recipes.Add(judge.Recipe);
                    }
                    else
                    {
                        ErrorMes += "机台不存在配方:" + judge.Recipe;
                        return false;
                    }
                }
                else
                {
                    ErrorMes += "调档模板中未存在匹配数据:\r\n";

                    return false;
                }
            }
            return true;
        }

    
        public override ReadFileParam GetFileParam()
        {
            return readFileParam;
        }
        public class JudgeData
        {
            public JudgeData(string werferID, string recipe)//, string ftTime, string productType, string componentQuantity, string operationName, string mfgvisualgrade
            {
                this.WerferID = werferID;
                this.Recipe = recipe;
            }
            public string WerferID { get; set; }
            public string Recipe { get; set; }
        }

    }

    #region //

  
    #endregion 

    public class NCKX_COTReadeFileParam : ReadFileParam
    {

        [CategoryAttribute("Mes调档配置"), DisplayName("读取文件后备份路径")]
        public string BackUpFileDir { get; set; } = "D:\\BackUpFileData";
        [CategoryAttribute("Mes调档配置"), DisplayName("调档模板文件路径")]
        public string RecipeModelFile { get; set; } = "D:\\OutlineBackUpFileData";

        [CategoryAttribute("1.1离线调档配置"), DisplayName("离线档案路径")]
        public string OutlineFileDir { get; set; } = "C:\\";
        [CategoryAttribute("1.1离线调档配置"), DisplayName("读取文件后删除")]
        public bool OutlineDeleteAfterRead { get; set; } = false;
        [CategoryAttribute("1.1离线调档配置"), DisplayName("读取文件后备份路径")]
        public string OutlineBackUpFileDir { get; set; } = "D:\\OutlineBackUpFileData";
        [CategoryAttribute("1.1离线调档配置"), DisplayName("离线档案名称")]
        public string OutlineName { get; set; } = "C:\\";
        [CategoryAttribute("1.1离线调档配置"), DisplayName("离线档案文件后缀")]
        public string OutlineSuffix { get; set; } = ".csv";
        [CategoryAttribute("1.1离线调档配置"), DisplayName("批号长度")]
        public int WaferLenth { get; set; } = 12;
    }
}
