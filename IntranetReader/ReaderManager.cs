using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace IntranetReader
{
    public class CassetReadData
    {
        public CassetReadData(string cassetID)
        {
            CassetID = cassetID;
        }

        /// <summary>
        /// 批次ID
        /// </summary>
        public string CassetID { get; set; } = "DefaultCasset";

        public string HeadText { get; set; } = "";
        public List<string> data { get; set; } = new List<string>();

    }
   
    public enum ReadState
    {
        获取正常,
        读取文件不存在,
        读取文件异常,
        读取文件成功,
        寻找配方参数缺失,
        寻找配方完成,
    }
    public class ReaderManager
    {
        public ReadFile readFiles = new FileType.SanAnReader();
        public StandardControl  standardControl=new StandardControl();

        /// <summary>
        /// 绑定的配方列表
        /// </summary>
        [XmlIgnore]
        BindingList<string> HaveRecipes = new BindingList<string>(); 
        public ReaderManager()
        {
        }
        public void SetRecipes(BindingList<string> Recipes)
        {
            this.HaveRecipes = Recipes;
        }
        public BindingList<string> GetRecipes()
        {
            return this.HaveRecipes;
        }


        public bool ReadFileDataByScanID(string ScanData,string machineID, int waferLayNo, bool isInverse, out List<string> ReadData, out string headText, out List<string> Recipes, out string mes)
        {
            ReadData = new List<string>();
            Recipes = new List<string>();
            headText = "";
            mes = "";

            if (readFiles.ReadByScan(ScanData, machineID, waferLayNo, isInverse, ref mes, out ReadData, out headText)) 
            {
                if (standardControl.JudgeState(ReadData, headText, ref mes))
                {
                    if (readFiles.GetFileParam().FindRecipeFromFile)//如果设置了从文件读取配方
                    {
                        if (readFiles.FindRecipe(ReadData, ref mes, HaveRecipes, out Recipes))
                        {
                            if (Recipes.FindAll(s=>s!=string.Empty).Count>0)
                            {
                                return true;
                            }
                            else
                            {
                                mes += "存在未知配方";
                                return false;
                            }
                           
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {   
                        //没有默认按机台维护的配方进行
                        if (standardControl.FindRecipe(ReadData, headText, ref mes, out Recipes))
                        {
                            if (Recipes.Count == 0)
                            {
                                mes += "未找到该批号的配方:" + ScanData;
                                return false;
                            }
                            else
                            {
                                return true;
                            }

                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

            mes += "无卡控逻辑存在";
            return false;
        }

        public bool ReadFileDataByScanID(List<string> ScanDatas, int waferLayNo, bool isInverse, out List<CassetReadData> cassetReadDatas, out List<string> Recipes, out string mes)
        {
            cassetReadDatas = new List<CassetReadData>();
            Recipes = new List<string>();
            mes = "";

            if (readFiles.ReadByScan(ScanDatas, waferLayNo, isInverse, ref mes, out cassetReadDatas))
            {
                if (standardControl.JudgeState(cassetReadDatas, ref mes))
                {
                    if (readFiles.GetFileParam().FindRecipeFromFile)//如果设置了从文件读取配方
                    {
                        if (readFiles.FindRecipe(cassetReadDatas, ref mes, HaveRecipes, out Recipes))
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        //没有默认按机台维护的配方进行
                        if (standardControl.FindRecipe(cassetReadDatas, ref mes, out Recipes))
                        {
                            if (Recipes.Count == 0)
                            {
                                foreach (CassetReadData item in cassetReadDatas)
                                {
                                    mes += "未找到该批号的配方:" + item.CassetID + "\r\n";
                                }
                                return false;
                            }
                            else
                            {
                                return true;
                            }

                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

            mes += "无卡控逻辑存在";
            return false;
        }

        public bool ReadFileDataByScanID(string ScanData, string machineID, string OPID,int port, int waferLayNo, bool isInverse, out List<string> ReadData, out string headText, out List<string> Recipes, out string mes,out FileType.CPortParam portParam)
        {
            ReadData = new List<string>();
            Recipes = new List<string>();
            headText = "";
            mes = "";

            if (readFiles.ReadByScan(ScanData, machineID, OPID, port, waferLayNo, isInverse, ref mes, out ReadData, out headText, out portParam))
            {
                if (standardControl.JudgeState(ReadData, headText, ref mes))
                {
                    if (readFiles.GetFileParam().FindRecipeFromFile)//如果设置了从文件读取配方
                    {
                        if (readFiles.FindRecipe(ReadData, ref mes, HaveRecipes, out Recipes))
                        {
                            if (Recipes.FindAll(s => s != string.Empty) != null)
                            {
                                return true;
                            }
                            else
                            {
                                mes += "存在未知配方";
                                return false;
                            }

                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        //没有默认按机台维护的配方进行
                        if (standardControl.FindRecipe(ReadData, headText, ref mes, out Recipes))
                        {
                            if (Recipes.Count == 0)
                            {
                                mes += "未找到该批号的配方:" + ScanData;
                                return false;
                            }
                            else
                            {
                                return true;
                            }

                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

            mes += "无卡控逻辑存在";
            return false;
        }

        public bool ReadFileDataByScanID(List<string> ScanDatas, string EQPID, string OPID, int Port, int waferLayNo, bool isInverse, out List<CassetReadData> cassetReadDatas, out List<string> Recipes, out FileType.CPortParam portParam, out string mes)
        {
            cassetReadDatas = new List<CassetReadData>();
            Recipes = new List<string>();
            portParam = new FileType.CPortParam();
            mes = "";

            if (readFiles.ReadByScan(ScanDatas, EQPID, OPID, Port, waferLayNo, isInverse, ref mes, out cassetReadDatas, out portParam))
            {
                if (standardControl.JudgeState(cassetReadDatas, ref mes))
                {
                    if (readFiles.GetFileParam().FindRecipeFromFile)//如果设置了从文件读取配方
                    {
                        if (readFiles.FindRecipe(cassetReadDatas, ref mes, HaveRecipes, out Recipes))
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        //没有默认按机台维护的配方进行
                        if (standardControl.FindRecipe(cassetReadDatas, ref mes, out Recipes))
                        {
                            if (Recipes.Count == 0)
                            {
                                foreach (CassetReadData item in cassetReadDatas)
                                {
                                    mes += "未找到该批号的配方:" + item.CassetID + "\r\n";
                                }
                                return false;
                            }
                            else
                            {
                                return true;
                            }

                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }

            mes += "无卡控逻辑存在";
            return false;
        }

        public bool ReadFileDataByFile(string filePath, out List<string> ReadData, out List<string> Recipes, out string mes)
        {
            ReadData = new List<string>();
            Recipes = new List<string>();
            string headText;
            mes = "";
            if (readFiles.GetFileParam().IsToReadByMes)
            {
                if (readFiles.ReadByFilePath(filePath, ref mes, out ReadData, out headText))
                {
                    if (standardControl.JudgeState(ReadData, headText, ref mes))
                    {
                        if (standardControl.FindRecipe(ReadData, headText, ref mes, out Recipes))
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            mes += "无卡控逻辑存在";
            return false;
        }

        public bool SetProcesssCmd(MesTcpOperaCommand operaCommand, ref string mes, string machineID, string curlotID, string opID, string portID, string waferID, List<FileType.CProductID> cProductIDs, string stepName, object[] param)
        {
            if (readFiles is IUseTcpConnect)
            {
                try
                {
                    IUseTcpConnect tcp = readFiles as IUseTcpConnect;
                    bool bret = tcp.SendTcpCommand(operaCommand, ref mes, machineID, curlotID, opID, portID, waferID, cProductIDs, stepName, param);
                    return bret;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public void GetDirectInfo(ref string mes)
        {
            readFiles.GetDirInfo(ref mes);
        }

    }
    public class StandardControl
    {
        public RecipeStandrad RecipeStandrad = new RecipeStandrad();

        public List<JudgeStandard> judgeStandards = new List<JudgeStandard>();
        public bool FindRecipe(List<string> values,string headText,ref string mes,out List<string> recipes)
        {
            recipes = new List<string>();
            
            List<string> headItem = headText.Split(',').ToList();
            List<int> JudgeIndex = new List<int>();
         
            foreach (string item in RecipeStandrad.RecipeStandrads)
            {
                if (headItem.IndexOf(item)!=-1)
                {
                    JudgeIndex.Add(headItem.IndexOf(item));
                }
                else
                {
                    //数据不对直接异常。
                    mes += "寻找配方参数缺失\r\n";
                    return false;
                }
            }
            try
            {
                foreach (string readValue in values)
                {
                    string[] readValues = readValue.Split(',');
                    string[] JudgeValue = new string[JudgeIndex.Count];
                    for (int i = 0; i < JudgeIndex.Count; i++)
                    {
                        JudgeValue[i] = readValues[JudgeIndex[i]];
                    }
                    for (int i = 0; i < RecipeStandrad.RecipeStandradItems.Count; i++)
                    {
                        bool isOk = true;
                        for (int a = 0; a < RecipeStandrad.RecipeStandradItems[i].Length; a++)
                        {
                            if (RecipeStandrad.RecipeStandradItems[i][a]!= JudgeValue[a])
                            {
                                isOk=false;
                            }
                        }
                        if (isOk)
                        {
                            recipes.Add(RecipeStandrad.Recipe[i]);
                            break;
                        }
                        if (i == RecipeStandrad.RecipeStandradItems.Count)
                        {
                            recipes.Add("");
                            
                        }
                       
                    }

                }
            }
            catch (Exception ex)
            {
                mes += "寻找配方异常\r\n";
                mes += ex.ToString() + "\r\n";
                return false;
            }
         
            return true;
        }
        public bool FindRecipe(List<CassetReadData> cassetReadDatas, ref string mes, out List<string> recipes)
        {
            recipes = new List<string>();
            foreach (CassetReadData cassetReadData in cassetReadDatas)
            {
                List<string> headItem = cassetReadData.HeadText.Split(',').ToList();
                List<int> JudgeIndex = new List<int>();

                foreach (string item in RecipeStandrad.RecipeStandrads)
                {
                    if (headItem.IndexOf(item) != -1)
                    {
                        JudgeIndex.Add(headItem.IndexOf(item));
                    }
                    else
                    {
                        //数据不对直接异常。
                        mes += "寻找配方参数缺失\r\n";
                        return false;
                    }
                }
                try
                {
                    foreach (string readValue in cassetReadData.data)
                    {
                        string[] readValues = readValue.Split(',');
                        string[] JudgeValue = new string[JudgeIndex.Count];
                        for (int i = 0; i < JudgeIndex.Count; i++)
                        {
                            JudgeValue[i] = readValues[JudgeIndex[i]];
                        }
                        for (int i = 0; i < RecipeStandrad.RecipeStandradItems.Count; i++)
                        {
                            bool isOk = true;
                            for (int a = 0; a < RecipeStandrad.RecipeStandradItems[i].Length; a++)
                            {
                                if (RecipeStandrad.RecipeStandradItems[i][a] != JudgeValue[a])
                                {
                                    isOk = false;
                                }
                            }
                            if (isOk)
                            {
                                recipes.Add(RecipeStandrad.Recipe[i]);
                                break;
                            }
                            if (i == RecipeStandrad.RecipeStandradItems.Count)
                            {
                                recipes.Add("");

                            }

                        }

                    }
                }
                catch (Exception ex)
                {
                    mes += "寻找配方异常\r\n";
                    mes += ex.ToString() + "\r\n";
                    return false;
                }

            }
        

            return true;
        }




        public bool JudgeState(List<string> values, string headText,ref string mes)
        {
            try
            {
                List<string> headItem = headText.Split(',').ToList();
              
                foreach (JudgeStandard item in judgeStandards)
                {
                    if (item.Use)
                    {
                        for (int i = 0; i < item.judgeStandardItems.Count; i++)
                        {
                            if ((item.judgeStandardItems[i].IsUse))
                            {
                                foreach (string readValue in values)
                                {
                                    string[] readValues = readValue.Split(',');
                                    int headIndex = headItem.IndexOf(item.judgeStandardItems[i].Name);
                                    if (headIndex != -1)
                                    {
                                        if (item.judgeStandardItems[i].Same)
                                        {
                                            string[] flags = item.judgeStandardItems[i].JudgeFlag.Split(',');
                                            bool haveSame = false;
                                            foreach (string flag in flags)
                                            {
                                                if ((readValues[headIndex].Equals(flag)))
                                                {
                                                    haveSame = true;
                                                  
                                                }
                                            }
                                            if (haveSame)
                                            {
                                                //return true;
                                            }
                                            else
                                            {
                                                mes += "未找到与" + item.judgeStandardItems[i].Name + "_" + item.judgeStandardItems[i].JudgeFlag + "相同站点,没有相同站点不允许检测:" + readValues[headItem.IndexOf(item.judgeStandardItems[i].Name)] + "\r\n";
                                                return false;
                                            }
                                        }
                                        else
                                        {
                                            if (readValues[headIndex].Equals(item.judgeStandardItems[i].JudgeFlag))
                                            {
                                                string[] flags = item.judgeStandardItems[i].JudgeFlag.Split(',');
                                                bool haveSame = false;
                                                foreach (string flag in flags)
                                                {
                                                    if ((readValues[headIndex].Equals(flag)))
                                                    {
                                                        haveSame = true;

                                                    }
                                                }
                                                if (!haveSame)
                                                {
                                                    return true;
                                                }
                                                else
                                                {
                                                    mes += "找到与" + item.judgeStandardItems[i].Name + "_" + item.judgeStandardItems[i].JudgeFlag + "相同站点,该站点不允许检测:" + readValues[headItem.IndexOf(item.judgeStandardItems[i].Name)] + "\r\n";
                                                    return false;
                                                }
                                             
                                            }
                                        }

                                    }
                                    else
                                    {
                                        mes += "没有" + item.judgeStandardItems[i].Name + "的数据" + "\r\n";
                                        return false;
                                    }
                                }
                            }
                      
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


        public bool JudgeState(List<CassetReadData> cassetReadDatas, ref string mes)
        {
            try
            {
                foreach (CassetReadData cassetReadData in cassetReadDatas)
                {
                    List<string> headItem = cassetReadData.HeadText.Split(',').ToList();

                    foreach (JudgeStandard item in judgeStandards)
                    {
                        if (item.Use)
                        {
                            for (int i = 0; i < item.judgeStandardItems.Count; i++)
                            {
                                if ((item.judgeStandardItems[i].IsUse))
                                {
                                    foreach (string readValue in cassetReadData.data)
                                    {
                                        string[] readValues = readValue.Split(',');
                                        int headIndex = headItem.IndexOf(item.judgeStandardItems[i].Name);
                                        if (headIndex != -1)
                                        {
                                            if (item.judgeStandardItems[i].Same)
                                            {
                                                string[] flags = item.judgeStandardItems[i].JudgeFlag.Split(',');
                                                bool haveSame = false;
                                                foreach (string flag in flags)
                                                {
                                                    if ((readValues[headIndex].Equals(flag)))
                                                    {
                                                        haveSame = true;

                                                    }
                                                }
                                                if (haveSame)
                                                {
                                                    //return true;
                                                }
                                                else
                                                {
                                                    mes += "未找到与" + item.judgeStandardItems[i].Name + "_" + item.judgeStandardItems[i].JudgeFlag + "相同站点,没有相同站点不允许检测:" + readValues[headItem.IndexOf(item.judgeStandardItems[i].Name)] + "\r\n";
                                                    return false;
                                                }
                                            }
                                            else
                                            {
                                                if (readValues[headIndex].Equals(item.judgeStandardItems[i].JudgeFlag))
                                                {
                                                    string[] flags = item.judgeStandardItems[i].JudgeFlag.Split(',');
                                                    bool haveSame = false;
                                                    foreach (string flag in flags)
                                                    {
                                                        if ((readValues[headIndex].Equals(flag)))
                                                        {
                                                            haveSame = true;

                                                        }
                                                    }
                                                    if (!haveSame)
                                                    {
                                                        return true;
                                                    }
                                                    else
                                                    {
                                                        mes += "找到与" + item.judgeStandardItems[i].Name + "_" + item.judgeStandardItems[i].JudgeFlag + "相同站点,该站点不允许检测:" + readValues[headItem.IndexOf(item.judgeStandardItems[i].Name)] + "\r\n";
                                                        return false;
                                                    }

                                                }
                                            }

                                        }
                                        else
                                        {
                                            mes += "没有" + item.judgeStandardItems[i].Name + "的数据" + "\r\n";
                                            return false;
                                        }
                                    }
                                }

                            }
                        }
                    }
                }
          
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }


    }
   
    public class RecipeStandrad
    {
        public List<string> RecipeStandrads = new List<string>();

        public List<string[]> RecipeStandradItems = new List<string[]>();

        public List<string> Recipe = new List<string>();
        public void AddRecipeStandrad(string text)
        {
            if (!RecipeStandrads.Contains(text))
            {
                RecipeStandrads.Add(text);
            }
           
        }
        public void DeleteRecipeStandrad(string text)
        {
            if (RecipeStandrads.Contains(text))
            {
                RecipeStandrads.Remove(text);
            }
         
        }
    }

    /// <summary>
    /// 卡控模式
    /// </summary>
    public class JudgeStandard
    {
        public JudgeStandard(string name)
        {
            Name = name;
        }
        public JudgeStandard()
        {
        }
        public string Name;
        public bool Use;
        public BindingList<JudgeStandardItem> judgeStandardItems = new BindingList<JudgeStandardItem>();

        public class JudgeStandardItem
        {
            public bool IsUse { get; set; } = true;
            public string Name { get; set; }
            public bool Same { get; set; }
            public string JudgeFlag { get; set; }

        }
    }

    public class ReturnDataCol
    {
        public List<string> Data { get; set; } = new List<string>();
        public string HeadText { get; set; } = "";
    }

    public class SendDataCol
    {
        public List<string> Data { get; set; } = new List<string>();
        public string HeadText { get; set; } = "";
    }
}
