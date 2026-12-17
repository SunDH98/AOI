/**********************************************

      类 名 称:TcpServer
      命名空间:D_COW.Device
      创建时间:2021/4/13 19:12:38
      作    者:DingHW
      描    述：tcpServer扩展封装
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using DTools;
using NetWorkHelper.IModels;
using NetWorkHelper.TCP;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace D_AOISystem
{
    public class TcpServer
    {
        //[XmlIgnore]
        public ITcpServer itcpServer = new ITcpServer();


        public List<TcpNetClientMessage> clients = new List<TcpNetClientMessage>();

        [XmlIgnore]
        public Action UpdateUI;

        public void Listen()
        {
            if (itcpServer == null) itcpServer = new ITcpServer();

            itcpServer.Start();

            itcpServer.OnOnlineClient += ItcpServer_OnOnlineClient;
            itcpServer.OnOfflineClient += ItcpServer_OnOfflineClient;
        }
        public void StopListen()
        {
            if (itcpServer == null) itcpServer = new ITcpServer();
            itcpServer.Stop();
            itcpServer.OnOnlineClient -= ItcpServer_OnOnlineClient;
            itcpServer.OnOfflineClient -= ItcpServer_OnOfflineClient;
        }

        private void ItcpServer_OnOfflineClient(object sender, NetWorkHelper.ICommond.TcpServerClientEventArgs e)
        {
            if (e.IClient == null) return;
            TcpNetClientMessage tcpClinetMes = clients.Find(s => s.ClientIP == e.IClient.Ip);

            //var clientFind =  itcpServer.ClientSocketList.Find(s => s.Ip == e.IClient.Ip);

            if (tcpClinetMes != null)
            {
                tcpClinetMes.m_client =e.IClient;
                tcpClinetMes.ConntectStatus = false;
                if (UpdateUI != null) UpdateUI();

                DesktopAlert.Show(LoadMode.Prompt, string.Format("客户端下线，IP：{0}   Port:{1}", e.IClient.Ip, e.IClient.Port));
            }
            else
            {
                //MessageBox.Show(string.Format("一个未设置的客户端下线，IP：{0}   Port:{1}", e.IClient.Ip, e.IClient.Port));
                DesktopAlert.Show(LoadMode.Prompt, string.Format("一个未设置的客户端下线，IP：{0}   Port:{1}", e.IClient.Ip, e.IClient.Port));
            }

        }

        private void ItcpServer_OnOnlineClient(object sender, NetWorkHelper.ICommond.TcpServerClientEventArgs e)
        {
            TcpNetClientMessage tcpClinetMes = clients.Find(s => s.ClientIP == e.IClient.Ip);

            if(tcpClinetMes!=null)
            {
                tcpClinetMes.m_client = e.IClient;
                tcpClinetMes.ConntectStatus = true;
                if (UpdateUI != null) UpdateUI();

                DesktopAlert.Show(LoadMode.Prompt, string.Format("客户端上线，IP：{0}   Port:{1}", e.IClient.Ip, e.IClient.Port));
            }
            else
            {
                //MessageBox.Show(string.Format( "一个未设置的客户端上线，IP：{0}   Port:{1}",e.IClient.Ip,e.IClient.Port));
                DesktopAlert.Show(LoadMode.Prompt, string.Format("一个未设置的客户端上线，IP：{0}   Port:{1}", e.IClient.Ip, e.IClient.Port));
            }
        }
    }


    /// <summary>
    /// 连接入得客户端信息类
    /// </summary>
    public class TcpNetClientMessage
    {
        private int mID = 0;
        private string m_ClientName = "客户端";
        private string m_ClientIP = "0.0.0.0";
        private int m_ClientPort = 5000;
        [XmlIgnore]
        private bool m_ClientConntectStatus = false;
        private string m_strCommand = string.Empty;
   

        private string m_strCommandSend = string.Empty;
        private bool mOpenFlag = false;
    
        //private object obj = new object();
        private bool isMaster = false;
    
        [XmlIgnore]
        public IClient m_client = new IClient();


        


        [CategoryAttribute("1.客户端"), DisplayName("名称")]
        public string ClientName
        {
            get { return m_ClientName; }
            set { m_ClientName = value; }
        }
        
        [CategoryAttribute("1.客户端"), DisplayName("是否是主机")]
        public bool IsMaster
        {
            get { return isMaster; }
            set
            {
                isMaster = value;
                if (value)
                {
                    m_ClientConntectStatus = true;
                }
            }
        }

        [CategoryAttribute("1.客户端"), DisplayName("IP")]
        public string ClientIP
        {
            get { return m_ClientIP; }
            set { m_ClientIP = value; }
        }

        [CategoryAttribute("1.客户端"), DisplayName("端口号")]
        public int ClientPort
        {
            get { return m_ClientPort; }
            set { m_ClientPort = value; }
        }

        [CategoryAttribute("1.客户端"), DisplayName("ID")]
        public int ID
        {
            get { return mID; }
            set { mID = value; }
        }

        [CategoryAttribute("1.客户端"), DisplayName("启用")]
        public bool OpenFlag
        {
            get { return mOpenFlag; }
            set { mOpenFlag = value; }
        }

       

        [XmlIgnore]
        [CategoryAttribute("1.客户端"), DisplayName("连接状态"), ReadOnlyAttribute(true)]
        public bool ConntectStatus
        {
            get { return m_ClientConntectStatus; }
            set { m_ClientConntectStatus = value; }

        }




        ///// <summary>
        ///// 客户端
        ///// </summary>
        //[XmlIgnore]
        //public ITcpClient Client
        //{
        //    get { return m_client; }
        //    set { m_client = value; }
        //}




    }
}
