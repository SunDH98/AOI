using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace IntranetReader.FileType
{
    public enum CommandType
    {
        E2H_CHK_ALIVE,
        E2H_CHK_ALIVE_R,
        H2E_CMD_EXE,
        H2E_CMD_EXE_R,
        E2H_RPT_EVT,
        E2H_RPT_EVT_R,
        E2H_RPT_ALM,
        E2H_RPT_ALM_R,
        H2E_REQ_PARAM_DATA,
        H2E_REQ_PARAM_DATA_R,
        E2H_CHK_RSOL,
        E2H_CHK_RSOL_R,
        H2E_MSG_DPY,
        H2E_MSG_DPY_R,
    }
    public enum ParameterNameType
    {
        CurrentInputID = 1,
        SelectedProcessPort,
        CurrentProcessRecipe,
        CurrentProductId,
        EstimatedProcessEndTime,
        RSOL,
        state,
        alarm,
    }
    public enum RSOLType
    {
        REMOTE,
        LOCAL,
    }
    public enum StateType
    {
        Undefined = 0,
        Uninitialized = 1,
        Inactive = 2,
        Initializing = 3,
        Idle = 4,
        Ready = 5,
        Executing = 6
    }
    public enum AlarmType
    {
        NoAlarm = 0,
        Warning = 1,
        Alarm = 2,
    }
    public enum AlarmActionType
    {
        Occure,
        Clear,
    }
    public enum EventDefineNameType
    {
        IDInputComplete = 1,
        ProcessStart,
        ProcessEnd,
        StepStart,
        StepEnd,
        LoadRequest,
        UnloadRequest,
    }
    public enum CommandExecutionType
    {
        Start,
        Stop,
        Pause,
        Resume,
    }
    public class CProductID
    {
        //料盒名
        public string Name;
        //料片信息
        public List<CWaferID> waferids = new List<CWaferID>();
    }
    public class CWaferID
    {
        public string waferid;
        public string Laserid;

        public string yeilds = "";
        public string RecipeName = "";
        public string Station = "PAD";
        public bool IsUpState = false;
    }
    public class CPortParam
    {
        public string OPId = "";
        public string PortId = "0";
        public string LotID = "";
        public string EQPId = "AOI";
        public string RecipeName = "";
        public List<CProductID> Products = new List<CProductID>();
        public string CurWaferId = "";
        /// <summary>
        /// 该料盒是否开始检测，上机
        /// </summary>
        public bool IsStart = false;
        public bool IsEnd = false;
    }
    public class CReqParam
    {
        public ParameterNameType reqParamName;
        public string reqParamValue;
    }

    class SanAnMes
    {   

        private int mTipId = 0;

        public int TipID
        {
            get { return mTipId; }
            set
            {
                if (value > 9999)
                    mTipId = 0;
                else
                    mTipId = value;
            }
        }
        
        #region XML方法
        public XmlDocument CreateXmlDecElement( out string mes)
        {
            mes = "";
            XmlDocument xmlDoc = new XmlDocument();
            try
            {
                //创建类型声明节点  
                XmlNode node = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", "");
                xmlDoc.AppendChild(node);
                //创建根节点  
                XmlNode root = xmlDoc.CreateElement("message");
                xmlDoc.AppendChild(root);
            }
            catch(Exception ex)
            {
                mes = "生成指令异常" +  ex.ToString();
            }
            return xmlDoc;
        }
        public bool CreateXmlNode(XmlDocument xmlDoc, XmlNode parentNode, string name, string value)
        {
            try
            {
                XmlNode node = xmlDoc.CreateNode(XmlNodeType.Element, name, null);
                node.InnerText = value;
                parentNode.AppendChild(node);
            }
            catch(Exception ex)
            {
                return false;
            }
            return true;
        }
        public XmlNode CreateXmlNode(XmlDocument xmlDoc, XmlNode parentNode, string name, string value, out bool ret)
        {
            ret = true;
            XmlNode node = null;
            try
            {
                node = xmlDoc.CreateNode(XmlNodeType.Element, name, null);
                node.InnerText = value;
                parentNode.AppendChild(node);
            }
            catch (Exception ex)
            {
                ret = false;
                return node;
            }
            return node;
        }
        //public bool ParseXmlMes(string data, out List<Dictionary<string, string>> parseData, out string mes )
        //{
        //    parseData = new List<Dictionary<string, string>>();
        //    mes = "";
        //    try
        //    {

        //    }
        //    catch(Exception ex)
        //    {
        //        mes = "XML解析异常" + ex.ToString();
        //        return false;
        //    }
        //    return true;
        //}

        public bool AnalizeCommand(string dataMes, out string misId, out int tid, out string eqp_id)
        {
            misId = string.Empty;
            tid = 0;
            eqp_id = "";
            bool bret = false;
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(dataMes);
                XmlNode xn = xmlDoc.SelectSingleNode("message");//读取根节点
                //获取所有子节点
                XmlNodeList xnl = xn.ChildNodes;
                foreach (XmlNode node in xnl)
                {
                    if (node.Name == "msg_id")
                    {
                        misId = node.InnerText;
                    }
                    if (node.Name == "tid")
                    {
                        tid = int.Parse(node.InnerText);
                    }
                    if (node.Name == "datetime")
                    {
                        DateTime datetime = DateTime.ParseExact(node.InnerText, "yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);
                    }
                    if (node.Name == "eqp_id")
                    {
                        eqp_id = node.InnerText;
                    }
                }
                bret = true;
            }
            catch (Exception ex)
            {
                bret = false;
            }
            return bret;
        }
        #endregion
        public bool SetCommandCheckAlive(int tid, string eqp_id, out string sendMes)
        {
            sendMes = "";
            string mes = "";
            try
            {
                
                XmlDocument xmlDoc = new XmlDocument();
                //创建类型声明节点  
                XmlNode node = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", "");
                xmlDoc.AppendChild(node);
                //创建根节点  
                XmlNode root = xmlDoc.CreateElement("message");
                xmlDoc.AppendChild(root);

                bool ret = CreateXmlNode(xmlDoc, root, "msg_id", CommandType.E2H_CHK_ALIVE.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "tid", tid.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "datetime", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                ret &= CreateXmlNode(xmlDoc, root, "eqp_id", eqp_id);
                sendMes = xmlDoc.InnerXml;
                return ret;
            }
            catch(Exception ex)
            {
                mes += ex.ToString();
                return false;
            }
            
        }
        public bool AnalizeCommandAlive(string dataMes, ref int tid, ref string eqp_id, ref string ackCode, ref string ackDescr, string mes)
        {
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(dataMes);
                XmlNode xn = xmlDoc.SelectSingleNode("message");//读取根节点
                //获取所有子节点
                XmlNodeList xnl = xn.ChildNodes;
                foreach(XmlNode node in xnl)
                {
                    if (node.Name == "msg_id")
                    {
                    }
                    if (node.Name == "tid")
                    {
                        tid = int.Parse(node.InnerText);                      
                    }
                    if (node.Name == "datetime")
                    {
                        DateTime datetime = DateTime.ParseExact(node.InnerText, "yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);
                    }
                    if (node.Name == "eqp_id")
                    {
                        eqp_id = node.InnerText;
                    }
                    if(node.Name == "ack_code")
                    {
                        ackCode = node.InnerText;
                    }
                    if(node.Name == "ack_descr")
                    {
                        ackDescr = node.InnerText;
                    }
                }
            }
            catch(Exception ex)
            {
                mes += "E2H_CHK_ALIVE_R解析异常" +  ex.ToString();
                return false;
            }
            return true;
        }
  
        public bool SetCommandExe(int tid, string eqp_id, string ackCode, string ackDescr, out string sendMes, out string mes)
        {
            sendMes = "";
            mes = "";
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                //创建类型声明节点  
                XmlNode node = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", "");
                xmlDoc.AppendChild(node);
                //创建根节点  
                XmlNode root = xmlDoc.CreateElement("message");
                xmlDoc.AppendChild(root);

                bool ret = CreateXmlNode(xmlDoc, root, "msg_id", CommandType.H2E_CMD_EXE_R.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "tid", tid.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "datetime", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                ret &= CreateXmlNode(xmlDoc, root, "eqp_id", eqp_id);
                ret &= CreateXmlNode(xmlDoc, root, "ack_code", ackCode);
                ret &= CreateXmlNode(xmlDoc, root, "ack_descr", ackDescr);
                sendMes = xmlDoc.InnerXml;
                return ret;
            }
            catch(Exception ex)
            {
                mes += ex.ToString();
                return false;
            }
            //return true;
        }

        public bool AnalizeCommandExe(string dataMes, ref int tid, ref string eqp_id, ref string command, ref string portNum, ref string recipeName,
            ref string maskID, ref List<CProductID> products, out string mes)
        {
            string station = "";
            mes = "";
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(dataMes);
                XmlNode xn = xmlDoc.SelectSingleNode("message");//读取根节点
                                                                //获取所有子节点
                XmlNodeList xnl = xn.ChildNodes;
                foreach (XmlNode node in xnl)
                {
                    if (node.Name == "msg_id")
                    {
                    }
                    if (node.Name == "tid")
                    {
                        tid = int.Parse(node.InnerText);
                    }
                    if (node.Name == "datetime")
                    {
                        DateTime datetime = DateTime.ParseExact(node.InnerText, "yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);
                    }
                    if (node.Name == "eqp_id")
                    {
                        eqp_id = node.InnerText;
                    }
                    if (node.Name == "command")
                    {
                        command = node.InnerText;
                    }
                    if (node.Name == "port")
                    {
                        portNum = node.InnerText;
                    }
                    if (node.Name == "operation")
                    {
                        station = node.InnerText;
                    }
                    if (node.Name == "recipe")
                    {
                        recipeName = node.InnerText;
                    }
                    if(node.Name == "mask")
                    {
                        maskID = node.InnerText;
                    }
                    if(node.Name == "product_id_list")
                    {
                        XmlNodeList productIds = node.SelectNodes("product_id");
                        XmlNodeList waferids = node.SelectNodes("wafer_id_list");
                        for(int i = 0; i < productIds.Count; i++)
                        {
                            if (products == null)
                                products = new List<CProductID>();
                            CProductID product = new CProductID();
                            
                            product.Name = productIds[i].InnerText;
                            if(waferids.Count > i)
                            {
                                foreach (XmlNode item in waferids[i].ChildNodes)
                                {
                                    string waferdata = item.InnerText;
                                    string[] idlist =  waferdata.Split(',');
                                    if(idlist.Length >= 2)
                                    {
                                        string waferid = idlist[0];
                                        string laserid = idlist[1];
                                        CWaferID wafer = new CWaferID();
                                        wafer.waferid = waferid;
                                        wafer.Laserid = laserid;
                                        wafer.RecipeName = recipeName;
                                        wafer.Station = station;
                                        product.waferids.Add(wafer);
                                    }        
                                }
                            }
                            products.Add(product);
                        }
                    }
                }
               
            }
            catch(Exception ex)
            {
                return false;
            }
            return true;
        }

        public bool SetCommandEventReport(int tid, string eqp_id, EventDefineNameType eventName,
           CPortParam portParam, out string sendMes, out string mes)
        {
            sendMes = "";
            mes = "";
            bool bret = false;
            string descr = string.Empty;
            try
            {
                switch(eventName)
                {
                    case EventDefineNameType.IDInputComplete:                     
                        foreach (CProductID item in portParam.Products)
                        {
                            descr += item.Name + ",";
                        }
                        descr += portParam.OPId + ",";
                        descr += portParam.PortId;
                        bret = SetCommandEventReport(tid, eqp_id, EventDefineNameType.IDInputComplete, descr, out sendMes, out mes);
                        break;
                    case EventDefineNameType.StepStart:
                        descr = string.Empty;
                        descr += portParam.CurWaferId + ",";
                        descr += portParam.RecipeName;
                        bret = SetCommandEventReport(tid, eqp_id, EventDefineNameType.StepStart, descr, out sendMes, out mes);
                        break;
                    case EventDefineNameType.StepEnd:
                        descr = string.Empty;
                        descr += portParam.CurWaferId + ",";
                        descr += portParam.RecipeName;
                        bret = SetCommandEventReport(tid, eqp_id, EventDefineNameType.StepEnd, descr, out sendMes, out mes);
                        break;
                    case EventDefineNameType.ProcessStart:
                        descr = string.Empty;
                        for(int i = 0; i < portParam.Products.Count; i++)
                        {
                            descr += portParam.Products[i].Name;
                            if (i >= portParam.Products.Count - 1)
                            {
                                break;
                            }
                            descr += ",";
                        }
                        bret = SetCommandEventReport(tid, eqp_id, EventDefineNameType.ProcessStart, descr, out sendMes, out mes);
                        break;
                    case EventDefineNameType.ProcessEnd:
                        for(int i = 0; i < portParam.Products.Count; i++)
                        {
                            descr += portParam.Products[i].Name + ",";
                            int j = 0;
                            foreach(CWaferID item in portParam.Products[i].waferids)
                            {
                                try
                                {
                                    string yeild = double.Parse(item.yeilds).ToString("f2") + "%";
                                    descr += yeild;
                                }
                                catch(Exception ex)
                                {
                                    descr += item.yeilds;
                                }                               
                                if ((i >= portParam.Products.Count - 1) && (j >= portParam.Products[i].waferids.Count - 1))
                                {
                                    break;
                                }
                                if((j >= portParam.Products[i].waferids.Count - 1))
                                {
                                    descr += ";";
                                }
                                else
                                {
                                    descr += ",";
                                }
                                j++;
                            }                         
                        }
                        bret = SetCommandEventReport(tid, eqp_id, EventDefineNameType.ProcessEnd, descr, out sendMes, out mes);
                        break;
                    case EventDefineNameType.LoadRequest:
                        break;
                    case EventDefineNameType.UnloadRequest:
                        break;
                    default:
                        break;
                }
            }
            catch(Exception ex)
            {
                mes += ex;
                return false;
            }
            return bret;
        }
        public bool SetCommandEventReport(int tid, string eqp_id, EventDefineNameType eventName, string descr, out string sendMes, out string mes)
        {
            sendMes = "";
            mes = "";
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                //创建类型声明节点  
                XmlNode node = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", "");
                xmlDoc.AppendChild(node);
                //创建根节点  
                XmlNode root = xmlDoc.CreateElement("message");
                xmlDoc.AppendChild(root);

                bool ret = CreateXmlNode(xmlDoc, root, "msg_id", CommandType.E2H_RPT_EVT.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "tid", tid.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "datetime", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                ret &= CreateXmlNode(xmlDoc, root, "eqp_id", eqp_id);
                ret &= CreateXmlNode(xmlDoc, root, "event_id", eventName.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "descr", descr);
                sendMes = xmlDoc.InnerXml;
            }
            catch(Exception ex)
            {
                mes = ex.ToString();
                return false;
            }
            return true;
        }
        public bool AnlizeCommandEventReport(string dataMes, ref int tid, ref string eqp_id, out string mes)
        {
            mes = "";
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(dataMes);
                XmlNode xn = xmlDoc.SelectSingleNode("message");//读取根节点
                                                                //获取所有子节点
                XmlNodeList xnl = xn.ChildNodes;
                foreach (XmlNode node in xnl)
                {
                    if (node.Name == "msg_id")
                    {
                    }
                    if (node.Name == "tid")
                    {
                        tid = int.Parse(node.InnerText);
                    }
                    if (node.Name == "datetime")
                    {
                        DateTime datetime = DateTime.ParseExact(node.InnerText, "yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);
                    }
                    if (node.Name == "eqp_id")
                    {
                        eqp_id = node.InnerText;
                    }
                }
            }
            catch (Exception ex)
            {

                return false;
            }
            return true;
        }

        public bool SetCommandAlarmReport(int tid, string eqp_id, AlarmType almType, AlarmActionType actType, int almCode, string almMsg, out string sendMes, out string mes )
        {
            sendMes = "";
            mes = "";
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                //创建类型声明节点  
                XmlNode node = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", "");
                xmlDoc.AppendChild(node);
                //创建根节点  
                XmlNode root = xmlDoc.CreateElement("message");
                xmlDoc.AppendChild(root);

                bool ret = CreateXmlNode(xmlDoc, root, "msg_id", CommandType.E2H_RPT_ALM.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "tid", tid.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "datetime", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                ret &= CreateXmlNode(xmlDoc, root, "eqp_id", eqp_id);
                ret &= CreateXmlNode(xmlDoc, root, "alm_type", almType.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "act_type", actType.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "alm_code", ((int)almCode).ToString());
                ret &= CreateXmlNode(xmlDoc, root, "alm_msg", almMsg);
                sendMes = xmlDoc.InnerXml;
                return ret;
            }
            catch(Exception ex)
            {
                mes = ex.ToString();
                return false;
            }
            return true;
        }
        public bool AnlizeCommandAlarmReport(string dataMes, ref int tid, ref string eqp_id, out string mes)
        {
            mes = "";
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(dataMes);
                XmlNode xn = xmlDoc.SelectSingleNode("message");//读取根节点
                                                                //获取所有子节点
                XmlNodeList xnl = xn.ChildNodes;
                foreach (XmlNode node in xnl)
                {
                    if (node.Name == "msg_id")
                    {
                    }
                    if (node.Name == "tid")
                    {
                        tid = int.Parse(node.InnerText);
                    }
                    if (node.Name == "datetime")
                    {
                        DateTime datetime = DateTime.ParseExact(node.InnerText, "yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);
                    }
                    if (node.Name == "eqp_id")
                    {
                        eqp_id = node.InnerText;
                    }
                }
            }
            catch (Exception ex)
            {
                mes += "AlarmReport::" +  ex.ToString();
                return false;
            }
            return true;
        }

        public bool SetCommandCommandDataRequest(int tid, string eqp_id, string ackCode, string ackDescr, List<CReqParam> ReqParams, out string sendMes, out string mes)
        {
            sendMes = "";
            mes = "";
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                //创建类型声明节点  
                XmlNode node = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", "");
                xmlDoc.AppendChild(node);
                //创建根节点  
                XmlNode root = xmlDoc.CreateElement("message");
                xmlDoc.AppendChild(root);

                bool ret = CreateXmlNode(xmlDoc, root, "msg_id", CommandType.H2E_REQ_PARAM_DATA_R.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "tid", tid.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "datetime", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                ret &= CreateXmlNode(xmlDoc, root, "eqp_id", eqp_id);
                ret &= CreateXmlNode(xmlDoc, root, "ack_code", ackCode);
                ret &= CreateXmlNode(xmlDoc, root, "ack_descr", ackDescr);
                XmlNode paramListRoot = xmlDoc.CreateNode(XmlNodeType.Element, "param_list", null);
                root.AppendChild(paramListRoot);
                
                foreach (CReqParam item in ReqParams)
                {
                    XmlNode paramRoot = xmlDoc.CreateNode(XmlNodeType.Element, "param", null);
                    paramListRoot.AppendChild(paramRoot);
                    ret &= CreateXmlNode(xmlDoc, paramRoot, "name", item.reqParamName.ToString());
                    ret &= CreateXmlNode(xmlDoc, paramRoot, "value", item.reqParamValue);
                }
                sendMes = xmlDoc.InnerXml;
                return ret;
            }
            catch (Exception ex)
            {
                mes += ex.ToString();
                return false;
            }
        }
        public bool AnlizeCommandDataRequest(string dataMes, ref int tid, ref string eqp_id, ref List<string> paramNames, out string mes)
        {
            mes = "";
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(dataMes);
                XmlNode xn = xmlDoc.SelectSingleNode("message");//读取根节点
                                                                //获取所有子节点
                XmlNodeList xnl = xn.ChildNodes;
                foreach (XmlNode node in xnl)
                {
                    if (node.Name == "msg_id")
                    {
                    }
                    if (node.Name == "tid")
                    {
                        tid = int.Parse(node.InnerText);
                    }
                    if (node.Name == "datetime")
                    {
                        DateTime datetime = DateTime.ParseExact(node.InnerText, "yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);
                    }
                    if (node.Name == "eqp_id")
                    {
                        eqp_id = node.InnerText;
                    }
                    if(node.Name == "param_name_list")
                    {
                        XmlNodeList products = node.SelectNodes("param_name");
                        foreach(XmlNode item in products)
                        {
                            if (paramNames == null)
                                paramNames = new List<string>();
                            string paramName = item.InnerText;
                            paramNames.Add(paramName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                return false;
            }
            return true;
        }

        public bool SetCommandRemoteLocalState(int tid, string eqp_id, RSOLType rSOL, out string sendMes, out string mes)
        {
            sendMes = "";
            mes = "";
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                //创建类型声明节点  
                XmlNode node = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", "");
                xmlDoc.AppendChild(node);
                //创建根节点  
                XmlNode root = xmlDoc.CreateElement("message");
                xmlDoc.AppendChild(root);

                bool ret = CreateXmlNode(xmlDoc, root, "msg_id", CommandType.H2E_REQ_PARAM_DATA_R.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "tid", tid.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "datetime", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                ret &= CreateXmlNode(xmlDoc, root, "eqp_id", eqp_id);
                ret &= CreateXmlNode(xmlDoc, root, "RSOL", rSOL.ToString());
                
                sendMes = xmlDoc.InnerXml;
                return ret;
            }
            catch (Exception ex)
            {
                mes += ex.ToString();
                return false;
            }
        }
        public bool AnlizeCommandRemoteLocalState(string dataMes, ref int tid, ref string eqp_id, ref string ackCode, ref string ackDescr, string mes)
        {
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(dataMes);
                XmlNode xn = xmlDoc.SelectSingleNode("message");//读取根节点
                //获取所有子节点
                XmlNodeList xnl = xn.ChildNodes;
                foreach (XmlNode node in xnl)
                {
                    if (node.Name == "msg_id")
                    {
                    }
                    if (node.Name == "tid")
                    {
                        tid = int.Parse(node.InnerText);
                    }
                    if (node.Name == "datetime")
                    {
                        DateTime datetime = DateTime.ParseExact(node.InnerText, "yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);
                    }
                    if (node.Name == "eqp_id")
                    {
                        eqp_id = node.InnerText;
                    }
                    if (node.Name == "ack_code")
                    {
                        ackCode = node.InnerText;
                    }
                    if (node.Name == "ack_descr")
                    {
                        ackDescr = node.InnerText;
                    }
                }
            }
            catch (Exception ex)
            {
                mes += "E2H_CHK_RSOL_R解析异常" + ex.ToString();
                return false;
            }
            return true;
        }

        public bool SetCommandTerminallDispaly(int tid, string eqp_id, string ackCode, string ackDescr, out string sendMes, out string mes)
        {
            sendMes = "";
            mes = "";
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                //创建类型声明节点  
                XmlNode node = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", "");
                xmlDoc.AppendChild(node);
                //创建根节点  
                XmlNode root = xmlDoc.CreateElement("message");
                xmlDoc.AppendChild(root);

                bool ret = CreateXmlNode(xmlDoc, root, "msg_id", CommandType.H2E_MSG_DPY_R.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "tid", tid.ToString());
                ret &= CreateXmlNode(xmlDoc, root, "datetime", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                ret &= CreateXmlNode(xmlDoc, root, "eqp_id", eqp_id);
                ret &= CreateXmlNode(xmlDoc, root, "ack_code", ackCode);
                ret &= CreateXmlNode(xmlDoc, root, "ack_descr", ackDescr);
                sendMes = xmlDoc.InnerXml;
                return ret;
            }
            catch (Exception ex)
            {
                mes += ex.ToString();
                return false;
            }
        }
        public bool AnlizeCommandTerminalDisplay(string dataMes, ref int tid, ref string eqp_id, ref string Dispmes, out string mes)
        {
            mes = "";
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(dataMes);
                XmlNode xn = xmlDoc.SelectSingleNode("message");//读取根节点
                //获取所有子节点
                XmlNodeList xnl = xn.ChildNodes;
                foreach (XmlNode node in xnl)
                {
                    if (node.Name == "msg_id")
                    {
                    }
                    if (node.Name == "tid")
                    {
                        tid = int.Parse(node.InnerText);
                    }
                    if (node.Name == "datetime")
                    {
                        DateTime datetime = DateTime.ParseExact(node.InnerText, "yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.CurrentCulture);
                    }
                    if (node.Name == "eqp_id")
                    {
                        eqp_id = node.InnerText;
                    }
                    if (node.Name == "message")
                    {
                        Dispmes = node.InnerText;
                    }
                }
            }
            catch (Exception ex)
            {
                mes += "H2E_MSG_DPY解析异常" + ex.ToString();
                return false;
            }
            return true;
        }

    }
}
