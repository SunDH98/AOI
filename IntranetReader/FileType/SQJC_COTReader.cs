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

namespace IntranetReader.FileType
{
    public class SQJC_COTReader : ReadFile
    {
        public SQJC_COTReader()
        {
        }
     
        public SQJC_COTReadFileParam readFileParam = new SQJC_COTReadFileParam();
     
        [System.Xml.Serialization.XmlIgnore]
        public List<JudgeData> JudgeDatas { get; set; } = new List<JudgeData>();
        public override bool ReadByScan(string ScanMes,string machineID,int waferLayNo,bool isInverse, ref string mes, out List<string> data, out string headText)
        {
            data = new List<string>();
          
            headText = "";
            Stopwatch watch = new Stopwatch();
            if (readFileParam.IsToReadByMes)
            {
                #region 从mes调档
                string mesInfo = "";
                if (!GetMesInfo(ScanMes,machineID, out mesInfo, out mes))
                {
                    return false;
                }
                string mesData = "";
                string jsonData = "";
                try
                {
                    XmlDocument doc = ConvertStringToXmlDocument(mesInfo);
                    jsonData = doc.InnerText;
                    
                }
                catch (Exception ex)
                {

                    mes += "在读取到返回Data转成xml处报错：" + ex;
                    return false;
                }
                string status = GetMesValue("Status", jsonData);
                if (status != "Run")
                {
                    mes += "当前Wafer的Status不为Run,无法检测::" + status;
                    return false;
                }
                string LotID = GetMesValue("Lot", jsonData);//批号
                string Symbol =  GetMesValue("DeviceName", jsonData);//料号
                string OperationName = GetMesValue("OperationName", jsonData);//站点
                string ProductType =  GetMesValue("ProductType", jsonData);//产品类型
                string ComponentQuantity = GetMesValue("ComponentQuantity", jsonData);//片数量
                double result = -1;
                if (!double.TryParse(ComponentQuantity,out result))
                {
                    mes += "ComponentQuantity获取参数类型错误" ;
                    return false;
                }
                if (result >= 1)
                {
                    ComponentQuantity = "1";
                }
                else if (result>0&& result < 1)
                {
                    ComponentQuantity = "0";
                }
                else
                {
                    mes += "ComponentQuantity获取值错误："+ ComponentQuantity;
                    return false;
                }
                headText = "Status,ScanMes,Lot,DeviceName,OperationName,ProductType,ComponentQuantity";
                mesData = status + "," + ScanMes + ","+ LotID + "," + Symbol + "," + OperationName + "," + ProductType + "," + ComponentQuantity;
                data.Add(mesData);

                if (File.Exists(readFileParam.RecipeModelFile))
                {
                    //当前调档类属性
                    JudgeDatas.Clear();
                    JudgeDatas = new List<JudgeData>();
                    try
                    {
                        using (StreamReader sr = new StreamReader(readFileParam.RecipeModelFile, Encoding.Default))
                        {
                            string head = sr.ReadLine();//第一行为-1默认列
                            head = sr.ReadLine();//标题
                            string readData = "";
                            string[] readDatas;
                            while (!sr.EndOfStream)
                            {
                                readData = sr.ReadLine();
                                readDatas = readData.Split(',');
                                if (readDatas.Length == 7)
                                {
                                    JudgeDatas.Add(new JudgeData(readDatas[0], readDatas[1], readDatas[2], readDatas[3], readDatas[4], readDatas[5], readDatas[6]));
                                }
                                else
                                {
                                    mes += "读取调档模板数据长度有误::" + readData;
                                    return false;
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
                else
                {
                    mes += "未找到调档模板文件::" + readFileParam.RecipeModelFile;
                }

                try
                {
                    if (!Directory.Exists(readFileParam.BackUpFileDir + "\\"))
                    {
                        Directory.CreateDirectory(readFileParam.BackUpFileDir + "\\");
                    }
                    using (StreamWriter sw = new StreamWriter(readFileParam.BackUpFileDir + "\\" + ScanMes + ".csv",false, Encoding.Default))
                    {
                        try
                        {
                            sw.WriteLine(headText);
                            foreach (var item in data)
                            {
                                sw.WriteLine(item);
                            }
                        }
                        catch (Exception ex)
                        {
                            mes += "备份Mes信息文件异常\r\n";
                            mes += ex.ToString() + "\r\n";
                            return false;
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

        private XmlDocument ConvertStringToXmlDocument(string mesInfo)
        {
            XmlDocument document = new XmlDocument();
            document.LoadXml(mesInfo);
            return document;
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
            
                string symbol = mes[3];
                string operationName = mes[4];
                string productType = mes[5];
                string componentQuantity = mes[6];
           
                JudgeData judge = JudgeDatas.FirstOrDefault(s =>
                  s.Symbol == symbol &&
                  s.ProductType == productType &&
                  s.ComponentQuantity == componentQuantity &&
                  s.OperationName == operationName);
                if (judge!=null)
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

        private bool GetMesInfo(string id,string machineID,out string data,out string workMes)
        {
            data = "";
            workMes = "";
            Dictionary<string, string> param = new Dictionary<string, string>();
        
            param.Add("componentID", id);

            string result = Fuction.HttpHelper.Helper.GetResponseString(@"http://api.mes.com/wipservice.asmx/GetActiveComponentInfo", Fuction.ERequestMode.Post, param, Encoding.UTF8, Encoding.UTF8);
           
            try
            {
                //XElement root = XElement.Parse(result);
                //data = root.Value;
                 data = result;
            }
            catch 
            {
                data = "";
                workMes += "获取Mes数据超时";
                return false;
            }

            if (string.IsNullOrEmpty(result))
            {
                data = "";
                workMes += "获取Mes数据为空";
                return false;
            }
            else
            {
                return true;
            }
        }

        private bool GetMesLotInfo(string lot, out string data, out string workMes)
        {
            data = "";
            workMes = "";
            Dictionary<string, string> param = new Dictionary<string, string>();
       
            param.Add("sLot", lot);
        
            string result = Fuction.HttpHelper.Helper.GetResponseString(@"http://api.mes.com/WIP/GetLotByLot", Fuction.ERequestMode.Post, param, Encoding.UTF8, Encoding.UTF8);

            try
            {
                //XElement root = XElement.Parse(result);
                //data = root.Value;
                data = result;
            }
            catch (Exception)
            {
                data = "";
                workMes += "获取Mes数据超时";
                return false;
            }

            if (result == null)
            {
                data = "";
                workMes += "获取Mes数据为空";
                return false;
            }
            else
            {
                return true;
            }
        }

        private string GetMesValue(string key, string mesInfo)
        {
            
            JsonReader reader = new JsonTextReader(new StringReader(mesInfo));

            reader.Read();
            while (reader.Read())
            {

                if (reader.Value == null) continue;

                if (reader.Value.ToString() == key)
                {
                    reader.Read();

                    if (reader.Value == null) continue;

                    return reader.Value.ToString();
                }
            }

            return "";
        }
    }
    public class JudgeData
    {
        public JudgeData(string symbol,string recipeName,string ftTime,string productType,string componentQuantity,string operationName,string mfgvisualgrade)
        {
            this.Symbol = symbol;
            this.RecipeName = recipeName;
            this.FTTime = ftTime;
            this.ProductType = productType;
            this.ComponentQuantity = componentQuantity;
            this.OperationName = operationName;
            this.MFGVISUALGRADE = mfgvisualgrade;
        }
        public string Symbol { get; set; }
        public string RecipeName { get; set; }
        public string FTTime { get; set; }

        public string ProductType { get; set; }

        public string ComponentQuantity { get; set; }

        public string OperationName { get; set; }

        public string MFGVISUALGRADE { get; set; }

    }
    public class SQJC_COTReadFileParam : ReadFileParam
    {

        [CategoryAttribute("Mes调档配置"), DisplayName("读取文件后备份路径")]
        public string BackUpFileDir { get; set; } = "D:\\BackUpFileData";
        [CategoryAttribute("Mes调档配置"), DisplayName("调档模板文件")]
        public string RecipeModelFile { get; set; } = "D:\\OutlineBackUpFileData";

        [CategoryAttribute("离线调档配置"), DisplayName("离线档案路径")]
        public string OutlineFileDir { get; set; } = "C:\\";
        [CategoryAttribute("离线调档配置"), DisplayName("读取文件后删除")]
        public bool OutlineDeleteAfterRead { get; set; } = false;
        [CategoryAttribute("离线调档配置"), DisplayName("读取文件后备份路径")]
        public string OutlineBackUpFileDir { get; set; } = "D:\\OutlineBackUpFileData";
      


    }
}
