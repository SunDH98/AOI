using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace IntranetReader.FileType
{
    public class AoYang_COTReader : ReadFile
    {
        public AoYang_COTReader()
        {
        }
     
        public AoYang_COTReadFileParam readFileParam = new AoYang_COTReadFileParam();

        public override bool ReadByScan(string ScanMes,string machineID,int waferLayNo,bool isInverse, ref string mes, out List<string> data, out string headText)
        {
            data = new List<string>();
            headText = "NoHeadTextToNeed";
            Stopwatch watch = new Stopwatch();
            if (readFileParam.IsToReadByMes)
            {
                bool isFind = false;
                #region 从mes调档
                foreach (var item in readFileParam.ReadProbeFileDir)
                {
                    if (File.Exists(item + "\\" + ScanMes + readFileParam.FileSuffix))
                    {
                        isFind = true;
                        string binGradeName = "";
                        using (StreamReader sr = new StreamReader(item + "\\" + ScanMes + readFileParam.FileSuffix, Encoding.Default))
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
                                    if ((rowIndex == readFileParam.ProBinRowIndex) && (text != ""))
                                    {
                                        headText = "BinGradeName";
                                        binGradeName = text.Split(',').Last();

                                        data.Add(binGradeName.Split('-').First());
                                        break;
                                    }

                                    rowIndex++;
                                }
                            }
                            catch (Exception ex)
                            {
                                mes += "读取点测档Bin表名异常文件异常\r\n";
                                mes += ex.ToString() + "\r\n";
                                return false;
                            }
                        }
                        break;

                    }
                   
                }

                if (!isFind)
                {
                    mes += "路径下未找到来源档文件，无法获取调档信息::" + ScanMes + readFileParam.FileSuffix + "\r\n";
                    return false;
                }
                try
                {
                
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

                string binGradeName = "";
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
                            if ((rowIndex == readFileParam.ProBinRowIndex) && (text != ""))
                            {
                                headText = "BinGradeName";
                                binGradeName = text.Split(',').Last();
                                data.Add(binGradeName);
                                break;
                            }

                            rowIndex++;
                        }
                    }
                    catch (Exception ex)
                    {
                        mes += "读取点测档Bin表名异常文件异常\r\n";
                        mes += ex.ToString() + "\r\n";
                        return false;
                    }
                }
                try
                {
                 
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
            List<JudgeData> JudgeDatas = new List<JudgeData>();
            if (File.Exists(readFileParam.RecipeModelFile))
            {
                using (StreamReader sr = new StreamReader(readFileParam.RecipeModelFile, Encoding.Default))
                {
                    
                    string readData = "";
                    string[] readDatas;
                    while (!sr.EndOfStream)
                    {
                        readData = sr.ReadLine();
                        readDatas = readData.Split(',');
                        if (readDatas.Length == 2)
                        {
                            JudgeDatas.Add(new JudgeData(readDatas[0], readDatas[1]));
                        }
                        else
                        {
                            ErrorMes += "读取调档模板数据长度有误::" + readData;
                            return false;
                        }
                    }
                }
            }
            else
            {
                ErrorMes += "未找到调档模板文件::" + readFileParam.RecipeModelFile;
            }


            foreach (string item in data)
            {
                string[] mes = item.Split(',');

                string binGradeName = mes[0];
              

                JudgeData judge = JudgeDatas.FirstOrDefault(s =>
                  s.BinGradeName == binGradeName);
                if (judge != null)
                {
                    if (HaveRecipe.FirstOrDefault(s => s.Equals(judge.RecipeName)) != null)
                    {
                        recipes.Add(judge.RecipeName);
                    }
                    else
                    {
                        ErrorMes += "机台不存在配方:" + judge.RecipeName;
                        return false;
                    }
                }
                else
                {
                    ErrorMes += "调档模板中未存在匹配数据:" + binGradeName + "\r\n";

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
            public JudgeData(string binGradeName, string recipeName)
            {
                this.BinGradeName = binGradeName;
                this.RecipeName = recipeName;
            }
            public string BinGradeName { get; set; }
            public string RecipeName { get; set; }
         

        }
    }

    public class AoYang_COTReadFileParam:ReadFileParam
    {
        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(System.Drawing.Design.UITypeEditor))]
        [CategoryAttribute("Mes调档配置"), DisplayName("点测文件路径")]
        public List<string> ReadProbeFileDir { get; set; } = new List<string>();
        [CategoryAttribute("Mes调档配置"), DisplayName("Bin表列索引")]
        public int ProBinRowIndex { get; set; } = 5;
        [CategoryAttribute("Mes调档配置"), DisplayName("调档模板文件")]
        public string RecipeModelFile { get; set; } = "D:\\RecipeList.csv";

        [CategoryAttribute("离线调档配置"), DisplayName("离线点测文件路径")]
        public string OutlineFileDir { get; set; } = "C:\\";
     



    }
}
