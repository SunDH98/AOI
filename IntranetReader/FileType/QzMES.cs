/*******************************************************************************************************************************************************************************************************************************************************
**       Copyright (c) 2022 All Rights Reserved.
**       CLR版本： 4.0.30319.42000
**       机器名称：DESKTOP-OJ9FLG9
**       唯一标识：fa615e92-33b7-4239-8324-9fccea4cc113
**       创建人：  DingHW
**       电子邮箱：496407151@qq.com
**       创建时间：2022/8/3 19:07:46
**       描述：
*=======================================================================================================================================================================================================================================================
*修改标记
*修改时间：time
*修改人： username
*版本号： V1.0.0.0
*描述：
*************************************************************************************************************************************************************************************************************************************************************/



using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Xml;

namespace MesForQZ
{
    public class QzMES
    {
        /// <summary>
        /// 获取Http信息
        /// </summary>
        /// <param name="url"></param>
        /// <param name="Timeout"></param>
        /// <returns></returns>
        public string GetHttpResponse(string url, int Timeout)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            //request.ContentType = "text/html;charset=UTF-8";
            request.ContentType = "application/xml";
            request.UserAgent = null;
            request.Timeout = Timeout;

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream myResponseStream = response.GetResponseStream();
            StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding("utf-8"));
            string retString = myStreamReader.ReadToEnd();
            myStreamReader.Close();
            myResponseStream.Close();

            return retString;
        }


        public MsgInfo GetInfo(string LotNo,int TimeOut=10000)
        {
            //内网用这个
            string ip = "http://192.168.1.205:86";

            //外网测试用这个
            string ipOut = "http://58.220.255.234:1005";

            string url = ip + @"/api/mes/GetFormula?formula.lotId=" + LotNo;

            string rst = GetHttpResponse(url, TimeOut);

            MsgInfo msg= XmlToInfo(rst);

            msg.LotNo = LotNo;

            return msg;
        }


        public MsgInfo XmlToInfo(string msg)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(msg);

            //XmlNode xn = xmlDoc.SelectSingleNode("ResponseResultOfArrayOfResponseFormulafDcgJnIU");//读取根节点
            XmlElement xn=  xmlDoc.DocumentElement;

            //XmlNodeList xnl1235 = xnl123.ChildNodes;

            //获取所有子节点
            XmlNodeList xnl = xn.ChildNodes;

            MsgInfo msgInfo = new MsgInfo();


            foreach (XmlNode node in xnl)
            {
                if (node.Name == "Status")
                {
                    msgInfo.Status = (ResultStatus)Enum.Parse(typeof(ResultStatus), node.InnerText);
                    continue;
                }

                if (node.Name == "Message")
                {
                    msgInfo.Message = node.InnerText;
                    continue;
                }

                if (node.Name == "Data")
                {
                    //获取所有子节点
                    XmlNodeList xnls = node.ChildNodes;

                    foreach (XmlNode item in xnls)
                    {
                        Recipe recipe = new Recipe();


                        foreach (XmlNode item1 in item.ChildNodes)
                        {
                            switch (item1.Name)
                            {
                                case "ComponentId":
                                    recipe.WaferId = item1.InnerText;
                                    break;
                                case "FormulaName":
                                    recipe.RecipeName = item1.InnerText;
                                    break;
                                case "LaserEngravingId":
                                    recipe.LaserID = item1.InnerText;
                                    break;
                                case "Operation":
                                    recipe.Station = item1.InnerText;
                                    break;
                                case "SerialNumber":
                                    recipe.LayerNo =int.Parse(item1.InnerText);
                                    break;
                                default:
                                    break;
                            }
                        }
                        msgInfo.Recipes.Add(recipe);
                    }

                    continue;
                }
            }
            return msgInfo;
      }

    }


    public class MsgInfo
    {
        public List<Recipe> Recipes { set; get; } = new List<Recipe>();

        public string Message { set; get; }

        public ResultStatus Status { set; get; }

        public string LotNo { set; get; }
    }


    public enum ResultStatus
    {
        Success =200,
        Abnormal =201,
        ParameterError=205,
        NonactiveStatus =214,
        StatusError=216,
        NotFormulaData=217,
        NotComponentData=218,
        NonActiveStatus
    }

    public class Recipe//换成我们自己的配方结构
    {
        public override string ToString()
        {
            return WaferId;
        }

        [DisplayName("层号")]
        public int LayerNo { set; get; }
        [DisplayName("片号")]
        public string WaferId { set; get; }
        [DisplayName("配方名")]
        public string RecipeName { set; get; }
        [DisplayName("镭刻码")]
        public string LaserID { set; get; }
        [DisplayName("站点")]
        public string Station { set; get; }

    }
}
