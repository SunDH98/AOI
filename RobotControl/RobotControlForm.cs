
using DScriptPlus;
using FlowScript;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MainFlow
{
    public partial class RobotControlForm : Form
    {
        Auto auto1;

        Command cmd;


        Station station;

        public RobotControlForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            station = new Station(8, 25, new StationParam());
            iTcpClient1 = new NetWorkHelper.TCP.ITcpClient();
            iTcpClient1.ServerIp = "127.0.0.1";
            iTcpClient1.ServerPort = 5000;




            cmd = new Command(iTcpClient1);

            cmd.TrigStop += TrigStop;


            //脚本和流程控制绑定
            auto1 = new Auto(flowControl1, dScript1);

            //脚本对象解析
            auto1.ObjectBind += ObjectBindMethod;

            //流程打开
            auto1.Start();

            //脚本读取
            dScript1.ReadInfo("");

            //脚本编译(必须在auto对象创建和绑定在之后)
            dScript1.Compile();


            Binding();

            iTcpClient1.SendMegAction += AddComInfo;//记录发送数据


            stationForm1.AttachDate(station, null, null, null, null, null, null, null);//数据绑定

        }

        void TrigStop(string mes, WaferInfo waferId, int id)
        {
            flowControl1.ButtonTrig(FlowControl.ButtonName.报警停止);
        }


        /// <summary>
        /// 脚本对象添加和解析
        /// </summary>
        /// <param name="js"></param>
        public void ObjectBindMethod(DscriptPlus js)
        {
            ////绑定方式
            //js.AddObject("cal", cal);
            //js.Engine.cal = cal;

            js.AddObject("cmd", cmd);
            js.Engine.cmd = cmd;

        }


        public void Binding()
        {
            propertyGrid_TcpClient.SelectedObject = iTcpClient1;

            robotControl1.AttachObject(cmd);
        }

        private void button_Connect_Click(object sender, EventArgs e)
        {
            iTcpClient1.StartConnect();
            //iTcpClient1.IsReconnection = true;
        }

        private void button_Stop_Click(object sender, EventArgs e)
        {
            iTcpClient1.StopConnect();
            //iTcpClient1.IsReconnection = false;
        }

        private void button_ClientSend_Click(object sender, EventArgs e)
        {
            iTcpClient1.SendData(textBox2.Text, Encoding.Default);
        }

        private void iTcpClient1_OnRecevice(object sender, NetWorkHelper.ICommond.TcpClientReceviceEventArgs e)
        {

            string msg = Encoding.Default.GetString(e.Data);

            AddComInfo("Rev:" + msg);//记录收到数据

            AnalyzMeg(msg);

            //textBox2.Text = Encoding.Default.GetString(e.Data) + "\n";
        }


        /// <summary>
        /// 分析接收到的信息
        /// </summary>
        /// <param name="msg"></param>
        public void AnalyzMeg(string msg)
        {
            //string[] msgs = msg.Split('$');

            //for (int i = 0; i < msgs.Count(); i++)
            //{
            //    if (msgs[i] == "") return;
            //    ProcessRst(path[i]);
            //}

            if (msg == null || msg == "")
            {
                return;
            }

            cmd.sw.Stop();

            string revCmd = msg.Split(' ')[0];

            if (revCmd == RobotGlobal.Instance.sendCmd)
            {
                RobotGlobal.Instance.revCmd = revCmd;

                if (msg.Split(' ').Count() > 1)
                {
                    //结果解析
                    string Rst = msg.Split(' ')[1];

                    string[] rstArray = Rst.Split(',');

                    RobotGlobal.Instance.RstList.Clear();

                    foreach (var item in rstArray)
                    {
                        RobotGlobal.Instance.RstList.Add(item);
                    }

                }

                RobotGlobal.Instance.isFinist = true;

            }
            else
            {
                if (revCmd == "ERR")
                {
                    RobotGlobal.Instance.isFinist = true;
                    int No;
                    if (int.TryParse(msg.Split(' ')[1], out No))
                    {
                        flowControl1.ButtonTrig(FlowControl.ButtonName.报警停止);

                        RobotGlobal.Instance.isFinist = true;
                        cmd.ASS();

                        MessageBox.Show("错误代码:" + No);
                    }
                }

            }

            RobotGlobal.Instance.isFinist = true;
        }

        private void iTcpClient1_OnStateInfo(object sender, NetWorkHelper.ICommond.TcpClientStateEventArgs e)
        {
            richTextBox_ClientLog.AppendText(e.StateInfo + "\n");
        }

        private void iTcpClient1_OnErrorMsg(object sender, NetWorkHelper.ICommond.TcpClientErrorEventArgs e)
        {
            richTextBox_ClientLog.AppendText(e.ErrorMsg + "\n");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            flowControl1.RstAlarm();
        }


        public void AddComInfo(string info)
        {
            this.Invoke(new Action(() =>
            {
                richTextBox_ComInfo.AppendText(info);
            }));
        }
    }
}
