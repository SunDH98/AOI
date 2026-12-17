/**********************************************

      类 名 称:TcpServerForm
      命名空间:D_COW.Device
      创建时间:2021/4/13 19:27:31
      作    者:DingHW
      描    述：
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTools;

namespace D_AOISystem
{
    public partial class TcpServerForm : Form
    {
        TcpServer tcpServer = null;

        BindingList<string> Clients=new BindingList<string>();


        public TcpServerForm()
        {
            InitializeComponent();
        }

        public TcpServerForm(TcpServer tcpServer)
        {
            InitializeComponent();

            this.TopMost = true;

            this.tcpServer = tcpServer;

            propertyGrid_TcpServer.SelectedObject = tcpServer.itcpServer;
            collectionEditControl1.Collection = tcpServer.clients;

            //Clients = new BindingList<string>(tcpServer.itcpServer.ClientSocketList);
            foreach (var item in tcpServer.itcpServer.ClientSocketList)
            {
                Clients.Add(item.Ip);
            }

            comboBox_clinetList.DataSource = Clients;

            //tcpServer.itcpServer.OnOnlineClient += ItcpServer_OnOnlineClient;
            //tcpServer.itcpServer.OnOfflineClient += ItcpServer_OnOfflineClient;
            tcpServer.itcpServer.OnRecevice += ItcpServer_OnRecevice;

            tcpServer.UpdateUI += UpdateUI;
        }

        private void ItcpServer_OnRecevice(object sender, NetWorkHelper.ICommond.TcpServerReceviceaEventArgs e)
        {
            //this.BeginInvoke(new Action(() =>
            //{
            //    textBox_Info.Text = Encoding.Default.GetString(e.Data);
            //}));

            
        }

        private void ItcpServer_OnOfflineClient(object sender, NetWorkHelper.ICommond.TcpServerClientEventArgs e)
        {
            textBox_Log.Text = e.IClient.Ip + "离线\n";
            Clients.Remove(e.IClient.Ip);
        }

        private void ItcpServer_OnOnlineClient(object sender, NetWorkHelper.ICommond.TcpServerClientEventArgs e)
        {
            textBox_Log.Text = e.IClient.Ip + "上线\n";
            Clients.Add(e.IClient.Ip);
        }

        public void AttachForm(TcpServer tcpServer)
        {
            this.tcpServer = tcpServer;

            propertyGrid_TcpServer.SelectedObject = tcpServer.itcpServer;
            collectionEditControl1.Collection = tcpServer.clients;

            tcpServer.UpdateUI += UpdateUI;
        }


        public void UpdateUI()
        {
            propertyGrid_TcpServer.Refresh();
            collectionEditControl1.Refresh();
        }

        private void button_Listen_Click(object sender, EventArgs e)
        {
            if(tcpServer!=null)
            {
                tcpServer.Listen();
            }
        }

        private void button_Send_Click(object sender, EventArgs e)
        {
            var clients = tcpServer.itcpServer.ClientSocketList;

            tcpServer.itcpServer.SendData(clients.First((s) => s.Ip == comboBox_clinetList.Text), textBox_Info.Text, Encoding.Default);

            //tcpServer.itcpServer.SendData((NetWorkHelper.IModels.IClient)comboBox_clinetList.SelectedItem, textBox_Info.Text, Encoding.Default);
        }

        private void TcpServerForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //tcpServer.itcpServer.OnOnlineClient -= ItcpServer_OnOnlineClient;
            //tcpServer.itcpServer.OnOfflineClient -= ItcpServer_OnOfflineClient;
            tcpServer.itcpServer.OnRecevice -= ItcpServer_OnRecevice;
        }

        private void Button_StopListen_Click(object sender, EventArgs e)
        {
            if(tcpServer !=null)
            {
                tcpServer.StopListen();
            }
        }
    }
}
