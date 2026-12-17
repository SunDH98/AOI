using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace NetWorkHelper
{
    public partial class FormTest : Form
    {

        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormTest());
        }


        public FormTest()
        {
            InitializeComponent();
        }


        BindingList<NetWorkHelper.IModels.IClient> Clients = new BindingList<NetWorkHelper.IModels.IClient>();


        private void Form1_Load(object sender, EventArgs e)
        {
            Binding();
        }

        public void Binding()
        {
            propertyGrid_TcpServer.SelectedObject = iTcpServer1;
            propertyGrid_TcpClient.SelectedObject = iTcpClient1;

            textBox_IP.DataBindings.Add("Text", iTcpServer1, "ServerIp");
            textBox_Port.DataBindings.Add("Text", iTcpServer1, "ServerPort");

            comboBox_clinetList.DataSource = Clients;
            comboBox_clinetList.DisplayMember = "Ip";
        }


        private void button_Listen_Click(object sender, EventArgs e)
        {
            iTcpServer1.Start();

            
        }

        private void iTcpServer1_OnErrorMsg(object sender, NetWorkHelper.ICommond.TcpServerErrorEventArgs e)
        {
            richTextBox_Log.AppendText(e.ErrorMsg);
        }

        private void iTcpServer1_OnGetLog(object sender, NetWorkHelper.ICommond.TcpServerLogEventArgs e)
        {
            richTextBox_Log.AppendText(e.LogMsg);
        }

        private void iTcpServer1_OnOfflineClient(object sender, NetWorkHelper.ICommond.TcpServerClientEventArgs e)
        {
            richTextBox_Log.AppendText(e.IClient.Ip+"离线\n");
            Clients.Remove(e.IClient);
        }

        private void iTcpServer1_OnOnlineClient(object sender, NetWorkHelper.ICommond.TcpServerClientEventArgs e)
        {
            richTextBox_Log.AppendText(e.IClient.Ip + "上线\n");

            Clients.Add(e.IClient);
        }

        private void iTcpServer1_OnRecevice(object sender, NetWorkHelper.ICommond.TcpServerReceviceaEventArgs e)
        {
            //textBox1.Text = Encoding.Unicode.GetString(e.Data);

            string ss = Encoding.Default.GetString(e.Data);
            textBox1.Text = ss;
            //Thread.Sleep(5000);
            ////textBox1.Text = e.Data.ToString();
            //MessageBox.Show(ss);

        }

        private void iTcpServer1_OnReturnClientCount(object sender, NetWorkHelper.ICommond.TcpServerReturnClientCountEventArgs e)
        {
            richTextBox_Log.AppendText("当前在线个数：" + e.ClientCount.ToString()+"\n");
        }

        private void iTcpServer1_OnSendDateSuccess(object sender, NetWorkHelper.ICommond.TcpServerSendReturnEventArgs e)
        {
            richTextBox_Log.AppendText(e.ToString());
        }

        private void iTcpServer1_OnStateInfo(object sender, NetWorkHelper.ICommond.TcpServerStateEventArgs e)
        {
            richTextBox_Log.AppendText(e.Msg);
        }

        private void button_Connect_Click(object sender, EventArgs e)
        {
            iTcpClient1.StartConnect();
            iTcpClient1.IsReconnection = true;
        }

        private void button_ClientSend_Click(object sender, EventArgs e)
        {
            //iTcpClient1.SendData(System.Text.Encoding.Unicode.GetBytes(textBox2.Text));

            //iTcpClient1.SendData(System.Text.Encoding.Default.GetBytes(textBox2.Text));

            iTcpClient1.SendData(textBox2.Text, Encoding.Default);

            //iTcpClient1.SendData("新的", Encoding.Default);

            //iTcpClient1.SendData("999", Encoding.Default);
        }

        private void iTcpClient1_OnErrorMsg(object sender, NetWorkHelper.ICommond.TcpClientErrorEventArgs e)
        {
            richTextBox_ClientLog.AppendText(e.ErrorMsg + "\n");
        }

        private void iTcpClient1_OnRecevice(object sender, NetWorkHelper.ICommond.TcpClientReceviceEventArgs e)
        {
            //richTextBox_ClientLog.AppendText(Encoding.Unicode.GetString(  e.Data)+"\n");

            //textBox2.Text = Encoding.Unicode.GetString(e.Data) + "\n";

            textBox2.Text = Encoding.Default.GetString(e.Data) + "\n";
        }

        private void iTcpClient1_OnStateInfo(object sender, NetWorkHelper.ICommond.TcpClientStateEventArgs e)
        {
            richTextBox_ClientLog.AppendText(e.StateInfo + "\n");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //iTcpServer1.SendData(Clients.First<NetWorkHelper.IModels.IClient>((s) => s.Ip == comboBox_clinetList.Text), Encoding.Default.GetBytes(textBox1.Text));

            iTcpServer1.SendData(Clients.First<NetWorkHelper.IModels.IClient>((s) => s.Ip == comboBox_clinetList.Text), textBox1.Text, Encoding.Default);
        }

        private void button_Stop_Click(object sender, EventArgs e)
        {
            iTcpClient1.StopConnect();
            iTcpClient1.IsReconnection = false;
        }
    }
}
