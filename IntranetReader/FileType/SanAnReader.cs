using CTCPSocket;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TCPSocket;

namespace IntranetReader.FileType
{
    public class SanAnReader :ReadFile, IUseTcpConnect
    {
        public SanAnReader()
        {
            mTCP.PushSockets += Rec;
        }
        [System.Xml.Serialization.XmlIgnore]
        public Action<SocketHelper.Sockets> A_Rev;
        public CTCPSever mTCP = new CTCPSever();
        string mReciveData = string.Empty;
        SanAnMes mSanAnMes = new SanAnMes();
        List<FileType.CPortParam> mPortParams = new List<CPortParam>();
        
        public QZSanAnReadFileParam readFileParam = new QZSanAnReadFileParam();

        public override bool ReadByScan(string ScanMes, string EQPID, string OPID, int Port, int waferLayNo, bool isInverse, ref string mes, out List<string> data, out string headText, out FileType.CPortParam portParam)
        {
            data = new List<string>();
            headText = "";
            portParam = new CPortParam();
            Stopwatch watch = new Stopwatch();
            if (readFileParam.IsToReadByMes)
            {
                #region 从mes调档
                watch.Restart();
                bool bRetState = false;
                bool bRun = false;
                while (!bRun)
                {
                    if (watch.ElapsedMilliseconds > (readFileParam.WaitDataFileTime * 1000))
                    {
                        mes += "获取批号数据超时\r\n";
                        return false;
                    }

                    List<string> scanMess = new List<string>();
                    scanMess.Add(ScanMes);
                    List<CProductID> cProductIDs = new List<CProductID>();
                    bRetState = GetMesDataByScanID(EQPID, OPID, Port, scanMess, isInverse, ref mes, out data, out headText, out cProductIDs);
                    portParam.OPId = OPID;
                    portParam.PortId = Port.ToString();
                    if (cProductIDs.Count > 0)
                    {
                        if (cProductIDs[0].waferids.Count > 0)
                        {
                            portParam.RecipeName = cProductIDs[0].waferids[0].RecipeName;
                        }
                    }
                    portParam.Products = cProductIDs;
                    if (bRetState == true)
                    {
                        //mPortParams.Add(portParam);   //放入本地进行缓存                  
                    }
                    bRun = true;
                    Thread.Sleep(1000);
                }

                try
                {
                    if (!Directory.Exists(readFileParam.BackUpFileDir + "\\"))
                    {
                        Directory.CreateDirectory(readFileParam.BackUpFileDir + "\\");
                    }
                    using (StreamWriter sw = new StreamWriter(readFileParam.BackUpFileDir + "\\" + ScanMes + readFileParam.FileSuffix,false, Encoding.Default))
                    {
                        try
                        {
                            sw.WriteLine(headText);
                            foreach (string item in data)
                            {
                                sw.WriteLine(item);
                            }
                            sw.Close();
                        }
                        catch (Exception ex)
                        {
                            mes += "读取文件异常\r\n";
                            mes += ex.ToString() + "\r\n";
                            return false;
                        }
                    }

                }
                catch (Exception ex)
                {

                }

                return bRetState;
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

        public override bool ReadByScan(List<string> ScanMeses, string EQPID, string OPID, int Port, int waferLayNo, bool isInverse, ref string mes, out List<CassetReadData> cassetReadDatas, out FileType.CPortParam portParam)
        {
            cassetReadDatas = new List<CassetReadData>();
            portParam = new CPortParam();

            Stopwatch watch = new Stopwatch();
            if (readFileParam.IsToReadByMes)
            {
                #region 从mes调档

                bool bret = false;
                watch.Restart();
                while (!bret)
                {
                    if (watch.ElapsedMilliseconds > (readFileParam.WaitDataFileTime * 1000))
                    {
                        mes += "获取批号数据文件超时\r\n";
                        return false;
                    }

                    List<CProductID> cProductIDs = new List<CProductID>();
                    bret = GetMesDataByScanID(EQPID, OPID, Port, ScanMeses, isInverse, ref mes, out cassetReadDatas, out cProductIDs);
                    portParam.OPId = OPID;
                    portParam.PortId = Port.ToString();
                    if (cProductIDs.Count > 0)
                    {
                        if (cProductIDs[0].waferids.Count > 0)
                        {
                            portParam.RecipeName = cProductIDs[0].waferids[0].RecipeName;
                        }
                    }
                    portParam.Products = cProductIDs;
                    Thread.Sleep(1000);
                }

                if (isInverse)
                {
                    cassetReadDatas.Reverse();
                    if (cassetReadDatas.Count > 1)
                    {
                        int otherNum = 0;
                        for (int i = 1; i < cassetReadDatas.Count; i++)
                        {
                            otherNum += cassetReadDatas[i].data.Count;
                        }
                        while (cassetReadDatas[0].data.Count != (waferLayNo - otherNum))
                        {
                            cassetReadDatas[0].data.Add("unknow");

                        }

                        foreach (CassetReadData item in cassetReadDatas)
                        {
                            item.data.Reverse();
                        }
                    }
                }

                return true;
                #endregion
            }
            else
            {
                #region 离线调档
                foreach (string ScanMes in ScanMeses)
                {
                    if (!File.Exists(readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileSuffix))
                    {
                        mes += "离线调档---读取文件不存在:" + readFileParam.OutlineFileDir + "\\" + ScanMes + readFileParam.FileSuffix + "\r\n";
                        return false;
                    }
                    CassetReadData cassetReadData = new CassetReadData(ScanMes);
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
                                    cassetReadData.data.Add(text);
                                }
                                else if (rowIndex == readFileParam.HeadTextIndex)
                                {
                                    cassetReadData.HeadText = text;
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
                        cassetReadData.data.Reverse();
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
                        if (cassetReadData.data.Count < 1)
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
                    cassetReadDatas.Add(cassetReadData);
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
                string[] mes = item.Split(',');
                if (readFileParam.RecipeAddStationName)
                {
                    if (mes.Length > readFileParam.RecipeIndex && mes.Length > readFileParam.StationIndex)
                    {
                        string recipeName = mes[readFileParam.RecipeIndex] + readFileParam.RecipeAddSymbol + mes[readFileParam.StationIndex];
                        if (HaveRecipe.FirstOrDefault(s => s.Equals(recipeName)) != null)
                        {
                            recipes.Add(recipeName);
                        }
                        else
                        {
                            recipes.Add(recipeName);//不存在配方则添加空配方
                            ErrorMes += "机台不存在配方:" + recipeName;
                            //return false;
                        }
                    }
                    else
                    {
                        ErrorMes += "读取批号文件长度不符:" + mes.Length;
                        return false;
                    }

                }
                else
                {
                    if (mes.Length > readFileParam.RecipeIndex)
                    {
                        if (HaveRecipe.FirstOrDefault(s => s.Equals(mes[readFileParam.RecipeIndex])) != null)
                        {
                            recipes.Add(mes[readFileParam.RecipeIndex]);
                        }
                        else
                        {
                            recipes.Add(mes[readFileParam.RecipeIndex]);//不存在配方则添加空配方
                            ErrorMes += "机台不存在配方:" + mes[readFileParam.RecipeIndex];
                            //return false;
                        }
                    }
                    else
                    {
                        ErrorMes += "读取批号文件长度不符:" + mes.Length;
                        return false;
                    }
                }

            }
            return true;
        }

        public override bool FindRecipe(List<CassetReadData> cassetReadDatas, ref string ErrorMes, BindingList<string> HaveRecipe, out List<string> recipes)
        {
            recipes = new List<string>();
            foreach (CassetReadData cassetReadData in cassetReadDatas)
            {
                foreach (string item in cassetReadData.data)
                {
                    string[] mes = item.Split(',');
                    if (readFileParam.RecipeAddStationName)
                    {
                        if (mes.Length > readFileParam.RecipeIndex && mes.Length > readFileParam.StationIndex)
                        {
                            string recipeName = mes[readFileParam.RecipeIndex] + readFileParam.RecipeAddSymbol + mes[readFileParam.StationIndex];
                            if (HaveRecipe.FirstOrDefault(s => s.Equals(recipeName)) != null)
                            {
                                recipes.Add(recipeName);
                            }
                            else
                            {
                                recipes.Add("");//不存在配方则添加空配方
                                ErrorMes += "机台不存在配方:" + recipeName;
                                //return false;
                            }
                        }
                        else
                        {
                            ErrorMes += "读取批号文件长度不符:" + mes.Length;
                            return false;
                        }

                    }
                    else
                    {
                        if (mes.Length > readFileParam.RecipeIndex)
                        {
                            if (HaveRecipe.FirstOrDefault(s => s.Equals(mes[readFileParam.RecipeIndex])) != null)
                            {
                                recipes.Add(mes[readFileParam.RecipeIndex]);
                            }
                            else
                            {
                                recipes.Add("");//不存在配方则添加空配方
                                ErrorMes += "机台不存在配方:" + mes[readFileParam.RecipeIndex];
                                //return false;
                            }
                        }
                        else
                        {
                            ErrorMes += "读取批号文件长度不符:" + mes.Length;
                            return false;
                        }
                    }

                }
            }

            return true;
        }

        public override ReadFileParam GetFileParam()
        {
            return readFileParam;
        }

        public bool SetLog(LogNetD.ILogNet logNet)
        {
            return true;
        }
        /// <summary>
        /// 获取服务器对象
        /// </summary>
        /// <returns></returns>
        public CTCPSever GetMesTcpObj() { return mTCP; }
        /// <summary>
        /// 注册接受信息事件
        /// </summary>
        /// <param name="mesData"></param>
        /// <returns></returns>
        public bool RegisterMesReceive(Action<TCPSocket.SocketHelper.Sockets> mesData)
        {
            A_Rev += mesData;
            return true;
        }
        /// <summary>
        /// 更新tcp配置，注册内部回调
        /// </summary>
        /// <returns></returns>
        public bool UpdataTcpConfig()
        {
            return true;
        }
        /// <summary>
        /// 开始监听
        /// </summary>
        /// <returns></returns>
        public bool StartTcpListen()
        {
            bool bret = false;
            if(mTCP != null)
            {
                bret = mTCP.Start();
                if(bret == true)
                {
                    if(mTCP.PushSockets == null)
                        mTCP.PushSockets += Rec;
                }
            }
            return bret;
        }
        public bool StopTcp()
        {
            bool bret = false;
            if (mTCP != null)
            {
                bret = mTCP.Stop();
                if (mTCP.PushSockets != null)
                    mTCP.PushSockets -= Rec;
            }
            return bret;
        }
        /// <summary>
        /// 根据扫描ID获取厂内数据
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="Recipes"></param>
        /// <param name="headText"></param>
        /// <returns></returns>
        public bool GetMesDataByScanID(string EQPID, string OPID, int Port, List<string> lots, bool isInverse, ref string mes, out List<string> data, out string headText, out List<CProductID> cProductIDs)
        {
            data = new List<string>();
            cProductIDs = new List<CProductID>();
            headText = "";
            if (mTCP == null)
            {
                return false;
            }
            try
            {
                mSanAnMes.TipID++;
                readFileParam.TidId = mSanAnMes.TipID;
                CPortParam cPortParam = new CPortParam();
                cPortParam.EQPId = EQPID;
                cPortParam.OPId = OPID;
                cPortParam.PortId = Port.ToString();
                foreach(string item in lots)
                {
                    CProductID product = new CProductID();
                    product.Name = item;
                    cPortParam.Products.Add(product);
                }               
                string msg = string.Empty;
                string Ex = string.Empty;
                mSanAnMes.SetCommandEventReport(mSanAnMes.TipID, EQPID, EventDefineNameType.IDInputComplete, cPortParam, out msg, out Ex);
                mes += Ex;
                mTCP.SendAll(msg);
                Stopwatch tcpTime = new Stopwatch();
                tcpTime.Restart();
                bool bRetState = false;//获取信息状态
                bool isRun = true;
                while (isRun && tcpTime.ElapsedMilliseconds < readFileParam.TcpOverTime)
                {
                    int tidId = 0;
                    string eqpId = "";
                    string msgId = "";
                    string command = "";
                    string PortNum = "";
                    string RecipeName = "";
                    string MaskId = "";
                    List<CProductID> products = new List<CProductID>();
                    if (mReciveData != string.Empty)
                    {
                        bool bret = mSanAnMes.AnalizeCommand(mReciveData, out msgId, out tidId, out eqpId);
                        if (msgId == CommandType.H2E_MSG_DPY.ToString())
                        {
                            string DispMes = "";                          
                            mSanAnMes.AnlizeCommandTerminalDisplay(mReciveData, ref tidId, ref eqpId, ref DispMes, out mes);
                            mReciveData = "";
                            return false;
                        }
                        while (msgId == CommandType.H2E_CMD_EXE.ToString() && tcpTime.ElapsedMilliseconds < readFileParam.TcpOverTime)
                        {
                            if (msgId == CommandType.H2E_CMD_EXE.ToString() && bret == true)
                            {
                                bret = mSanAnMes.AnalizeCommandExe(mReciveData, ref tidId, ref eqpId, ref command, ref PortNum, ref RecipeName, ref MaskId, ref products, out Ex);                               
                                string sendMes = "";
                                mReciveData = "";
                                if (bret == true)
                                {
                                    cProductIDs = products;
                                    headText = "片号,品名,磊晶号,投入面积,镭刻号,料号,尺寸,站点";
                                    foreach (CProductID item in products)
                                    {
                                        foreach (CWaferID wafer in item.waferids)
                                        {
                                            string datas = wafer.waferid + "," + RecipeName + "," + wafer.Laserid + "," + "1" + "," + wafer.Laserid + "," + "1" + "," + "4" + "," + wafer.Station;
                                            data.Add(datas);
                                        }                                   
                                    }
                                    if (isInverse)
                                    {
                                        data.Reverse();
                                    }
                                    mSanAnMes.SetCommandExe(tidId, eqpId, "0", "", out sendMes, out Ex);//设置响应指令正常指令
                                    mes += Ex;
                                    bRetState = true;//获取到正确的档案信息
                                }
                                else
                                {
                                    mes += Ex;
                                    mSanAnMes.SetCommandExe(tidId, eqpId, "1", "", out sendMes, out Ex);//设置响应指令异常指令
                                    mes += Ex;
                                }
                                if (sendMes != "")
                                {
                                    mTCP.SendAll(sendMes);//发送响应指令
                                }
                                isRun = false;
                                break;
                            }
                            Thread.Sleep(500);                         
                        }                                                             
                    }          
                    Thread.Sleep(500);
                }
                return bRetState;
            }
            catch(Exception ex)
            {
                mes += ex.ToString();
                return false;
            }                          
        }

        public bool GetMesDataByScanID(string EQPID, string OPID, int Port, List<string> ScanMes, bool isInverse, ref string mes, out List<CassetReadData> cassetReadDatas, out List<CProductID> cProductIDs)
        {
            cassetReadDatas = new List<CassetReadData>();
            cProductIDs = new List<CProductID>();
            if (mTCP == null)
            {
                return false;
            }
            try
            {
                mSanAnMes.TipID++;
                readFileParam.TidId = mSanAnMes.TipID;
                CPortParam cPortParam = new CPortParam();
                cPortParam.EQPId = EQPID;
                cPortParam.OPId = OPID;
                cPortParam.PortId = Port.ToString();
                foreach (string item in ScanMes)
                {
                    CProductID product = new CProductID();
                    product.Name = item;
                    cPortParam.Products.Add(product);
                }
                string msg = string.Empty;
                string Ex = string.Empty;
                mSanAnMes.SetCommandEventReport(mSanAnMes.TipID, EQPID, EventDefineNameType.IDInputComplete, cPortParam, out msg, out Ex);
                mes += Ex;
                mTCP.SendAll(msg);
                Stopwatch tcpTime = new Stopwatch();
                tcpTime.Restart();
                bool bRetState = false;
                bool isRun = true;
                while (isRun == true && tcpTime.ElapsedMilliseconds < readFileParam.TcpOverTime)
                {
                    int tidId = 0;
                    string eqpId = "";
                    string msgId = "";
                    string command = "";
                    string PortNum = "";
                    string RecipeName = "";
                    string MaskId = "";
                    List<CProductID> products = new List<CProductID>();
                    if (mReciveData != string.Empty)
                    {
                        bool bret = mSanAnMes.AnalizeCommand(mReciveData, out msgId, out tidId, out eqpId);
                        if (msgId == CommandType.H2E_MSG_DPY.ToString())
                        {
                            string DispMes = "";
                            mSanAnMes.AnlizeCommandTerminalDisplay(mReciveData, ref tidId, ref eqpId, ref DispMes, out mes);
                            mReciveData = "";
                            return false;
                        }
                        while (msgId == CommandType.H2E_CMD_EXE.ToString() && tcpTime.ElapsedMilliseconds < readFileParam.TcpOverTime)
                        {
                            if (msgId == CommandType.H2E_CMD_EXE.ToString() && bret == true)
                            {
                                bret = mSanAnMes.AnalizeCommandExe(mReciveData, ref tidId, ref eqpId, ref command, ref PortNum, ref RecipeName, ref MaskId, ref products, out Ex);
                                mReciveData = "";
                                string sendMes = "";
                                if (bret == true)
                                {
                                    cProductIDs = products;
                                    foreach (CProductID item in products)
                                    {
                                        CassetReadData casset = new CassetReadData(item.Name);
                                        casset.HeadText = "片号,品名,磊晶号,投入面积,镭刻号,料号,尺寸,站点";
                                        foreach (CWaferID wafer in item.waferids)
                                        {
                                            string data = wafer.waferid + "," + wafer.RecipeName + "," + wafer.Laserid + "," + "1" + "," + wafer.Laserid + "," + "1" + "," + "4" + "," + wafer.Station;
                                            casset.data.Add(data);                                          
                                        }
                                        //if (isInverse)
                                        //{
                                        //    casset.data.Reverse();
                                        //}
                                        cassetReadDatas.Add(casset);
                                    }
                                    mSanAnMes.SetCommandExe(tidId, eqpId, "0", "", out sendMes, out Ex);
                                    mes = "";
                                    bRetState = true;//获取档案信息成功
                                }
                                else
                                {
                                    mes += Ex;
                                    mSanAnMes.SetCommandExe(tidId, eqpId, "1", "", out sendMes, out Ex);
                                    mes += Ex;
                                }
                                if (sendMes != "")
                                {
                                    mTCP.SendAll(sendMes);
                                }
                                isRun = false;
                                break;
                            }
                            Thread.Sleep(500);
                        }
                    }
                    else
                    {
                        //ReaderManager.Log.Error("ReaderManager:IDInputComplete超时,未收到数据");
                        mes += "IDInputComplete超时,未收到数据";
                    }
                    Thread.Sleep(500);
                }
                return bRetState;
            }
            catch (Exception ex)
            {
                mes += ex.ToString();
                return false;
            }
        }
        /// <summary>
        /// 根据扫描ID获取厂内数据
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="Recipes"></param>
        /// <param name="headText"></param>
        /// <returns></returns>
        public bool SendTcpCommand(MesTcpOperaCommand operaCommand, ref string mes, string machineID, string curlotID, string opID, string portID, string waferID, List<CProductID> cProductIDs, string stepName, object[] param)
        {
            if (mTCP == null)
                return false;
            CPortParam portParam = new CPortParam();
            Stopwatch watch = new Stopwatch();
            string sendMes = "";

            bool ReFlag = false;
            switch (operaCommand )
            {
                case MesTcpOperaCommand.开始运行:
                    mSanAnMes.TipID++;
                    
                    portParam.OPId = opID;
                    portParam.PortId = portID;
                    portParam.RecipeName = stepName;
                    portParam.CurWaferId = waferID;
                    foreach(CProductID item in cProductIDs)
                    {
                        portParam.Products.Add(item);
                    }
                    mSanAnMes.SetCommandEventReport(mSanAnMes.TipID, machineID, EventDefineNameType.ProcessStart, portParam, out sendMes, out mes);
                    mTCP.SendAll(sendMes);
                    
                    watch.Reset();
                    if (mReciveData == string.Empty)
                    {
                        ;
                    }
                    while (watch.ElapsedMilliseconds < 5000 )
                    {
                        if(mReciveData != string.Empty)
                        {
                            string misId = "";
                            int tid = 0;
                            string eqpId = "";
                            mSanAnMes.AnalizeCommand(mReciveData, out misId, out tid, out eqpId);
                            if(misId == CommandType.E2H_RPT_EVT_R.ToString())
                            {
                                
                                mSanAnMes.AnlizeCommandEventReport(mReciveData, ref tid, ref eqpId, out mes);
                                ReFlag = true;
                                break;
                            }
                        }
                    }
                    break;
                case MesTcpOperaCommand.结束运行:
                    mSanAnMes.TipID++;
                    portParam.OPId = opID;
                    portParam.PortId = portID;
                    portParam.RecipeName = stepName;
                    portParam.CurWaferId = waferID;
                    foreach (CProductID item in cProductIDs)
                    {
                        portParam.Products.Add(item);
                    }
                    mSanAnMes.SetCommandEventReport(mSanAnMes.TipID, machineID, EventDefineNameType.ProcessEnd, portParam, out sendMes, out mes);
                    mTCP.SendAll(sendMes);
                    watch.Reset();
                    if (mReciveData == string.Empty)
                    {
                        ;
                    }
                    while (watch.ElapsedMilliseconds < 5000)
                    {
                        if (mReciveData != string.Empty)
                        {
                            string misId = "";
                            int tid = 0;
                            string eqpId = "";
                            mSanAnMes.AnalizeCommand(mReciveData, out misId, out tid, out eqpId);
                            if (misId == CommandType.E2H_RPT_EVT_R.ToString())
                            {
                                mSanAnMes.AnlizeCommandEventReport(mReciveData, ref tid, ref eqpId, out mes);
                                ReFlag = true;
                                break;
                            }
                        }
                    }
                    break;
                case MesTcpOperaCommand.单片开始:
                    mSanAnMes.TipID++;                   
                    portParam.OPId = opID;
                    portParam.PortId = portID;
                    portParam.RecipeName = stepName;
                    portParam.CurWaferId = waferID;
                    foreach (CProductID item in cProductIDs)
                    {
                        portParam.Products.Add(item);
                    }
                    mSanAnMes.SetCommandEventReport(mSanAnMes.TipID, machineID, EventDefineNameType.StepStart, portParam, out sendMes, out mes);
                    mTCP.SendAll(sendMes);
                    watch.Reset();
                    if(mReciveData == string.Empty)
                    {
                        ;
                    }
                    
                    while (watch.ElapsedMilliseconds < 5000)
                    {
                        if (mReciveData != string.Empty)
                        {
                            string misId = "";
                            int tid = 0;
                            string eqpId = "";
                            mSanAnMes.AnalizeCommand(mReciveData, out misId, out tid, out eqpId);
                            if (misId == CommandType.E2H_RPT_EVT_R.ToString())
                            {
                                mSanAnMes.AnlizeCommandEventReport(mReciveData, ref tid, ref eqpId, out mes);
                                ReFlag = true;
                                break;
                            }
                        }
                    }
                    break;
                case MesTcpOperaCommand.单片结束:
                    mSanAnMes.TipID++;
                    portParam.OPId = opID;
                    portParam.PortId = portID;
                    portParam.RecipeName = stepName;
                    portParam.CurWaferId = waferID;
                    foreach (CProductID item in cProductIDs)
                    {
                        portParam.Products.Add(item);
                    }
                    mSanAnMes.SetCommandEventReport(mSanAnMes.TipID, machineID, EventDefineNameType.StepEnd, portParam, out sendMes, out mes);
                    mTCP.SendAll(sendMes);
                    watch.Reset();
                    while (watch.ElapsedMilliseconds < 5000)
                    {
                        if (mReciveData != string.Empty)
                        {
                            string misId = "";
                            int tid = 0;
                            string eqpId = "";
                            mSanAnMes.AnalizeCommand(mReciveData, out misId, out tid, out eqpId);
                            if (misId == CommandType.E2H_RPT_EVT_R.ToString())
                            {
                                mSanAnMes.AnlizeCommandEventReport(mReciveData, ref tid, ref eqpId, out mes);
                                ReFlag = true;
                                break;
                            }
                        }
                    }
                    break;
            }
            mReciveData = string.Empty;
            return ReFlag;
        }
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="mes"></param>
        /// <returns></returns>
        public bool SendMesToClient(string mes)
        {
            return true;
        }

        public void Rec(SocketHelper.Sockets sks)
        {
            if (sks.ex != null)
            {
                //在此处理异常信息
                if (sks.ClientDispose)
                {
                    string IP = sks.Ip.ToString();
                }
            }
            else
            {
                if (sks.NewClientFlag)
                {
                    string IP = sks.Ip.ToString();
                }
                else if (sks.Offset == 0)
                {
                    //意外掉线
                }
                else
                {
                    byte[] buffer = new byte[sks.Offset];
                    Array.Copy(sks.RecBuffer, buffer, sks.Offset);
                    string str = Encoding.UTF8.GetString(buffer);
                    mReciveData = str;
                    string misID = "";
                    int tidId = 0;
                    string eqpId = "";
                    mSanAnMes.AnalizeCommand(mReciveData, out misID, out tidId, out eqpId);
                    if (misID == CommandType.H2E_MSG_DPY.ToString())
                    {
                        string DispMes = "";
                        string mes = "";
                        mSanAnMes.AnlizeCommandTerminalDisplay(mReciveData, ref tidId, ref eqpId, ref DispMes, out mes);
                        Task.Run(new Action(() =>
                        {
                            if(DispMes != "")
                               System.Windows.Forms.MessageBox.Show(DispMes + "Rec函数打印");
                        })); 
                        //mReciveData = "";
                    }
                }
            }
            Task.Run(new Action(() =>
            {
                if(A_Rev != null)
                A_Rev(sks);
            }));
        }

    
    }
    public class QZSanAnReadFileParam : ReadFileParam
    {
        [CategoryAttribute("品名获取配置"), DisplayName("站点列索引")]
        public int StationIndex { get; set; } = 7;
        [CategoryAttribute("品名获取配置"), DisplayName("品名添加站点")]
        public bool RecipeAddStationName { get; set; } = true;
        [CategoryAttribute("品名获取配置"), DisplayName("品名添加信息分割符")]
        public string RecipeAddSymbol { get; set; } = "_";

        [CategoryAttribute("Mes调档配置"), DisplayName("批号文件夹路径")]
        public string ReadFileDir { get; set; } = "C:\\";
        [CategoryAttribute("Mes调档配置"), DisplayName("等待数据文件时间")]
        public int WaitDataFileTime { get; set; } = 5;
        [CategoryAttribute("Mes调档配置"), DisplayName("读取文件后删除")]
        public bool DeleteAfterRead { get; set; } = false;
        [CategoryAttribute("Mes调档配置"), DisplayName("读取文件后备份路径")]
        public string BackUpFileDir { get; set; } = "D:\\BackUpFileData";

        [CategoryAttribute("Mes调档配置"), DisplayName("读取配方超时时间")]
        public int TcpOverTime { get; set; } = 20000;
        [CategoryAttribute("Mes调档配置"), DisplayName("命令索引记录")]
        public int TidId { get; set; } = 0;

        [CategoryAttribute("离线调档配置"), DisplayName("离线档案路径")]
        public string OutlineFileDir { get; set; } = "C:\\";
        [CategoryAttribute("离线调档配置"), DisplayName("读取文件后删除")]
        public bool OutlineDeleteAfterRead { get; set; } = false;
        [CategoryAttribute("离线调档配置"), DisplayName("读取文件后备份路径")]
        public string OutlineBackUpFileDir { get; set; } = "D:\\OutlineBackUpFileData";

    }
}
