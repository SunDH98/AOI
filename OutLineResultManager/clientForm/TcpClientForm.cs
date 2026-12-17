/**********************************************

      类 名 称:TcpClientForm
      命名空间:D_COW.Device
      创建时间:2021/4/14 10:28:46
      作    者:DingHW
      描    述:
      修改时间:
      修 改 人:
      版 本 号:v1.0.0

**********************************************/

using NetWorkHelper.TCP;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OutLineResultManager
{
    public partial class TcpClientForm : Form
    {
        ITcpClient TcpClient;

        public TcpClientForm()
        {
            InitializeComponent();
        }

        public TcpClientForm(ITcpClient TcpClient)
        {
            InitializeComponent();

            this.TcpClient = TcpClient;
            propertyGrid1.SelectedObject = TcpClient;

            TcpClient.OnRecevice += TcpClient_OnRecevice;
            TcpClient.OnErrorMsg += TcpClient_OnErrorMsg;
            TcpClient.OnStateInfo += TcpClient_OnStateInfo;

        }

        private void TcpClient_OnStateInfo(object sender, NetWorkHelper.ICommond.TcpClientStateEventArgs e)
        {
            richTextBox_ClientLog.AppendText(e.StateInfo + "\n");
        }

        private void TcpClient_OnErrorMsg(object sender, NetWorkHelper.ICommond.TcpClientErrorEventArgs e)
        {
            richTextBox_ClientLog.AppendText(e.ErrorMsg + "\n");
        }

        private void TcpClient_OnRecevice(object sender, NetWorkHelper.ICommond.TcpClientReceviceEventArgs e)
        {
         
            this.BeginInvoke(new Action(() =>
            {
                Log.Info(Encoding.Default.GetString(e.Data));
                textBox_Info.Text = Encoding.Default.GetString(e.Data) + "\n";
            }));

          
        }

        public void AttachForm(ITcpClient TcpClient)
        {
            this.TcpClient = TcpClient;
            propertyGrid1.SelectedObject = TcpClient;
        }

        private void button_Connect_Click(object sender, EventArgs e)
        {
            if (TcpClient == null) TcpClient = new ITcpClient();
            TcpClient.StartConnect();
        }

        private void button_DisConnect_Click(object sender, EventArgs e)
        {
            TcpClient.StopConnect();
            //TcpClient.IsReconnection = false;
        }

        private void button_ClientSend_Click(object sender, EventArgs e)
        {
            TcpClient.SendData(textBox_Info.Text, Encoding.Default);
        }

        private void TcpClientForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            TcpClient.OnRecevice -= TcpClient_OnRecevice;
            TcpClient.OnErrorMsg -= TcpClient_OnErrorMsg;
            TcpClient.OnStateInfo -= TcpClient_OnStateInfo;
        }
    }
}
